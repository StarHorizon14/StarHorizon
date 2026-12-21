using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client._WG.CombatConsole.WGInstrumentTheme;

namespace Content.Client._WG.Cockpit;

public sealed partial class WGCockpitView
{
    /// <summary>StarHorizon: the exit control at the top of the left column; the consoles carry no logos.</summary>
    private static Control BuildBrand(Action exit)
    {
        var exitButton = Button("wg-cockpit-exit");
        exitButton.Name = "CockpitExit";
        exitButton.HorizontalExpand = false;
        exitButton.AddStyleClass("WgHeader");
        Switch(exitButton);
        // Console buttons clip their text, so a button no wider than its label would measure 32 px.
        exitButton.SetWidth = 132;
        exitButton.OnPressed += _ => exit();
        exitButton.HorizontalAlignment = Control.HAlignment.Left;
        var brand = Row(exitButton);
        brand.Name = "CockpitBrand";
        return brand;
    }
}
