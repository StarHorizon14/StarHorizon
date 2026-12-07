using System.Numerics;

namespace Content.Client._Horizon.SeamlessPortal;

/// <summary>
/// Allocation free Sutherland–Hodgman polygon clipping, used to find what part of a portal view cone is on screen
/// and to clip shadows to the cone.
/// </summary>
public sealed class SeamlessPortalClipper
{
    private List<Vector2> _points = new();
    private List<Vector2> _scratch = new();
    private readonly Vector2[] _box = new Vector2[4];

    /// <summary>
    /// The current polygon.
    /// </summary>
    public IReadOnlyList<Vector2> Points => _points;

    public int Count => _points.Count;

    public void Set(ReadOnlySpan<Vector2> polygon)
    {
        _points.Clear();
        foreach (var point in polygon)
        {
            _points.Add(point);
        }
    }

    public void CopyTo(Vector2[] array)
    {
        _points.CopyTo(array);
    }

    /// <summary>
    /// Bounding box of the current polygon.
    /// </summary>
    public Box2 GetBounds()
    {
        if (_points.Count == 0)
            return default;

        var bounds = new Box2(_points[0], _points[0]);
        for (var i = 1; i < _points.Count; i++)
        {
            bounds = bounds.ExtendToContain(_points[i]);
        }

        return bounds;
    }

    /// <summary>
    /// Clips the current polygon by a convex polygon of any winding.
    /// </summary>
    public void ClipToConvex(ReadOnlySpan<Vector2> clip)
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

        for (var i = 0; i < clip.Length && _points.Count > 0; i++)
        {
            ClipByEdge(clip[i], clip[(i + 1) % clip.Length], winding);
        }
    }

    public void ClipToBox(Box2 box)
    {
        _box[0] = box.BottomLeft;
        _box[1] = box.BottomRight;
        _box[2] = box.TopRight;
        _box[3] = box.TopLeft;

        for (var i = 0; i < 4 && _points.Count > 0; i++)
        {
            ClipByEdge(_box[i], _box[(i + 1) % 4], 1f);
        }
    }

    private void ClipByEdge(Vector2 a, Vector2 b, float winding)
    {
        _scratch.Clear();

        var count = _points.Count;
        for (var i = 0; i < count; i++)
        {
            var cur = _points[i];
            var prev = _points[(i + count - 1) % count];
            var curSide = Cross(b - a, cur - a) * winding;
            var prevSide = Cross(b - a, prev - a) * winding;

            if (curSide >= 0f)
            {
                if (prevSide < 0f)
                    _scratch.Add(Intersect(prev, cur, prevSide, curSide));

                _scratch.Add(cur);
            }
            else if (prevSide >= 0f)
            {
                _scratch.Add(Intersect(prev, cur, prevSide, curSide));
            }
        }

        (_points, _scratch) = (_scratch, _points);
    }

    private static Vector2 Intersect(Vector2 from, Vector2 to, float fromSide, float toSide)
    {
        var t = fromSide / (fromSide - toSide);
        return from + (to - from) * t;
    }

    public static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    public static bool PointInQuad(Vector2 point, Vector2[] quad)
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
}
