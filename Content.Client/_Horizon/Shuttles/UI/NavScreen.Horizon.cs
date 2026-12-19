using System.Linq;
using System.Numerics;
using Content.Client._Horizon.Shuttles.UI;
using Content.Client._WG.Cockpit;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client.Shuttles.UI;

public sealed partial class NavScreen
{
    /// <summary>Lays the helm out like the map page: the radar, and beside it one column of cards.</summary>
    public void HzRefit(Button cockpit)
    {
        // The radar gives way to the window's size rather than pushing the column off it.
        NavRadar.MinSize = new Vector2(300, 300);
        NavDisplayLabel.VerticalExpand = false;
        NavDisplayLabel.HorizontalAlignment = HAlignment.Left;
        NavDisplayLabel.ClipText = true;
        ReadonlyDisplay.Margin = IffSearchBox.Margin = MaximumIFFDistanceBox.Margin = new Thickness(0);
        MaximumShuttleSpeedBox.Margin = new Thickness(0);

        HorizonConsoleStyle.NoRocker(DampenerOff, DampenerOn, AnchorOn, TargetShow,
            ServiceFlagServices, ServiceFlagTrade, ServiceFlagSocial);

        var fuel = new WGCockpitFuelBank(() => WgFuel, "Nav");
        var column = HorizonConsoleStyle.Column(
            HorizonConsoleStyle.Card(null, NavDisplayLabel, ReadonlyDisplay, fuel),
            HorizonConsoleStyle.Card("shuttle-console-nav-settings", IFFToggle, IFFShuttleToggle, DockToggle, ServiceFlagsBox),
            HorizonConsoleStyle.Card(null, DampenerModeButtons, LandingToggle),
            HorizonConsoleStyle.Card(null, MaximumShuttleSpeedBox),
            HorizonConsoleStyle.Card(null, TargetCoordsBox, IffSearchBox, MaximumIFFDistanceBox),
            HzPortsCard());
        column.Name = "HzNavColumn";

        var radarArea = NavRadar.Parent!;
        radarArea.HorizontalExpand = true;
        radarArea.VerticalExpand = true;
        if (radarArea is LayoutContainer layers)
            LayoutContainer.SetAnchorAndMarginPreset(NavRadar, LayoutContainer.LayoutPreset.Wide);

        HzRefitWeapons(cockpit);

        var page = new BoxContainer { HorizontalExpand = true, VerticalExpand = true, SeparationOverride = 9 };
        foreach (var part in new Control[] { WeaponsPanel, radarArea, column })
        {
            part.Orphan();
            page.AddChild(part);
        }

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

    /// <summary>Replaces the gunnery panel's striped, hard-coded housings with the same cards as the other column.</summary>
    /// <summary>The network port keys, three across the column, wide enough to read.</summary>
    private Control HzPortsCard()
    {
        foreach (var port in NetworkPortsBox.Children.OfType<Button>())
        {
            port.SetWidth = float.NaN;
            port.MinWidth = 80;
            port.HorizontalExpand = true;
            port.ClipText = true;
        }

        NetworkPortsBox.Margin = new Thickness(0);
        NetworkPortsBox.HorizontalAlignment = HAlignment.Stretch;
        NetworkPortsBox.HorizontalExpand = true;
        return HorizonConsoleStyle.Card("shuttle-console-network-ports", NetworkPortsBox);
    }

    private void HzRefitWeapons(Button cockpit)
    {
        // The list takes whatever height the cards above it leave.
        var list = (ScrollContainer) ControllablesBox.Parent!;
        list.VerticalExpand = true;

        ServerStatus.HorizontalAlignment = HAlignment.Center;
        foreach (var button in new[] { RefreshButton, SelectAllButton, UnselectAllButton, SelectBallisticButton, SelectEnergyButton, SelectMissileButton })
        {
            button.Margin = new Thickness(0);
        }

        // One key per row: side by side their captions do not fit.
        var server = HorizonConsoleStyle.Card(null, ServerStatus, RefreshButton);
        var select = HorizonConsoleStyle.Card("gunnery-guns", SelectAllButton, UnselectAllButton,
            SelectBallisticButton, SelectEnergyButton, SelectMissileButton);
        var weapons = HorizonConsoleStyle.Card(null, list);
        weapons.VerticalExpand = true;
        weapons.Children.First().VerticalExpand = true;

        WeaponsPanel.RemoveAllChildren();
        WeaponsPanel.Margin = new Thickness(0);
        WeaponsPanel.SeparationOverride = 5;
        WeaponsPanel.AddChild(server);
        WeaponsPanel.AddChild(select);
        WeaponsPanel.AddChild(weapons);
        // The cockpit is entered from the gunnery column, under the guns.
        WeaponsPanel.AddChild(HorizonConsoleStyle.Card(null, cockpit));
    }
}
