using Robust.Client.Graphics;

namespace Content.Client.Clickable;

internal sealed partial class ClickMapManager
{
    /// <summary>Drops the click map of an RSI that is no longer drawn, such as an evicted custom body.</summary>
    public void Forget(RSI rsi)
    {
        _rsiMaps.Remove(rsi);
    }
}
