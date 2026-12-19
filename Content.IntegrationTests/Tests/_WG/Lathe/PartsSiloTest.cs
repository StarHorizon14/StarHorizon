using Content.Server._WG.Lathe;
using Content.Shared._WG.Lathe;
using Robust.Shared.GameObjects;
using Robust.Shared.Localization;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._WG.Lathe;

[TestFixture]
public sealed class PartsSiloTest
{
    /// <summary>StarHorizon: without lathe recipes to read, the silo takes what the cranes list and nothing else.</summary>
    [Test]
    public async Task SiloTakesWhatTheCranesList()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        await server.WaitAssertion(() =>
        {
            var silos = server.System<FabricationSiloSystem>();
            Assert.That(silos.IsAcceptedPart("MatterBinStockPart"), Is.True);
            Assert.That(silos.IsAcceptedPart("WGMobileDrydockCraneMachineCircuitboard"), Is.True);
            Assert.That(silos.IsAcceptedPart("Crowbar"), Is.False);

            var map = server.System<SharedMapSystem>();
            map.CreateMap(out var mapId);
            var silo = server.EntMan.SpawnEntity("WGMachinePartsSilo", new Robust.Shared.Map.MapCoordinates(default, mapId));
            Assert.That(server.EntMan.GetComponent<FabricationSiloComponent>(silo).Parts, Is.Not.Null);
        });
        await pair.CleanReturnAsync();
    }

    /// <summary>StarHorizon: only an announcement's title is bold; its text is not.</summary>
    [Test]
    public async Task AnnouncementTextIsNotBold()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        await server.WaitAssertion(() =>
        {
            var loc = server.ResolveDependency<ILocalizationManager>();
            var markup = loc.GetString("chat-manager-sender-announcement-wrap-message",
                ("sender", "Sender"), ("message", "Body"));
            var depth = 0;
            var found = false;
            foreach (var node in FormattedMessage.FromMarkupOrThrow(markup).Nodes)
            {
                if (node.Name == "bold")
                    depth += node.Closing ? -1 : 1;
                if (node.Name == null && node.Value.StringValue?.Contains("Body") == true)
                {
                    found = true;
                    Assert.That(depth, Is.Zero, markup);
                }
            }

            Assert.That(found, Is.True, markup);
        });
        await pair.CleanReturnAsync();
    }
}
