using System.Numerics;
using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.Input;
using Robust.Shared.Timing;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Вертикальный ползунок в стиле макета: плитка-иконка, под ней металлическая трубка и красный бегунок.
/// Значение 0..1, тянется мышью; пока ползунок тянут, состояние с сервера его не трогает.
/// Размеры в пикселях спрайтов, рисуется целым кратным масштабом.
/// </summary>
public sealed class AnCoReactorSliderControl : Control
{
    private const string TexturePath = "/Textures/_Horizon/_Fractions/AnCo/Interface/ArdonReactor/";

    // Размеры спрайтов.
    private const int TileSize = 13;
    private const int TileGap = 2;
    private const int TrackHeight = 50;
    private const int HandleWidth = 9;
    private const int HandleHeight = 5;
    private const float HandleMargin = 4f; // Запас сверху и снизу, пикселей спрайта.
    private const float BaseScale = 2f;
    private const float SendInterval = 0.06f;
    private const float HoldTime = 0.6f;

    public readonly AnCoReactorSlider Kind;

    /// <summary>Значение изменено игроком.</summary>
    public event Action<float>? OnValueChanged;

    public float Value { get; private set; }

    public bool Disabled { get; set; }

    public bool Dragging { get; private set; }

    private readonly Texture _track;
    private readonly Texture _handle;
    private readonly Texture _icon;

    // После отпускания держим локальное значение, пока сервер не подтвердит его (или не выйдет время),
    // иначе устаревшее состояние с сервера дёргает бегунок назад.
    private float _holdTimer;

    private float _sendTimer;
    private bool _pending;

    public AnCoReactorSliderControl(AnCoReactorSlider kind)
    {
        Kind = kind;
        var cache = IoCManager.Resolve<IResourceCache>();
        _track = cache.GetResource<TextureResource>(TexturePath + "slider_track.png");
        _handle = cache.GetResource<TextureResource>(TexturePath + "slider_handle.png");
        _icon = cache.GetResource<TextureResource>(TexturePath + kind switch
        {
            AnCoReactorSlider.Coolant => "icon_coolant.png",
            AnCoReactorSlider.Decay => "icon_activity.png",
            _ => "icon_openness.png",
        });

        MinSize = new Vector2(TileSize, TileSize + TileGap + TrackHeight) * BaseScale;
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

        value = Math.Clamp(value, 0f, 1f);
        if (_holdTimer > 0f && MathF.Abs(value - Value) > 0.02f)
            return;

        _holdTimer = 0f;
        Value = value;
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
        _holdTimer = HoldTime;
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);

        if (_holdTimer > 0f)
            _holdTimer -= args.DeltaSeconds;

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

    /// <summary>Виртуальных пикселей в одном пикселе спрайта.</summary>
    private float Unit => BaseScale;

    private void SetFromPosition(float y)
    {
        var trackTop = (TileSize + TileGap) * Unit;
        var top = trackTop + HandleMargin * Unit + HandleHeight * Unit / 2f;
        var bottom = trackTop + (TrackHeight - HandleMargin) * Unit - HandleHeight * Unit / 2f;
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

        // Целый масштаб в физических пикселях, чтобы пиксель-арт не мылился.
        var f = MathF.Max(1f, MathF.Round(BaseScale * UIScale));
        var width = TileSize * f;
        var left = MathF.Floor((PixelSize.X - width) / 2f);

        var tint = Disabled ? Color.White.WithAlpha(0.45f) : Color.White;
        var handleTint = Dragging ? AnCoConsoleTheme.Accent : Color.White;
        if (Disabled)
            handleTint = Color.White.WithAlpha(0.45f);

        handle.DrawTextureRect(_icon, UIBox2.FromDimensions(new Vector2(left, 0), new Vector2(width, TileSize * f)), tint);

        var trackTop = (TileSize + TileGap) * f;
        handle.DrawTextureRect(_track, UIBox2.FromDimensions(new Vector2(left, trackTop), new Vector2(width, TrackHeight * f)), tint);

        // Бегунок ходит по трубке от верхнего до нижнего упора.
        var travel = TrackHeight - HandleHeight - HandleMargin * 2f;
        var y = trackTop + (HandleMargin + (1f - Value) * travel) * f;
        y = MathF.Round(y);
        var hx = left + (TileSize - HandleWidth) / 2f * f;
        handle.DrawTextureRect(_handle, UIBox2.FromDimensions(new Vector2(MathF.Floor(hx), y), new Vector2(HandleWidth * f, HandleHeight * f)), handleTint);
    }
}
