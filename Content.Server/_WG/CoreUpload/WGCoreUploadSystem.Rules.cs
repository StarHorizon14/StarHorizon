using Content.Server._NF.Players.GhostRole.Events;
using Content.Server._WG.Cyborgs;
using Content.Server._WG.Encounters.Components;
using Content.Server.Administration.Managers;
using Content.Server.Ghost.Roles.Components;
using Content.Server.Players.PlayTimeTracking;
using Content.Server.Preferences.Managers;
using Content.Shared._CorvaxNext.Silicons.Borgs.Components;
using Content.Shared._WG.CoreUpload;
using Content.Shared._WG.ShipAccess;
using Content.Shared.CCVar;
using Content.Shared.Mobs.Systems;
using Content.Shared.Preferences;
using Content.Shared.Roles;
using Content.Shared.Silicons.Borgs.Components;
using Content.Shared.Silicons.StationAi;
using Robust.Shared.Configuration;
using Robust.Shared.Containers;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.CoreUpload;

public sealed partial class WGCoreUploadSystem
{
    [Dependency] private IBanManager _bans = default!;
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private IServerPreferencesManager _preferences = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private PlayTimeTrackingManager _playTimes = default!;
    [Dependency] private SharedContainerSystem _containers = default!;

    [Dependency] private SharedRoleSystem _jobs = default!;

    private static readonly ProtoId<JobPrototype> AiJob = "StationAi";

    /// <summary>
    /// Whether a body is a machine with a mind of its own: a cyborg, an IPC, a Synth or a Protogen of either biotype, or anyone with a
    /// synthetic body. Not a cyborg an AI is out in.
    /// </summary>
    public bool IsMachine(EntityUid body)
    {
        if (HasComp<StationAiHeldComponent>(body))
            return false;

        if (TryComp<BorgChassisComponent>(body, out var chassis))
            return chassis.BrainEntity != null && CompOrNull<AiRemoteControllerComponent>(body)?.AiHolder == null;

        return _chassis.IsSynthetic(body) || HasComp<WGCoreMoverComponent>(body);
    }

    private bool Refuses(EntityUid body, Entity<WGCoreHostComponent> core)
    {
        if (Refusal(body, core) is not { } refusal)
            return false;

        _ready.Tell(body, refusal);
        return true;
    }

    /// <summary>Why this body can't move into this core now, but for the owner's leave. Null when it can.</summary>
    public LocId? Refusal(EntityUid body, Entity<WGCoreHostComponent> core)
    {
        if (!IsMachine(body) || !TryComp<ActorComponent>(body, out var actor)
            || !_mind.TryGetMind(body, out _, out var mind) || mind.OwnedEntity != body || mind.VisitingEntity != null)
            return "wg-core-refuse-body";

        if (_ready.Reason(body) is { } reason)
            return reason;

        if (_containers.IsEntityInContainer(body))
            return "wg-core-refuse-inside";

        return CoreRefusal(body, actor.PlayerSession, core);
    }

    private LocId? CoreRefusal(EntityUid body, ICommonSession session, Entity<WGCoreHostComponent> core)
    {
        if (core.Comp.Barred)
            return "wg-core-refuse-closed";

        var xform = Transform(core);
        if (!xform.Anchored || xform.GridUid is not { } grid)
            return "wg-core-refuse-loose";

        // StarHorizon: an empty core is given a brain when someone moves in.
        EntityUid? brain = TryGetBrain(core, out var held) ? held : null;
        if (!_containers.TryGetContainer(core, StationAiCoreComponent.Container, out _))
            return "wg-core-refuse-no-brain";

        if (HasComp<WGCoreOccupiedComponent>(core)
            || brain is { } taken && (HasComp<WGCoreMindComponent>(taken) || _mind.TryGetMind(taken, out _, out _) || _roles.IsInBorg(taken)))
            return "wg-core-refuse-full";

        if (HasComp<WGNoGhostRolesComponent>(grid))
            return "wg-core-refuse-closed";

        // Ghosts are drawing lots for it.
        if (HasComp<GhostRoleRaffleComponent>(brain))
            return "wg-core-refuse-kept";

        return MayPlay(session, brain) ? null : "wg-core-refuse-player";
    }

    /// <summary>
    /// Whether a player may be the AI of this core, by the bans, play time and whitelist of its ghost role. The role is read off the
    /// brain's prototype, as a closed core has none. One without a role is the station's AI, and has the rules of that job.
    /// </summary>
    private bool MayPlay(ICommonSession session, EntityUid? brain)
    {
        if (_bans.GetJobBans(session.UserId) is not { } bans || bans.Contains(AiJob))
            return false;

        HashSet<JobRequirement>? requirements = null;
        if (brain is { } played && Prototype(played) is { } prototype && prototype.TryComp<GhostRoleComponent>(out var role, Factory))
        {
            if (role.Prototype is { } id && _prototypes.TryIndex(id, out var listed) && listed.Whitelisted)
            {
                var allowed = new IsGhostRoleAllowedEvent(session, id);
                RaiseLocalEvent(ref allowed);
                if (allowed.Cancelled)
                    return false;
            }

            requirements = role.Requirements;
        }
        else
        {
            requirements = _jobs.GetJobRequirement(AiJob);
        }

        if (requirements == null || !_cfg.GetCVar(CCVars.GameRoleTimers))
            return true;

        if (!_playTimes.TryGetTrackerTimes(session, out var times))
            return false;

        var profile = _preferences.GetPreferencesOrNull(session.UserId)?.SelectedCharacter as HumanoidCharacterProfile;
        foreach (var requirement in requirements)
        {
            if (!requirement.Check(EntityManager, _prototypes, profile, times, out _))
                return false;
        }

        return true;
    }
}
