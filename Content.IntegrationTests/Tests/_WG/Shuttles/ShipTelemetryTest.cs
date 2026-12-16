using System.Collections.Generic;
using System.Linq;
using Content.Client._WG.CombatConsole;
using Content.Client._WG.Shuttles.UI;
using Content.Shared._WG.Shuttles;
using Robust.Client.UserInterface;

namespace Content.IntegrationTests.Tests._WG.Shuttles;

[TestFixture]
public sealed class ShipTelemetryTest
{
    /// <summary>StarHorizon: the hull gauges once stayed on "no signal" with the server's sweep already in.</summary>
    [Test]
    public async Task HullGaugesShowTheServerSweep()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        await pair.Client.WaitAssertion(() =>
        {
            var screen = new ShipScreen();
            screen.WgRefitInstruments();
            var gauges = Descendants(screen).OfType<WGGlassGauge>().ToList();
            Assert.That(gauges, Has.Count.EqualTo(6));
            Assert.That(gauges.Select(g => g.Reading.Value), Is.All.Null);

            screen.UpdateStatus(new ShipStatusMessage(null, new List<ShipTileStatus>(), new ShipStatusSummary
            {
                WorstIntegrity = 0.4f,
                DamagedTiles = 3,
                FireTiles = 2,
                VentedTiles = 1,
                UnpoweredTiles = 4,
            }));
            // Hull area is counted from the grid, not sent by the server.
            var sent = gauges.Where(g => g.Reading.Value != null).Select(g => g.Reading.Value!.Value).ToList();
            Assert.That(sent, Is.EqualTo(new[] { 40d, 3d, 2d, 1d, 4d }).Within(0.001));

            screen.ClearStatus();
            Assert.That(gauges.Select(g => g.Reading.Value), Is.All.Null);
        });
        await pair.CleanReturnAsync();
    }

    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (var child in root.Children)
        {
            yield return child;
            foreach (var inner in Descendants(child))
            {
                yield return inner;
            }
        }
    }
}
