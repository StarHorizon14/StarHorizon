using System.Linq;
using Content.Server.Administration;
using Content.Shared._Horizon.Planet;
using Content.Shared.Administration;
using Robust.Shared.Console;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.AiPlanet;

/// <summary>StarHorizon: creates a planet with NPC camps on it and moves the admin there.</summary>
[AdminCommand(AdminFlags.Spawn)]
public sealed partial class WGAiPlanetCommand : LocalizedEntityCommands
{
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private WGAiPlanetSystem _planet = default!;

    private const string DefaultKind = "Grasslands";

    public override string Command => "wg_aiplanet";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (shell.Player is not { } player)
        {
            shell.WriteError(Loc.GetString("cmd-wg_aiplanet-no-player"));
            return;
        }

        if (args.Length > 1)
        {
            shell.WriteLine(Help);
            return;
        }

        var kind = args.Length == 1 ? args[0] : DefaultKind;
        shell.WriteLine(_planet.TryCreate(player, kind, out var map)
            ? Loc.GetString("cmd-wg_aiplanet-created", ("map", (int) map))
            : Loc.GetString("cmd-wg_aiplanet-unknown", ("kind", kind)));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args) => args.Length == 1
        ? CompletionResult.FromOptions(_prototypes.EnumeratePrototypes<PlanetPrototype>().Select(p => p.ID))
        : CompletionResult.Empty;
}
