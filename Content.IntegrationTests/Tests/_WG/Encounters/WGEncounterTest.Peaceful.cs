#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.Server._WG.Encounters.Components;
using Content.Server._WG.Encounters.Systems;
using Content.Server._WG.NpcCrew.Components;
using Content.Shared._WG.Encounters;
using Content.Shared._WG.NpcCrew;
using Content.Shared.Storage.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.Encounters;

public sealed partial class WGEncounterTest
{
    /// <summary>
    /// The traders, freighters and stranded ships moved onto StarHorizon hulls: on each hull they can fly, the crew
    /// comes aboard, a trader has its merchant and a hauler its full load.
    /// </summary>
    [TestCase("WGEncounterFreightSmall")]
    [TestCase("WGEncounterFreightMedium")]
    [TestCase("WGEncounterFreightLarge")]
    [TestCase("WGEncounterStrandedSmall")]
    [TestCase("WGEncounterStrandedMedium")]
    [TestCase("WGEncounterStrandedLarge")]
    [TestCase("WGEncounterWanderingTrader")]
    [TestCase("WGEncounterSurplusTrader")]
    [TestCase("WGEncounterCuriosTrader")]
    [TestCase("WGEncounterMedicTrader")]
    [TestCase("WGEncounterShipwrightTrader")]
    [TestCase("WGEncounterFenceTrader")]
    public async Task PeacefulEncounterWorksOnItsHulls(string id)
    {
        var protos = Server.ResolveDependency<IPrototypeManager>();
        var proto = protos.Index<WGEncounterPrototype>(id);
        var ship = proto.Ships.Single();
        var hulls = ship.Vessel is { } single ? new[] { single }.ToList() : ship.Vessels.ToList();
        Assert.That(proto.Start, Is.EqualTo(WGEncounterStart.Manual), "Only an admin starts it.");

        // The hull is picked at random: spawn until each one has been flown.
        var flown = new HashSet<string>();
        for (var attempt = 0; attempt < 16 && flown.Count < hulls.Count; attempt++)
        {
            EntityUid encounter = default;
            var at = new Vector2(20000 + attempt * 3000, -20000);
            await Server.WaitAssertion(() =>
                Assert.That(Server.System<WGEncounterSystem>().TrySpawn(proto, new MapCoordinates(at, MapData.MapId), out encounter), Is.True));

            await WaitUntilServer(() => SEntMan.GetComponent<WGEncounterComponent>(encounter).Ships[ship.Key] is { Building: false, Virtual: false }, 900);
            await RunTicks(60);
            await Server.WaitAssertion(() =>
            {
                var state = SEntMan.GetComponent<WGEncounterComponent>(encounter).Ships[ship.Key];
                var hull = state.Vessel?.Id ?? string.Empty;
                flown.Add(hull);

                var aboard = new List<EntityUid>();
                var query = SEntMan.AllEntityQueryEnumerator<MetaDataComponent, TransformComponent>();
                while (query.MoveNext(out var uid, out _, out var xform))
                {
                    if (xform.GridUid == state.Grid)
                        aboard.Add(uid);
                }

                var crew = aboard.Count(SEntMan.HasComponent<WGCrewComponent>);
                Assert.That(crew, Is.GreaterThanOrEqualTo(1 + ship.Guards), $"{hull}: crew aboard.");

                var names = aboard.Select(uid => SEntMan.GetComponent<MetaDataComponent>(uid).EntityPrototype?.ID).ToList();
                foreach (var passenger in ship.Passengers)
                {
                    Assert.That(names, Does.Contain(passenger.Id), $"{hull}: the merchant is aboard.");
                }

                if (ship.Cargo > 0)
                {
                    var crates = proto.Manifests
                        .SelectMany(manifest => protos.Index(manifest).Crates)
                        .Select(crate => crate.Id)
                        .ToHashSet();
                    var loaded = names.Count(name => name != null && crates.Contains(name));
                    TestContext.Out.WriteLine($"{id} on {hull}: crew {crew}, cargo {loaded} of {ship.Cargo}");
                    Assert.That(loaded, Is.GreaterThanOrEqualTo(ship.Cargo), $"{hull}: the hold takes the whole load.");
                }
                else
                {
                    TestContext.Out.WriteLine($"{id} on {hull}: crew {crew}");
                }

                Server.System<WGEncounterSystem>().End(encounter);
            });
            await RunTicks(10);
        }

        Assert.That(flown, Is.EquivalentTo(hulls.Select(hull => hull.Id)), "Every hull was tried.");
    }

    /// <summary>
    /// Everything a hauler can carry can be spawned. Lots are picked at random, and a prototype this fork has turned
    /// abstract passes the linter, so the whole of every crate is read.
    /// </summary>
    [Test]
    public async Task HaulerCargoCanAllBeSpawned()
    {
        var protos = Server.ResolveDependency<IPrototypeManager>();
        var factory = Server.ResolveDependency<IComponentFactory>();
        await Server.WaitAssertion(() =>
        {
            var open = new Stack<string>(protos.EnumeratePrototypes<WGEncounterManifestPrototype>()
                .SelectMany(manifest => manifest.Crates.Concat(manifest.Materials))
                .Select(id => id.Id));
            var seen = new HashSet<string>();
            var missing = new List<string>();
            while (open.TryPop(out var id))
            {
                if (!seen.Add(id))
                    continue;

                if (!protos.TryIndex<EntityPrototype>(id, out var entity))
                {
                    missing.Add(id);
                    continue;
                }

                if (!entity.TryGetComponent<StorageFillComponent>(out var fill, factory))
                    continue;

                foreach (var entry in fill.Contents)
                {
                    if (entry.PrototypeId is { } inside)
                        open.Push(inside);
                }
            }

            Assert.That(seen, Has.Count.GreaterThan(50), "The manifests carry something.");
            Assert.That(missing, Is.Empty, "Cargo that cannot be spawned.");
        });
    }
}
