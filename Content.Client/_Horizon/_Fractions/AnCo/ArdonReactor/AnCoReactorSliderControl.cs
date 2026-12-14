using System.Numerics;
using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Shared.Input;
using Robust.Shared.Timing;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Вертикальный ползунок в стиле консоли АнКо: иконка сверху, рамка, стрелки ↑↓ и красный бегунок.
/// Значение 0..1, тянется мышью; пока ползунок тянут, состояние с сервера его не трогает.
/// </summary>
public sealed class AnCoReactorSliderControl : Control
{
    private const float IconSize = 16f;
    private const float IconGap = 4f;
    private const float TrackPadding = 14f;
    private const float HandleHeight = 6f;
    private const float SendInterval = 0.15f;

    public readonly AnCoReactorSlider Kind;

    /// <summary>Значение изменено игроком.</summary>
    public event Action<float>? OnValueChanged;

    public float Value { get; private set; }

    public bool Disabled { get; set; }

    public bool Dragging { get; private set; }

    private float _sendTimer;
    private bool _pending;

    public AnCoReactorSliderControl(AnCoReactorSlider kind)
    {
        Kind = kind;
        MinSize = new Vector2(24, 118);
        MouseFilter = MouseFilterMode.Stop;
        ToolTip = Loc.GetString(kind switch
        {
            AnCoReactorSlider.Coolant => "anco-ardon-reactor-slider-coolant",
            AnCoReactorSlider.Decay => "anco-ardon-reactor-slider-decay",
            _ => "anco-ardon-reactor-slider-openness",
        });
    }

    public void SetValue(float value)
    {
        if (Dragging)
            return;

        Value = Math.Clamp(value, 0f, 1f);
    }

    protected override void KeyBindDown(GUIBoundKeyEventArgs args)
    {
        base.KeyBindDown(args);

        if (Disabled || args.Function != EngineKeyFunctions.UIClick)
            return;

        Dragging = true;
        SetFromPosition(args.RelativePosition.Y);
        args.Handle();
    }

    protected override void KeyBindUp(GUIBoundKeyEventArgs args)
    {
        base.KeyBindUp(args);

        if (args.Function != EngineKeyFunctions.UIClick || !Dragging)
            return;

        Dragging = false;
        Flush();
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);

        if (!Dragging)
            return;

        if (Disabled)
        {
            Dragging = false;
            return;
        }

        var mouse = UserInterfaceManager.MousePositionScaled.Position - GlobalPosition;
        SetFromPosition(mouse.Y);

        _sendTimer += args.DeltaSeconds;
        if (_sendTimer >= SendInterval)
            Flush();
    }

    private void SetFromPosition(float y)
    {
        var top = IconSize + IconGap + TrackPadding;
        var bottom = Size.Y - TrackPadding;
        if (bottom <= top)
            return;

        var value = Math.Clamp(1f - (y - top) / (bottom - top), 0f, 1f);
        if (MathF.Abs(value - Value) < 0.001f)
            return;

        Value = value;
        _pending = true;
    }

    private void Flush()
    {
        _sendTimer = 0f;
        if (!_pending)
            return;

        _pending = false;
        OnValueChanged?.Invoke(Value);
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        var scale = UIScale;
        var w = PixelSize.X;
        var h = PixelSize.Y;

        var line = Disabled ? AnCoConsoleTheme.Muted : AnCoConsoleTheme.Heading;
        var accent = Disabled ? AnCoConsoleTheme.Disabled : AnCoConsoleTheme.Heading;
        var handleColor = Disabled ? AnCoConsoleTheme.Disabled : (Dragging ? AnCoConsoleTheme.Accent : AnCoConsoleTheme.Heading);

        // Иконка над ползунком.
        var iconBox = UIBox2.FromDimensions(new Vector2((w - IconSize * scale) / 2f, 0), new Vector2(IconSize * scale, IconSize * scale));
        DrawIcon(handle, iconBox, accent);

        // Рамка ползунка.
        var trackTop = (IconSize + IconGap) * scale;
        var track = new UIBox2(0, trackTop, w, h);
        handle.DrawRect(track, AnCoConsoleTheme.MapBackground);
        handle.DrawRect(track, AnCoConsoleTheme.Border, false);

        var cx = w / 2f;
        var pad = TrackPadding * scale;

        // Тонкая направляющая и стрелки ↑ ↓.
        handle.DrawLine(new Vector2(cx, trackTop + pad), new Vector2(cx, h - pad), line);
        DrawArrow(handle, new Vector2(cx, trackTop + 4 * scale), true, scale, line);
        DrawArrow(handle, new Vector2(cx, h - 4 * scale), false, scale, line);

        // Бегунок.
        var y = trackTop + pad + (1f - Value) * (h - trackTop - pad * 2);
        var hw = MathF.Min(w * 0.4f, 9 * scale);
        var hh = HandleHeight * scale / 2f;
        handle.DrawRect(new UIBox2(cx - hw, y - hh, cx + hw, y + hh), handleColor);
    }

    private static void DrawArrow(DrawingHandleScreen handle, Vector2 tip, bool up, float scale, Color color)
    {
        var dy = (up ? 4f : -4f) * scale;
        var dx = 3f * scale;
        handle.DrawLine(tip, tip + new Vector2(-dx, dy), color);
        handle.DrawLine(tip, tip + new Vector2(dx, dy), color);
        handle.DrawLine(tip, tip + new Vector2(0, dy * 2), color);
    }

    private void DrawIcon(DrawingHandleScreen handle, UIBox2 box, Color color)
    {
        Vector2 P(float x, float y) => box.TopLeft + new Vector2(x * box.Width, y * box.Height);

        switch (Kind)
        {
            case AnCoReactorSlider.Coolant:
                // Капля.
                Strip(handle, color,
                    P(0.5f, 0f), P(0.72f, 0.45f), P(0.78f, 0.7f), P(0.65f, 0.92f),
                    P(0.5f, 1f), P(0.35f, 0.92f), P(0.22f, 0.7f), P(0.28f, 0.45f), P(0.5f, 0f));
                break;
            case AnCoReactorSlider.Decay:
                // Молния.
                Strip(handle, color,
                    P(0.62f, 0f), P(0.25f, 0.55f), P(0.5f, 0.55f), P(0.38f, 1f),
                    P(0.78f, 0.42f), P(0.52f, 0.42f), P(0.62f, 0f));
                break;
            default:
                // Стрелка вверх и приоткрытая створка.
                Strip(handle, color, P(0.25f, 1f), P(0.25f, 0.05f));
                Strip(handle, color, P(0.08f, 0.25f), P(0.25f, 0.05f), P(0.42f, 0.25f));
                Strip(handle, color, P(0.55f, 0.35f), P(0.55f, 1f), P(0.92f, 1f), P(0.92f, 0.2f), P(0.7f, 0.2f));
                break;
        }
    }

    private static void Strip(DrawingHandleScreen handle, Color color, params Vector2[] points)
    {
        for (var i = 1; i < points.Length; i++)
        {
            handle.DrawLine(points[i - 1], points[i], color);
        }
    }
}
