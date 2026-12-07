using System.Numerics;
using Content.Client.Eye;
using Content.Shared._Horizon.SeamlessPortal;
using Content.Shared.Movement.Pulling.Components;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Graphics;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.SeamlessPortal;

/// <summary>
/// Predicts walking through seamless portals and renders the other side of the nearby openings
/// into viewports looking at the linked opening exactly like the main eye would if the openings were one.
/// <see cref="SeamlessPortalOverlay"/> then draws the part of them visible through the opening.
/// </summary>
/// <remarks>
/// Like the mirage, a portal costs nothing unless it is really seen: openings whose view cone is not on the screen
/// are not rendered at all, and a rendered view only covers the part of the screen the cone covers instead of
/// the whole screen. The other side still has to be rendered by its own eye, because it is lit by its own lights
/// and shadowed by its own walls, which only a separate light pass can give.
/// </remarks>
public sealed class SeamlessPortalSystem : SharedSeamlessPortalSystem
{
    [Dependency] private readonly IClyde _clyde = default!;
    [Dependency] private readonly IEyeManager _eye = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    /// <summary>
    /// Openings further than this from the eye are not rendered.
    /// </summary>
    public const float ViewRange = 24f;

    /// <summary>
    /// How many openings can be rendered at once.
    /// </summary>
    public const int MaxViews = 2;

    /// <summary>
    /// View render targets are allocated in steps of this many pixels, so they aren't recreated every frame
    /// while the visible part of a cone grows or shrinks.
    /// </summary>
    public const int SizeStep = 64;

    /// <summary>
    /// Extra pixels rendered around the visible part of a cone, so texture filtering at its edges has data.
    /// </summary>
    private const int Margin = 2;

    /// <summary>
    /// The cone apex is never closer to the opening than this, so the cone can't collapse
    /// or flip over when the eye is right on the opening.
    /// </summary>
    public const float MinApexDistance = 0.5f;

    /// <summary>
    /// Unused view render targets are kept this long to be reused, instead of being recreated
    /// every time an opening goes off screen and comes back.
    /// </summary>
    private static readonly TimeSpan PoolLifetime = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The views rendered this frame, by the opening they are seen through.
    /// </summary>
    public readonly Dictionary<EntityUid, SeamlessPortalView> Views = new();

    /// <summary>
    /// Linked openings close enough to the eye for their light to matter, whether their view is rendered or not.
    /// </summary>
    public readonly List<(EntityUid Portal, EntityUid Linked)> Nearby = new();

    /// <summary>
    /// The viewport of the main eye, captured by the overlay while drawing it.
    /// </summary>
    public IClydeViewport? MainViewport;

    private readonly List<SeamlessPortalView> _pool = new();
    private readonly List<Candidate> _candidates = new();
    private readonly HashSet<EntityUid> _active = new();
    private readonly List<EntityUid> _toRemove = new();
    private readonly SeamlessPortalClipper _clipper = new();
    private readonly Vector2[] _screenCone = new Vector2[4];

    public override void Initialize()
    {
        base.Initialize();

        // The views have to follow the eye of this very frame, or the seam would lag behind when moving.
        UpdatesAfter.Add(typeof(Robust.Client.GameObjects.TransformSystem));
        UpdatesAfter.Add(typeof(Robust.Client.GameObjects.EyeSystem));
        UpdatesAfter.Add(typeof(EyeLerpingSystem));

        _overlay.AddOverlay(new SeamlessPortalOverlay(EntityManager, this));
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _overlay.RemoveOverlay<SeamlessPortalOverlay>();

        foreach (var view in Views.Values)
        {
            view.Viewport.Dispose();
        }

        foreach (var view in _pool)
        {
            view.Viewport.Dispose();
        }

        Views.Clear();
        _pool.Clear();
        MainViewport = null;
    }

    #region Prediction

    protected override bool ShouldProcess(EntityUid uid)
    {
        if (_player.LocalEntity is not { } local)
            return false;

        if (uid == local)
            return true;

        // Whatever we pull or whoever pulls us is moved together with us.
        return TryComp<PullableComponent>(uid, out var pullable) && pullable.Puller == local
               || TryComp<PullerComponent>(uid, out var puller) && puller.Pulling == local;
    }

    // Left to the server, see the base.
    protected override bool CanMovePairBetweenMaps => false;

    protected override void GetSubjects(MapId map, Box2 bounds, HashSet<EntityUid> subjects)
    {
        // Only what we control is predicted, no need to look up everything around every opening.
        if (_player.LocalEntity is not { } local)
            return;

        AddSubject(local, map, bounds, subjects);

        if (TryComp<PullerComponent>(local, out var puller) && puller.Pulling is { } pulled)
            AddSubject(pulled, map, bounds, subjects);

        if (TryComp<PullableComponent>(local, out var pullable) && pullable.Puller is { } pullerUid)
            AddSubject(pullerUid, map, bounds, subjects);
    }

