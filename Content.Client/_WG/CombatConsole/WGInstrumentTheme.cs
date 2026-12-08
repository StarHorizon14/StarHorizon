using Robust.Client.UserInterface.Controls;

namespace Content.Client._WG.CombatConsole;

/// <summary>
/// StarHorizon: a stand-in for Wolfgate's instrument theme (WG-PORT(CombatConsole)). Wolfgate paints its cockpit
/// instruments from the player's Wolfgate UI skin; StarHorizon has neither, so the hail strip gets fixed colours
/// and keeps the station's own button style.
/// </summary>
public static class WGInstrumentTheme
{
    public static Color Green => Color.FromHex("#5fd35f");
    public static Color Muted => Color.FromHex("#8a8f94");

    /// <summary>Wolfgate restyles a toggle key as a lit switch; here the key keeps its style.</summary>
    public static void Switch(ContainerButton button)
    {
    }
}
