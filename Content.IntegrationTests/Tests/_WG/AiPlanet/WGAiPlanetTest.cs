#nullable enable
using System.Linq;
using Content.IntegrationTests.Tests.Interaction;
using Content.Server._WG.AiPlanet;
using Content.Server._WG.NpcCrew.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Parallax.Biomes;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.AiPlanet;

/// <summary>StarHorizon: the AI planet is created with the player on it and its camps manned and alive.</summary>
public sealed class WGAiPlanetTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task PlanetIsCreatedWithMannedCamps()
    {
        MapId map = default;
        await Server.WaitAssertion(() =>
        {
            Assert.That(SEntMan.System<WGAiPlanetSystem>().TryCreate(ServerSession, "Grasslands", out map), Is.True);
        });
        await RunTicks(300);
        await Server.WaitAssertion(() =>
        {
            var body = ServerSession.AttachedEntity!.Value;
            var transform = SEntMan.GetComponent<TransformComponent>(body);
            Assert.That(transform.MapID, Is.EqualTo(map), "The player must be moved to the planet.");
            Assert.That(SEntMan.HasComponent<BiomeComponent>(transform.MapUid!.Value), Is.True);
            var mobs = SEntMan.System<MobStateSystem>();
            Assert.That(mobs.IsAlive(body), Is.True, "The player must survive landing.");

            var guards = SEntMan.EntityQuery<WGCrewComponent, TransformComponent>(true)
                .Where(pair => pair.Item2.MapID == map)
                .Select(pair => pair.Item1.Owner)
                .ToList();
            Assert.That(guards, Has.Count.GreaterThanOrEqualTo(9), "Three camps hold at least nine guards.");
            Assert.That(guards.All(guard => mobs.IsAlive(guard)), Is.True, "The guards must survive where they are put.");
        });
    }
}
