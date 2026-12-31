#nullable enable
using Content.Shared.CCVar;
using Robust.Shared; // WOLFGATE(Tests)

namespace Content.IntegrationTests;

// Partial class containing test cvars
// This could probably be merged into the main file, but I'm keeping it separate to reduce
// conflicts for forks.
public static partial class PoolManager
{
    public static readonly (string cvar, string value)[] TestCvars =
    {
        // @formatter:off
        (CCVars.DatabaseSynchronous.Name,     "true"),
        (CCVars.DatabaseSqliteDelay.Name,     "0"),
        (CCVars.HolidaysEnabled.Name,         "false"),
        (CCVars.GameMap.Name,                 TestMap),
        (CCVars.AdminLogsQueueSendDelay.Name, "0"),
        (CCVars.NPCMaxUpdates.Name,           "999999"),
        (CCVars.GameRoleTimers.Name,          "false"),
        (CCVars.GameRoleLoadoutTimers.Name,   "false"),
        (CCVars.GameRoleWhitelist.Name,       "false"),
        (CCVars.GridFill.Name,                "false"),
        (CCVars.PreloadGrids.Name,            "false"),
        (CCVars.ArrivalsShuttles.Name,        "false"),
        (CCVars.EmergencyShuttleEnabled.Name, "false"),
        (CCVars.ProcgenPreload.Name,          "false"),
        (CCVars.WorldgenEnabled.Name,         "false"),
        (CCVars.GatewayGeneratorEnabled.Name, "false"),
        (CCVars.GameDummyTicker.Name, "true"),
        (CCVars.GameLobbyEnabled.Name, "false"),
        (CCVars.ConfigPresetDevelopment.Name, "false"),
        (CCVars.AdminLogsEnabled.Name, "false"),
        (CCVars.AutosaveEnabled.Name, "false"),
        (CCVars.InteractionRateLimitCount.Name, "9999999"),
        (CCVars.InteractionRateLimitPeriod.Name, "0.1"),
        (CCVars.MovementMobPushing.Name, "false"),
        (CCVars.GameLobbyDefaultPreset.Name, "nftest"), // Frontier: Adventure takes ages, default to nftest (no need to test events we will not run, e.g. meteor swarm)
        (CCVars.StaticStorageUI.Name, "true"), // Frontier: causes storage test failures
        ("wg.companies.create_hours", "0"), // WOLFGATE(Companies): test players have no playtime
        ("wg.companies.create_fee", "0"), // WOLFGATE(Companies): tests check balances without the creation fee
        ("wg.encounters.simulate", "false"), // WOLFGATE(Encounters): tests spawn real ships unless they turn simulation on
        ("wg.encounters.vote", "false"), // WOLFGATE(Encounters): a round-restart vote throws on a dummy session's join
        (CVars.NetLogLateMsg.Name, "false"), // WOLFGATE(Tests): the client's guidebook request lands a tick late while the pair connects; the warning failed every pair
        (CCVars.StorageLimit.Name, "1")// Frontier: test failures with multiple storage enabled
    };

    // WOLFGATE START: server-only cvars; the client doesn't register them and would warn about an unknown cvar
    public static readonly (string cvar, string value)[] ServerTestCvars =
    {
        ("wg.planet_site_stash", "false"), // WOLFGATE(Dormancy): tests look at NPCs on a planet with nobody near
        ("wg.shipyard.async_purchase", "false"), // WOLFGATE(Performance): purchase tests check the ship the moment they buy it
    };
    // WOLFGATE END
}
