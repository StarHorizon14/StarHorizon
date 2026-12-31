using Content.Shared.Drowsiness;
using Content.Shared.Drunk;
using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using OldStatusEffects = Content.Shared.StatusEffect.StatusEffectsSystem;
using OldStatusEffectsComponent = Content.Shared.StatusEffect.StatusEffectsComponent;

namespace Content.Server._WG.WolfChem.Narcotics;

/// <summary>
/// StarHorizon: the drug profiles name status effects by Wolfgate's keys, some of which are status effect entities
/// here. This holds, times and lists both kinds under the one set of keys.
/// </summary>
public sealed partial class WGDrugStatusSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private OldStatusEffects _old = default!;
    [Dependency] private StatusEffectsSystem _new = default!;

    /// <summary>Wolfgate's key for each status effect that is an entity here.</summary>
    private static readonly Dictionary<string, EntProtoId> Entities = new()
    {
        ["Drunk"] = "StatusEffectDrunk",
        ["Drowsiness"] = "StatusEffectDrowsiness",
        ["ForcedSleep"] = "StatusEffectForcedSleeping",
        ["SeeingRainbows"] = "StatusEffectSeeingRainbow",
        ["Stun"] = "StatusEffectStunned",
    };

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<DrunkStatusEffectComponent, StatusEffectAppliedEvent>(OnDrunk);
        SubscribeLocalEvent<DrunkStatusEffectComponent, StatusEffectRemovedEvent>(OnSober);
    }

    private void OnDrunk(Entity<DrunkStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        EnsureComp<WGDrunkComponent>(args.Target);
    }

    private void OnSober(Entity<DrunkStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
        if (!TerminatingOrDeleted(args.Target))
            RemCompDeferred<WGDrunkComponent>(args.Target);
    }

    /// <summary>Wolfgate's key for a status effect entity, if it has one.</summary>
    public static string? KeyOf(EntProtoId effect)
    {
        foreach (var (key, proto) in Entities)
        {
            if (proto == effect)
                return key;
        }

        return null;
    }

    /// <summary>Keeps a status effect going for at least this long.</summary>
    public bool Hold(EntityUid uid, string key, TimeSpan time, string? component = null)
    {
        if (Entities.TryGetValue(key, out var effect))
            return _new.TryUpdateStatusEffectDuration(uid, effect, time);

        return component != null
            ? _old.TryAddStatusEffect(uid, key, time, true, component)
            : _old.TryAddStatusEffect(uid, key, time, true);
    }

    /// <summary>The status effects on a body with a known key, and the seconds left on each.</summary>
    public IEnumerable<(string Key, float Left)> Active(EntityUid uid)
    {
        if (TryComp<OldStatusEffectsComponent>(uid, out var old))
        {
            foreach (var (key, state) in old.ActiveEffects)
            {
                yield return (key, Math.Max(0f, (float) (state.Cooldown.Item2 - _timing.CurTime).TotalSeconds));
            }
        }

        if (!TryComp<StatusEffectContainerComponent>(uid, out var container))
            yield break;

        foreach (var (key, effect) in Entities)
        {
            if (_new.TryGetTime(uid, effect, out var time, container))
                yield return (key, time.EndEffectTime is { } end ? Math.Max(0f, (float) (end - _timing.CurTime).TotalSeconds) : 0f);
        }
    }

    /// <summary>The drowsiness on a body, if it has any.</summary>
    public DrowsinessStatusEffectComponent? Drowsiness(EntityUid uid)
    {
        return TryComp<StatusEffectContainerComponent>(uid, out var container)
               && _new.TryGetTime(uid, Entities["Drowsiness"], out var time, container)
            ? CompOrNull<DrowsinessStatusEffectComponent>(time.EffectEnt)
            : null;
    }

    /// <summary>Takes a share off what is left of a stun.</summary>
    public void CutStun(EntityUid uid, float share)
    {
        if (!TryComp<StatusEffectContainerComponent>(uid, out var container)
            || !_new.TryGetTime(uid, Entities["Stun"], out var time, container)
            || time.EndEffectTime is not { } end)
            return;

        var left = end - _timing.CurTime;
        if (left > TimeSpan.Zero)
            _new.TryAddTime(uid, Entities["Stun"], -left * share);
    }
}

/// <summary>On a body while it is drunk: here drunkenness sits on a status effect entity, not on the body.</summary>
[RegisterComponent]
public sealed partial class WGDrunkComponent : Component;
