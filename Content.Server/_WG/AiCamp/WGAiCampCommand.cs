using System.Linq;
using Content.Server.Administration;
using Content.Shared._WG.AiCamp;
using Content.Shared.Administration;
using Robust.Shared.Console;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.AiCamp;

/// <summary>StarHorizon: spawns an NPC camp where the admin stands.</summary>
[AdminCommand(AdminFlags.Spawn)]
public sealed partial class WGAiCampCommand : LocalizedEntityCommands
{
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private WGAiCampSystem _camp = default!;

    private const string DefaultCamp = "WGAiCampPirates";

    public override string Command => "wg_aicamp";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (shell.Player is not { } player)
        {
            shell.WriteError(Loc.GetString("cmd-wg_aicamp-no-player"));
            return;
        }

        // StarHorizon: wg_aicamp [camp] [guards=N] [ship=0|1] [tents=0|1]
        var camp = args.Length >= 1 && !args[0].Contains('=') ? args[0] : DefaultCamp;
        var options = new WGAiCampOptions();
        foreach (var arg in args)
        {
            var parts = arg.Split('=', 2);
            if (parts.Length != 2)
            {
                if (arg == camp)
                    continue;

                shell.WriteLine(Help);
                return;
            }

            var ok = parts[0] switch
            {
                "guards" => int.TryParse(parts[1], out var n) && n >= 0 && (options.Guards = n) != null,
                "ship" => TryFlag(parts[1], out options.Ship),
                "tents" => TryFlag(parts[1], out options.Tents),
                _ => false,
            };

            if (!ok)
            {
                shell.WriteLine(Help);
                return;
            }
        }

        if (!_prototypes.HasIndex<WGAiCampPrototype>(camp))
        {
            shell.WriteError(Loc.GetString("cmd-wg_aicamp-unknown", ("camp", camp)));
            return;
        }

        shell.WriteLine(_camp.TrySpawnCamp(player, camp, options, out var guards)
            ? Loc.GetString("cmd-wg_aicamp-spawned", ("guards", guards))
            : Loc.GetString("cmd-wg_aicamp-no-floor"));
    }

    private static bool TryFlag(string value, out bool flag)
    {
        flag = value is "1" or "true" or "yes";
        return flag || value is "0" or "false" or "no";
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args) => args.Length == 1
        ? CompletionResult.FromOptions(_prototypes.EnumeratePrototypes<WGAiCampPrototype>().Select(p => p.ID))
        : CompletionResult.FromOptions(new[] { "guards=", "ship=0", "ship=1", "tents=0", "tents=1" });
}
