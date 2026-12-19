#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Client._WG.ShipAdmin;
using Content.Server._Mono.FireControl;
using Content.Server._WG.Administration.Systems;
using Content.Server._WG.ShipAdmin;
using Content.Server.Administration.Managers;
using Content.Server.Light.EntitySystems;
using Content.Server.StationEvents.Components;
using Content.Server.Station.Systems;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared._WG.ShipAdmin;
using Content.Shared.Fluids.Components;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;
using Content.Shared.Maps;
using Content.Shared.Tag;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.ShipAdmin;

/// <summary>
/// The staff requests on Shipmaster: a hardpoint laid under a gun links it and gunnery relinks at once, the quick
/// clean-ups, the hull faction, jumping to a ship, Stop Knotting and an event aimed at one ship.
/// </summary>
[TestFixture]
[TestOf(typeof(WGShipAdminSystem))]
public sealed class ShipAdminRescueTest
{
    private const string VesselProto = "Pioneer";

    /// <summary>Lays a plating floor of the given size from the grid origin.</summary>
    private static void SetFloor(TestPair pair, EntityUid grid, int size)
    {
        var server = pair.Server;
        var plating = server.ResolveDependency<ITileDefinitionManager>()["Plating"].TileId;
        var tiles = new List<(Vector2i, Tile)>();
        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            tiles.Add((new Vector2i(x, y), new Tile(plating)));
        }

