using System.Numerics;
using Content.Shared._Horizon.SeamlessPortal;
using Content.Shared.Examine;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared;
using Robust.Shared.Configuration;
using Robust.Shared.Enums;
using Robust.Shared.Graphics;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.SeamlessPortal;

/// <summary>
/// Draws the other side of seamless portals into the area visible through their openings
/// (see <see cref="SeamlessPortalSystem.GetViewCone"/>).
/// </summary>
/// <remarks>
/// Drawn after the engine applied the FOV, because the engine FOV is computed from the walls that are really
/// behind the opening. Occlusion inside the view cone is done here instead, from the same occluders the engine uses:
/// walls in front of the opening shade the cone from the eye, walls on the other side shade it from where the eye
/// would be on that side. Walls themselves stay visible, whatever is behind them is shaded, same as the engine FOV.
/// </remarks>
public sealed class SeamlessPortalOverlay : Overlay
{
    private static readonly ProtoId<ShaderPrototype> UnshadedShader = "unshaded";

    /// <summary>
    /// Occluders have to stick at least this far into a side of an opening to count for it.
    /// </summary>
    private const float SideEpsilon = 0.01f;

    private readonly IEntityManager _entManager;
    private readonly IEyeManager _eye;
    private readonly IConfigurationManager _cfg;
    private readonly SeamlessPortalSystem _portal;
    private readonly SharedTransformSystem _transform;
    private readonly SpriteSystem _sprite;
    private readonly EntityLookupSystem _lookup;
    private readonly ExamineSystemShared _examine;
    private readonly ShaderInstance _shader;

    private readonly DrawVertexUV2D[] _vertices = new DrawVertexUV2D[4];
    private readonly HashSet<Entity<OccluderComponent>> _occluders = new();
    private readonly SeamlessPortalClipper _clipper = new();
    private readonly Vector2[] _cone = new Vector2[4];
    private readonly Vector2[] _corners = new Vector2[4];
    private readonly Vector2[] _quad = new Vector2[4];
    private Vector2[] _fillPoints = new Vector2[16];

    public override OverlaySpace Space => OverlaySpace.WorldSpace;

    public SeamlessPortalOverlay(IEntityManager entManager, SeamlessPortalSystem portal)
    {
        _entManager = entManager;
        _portal = portal;
        _eye = IoCManager.Resolve<IEyeManager>();
        _cfg = IoCManager.Resolve<IConfigurationManager>();
        _transform = entManager.System<SharedTransformSystem>();
        _sprite = entManager.System<SpriteSystem>();
        _lookup = entManager.System<EntityLookupSystem>();
        _examine = entManager.System<ExamineSystemShared>();
        _shader = IoCManager.Resolve<IPrototypeManager>().Index(UnshadedShader).Instance();
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        // Don't draw portals inside of portals, and only draw them for the main eye they were rendered for.
        if (_portal.IsPortalViewport(args.Viewport) || args.Viewport.Eye != _eye.CurrentEye)
            return false;

        // The system works out what is visible from this viewport for the next frames.
        _portal.MainViewport = args.Viewport;

        return _portal.Views.Count > 0;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (args.Viewport.Eye is not { } eye)
            return;

        var handle = args.WorldHandle;
        var eyeCenter = SeamlessPortalSystem.GetEyeCenter(eye);
        var shade = eye.DrawFov;

        if (!Color.TryParse(_cfg.GetCVar(CVars.RenderFOVColor), out var shadeColor))
            shadeColor = Color.Black;

        var reach = SeamlessPortalSystem.GetReach(args.WorldAABB, eyeCenter);

        handle.UseShader(_shader);

        // The view through every opening, shaded by the walls of the other side.
        foreach (var (uid, view) in _portal.Views)
        {
            if (!TryUseCone(uid, view, args, out var portal))
                continue;

            var cone = view.Cone;
            SetVertex(0, cone.ToWorld(cone.A), args.Viewport, view);
            SetVertex(1, cone.ToWorld(cone.B), args.Viewport, view);
            SetVertex(2, cone.ToWorld(cone.FarB), args.Viewport, view);
            SetVertex(3, cone.ToWorld(cone.FarA), args.Viewport, view);

            handle.DrawPrimitives(DrawPrimitiveTopology.TriangleFan, view.Viewport.RenderTarget.Texture, _vertices);

            if (shade)
                DrawFarShadows(handle, args, (uid, portal), view.Linked, cone, reach, shadeColor);
        }

        handle.UseShader(null);
        DrawTravelers(args, eye, eyeCenter, reach, shade);
        handle.UseShader(_shader);

        // Walls in front of the openings shade the view through them, including the travelers drawn on top.
        if (shade)
        {
            foreach (var (uid, view) in _portal.Views)
            {
                if (TryUseCone(uid, view, args, out _))
                    DrawNearShadows(handle, args, view.Cone, reach, shadeColor);
            }
        }

        handle.UseShader(null);
        handle.SetTransform(Matrix3x2.Identity);
    }

