#nullable enable
using System.Collections.Generic;
using System.Numerics;
using Content.Server._WG.Encounters.Components;
using Content.Server._WG.Encounters.Systems;
using Content.Server._WG.NpcCrew.Components;
using Content.Shared._WG.Encounters;
using Robust.Shared.Configuration;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.Encounters;

/// <summary>StarHorizon: both test AI shuttles load, take their crew aboard and run for a while without errors.</summary>
[TestFixture]
public sealed class WGTestShuttleTest
{
    [TestCase("WGEncounterTestDabber", "test", 2)]
    [TestCase("WGEncounterTestBoarder", "boarder", 7)]
    public async Task TestShuttleSpawnsWithItsCrew(string id, string key, int atLeast)
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var em = server.EntMan;
        EntityUid ship = default;

        await server.WaitPost(() => server.ResolveDependency<IConfigurationManager>().SetCVar("wg.encounters.simulate", false));
        await server.WaitAssertion(() =>
        {
            var prototype = server.ResolveDependency<IPrototypeManager>().Index<WGEncounterPrototype>(id);
            Assert.That(server.System<WGEncounterSystem>().TrySpawn(prototype,
                new MapCoordinates(new Vector2(2000, 2000), map.MapId), out var encounter, pinned: true), Is.True);
            ship = em.GetComponent<WGEncounterComponent>(encounter).Ships[key].Grid;
        });

        await pair.RunTicksSync(300);

        await server.WaitAssertion(() =>
        {
            var roles = new List<string>();
            var crew = em.EntityQueryEnumerator<WGCrewComponent, TransformComponent>();
            while (crew.MoveNext(out _, out var member, out var xform))
            {
                if (xform.GridUid == ship)
                    roles.Add(member.Role.ToString()!);
            }

            TestContext.Out.WriteLine($"{id}: {string.Join(", ", roles)}");
            Assert.That(roles, Has.Count.GreaterThanOrEqualTo(atLeast), string.Join(", ", roles));
        });

        await pair.CleanReturnAsync();
    }
}
