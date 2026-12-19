using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.Server._NF.Shipyard.Systems;
using Content.Server.Station.Systems;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared.Station.Components;
using Robust.Server.GameObjects;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._Horizon;

[TestFixture]
public sealed class ShipyardPurchaseTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: ShipyardPurchaseTestStation
  components:
  - type: StationData
";

    /// <summary>
    /// Buys every <see cref="VesselPrototype"/> through <see cref="ShipyardSystem.TryPurchaseShuttle"/>
    /// at a test station. Every shuttle that fails to be purchased is reported in the final error message.
    /// </summary>
    [Test]
    public async Task PurchaseAllShuttles()
    {
        // Не даём лог-хендлеру обрывать тест на первой же ошибке загрузки шаттла (Error/Warning):
        // ошибки покупки собираются по каждому шаттлу отдельно и выводятся одним итоговым отчётом.
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { FailureLogLevel = LogLevel.Fatal });
        var server = pair.Server;

        var entManager = server.ResolveDependency<IEntityManager>();
        var protoManager = server.ResolveDependency<IPrototypeManager>();
        var mapSystem = entManager.System<MapSystem>();
        var stationSystem = entManager.System<StationSystem>();
        var shipyard = entManager.System<ShipyardSystem>();

        var vessels = protoManager.EnumeratePrototypes<VesselPrototype>()
            .Where(v => !v.Abstract)
            .OrderBy(v => v.ID)
            .ToList();
        Assert.That(vessels, Is.Not.Empty, "Не найдено ни одного VesselPrototype.");

        var failures = new List<string>();
        var purchased = 0;

        await server.WaitPost(() =>
        {
            // Станция с одним гридом, к которому пристыковываются купленные шаттлы.
            mapSystem.CreateMap(out var mapId);
            var stationGrid = server.System<SharedMapSystem>().CreateGridEntity(mapId);
            mapSystem.SetTile(stationGrid, Vector2i.Zero, new Tile(1));
            var station = stationSystem.InitializeNewStation(
                new Content.Shared.Station.StationConfig
                {
                    StationPrototype = "ShipyardPurchaseTestStation",
                    StationComponentOverrides = new(),
                },
                new[] { stationGrid.Owner });

            foreach (var vessel in vessels)
            {
                try
                {
                    if (!shipyard.TryPurchaseShuttle(station, vessel.ShuttlePath, out var shuttle))
                    {
                        failures.Add($"{vessel.ID} ({vessel.ShuttlePath}): TryPurchaseShuttle вернул false.");
                        continue;
                    }

                    if (!entManager.EntityExists(shuttle) || !entManager.HasComponent<MapGridComponent>(shuttle))
                    {
                        failures.Add($"{vessel.ID} ({vessel.ShuttlePath}): купленный шаттл не существует или не является гридом.");
                        continue;
                    }

                    purchased++;
                }
                catch (Exception ex)
                {
                    failures.Add($"{vessel.ID} ({vessel.ShuttlePath}): исключение при покупке: {ex.Message}");
                }
            }
        });

        // Даём отработать FTL-стыковке и очереди удалений.
        await server.WaitRunTicks(5);

        Assert.That(failures, Is.Empty,
            $"Не удалось купить {failures.Count} из {vessels.Count} шаттлов (куплено: {purchased}):\n" +
            string.Join("\n", failures));

        await pair.CleanReturnAsync();
    }
}
