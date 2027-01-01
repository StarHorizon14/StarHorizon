using Content.Shared.Silicons.Borgs.Components;
using Robust.Shared.Containers;

namespace Content.Server.Silicons.Borgs;

public sealed partial class BorgSystem
{
    /// <summary>
    /// The built-in items stowed in a module, made now if nothing has used the module yet. A cyborg that gets the module
    /// later finds the same ones.
    /// </summary>
    public List<EntityUid> WgStowedItems(Entity<ItemBorgModuleComponent> module)
    {
        // StarHorizon: a module's items are made the first time it is used, each kept under the hand it is for.
        var container = _container.EnsureContainer<Container>(module, module.Comp.HoldingContainer);
        if (module.Comp.StoredItems == null)
        {
            module.Comp.StoredItems = new();
            for (var i = 0; i < module.Comp.Hands.Count; i++)
            {
                if (module.Comp.Hands[i].Item is { } id && TrySpawnInContainer(id, module, module.Comp.HoldingContainer, out var item))
                    module.Comp.StoredItems[$"{module.Owner}-hand-{i}"] = item.Value;
            }

            Dirty(module);
        }

        return new List<EntityUid>(container.ContainedEntities);
    }
}
