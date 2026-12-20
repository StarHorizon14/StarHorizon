using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Utility;
using Robust.Shared.ContentPack;
using Robust.Shared.Graphics.RSI;
using Robust.Shared.Utility;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Content.Client.Render3D;

// StarHorizon: where a sprite's art really is. Sprites have transparent margins, and a box drawn at the full sprite
// rectangle had its sides and top floating apart from the picture. The front picture (first frame, south) of every RSI
// state is read once from its PNG and its opaque rectangle kept; the reading never touches the GPU.
public sealed class SpriteOpaqueBounds
{
    private readonly IResourceManager _resources;
    private readonly Dictionary<(ResPath, string, RsiDirection), (int X0, int Y0, int X1, int Y1)?> _cache = new();

    public SpriteOpaqueBounds(IResourceManager resources)
    {
        _resources = resources;
    }

    /// <summary>
    ///     The opaque part of the visible RSI layers of a sprite in sprite local space (tiles, y up, without the sprite
    ///     offset), or null when no layer could be read.
    /// </summary>
    public Box2? Local(SpriteComponent sprite, RsiDirection direction = RsiDirection.South)
    {
        Box2? union = null;
        foreach (var layer in sprite.AllLayers)
        {
            if (!layer.Visible || layer.ActualRsi is not { } rsi || layer.RsiState.Name is not { } state)
                continue;

            if (Pixels(rsi, state, direction) is not { } px)
                continue;

            var lb = layer.CalculateBoundingBox();
            var w = (float) rsi.Size.X;
            var h = (float) rsi.Size.Y;
            var box = new Box2(
                lb.Left + px.X0 / w * lb.Width,
                lb.Top - px.Y1 / h * lb.Height,
                lb.Left + px.X1 / w * lb.Width,
                lb.Top - px.Y0 / h * lb.Height);
            union = union is { } u ? u.Union(box) : box;
        }

        return union;
    }

    /// <summary>Whether the first visible RSI layer of the sprite has a picture for each of the four sides.</summary>
    public static bool HasFourSides(SpriteComponent sprite)
    {
        foreach (var layer in sprite.AllLayers)
        {
            if (!layer.Visible || layer.ActualRsi is not { } rsi || !rsi.TryGetState(layer.RsiState, out var state))
                continue;

            return state.RsiDirections != RsiDirectionType.Dir1;
        }

        return false;
    }

    private (int X0, int Y0, int X1, int Y1)? Pixels(RSI rsi, string state, RsiDirection direction)
    {
        var key = (rsi.Path, state, direction);
        if (_cache.TryGetValue(key, out var cached))
            return cached;

        (int, int, int, int)? result = null;
        try
        {
            using var stream = _resources.ContentFileRead(rsi.Path / $"{state}.png");
            using var image = Image.Load<Rgba32>(stream);
            // the first frame of the direction: frames run direction after direction (south, north, east, west), row by row
            var frame = 0;
            if (rsi.TryGetState(state, out var rsiState) && rsiState.RsiDirections != RsiDirectionType.Dir1)
                frame = (int) direction * rsiState.DelayCount;
            var columns = Math.Max(1, image.Width / rsi.Size.X);
            var fx = frame % columns * rsi.Size.X;
            var fy = frame / columns * rsi.Size.Y;
            var fw = Math.Min(rsi.Size.X, image.Width - fx);
            var fh = Math.Min(rsi.Size.Y, image.Height - fy);
            var span = image.GetPixelSpan();
            int x0 = fw, y0 = fh, x1 = -1, y1 = -1;
            for (var y = 0; y < fh; y++)
            {
                for (var x = 0; x < fw; x++)
                {
                    if (span[(fy + y) * image.Width + fx + x].A < 32)
                        continue;

                    x0 = Math.Min(x0, x);
                    y0 = Math.Min(y0, y);
                    x1 = Math.Max(x1, x);
                    y1 = Math.Max(y1, y);
                }
            }

            if (x1 >= x0 && y1 >= y0)
                result = (x0, y0, x1 + 1, y1 + 1);
        }
        catch (Exception)
        {
            // a state that is not a plain PNG file: the box uses the whole sprite
        }

        _cache[key] = result;
        return result;
    }
}
