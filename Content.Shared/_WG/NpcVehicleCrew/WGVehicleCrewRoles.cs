using Content.Shared.NPC.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._WG.NpcVehicleCrew;

// StarHorizon: Wolfgate takes these types from its NpcCrew module, which is not ported. They are cut down to what the
// vehicle crews use: a crewman here is a stock StarHorizon NPC mob, with that mob's own gear and HTN.

/// <summary>Whom a crew fights.</summary>
public enum WGCrewEngagement : byte
{
    /// <summary>Fights anyone its faction is hostile to.</summary>
    OnSight,

    /// <summary>Fights only whoever attacked it, for as long as it remembers the attack.</summary>
    WhenAttacked,

    /// <summary>Never fights.</summary>
    Never,
}

/// <summary>How well a crew shoots: the gunner's first-shot delay and aim error.</summary>
public enum WGCrewSkill : byte
{
    Green,
    Regular,
    Veteran,
    Elite,
}

/// <summary>A seat of a crewed vehicle: the mob that fills it when the crew's profile names none.</summary>
[Prototype("wgVehicleCrewRole")]
public sealed partial class WGCrewRolePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>The NPC mob spawned for this seat.</summary>
    [DataField(required: true)]
    public EntProtoId Mob;

    /// <summary>Shown in the admin crew panel.</summary>
    [DataField]
    public LocId? Title;

    /// <summary>Components added to the mob after it spawns.</summary>
    [DataField]
    public ComponentRegistry Components = new();
}

/// <summary>Who a crew is: the mobs each role draws from, and what they all carry.</summary>
[Prototype("wgVehicleCrewProfile")]
public sealed partial class WGCrewProfilePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>Mobs per role; one is picked at random. A role left out spawns its own mob.</summary>
    [DataField]
    public Dictionary<ProtoId<WGCrewRolePrototype>, List<EntProtoId>> Mobs = new();

    /// <summary>Components added to every crewman, such as an accent.</summary>
    [DataField]
    public ComponentRegistry Components = new();
}
