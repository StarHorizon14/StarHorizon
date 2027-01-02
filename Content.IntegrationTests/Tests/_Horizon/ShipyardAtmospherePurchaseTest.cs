#nullable enable
using Content.Server._NF.Shipyard.Systems;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Shuttles.Components;
using Content.Server.Station.Systems;
using Content.Shared._Lua.Shipyard.Events;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared.Atmos;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Атмосфера, выбранная в консоли верфи, должна доходить до купленного шаттла - и при обычной стыковке,
/// и при стыковке к порту, выбранному на радаре консоли.
/// </summary>
[TestFixture]
[TestOf(typeof(ShipyardSystem))]
public sealed class ShipyardAtmospherePurchaseTest
{
    private const string Vessel = "Akupara";
    private const string Atmosphere = "PureNitrogen";

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: ShipyardAtmosphereTestStation
  components:
  - type: StationData
";

    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task SelectedAtmosphereFillsShuttle(bool selectPort)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;
        var protoMan = server.ResolveDependency<IPrototypeManager>();
        var maps = entMan.System<SharedMapSystem>();
        var atmos = entMan.System<AtmosphereSystem>();
        var shipyard = entMan.System<ShipyardSystem>();

        EntityUid station = default, console = default, port = default;
        await server.WaitPost(() =>
        {
            maps.CreateMap(out var mapId);
            var stationGrid = maps.CreateGridEntity(mapId);
            maps.SetTile(stationGrid, Vector2i.Zero, new Tile(1));
            station = entMan.System<StationSystem>().InitializeNewStation(
                new Content.Shared.Station.StationConfig
                {
                    StationPrototype = "ShipyardAtmosphereTestStation",
                    StationComponentOverrides = new(),
                },
                new[] { stationGrid.Owner });
            console = entMan.SpawnEntity("ComputerShipyard", new EntityCoordinates(stationGrid, 0.5f, 0.5f));

            // Порт на гриде вне станции: запасной путь к нему пристыковаться не может.
            maps.CreateMap(out var portMap);
            var portGrid = maps.CreateGridEntity(portMap);
            maps.SetTile(portGrid, Vector2i.Zero, new Tile(1));
            port = entMan.SpawnEntity("AirlockShuttle", new EntityCoordinates(portGrid, 0.5f, 0.5f));
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            if (selectPort)
                entMan.EventBus.RaiseLocalEvent(console, new SelectDockPortMessage(entMan.GetNetEntity(port)));

            var path = protoMan.Index<VesselPrototype>(Vessel).ShuttlePath;
            var prototype = protoMan.Index<ShuttleAtmospherePrototype>(Atmosphere);
            Assert.That(shipyard.TryPurchaseShuttleToDock(console, station, path, out var shuttle, prototype), Is.True);
            Assert.That(entMan.GetComponent<DockingComponent>(port).Docked, Is.EqualTo(selectPort),
                "Шаттл пристыкован не тем путём, который проверяется.");

            var grid = entMan.GetComponent<MapGridComponent>(shuttle!.Value);
            var nitrogen = 0;
            var oxygen = 0;
            foreach (var tile in maps.GetAllTiles(shuttle.Value, grid))
            {
                if (atmos.GetTileMixture(shuttle.Value, null, tile.GridIndices) is not { } mix)
                    continue;
                if (mix.GetMoles(Gas.Oxygen) > 1f)
                    oxygen++;
                else if (mix.GetMoles(Gas.Nitrogen) > 100f)
                    nitrogen++;
            }

            Assert.That(nitrogen, Is.GreaterThan(0), "На шаттле нет выбранной атмосферы.");
            Assert.That(oxygen, Is.Zero, "На шаттле осталась стандартная атмосфера.");
        });

        await pair.CleanReturnAsync();
    }
}
