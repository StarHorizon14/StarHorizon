using Content.Server.Access.Systems;
using Content.Server.Popups;
using Content.Server.Radio.EntitySystems;
using Content.Server._NF.Bank;
using Content.Server._NF.Shipyard.Components;
using Content.Server._NF.ShuttleRecords;
using Content.Shared._NF.Bank.Components;
using Content.Shared._NF.Shipyard;
using Content.Shared._NF.Shipyard.Events;
using Content.Shared._NF.Shipyard.BUI;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared._NF.Shipyard.Components;
using Content.Shared.Access.Systems;
using Content.Shared.Access.Components;
using Content.Shared.Ghost;
using Robust.Server.GameObjects;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;
using Content.Shared.Radio;
using System.Linq;
using Content.Server.Administration.Logs;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Server.Maps;
using Content.Shared.StationRecords;
using Content.Server.Chat.Systems;
using Content.Server.Mind;
using Content.Server.Preferences.Managers;
using Content.Server.StationRecords;
using Content.Server.StationRecords.Systems;
using Content.Shared.Database;
using Content.Shared.Preferences;
using Content.Server.Shuttles.Components;
using Content.Server._NF.Station.Components;
using System.Text.RegularExpressions;
using Content.Shared.UserInterface;
using Robust.Shared.Audio.Systems;
using Content.Shared.Access;
using Content.Shared._NF.Bank.BUI;
using Content.Shared._NF.ShuttleRecords;
using Content.Server.StationEvents.Components;
using Content.Shared._NF.CCVar;
using Content.Shared.Forensics.Components;
using Robust.Server.Player;
using Robust.Shared.Player;
using Robust.Shared.Timing;
using Content.Server._Horizon.Shipyard;
using Content.Shared._Lua.Shipyard.BUIStates;
using Content.Shared.Stacks;
using Content.Server._Horizon.SponsorManager;
using Content.Shared.Roles;
using Content.Shared.Roles.Jobs;
using Content.Shared._NF.Roles.Components;

namespace Content.Server._NF.Shipyard.Systems;

