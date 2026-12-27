using System.Linq;
using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Item;
using Content.Shared.Popups;
using Content.Shared.Verbs;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Content.Shared.Weapons.Ranged.Systems;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Обёртки (скины) для оружия: нанесение рулоном, снятие, осмотр.
/// Визуал — в клиентском WeaponWrapSystem, случайные заводские обёртки — в серверном.
/// </summary>
public abstract class SharedWeaponWrapSystem : EntitySystem
{
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly SharedItemSystem _item = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedGunSystem _gun = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WeaponWrapItemComponent, AfterInteractEvent>(OnAfterInteract);
        SubscribeLocalEvent<WeaponWrapItemComponent, WeaponWrapApplyDoAfterEvent>(OnApplyDoAfter);
        SubscribeLocalEvent<WeaponWrapItemComponent, ExaminedEvent>(OnItemExamined);

        SubscribeLocalEvent<WeaponWrapComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<WeaponWrapComponent, GetVerbsEvent<Verb>>(OnGetVerbs);
        SubscribeLocalEvent<WeaponWrapComponent, WeaponWrapRemoveDoAfterEvent>(OnRemoveDoAfter);
        SubscribeLocalEvent<WeaponWrapComponent, GunRefreshModifiersEvent>(OnRefreshModifiers);
    }

    /// <summary>
    /// Можно ли обернуть эту сущность.
    /// </summary>
    public bool CanWrap(EntityUid target)
    {
        return HasComp<GunComponent>(target);
    }

    /// <summary>
    /// Наносит обёртку на оружие (или снимает, если <paramref name="wrap"/> == null).
    /// </summary>
    public void SetWrap(EntityUid uid, ProtoId<WeaponWrapPrototype>? wrap, bool removable = true)
    {
        var comp = EnsureComp<WeaponWrapComponent>(uid);
        comp.Wrap = wrap;
        comp.Removable = removable;
        // Счётчик трофея живёт, пока обёртка остаётся трофеем (ступени сменяют друг друга).
        if (wrap == null || !_proto.Resolve(wrap.Value, out var proto) || proto.TrophyTiers.Count == 0)
            comp.Kills = 0;
        Dirty(uid, comp);
        _item.VisualsChanged(uid);
        if (CanWrap(uid))
            _gun.RefreshModifiers(uid);
        OnWrapChanged((uid, comp));
    }

    /// <summary>
    /// Вызывается после смены обёртки (на сервере — музыка и двуручный хват).
    /// </summary>
    protected virtual void OnWrapChanged(Entity<WeaponWrapComponent> ent)
    {
    }

    /// <summary>
    /// Особая обёртка может заменить звук выстрела.
    /// </summary>
    private void OnRefreshModifiers(Entity<WeaponWrapComponent> ent, ref GunRefreshModifiersEvent args)
    {
        if (ent.Comp.Wrap is { } id && _proto.Resolve(id, out var wrap) && wrap.ShotSound != null)
            args.SoundGunshot = wrap.ShotSound;
    }

    private void OnAfterInteract(Entity<WeaponWrapItemComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Handled || !args.CanReach || args.Target is not { } target)
            return;

        if (!CanWrap(target))
            return;

        args.Handled = true;

        if (TryComp<WeaponWrapComponent>(target, out var existing) && existing.Wrap != null)
        {
            if (!existing.Removable)
            {
                _popup.PopupClient(Loc.GetString("weapon-wrap-popup-factory"), target, args.User);
                return;
            }

            if (existing.Wrap == ent.Comp.Wrap)
            {
                _popup.PopupClient(Loc.GetString("weapon-wrap-popup-same"), target, args.User);
                return;
            }
        }

        var doAfter = new DoAfterArgs(EntityManager, args.User, ent.Comp.ApplyTime,
            new WeaponWrapApplyDoAfterEvent(), ent, target: target, used: ent)
        {
            BreakOnMove = true,
            BreakOnDamage = true,
            NeedHand = true,
        };

        if (_doAfter.TryStartDoAfter(doAfter))
            _popup.PopupClient(Loc.GetString("weapon-wrap-popup-start", ("target", target)), target, args.User);
    }

    private void OnApplyDoAfter(Entity<WeaponWrapItemComponent> ent, ref WeaponWrapApplyDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled || args.Target is not { } target)
            return;

        if (!CanWrap(target) ||
            TryComp<WeaponWrapComponent>(target, out var existing) && existing.Wrap != null && !existing.Removable)
            return;

        args.Handled = true;

        if (TryComp<WeaponWrapComponent>(target, out var old))
            old.Kills = 0; // Новый рулон — трофей начинается с нуля.
        SetWrap(target, ent.Comp.Wrap);
        _audio.PlayPredicted(ent.Comp.ApplySound, target, args.User);
        _popup.PopupClient(Loc.GetString("weapon-wrap-popup-applied", ("target", target)), target, args.User);
        PredictedQueueDel(ent.Owner);
    }

    private void OnGetVerbs(Entity<WeaponWrapComponent> ent, ref GetVerbsEvent<Verb> args)
    {
        if (!args.CanAccess || !args.CanInteract || ent.Comp.Wrap == null || !ent.Comp.Removable)
            return;

        var user = args.User;
        var target = ent.Owner;
        var delay = ent.Comp.RemoveTime;

        args.Verbs.Add(new Verb
        {
            Text = Loc.GetString("weapon-wrap-verb-remove"),
            Icon = new SpriteSpecifier.Texture(new ResPath("/Textures/Interface/VerbIcons/knife.svg.192dpi.png")),
            Act = () =>
            {
                var doAfter = new DoAfterArgs(EntityManager, user, delay,
                    new WeaponWrapRemoveDoAfterEvent(), target, target: target)
                {
                    BreakOnMove = true,
                    BreakOnDamage = true,
                    NeedHand = true,
                };
                _doAfter.TryStartDoAfter(doAfter);
            },
        });
    }

    private void OnRemoveDoAfter(Entity<WeaponWrapComponent> ent, ref WeaponWrapRemoveDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled || ent.Comp.Wrap == null || !ent.Comp.Removable)
            return;

        args.Handled = true;
        SetWrap(ent, null);
        _popup.PopupClient(Loc.GetString("weapon-wrap-popup-removed", ("target", ent.Owner)), ent, args.User);
    }

    private void OnExamined(Entity<WeaponWrapComponent> ent, ref ExaminedEvent args)
    {
        if (ent.Comp.Wrap is not { } wrapId || !_proto.Resolve(wrapId, out var wrap))
            return;

        var key = ent.Comp.Removable ? "weapon-wrap-examine" : "weapon-wrap-examine-factory";
        args.PushMarkup(Loc.GetString(key, ("name", Loc.GetString(wrap.Name))));

        if (wrap.TrophyTiers.Count == 0)
            return;

        var next = wrap.TrophyTiers.Where(t => t.Kills > ent.Comp.Kills).Select(t => t.Kills).DefaultIfEmpty(0).Min();
        args.PushMarkup(next > 0
            ? Loc.GetString("weapon-wrap-examine-kills-next", ("kills", ent.Comp.Kills), ("next", next))
            : Loc.GetString("weapon-wrap-examine-kills", ("kills", ent.Comp.Kills)));
    }

    private void OnItemExamined(Entity<WeaponWrapItemComponent> ent, ref ExaminedEvent args)
    {
        if (!_proto.Resolve(ent.Comp.Wrap, out var wrap))
            return;

        args.PushMarkup(Loc.GetString("weapon-wrap-item-examine", ("name", Loc.GetString(wrap.Name))));
    }
}
