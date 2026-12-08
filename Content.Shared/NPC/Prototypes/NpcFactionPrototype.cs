using Robust.Shared.Prototypes;

namespace Content.Shared.NPC.Prototypes;

/// <summary>
/// Contains data about this faction's relations with other factions.
/// </summary>
[Prototype]
public sealed partial class NpcFactionPrototype : IPrototype
{
    [ViewVariables]
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField]
    public List<ProtoId<NpcFactionPrototype>> Friendly = new();

    [DataField]
    public List<ProtoId<NpcFactionPrototype>> Hostile = new();

    // WOLFGATE(NpcCrew) START: Mono's default hostility, which Wolfgate's AI factions use
    /// <summary>
    /// Factions left alone even when <see cref="DefaultHostile"/> is set.
    /// </summary>
    [DataField]
    public List<ProtoId<NpcFactionPrototype>> Neutral = new();

    /// <summary>
    /// Makes every faction hostile except the friendly and neutral ones.
    /// </summary>
    [DataField]
    public bool DefaultHostile;

    /// <summary>
    /// Whether a default-hostile faction counts this one as an enemy.
    /// </summary>
    [DataField]
    public bool DefaultHostileIncluded = true;
    // WOLFGATE END
}

/// <summary>
/// Cached data for the faction prototype. Is modified at runtime, whereas the prototype is not.
/// </summary>
public record struct FactionData
{
    [ViewVariables]
    public HashSet<ProtoId<NpcFactionPrototype>> Friendly;

    [ViewVariables]
    public HashSet<ProtoId<NpcFactionPrototype>> Hostile;
}
