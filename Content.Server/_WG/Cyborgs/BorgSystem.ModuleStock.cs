using Content.Shared.Silicons.Borgs.Components;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Server.Silicons.Borgs;

public sealed partial class BorgSystem
{
    /// <summary>
    /// StarHorizon: puts an existing item in the module's hand that would spawn <paramref name="proto"/>. An item module
    /// spawns its hands' items when first selected unless it already has some stored, so the others are stored too.
    /// Does nothing for a module without such a hand, or one that has been used.
    /// </summary>
    public void WgStockModule(Entity<ItemBorgModuleComponent> module, EntityUid chassis, EntProtoId proto, EntityUid existing)
    {
        var comp = module.Comp;
        if (comp.StoredItems != null || !comp.Hands.Exists(h => h.Item == proto))
            return;

        var holding = _container.EnsureContainer<Container>(module, comp.HoldingContainer);
        comp.StoredItems = new();
        for (var i = 0; i < comp.Hands.Count; i++)
        {
            if (comp.Hands[i].Item is not { } handProto)
                continue;

            var item = handProto == proto ? existing : Spawn(handProto, Transform(chassis).Coordinates);
            _container.Insert(item, holding, force: true);
            comp.StoredItems[$"{module.Owner}-hand-{i}"] = item;
        }

        Dirty(module);
    }
}
