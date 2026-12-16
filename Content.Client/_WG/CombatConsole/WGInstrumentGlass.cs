using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._WG.CombatConsole;

/// <summary>StarHorizon: a bound text or status control on a plain card.</summary>
public sealed class WGGlassReadout : PanelContainer
{
    public bool Flat;

    public WGGlassReadout(Control content)
    {
        HorizontalExpand = true;
        PanelOverride = new WGConsoleFrameStyleBox(7);
        AddChild(WGInstrumentTheme.Detach(content));
    }
}
