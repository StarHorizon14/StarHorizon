using System.Diagnostics.CodeAnalysis;

namespace Content.Shared.Inventory;

public partial class InventorySystem
{
    /// <summary>The body whose inventory holds <paramref name="entity"/>. WG-PORT(ArmorSpecialization): from Wolfgate's own helpers.</summary>
    public bool TryGetContainingEntity(Entity<TransformComponent?, MetaDataComponent?> entity, [NotNullWhen(true)] out EntityUid? containingEntity)
    {
        if (!_containerSystem.TryGetContainingContainer(entity, out var container) || !HasComp<InventoryComponent>(container.Owner))
        {
            containingEntity = null;
            return false;
        }

        containingEntity = container.Owner;
        return true;
    }
}