    /// <summary>
    /// Makes the cone of the view, worked out by the system this frame, the one shadows are clipped to.
    /// </summary>
    private bool TryUseCone(EntityUid uid, SeamlessPortalView view, in OverlayDrawArgs args, out SeamlessPortalComponent portal)
    {
        portal = default!;

        if (!_entManager.TryGetComponent(uid, out SeamlessPortalComponent? comp)
            || !_entManager.TryGetComponent<TransformComponent>(uid, out var xform)
            || xform.MapID != args.MapId)
            return false;

        portal = comp;
        var cone = view.Cone;
        _cone[0] = cone.ToWorld(cone.A);
        _cone[1] = cone.ToWorld(cone.B);
        _cone[2] = cone.ToWorld(cone.FarB);
        _cone[3] = cone.ToWorld(cone.FarA);
        return true;
    }

    private void SetVertex(int index, Vector2 world, IClydeViewport viewport, SeamlessPortalView view)
    {
        // The portal view covers a part of the screen exactly like the main viewport does, so the texture coordinate
        // of a point is its position on the screen relative to the view. Render targets have their origin in the bottom left.
        var local = viewport.WorldToLocal(world) - view.Origin;
        var size = (Vector2) view.Viewport.Size;
        var uv = new Vector2(local.X / size.X, 1f - local.Y / size.Y);

        _vertices[index] = new DrawVertexUV2D(world, uv);
    }

    #region Shadows

    /// <summary>
    /// Shades the view cone with the walls on the other side, as seen from where the eye would be over there.
    /// Walls behind the linked opening (on the side the eye looks from) don't count.
    /// </summary>
    private void DrawFarShadows(DrawingHandleWorld handle, in OverlayDrawArgs args, Entity<SeamlessPortalComponent> portal,
        EntityUid linked, SeamlessPortalViewCone cone, float reach, Color color)
    {
        if (!_entManager.TryGetComponent<TransformComponent>(linked, out var linkedXform)
            || linkedXform.MapID == MapId.Nullspace)
            return;

        // Only the part of the cone on the screen matters.
        _clipper.Set(_cone);
        _clipper.ClipToBox(args.WorldAABB);
        if (_clipper.Count < 3)
            return;

        var (toOther, _) = _portal.GetPortalTransform(portal, linked);
        var (fromOther, _) = _portal.GetPortalTransform(linked, portal);

        var points = _clipper.Points;
        var first = Vector2.Transform(points[0], toOther);
        var bounds = new Box2(first, first);
        for (var i = 1; i < points.Count; i++)
        {
            bounds = bounds.ExtendToContain(Vector2.Transform(points[i], toOther));
        }

        var apex = Vector2.Transform(cone.ToWorld(cone.Apex), toOther);
        var (linkedPos, linkedRot) = _transform.GetWorldPositionRotation(linkedXform);

        _occluders.Clear();
        _lookup.GetEntitiesIntersecting(linkedXform.MapID, bounds, _occluders, LookupFlags.Static | LookupFlags.Sundries);

        foreach (var occluder in _occluders)
        {
            if (!GetCorners(occluder))
                continue;

            // Has to reach into the far side of the linked opening, the one the cone looks into.
            var reachesFar = false;
            for (var i = 0; i < 4; i++)
            {
                var local = (-linkedRot).RotateVec(_corners[i] - linkedPos);
                if (-cone.Side * local.Y > SideEpsilon)
                {
                    reachesFar = true;
                    break;
                }
            }

            if (!reachesFar)
                continue;

            DrawOccluderShadow(handle, occluder.Comp, apex, reach, color, fromOther);
        }
    }

