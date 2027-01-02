using System.Linq;
using System.Numerics;
using Content.Server.Chat.Systems;
using Content.Server.Parallax;
using Content.Server.Power.EntitySystems;
using Content.Server.Radio.EntitySystems;
using Content.Server.Salvage;
using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Events;
using Content.Server.Shuttles.Systems;
using Content.Server._WG.BoardingAction.Components;
using Content.Shared._Horizon.ExpeditionEvac;
using Content.Shared.Chat;
using Content.Shared.Implants.Components;
using Content.Shared.Localizations;
using Content.Shared.Mind.Components;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Parallax.Biomes;
using Content.Shared.Popups;
using Content.Shared.Shuttles.Components;
using Content.Shared.Shuttles.Systems;
using Robust.Server.GameObjects;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.ExpeditionEvac;

/// <summary>
/// Rescue from expeditions. While the owner of an <see cref="ExpeditionEvacImplantComponent"/> is in critical condition
/// or dead on an expedition, the call is listed on every rescue console; a shuttle with
/// <see cref="ExpeditionEvacShuttleComponent"/> can fly there, land near the patient and fly back.
/// </summary>
public sealed partial class ExpeditionEvacSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private BiomeSystem _biome = default!;
    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private RadioSystem _radio = default!;
    [Dependency] private SalvageSystem _salvage = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private ShuttleSystem _shuttle = default!;
    [Dependency] private UserInterfaceSystem _ui = default!;

    private static readonly TimeSpan UpdateInterval = TimeSpan.FromSeconds(1);

    /// <summary>Free space kept between the landing shuttle and other grids, and between it and creatures, in tiles.</summary>
    private const float GridMargin = 2f;
    private const float MobMargin = 1.5f;

    /// <summary>Same for the dungeon and player buildings, so that they do not block the airlocks.</summary>
    private const float GroundMargin = 1.5f;

    private const float LandingStep = 4f;
    private const int LandingAngles = 16;

    private const float ReturnStep = 20f;
    private const int ReturnRings = 60;
    private const int ReturnAttempts = 6;

    private TimeSpan _nextUpdate;

    private List<Entity<MapGridComponent>> _grids = new();
    private readonly HashSet<Entity<MobStateComponent>> _mobs = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ExpeditionEvacShuttleComponent, FTLStartedEvent>(OnFTLStarted);
        SubscribeLocalEvent<ExpeditionEvacShuttleComponent, FTLCompletedEvent>(OnFTLCompleted);

        Subs.BuiEvents<ExpeditionEvacConsoleComponent>(ExpeditionEvacUiKey.Key, subs =>
        {
            subs.Event<BoundUIOpenedEvent>((uid, _, _) => UpdateConsole(uid));
            subs.Event<ExpeditionEvacRespondMessage>(OnRespond);
            subs.Event<ExpeditionEvacDepartMessage>(OnDepart);
        });
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_timing.CurTime < _nextUpdate)
            return;

        _nextUpdate = _timing.CurTime + UpdateInterval;

        UpdateImplants();
        UpdateLandings();

        var consoles = EntityQueryEnumerator<ExpeditionEvacConsoleComponent>();
        while (consoles.MoveNext(out var uid, out _))
        {
            if (_ui.IsUiOpen(uid, ExpeditionEvacUiKey.Key))
                UpdateConsole(uid);
        }
    }

    #region Public API

    /// <summary>
    /// Is a rescue shuttle flying to this expedition, or has it only just landed, so that its drive cannot take it away yet?
    /// The expedition must not be ended early then: the shuttle would have nowhere to land or would be lost with the map.
    /// </summary>
    public bool BlocksEarlyFinish(EntityUid expedition)
    {
        var query = EntityQueryEnumerator<ExpeditionEvacShuttleComponent>();
        while (query.MoveNext(out var uid, out var shuttle))
        {
            if (shuttle.Expedition != expedition)
                continue;

            if (shuttle.State == ExpeditionEvacShuttleState.Inbound
                || shuttle.State == ExpeditionEvacShuttleState.OnSite && HasComp<FTLComponent>(uid))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The expedition map is going away. Shuttles still flying to it turn back.
    /// </summary>
    public void OnExpeditionEnded(EntityUid expedition)
    {
        var query = EntityQueryEnumerator<ExpeditionEvacShuttleComponent, FTLComponent>();
        while (query.MoveNext(out var uid, out var shuttle, out var ftl))
        {
            if (shuttle.Expedition != expedition || shuttle.State != ExpeditionEvacShuttleState.Inbound)
                continue;

            if (!TryFindReturn((uid, shuttle), out var target, out var angle))
                continue;

            // The arrival marker is on the map that is being deleted, it goes away with it.
            ftl.VisualizerEntity = null;
            ftl.TargetCoordinates = target;
            ftl.TargetAngle = angle;
            shuttle.State = ExpeditionEvacShuttleState.Returning;
            shuttle.Expedition = null;
        }
    }

    /// <summary>
    /// Flies the shuttle to the expedition the implant calls from.
    /// </summary>
    /// <param name="reason">Why it cannot fly, already localized.</param>
    public bool TryRespond(EntityUid shuttleUid, EntityUid implant, out string? reason)
    {
        if (!TryComp<ExpeditionEvacShuttleComponent>(shuttleUid, out var shuttle)
            || !TryComp<ShuttleComponent>(shuttleUid, out var shuttleComp)
            || !TryComp<MapGridComponent>(shuttleUid, out var grid))
        {
            reason = Loc.GetString("expedition-evac-not-certified");
            return false;
        }

        if (HasComp<FTLComponent>(shuttleUid))
        {
            reason = Loc.GetString("expedition-evac-ftl-busy");
            return false;
        }

        var xform = Transform(shuttleUid);
        if (xform.MapUid is not { } fromMap
            || HasComp<SalvageExpeditionComponent>(fromMap)
            || !shuttleComp.Enabled
            || HasComp<PreventPilotComponent>(shuttleUid)
            || HasComp<PreventFTLComponent>(shuttleUid)
            || HasComp<WGFtlDisruptedComponent>(shuttleUid))
        {
            reason = Loc.GetString("expedition-evac-ftl-blocked");
            return false;
        }

        // E.g. a shuttle that is landed on another one.
        var attempt = new ConsoleFTLAttemptEvent(shuttleUid, false, string.Empty);
        RaiseLocalEvent(shuttleUid, ref attempt, true);
        if (attempt.Cancelled)
        {
            reason = attempt.Reason;
            return false;
        }

        if (!TryGetCall(implant, out var patient, out _, out var expedition))
        {
            reason = Loc.GetString("expedition-evac-call-gone");
            return false;
        }

        if (GetResponder(expedition) != null)
        {
            reason = Loc.GetString("expedition-evac-already-responding");
            return false;
        }

        // The way there, the work on the planet and spinning up for the way back.
        var needed = _shuttle.DefaultStartupTime * 2 + shuttle.TravelTime + shuttle.MinTimeOnSite;
        if ((expedition.Comp.EndTime - _timing.CurTime).TotalSeconds < needed)
        {
            reason = Loc.GetString("expedition-evac-no-time");
            return false;
        }

        if (!TryFindLanding((shuttleUid, grid), shuttle.LandingRange, expedition, patient, out var landing))
        {
            reason = Loc.GetString("expedition-evac-no-landing");
            return false;
        }

        var (position, rotation) = _transform.GetWorldPositionRotation(xform);

        _shuttle.FTLToCoordinates(shuttleUid, shuttleComp, landing, Angle.Zero, hyperspaceTime: shuttle.TravelTime);
        if (!HasComp<FTLComponent>(shuttleUid))
        {
            reason = Loc.GetString("expedition-evac-ftl-blocked");
            return false;
        }

        shuttle.State = ExpeditionEvacShuttleState.Inbound;
        shuttle.Expedition = expedition;
        shuttle.Patient = patient;
        shuttle.ReturnCoordinates = new EntityCoordinates(fromMap, position);
        shuttle.ReturnAngle = rotation;
        shuttle.Crew.Clear();

        _popup.PopupEntity(Loc.GetString("expedition-evac-patient-inbound"), patient, patient, PopupType.Large);
        _salvage.Announce(expedition, Loc.GetString("expedition-evac-announce-inbound", ("patient", Name(patient))));
        reason = null;
        return true;
    }

    /// <summary>
    /// Flies the shuttle from the expedition back to where it came from.
    /// </summary>
    /// <param name="reason">Why it cannot fly, already localized.</param>
    public bool TryDepart(EntityUid shuttleUid, out string? reason)
    {
        if (!TryComp<ExpeditionEvacShuttleComponent>(shuttleUid, out var shuttle)
            || shuttle.State != ExpeditionEvacShuttleState.OnSite
            || !TryComp<ShuttleComponent>(shuttleUid, out var shuttleComp))
        {
            reason = Loc.GetString("expedition-evac-not-on-site");
            return false;
        }

        if (HasComp<FTLComponent>(shuttleUid))
        {
            reason = Loc.GetString("expedition-evac-ftl-busy");
            return false;
        }

        if (GetCrewLeftBehind((shuttleUid, shuttle)) is { } left)
        {
            reason = Loc.GetString("expedition-evac-crew-left", ("name", Name(left)));
            return false;
        }

        if (!TryFindReturn((shuttleUid, shuttle), out var target, out var angle))
        {
            reason = Loc.GetString("expedition-evac-ftl-blocked");
            return false;
        }

        _shuttle.FTLToCoordinates(shuttleUid, shuttleComp, target, angle, hyperspaceTime: shuttle.TravelTime);
        if (!HasComp<FTLComponent>(shuttleUid))
        {
            reason = Loc.GetString("expedition-evac-ftl-blocked");
            return false;
        }

        reason = null;
        return true;
    }

    #endregion

    #region Calls

    /// <summary>
    /// The patient and the expedition of an implant that is calling for help right now.
    /// </summary>
    private bool TryGetCall(
        EntityUid implant,
        out EntityUid patient,
        out MobState state,
        out Entity<SalvageExpeditionComponent> expedition)
    {
        patient = default;
        state = default;
        expedition = default;

        if (!HasComp<ExpeditionEvacImplantComponent>(implant)
            || !TryComp<SubdermalImplantComponent>(implant, out var subdermal)
            || subdermal.ImplantedEntity is not { } owner
            || TerminatingOrDeleted(owner)
            || !TryComp<MobStateComponent>(owner, out var mob)
            || mob.CurrentState is not (MobState.Critical or MobState.Dead)
            || Transform(owner).MapUid is not { } map
            || !TryComp<SalvageExpeditionComponent>(map, out var expeditionComp))
        {
            return false;
        }

        patient = owner;
        state = mob.CurrentState;
        expedition = (map, expeditionComp);
        return true;
    }

    private void UpdateImplants()
    {
        var query = EntityQueryEnumerator<ExpeditionEvacImplantComponent>();
        while (query.MoveNext(out var uid, out var implant))
        {
            var calling = TryGetCall(uid, out var patient, out _, out var expedition);
            if (calling == implant.Calling)
                continue;

            implant.Calling = calling;
            if (!calling || _timing.CurTime < implant.NextAnnounce)
                continue;

            implant.NextAnnounce = _timing.CurTime + implant.AnnounceCooldown;
            AnnounceCall((uid, implant), patient, expedition);
        }
    }

    private void AnnounceCall(Entity<ExpeditionEvacImplantComponent> implant, EntityUid patient, EntityUid expedition)
    {
        var message = Loc.GetString("expedition-evac-call", ("patient", Name(patient)), ("planet", Name(expedition)));
        var radioSent = false;

        var consoles = EntityQueryEnumerator<ExpeditionEvacConsoleComponent, TransformComponent>();
        while (consoles.MoveNext(out var uid, out var console, out var xform))
        {
            if (!HasComp<ExpeditionEvacShuttleComponent>(xform.GridUid) || !this.IsPowered(uid, EntityManager))
                continue;

            _audio.PlayPvs(console.CallSound, uid);
            _chat.TrySendInGameICMessage(uid, message, InGameICChatType.Speak, hideChat: false, hideLog: true, checkRadioPrefix: false);

            // Once on the radio, however many rescue shuttles there are.
            if (radioSent)
                continue;

            _radio.SendRadioMessage(uid, message, implant.Comp.RadioChannel, uid);
            radioSent = true;
        }

        _popup.PopupEntity(
            Loc.GetString(radioSent ? "expedition-evac-patient-call-sent" : "expedition-evac-patient-call-unheard"),
            patient,
            patient,
            PopupType.LargeCaution);
    }

    /// <summary>The rescue shuttle that flies to this expedition or stands there.</summary>
    private EntityUid? GetResponder(EntityUid expedition)
    {
        var query = EntityQueryEnumerator<ExpeditionEvacShuttleComponent>();
        while (query.MoveNext(out var uid, out var shuttle))
        {
            if (shuttle.Expedition == expedition
                && shuttle.State is ExpeditionEvacShuttleState.Inbound or ExpeditionEvacShuttleState.OnSite)
                return uid;
        }

        return null;
    }

    #endregion

    #region Flight

    private void OnFTLStarted(Entity<ExpeditionEvacShuttleComponent> ent, ref FTLStartedEvent args)
    {
        // Either ordered from the console or taken away because the expedition is over.
        if (ent.Comp.State != ExpeditionEvacShuttleState.OnSite || args.FromMapUid != ent.Comp.Expedition)
            return;

        ent.Comp.State = ExpeditionEvacShuttleState.Returning;
        ent.Comp.Expedition = null;
        ent.Comp.Crew.Clear();
    }

    private void OnFTLCompleted(Entity<ExpeditionEvacShuttleComponent> ent, ref FTLCompletedEvent args)
    {
        if (ent.Comp.State != ExpeditionEvacShuttleState.Inbound || args.MapUid != ent.Comp.Expedition)
        {
            ent.Comp.State = ExpeditionEvacShuttleState.Ready;
            ent.Comp.Expedition = null;
            ent.Comp.Patient = null;
            ent.Comp.Crew.Clear();
            return;
        }

        ent.Comp.State = ExpeditionEvacShuttleState.OnSite;

        var mobs = EntityQueryEnumerator<MindContainerComponent, MobStateComponent, TransformComponent>();
        while (mobs.MoveNext(out var uid, out var mind, out _, out var xform))
        {
            if (mind.HasMind && xform.GridUid == ent.Owner)
                ent.Comp.Crew.Add(uid);
        }

        if (ent.Comp.Patient is not { } patient || TerminatingOrDeleted(patient) || Transform(patient).MapUid != args.MapUid)
            return;

        var offset = _transform.GetWorldPosition(patient) - GridCentre(ent);
        var message = Loc.GetString("expedition-evac-landed",
            ("patient", Name(patient)),
            ("distance", (int) MathF.Round(offset.Length())),
            ("direction", ContentLocalizationManager.FormatDirection(offset.GetDir()).ToLower()));

        var consoles = EntityQueryEnumerator<ExpeditionEvacConsoleComponent, TransformComponent>();
        while (consoles.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.GridUid == ent.Owner)
                _chat.TrySendInGameICMessage(uid, message, InGameICChatType.Speak, hideChat: false, hideLog: true, checkRadioPrefix: false);
        }
    }

    /// <summary>A living member of the crew who came with the shuttle and is still outside, on no other ship.</summary>
    private EntityUid? GetCrewLeftBehind(Entity<ExpeditionEvacShuttleComponent> shuttle)
    {
        foreach (var uid in shuttle.Comp.Crew)
        {
            if (TerminatingOrDeleted(uid)
                || !TryComp<MindContainerComponent>(uid, out var mind) || !mind.HasMind
                || !TryComp<MobStateComponent>(uid, out var mob) || mob.CurrentState == MobState.Dead)
                continue;

            var xform = Transform(uid);
            if (xform.MapUid != shuttle.Comp.Expedition || xform.GridUid == shuttle.Owner)
                continue;

            // The planet itself is a grid too.
            if (xform.GridUid is { } grid && grid != xform.MapUid && HasComp<ShuttleComponent>(grid))
                continue;

            return uid;
        }

        return null;
    }

    /// <summary>
    /// People move while the shuttle flies: if somebody stands under it when it is about to arrive, it lands elsewhere.
    /// </summary>
    private void UpdateLandings()
    {
        var query = EntityQueryEnumerator<ExpeditionEvacShuttleComponent, FTLComponent, MapGridComponent>();
        while (query.MoveNext(out var uid, out var shuttle, out var ftl, out var grid))
        {
            if (shuttle.State != ExpeditionEvacShuttleState.Inbound
                || ftl.State != FTLState.Arriving
                || !TryComp<SalvageExpeditionComponent>(shuttle.Expedition, out var expeditionComp)
                || !TryComp<MapComponent>(shuttle.Expedition, out var map))
                continue;

            var box = grid.LocalAABB.Translated(ftl.TargetCoordinates.Position);
            if (!HasMobs(map.MapId, box) && !HasGrids(map.MapId, box))
                continue;

            // The patient may be gone from there by now, then stay close to the old spot.
            var near = shuttle.Patient is { } patient && !TerminatingOrDeleted(patient)
                && Transform(patient).MapUid == shuttle.Expedition
                ? _transform.GetWorldPosition(patient)
                : box.Center;

            if (!TryFindLanding((uid, grid), shuttle.LandingRange, (shuttle.Expedition.Value, expeditionComp), near, out var landing))
                continue;

            ftl.TargetCoordinates = landing;
            if (ftl.VisualizerEntity is { } visualizer && !TerminatingOrDeleted(visualizer))
                _transform.SetCoordinates(visualizer, landing);
        }
    }

    private bool TryFindLanding(
        Entity<MapGridComponent> shuttle,
        float range,
        Entity<SalvageExpeditionComponent> expedition,
        EntityUid patient,
        out EntityCoordinates landing)
    {
        return TryFindLanding(shuttle, range, expedition, _transform.GetWorldPosition(patient), out landing);
    }

    /// <summary>
    /// The nearest place to <paramref name="near"/> where the shuttle fits (not turned): on untouched ground, so not on the
    /// dungeon, clear of other grids and of creatures, which a landing shuttle would crush.
    /// </summary>
    private bool TryFindLanding(
        Entity<MapGridComponent> shuttle,
        float range,
        Entity<SalvageExpeditionComponent> expedition,
        Vector2 near,
        out EntityCoordinates landing)
    {
        landing = default;
        if (!TryComp<MapComponent>(expedition, out var map))
            return false;

        TryComp<MapGridComponent>(expedition, out var planet);
        TryComp<BiomeComponent>(expedition, out var biome);

        var aabb = shuttle.Comp.LocalAABB;
        var startAngle = _random.NextAngle();

        for (var distance = LandingStep; distance <= range; distance += LandingStep)
        {
            for (var i = 0; i < LandingAngles; i++)
            {
                var centre = near + (startAngle + Angle.FromDegrees(360f / LandingAngles * i)).ToVec() * distance;
                // Whole coordinates keep the shuttle's tiles aligned with the planet's.
                var origin = (centre - aabb.Center).Rounded();
                var box = aabb.Translated(origin);

                if (HasGrids(map.MapId, box)
                    || HasMobs(map.MapId, box)
                    || planet != null && !IsUntouched((expedition, planet), biome, box.Enlarged(GroundMargin)))
                    continue;

                landing = new EntityCoordinates(expedition, origin);
                return true;
            }
        }

        return false;
    }

    private bool HasGrids(MapId map, Box2 box)
    {
        _grids.Clear();
        _map.FindGridsIntersecting(map, box.Enlarged(GridMargin), ref _grids, approx: true, includeMap: false);
        return _grids.Count > 0;
    }

    private bool HasMobs(MapId map, Box2 box)
    {
        _mobs.Clear();
        _lookup.GetEntitiesIntersecting(map, box.Enlarged(MobMargin), _mobs);
        return _mobs.Count > 0;
    }

    /// <summary>
    /// Does the area only have what the biome itself puts there? Floors and structures of the dungeon do not count as such.
    /// </summary>
    private bool IsUntouched(Entity<MapGridComponent> planet, BiomeComponent? biome, Box2 box)
    {
        foreach (var tile in _map.GetLocalTilesIntersecting(planet, planet.Comp, box))
        {
            // Not generated yet, so nothing but the biome will be there.
            if (tile.Tile.IsEmpty)
                continue;

            if (biome == null
                || !_biome.TryGetTile(tile.GridIndices, biome.Layers, biome.Seed, (Entity<MapGridComponent>?) null, out var natural)
                || natural.Value.TypeId != tile.Tile.TypeId)
                return false;

            var anchored = _map.GetAnchoredEntitiesEnumerator(planet, planet.Comp, tile.GridIndices);
            while (anchored.MoveNext(out var uid))
            {
                if (!_biome.IsBiomeEntity(biome, uid.Value, tile.GridIndices))
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// The nearest free place to where the shuttle took off from.
    /// </summary>
    private bool TryFindReturn(Entity<ExpeditionEvacShuttleComponent> shuttle, out EntityCoordinates target, out Angle angle)
    {
        target = default;
        angle = shuttle.Comp.ReturnAngle;

        var mapUid = shuttle.Comp.ReturnCoordinates.EntityId;
        if (!TryComp<MapGridComponent>(shuttle, out var grid) || !TryComp<MapComponent>(mapUid, out var map))
            return false;

        var bounds = new Box2Rotated(grid.LocalAABB, angle, Vector2.Zero).CalcBoundingBox();
        var position = shuttle.Comp.ReturnCoordinates.Position;

        for (var ring = 0; ring < ReturnRings; ring++)
        {
            for (var attempt = 0; attempt < (ring == 0 ? 1 : ReturnAttempts); attempt++)
            {
                position = shuttle.Comp.ReturnCoordinates.Position + _random.NextAngle().ToVec() * (ring * ReturnStep);
                if (HasGrids(map.MapId, bounds.Translated(position)))
                    continue;

                target = new EntityCoordinates(mapUid, position);
                return true;
            }
        }

        return false;
    }

    /// <summary>World position of the grid's middle (its own position is its origin).</summary>
    private Vector2 GridCentre(EntityUid grid)
    {
        return TryComp<MapGridComponent>(grid, out var comp)
            ? Vector2.Transform(comp.LocalAABB.Center, _transform.GetWorldMatrix(grid))
            : _transform.GetWorldPosition(grid);
    }

    #endregion

    #region Console

    private void OnRespond(Entity<ExpeditionEvacConsoleComponent> ent, ref ExpeditionEvacRespondMessage args)
    {
        string? reason;
        if (Transform(ent).GridUid is not { } grid)
            reason = Loc.GetString("expedition-evac-not-certified");
        else if (!TryGetEntity(args.Implant, out var implant))
            reason = Loc.GetString("expedition-evac-call-gone");
        else
            TryRespond(grid, implant.Value, out reason);

        Report(ent, args.Actor, reason);
    }

    private void OnDepart(Entity<ExpeditionEvacConsoleComponent> ent, ref ExpeditionEvacDepartMessage args)
    {
        string? reason;
        if (Transform(ent).GridUid is not { } grid)
            reason = Loc.GetString("expedition-evac-not-certified");
        else
            TryDepart(grid, out reason);

        Report(ent, args.Actor, reason);
    }

    private void Report(Entity<ExpeditionEvacConsoleComponent> console, EntityUid actor, string? reason)
    {
        if (reason != null)
        {
            _audio.PlayPvs(console.Comp.DenySound, console);
            _popup.PopupEntity(reason, console, actor, PopupType.MediumCaution);
        }

        UpdateConsole(console);
    }

    private void UpdateConsole(EntityUid console)
    {
        var grid = Transform(console).GridUid;
        var shuttle = CompOrNull<ExpeditionEvacShuttleComponent>(grid);
        var calls = new List<ExpeditionEvacCall>();

        var implants = EntityQueryEnumerator<ExpeditionEvacImplantComponent>();
        while (implants.MoveNext(out var uid, out _))
        {
            if (!TryGetCall(uid, out var patient, out var state, out var expedition))
                continue;

            var call = new ExpeditionEvacCall
            {
                Implant = GetNetEntity(uid),
                Patient = Name(patient),
                State = state,
                Planet = Name(expedition),
                EndTime = expedition.Comp.EndTime,
                Responding = GetResponder(expedition) != null,
                Aboard = grid != null && Transform(patient).GridUid == grid,
            };

            if (grid != null && Transform(grid.Value).MapUid == expedition.Owner)
            {
                var offset = _transform.GetWorldPosition(patient) - GridCentre(grid.Value);
                call.Distance = (int) MathF.Round(offset.Length());
                call.Direction = offset.GetDir();
            }

            calls.Add(call);
        }

        var ftlEnd = CompOrNull<FTLComponent>(grid)?.StateTime.End;
        _ui.SetUiState(console, ExpeditionEvacUiKey.Key, new ExpeditionEvacConsoleState(
            shuttle?.State ?? ExpeditionEvacShuttleState.NotCertified,
            ftlEnd,
            calls.OrderBy(c => c.EndTime).ToList()));
    }

    #endregion
}