    private void AddSubject(EntityUid uid, MapId map, Box2 bounds, HashSet<EntityUid> subjects)
    {
        if (!TryComp(uid, out TransformComponent? xform) || xform.MapID != map)
            return;

        if (bounds.Contains(_transform.GetWorldPosition(xform)))
            subjects.Add(uid);
    }

    /// <summary>
    /// Keeps the on screen movement of a predicted teleport smooth: between two ticks the entity is drawn
    /// moving from where it was to where it is (see the client transform lerping). Without this it would be drawn
    /// moving from before the opening to after it on the old side for one more tick, and only then jump over.
    /// Instead its whole movement of this tick is carried over to the other side.
    /// </summary>
    protected override void PlaceTeleported(EntityUid uid, TransformComponent xform, MapCoordinates target, Angle worldRotation, Matrix3x2 matrix, Angle delta)
    {
        if (!_timing.IsFirstTimePredicted
            || !xform.ActivelyLerping
            || xform.LerpParent != xform.ParentUid
            || !xform.ParentUid.IsValid())
        {
            base.PlaceTeleported(uid, xform, target, worldRotation, matrix, delta);
            return;
        }

        // Where the lerp of this tick starts, in world space.
        var parentMatrix = _transform.GetWorldMatrix(xform.ParentUid);
        var parentRot = _transform.GetWorldRotation(xform.ParentUid);
        var startLocal = xform.NextPosition != null ? xform.PrevPosition : xform.LocalPosition;
        var startRot = parentRot + (xform.NextRotation != null ? xform.PrevRotation : xform.LocalRotation);
        var start = Vector2.Transform(startLocal, parentMatrix);

        // Move it to where the lerp starts as seen through the portal, without lerping...
        _transform.SetMapCoordinates((uid, xform), new MapCoordinates(Vector2.Transform(start, matrix), target.MapId));
        _transform.SetWorldRotationNoLerp((uid, xform), startRot + delta);

        // ...then lerp from there to where it really ends up. The lerp has to restart from the current position,
        // even if the parent didn't change.
        xform.LerpParent = EntityUid.Invalid;

        var (_, newParentRot, newParentInv) = _transform.GetWorldPositionRotationInvMatrix(xform.ParentUid);
        _transform.SetLocalPositionRotation(uid, Vector2.Transform(target.Position, newParentInv), worldRotation - newParentRot, xform);
    }

    #endregion

    #region Views

