using System.Linq;
using Content.Server._WG.Wolfmed.Stasis;
using Content.Server._WG.Wolfmed.Wounds;
using Content.Shared._Onyx.Wounds;
using Content.Shared._WG.ArmorSpecialization;
using Content.Shared._WG.Wolfmed.Wounds;
using Content.Shared.Body.Systems;
using Content.Shared.Damage;
using Content.Shared._WG.Wolfmed.Compat;
using Content.Shared.Examine;
using Content.Shared.FixedPoint;
using Content.Shared.Inventory;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Timing;

namespace Content.Server._WG.ArmorSpecialization;

/// <summary>
/// The civilian suit passives that work over time or need the server: the emergency stasis weave, the rad sink's
/// shedding, living tissue and the clown's honk.
/// </summary>
public sealed partial class WGSuitUpkeepSystem : EntitySystem
{
    private const string Radiation = "Radiation";
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(1);

    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private DamageableSystem _damageable = default!;
    [Dependency] private WolfmedDamageableSystem _wgDamage = default!;
    [Dependency] private WGArmorSpecializationSystem _specs = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedBodySystem _body = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private WolfmedInfectionSystem _infection = default!;
    [Dependency] private WoundBleedingSystem _bleeding = default!;
    [Dependency] private WolfmedWoundTraitSystem _traits = default!;
    [Dependency] private WoundSystem _wounds = default!;

    private TimeSpan _nextTick;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGStasisWeaveComponent, ExaminedEvent>(OnStasisWeaveExamined);
        SubscribeLocalEvent<WGLivingTissueComponent, ExaminedEvent>(OnLivingTissueExamined);
        SubscribeLocalEvent<WGHonkOnHitComponent, InventoryRelayedEvent<DamageModifyEvent>>(OnHonkDamage);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;
        if (now < _nextTick)
            return;
        _nextTick = now + TickInterval;
        var seconds = (float) TickInterval.TotalSeconds;

        var weaves = EntityQueryEnumerator<WGStasisWeaveComponent>();
        while (weaves.MoveNext(out var uid, out var weave))
        {
            if (_specs.GetWearer(uid) is { } wearer)
                TryFireWeave((uid, weave), wearer, now);
        }

        // Lifted here rather than in WolfmedStasisSystem, which only walks Avali.
        var holds = EntityQueryEnumerator<WolfmedStasisHoldComponent>();
        var lifted = new List<EntityUid>();
        while (holds.MoveNext(out var uid, out var hold))
        {
            if (hold.HeldUntil is { } until && now >= until)
                lifted.Add(uid);
        }

        foreach (var body in lifted)
            LiftWeave(body);

        var sinks = EntityQueryEnumerator<WGRadSinkComponent>();
        while (sinks.MoveNext(out var uid, out var sink))
        {
            if (_specs.GetWearer(uid) is { } wearer)
                ShedRadiation(wearer, sink.ShedRate * seconds);
        }

