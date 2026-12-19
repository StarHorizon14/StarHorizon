using System.Numerics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Content.Client._WG.CombatConsole;
using Content.Shared._WG.Shuttles;
using static Content.Client._WG.CombatConsole.WGInstrumentTheme;

namespace Content.Client._WG.Shuttles.UI;

public sealed partial class ShipScreen
{
    /// <summary>StarHorizon: the width of the card column beside the hull plot.</summary>
    private const float WgColumnWidth = 360;

    private ShipStatusSummary? _wgHull;
    private int? _wgTileCount;
    /// <summary>StarHorizon: lays the page out like the map page: the hull plot, and beside it one column of cards.</summary>
    public void WgRefitInstruments()
    {
        var mapControls = ShipView.WgDetachInstrumentToolbar();
        var departments = (CheckBox) mapControls.GetChild(0);
        var overlayButtons = new[] { DamageToggle, FireToggle, PressureToggle, PowerToggle, departments };
        foreach (var button in overlayButtons)
        {
            button.Margin = new Thickness(0);
            button.AddStyleClass("WgCompact");
            button.HorizontalExpand = true;
            button.TextAlign = Robust.Client.UserInterface.Controls.Label.AlignMode.Center;
        }
        FitButton.AddStyleClass("WgCompact");
        FitButton.Margin = new Thickness(0);
        FitButton.HorizontalExpand = true;
        FitButton.MinHeight = 32;
        var toggles = Column(WgToggleRow(DamageToggle, FireToggle), WgToggleRow(PressureToggle, PowerToggle),
            WgToggleRow(departments, FitButton));
        toggles.SeparationOverride = 4;
        toggles.HorizontalExpand = true;
        var overlays = Panel("wg-console-hull-overlays", toggles, false, 8, 4);
        overlays.Name = "WgHullControls";
        var plot = Column(Scope("wg-console-hull-scope", ShipView, new Vector2(208, 150)), mapControls, NoDataLabel);
        plot.Name = "WgHullPlot";
        plot.HorizontalExpand = plot.VerticalExpand = true;
        NoDataLabel.HorizontalAlignment = HAlignment.Center;
        NoDataLabel.VerticalExpand = false;
        var telemetry = ShipNameLabel.Parent!;
        telemetry.Margin = new Thickness(0);
        foreach (var control in telemetry.Children)
        {
            if (control is Label { HorizontalExpand: true } value)
                value.ClipText = true;
        }
        telemetry.Visible = false;
        var gauges = new GridContainer { Columns = 3, HorizontalExpand = true };
        foreach (var gauge in new[]
        {
            new WGGlassGauge("wg-gauge-hull", () => WGGaugeReading.Number(_wgHull?.WorstIntegrity * 100, 0, 100,
                "wg-gauge-unit-percent", tint: _wgHull?.WorstIntegrity < 0.5f ? Red : Green)),
            new WGGlassGauge("wg-gauge-tiles", () => WGGaugeReading.Number(_wgTileCount, 0,
                WGGaugeScale.Ceiling(_wgTileCount ?? 0, 100), "wg-gauge-unit-tiles")),
            WgHullCount("wg-gauge-damaged", () => _wgHull?.DamagedTiles),
            WgHullCount("wg-gauge-fire", () => _wgHull?.FireTiles),
            WgHullCount("wg-gauge-vented", () => _wgHull?.VentedTiles),
            WgHullCount("wg-gauge-power-loss", () => _wgHull?.UnpoweredTiles),
        })
        {
            gauge.SetHeight = float.NaN;
            gauge.MinHeight = 44;
            gauges.AddChild(gauge);
        }
        var hull = Column(new WGGlassReadout(ShipNameLabel), TruncatedLabel, gauges, telemetry);
        var status = Panel("wg-console-hull-status", hull, false, 8, 4);
        status.Name = "WgHullStatus";
        AlarmPanel.WgRefitInstruments();
        var announcements = Panel("wg-console-hull-announcements", AlarmPanel, false, 8, 4);
        announcements.Name = "WgHullAnnouncements";
        var cards = Column(status, announcements, overlays);
        cards.Name = "WgHullSide";
        cards.HorizontalExpand = true;
        var side = Scroll(cards);
        side.HorizontalExpand = false;
        side.SetWidth = WgColumnWidth;
        var workspace = Row(plot, side);
        workspace.VerticalExpand = true;
        workspace.SeparationOverride = 8;
        RemoveAllChildren();
        Orientation = LayoutOrientation.Vertical;
        VerticalExpand = true;
        SeparationOverride = 8;
        AddChild(workspace);
    }

    /// <summary>Pairs two controls on one row of the overlay panel.</summary>
    private static BoxContainer WgToggleRow(Control left, Control right)
    {
        var row = Row(left, right);
        row.SeparationOverride = 4;
        return row;
    }

    private WGGlassGauge WgHullCount(string caption, Func<int?> read) => new(caption, () =>
    {
        var count = read();
        return WGGaugeReading.Number(count, 0, Math.Max(1, _wgTileCount ?? WGGaugeScale.Ceiling(count ?? 0)),
            "wg-gauge-unit-tiles", tint: count > 0 ? Red : Green);
    });
}
