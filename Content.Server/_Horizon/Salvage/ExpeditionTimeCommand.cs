using System.Globalization;
using Content.Server.Administration;
using Content.Server.Salvage.Expeditions;
using Content.Shared.Administration;
using Content.Shared.Salvage.Expeditions;
using Robust.Shared.Console;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.Salvage;

/// <summary>
/// Меняет время экспедиции: <c>N</c> ставит остаток N минут, <c>+N</c> прибавляет, <c>-N</c> убавляет (до нуля -
/// экспедиция заканчивается). Без uid карты: экспедиция, на которой стоит вызвавший, иначе все идущие.
/// </summary>
[AdminCommand(AdminFlags.Debug)]
public sealed class ExpeditionTimeCommand : LocalizedEntityCommands
{
    [Dependency] private readonly IGameTiming _timing = default!;

    public override string Command => "expeditiontime";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            shell.WriteError(Loc.GetString("shell-wrong-arguments-number"));
            shell.WriteLine(Help);
            return;
        }

        var text = args[0];
        var sign = text[0] switch { '+' => 1, '-' => -1, _ => 0 };
        if (!float.TryParse(sign == 0 ? text : text[1..], NumberStyles.Float, CultureInfo.InvariantCulture, out var minutes)
            || minutes < 0)
        {
            shell.WriteError(Loc.GetString("shell-argument-must-be-number"));
            return;
        }

        EntityUid? only = null;
        if (args.Length == 2)
        {
            if (!NetEntity.TryParse(args[1], out var net) || !EntityManager.TryGetEntity(net, out var uid))
            {
                shell.WriteError(Loc.GetString("shell-invalid-entity-uid", ("uid", args[1])));
                return;
            }

            only = uid;
        }
        else if (shell.Player?.AttachedEntity is { } player
                 && EntityManager.GetComponent<TransformComponent>(player).MapUid is { } map
                 && EntityManager.HasComponent<SalvageExpeditionComponent>(map))
        {
            only = map;
        }

        var now = _timing.CurTime;
        var delta = TimeSpan.FromMinutes(minutes);
        var count = 0;
        var query = EntityManager.EntityQueryEnumerator<SalvageExpeditionComponent>();
        while (query.MoveNext(out var uid, out var expedition))
        {
            if (only != null && only != uid)
                continue;

            var end = sign switch
            {
                > 0 => expedition.EndTime + delta,
                < 0 => expedition.EndTime - delta,
                _ => now + delta,
            };
            if (end < now)
                end = now;

            // Время прибавили: отсчёт конца начинается заново, объявления и музыка придут вовремя.
            if (end > expedition.EndTime && expedition.Stage > ExpeditionStage.Running)
            {
                expedition.Stage = ExpeditionStage.Running;
                EntityManager.Dirty(uid, expedition);
            }

            expedition.EndTime = end;
            shell.WriteLine(Loc.GetString("cmd-expeditiontime-set",
                ("map", EntityManager.ToPrettyString(uid)), ("minutes", (end - now).TotalMinutes.ToString("F1", CultureInfo.InvariantCulture))));
            count++;
        }

        if (count == 0)
            shell.WriteLine(Loc.GetString("cmd-expeditiontime-none"));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length switch
        {
            1 => CompletionResult.FromHint(Loc.GetString("cmd-expeditiontime-hint-minutes")),
            2 => CompletionResult.FromHint(Loc.GetString("cmd-expeditiontime-hint-map")),
            _ => CompletionResult.Empty,
        };
    }
}
