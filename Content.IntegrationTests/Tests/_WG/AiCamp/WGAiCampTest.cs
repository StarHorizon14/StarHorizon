#nullable enable
using System.Linq;
using Content.IntegrationTests.Tests.Interaction;
using Content.Server._Horizon.Planet;
using Content.Server._WG.AiCamp;
using Content.Server._WG.NpcCrew.Components;
using Content.Server.Shuttles.Components;
using Content.Shared.Mobs.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.AiCamp;

/// <summary>StarHorizon: the camp command puts living guards round the admin and removes nothing standing there.</summary>
public sealed class WGAiCampTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task CampIsSpawnedRoundThePlayerOnAPlanet()
    {
        await Server.WaitAssertion(() =>
        {
            var map = SEntMan.System<PlanetSystem>().SpawnPlanet("Grasslands");
            SEntMan.System<SharedTransformSystem>().SetCoordinates(SPlayer, new EntityCoordinates(map, 0.5f, 0.5f));
        });
        await RunTicks(30);
        await Server.WaitAssertion(() =>
        {
            Assert.That(SEntMan.System<WGAiCampSystem>().TrySpawnCamp(ServerSession, "WGAiCampPirates", out var spawned), Is.True);
            Assert.That(spawned, Is.GreaterThanOrEqualTo(4));
        });
        await RunTicks(300);
        await Server.WaitAssertion(() =>
        {
            var transforms = SEntMan.System<SharedTransformSystem>();
            var here = transforms.GetMapCoordinates(SPlayer);
            var guards = SEntMan.EntityQuery<WGCrewComponent, TransformComponent>(true)
                .Where(pair => pair.Item2.MapID == here.MapId)
                .Select(pair => pair.Item1.Owner)
                .ToList();
            Assert.That(guards, Has.Count.GreaterThanOrEqualTo(4));
            var mobs = SEntMan.System<MobStateSystem>();
            Assert.That(guards.All(guard => mobs.IsAlive(guard)), Is.True, "The guards must survive where they are put.");

            var ships = SEntMan.EntityQuery<ShuttleComponent, TransformComponent>(true)
                .Where(pair => pair.Item2.MapID == here.MapId)
                .Select(pair => pair.Item1.Owner)
                .ToList();
            Assert.That(ships, Has.Count.EqualTo(1), "A ship must be set down beside the camp.");
            Assert.That(SEntMan.EntityQuery<WGCrewComponent, TransformComponent>(true)
                .Count(pair => pair.Item2.GridUid == ships[0]), Is.GreaterThanOrEqualTo(2), "The deck must be guarded.");

            var names = SEntMan.EntityQuery<MetaDataComponent, TransformComponent>(true)
                .Where(pair => pair.Item2.MapID == here.MapId)
                .Select(pair => pair.Item1.EntityPrototype?.ID)
                .ToList();
            Assert.That(names.Count(id => id?.StartsWith("AU14PropTent") == true), Is.GreaterThanOrEqualTo(1));
        });
    }

    [Test]
    public async Task CampOnADeckKeepsWhatStandsThere()
    {
        EntityUid wall = default;
        await Server.WaitAssertion(() =>
        {
            var coordinates = SEntMan.GetComponent<TransformComponent>(SPlayer).Coordinates;
            wall = SEntMan.SpawnEntity("WallSolid", coordinates.Offset(new System.Numerics.Vector2(1f, 0f)));
            Assert.That(SEntMan.System<WGAiCampSystem>().TrySpawnCamp(ServerSession, "WGAiCampOutpost", out _), Is.True);
        });
        await RunTicks(5);
        await Server.WaitAssertion(() => Assert.That(SEntMan.EntityExists(wall), Is.True));
    }
}
