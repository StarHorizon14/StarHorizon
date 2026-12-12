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

        if (args.Length > 1)
        {
            shell.WriteLine(Help);
            return;
        }

        var camp = args.Length == 1 ? args[0] : DefaultCamp;
        if (!_prototypes.HasIndex<WGAiCampPrototype>(camp))
        {
            shell.WriteError(Loc.GetString("cmd-wg_aicamp-unknown", ("camp", camp)));
            return;
        }

        shell.WriteLine(_camp.TrySpawnCamp(player, camp, out var guards)
            ? Loc.GetString("cmd-wg_aicamp-spawned", ("guards", guards))
            : Loc.GetString("cmd-wg_aicamp-no-floor"));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args) => args.Length == 1
        ? CompletionResult.FromOptions(_prototypes.EnumeratePrototypes<WGAiCampPrototype>().Select(p => p.ID))
        : CompletionResult.Empty;
}
