using Content.Client._Horizon.Shuttles.UI;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client.Shuttles.UI;

public sealed partial class DockingScreen
{
    /// <summary>Lays docking out like the map page: the approach display, and beside it one column of cards.</summary>
    public void HzRefit()
    {
        DockingControl.HorizontalExpand = DockingControl.VerticalExpand = true;
        DockingControl.Margin = new Thickness(0);
        var column = HorizonConsoleStyle.Column(
            HorizonConsoleStyle.Card("shuttle-console-docks-label", UndockAllButton),
            HorizonConsoleStyle.Card(null, DockPorts));

        var page = new BoxContainer { HorizontalExpand = true, VerticalExpand = true, SeparationOverride = 9 };
        DockingControl.Orphan();
        page.AddChild(DockingControl);
        page.AddChild(column);

        RemoveAllChildren();
        var frame = new PanelContainer
        {
            PanelOverride = HorizonConsoleStyle.CardBox(),
            HorizontalExpand = true,
            VerticalExpand = true,
        };
        frame.AddChild(page);
        AddChild(frame);
        HorizonConsoleStyle.Keys(this);
    }
}
