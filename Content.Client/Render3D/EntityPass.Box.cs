using System.Numerics;
using Robust.Client.GameObjects;
using Robust.Shared.Graphics.RSI;

namespace Content.Client.Render3D;

// StarHorizon: Box mode. A machine, locker, crate or vending machine stands as a solid box instead of a card. The art of a
// 2D sprite is seen from the front and a little from above, so the top rows of its opaque part become the top of the box,
// the rest its front; the sides take the edge columns of the front, darker, and the back the front itself, darker still.
// Only the faces turned towards the camera are added: the box is convex and opaque, so they never cover each other.
public sealed partial class EntityPass
{
    /// <summary>Part of the art's height that shows the top of the thing.</summary>
    private const float BoxTopRows = 0.22f;

    /// <summary>Depth of a box that has no shape rule.</summary>
    private const float BoxDefaultDepth = 0.6f;

    /// <summary>Where on the sprite the side columns are taken, as a part of the art's width from its edge.</summary>
    private const float BoxSideColumn = 0.04f;

    /// <summary>Art wider than this (in tiles) is a machine of several tiles, and its box is as deep as it is wide.</summary>
    private const float BigBoxWidth = 1.2f;

    private const float BigBoxMaxDepth = 4f;

    private Vector4 BoxArt(SpriteComponent sprite, Box2 bounds, RsiDirection direction = RsiDirection.South)
    {
        var full = new Vector4(0f, 0f, 1f, 1f);
        if (_opaque.Local(sprite, direction) is not { } local || bounds.Width < 0.01f || bounds.Height < 0.01f)
            return full;

        var art = AtlasBounds.Unrotated(local, sprite.Offset);
        var x0 = Math.Clamp((art.Left - bounds.Left) / bounds.Width, 0f, 1f);
        var x1 = Math.Clamp((art.Right - bounds.Left) / bounds.Width, 0f, 1f);
        var y0 = Math.Clamp((bounds.Top - art.Top) / bounds.Height, 0f, 1f);
        var y1 = Math.Clamp((bounds.Top - art.Bottom) / bounds.Height, 0f, 1f);
        return x1 - x0 < 0.05f || y1 - y0 < 0.05f ? full : new Vector4(x0, y0, x1, y1);
    }

    /// <summary>
    ///     A sprite with a picture for each side shows them on the sides of its box. Turning the world until the viewer of a
    ///     face stands south of the thing: the face on its left (the +along side) shows the west state, the one on its right
    ///     the east state, the back the north state.
    /// </summary>
    private void PrepareBoxSides(ref EntityDraw3D e, SpriteComponent sprite)
    {
        e.BoxSides = SpriteOpaqueBounds.HasFourSides(sprite);
        if (!e.BoxSides)
            return;

        e.ArtWest = BoxArt(sprite, e.Bounds, RsiDirection.West);
        e.ArtEast = BoxArt(sprite, e.Bounds, RsiDirection.East);
        e.ArtNorth = BoxArt(sprite, e.Bounds, RsiDirection.North);
    }

    private static (Vector2 Tl, Vector2 Br) SlotUv(UIBox2i slot, float atlasSize)
    {
        const float inset = 0.5f;
        return (new Vector2((slot.Left + inset) / atlasSize, 1f - (slot.Top + inset) / atlasSize),
            new Vector2((slot.Right - inset) / atlasSize, 1f - (slot.Bottom - inset) / atlasSize));
    }

    private static Vector2 Uv((Vector2 Tl, Vector2 Br) slot, float x, float y)
        => new(slot.Tl.X + (slot.Br.X - slot.Tl.X) * x, slot.Tl.Y + (slot.Br.Y - slot.Tl.Y) * y);

    private static float Split(Vector4 art, float topRows) => art.Y + (art.W - art.Y) * topRows;

