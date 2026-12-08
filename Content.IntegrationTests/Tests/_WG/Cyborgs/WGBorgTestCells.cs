#nullable enable
using System.Linq;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._WG.Cyborgs;

/// <summary>
/// WOLFGATE(Tests): StarHorizon's selectable chassis spawn with a cell in their slot (Wolfgate's start empty),
/// and forcing a second cell into the slot trips a debug assert. Tests that bring their own cell clear the slot first.
/// </summary>
public static class WGBorgTestCells
{
    public static BaseContainer EmptyCellSlot(IEntityManager entMan, EntityUid borg)
    {
        var slot = entMan.System<SharedContainerSystem>().GetContainer(borg, "cell_slot");
        foreach (var cell in slot.ContainedEntities.ToArray())
            entMan.DeleteEntity(cell);
        return slot;
    }
}
