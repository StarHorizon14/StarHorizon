using System.Linq;
using Content.Shared._Horizon.GhostTrail;
using Content.Shared._Horizon.WeaponWrap;
using Content.Shared.Hands;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Mobs;
using Content.Shared.Popups;
using Content.Shared.Projectiles;
using Content.Shared.Weapons.Ranged.Events;
using Content.Shared.Wieldable;
using Content.Shared.Wieldable.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Map;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.WeaponWrap;

public sealed class WeaponWrapSystem : SharedWeaponWrapSystem
{
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedWieldableSystem _wieldable = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    /// <summary>
    /// Оружие → играющая музыка двуручного хвата.
    /// </summary>
    private readonly Dictionary<EntityUid, EntityUid> _music = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<RandomWeaponWrapComponent, MapInitEvent>(OnRandomMapInit);

        SubscribeLocalEvent<WeaponWrapComponent, AmmoShotEvent>(OnAmmoShot);
        SubscribeLocalEvent<WeaponWrapComponent, ItemWieldedEvent>(OnWielded);
        SubscribeLocalEvent<WeaponWrapComponent, ItemUnwieldedEvent>(OnUnwielded);
        SubscribeLocalEvent<WeaponWrapComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<WeaponWrapComponent, GotEquippedHandEvent>(OnEquippedHand);
        SubscribeLocalEvent<WeaponWrapComponent, GotUnequippedHandEvent>(OnUnequippedHand);

