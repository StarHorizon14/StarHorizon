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
    private readonly List<Vector2> _clipIn = new();
    private readonly List<Vector2> _clipOut = new();
    private readonly Vector2[] _cone = new Vector2[4];
    private readonly Vector2[] _corners = new Vector2[4];
    private readonly Vector2[] _quad = new Vector2[4];
    private readonly Vector2[] _boxCorners = new Vector2[4];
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

        _portal.MainSize = args.Viewport.Size;
        _portal.MainRenderScale = args.Viewport.RenderScale;

        return _portal.Views.Count > 0;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (args.Viewport.Eye is not { } eye)
            return;

        var handle = args.WorldHandle;
        var eyeCenter = SeamlessPortalSystem.GetEyeCenter(eye);
        var size = args.Viewport.Size;
        var shade = eye.DrawFov;

        if (!Color.TryParse(_cfg.GetCVar(CVars.RenderFOVColor), out var shadeColor))
            shadeColor = Color.Black;

        // Anything going this far from the opening is surely out of the screen.
        var reach = (args.WorldAABB.Size.Length() + (args.WorldAABB.Center - eyeCenter).Length()) * 2f;

        handle.UseShader(_shader);

        // The view through every opening, shaded by the walls of the other side.
        foreach (var (uid, view) in _portal.Views)
        {
            if (!TryGetCone(uid, args, eyeCenter, reach, out var portal, out var cone)
                || view.Viewport.Size != size)
                continue;

            SetVertex(0, cone.ToWorld(cone.A), args.Viewport, size);
            SetVertex(1, cone.ToWorld(cone.B), args.Viewport, size);
            SetVertex(2, cone.ToWorld(cone.FarB), args.Viewport, size);
            SetVertex(3, cone.ToWorld(cone.FarA), args.Viewport, size);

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
            foreach (var uid in _portal.Views.Keys)
            {
                if (TryGetCone(uid, args, eyeCenter, reach, out _, out var cone))
                    DrawNearShadows(handle, args, cone, reach, shadeColor);
            }
        }

        handle.UseShader(null);
        handle.SetTransform(Matrix3x2.Identity);
    }

    private bool TryGetCone(EntityUid uid, in OverlayDrawArgs args, Vector2 eyeCenter, float reach,
        out SeamlessPortalComponent portal, out SeamlessPortalViewCone cone)
    {
        cone = default;
        portal = default!;

        if (!_entManager.TryGetComponent(uid, out SeamlessPortalComponent? comp)
            || !_entManager.TryGetComponent<TransformComponent>(uid, out var xform)
            || xform.MapID != args.MapId)
            return false;

        portal = comp;
        cone = _portal.GetViewCone((uid, comp), eyeCenter, reach);

        _cone[0] = cone.ToWorld(cone.A);
        _cone[1] = cone.ToWorld(cone.B);
        _cone[2] = cone.ToWorld(cone.FarB);
        _cone[3] = cone.ToWorld(cone.FarA);
        return true;
    }

    private void SetVertex(int index, Vector2 world, IClydeViewport viewport, Vector2i size)
    {
        // The portal view covers the screen exactly like the main viewport does, so the texture coordinate
        // of a point is its position on the screen. Render targets have their origin in the bottom left.
        var screen = viewport.WorldToLocal(world);
        var uv = new Vector2(screen.X / size.X, 1f - screen.Y / size.Y);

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
        _clipIn.Clear();
        _clipIn.AddRange(_cone);
        ClipToBox(args.WorldAABB);
        if (_clipIn.Count < 3)
            return;

        var (toOther, _) = _portal.GetPortalTransform(portal, linked);
        var (fromOther, _) = _portal.GetPortalTransform(linked, portal);

        var bounds = Box2.FromTwoPoints(Vector2.Transform(_clipIn[0], toOther), Vector2.Transform(_clipIn[0], toOther));
        foreach (var point in _clipIn)
        {
            bounds = bounds.ExtendToContain(Vector2.Transform(point, toOther));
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
        var box = occluder.Comp.BoundingBox;

        _corners[0] = Vector2.Transform(box.TopLeft, matrix);
        _corners[1] = Vector2.Transform(box.TopRight, matrix);
        _corners[2] = Vector2.Transform(box.BottomRight, matrix);
        _corners[3] = _corners[0] + _corners[2] - _corners[1];
        return true;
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
        if (PointInQuad(source, _corners))
            return;

        for (var i = 0; i < 4; i++)
        {
            // North, east, south, west.
            var dir = i switch
            {
                0 => OccluderComponent.OccluderDir.North,
                1 => OccluderComponent.OccluderDir.East,
                2 => OccluderComponent.OccluderDir.South,
                _ => OccluderComponent.OccluderDir.West,
            };

            if ((occluder.Occluding & dir) != 0)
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
        _clipIn.Clear();
        _clipIn.AddRange(polygon);
        ClipToConvex(_cone);

        if (_clipIn.Count < 3)
            return;

        // No stackalloc, the content sandbox doesn't allow it.
        if (_fillPoints.Length < _clipIn.Count)
            _fillPoints = new Vector2[_clipIn.Count * 2];

        _clipIn.CopyTo(_fillPoints);
        handle.DrawPrimitives(DrawPrimitiveTopology.TriangleFan, new ReadOnlySpan<Vector2>(_fillPoints, 0, _clipIn.Count), color);
    }

    #endregion

    #region Clipping

    /// <summary>
    /// Sutherland–Hodgman: clips <see cref="_clipIn"/> by a convex polygon, the result is left in <see cref="_clipIn"/>.
    /// </summary>
    private void ClipToConvex(Vector2[] clip)
    {
        // Winding of the clip polygon, so "inside" is known for every edge.
        var area = 0f;
        for (var i = 0; i < clip.Length; i++)
        {
            var a = clip[i];
            var b = clip[(i + 1) % clip.Length];
            area += a.X * b.Y - b.X * a.Y;
        }

        var winding = area >= 0f ? 1f : -1f;

        for (var i = 0; i < clip.Length && _clipIn.Count > 0; i++)
        {
            ClipByEdge(clip[i], clip[(i + 1) % clip.Length], winding);
        }
    }

    private void ClipToBox(Box2 box)
    {
        _boxCorners[0] = box.BottomLeft;
        _boxCorners[1] = box.BottomRight;
        _boxCorners[2] = box.TopRight;
        _boxCorners[3] = box.TopLeft;

        for (var i = 0; i < 4 && _clipIn.Count > 0; i++)
        {
            ClipByEdge(_boxCorners[i], _boxCorners[(i + 1) % 4], 1f);
        }
    }

    private void ClipByEdge(Vector2 a, Vector2 b, float winding)
    {
        _clipOut.Clear();

        for (var i = 0; i < _clipIn.Count; i++)
        {
            var cur = _clipIn[i];
            var prev = _clipIn[(i + _clipIn.Count - 1) % _clipIn.Count];
            var curSide = Cross(b - a, cur - a) * winding;
            var prevSide = Cross(b - a, prev - a) * winding;

            if (curSide >= 0f)
            {
                if (prevSide < 0f)
                    _clipOut.Add(Intersect(prev, cur, prevSide, curSide));

                _clipOut.Add(cur);
            }
            else if (prevSide >= 0f)
            {
                _clipOut.Add(Intersect(prev, cur, prevSide, curSide));
            }
        }

        _clipIn.Clear();
        _clipIn.AddRange(_clipOut);
    }

    private static Vector2 Intersect(Vector2 from, Vector2 to, float fromSide, float toSide)
    {
        var t = fromSide / (fromSide - toSide);
        return from + (to - from) * t;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static bool PointInQuad(Vector2 point, Vector2[] quad)
    {
        var sign = 0f;
        for (var i = 0; i < 4; i++)
        {
            var cross = Cross(quad[(i + 1) % 4] - quad[i], point - quad[i]);
            if (MathF.Abs(cross) < 0.0001f)
                continue;

            if (sign == 0f)
                sign = MathF.Sign(cross);
            else if (MathF.Sign(cross) != sign)
                return false;
        }

        return true;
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
                || !_portal.Views.ContainsKey(portalUid)
                || !_entManager.TryGetComponent(portalUid, out SeamlessPortalComponent? portal))
                continue;

            // Only what is on the same side as the eye can stick into the view through the opening,
            // whatever is on the other side is somewhere else as far as the eye is concerned.
            var cone = _portal.GetViewCone((portalUid, portal), eyeCenter, reach);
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
