using Content.Shared.Whitelist;
using Robust.Shared.GameStates;

namespace Content.Shared._WG.Lathe;

/// <summary>
/// Links a machine, such as a drydock crane, to a parts silo, apart from its material silo.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(SharedFabricationSiloSystem))]
public sealed partial class FabricationSiloClientComponent : Component
{
    /// <summary>
    /// Linked parts silo.
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntityUid? PartsSilo;

    /// <summary>
    /// The parts parts silos accept for this machine. Matched on prototype components and
    /// tags only.
    /// </summary>
    [DataField]
    public EntityWhitelist? Parts;
}
