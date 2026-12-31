using Content.Shared.Damage.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Server.Silicon.Death;

/// <summary>
///     Marks a Silicon as becoming incapacitated when they run out of battery charge.
/// </summary>
/// <remarks>
///     Uses the Silicon System's charge states to do so, so make sure they're a battery powered Silicon.
/// </remarks>
[RegisterComponent]
public sealed partial class SiliconDownOnDeadComponent : Component
{
    /// <summary>
    ///     Is this Silicon currently dead?
    /// </summary>
    [ViewVariables(VVAccess.ReadOnly)]
    public bool Dead;

    /// <summary>Monolith: the damage modifiers while the battery is dry. Null keeps the body's own.</summary>
    [DataField]
    public ProtoId<DamageModifierSetPrototype>? ModifierOnDead = "IPCWeakened";

    /// <summary>Monolith: the body's own modifiers, put back once it has charge.</summary>
    [ViewVariables(VVAccess.ReadOnly)]
    public ProtoId<DamageModifierSetPrototype>? OriginalModifier;
}