    private void AddBox(ref EntityDraw3D e, Camera3D cam, float wallHeight, Vector2 uvTl, Vector2 uvBr, float atlasSize)
    {
        var b = e.Bounds;
        var art = e.BoxArt;
        var f = e.FixedFacing;
        var along = new Vector2(-f.Y, f.X);
        var pos = e.Pos;
        var topRows = _classifier.GetBoxTop(e.Uid) ?? BoxTopRows;

        var xl = b.Left + art.X * b.Width;
        var xr = b.Left + art.Z * b.Width;
        var height = MathF.Min((art.W - art.Y) * b.Height, wallHeight - 0.05f);
        var depth = Math.Clamp(e.Thickness >= 0.05f ? e.Thickness : BoxDefaultDepth, 0.05f, 0.98f);
        // a big machine (2x2, 3x3) stands on a square of tiles as deep as its art is wide
        var width = xr - xl;
        if (width > BigBoxWidth)
            depth = Math.Clamp(MathF.Max(depth, width - 0.1f), 0.05f, BigBoxMaxDepth);
        var front = pos + f * (depth * 0.5f);
        var back = pos - f * (depth * 0.5f);
        var z0 = e.Z;
        var z1 = e.Z + height;

        var main = (uvTl, uvBr);
        var split = Split(art, topRows);
        var camXy = new Vector2(cam.Position.X, cam.Position.Y);

        // front: the art below the top rows
        if (Vector2.Dot(camXy - front, f) > 0f)
        {
            AddQuad(
                new Vector3(front + along * xl, z1), new Vector3(front + along * xr, z1),
                new Vector3(front + along * xr, z0), new Vector3(front + along * xl, z0),
                Uv(main, art.X, split), Uv(main, art.Z, split), Uv(main, art.Z, art.W), Uv(main, art.X, art.W), pos);
        }

        // back: the north state, or the front again, darker
        if (Vector2.Dot(camXy - back, -f) > 0f)
        {
            if (e.BoxSides)
            {
                var slot = SlotUv(e.SlotNorth, atlasSize);
                var a = e.ArtNorth;
                var sp = Split(a, topRows);
                AddQuad(
                    new Vector3(back + along * xr, z1), new Vector3(back + along * xl, z1),
                    new Vector3(back + along * xl, z0), new Vector3(back + along * xr, z0),
                    Uv(slot, a.X, sp), Uv(slot, a.Z, sp), Uv(slot, a.Z, a.W), Uv(slot, a.X, a.W), pos, 0.85f);
            }
            else
            {
                AddQuad(
                    new Vector3(back + along * xr, z1), new Vector3(back + along * xl, z1),
                    new Vector3(back + along * xl, z0), new Vector3(back + along * xr, z0),
                    Uv(main, art.Z, split), Uv(main, art.X, split), Uv(main, art.X, art.W), Uv(main, art.Z, art.W), pos, 0.45f);
            }
        }

        // sides: the west and east states, or one column near the edge of the front stretched over the depth
        var inset = (art.Z - art.X) * BoxSideColumn;
        var rightSide = pos + along * xr;
        if (Vector2.Dot(camXy - rightSide, along) > 0f)
        {
            var p0 = new Vector3(front + along * xr, z1);
            var p1 = new Vector3(back + along * xr, z1);
            var p2 = new Vector3(back + along * xr, z0);
            var p3 = new Vector3(front + along * xr, z0);
            if (e.BoxSides)
            {
                var slot = SlotUv(e.SlotWest, atlasSize);
                var a = e.ArtWest;
                var sp = Split(a, topRows);
                AddQuad(p0, p1, p2, p3, Uv(slot, a.X, sp), Uv(slot, a.Z, sp), Uv(slot, a.Z, a.W), Uv(slot, a.X, a.W), pos, 0.8f);
            }
            else
            {
                var u = art.Z - inset;
                AddQuad(p0, p1, p2, p3, Uv(main, u, split), Uv(main, u, split), Uv(main, u, art.W), Uv(main, u, art.W), pos, 0.62f);
            }
        }

        var leftSide = pos + along * xl;
        if (Vector2.Dot(camXy - leftSide, -along) > 0f)
        {
            var p0 = new Vector3(back + along * xl, z1);
            var p1 = new Vector3(front + along * xl, z1);
            var p2 = new Vector3(front + along * xl, z0);
            var p3 = new Vector3(back + along * xl, z0);
            if (e.BoxSides)
            {
                var slot = SlotUv(e.SlotEast, atlasSize);
                var a = e.ArtEast;
                var sp = Split(a, topRows);
                AddQuad(p0, p1, p2, p3, Uv(slot, a.X, sp), Uv(slot, a.Z, sp), Uv(slot, a.Z, a.W), Uv(slot, a.X, a.W), pos, 0.8f);
            }
            else
            {
                var u = art.X + inset;
                AddQuad(p0, p1, p2, p3, Uv(main, u, split), Uv(main, u, split), Uv(main, u, art.W), Uv(main, u, art.W), pos, 0.62f);
            }
        }

        // top: the top rows of the art, from the back edge to the front edge
        if (cam.Position.Z > z1)
        {
            AddQuad(
                new Vector3(back + along * xl, z1), new Vector3(back + along * xr, z1),
                new Vector3(front + along * xr, z1), new Vector3(front + along * xl, z1),
                Uv(main, art.X, art.Y), Uv(main, art.Z, art.Y), Uv(main, art.Z, split), Uv(main, art.X, split), pos, 1.1f);
        }
    }

    private const int CylinderSegments = 12;
    private readonly Vector2[] _cylinderDirs = new Vector2[CylinderSegments + 1];

