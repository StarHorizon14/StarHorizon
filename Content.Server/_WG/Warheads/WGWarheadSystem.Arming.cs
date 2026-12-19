using Content.Server._WG.Warheads.Components;
using Content.Server.DeviceLinking.Systems;
using Content.Server.Explosion.EntitySystems;
using Content.Shared._WG.Warheads;
using Content.Shared.Access.Systems;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction;
using Content.Shared.Mobs.Systems;
using Content.Shared.Tools.Systems;
using Content.Shared.Trigger; // WG-PORT(Warheads): SH keeps the trigger event in shared
using Content.Shared.Verbs;

namespace Content.Server._WG.Warheads;

public sealed partial class WGWarheadSystem
{
    [Dependency] private AccessReaderSystem _access = default!;
    [Dependency] private DeviceLinkSystem _deviceLink = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private Content.Shared.Containers.ItemSlots.ItemSlotsSystem _itemSlots = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private SharedToolSystem _tool = default!;

    private void InitializeArming()
    {
        SubscribeLocalEvent<WGWarheadComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<WGWarheadComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<WGWarheadComponent, WGWarheadDisarmDoAfterEvent>(OnDisarmDoAfter);

        SubscribeLocalEvent<WGTimerFuzeComponent, WGWarheadArmDoAfterEvent>(OnArmDoAfter);

        SubscribeLocalEvent<WGRemoteFuzeComponent, MapInitEvent>(OnRemoteMapInit);
        SubscribeLocalEvent<WGRemoteFuzeComponent, WGWarheadSafetyDoAfterEvent>(OnSafetyDoAfter);
        SubscribeLocalEvent<WGRemoteFuzeComponent, SignalReceivedEvent>(OnSignal);

        SubscribeLocalEvent<WGImpactFuzeComponent, TriggerEvent>(OnImpactTrigger);

        SubscribeLocalEvent<WGDeadManTriggerComponent, MapInitEvent>(OnDeadManMapInit);
        SubscribeLocalEvent<WGDeadManTriggerComponent, GetVerbsEvent<AlternativeVerb>>(OnDeadManVerbs);
        SubscribeLocalEvent<WGDeadManTriggerComponent, WGWarheadSafetyDoAfterEvent>(OnDeadManReleaseDoAfter);
        SubscribeLocalEvent<WGDeadManTriggerComponent, ExaminedEvent>(OnDeadManExamined);
    }

    private void OnExamined(Entity<WGWarheadComponent> ent, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        args.PushMarkup(Loc.GetString("wg-warhead-examine-state-" + ent.Comp.State.ToString().ToLowerInvariant()));

        if (ent.Comp.State is WGWarheadState.Countdown or WGWarheadState.Final)
        {
            var left = Math.Max(0, (int) Math.Ceiling((ent.Comp.DetonateAt - _timing.CurTime).TotalSeconds));
            args.PushMarkup(Loc.GetString("wg-warhead-examine-time", ("seconds", left)));
        }
        else if (HasComp<WGTimerFuzeComponent>(ent))
        {
            args.PushMarkup(Loc.GetString("wg-warhead-examine-timer", ("seconds", (int) ent.Comp.Timer)));
        }

        if (HasComp<WGTimerFuzeComponent>(ent))
            args.PushMarkup(Loc.GetString("wg-warhead-examine-fuze-timer"));
        if (HasComp<WGTwoPersonArmingComponent>(ent))
            args.PushMarkup(Loc.GetString("wg-warhead-examine-fuze-two-person"));
        if (HasComp<WGRemoteFuzeComponent>(ent))
            args.PushMarkup(Loc.GetString("wg-warhead-examine-fuze-remote"));
        if (HasComp<WGImpactFuzeComponent>(ent))
            args.PushMarkup(Loc.GetString("wg-warhead-examine-fuze-impact"));
        if (TryComp<WGWarheadKeyLockComponent>(ent, out var keyLock))
            args.PushMarkup(Loc.GetString(_itemSlots.GetItemOrNull(ent, keyLock.Slot) != null
                ? "wg-warhead-examine-key-in" : "wg-warhead-examine-key-out"));
    }

