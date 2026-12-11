using System.Linq;
using Content.Shared._WG.Drydock;
using Content.Shared.FixedPoint;
using Content.Shared.Maps;
using Content.Shared.Physics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Drydock;

/// <summary>
/// Parts and chemicals from the fabrication silos linked to the cranes. A refit unit billed in full takes the stock part
/// it installs from a parts silo, in place of its materials. Chemical silos are read for the console only.
/// </summary>
public sealed partial class WGDrydockSystem
{
    [Dependency] private WGPartRefitSystem _partRefits = default!;
    [Dependency] private TurfSystem _turf = default!;

    /// <summary>Tiles out from a crane searched for free floor to leave things on.</summary>
    private const int DropSearch = 3;

    /// <summary>Steps of the walk out from a crane to free floor.</summary>
    private static readonly Vector2i[] DropSteps = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    /// <summary>
    /// Pays the items' full-price refit units with matching parts from the cranes' parts silos where there are any,
    /// taking each unit's materials off the item's bill.
    /// </summary>
    private void AssignParts(List<EntityUid> cranes, List<WGDrydockWorkItem> items)
    {
        var stock = PartStock(cranes);
        if (stock.Count == 0)
            return;

        foreach (var item in items)
        {
            if (item.RefitUnits == null || item.Materials == null)
                continue;

            foreach (var units in item.RefitUnits)
            {
                if (!_prototype.TryIndex<WGShipRefitPrototype>(units.Refit, out var refit))
                    continue;

                var upgrade = item.Kind == WGDrydockWorkKind.Upgrade;
                var left = (int[]) units.Full.Clone();
                foreach (var part in _partRefits.PartsBelow(refit, units.Tier, upgrade ? item.Target : null, upgrade ? null : item.Prototype))
                {
                    if (part.Reached >= left.Length)
                        continue;

                    var taken = TakeStock(stock, part, Math.Min(part.Count, left[part.Reached]), item);
                    if (taken == 0)
                        continue;

                    left[part.Reached] -= taken;
                    foreach (var (id, amount) in WGShipRefitSystem.UnitMaterials(refit, part.Reached, units.Tier))
                    {
                        var remaining = item.Materials.GetValueOrDefault(id) - amount * taken;
                        if (remaining > 0)
                            item.Materials[id] = remaining;
                        else
                            item.Materials.Remove(id);
                    }
                }
            }
        }
    }

    /// <summary>Moves up to a count of the part a refit installs from the stock onto an item; returns how many.</summary>
    private static int TakeStock(Dictionary<string, int> stock, WGRefitPart part, int wanted, WGDrydockWorkItem item)
    {
        var proto = part.Replacement.Id;
        var taken = Math.Min(wanted, stock.GetValueOrDefault(proto));
        if (taken <= 0)
            return 0;

        stock[proto] -= taken;
        item.Parts ??= new Dictionary<string, int>();
        item.Parts[proto] = item.Parts.GetValueOrDefault(proto) + taken;
        return taken;
    }

    // WG-PORT(FabricationSilo): the parts and chemical silos are not ported, so cranes have no parts or chemicals to
    // draw on. Refits are paid in materials alone, and a broken ship's parts are left on the floor beside the crane.

    /// <summary>Everything in the cranes' parts silos, by prototype and name, for the console's supplies list.</summary>
    private List<WGDrydockStoredPart> SiloContents(List<EntityUid> cranes) => new();

    /// <summary>Parts refits install in the cranes' parts silos, by prototype.</summary>
    private Dictionary<string, int> PartStock(List<EntityUid> cranes) => new();

    /// <summary>Every reagent the cranes' chemical silos hold, by prototype.</summary>
    private Dictionary<string, FixedPoint2> StoredChemicals(List<EntityUid> cranes) => new();

    /// <summary>Sums the parts work items take.</summary>
    private static Dictionary<string, int> SumParts(IEnumerable<WGDrydockWorkItem> items)
    {
        var parts = new Dictionary<string, int>();
        foreach (var item in items)
        {
            if (item.Parts != null)
                AddBill(parts, item.Parts);
        }

        return parts;
    }

    /// <summary>The parts of a bill the cranes' parts silos are short of: all of it, there being no silos.</summary>
    private Dictionary<string, int> MissingParts(List<EntityUid> cranes, Dictionary<string, int> parts) => new(parts);

    /// <summary>Takes a bill of parts from the cranes' parts silos; no bill reaches here without silos.</summary>
    private void TakeParts(EntityUid console, List<EntityUid> cranes, Dictionary<string, int> parts)
    {
    }

    /// <summary>Drops parts at the first crane, there being no parts silo to return them to.</summary>
    private void ReturnParts(List<EntityUid> cranes, Dictionary<string, int> parts)
    {
        if (parts.Count == 0 || cranes.FirstOrDefault(c => !TerminatingOrDeleted(c)) is not { Valid: true } drop)
            return;

        var coords = DropSpot(drop);
        foreach (var (id, amount) in parts)
        {
            for (var i = 0; i < amount; i++)
                Spawn(id, coords);
        }
    }

    /// <summary>
    /// Where things a crane can't store are left: the free floor tile nearest it by walking, so they aren't hidden under
    /// its footprint or put through a wall. The crane's own position when no tile nearby is free.
    /// </summary>
    private EntityCoordinates DropSpot(EntityUid crane)
    {
        var xform = Transform(crane);
        if (xform.GridUid is not { } gridUid || !TryComp<MapGridComponent>(gridUid, out var grid))
            return xform.Coordinates;

        // The walk starts from every tile under the crane, which its own body blocks.
        var footprint = _lookup.GetAABBNoContainer(crane, xform.LocalPosition, xform.LocalRotation).Enlarged(-0.1f);
        var origin = _map.TileIndicesFor(gridUid, grid, xform.Coordinates);
        var visited = new HashSet<Vector2i> { origin };
        var queue = new Queue<Vector2i>();
        queue.Enqueue(origin);
        while (queue.TryDequeue(out var current))
        {
            foreach (var step in DropSteps)
            {
                var tile = current + step;
                if (Math.Max(Math.Abs(tile.X - origin.X), Math.Abs(tile.Y - origin.Y)) > DropSearch ||
                    !visited.Add(tile) ||
                    _map.GetTileRef(gridUid, grid, tile).Tile.IsEmpty)
                    continue;

                if (footprint.Contains(_map.GridTileToLocal(gridUid, grid, tile).Position))
                {
                    queue.Enqueue(tile);
                    continue;
                }

                if (!_turf.IsTileBlocked(gridUid, tile, CollisionGroup.Impassable | CollisionGroup.MidImpassable, grid))
                    return _map.GridTileToLocal(gridUid, grid, tile);
            }
        }

        return xform.Coordinates;
    }

    /// <summary>Lists parts as localized names and counts, comma separated.</summary>
    private string FormatParts(Dictionary<string, int> parts)
    {
        return string.Join(", ", parts.Select(p => Loc.GetString("drydock-console-part-amount",
            ("name", _prototype.TryIndex<EntityPrototype>(p.Key, out var proto) ? proto.Name : p.Key),
            ("count", p.Value))));
    }

    /// <summary>Lists a bill of materials and parts, materials first.</summary>
    private string FormatBill(Dictionary<string, int> materials, Dictionary<string, int> parts)
    {
        return string.Join(", ", new[] { FormatMaterials(materials), FormatParts(parts) }.Where(s => s.Length > 0));
    }
}