    /// <summary>
    ///     Cylinder mode: the half of a cylinder turned to the camera, with the art wrapped round it (its left edge on the
    ///     viewer's left), lit a little darker towards the sides, and a round top from the top rows of the art.
    /// </summary>
    private void AddCylinder(ref EntityDraw3D e, Camera3D cam, float wallHeight, Vector2 uvTl, Vector2 uvBr)
    {
        var b = e.Bounds;
        var art = e.BoxArt;
        var main = (uvTl, uvBr);
        var topRows = _classifier.GetBoxTop(e.Uid) ?? BoxTopRows;
        var split = Split(art, topRows);

        var xl = b.Left + art.X * b.Width;
        var xr = b.Left + art.Z * b.Width;
        var radius = MathF.Max((xr - xl) * 0.5f, 0.05f);
        var height = MathF.Min((art.W - art.Y) * b.Height, wallHeight - 0.05f);
        var z0 = e.Z;
        var z1 = e.Z + height;
        var centre = e.Pos;

        var toCam = new Vector2(cam.Position.X, cam.Position.Y) - centre;
        toCam = toCam.LengthSquared() > 1e-6f ? Vector2.Normalize(toCam) : -Vector2.UnitY;
        var right = new Vector2(-toCam.Y, toCam.X);

        // around the visible half: from the viewer's left (-right) through the front (toCam) to the viewer's right
        var dirs = _cylinderDirs; // a field, not stackalloc: the client sandbox is strict about stackalloc
        for (var k = 0; k <= CylinderSegments; k++)
        {
            var a = MathF.PI * k / CylinderSegments;
            dirs[k] = -right * MathF.Cos(a) + toCam * MathF.Sin(a);
        }

        for (var k = 0; k < CylinderSegments; k++)
        {
            var d0 = dirs[k];
            var d1 = dirs[k + 1];
            var u0 = art.X + (art.Z - art.X) * (0.5f + 0.5f * Vector2.Dot(d0, right));
            var u1 = art.X + (art.Z - art.X) * (0.5f + 0.5f * Vector2.Dot(d1, right));
            var mid = Vector2.Normalize(d0 + d1);
            var shade = 0.7f + 0.3f * Vector2.Dot(mid, toCam);
            var p0 = centre + d0 * radius;
            var p1 = centre + d1 * radius;
            AddQuad(new Vector3(p0, z1), new Vector3(p1, z1), new Vector3(p1, z0), new Vector3(p0, z0),
                Uv(main, u0, split), Uv(main, u1, split), Uv(main, u1, art.W), Uv(main, u0, art.W), centre, shade);
        }

        if (cam.Position.Z <= z1)
            return;

        // the top: a fan over the whole circle; the far half of the rim takes the first row of the art, the near half the split
        var midU = (art.X + art.Z) * 0.5f;
        var midV = (art.Y + split) * 0.5f;
        for (var k = 0; k < CylinderSegments * 2; k++)
        {
            var a0 = MathF.PI * k / CylinderSegments;
            var a1 = MathF.PI * (k + 1) / CylinderSegments;
            var d0 = -right * MathF.Cos(a0) + toCam * MathF.Sin(a0);
            var d1 = -right * MathF.Cos(a1) + toCam * MathF.Sin(a1);
            Vector2 RimUv(Vector2 d) => Uv(main,
                art.X + (art.Z - art.X) * (0.5f + 0.5f * Vector2.Dot(d, right)),
                midV + (split - art.Y) * 0.5f * Vector2.Dot(d, toCam));
            AddQuad(new Vector3(centre, z1), new Vector3(centre, z1),
                new Vector3(centre + d1 * radius, z1), new Vector3(centre + d0 * radius, z1),
                Uv(main, midU, midV), Uv(main, midU, midV), RimUv(d1), RimUv(d0), centre, 1.05f, pick: false);
        }
    }

    // StarHorizon: thickness by size. A thing without a shape rule is as thick as its art is big: an item lying down by
    // the narrow side of its picture (a pen is thin, a toolbox is not), a standing object by its width (about as deep as
    // it is wide). Characters keep their default.
    private const float SizeItemFactor = 0.15f;
    private const float SizeObjectFactor = 0.3f;
    private const float BackShade = 0.9f;

    private bool _fxSizeThickness;

    private float? SizeThickness(SpriteComponent sprite, EntityCategory category)
    {
        if (!_fxSizeThickness || category == EntityCategory.Character || _opaque.Local(sprite) is not { } art)
            return null;

        return category == EntityCategory.Item
            ? Math.Clamp(MathF.Min(art.Width, art.Height) * SizeItemFactor, 0.01f, 0.08f)
            : Math.Clamp(art.Width * SizeObjectFactor, 0.05f, 0.35f);
    }
}
