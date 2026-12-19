using System.Numerics;

namespace Content.Client.Shuttles.UI;

public sealed partial class MapScreen
{
    /// <summary>The map page keeps its own layout; only the plot may shrink with the window.</summary>
    public void HzRefit()
    {
        MapRadar.MinSize = new Vector2(300, 300);
    }
}
