using Content.Shared.DeviceLinking;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon._Fractions.AnCo.Cryptominer;

/// <summary>
/// Hub that collects credits from linked cryptominers (linked with a multitool)
/// and writes them directly onto the disk inserted into its slot.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class CryptominerHubComponent : Component
{
    /// <summary>
    /// Slot for the disk that receives credits from miners.
    /// </summary>
    public const string DiskSlot = "hub_disk_slot";

    /// <summary>
    /// Sink port that miners link to.
    /// </summary>
    [DataField]
    public ProtoId<SinkPortPrototype> LinkingPort = "CryptominerHubReceiver";
}
