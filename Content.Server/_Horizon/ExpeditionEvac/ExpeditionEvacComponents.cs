using Content.Shared._Horizon.ExpeditionEvac;
using Content.Shared.Radio;
using Robust.Shared.Audio;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.ExpeditionEvac;

/// <summary>
/// Implant that calls a rescue shuttle while its owner is in critical condition or dead on an expedition.
/// </summary>
[RegisterComponent, Access(typeof(ExpeditionEvacSystem))]
public sealed partial class ExpeditionEvacImplantComponent : Component
{
    /// <summary>Radio channel the call is announced on.</summary>
    [DataField]
    public ProtoId<RadioChannelPrototype> RadioChannel = "Trauma";

    /// <summary>The call is not announced again sooner than this.</summary>
    [DataField]
    public TimeSpan AnnounceCooldown = TimeSpan.FromMinutes(1);

    [ViewVariables]
    public bool Calling;

    [ViewVariables]
    public TimeSpan NextAnnounce;
}

/// <summary>Console of a rescue shuttle: lists the distress calls and flies the shuttle to them and back.</summary>
[RegisterComponent, Access(typeof(ExpeditionEvacSystem))]
public sealed partial class ExpeditionEvacConsoleComponent : Component
{
    [DataField]
    public SoundSpecifier CallSound = new SoundPathSpecifier("/Audio/Machines/twobeep.ogg");

    [DataField]
    public SoundSpecifier DenySound = new SoundPathSpecifier("/Audio/Effects/Cargo/buzz_sigh.ogg");
}

/// <summary>Grid component of a shuttle that is allowed to fly to other crews' expeditions.</summary>
[RegisterComponent, Access(typeof(ExpeditionEvacSystem))]
public sealed partial class ExpeditionEvacShuttleComponent : Component
{
    /// <summary>Time in hyperspace, each way, in seconds.</summary>
    [DataField]
    public float TravelTime = 25f;

    /// <summary>The shuttle does not take a call if less than this would be left on the planet, in seconds.</summary>
    [DataField]
    public float MinTimeOnSite = 60f;

    /// <summary>How far from the patient the shuttle may land, in tiles.</summary>
    [DataField]
    public float LandingRange = 70f;

    // The flight itself is not saved with the ship.

    [ViewVariables]
    public ExpeditionEvacShuttleState State = ExpeditionEvacShuttleState.Ready;

    /// <summary>Expedition map the shuttle flies to or stands on.</summary>
    [ViewVariables]
    public EntityUid? Expedition;

    [ViewVariables]
    public EntityUid? Patient;

    [ViewVariables]
    public EntityCoordinates ReturnCoordinates;

    [ViewVariables]
    public Angle ReturnAngle;

    /// <summary>Everyone who arrived with the shuttle: it does not leave without them.</summary>
    [ViewVariables]
    public HashSet<EntityUid> Crew = new();
}
