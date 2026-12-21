using System.Numerics;
using Content.Client._WG.Cockpit;
using Content.Client._WG.CombatConsole;
using Content.Shared.Shuttles.Systems;
using Robust.Client.UserInterface;
using static Content.Client._WG.CombatConsole.WGInstrumentTheme;

namespace Content.Client.Shuttles.UI;

public sealed partial class MapScreen
{
    /// <summary>Fits strategic travel and destination selection into the expandable MFD.</summary>
    public Control WgCockpitMap(WGCockpitLease lease)
    {
        lease.Take(this);
        lease.Clear(this);
        Orientation = LayoutOrientation.Vertical;
        MapRadar.WgCockpitInteraction(lease);
        var plot = Scope("wg-console-strategic-scope", lease.Take(MapRadar), Vector2.Zero);
        var details = Column(lease.Take(MapFTLState), lease.Take(FTLBar),
            lease.Take(MapFTLButton), lease.Take(MapAutopilotButton), lease.Take(MapRebuildButton),
            lease.Take(MapMarkButton), lease.Take(MapFtlConcentrateButton), lease.Take(AutopilotSafetyLabel),
            lease.Take(AutopilotSafetySlider), lease.Take(MapZoomSlider), lease.Take(HyperspaceDestinations));
        AddChild(WGCockpitMfdLayout.Split(plot, WGCockpitMfdLayout.Details(details)));
        return this;
    }
}
