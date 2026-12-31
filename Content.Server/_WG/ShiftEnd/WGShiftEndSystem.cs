using Content.Server._NF.Bank;
using Content.Server._NF.CryoSleep;
using Content.Server._NF.Shipyard.Systems;
using Content.Server.Administration.Logs;
using Content.Server.Chat.Systems;
using Content.Server.EUI;
using Content.Server.GameTicking;
using Content.Server.Popups;
using Content.Server.RoundEnd;
using Content.Server.Stack;
using Content.Server.Station.Components;
using Content.Shared._NF.Bank;
using Content.Shared._NF.Bank.BUI;
using Content.Shared._NF.Bank.Components;
using Content.Shared._WG.ShiftEnd;
using Content.Shared.Actions;
using Content.Shared.Database;
using Content.Shared.GameTicking;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Inventory;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Stacks;
using Robust.Server.Player;
using Robust.Shared.Containers;
using Robust.Shared.Enums;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.ShiftEnd;

/// <summary>
/// The emergency shift end: an admin calls it, the round-end countdown starts, and every player in a body gets a panel
/// to sell their ship, bank their cash and go to cryo from anywhere. See the module README.
/// StarHorizon: Wolfgate's panel also settles station wages and handles vehicles, savings,
/// scratch tickets and deposit boxes. Those modules are not ported, so only the ship, bank and cryo remain.
/// </summary>
public sealed class WGShiftEndSystem : EntitySystem
{
    [Dependency] private IAdminLogManager _adminLog = default!;
    [Dependency] private BankSystem _bank = default!;
    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private SharedContainerSystem _containers = default!;
    [Dependency] private Content.Server._WG.Contracts.WGContractSystem _contracts = default!;
    [Dependency] private CryoSleepSystem _cryo = default!;
    [Dependency] private EuiManager _eui = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private IPlayerManager _players = default!;
    [Dependency] private PopupSystem _popup = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private RoundEndSystem _roundEnd = default!;
    [Dependency] private ShipyardSystem _shipyard = default!;
    [Dependency] private SharedActionsSystem _actions = default!;
    [Dependency] private StackSystem _stack = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private GameTicker _ticker = default!;
    [Dependency] private IGameTiming _timing = default!;

    public static readonly EntProtoId ActionId = WGShiftEndCommands.PanelAction;

    /// <summary>The station ATM whose taxes a deposit from the panel pays.</summary>
    private static readonly EntProtoId AtmProto = "ComputerBankATM";

    private static readonly ProtoId<StackPrototype> CashStack = "Credit";

    /// <summary>The station key of the main station, whose cryo pods the panel sends people to first.</summary>
    private const string MainStation = "Frontier";
    private static readonly string[] Pockets = ["pocket1", "pocket2"];
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromSeconds(2);

    /// <summary>Whether a shift end is called.</summary>
    public bool Active { get; private set; }

    /// <summary>When the round ends, or null if the countdown was called off by other means.</summary>
    public TimeSpan? EndsAt => Active ? _roundEnd.ExpectedCountdownEnd : null;

    /// <summary>Whether this system started the countdown, so cancelling only recalls one it called.</summary>
    private bool _calledCountdown;