public sealed partial class ShipyardSystem : SharedShipyardSystem
{
    // Horizon
    [Dependency] private readonly IAdminLogManager _adminLogger = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] private readonly IServerPreferencesManager _prefManager = default!;
    [Dependency] private readonly AccessSystem _accessSystem = default!;
    [Dependency] private readonly AccessReaderSystem _access = default!;
    [Dependency] private readonly PopupSystem _popup = default!;
    [Dependency] private readonly UserInterfaceSystem _ui = default!;
    [Dependency] private readonly RadioSystem _radio = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly BankSystem _bank = default!;
    [Dependency] private readonly IdCardSystem _idSystem = default!;
    [Dependency] private readonly StationRecordsSystem _records = default!;
    [Dependency] private readonly ChatSystem _chat = default!;
    [Dependency] private readonly MindSystem _mind = default!;
    [Dependency] private readonly SharedJobSystem _jobs = default!; // Horizon
    [Dependency] private readonly ShuttleRecordsSystem _shuttleRecordsSystem = default!;
    [Dependency] private readonly IEntityManager _entityManager = default!;
    [Dependency] private readonly SponsorManager _sponsorManager = default!;

    // Horizon
    [Dependency] private readonly ShipOwnershipSystem? _shipOwnership = default!;

    private static readonly Regex DeedRegex = new(@"\s*\([^()]*\)");

    public void InitializeConsole()
    {

    }

    /// <summary>
    /// Horizon: returns true if the pawn's job (from its mind, or the tracked job on the body) forbids shuttle purchases.
    /// </summary>
    public bool IsShipyardPurchaseRestricted(EntityUid user)
    {
        if (_mind.TryGetMind(user, out var mindId, out _)
            && _jobs.MindTryGetJob(mindId, out var mindJob)
            && mindJob.ShipyardPurchaseRestricted)
        {
            return true;
        }

        if (TryComp<JobTrackingComponent>(user, out var tracking)
            && tracking.Job is { } trackedJob
            && _prototypeManager.TryIndex(trackedJob, out var trackedJobProto)
            && trackedJobProto.ShipyardPurchaseRestricted)
        {
            return true;
        }

        return false;
    }

    private void OnPurchaseMessage(EntityUid shipyardConsoleUid, ShipyardConsoleComponent component, ShipyardConsolePurchaseMessage args)
    {
        if (args.Actor is not { Valid: true } player)
            return;

        if (WgRefuses(shipyardConsoleUid, player, component)) // WOLFGATE(ShipCommand): a commanded ship's shipyards turn the barred away
            return;

        if (component.TargetIdSlot.ContainerSlot?.ContainedEntity is not { Valid: true } targetId)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        TryComp<IdCardComponent>(targetId, out var idCard);
        TryComp<ShipyardVoucherComponent>(targetId, out var voucher);
        if (idCard is null && voucher is null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        if (TryComp<AccessReaderComponent>(shipyardConsoleUid, out var accessReaderComponent) && !_access.IsAllowed(player, shipyardConsoleUid, accessReaderComponent))
        {
            ConsolePopup(player, Loc.GetString("comms-console-permission-denied"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        // Horizon: shipyard purchase restriction is checked against the job of the pawn using the console, not the ID card.
        if (IsShipyardPurchaseRestricted(player))
        {
            ConsolePopup(player, Loc.GetString("comms-console-permission-denied"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        if (component.ParkingConsole) // Lua
        {
            HandleParkingPurchase(shipyardConsoleUid, component, player, targetId);
            return;
        }

        if (HasComp<ShuttleDeedComponent>(targetId))
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-already-deeded"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        if (!_prototypeManager.TryIndex(args.Vessel, out var vessel))
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-invalid-vessel", ("vessel", args.Vessel)));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        ShuttleAtmospherePrototype? atmosphere = null;
        if (args.Atmosphere != null && !_prototypeManager.TryIndex(args.Atmosphere, out atmosphere))
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-invalid-atmosphere", ("atmosphere", args.Atmosphere)));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        if (!GetAvailableShuttles(shipyardConsoleUid, targetId: targetId).available.Contains(vessel.ID))
        {
            PlayDenySound(player, shipyardConsoleUid, component);
            _adminLogger.Add(LogType.Action, LogImpact.Medium, $"{ToPrettyString(player):player} tried to purchase a vessel that was never available.");
            return;
        }

        var name = vessel.Name;
        if (vessel.Price <= 0)
            return;

        if (_station.GetOwningStation(shipyardConsoleUid) is not { Valid: true } station)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-invalid-station"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        TryComp<BankAccountComponent>(player, out var bank); // Horizon: bank account may be irrelevant for cash-only consoles
        if (!component.CashOnly && bank == null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-bank"));
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        // Keep track of whether or not a voucher was used.
        // TODO: voucher purchase should be done in a separate function.
        bool voucherUsed = false;
        string? wgRule = null; // WOLFGATE(ShipCommand): the price rule that set what was paid
        var wgPaid = 0; // WOLFGATE(ShipCommand): what was paid
        if (voucher is not null)
        {
            if (voucher!.RedemptionsLeft <= 0)
            {
                ConsolePopup(player, Loc.GetString("shipyard-console-no-voucher-redemptions"));
                PlayDenySound(player, shipyardConsoleUid, component);
                if (voucher!.DestroyOnEmpty)
                {
                    QueueDel(targetId);
                }
                return;
            }
            else if (voucher!.ConsoleType != (ShipyardConsoleUiKey)args.UiKey)
            {
                ConsolePopup(player, Loc.GetString("shipyard-console-invalid-voucher-type"));
                PlayDenySound(player, shipyardConsoleUid, component);
                return;
            }
            voucher.RedemptionsLeft--;
            voucherUsed = true;
        }
        else
        {
            // Horizon start
            var price = vessel.Price;

            foreach (var item in vessel.CostModifiers)
                item.Modify(player, shipyardConsoleUid, ref price, _entityManager);

            if (TryComp<ActorComponent>(player, out var priceActorComp) && priceActorComp.PlayerSession != null)
            {
                var discountPercent = _sponsorManager.GetDiscountPercent(priceActorComp.PlayerSession.Name);
                if (discountPercent > 0)
                    price = (int)(price * (1 - discountPercent / 100f));
            }

            price = WgQuote(shipyardConsoleUid, player, price, out wgRule); // WOLFGATE(ShipCommand): a commanded ship's price rules

            if (!TryPayForVessel(shipyardConsoleUid, component, player, price, out var payError))
            {
                ConsolePopup(player, Loc.GetString(payError, ("cost", price)));
                PlayDenySound(player, shipyardConsoleUid, component);
                return;
            }
            wgPaid = price; // WOLFGATE(ShipCommand)
            // Horizon end
        }

        // Horizon
        if (!TryPurchaseShuttleToDock(shipyardConsoleUid, station, vessel.ShuttlePath, out var shuttleUidOut)) // Lua: dock to the port selected on the console radar, if any
        {
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        var shuttleUid = shuttleUidOut.Value;
        if (!TryComp<ShuttleComponent>(shuttleUid, out var shuttle))
        {
            PlayDenySound(player, shipyardConsoleUid, component);
            return;
        }

        // WOLFGATE(ShipRepair): raised on a bought ship, so its repair state is saved as sold
        var wgBoughtEv = new Content.Server._NF.Shipyard.ShipBoughtEvent();
        RaiseLocalEvent(shuttleUid, wgBoughtEv);
        AddShipAccessToEntities(shuttleUid); // WOLFGATE(ShipAccess): Mono's deed readers on the doors and lockers
        EntityUid? shuttleStation = null;
        // setting up any stations if we have a matching game map prototype to allow late joins directly onto the vessel
        if (_prototypeManager.TryIndex<GameMapPrototype>(vessel.ID, out var stationProto))
        {
            List<EntityUid> gridUids = new()
            {
                shuttleUid
            };
            shuttleStation = _station.InitializeNewStation(stationProto.Stations[vessel.ID], gridUids);
            name = Name(shuttleStation.Value);

            var vesselInfo = EnsureComp<ExtraShuttleInformationComponent>(shuttleStation.Value);
            vesselInfo.Vessel = vessel.ID;
        }

        if (TryComp<AccessComponent>(targetId, out var newCap))
        {
            var newAccess = newCap.Tags.ToList();
            newAccess.AddRange(component.NewAccessLevels);
            _accessSystem.TrySetTags(targetId, newAccess, newCap);
        }

        var deedID = EnsureComp<ShuttleDeedComponent>(targetId);

        var shuttleOwner = Name(player).Trim();
        AssignShuttleDeedProperties((targetId, deedID), shuttleUid, name, shuttleOwner, voucherUsed);
        deedID.DeedHolder = targetId; // WOLFGATE(Shipyard): Mono's deed holder, read by deed handover and used-ship sales
        EntityManager.System<Content.Server._WG.Companies.WGCompanySystem>().MarkBoughtShip(shuttleUid, targetId); // WOLFGATE(Companies): a member's ship flies under their company

        var deedShuttle = EnsureComp<ShuttleDeedComponent>(shuttleUid);
        AssignShuttleDeedProperties((shuttleUid, deedShuttle), shuttleUid, name, shuttleOwner, voucherUsed);
        if (voucherUsed) // WOLFGATE(Shipyard): the voucher the ship was bought with
            deedShuttle.PurchaseVoucherUid = targetId.ToString();

        if (!voucherUsed && component.NewJobTitle != null && !HasComp<PreventShipyardTitleOverwriteComponent>(args.Actor))
        {
            _idSystem.TryChangeJobTitle(targetId, Loc.GetString(component.NewJobTitle), idCard, player);
        }

        // The following block of code is entirely to do with trying to sanely handle moving records from station to station.
        // it is ass.
        // This probably shouldnt be messed with further until station records themselves become more robust
        // and not entirely dependent upon linking ID card entity to station records key lookups
        // its just bad

        var stationList = EntityQueryEnumerator<StationRecordsComponent>();

        if (TryComp<StationRecordKeyStorageComponent>(targetId, out var keyStorage)
            && shuttleStation != null
            && keyStorage.Key != null)
        {
            bool recSuccess = false;
            while (stationList.MoveNext(out var stationUid, out var stationRecComp))
            {
                if (!_records.TryGetRecord<GeneralStationRecord>(keyStorage.Key.Value, out var record))
                    continue;

                //_records.RemoveRecord(keyStorage.Key.Value);
                _records.AddRecordEntry(shuttleStation.Value, record);
                recSuccess = true;
                break;
            }

            if (!recSuccess
                && _mind.TryGetMind(player, out var mindUid, out var mindComp)
                && mindComp.UserId != null
                && _prefManager.GetPreferences(mindComp.UserId.Value).SelectedCharacter is HumanoidCharacterProfile profile)
            {
                TryComp<FingerprintComponent>(player, out var fingerprintComponent);
                TryComp<DnaComponent>(player, out var dnaComponent);
                TryComp<StationRecordsComponent>(shuttleStation, out var stationRec);
                _records.CreateGeneralRecord(shuttleStation.Value, targetId, profile.Name, profile.Age, profile.Species, profile.Gender, $"Captain", fingerprintComponent!.Fingerprint, dnaComponent!.DNA, profile, stationRec!);
            }
        }
        // WOLFGATE(Shipyard) START: a buying card with no crew record (an agent ID) gets one, so ship doors can be keyed to it
        else if (shuttleStation != null && CompOrNull<StationRecordKeyStorageComponent>(targetId) is { Key: null })
            WGCreateBuyerRecord(shuttleStation.Value, targetId, player);
        // WOLFGATE END
        _records.Synchronize(shuttleStation!.Value);
        _records.Synchronize(station);

        EntityManager.AddComponents(shuttleUid, vessel.AddComponents);

        // Ensure cleanup on ship sale
        EnsureComp<LinkedLifecycleGridParentComponent>(shuttleUid);

        // Horizon start
        // Register ship ownership for auto-deletion when owner is offline too long
        // We need to get the player's session from their entity
        if (_shipOwnership != null && TryComp<ActorComponent>(player, out var actorComp) && actorComp.PlayerSession != null)
        {
            _shipOwnership.RegisterShipOwnership(shuttleUid, actorComp.PlayerSession);
        }
        // Horizon end

        var sellValue = 0;
        if (!voucherUsed)
        {
            // Get the price of the ship
            if (TryComp<ShuttleDeedComponent>(targetId, out var deed))
                sellValue = _wgShipServices.ResaleValue((EntityUid)(deed?.ShuttleUid!), (int)_pricing.AppraiseGrid((EntityUid)(deed?.ShuttleUid!), LacksPreserveOnSaleComp)); // WOLFGATE(ShipCommand): a bargain resells less its discount

            // Adjust for taxes
            sellValue = CalculateShipResaleValue((shipyardConsoleUid, component), sellValue);
        }

        SendPurchaseMessage(shipyardConsoleUid, player, name, component.ShipyardChannel, secret: false);
        if (component.SecretShipyardChannel is { } secretChannel)
            SendPurchaseMessage(shipyardConsoleUid, player, name, secretChannel, secret: true);

        PlayConfirmSound(player, shipyardConsoleUid, component);
        var atmosphereLog = atmosphere != null ? $" with atmosphere {atmosphere.ID}" : "";
        if (voucherUsed)
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} used {ToPrettyString(targetId)} to purchase shuttle {ToPrettyString(shuttleUid)}{atmosphereLog} with a voucher via {ToPrettyString(shipyardConsoleUid)}");
        else
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} used {ToPrettyString(targetId)} to purchase shuttle {ToPrettyString(shuttleUid)}{atmosphereLog} for {vessel.Price} credits via {ToPrettyString(shipyardConsoleUid)}");

        // Adding the record to the shuttle records system makes them eligible to be copied.
        // Can be set on the component of the shipyard.
        if (component.CanTransferDeed)
        {
            _shuttleRecordsSystem.AddRecord(
                new ShuttleRecord(
                    name: deedShuttle.ShuttleName ?? "",
                    suffix: deedShuttle.ShuttleNameSuffix ?? "",
                    ownerName: shuttleOwner,
                    entityUid: EntityManager.GetNetEntity(shuttleUid),
                    purchasedWithVoucher: voucherUsed,
                    purchasePrice: (uint)vessel.Price,
                    vesselPrototypeId: vessel.ID
                )
            );
        }

        // WOLFGATE(ShipAccess): the vessel it was bought as, which traders and used-ship sales read
        EnsureComp<Content.Shared._Mono.Ships.Components.VesselComponent>(shuttleUid).VesselId = vessel.ID;
        // WOLFGATE(Shipyard): Mono's vessel tags on the hull
        if (vessel.Tags.Count > 0)
        {
            EnsureComp<Content.Shared.Tag.TagComponent>(shuttleUid);
            _tagSystem.TryAddTags(shuttleUid, vessel.Tags);
        }
        if (!voucherUsed) // WOLFGATE(ShipCommand): a shipyard's share of the service log, and the bargain mark
            WgRecordPurchase(shipyardConsoleUid, player, shuttleUid, vessel.ID, vessel.Price, wgPaid, wgRule);
        // WOLFGATE(ShipAccess): raised once a purchase is done, for ship access, traders and card owners
        RaiseLocalEvent(new Content.Shared._Mono.Shipyard.ShipyardShuttlePurchaseEvent(shuttleUid, player));

        RefreshState(shipyardConsoleUid, bank?.Balance ?? 0, true, name, sellValue, targetId, (ShipyardConsoleUiKey)args.UiKey, voucherUsed);
    }

    private void TryParseShuttleName(ShuttleDeedComponent deed, string name)
    {
        // The logic behind this is: if a name part fits the requirements, it is the required part. Otherwise it's the name.
        // This may cause problems but ONLY when renaming a ship. It will still display properly regardless of this.
        var nameParts = name.Split(' ');

        var hasSuffix = nameParts.Length > 1 && nameParts.Last().Length < ShuttleDeedComponent.MaxSuffixLength && nameParts.Last().Contains('-');
        deed.ShuttleNameSuffix = hasSuffix ? nameParts.Last() : null;
        deed.ShuttleName = String.Join(" ", nameParts.SkipLast(hasSuffix ? 1 : 0));
    }

    public void OnSellMessage(EntityUid uid, ShipyardConsoleComponent component, ShipyardConsoleSellMessage args)
    {

        if (args.Actor is not { Valid: true } player)
            return;

        // WOLFGATE(Traders) START: a trader hosting this console may refuse to buy ships back.
        var attemptEv = new Content.Server._WG.Shipyard.ShipyardConsoleActionAttemptEvent(player, Content.Server._WG.Shipyard.ShipyardConsoleAction.Sell);
        RaiseLocalEvent(uid, ref attemptEv);
        if (attemptEv.Cancelled)
            return;
        // WOLFGATE END

        if (WgRefuses(uid, player, component)) // WOLFGATE(ShipCommand): a commanded ship's shipyards turn the barred away
            return;

        if (component.TargetIdSlot.ContainerSlot?.ContainedEntity is not { Valid: true } targetId)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, uid, component);
            return;
        }

        TryComp<IdCardComponent>(targetId, out var idCard);
        TryComp<ShipyardVoucherComponent>(targetId, out var voucher);
        if (idCard is null && voucher is null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (component.ParkingConsole) // Lua
        {
            HandleParkingSell(uid, component, player, targetId);
            return;
        }

        if (!TryComp<ShuttleDeedComponent>(targetId, out var deed) || deed.ShuttleUid is not { Valid: true } shuttleUid)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-deed"));
            PlayDenySound(player, uid, component);
            return;
        }

        bool voucherUsed = deed.PurchasedWithVoucher;

        TryComp<BankAccountComponent>(player, out var bank); // Horizon: bank account may be irrelevant for cash-only consoles
        if (!component.CashOnly && bank == null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-bank"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (_station.GetOwningStation(uid) is not { Valid: true } stationUid)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-invalid-station"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (_station.GetOwningStation(shuttleUid) is { Valid: true } shuttleStation
            && TryComp<StationRecordKeyStorageComponent>(targetId, out var keyStorage)
            && keyStorage.Key != null
            && keyStorage.Key.Value.OriginStation == shuttleStation
            && _records.TryGetRecord<GeneralStationRecord>(keyStorage.Key.Value, out var record))
        {
            //_records.RemoveRecord(keyStorage.Key.Value);
            _records.AddRecordEntry(stationUid, record);
            _records.Synchronize(stationUid);
        }

        var shuttleName = ToPrettyString(shuttleUid); // Grab the name before it gets 1984'd
        var shuttleNetEntity = _entityManager.GetNetEntity(shuttleUid); // same with the netEntity for shuttle records

        // Check for shipyard blacklisting components
        var disableSaleQuery = GetEntityQuery<ShipyardSellConditionComponent>();
        var xformQuery = GetEntityQuery<TransformComponent>();
        var disableSaleMsg = FindDisableShipyardSaleObjects(shuttleUid, (ShipyardConsoleUiKey)args.UiKey, disableSaleQuery, xformQuery);
        if (disableSaleMsg != null)
        {
            ConsolePopup(player, Loc.GetString(disableSaleMsg));
            PlayDenySound(player, uid, component);
            return;
        }

        var wgSoldStation = _station.GetOwningStation(shuttleUid); // WOLFGATE(Shipyard): read before the sale takes the ship apart
        var saleResult = TrySellShuttle(stationUid, shuttleUid, uid, out var bill);
        if (saleResult.Error != ShipyardSaleError.Success)
        {
            switch (saleResult.Error)
            {
                case ShipyardSaleError.Undocked:
                    ConsolePopup(player, Loc.GetString("shipyard-console-sale-not-docked"));
                    break;
                case ShipyardSaleError.OrganicsAboard:
                    ConsolePopup(player, Loc.GetString("shipyard-console-sale-organic-aboard", ("name", saleResult.OrganicName ?? "Somebody")));
                    break;
                case ShipyardSaleError.InvalidShip:
                    ConsolePopup(player, Loc.GetString("shipyard-console-sale-invalid-ship"));
                    break;
                default:
                    ConsolePopup(player, Loc.GetString("shipyard-console-sale-unknown-reason", ("reason", saleResult.Error.ToString())));
                    break;
            }
            PlayDenySound(player, uid, component);
            return;
        }

        // Update shuttle records
        _shuttleRecordsSystem.TrySetSaleTime(shuttleNetEntity);

        RemComp<ShuttleDeedComponent>(targetId);
        WGReleaseSoldShipKey(targetId, wgSoldStation); // WOLFGATE(Shipyard): a card keyed to the sold ship's records goes back to having none

        if (!voucherUsed)
        {
            if (!component.IgnoreBaseSaleRate)
                bill = (int)(bill * SaleRateOf(component));

            int originalBill = bill;
            foreach (var (account, taxCoeff) in component.TaxAccounts)
            {
                var tax = CalculateSalesTax(originalBill, taxCoeff);
                _bank.TrySectorDeposit(account, tax, LedgerEntryType.BlackMarketShipyardTax);
                bill -= tax;
            }
            bill = int.Max(0, bill);

            // Horizon: cash-only consoles have no bank account to deposit into, so drop the payout
            // as physical currency next to the console instead.
            // WOLFGATE(Traders) START: a trader hosting this console pays the cash out on its counter
            var payoutEv = new Content.Server._WG.Shipyard.ShipyardCashPayoutEvent(player, bill);
            RaiseLocalEvent(uid, ref payoutEv);
            if (!payoutEv.Handled)
            {
            // WOLFGATE END
            if (component.CashOnly)
            {
                if (bill > 0 && component.CurrencyStackType != null)
                    _stack.Spawn(bill, new ProtoId<StackPrototype>(component.CurrencyStackType), Transform(uid).Coordinates);
            }
            // Mono: an Ironman can't reach their account, so the ship is paid for in cash
            else if (HasComp<Content.Shared._Mono.Traits.Physical.IronmanComponent>(player))
            {
                if (bill > 0)
                    _stack.Spawn(bill, new ProtoId<StackPrototype>("Credit"), Transform(uid).Coordinates);
            }
            else
            {
                _bank.TryBankDeposit(player, bill);
            }
            } // WOLFGATE(Traders)

            PlayConfirmSound(player, uid, component);
        }

        var name = GetFullName(deed);
        SendSellMessage(uid, deed.ShuttleOwner!, name, component.ShipyardChannel, player, secret: false);
        if (component.SecretShipyardChannel is { } secretChannel)
            SendSellMessage(uid, deed.ShuttleOwner!, name, secretChannel, player, secret: true);

        EntityUid? refreshId = targetId;

        if (voucherUsed)
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} used {ToPrettyString(targetId)} to sell {shuttleName} (purchased with voucher) via {ToPrettyString(uid)}");
        else
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} used {ToPrettyString(targetId)} to sell {shuttleName} for {bill} credits via {ToPrettyString(uid)}");

        // No uses on the voucher left, destroy it.
        if (voucher != null
            && voucher!.RedemptionsLeft <= 0
            && voucher!.DestroyOnEmpty)
        {
            QueueDel(targetId);
            refreshId = null;
        }

        RefreshState(uid, bank?.Balance ?? 0, true, null, 0, refreshId, (ShipyardConsoleUiKey)args.UiKey, voucherUsed);
    }

    private void OnConsoleUIOpened(EntityUid uid, ShipyardConsoleComponent component, BoundUIOpenedEvent args)
    {
        if (!component.Initialized)
            return;

        // kind of cursed. We need to update the UI when an Id is entered, but the UI needs to know the player characters bank account.
        // WOLFGATE(Traders) START: a trader hosting this console has no ActivatableUI, so check the key that was opened.
        // if (!TryComp<ActivatableUIComponent>(uid, out var uiComp) || uiComp.Key == null)
        if (args.UiKey is not ShipyardConsoleUiKey)
            return;
        // WOLFGATE END

        if (args.Actor is not { Valid: true } player)
            return;

        //      mayhaps re-enable this later for HoS/SA
        //        var station = _station.GetOwningStation(uid);

        TryComp<BankAccountComponent>(player, out var bank); // Horizon: bank account may be irrelevant for cash-only consoles
        if (!component.CashOnly && bank == null)
            return;

        var targetId = component.TargetIdSlot.ContainerSlot?.ContainedEntity;

        if (TryComp<ShuttleDeedComponent>(targetId, out var deed))
        {
            if (Deleted(deed!.ShuttleUid))
            {
                RemComp<ShuttleDeedComponent>(targetId!.Value);
                return;
            }
        }

        var voucherUsed = HasComp<ShipyardVoucherComponent>(targetId);

        if (component.ParkingConsole)
        {
            RefreshParkingState(uid, deed != null ? GetFullName(deed) : null, targetId);
            return;
        }

        int sellValue = 0;
        if (deed?.ShuttleUid != null)
        {
            sellValue = _wgShipServices.ResaleValue((EntityUid)(deed?.ShuttleUid!), (int)_pricing.AppraiseGrid((EntityUid)(deed?.ShuttleUid!), LacksPreserveOnSaleComp)); // WOLFGATE(ShipCommand): a bargain resells less its discount
            sellValue = CalculateShipResaleValue((uid, component), sellValue);
        }

        var fullName = deed != null ? GetFullName(deed) : null;
        RefreshState(uid, bank?.Balance ?? 0, true, fullName, sellValue, targetId, (ShipyardConsoleUiKey)args.UiKey, voucherUsed);
    }

    private void ConsolePopup(EntityUid uid, string text)
    {
        LastConsolePopup = text; // WOLFGATE(Traders): hosting traders read back why a sale was refused
        _popup.PopupEntity(text, uid);
    }

    private void SendPurchaseMessage(EntityUid uid, EntityUid player, string name, string shipyardChannel, bool secret)
    {
        var channel = _prototypeManager.Index<RadioChannelPrototype>(shipyardChannel);

        if (secret)
        {
            _radio.SendRadioMessage(uid, Loc.GetString("shipyard-console-docking-secret"), channel, uid);
            _chat.TrySendInGameICMessage(uid, Loc.GetString("shipyard-console-docking-secret"), InGameICChatType.Speak, true);
        }
        else
        {
            _radio.SendRadioMessage(uid, Loc.GetString("shipyard-console-docking", ("owner", player), ("vessel", name)), channel, uid);
            _chat.TrySendInGameICMessage(uid, Loc.GetString("shipyard-console-docking", ("owner", player!), ("vessel", name)), InGameICChatType.Speak, true);
        }
    }

    private void SendSellMessage(EntityUid uid, string? player, string name, string shipyardChannel, EntityUid seller, bool secret)
    {
        var channel = _prototypeManager.Index<RadioChannelPrototype>(shipyardChannel);

        if (secret)
        {
            _radio.SendRadioMessage(uid, Loc.GetString("shipyard-console-leaving-secret"), channel, uid);
            _chat.TrySendInGameICMessage(uid, Loc.GetString("shipyard-console-leaving-secret"), InGameICChatType.Speak, true);
        }
        else
        {
            _radio.SendRadioMessage(uid, Loc.GetString("shipyard-console-leaving", ("owner", player!), ("vessel", name!), ("player", seller)), channel, uid);
            _chat.TrySendInGameICMessage(uid, Loc.GetString("shipyard-console-leaving", ("owner", player!), ("vessel", name!), ("player", seller)), InGameICChatType.Speak, true);
        }
    }

    // Horizon: cash payment
    /// <summary>
    /// Returns the amount of currency currently sitting in the console's cash slot, along with
    /// the stack entity holding it (if any).
    /// </summary>
    private int GetCashSlotBalance(EntityUid uid, ShipyardConsoleComponent component, out Entity<StackComponent>? cashEntity)
    {
        cashEntity = null;

        if (component.CashSlotName == null
            || component.CurrencyStackType == null
            || !_itemSlots.TryGetSlot(uid, component.CashSlotName, out var cashSlot)
            || !TryComp<StackComponent>(cashSlot.ContainerSlot?.ContainedEntity, out var stack)
            || stack.StackTypeId != component.CurrencyStackType)
            return 0;

        cashEntity = (cashSlot.ContainerSlot!.ContainedEntity!.Value, stack);
        return stack.Count;
    }

    /// <summary>
    /// Attempts to pay the given price using the console's cash slot first, then (unless the console
    /// is cash-only) the buyer's bank account for the remainder. Mirrors VendingMachineSystem.AuthorizedVend.
    /// </summary>
    private bool TryPayForVessel(EntityUid uid, ShipyardConsoleComponent component, EntityUid player, int price, out LocId error)
    {
        error = "shipyard-console-no-cash";

        // WOLFGATE(Traders): a hosting trader's counter stands in for the cash slot
        if (WGTryPayHosted(uid, component, player, price, out var hostedPaid, out error))
            return hostedPaid;

        var cashSlotBalance = GetCashSlotBalance(uid, component, out var cashEntity);

        if (component.CashOnly)
        {
            // Cash-only consoles ignore the bank account entirely and require full payment from the cash slot.
            if (cashSlotBalance < price)
            {
                error = cashEntity == null ? "shipyard-console-no-cash" : "shipyard-console-insufficient-cash";
                return false;
            }

            _stack.SetCount(cashEntity!.Value.Owner, cashSlotBalance - price, cashEntity.Value.Comp);
            component.CashSlotBalance = cashSlotBalance - price;
            Dirty(uid, component);
            return true;
        }

        var bankBalance = 0;
        if (TryComp<BankAccountComponent>(player, out var bank))
            bankBalance = bank.Balance;

        if (price > bankBalance + cashSlotBalance)
        {
            error = "cargo-console-insufficient-funds";
            return false;
        }

        if (cashEntity != null)
        {
            var newCashSlotBalance = Math.Max(cashSlotBalance - price, 0);
            _stack.SetCount(cashEntity.Value.Owner, newCashSlotBalance, cashEntity.Value.Comp);
            component.CashSlotBalance = newCashSlotBalance;
            Dirty(uid, component);
        }

        if (price > cashSlotBalance && !_bank.TryBankWithdraw(player, price - cashSlotBalance))
        {
            error = "cargo-console-insufficient-funds";
            return false;
        }

        return true;
    }
    // End Horizon: cash payment

    private void PlayDenySound(EntityUid playerUid, EntityUid consoleUid, ShipyardConsoleComponent component)
    {
        if (_timing.CurTime >= component.NextDenySoundTime)
        {
            component.NextDenySoundTime = _timing.CurTime + component.DenySoundDelay;
            _audio.PlayPvs(_audio.ResolveSound(component.ErrorSound), consoleUid);
        }
    }

    private void PlayConfirmSound(EntityUid playerUid, EntityUid consoleUid, ShipyardConsoleComponent component)
    {
        _audio.PlayEntity(component.ConfirmSound, playerUid, consoleUid);
    }

    private void OnItemSlotChanged(EntityUid uid, ShipyardConsoleComponent component, ContainerModifiedMessage args)
    {
        if (!component.Initialized)
            return;

        // Horizon: also react to cash slot changes so the displayed cash balance stays current
        if (component.CashSlotName != null && args.Container.ID == component.CashSlotName)
        {
            if (component.CurrencyStackType != null
                && _itemSlots.TryGetSlot(uid, component.CashSlotName, out var cashSlot)
                && TryComp<StackComponent>(cashSlot.ContainerSlot?.ContainedEntity, out var stack)
                && stack.StackTypeId == component.CurrencyStackType)
            {
                component.CashSlotBalance = stack.Count;
            }
            else
            {
                component.CashSlotBalance = 0;
            }
            Dirty(uid, component);
        }

        if (args.Container.ID != component.TargetIdSlot.ID
            && (component.CashSlotName == null || args.Container.ID != component.CashSlotName))
            return;

        // kind of cursed. We need to update the UI when an Id is entered, but the UI needs to know the player characters bank account.
        // WOLFGATE(Traders) START: a trader hosting this console has no ActivatableUI, so fall back to whichever shipyard key is open on it.
        // if (!TryComp<ActivatableUIComponent>(uid, out var uiComp) || uiComp.Key == null)
        Enum? key = TryComp<ActivatableUIComponent>(uid, out var uiComp) ? uiComp.Key : null;
        key ??= GetOpenShipyardKey(uid);
        if (key == null)
            return;
        // WOLFGATE END

        var uiUsers = _ui.GetActors(uid, key); // WOLFGATE(Traders)

        foreach (var user in uiUsers)
        {
            if (user is not { Valid: true } player)
                continue;

            TryComp<BankAccountComponent>(player, out var bank); // Horizon: bank account may be irrelevant for cash-only consoles
            if (!component.CashOnly && bank == null)
                continue;

            var targetId = component.TargetIdSlot.ContainerSlot?.ContainedEntity;

            if (TryComp<ShuttleDeedComponent>(targetId, out var deed))
            {
                if (Deleted(deed!.ShuttleUid))
                {
                    RemComp<ShuttleDeedComponent>(targetId!.Value);
                    continue;
                }
            }

            var voucherUsed = HasComp<ShipyardVoucherComponent>(targetId);

            if (component.ParkingConsole)
            {
                RefreshParkingState(uid, deed != null ? GetFullName(deed) : null, targetId);
                continue;
            }

            int sellValue = 0;
            if (deed?.ShuttleUid != null)
            {
                sellValue = _wgShipServices.ResaleValue(deed.ShuttleUid.Value, (int)_pricing.AppraiseGrid(deed.ShuttleUid.Value, LacksPreserveOnSaleComp)); // WOLFGATE(ShipCommand): a bargain resells less its discount
                sellValue = CalculateShipResaleValue((uid, component), sellValue);
            }

            var fullName = deed != null ? GetFullName(deed) : null;
            RefreshState(uid,
                bank?.Balance ?? 0,
                true,
                fullName,
                sellValue,
                targetId,
                (ShipyardConsoleUiKey)key, // WOLFGATE(Traders)
                voucherUsed);

        }

        // Horizon start
        component.CurIdCard = GetNetEntity(component.TargetIdSlot.ContainerSlot?.ContainedEntity);
        Dirty(uid, component);
        // Horizon end
    }

    /// <summary>
    /// Looks for a living, sapient being aboard a particular entity.
    /// </summary>
    /// <param name="uid">The entity to search (e.g. a shuttle, a station)</param>
    /// <param name="mobQuery">A query to get the MobState from an entity</param>
    /// <param name="xformQuery">A query to get the transform component of an entity</param>
    /// <returns>The name of the sapient being if one was found, null otherwise.</returns>
    public string? FoundOrganics(EntityUid uid, EntityQuery<MobStateComponent> mobQuery, EntityQuery<TransformComponent> xformQuery)
    {
        var xform = xformQuery.GetComponent(uid);
        var childEnumerator = xform.ChildEnumerator;

        while (childEnumerator.MoveNext(out var child))
        {
            // Ghosts don't stop a ship sale.
            if (HasComp<GhostComponent>(child))
                continue;

            // WOLFGATE(CoreUpload): a living body whose mind is in an AI core is someone's, though nobody is in it
            if (HasComp<Content.Server._WG.CoreUpload.WGEmptyBodyComponent>(child) && mobQuery.TryGetComponent(child, out var wgEmpty) && wgEmpty.CurrentState != Content.Shared.Mobs.MobState.Dead)
                return Name(child);

            // Check if we have a player entity that's either still around or alive and may come back
            if (_mind.TryGetMind(child, out _, out var mindComp)
                && (mindComp.UserId != null && _player.ValidSessionId(mindComp.UserId.Value)
                || !_mind.IsCharacterDeadPhysically(mindComp)))
            {
                return Name(child);
            }
            else
            {
                var charName = FoundOrganics(child, mobQuery, xformQuery);
                if (charName != null)
                    return charName;

                // WOLFGATE(Vehicles) START: people inside a parked vehicle stand on its interior map, not under the hull.
                var interiorSearch = new Content.Server._WG.Vehicles.Safety.ShipyardOrganicsSearchEvent();
                RaiseLocalEvent(child, ref interiorSearch);
                if (interiorSearch.Name != null)
                    return interiorSearch.Name;
                // WOLFGATE END
            }
        }

        return null;
    }

    /// <summary>
    /// Looks for any entities marked as preventing sale on a shuttle
    /// </summary>
    /// <param name="shuttle">The entity to search (e.g. a shuttle, a station)</param>
    /// <param name="key">The UI key of the current shipyard console. Used to see if the shipyard should ignore this check</param>
    /// <param name="disableSaleQuery">A query to get any marked objects from an entity</param>
    /// <param name="xformQuery">A query to get the transform component of an entity</param>
    /// <returns>The reason that a shuttle should be blocked from sale, null otherwise.</returns>
    public string? FindDisableShipyardSaleObjects(EntityUid shuttle, ShipyardConsoleUiKey key, EntityQuery<ShipyardSellConditionComponent> disableSaleQuery, EntityQuery<TransformComponent> xformQuery)
    {
        var xform = xformQuery.GetComponent(shuttle);
        var childEnumerator = xform.ChildEnumerator;

        while (childEnumerator.MoveNext(out var child))
        {
            if (disableSaleQuery.TryGetComponent(child, out var disableSale)
                && disableSale.BlockSale is true
                && !disableSale.AllowedShipyardTypes.Contains(key))
            {
                return disableSale.Reason ?? "shipyard-console-fallback-prevent-sale";
            }
        }

        return null;
    }

    private struct IDShipAccesses
    {
        public IReadOnlyCollection<ProtoId<AccessLevelPrototype>> Tags;
        public IReadOnlyCollection<ProtoId<AccessGroupPrototype>> Groups;
    }

    /// <summary>
    ///   Returns all shuttle prototype IDs the given shipyard console can offer.
    /// </summary>
    public (List<string> available, List<string> unavailable) GetAvailableShuttles(EntityUid uid, ShipyardConsoleUiKey? key = null,
        ShipyardListingComponent? listing = null, EntityUid? targetId = null)
    {
        var available = new List<string>();
        var unavailable = new List<string>();

        if (TryGetAvailableParkingShuttles(uid, targetId, out available, out unavailable)) // Lua
            return (available, unavailable);

        if (key == null && TryComp<UserInterfaceComponent>(uid, out var ui))
        {
            // Try to find a ui key that is an instance of the shipyard console ui key
            foreach (var (k, v) in ui.Actors)
            {
                if (k is ShipyardConsoleUiKey shipyardKey)
                {
                    key = shipyardKey;
                    break;
                }
            }
        }

        // No listing provided, try to get the current one from the console being used as a default.
        if (listing is null)
            TryComp(uid, out listing);

        // Construct access set from input type (voucher or ID card)
        IDShipAccesses accesses;
        bool initialHasAccess = true;
        if (TryComp<ShipyardVoucherComponent>(targetId, out var voucher))
        {
            if (voucher.ConsoleType == key)
            {
                accesses.Tags = voucher.Access;
                accesses.Groups = voucher.AccessGroups;
            }
            else
            {
                accesses.Tags = new HashSet<ProtoId<AccessLevelPrototype>>();
                accesses.Groups = new HashSet<ProtoId<AccessGroupPrototype>>();
                initialHasAccess = false;
            }
        }
        else if (TryComp<AccessComponent>(targetId, out var accessComponent))
        {
            accesses.Tags = accessComponent.Tags;
            accesses.Groups = accessComponent.Groups;
        }
        else
        {
            accesses.Tags = new HashSet<ProtoId<AccessLevelPrototype>>();
            accesses.Groups = new HashSet<ProtoId<AccessGroupPrototype>>();
        }

        foreach (var vessel in _prototypeManager.EnumeratePrototypes<VesselPrototype>())
        {
            bool hasAccess = initialHasAccess;
            // If the vessel needs access to be bought, check the user's access.
            if (!string.IsNullOrEmpty(vessel.Access))
            {
                hasAccess = false;
                // Check tags
                if (accesses.Tags.Contains(vessel.Access))
                    hasAccess = true;

                // Check each group if we haven't found access already.
                if (!hasAccess)
                {
                    foreach (var groupId in accesses.Groups)
                    {
                        var groupProto = _prototypeManager.Index(groupId);
                        if (groupProto?.Tags.Contains(vessel.Access) ?? false)
                        {
                            hasAccess = true;
                            break;
                        }
                    }
                }
            }

            // Check that the listing contains the shuttle or that the shuttle is in the group that the console is looking for
            if (listing?.Shuttles.Contains(vessel.ID) ?? false ||
                key != null && key != ShipyardConsoleUiKey.Custom &&
                vessel.Group == key)
            {
                if (hasAccess)
                    available.Add(vessel.ID);
                else
                    unavailable.Add(vessel.ID);
            }
        }

        return (available, unavailable);
    }

    private List<ProtoId<ShuttleAtmospherePrototype>>? GetAvailableAtmospheres()
    {
        if (!_configManager.GetCVar(NFCCVars.ShipyardCustomAtmos))
            return null;
        return _prototypeManager.EnumeratePrototypes<ShuttleAtmospherePrototype>()
            .Select(proto => new ProtoId<ShuttleAtmospherePrototype>(proto.ID))
            .ToList();
    }

    private void RefreshState(EntityUid uid, int balance, bool access, string? shipDeed, int shipSellValue, EntityUid? targetId, ShipyardConsoleUiKey uiKey, bool freeListings)
    {
        // Horizon: cash payment
        var cashOnly = false;
        var hasCashSlot = false;
        var cashSlotBalance = 0;
        var isCashPresent = false;
        if (TryComp<ShipyardConsoleComponent>(uid, out var consoleComp))
        {
            cashOnly = consoleComp.CashOnly;
            hasCashSlot = consoleComp.CashSlotName != null;
            cashSlotBalance = consoleComp.CashSlotBalance;
            isCashPresent = consoleComp.CashSlotName != null
                && _itemSlots.TryGetSlot(uid, consoleComp.CashSlotName, out var cashSlot)
                && cashSlot.HasItem;
        }

        // WOLFGATE(Traders): a hosting trader's counter is the cash slot
        if (WGTryGetHostedCash(uid, null, out var hostedCash))
        {
            hasCashSlot = true;
            cashSlotBalance = hostedCash;
            isCashPresent = hostedCash > 0;
        }

        var newState = new ShipyardConsoleInterfaceState(
            balance,
            access,
            shipDeed,
            shipSellValue,
            targetId.HasValue,
            ((byte)uiKey),
            GetAvailableShuttles(uid, uiKey, targetId: targetId),
            uiKey.ToString(),
            freeListings,
            CalculateSellRate(uid),
            // Horizon
            cashOnly,
            hasCashSlot,
            cashSlotBalance,
            isCashPresent,
            atmosPrototypes: GetAvailableAtmospheres());
        newState.PriceMultiplier = WgPriceMultiplier(uid, uiKey); // WOLFGATE(ShipCommand): shows what a commanded ship's rules charge

        BoundUserInterfaceState state = newState; // Lua
        ExtendUiStateLua(uid, ref state); // Lua
        _ui.SetUiState(uid, uiKey, state);
    }

    // Lua: allow extensions to shipyard UI state without modifying NF state type.
    partial void ExtendUiStateLua(EntityUid uid, ref BoundUserInterfaceState state); // Lua

    #region Deed Assignment
    void AssignShuttleDeedProperties(Entity<ShuttleDeedComponent> deed, EntityUid? shuttleUid, string? shuttleName, string? shuttleOwner, bool purchasedWithVoucher)
    {
        deed.Comp.ShuttleUid = shuttleUid;
        TryParseShuttleName(deed.Comp, shuttleName!);
        deed.Comp.ShuttleOwner = shuttleOwner;
        deed.Comp.PurchasedWithVoucher = purchasedWithVoucher;
        Dirty(deed);
    }

    public void RegisterShuttleDeed(EntityUid targetId, EntityUid shuttleUid, string shuttleName, string shuttleOwner)
    {
        // TrySellShuttle requires ShipyardMap to exist; normally set up on first purchase, which this path skips.
        SetupShipyardIfNeeded();

        EnsureComp<ShuttleComponent>(shuttleUid);

        var deedID = EnsureComp<ShuttleDeedComponent>(targetId);
        AssignShuttleDeedProperties((targetId, deedID), shuttleUid, shuttleName, shuttleOwner, purchasedWithVoucher: false);

        var deedShuttle = EnsureComp<ShuttleDeedComponent>(shuttleUid);
        AssignShuttleDeedProperties((shuttleUid, deedShuttle), shuttleUid, shuttleName, shuttleOwner, purchasedWithVoucher: false);

        EnsureComp<LinkedLifecycleGridParentComponent>(shuttleUid);
    }

    private void OnInitDeedSpawner(EntityUid uid, StationDeedSpawnerComponent component, MapInitEvent args)
    {
        if (!HasComp<IdCardComponent>(uid)) // Test if the deed on an ID
            return;

        var xform = Transform(uid); // Get the grid the card is on
        if (xform.GridUid == null)
            return;

        if (!TryComp<ShuttleDeedComponent>(xform.GridUid.Value, out var shuttleDeed) || !TryComp<ShuttleComponent>(xform.GridUid.Value, out var shuttle) || !HasComp<TransformComponent>(xform.GridUid.Value) || shuttle == null || ShipyardMap == null)
            return;

        var output = DeedRegex.Replace($"{shuttleDeed.ShuttleOwner}", ""); // Removes content inside parentheses along with parentheses and a preceding space
        _idSystem.TryChangeFullName(uid, output); // Update the card with owner name

        var deedID = EnsureComp<ShuttleDeedComponent>(uid);
        AssignShuttleDeedProperties((uid, deedID), shuttleDeed.ShuttleUid, shuttleDeed.ShuttleName, shuttleDeed.ShuttleOwner, shuttleDeed.PurchasedWithVoucher);
    }
    #endregion

    #region Ship Pricing
    // Calculates the sell rate of a given shipyard console
    private float CalculateSellRate(Entity<ShipyardConsoleComponent?> console)
    {
        if (!Resolve(console, ref console.Comp))
            return 0.0f;

        var taxRate = 0.0f;
        foreach (var taxAccount in console.Comp.TaxAccounts)
        {
            taxRate += taxAccount.Value;
        }
        taxRate = 1.0f - taxRate;  // Return the value minus the taxes

        if (console.Comp.IgnoreBaseSaleRate)
            return taxRate;
        else
            return SaleRateOf(console.Comp) * taxRate;
    }

    /// <summary>StarHorizon: the console's own rate, or the server-wide one.</summary>
    private float SaleRateOf(ShipyardConsoleComponent console)
    {
        return console.SaleRate is { } own ? Math.Clamp(own, 0f, 1f) : _baseSaleRate;
    }

    private int CalculateShipResaleValue(Entity<ShipyardConsoleComponent?> console, int baseAppraisal)
    {
        if (!Resolve(console, ref console.Comp))
            return 0;

        int resaleValue = baseAppraisal;
        if (!console.Comp.IgnoreBaseSaleRate)
            resaleValue = (int)(SaleRateOf(console.Comp) * resaleValue);

        resaleValue -= CalculateTotalSalesTax(console.Comp, resaleValue);
        return resaleValue;
    }

    // Calculates total sales tax over all accounts.
    private int CalculateTotalSalesTax(ShipyardConsoleComponent component, int sellValue)
    {
        int salesTax = 0;
        foreach (var (account, taxCoeff) in component.TaxAccounts)
            salesTax += CalculateSalesTax(sellValue, taxCoeff);
        return salesTax;
    }

    // Calculates sales tax for a particular account.
    private int CalculateSalesTax(int sellValue, float taxRate)
    {
        if (float.IsFinite(taxRate) && taxRate > 0f)
            return (int)(sellValue * taxRate);
        return 0;
    }
    #endregion Ship Pricing

    // Lua
    public void OnRenameMessage(EntityUid uid, ShipyardConsoleComponent component, ShipyardConsoleRenameMessage args)
    {
        if (args.Actor is not { Valid: true } player)
            return;

        if (component.TargetIdSlot.ContainerSlot?.ContainedEntity is not { Valid: true } targetId)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (!TryComp<ShuttleDeedComponent>(targetId, out var deed) || deed.ShuttleUid == null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-deed"));
            PlayDenySound(player, uid, component);
            return;
        }

        // Validate the new name
        var newName = args.NewName.Trim();
        if (string.IsNullOrEmpty(newName))
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-rename-empty"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (newName.Length > ShuttleDeedComponent.MaxNameLength)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-rename-too-long", ("max", ShuttleDeedComponent.MaxNameLength)));
            PlayDenySound(player, uid, component);
            return;
        }

        // Get the old name for logging
        var oldName = GetFullName(deed);

        // Preserve the original sell value from the current UI state
        int originalSellValue = 0;
        if (_ui.TryGetUiState<BoundUserInterfaceState>(uid, (ShipyardConsoleUiKey) args.UiKey, out var anyState))
        {
            var baseState = anyState switch
            { ShipyardConsoleLuaDockSelectState lua => lua.BaseState, ShipyardConsoleInterfaceState plain => plain, _ => null };
            if (baseState != null) originalSellValue = baseState.ShipSellValue;
        }

        string? preservedSuffix = deed.ShuttleNameSuffix;
        if (string.IsNullOrEmpty(preservedSuffix))
        {
            if (!string.IsNullOrEmpty(deed.ShuttleName))
            {
                var nameParts = deed.ShuttleName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (nameParts.Length > 0)
                {
                    var lastPart = nameParts[^1];
                    if (lastPart.Length == 4 && lastPart.All(char.IsDigit)) { preservedSuffix = lastPart; }
                }
            }
            if (string.IsNullOrEmpty(preservedSuffix))
            {
                var fullName = GetFullName(deed);
                var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (nameParts.Length > 0)
                {
                    var lastPart = nameParts[^1];
                    if (lastPart.Length == 4 && lastPart.All(char.IsDigit)) { preservedSuffix = lastPart; }
                }
            }
        }

        if (TryRenameShuttle(targetId, deed, newName, preservedSuffix))
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-rename-success", ("name", GetFullName(deed))));
            PlayConfirmSound(player, uid, component);

            // Get the player's balance or use 0 if they don't have a bank account
            int balance = 0;
            if (TryComp<BankAccountComponent>(player, out var bank))
                balance = bank.Balance;

            // Update the UI with the new ship name, preserving the original sell value
            var fullName = GetFullName(deed);
            RefreshState(uid, balance, true, fullName, originalSellValue, targetId, (ShipyardConsoleUiKey)args.UiKey, false);

            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low,
                $"{ToPrettyString(player):actor} renamed ship from '{oldName}' to '{GetFullName(deed)}' via {ToPrettyString(uid)}");
        }
        else
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-rename-failed"));
            PlayDenySound(player, uid, component);
        }
    }

    public void OnUnassignDeedMessage(EntityUid uid, ShipyardConsoleComponent component, ShipyardConsoleUnassignDeedMessage args)
    {
        if (args.Actor is not { Valid: true } player)
            return;

        // WOLFGATE(Traders) START: a trader hosting this console may refuse to touch an existing deed.
        var attemptEv = new Content.Server._WG.Shipyard.ShipyardConsoleActionAttemptEvent(player, Content.Server._WG.Shipyard.ShipyardConsoleAction.UnassignDeed);
        RaiseLocalEvent(uid, ref attemptEv);
        if (attemptEv.Cancelled)
            return;
        // WOLFGATE END

        if (component.TargetIdSlot.ContainerSlot?.ContainedEntity is not { Valid: true } targetId)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-idcard"));
            PlayDenySound(player, uid, component);
            return;
        }

        if (!TryComp<ShuttleDeedComponent>(targetId, out var deed) || deed.ShuttleUid == null)
        {
            ConsolePopup(player, Loc.GetString("shipyard-console-no-deed"));
            PlayDenySound(player, uid, component);
            return;
        }

        // Check if the player is on cooldown
        var cooldown = EnsureComp<ShipyardUnassignCooldownComponent>(player);
        var currentTime = _timing.CurTime;

        if (currentTime < cooldown.NextUnassignTime)
        {
            // Calculate remaining time
            var timeRemaining = cooldown.NextUnassignTime - currentTime;
            var hoursRemaining = (int)timeRemaining.TotalHours;
            var minutesRemaining = (int)timeRemaining.TotalMinutes % 60;

            // Display cooldown message
            var cooldownMessage = Loc.GetString(
                "shipyard-console-unassign-cooldown",
                ("hours", hoursRemaining),
                ("minutes", minutesRemaining)
            );
            ConsolePopup(player, cooldownMessage);
            PlayDenySound(player, uid, component);
            return;
        }

        // Get the name of the ship before we remove the component
        var shipName = GetFullName(deed);

        // Remove the deed component from the ID card
        RemComp<ShuttleDeedComponent>(targetId);

        // Set the cooldown
        cooldown.NextUnassignTime = currentTime + cooldown.CooldownDuration;

        ConsolePopup(player, Loc.GetString("shipyard-console-deed-unassigned"));
        PlayConfirmSound(player, uid, component);

        // Get the player's balance or use 0 if they don't have a bank account
        int balance = 0;
        if (TryComp<BankAccountComponent>(player, out var bank))
            balance = bank.Balance;

        // Update the UI
        RefreshState(uid, balance, true, null, 0, targetId, (ShipyardConsoleUiKey)args.UiKey, false);

        _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low,
            $"{ToPrettyString(player):actor} unassigned deed for ship '{shipName}' from {ToPrettyString(targetId)} via {ToPrettyString(uid)}");
    }
    // End Lua
}
