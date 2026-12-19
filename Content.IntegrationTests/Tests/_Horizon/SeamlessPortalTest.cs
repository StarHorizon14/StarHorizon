#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.Server._Horizon.SeamlessPortal;
using Content.Shared._Horizon.SeamlessPortal;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;
using ClientPortalSystem = Content.Client._Horizon.SeamlessPortal.SeamlessPortalSystem;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Building, linking and crossing seamless portals on the server, and the math behind them.
/// Walking through with a real client is tested in <see cref="SeamlessPortalWalkTest"/>.
/// </summary>
[TestFixture]
public sealed class SeamlessPortalTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  parent: SeamlessPortalMarkerStart
  id: SeamlessPortalTestStartA
  components:
  - type: SeamlessPortalMarker
    id: SeamlessPortalTestA
    link: SeamlessPortalTestB
    end: Start

- type: entity
  parent: SeamlessPortalMarkerEnd
  id: SeamlessPortalTestEndA
  components:
  - type: SeamlessPortalMarker
    id: SeamlessPortalTestA
    link: SeamlessPortalTestB
    end: End

- type: entity
  parent: SeamlessPortalMarkerStart
  id: SeamlessPortalTestStartB
  components:
  - type: SeamlessPortalMarker
    id: SeamlessPortalTestB
    link: SeamlessPortalTestA
    end: Start

- type: entity
  parent: SeamlessPortalMarkerEnd
  id: SeamlessPortalTestEndB
  components:
  - type: SeamlessPortalMarker
    id: SeamlessPortalTestB
    link: SeamlessPortalTestA
    end: End

- type: entity
  id: SeamlessPortalTestBall
  components:
  - type: Physics
    bodyType: Dynamic
    linearDamping: 0
    angularDamping: 0
    sleepingAllowed: false
  - type: TileFrictionModifier
    modifier: 0
  - type: Fixtures
    fixtures:
      fix1:
        shape:
          !type:PhysShapeCircle
          radius: 0.2
        density: 10
        hard: false
