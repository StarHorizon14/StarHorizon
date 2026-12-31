using Content.Shared._WG.WolfChem.Narcotics;
using Robust.Client.GameObjects;
using Robust.Client.Player;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Player;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Client._WG.WolfChem.Narcotics;

/// <summary>
/// Shows the hallucinations the server sends this player: figures spawned only on this client, things that vanish for
/// a few seconds, and sounds that come again from the wrong side.
/// </summary>
public sealed partial class WGDrugHallucinationSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private SpriteSystem _sprite = default!;

    private const string FigurePrototype = "WGDrugPhantom";

    /// <summary>A phantom goes when the player comes this close, in metres.</summary>
    private const float VanishRange = 3f;

    /// <summary>Chance a sound echoes while an echo lasts.</summary>
    private const float EchoChance = 0.4f;

    private readonly List<(EntityUid Figure, TimeSpan Ends, bool Vanishes)> _figures = new();
    private readonly List<(EntityUid Target, bool WasVisible, TimeSpan Ends)> _hidden = new();
    private readonly List<(string File, AudioParams Params, MapCoordinates At, TimeSpan When)> _echoes = new();
    private readonly HashSet<EntityUid> _heard = new();
    private readonly HashSet<EntityUid> _alive = new();
    private TimeSpan _echoUntil;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<WGDrugHallucinationEvent>(OnHallucination);
        SubscribeLocalEvent<LocalPlayerDetachedEvent>(_ => Clear());
    }

    public override void Shutdown()
    {
        base.Shutdown();
        Clear();
    }

    private void OnHallucination(WGDrugHallucinationEvent ev)
    {
        var coordinates = GetCoordinates(ev.Coordinates);
        if (!coordinates.IsValid(EntityManager))
            return;

        var ends = _timing.CurTime + TimeSpan.FromSeconds(ev.Seconds);
        switch (ev.Kind)
        {
            case WGDrugHallucinationKind.Glimpse:
            case WGDrugHallucinationKind.Phantom:
                _figures.Add((Spawn(FigurePrototype, coordinates), ends, ev.Kind == WGDrugHallucinationKind.Phantom));
                break;
            case WGDrugHallucinationKind.Vanish:
                var target = coordinates.EntityId;
                if (!TryComp<SpriteComponent>(target, out var sprite) || _hidden.Exists(hidden => hidden.Target == target))
                    return;

                _hidden.Add((target, sprite.Visible, ends));
                _sprite.SetVisible((target, sprite), false);
                break;
            case WGDrugHallucinationKind.Echo:
                // Only what starts from here on comes back.
                if (_timing.CurTime >= _echoUntil)
                    Listen(false);
                _echoUntil = ends;
                break;
        }
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        var now = _timing.CurTime;
        for (var i = _hidden.Count - 1; i >= 0; i--)
        {
            if (now < _hidden[i].Ends && !TerminatingOrDeleted(_hidden[i].Target))
                continue;

            Reveal(_hidden[i].Target, _hidden[i].WasVisible);
            _hidden.RemoveAt(i);
        }

        for (var i = _figures.Count - 1; i >= 0; i--)
        {
            var (figure, ends, vanishes) = _figures[i];
            var gone = TerminatingOrDeleted(figure);
            var near = vanishes
                       && !gone
                       && _player.LocalEntity is { } mob
                       && _transform.InRange(Transform(figure).Coordinates, Transform(mob).Coordinates, VanishRange);
            if (now < ends && !near && !gone)
                continue;

            if (!gone)
                Del(figure);

            _figures.RemoveAt(i);
        }

        if (now < _echoUntil)
            Listen(true);

        for (var i = _echoes.Count - 1; i >= 0; i--)
        {
            var (file, audioParams, at, when) = _echoes[i];
            if (now < when)
                continue;

            _echoes.RemoveAt(i);
            // A sound heard on a map that has since gone is dropped, not played from nowhere.
            if (!_maps.MapExists(at.MapId))
                continue;

            var played = _audio.PlayStatic(new SoundPathSpecifier(file), Filter.Local(), _transform.ToCoordinates(at), false,
                audioParams.WithVolume(audioParams.Volume - 3f));
            if (played is { } entity)
                _heard.Add(entity.Entity);
        }
    }

    /// <summary>Notes each new sound, which may come again if it is <paramref name="echoing"/>.</summary>
    private void Listen(bool echoing)
    {
        _alive.Clear();
        var query = EntityQueryEnumerator<AudioComponent>();
        while (query.MoveNext(out var uid, out var audio))
        {
            _alive.Add(uid);
            if (!_heard.Add(uid) || !echoing || audio.Global || string.IsNullOrEmpty(audio.FileName) || audio.Params.Loop
                || !_random.Prob(EchoChance)
                || _player.LocalEntity is not { } local)
                continue;

            var at = _transform.GetMapCoordinates(uid);
            var centre = _transform.GetMapCoordinates(local);
            if (at.MapId == MapId.Nullspace || at.MapId != centre.MapId)
                continue;

            _echoes.Add((audio.FileName, audio.Params, new MapCoordinates(centre.Position * 2f - at.Position, at.MapId),
                _timing.CurTime + TimeSpan.FromSeconds(_random.NextFloat(0.3f, 1.1f))));
        }

        _heard.IntersectWith(_alive);
    }

    private void Reveal(EntityUid target, bool visible)
    {
        if (!TerminatingOrDeleted(target) && TryComp<SpriteComponent>(target, out var sprite))
            _sprite.SetVisible((target, sprite), visible);
    }

    private void Clear()
    {
        foreach (var (figure, _, _) in _figures)
        {
            if (!TerminatingOrDeleted(figure))
                Del(figure);
        }

        foreach (var (target, visible, _) in _hidden)
        {
            Reveal(target, visible);
        }

        _figures.Clear();
        _hidden.Clear();
        _echoes.Clear();
        _echoUntil = TimeSpan.Zero;
    }
}
