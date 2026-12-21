using System.Numerics;
using Robust.Client.Graphics;

namespace Content.Client._WG.CombatConsole;

/// <summary>StarHorizon: a flat warning plate, filled with its colour while lit.</summary>
public static class WGConsoleAnnunciator
{
    /// <summary>Returns the legend inset after drawing the plate.</summary>
    public static UIBox2 Face(DrawingHandleScreen handle, UIBox2 box, float scale, Color color, bool lit)
    {
        var skin = WGInstrumentTheme.Skin;
        handle.DrawRect(box, lit ? color : skin.GlassRaised);
        handle.DrawRect(box, lit ? color : skin.Edge, false);
        return new UIBox2(box.TopLeft + new Vector2(2 * scale), box.BottomRight - new Vector2(2 * scale));
    }
}
