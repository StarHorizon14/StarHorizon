using Content.Server.EUI;
using Content.Shared._WG.ShiftEnd;
using Content.Shared.Eui;

namespace Content.Server._WG.ShiftEnd;

/// <summary>Server half of one player's shift-end panel: sends their state and runs their buttons.</summary>
public sealed class WGShiftEndEui(WGShiftEndSystem system) : BaseEui
{
    public override void Closed()
    {
        base.Closed();
        system.Closed(this);
    }

    public override EuiStateBase GetNewState()
    {
        return system.BuildState(Player);
    }

    public override void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);

        switch (msg)
        {
            case WGShiftEndSellShipMessage:
                system.SellShip(Player);
                break;
            case WGShiftEndWithdrawMessage withdraw:
                system.Withdraw(Player, withdraw.Amount);
                break;
            case WGShiftEndDepositMessage:
                system.Deposit(Player);
                break;
            case WGShiftEndCryoMessage:
                system.Cryo(Player);
                return;
        }

        if (!IsShutDown)
            StateDirty();
    }
}
