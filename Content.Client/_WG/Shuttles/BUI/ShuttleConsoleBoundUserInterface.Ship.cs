using Content.Shared._WG.ShipPa;
using Content.Shared._WG.Shuttles;

namespace Content.Client.Shuttles.BUI;

public sealed partial class ShuttleConsoleBoundUserInterface
{
    private void WgShipOpen()
    {
        if (_window == null)
            return;

        _window.ShipStatusActiveChanged += (active, overlays) =>
            SendMessage(new ShipStatusRequestMessage(active, overlays, _window.WgHullOnly));

        _window.ShipCodeRequested += code => SendMessage(new ShipAlertCodeRequestMessage(code));
        _window.ShipGeneralQuartersRequested += active => SendMessage(new ShipGeneralQuartersRequestMessage(active));
        _window.ShipDistressRequested += active => SendMessage(new ShipDistressRequestMessage(active));
        _window.ShipAnnounceRequested += text => SendMessage(new ShipPaAnnounceRequestMessage(text));
        _window.ShipSoundRequested += url => SendMessage(new ShipPaInternetSoundRequestMessage(url));
        _window.ShipSoundStopRequested += () => SendMessage(new ShipPaInternetSoundStopMessage());
        _window.ShipPlaylistRequested += (action, id) => SendMessage(new ShipPaPlaylistRequestMessage(action, id));
        _window.ShipVolumeRequested += volume => SendMessage(new ShipPaVolumeRequestMessage(volume));
    }

    protected override void ReceiveMessage(BoundUserInterfaceMessage message)
    {
        base.ReceiveMessage(message);
        WgHailReceiveMessage(message); // WOLFGATE(Hailing): ships in range and why a hail stopped

        if (message is ShipStatusMessage status)
            _window?.UpdateShipStatus(status);
    }
}
