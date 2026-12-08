using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.StationDeployment.Components;

/// <summary>
/// The remote camera used to place station upgrade equipment. It can't leave <see cref="Grid"/>.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class StationPlacementEyeComponent : Component
{
    [DataField, AutoNetworkedField]
    public EntityUid? Grid;
}