    /// <summary>
    /// Whether the viewport is one of the portal viewports. Used to stop portals from rendering inside portals.
    /// </summary>
    public bool IsPortalViewport(IClydeViewport viewport)
    {
        foreach (var view in Views.Values)
        {
            if (view.Viewport == viewport)
                return true;
        }

        foreach (var view in _pool)
        {
            if (view.Viewport == viewport)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Area visible through an opening: everything between the opening and the rays going from the apex
    /// through its ends. Built from the opening, not the eye itself, so it stays stable while standing in it.
    /// </summary>
    public SeamlessPortalViewCone GetViewCone(Entity<SeamlessPortalComponent> portal, Vector2 eyeCenter, float reach)
    {
        var (pos, rot) = _transform.GetWorldPositionRotation(portal);
        var eyeLocal = (-rot).RotateVec(eyeCenter - pos);

        // The side the player is on is the side teleporting goes by, the eye may lag a bit behind.
        float side;
        if (_player.LocalEntity is { } local
            && TryComp<SeamlessPortalTravelerComponent>(local, out var traveler)
            && traveler.Portal == portal.Owner)
        {
            side = traveler.Side;
        }
        else
        {
            side = eyeLocal.Y >= 0f ? 1f : -1f;
        }

        var apex = new Vector2(eyeLocal.X, side * MathF.Max(MathF.Abs(eyeLocal.Y), MinApexDistance));
        var a = new Vector2(-portal.Comp.HalfWidth, 0f);
        var b = new Vector2(portal.Comp.HalfWidth, 0f);
        var farA = a + Vector2.Normalize(a - apex) * reach;
        var farB = b + Vector2.Normalize(b - apex) * reach;

        return new SeamlessPortalViewCone(pos, rot, side, apex, a, b, farA, farB);
    }

    /// <summary>
    /// The point the main eye looks at.
    /// </summary>
    public static Vector2 GetEyeCenter(IEye eye)
    {
        return eye.Position.Position + eye.Offset;
    }

    /// <summary>
    /// Distance from the opening at which anything is surely off screen.
    /// </summary>
    public static float GetReach(Box2 worldAABB, Vector2 eyeCenter)
    {
        return (worldAABB.Size.Length() + (worldAABB.Center - eyeCenter).Length()) * 2f;
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        _active.Clear();
        Nearby.Clear();

        var eye = _eye.CurrentEye;
        var main = MainViewport;
        var visible = main != null
                      && main.Eye == eye
                      && eye.Position.MapId != MapId.Nullspace
                      && main.Size.X > 0
                      && main.Size.Y > 0;

        if (visible)
        {
            FindVisible(main!, eye);

            for (var i = 0; i < _candidates.Count && i < MaxViews; i++)
            {
                _active.Add(_candidates[i].Portal);
            }
        }

        // Release first, so a view that just went out of sight hands its render target to one that came into sight,
        // like when walking through: creating a new viewport can take a long time.
        _toRemove.Clear();
        foreach (var uid in Views.Keys)
        {
            if (!_active.Contains(uid))
                _toRemove.Add(uid);
        }

        foreach (var uid in _toRemove)
        {
            ReleaseView(uid);
        }

        if (visible)
        {
            for (var i = 0; i < _candidates.Count && i < MaxViews; i++)
            {
                UpdateView(main!, eye, _candidates[i]);
            }
        }

        // Forget render targets that went unused for a while.
        var now = _timing.RealTime;
        for (var i = _pool.Count - 1; i >= 0; i--)
        {
            if (now - _pool[i].ReleasedAt < PoolLifetime)
                continue;

            _pool[i].Viewport.Dispose();
            _pool.RemoveAt(i);
        }
    }

    /// <summary>
    /// Fills <see cref="_candidates"/> with the openings whose view cone is on screen, closest first,
    /// and <see cref="Nearby"/> with every linked opening in range.
    /// </summary>
    private void FindVisible(IClydeViewport main, IEye eye)
    {
        _candidates.Clear();

        var center = GetEyeCenter(eye);
        var size = (Vector2) main.Size;
        var screen = Box2.FromDimensions(Vector2.Zero, size);

        var worldAABB = new Box2(main.LocalToWorld(Vector2.Zero).Position, main.LocalToWorld(Vector2.Zero).Position)
            .ExtendToContain(main.LocalToWorld(new Vector2(size.X, 0f)).Position)
            .ExtendToContain(main.LocalToWorld(size).Position)
            .ExtendToContain(main.LocalToWorld(new Vector2(0f, size.Y)).Position);
        var reach = GetReach(worldAABB, center);

        var query = EntityQueryEnumerator<SeamlessPortalComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var portal, out var xform))
        {
            if (xform.MapID != eye.Position.MapId || !TryGetLinked((uid, portal), out var linked))
                continue;

            var distance = (_transform.GetWorldPosition(xform) - center).Length() - portal.HalfWidth;
            if (distance > ViewRange)
                continue;

            Nearby.Add((uid, linked.Owner));

            // Only what is visible through the opening on the screen gets rendered.
            var cone = GetViewCone((uid, portal), center, reach);
            _screenCone[0] = main.WorldToLocal(cone.ToWorld(cone.A));
            _screenCone[1] = main.WorldToLocal(cone.ToWorld(cone.B));
            _screenCone[2] = main.WorldToLocal(cone.ToWorld(cone.FarB));
            _screenCone[3] = main.WorldToLocal(cone.ToWorld(cone.FarA));

            _clipper.Set(_screenCone);
            _clipper.ClipToBox(screen);
            if (_clipper.Count < 3)
                continue;

            var bounds = _clipper.GetBounds();
            if (bounds.Width < 1f || bounds.Height < 1f)
                continue;

            _candidates.Add(new Candidate(uid, linked.Owner, distance, cone, bounds));
        }

        _candidates.Sort(static (a, b) => a.Distance.CompareTo(b.Distance));
    }

