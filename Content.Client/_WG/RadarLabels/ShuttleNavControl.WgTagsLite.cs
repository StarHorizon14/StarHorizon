using System.Numerics;
using Robust.Client.Graphics;

namespace Content.Client.Shuttles.UI;

/// <summary>
/// StarHorizon: a stand-in for Wolfgate's RadarLabels tag layout (WG-PORT(RadarLabels)). Wolfgate collects every radar
/// tag of a frame and lays them out so they don't overlap, showing most only under the cursor. Here a tag is drawn at
/// once where it was asked for, so the NPC crew and encounter markers still get their names on the scope.
/// </summary>
public partial class ShuttleNavControl
{
    /// <summary>A ship this close keeps its name on the scope: it could be shooting.</summary>
    private const float WgTagCloseRange = 750f;

    private Vector2 _wgTagAt;
    private float _wgTagHeadWidth;
    private Vector2 _wgTagHeadAt;
    private int _wgTagLineCount;
    private DrawingHandleScreen? _wgTagHandle;

    /// <summary>Starts a tag at <paramref name="position"/>; the layout arguments of Wolfgate's version are ignored.</summary>
    private void WgBeginTag(Vector2 anchor, Vector2 position, int priority = 0, bool always = false, int? key = null)
    {
        _wgTagAt = position;
        _wgTagHeadWidth = 0f;
        _wgTagLineCount = 0;
    }

    /// <summary>Draws a line under the current tag's others; the first line is its name.</summary>
    private void WgTagLine(DrawingHandleScreen handle, string text, float scale, Color color)
    {
        _wgTagHandle = handle;
        var size = handle.GetDimensions(Font, text, scale);
        if (_wgTagLineCount == 0)
        {
            _wgTagHeadWidth = size.X;
            _wgTagHeadAt = _wgTagAt;
        }

        handle.DrawString(Font, _wgTagAt, text, scale, color);
        _wgTagLineCount++;
        _wgTagAt.Y += size.Y;
    }

    /// <summary>Draws something right after the current tag's name, on its line.</summary>
    private void WgTagHeadExtra(float width, Action<DrawingHandleScreen, Vector2> draw)
    {
        if (_wgTagHandle is not { } handle || _wgTagLineCount == 0)
            return;

        draw(handle, _wgTagHeadAt + new Vector2(_wgTagHeadWidth, 0f));
    }
}
