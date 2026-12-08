using Content.Server._NF.Tools.Components;
using Content.Server.Power.Components;
using Content.Server.Power.Nodes;
using Content.Shared._Horizon.StationDeployment.Components;
using Content.Shared.NodeContainer;

namespace Content.Server._Horizon.StationDeployment;

/// <summary>
/// Lifts the tool restriction on installed station upgrade equipment where that's safe.
/// </summary>
public sealed class StationUpgradeEquipmentSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StationUpgradeEquipmentComponent, MapInitEvent>(OnMapInit);
    }

    // Some of the underlying prototypes disable tool use (anti-theft on their vanilla usage) - that's
    // only safe to lift when something keeps re-validating StationBoundObjectComponent as the entity
    // gets moved around: ExtensionCableSystem does this for ExtensionCableReceiver, and
    // BindToStationSystem does the equivalent for HV-network machines (CableDeviceNode) now too.
    private void OnMapInit(Entity<StationUpgradeEquipmentComponent> ent, ref MapInitEvent args)
    {
        if (HasComp<ExtensionCableReceiverComponent>(ent.Owner) || HasCableDeviceNode(ent.Owner))
            RemComp<DisableToolUseComponent>(ent.Owner);
    }

    private bool HasCableDeviceNode(EntityUid uid)
    {
        if (!TryComp<NodeContainerComponent>(uid, out var nodeContainer))
            return false;

        foreach (var node in nodeContainer.Nodes.Values)
        {
            if (node is CableDeviceNode)
                return true;
        }

        return false;
    }
}
