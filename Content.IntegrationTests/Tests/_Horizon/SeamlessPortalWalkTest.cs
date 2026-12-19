#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using Content.IntegrationTests.Tests.Interaction;
using Content.Server._Horizon.SeamlessPortal;
using Content.Shared._Horizon.SeamlessPortal;
using Content.Shared.Input;
using Content.Shared.Movement.Pulling.Components;
using Robust.Client.Graphics;
using Robust.Client.UserInterface.CustomControls;
using Robust.Shared.Graphics;
using Robust.Shared.GameObjects;
using Robust.Shared.Input;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using ClientPortalSystem = Content.Client._Horizon.SeamlessPortal.SeamlessPortalSystem;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Walks a real, client-predicted player through seamless portals and records where the player and the camera are
/// drawn on every frame, to make sure crossing the opening looks exactly like walking through a doorway:
/// no jump, no hitch, no step back and no turn of the camera.
/// </summary>
/// <remarks>
/// Several frames are drawn per tick, so every tick is sampled at a few points between ticks,
/// the way the client lerps entities and its eye between two ticks.
/// Positions on the far side of an opening are carried back through the portal ("unfolded"),
/// so the whole walk becomes one straight line that has to be continuous.
/// </remarks>
public sealed class SeamlessPortalWalkTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    /// <summary>
    /// Points between two ticks every tick is sampled at, like frames drawn at 4 times the tick rate.
    /// </summary>
    private static readonly float[] FrameFractions = { 0f, 0.25f, 0.5f, 0.75f };

    /// <summary>
    /// Opening ends in the local frame of its grid: a vertical opening 3 tiles long on x = 0, marked bottom to top.
    /// </summary>
    private static readonly Vector2 OpeningStart = new(0f, -1f);
    private static readonly Vector2 OpeningEnd = new(0f, 2f);

    private const float StartX = -5.5f;
    private const float WalkY = 0.5f;

    /// <summary>
    /// Fastest a human walks, in tiles per second, with some headroom.
    /// </summary>
    private const float MaxSpeed = 6f;

    private Content.Server._Horizon.SeamlessPortal.SeamlessPortalSystem _sPortal = default!;
    private ClientPortalSystem _cPortal = default!;
    private IEyeManager _eyeManager = default!;

    private EntityUid _portalA;
    private EntityUid _portalB;
    private EntityUid _gridB;
    private MapId _mapB;

    public override async Task Setup()
    {
        await base.Setup();
        _sPortal = SEntMan.System<Content.Server._Horizon.SeamlessPortal.SeamlessPortalSystem>();
        _cPortal = CEntMan.System<ClientPortalSystem>();
        _eyeManager = Client.ResolveDependency<IEyeManager>();
    }

    [Test]
    public async Task WalkThroughSameMap()
    {
        await BuildPortals(otherMap: false, gridBRotation: Angle.Zero);
        var record = await Walk(DirectionFlag.East, ticks: 70);

        AssertSmooth(record, "same map");
        Assert.That(record[^1].Space, Is.EqualTo(Space.B), "The player did not come out of the linked opening");
        await AssertServerAgrees();
    }

    [Test]
    public async Task WalkThroughToOtherMap()
    {
        await BuildPortals(otherMap: true, gridBRotation: Angle.Zero);
        var record = await Walk(DirectionFlag.East, ticks: 70);

        AssertSmooth(record, "other map");
        Assert.That(record[^1].Space, Is.EqualTo(Space.B), "The player did not come out of the linked opening");
        await AssertServerAgrees();
    }

    /// <summary>
    /// The linked opening is on a grid turned by 90 degrees: the camera has to turn with it in the very same frame
    /// the player goes through, so on screen nothing turns at all, and walking keeps going straight.
    /// </summary>
    [Test]
    public async Task WalkThroughToRotatedGrid()
    {
        await BuildPortals(otherMap: true, gridBRotation: Angle.FromDegrees(90));
        var record = await Walk(DirectionFlag.East, ticks: 70);

        AssertSmooth(record, "rotated grid");
        Assert.That(record[^1].Space, Is.EqualTo(Space.B), "The player did not come out of the linked opening");
        await AssertServerAgrees();
    }

    /// <summary>
    /// Goes through and comes right back, so both directions of both openings are used.
    /// </summary>
    [Test]
    public async Task WalkThroughAndBack()
    {
        await BuildPortals(otherMap: true, gridBRotation: Angle.Zero);
        var there = await Walk(DirectionFlag.East, ticks: 60);
        Assert.That(there[^1].Space, Is.EqualTo(Space.B));

        var back = await Walk(DirectionFlag.West, ticks: 60);
        AssertSmooth(back, "walking back", direction: -1f);
        Assert.That(back[^1].Space, Is.EqualTo(Space.A), "The player did not come back through the opening");
        await AssertServerAgrees();
    }

    /// <summary>
    /// Walking past the opening, beside its ends, must not teleport.
    /// </summary>
    [Test]
    public async Task WalkingBesideOpeningDoesNothing()
    {
        await BuildPortals(otherMap: true, gridBRotation: Angle.Zero);
        await PlacePlayer(new Vector2(StartX, 3.5f));

        var record = await Walk(DirectionFlag.East, ticks: 60);
        Assert.That(record.All(s => s.Space == Space.A), "Went through the portal while walking beside the opening");
        Assert.That(record[^1].Position.X, Is.GreaterThan(0.5f), "Did not walk past the opening");
    }

    /// <summary>
    /// What the player pulls goes through together with the player and stays pulled.
    /// On the same map this is predicted, to another map the server does it.
    /// </summary>
    [TestCase(false)]
    [TestCase(true)]
    public async Task PulledEntityGoesAlong(bool otherMap)
    {
        await BuildPortals(otherMap, gridBRotation: Angle.Zero);
        await PlacePlayer(new Vector2(StartX + 1f, WalkY));

        // Something to pull, right behind the player.
        var sPulled = await SpawnEntity("MobHuman", SEntMan.GetCoordinates(PlayerCoords));
        await Server.WaitPost(() => Transform.SetCoordinates(sPulled, new EntityCoordinates(MapData.Grid, new Vector2(StartX, WalkY))));
        Target = SEntMan.GetNetEntity(sPulled);
        await RunTicks(5);

        await PressKey(ContentKeyFunctions.TryPullObject);
        await RunTicks(5);
        Assert.That(Comp<PullableComponent>(Target).Puller, Is.EqualTo(SPlayer), "Could not start pulling");

        await Walk(DirectionFlag.East, ticks: 90);
        await RunTicks(10);

        await Server.WaitAssertion(() =>
        {
            var portalB = Transform.GetWorldPosition(_portalB);
            Assert.That(Transform.GetMapId(SPlayer), Is.EqualTo(_mapB), "The puller did not go through");
            Assert.That((Transform.GetWorldPosition(SPlayer) - portalB).Length(), Is.LessThan(10f), "The puller did not go through");
            Assert.That(Transform.GetMapId(sPulled), Is.EqualTo(_mapB), "The pulled entity was left behind");
            Assert.That((Transform.GetWorldPosition(sPulled) - portalB).Length(), Is.LessThan(10f), "The pulled entity was left behind");
            Assert.That(SEntMan.GetComponent<PullableComponent>(sPulled).Puller, Is.EqualTo(SPlayer), "The pull was not kept");
            var distance = (Transform.GetWorldPosition(SPlayer) - Transform.GetWorldPosition(sPulled)).Length();
            Assert.That(distance, Is.LessThan(2f), "The pulled entity is not next to the puller");
        });
    }

    /// <summary>
    /// The client only renders what is really on screen, and only the part of the screen the opening shows.
    /// Also checks that a pixel of the cropped view shows exactly what the main eye would see there through the portal.
    /// </summary>
    [Test]
    public async Task ViewsAreCulledAndCropped()
    {
        await BuildPortals(otherMap: true, gridBRotation: Angle.FromDegrees(90));
        await PlacePlayer(new Vector2(-3.5f, WalkY));
        await RunTicks(5);

        var cPortalA = ToClient(_portalA);
        var cPortalB = ToClient(_portalB);

        await Client.WaitAssertion(() =>
        {
            var eye = _eyeManager.CurrentEye;

            // A screen big enough to see the opening.
            var main = new TestViewport(new Vector2i(1280, 720)) { Eye = eye };
            _cPortal.MainViewport = main;
            CEntMan.FrameUpdate(0.016f);

            Assert.That(_cPortal.Views, Has.Count.EqualTo(1), "The opening on screen is not rendered");
            Assert.That(_cPortal.Views.ContainsKey(cPortalA));
            var view = _cPortal.Views[cPortalA];
            var size = view.Viewport.Size;
            Assert.That(size.X * size.Y, Is.LessThan(main.Size.X * main.Size.Y),
                "The view renders the whole screen even though the opening only covers a part of it");

            // Points seen through the opening show up at the same pixel in the view, as seen through the portal.
            var (toB, _) = _cPortal.GetPortalTransform(cPortalA, cPortalB);
            var viewport = new TestViewport(size) { Eye = view.Eye, RenderScale = view.Viewport.RenderScale };
            var aPos = CEntMan.System<SharedTransformSystem>().GetWorldPosition(cPortalA);
            foreach (var offset in new[] { new Vector2(1f, 0.5f), new Vector2(3f, -1f), new Vector2(2f, 1.5f) })
            {
                var world = aPos + offset;
                var pixel = main.WorldToLocal(world) - view.Origin;
                Assert.That(pixel.X, Is.InRange(0f, size.X), "Visible point outside of the view");
                Assert.That(pixel.Y, Is.InRange(0f, size.Y), "Visible point outside of the view");

                var seen = viewport.LocalToWorld(pixel);
                Assert.That(seen.MapId, Is.EqualTo(CEntMan.System<SharedTransformSystem>().GetMapId(cPortalB)));
                var expected = Vector2.Transform(world, toB);
                Assert.That((seen.Position - expected).Length(), Is.LessThan(0.01f),
                    $"View pixel {pixel} shows {seen.Position} instead of {expected}");
            }

            // A screen so small that the opening is off it: nothing is rendered, but its light still is.
            _cPortal.MainViewport = new TestViewport(new Vector2i(128, 128)) { Eye = eye };
            CEntMan.FrameUpdate(0.016f);
            Assert.That(_cPortal.Views, Is.Empty, "An opening off screen is still rendered");
            Assert.That(_cPortal.Nearby.Any(n => n.Portal == cPortalA), "An opening just off screen stopped shining through");

            _cPortal.MainViewport = null;
            CEntMan.FrameUpdate(0.016f);
        });
    }

    #region Setup

    private enum Space : byte
    {
        A,
        B,
    }

    private readonly record struct Sample(
        int Tick,
        float Fraction,
        Space Space,
        Vector2 Position,
        Vector2 Unfolded,
        Vector2 EyeUnfolded,
        float EyeRotation);

    /// <summary>
    /// Opening A on the test grid, the player walks into it from the west.
    /// Opening B on a second grid, on another map or far away on the same one, marked the same way relative to its grid.
    /// </summary>
    private async Task BuildPortals(bool otherMap, Angle gridBRotation)
    {
        var plating = new Tile(TileMan[Plating].TileId);

        await Server.WaitPost(() =>
        {
            var gridA = MapData.Grid;
            var tiles = new List<(Vector2i, Tile)>();
            for (var x = -8; x <= 4; x++)
            {
                for (var y = -3; y <= 5; y++)
                {
                    tiles.Add((new Vector2i(x, y), plating));
                }
            }

            MapSystem.SetTiles(gridA, gridA.Comp, tiles);

            if (otherMap)
                MapSystem.CreateMap(out _mapB);
            else
                _mapB = MapData.MapId;

            var gridB = SEntMan.System<Robust.Shared.GameObjects.SharedMapSystem>().CreateGridEntity(_mapB);
            _gridB = gridB;
            Transform.SetWorldPositionRotation(gridB, otherMap ? new Vector2(7f, -3f) : new Vector2(60f, 25f), gridBRotation);

            tiles.Clear();
            for (var x = -4; x <= 8; x++)
            {
                for (var y = -3; y <= 5; y++)
                {
                    tiles.Add((new Vector2i(x, y), plating));
                }
            }

            MapSystem.SetTiles(gridB, gridB.Comp, tiles);

            _portalA = CreateOpening(gridA, "A", "B");
            _portalB = CreateOpening(gridB, "B", "A");

            Assert.That(SEntMan.GetComponent<SeamlessPortalComponent>(_portalA).Linked, Is.EqualTo(_portalB));
            Assert.That(SEntMan.GetComponent<SeamlessPortalComponent>(_portalB).Linked, Is.EqualTo(_portalA));

        });

        await AddGravity();
        await AddGravity(_gridB);
        if (otherMap)
            await AddAtmosphere(MapSystem.GetMap(_mapB));

        await PlacePlayer(new Vector2(StartX, WalkY));
    }

    private EntityUid CreateOpening(EntityUid grid, string id, string link)
    {
        var start = SEntMan.SpawnEntity(null, new EntityCoordinates(grid, OpeningStart));
        var end = SEntMan.SpawnEntity(null, new EntityCoordinates(grid, OpeningEnd));
        var portal = _sPortal.CreateOpening(start, end, id, link);
        SEntMan.DeleteEntity(start);
        SEntMan.DeleteEntity(end);

        Assert.That(portal, Is.Not.Null);
        return portal!.Value;
    }

    private async Task PlacePlayer(Vector2 gridPosition)
    {
        await Server.WaitPost(() =>
        {
            Transform.SetCoordinates(SPlayer, new EntityCoordinates(MapData.Grid, gridPosition));
            Transform.SetLocalRotation(SPlayer, Angle.Zero);
        });

        await RunTicks(10);
    }

    #endregion

    #region Recording

    /// <summary>
    /// Holds a movement key down for some ticks, recording how the player and the camera are drawn.
    /// </summary>
    private async Task<List<Sample>> Walk(DirectionFlag direction, int ticks)
    {
        var record = new List<Sample>();
        Matrix3x2 bToA = default;
        Angle delta = default;
        Vector2 aPos = default, bPos = default;
        MapId mapA = default;

        await Client.WaitPost(() =>
        {
            var cA = ToClient(_portalA);
            var cB = ToClient(_portalB);
            (bToA, var aToBDelta) = _cPortal.GetPortalTransform(cB, cA);
            delta = -aToBDelta;
            var xformSys = CEntMan.System<SharedTransformSystem>();
            aPos = xformSys.GetWorldPosition(cA);
            bPos = xformSys.GetWorldPosition(cB);
            mapA = xformSys.GetMapId(cA);
        });

        await SetMovementKey(direction, BoundKeyState.Down);

        for (var tick = 0; tick < ticks; tick++)
        {
            await RunTicks(1);
            await Client.WaitPost(() => SampleFrames(record, tick, bToA, delta, aPos, bPos, mapA));
        }

        await SetMovementKey(direction, BoundKeyState.Up);
        await RunTicks(10);

        TestContext.Out.WriteLine(Describe(record));
        return record;
    }

    private void SampleFrames(List<Sample> record, int tick, Matrix3x2 bToA, Angle delta, Vector2 aPos, Vector2 bPos, MapId mapA)
    {
        var timing = CTiming;
        var period = timing.TickPeriod;
        var xformSys = CEntMan.System<SharedTransformSystem>();

        foreach (var fraction in FrameFractions)
        {
            // Draw a frame this far between this tick and the next one.
            timing.TickRemainder = period * fraction;
            CEntMan.FrameUpdate((float) (period.TotalSeconds * 0.25));

            var (pos, _) = xformSys.GetWorldPositionRotation(CPlayer);
            var map = xformSys.GetMapId(CPlayer);
            // The offset is cosmetic (recoil, cursor offset...) and moves on its own, the eye position is what follows the player.
            var eye = _eyeManager.CurrentEye;
            var eyePos = eye.Position.Position;

            var space = map != mapA
                ? Space.B
                : (pos - bPos).LengthSquared() < (pos - aPos).LengthSquared() ? Space.B : Space.A;

            var unfolded = space == Space.B ? Vector2.Transform(pos, bToA) : pos;
            var eyeUnfolded = space == Space.B ? Vector2.Transform(eyePos, bToA) : eyePos;
            var eyeRot = space == Space.B ? eye.Rotation + delta : eye.Rotation;

            record.Add(new Sample(tick, fraction, space, pos, unfolded, eyeUnfolded, (float) eyeRot.Reduced().Theta));
        }

        // Leave the client like a normal tick would.
        timing.TickRemainder = TimeSpan.Zero;
        CEntMan.FrameUpdate(0f);
    }

    private static string Describe(List<Sample> record)
    {
        var builder = new StringBuilder();
        builder.AppendLine("tick;fraction;space;x;y;unfolded_x;unfolded_y;eye_x;eye_y;eye_rotation");
        foreach (var s in record)
        {
            builder.AppendLine(FormattableString.Invariant(
                $"{s.Tick};{s.Fraction};{s.Space};{s.Position.X:0.0000};{s.Position.Y:0.0000};{s.Unfolded.X:0.0000};{s.Unfolded.Y:0.0000};{s.EyeUnfolded.X:0.0000};{s.EyeUnfolded.Y:0.0000};{s.EyeRotation:0.0000}"));
        }

        return builder.ToString();
    }

    /// <summary>
    /// The recorded walk, unfolded through the portal, has to be one straight smooth line.
    /// </summary>
    private void AssertSmooth(List<Sample> record, string name, float direction = 1f)
    {
        Assert.That(record.Any(s => s.Space == Space.A) && record.Any(s => s.Space == Space.B),
            $"{name}: the walk did not go through the portal");

        var frameTime = (float) STiming.TickPeriod.TotalSeconds / FrameFractions.Length;
        var maxStep = MaxSpeed * frameTime + 0.01f;

        // Steps while walking at full speed, to compare every step around the crossing to.
        var crossing = record.FindIndex(s => s.Space != record[0].Space);
        var steady = new List<float>();
        for (var i = Math.Max(1, crossing - 24); i < Math.Min(record.Count, crossing + 24); i++)
        {
            steady.Add((record[i].Unfolded.X - record[i - 1].Unfolded.X) * direction);
        }

        steady.Sort();
        var typical = steady[steady.Count / 2];
        Assert.That(typical, Is.GreaterThan(0.01f), $"{name}: the player is not walking");

        Assert.Multiple(() =>
        {
            var y = record[0].Unfolded.Y;
            for (var i = 1; i < record.Count; i++)
            {
                var prev = record[i - 1];
                var cur = record[i];
                var step = (cur.Unfolded - prev.Unfolded) * direction;
                var where = $"{name}: tick {cur.Tick} frame {cur.Fraction} ({prev.Space} -> {cur.Space})";

                // Never back, never a jump.
                Assert.That(step.X, Is.GreaterThan(-0.001f), $"{where}: the player stepped back by {-step.X}");
                Assert.That(step.Length(), Is.LessThan(maxStep), $"{where}: the player jumped by {step.Length()}");
                Assert.That(MathF.Abs(cur.Unfolded.Y - y), Is.LessThan(0.05f), $"{where}: the player went sideways");

                // The camera follows exactly and never turns.
                var eyeStep = (cur.EyeUnfolded - prev.EyeUnfolded) * direction;
                Assert.That(eyeStep.X, Is.GreaterThan(-0.001f), $"{where}: the camera stepped back by {-eyeStep.X}");
                Assert.That(eyeStep.Length(), Is.LessThan(maxStep), $"{where}: the camera jumped by {eyeStep.Length()}");
                var turn = Angle.ShortestDistance(new Angle(prev.EyeRotation), new Angle(cur.EyeRotation));
                Assert.That(Math.Abs(turn.Degrees), Is.LessThan(0.1), $"{where}: the camera turned by {turn.Degrees} degrees");

                // Around the crossing the player walks at full speed: no frame where it stands still or catches up.
                if (Math.Abs(i - crossing) <= 16)
                {
                    Assert.That(step.X, Is.InRange(typical * 0.5f, typical * 1.5f),
                        $"{where}: the player moved {step.X} instead of about {typical} (hitch)");
                    Assert.That(eyeStep.X, Is.InRange(typical * 0.5f, typical * 1.5f),
                        $"{where}: the camera moved {eyeStep.X} instead of about {typical} (hitch)");
                }
            }
        });
    }

    /// <summary>
    /// After standing still for a moment, the client and the server agree on where the player is.
    /// A misprediction of the crossing would put them on different sides.
    /// </summary>
    private async Task AssertServerAgrees()
    {
        await RunTicks(15);

        MapCoordinates server = default;
        EntityUid serverMap = default;
        await Server.WaitPost(() =>
        {
            server = Transform.GetMapCoordinates(SPlayer);
            serverMap = MapSystem.GetMap(server.MapId);
        });

        await Client.WaitAssertion(() =>
        {
            var xformSys = CEntMan.System<SharedTransformSystem>();
            var client = xformSys.GetMapCoordinates(CPlayer);
            var clientMap = xformSys.GetMap(CPlayer);
            Assert.That(clientMap, Is.EqualTo(ToClient(serverMap)),
                "The client and the server disagree on which side of the portal the player is");
            Assert.That((client.Position - server.Position).Length(), Is.LessThan(0.05f),
                $"The client thinks the player is at {client.Position}, the server at {server.Position}");
        });
    }

    #endregion
}

