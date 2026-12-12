#nullable enable
using System.Collections.Generic;
using System.Numerics;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server.NPC.HTN;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Systems;
using Content.Shared._WG.NpcCrew;
using Content.Shared.Damage;
using Content.Shared.Repairable;
using Content.Shared.Shuttles.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

/// <summary>Every task of the crew setup window, queued the way the window queues it and flown or walked to its end.</summary>
public sealed partial class WGCrewTest
{
    private const string QueueGroup = "navigation";

    /// <summary>Flying tasks: the queue must finish and the ship must end up where the task puts it.</summary>
    [TestCase(WGCrewObjectiveKind.Hold, 10f, 20f)]
    [TestCase(WGCrewObjectiveKind.GoTo, 20f, 0f)]
    [TestCase(WGCrewObjectiveKind.Loiter, 100f, 90f)]
    [TestCase(WGCrewObjectiveKind.Circle, 150f, 60f)]
    [TestCase(WGCrewObjectiveKind.Follow, 60f, 90f)]
    [TestCase(WGCrewObjectiveKind.Escort, 1f, 90f)]
    [TestCase(WGCrewObjectiveKind.Attack, 100f, 90f)]
    [TestCase(WGCrewObjectiveKind.Retreat, 40f, 0f)]
    public async Task QueuedFlightObjectiveCompletes(WGCrewObjectiveKind kind, float range, float duration)
    {
        var target = await CreateDeck(new Vector2(1000, 1000), 9, true);
        var ship = await PoweredNavigationShip(new Vector2(1200, 1004));
        var start = Vector2.Zero;
        await Server.WaitAssertion(() =>
        {
            start = Server.System<SharedTransformSystem>().GetWorldPosition(ship.Grid);
            var objective = new WGCrewObjective { Kind = kind, Range = range, Duration = duration };
            if (kind == WGCrewObjectiveKind.GoTo)
                objective.Position = start + new Vector2(150, 0);
            else if (kind != WGCrewObjectiveKind.Hold)
                objective.Target = SEntMan.GetNetEntity(target);
            Assert.That(Server.System<WGCrewObjectiveSystem>()
                .SetQueue(ship.Grid, QueueGroup, new List<WGCrewObjective> { objective }), Is.True, "The order is accepted.");
        });

        await WaitForQueue(ship.Grid, QueueGroup, 9000, () => DescribePilot(ship.Pilot, ship.Helm));

        await Server.WaitAssertion(() =>
        {
            var transforms = Server.System<SharedTransformSystem>();
            var position = transforms.GetWorldPosition(ship.Grid);
            var center = transforms.ToMapCoordinates(new EntityCoordinates(target,
                SEntMan.GetComponent<MapGridComponent>(target).LocalAABB.Center)).Position;
            var away = Vector2.Distance(position, center);
            var was = Vector2.Distance(start, center);
            var report = $"{kind}: distance to target {was:0} -> {away:0}, moved {Vector2.Distance(start, position):0}. {DescribePilot(ship.Pilot, ship.Helm)}";
            TestContext.Out.WriteLine(report);
            switch (kind)
            {
                case WGCrewObjectiveKind.Hold:
                    Assert.That(Vector2.Distance(start, position), Is.LessThan(5), report);
                    break;
                case WGCrewObjectiveKind.GoTo:
                    Assert.That(Vector2.Distance(position, start + new Vector2(150, 0)), Is.LessThan(60), report);
                    break;
                case WGCrewObjectiveKind.Attack:
                    // An attack never circles closer than the profile's gun range, whatever the order asks for.
                    Assert.That(away, Is.EqualTo(new WGCrewNavigationSettings().AttackRange).Within(60), report);
                    break;
                default:
                    Assert.That(away, Is.LessThan(was - 30), report);
                    Assert.That(away, Is.GreaterThan(8), report);
                    break;
            }
        });
    }

    /// <summary>Docking and casting off, each queued on its own.</summary>
    [Test]
    public async Task QueuedDockThenUndockCompletes()
    {
        var (deck, target, ownDock, pilot, helm) = await DockingShip();
        await Queue(deck, WGCrewObjectiveKind.Dock, target);
        await WaitForQueue(deck, "flight", 9000, () => DescribePilot(pilot, helm));
        await Server.WaitAssertion(() => Assert.That(SEntMan.GetComponent<DockingComponent>(ownDock).Docked, Is.True, DescribePilot(pilot, helm)));

        await Queue(deck, WGCrewObjectiveKind.Undock, null);
        await WaitForQueue(deck, "flight", 6000, () => DescribePilot(pilot, helm));
        await Server.WaitAssertion(() => Assert.That(SEntMan.GetComponent<DockingComponent>(ownDock).Docked, Is.False, DescribePilot(pilot, helm)));
    }

