#nullable enable
using Content.Server._WG.Dormancy;
using Content.Shared.Parallax.Biomes;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.Dormancy;

/// <summary>StarHorizon: NPCs on a map with a biome sleep while no player is near; everywhere else they always run.</summary>
[TestFixture]
[TestOf(typeof(WGDormancySystem))]
public sealed class DormancyTest
{
    [Test]
    public async Task OnlyBiomeMapsSleepAndOnlyFarFromPlayers()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var dormancy = server.System<WGDormancySystem>();
        EntityUid near = default, far = default;

        await server.WaitPost(() =>
        {
            var player = server.EntMan.SpawnEntity("MobHuman", map.GridCoords);
            server.PlayerMan.SetAttachedEntity(pair.Player!, player);
            near = server.EntMan.SpawnEntity("MobHuman", map.GridCoords);
            far = server.EntMan.SpawnEntity("MobHuman", new EntityCoordinates(map.MapUid, 500f, 500f));
        });
        await pair.RunSeconds(1);

        await server.WaitAssertion(() =>
        {
            Assert.That(dormancy.BodySleeps(far), Is.False, "Off a planet everything runs.");
            server.EntMan.EnsureComponent<BiomeComponent>(map.MapUid);
            dormancy.Invalidate();
        });
        await pair.RunSeconds(1);

        await server.WaitAssertion(() =>
        {
            Assert.That(dormancy.IsActive(near), Is.True);
            Assert.That(dormancy.BodySleeps(near), Is.False, "Beside a player it runs.");
            Assert.That(dormancy.IsActive(far), Is.False);
            Assert.That(dormancy.BodySleeps(far), Is.True, "Far from everyone it sleeps.");
        });

        await pair.CleanReturnAsync();
    }
}
