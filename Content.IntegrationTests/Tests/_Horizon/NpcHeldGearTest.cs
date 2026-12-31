using System.Linq;
using Content.Shared.Hands.EntitySystems;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Hostile NPCs hold the weapon their gear puts in their hands, and it is gone with them when they are deleted.
/// </summary>
[TestFixture]
public sealed class NpcHeldGearTest
{
    [Test]
    [TestCase("MobPirateAbordajA")]
    [TestCase("MobSyndicateNavalMedicA")]
    [TestCase("MobRaiderDal")]
    public async Task HeldGearIsHeldAndGoesWithItsOwner(string proto)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;
        var map = await pair.CreateTestMap();
        EntityUid mob = default, held = default;

        await server.WaitPost(() => mob = entMan.SpawnEntity(proto, map.GridCoords));
        await server.WaitRunTicks(5);
        await server.WaitAssertion(() =>
        {
            held = entMan.System<SharedHandsSystem>().EnumerateHeld(mob).FirstOrDefault();
            Assert.That(held.Valid, Is.True, $"{proto} holds nothing.");
            entMan.DeleteEntity(mob);
        });
        await server.WaitRunTicks(5);
        await server.WaitAssertion(() => Assert.That(entMan.EntityExists(held), Is.False, "The weapon outlived its owner."));

        await pair.CleanReturnAsync();
    }
}