/// <summary>
/// A viewport that only does the math of a real one, so the portal views can be worked out without a renderer.
/// </summary>
internal sealed class TestViewport(Vector2i size) : IClydeViewport
{
    public void Dispose()
    {
    }

    public long Id => -1;
    public IRenderTexture RenderTarget => null!;
    public IRenderTexture LightRenderTarget => null!;
    public IRenderTexture FovRenderTarget => null!;
    public IEye? Eye { get; set; }
    public Vector2i Size { get; } = size;
#pragma warning disable CS0067
    public event Action<ClearCachedViewportResourcesEvent>? ClearCachedResources;
#pragma warning restore CS0067
    public Color? ClearColor { get; set; }
    public bool ClearWhenMissingEye { get; set; }
    public Vector2 RenderScale { get; set; } = Vector2.One;
    public bool AutomaticRender { get; set; }

    public void Render()
    {
    }

    public MapCoordinates LocalToWorld(Vector2 point)
    {
        if (Eye == null)
            return default;

        var newPoint = (point - Size / 2f) * new Vector2(1, -1) / EyeManager.PixelsPerMeter;
        Eye.GetViewMatrixInv(out var viewMatrixInv, RenderScale);
        return new MapCoordinates(Vector2.Transform(newPoint, viewMatrixInv), Eye.Position.MapId);
    }

    public Matrix3x2 GetWorldToLocalMatrix()
    {
        if (Eye == null)
            return Matrix3x2.Identity;

        Eye.GetViewMatrix(out var viewMatrix, RenderScale * new Vector2(EyeManager.PixelsPerMeter, -EyeManager.PixelsPerMeter));
        viewMatrix.M31 += Size.X / 2f;
        viewMatrix.M32 += Size.Y / 2f;
        return viewMatrix;
    }

    public Vector2 WorldToLocal(Vector2 point)
    {
        if (Eye == null)
            return default;

        Eye.GetViewMatrix(out var viewMatrix, RenderScale);
        return Vector2.Transform(point, viewMatrix) * new Vector2(1, -1) * EyeManager.PixelsPerMeter + Size / 2f;
    }

    public void RenderScreenOverlaysBelow(IRenderHandle handle, IViewportControl control, in UIBox2i viewportBounds)
    {
    }

    public void RenderScreenOverlaysAbove(IRenderHandle handle, IViewportControl control, in UIBox2i viewportBounds)
    {
    }
}
