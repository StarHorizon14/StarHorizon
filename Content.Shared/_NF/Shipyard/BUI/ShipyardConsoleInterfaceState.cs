using Content.Shared._NF.Shipyard.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._NF.Shipyard.BUI;

[NetSerializable, Serializable]
public sealed class ShipyardConsoleInterfaceState : BoundUserInterfaceState
{
    public int Balance;
    public readonly bool AccessGranted;
    public readonly string? ShipDeedTitle;
    public int ShipSellValue;
    public readonly bool IsTargetIdPresent;
    public readonly byte UiKey;
    public readonly List<ProtoId<ShuttleAtmospherePrototype>>? AtmosPrototypes;

    public readonly (List<string> available, List<string> unavailable) ShipyardPrototypes;
    public readonly string ShipyardName;
    public readonly bool FreeListings;
    public readonly float SellRate;
    public readonly bool CashOnly;
    public readonly bool HasCashSlot;
    public readonly int CashSlotBalance;
    public readonly bool IsCashPresent;
    public float PriceMultiplier = 1f; // WOLFGATE(ShipCommand): what a commanded ship's price rules make of a list price

    public ShipyardConsoleInterfaceState(
        int balance,
        bool accessGranted,
        string? shipDeedTitle,
        int shipSellValue,
        bool isTargetIdPresent,
        byte uiKey,
        (List<string> available, List<string> unavailable) shipyardPrototypes,
        string shipyardName,
        bool freeListings,
        float sellRate,
        // Horizon
        bool cashOnly = false,
        bool hasCashSlot = false,
        int cashSlotBalance = 0,
        bool isCashPresent = false,
        List<ProtoId<ShuttleAtmospherePrototype>>? atmosPrototypes = null)
    {
        Balance = balance;
        AccessGranted = accessGranted;
        ShipDeedTitle = shipDeedTitle;
        ShipSellValue = shipSellValue;
        IsTargetIdPresent = isTargetIdPresent;
        UiKey = uiKey;
        ShipyardPrototypes = shipyardPrototypes;
        ShipyardName = shipyardName;
        FreeListings = freeListings;
        SellRate = sellRate;
        // Horizon
        CashOnly = cashOnly;
        HasCashSlot = hasCashSlot;
        CashSlotBalance = cashSlotBalance;
        IsCashPresent = isCashPresent;
        AtmosPrototypes = atmosPrototypes; // Frontier (#4209)
    }
}
