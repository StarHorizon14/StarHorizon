using Content.Client._WG.CombatConsole;
using Content.Shared.Shuttles.Systems;
using static Content.Client._WG.CombatConsole.WGInstrumentTheme;

namespace Content.Client.Shuttles.UI;

public sealed partial class MapScreen
{
    /// <summary>Separates the strategic plot, jump controls and destination register.</summary>
    public void WgRefitInstruments()
    {
        var plot = Scope("wg-console-strategic-scope", MapRadar);
        // StarHorizon: keeps this map's own progress bar and its extra controls.
        var jump = Panel("wg-console-drive", Column(new WGGlassReadout(MapFTLState), FTLBar,
            MapFTLButton, MapAutopilotButton, MapRebuildButton, MapMarkButton, MapFtlConcentrateButton,
            AutopilotSafetyLabel, AutopilotSafetySlider, MapZoomSlider, PlanetViewPanel));
        var list = Scroll(HyperspaceDestinations);
        var register = Column(list);
        register.VerticalExpand = true;
        var destinations = Panel("wg-console-destinations", register, true);
        var side = Column(jump, destinations);
        side.MinWidth = side.MaxWidth = 260;
        side.VerticalExpand = true;
        RemoveAllChildren();
        SeparationOverride = 8;
        AddChild(plot);
        AddChild(side);
    }
}
