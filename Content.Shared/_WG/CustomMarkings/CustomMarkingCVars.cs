using Robust.Shared.Configuration;

namespace Content.Shared._WG.CustomMarkings;

/// <summary>
/// WG-PORT(CustomMarkings): markings drawn by players are not here, with their library, tables and admin tools. Only
/// the drawing tools came over, as the character studio draws bodies with them. These settings are what the studio
/// reads, and keep everything about markings off.
/// </summary>
[CVarDefs]
public sealed class CustomMarkingCVars
{
    /// <summary>Most custom markings one character can wear.</summary>
    public static readonly CVarDef<int> MaxWorn =
        CVarDef.Create("wg.custom_markings.max_worn", 0, CVar.SERVER | CVar.REPLICATED);

    /// <summary>Most frames a marking may be saved with; 1 allows only still markings.</summary>
    public static readonly CVarDef<int> MaxFrames =
        CVarDef.Create("wg.custom_markings.max_frames", CustomMarkingRules.MaxFrames, CVar.SERVER | CVar.REPLICATED);

    /// <summary>Whether a marking is cut to the wearer's outline and a small margin round it.</summary>
    public static readonly CVarDef<bool> BodyReach =
        CVarDef.Create("wg.custom_markings.body_reach", false, CVar.SERVER | CVar.REPLICATED);
}