        SubscribeLocalEvent<RainbowTrailComponent, ProjectileHitEvent>(OnProjectileHit);
        SubscribeLocalEvent<MobStateChangedEvent>(OnMobStateChanged);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;
        var query = EntityQueryEnumerator<WeaponWrapGlitchedComponent>();
        while (query.MoveNext(out var uid, out var glitched))
        {
            if (glitched.End <= now)
                RemCompDeferred<WeaponWrapGlitchedComponent>(uid);
        }
    }

    private void OnRandomMapInit(Entity<RandomWeaponWrapComponent> ent, ref MapInitEvent args)
    {
        if (_random.Prob(ent.Comp.Chance))
        {
            ProtoId<WeaponWrapPrototype>? wrap = ent.Comp.Wraps.Count > 0
                ? _random.Pick(ent.Comp.Wraps)
                : _random.Pick(_proto.EnumeratePrototypes<WeaponWrapPrototype>().Where(p => p.RandomPick).ToList()).ID;

            SetWrap(ent, wrap, ent.Comp.Removable);
        }

        RemCompDeferred<RandomWeaponWrapComponent>(ent);
    }

    /// <summary>
    /// Снаряды оружия с особой обёрткой получают её спрайт и радужный след.
    /// </summary>
    private void OnAmmoShot(Entity<WeaponWrapComponent> ent, ref AmmoShotEvent args)
    {
        if (ent.Comp.Wrap is not { } id || !_proto.Resolve(id, out var wrap) ||
            wrap.ProjectileSprite == null && !wrap.RainbowTrail)
            return;

        ent.Comp.Shots++;
        var special = wrap.SpecialEvery > 0 && ent.Comp.Shots % wrap.SpecialEvery == 0;

        foreach (var projectile in args.FiredProjectiles)
        {
            var trail = EnsureComp<RainbowTrailComponent>(projectile);
            trail.Sprite = wrap.ProjectileSprite;
            trail.State = wrap.ProjectileStates.Count > 0 ? _random.Pick(wrap.ProjectileStates) : wrap.ProjectileState;
            trail.Trail = wrap.RainbowTrail;
            trail.TrailSprite = wrap.TrailSprite;
            trail.TrailState = wrap.TrailState;
            trail.Colors = wrap.TrailColors;
            trail.HitGlitchTime = wrap.HitGlitch ? wrap.HitGlitchTime : 0f;

            // Особый выстрел: снаряд крупнее, свой спрайт, след тянется дольше.
            if (special)
            {
                trail.State = wrap.SpecialState ?? trail.State;
                trail.Scale = wrap.SpecialScale;
                trail.Lifetime = wrap.SpecialTrailLifetime;
            }

            Dirty(projectile, trail);
        }
    }

    private void OnWielded(Entity<WeaponWrapComponent> ent, ref ItemWieldedEvent args)
    {
        StopMusic(ent);
        RemoveWieldEffect(ent);
        if (ent.Comp.Wrap is not { } id || !_proto.Resolve(id, out var wrap))
            return;

        StartWieldEffect(ent, wrap, args.User);
        if (wrap.WieldMusic == null)
            return;

        var stream = _audio.PlayPvs(wrap.WieldMusic, ent, wrap.WieldMusic.Params.WithLoop(true));
        if (stream != null)
            _music[ent] = stream.Value.Entity;
    }

    private void OnUnwielded(Entity<WeaponWrapComponent> ent, ref ItemUnwieldedEvent args)
    {
        StopMusic(ent);
        RemoveWieldEffect(ent);
    }

    private void OnShutdown(Entity<WeaponWrapComponent> ent, ref ComponentShutdown args)
    {
        StopMusic(ent);
        RemoveWieldEffect(ent);
        RemoveGhostTrail(ent);
    }

    /// <summary>
    /// Эффект вокруг стрелка (голографический прицел) живёт, пока оружие держат двумя руками.
    /// </summary>
    private void StartWieldEffect(Entity<WeaponWrapComponent> ent, WeaponWrapPrototype wrap, EntityUid user)
    {
        if (wrap.WieldEffect is not { } effect || TerminatingOrDeleted(user))
            return;

        ent.Comp.WieldEffect = SpawnAttachedTo(effect, new EntityCoordinates(user, default));
    }

    private void RemoveWieldEffect(Entity<WeaponWrapComponent> ent)
    {
        if (ent.Comp.WieldEffect is { } effect && !TerminatingOrDeleted(effect))
            QueueDel(effect);
        ent.Comp.WieldEffect = null;
    }

    private void OnEquippedHand(Entity<WeaponWrapComponent> ent, ref GotEquippedHandEvent args)
    {
        AddGhostTrail(ent, args.User);
    }

    private void OnUnequippedHand(Entity<WeaponWrapComponent> ent, ref GotUnequippedHandEvent args)
    {
        if (ent.Comp.GhostHolder == args.User)
            RemoveGhostTrail(ent);
    }

    /// <summary>
    /// Призрачная обёртка: пока оружие в руках, за владельцем тянутся полупрозрачные копии.
    /// Компонент снимается, только если его выдала обёртка.
    /// </summary>
    private void AddGhostTrail(Entity<WeaponWrapComponent> ent, EntityUid user)
    {
        if (ent.Comp.Wrap is not { } id || !_proto.Resolve(id, out var wrap) || !wrap.GhostTrail ||
            ent.Comp.GhostHolder != null || HasComp<GhostTrailComponent>(user))
            return;

        var trail = AddComp<GhostTrailComponent>(user);
        trail.TrailColor = wrap.GhostTrailColor;
        trail.TrailLifetime = 0.45f;
        trail.InitialAlpha = 0.5f;
        Dirty(user, trail);
        ent.Comp.GhostHolder = user;
    }

    private void RemoveGhostTrail(Entity<WeaponWrapComponent> ent)
    {
        if (ent.Comp.GhostHolder is { } holder && !TerminatingOrDeleted(holder))
            RemComp<GhostTrailComponent>(holder);
        ent.Comp.GhostHolder = null;
    }

    /// <summary>
    /// Снаряд «Глитч-вируса» вызывает у цели помехи.
    /// </summary>
    private void OnProjectileHit(Entity<RainbowTrailComponent> ent, ref ProjectileHitEvent args)
    {
        if (ent.Comp.HitGlitchTime <= 0f || TerminatingOrDeleted(args.Target))
            return;

        var glitched = EnsureComp<WeaponWrapGlitchedComponent>(args.Target);
        glitched.End = _timing.CurTime + TimeSpan.FromSeconds(ent.Comp.HitGlitchTime);
        Dirty(args.Target, glitched);
    }

    /// <summary>
    /// Обёртка-трофей засчитывает убийство оружию в активной руке убийцы и по порогу переходит на следующую ступень.
    /// </summary>
    private void OnMobStateChanged(MobStateChangedEvent args)
    {
        if (args.NewMobState != MobState.Dead || args.Origin is not { } killer || killer == args.Target ||
            !_hands.TryGetActiveItem(killer, out var held) ||
            !TryComp<WeaponWrapComponent>(held, out var comp) ||
            comp.Wrap is not { } id || !_proto.Resolve(id, out var wrap) || wrap.TrophyTiers.Count == 0)
            return;

        comp.Kills++;
        Dirty(held.Value, comp);

        var tier = wrap.TrophyTiers.Where(t => t.Kills <= comp.Kills).MaxBy(t => t.Kills);
        if (tier == null || tier.Wrap == id || !_proto.Resolve(tier.Wrap, out var next))
            return;

        SetWrap(held.Value, tier.Wrap, comp.Removable);
        _popup.PopupEntity(Loc.GetString("weapon-wrap-popup-trophy-up", ("name", Loc.GetString(next.Name))),
            held.Value, killer, PopupType.Medium);
    }

    /// <summary>
    /// Обёртке с музыкой нужен двуручный хват: если у оружия его нет, он добавляется и снимается вместе с обёрткой.
    /// </summary>
    protected override void OnWrapChanged(Entity<WeaponWrapComponent> ent)
    {
        StopMusic(ent);
        RemoveWieldEffect(ent);
        RemoveGhostTrail(ent);
        ent.Comp.Shots = 0;

        // Обёртку сменили, пока оружие в руках.
        var holder = Transform(ent).ParentUid;
        if (_hands.IsHolding(holder, ent))
            AddGhostTrail(ent, holder);

        WeaponWrapPrototype? wrap = null;
        if (ent.Comp.Wrap is { } id)
            _proto.Resolve(id, out wrap);

        if (wrap != null && (wrap.WieldMusic != null || wrap.WieldEffect != null))
        {
            if (!HasComp<WieldableComponent>(ent))
            {
                AddComp<WieldableComponent>(ent);
                ent.Comp.AddedWieldable = true;
            }

            // Обёртку нанесли на оружие, которое уже держат двумя руками.
            if (TryComp<WieldableComponent>(ent, out var wieldable) && wieldable.Wielded)
            {
                StartWieldEffect(ent, wrap, holder);
                var stream = wrap.WieldMusic == null
                    ? null
                    : _audio.PlayPvs(wrap.WieldMusic, ent, wrap.WieldMusic.Params.WithLoop(true));
                if (stream != null)
                    _music[ent] = stream.Value.Entity;
            }

            return;
        }

        if (!ent.Comp.AddedWieldable)
            return;

        ent.Comp.AddedWieldable = false;
        if (TryComp<WieldableComponent>(ent, out var added))
        {
            if (added.Wielded)
                _wieldable.TryUnwield(ent, added, Transform(ent).ParentUid, force: true);
            RemComp<WieldableComponent>(ent);
        }
    }

    private void StopMusic(EntityUid uid)
    {
        if (_music.Remove(uid, out var stream))
            _audio.Stop(stream);
    }
}
