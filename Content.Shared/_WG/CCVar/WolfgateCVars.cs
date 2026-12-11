using Robust.Shared;
using Robust.Shared.Configuration;

namespace Content.Shared._WG.CCVar;

/// <summary>Client settings of the cockpit and combat console. Only the ones those modules read are ported.</summary>
[CVarDefs]
public sealed partial class WolfgateCVars
{
    /// <summary>
    /// Which Wolfgate UI skin the client draws. Matches a <c>WolfgateSkin</c> id: "WolfgateRetro", the default, is the
    /// Aphelion cassette-futurism look and "Wolfgate" the hyper-futurist one. Changing it restyles the client
    /// immediately. Keep the default in step with <c>WolfgateSkins.Default</c>.
    /// </summary>
    public static readonly CVarDef<string> UiStyle =
        CVarDef.Create("wg.ui_style", "WolfgateRetro", CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Enters the cockpit by itself when the shuttle console is opened while buckled into a seat.
    /// </summary>
    public static readonly CVarDef<bool> CockpitAutoEnter =
        CVarDef.Create("wg.cockpit_auto_enter", true, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// The MFD page the cockpit last showed, as its page key. Empty or unknown means the NAV page.
    /// </summary>
    public static readonly CVarDef<string> CockpitMfdPage =
        CVarDef.Create("wg.cockpit_mfd_page", string.Empty, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Whether the cockpit was left with the MFD and the world view swapped.
    /// </summary>
    public static readonly CVarDef<bool> CockpitMfdSwapped =
        CVarDef.Create("wg.cockpit_mfd_swapped", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Whether the cockpit was left with the MFD expanded to an even split.
    /// </summary>
    public static readonly CVarDef<bool> CockpitMfdExpanded =
        CVarDef.Create("wg.cockpit_mfd_expanded", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Whether the cockpit was left with the MFD maximised over the world view.
    /// </summary>
    public static readonly CVarDef<bool> CockpitMfdMaximised =
        CVarDef.Create("wg.cockpit_mfd_maximised", false, CVar.CLIENTONLY | CVar.ARCHIVE);
}
