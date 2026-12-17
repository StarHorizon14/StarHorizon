using Content.Client.Audio;
using Content.Client.Salvage;
using Content.Shared._Horizon.ExpeditionMusic;
using Content.Shared._Horizon.ExpeditionWaves;
using Content.Shared._NF.CCVar;
using Content.Shared.Inventory;
using Content.Shared.Mobs.Systems;
using Content.Shared.Radio.Components;
using Content.Shared.Salvage.Expeditions;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Client.ResourceManagement;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Configuration;
using Robust.Shared.Containers;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Client._Horizon.ExpeditionMusic;

/// <summary>
/// Локальная музыка экспедиции у игрока с ключом музыки в гарнитуре (<see cref="ExpeditionMusicKeyComponent"/>):
/// фон на экспедиции, своя музыка финального отсчёта вместо обычной, мелодия смерти. Вынул ключ - музыка стихает.
/// </summary>
public sealed class ExpeditionMusicSystem : EntitySystem
{
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IResourceCache _cache = default!;
    [Dependency] private readonly IConfigurationManager _cfg = default!;
    [Dependency] private readonly AudioSystem _audio = default!;
    [Dependency] private readonly ContentAudioSystem _contentAudio = default!;
    [Dependency] private readonly InventorySystem _inventory = default!;
    [Dependency] private readonly SharedContainerSystem _container = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;

    private const float FadeTime = 2f;
    private const float KeyOffFadeTime = 0.4f;
    private const float MinVolume = -30f;
    private const float MaxVolume = 3f;
    private const float DimmedGain = 0.5f;
    private const float DimTime = 1.5f;
    private static readonly TimeSpan LossCooldown = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(0.5);

    /// <summary>За сколько секунд до конца трека стартует следующий, чтобы между ними не было паузы.</summary>
    public const float GaplessLead = 0.15f;

    public enum Scene : byte
    {
        None,
        Rig,
        Ambient,
        Wave,
        Extraction,
        Win,
    }

    private EntityUid? _key;
    private List<string> _rig = new();
    private List<string> _tittle = new();
    private string? _nextTittle;
    private List<string> _win = new();
    private string? _nextWin;
    private EntityUid? _winStream;
    private List<string> _ambiance = new();
    private List<string> _extraction = new();
    private List<string> _wave = new();
    private List<string> _loss = new();

    private TimeSpan _nextCheck;
    private EntityUid? _stream;
    private float _streamLength;
    private readonly Queue<string> _queue = new();
    private readonly Queue<string> _preload = new();
    private readonly HashSet<string> _preloaded = new();

    private float _dim = 1f;
    private float _dimTarget = 1f;
    private bool _wasDead;
    private TimeSpan _nextLoss;

    /// <summary>У локального игрока в гарнитуре стоит ключ музыки экспедиции.</summary>
    public bool LocalHasKey => _key != null;

    public Scene CurrentScene { get; private set; }

    /// <summary>Файл, который сейчас играет.</summary>
    public string? CurrentTrack { get; private set; }

    public override void Initialize()
    {
        SubscribeLocalEvent<PlayAmbientMusicEvent>(OnPlayAmbientMusic);
        Subs.CVar(_cfg, NFCCVars.SalvageExpeditionMusicVolume, _ => ApplyVolume());
    }

    private void OnPlayAmbientMusic(ref PlayAmbientMusicEvent ev)
    {
        // Пока играет музыка экспедиции, обычная фоновая музыка игры не нужна.
        if (CurrentScene != Scene.None)
            ev.Cancelled = true;
    }

    public override void Update(float frameTime)
    {
        UpdateDim(frameTime);

        if (_timing.CurTime >= _nextCheck)
        {
            _nextCheck = _timing.CurTime + CheckInterval;
            Check();
        }

        ContinueChain();
    }

