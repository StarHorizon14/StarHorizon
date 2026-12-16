using Content.Client._Horizon.Shuttles.UI;
using Content.Client._WG.CombatConsole;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cockpit;

/// <summary>A compact bank of live status lamps with full descriptions on hover.</summary>
public sealed class WGCockpitStatusLights : GridContainer
{
    /// <summary>Creates two columns of lamps bound to the existing flight telemetry.</summary>
    public WGCockpitStatusLights(params (string Caption, Func<WGCockpitStatusReading> Read)[] readings)
    {
        Name = "CockpitStatus";
        Columns = 2;
        HSeparationOverride = 4;
        VSeparationOverride = 3;
        HorizontalExpand = true;
        foreach (var (caption, read) in readings)
            AddChild(new WGCockpitStatusLamp(caption, read));
    }
}

/// <summary>A theme-aware indicator whose state comes directly from a live telemetry reader.</summary>
public sealed class WGCockpitStatusLamp : Control
{
    private readonly string _caption;
    private readonly Func<WGCockpitStatusReading> _read;
    private string? _detail;

    /// <summary>Exposes the current source reading independently of drawing.</summary>
    public WGCockpitStatusReading Reading => _read();

    /// <summary>Creates a small indicator without copying or predicting its authoritative source.</summary>
    public WGCockpitStatusLamp(string caption, Func<WGCockpitStatusReading> read)
    {
        _caption = Loc.GetString(caption);
        _read = read;
        Name = caption;
        HorizontalExpand = true;
        SetHeight = 21;
        MinWidth = 64;
        RectClipContent = true;
        MouseFilter = MouseFilterMode.Pass;
        UpdateTooltip();
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);
        UpdateTooltip();
    }

    private void UpdateTooltip()
    {
        var detail = Reading.Detail;
        if (_detail == detail)
            return;
        _detail = detail;
        ToolTip = Loc.GetString(detail);
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);
        var skin = WGInstrumentTheme.Skin;
        var state = Reading.State;
        var color = state switch
        {
            WGCockpitLampState.Good => skin.Good,
            WGCockpitLampState.Active => skin.Accent,
            WGCockpitLampState.Caution => skin.Caution,
            WGCockpitLampState.Fault => skin.Danger,
            WGCockpitLampState.Unavailable => skin.TextDisabled,
            _ => skin.TextMuted,
        };
        HzFlat.Card(handle, PixelSizeBox);
        HzFlat.Text(handle, HzFlat.Font(10), _caption, PixelSizeBox, UIScale, color);
    }

}
