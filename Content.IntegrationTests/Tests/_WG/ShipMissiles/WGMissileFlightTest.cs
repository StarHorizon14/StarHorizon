using System.Numerics;
using Content.Server._Mono.Projectiles.TargetSeeking;
using Content.Server._WG.ShipMissiles;
using Content.Server.Shuttles.Components;
using NUnit.Framework;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Physics.Components;

namespace Content.IntegrationTests.Tests._WG.ShipMissiles;

/// <summary>A ship missile launches, acquires a painted hull and steers at it on its diverters.</summary>
[TestFixture]
public sealed class WGMissileFlightTest
{
    // WOLFGATE(Tests): no missile here uses this flight yet, so the test builds one with Wolfgate's ASM-150 numbers
    private const string Missile = "WGTestMissile";

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  parent: ShipMissileASM302
  id: WGTestMissile
  components:
  - type: TargetSeeking
    acceleration: 0
    launchSpeed: 0
    turnRate: 0
    trackingAlgorithm: Direct
    maxSpeed: 240
    detectionRange: 1600
    scanArc: 30
    trackDelay: 0.2
  - type: WGMissileFlight
    launchSpeed: 90
    boostAccel: 200
    boostTime: 3
    maxSpeed: 240
    lateralAccel: 110
    divertBudget: 120
    divertCap: 60
    notchBand: 4
    notchMemory: 1.5
    memoryTime: 2
    launchTransient: 0.35
    launchTurnMultiplier: 2.5
    launchDamping: 0.15
    launchAcquireCone: 45
    launchAcquireRange: 1600
    launchOffBoresight: 90
";

    /// <summary>
    /// Fired down +x with the hull 600 m out and 100 m off the line of fire, the missile must lock, turn onto it and
    /// never exceed its speed cap.
    /// </summary>
    [Test]
    public async Task LaunchesAndLeads()
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var em = pair.Server.EntMan;
        var xform = em.System<SharedTransformSystem>();

        EntityUid missile = default;

        await pair.Server.WaitAssertion(() =>
        {
            // A hull carrying a seeker target, off the missile's line of fire but inside its cone.
            var painted = em.SpawnEntity(null, map.GridCoords);
            xform.AnchorEntity(painted);
            em.AddComponent<Content.Shared.Shuttles.Components.RadarConsoleComponent>(painted);
            em.AddComponent<ShuttleConsoleComponent>(painted); // WOLFGATE(Tests): seekers here look for consoles

            missile = em.SpawnEntity(Missile,
                new EntityCoordinates(map.MapUid, new Vector2(-600f, -100f)));
            xform.SetWorldRotation(missile, Angle.FromDegrees(90)); // +x
        });

        await pair.RunTicksSync(20);

        await pair.Server.WaitAssertion(() =>
        {
            var flight = em.GetComponent<WGMissileFlightComponent>(missile);
            var seeker = em.GetComponent<TargetSeekingComponent>(missile);
            var body = em.GetComponent<PhysicsComponent>(missile);

            Assert.Multiple(() =>
            {
                Assert.That(flight.Launched, Is.True, "The launch impulse goes in on the first tick.");
                Assert.That(seeker.CurrentTarget, Is.EqualTo(map.Grid.Owner),
                    "The carrier must have acquired the painted hull.");
                Assert.That(flight.Seeker, Is.EqualTo(WGMissileSeekerState.Tracking), "A parked hull is not a notch.");
                Assert.That(flight.Divert, Is.GreaterThan(0f).And.LessThanOrEqualTo(flight.DivertBudget),
                    "A gentle lead must not drain the diverters.");
                Assert.That(body.LinearVelocity.X, Is.GreaterThan(0f), "The motor must push down the nose.");
                Assert.That(body.LinearVelocity.Y, Is.GreaterThan(0f), "Steering turns onto the off-axis hull.");
                Assert.That(body.LinearVelocity.Length(), Is.LessThanOrEqualTo(flight.MaxSpeed + 0.5f),
                    "The speed cap must hold.");
            });
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// Handed 45 degrees off its nose, the missile still locks during the launch transient and takes the bearing: the
    /// ASM-50's own 7.5 degree scan arc would never see that hull.
    /// </summary>
    [Test]
    public async Task SoftLaunchTakesTheBearing()
    {
        await using var pair = await PoolManager.GetServerClient();
        var map = await pair.CreateTestMap();
        var em = pair.Server.EntMan;
        var xform = em.System<SharedTransformSystem>();

        EntityUid missile = default;

        await pair.Server.WaitAssertion(() =>
        {
            // The painted hull sits on the grid at its origin; the missile is 600 m out, 45 degrees off the bearing.
            var painted = em.SpawnEntity(null, map.GridCoords);
            xform.AnchorEntity(painted);
            em.AddComponent<Content.Shared.Shuttles.Components.RadarConsoleComponent>(painted);
            em.AddComponent<ShuttleConsoleComponent>(painted); // WOLFGATE(Tests): seekers here look for consoles

            missile = em.SpawnEntity(Missile,
                new EntityCoordinates(map.MapUid, new Vector2(-424f, -400f))); // WOLFGATE(Tests): inside the cone, not on its edge
            xform.SetWorldRotation(missile, Angle.FromDegrees(90)); // +x: a quarter turn in world angles
        });

        await pair.RunTicksSync(8); // WOLFGATE(Tests): the ASM-150's launch transient is 0.35 s

        await pair.Server.WaitAssertion(() =>
        {
            var flight = em.GetComponent<WGMissileFlightComponent>(missile);
            var seeker = em.GetComponent<TargetSeekingComponent>(missile);
            var body = em.GetComponent<PhysicsComponent>(missile);

            Assert.Multiple(() =>
            {
                Assert.That(seeker.CurrentTarget, Is.EqualTo(map.Grid.Owner),
                    "The launch cone must lock what the scan arc alone would miss.");
                Assert.That(flight.LaunchTimer, Is.GreaterThan(0f), "The launch transient is still running.");
                Assert.That(flight.Divert, Is.EqualTo(flight.DivertBudget), "Off-rail stabilisation is free.");
                Assert.That(body.LinearVelocity.X, Is.GreaterThan(0f), "The launch impulse runs down the nose.");
                Assert.That(body.LinearVelocity.Y, Is.GreaterThan(0f), "Steering turns onto the off-axis hull.");
            });
        });

        await pair.CleanReturnAsync();
    }
}
