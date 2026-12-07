using System.Globalization;
using System.Numerics;
using Content.Client.Resources;
using Content.Client.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Timing;

namespace Content.Client._WG.Vehicles.Ui;

/// <summary>
/// StarHorizon: Wolfgate draws the vehicle HUD with its CombatConsole instrument skin. This fork has no such skin,
/// so the HUD is built from stock SS14 controls and takes its colours from the Nano stylesheet.
/// </summary>
public sealed record WGVehicleSkin(
    Color Accent,
    Color Ink,
    Color Text,
    Color TextMuted,
    Color Good,
    Color Danger,
    Color Caution,
    Color EdgeLight,
    Color EdgeSoft);

/// <summary>Colours and layout helpers for the vehicle HUD, on the stock stylesheet.</summary>
public static class WGVehicleTheme
{
    public static readonly WGVehicleSkin Skin = new(
        Accent: StyleNano.NanoGold,
        Ink: StyleNano.PanelDark,
        Text: Color.FromHex("#E0E0E0"),
        TextMuted: StyleNano.DisabledFore,
        Good: StyleNano.GoodGreenFore,
        Danger: StyleNano.DangerousRedFore,
        Caution: StyleNano.ConcerningOrangeFore,
        EdgeLight: StyleNano.ButtonColorHovered,
        EdgeSoft: StyleNano.ButtonColorDefault);

    public static Color Accent => Skin.Accent;
    public static Color Ink => Skin.Ink;
    public static Color Cream => Skin.Text;
    public static Color Muted => Skin.TextMuted;
    public static Color Red => Skin.Danger;
    public static Color Green => Skin.Good;

    /// <summary>The stock stylesheet styles the HUD already; kept so call sites read as before.</summary>
    public static void Install(Control root)
    {
    }

    /// <summary>The stock stylesheet styles the HUD already; kept so call sites read as before.</summary>
    public static void Apply(Control root)
    {
    }

    /// <summary>A flat panel face with a thin border.</summary>
    public static StyleBoxFlat Face(Color fill, Color edge, int padding = 8)
    {
        var box = new StyleBoxFlat { BackgroundColor = fill, BorderColor = edge, BorderThickness = new Thickness(1) };
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, padding);
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, padding);
        return box;
    }

    /// <summary>A localized caption.</summary>
    public static Label Label(string key, Color? color = null) => new()
    {
        Text = Loc.GetString(key),
        FontColorOverride = color,
        Margin = new Thickness(2, 3),
    };

    /// <summary>Moves a control without replacing its event handlers.</summary>
    public static T Detach<T>(T control) where T : Control
    {
        control.Parent?.RemoveChild(control);
        return control;
    }

    /// <summary>A vertical stack of existing controls.</summary>
    public static BoxContainer Column(params Control[] controls)
    {
        var box = new BoxContainer { Orientation = BoxContainer.LayoutOrientation.Vertical, SeparationOverride = 6 };
        foreach (var control in controls)
            box.AddChild(Detach(control));
        return box;
    }

    /// <summary>A horizontal row of existing controls.</summary>
    public static BoxContainer Row(params Control[] controls)
    {
        var box = new BoxContainer { SeparationOverride = 6, HorizontalExpand = true };
        foreach (var control in controls)
            box.AddChild(Detach(control));
        return box;
    }

    /// <summary>The font the round buttons letter their faces with.</summary>
    public static Font Font(int size) => IoCManager.Resolve<IResourceCache>().GetFont("/Fonts/NotoSans/NotoSans-Bold.ttf", size);

    /// <summary>Draws a string centred in a box, scaled down until it fits and never past <paramref name="maximum"/>.</summary>
    public static void DrawFitted(DrawingHandleScreen handle, Font font, string text, UIBox2 box, float maximum, Color color)
    {
        if (text.Length == 0 || box.Width <= 0 || box.Height <= 0)
            return;

        var size = handle.GetDimensions(font, text, 1f);
        if (size.X <= 0 || size.Y <= 0)
            return;

        var scale = MathF.Min(maximum, MathF.Min(box.Width / size.X, box.Height / size.Y));
        if (scale <= 0)
            return;

        var width = handle.GetDimensions(font, text, scale).X;
        handle.DrawString(font, box.Center - new Vector2(width / 2, font.GetHeight(scale) / 2f), text, scale, color);
    }
}

