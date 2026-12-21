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
    [Dependency] private IAdminManager _adminManager = default!;
    [Dependency] private IPlayerManager _playerManager = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;
    private ISawmill _sawmill = default!;

    public override void Initialize()
    {
        base.Initialize();
        _sawmill = Logger.GetSawmill("sponsor");
        _sawmill.Info("SponsorManagerHelper initialized");

        SubscribeNetworkEvent<SponsorCheckRequestEvent>(OnSponsorCheckRequest);
        SubscribeNetworkEvent<SponsorBuyItemRequestEvent>(OnSponsorBuyItemRequest);
        SubscribeLocalEvent<RoundStartingEvent>(OnRoundStarting);

        SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);
        _adminManager.OnAdminRegistrationChanged += OnAdminRegistrationChanged;
    }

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
    private void OnSponsorCheckRequest(SponsorCheckRequestEvent ev, EntitySessionEventArgs args)
    {
        var playerName = args.SenderSession.Name;
        var isSponsor = _sponsorManager.IsSponsor(playerName);
        var balance = _sponsorManager.GetBalance(playerName);
        var discountPercent = _sponsorManager.GetDiscountPercent(playerName);

        _sawmill.Info($"Player {playerName} attempted to open sponsor shop. Is sponsor: {isSponsor}, Balance: {balance}, Discount: {discountPercent}%");

        RaiseNetworkEvent(new SponsorCheckResponseEvent(isSponsor, balance, discountPercent), args.SenderSession.Channel);
    }

    private void OnSponsorBuyItemRequest(SponsorBuyItemRequestEvent ev, EntitySessionEventArgs args)
    {
        var session = args.SenderSession;
        var playerName = session.Name;

        if (!_prototypeManager.TryIndex(ev.ListingId, out var listing))
        {
            _sawmill.Warning($"Player {playerName} attempted to buy unknown sponsor shop listing {ev.ListingId}");
            return;
        }

        if (listing.Cost < 0 || !_prototypeManager.HasIndex<EntityPrototype>(listing.PrototypeId))
        {
            _sawmill.Error($"Sponsor shop listing {listing.ID} is invalid: cost {listing.Cost}, prototype {listing.PrototypeId}");
            return;
        }

        if (!_sponsorManager.IsSponsor(playerName))
        {
            _sawmill.Warning($"Player {playerName} attempted to buy {listing.ID} but is not a sponsor");
            return;
        }

        if (session.AttachedEntity is not { Valid: true } playerUid)
        {
            _sawmill.Warning($"Player {playerName} attempted to buy {listing.ID} without an attached entity");
            return;
        }

        if (!HasComp<CanHostGuardianComponent>(playerUid))
        {
            _sawmill.Warning($"Player {playerName} attempted to buy {listing.ID} but missing CanHostGuardianComponent");
            return;
        }

        var currentBalance = _sponsorManager.GetBalance(playerName);

        if (currentBalance >= listing.Cost)
        {
            _sponsorManager.DeductBalance(playerName, listing.Cost);
            SpawnItem(playerUid, listing.PrototypeId);

            var updatedBalance = _sponsorManager.GetBalance(playerName);
            _sawmill.Info($"Player {playerName} successfully bought {listing.ID} ({listing.PrototypeId}) for {listing.Cost} tokens. New balance: {updatedBalance}");

            RaiseNetworkEvent(new SponsorBuyItemResponseEvent(updatedBalance), session.Channel);
        }
        else
        {
            _sawmill.Warning($"Player {playerName} attempted to buy {listing.ID} for {listing.Cost} tokens but has insufficient balance: {currentBalance}");
            RaiseNetworkEvent(new SponsorBuyItemResponseEvent(currentBalance), session.Channel);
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
