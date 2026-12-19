using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Content.Server.Popups;
using Content.Shared._Horizon.Durability;
using Content.Shared._Horizon.Parry;
using Content.Shared.Administration.Logs;
using Content.Shared.Database;
using Content.Shared.Hands;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction.Components;
using Content.Shared.Kitchen.Components;
using Content.Shared.Popups;
using Content.Shared.Projectiles;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Server.Audio;
using Robust.Server.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Events;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Player;
using Robust.Shared.Random;
using Robust.Shared.Spawners;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.Parry;

/// <summary>
/// Парирование в духе Ultrakill: широкий взмах (ПКМ) острым предметом прямо перед попаданием
/// отбивает снаряд, лазер или ракету рикошетом строго назад. Снаряд на мгновение замирает (хитстоп),
/// затем летит обратно быстрее и больнее, а парирующий получает заморозку кадра со вспышкой.
/// Оружие с <see cref="AutoParryComponent"/> делает такой взмах само, если он не на перезарядке.
/// </summary>
public sealed class MeleeParrySystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly ISharedAdminLogManager _adminLog = default!;
    [Dependency] private readonly AudioSystem _audio = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly PopupSystem _popup = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;
    [Dependency] private readonly TransformSystem _transform = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly FixtureSystem _fixtures = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;
    [Dependency] private readonly SharedMeleeWeaponSystem _melee = default!;
    [Dependency] private readonly WeaponWearSystem _wear = default!;

    private readonly HashSet<Entity<ProjectileComponent>> _projectiles = new();
    private readonly MeleeParryComponent _defaultParry = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MeleeWeaponComponent, MeleeSwingEvent>(OnSwing);

        // PreventCollide срабатывает до столкновения: так не взрываются ракеты и кумулятивные снаряды.
        SubscribeLocalEvent<ParryActiveComponent, PreventCollideEvent>(OnActiveCollide);
        SubscribeLocalEvent<ParryActiveComponent, HitScanReflectAttemptEvent>(OnActiveHitscan);

        SubscribeLocalEvent<AutoParryComponent, GotEquippedHandEvent>(OnAutoEquipped);
        SubscribeLocalEvent<AutoParryComponent, GotUnequippedHandEvent>(OnAutoUnequipped);
        SubscribeLocalEvent<AutoParryHolderComponent, PreventCollideEvent>(OnAutoCollide);
        SubscribeLocalEvent<AutoParryHolderComponent, HitScanReflectAttemptEvent>(OnAutoHitscan);
    }

    /// <summary>
    /// Настройки парирования для оружия: свои, если есть <see cref="MeleeParryComponent"/>,
    /// иначе стандартные для острого предмета в руке или оружия с автопарированием.
    /// </summary>
    private bool TryGetParry(EntityUid weapon, EntityUid user, [NotNullWhen(true)] out MeleeParryComponent? parry)
    {
        if (TryComp(weapon, out parry))
            return true;

        if (weapon != user && (HasComp<SharpComponent>(weapon) || HasComp<AutoParryComponent>(weapon)))
        {
            parry = _defaultParry;
            return true;
        }

        parry = null;
        return false;
    }

    private bool IsWindowOpen(EntityUid user)
    {
        return TryComp<ParryActiveComponent>(user, out var active) && _timing.CurTime <= active.EndTime;
    }

    #region Ручное парирование

    private void OnSwing(Entity<MeleeWeaponComponent> ent, ref MeleeSwingEvent args)
    {
        if (!TryGetParry(ent, args.User, out var parry) || parry.HeavyOnly && !args.Heavy)
            return;

        var user = args.User;
        var active = EnsureComp<ParryActiveComponent>(user);
        active.Weapon = ent.Owner;
        active.Settings = parry;
        active.EndTime = _timing.CurTime + TimeSpan.FromSeconds(parry.Window);
        active.EffectPlayed = false;

        // Снаряды, которые уже подлетают, отбиваются сразу в момент взмаха.
        var userPos = _transform.GetMapCoordinates(user);
        if (userPos.MapId != args.Target.MapId)
            return;

        var userVel = _physics.GetMapLinearVelocity(user);
        var aimDir = args.Target.Position - userPos.Position;
        var halfArc = MathHelper.DegreesToRadians(parry.Arc / 2f);

        _projectiles.Clear();
        _lookup.GetEntitiesInRange(userPos, parry.Range, _projectiles);

        foreach (var proj in _projectiles)
        {
            if (!CanParry(user, proj))
                continue;

            var projPos = _transform.GetWorldPosition(proj);
            var offset = projPos - userPos.Position;
            var relVel = _physics.GetMapLinearVelocity(proj) - userVel;

            // Летит от нас, а не к нам: не трогаем.
            if (offset.LengthSquared() > 0.25f && Vector2.Dot(relVel, -offset) <= 0f)
                continue;

            // Снаряд должен быть в секторе перед игроком.
            if (aimDir.LengthSquared() > 0.01f && offset.LengthSquared() > 0.01f &&
                Math.Abs(Angle.ShortestDistance(aimDir.ToAngle(), offset.ToAngle()).Theta) > halfArc)
                continue;

            ParryProjectile((user, active), proj);
        }
    }

    private void OnActiveCollide(Entity<ParryActiveComponent> ent, ref PreventCollideEvent args)
    {
        if (args.Cancelled || _timing.CurTime > ent.Comp.EndTime)
            return;

        if (!TryGetIncomingProjectile(ent, ref args, out var proj))
            return;

        ParryProjectile(ent, proj);
        args.Cancelled = true;
    }

    private void OnActiveHitscan(Entity<ParryActiveComponent> ent, ref HitScanReflectAttemptEvent args)
    {
        if (args.Reflected || _timing.CurTime > ent.Comp.EndTime || args.Shooter == ent.Owner)
            return;

        if (!ent.Comp.Settings.ParryHitscan)
            return;

        ParryHitscan(ent, ref args);
    }

    #endregion

    #region Автопарирование

    private void OnAutoEquipped(Entity<AutoParryComponent> ent, ref GotEquippedHandEvent args)
    {
        EnsureComp<AutoParryHolderComponent>(args.User);
    }

    private void OnAutoUnequipped(Entity<AutoParryComponent> ent, ref GotUnequippedHandEvent args)
    {
        if (FindAutoParryWeapon(args.User, ignore: ent) == null)
            RemCompDeferred<AutoParryHolderComponent>(args.User);
    }

    private Entity<AutoParryComponent, MeleeWeaponComponent>? FindAutoParryWeapon(EntityUid user, EntityUid? ignore = null)
    {
        foreach (var held in _hands.EnumerateHeld(user))
        {
            if (held == ignore)
                continue;

            if (TryComp<AutoParryComponent>(held, out var auto) && TryComp<MeleeWeaponComponent>(held, out var melee))
                return (held, auto, melee);
        }

        return null;
    }

    /// <summary>
    /// Оружие само делает широкий взмах в сторону <paramref name="towards"/>.
    /// Не выйдет, если взмах на перезарядке, не повезло с шансом или владелец не может бить.
    /// </summary>
    private bool TryAutoSwing(EntityUid user, EntityCoordinates towards, [NotNullWhen(true)] out ParryActiveComponent? active)
    {
        active = null;

        if (FindAutoParryWeapon(user) is not { } weapon)
            return false;

        if (weapon.Comp2.NextAttack > _timing.CurTime)
            return false;

        if (!_random.Prob(Math.Clamp(weapon.Comp1.Chance, 0f, 1f)))
            return false;

        // Взмах поднимет MeleeSwingEvent и откроет окно парирования.
        if (!_melee.AttemptForcedHeavyAttack(user, weapon, weapon.Comp2, towards))
            return false;

        return TryComp(user, out active);
    }

    private void OnAutoCollide(Entity<AutoParryHolderComponent> ent, ref PreventCollideEvent args)
    {
        // Если окно уже открыто ручным взмахом, разберётся обычное парирование.
        if (args.Cancelled || IsWindowOpen(ent))
            return;

        if (!TryGetIncomingProjectile(ent, ref args, out var proj))
            return;

        if (!TryAutoSwing(ent, Transform(proj).Coordinates, out var active))
            return;

        // Взмах мог уже отбить снаряд сам; если нет — отбиваем явно.
        if (proj.Comp.Shooter != ent.Owner)
            ParryProjectile((ent, active), proj);

        args.Cancelled = true;
    }

    private void OnAutoHitscan(Entity<AutoParryHolderComponent> ent, ref HitScanReflectAttemptEvent args)
    {
        if (args.Reflected || args.Shooter == ent.Owner || IsWindowOpen(ent))
            return;

        var towards = Transform(ent).Coordinates.Offset(-args.Direction.Normalized());
        if (!TryAutoSwing(ent, towards, out var active) || !active.Settings.ParryHitscan)
            return;

        ParryHitscan((ent, active), ref args);
    }

    #endregion

    /// <summary>
    /// Столкновение — это снаряд, который своим основным хитбоксом сейчас попадёт в нас.
    /// </summary>
    private bool TryGetIncomingProjectile(EntityUid user, ref PreventCollideEvent args, out Entity<ProjectileComponent> proj)
    {
        proj = default;

        if (!args.OurFixture.Hard || !TryComp<ProjectileComponent>(args.OtherEntity, out var comp))
            return false;

        if (!ReferenceEquals(_fixtures.GetFixtureOrNull(args.OtherEntity, SharedProjectileSystem.ProjectileFixture), args.OtherFixture))
            return false;

        proj = (args.OtherEntity, comp);
        return CanParry(user, proj);
    }

    /// <summary>
    /// Лазер рикошетит строго назад, на 180 градусов.
    /// </summary>
    private void ParryHitscan(Entity<ParryActiveComponent> ent, ref HitScanReflectAttemptEvent args)
    {
        if (IsWeaponBroken(ent))
            return;

        var userPos = _transform.GetMapCoordinates(ent);
        var dir = GetRicochetDirection(ent, -args.Direction);

        args.Direction = dir;
        args.Reflected = true;

        PlayEffects(ent, userPos, dir);
        WearWeapon(ent);
        _adminLog.Add(LogType.BulletHit, LogImpact.Medium,
            $"{ToPrettyString(ent):user} parried a hitscan shot from {ToPrettyString(args.SourceItem):weapon}");
    }

    private bool CanParry(EntityUid user, Entity<ProjectileComponent> proj)
    {
        if (proj.Comp.ProjectileSpent || proj.Comp.Shooter == user)
            return false;

        // Пока снаряд висит в заморозке, второй раз его не отбить.
        if (TryComp<ParriedProjectileComponent>(proj, out var parried) && !parried.Launched)
            return false;

        return HasComp<PhysicsComponent>(proj);
    }

    private void ParryProjectile(Entity<ParryActiveComponent> user, Entity<ProjectileComponent> proj)
    {
        // Оружие сломалось на предыдущем отражении этого же взмаха.
        if (IsWeaponBroken(user))
            return;

        var settings = user.Comp.Settings;
        var physics = Comp<PhysicsComponent>(proj);
        var userVel = _physics.GetMapLinearVelocity(user);
        var projVel = _physics.GetMapLinearVelocity(proj, component: physics);
        var relVel = projVel - userVel;

        var projCoords = _transform.GetMapCoordinates(proj);
        var dir = GetRicochetDirection(user, -relVel);
        var speed = MathF.Max(relVel.Length() * settings.SpeedMultiplier, settings.MinSpeed);

        // Хитстоп: снаряд замирает относительно парирующего.
        SetMapVelocity(proj, physics, projVel, userVel);

        var oldShooter = proj.Comp.Shooter;
        proj.Comp.Shooter = user;
        proj.Comp.Weapon = user;
        proj.Comp.Damage *= settings.DamageMultiplier;
        Dirty(proj, proj.Comp);

        var parried = EnsureComp<ParriedProjectileComponent>(proj);
        parried.Parrier = user;
        parried.Direction = dir;
        parried.Speed = speed;
        parried.Launched = false;
        parried.LaunchTime = _timing.CurTime + TimeSpan.FromSeconds(settings.FreezeTime);

        // Обратный путь должен успеть долететь.
        if (TryComp<TimedDespawnComponent>(proj, out var despawn))
            despawn.Lifetime = MathF.Max(despawn.Lifetime, settings.FreezeTime + 3f);

        PlayEffects(user, projCoords, dir);
        WearWeapon(user);

        _adminLog.Add(LogType.BulletHit, LogImpact.Medium,
            $"{ToPrettyString(user):user} parried {ToPrettyString(proj):projectile} shot by {ToPrettyString(oldShooter):shooter}");
    }

    private bool IsWeaponBroken(Entity<ParryActiveComponent> user)
    {
        return TryComp<WeaponWearComponent>(user.Comp.Weapon, out var wear) && wear.Broken;
    }

    /// <summary>
    /// Каждое отражение изнашивает оружие в <see cref="MeleeParryComponent.WearMultiplier"/> раз сильнее обычного удара.
    /// </summary>
    private void WearWeapon(Entity<ParryActiveComponent> user)
    {
        var weapon = user.Comp.Weapon;
        if (weapon == user.Owner || HasComp<UnremoveableComponent>(weapon) || !TryComp<WeaponWearComponent>(weapon, out var wear))
            return;

        _wear.AddWear((weapon, wear), wear.WearPerUse * user.Comp.Settings.WearMultiplier, user.Owner);
    }

    /// <summary>
    /// Рикошет строго назад: на 180 градусов от направления подлёта.
    /// </summary>
    private Vector2 GetRicochetDirection(EntityUid user, Vector2 reversed)
    {
        if (reversed.LengthSquared() > 0.0001f)
            return reversed.Normalized();

        return _transform.GetWorldRotation(user).ToWorldVec();
    }

    private void SetMapVelocity(EntityUid uid, PhysicsComponent physics, Vector2 currentMapVel, Vector2 desiredMapVel)
    {
        // Скорость в физике локальная для родителя, поэтому сдвигаем её на разницу в мировых координатах.
        _physics.SetLinearVelocity(uid, physics.LinearVelocity + (desiredMapVel - currentMapVel), body: physics);
        _physics.SetAngularVelocity(uid, 0f, body: physics);
    }

    private void PlayEffects(Entity<ParryActiveComponent> user, MapCoordinates coords, Vector2 dir)
    {
        var settings = user.Comp.Settings;
        // Несколько снарядов за один взмах дают один эффект.
        if (user.Comp.EffectPlayed)
            return;

        user.Comp.EffectPlayed = true;

        _audio.PlayPvs(settings.ParrySound, user);
        if (settings.ParrySoundLayer is { } layer)
            _audio.PlayPvs(layer, user);

        if (settings.ParryEffect is { } effect)
            Spawn(effect, coords);

        _popup.PopupEntity(Loc.GetString("melee-parry-popup"), user, PopupType.Large);

        var ev = new ParryEffectEvent(GetNetEntity(user), GetNetCoordinates(_transform.ToCoordinates(coords)), dir, settings.FreezeTime);
        RaiseNetworkEvent(ev, Filter.Pvs(user, entityManager: EntityManager));
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;

        var activeQuery = EntityQueryEnumerator<ParryActiveComponent>();
        while (activeQuery.MoveNext(out var uid, out var active))
        {
            if (now > active.EndTime)
                RemCompDeferred<ParryActiveComponent>(uid);
        }

        var query = EntityQueryEnumerator<ParriedProjectileComponent, ProjectileComponent, PhysicsComponent>();
        while (query.MoveNext(out var uid, out var parried, out var proj, out var physics))
        {
            if (parried.Launched)
                continue;

            var parrierVel = Exists(parried.Parrier) ? _physics.GetMapLinearVelocity(parried.Parrier) : Vector2.Zero;
            var currentVel = _physics.GetMapLinearVelocity(uid, component: physics);

            if (now < parried.LaunchTime)
            {
                // Держим снаряд на месте, пока идёт заморозка.
                SetMapVelocity(uid, physics, currentVel, parrierVel);
                continue;
            }

            parried.Launched = true;
            SetMapVelocity(uid, physics, currentVel, parried.Direction * parried.Speed + parrierVel);
            _transform.SetWorldRotation(uid, parried.Direction.ToWorldAngle() + proj.Angle);
        }
    }
}
