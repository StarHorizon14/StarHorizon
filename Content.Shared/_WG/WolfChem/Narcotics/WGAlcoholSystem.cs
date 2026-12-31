using Content.Shared.Drunk;
using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Timing;

namespace Content.Shared._WG.WolfChem.Narcotics;

/// <summary>
/// Drunkenness that follows the alcohol in the blood: each metabolism tick holds the drunk timer at the units left
/// times a strength, so a body sobers up as the alcohol clears instead of on a timer of its own.
/// StarHorizon: shared, since entity effects are, and drunkenness is a new-style status effect that slurs by itself.
/// </summary>
public sealed partial class WGAlcoholSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private StatusEffectsSystem _status = default!;

    /// <summary>Seconds of drunkenness left that count as tipsy, drunk and blind drunk: 2, 6 and 12 u of ethanol.</summary>
    public const float LightSeconds = 40f;
    public const float HeavySeconds = 120f;
    public const float OverdoseSeconds = 240f;

    /// <summary>How drunk a body is, in the phases drugs use, from the time left on its drunk timer.</summary>
    public WGDrugPhase DrunkPhase(EntityUid uid)
    {
        // The status system logs an error for bodies that can't carry status effects.
        if (!TryComp<StatusEffectContainerComponent>(uid, out var container)
            || !_status.TryGetTime(uid, SharedDrunkSystem.Drunk, out var time, container))
            return WGDrugPhase.None;

        var left = time.EndEffectTime is { } end ? (end - _timing.CurTime).TotalSeconds : OverdoseSeconds;
        return left >= OverdoseSeconds ? WGDrugPhase.Overdose
            : left >= HeavySeconds ? WGDrugPhase.Heavy
            : left >= LightSeconds ? WGDrugPhase.Light
            : WGDrugPhase.None;
    }

    /// <summary>Raises the drunk timer to at least <paramref name="time"/>, leaving any longer one from elsewhere.</summary>
    public void HoldDrunkenness(EntityUid uid, TimeSpan time)
    {
        // Lightweight drinkers and the like change the strength here, as they do for a plain drink.
        var ev = new SharedDrunkSystem.DrunkEvent(time);
        RaiseLocalEvent(uid, ref ev);
        if (ev.Duration > TimeSpan.Zero)
            _status.TryUpdateStatusEffectDuration(uid, SharedDrunkSystem.Drunk, ev.Duration);
    }
}
