using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared._WG.NpcCrew;
using Content.Shared.NPC.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._WG.AiCamp;

/// <summary>
/// StarHorizon: an NPC camp on a planet's surface or a deck, after Wolfgate's open camps: guards round a fire behind a ring of
/// cover, tents and lamps, optionally with a shuttle set down beside them and a crewed vehicle.
/// </summary>
[Prototype("wgAiCamp")]
public sealed partial class WGAiCampPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>StarHorizon: the most guards an admin may ask of one camp (wg_aicamp guards=N).</summary>
    public const int MaxAdminGuards = 20;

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

    /// <summary>Tents, fires and lamps scattered round the camp.</summary>
    [DataField]
    public List<WGAiCampProp> Props = new();

    /// <summary>One of these is set down beside the camp, on a planet only. None for a camp without a ship.</summary>
    [DataField]
    public List<ProtoId<VesselPrototype>> Ships = new();

    [DataField]
    public int MinDeckGuards = 2;

    [DataField]
    public int MaxDeckGuards = 3;

    /// <summary>Loot spawners put on the ship's deck, each picked at random from these.</summary>
    [DataField]
    public List<EntProtoId> Loot = new();

    [DataField]
    public int MinLoot = 4;

    [DataField]
    public int MaxLoot = 6;
}

[DataDefinition]
public sealed partial class WGAiCampProp
{
    [DataField(required: true)]
    public List<EntProtoId> Ids = new();

    [DataField]
    public int Min = 1;

    [DataField]
    public int Max = 1;

    /// <summary>Tiles from the camp's centre.</summary>
    [DataField]
    public float Distance = 6f;

    /// <summary>Tiles round the prop that must be free too: 1 for a tent.</summary>
    [DataField]
    public int Clearance;
}
