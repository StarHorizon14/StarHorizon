using Robust.Shared.Configuration;

namespace Content.Server._NF.Shipyard.Systems;

/// <summary>
/// WOLFGATE(Shipyard): Wolfgate keeps this next to its async shipyard purchase (Performance), which is not ported. Only
/// a trader's used lot reads it here: the listing's grid is parsed off the main thread before the sale goes through.
/// </summary>
[CVarDefs]
public sealed class WGShipyardCVars
{
    /// <summary>
    /// Whether a ship bought from a trader's used lot has its file parsed off the main thread before the purchase goes
    /// through. Parsing a big hull in the purchase itself held the tick for most of a second.
    /// </summary>
    public static readonly CVarDef<bool> AsyncPurchase =
        CVarDef.Create("wg.shipyard.async_purchase", true, CVar.SERVERONLY);
}
