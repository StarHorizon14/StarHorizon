#nullable enable
using Content.Shared.CCVar;
using Robust.Shared;
using Robust.Shared.Configuration;
using Robust.UnitTesting;

namespace Content.IntegrationTests;

// Partial class containing cvar logic
public static partial class PoolManager
{
    private static readonly (string cvar, string value)[] TestCvars =
    {
        // @formatter:off
        (CCVars.DatabaseSynchronous.Name,     "true"),
        (CCVars.DatabaseSqliteDelay.Name,     "0"),
        (CCVars.HolidaysEnabled.Name,         "false"),
        (CCVars.GameMap.Name,                 TestMap),
        (CCVars.AdminLogsQueueSendDelay.Name, "0"),
        (CVars.NetPVS.Name,                   "false"),
        (CCVars.NPCMaxUpdates.Name,           "999999"),
        (CVars.ThreadParallelCount.Name,      "1"),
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
        (CVars.ReplayClientRecordingEnabled.Name, "false"),
        (CVars.ReplayServerRecordingEnabled.Name, "false"),
        (CCVars.GameDummyTicker.Name, "true"),
        (CCVars.GameLobbyEnabled.Name, "false"),
        (CCVars.ConfigPresetDevelopment.Name, "false"),
        (CCVars.AdminLogsEnabled.Name, "false"),
        (CCVars.AutosaveEnabled.Name, "false"),
        (CVars.NetBufferSize.Name, "0"),
        (CCVars.InteractionRateLimitCount.Name, "9999999"),
        (CCVars.InteractionRateLimitPeriod.Name, "0.1"),
        (CCVars.MovementMobPushing.Name, "false"),
        (CCVars.GameLobbyDefaultPreset.Name, "nftest"), // Frontier: Adventure takes ages, default to nftest (no need to test events we will not run, e.g. meteor swarm)
        ("wg.companies.create_hours", "0"), // WOLFGATE(Companies): test players have no playtime
        ("wg.companies.create_fee", "0"), // WOLFGATE(Companies): tests check balances without the creation fee
        (CCVars.StorageLimit.Name, "1"),// Frontier: test failures with multiple storage enabled
        (CVars.NetLogLateMsg.Name, "false"), // WOLFGATE(Tests): the client's guidebook request lands a tick late while the pair connects; the warning failed every pair
    };

    // WOLFGATE START: server-only cvars; the client doesn't register them and would warn about an unknown cvar
    private static readonly (string cvar, string value)[] ServerTestCvars =
    {
        ("wg.encounters.simulate", "false"), // WOLFGATE(Encounters): tests spawn real ships unless they turn simulation on
        ("wg.encounters.vote", "false"), // WOLFGATE(Encounters): a round-restart vote throws on a dummy session's join
        ("wg.shipyard.async_purchase", "false"), // WOLFGATE(Performance): purchase tests check the ship the moment they buy it
    };
    // WOLFGATE END

    // Horizon: client-only cvars. The server doesn't register them and would warn about an unknown cvar.
    private static readonly (string cvar, string value)[] ClientTestCvars =
    {
        (CCVars.StaticStorageUI.Name, "true"), // Frontier: causes storage test failures
    };

    public static async Task SetupCVars(RobustIntegrationTest.IntegrationInstance instance, PoolSettings settings)
    {
        var cfg = instance.ResolveDependency<IConfigurationManager>();
        await instance.WaitPost(() =>
        {
            if (cfg.IsCVarRegistered(CCVars.GameDummyTicker.Name))
                cfg.SetCVar(CCVars.GameDummyTicker, settings.UseDummyTicker);

            if (cfg.IsCVarRegistered(CCVars.GameLobbyEnabled.Name))
                cfg.SetCVar(CCVars.GameLobbyEnabled, settings.InLobby);

            if (instance is RobustIntegrationTest.ClientIntegrationInstance && cfg.IsCVarRegistered(CVars.NetInterp.Name)) // Horizon: client-only cvar, server warns
                cfg.SetCVar(CVars.NetInterp, settings.DisableInterpolate);

            if (cfg.IsCVarRegistered(CCVars.GameMap.Name))
                cfg.SetCVar(CCVars.GameMap, settings.Map);

            if (cfg.IsCVarRegistered(CCVars.AdminLogsEnabled.Name))
                cfg.SetCVar(CCVars.AdminLogsEnabled, settings.AdminLogsEnabled);

            if (instance is RobustIntegrationTest.ClientIntegrationInstance && cfg.IsCVarRegistered(CVars.NetInterp.Name)) // Horizon: client-only cvar, server warns
                cfg.SetCVar(CVars.NetInterp, !settings.DisableInterpolate);

            if (cfg.IsCVarRegistered(CCVars.GameLobbyDefaultPreset.Name) && !string.IsNullOrEmpty(settings.GameLobbyDefaultPreset)) // Frontier
                cfg.SetCVar(CCVars.GameLobbyDefaultPreset, settings.GameLobbyDefaultPreset); // Frontier
        });
    }

    private static void SetDefaultCVars(RobustIntegrationTest.IntegrationOptions options)
    {
        foreach (var (cvar, value) in TestCvars)
        {
            options.CVarOverrides[cvar] = value;
        }

        if (options is not RobustIntegrationTest.ClientIntegrationOptions)
        {
            // WOLFGATE START
            foreach (var (cvar, value) in ServerTestCvars)
            {
                options.CVarOverrides[cvar] = value;
            }
            // WOLFGATE END
            return;
        }

        foreach (var (cvar, value) in ClientTestCvars)
        {
            options.CVarOverrides[cvar] = value;
        }
    }
}