        var tissues = EntityQueryEnumerator<WGLivingTissueComponent>();
        while (tissues.MoveNext(out var uid, out var tissue))
        {
            if (_specs.GetWearer(uid) is { } wearer)
                MendSmallBleeds(uid, wearer, FixedPoint2.New(tissue.MendRate * seconds));
        }
    }

    #region Stasis weave

    /// <summary>
    /// A charged weave on a critical wearer holds every bleed for its duration. Returns whether it fired. Public so a
    /// test can skip the clock.
    /// </summary>
    public bool TryFireWeave(Entity<WGStasisWeaveComponent> ent, EntityUid wearer, TimeSpan now)
    {
        if (now < ent.Comp.NextReady || !_mobState.IsCritical(wearer) || !HasComp<WoundHostComponent>(wearer) ||
            HasComp<WolfmedStasisHoldComponent>(wearer))
            return false;

        var hold = AddComp<WolfmedStasisHoldComponent>(wearer);
        hold.HeldUntil = now + ent.Comp.Duration;
        RefreshBleeding(wearer);

        ent.Comp.NextReady = now + ent.Comp.Recharge;
        Dirty(ent);
        _popup.PopupEntity(Loc.GetString("wg-armor-spec-stasis-weave-fired"), wearer, PopupType.MediumCaution);
        return true;
    }

    /// <summary>Ends a weave's hold; an Avali in their own stasis keeps theirs.</summary>
    private void LiftWeave(EntityUid body)
    {
        // WG-PORT(AvaliStasis): no stasis of the body's own to keep.
        if (!HasComp<WolfmedStasisHoldComponent>(body))
            return;

        RemComp<WolfmedStasisHoldComponent>(body);
        RefreshBleeding(body);
    }

    /// <summary>Every bleeding wound recomputed against the hold. WG-PORT(AvaliStasis): from WolfmedStasisSystem, which is not ported.</summary>
    private void RefreshBleeding(EntityUid body)
    {
        foreach (var (part, _) in _body.GetBodyChildren(body))
        {
            foreach (var wound in _wounds.GetWounds(part).ToArray())
            {
                if (TryComp(wound, out WoundBleedingComponent? bleeding))
                    _bleeding.RefreshWound((wound.Owner, bleeding));
            }
        }

        _bleeding.RefreshBody(body);
    }

    private void OnStasisWeaveExamined(Entity<WGStasisWeaveComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup(Loc.GetString(_timing.CurTime >= ent.Comp.NextReady
            ? "wg-armor-spec-stasis-weave-examine-ready"
            : "wg-armor-spec-stasis-weave-examine-charging"));
    }

    #endregion

    private void ShedRadiation(EntityUid wearer, float amount)
    {
        if (amount <= 0f || !TryComp(wearer, out DamageableComponent? damageable) ||
            _wgDamage.GetAllDamage((wearer, damageable)).DamageDict.GetValueOrDefault(Radiation) <= FixedPoint2.Zero)
            return;

        var heal = new DamageSpecifier { DamageDict = { [Radiation] = FixedPoint2.New(-amount) } };
        _damageable.TryChangeDamage(wearer, heal, ignoreResistances: true, interruptsDoAfters: false,
            damageable: damageable);
    }

    #region Living tissue

    /// <summary>Small, ordinary bleeds on covered parts close a little each second. Arteries are left alone.</summary>
    private void MendSmallBleeds(EntityUid suit, EntityUid wearer, FixedPoint2 amount)
    {
        if (amount <= FixedPoint2.Zero || !HasComp<WoundHostComponent>(wearer))
            return;

        foreach (var (part, _) in _body.GetBodyChildren(wearer).ToList())
        {
            if (!WolfmedArmorCoverage.Covers(EntityManager, suit, part))
                continue;

            foreach (var wound in _wounds.GetWounds(part).ToArray())
            {
                if (wound.Comp.State is WoundState.Healed or WoundState.Scarred ||
                    !TryComp(wound, out WoundBleedingComponent? bleeding) || bleeding.BleedingSeverity <= FixedPoint2.Zero ||
                    !_infection.IsMinor(wound.Comp) ||
                    _traits.TryGetBehavior(wound.AsNullable(), out WolfmedArterialBleedBehavior _))
                    continue;

                _wounds.ChangeSeverity(wound.AsNullable(), -amount);
            }
        }
    }

    private void OnLivingTissueExamined(Entity<WGLivingTissueComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup(Loc.GetString("wg-armor-spec-living-tissue-examine"));
    }

    #endregion

    private void OnHonkDamage(Entity<WGHonkOnHitComponent> ent, ref InventoryRelayedEvent<DamageModifyEvent> args)
    {
        var now = _timing.CurTime;
        if (now < ent.Comp.NextHonk || args.Args.Origin == null ||
            args.Args.Damage.DamageDict.GetValueOrDefault("Blunt") <= FixedPoint2.Zero ||
            _specs.GetWearer(ent.Owner) is not { } wearer)
            return;

        ent.Comp.NextHonk = now + ent.Comp.Cooldown;
        _audio.PlayPvs(ent.Comp.Sound, wearer);
    }
}
