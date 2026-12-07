using Content.Server.Administration;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._Horizon.SeamlessPortal;

/// <summary>
/// Creates two seamless portal openings between the positions of four entities and links them together.
/// </summary>
[AdminCommand(AdminFlags.Mapping)]
public sealed class SeamlessPortalLinkCommand : LocalizedEntityCommands
{
    [Dependency] private readonly SeamlessPortalSystem _portal = default!;

    public override string Command => "seamlessportallink";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length != 4)
        {
            shell.WriteError(Loc.GetString("shell-wrong-arguments-number"));
            shell.WriteLine(Help);
            return;
        }

        var ents = new EntityUid[4];
        for (var i = 0; i < 4; i++)
        {
            if (!NetEntity.TryParse(args[i], out var net) || !EntityManager.TryGetEntity(net, out var uid))
            {
                shell.WriteError(Loc.GetString("shell-invalid-entity-uid", ("uid", args[i])));
                return;
            }

            ents[i] = uid.Value;
        }

        var a = _portal.CreateOpening(ents[0], ents[1], null, null);
        if (a == null)
        {
            shell.WriteError(Loc.GetString("cmd-seamlessportallink-invalid", ("max", SeamlessPortalSystem.MaxWidth)));
            return;
        }

        var b = _portal.CreateOpening(ents[2], ents[3], null, null);
        if (b == null)
        {
            EntityManager.QueueDeleteEntity(a.Value);
            shell.WriteError(Loc.GetString("cmd-seamlessportallink-invalid", ("max", SeamlessPortalSystem.MaxWidth)));
            return;
        }

        _portal.Link(
            (a.Value, EntityManager.GetComponent<Shared._Horizon.SeamlessPortal.SeamlessPortalComponent>(a.Value)),
            (b.Value, EntityManager.GetComponent<Shared._Horizon.SeamlessPortal.SeamlessPortalComponent>(b.Value)));

        shell.WriteLine(Loc.GetString("cmd-seamlessportallink-success", ("a", a.Value), ("b", b.Value)));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length switch
        {
            1 or 3 => CompletionResult.FromHint(Loc.GetString("cmd-seamlessportallink-hint-start")),
            2 or 4 => CompletionResult.FromHint(Loc.GetString("cmd-seamlessportallink-hint-end")),
            _ => CompletionResult.Empty,
        };
    }
}
