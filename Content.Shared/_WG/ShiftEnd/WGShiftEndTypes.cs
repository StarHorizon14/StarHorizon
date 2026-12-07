using Content.Shared.Actions;
using Content.Shared.Eui;
using Robust.Shared.Serialization;

namespace Content.Shared._WG.ShiftEnd;

/// <summary>Console command names for the shift-end panel.</summary>
public static class WGShiftEndCommands
{
    public const string Admin = "wg_shiftend";

    /// <summary>The action that reopens the panel.</summary>
    public const string PanelAction = "WGActionShiftEndPanel";
}

/// <summary>The body's own action while a shift end is called: open the shift-end panel again.</summary>
public sealed partial class WGShiftEndPanelActionEvent : InstantActionEvent;

/// <summary>
/// Everything one player's shift-end panel shows. StarHorizon: Wolfgate's panel also covers vehicles, savings,
/// scratch tickets, contracts and deposit boxes; those modules are not ported, so the panel has ship, bank and cryo.
/// </summary>
[Serializable, NetSerializable]
public sealed class WGShiftEndEuiState : EuiStateBase
{
    /// <summary>Server time the round ends at, or null if the countdown was called off.</summary>
    public TimeSpan? EndsAt;

    public string? ShipName;
    public int ShipQuote;
    public bool ShipVoucher;

    public int? Bank;
    public int CashHeld;

    /// <summary>Alive, in a body, and a cryo pod to go to.</summary>
    public bool CanCryo;
}

[Serializable, NetSerializable]
public sealed class WGShiftEndSellShipMessage : EuiMessageBase;

[Serializable, NetSerializable]
public sealed class WGShiftEndWithdrawMessage(int amount) : EuiMessageBase
{
    public readonly int Amount = amount;
}

[Serializable, NetSerializable]
public sealed class WGShiftEndDepositMessage : EuiMessageBase;

[Serializable, NetSerializable]
public sealed class WGShiftEndCryoMessage : EuiMessageBase;
