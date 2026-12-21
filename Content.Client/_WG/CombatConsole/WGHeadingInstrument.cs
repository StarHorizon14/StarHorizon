using Content.Client._Horizon.Shuttles.UI;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Shared.Timing;

namespace Content.Client._WG.CombatConsole;

/// <summary>Displays the ship's real heading on a flat card.</summary>
public sealed class WGHeadingInstrument : Control
{
    private readonly Func<double?> _heading;
    private double? _headingValue;
    private string _headingText = string.Empty;
    private float _sampleElapsed;

    public WGHeadingInstrument(Func<double?> heading)
    {
        _heading = heading;
        MinHeight = 34;
        HorizontalExpand = true;
        MouseFilter = MouseFilterMode.Ignore;
        _headingValue = ReadHeading();
        Sample();
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);
        _headingValue = ReadHeading();
        _sampleElapsed += args.DeltaSeconds;
        if (_sampleElapsed < 0.1f)
            return;
        _sampleElapsed %= 0.1f;
        Sample();
    }

    private double? ReadHeading() => _heading() is { } value && double.IsFinite(value) ? value : null;

    private void Sample()
    {
        _headingText = _headingValue is { } value
            ? Loc.GetString("wg-console-bearing-value", ("heading", $"{(Math.Round((value % 360 + 360) % 360, 1) % 360):000.0}"))
            : Loc.GetString("wg-console-bearing-offline");
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        HzFlat.Card(handle, PixelSizeBox);
        HzFlat.Text(handle, HzFlat.Font(13, true), _headingText, PixelSizeBox, UIScale,
            _headingValue == null ? WGInstrumentTheme.Muted : WGInstrumentTheme.Cream);
    }

}