    private void UpdateView(IClydeViewport main, IEye mainEye, Candidate candidate)
    {
        var (portal, linked, _, cone, bounds) = candidate;

        // Pixels of the main viewport the view has to cover.
        var needed = new Vector2i(
            Math.Min((int) MathF.Ceiling(bounds.Width) + Margin * 2, main.Size.X),
            Math.Min((int) MathF.Ceiling(bounds.Height) + Margin * 2, main.Size.Y));

        if (Views.TryGetValue(portal, out var view) && !Fits(view.Viewport.Size, needed, main.Size))
        {
            ReleaseView(portal);
            view = null;
        }

        view ??= TakeView(needed, main.Size);
        Views[portal] = view;

        view.Linked = linked;
        view.Cone = cone;
        view.Viewport.AutomaticRender = true;
        view.Viewport.RenderScale = main.RenderScale;

        // Whole pixels, so the view lines up with the pixels of the main viewport and isn't resampled.
        var viewSize = (Vector2) view.Viewport.Size;
        var origin = new Vector2(
            MathF.Floor(bounds.Center.X - viewSize.X / 2f),
            MathF.Floor(bounds.Center.Y - viewSize.Y / 2f));
        view.Origin = origin;

        // Look at the other side exactly like the main eye would if both openings were the same:
        // a world point x seen by the main eye at some pixel shows up at the same pixel as T(x) in this view,
        // shifted by the origin of the view.
        var lookAt = main.LocalToWorld(origin + viewSize / 2f).Position;
        var (matrix, delta) = GetPortalTransform(portal, linked);
        view.Eye.Position = new MapCoordinates(Vector2.Transform(lookAt, matrix), Transform(linked).MapID);
        view.Eye.Rotation = mainEye.Rotation - delta;
        view.Eye.Zoom = mainEye.Zoom;
        view.Eye.DrawLight = mainEye.DrawLight;
    }

    /// <summary>
    /// Size of the render target for a view that has to cover <paramref name="needed"/> pixels.
    /// </summary>
    public static Vector2i GetTargetSize(Vector2i needed, Vector2i max)
    {
        return new Vector2i(
            Math.Min(RoundUp(needed.X), max.X),
            Math.Min(RoundUp(needed.Y), max.Y));
    }

    /// <summary>
    /// Whether a render target of <paramref name="size"/> can be used for a view covering <paramref name="needed"/> pixels,
    /// without being so big that a lot of it is rendered for nothing.
    /// </summary>
    public static bool Fits(Vector2i size, Vector2i needed, Vector2i max)
    {
        var target = GetTargetSize(needed, max);
        return size.X >= needed.X
               && size.Y >= needed.Y
               && size.X <= Math.Max(target.X * 2, SizeStep)
               && size.Y <= Math.Max(target.Y * 2, SizeStep);
    }

    private static int RoundUp(int value)
    {
        return Math.Max(SizeStep, (value + SizeStep - 1) / SizeStep * SizeStep);
    }

    private SeamlessPortalView TakeView(Vector2i needed, Vector2i max)
    {
        for (var i = 0; i < _pool.Count; i++)
        {
            var pooled = _pool[i];
            if (!Fits(pooled.Viewport.Size, needed, max))
                continue;

            _pool.RemoveAt(i);
            return pooled;
        }

        var size = GetTargetSize(needed, max);
        var eye = new FixedEye
        {
            // The player's FOV is applied on top of the whole screen afterwards.
            DrawFov = false,
            DrawLight = true,
        };

        var viewport = _clyde.CreateViewport(size, $"SeamlessPortal-{size.X}x{size.Y}");
        viewport.Eye = eye;
        viewport.ClearColor = Color.Black;

        return new SeamlessPortalView(viewport, eye);
    }

    private void ReleaseView(EntityUid portal)
    {
        if (!Views.Remove(portal, out var view))
            return;

        view.Viewport.AutomaticRender = false;
        view.ReleasedAt = _timing.RealTime;
        _pool.Add(view);
    }

    #endregion

    private readonly record struct Candidate(EntityUid Portal, EntityUid Linked, float Distance, SeamlessPortalViewCone Cone, Box2 Bounds);
}

/// <summary>
/// See <see cref="SeamlessPortalSystem.GetViewCone"/>. Points are in the frame of the opening
/// (X along it, Y away from it), <see cref="Side"/> is the side of the apex.
/// </summary>
public readonly record struct SeamlessPortalViewCone(
    Vector2 PortalPos,
    Angle PortalRot,
    float Side,
    Vector2 Apex,
    Vector2 A,
    Vector2 B,
    Vector2 FarA,
    Vector2 FarB)
{
    public Vector2 ToWorld(Vector2 local)
    {
        return PortalPos + PortalRot.RotateVec(local);
    }

    public Vector2 ToLocal(Vector2 world)
    {
        return (-PortalRot).RotateVec(world - PortalPos);
    }
}

public sealed class SeamlessPortalView(IClydeViewport viewport, FixedEye eye)
{
    public readonly IClydeViewport Viewport = viewport;
    public readonly FixedEye Eye = eye;
    public EntityUid Linked;

    /// <summary>
    /// The cone the view is seen through this frame.
    /// </summary>
    public SeamlessPortalViewCone Cone;

    /// <summary>
    /// Pixel of the main viewport at the top left corner of this view.
    /// </summary>
    public Vector2 Origin;

    public TimeSpan ReleasedAt;
}
