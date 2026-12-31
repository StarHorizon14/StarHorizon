using Content.Shared.Inventory;

namespace Content.Shared.Damage.Events;

/// <summary>
/// Raised before stamina damage is dealt to allow other systems to cancel or modify it.
/// </summary>
[ByRefEvent]
// WOLFGATE(Augments): who dealt it and with what, for the hand shield
public record struct BeforeStaminaDamageEvent(float Value, bool Cancelled = false, EntityUid? Source = null, EntityUid? With = null) : IInventoryRelayEvent
{
    SlotFlags IInventoryRelayEvent.TargetSlots =>  ~SlotFlags.POCKET;
}
