using Content.Shared.Drunk;
using Robust.Shared.Prototypes;

namespace Content.Shared.EntityEffects.Effects;

public sealed partial class Drunk : EntityEffect
{
    /// <summary>
    ///     BoozePower is how long each metabolism cycle will make the drunk effect last for.
    /// </summary>
    [DataField]
    public TimeSpan BoozePower = TimeSpan.FromSeconds(3f);

    // WOLFGATE(WolfChem) START: drunkenness that follows the reagent in the blood
    /// <summary>
    ///     When above zero, holds the drunk timer at BoozePower times this per unit left in the blood, instead of
    ///     adding BoozePower each cycle.
    /// </summary>
    [DataField]
    public float PerUnitInBlood;

    /// <summary>
    ///     With <see cref="PerUnitInBlood"/>, units in the blood up to this many don't count, for an overdose effect.
    /// </summary>
    [DataField]
    public float InBloodAbove;
    // WOLFGATE END

    protected override string? ReagentEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
        => Loc.GetString("reagent-effect-guidebook-drunk", ("chance", Probability));

    public override void Effect(EntityEffectBaseArgs args)
    {
        var boozePower = BoozePower;

        // WOLFGATE(WolfChem) START: drunkenness that follows the reagent in the blood
        if (PerUnitInBlood > 0f && args is EntityEffectReagentArgs { Source: { } blood, Reagent: { } reagent })
        {
            var units = Math.Max(0f, blood.GetTotalPrototypeQuantity(reagent.ID).Float() - InBloodAbove);
            args.EntityManager.System<Content.Shared._WG.WolfChem.Narcotics.WGAlcoholSystem>()
                .HoldDrunkenness(args.TargetEntity, BoozePower * PerUnitInBlood * units);
            return;
        }
        // WOLFGATE END

        if (args is EntityEffectReagentArgs reagentArgs)
            boozePower *= reagentArgs.Scale.Float();

        var drunkSys = args.EntityManager.EntitySysManager.GetEntitySystem<SharedDrunkSystem>();
        drunkSys.TryApplyDrunkenness(args.TargetEntity, boozePower);
    }
}
