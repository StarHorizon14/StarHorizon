using System.Numerics;
using Content.Server.Administration;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._WG.TestRange;

/// <summary>StarHorizon: builds a test range for the ported AI, and spawns its threats beside the caller.</summary>
[AdminCommand(AdminFlags.Spawn)]
public sealed partial class WGTestRangeCommand : LocalizedEntityCommands
{
    [Dependency] private WGTestRangeSystem _range = default!;

    private static readonly string[] Subcommands = { "pirates", "boarders", "vehicle" };

    public override string Command => "wg_testmap";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (shell.Player is not { } player)
        {
            shell.WriteError(Loc.GetString("cmd-wg_testmap-no-player"));
            return;
        }

        if (args.Length == 0)
        {
            shell.WriteLine(Loc.GetString(_range.TryBuild(player, out var map)
                ? "cmd-wg_testmap-built"
                : "cmd-wg_testmap-failed", ("map", (int) map)));
            return;
        }

        var spawned = args[0] switch
        {
            "pirates" => _range.TrySpawnShip(player, "WGEncounterTestDabber"),
            "boarders" => _range.TrySpawnShip(player, "WGEncounterTestBoarder"),
            "vehicle" => _range.TrySpawnVehicle(player),
            _ => (bool?) null,
        };

        if (spawned is not { } done)
            shell.WriteLine(Help);
        else
            shell.WriteLine(Loc.GetString(done ? "cmd-wg_testmap-spawned" : "cmd-wg_testmap-spawn-failed"));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args) =>
        args.Length == 1 ? CompletionResult.FromOptions(Subcommands) : CompletionResult.Empty;
}
