using System.Numerics;
using Content.Client._WG.CombatConsole;
using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;

namespace Content.Client._Horizon.Shuttles.UI;

/// <summary>Drawing for the flat console readouts: a graphite card and text fitted into it.</summary>
public static class HzFlat
{
    private const string Regular = "/Fonts/NotoSans/NotoSans-Regular.ttf";
    private const string Bold = "/Fonts/NotoSans/NotoSans-Bold.ttf";

    public static Font Font(int size, bool bold = false)
    {
        var cache = IoCManager.Resolve<IResourceCache>();
        return cache.GetFont(new[] { bold ? Bold : Regular, "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf" }, size);
    }

    public static void Card(DrawingHandleScreen handle, UIBox2 box, Color? fill = null, Color? edge = null)
    {
        handle.DrawRect(box, fill ?? WGInstrumentTheme.Skin.GlassRaised);
        handle.DrawRect(box, edge ?? WGInstrumentTheme.Skin.Edge, false);
    }

    /// <summary>Draws one line shrunk to its box, on the left, centred or on the right of it.</summary>
    public static void Text(DrawingHandleScreen handle, Font font, string text, UIBox2 box, float uiScale, Color color,
        float align = 0.5f)
    {
        var scale = WGInstrumentText.FitScale(handle, font, text, uiScale, box.Width, box.Height);
        if (scale == 0)
            return;
        var width = handle.GetDimensions(font, text, scale).X;
        var position = new Vector2(box.Left + (box.Width - width) * align, box.Center.Y - font.GetHeight(scale) / 2f);
        handle.DrawString(font, position, text, scale, color);
    }

    /// <summary>A card with a muted caption over its value, or beside it when the card is low.</summary>
    public static void Reading(DrawingHandleScreen handle, UIBox2 box, float uiScale, string caption, string value,
        Color color)
    {
        Card(handle, box);
        var inner = new UIBox2(box.TopLeft + new Vector2(6 * uiScale, 2 * uiScale),
            box.BottomRight - new Vector2(6 * uiScale, 2 * uiScale));
        var muted = WGInstrumentTheme.Muted;
        if (inner.Height < 30 * uiScale)
        {
            var split = inner.Left + inner.Width * 0.45f;
            Text(handle, Font(10), caption, new UIBox2(inner.Left, inner.Top, split, inner.Bottom), uiScale, muted, 0);
            Text(handle, Font(11, true), value, new UIBox2(split, inner.Top, inner.Right, inner.Bottom), uiScale, color, 1);
            return;
        }

        var middle = inner.Center.Y;
        Text(handle, Font(10), caption, new UIBox2(inner.Left, middle - 16 * uiScale, inner.Right, middle), uiScale, muted);
        Text(handle, Font(13, true), value, new UIBox2(inner.Left, middle, inner.Right, middle + 18 * uiScale), uiScale, color);
    }
}