/// <summary>One reading for a <see cref="WGVehicleGauge"/>.</summary>
public readonly record struct WGVehicleGaugeReading(double? Value, double Minimum, double Maximum, string Text, Color? Tint = null)
{
    /// <summary>Formats a measured quantity; a missing value reads as offline instead of a made-up figure.</summary>
    public static WGVehicleGaugeReading Number(double? value, double minimum, double maximum, string unit, int decimals = 0, Color? tint = null)
    {
        if (value is not { } number || !double.IsFinite(number))
            return new(value, minimum, maximum, Loc.GetString("wg-vehicle-gauge-offline"), tint);

        var figure = number.ToString("F" + Math.Clamp(decimals, 0, 6), CultureInfo.InvariantCulture);
        return new(value, minimum, maximum, Loc.GetString("wg-vehicle-gauge-value", ("value", figure), ("unit", Loc.GetString(unit))), tint);
    }
}

/// <summary>
/// StarHorizon: stands in for Wolfgate's glass dial. A caption, a stock progress bar and the exact figure beneath it.
/// </summary>
public sealed class WGVehicleGauge : BoxContainer
{
    private readonly Func<WGVehicleGaugeReading> _read;
    private readonly Label _caption;
    private readonly ProgressBar _bar;
    private readonly Label _value;
    private bool _compactStrip;

    /// <summary>A strip gauge is a single row; a dial-sized one stacks its parts.</summary>
    public bool Strip { get; }

    /// <summary>An unpowered gauge shows an empty bar and no figure.</summary>
    public bool Powered { get; set; } = true;

    /// <summary>Puts the caption and the figure on one line above the bar.</summary>
    public bool CompactStrip
    {
        get => _compactStrip;
        set
        {
            _compactStrip = value;
            _caption.HorizontalExpand = value;
        }
    }

    public WGVehicleGaugeReading Reading => _read();

    public WGVehicleGauge(string caption, Func<WGVehicleGaugeReading> read, bool strip = false)
    {
        _read = read;
        Strip = strip;
        Orientation = LayoutOrientation.Vertical;
        SeparationOverride = 2;
        MouseFilter = MouseFilterMode.Ignore;

        _caption = new Label
        {
            Text = Loc.GetString(caption),
            FontColorOverride = WGVehicleTheme.Muted,
            ClipText = true,
            HorizontalAlignment = HAlignment.Center,
        };
        _bar = new ProgressBar
        {
            MinValue = 0,
            MaxValue = 1,
            HorizontalExpand = true,
            VerticalExpand = !strip,
            MinHeight = strip ? 10 : 16,
        };
        _value = new Label
        {
            ClipText = true,
            HorizontalAlignment = HAlignment.Center,
        };

        if (strip)
        {
            var header = new BoxContainer { HorizontalExpand = true };
            _caption.HorizontalAlignment = HAlignment.Left;
            _value.HorizontalAlignment = HAlignment.Right;
            header.AddChild(_caption);
            header.AddChild(_value);
            AddChild(header);
            AddChild(_bar);
        }
        else
        {
            AddChild(_caption);
            AddChild(_bar);
            AddChild(_value);
        }
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);

        var reading = _read();
        var fraction = Powered && reading.Value is { } value && reading.Maximum > reading.Minimum
            ? (float) Math.Clamp((value - reading.Minimum) / (reading.Maximum - reading.Minimum), 0, 1)
            : 0f;

        _bar.Value = fraction;
        _value.Text = Powered ? reading.Text : string.Empty;
        _value.FontColorOverride = reading.Tint;
    }
}
