using System.Linq;
using Content.Server._NF.CryoSleep;
using Content.Server.Administration;
using Content.Shared.Administration;
using Content.Shared.Ghost;
using Robust.Server.GameObjects;
using Robust.Server.Player;
using Robust.Shared.Console;
using Robust.Shared.Network;

namespace Content.Server._Horizon.Administration.Commands;

/// <summary>
/// Lists the bodies in cryosleep and their players, or teleports the admin's ghost to one of them.
/// </summary>
[AdminCommand(AdminFlags.Admin)]
public sealed partial class CryoBodiesCommand : LocalizedEntityCommands
{
    [Dependency] private CryoSleepSystem _cryo = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private IPlayerManager _players = default!;

    public override string Command => "cryobodies";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length > 1)
        {
            shell.WriteError(Loc.GetString("shell-wrong-arguments-number"));
            return;
        }

        var bodies = _cryo.GetCryosleepingBodies();
        if (args.Length == 0)
        {
            shell.WriteLine(Loc.GetString("cmd-cryobodies-count", ("count", bodies.Count)));
            foreach (var (listed, user) in bodies)
            {
                shell.WriteLine(Loc.GetString("cmd-cryobodies-entry",
                    ("player", PlayerName(user) ?? Loc.GetString("cmd-cryobodies-no-player")),
                    ("body", EntityManager.GetComponent<MetaDataComponent>(listed).EntityName),
                    ("id", EntityManager.GetNetEntity(listed).ToString())));
            }

            return;
        }

        EntityUid? target = null;
        foreach (var (candidate, user) in bodies)
        {
            if (!string.Equals(PlayerName(user), args[0], StringComparison.OrdinalIgnoreCase)
                && EntityManager.GetNetEntity(candidate).ToString() != args[0])
                continue;

            target = candidate;
            break;
        }

        if (target is not { } body)
        {
            shell.WriteError(Loc.GetString("cmd-cryobodies-not-found", ("target", args[0])));
            return;
        }

        // The storage map is paused: a living character sent there would be stuck.
        if (shell.Player?.AttachedEntity is not { } admin || !EntityManager.HasComponent<GhostComponent>(admin))
        {
            shell.WriteError(Loc.GetString("cmd-cryobodies-not-ghost"));
            return;
        }

        _transform.SetCoordinates(admin, EntityManager.GetComponent<TransformComponent>(body).Coordinates);
        shell.WriteLine(Loc.GetString("cmd-cryobodies-teleported",
            ("body", EntityManager.GetComponent<MetaDataComponent>(body).EntityName)));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        if (args.Length != 1)
            return CompletionResult.Empty;

        var options = _cryo.GetCryosleepingBodies()
            .Select(entry => new CompletionOption(
                PlayerName(entry.User) ?? EntityManager.GetNetEntity(entry.Body).ToString(),
                EntityManager.GetComponent<MetaDataComponent>(entry.Body).EntityName));
        return CompletionResult.FromHintOptions(options, Loc.GetString("cmd-cryobodies-hint"));
    }

    private string? PlayerName(NetUserId? user)
    {
        return user is { } id && _players.TryGetPlayerData(id, out var data) ? data.UserName : user?.ToString();
    }
}
