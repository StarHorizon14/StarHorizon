using Content.Shared._WG.ShipAdmin;
using Content.Shared.Actions;
using Content.Shared.Ghost;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.ShipAdmin;

public sealed partial class WGShipAdminSystem
{
    [Dependency] private SharedActionsSystem _actions = default!;

    private static readonly EntProtoId OpenAction = "WGActionShipmaster";
    private static readonly TimeSpan ActionInterval = TimeSpan.FromSeconds(0.5);

    /// <summary>The body each admin holds the action on, and the action; an admin who is no admin ghost has no entry.</summary>
    private readonly Dictionary<ICommonSession, (EntityUid Body, EntityUid Action)> _openActions = new();
    private readonly List<ICommonSession> _staleActions = new();
    private TimeSpan _actionTimer;

    /// <summary>Whether the admin holds the Shipmaster action right now.</summary>
    public bool HasOpenAction(ICommonSession admin)
    {
        return _openActions.ContainsKey(admin);
    }

    /// <summary>
    /// The ship an admin's body is over, if any. A map that is its own grid, a planet's surface, is not a ship:
    /// someone on a planet is always over it.
    /// </summary>
    public EntityUid? ShipUnder(ICommonSession admin)
    {
        if (admin.AttachedEntity is not { Valid: true } body || !TryComp(body, out TransformComponent? xform))
            return null;

        return xform.GridUid is { } grid && !HasComp<MapComponent>(grid) ? grid : null;
    }

    /// <summary>
    /// StarHorizon: whether the admin may hold the action: they have the flag and are an admin ghost, the one kind of
    /// ghost that can interact. Staff playing in a body don't get it.
    /// </summary>
    private bool CanHoldAction(ICommonSession admin)
    {
        return _admin.HasAdminFlag(admin, WGShipAdminPermissions.Base)
               && TryComp<GhostComponent>(admin.AttachedEntity, out var ghost)
               && ghost.CanGhostInteract;
    }

    /// <summary>
    /// Gives each active admin the Shipmaster action while they are an admin ghost, over a ship or not, and takes it
    /// back when they lose the flag or change body. Polled twice a second over the admins alone, so nothing rides on movement.
    /// </summary>
    private void UpdateActions(float frameTime)
    {
        _actionTimer += TimeSpan.FromSeconds(frameTime);
        if (_actionTimer < ActionInterval)
            return;

        _actionTimer = TimeSpan.Zero;
        foreach (var (admin, held) in _openActions)
        {
            if (admin.AttachedEntity != held.Body || !CanHoldAction(admin))
                _staleActions.Add(admin);
        }

        foreach (var admin in _staleActions)
        {
            if (!_openActions.Remove(admin, out var held))
                continue;

            if (TerminatingOrDeleted(held.Action))
                continue;

            if (!TerminatingOrDeleted(held.Body))
                _actions.RemoveAction(held.Body, held.Action);

            QueueDel(held.Action);
        }

        _staleActions.Clear();
        foreach (var admin in _admin.ActiveAdmins)
        {
            if (_openActions.ContainsKey(admin) || !CanHoldAction(admin))
                continue;

            if (_actions.AddAction(admin.AttachedEntity!.Value, OpenAction) is { } action)
                _openActions[admin] = (admin.AttachedEntity.Value, action);
        }
    }

    private void OnOpenAction(WGShipAdminOpenActionEvent args)
    {
        if (args.Handled || !TryComp<ActorComponent>(args.Performer, out var actor))
            return;

        var admin = actor.PlayerSession;
        if (!CanHoldAction(admin))
            return;

        // With no ship below, the panel opens on the list, or stays on the ship it already shows.
        Open(admin, ShipUnder(admin));
        args.Handled = true;
    }
}