    private void Check()
    {
        var key = FindKey();
        if (key != _key)
        {
            Stop(KeyOffFadeTime);
            _contentAudio.FadeOut(_winStream, duration: KeyOffFadeTime);
            _winStream = null;
            _key = key;
            if (key is { } k && TryComp<ExpeditionMusicKeyComponent>(k, out var comp))
            {
                _rig = Resolve(comp.Rig);
                _tittle = Resolve(comp.Tittle);
                _ambiance = Resolve(comp.Ambiance);
                _extraction = Resolve(comp.Extraction);
                _wave = Resolve(comp.Wave);
                _win = Resolve(comp.Win);
                _loss = Resolve(comp.Loss);
            }
        }

        if (_key == null)
            return;

        // Файлы декодируются заранее и по одному, а не в момент смены трека.
        if (_preload.TryDequeue(out var path))
        {
            try
            {
                _cache.GetResource<AudioResource>(new ResPath(path));
            }
            catch (Exception e)
            {
                Log.Warning($"Could not preload expedition music {path}: {e.Message}");
            }
        }

        var scene = ComputeScene();
        if (scene != CurrentScene)
            ChangeScene(scene);

        UpdateLoss();
    }

    /// <summary>Ключ музыки среди ключей шифрования в гарнитуре игрока.</summary>
    private EntityUid? FindKey()
    {
        if (_player.LocalEntity is not { } player
            || !_inventory.TryGetSlotEntity(player, "ears", out var headset)
            || !_container.TryGetContainer(headset.Value, EncryptionKeyHolderComponent.KeyContainerName, out var keys))
        {
            return null;
        }

        foreach (var key in keys.ContainedEntities)
        {
            if (HasComp<ExpeditionMusicKeyComponent>(key))
                return key;
        }

        return null;
    }

    private List<string> Resolve(SoundSpecifier? specifier)
    {
        return specifier switch
        {
            SoundPathSpecifier path => new List<string> { path.Path.ToString() },
            SoundCollectionSpecifier { Collection: { } id } when _proto.TryIndex<SoundCollectionPrototype>(id, out var collection)
                => collection.PickFiles.ConvertAll(f => f.ToString()),
            _ => new List<string>(),
        };
    }

    private Scene ComputeScene()
    {
        if (_player.LocalEntity is { } flying
            && Transform(flying).GridUid is { } grid
            && TryComp<ExpeditionFlightComponent>(grid, out var flight))
        {
            return flight.Leaving ? Scene.Win : Scene.Rig;
        }

        if (_player.LocalEntity is not { } player
            || Transform(player).MapUid is not { } map
            || !TryComp<SalvageExpeditionComponent>(map, out var expedition))
        {
            return Scene.None;
        }

        if (expedition.Stage >= ExpeditionStage.MusicCountdown)
            return Scene.Extraction;

        return HasComp<ExpeditionWaveActiveComponent>(map) ? Scene.Wave : Scene.Ambient;
    }

    private void ChangeScene(Scene scene)
    {
        var previous = CurrentScene;

        // Победная мелодия доигрывает до конца, даже если шаттл уже вышел из БСС.
        if (previous == Scene.Win)
        {
            _winStream = _stream;
            _stream = null;
        }

        Stop(FadeTime);
        CurrentScene = scene;

        if (scene == Scene.None)
            return;

        // Стингер посадки выбирается и грузится заранее, пока шаттл в БСС; после выхода из БСС он играет перед фоном.
        if (scene == Scene.Rig && _tittle.Count > 0)
        {
            _nextTittle = _random.Pick(_tittle);
            if (_preloaded.Add(_nextTittle))
                _preload.Enqueue(_nextTittle);
        }
        else if (scene == Scene.Ambient && previous == Scene.Rig && _nextTittle != null)
        {
            _queue.Enqueue(_nextTittle);
            _nextTittle = null;
        }

        // Победная мелодия тоже выбирается и грузится заранее, пока игрок на экспедиции.
        if (scene is Scene.Ambient or Scene.Wave or Scene.Extraction && _nextWin == null && _win.Count > 0)
        {
            _nextWin = _random.Pick(_win);
            if (_preloaded.Add(_nextWin))
                _preload.Enqueue(_nextWin);
        }
        else if (scene == Scene.Win && (_nextWin ?? (_win.Count > 0 ? _random.Pick(_win) : null)) is { } win)
        {
            _queue.Enqueue(win);
            _nextWin = null;
        }

        // У игрока с ключом обычная музыка экспедиции не играет: гасим уже запущенную.
        var query = EntityQueryEnumerator<SalvageExpeditionComponent>();
        while (query.MoveNext(out var expedition))
        {
            QueueDel(expedition.Stream);
            expedition.Stream = null;
        }

        _contentAudio.DisableAmbientMusic();
        StartNext(fadeIn: true);
    }

