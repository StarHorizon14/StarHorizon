#if HORIZON_SURGERY // StarHorizon: replaced by Shitmed + Wolfmed (_Shitmed/Surgery, _WG/Wolfmed)
using Content.Shared.Inventory;
// Based on the RMC14.
// https://github.com/RMC-14/RMC-14
namespace Content.Shared._Horizon.Medical.Surgery.Events;

[ByRefEvent]
public record struct SurgeryCanPerformStepEvent(
    EntityUid User,
    EntityUid Body,
    List<EntityUid> Tools,
    SlotFlags TargetSlots,
    string? Popup = null,
    StepInvalidReason Invalid = StepInvalidReason.None
) : IInventoryRelayEvent
{
    public HashSet<EntityUid> ValidTools = [];
}
#endif
