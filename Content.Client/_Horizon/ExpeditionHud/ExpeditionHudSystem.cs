using System.Numerics;
using Content.Shared._Horizon.ExpeditionHud;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.ExpeditionHud;

/// <summary>Что сейчас показывает таймер интерфейса экспедиции.</summary>
public enum ExpeditionHudPhase : byte
{
    /// <summary>Время до того, как пора возвращаться.</summary>
    Countdown,
    /// <summary>Пора возвращаться: время до вылета шаттла.</summary>
    Return,
    /// <summary>Пора возвращаться, игрок на борту шаттла.</summary>
    Aboard,
    /// <summary>Время вышло, шаттл улетел.</summary>
    Departed,
}

/// <summary>Строка задачи интерфейса.</summary>
public readonly record struct ExpeditionHudObjectiveLine(string Text, bool Finished);

/// <summary>Всё, что рисует интерфейс экспедиции в этот кадр.</summary>
public sealed class ExpeditionHudView
{
    public ExpeditionHudPhase Phase;
    public TimeSpan Timer;
    public readonly List<ExpeditionHudObjectiveLine> Objectives = new();
    public bool Completed;

    /// <summary>На что указывает компас и где это относительно игрока. Null: только стороны света.</summary>
    public ExpeditionCompassTarget CompassKind;
    public Vector2? ToCompassTarget;
}

/// <summary>
/// Интерфейс экспедиции в стиле Deep Rock Galactic в верхней полосе экрана: таймер по центру, компас слева от него,
/// задачи справа. Виден, пока игрок на карте экспедиции.
/// </summary>
public sealed class ExpeditionHudSystem : EntitySystem
{
    [Dependency] private readonly IOverlayManager _overlays = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;

    private ExpeditionHudOverlay? _overlay;
    private readonly ExpeditionHudView _view = new();

    public override void Initialize()
    {
        _overlay = new ExpeditionHudOverlay(this);
        _overlays.AddOverlay(_overlay);
    }

    public override void Shutdown()
    {
        if (_overlay != null)
            _overlays.RemoveOverlay(_overlay);
    }

    /// <summary>Собирает то, что сейчас надо показать. false: интерфейс не виден.</summary>
    public bool TryGetView(out ExpeditionHudView view)
    {
        view = _view;
        if (_player.LocalEntity is not { } player
            || !TryComp(player, out TransformComponent? xform)
            || xform.MapUid is not { } map
            || !TryComp<ExpeditionHudComponent>(map, out var hud))
        {
            return false;
        }

        view.Objectives.Clear();
        foreach (var objective in hud.Objectives)
        {
            var key = objective.Kind == ExpeditionObjectiveKind.Destroy
                ? "expedition-hud-objective-destroy"
                : "expedition-hud-objective-eliminate";
            var text = $"{Loc.GetString(key, ("name", objective.Name))}  {objective.Done}/{objective.Total}";
            view.Objectives.Add(new ExpeditionHudObjectiveLine(text, objective.Finished));
        }

        view.Completed = hud.Completed;

        var now = _timing.CurTime;
        var aboard = hud.Shuttle is { } shuttle && xform.GridUid is { } grid && GetNetEntity(grid) == shuttle;
        if (now >= hud.EndTime)
        {
            view.Phase = aboard ? ExpeditionHudPhase.Aboard : ExpeditionHudPhase.Departed;
            view.Timer = TimeSpan.Zero;
        }
        else if (now < hud.ExtractionAt)
        {
            view.Phase = ExpeditionHudPhase.Countdown;
            view.Timer = hud.ExtractionAt - now;
        }
        else
        {
            view.Phase = aboard ? ExpeditionHudPhase.Aboard : ExpeditionHudPhase.Return;
            view.Timer = hud.EndTime - now;
        }

        view.CompassKind = hud.CompassKind;
        view.ToCompassTarget = hud.CompassKind == ExpeditionCompassTarget.None || view.Phase == ExpeditionHudPhase.Aboard
            ? null
            : hud.CompassTarget - _xform.GetWorldPosition(xform);

        return true;
    }
}
