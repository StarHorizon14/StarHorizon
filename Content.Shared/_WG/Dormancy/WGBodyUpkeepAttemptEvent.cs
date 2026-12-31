namespace Content.Shared._WG.Dormancy;

/// <summary>
/// StarHorizon: asks whether an organ's upkeep should run, for shared systems; only the server knows where players are
/// and cancels it for a sleeping body.
/// </summary>
[ByRefEvent]
public record struct WGBodyUpkeepAttemptEvent(EntityUid Organ, bool Cancelled = false);
