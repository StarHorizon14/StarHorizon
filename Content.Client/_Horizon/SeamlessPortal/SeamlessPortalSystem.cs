using System.Numerics;
using Content.Client.Eye;
using Content.Shared._Horizon.SeamlessPortal;
using Content.Shared.Movement.Pulling.Components;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Graphics;
using Robust.Shared.Map;

namespace Content.Client._Horizon.SeamlessPortal;

/// <summary>
/// Predicts walking through seamless portals and renders the other side of every nearby opening
/// into a viewport looking at the linked opening exactly like the main eye would if the openings were one.
/// <see cref="SeamlessPortalOverlay"/> then draws the part of it visible through the opening.
/// </summary>
public sealed class SeamlessPortalSystem : SharedSeamlessPortalSystem
{
    [Dependency] private readonly IClyde _clyde = default!;
    [Dependency] private readonly IEyeManager _eye = default!;
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    /// <summary>
    /// Openings further than this from the eye are not rendered.
    /// </summary>
    public const float ViewRange = 24f;

    /// <summary>
    /// How many openings can be rendered at once. Every one renders the whole screen once more.
    /// </summary>
    public const int MaxViews = 2;

    internal readonly Dictionary<EntityUid, SeamlessPortalView> Views = new();

    /// <summary>
    /// Size and render scale of the main viewport, captured by the overlay while drawing it.
    /// </summary>
    internal Vector2i MainSize;
    internal Vector2 MainRenderScale = Vector2.One;

    private readonly List<(EntityUid Portal, EntityUid Linked, float Distance)> _candidates = new();
    private readonly HashSet<EntityUid> _active = new();
    private readonly List<EntityUid> _toRemove = new();

    public override void Initialize()
    {
        base.Initialize();

        // The views have to follow the eye of this very frame, or the seam would lag behind when moving.
        UpdatesAfter.Add(typeof(Robust.Client.GameObjects.TransformSystem));
        UpdatesAfter.Add(typeof(Robust.Client.GameObjects.EyeSystem));
        UpdatesAfter.Add(typeof(EyeLerpingSystem));

        SubscribeLocalEvent<SeamlessPortalComponent, ComponentShutdown>(OnShutdown);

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

        Views.Clear();
    }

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

    private void OnShutdown(Entity<SeamlessPortalComponent> ent, ref ComponentShutdown args)
    {
        RemoveView(ent);
    }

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

        return false;
    }

    /// <summary>
    /// The cone apex is never closer to the opening than this, so the cone can't collapse
    /// or flip over when the eye is right on the opening.
    /// </summary>
    public const float MinApexDistance = 0.5f;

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

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        _active.Clear();

        var eye = _eye.CurrentEye;
        if (eye.Position.MapId != MapId.Nullspace && MainSize.X > 0 && MainSize.Y > 0)
        {
            var center = GetEyeCenter(eye);

            _candidates.Clear();
            var query = EntityQueryEnumerator<SeamlessPortalComponent, TransformComponent>();
            while (query.MoveNext(out var uid, out var portal, out var xform))
            {
                if (xform.MapID != eye.Position.MapId || !TryGetLinked((uid, portal), out var linked))
                    continue;

                var distance = (_transform.GetWorldPosition(xform) - center).Length() - portal.HalfWidth;
                if (distance > ViewRange)
                    continue;

                _candidates.Add((uid, linked.Owner, distance));
            }

            _candidates.Sort((a, b) => a.Distance.CompareTo(b.Distance));

            for (var i = 0; i < _candidates.Count && i < MaxViews; i++)
            {
                var (portal, linked, _) = _candidates[i];
                UpdateView(portal, linked, eye, center);
                _active.Add(portal);
            }
        }

        _toRemove.Clear();
        foreach (var uid in Views.Keys)
        {
            if (!_active.Contains(uid))
                _toRemove.Add(uid);
        }

        foreach (var uid in _toRemove)
        {
            RemoveView(uid);
        }
    }

    private void UpdateView(EntityUid portal, EntityUid linked, IEye mainEye, Vector2 center)
    {
        if (Views.TryGetValue(portal, out var view) && view.Viewport.Size != MainSize)
        {
            RemoveView(portal);
            view = null;
        }

        if (view == null)
        {
            var eye = new FixedEye
            {
                // The player's FOV is applied on top of the whole screen afterwards.
                DrawFov = false,
                DrawLight = true,
            };

            var viewport = _clyde.CreateViewport(MainSize, $"SeamlessPortal-{portal}");
            viewport.Eye = eye;
            viewport.ClearColor = Color.Black;
            viewport.AutomaticRender = true;

            view = new SeamlessPortalView(viewport, eye);
            Views[portal] = view;
        }

        view.Linked = linked;
        view.Viewport.RenderScale = MainRenderScale;

        // Look at the other side exactly like the main eye would if both openings were the same:
        // a world point x seen by the main eye at some pixel shows up at the same pixel as T(x) in this view.
        var (matrix, delta) = GetPortalTransform(portal, linked);
        view.Eye.Position = new MapCoordinates(Vector2.Transform(center, matrix), Transform(linked).MapID);
        view.Eye.Rotation = mainEye.Rotation - delta;
        view.Eye.Zoom = mainEye.Zoom;
        view.Eye.DrawLight = mainEye.DrawLight;
    }

    private void RemoveView(EntityUid uid)
    {
        if (!Views.Remove(uid, out var view))
            return;

        view.Viewport.Dispose();
    }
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

internal sealed class SeamlessPortalView(IClydeViewport viewport, FixedEye eye)
{
    public readonly IClydeViewport Viewport = viewport;
    public readonly FixedEye Eye = eye;
    public EntityUid Linked;
}