    /// <summary>
    /// Shades the view cone with the walls on the side of the eye, like the engine FOV would without the portal.
    /// </summary>
    private void DrawNearShadows(DrawingHandleWorld handle, in OverlayDrawArgs args, SeamlessPortalViewCone cone, float reach, Color color)
    {
        var apex = cone.ToWorld(cone.Apex);
        var bounds = Box2.FromTwoPoints(apex, cone.ToWorld(cone.A))
            .ExtendToContain(cone.ToWorld(cone.B))
            .Enlarged(1f);

        _occluders.Clear();
        _lookup.GetEntitiesIntersecting(args.MapId, bounds, _occluders, LookupFlags.Static | LookupFlags.Sundries);

        foreach (var occluder in _occluders)
        {
            if (!GetCorners(occluder))
                continue;

            // Has to stick out on the side of the eye, walls really behind the opening are replaced by the portal view.
            var reachesNear = false;
            for (var i = 0; i < 4; i++)
            {
                if (cone.Side * cone.ToLocal(_corners[i]).Y > SideEpsilon)
                {
                    reachesNear = true;
                    break;
                }
            }

            if (!reachesNear)
                continue;

            DrawOccluderShadow(handle, occluder.Comp, apex, reach, color, Matrix3x2.Identity);
        }
    }

    /// <summary>
    /// World corners of an occluder, in the same order the engine uses: top left, top right, bottom right, bottom left.
    /// </summary>
    private bool GetCorners(Entity<OccluderComponent> occluder)
    {
        if (!occluder.Comp.Enabled || !_entManager.TryGetComponent<TransformComponent>(occluder, out var xform))
            return false;

        var matrix = _transform.GetWorldMatrix(xform);
        var box = occluder.Comp.LocalBounds; // engine 287: occluders are polygons, use their bounds

        _corners[0] = Vector2.Transform(box.TopLeft, matrix);
        _corners[1] = Vector2.Transform(box.TopRight, matrix);
        _corners[2] = Vector2.Transform(box.BottomRight, matrix);
        _corners[3] = _corners[0] + _corners[2] - _corners[1];
        return true;
    }

    /// <summary>
    /// Engine 287: <see cref="OccluderComponent.OccludingEdges"/> has one bit per polygon edge, in the order the
    /// engine walks the polygon (clockwise). Finds the edge from <paramref name="a"/> to <paramref name="b"/>
    /// (local space) and says if it is shared with a neighboring occluder.
    /// </summary>
    private static bool IsSharedEdge(OccluderComponent occluder, Vector2 a, Vector2 b)
    {
        var polygon = occluder.Polygon;
        var n = polygon.Length;
        if (n < 3)
            return false;

        var area = 0f;
        for (var i = 0; i < n; i++)
        {
            var j = (i + 1) % n;
            area += polygon[i].X * polygon[j].Y - polygon[i].Y * polygon[j].X;
        }

        var clockwise = area < 0f;
        for (var i = 0; i < n; i++)
        {
            var p = polygon[clockwise ? i : n - 1 - i];
            var q = polygon[clockwise ? (i + 1) % n : n - 1 - (i + 1) % n];
            var match = (p - a).LengthSquared() < 1e-6f && (q - b).LengthSquared() < 1e-6f
                        || (p - b).LengthSquared() < 1e-6f && (q - a).LengthSquared() < 1e-6f;
            if (match)
                return (occluder.OccludingEdges & (1 << i)) != 0;
        }

        return false;
    }

