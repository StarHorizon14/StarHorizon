using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.Server._Horizon.ExpeditionWaves;
using Content.Server.NPC;
using Content.Server.NPC.HTN;
using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Events;
using Content.Shared.Maps;
using Content.Shared.Mobs.Components;
using Content.Shared.NPC;
using Content.Shared.Salvage.Expeditions;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Волны экспедиции: первая через 3-5 минут после посадки, бюджет 30% от mobBudget мобами фракции, капсулы не
/// падают в 50 м от севшего шаттла, мобы не спят, гонятся за игроком и не ломают стены, застрявшие падают снова.
/// </summary>
[TestFixture]
public sealed class ExpeditionWavesTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: ExpeditionWavesTestPlayer
  components:
  - type: Eye
  - type: MobState
";

    [Test]
    public async Task WavesDropAndHunt()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { FailureLogLevel = LogLevel.Fatal, Connected = true, Dirty = true });
        var server = pair.Server;
        var entMan = server.EntMan;
        var timing = server.Resolve<IGameTiming>();
        var protoMan = server.Resolve<IPrototypeManager>();
        var factory = server.Resolve<IComponentFactory>();
        var waves = server.System<ExpeditionWavesSystem>();
        var xforms = server.System<SharedTransformSystem>();

        EntityUid map = default, player = default, shuttle = default;
        var shuttleCentre = new Vector2(0.5f, 0.5f);
        await server.WaitPost(() =>
        {
            var mapSystem = server.System<SharedMapSystem>();
            map = mapSystem.CreateMap(out var mapId);
            var grid = entMan.EnsureComponent<MapGridComponent>(map);
            var gravity = entMan.EnsureComponent<Content.Shared.Gravity.GravityComponent>(map);
            gravity.Enabled = true;
            entMan.Dirty(map, gravity);
            var plating = new Tile(server.Resolve<ITileDefinitionManager>()["Plating"].TileId);
            var tiles = new List<(Vector2i, Tile)>();
            for (var x = -80; x <= 80; x++)
            for (var y = -80; y <= 80; y++)
            {
                tiles.Add((new Vector2i(x, y), plating));
            }
            mapSystem.SetTiles(map, grid, tiles);

            // A landed shuttle with the player beside it.
            var shuttleGrid = server.System<SharedMapSystem>().CreateGridEntity(mapId);
            shuttle = shuttleGrid.Owner;
            mapSystem.SetTile(shuttleGrid, Vector2i.Zero, plating);
            entMan.EnsureComponent<ShuttleComponent>(shuttle);

            player = entMan.SpawnEntity("ExpeditionWavesTestPlayer", new EntityCoordinates(map, new Vector2(5, 0)));
            server.PlayerMan.SetAttachedEntity(server.PlayerMan.Sessions.First(), player, out _, true);

            var expedition = entMan.AddComponent<SalvageExpeditionComponent>(map);
            expedition.MissionParams = new SalvageMissionParams { Difficulty = "NFModerate", Seed = 1234 };
            expedition.EndTime = timing.CurTime + TimeSpan.FromHours(1);
        });

        // The shuttle lands: the first wave is 3-5 minutes off.
        await server.WaitPost(() =>
        {
            var ev = new FTLCompletedEvent(shuttle, map);
            entMan.EventBus.RaiseLocalEvent(shuttle, ref ev, true);
            var comp = entMan.GetComponent<ExpeditionWavesComponent>(map);
            var delay = comp.NextWave - timing.CurTime;
            Assert.That(delay, Is.InRange(TimeSpan.FromMinutes(3), TimeSpan.FromMinutes(5)));
            Assert.That(comp.IntervalMin, Is.EqualTo(TimeSpan.FromMinutes(5)));
            Assert.That(comp.IntervalMax, Is.EqualTo(TimeSpan.FromMinutes(8)));
        });

        // A wave is 30% of the mob budget, of real mobs only.
        await server.WaitPost(() =>
        {
            var budget = protoMan.Index<Content.Shared.Procedural.SalvageDifficultyPrototype>("NFModerate").MobBudget * 0.3f;
            for (var i = 0; i < 20; i++)
            {
                var mobs = waves.PickWaveMobs(new SalvageMissionParams { Difficulty = "NFModerate", Seed = i }, 0.3f);
                Assert.That(mobs, Is.Not.Empty);
                Assert.That(mobs.Count, Is.LessThanOrEqualTo((int) MathF.Ceiling(budget) * 3), "не больше бюджета");
                foreach (var mob in mobs)
                {
                    Assert.That(protoMan.Index(mob).TryGetComponent<MobStateComponent>(out _, factory), $"{mob} — моб");
                }
            }
        });

        // Pods never land within 50 m of the shuttle, even with the player next to it.
        await server.WaitPost(() =>
        {
            var comp = entMan.GetComponent<ExpeditionWavesComponent>(map);
            for (var i = 0; i < 30; i++)
            {
                var site = waves.FindDropSite(map, player, comp);
                Assert.That(site, Is.Not.Null);
                var pos = xforms.ToMapCoordinates(site!.Value).Position;
                Assert.That((pos - shuttleCentre).Length(), Is.GreaterThanOrEqualTo(50f));
            }
        });

        // Away from the shuttle pods land near the player.
        await server.WaitPost(() =>
        {
            xforms.SetCoordinates(player, new EntityCoordinates(map, new Vector2(-70, -70)));
            var comp = entMan.GetComponent<ExpeditionWavesComponent>(map);
            var site = waves.FindDropSite(map, player, comp);
            Assert.That(site, Is.Not.Null);
            var distance = (xforms.ToMapCoordinates(site!.Value).Position - new Vector2(-70, -70)).Length();
            Assert.That(distance, Is.InRange(comp.DropMinRange - 0.01f, comp.DropMaxRange + 0.01f));
        });

        var sent = 0;
        await server.WaitPost(() =>
        {
            var comp = entMan.GetComponent<ExpeditionWavesComponent>(map);
            sent = waves.SpawnWave((map, comp, entMan.GetComponent<SalvageExpeditionComponent>(map)));
        });
        Assert.That(sent, Is.GreaterThan(0));

        // Mark, fall, land, open.
        await pair.RunSeconds(8f);

        var waveMobs = new List<EntityUid>();
        await server.WaitPost(() =>
        {
            var query = entMan.EntityQueryEnumerator<ExpeditionWaveMobComponent>();
            while (query.MoveNext(out var uid, out var mob))
            {
                waveMobs.Add(uid);
                Assert.That(mob.Target, Is.EqualTo(player));
                if (entMan.TryGetComponent<HTNComponent>(uid, out var htn))
                {
                    Assert.That(entMan.HasComponent<ActiveNPCComponent>(uid), "моб волны не спит");
                    Assert.That(htn.Blackboard.TryGetValue<bool>(NPCBlackboard.NavSmash, out var smash, entMan) && !smash,
                        "моб волны не ломает стены");
                }
            }

            Assert.That(entMan.EntityQuery<ExpeditionWavePodComponent>().Count(), Is.Zero, "все капсулы открылись");
            Assert.That(entMan.HasComponent<Content.Shared._Horizon.ExpeditionWaves.ExpeditionWaveActiveComponent>(map), "волна идёт");
        });
        Assert.That(waveMobs, Is.Not.Empty);

        // Far from every player a wave mob stays awake.
        var far = waveMobs.First(entMan.HasComponent<HTNComponent>);
        var start = new Vector2(-70, -40);
        await server.WaitPost(() => xforms.SetCoordinates(far, new EntityCoordinates(map, start)));
        await pair.RunSeconds(2f);
        await server.WaitPost(() =>
        {
            Assert.That(entMan.HasComponent<ActiveNPCComponent>(far), "далеко от игрока моб волны не засыпает");
            var htn = entMan.GetComponent<HTNComponent>(far);
            Assert.That(htn.RootTask.Task, Is.EqualTo("HorizonExpeditionWaveChaseCompound"), "вне видимости моб бежит к игроку");
        });
        await pair.RunSeconds(4f);
        await server.WaitPost(() =>
        {
            var distance = (xforms.GetWorldPosition(far) - new Vector2(-70, -70)).Length();
            Assert.That(distance, Is.LessThan(20f), "моб приблизился к игроку");
        });

        // A mob that gets nowhere is taken away and dropped again near the player.
        EntProtoId proto = default;
        await server.WaitPost(() =>
        {
            var mob = entMan.GetComponent<ExpeditionWaveMobComponent>(far);
            proto = mob.Proto;
            mob.BestDistance = 0f;
            mob.StuckAt = timing.CurTime;
            mob.NextCheck = timing.CurTime;
        });
        await pair.RunTicksSync(5);
        await server.WaitPost(() =>
        {
            Assert.That(entMan.Deleted(far), "застрявший моб пропал");
            var pods = entMan.EntityQuery<ExpeditionWavePodComponent>().ToList();
            Assert.That(pods, Has.Count.EqualTo(1));
            Assert.That(pods[0].Cargo, Is.EqualTo(new List<EntProtoId> { proto }));
            Assert.That(pods[0].Target, Is.EqualTo(player));
        });

        await pair.CleanReturnAsync();
    }
}
