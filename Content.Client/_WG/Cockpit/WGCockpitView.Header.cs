using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client._WG.CombatConsole.WGInstrumentTheme;

namespace Content.Client._WG.Cockpit;

public sealed partial class WGCockpitView
{
    /// <summary>The server wordmark and the exit control in one slim row at the top of the left column.</summary>
    private static Control BuildBrand(Action exit)
    {
        var texture = IoCManager.Resolve<IResourceCache>()
            .GetResource<TextureResource>("/Textures/_Horizon/Logo/logo.png").Texture;
        var logo = new TextureRect
        {
            Name = "CockpitLogo",
            Texture = texture,
            Stretch = TextureRect.StretchMode.KeepAspectCentered,
            CanShrink = true,
            HorizontalExpand = true,
            SetHeight = 32,
            MouseFilter = Control.MouseFilterMode.Pass,
            ToolTip = Loc.GetString("wg-cockpit-title"),
        };
        var exitButton = Button("wg-cockpit-exit");
        exitButton.Name = "CockpitExit";
        exitButton.HorizontalExpand = false;
        exitButton.AddStyleClass("WgHeader");
        Switch(exitButton);
        // Console buttons clip their text, so a button no wider than its label would measure 32 px.
        exitButton.SetWidth = 132;
        exitButton.OnPressed += _ => exit();
        var brand = Row(logo, exitButton);
        brand.Name = "CockpitBrand";
        return brand;
    }
}
