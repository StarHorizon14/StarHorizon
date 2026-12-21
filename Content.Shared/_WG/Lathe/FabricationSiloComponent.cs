// StarHorizon: a parts silo for the drydock cranes. SH lathe recipes take no components or reagents, so the
// chemical silo and the lathe side of the module are not ported.
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._WG.Lathe;

/// <summary>
/// Stores machine parts for linked machines.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(SharedFabricationSiloSystem))]
public sealed partial class FabricationSiloComponent : Component
{
    /// <summary>
    /// Container that holds a parts silo's stock.
    /// </summary>
    public const string PartsContainerId = "fabrication_parts";

    /// <summary>
    /// Which kind of supply this silo holds.
    /// </summary>
    [DataField]
    public FabricationSiloKind Kind;

    /// <summary>
    /// Furthest a linked machine can be.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float Range = 125f;

    /// <summary>
    /// Most entities a parts silo holds.
    /// </summary>
    [DataField]
    public int MaxParts = 250;

    /// <summary>
    /// Machines linked to this silo.
    /// </summary>
    [DataField, AutoNetworkedField]
    public HashSet<EntityUid> Clients = new();

    /// <summary>
    /// Stored parts; only a parts silo has one.
    /// </summary>
    [ViewVariables]
    public Container? Parts;
}

/// <summary>
/// The supply a fabrication silo holds.
/// </summary>
[Serializable, NetSerializable]
public enum FabricationSiloKind : byte
{
    Parts,
}