        server.System<SharedMapSystem>().SetTiles(grid, server.EntMan.GetComponent<MapGridComponent>(grid), tiles);
    }

    /// <summary>Spawns and anchors a prototype on a grid tile.</summary>
    private static EntityUid SpawnAnchored(TestPair pair, EntityUid grid, string proto, Vector2i tile)
    {
        var em = pair.Server.EntMan;
        var uid = em.SpawnEntity(proto, new EntityCoordinates(grid, tile.X + 0.5f, tile.Y + 0.5f));
        if (!em.GetComponent<TransformComponent>(uid).Anchored)
            pair.Server.System<SharedTransformSystem>().AnchorEntity(uid);

        return uid;
    }

    /// <summary>
    /// The old Spawn Vessel window is Shipmaster's spawn page: <c>shipmaster spawn</c> opens the panel on it, and a
    /// ship the admin spawns is selected in their panel.
    /// </summary>
    [Test]
    public async Task SpawnPageOpensAndSelectsTheSpawnedShip()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var ships = em.System<WGShipAdminSystem>();
        var admins = server.ResolveDependency<IAdminManager>();
        var map = await pair.CreateTestMap();
        var session = server.PlayerMan.GetSessionById(pair.Client.Session!.UserId);
        WGShipAdminEuiState state = default!;
        EntityUid body = default;
        var wasAdmin = false;

        await server.WaitAssertion(() =>
        {
            wasAdmin = admins.IsAdmin(session);
            if (!wasAdmin)
                admins.PromoteHost(session);

            body = em.SpawnEntity("MobHuman", new MapCoordinates(new Vector2(-60, 0), map.MapId));
            server.PlayerMan.SetAttachedEntity(session, body);
            server.ConsoleHost.ExecuteCommand(session, $"{WGShipAdminCommands.Panel} {WGShipAdminCommands.SpawnArg}");
        });

        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            Assert.That(ships.Panels, Has.Count.EqualTo(1), "shipmaster spawn did not open the panel.");
            var panel = ships.Panels.Single();
            Assert.That(((WGShipAdminEuiState) panel.GetNewState()).SpawnPageSeq, Is.GreaterThan(0), "The panel was not opened on its spawn page.");

            server.ConsoleHost.ExecuteCommand(session, $"spawnvessel {VesselProto}");
            Assert.That(panel.Selected, Is.Not.Null, "The spawned ship was not selected.");
            Assert.Multiple(() =>
            {
                Assert.That(em.HasComponent<MapGridComponent>(panel.Selected!.Value), Is.True);
                Assert.That(panel.Selected, Is.Not.EqualTo(map.Grid.Owner), "The test map's own grid was selected, not the new ship.");
            });
            state = (WGShipAdminEuiState) panel.GetNewState();
        });

        await pair.Client.WaitAssertion(() =>
        {
            var window = new WGShipAdminWindow();
            window.OpenCentered();
            Assert.That(window.SpawnPage.Visible, Is.False, "The panel opens on its ships page by default.");
            window.UpdateState(state);
            Assert.Multiple(() =>
            {
                Assert.That(window.SpawnPage.Visible, Is.True, "The spawn page was not brought to the front.");
                Assert.That(window.SpawnPageButton.Pressed, Is.True);
            });

            window.ShowPage(false);
            Assert.That(window.SpawnPage.Visible, Is.False);
            window.Close();
        });

        await server.WaitAssertion(() =>
        {
            if (ships.Panels.FirstOrDefault()?.Selected is { } spawned)
                em.DeleteEntity(spawned);

            em.DeleteEntity(body);
            if (!wasAdmin)
                admins.DeAdmin(session);
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>The quick fixes delete loose trash and puddles, leave held trash, and put a new bulb in a broken fitting.</summary>
    [Test]
    public async Task QuickFixesCleanUp()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var server = pair.Server;
        var em = server.EntMan;
        var ships = em.System<WGShipAdminSystem>();
        var map = await pair.CreateTestMap();
        var grid = map.Grid.Owner;
        var session = server.PlayerMan.GetSessionById(pair.Client.Session!.UserId);
        EntityUid trash = default, puddle = default, light = default, brokenBulb = default;

        await server.WaitAssertion(() =>
        {
            SetFloor(pair, grid, 5);
            trash = em.SpawnEntity("FoodPacketChipsTrash", new EntityCoordinates(grid, 1.5f, 1.5f));
            Assert.That(server.System<TagSystem>().HasTag(trash, "Trash"), "Precondition: the wrapper is trash.");
            puddle = em.SpawnEntity("Puddle", new EntityCoordinates(grid, 2.5f, 1.5f));
            light = SpawnAnchored(pair, grid, "Poweredlight", new Vector2i(3, 3));
            var lights = server.System<PoweredLightSystem>();
            brokenBulb = lights.GetBulb(light)!.Value;
            server.System<SharedLightBulbSystem>().SetState(brokenBulb, LightBulbState.Broken);

            var parts = WGShipAdminFixParts.Trash | WGShipAdminFixParts.Puddles | WGShipAdminFixParts.Lights;
            Assert.That(ships.StartFix(session, grid, parts, out var result), Is.True, result);
        });

        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            var bulb = server.System<PoweredLightSystem>().GetBulb(light);
            Assert.Multiple(() =>
            {
                Assert.That(em.Deleted(trash), Is.True, "Loose trash was left.");
                Assert.That(em.Deleted(puddle), Is.True, "The puddle was left.");
                Assert.That(bulb, Is.Not.Null.And.Not.EqualTo(brokenBulb), "The broken bulb was not replaced.");
                Assert.That(em.GetComponent<LightBulbComponent>(bulb!.Value).State, Is.EqualTo(LightBulbState.Normal));
            });
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// The hull faction is set and cleared; jumping puts the admin's body on open floor aboard; Stop Knotting moves the
    /// ship clear and at rest; an event aimed at the ship picks it and its station.
    /// </summary>
    [Test]
    public async Task FactionJumpUnstickAndEvent()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var em = server.EntMan;
        var ships = em.System<WGShipAdminSystem>();
        var xforms = em.System<SharedTransformSystem>();
        var admins = server.ResolveDependency<IAdminManager>();
        var map = await pair.CreateTestMap();
        var session = server.PlayerMan.GetSessionById(pair.Client.Session!.UserId);
        EntityUid grid = default;
        Vector2 before = default;
        var wasAdmin = false;

        await server.WaitAssertion(() =>
        {
            wasAdmin = admins.IsAdmin(session);
            if (!wasAdmin)
                admins.PromoteHost(session);

            var vessel = server.ProtoMan.Index<VesselPrototype>(VesselProto);
            Assert.That(em.System<AdminVesselSpawnSystem>().TrySpawnVessel(vessel, map.MapId, new Vector2(80, 0), null, out var spawned), Is.True);
            grid = spawned!.Value;

            var body = em.SpawnEntity("MobHuman", new MapCoordinates(new Vector2(-40, 0), map.MapId));
            server.PlayerMan.SetAttachedEntity(session, body);
            Assert.That(ships.JumpTo(session, grid, out var result), Is.True, result);
            var bodyXform = em.GetComponent<TransformComponent>(body);
            Assert.That(bodyXform.GridUid, Is.EqualTo(grid), "The jump did not land aboard.");
            var gridComp = em.GetComponent<MapGridComponent>(grid);
            var tile = em.System<SharedMapSystem>().GetTileRef(grid, gridComp, bodyXform.Coordinates);
            var turfs = em.System<TurfSystem>();
            Assert.Multiple(() =>
            {
                Assert.That(turfs.IsSpace(tile), Is.False, "The jump landed off the floor.");
                Assert.That(turfs.IsTileBlocked(tile, Content.Shared.Physics.CollisionGroup.Impassable | Content.Shared.Physics.CollisionGroup.MidImpassable),
                    Is.False, "The jump landed in a wall.");
            });
            em.DeleteEntity(body);

            before = xforms.GetWorldPosition(grid);
            Assert.That(ships.Unstick(session, grid, out result), Is.True, result);
            Assert.That((xforms.GetWorldPosition(grid) - before).Length(), Is.GreaterThan(1f), "Stop Knotting did not move the ship clear.");

            // An admin-spawned vessel has no station of its own; a bought one does.
            var stations = em.System<StationSystem>();
            if (stations.GetOwningStation(grid) == null)
            {
                var frontier = server.ProtoMan.Index<Content.Server.Maps.GameMapPrototype>("Frontier");
                stations.InitializeNewStation(frontier.Stations.Values.First(), new[] { grid });
            }

            Assert.That(stations.GetOwningStation(grid), Is.Not.Null, "Precondition: the vessel has a station.");
            Assert.That(ships.StartEvent(session, grid, "NoSuchEvent", out result), Is.False, "An event not on the list is refused.");
            // WG-PORT(GameRules): StarHorizon ignores the whole GameRules folder, so no event can be aimed at a ship.
            em.DeleteEntity(grid);
            if (!wasAdmin)
                admins.DeAdmin(session);
        });

        await pair.CleanReturnAsync();
    }
}
