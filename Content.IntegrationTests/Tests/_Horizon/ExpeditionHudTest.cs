using System.Linq;
using System.Numerics;
using Content.Client._Horizon.ExpeditionHud;
using Content.Server._NF.Salvage.Expeditions.Structure;
using Content.Server.Salvage.Expeditions;
using Content.Server.Station.Systems;
using Content.Shared._Horizon.ExpeditionHud;
using Content.Shared.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Shared.Station.Components;
using Robust.Shared.Audio;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Maths;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Интерфейс экспедиции: виден только на карте экспедиции, показывает задачи и прогресс, время до возвращения, потом
/// до вылета, компас на комплекс, потом на свой шаттл, и «на борту».
/// </summary>
[TestFixture]
public sealed class ExpeditionHudTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: ExpeditionHudTestPlayer
  components:
  - type: Eye
  - type: MobState
";

    [Test]
    public async Task HudShowsObjectivesAndReturn()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { FailureLogLevel = LogLevel.Fatal, Connected = true, Dirty = true });
        var server = pair.Server;
        var client = pair.Client;
        var map = await pair.CreateTestMap();
        var timing = server.Resolve<IGameTiming>();
        var hudSystem = client.System<ExpeditionHudSystem>();
        var dungeon = new Vector2(50, 0);

        EntityUid player = default, shuttle = default;
        SalvageExpeditionComponent expedition = default!;
        SalvageDestructionExpeditionComponent destruction = default!;
        await server.WaitPost(() =>
        {
            player = server.EntMan.SpawnEntity("ExpeditionHudTestPlayer", map.GridCoords);
            server.PlayerMan.SetAttachedEntity(server.PlayerMan.Sessions.First(), player, out _, true);
        });
        await pair.RunSeconds(1f);
        Assert.That(hudSystem.TryGetView(out _), Is.False, "не экспедиция: интерфейса нет");

        await server.WaitPost(() =>
        {
            // Шаттл экспедиции: грид корабля-станции на той же карте.
            var mapSystem = server.System<SharedMapSystem>();
            var grid = server.System<Robust.Shared.GameObjects.SharedMapSystem>().CreateGridEntity(map.MapId);
            shuttle = grid.Owner;
            server.System<SharedTransformSystem>().SetWorldPosition(shuttle, new Vector2(0, -30));
            mapSystem.SetTile(grid, Vector2i.Zero, map.Tile.Tile);
            server.EntMan.EnsureComponent<ShuttleComponent>(shuttle);
            var station = server.EntMan.SpawnEntity(null, MapCoordinates.Nullspace);
            server.EntMan.AddComponent<StationDataComponent>(station);
            server.System<StationSystem>().AddGridToStation(station, shuttle);

            expedition = server.EntMan.AddComponent<SalvageExpeditionComponent>(map.MapUid);
            expedition.SelectedSong = new ResolvedPathSpecifier("/Audio/Expedition/deadline.ogg");
            expedition.MissionParams = new SalvageMissionParams();
            expedition.EndTime = timing.CurTime + TimeSpan.FromHours(1);
            expedition.DungeonLocation = dungeon;
            expedition.Station = station;

            destruction = server.EntMan.AddComponent<SalvageDestructionExpeditionComponent>(map.MapUid);
            var structures = destruction.Structures;
            structures.Add(server.EntMan.SpawnEntity(null, new MapCoordinates(dungeon, map.MapId)));
            structures.Add(server.EntMan.SpawnEntity(null, new MapCoordinates(dungeon, map.MapId)));
        });
        await pair.RunSeconds(1.5f);

        Vector2 playerPos = default;
        await client.WaitAssertion(() =>
        {
            playerPos = client.System<SharedTransformSystem>().GetWorldPosition(client.EntMan.GetEntity(server.EntMan.GetNetEntity(player)));
            Assert.That(hudSystem.TryGetView(out var view));
            Assert.That(view.Phase, Is.EqualTo(ExpeditionHudPhase.Countdown));
            Assert.That(view.Timer.TotalMinutes, Is.InRange(54, 55), "до возвращения: час минус 5 минут");
            Assert.That(view.Objectives, Has.Count.EqualTo(1));
            Assert.That(view.Objectives[0].Text, Does.EndWith("0/2"));
            Assert.That(view.CompassKind, Is.EqualTo(ExpeditionCompassTarget.Dungeon));
            Assert.That((view.ToCompassTarget!.Value - (dungeon - playerPos)).Length(), Is.LessThan(0.5f));
        });

        // Одна цель уничтожена: прогресс растёт, всего по-прежнему две.
        await server.WaitPost(() => server.EntMan.DeleteEntity(destruction.Structures[0]));
        await pair.RunSeconds(1.5f);
        await client.WaitAssertion(() =>
        {
            Assert.That(hudSystem.TryGetView(out var view));
            Assert.That(view.Objectives[0].Text, Does.EndWith("1/2"));
            Assert.That(view.Objectives[0].Finished, Is.False);
        });

        // Пора возвращаться: время до вылета, компас на шаттл.
        await server.WaitPost(() => expedition.EndTime = timing.CurTime + TimeSpan.FromSeconds(150));
        await pair.RunSeconds(1.5f);
        Vector2 shuttleCenter = default;
        await server.WaitPost(() =>
        {
            var grid = server.EntMan.GetComponent<MapGridComponent>(shuttle);
            shuttleCenter = Vector2.Transform(grid.LocalAABB.Center, server.System<SharedTransformSystem>().GetWorldMatrix(shuttle));
        });
        await client.WaitAssertion(() =>
        {
            Assert.That(hudSystem.TryGetView(out var view));
            Assert.That(view.Phase, Is.EqualTo(ExpeditionHudPhase.Return));
            Assert.That(view.Timer.TotalSeconds, Is.InRange(140, 150));
            Assert.That(view.CompassKind, Is.EqualTo(ExpeditionCompassTarget.Shuttle));
            Assert.That((view.ToCompassTarget!.Value - (shuttleCenter - playerPos)).Length(), Is.LessThan(0.5f));
        });

        // Игрок на борту.
        await server.WaitPost(() => server.System<SharedTransformSystem>().SetCoordinates(player, new EntityCoordinates(shuttle, new Vector2(0.5f, 0.5f))));
        await pair.RunSeconds(1f);
        await client.WaitAssertion(() =>
        {
            Assert.That(hudSystem.TryGetView(out var view));
            Assert.That(view.Phase, Is.EqualTo(ExpeditionHudPhase.Aboard));
            Assert.That(view.ToCompassTarget, Is.Null);
        });

        await pair.CleanReturnAsync();
    }
}