";

    /// <summary>
    /// Going through A to B and back through B to A ends where it started, and the openings map onto each other.
    /// </summary>
    [Test]
    public void TransformRoundTrip()
    {
        var p = new Vector2(3f, -7f);
        var r = Angle.FromDegrees(30);
        var q = new Vector2(-12f, 40f);
        var s = Angle.FromDegrees(-115);

        var (aToB, delta) = SharedSeamlessPortalSystem.GetPortalTransform(p, r, q, s);
        var (bToA, back) = SharedSeamlessPortalSystem.GetPortalTransform(q, s, p, r);

        Assert.That((delta + back).Reduced().Theta, Is.EqualTo(0).Within(1e-6));
        Assert.That((Vector2.Transform(p, aToB) - q).Length(), Is.LessThan(1e-4f), "The opening does not land on the other one");

        foreach (var point in new[] { Vector2.Zero, new Vector2(4f, 1f), new Vector2(-30f, 22f) })
        {
            var there = Vector2.Transform(point, aToB);
            var again = Vector2.Transform(there, bToA);
            Assert.That((again - point).Length(), Is.LessThan(1e-3f), $"{point} came back as {again}");

            // Rigid: distances to the opening are kept.
            Assert.That((there - q).Length(), Is.EqualTo((point - p).Length()).Within(1e-3f));
        }

        // A point on side +1 of A (along its local Y) comes out on side +1 of B.
        var side = Vector2.Transform(p + r.RotateVec(new Vector2(0.5f, 1f)), aToB);
        var local = (-s).RotateVec(side - q);
        Assert.That(local.X, Is.EqualTo(0.5f).Within(1e-3f));
        Assert.That(local.Y, Is.EqualTo(1f).Within(1e-3f));
    }

    /// <summary>
    /// Marker pairs become openings between them, linked by name; removing a marker removes its opening and unlinks.
    /// </summary>
    [Test]
    public async Task MarkersBuildLinkedOpenings()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;
        var xformSys = entMan.System<SharedTransformSystem>();

        EntityUid endA = default;
        await server.WaitPost(() =>
        {
            entMan.SpawnEntity("SeamlessPortalTestStartA", new EntityCoordinates(map.Grid, new Vector2(0f, -1f)));
            endA = entMan.SpawnEntity("SeamlessPortalTestEndA", new EntityCoordinates(map.Grid, new Vector2(0f, 2f)));
            entMan.SpawnEntity("SeamlessPortalTestStartB", new EntityCoordinates(map.Grid, new Vector2(10f, 0f)));
            entMan.SpawnEntity("SeamlessPortalTestEndB", new EntityCoordinates(map.Grid, new Vector2(14f, 0f)));
        });
        await pair.RunTicksSync(5);

        EntityUid portalA = default;
        EntityUid portalB = default;
        await server.WaitAssertion(() =>
        {
            var portals = new List<Entity<SeamlessPortalComponent>>();
            var query = entMan.EntityQueryEnumerator<SeamlessPortalComponent>();
            while (query.MoveNext(out var uid, out var comp))
            {
                portals.Add((uid, comp));
            }

            Assert.That(portals, Has.Count.EqualTo(2));

            var (uidA, a) = portals.Single(p => p.Comp.PortalId == "SeamlessPortalTestA");
            var (uidB, b) = portals.Single(p => p.Comp.PortalId == "SeamlessPortalTestB");
            portalA = uidA;
            portalB = uidB;

            Assert.That(a.Linked, Is.EqualTo(portalB));
            Assert.That(b.Linked, Is.EqualTo(portalA));
            Assert.That(a.HalfWidth, Is.EqualTo(1.5f).Within(1e-3f));
            Assert.That(b.HalfWidth, Is.EqualTo(2f).Within(1e-3f));

            // Centered between the markers, turned from the start to the end.
            var aXform = entMan.GetComponent<TransformComponent>(portalA);
            Assert.That((aXform.LocalPosition - new Vector2(0f, 0.5f)).Length(), Is.LessThan(1e-3f));
            Assert.That(aXform.LocalRotation.Degrees, Is.EqualTo(90).Within(1e-3));

            var bXform = entMan.GetComponent<TransformComponent>(portalB);
            Assert.That((bXform.LocalPosition - new Vector2(12f, 0f)).Length(), Is.LessThan(1e-3f));
            Assert.That(bXform.LocalRotation.Degrees, Is.EqualTo(0).Within(1e-3));

            var (start, end) = server.System<SeamlessPortalSystem>().GetEnds((portalA, a));
            Assert.That((start - xformSys.GetWorldPosition(map.Grid) - new Vector2(0f, -1f)).Length(), Is.LessThan(1e-3f));
            Assert.That((end - xformSys.GetWorldPosition(map.Grid) - new Vector2(0f, 2f)).Length(), Is.LessThan(1e-3f));

            entMan.DeleteEntity(endA);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            Assert.That(entMan.Deleted(portalA), "The opening outlived its marker");
            Assert.That(entMan.GetComponent<SeamlessPortalComponent>(portalB).Linked, Is.Null, "The other opening is still linked to a deleted one");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// Anything moving through an opening, not only players (this ball has only a non-hard fixture, like ghosts and bullets), comes out of the linked one at the same spot,
    /// with its velocity turned like the openings are, even onto a rotated grid on another map.
    /// </summary>
    [Test]
    public async Task ThrownObjectKeepsVelocity()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;
        var xformSys = entMan.System<SharedTransformSystem>();
        var physics = entMan.System<SharedPhysicsSystem>();
        var portalSys = entMan.System<SeamlessPortalSystem>();
        var mapSys = entMan.System<SharedMapSystem>();
        var mapMan = server.System<Robust.Shared.GameObjects.SharedMapSystem>();

        var speed = new Vector2(6f, 0f);
        EntityUid ball = default;
        EntityUid portalA = default;
        EntityUid portalB = default;
        MapId mapB = default;

        await server.WaitPost(() =>
        {
            mapSys.CreateMap(out mapB);
            var gridB = mapMan.CreateGridEntity(mapB);
            xformSys.SetWorldPositionRotation(gridB, new Vector2(20f, 5f), Angle.FromDegrees(90));

            portalA = CreateOpening(entMan, portalSys, map.Grid, new Vector2(0f, -1f), new Vector2(0f, 2f));
            portalB = CreateOpening(entMan, portalSys, gridB, new Vector2(0f, -1f), new Vector2(0f, 2f));
            portalSys.Link(
                (portalA, entMan.GetComponent<SeamlessPortalComponent>(portalA)),
                (portalB, entMan.GetComponent<SeamlessPortalComponent>(portalB)));

            ball = entMan.SpawnEntity("SeamlessPortalTestBall", new EntityCoordinates(map.Grid, new Vector2(-1f, 0.5f)));
            physics.SetLinearVelocity(ball, speed);
        });

        // Well past the opening.
        await pair.RunTicksSync(40);

        await server.WaitAssertion(() =>
        {
            Assert.That(xformSys.GetMapId(ball), Is.EqualTo(mapB), "The ball did not go through");

            var (_, delta) = portalSys.GetPortalTransform(portalA, portalB);
            Assert.That(delta.Degrees, Is.EqualTo(90).Within(1e-3));

            var velocity = entMan.GetComponent<PhysicsComponent>(ball).LinearVelocity;
            var expected = delta.RotateVec(speed);
            Assert.That((velocity - expected).Length(), Is.LessThan(0.05f), $"Velocity {velocity} instead of {expected}");

            // Still on the straight line it was flying on, only carried through the portal.
            var start = xformSys.GetWorldPosition(map.Grid) + new Vector2(-1f, 0.5f);
            var pos = xformSys.GetWorldPosition(ball);
            var (bToA, _) = portalSys.GetPortalTransform(portalB, portalA);
            var unfolded = Vector2.Transform(pos, bToA);
            Assert.That(unfolded.Y, Is.EqualTo(start.Y).Within(0.01f), "The ball was pushed sideways");
            var travelled = speed.X * 40 * (float) server.Timing.TickPeriod.TotalSeconds;
            Assert.That(unfolded.X - start.X, Is.EqualTo(travelled).Within(0.05f), "The ball did not keep its speed");
        });

        await server.WaitPost(() => mapSys.DeleteMap(mapB));
        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// Openings that are not linked let things pass like any empty space.
    /// </summary>
    [Test]
    public async Task UnlinkedOpeningDoesNothing()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;
        var xformSys = entMan.System<SharedTransformSystem>();
        var physics = entMan.System<SharedPhysicsSystem>();
        var portalSys = entMan.System<SeamlessPortalSystem>();

        EntityUid ball = default;
        await server.WaitPost(() =>
        {
            CreateOpening(entMan, portalSys, map.Grid, new Vector2(0f, -1f), new Vector2(0f, 2f));
            ball = entMan.SpawnEntity("SeamlessPortalTestBall", new EntityCoordinates(map.Grid, new Vector2(-1f, 0.5f)));
            physics.SetLinearVelocity(ball, new Vector2(6f, 0f));
        });

        await pair.RunTicksSync(15);

        await server.WaitAssertion(() =>
        {
            Assert.That(xformSys.GetMapId(ball), Is.EqualTo(map.MapId));
            var local = xformSys.GetWorldPosition(ball) - xformSys.GetWorldPosition(map.Grid);
            Assert.That(local.X, Is.GreaterThan(1f), "The ball did not fly on through the unlinked opening");
            Assert.That(local.Y, Is.EqualTo(0.5f).Within(0.01f));
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// The view helpers of the client: render targets are allocated in steps, reused while they fit
    /// and dropped when they would be much too big.
    /// </summary>
    [Test]
    public void ViewTargetSizes()
    {
        var max = new Vector2i(1920, 1080);

        Assert.That(ClientPortalSystem.GetTargetSize(new Vector2i(1, 1), max), Is.EqualTo(new Vector2i(64, 64)));
        Assert.That(ClientPortalSystem.GetTargetSize(new Vector2i(65, 300), max), Is.EqualTo(new Vector2i(128, 320)));
        Assert.That(ClientPortalSystem.GetTargetSize(new Vector2i(1915, 1080), max), Is.EqualTo(max));

        // Growing a bit within the step, or shrinking a bit, keeps the target.
        Assert.That(ClientPortalSystem.Fits(new Vector2i(128, 320), new Vector2i(100, 300), max));
        Assert.That(ClientPortalSystem.Fits(new Vector2i(128, 320), new Vector2i(70, 200), max));

        // Too small, or way too big.
        Assert.That(ClientPortalSystem.Fits(new Vector2i(128, 320), new Vector2i(129, 300), max), Is.False);
        Assert.That(ClientPortalSystem.Fits(new Vector2i(1920, 1080), new Vector2i(100, 100), max), Is.False);
    }

    private static EntityUid CreateOpening(IEntityManager entMan, SeamlessPortalSystem portalSys, EntityUid grid, Vector2 start, Vector2 end)
    {
        var startEnt = entMan.SpawnEntity(null, new EntityCoordinates(grid, start));
        var endEnt = entMan.SpawnEntity(null, new EntityCoordinates(grid, end));
        var portal = portalSys.CreateOpening(startEnt, endEnt, null, null);
        entMan.DeleteEntity(startEnt);
        entMan.DeleteEntity(endEnt);

        Assert.That(portal, Is.Not.Null);
        return portal!.Value;
    }
}
