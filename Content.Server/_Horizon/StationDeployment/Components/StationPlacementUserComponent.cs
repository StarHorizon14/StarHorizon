using Content.Shared._Horizon.StationDeployment.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.StationDeployment.Components;

/// <summary>
/// An active placement camera session, on the player using it. Removing it ends the session.
/// </summary>
[RegisterComponent]
public sealed partial class StationPlacementUserComponent : Component
{
    [ViewVariables]
    public EntityUid Console;

    [ViewVariables]
    public EntityUid Eye;

    [ViewVariables]
    public EntityUid Grid;

    [ViewVariables]
    public EntityUid Station;

    [ViewVariables]
    public ProtoId<StationUpgradePurchasePrototype> Purchase;

    [ViewVariables]
    public bool Move;

    [ViewVariables]
    public EntityUid? Selected;
}
