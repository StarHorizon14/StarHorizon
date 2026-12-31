using Robust.Shared.Configuration;

namespace Content.Shared._WG.CCVar;

/// <summary>Server cvars for NPCs sleeping away from players. Wolfgate keeps these in PlanetCVars and WolfmedCVars.</summary>
[CVarDefs]
public sealed class DormancyCVars
{
    /// <summary>
    /// Whether NPCs and camp ships nobody is near on a map with a biome are paused where they stand, and woken as
    /// someone comes. Off, everything there runs all round.
    /// </summary>
    public static readonly CVarDef<bool> SiteStash =
        CVarDef.Create("wg.planet_site_stash", true, CVar.SERVERONLY);

    /// <summary>Seconds a region must have nobody within <see cref="SiteStashRange"/> before it is paused.</summary>
    public static readonly CVarDef<float> SiteStashIdle =
        CVarDef.Create("wg.planet_site_stash_idle", 180f, CVar.SERVERONLY);

    /// <summary>Metres from a region's edge within which a player wakes it; past what a player can see.</summary>
    public static readonly CVarDef<float> SiteRestoreRange =
        CVarDef.Create("wg.planet_site_restore_range", 64f, CVar.SERVERONLY);

    /// <summary>Metres from a region's edge beyond which it may be paused once idle.</summary>
    public static readonly CVarDef<float> SiteStashRange =
        CVarDef.Create("wg.planet_site_stash_range", 96f, CVar.SERVERONLY);

    /// <summary>
    /// Milliseconds a tick may spend pausing and waking regions. A region a player is about to see is woken whole that
    /// tick regardless.
    /// </summary>
    public static readonly CVarDef<float> SiteStashBudget =
        CVarDef.Create("wg.planet_site_stash_budget", 2f, CVar.SERVERONLY);

    /// <summary>
    /// Whether mindless bodies off a planet skip their upkeep (breath, blood, metabolism) with no player near, unless
    /// their ship is being flown, or they are bleeding or critical.
    /// </summary>
    public static readonly CVarDef<bool> OffPlanetDormancy =
        CVarDef.Create("wg.off_planet_dormancy", false, CVar.SERVERONLY);
}
