using Content.Shared.Trigger.Components;
using Content.Shared.Trigger.Systems;
using Robust.Shared.Audio;

namespace Content.Server._WG.Vehicles.Support;

/// <summary>
/// StarHorizon: Wolfgate starts timed detonations with the old server TriggerSystem.HandleTimerTrigger.
/// This fork has the shared trigger system, so the call is rebuilt on a TimerTrigger whose end raises the default trigger key.
/// </summary>
public sealed class WGVehicleTimerTriggerSystem : EntitySystem
{
    [Dependency] private TriggerSystem _trigger = default!;

    public void HandleTimerTrigger(EntityUid uid, EntityUid? user, float delay, float beepInterval, float? initialBeepDelay, SoundSpecifier? beepSound)
    {
        if (delay <= 0)
        {
            RemComp<ActiveTimerTriggerComponent>(uid);
            _trigger.Trigger(uid, user);
            return;
        }

        if (HasComp<ActiveTimerTriggerComponent>(uid))
            return;

        var timer = EnsureComp<TimerTriggerComponent>(uid);
        timer.Delay = TimeSpan.FromSeconds(delay);
        timer.BeepInterval = TimeSpan.FromSeconds(beepInterval);
        timer.InitialBeepDelay = initialBeepDelay is { } initial ? TimeSpan.FromSeconds(initial) : null;
        timer.BeepSound = beepSound;
        timer.KeyOut = TriggerSystem.DefaultTriggerKey;
        timer.Popup = null;
        timer.Examinable = false;
        Dirty(uid, timer);

        _trigger.ActivateTimerTrigger((uid, timer), user);
    }
}
