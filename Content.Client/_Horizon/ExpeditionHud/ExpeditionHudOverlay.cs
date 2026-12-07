using System.Numerics;
using Content.Shared._Horizon.ExpeditionHud;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.Enums;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.ExpeditionHud;

/// <summary>
/// Рисует интерфейс экспедиции (<see cref="ExpeditionHudSystem"/>) в стиле Deep Rock Galactic: тёмные полупрозрачные
/// плашки с цветной полосой, задачи с галочками и прогрессом, крупный таймер эвакуации по центру.
/// </summary>
public sealed class ExpeditionHudOverlay : Overlay
{
    [Dependency] private readonly IResourceCache _cache = default!;
    [Dependency] private readonly IUserInterfaceManager _ui = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IEyeManager _eye = default!;

    public override OverlaySpace Space => OverlaySpace.ScreenSpace;

    /// <summary>Отступ от верхнего и правого края экрана и зазор между таймером, компасом и задачами.</summary>
    private const float EdgeMargin = 6f;
    private const float Gap = 10f;
    private const float CompassRadius = 26f;
    private const float ObjectivesWidth = 260f;

    private static readonly Color Accent = Color.FromHex("#A6E35A"); // салатовый
    private static readonly Color Panel = Color.Black.WithAlpha(0.55f);
    private static readonly Color Done = Color.FromHex("#7FD35A");
    private static readonly Color Danger = Color.FromHex("#FF4A3A");
    private static readonly Color Muted = Color.FromHex("#C8C8C8");

    private readonly ExpeditionHudSystem _system;
    private float _fontScale = -1f;
    private Font _header = default!;
    private Font _text = default!;
    private Font _timer = default!;

    public ExpeditionHudOverlay(ExpeditionHudSystem system)
    {
        IoCManager.InjectDependencies(this);
        _system = system;
    }

    private void EnsureFonts(float scale)
    {
        if (MathHelper.CloseTo(scale, _fontScale))
            return;

        _fontScale = scale;
        var bold = _cache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Bold.ttf");
        var regular = _cache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Regular.ttf");
        _header = new VectorFont(bold, (int) MathF.Round(10 * scale));
        _text = new VectorFont(regular, (int) MathF.Round(11 * scale));
        _timer = new VectorFont(bold, (int) MathF.Round(18 * scale));
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        return _system.TryGetView(out _);
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (!_system.TryGetView(out var view))
            return;

        var scale = _ui.DefaultUIScale;
        EnsureFonts(scale);
        var h = args.ScreenHandle;
        var bounds = args.ViewportBounds;

        // Всё в верхней полосе экрана, чтобы не закрывать обзор: маленький таймер по центру, компас слева от него
        // (между кнопками меню и таймером), задачи справа у края экрана.
        var top = bounds.Top + EdgeMargin * scale;
        var gap = Gap * scale;
        var centerX = (bounds.Left + bounds.Right) / 2f;
        var (timerLeft, timerRight) = DrawTimer(h, view, new Vector2(centerX, top), scale);

        DrawCompass(h, view, new Vector2(timerLeft - gap - CompassRadius * scale, top), scale);

        DrawObjectives(h, view, bounds.Right - EdgeMargin * scale, timerRight + gap, top, scale);
    }

