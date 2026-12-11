using System.Numerics;
using Content.Server._WG.Encounters.Systems;
using Content.Server.Administration.Logs;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Shuttles.Components;
using Content.Server.Station.Systems;
using Content.Shared._WG.Encounters;
using Content.Shared.Access.Components;
using Content.Shared.Atmos;
using Content.Shared.Database;
using Content.Shared.Gravity;
using Content.Shared.Mind;
using Content.Shared.Shuttles.Components;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Server._WG.TestRange;

/// <summary>
/// StarHorizon: a test range for the ported AI, on a map of its own with breathable space so nobody needs a suit.
/// It holds an armed ship for the cockpit, the gunnery console and Crew Setup, and a deck with traders.
/// </summary>
public sealed partial class WGTestRangeSystem : EntitySystem
{
    [Dependency] private IAdminLogManager _adminLog = default!;
    [Dependency] private IMapManager _mapManager = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private ITileDefinitionManager _tiles = default!;
    [Dependency] private AtmosphereSystem _atmosphere = default!;
    [Dependency] private MapLoaderSystem _loader = default!;
    [Dependency] private MetaDataSystem _meta = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedMindSystem _mind = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private StationSpawningSystem _spawning = default!;
    [Dependency] private WGEncounterSystem _encounters = default!;

    /// <summary>The armed hull the player gets: a helm, a pilot seat, a gunnery console and a turret.</summary>
    private static readonly ResPath ShipPath = new("/Maps/_Horizon/_Fraction/AnCo/Shuttle/Dabber.yml");

    private static readonly EntProtoId[] Traders = { "WGTraderAstro", "WGTraderClothes", "WGTraderFlatpack" };

    private static readonly EntProtoId VehicleSpawner = "WGVehicleCrewSpawnerPirateHumvee";

    private const int DeckWidth = 24;
    private const int DeckHeight = 12;

    /// <summary>How far south of the ship the trader deck lies.</summary>
    private const float DeckDistance = 60f;

    /// <summary>How far from the caller an enemy ship appears: outside its attack range, inside its warning range.</summary>
    private const float ShipDistance = 700f;

    private const float VehicleDistance = 8f;

    /// <summary>Builds a fresh range and puts the player, in a new body, by the ship's pilot seat.</summary>
    public bool TryBuild(ICommonSession player, out MapId mapId)
    {
        var map = _maps.CreateMap(out mapId);
        _meta.SetEntityName(map, "AI test range");

        var air = new float[Atmospherics.AdjustedNumberOfGases];
        air[(int) Gas.Oxygen] = Atmospherics.OxygenMolesStandard;
        air[(int) Gas.Nitrogen] = Atmospherics.NitrogenMolesStandard;
        _atmosphere.SetMapAtmosphere(map, false, new GasMixture(air, Atmospherics.T20C));

        if (!_loader.TryLoadGrid(mapId, ShipPath, out var ship))
        {
            Log.Error($"Test range: could not load {ShipPath}");
            return false;
        }

        var shipUid = ship.Value.Owner;
        _meta.SetEntityName(shipUid, "Test Dabber");
        OpenLocks(shipUid);

        BuildDeck(mapId);

        var body = Spawn("MobHuman", PilotSpot(shipUid));
        _spawning.EquipStartingGear(body, "PassengerGear");
        _mind.ControlMob(player.UserId, body);
        // The way to the trading deck: open space has no gravity to walk in.
        Spawn("JetpackBlueFilled", Transform(body).Coordinates);

        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium, $"{player:player} built an AI test range on map {mapId}");
        return true;
    }

    /// <summary>Spawns one of the test encounters north of the caller.</summary>
    public bool TrySpawnShip(ICommonSession player, ProtoId<WGEncounterPrototype> encounter)
    {
        if (!TryGetPosition(player, out var here) || !_prototypes.TryIndex(encounter, out var prototype))
            return false;

        var origin = new MapCoordinates(here.Position + new Vector2(0f, ShipDistance), here.MapId);
        return _encounters.TrySpawn(prototype, origin, out _, player.AttachedEntity, pinned: true);
    }

    /// <summary>Spawns a crewed pirate humvee a few steps from the caller.</summary>
    public bool TrySpawnVehicle(ICommonSession player)
    {
        if (!TryGetPosition(player, out var here))
            return false;

        Spawn(VehicleSpawner, new MapCoordinates(here.Position + new Vector2(VehicleDistance, 0f), here.MapId));
        return true;
    }

    private bool TryGetPosition(ICommonSession player, out MapCoordinates position)
    {
        position = MapCoordinates.Nullspace;
        if (player.AttachedEntity is not { } actor)
            return false;

        position = _transform.GetMapCoordinates(actor);
        return position.MapId != MapId.Nullspace;
    }

    /// <summary>The test ship's consoles and doors must open for whoever is testing.</summary>
    private void OpenLocks(EntityUid grid)
    {
        var locked = new List<EntityUid>();
        var query = EntityQueryEnumerator<AccessReaderComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.GridUid == grid)
                locked.Add(uid);
        }

        foreach (var uid in locked)
        {
            RemComp<AccessReaderComponent>(uid);
        }
    }

    /// <summary>Beside the helm, so its console is in reach; the grid's origin if a mapper removed it.</summary>
    private EntityCoordinates PilotSpot(EntityUid grid)
    {
        var query = EntityQueryEnumerator<ShuttleConsoleComponent, TransformComponent>();
        while (query.MoveNext(out _, out _, out var xform))
        {
            if (xform.GridUid == grid)
                return xform.Coordinates;
        }

        return new EntityCoordinates(grid, Vector2.Zero);
    }

    private void BuildDeck(MapId mapId)
    {
        var grid = _mapManager.CreateGridEntity(mapId);
        _meta.SetEntityName(grid, "Trading deck");

        var floor = new Tile(_tiles["FloorSteel"].TileId);
        var tiles = new List<(Vector2i, Tile)>();
        for (var x = 0; x < DeckWidth; x++)
        {
            for (var y = 0; y < DeckHeight; y++)
            {
                tiles.Add((new Vector2i(x, y), floor));
            }
        }

        _maps.SetTiles(grid, grid, tiles);
        _transform.SetWorldPosition(grid.Owner, new Vector2(-DeckWidth / 2f, -DeckDistance));

        var gravity = EnsureComp<GravityComponent>(grid);
        gravity.Enabled = true;
        gravity.Inherent = true;
        Dirty(grid.Owner, gravity);

        // The deck must not drift off when somebody bumps it.
        EnsureComp<PreventPilotComponent>(grid);

        for (var i = 0; i < Traders.Length; i++)
        {
            var position = new Vector2((i + 1) * DeckWidth / (Traders.Length + 1f), DeckHeight / 2f);
            Spawn(Traders[i], new EntityCoordinates(grid, position));
        }
    }
}
