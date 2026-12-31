using System.Numerics;
using Content.Server.Chat.Managers;
using Content.Shared._WG.WolfChem.Narcotics;
using Content.Shared.Chat;
using Content.Shared.Doors.Components;
using Content.Shared.Examine;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Player;
using Robust.Shared.Random;

namespace Content.Server._WG.WolfChem.Narcotics;

/// <summary>
/// What a psychedelic shows its user. The server picks each hallucination and sends it to the one player who has it;
/// nobody else sees or hears a thing.
/// </summary>
public sealed partial class WGDrugHallucinationSystem : EntitySystem
{
    [Dependency] private IChatManager _chat = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private ExamineSystemShared _examine = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    private const int WhisperLines = 10;
    private const int MimicLines = 8;

    /// <summary>How far away someone can be and still be overheard saying what they didn't.</summary>
    private const float NearRange = 10f;

    private static readonly SoundSpecifier[] Sounds =
    {
        new SoundCollectionSpecifier("FootstepFloor"),
        new SoundCollectionSpecifier("MetalThud"),
        new SoundPathSpecifier("/Audio/Effects/metal_scrape1.ogg"),
    };

    private readonly HashSet<Entity<MobStateComponent>> _mobs = new();
    private readonly HashSet<Entity<DoorComponent>> _doors = new();
    private readonly List<EntityUid> _found = new();

    /// <summary>Shows one hallucination to one player.</summary>
    public void Show(ICommonSession session, EntityUid mob, WGDrugHallucinationKind kind)
    {
        switch (kind)
        {
            case WGDrugHallucinationKind.Whisper:
                _popup.PopupEntity(Loc.GetString($"wg-drug-whisper-{_random.Next(1, WhisperLines + 1)}"), mob, session, PopupType.MediumCaution);
                return;
            case WGDrugHallucinationKind.Sound:
                _audio.PlayStatic(_random.Pick(Sounds), Filter.SinglePlayer(session), Near(mob, 3f, 6f), true);
                return;
            case WGDrugHallucinationKind.Glimpse:
                Send(session, kind, Near(mob, 4f, 7f), 0.6f);
                return;
            case WGDrugHallucinationKind.Phantom:
                Send(session, kind, Near(mob, 5f, 8f), 8f);
                return;
            case WGDrugHallucinationKind.Echo:
                Send(session, kind, Transform(mob).Coordinates, _random.NextFloat(20f, 40f));
                return;
            case WGDrugHallucinationKind.Vanish:
                if ((Door(mob) ?? Someone(mob)) is { } thing)
                    Send(session, kind, new EntityCoordinates(thing, Vector2.Zero), _random.NextFloat(3f, 6f));
                return;
            case WGDrugHallucinationKind.Mimic:
                if (Someone(mob) is not { } speaker)
                {
                    Show(session, mob, WGDrugHallucinationKind.Whisper);
                    return;
                }

                var line = Loc.GetString($"wg-drug-mimic-{_random.Next(1, MimicLines + 1)}", ("name", Name(mob)));
                var said = Loc.GetString("wg-drug-mimic-wrap", ("name", Name(speaker)), ("message", line));
                _chat.ChatMessageToOne(ChatChannel.Local, line, said, EntityUid.Invalid, false, session.Channel);
                return;
        }
    }

    private void Send(ICommonSession session, WGDrugHallucinationKind kind, EntityCoordinates at, float seconds)
    {
        RaiseNetworkEvent(new WGDrugHallucinationEvent(kind, GetNetCoordinates(at), seconds), session);
    }

    /// <summary>Another living person this one can see close by, if any.</summary>
    private EntityUid? Someone(EntityUid mob)
    {
        _mobs.Clear();
        _found.Clear();
        _lookup.GetEntitiesInRange(Transform(mob).Coordinates, NearRange, _mobs);
        foreach (var other in _mobs)
        {
            if (other.Owner != mob
                && !HasComp<GhostComponent>(other)
                && _mobState.IsAlive(other)
                && _examine.InRangeUnOccluded(mob, other, NearRange))
                _found.Add(other);
        }

        return _found.Count == 0 ? null : _random.Pick(_found);
    }

    /// <summary>A door close by, if any.</summary>
    private EntityUid? Door(EntityUid mob)
    {
        _doors.Clear();
        _found.Clear();
        _lookup.GetEntitiesInRange(Transform(mob).Coordinates, 8f, _doors);
        foreach (var door in _doors)
        {
            _found.Add(door);
        }

        return _found.Count == 0 ? null : _random.Pick(_found);
    }

    /// <summary>A random point round a mob, in its grid's frame if it has one.</summary>
    private EntityCoordinates Near(EntityUid mob, float min, float max)
    {
        var offset = _random.NextAngle().ToVec() * _random.NextFloat(min, max);
        var at = _transform.GetMapCoordinates(mob);
        return _transform.ToCoordinates(Transform(mob).GridUid ?? Transform(mob).MapUid ?? mob, at.Offset(offset));
    }
}