    private readonly Dictionary<ICommonSession, WGShiftEndEui> _open = new();
    private TimeSpan _nextRefresh;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<PlayerSpawnCompleteEvent>(OnSpawned);
        SubscribeLocalEvent<PlayerAttachedEvent>(OnAttached);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(OnCleanup);
        SubscribeLocalEvent<WGShiftEndActionsComponent, WGShiftEndPanelActionEvent>(OnAction);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_open.Count == 0 || _timing.CurTime < _nextRefresh)
            return;

        _nextRefresh = _timing.CurTime + RefreshInterval;
        foreach (var eui in _open.Values)
            eui.StateDirty();
    }

    /// <summary>
    /// Calls the shift end: starts the round-end countdown (or keeps one already running) and opens the panel for
    /// everyone in a body. Null, or the reason it was refused.
    /// </summary>
    public string? Start(TimeSpan countdown, ICommonSession? admin)
    {
        if (_ticker.RunLevel != GameRunLevel.InRound)
            return Loc.GetString("wg-shift-end-error-not-in-round");

        if (Active)
            return Loc.GetString("wg-shift-end-error-active");

        _calledCountdown = !_roundEnd.IsRoundEndRequested();
        if (_calledCountdown)
        {
            _roundEnd.RequestRoundEnd(countdown, null, false,
                "wg-shift-end-announcement", "wg-shift-end-announcement-sender");
        }

        Active = true;
        _contracts.VoidAllActive("wg-shift-end-contract-reason");

        foreach (var session in _players.Sessions)
            Offer(session);

        _adminLog.Add(LogType.AdminCommands, LogImpact.High,
            $"{admin?.Name ?? "The server"} called a shift end, round ending in {(EndsAt is { } end ? end - _timing.CurTime : countdown)}");
        return null;
    }

    /// <summary>Calls the shift end off: recalls the countdown it started and takes the panel away. Null, or why not.</summary>
    public string? Cancel(ICommonSession? admin)
    {
        if (!Active)
            return Loc.GetString("wg-shift-end-error-not-active");

        Active = false;
        if (_calledCountdown)
            _roundEnd.CancelRoundEndCountdown(null, false);
        _calledCountdown = false;

        foreach (var eui in new List<WGShiftEndEui>(_open.Values))
            eui.Close();
        _open.Clear();

        var query = EntityQueryEnumerator<WGShiftEndActionsComponent>();
        var bodies = new List<EntityUid>();
        while (query.MoveNext(out var uid, out _))
            bodies.Add(uid);

        foreach (var body in bodies)
            Revoke(body);

        _chat.DispatchGlobalAnnouncement(Loc.GetString("wg-shift-end-cancelled-announcement"),
            Loc.GetString("wg-shift-end-announcement-sender"), false, colorOverride: Color.Gold);
        _adminLog.Add(LogType.AdminCommands, LogImpact.High, $"{admin?.Name ?? "The server"} called the shift end off");
        return null;
    }

    private void OnSpawned(PlayerSpawnCompleteEvent args)
    {
        if (Active)
            Offer(args.Player);
    }

    private void OnAttached(PlayerAttachedEvent args)
    {
        if (Active)
            Offer(args.Player);
    }

    private void OnCleanup(RoundRestartCleanupEvent args)
    {
        Active = false;
        _calledCountdown = false;
        foreach (var eui in new List<WGShiftEndEui>(_open.Values))
            eui.Close();
        _open.Clear();
    }

    /// <summary>Opens the panel for a player in a body with a bank account and gives that body the action to reopen it.</summary>
    public void Offer(ICommonSession session)
    {
        if (session.Status != SessionStatus.InGame
            || session.AttachedEntity is not { } body
            || !HasComp<BankAccountComponent>(body))
        {
            return;
        }

        var actions = EnsureComp<WGShiftEndActionsComponent>(body);
        if (actions.Action is not { } existing || !Exists(existing))
        {
            actions.Action = null;
            _actions.AddAction(body, ref actions.Action, ActionId);
        }

        Open(session);
    }

    private void Revoke(EntityUid body)
    {
        if (!TryComp<WGShiftEndActionsComponent>(body, out var actions))
            return;

        _actions.RemoveAction(body, actions.Action);
        RemComp<WGShiftEndActionsComponent>(body);
    }

    private void OnAction(Entity<WGShiftEndActionsComponent> ent, ref WGShiftEndPanelActionEvent args)
    {
        if (args.Handled || !Active || !_players.TryGetSessionByEntity(ent, out var session))
            return;

        args.Handled = true;
        Open(session);
    }

    private void Open(ICommonSession session)
    {
        if (_open.ContainsKey(session))
            return;

        var eui = new WGShiftEndEui(this);
        _open[session] = eui;
        _eui.OpenEui(eui, session);
    }

    /// <summary>Forgets a panel the player closed.</summary>
    public void Closed(WGShiftEndEui eui)
    {
        if (_open.TryGetValue(eui.Player, out var open) && open == eui)
            _open.Remove(eui.Player);
    }

    /// <summary>What one player's panel shows now.</summary>
    public WGShiftEndEuiState BuildState(ICommonSession session)
    {
        var state = new WGShiftEndEuiState { EndsAt = EndsAt };

        if (session.AttachedEntity is not { } body || !HasComp<BankAccountComponent>(body))
            return state;

        if (_shipyard.TryShiftEndQuote(body, out var shuttle, out var quote, out var voucher))
        {
            state.ShipName = Name(shuttle);
            state.ShipQuote = quote;
            state.ShipVoucher = voucher;
        }

        state.Bank = _bank.TryGetBalance(body, out var balance) ? balance : null;

        foreach (var item in Carried(body))
        {
            if (IsCash(item, out var stack))
                state.CashHeld += stack.Count;
        }

        state.CanCryo = _mobState.IsAlive(body) && FindCryoPod(body) != null;
        return state;
    }

    /// <summary>What the player has in hand and in their pockets.</summary>
    private IEnumerable<EntityUid> Carried(EntityUid body)
    {
        foreach (var held in _hands.EnumerateHeld(body))
            yield return held;

        foreach (var pocket in Pockets)
        {
            if (_inventory.TryGetSlotEntity(body, pocket, out var item))
                yield return item.Value;
        }
    }

    private bool IsCash(EntityUid item, out StackComponent stack)
    {
        return TryComp(item, out stack!) && stack.StackTypeId == CashStack.Id
               && !EntityManager.IsQueuedForDeletion(item) && !TerminatingOrDeleted(item);
    }

    /// <summary>The body a player acts with from the panel, if it can bank.</summary>
    private EntityUid? Actor(ICommonSession session)
    {
        return Active && session.AttachedEntity is { } body && HasComp<BankAccountComponent>(body) ? body : null;
    }

    private void Tell(EntityUid body, string message)
    {
        _popup.PopupEntity(message, body, body);
    }

    public void SellShip(ICommonSession session)
    {
        if (Actor(session) is not { } body)
            return;

        if (!_shipyard.TryShiftEndSell(body, out var refusal))
            Tell(body, refusal ?? Loc.GetString("wg-shift-end-ship-refused"));
        else
            Tell(body, Loc.GetString("wg-shift-end-ship-sold"));
    }

    public void Withdraw(ICommonSession session, int amount)
    {
        if (Actor(session) is not { } body || amount <= 0)
            return;

        if (!_bank.TryBankWithdraw(body, amount))
        {
            Tell(body, Loc.GetString("bank-atm-menu-transaction-denied"));
            return;
        }

        var cash = _stack.Spawn(amount, CashStack, Transform(body).Coordinates);
        _hands.PickupOrDrop(body, cash);
        Tell(body, Loc.GetString("bank-atm-menu-withdraw-successful"));
        _adminLog.Add(LogType.ATMUsage, LogImpact.Low, $"{ToPrettyString(body):actor} withdrew {amount} from the shift-end panel");
    }

    /// <summary>Banks every credit stack in the player's hands and pockets, less the station ATM's taxes.</summary>
    public void Deposit(ICommonSession session)
    {
        if (Actor(session) is not { } body)
            return;

        var stacks = new List<EntityUid>();
        var total = 0;
        foreach (var item in Carried(body))
        {
            if (!IsCash(item, out var stack))
                continue;

            stacks.Add(item);
            total += stack.Count;
        }

        if (total <= 0)
        {
            Tell(body, Loc.GetString("wg-shift-end-no-cash"));
            return;
        }

        var taxes = new List<(SectorBankAccount Account, int Tax)>();
        var deposit = total;
        if (_proto.TryIndex(AtmProto, out var atm)
            && atm.TryGetComponent<BankATMComponent>(out var atmComp, EntityManager.ComponentFactory))
        {
            foreach (var (account, coeff) in atmComp.TaxAccounts)
            {
                if (!float.IsFinite(coeff) || coeff <= 0f)
                    continue;

                var tax = (int) Math.Floor(total * coeff);
                taxes.Add((account, tax));
                deposit -= tax;
            }
        }

        if (!_bank.TryBankDeposit(body, Math.Max(0, deposit)))
        {
            Tell(body, Loc.GetString("bank-atm-menu-transaction-denied"));
            return;
        }

        foreach (var (account, tax) in taxes)
            _bank.TrySectorDeposit(account, tax, LedgerEntryType.BlackMarketAtmTax);

        foreach (var stack in stacks)
            QueueDel(stack);

        Tell(body, Loc.GetString("bank-atm-menu-deposit-successful"));
        _adminLog.Add(LogType.ATMUsage, LogImpact.Low, $"{ToPrettyString(body):actor} deposited {deposit} from the shift-end panel");
    }

    /// <summary>
    /// An empty cryo pod to leave through: a free one on the main station first, otherwise the free pod nearest the
    /// body, on its own map before any other.
    /// </summary>
    private EntityUid? FindCryoPod(EntityUid body)
    {
        var from = _transform.GetMapCoordinates(body);
        EntityUid? nearest = null;
        var nearestDistance = float.MaxValue;
        var nearestSameMap = false;

        var query = EntityQueryEnumerator<CryoSleepComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var cryo, out var xform))
        {
            if (cryo.BodyContainer.ContainedEntity != null)
                continue;

            if (xform.GridUid is { } grid
                && TryComp<BecomesStationComponent>(grid, out var station)
                && station.Id == MainStation)
            {
                return uid;
            }

            var at = _transform.GetMapCoordinates(uid, xform);
            var sameMap = at.MapId == from.MapId;
            var distance = sameMap ? (at.Position - from.Position).LengthSquared() : float.MaxValue;
            if (nearest != null && (nearestSameMap && !sameMap || sameMap == nearestSameMap && distance >= nearestDistance))
                continue;

            nearest = uid;
            nearestDistance = distance;
            nearestSameMap = sameMap;
        }

        return nearest;
    }

    /// <summary>Puts the player's character into cryo sleep at once, the way a pod stores a body.</summary>
    public void Cryo(ICommonSession session)
    {
        if (Actor(session) is not { } body)
            return;

        if (!TryComp<MobStateComponent>(body, out var mob) || !_mobState.IsAlive(body, mob))
        {
            Tell(body, Loc.GetString("wg-shift-end-cryo-not-alive"));
            return;
        }

        if (_shipyard.FoundOrganics(body, GetEntityQuery<MobStateComponent>(), GetEntityQuery<TransformComponent>()) is { } passenger)
        {
            Tell(body, Loc.GetString("wg-shift-end-cryo-passenger", ("name", passenger)));
            return;
        }

        if (FindCryoPod(body) is not { } pod || !TryComp<CryoSleepComponent>(pod, out var cryo))
        {
            Tell(body, Loc.GetString("wg-shift-end-cryo-no-pod"));
            return;
        }

        if (_containers.TryGetContainingContainer(body, out var container))
            _containers.Remove(body, container, force: true);

        if (!_containers.Insert(body, cryo.BodyContainer))
        {
            Tell(body, Loc.GetString("wg-shift-end-cryo-no-pod"));
            return;
        }

        _adminLog.Add(LogType.Action, LogImpact.Medium, $"{ToPrettyString(body):actor} went to cryo from the shift-end panel");
        if (_open.TryGetValue(session, out var eui))
            eui.Close();

        _cryo.CryoStoreBody(body, pod);
    }
}
