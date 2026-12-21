using Content.Client.Eui;
using Content.Shared._WG.ShipAdmin;
using Content.Shared.Eui;

namespace Content.Client._WG.ShipAdmin;

/// <summary>Client half of the admin ship panel.</summary>
public sealed class WGShipAdminEui : BaseEui
{
    private readonly WGShipAdminWindow _window;
    private bool _serverClosed;

    public WGShipAdminEui()
    {
        _window = new WGShipAdminWindow();
        // WOLFGATE(ShipAdmin): a panel the server closed must not tell the server it closed, or the server logs a stray message.
        _window.OnClose += () =>
        {
            if (!_serverClosed)
                SendMessage(new CloseEuiMessage());
        };
        _window.OnMessage += SendMessage;
    }

    public override void HandleState(EuiStateBase state)
    {
        if (state is WGShipAdminEuiState ships)
            _window.UpdateState(ships);
    }

    public override void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);
        if (msg is WGShipAdminDocksMessage docks)
            _window.Move.SetDocks(docks.Target, docks.Docks);
    }

    public override void Opened()
    {
        _window.OpenCentered();
    }

    public override void Closed()
    {
        _serverClosed = true;
        _window.Close();
    }
}
