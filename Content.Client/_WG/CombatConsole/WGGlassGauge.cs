using Content.Client._Horizon.Shuttles.UI;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Shared.Timing;

namespace Content.Client._WG.CombatConsole;

/// <summary>
/// A telemetry sample with explicit scale limits, exact text and its current warning tint. Digits (padded to the
/// scale's width) and Unit are the same text in two pieces; both are empty for text that is not a measurement.
/// </summary>
public readonly record struct WGGaugeReading(double? Value, double Minimum, double Maximum, string Text, Color? Tint = null,
    string Digits = "", string Unit = "")
{
    /// <summary>Formats a measured quantity without inventing a reading when its source is unavailable.</summary>
    public static WGGaugeReading Number(double? value, double minimum, double maximum, string unit, int decimals = 0, Color? tint = null)
    {
        if (value is not { } number || !double.IsFinite(number))
            return new(value, minimum, maximum, Loc.GetString("wg-gauge-offline"), tint);
        var unitText = Loc.GetString(unit);
        return new(value, minimum, maximum, Loc.GetString("wg-gauge-value", ("value", WGGaugeScale.Fixed(number, decimals)),
            ("unit", unitText)), tint, WGGaugeScale.Digits(number, minimum, maximum, decimals), unitText);
    }
}

/// <summary>StarHorizon: a flat card with the caption and the exact reading.</summary>
public sealed class WGGlassGauge : Control
{
    private readonly Func<WGGaugeReading> _read;
    private readonly string _caption;
    private WGGaugeReading _reading;
    private float _sampleElapsed;

    /// <summary>Uses a horizontal scale with a marked midpoint for linear telemetry.</summary>
    public bool Strip { get; }

    /// <summary>Unpowered instruments retain their dial and parked needle while suppressing readout text.</summary>
    public bool Powered { get; set; } = true;

    /// <summary>Fits the caption, exact reading and linear scale into a 44-unit cockpit strip.</summary>
    public bool CompactStrip { get; set; }

    /// <summary>Reserves space beside a round dial caption for adjacent instruments.</summary>
    public float CaptionInset { get; set; } = 2;

    /// <summary>Exposes the actual reading independently of visual needle damping.</summary>
    public WGGaugeReading Reading => _read();

    /// <summary>Creates a passive instrument bound to a typed telemetry source.</summary>
    public WGGlassGauge(string caption, Func<WGGaugeReading> read, bool strip = false)
    {
        _caption = Loc.GetString(caption);
        _read = read;
        Strip = strip;
        MinWidth = 104;
        SetHeight = strip ? 28 : 44;
        HorizontalExpand = true;
        MouseFilter = MouseFilterMode.Ignore;
        Sample();
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);
        _sampleElapsed += args.DeltaSeconds;
        if (_sampleElapsed < 0.1f)
            return;
        _sampleElapsed %= 0.1f;
        Sample();
    }

    /// <summary>Samples formatted telemetry at ten hertz.</summary>
    private void Sample()
    {
        _reading = _read();
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);
        var color = _reading.Value == null ? WGInstrumentTheme.Muted : _reading.Tint ?? WGInstrumentTheme.Cream;
        HzFlat.Reading(handle, PixelSizeBox, UIScale, _caption, Powered ? _reading.Text : "-", color);
    }

}