    private void Stop(float fade)
    {
        _contentAudio.FadeOut(_stream, duration: fade);
        _stream = null;
        _queue.Clear();
        CurrentScene = Scene.None;
    }

    /// <summary>Пора ли стартовать следующий трек, чтобы не было паузы между ними.</summary>
    public static bool ShouldStartNext(float length, float position, float lead = GaplessLead)
    {
        return length > lead && position >= length - lead;
    }

    private void ContinueChain()
    {
        if (CurrentScene == Scene.None)
            return;

        if (_stream is { } stream && Exists(stream) && !Terminating(stream)
            && !(TryComp<AudioComponent>(stream, out var audio) && ShouldStartNext(_streamLength, audio.PlaybackPosition)))
        {
            return;
        }

        StartNext(fadeIn: false);
    }

    private void StartNext(bool fadeIn)
    {
        _stream = null;
        Refill();
        if (!_queue.TryDequeue(out var path))
            return;

        CurrentTrack = path;
        _stream = _audio.PlayGlobal(path, Filter.Local(), false, AudioParams.Default.WithVolume(Volume()))?.Entity;
        _streamLength = (float) _audio.GetAudioLength(new ResolvedPathSpecifier(new ResPath(path))).TotalSeconds;
        if (fadeIn)
            _contentAudio.FadeIn(_stream, duration: FadeTime);

        Refill();
        if (_queue.TryPeek(out var next) && _preloaded.Add(next))
            _preload.Enqueue(next);
    }

    private void Refill()
    {
        // Победная мелодия играет один раз.
        if (_queue.Count > 0 || CurrentScene == Scene.Win)
            return;

        var list = new List<string>(CurrentScene switch
        {
            Scene.Rig => _rig,
            Scene.Extraction => _extraction,
            Scene.Wave when _wave.Count > 0 => _wave,
            _ => _ambiance,
        });
        _random.Shuffle(list);
        foreach (var track in list)
            _queue.Enqueue(track);
    }

    /// <summary>В крите и после смерти музыка плавно приглушается вдвое; в момент смерти играет мелодия проигрыша.</summary>
    private void UpdateLoss()
    {
        var dead = false;
        var critical = false;
        if (_player.LocalEntity is { } player)
        {
            dead = _mobState.IsDead(player);
            critical = _mobState.IsCritical(player);
        }

        _dimTarget = CurrentScene != Scene.None && (dead || critical) ? DimmedGain : 1f;

        var now = _timing.CurTime;
        if (CurrentScene != Scene.None && dead && !_wasDead && now >= _nextLoss && _loss.Count > 0)
        {
            _nextLoss = now + LossCooldown;
            _audio.PlayGlobal(_random.Pick(_loss), Filter.Local(), false, AudioParams.Default.WithVolume(Volume(dim: false)));
        }

        _wasDead = dead;
    }

    private void UpdateDim(float frameTime)
    {
        if (MathHelper.CloseTo(_dim, _dimTarget))
            return;

        var step = frameTime / DimTime * (1f - DimmedGain);
        _dim = _dim < _dimTarget ? MathF.Min(_dim + step, _dimTarget) : MathF.Max(_dim - step, _dimTarget);
        ApplyVolume();
    }

    private float Volume(bool dim = true)
    {
        var gain = _cfg.GetCVar(NFCCVars.SalvageExpeditionMusicVolume) * (dim ? _dim : 1f);
        var value = AudioSystem.GainToVolume(gain);
        return float.IsFinite(value) ? Math.Clamp(value, MinVolume, MaxVolume) : MinVolume;
    }

    private void ApplyVolume()
    {
        if (_stream is { } stream && Exists(stream))
            _audio.SetVolume(stream, Volume());
    }
}
