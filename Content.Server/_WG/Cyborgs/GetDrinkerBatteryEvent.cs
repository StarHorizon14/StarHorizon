using Content.Server.Power.Components;

namespace Content.Server._WG.Cyborgs;

/// <summary>
/// Raised on a battery drinker to find the battery its charge is stored in.
/// Whichever system owns the drinker's power storage answers it; an unanswered
/// event falls back to the stock silicon cell slot lookup.
/// </summary>
// StarHorizon: server-side, as this fork's BatteryComponent is.
[ByRefEvent]
public record struct GetDrinkerBatteryEvent
{
    public Entity<BatteryComponent>? Battery;
}
