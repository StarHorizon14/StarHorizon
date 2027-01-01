using System.Linq;
using Content.Shared._WG.RaceSynth.Software;
using Robust.Shared.Prototypes;

namespace Content.Shared.Preferences;

public sealed partial class HumanoidCharacterProfile
{
    /// <summary>Most programs one character keeps, and the longest ID read.</summary>
    private const int MaxPrograms = 64;

    private const string ProgramPrefix = "wg-program:";

    /// <summary>
    /// StarHorizon: the programs the character has learned, kept between rounds. Only the server adds to them: what a client
    /// sends is replaced with what is stored. They are saved among the markings, as the visor is, so the database is unchanged.
    /// </summary>
    [DataField]
    public HashSet<string> Programs { get; set; } = new();

    public HumanoidCharacterProfile WithPrograms(IEnumerable<string> programs)
    {
        return new(this) { Programs = programs.ToHashSet() };
    }

    private static HashSet<string> WGValidPrograms(HashSet<string>? programs, IPrototypeManager prototypes)
    {
        return (programs ?? new()).Where(id => prototypes.HasIndex<WGSynthProgramPrototype>(id)).Take(MaxPrograms).ToHashSet();
    }

    /// <summary>The programs among a profile's stored markings.</summary>
    public static HashSet<string> ProgramsFromStored(IEnumerable<string>? markings)
    {
        return (markings ?? []).Where(entry => entry.StartsWith(ProgramPrefix, StringComparison.Ordinal))
            .Select(entry => entry[ProgramPrefix.Length..]).Take(MaxPrograms).ToHashSet();
    }

    /// <summary>The entries that go with the markings; other builds skip them.</summary>
    public IEnumerable<string> ProgramsToStored()
    {
        return Programs.Order().Select(id => ProgramPrefix + id);
    }
}
