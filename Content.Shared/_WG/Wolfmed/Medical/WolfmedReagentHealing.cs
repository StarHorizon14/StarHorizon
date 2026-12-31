using System.Linq;
using Content.Shared._Onyx.Wounds;
using Content.Shared._Shitmed.Targeting;
using Content.Shared.Damage;
using Content.Shared.EntityEffects;
using Content.Shared.FixedPoint;

namespace Content.Shared._WG.Wolfmed.Medical;

/// <summary>Raised on a wound host to turn what a metabolising reagent deals into toxin load. Handled by the server.</summary>
[ByRefEvent]
public record struct WolfmedReagentChangeEvent(DamageSpecifier Change);

/// <summary>Raised on a wound host after a reagent healed it, to close the wounds of the healed types.</summary>
[ByRefEvent]
public readonly record struct WolfmedReagentHealedEvent(
    IReadOnlyCollection<string> Types,
    FixedPoint2 Healed,
    IReadOnlySet<TreatmentCapability> Capabilities);

/// <summary>WOLFGATE(Wolfmed): HOOK 9, the damage call shared by the health-changing reagent effects.</summary>
// Horizon keeps these effects in Shared, so the server-only halves are reached through events.
public static class WolfmedReagentHealing
{
    public static void Apply(EntityEffectBaseArgs args, DamageSpecifier change, bool ignoreResistances, HashSet<TreatmentCapability> capabilities)
    {
        var entities = args.EntityManager;
        var target = args.TargetEntity;
        var damageable = entities.System<DamageableSystem>();

        if (!entities.HasComponent<WoundHostComponent>(target))
        {
            damageable.TryChangeDamage(target, change, ignoreResistances, interruptsDoAfters: false,
                targetPart: TargetBodyPart.All, partMultiplier: 1f, canSever: false);
            return;
        }

        if (args is EntityEffectReagentArgs { Method: null })
        {
            var ev = new WolfmedReagentChangeEvent(change);
            entities.EventBus.RaiseLocalEvent(target, ref ev);
            change = ev.Change;
        }

        void Deal() => damageable.TryChangeDamage(target, change, ignoreResistances, interruptsDoAfters: false,
            targetPart: TargetBodyPart.All, partMultiplier: 1f, canSever: false);

        var healed = change.DamageDict.Where(pair => pair.Value < 0).ToList();
        if (healed.Count > 0)
            entities.System<WoundDamageRoutingSystem>().WithTreatmentCapabilities(target, capabilities, Deal);
        else
            Deal();

        if (args is not EntityEffectReagentArgs || healed.Count == 0)
            return;

        var healedEv = new WolfmedReagentHealedEvent(
            healed.Select(pair => pair.Key).ToList(),
            -healed.Aggregate(FixedPoint2.Zero, (sum, pair) => sum + pair.Value),
            capabilities);
        entities.EventBus.RaiseLocalEvent(target, ref healedEv);
    }
}
