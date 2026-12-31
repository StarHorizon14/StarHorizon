using Robust.Shared.Map;
using Robust.Shared.Serialization;

namespace Content.Shared._WG.WolfChem.Narcotics;

/// <summary>
/// Something only a psychedelic's user sees or hears.
/// WG-PORT(Lattice): Wolfgate draws these from the Lattice's list; its radar blips and Remade are not ported.
/// </summary>
[Serializable, NetSerializable]
public enum WGDrugHallucinationKind : byte
{
    /// <summary>A line in their head, as a popup.</summary>
    Whisper,

    /// <summary>Footsteps, knocks or scrapes close by.</summary>
    Sound,

    /// <summary>A figure seen for a moment.</summary>
    Glimpse,

    /// <summary>A figure standing there until they come close.</summary>
    Phantom,

    /// <summary>Someone near them says something they never said.</summary>
    Mimic,

    /// <summary>A door or a person near them isn't there for a few seconds. The coordinates are on it.</summary>
    Vanish,

    /// <summary>Sounds round them play again a moment later, from the wrong side.</summary>
    Echo,
}

/// <summary>Tells one client to show a hallucination at a place.</summary>
[Serializable, NetSerializable]
public sealed class WGDrugHallucinationEvent(WGDrugHallucinationKind kind, NetCoordinates coordinates, float seconds) : EntityEventArgs
{
    public readonly WGDrugHallucinationKind Kind = kind;
    public readonly NetCoordinates Coordinates = coordinates;
    public readonly float Seconds = seconds;
}
