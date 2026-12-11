#nullable enable
using System.Linq;
using Content.IntegrationTests.Tests.Interaction;
using Content.Server._WG.Encounters.Components;
using Content.Server._WG.TestRange;
using Content.Shared._Mono.FireControl;
using Content.Shared._WG.Cockpit;
using Content.Shared.Buckle.Components;
using Content.Shared.Mobs.Systems;
using Content.Server.Shuttles.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.TestRange;

/// <summary>StarHorizon: the AI test range builds, holds what it promises, and spawns each of its enemies.</summary>
public sealed class WGTestRangeTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task RangeBuildsAndSpawnsItsEnemies()
    {
        MapId map = default;
        EntityUid body = default;
        await Server.WaitAssertion(() =>
        {
            var range = SEntMan.System<WGTestRangeSystem>();
            Assert.That(range.TryBuild(ServerSession, out map), Is.True);
            body = ServerSession.AttachedEntity!.Value;
        });
        await RunTicks(60);
        await Server.WaitAssertion(() =>
        {
            var transform = SEntMan.GetComponent<TransformComponent>(body);
            Assert.That(transform.MapID, Is.EqualTo(map), "The player must be moved to the range.");
            Assert.That(transform.GridUid, Is.Not.Null, "The player must stand on the ship.");
            var ship = transform.GridUid!.Value;
            Assert.That(OnGrid<ShuttleConsoleComponent>(ship), Is.GreaterThan(0), "The ship needs a helm.");
            Assert.That(OnGrid<FireControlConsoleComponent>(ship), Is.GreaterThan(0), "The ship needs a gunnery console.");
            Assert.That(OnGrid<WGCockpitSeatComponent>(ship), Is.GreaterThan(0), "The cockpit needs a seat.");
            Assert.That(SEntMan.System<MobStateSystem>().IsAlive(body), Is.True, "The range must be breathable.");

            var range = SEntMan.System<WGTestRangeSystem>();
            Assert.That(range.TrySpawnShip(ServerSession, "WGEncounterTestDabber"), Is.True);
            Assert.That(range.TrySpawnShip(ServerSession, "WGEncounterTestBoarder"), Is.True);
            Assert.That(range.TrySpawnVehicle(ServerSession), Is.True);
        });
        await RunTicks(300);
        await Server.WaitAssertion(() =>
        {
            Assert.That(SEntMan.EntityQuery<WGEncounterComponent>().Count(), Is.EqualTo(2));
        });
    }

    private int OnGrid<T>(EntityUid grid) where T : IComponent
    {
        var count = 0;
        var query = SEntMan.AllEntityQueryEnumerator<T, TransformComponent>();
        while (query.MoveNext(out _, out _, out var xform))
        {
            if (xform.GridUid == grid)
                count++;
        }

        return count;
    }
}
