using System.Numerics;
using Content.Shared._Horizon.ExpeditionHud;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.ExpeditionHud;

/// <summary>
/// Интерфейс экспедиции (<see cref="ExpeditionHudSystem"/>) в стиле Deep Rock Galactic: тёмные полупрозрачные плашки
/// с цветной полосой. Лежит поверх игровой сцены (во вьюпорте) и следует за ней при смене раскладки и масштаба UI:
/// таймер сверху по центру, компас справа от него, задачи в правом нижнем углу. Если на место плашки попадает другой
/// интерфейс (чат, хотбар), плашка его обходит.
/// </summary>
public sealed class ExpeditionHudControl : Control
{
    [Dependency] private readonly IResourceCache _cache = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IEyeManager _eye = default!;

    /// <summary>Отступ от краёв сцены и зазор между таймером и компасом.</summary>
    private const float EdgeMargin = 6f;
    private const float Gap = 10f;
    private const float CompassRadius = 26f;
    private const float ObjectivesWidth = 260f;
    /// <summary>Высота верхней полосы (таймер и компас с подписью).</summary>
    private const float TopBandHeight = 90f;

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

    /// <summary>Прямоугольники другого интерфейса поверх сцены (чат, хотбар) в своих пикселях: плашки их обходят.</summary>
    public Func<List<UIBox2>>? Obstacles;

    public ExpeditionHudControl(ExpeditionHudSystem system)
    {
        IoCManager.InjectDependencies(this);
        _system = system;
        MouseFilter = MouseFilterMode.Ignore;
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

    protected override void FrameUpdate(FrameEventArgs args)
    {
        Visible = _system.TryGetView(out _);
    }

    protected override void Draw(DrawingHandleScreen h)
    {
        if (!_system.TryGetView(out var view))
            return;

        var scale = UIScale;
        EnsureFonts(scale);
        var size = PixelSize;
        var margin = EdgeMargin * scale;
        var gap = Gap * scale;

        var obstacles = Obstacles?.Invoke() ?? new List<UIBox2>();

        // Верхняя группа: таймер по центру сцены и компас справа от него. Если справа мешает чат, группа сдвигается
        // влево от него.
        var timerWidth = TimerWidth(h, scale);
        var compassWidth = CompassWidth(h, view, scale);
        var top = margin;
        var band = TopBandHeight * scale;
        var timerCenter = size.X / 2f;
        var limit = size.X - margin;
        foreach (var box in obstacles)
        {
            if (box.Top < top + band && box.Bottom > top && box.Left > timerCenter - timerWidth / 2f)
                limit = MathF.Min(limit, box.Left - margin);
        }

        var groupRight = timerCenter + timerWidth / 2f + gap + compassWidth;
        if (groupRight > limit)
            timerCenter -= groupRight - limit;
        timerCenter = MathF.Max(timerCenter, timerWidth / 2f + margin);

        DrawTimer(h, view, new Vector2(timerCenter, top), scale);
        DrawCompass(h, view, new Vector2(timerCenter + timerWidth / 2f + gap + compassWidth / 2f, top), scale);

        // Задачи в правом нижнем углу; если там хотбар или чат, плашка поднимается над ними.
        var objectives = ObjectivesSize(h, view, scale);
        var bottom = size.Y - margin;
        var left = size.X - margin - objectives.X;
        foreach (var box in obstacles)
        {
            if (box.Left < size.X - margin && box.Right > left && box.Top < bottom && box.Bottom > bottom - objectives.Y)
                bottom = MathF.Min(bottom, box.Top - margin);
        }

        DrawObjectives(h, view, new Vector2(size.X - margin, bottom), objectives, scale);
    }

    private Vector2 ObjectivesSize(DrawingHandleScreen h, ExpeditionHudView view, float scale)
    {
        var pad = 6 * scale;
        var header = Loc.GetString(view.Completed ? "expedition-hud-objectives-done" : "expedition-hud-objectives");

        // Ширина плашки по самой длинной строке, но не меньше фиксированной, чтобы не дёргалась от смены цифр.
        var width = h.GetDimensions(_header, header, 1f).X;
        foreach (var o in view.Objectives)
            width = MathF.Max(width, 16 * scale + h.GetDimensions(_text, o.Text, 1f).X);
        width = MathF.Max(width + pad * 2 + 4 * scale, ObjectivesWidth * scale);
        return new Vector2(width, pad * 2 + (1 + view.Objectives.Count) * 17 * scale);
    }

    /// <param name="bottomRight">Правый нижний угол плашки.</param>
    private void DrawObjectives(DrawingHandleScreen h, ExpeditionHudView view, Vector2 bottomRight, Vector2 size, float scale)
    {
        var pad = 6 * scale;
        var line = 17 * scale;
        var box = 10 * scale;
        var header = Loc.GetString(view.Completed ? "expedition-hud-objectives-done" : "expedition-hud-objectives");
        var (width, height) = (size.X, size.Y);
        var origin = bottomRight - size;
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

    private float TimerWidth(DrawingHandleScreen h, float scale) => FixedTimerWidth(h) + 4 * scale * 4;

    private void DrawTimer(DrawingHandleScreen h, ExpeditionHudView view, Vector2 top, float scale)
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
        var width = TimerWidth(h, scale);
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

    private string? CompassLabel(ExpeditionHudView view)
    {
        return view.ToCompassTarget is { } delta
            ? Loc.GetString("expedition-hud-compass-target-" + view.CompassKind.ToString().ToLowerInvariant(),
                ("meters", (int) MathF.Round(delta.Length())))
            : null;
    }

    /// <summary>Ширина компаса с подписью цели под ним.</summary>
    private float CompassWidth(DrawingHandleScreen h, ExpeditionHudView view, float scale)
    {
        var width = CompassRadius * 2 * scale;
        if (CompassLabel(view) is { } label)
            width = MathF.Max(width, h.GetDimensions(_text, label, 1f).X + 8 * scale);
        return width;
    }

    /// <summary>
    /// Компас справа от таймера: стороны света и стрелка к цели (комплекс или свой шаттл) с расстоянием.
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

        var label = CompassLabel(view)!;
        var labelSize = h.GetDimensions(_text, label, 1f);
        var labelPos = new Vector2(center.X - labelSize.X / 2f, center.Y + radius + 4 * scale);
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
