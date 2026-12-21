using Content.Shared._WG.ShipPa;
using Content.Shared._WG.Shuttles;
using Robust.Client.UserInterface.Controls;

namespace Content.Client.Shuttles.UI;

/// <summary>
/// The SHIP tab: the whole hull with its damage, fires, pressure and dead power, and the ship's PA and alarms.
/// StarHorizon's cut of Wolfgate's ShuttleConsoleWindow.Wolfgate.cs, without the hull cameras
/// (WG-PORT(ExternalCamera)).
/// </summary>
public sealed partial class ShuttleConsoleWindow
{
    /// <summary>
    /// Raised when the whole-ship view comes on or off screen, so the console can stop asking the
    /// server for hull telemetry nobody is looking at.
    /// </summary>
    public event Action<bool, ShipOverlays>? ShipStatusActiveChanged;

    public event Action<string>? ShipCodeRequested;
    public event Action<bool>? ShipGeneralQuartersRequested;
    public event Action<bool>? ShipDistressRequested;
    public event Action<string>? ShipAnnounceRequested;
    public event Action<string>? ShipSoundRequested;
    public event Action? ShipSoundStopRequested;
    public event Action<ShipPaPlaylistAction, int>? ShipPlaylistRequested;
    public event Action<float>? ShipVolumeRequested;

    private void WgShipInitialize()
    {
        ShipModeButton.OnPressed += ShipPressed;
        ShipModeButton.Group = NavModeButton.Group;

        ShipContainer.CodeRequested += code => ShipCodeRequested?.Invoke(code);
        ShipContainer.GeneralQuartersRequested += active => ShipGeneralQuartersRequested?.Invoke(active);
        ShipContainer.DistressRequested += active => ShipDistressRequested?.Invoke(active);
        ShipContainer.AnnounceRequested += text => ShipAnnounceRequested?.Invoke(text);
        ShipContainer.SoundRequested += url => ShipSoundRequested?.Invoke(url);
        ShipContainer.SoundStopRequested += () => ShipSoundStopRequested?.Invoke();
        ShipContainer.PlaylistRequested += (action, id) => ShipPlaylistRequested?.Invoke(action, id);
        ShipContainer.VolumeRequested += volume => ShipVolumeRequested?.Invoke(volume);

        // Flipping an overlay changes what the server needs to send, so re-request with the new mask.
        ShipContainer.OverlaysChanged += () => WgRequestShipStatus();
    }

    /// <summary>The navigation page's fuel gauge, the SHIP page and the cockpit all read the ship's status.</summary>
    private bool WgStatusWanted => WgCockpitActive || _mode is ShuttleConsoleMode.Ship or ShuttleConsoleMode.Nav;

    private (bool Active, ShipOverlays Overlays, bool HullOnly)? _wgStatusRequest;

    /// <summary>
    /// Tells the server whether this window wants hull telemetry and how much of it: everything for the ship page,
    /// the summary alone for the navigation fuel gauge. Nothing is sent when the request has not changed, unless forced.
    /// </summary>
    public void WgRequestShipStatus(bool force = false)
    {
        var wanted = WgStatusWanted;
        if (!wanted)
            NavContainer.WgFuel = null;
        if (ShipStatusActiveChanged is not { } changed)
            return;
        (bool Active, ShipOverlays Overlays, bool HullOnly) request = (wanted, ShipContainer.Overlays, wanted && WgHullOnly);
        if (!force && _wgStatusRequest is { } last && last == request)
            return;
        _wgStatusRequest = request;
        changed(wanted, ShipContainer.Overlays);
    }

    private void ShipPressed(BaseButton.ButtonEventArgs obj)
    {
        SwitchMode(ShuttleConsoleMode.Ship);
    }

    private void WgSetShipMode(bool active)
    {
        if (ShipContainer.Visible == active)
            return;

        ShipContainer.Visible = active;

        if (!active && !WgCockpitActive)
            ShipContainer.ClearStatus();
    }

    private void WgShipUpdateState(EntityUid? shuttle, EntityUid console)
    {
        ShipContainer.SetShuttle(shuttle);
        ShipContainer.SetConsole(console);
    }

    /// <summary>Feeds fresh hull telemetry to the tab; a reply arriving after it has gone is dropped.</summary>
    public void UpdateShipStatus(ShipStatusMessage message)
    {
        if (!WgStatusWanted)
            return;
        NavContainer.WgFuel = message.Summary.Fuel;
        if (WgCockpitActive || _mode == ShuttleConsoleMode.Ship) // WOLFGATE(Cockpit)
            ShipContainer.UpdateStatus(message);
    }
}
