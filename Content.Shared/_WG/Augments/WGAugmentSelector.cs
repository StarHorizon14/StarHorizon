using System.Linq;
using Content.Shared.EntityTable;
using Content.Shared.EntityTable.EntitySelectors;
using Robust.Shared.Prototypes;

namespace Content.Shared._WG.Augments;

/// <summary>
/// Picks one scavenged augment, weighted by <see cref="WGAugmentRules.ScavengeWeight"/>: the bare part or organ, or
/// the autosurgeon for an upgrade.
/// </summary>
public sealed partial class WGAugmentSelector : EntityTableSelector
{
    protected override IEnumerable<EntProtoId> GetSpawnsImplementation(System.Random rand,
        IEntityManager entMan,
        IPrototypeManager proto,
        EntityTableContext ctx)
    {
        var loot = Loot(proto);
        var roll = rand.NextDouble() * loot.Sum(l => l.Weight);
        foreach (var (id, weight) in loot)
        {
            roll -= weight;
            if (roll > 0)
                continue;

            yield return id;
            yield break;
        }
    }

    private static List<(EntProtoId Id, float Weight)> Loot(IPrototypeManager proto)
    {
        return proto.EnumeratePrototypes<WGAugmentPrototype>()
            .Where(a => WGAugmentRules.ScavengeWeight(a) > 0)
            .OrderBy(a => a.ID)
            .Select(a => (WGAugmentRules.Installed(a)!.Value, WGAugmentRules.ScavengeWeight(a)))
            .ToList();
    }
}
