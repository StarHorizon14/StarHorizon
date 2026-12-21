using System.Linq;
using Content.Server.Administration.Managers;
using Content.Server.GameTicking.Events;
using Content.Server.Guardian;
using Content.Shared._Horizon.Sponsors;
using Content.Shared._Horizon.Sponsors.Systems;
using Content.Shared.Hands.Components;
using Content.Shared.Hands.EntitySystems;
using Robust.Server.Player;
using Robust.Shared.Enums;
using Robust.Shared.Log;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.SponsorManager;

public sealed class SponsorManagerHelper : EntitySystem
{
    [Dependency] private readonly SponsorManager _sponsorManager = default!;
    [Dependency] private IAdminManager _adminManager = default!; // StarHorizon
    [Dependency] private IPlayerManager _playerManager = default!; // StarHorizon
    [Dependency] private IPrototypeManager _prototypeManager = default!; // StarHorizon

    private ISawmill _sawmill = default!;

    public override void Initialize()
    {
        base.Initialize();
        _sawmill = Logger.GetSawmill("sponsor");
        _sawmill.Info("SponsorManagerHelper initialized");

        SubscribeNetworkEvent<SponsorCheckRequestEvent>(OnSponsorCheckRequest);
        SubscribeNetworkEvent<SponsorBuyItemRequestEvent>(OnSponsorBuyItemRequest);
        SubscribeLocalEvent<RoundStartingEvent>(OnRoundStarting);

        // StarHorizon start - бонусы спонсоров для команды проекта
        SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);
        _adminManager.OnAdminRegistrationChanged += OnAdminRegistrationChanged;
        // StarHorizon end
    }

    // StarHorizon
    public override void Shutdown()
    {
        base.Shutdown();
        _adminManager.OnAdminRegistrationChanged -= OnAdminRegistrationChanged;
    }

    private void OnRoundStarting(RoundStartingEvent ev)
    {
        _sawmill.Info("Round starting: syncing Discord sponsors, then updating balances");
        _sponsorManager.SyncDiscordSponsorsAtRoundStart();
        RefreshAllStaffTiers(); // StarHorizon: до disposable, чтобы разовые токены получила и команда
        _sponsorManager.UpdateSponsorsAndBalances();
    }

    // StarHorizon start - бонусы спонсоров для команды проекта
    private void OnAdminRegistrationChanged(ICommonSession session)
    {
        RefreshStaffTier(session);
    }

    private void OnPrototypesReloaded(PrototypesReloadedEventArgs ev)
    {
        if (ev.WasModified<StaffSponsorRankPrototype>())
            RefreshAllStaffTiers();
    }

    /// <summary>
    /// Пересчитывает командные бонусы для всех игроков на сервере.
    /// Бонусы отключившихся игроков снимаются.
    /// </summary>
    private void RefreshAllStaffTiers()
    {
        var online = new HashSet<string>(_playerManager.Sessions.Select(s => s.Name), StringComparer.OrdinalIgnoreCase);
        foreach (var name in _sponsorManager.GetStaffNames())
        {
            if (!online.Contains(name))
                _sponsorManager.RemoveStaffTier(name);
        }

        foreach (var session in _playerManager.Sessions)
        {
            RefreshStaffTier(session);
        }
    }

    /// <summary>
    /// Пересчитывает командные бонусы игрока по его админскому рангу (с учётом deadmin — бонусы сохраняются)
    /// и, если они изменились, отправляет клиенту обновлённые данные спонсора.
    /// </summary>
    private void RefreshStaffTier(ICommonSession session)
    {
        var rankName = _adminManager.GetAdminRankName(session);
        StaffSponsorRankPrototype? best = null;

        if (!string.IsNullOrWhiteSpace(rankName))
        {
            foreach (var proto in _prototypeManager.EnumeratePrototypes<StaffSponsorRankPrototype>())
            {
                if (!string.Equals(proto.Rank.Trim(), rankName.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                if (best == null || proto.Tier > best.Tier)
                    best = proto;
            }
        }

        var changed = best != null
            ? _sponsorManager.SetStaffTier(session.Name, best.Tier, best.Color)
            : _sponsorManager.RemoveStaffTier(session.Name);

        if (changed && session.Status == SessionStatus.InGame)
            SendSponsorInfo(session);
    }

    private void SendSponsorInfo(ICommonSession session)
    {
        var name = session.Name;
        RaiseNetworkEvent(new SponsorCheckResponseEvent(
                _sponsorManager.IsSponsor(name),
                _sponsorManager.GetBalance(name),
                _sponsorManager.GetDiscountPercent(name)),
            session.Channel);
    }
    // StarHorizon end

    private void OnSponsorCheckRequest(SponsorCheckRequestEvent ev, EntitySessionEventArgs args)
    {
        var playerName = args.SenderSession.Name;
        var isSponsor = _sponsorManager.IsSponsor(ev.SponsorName);
        var balance = _sponsorManager.GetBalance(ev.SponsorName);
        var discountPercent = _sponsorManager.GetDiscountPercent(ev.SponsorName);

        _sawmill.Info($"Player {playerName} (sponsor name: {ev.SponsorName}) attempted to open sponsor shop. Is sponsor: {isSponsor}, Balance: {balance}, Discount: {discountPercent}%");

        RaiseNetworkEvent(new SponsorCheckResponseEvent(isSponsor, balance, discountPercent), args.SenderSession.Channel);
    }

    private void OnSponsorBuyItemRequest(SponsorBuyItemRequestEvent ev, EntitySessionEventArgs args)
    {
        var playerName = args.SenderSession.Name;

        if (!TryGetEntity(ev.PlayerNetId, out var serverUid))
        {
            _sawmill.Warning($"Player {playerName} attempted to buy item {ev.ItemPrototypeId} but entity {ev.PlayerNetId} not found");
            return;
        }

        if (!EntityManager.HasComponent<CanHostGuardianComponent>(serverUid))
        {
            _sawmill.Warning($"Player {playerName} attempted to buy item {ev.ItemPrototypeId} but missing CanHostGuardianComponent");
            return;
        }

        var currentBalance = _sponsorManager.GetBalance(ev.SponsorName);

        if (currentBalance >= ev.Cost)
        {
            _sponsorManager.DeductBalance(ev.SponsorName, ev.Cost);
            SpawnItem(serverUid.Value, ev.ItemPrototypeId);

            var updatedBalance = _sponsorManager.GetBalance(ev.SponsorName);
            _sawmill.Info($"Player {playerName} (sponsor: {ev.SponsorName}) successfully bought item {ev.ItemPrototypeId} for {ev.Cost} tokens. New balance: {updatedBalance}");

            RaiseNetworkEvent(new SponsorBuyItemResponseEvent(updatedBalance), args.SenderSession.Channel);
        }
        else
        {
            _sawmill.Warning($"Player {playerName} (sponsor: {ev.SponsorName}) attempted to buy item {ev.ItemPrototypeId} for {ev.Cost} tokens but has insufficient balance: {currentBalance}");
            var updatedBalance = _sponsorManager.GetBalance(ev.SponsorName);
            RaiseNetworkEvent(new SponsorBuyItemResponseEvent(updatedBalance), args.SenderSession.Channel);
        }
    }

    private void SpawnItem(EntityUid playerUid, string itemPrototypeId)
    {
        try
        {
            if (EntityManager.TryGetComponent(playerUid, out HandsComponent? hands))
            {
                var item = EntityManager.SpawnEntity(itemPrototypeId, Transform(playerUid).Coordinates);

                var handsSystem = EntityManager.System<SharedHandsSystem>();

                if (!handsSystem.TryPickupAnyHand(playerUid, item, handsComp: hands))
                    handsSystem.PickupOrDrop(playerUid, item, handsComp: hands);

                _sawmill.Debug($"Spawned item {itemPrototypeId} for player {playerUid}");
            }
            else
            {
                _sawmill.Warning($"Failed to spawn item {itemPrototypeId} for player {playerUid}: no HandsComponent");
            }
        }
        catch (Exception ex)
        {
            _sawmill.Error($"Failed to spawn item {itemPrototypeId} for player {playerUid}: {ex}");
        }
    }
}
