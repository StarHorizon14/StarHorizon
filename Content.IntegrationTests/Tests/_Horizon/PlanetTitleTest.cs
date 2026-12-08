using System.Linq;
using Content.Client._Horizon.PlanetTitle;
using Content.Server.Salvage.Expeditions;
using Content.Shared.Salvage.Expeditions;
using Robust.Shared.Audio;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>Когда игрок попадает на карту экспедиции, на экране пишется название планеты.</summary>
[TestFixture]
public sealed class PlanetTitleTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: PlanetTitleTestMob
  components:
  - type: Eye
";

    [Test]
    public async Task TitleShownOnArrival()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true, FailureLogLevel = LogLevel.Fatal });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var title = pair.Client.System<PlanetTitleSystem>();

        EntityUid mob = default, planet = default;
        await server.WaitPost(() =>
        {
            mob = server.EntMan.SpawnEntity("PlanetTitleTestMob", map.GridCoords);
            server.PlayerMan.SetAttachedEntity(server.PlayerMan.Sessions.First(), mob, out _, true);

            planet = server.System<SharedMapSystem>().CreateMap(out _);
            var expedition = server.EntMan.AddComponent<SalvageExpeditionComponent>(planet);
            expedition.SelectedSong = new ResolvedPathSpecifier("/Audio/Expedition/deadline.ogg");
            expedition.MissionParams = new SalvageMissionParams();
            expedition.EndTime = server.Resolve<IGameTiming>().CurTime + TimeSpan.FromHours(1);
            server.System<MetaDataSystem>().SetEntityName(planet, "Тестовая-7");
        });
        await pair.RunSeconds(1f);
        Assert.That(title.CurrentTitle, Is.Null, "не на экспедиции: названия нет");

        await server.WaitPost(() => server.System<SharedTransformSystem>().SetCoordinates(mob, new EntityCoordinates(planet, default)));
        await pair.RunSeconds(1f);
        Assert.That(title.CurrentTitle, Is.EqualTo("ТЕСТОВАЯ-7"));

        await pair.CleanReturnAsync();
    }
}
