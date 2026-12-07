using Content.Shared._Horizon.StationDeployment.Prototypes;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.StationDeployment;

/// <summary>
/// A second UI on the station control console, open for as long as its user is in the placement camera.
/// Closing it ends the session.
/// </summary>
[Serializable, NetSerializable]
public enum StationPlacementUiKey : byte
{
    Key
}

[Serializable, NetSerializable]
public sealed class StationPlacementBuiState : BoundUserInterfaceState
{
    public readonly ProtoId<StationUpgradePurchasePrototype> PurchaseId;
    public readonly NetEntity Grid;

    /// <summary>
    /// True when moving already installed equipment rather than installing a bought one.
    /// </summary>
    public readonly bool Move;

    /// <summary>
    /// The equipment picked to be moved, if any.
    /// </summary>
    public readonly NetEntity? Selected;

    public readonly int Pending;

    public StationPlacementBuiState(
        ProtoId<StationUpgradePurchasePrototype> purchaseId,
        NetEntity grid,
        bool move,
        NetEntity? selected,
        int pending)
    {
        PurchaseId = purchaseId;
        Grid = grid;
        Move = move;
        Selected = selected;
        Pending = pending;
    }
}

/// <summary>
/// Sent from the console's main UI to enter the placement camera.
/// </summary>
[Serializable, NetSerializable]
public sealed class StationControlConsoleStartPlacementMessage : BoundUserInterfaceMessage
{
    public readonly ProtoId<StationUpgradePurchasePrototype> PurchaseId;
    public readonly bool Move;

    public StationControlConsoleStartPlacementMessage(ProtoId<StationUpgradePurchasePrototype> purchaseId, bool move)
    {
        PurchaseId = purchaseId;
        Move = move;
    }
}

/// <summary>
/// Pick the installed equipment standing on this tile to move it.
/// </summary>
[Serializable, NetSerializable]
public sealed class StationPlacementSelectMessage : BoundUserInterfaceMessage
{
    public readonly NetCoordinates Coordinates;

    public StationPlacementSelectMessage(NetCoordinates coordinates)
    {
        Coordinates = coordinates;
    }
}

[Serializable, NetSerializable]
public sealed class StationPlacementDeselectMessage : BoundUserInterfaceMessage;

[Serializable, NetSerializable]
public sealed class StationPlacementConfirmMessage : BoundUserInterfaceMessage
{
    public readonly NetCoordinates Coordinates;
    public readonly Direction Direction;

    public StationPlacementConfirmMessage(NetCoordinates coordinates, Direction direction)
    {
        Coordinates = coordinates;
        Direction = direction;
    }
}