    /// <param name="right">Правый край плашки (край экрана).</param>
    /// <param name="minLeft">Левее этого плашка не заходит, чтобы не наезжать на таймер.</param>
    private void DrawObjectives(DrawingHandleScreen h, ExpeditionHudView view, float right, float minLeft, float top, float scale)
    {
        var pad = 6 * scale;
        var line = 17 * scale;
        var box = 10 * scale;
        var header = Loc.GetString(view.Completed ? "expedition-hud-objectives-done" : "expedition-hud-objectives");

        // Ширина плашки по самой длинной строке.
        var width = h.GetDimensions(_header, header, 1f).X;
        foreach (var o in view.Objectives)
            width = MathF.Max(width, box + 6 * scale + h.GetDimensions(_text, o.Text, 1f).X);
        width += pad * 2 + 4 * scale;
        // Ширина не дёргается от смены цифр прогресса: не меньше фиксированной.
        width = MathF.Max(width, ObjectivesWidth * scale);
        var origin = new Vector2(MathF.Max(minLeft, right - width), top);

        var rows = 1 + view.Objectives.Count;
        var height = pad * 2 + rows * line;
        h.DrawRect(UIBox2.FromDimensions(origin, new Vector2(width, height)), Panel);
        h.DrawRect(UIBox2.FromDimensions(origin, new Vector2(3 * scale, height)), view.Completed ? Done : Accent);

        var x = origin.X + pad + 4 * scale;
        var y = origin.Y + pad;
        h.DrawString(_header, new Vector2(x, y), header, view.Completed ? Done : Accent);
        y += line;

        foreach (var o in view.Objectives)
        {
            // Галочка: пустой квадрат или закрашенный.
            var check = UIBox2.FromDimensions(new Vector2(x, y + 3 * scale), new Vector2(box, box));
            if (o.Finished)
                h.DrawRect(check, Done);
            else
                h.DrawRect(check, Muted, filled: false);

            h.DrawString(_text, new Vector2(x + box + 6 * scale, y), o.Text, o.Finished ? Done : Color.White);
            y += line;
        }
    }

    /// <returns>Левый и правый края плашки таймера.</returns>
    private (float Left, float Right) DrawTimer(DrawingHandleScreen h, ExpeditionHudView view, Vector2 top, float scale)
    {
        var (label, color) = view.Phase switch
        {
            ExpeditionHudPhase.Countdown => ("expedition-hud-extraction-in", Color.White),
            ExpeditionHudPhase.Return => ("expedition-hud-return", Accent),
            ExpeditionHudPhase.Aboard => ("expedition-hud-aboard", Done),
            _ => ("expedition-hud-departed", Danger),
        };

        var labelText = Loc.GetString(label);
        var seconds = (int) Math.Ceiling(Math.Max(0, view.Timer.TotalSeconds));
        var timerText = $"{seconds / 60:00}:{seconds % 60:00}";

        // Последние 30 секунд до вылета: таймер красный и мигает.
        var timerColor = Color.White;
        if (view.Phase == ExpeditionHudPhase.Return && seconds <= 30)
        {
            var pulse = 0.6f + 0.4f * MathF.Sin((float) _timing.RealTime.TotalSeconds * 8f);
            timerColor = Danger.WithAlpha(pulse);
        }

        var labelSize = h.GetDimensions(_header, labelText, 1f);
        var timerSize = view.Phase == ExpeditionHudPhase.Departed ? Vector2.Zero : h.GetDimensions(_timer, timerText, 1f);
        var pad = 4 * scale;
        // Ширина плашки фиксирована: по самой длинной из надписей таймера, чтобы плашка не меняла размер.
        var width = FixedTimerWidth(h) + pad * 4;
        var height = pad * 2 + labelSize.Y + timerSize.Y;
        var origin = new Vector2(top.X - width / 2f, top.Y);

        h.DrawRect(UIBox2.FromDimensions(origin, new Vector2(width, height)), Panel);
        h.DrawRect(UIBox2.FromDimensions(origin + new Vector2(0, height - 2 * scale), new Vector2(width, 2 * scale)), color);

        var y = origin.Y + pad;
        h.DrawString(_header, new Vector2(top.X - labelSize.X / 2f, y), labelText, color);
        y += labelSize.Y;

        if (view.Phase != ExpeditionHudPhase.Departed)
        {
            h.DrawString(_timer, new Vector2(top.X - timerSize.X / 2f, y), timerText, timerColor);
            y += timerSize.Y;
        }

        return (origin.X, origin.X + width);
    }

    private static readonly string[] TimerLabels =
    {
        "expedition-hud-extraction-in", "expedition-hud-return",
        "expedition-hud-aboard", "expedition-hud-departed",
    };

    private float _fixedTimerWidth;
    private float _fixedTimerScale = -1f;

