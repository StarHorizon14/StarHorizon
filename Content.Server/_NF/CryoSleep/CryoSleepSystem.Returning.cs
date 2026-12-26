using Content.Server.Administration.Logs;
using Content.Server.GameTicking;
using Content.Shared.Bed.Sleep;
using Content.Shared.Database;
using Content.Shared.Ghost;
using Content.Shared.Mind;
using Content.Shared.Mobs.Components;
using Content.Shared._NF.CCVar;
using Content.Shared.GameTicking;
using Content.Shared.Players;
using Robust.Shared.Configuration;
using Robust.Shared.Network;
using Content.Shared._NF.CryoSleep.Events;
using System.Diagnostics.CodeAnalysis;
using Content.Server.Ghost;

namespace Content.Server._NF.CryoSleep;

public sealed partial class CryoSleepSystem
{
    [Dependency] private IConfigurationManager _configurationManager = default!;
    [Dependency] private IAdminLogManager _adminLogger = default!;

    private void InitReturning()
    {
        SubscribeNetworkEvent<WakeupRequestMessage>(OnWakeupMessage);
        SubscribeLocalEvent<PlayerJoinedLobbyEvent>(e => ResetCryosleepState(e.PlayerSession.UserId));
        SubscribeLocalEvent<PlayerBeforeSpawnEvent>(e => ResetCryosleepState(e.Player.UserId));
    }

    private void OnWakeupMessage(WakeupRequestMessage message, EntitySessionEventArgs session)
    {
        var entity = session.SenderSession.GetMind();

        var result = entity == null || !TryComp<MindComponent>(entity, out var mind)
            ? ReturnToBodyStatus.NotAGhost
            : TryReturnToBody(mind);

        var msg = new WakeupRequestMessage.Response(result);
        RaiseNetworkEvent(msg, session.SenderSession);
    }

    /// <summary>
    ///   Returns the mind to the original body, if any. The mind must be possessing a ghost, unless [force] is true.
    /// </summary>
    public ReturnToBodyStatus TryReturnToBody(MindComponent mind, bool force = false)
    {
        if (!_configurationManager.GetCVar(NFCCVars.CryoReturnEnabled))
            return ReturnToBodyStatus.Disabled;

        var id = mind.UserId;
        if (id == null || !_storedBodies.TryGetValue(id.Value, out var storedBody))
            return ReturnToBodyStatus.BodyMissing;

        if (!force && (mind.CurrentEntity is not { Valid: true } ghost || !HasComp<GhostComponent>(ghost)))
            return ReturnToBodyStatus.NotAGhost;

        var cryopod = storedBody!.Value.Cryopod;
        var body = storedBody.Value.Body;
        // Horizon start: an occupied pod must not lock the player out of their body, they wake up next to it instead.
        if (TerminatingOrDeleted(body))
            return ReturnToBodyStatus.BodyMissing;

        if (TerminatingOrDeleted(cryopod) || !TryComp<CryoSleepComponent>(cryopod, out var cryoComp))
        {
            // The original pod is gone: use a free fallback pod, or any fallback pod if all of them are occupied.
            EntityUid? fallback = null;
            cryoComp = null;
            var fallbackQuery = EntityQueryEnumerator<CryoSleepFallbackComponent, CryoSleepComponent>();
            while (fallbackQuery.MoveNext(out var uid, out _, out var comp))
            {
                if (fallback != null && IsOccupied(comp))
                    continue;

                fallback = uid;
                cryoComp = comp;
                if (!IsOccupied(comp))
                    break;
            }

            if (fallback == null || cryoComp == null)
                return ReturnToBodyStatus.NoCryopodAvailable;

            cryopod = fallback.Value;
        }

        if (IsOccupied(cryoComp) || !_container.Insert(body, cryoComp.BodyContainer))
            _transform.DropNextTo(body, cryopod);
        // Horizon end

        _storedBodies.Remove(id.Value);
        _mind.ControlMob(id.Value, body);
        // Force the mob to sleep
        var sleep = EnsureComp<SleepingComponent>(body);
        sleep.CooldownEnd = TimeSpan.FromSeconds(5);

        _popup.PopupEntity(Loc.GetString("cryopod-wake-up", ("entity", body)), body);

        RaiseLocalEvent(body, new CryosleepWakeUpEvent(cryopod, id), true);

        _adminLogger.Add(LogType.LateJoin, LogImpact.Medium, $"{id.Value} has returned from cryosleep!");
        return ReturnToBodyStatus.Success;
    }

    /// <summary>
    ///   Removes the body of the given user from the cryosleep dictionary, making them unable to return to it.
    ///   Also actually deletes the body if it's still on that map.
    /// </summary>
    public void ResetCryosleepState(NetUserId id)
    {
        var body = _storedBodies.GetValueOrDefault(id, null);

        _storedBodies.Remove(id);

        // If the user's a ghost, let them know their body's been removed.
        if (_mind.TryGetMind(id, out _, out var mindComp)
            && TryComp<GhostComponent>(mindComp.CurrentEntity, out var ghost))
        {
            _ghost.SetCanReturnFromCryo(ghost, false);
        }

        if (body != null
            && Transform(body.Value.Body).MapUid == _storageMap
            && _configurationManager.GetCVar(NFCCVars.CryoDeleteBodyOnRespawn))
        {
            QueueDel(body.Value.Body);
        }
    }

    public int GetCryosleepingCount() => _storedBodies.Count;

    public bool HasCryosleepingBody(NetUserId id)
    {
        return _storedBodies.ContainsKey(id);
    }

    public bool TryGetSleepingBody(NetUserId userId, [NotNullWhen(true)] out EntityUid? body, [NotNullWhen(true)] out EntityUid? pod)
    {
        if (_storedBodies.TryGetValue(userId, out var storedBody) && storedBody != null)
        {
            body = storedBody.Value.Body;
            pod = storedBody.Value.Cryopod;
            return true;
        }
        else
        {
            body = null;
            pod = null;
            return false;
        }
    }

    // Horizon start
    /// <summary>
    ///   Every body in cryosleep with the player who can return to it. The player is null when nobody can,
    ///   e.g. because they have respawned as someone else since.
    /// </summary>
    public List<(EntityUid Body, NetUserId? User)> GetCryosleepingBodies()
    {
        var bodies = new List<(EntityUid Body, NetUserId? User)>();
        var owned = new HashSet<EntityUid>();
        foreach (var (user, stored) in _storedBodies)
        {
            if (stored is not { } value || TerminatingOrDeleted(value.Body))
                continue;

            owned.Add(value.Body);
            bodies.Add((value.Body, user));
        }

        if (_storageMap is not { } map || TerminatingOrDeleted(map))
            return bodies;

        var children = Transform(map).ChildEnumerator;
        while (children.MoveNext(out var child))
        {
            if (!owned.Contains(child) && HasComp<MobStateComponent>(child))
                bodies.Add((child, null));
        }

        return bodies;
    }
    // Horizon end
}
