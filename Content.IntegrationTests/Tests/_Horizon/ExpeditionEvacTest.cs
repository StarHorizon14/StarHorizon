using System.Linq;
using System.Numerics;
using Content.Server._Horizon.ExpeditionEvac;
using Content.Server.Parallax;
using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Shared._Horizon.ExpeditionEvac;
using Content.Shared.Implants;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Content.Shared.Parallax.Biomes;
using Content.Shared.Salvage.Expeditions;
using Content.Shared.Shuttles.Components;
using Robust.Shared.Audio;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Эвакуация с экспедиции: сигнал импланта только на экспедиции и только в крите, шаттл садится рядом с пострадавшим мимо
/// данжа, не улетает без спасателя, возвращается туда, откуда вылетел, и поворачивает назад, если экспедиция пропала.
/// </summary>
[TestFixture]
public sealed class ExpeditionEvacTest
{
    [Test]
    public async Task ShuttleRescuesPatient()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { FailureLogLevel = LogLevel.Fatal, Connected = true, Dirty = true });
        var server = pair.Server;
        var entMan = server.EntMan;
        var timing = server.Resolve<IGameTiming>();
        var evac = server.System<ExpeditionEvacSystem>();
        var xforms = server.System<SharedTransformSystem>();
        var maps = server.System<SharedMapSystem>();
        var mobState = server.System<MobStateSystem>();
        var dungeon = new Box2(-6, -6, 6, 6);
        var origin = new Vector2(100, 100);

        EntityUid space = default, planet = default, shuttle = default, patient = default, implant = default, medic = default;
        MapId planetId = default;
        ExpeditionEvacShuttleComponent evacComp = default!;

        EntityUid MakePlanet(out MapId id)
        {
            var uid = maps.CreateMap(out id);
            var grid = entMan.EnsureComponent<MapGridComponent>(uid);
            var biome = entMan.AddComponent<BiomeComponent>(uid);
            var biomes = server.System<BiomeSystem>();
            biomes.SetTemplate(uid, biome, server.ProtoMan.Index<BiomeTemplatePrototype>("Grasslands"));
            biomes.SetSeed(uid, biome, 1234);
            var plating = new Tile(server.Resolve<ITileDefinitionManager>()["Plating"].TileId);
            for (var x = -6; x < 6; x++)
            for (var y = -6; y < 6; y++)
                maps.SetTile(uid, grid, new Vector2i(x, y), plating);

            var expedition = entMan.AddComponent<SalvageExpeditionComponent>(uid);
            expedition.SelectedSong = new ResolvedPathSpecifier("/Audio/Expedition/deadline.ogg");
            expedition.MissionParams = new SalvageMissionParams();
            expedition.EndTime = timing.CurTime + TimeSpan.FromHours(1);
            return uid;
        }

        await server.WaitAssertion(() =>
        {
            space = maps.CreateMap(out var spaceId);
            planet = MakePlanet(out planetId);

            Assert.That(server.System<MapLoaderSystem>().TryLoadGrid(spaceId, new ResPath("/Maps/_Horizon/_Fraction/TTI/TTI.yml"), out var loaded));
            shuttle = loaded!.Value.Owner;
            xforms.SetWorldPosition(shuttle, origin);
            entMan.EnsureComponent<ShuttleComponent>(shuttle);
            entMan.AddComponents(shuttle, server.ProtoMan.Index<Content.Shared._NF.Shipyard.Prototypes.VesselPrototype>("TraumaAV4C").AddComponents);
            evacComp = entMan.GetComponent<ExpeditionEvacShuttleComponent>(shuttle);

            var query = entMan.EntityQueryEnumerator<ExpeditionEvacConsoleComponent, TransformComponent>();
            Assert.That(query.MoveNext(out _, out var consoleXform), "на AV-4C стоит консоль");
            Assert.That(consoleXform!.GridUid, Is.EqualTo(shuttle));

            // Пострадавший лежит на базе, но ещё не на экспедиции.
            patient = entMan.SpawnEntity("MobHuman", new MapCoordinates(Vector2.Zero, spaceId));
            implant = server.System<SharedSubdermalImplantSystem>().AddImplant(patient, "TraumaTrackingImplant")!.Value;
            mobState.ChangeMobState(patient, MobState.Critical);
            Assert.That(evac.TryRespond(shuttle, implant, out _), Is.False, "вне экспедиции сигнала нет");

            xforms.SetMapCoordinates(patient, new MapCoordinates(Vector2.Zero, planetId));
            mobState.ChangeMobState(patient, MobState.Alive);
            Assert.That(evac.TryRespond(shuttle, implant, out _), Is.False, "здоровый не вызывает шаттл");
            mobState.ChangeMobState(patient, MobState.Critical);

            medic = entMan.SpawnEntity("MobHuman", new EntityCoordinates(shuttle, new Vector2(7.5f, 7.5f)));
            var minds = server.System<Content.Shared.Mind.SharedMindSystem>();
            minds.TransferTo(minds.CreateMind(null), medic);

            Assert.That(evac.TryRespond(shuttle, implant, out var reason), Is.True, reason);
            Assert.That(evac.BlocksEarlyFinish(planet));
        });

        await pair.RunSeconds(33f);
        await server.WaitAssertion(() =>
        {
            Assert.That(evacComp.State, Is.EqualTo(ExpeditionEvacShuttleState.OnSite));
            Assert.That(entMan.GetComponent<TransformComponent>(shuttle).MapUid, Is.EqualTo(planet));
            Assert.That(entMan.Deleted(patient), Is.False, "шаттл не раздавил пострадавшего");

            var grid = entMan.GetComponent<MapGridComponent>(shuttle);
            var box = xforms.GetWorldMatrix(shuttle).TransformBox(grid.LocalAABB);
            Assert.That(box.Intersects(dungeon), Is.False, "шаттл сел мимо данжа");
            Assert.That((box.Center - xforms.GetWorldPosition(patient)).Length(), Is.LessThan(evacComp.LandingRange + 1f));

            Assert.That(evac.TryDepart(shuttle, out _), Is.False, "двигатель остывает");
            entMan.RemoveComponent<FTLComponent>(shuttle);
            Assert.That(evac.BlocksEarlyFinish(planet), Is.False);

            // Спасатель вышел: без него не улетаем.
            Assert.That(evacComp.Crew, Does.Contain(medic));
            xforms.SetMapCoordinates(medic, new MapCoordinates(new Vector2(1, 1), planetId));
            Assert.That(evac.TryDepart(shuttle, out _), Is.False, "спасатель снаружи");

            var inside = new EntityCoordinates(shuttle, new Vector2(7.5f, 7.5f));
            xforms.SetCoordinates(medic, inside);
            xforms.SetCoordinates(patient, inside);
            Assert.That(evac.TryDepart(shuttle, out var reason), Is.True, reason);
        });

        await pair.RunSeconds(33f);
        await server.WaitAssertion(() =>
        {
            Assert.That(evacComp.State, Is.EqualTo(ExpeditionEvacShuttleState.Ready));
            Assert.That(entMan.GetComponent<TransformComponent>(shuttle).MapUid, Is.EqualTo(space));
            Assert.That(entMan.GetComponent<TransformComponent>(patient).GridUid, Is.EqualTo(shuttle), "пострадавший на борту");
            Assert.That((xforms.GetWorldPosition(shuttle) - origin).Length(), Is.LessThan(1f), "вернулся на место вылета");

            // Второй вылет: экспедиция пропадает, пока шаттл в пути.
            entMan.RemoveComponent<FTLComponent>(shuttle);
            planet = MakePlanet(out planetId);
            xforms.SetMapCoordinates(patient, new MapCoordinates(Vector2.Zero, planetId));
            mobState.ChangeMobState(patient, MobState.Critical);
            Assert.That(evac.TryRespond(shuttle, implant, out var reason), Is.True, reason);
        });

        await pair.RunSeconds(15f);
        await server.WaitPost(() => entMan.DeleteEntity(planet));
        await pair.RunSeconds(18f);
        await server.WaitAssertion(() =>
        {
            Assert.That(evacComp.State, Is.EqualTo(ExpeditionEvacShuttleState.Ready));
            Assert.That(entMan.GetComponent<TransformComponent>(shuttle).MapUid, Is.EqualTo(space), "шаттл повернул назад");
        });

        await pair.CleanReturnAsync();
    }
}