    /// <summary>Fetching tasks: dock, walk across, pick the thing up, carry it home.</summary>
    [TestCase(WGCrewObjectiveKind.Salvage, "SheetSteel1")]
    [TestCase(WGCrewObjectiveKind.Resupply, "NFMagazinePistol35")]
    [TestCase(WGCrewObjectiveKind.Loot, "WGTestLootValuable")]
    public async Task QueuedFetchObjectiveBringsItemHome(WGCrewObjectiveKind kind, string prototype)
    {
        var (deck, target, _, pilot, helm) = await DockingShip();
        EntityUid crew = default, item = default;
        await Server.WaitPost(() =>
        {
            item = SEntMan.SpawnAtPosition(prototype, new EntityCoordinates(target, new Vector2(3.5f, 3.5f)));
            crew = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Deckhand,
                new EntityCoordinates(deck, new Vector2(3.5f, 2.5f)), "flight")!.Value;
            SEntMan.GetComponent<HTNComponent>(crew).SleepPlayerCheckRangeOverride = 1000;
        });
        await RunTicks(5);
        await Queue(deck, kind, target);

        await WaitForQueue(deck, "flight", 12000, () => $"{Describe(crew)} {DescribePilot(pilot, helm)}");
        await Server.WaitAssertion(() => Assert.That(SEntMan.GetComponent<TransformComponent>(item).GridUid, Is.EqualTo(deck),
            $"{kind} finished without bringing the item home. {Describe(crew)}"));
    }

    /// <summary>The repair order rebuilds a missing wall from the ship's repair record.</summary>
    [Test]
    public async Task QueuedRepairRebuildsWall()
    {
        var ship = await PoweredNavigationShip(new Vector2(6, 16));
        EntityUid crew = default;
        var at = new Vector2(1.5f, 1.5f);
        await Server.WaitPost(() =>
        {
            var wall = SEntMan.SpawnAtPosition("WallSolid", new EntityCoordinates(ship.Grid, at));
            // The pilot's arrival already took the snapshot, before this wall stood.
            Server.System<Content.Server._Mono.ShipRepair.ShipRepairSystem>().GenerateRepairData(ship.Grid);
            crew = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Deckhand,
                new EntityCoordinates(ship.Grid, new Vector2(3.5f, 1.5f)), QueueGroup)!.Value;
            SEntMan.GetComponent<HTNComponent>(crew).SleepPlayerCheckRangeOverride = 1000;
            SEntMan.DeleteEntity(wall);
        });
        await RunTicks(5);
        await Queue(ship.Grid, WGCrewObjectiveKind.Repair, null);
        await WaitForQueue(ship.Grid, QueueGroup, 6000, () => Describe(crew));
        await Server.WaitAssertion(() =>
        {
            var grid = SEntMan.GetComponent<MapGridComponent>(ship.Grid);
            var found = false;
            var anchored = Server.System<SharedMapSystem>().GetAnchoredEntitiesEnumerator(ship.Grid, grid, new Vector2i(1, 1));
            while (anchored.MoveNext(out var uid))
                found |= SEntMan.GetComponent<MetaDataComponent>(uid.Value).EntityPrototype?.ID == "WallSolid";
            Assert.That(found, Is.True, Describe(crew));
        });
    }

    /// <summary>The repair order mends a damaged fixture with the deckhand's built-in kit, no tool in hand.</summary>
    [Test]
    public async Task QueuedRepairMendsDamage()
    {
        var ship = await PoweredNavigationShip(new Vector2(6, 16));
        EntityUid crew = default, wall = default;
        await Server.WaitPost(() =>
        {
            wall = SEntMan.SpawnAtPosition("WallSolid", new EntityCoordinates(ship.Grid, new Vector2(1.5f, 1.5f)));
            SEntMan.EnsureComponent<RepairableComponent>(wall);
            crew = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Deckhand,
                new EntityCoordinates(ship.Grid, new Vector2(3.5f, 1.5f)), QueueGroup)!.Value;
            SEntMan.GetComponent<HTNComponent>(crew).SleepPlayerCheckRangeOverride = 1000;
            var damage = new DamageSpecifier();
            damage.DamageDict.Add("Blunt", 5);
            Server.System<DamageableSystem>().TryChangeDamage(wall, damage, ignoreResistances: true);
        });
        await RunTicks(5);
        await Queue(ship.Grid, WGCrewObjectiveKind.Repair, null);
        await WaitForQueue(ship.Grid, QueueGroup, 3000, () => Describe(crew));
        await Server.WaitAssertion(() => Assert.That(SEntMan.GetComponent<DamageableComponent>(wall).TotalDamage.Float(), Is.Zero,
            $"The order ended with the wall still damaged. {Describe(crew)}"));
    }

    private async Task Queue(EntityUid grid, WGCrewObjectiveKind kind, EntityUid? target)
    {
        var group = SEntMan.HasComponent<ShuttleComponent>(grid) ? await GroupOf(grid) : QueueGroup;
        await Server.WaitAssertion(() =>
        {
            var objective = new WGCrewObjective { Kind = kind };
            if (target is { } uid)
                objective.Target = SEntMan.GetNetEntity(uid);
            Assert.That(Server.System<WGCrewObjectiveSystem>().SetQueue(grid, group, new List<WGCrewObjective> { objective }),
                Is.True, $"The {kind} order is accepted.");
        });
    }

    private async Task<string> GroupOf(EntityUid grid)
    {
        var group = QueueGroup;
        await Server.WaitPost(() =>
        {
            var query = SEntMan.EntityQueryEnumerator<WGCrewComponent, TransformComponent>();
            while (query.MoveNext(out _, out var crew, out var xform))
            {
                if (xform.GridUid == grid)
                    group = crew.Group;
            }
        });
        return group;
    }

    private async Task WaitForQueue(EntityUid grid, string group, int maxTicks, System.Func<string> describe)
    {
        var objectives = Server.System<WGCrewObjectiveSystem>();
        await WaitUntil(() => objectives.TryGetQueue(grid, group, out var items) && items.Count == 0, maxTicks,
            () => $"Queue still busy, status={objectives.QueueStatus(grid, group)}. {describe()}");
    }

    /// <summary>A powered ship with a pilot, facing a station across a short gap, dock to dock.</summary>
    private async Task<(EntityUid Deck, EntityUid Target, EntityUid OwnDock, EntityUid Pilot, EntityUid Helm)> DockingShip()
    {
        var (deck, target, ownDock, _) = await CreateDockingPair(gravity: true);
        EntityUid pilot = default, helm = default;
        await Server.WaitPost(() =>
        {
            Server.System<Content.Server.Gravity.GravitySystem>().EnableGravity(target);
            SEntMan.EnsureComponent<ShuttleComponent>(deck);
            helm = SEntMan.SpawnAtPosition(TestHelm, new EntityCoordinates(deck, new Vector2(1.5f, 3.5f)));
            var transform = Server.System<SharedTransformSystem>();
            for (var index = 0; index < 4; index++)
            {
                var thruster = SEntMan.SpawnAtPosition("WGTestCrewThruster", new EntityCoordinates(deck, new Vector2(1.5f + index, 5.5f)));
                transform.SetLocalRotation(thruster, Angle.FromDegrees(index * 90));
                Server.System<ThrusterSystem>().EnableThruster(thruster, SEntMan.GetComponent<ThrusterComponent>(thruster));
            }
            var gyro = SEntMan.SpawnAtPosition("WGTestCrewGyroscope", new EntityCoordinates(deck, new Vector2(5.5f, 4.5f)));
            Server.System<ThrusterSystem>().EnableThruster(gyro, SEntMan.GetComponent<ThrusterComponent>(gyro));
            pilot = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Pilot,
                new EntityCoordinates(deck, new Vector2(1.5f, 2.5f)), "flight")!.Value;
            SEntMan.GetComponent<HTNComponent>(pilot).SleepPlayerCheckRangeOverride = 1000;
            SEntMan.GetComponent<WGPilotDutyComponent>(pilot).DockStandoff = 15;
        });
        await RunTicks(5);
        return (deck, target, ownDock, pilot, helm);
    }
}
