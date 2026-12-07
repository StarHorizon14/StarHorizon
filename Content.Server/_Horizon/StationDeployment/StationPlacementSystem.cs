using Content.Server._Horizon.StationDeployment.Components;
using Content.Server._NF.BindToStation;
using Content.Server.Power.EntitySystems;
using Content.Shared.Shuttles.Components;
using Content.Server.Station.Systems;
using Content.Shared._Horizon.StationDeployment;
using Content.Shared._Horizon.StationDeployment.Components;
using Content.Shared._Horizon.StationDeployment.Prototypes;
using Content.Shared.Access.Systems;
using Content.Shared.ActionBlocker;
using Content.Shared.Construction.Components;
using Content.Shared.Damage;
using Content.Shared.Mobs.Systems;
using Content.Shared.Movement.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Popups;
using Robust.Server.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.StationDeployment;

/// <summary>
/// The station control console's placement camera: lets the station owner install bought upgrades
/// and move the non-permanent ones, within the console's grid.
/// </summary>
public sealed class StationPlacementSystem : EntitySystem
{
    [Dependency] private readonly AccessReaderSystem _accessReader = default!;
    [Dependency] private readonly ActionBlockerSystem _actionBlocker = default!;
    [Dependency] private readonly BindToStationSystem _bindToStation = default!;
    [Dependency] private readonly IPrototypeManager _protoMan = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly SharedEyeSystem _eye = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly SharedMoverController _mover = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _ui = default!;
    [Dependency] private readonly StationControlConsoleSystem _console = default!;
    [Dependency] private readonly StationPlacementRulesSystem _rules = default!;
    [Dependency] private readonly StationSystem _station = default!;

    private static readonly EntProtoId EyePrototype = "StationPlacementEye";

    private readonly List<EntityUid> _ending = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StationControlConsoleComponent, StationControlConsoleStartPlacementMessage>(OnStart);
        SubscribeLocalEvent<StationControlConsoleComponent, StationPlacementSelectMessage>(OnSelect);
        SubscribeLocalEvent<StationControlConsoleComponent, StationPlacementDeselectMessage>(OnDeselect);
        SubscribeLocalEvent<StationControlConsoleComponent, StationPlacementConfirmMessage>(OnConfirm);
        SubscribeLocalEvent<StationControlConsoleComponent, BoundUIClosedEvent>(OnUiClosed);
        SubscribeLocalEvent<StationPlacementUserComponent, DamageChangedEvent>(OnUserDamaged);
        SubscribeLocalEvent<StationPlacementUserComponent, ComponentShutdown>(OnSessionShutdown);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        _ending.Clear();
        var query = EntityQueryEnumerator<StationPlacementUserComponent>();
        while (query.MoveNext(out var user, out var session))
        {
            if (!IsStillValid(user, session))
                _ending.Add(user);
        }

