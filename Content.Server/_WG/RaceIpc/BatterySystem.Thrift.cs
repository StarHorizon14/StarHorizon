using Content.Shared._WG.RaceIpc;
using Content.Shared.PowerCell.Components;
using Robust.Shared.Containers;

namespace Content.Server.Power.EntitySystems;

public sealed partial class BatterySystem
{
    [Dependency] private SharedContainerSystem _wgContainers = default!;

    /// <summary>
    /// How much of <paramref name="amount"/> goes into a battery: less for the cell of a chassis with Morpheus legs, for as
    /// long as it is in the body.
    /// </summary>
    public float WgFillAmount(EntityUid battery, float amount)
    {
        return WgChassisOf(battery) is { } body
               && TryComp<WGIpcHabitComponent>(body, out var habit)
               && habit.Active == WGIpcHabit.Thrift
            ? amount / habit.ThriftFillTime
            : amount;
    }

    /// <summary>The body whose own cell this is: in the slot of an IPC's chassis.</summary>
    private EntityUid? WgChassisOf(EntityUid battery)
    {
        var holder = Transform(battery).ParentUid;
        return TryComp<PowerCellSlotComponent>(holder, out var slot)
               && _wgContainers.TryGetContainer(holder, slot.CellSlotId, out var cells)
               && cells.Contains(battery)
            ? holder
            : null;
    }
}
