using Content.Client.Stylesheets;
using Robust.Shared.Configuration;

namespace Content.Client._WG.Spawning;

/// <summary>
/// StarHorizon: Wolfgate colours the spawn menu from its switchable UI skin. This fork has one stylesheet, so the
/// menu takes a fixed palette from the Nano stylesheet.
/// </summary>
public sealed record WolfgateSkin(
    Color Accent,
    Color Text,
    Color TextMuted,
    Color TextDisabled,
    Color Danger,
    Color Caution);

/// <summary>StarHorizon: the single skin the spawn menu uses.</summary>
public static class WolfgateSkins
{
    public static readonly WolfgateSkin Nano = new(
        Accent: StyleNano.NanoGold,
        Text: Color.FromHex("#E0E0E0"),
        TextMuted: StyleNano.DisabledFore,
        TextDisabled: Color.FromHex("#5A5A5A"),
        Danger: StyleNano.DangerousRedFore,
        Caution: StyleNano.ConcerningOrangeFore);

    public static WolfgateSkin Get() => Nano;
}

/// <summary>StarHorizon: the spawn menu's own cvars; Wolfgate keeps them in its shared WolfgateCVars.</summary>
[CVarDefs]
public sealed class WolfgateSpawnCVars
{
    /// <summary>Comma separated entity prototype ids starred in the spawn menu's Favourites folder.</summary>
    public static readonly CVarDef<string> SpawnFavourites =
        CVarDef.Create("wg.spawn_favourites", string.Empty, CVar.CLIENTONLY | CVar.ARCHIVE);
}
