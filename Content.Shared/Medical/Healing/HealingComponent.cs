using Content.Shared._Onyx.Wounds;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared.Medical.Healing;

/// <summary>
/// Applies a damage change to the target when used in an interaction.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HealingComponent : Component
{
    /// <remarks>
    /// The amount of damage to heal per use.
    /// </remarks>
    [DataField(required: true), AutoNetworkedField]
    public DamageSpecifier Damage = default!;

    /// <remarks>
    /// This should generally be negative,
    /// since you're, like, trying to heal damage.
    /// </remarks>
    [DataField, AutoNetworkedField]
    public float BloodlossModifier = 0.0f;

    /// <summary>
    /// Restore missing blood.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float ModifyBloodLevel = 0.0f;

    /// <remarks>
    /// The supported damage types are specified using a <see cref="DamageContainerPrototype"/>s. For a
    /// HealingComponent this filters what damage container type this component should work on. If null,
    /// all damage container types are supported.
    /// </remarks>
    [DataField, AutoNetworkedField]
    public List<ProtoId<DamageContainerPrototype>>? DamageContainers;

    // WOLFGATE(Wolfmed) START: HOOK 7 / D14, wound treatment data.
    /// <summary>
    /// Whether this item heals flat damage on the resolved body part.
    /// </summary>
    [DataField]
    public bool HealDamage = true;

    /// <summary>
    /// Whether this item treats wounds on the resolved body part.
    /// </summary>
    [DataField]
    public bool HealWounds = true;

    /// <summary>
    /// Which body-part treatment profiles this item can work on.
    /// </summary>
    [DataField]
    public HashSet<TreatmentCapability> TreatmentCapabilities = [TreatmentCapability.Biological];

    /// <summary>
    /// Wound stages this item may treat. Null allows every stage.
    /// </summary>
    [DataField]
    public HashSet<string>? AllowedWoundStages;

    /// <summary>
    /// Damage types this item may treat on a wound host. Null or empty means everything
    /// <see cref="Damage"/> carries. A bruise pack lists Blunt, so it cannot close a cut or its bleed.
    /// </summary>
    [DataField]
    public HashSet<ProtoId<DamageTypePrototype>>? TreatedDamageTypes;
    // WOLFGATE END

    /// <summary>
    /// How long it takes to apply the damage.
    /// </summary>
    [DataField, AutoNetworkedField]
    public TimeSpan Delay = TimeSpan.FromSeconds(3f);

    /// <summary>
    /// Delay multiplier when healing yourself.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float SelfHealPenaltyMultiplier = 3f;

    /// <summary>
    /// Sound played on healing begin.
    /// </summary>
    [DataField]
    public SoundSpecifier? HealingBeginSound = null;

    /// <summary>
    /// Sound played on healing end.
    /// </summary>
    [DataField]
    public SoundSpecifier? HealingEndSound = null;
}