        foreach (var user in _ending)
        {
            RemComp<StationPlacementUserComponent>(user);
        }
    }

    private bool IsStillValid(EntityUid user, StationPlacementUserComponent session)
    {
        return Exists(session.Console) &&
               Exists(session.Eye) &&
               Exists(session.Grid) &&
               Transform(session.Console).Anchored &&
               Transform(session.Console).GridUid == session.Grid &&
               this.IsPowered(session.Console, EntityManager) &&
               !_mobState.IsIncapacitated(user) &&
               _actionBlocker.CanInteract(user, session.Console);
    }

    private void OnStart(Entity<StationControlConsoleComponent> ent, ref StationControlConsoleStartPlacementMessage args)
    {
        var user = args.Actor;

        if (!_protoMan.TryIndex(args.PurchaseId, out var purchase) ||
            Transform(ent.Owner).GridUid is not { Valid: true } grid ||
            _station.GetOwningStation(ent.Owner) is not { Valid: true } station ||
            !TryComp<StationDevelopmentComponent>(station, out var devel))
        {
            return;
        }

        if (!IsOwner(user, station))
        {
            Popup(ent, user, "station-placement-not-owner");
            return;
        }

        if (args.Move ? purchase.Permanent : devel.Pending.GetValueOrDefault(args.PurchaseId) <= 0)
            return;

        // The mover relay can only point at one thing, don't steal it from a mech, vehicle or shuttle console.
        if (HasComp<RelayInputMoverComponent>(user) ||
            HasComp<PilotComponent>(user) ||
            HasComp<StationPlacementUserComponent>(user) ||
            !TryComp<EyeComponent>(user, out var eyeComp))
        {
            Popup(ent, user, "station-placement-busy");
            return;
        }

        var query = EntityQueryEnumerator<StationPlacementUserComponent>();
        while (query.MoveNext(out var other))
        {
            if (other.Console != ent.Owner)
                continue;

            Popup(ent, user, "station-placement-console-in-use");
            return;
        }

        var eye = SpawnAttachedTo(EyePrototype, Transform(ent.Owner).Coordinates);
        var eyeMarker = EnsureComp<StationPlacementEyeComponent>(eye);
        eyeMarker.Grid = grid;
        Dirty(eye, eyeMarker);

        var session = EnsureComp<StationPlacementUserComponent>(user);
        session.Console = ent.Owner;
        session.Eye = eye;
        session.Grid = grid;
        session.Station = station;
        session.Purchase = args.PurchaseId;
        session.Move = args.Move;

        _ui.CloseUi(ent.Owner, StationControlConsoleUiKey.Key, user);

        if (!IsStillValid(user, session) || !_ui.TryOpenUi(ent.Owner, StationPlacementUiKey.Key, user))
        {
            RemComp<StationPlacementUserComponent>(user);
            return;
        }

        _eye.SetDrawFov(user, false, eyeComp);
        _eye.SetTarget(user, eye, eyeComp);
        _mover.SetRelay(user, eye);

        UpdateState((user, session));
    }

    private void OnSelect(Entity<StationControlConsoleComponent> ent, ref StationPlacementSelectMessage args)
    {
        if (!TryGetSession(ent, args.Actor, out var session, out var purchase) ||
            !session.Comp.Move ||
            !TryGetTile(session.Comp, args.Coordinates, out var grid, out var tile))
        {
            return;
        }

        if (_rules.FindEquipmentAt(purchase.Entity, grid.Owner, tile) is not { } equipment)
            return;

        session.Comp.Selected = equipment;
        UpdateState(session);
    }

    private void OnDeselect(Entity<StationControlConsoleComponent> ent, ref StationPlacementDeselectMessage args)
    {
        if (!TryGetSession(ent, args.Actor, out var session, out _))
            return;

        session.Comp.Selected = null;
        UpdateState(session);
    }

    private void OnConfirm(Entity<StationControlConsoleComponent> ent, ref StationPlacementConfirmMessage args)
    {
        // The purchase comes from the session, never from the client.
        if (!TryGetSession(ent, args.Actor, out var session, out var purchase) ||
            !TryGetTile(session.Comp, args.Coordinates, out var grid, out var tile) ||
            !TryComp<StationDevelopmentComponent>(session.Comp.Station, out var devel))
        {
            return;
        }

        var user = args.Actor;

        if (!IsOwner(user, session.Comp.Station))
        {
            // End first: a popup on the camera would be lost along with it.
            RemComp<StationPlacementUserComponent>(user);
            Popup(ent, user, "station-placement-not-owner");
            return;
        }

        if (args.Direction is not (Direction.South or Direction.East or Direction.North or Direction.West) ||
            !_protoMan.TryIndex(purchase.Entity, out var proto))
        {
            return;
        }

        var rotation = _rules.CanRotate(proto) ? args.Direction.ToAngle() : Angle.Zero;
        var coordinates = _map.GridTileToLocal(grid.Owner, grid.Comp, tile);

        if (session.Comp.Move)
        {
            if (purchase.Permanent ||
                session.Comp.Selected is not { } selected ||
                !Exists(selected) ||
                Transform(selected).GridUid != grid.Owner)
            {
                return;
            }

            if (!_rules.CanPlace(purchase.Entity, grid, tile, rotation, selected))
            {
                Popup(ent, user, "station-placement-blocked");
                return;
            }

            MoveEquipment(selected, coordinates, rotation, session.Comp.Station);
            session.Comp.Selected = null;
            Popup(ent, user, "station-placement-moved");
            UpdateState(session);
            return;
        }

        var pending = devel.Pending.GetValueOrDefault(session.Comp.Purchase);
        if (pending <= 0)
            return;

        if (!_rules.CanPlace(purchase.Entity, grid, tile, rotation))
        {
            Popup(ent, user, "station-placement-blocked");
            return;
        }

        Install(purchase, coordinates, rotation, session.Comp.Station);
        devel.Pending[session.Comp.Purchase] = pending - 1;
        _console.UpdateUi((ent.Owner, ent.Comp));

        // End before the popup when done: a popup on the camera would be lost along with it.
        if (pending - 1 <= 0)
            RemComp<StationPlacementUserComponent>(user);
        else
            UpdateState(session);

        Popup(ent, user, "station-placement-installed");
    }

    private void Install(StationUpgradePurchasePrototype purchase, EntityCoordinates coordinates, Angle rotation, EntityUid station)
    {
        var spawned = SpawnAttachedTo(purchase.Entity, coordinates, rotation: rotation);

        // Handheld rewards (the station RCDs) are just dropped there; equipment gets bolted down.
        if (HasComp<StationUpgradeEquipmentComponent>(spawned))
        {
            var xform = Transform(spawned);
            // Re-anchoring an already anchored entity asserts, most prototypes spawn anchored.
            if (!xform.Anchored)
                _transform.AnchorEntity(spawned, xform);

            if (purchase.Permanent)
                RemComp<AnchorableComponent>(spawned);
        }

        _bindToStation.BindToStation(spawned, station);
    }

    private void MoveEquipment(EntityUid equipment, EntityCoordinates coordinates, Angle rotation, EntityUid station)
    {
        // The same entity is moved, so its contents and charge are kept.
        var xform = Transform(equipment);
        _transform.Unanchor(equipment, xform);
        _transform.SetCoordinates(equipment, coordinates);
        _transform.SetLocalRotation(equipment, rotation);
        _transform.AnchorEntity(equipment, xform);
        _bindToStation.BindToStation(equipment, station);
    }

    private bool TryGetSession(
        EntityUid console,
        EntityUid user,
        out Entity<StationPlacementUserComponent> session,
        out StationUpgradePurchasePrototype purchase)
    {
        session = default;
        purchase = default!;

        if (!TryComp<StationPlacementUserComponent>(user, out var comp) ||
            comp.Console != console ||
            !_protoMan.TryIndex(comp.Purchase, out var proto))
        {
            return false;
        }

        session = (user, comp);
        purchase = proto;
        return true;
    }

    private bool TryGetTile(
        StationPlacementUserComponent session,
        NetCoordinates netCoordinates,
        out Entity<MapGridComponent> grid,
        out Vector2i tile)
    {
        grid = default;
        tile = default;

        var coordinates = GetCoordinates(netCoordinates);
        if (!coordinates.IsValid(EntityManager) ||
            coordinates.EntityId != session.Grid ||
            !TryComp<MapGridComponent>(session.Grid, out var gridComp))
        {
            return false;
        }

        grid = (session.Grid, gridComp);
        tile = _map.TileIndicesFor(session.Grid, gridComp, coordinates);
        return true;
    }

    /// <summary>
    /// Whether the user is holding or wearing the ID card the station is deeded to.
    /// </summary>
    private bool IsOwner(EntityUid user, EntityUid station)
    {
        foreach (var item in _accessReader.FindPotentialAccessItems(user))
        {
            if (TryComp<StationDeedComponent>(item, out var deed) && deed.StationUid == station)
                return true;
        }

        return false;
    }

    private void UpdateState(Entity<StationPlacementUserComponent> session)
    {
        var pending = TryComp<StationDevelopmentComponent>(session.Comp.Station, out var devel)
            ? devel.Pending.GetValueOrDefault(session.Comp.Purchase)
            : 0;

        _ui.SetUiState(session.Comp.Console, StationPlacementUiKey.Key, new StationPlacementBuiState(
            session.Comp.Purchase,
            GetNetEntity(session.Comp.Grid),
            session.Comp.Move,
            GetNetEntity(session.Comp.Selected),
            pending));
    }

    private void Popup(EntityUid console, EntityUid user, string message)
    {
        // The user's view may be far from the console, so show it on whatever they're looking through.
        var target = TryComp<StationPlacementUserComponent>(user, out var session) && Exists(session.Eye)
            ? session.Eye
            : console;

        _popup.PopupEntity(Loc.GetString(message), target, user, PopupType.Medium);
    }

    private void OnUiClosed(Entity<StationControlConsoleComponent> ent, ref BoundUIClosedEvent args)
    {
        if (args.UiKey is StationPlacementUiKey &&
            TryComp<StationPlacementUserComponent>(args.Actor, out var session) &&
            session.Console == ent.Owner &&
            session.LifeStage < ComponentLifeStage.Stopping)
        {
            RemComp<StationPlacementUserComponent>(args.Actor);
        }
    }

    private void OnUserDamaged(Entity<StationPlacementUserComponent> ent, ref DamageChangedEvent args)
    {
        if (args.DamageIncreased)
            RemCompDeferred<StationPlacementUserComponent>(ent);
    }

    private void OnSessionShutdown(Entity<StationPlacementUserComponent> ent, ref ComponentShutdown args)
    {
        if (!TerminatingOrDeleted(ent))
        {
            if (TryComp<EyeComponent>(ent, out var eyeComp) && eyeComp.Target == ent.Comp.Eye)
            {
                _eye.SetDrawFov(ent, true, eyeComp);
                _eye.SetTarget(ent, null, eyeComp);
            }

            if (TryComp<RelayInputMoverComponent>(ent, out var relay) && relay.RelayEntity == ent.Comp.Eye)
                RemCompDeferred<RelayInputMoverComponent>(ent);
        }

        QueueDel(ent.Comp.Eye);

        if (Exists(ent.Comp.Console))
            _ui.CloseUi(ent.Comp.Console, StationPlacementUiKey.Key, ent.Owner);
    }
}
