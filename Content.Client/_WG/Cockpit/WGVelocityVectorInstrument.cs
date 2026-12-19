using Content.Client._Horizon.Shuttles.UI;
using Content.Client._WG.CombatConsole;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cockpit;

/// <summary>Shows drift direction against the fixed ship bow, alongside exact speed, as a flat card.</summary>
public sealed class WGVelocityVectorInstrument : Control
{
    private readonly Func<WGCockpitVelocityReading?> _read;
    private readonly string _caption = Loc.GetString("wg-cockpit-velocity");
    private WGCockpitVelocityReading? _reading;
    private string _speedText = string.Empty;
    private float _sampleElapsed;

    /// <summary>Exposes the live physical sample independently of drawing.</summary>
    public WGCockpitVelocityReading? Reading => _read();

    public WGVelocityVectorInstrument(Func<WGCockpitVelocityReading?> read)
    {
        _read = read;
        MinWidth = 88;
        SetHeight = 44;
        HorizontalExpand = true;
        MouseFilter = MouseFilterMode.Pass;
        ToolTip = Loc.GetString("wg-cockpit-velocity-help");
        _reading = _read();
        Sample();
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);
        _reading = _read();
        _sampleElapsed += args.DeltaSeconds;
        if (_sampleElapsed < 0.1f)
            return;
        _sampleElapsed %= 0.1f;
        Sample();
    }

    private void Sample()
    {
        _speedText = WGGaugeReading.Number(_reading?.Speed, 0, WGCockpitVelocityReading.FullScaleSpeed, "wg-gauge-unit-speed", 1).Text;
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);
        var value = _speedText;
        // The drift bearing off the bow, clockwise, in place of the arrow.
        if (_reading?.ScreenDirection is { } motion)
        {
            var bearing = (MathF.Atan2(motion.X, -motion.Y) * 180 / MathF.PI + 360) % 360;
            value = $"{_speedText}  {MathF.Round(bearing) % 360:000}°";
        }

        HzFlat.Reading(handle, PixelSizeBox, UIScale, _caption, value,
            _reading == null ? WGInstrumentTheme.Muted : WGInstrumentTheme.Cream);
    }

}
