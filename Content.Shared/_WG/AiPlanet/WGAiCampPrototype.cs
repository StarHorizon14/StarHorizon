using Content.Shared._WG.NpcCrew;
using Content.Shared.NPC.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._WG.AiPlanet;

/// <summary>
/// StarHorizon: an NPC camp on a planet's surface, after Wolfgate's open camps: guards round a fire behind a ring of
/// cover, optionally with a crewed vehicle.
/// </summary>
[Prototype("wgAiCamp")]
public sealed partial class WGAiCampPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>Bodies, names and loadouts of the guards.</summary>
    [DataField(required: true)]
    public ProtoId<WGCrewProfilePrototype> Profile;

    [DataField(required: true)]
    public ProtoId<NpcFactionPrototype> Faction;

    /// <summary>The guards' role: its duty and engagement, and the profile's loadout for it.</summary>
    [DataField]
    public ProtoId<WGCrewRolePrototype> Role = "WGCrewMarine";

    [DataField]
    public WGCrewSkill Skill = WGCrewSkill.Regular;

    [DataField]
    public int MinGuards = 3;

    [DataField]
    public int MaxGuards = 5;

    [DataField]
    public List<EntProtoId> Cover = new();

    [DataField]
    public int CoverCount = 8;

    /// <summary>Set at the middle of the camp.</summary>
    [DataField]
    public EntProtoId? Centre = "Bonfire";

    /// <summary>A crewed vehicle's spawner, set beside the camp.</summary>
    [DataField]
    public EntProtoId? Vehicle;
}
