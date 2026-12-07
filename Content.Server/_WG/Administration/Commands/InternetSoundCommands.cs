using Content.Server._WG.Audio.InternetSound;
using Content.Server.Administration;
using Content.Shared._WG.Administration;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._WG.Administration.Commands;

/// <summary>
/// Plays a YouTube, SoundCloud or other yt-dlp supported link to every connected player.
/// </summary>
[AdminCommand(AdminFlags.Fun)]
public sealed partial class PlayInternetSoundCommand : LocalizedEntityCommands
{
    [Dependency] private InternetSoundSystem _internetSound = default!;

    public override string Command => WolfgateAdminCommands.PlayInternetSound;

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            shell.WriteError(Loc.GetString("cmd-playinternetsound-invalid-args"));
            shell.WriteLine(Help);
            return;
        }

        if (!InternetSoundCommandArgs.TryParseStealth(shell, args, 1, out var stealth))
            return;

        _internetSound.Play(shell.Player, args[0], stealth);
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length switch
        {
            1 => CompletionResult.FromHint(Loc.GetString("cmd-playinternetsound-hint")),
            2 => CompletionResult.FromHintOptions(CompletionHelper.Booleans, Loc.GetString("cmd-playinternetsound-hint-stealth")),
            _ => CompletionResult.Empty,
        };
    }
}

// StarHorizon: Wolfgate's playinternetsoundpa (play over a ship's PA) is left out; ShipPa is not ported.

/// <summary>
/// The optional stealth flag both play commands take.
/// </summary>
internal static class InternetSoundCommandArgs
{
    public static bool TryParseStealth(IConsoleShell shell, string[] args, int index, out bool stealth)
    {
        stealth = false;

        if (args.Length <= index || bool.TryParse(args[index], out stealth))
            return true;

        shell.WriteError(Loc.GetString("cmd-playinternetsound-invalid-stealth", ("value", args[index])));
        return false;
    }
}

/// <summary>
/// Stops the current internet sound for everyone and cancels any fetch in progress.
/// </summary>
[AdminCommand(AdminFlags.Fun)]
public sealed partial class StopInternetSoundCommand : LocalizedEntityCommands
{
    [Dependency] private InternetSoundSystem _internetSound = default!;

    public override string Command => WolfgateAdminCommands.StopInternetSound;

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        _internetSound.Stop(shell.Player);
    }
}