    private float FixedTimerWidth(DrawingHandleScreen h)
    {
        if (MathHelper.CloseTo(_fixedTimerScale, _fontScale))
            return _fixedTimerWidth;

        var width = h.GetDimensions(_timer, "88:88", 1f).X;
        foreach (var key in TimerLabels)
            width = MathF.Max(width, h.GetDimensions(_header, Loc.GetString(key), 1f).X);

        _fixedTimerWidth = width;
        _fixedTimerScale = _fontScale;
        return width;
    }

    /// <summary>
    /// Компас слева от таймера: стороны света и стрелка к цели (комплекс или свой шаттл) с расстоянием.
    /// Всё поворачивается вместе с камерой: «С» показывает туда, где на экране север.
    /// </summary>
    private void DrawCompass(DrawingHandleScreen h, ExpeditionHudView view, Vector2 top, float scale)
    {
        var radius = CompassRadius * scale;
        var center = top + new Vector2(0, radius);
        h.DrawCircle(center, radius, Panel);
        h.DrawCircle(center, radius, Accent.WithAlpha(0.5f), filled: false);

        // Стороны света с учётом поворота камеры.
        var letters = new (Vector2 Dir, string Key)[]
        {
            (new Vector2(0, 1), "expedition-hud-compass-n"),
            (new Vector2(1, 0), "expedition-hud-compass-e"),
            (new Vector2(0, -1), "expedition-hud-compass-s"),
            (new Vector2(-1, 0), "expedition-hud-compass-w"),
        };
        foreach (var (dir, key) in letters)
        {
            var letter = Loc.GetString(key);
            var size = h.GetDimensions(_text, letter, 1f);
            var pos = center + ToScreen(dir) * (radius - 8 * scale) - size / 2f;
            h.DrawString(_text, pos, letter, key == "expedition-hud-compass-n" ? Danger : Muted);
        }

        if (view.ToCompassTarget is not { } delta)
            return;

        var color = view.CompassKind == ExpeditionCompassTarget.Shuttle ? Accent : Color.White;

        // Стрелка от центра к краю и метка цели на ободе. Рядом с целью вместо стрелки точка в центре.
        var distance = delta.Length();
        if (distance > 1.5f)
        {
            var dir = ToScreen(Vector2.Normalize(delta));
            var side = new Vector2(-dir.Y, dir.X);
            var tip = center + dir * (radius - 2 * scale);
            var baseCenter = center + dir * (radius - 14 * scale);
            h.DrawPrimitives(DrawPrimitiveTopology.TriangleList,
                new[] { tip, baseCenter + side * 5 * scale, baseCenter - side * 5 * scale }, color);
            h.DrawLine(center, baseCenter, color.WithAlpha(0.8f));
        }

        h.DrawCircle(center, 3 * scale, color);

        var label = Loc.GetString("expedition-hud-compass-target-" + view.CompassKind.ToString().ToLowerInvariant(),
            ("meters", (int) MathF.Round(distance)));
        var labelSize = h.GetDimensions(_text, label, 1f);
        // Подпись шире круга: выравниваем по правому краю компаса, чтобы не залезать на таймер.
        var labelPos = new Vector2(center.X + radius - labelSize.X, center.Y + radius + 4 * scale);
        h.DrawRect(UIBox2.FromDimensions(labelPos - new Vector2(4 * scale, 1 * scale), labelSize + new Vector2(8 * scale, 2 * scale)), Panel);
        h.DrawString(_text, labelPos, label, color);
    }

    /// <summary>
    /// Направление в мире в направление на экране с учётом поворота камеры (как у пинпоинтера: угол камеры
    /// прибавляется), Y экрана вниз.
    /// </summary>
    private Vector2 ToScreen(Vector2 worldDir)
    {
        return WorldToScreenDirection(_eye.CurrentEye.Rotation, worldDir);
    }

    /// <summary>Направление в мире при повороте камеры <paramref name="eyeRotation"/> в направление на экране (Y вниз).</summary>
    public static Vector2 WorldToScreenDirection(Angle eyeRotation, Vector2 worldDir)
    {
        var view = eyeRotation.RotateVec(worldDir);
        return new Vector2(view.X, -view.Y);
    }
}
