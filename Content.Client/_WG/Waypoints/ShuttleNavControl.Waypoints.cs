using System.Numerics;
using Content.Shared._WG.Waypoints;
using Robust.Client.Graphics;

namespace Content.Client.Shuttles.UI;

/// <summary>
/// WG-PORT(Waypoints): only the drawing is ported, for the marks contracts put on a ship. The panel where players set
/// their own needs WG's position autopilot.
/// </summary>
public partial class ShuttleNavControl
{
    private const float WgWaypointMarkerSize = 6f;
    private static readonly Color WgWaypointColor = Color.FromHex("#6EE7FF");
    private readonly Vector2[] _wgWaypointVertices = new Vector2[5];

    /// <summary>Draws the grid's waypoints on this map, pinned to the plot's edge when out of view.</summary>
    private void DrawWgWaypoints(DrawingHandleScreen handle, Matrix3x2 worldToView, EntityUid? map)
    {
        if (map is not { } mapUid ||
            !EntManager.TryGetComponent<TransformComponent>(_consoleEntity, out var console) ||
            !EntManager.TryGetComponent<WGWaypointsComponent>(console.GridUid, out var stored))
            return;

        var mapNet = EntManager.GetNetEntity(mapUid);
        var inset = (WgWaypointMarkerSize + 2f) * UIScale;
        foreach (var waypoint in stored.Waypoints)
        {
            if (waypoint.Map != mapNet)
                continue;

            var view = Vector2.Transform(waypoint.Position, worldToView);
            // Off the scope its marker sits at the edge, untagged.
            var onScope = view.X >= 0f && view.Y >= 0f && view.X <= PixelSize.X && view.Y <= PixelSize.Y;
            view = Vector2.Clamp(view, new Vector2(inset), Vector2.Max(new Vector2(inset), new Vector2(PixelSize.X, PixelSize.Y) - new Vector2(inset)));
            var size = WgWaypointMarkerSize * UIScale;
            _wgWaypointVertices[0] = view + new Vector2(0, -size);
            _wgWaypointVertices[1] = view + new Vector2(size, 0);
            _wgWaypointVertices[2] = view + new Vector2(0, size);
            _wgWaypointVertices[3] = view + new Vector2(-size, 0);
            _wgWaypointVertices[4] = _wgWaypointVertices[0];
            handle.DrawPrimitives(DrawPrimitiveTopology.LineStrip, _wgWaypointVertices, WgWaypointColor);
            if (!onScope)
                continue;

            var dimensions = handle.GetDimensions(Font, waypoint.Name, UIScale * 0.8f);
            var labelX = view.X + size + 2f * UIScale + dimensions.X > PixelSize.X
                ? view.X - size - 2f * UIScale - dimensions.X
                : view.X + size + 2f * UIScale;
            WgBeginTag(view, new Vector2(labelX, view.Y - dimensions.Y / 2f), 2, always: true);
            WgTagLine(handle, waypoint.Name, UIScale * 0.8f, WgWaypointColor);
        }
    }
}