    /// <summary>Whether a keyed warhead has its own key in; says so to the user when it doesn't. True for one with no keyhole.</summary>
    public bool KeyIn(EntityUid warhead, EntityUid? user)
    {
        if (!TryComp<WGWarheadKeyLockComponent>(warhead, out var keyLock))
            return true;

        if (_itemSlots.GetItemOrNull(warhead, keyLock.Slot) is { } key
            && TryComp<WGNukeKeyComponent>(key, out var cut) && cut.Warhead == warhead)
            return true;

        if (user != null)
            _popup.PopupEntity(Loc.GetString("wg-warhead-key-missing"), warhead, user.Value);
        return false;
    }

    private void OnInteractUsing(Entity<WGWarheadComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled || ent.Comp.DisarmQuality is not { } quality || !_tool.HasQuality(args.Used, quality))
            return;

        switch (ent.Comp.State)
        {
            case WGWarheadState.Safe:
                return;
            case WGWarheadState.Final:
                _popup.PopupEntity(Loc.GetString("wg-warhead-disarm-too-late"), ent, args.User);
                args.Handled = true;
                return;
        }

        args.Handled = _tool.UseTool(args.Used, args.User, ent, ent.Comp.DisarmDelay, quality,
            new WGWarheadDisarmDoAfterEvent());
    }

    private void OnDisarmDoAfter(Entity<WGWarheadComponent> ent, ref WGWarheadDisarmDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;

        args.Handled = true;
        if (ent.Comp.State == WGWarheadState.Final)
        {
            _popup.PopupEntity(Loc.GetString("wg-warhead-disarm-too-late"), ent, args.User);
            return;
        }

        Disarm(ent, args.User);
        _popup.PopupEntity(Loc.GetString("wg-warhead-disarmed"), ent, args.User);
    }

    private void OnArmDoAfter(Entity<WGTimerFuzeComponent> ent, ref WGWarheadArmDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled || !TryComp<WGWarheadComponent>(ent, out var warhead)
            || warhead.State != WGWarheadState.Safe)
            return;

        args.Handled = true;
        StartCountdown((ent, warhead), args.User, Math.Max(warhead.Timer, ent.Comp.MinTimer));
        _popup.PopupEntity(Loc.GetString("wg-warhead-armed", ("seconds", (int) warhead.Timer)), ent, args.User);
    }

    /// <summary>One key turn. A second, different person within the window starts the countdown.</summary>
    public void TurnKey(Entity<WGTwoPersonArmingComponent> keys, Entity<WGWarheadComponent> warhead, EntityUid user)
    {
        if (!_access.IsAllowed(user, keys))
        {
            _popup.PopupEntity(Loc.GetString("wg-warhead-key-denied"), keys, user);
            return;
        }

        var now = _timing.CurTime;
        var fresh = keys.Comp.FirstKey is { } first
                    && first != user
                    && now - keys.Comp.FirstKeyTime <= TimeSpan.FromSeconds(keys.Comp.Window);

        if (!fresh)
        {
            keys.Comp.FirstKey = user;
            keys.Comp.FirstKeyTime = now;
            _popup.PopupEntity(Loc.GetString("wg-warhead-key-first", ("window", (int) keys.Comp.Window)), keys, user);
            UpdateUi(warhead, warhead.Comp);
            return;
        }

        keys.Comp.FirstKey = null;
        StartCountdown(warhead, user);
        _popup.PopupEntity(Loc.GetString("wg-warhead-armed", ("seconds", (int) warhead.Comp.Timer)), keys, user);
    }

    private void OnRemoteMapInit(Entity<WGRemoteFuzeComponent> ent, ref MapInitEvent args)
    {
        _deviceLink.EnsureSinkPorts(ent, ent.Comp.Port);
    }

    private void OnSafetyDoAfter(Entity<WGRemoteFuzeComponent> ent, ref WGWarheadSafetyDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled || !TryComp<WGWarheadComponent>(ent, out var warhead))
            return;

        args.Handled = true;
        switch (warhead.State)
        {
            case WGWarheadState.Safe:
                SetSafety((ent, warhead), false, args.User);
                _popup.PopupEntity(Loc.GetString("wg-warhead-safety-off"), ent, args.User);
                break;
            case WGWarheadState.Armed:
                SetSafety((ent, warhead), true, args.User);
                _popup.PopupEntity(Loc.GetString("wg-warhead-safety-on"), ent, args.User);
                break;
        }
    }

    private void OnSignal(Entity<WGRemoteFuzeComponent> ent, ref SignalReceivedEvent args)
    {
        if (args.Port != ent.Comp.Port || !TryComp<WGWarheadComponent>(ent, out var warhead)
            || warhead.State != WGWarheadState.Armed)
            return;

        StartCountdown((ent, warhead), args.Trigger, ent.Comp.SignalTimer);
    }

    private void OnImpactTrigger(Entity<WGImpactFuzeComponent> ent, ref TriggerEvent args)
    {
        if (!TryComp<WGWarheadComponent>(ent, out var warhead) || GetPayload(warhead) is not { } payload)
            return;

        args.Handled = true;
        Detonate(ent, payload, args.User);
    }

    private void OnDeadManMapInit(Entity<WGDeadManTriggerComponent> ent, ref MapInitEvent args)
    {
        _deviceLink.EnsureSourcePorts(ent, ent.Comp.Port);
    }

    private void OnDeadManVerbs(Entity<WGDeadManTriggerComponent> ent, ref GetVerbsEvent<AlternativeVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract || !_hands.IsHolding(args.User, ent))
            return;

        var user = args.User;
        if (!ent.Comp.Gripped)
        {
            args.Verbs.Add(new AlternativeVerb
            {
                Text = Loc.GetString("wg-deadman-verb-grip"),
                Act = () =>
                {
                    ent.Comp.Gripped = true;
                    ent.Comp.Holder = user;
                    _popup.PopupEntity(Loc.GetString("wg-deadman-gripped"), ent, user);
                    _adminLog.Add(Shared.Database.LogType.Explosion, Shared.Database.LogImpact.High,
                        $"{ToPrettyString(user)} gripped dead-man switch {ToPrettyString(ent)}");
                },
            });
            return;
        }

        args.Verbs.Add(new AlternativeVerb
        {
            Text = Loc.GetString("wg-deadman-verb-release"),
            Act = () =>
            {
                _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, user, ent.Comp.ReleaseDelay,
                    new WGWarheadSafetyDoAfterEvent(), ent, used: ent)
                {
                    BreakOnMove = false,
                    NeedHand = true,
                });
            },
        });
    }

    private void OnDeadManReleaseDoAfter(Entity<WGDeadManTriggerComponent> ent, ref WGWarheadSafetyDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled || !ent.Comp.Gripped)
            return;

        args.Handled = true;
        ent.Comp.Gripped = false;
        ent.Comp.Holder = null;
        _popup.PopupEntity(Loc.GetString("wg-deadman-released-safely"), ent, args.User);
    }

    private void OnDeadManExamined(Entity<WGDeadManTriggerComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup(Loc.GetString(ent.Comp.Gripped ? "wg-deadman-examine-gripped" : "wg-deadman-examine-loose"));
    }

    /// <summary>Fires every gripped switch whose holder has let go or gone down.</summary>
    private void UpdateDeadMan()
    {
        var query = EntityQueryEnumerator<WGDeadManTriggerComponent>();
        while (query.MoveNext(out var uid, out var trigger))
        {
            if (!trigger.Gripped)
                continue;

            if (trigger.Holder is { } holder
                && !TerminatingOrDeleted(holder)
                && _hands.IsHolding(holder, uid)
                && !_mobState.IsIncapacitated(holder))
                continue;

            trigger.Gripped = false;
            trigger.Holder = null;
            _adminLog.Add(Shared.Database.LogType.Explosion, Shared.Database.LogImpact.Extreme,
                $"Dead-man switch {ToPrettyString(uid)} was let go");
            _deviceLink.InvokePort(uid, trigger.Port);
        }
    }
}