    /// <summary>
    /// Shades everything behind the occluder in <see cref="_corners"/> as seen from <paramref name="source"/>,
    /// clipped to the view cone. Faces shared with a neighboring occluder are skipped, like the engine does.
    /// </summary>
    private void DrawOccluderShadow(DrawingHandleWorld handle, OccluderComponent occluder, Vector2 source, float reach,
        Color color, Matrix3x2 toCone)
    {
        var center = (_corners[0] + _corners[2]) / 2f;

        // The eye inside of a wall doesn't get to see anything special.
        if (SeamlessPortalClipper.PointInQuad(source, _corners))
            return;

        var box = occluder.LocalBounds;
        for (var i = 0; i < 4; i++)
        {
            // North, east, south, west: the same corner order as GetCorners.
            var (a, b) = i switch
            {
                0 => (box.TopLeft, box.TopRight),
                1 => (box.TopRight, box.BottomRight),
                2 => (box.BottomRight, box.BottomLeft),
                _ => (box.BottomLeft, box.TopLeft),
            };

            if (IsSharedEdge(occluder, a, b))
                continue;

            var p = _corners[i];
            var q = _corners[(i + 1) % 4];
            var mid = (p + q) / 2f;
            var normal = new Vector2(q.Y - p.Y, p.X - q.X);
            if (Vector2.Dot(normal, mid - center) < 0f)
                normal = -normal;

            // Only faces turned away from the source cast the shadow, so the wall itself stays visible.
            if (Vector2.Dot(normal, mid - source) <= 0f)
                continue;

            var farP = p + Vector2.Normalize(p - source) * reach;
            var farQ = q + Vector2.Normalize(q - source) * reach;

            _quad[0] = Vector2.Transform(p, toCone);
            _quad[1] = Vector2.Transform(q, toCone);
            _quad[2] = Vector2.Transform(farQ, toCone);
            _quad[3] = Vector2.Transform(farP, toCone);

            FillClipped(handle, _quad, color);
        }
    }

    private void FillClipped(DrawingHandleWorld handle, Vector2[] polygon, Color color)
    {
        _clipper.Set(polygon);
        _clipper.ClipToConvex(_cone);

        var count = _clipper.Count;
        if (count < 3)
            return;

        // No stackalloc, the content sandbox doesn't allow it.
        if (_fillPoints.Length < count)
            _fillPoints = new Vector2[count * 2];

        _clipper.CopyTo(_fillPoints);
        handle.DrawPrimitives(DrawPrimitiveTopology.TriangleFan, new ReadOnlySpan<Vector2>(_fillPoints, 0, count), color);
    }

    #endregion

    /// <summary>
    /// Draws everything that is halfway through an opening on top of the portal view again,
    /// so the part of it that already crossed the line stays visible and walking in looks continuous.
    /// </summary>
    private void DrawTravelers(in OverlayDrawArgs args, IEye eye, Vector2 eyeCenter, float reach, bool shade)
    {
        var handle = args.WorldHandle;
        var eyeCoords = new MapCoordinates(eyeCenter, args.MapId);

        var query = _entManager.EntityQueryEnumerator<SeamlessPortalTravelerComponent, SpriteComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var traveler, out var sprite, out var xform))
        {
            if (xform.MapID != args.MapId
                || !sprite.Visible
                || traveler.Portal is not { } portalUid
                || !_portal.Views.TryGetValue(portalUid, out var view))
                continue;

            // Only what is on the same side as the eye can stick into the view through the opening,
            // whatever is on the other side is somewhere else as far as the eye is concerned.
            var cone = view.Cone;
            var (pos, rot) = _transform.GetWorldPositionRotation(xform);
            var local = cone.ToLocal(pos);
            if (MathF.Sign(cone.Side) != traveler.Side || MathF.Abs(local.Y) > 1f)
                continue;

            // The engine FOV already hid it, don't draw it again on top.
            if (shade && !_examine.InRangeUnOccluded(eyeCoords, new MapCoordinates(pos, args.MapId), reach, e => e == uid))
                continue;

            _sprite.RenderSprite((uid, sprite), handle, eye.Rotation, rot, pos);
        }
    }
}
