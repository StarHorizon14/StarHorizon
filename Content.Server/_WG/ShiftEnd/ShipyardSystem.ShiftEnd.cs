using Content.Server.Spawners.Components;
using Content.Shared._NF.Bank.BUI;
using Content.Shared._NF.Shipyard;
using Content.Shared._NF.Shipyard.Components;
using Content.Shared.Buckle;
using Content.Shared.Database;
using Content.Shared.Ghost;
using Content.Shared.StationRecords;
using Robust.Shared.Containers;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server._NF.Shipyard.Systems;

/// <summary>
/// The shift-end panel's ship sale: the main station's shipyard buys a ship wherever it is, after everyone aboard is
/// moved to that station.
/// StarHorizon: Wolfgate runs the sale through a hidden stand-in console; this fork's shipyard has no hosted consoles,
/// so the sale repeats what <see cref="OnSellMessage"/> does, against the main station's console.
/// </summary>
public sealed partial class ShipyardSystem
{
    [Dependency] private SharedBuckleSystem _wgShiftEndBuckle = default!;
    [Dependency] private IRobustRandom _wgShiftEndRandom = default!;
    [Dependency] private SharedContainerSystem _wgShiftEndContainers = default!;

    /// <summary>The console whose rates, taxes and station a sale from afar uses.</summary>
    public static readonly EntProtoId ShiftEndConsole = "ComputerShipyard";

    /// <summary>Set while the shift-end panel sells a ship, so <see cref="TrySellShuttle"/> skips its dock check.</summary>
    private bool _wgShiftEndSelling;

    /// <summary>
    /// The main station's shipyard console, if it has one: the main station is the one hosting the sector's services,
    /// so a point of interest's console is never picked.
    /// </summary>
    public EntityUid? FindShiftEndConsole()
    {
        var query = EntityQueryEnumerator<ShipyardConsoleComponent, MetaDataComponent>();
        while (query.MoveNext(out var uid, out _, out var meta))
        {
            if (meta.EntityPrototype?.ID == ShiftEndConsole.Id
                && _station.GetOwningStation(uid) is { } station
                && TryComp<Content.Server._NF.SectorServices.StationSectorServiceHostComponent>(station, out var host)
                && host.SectorUid.Valid)
            {
                return uid;
            }
        }

        return null;
    }

    /// <summary>The ship on the deed of the player's ID card, if it still exists.</summary>
    private bool TryGetShiftEndDeed(EntityUid player, out EntityUid card, out ShuttleDeedComponent deed, out EntityUid shuttle)
    {
        card = default;
        deed = default!;
        shuttle = default;

        if (!_idSystem.TryFindIdCard(player, out var idCard)
            || !TryComp(idCard.Owner, out ShuttleDeedComponent? found)
            || found.ShuttleUid is not { Valid: true } ship
            || Deleted(ship))
        {
            return false;
        }

        card = idCard.Owner;
        deed = found;
        shuttle = ship;
        return true;
    }

    /// <summary>
    /// The ship on the player's deed and what the main station's shipyard would pay for it now, after the sale rate and
    /// taxes. A voucher ship pays nothing. False when there is no ship, or no shipyard to sell it to.
    /// </summary>
    public bool TryShiftEndQuote(EntityUid player, out EntityUid shuttle, out int quote, out bool voucher)
    {
        quote = 0;
        voucher = false;

        if (!TryGetShiftEndDeed(player, out _, out var deed, out shuttle))
            return false;

        if (FindShiftEndConsole() is not { } console || !TryComp<ShipyardConsoleComponent>(console, out var comp))
            return false;

        voucher = deed.PurchasedWithVoucher;
        if (voucher)
            return true;

        var appraisal = (int) _pricing.AppraiseGrid(shuttle, LacksPreserveOnSaleComp);
        quote = CalculateShipResaleValue((console, comp), appraisal);
        return true;
    }

    /// <summary>
    /// Sells the ship on the player's deed to the main station's shipyard, wherever it is. Everyone aboard is moved to
    /// the station first. The refusal is the console's own reason when it turns the sale down.
    /// </summary>
    public bool TryShiftEndSell(EntityUid player, out string? refusal)
    {
        refusal = null;

        if (!TryGetShiftEndDeed(player, out var card, out var deed, out var shuttle))
        {
            refusal = Loc.GetString("shipyard-console-no-deed");
            return false;
        }

        if (FindShiftEndConsole() is not { } console
            || !TryComp<ShipyardConsoleComponent>(console, out var component)
            || _station.GetOwningStation(console) is not { Valid: true } stationUid)
        {
            refusal = Loc.GetString("wg-shift-end-no-shipyard");
            return false;
        }

        // What the console would refuse anyway, checked before anyone is moved off the ship for nothing.
        if (FindDisableShipyardSaleObjects(shuttle, ShipyardConsoleUiKey.Shipyard,
                GetEntityQuery<ShipyardSellConditionComponent>(), GetEntityQuery<TransformComponent>()) is { } blocked)
        {
            refusal = Loc.GetString(blocked);
            return false;
        }

        if (FindVehicleOccupant(shuttle) is { } inVehicle)
        {
            refusal = Loc.GetString("shipyard-console-sale-organic-aboard", ("name", inVehicle));
            return false;
        }

        if (_station.GetOwningStation(shuttle) is { Valid: true } shuttleStation
            && TryComp<StationRecordKeyStorageComponent>(card, out var keyStorage)
            && keyStorage.Key != null
            && keyStorage.Key.Value.OriginStation == shuttleStation
            && _records.TryGetRecord<GeneralStationRecord>(keyStorage.Key.Value, out var record))
        {
            _records.AddRecordEntry(stationUid, record);
            _records.Synchronize(stationUid);
        }

        var shuttleName = ToPrettyString(shuttle);
        var shuttleNet = GetNetEntity(shuttle);
        var voucherUsed = deed.PurchasedWithVoucher;

        EvacuateForSale(shuttle, ArrivalPoint(console));

        ShipyardSaleResult result;
        int bill;
        _wgShiftEndSelling = true;
        try
        {
            result = TrySellShuttle(stationUid, shuttle, console, out bill);
        }
        finally
        {
            _wgShiftEndSelling = false;
        }

        if (result.Error != ShipyardSaleError.Success)
        {
            refusal = result.Error switch
            {
                ShipyardSaleError.OrganicsAboard => Loc.GetString("shipyard-console-sale-organic-aboard",
                    ("name", result.OrganicName ?? "Somebody")),
                ShipyardSaleError.InvalidShip => Loc.GetString("shipyard-console-sale-invalid-ship"),
                _ => Loc.GetString("shipyard-console-sale-unknown-reason", ("reason", result.Error.ToString())),
            };
            return false;
        }

        _shuttleRecordsSystem.TrySetSaleTime(shuttleNet);
        RemComp<ShuttleDeedComponent>(card);

        if (!voucherUsed)
        {
            if (!component.IgnoreBaseSaleRate)
                bill = (int) (bill * _baseSaleRate);

            var originalBill = bill;
            foreach (var (account, taxCoeff) in component.TaxAccounts)
            {
                var tax = CalculateSalesTax(originalBill, taxCoeff);
                _bank.TrySectorDeposit(account, tax, LedgerEntryType.BlackMarketShipyardTax);
                bill -= tax;
            }

            bill = int.Max(0, bill);
            _bank.TryBankDeposit(player, bill);
        }

        var name = GetFullName(deed);
        SendSellMessage(console, deed.ShuttleOwner!, name, component.ShipyardChannel, player, secret: false);

        if (voucherUsed)
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} sold {shuttleName} (purchased with voucher) from the shift-end panel");
        else
            _adminLogger.Add(LogType.ShipYardUsage, LogImpact.Low, $"{ToPrettyString(player):actor} sold {shuttleName} for {bill} credits from the shift-end panel");
        return true;
    }

    /// <summary>Where people taken off a sold ship arrive: a latejoin spawn on the console's station, else the console.</summary>
    private EntityCoordinates ArrivalPoint(EntityUid console)
    {
        var station = _station.GetOwningStation(console);
        var spots = new List<EntityCoordinates>();
        var query = EntityQueryEnumerator<SpawnPointComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var spawn, out var xform))
        {
            if (spawn.SpawnType == SpawnPointType.LateJoin && station != null && _station.GetOwningStation(uid, xform) == station)
                spots.Add(xform.Coordinates);
        }

        return spots.Count > 0 ? _wgShiftEndRandom.Pick(spots) : Transform(console).Coordinates;
    }

    /// <summary>Moves everyone aboard a ship, alive or dead, to a point off it, out of any locker or seat they are in.</summary>
    private void EvacuateForSale(EntityUid shuttle, EntityCoordinates to)
    {
        var aboard = new List<EntityUid>();
        FindAboard(shuttle, aboard);

        foreach (var mob in aboard)
        {
            _wgShiftEndBuckle.Unbuckle(mob, null);
            if (_wgShiftEndContainers.TryGetContainingContainer(mob, out var container))
                _wgShiftEndContainers.Remove(mob, container, force: true);

            _transform.SetCoordinates(mob, to);
            _transform.AttachToGridOrMap(mob);
        }
    }

    /// <summary>Someone sitting inside a vehicle parked aboard, who can't be moved off with the rest.</summary>
    private string? FindVehicleOccupant(EntityUid uid)
    {
        var children = Transform(uid).ChildEnumerator;
        while (children.MoveNext(out var child))
        {
            var search = new Content.Server._WG.Vehicles.Safety.ShipyardOrganicsSearchEvent();
            RaiseLocalEvent(child, ref search);
            if (search.Name != null)
                return search.Name;

            if (FindVehicleOccupant(child) is { } nested)
                return nested;
        }

        return null;
    }

    /// <summary>Everyone under an entity who has a player or a mind; what they carry goes with them.</summary>
    private void FindAboard(EntityUid uid, List<EntityUid> found)
    {
        var children = Transform(uid).ChildEnumerator;
        while (children.MoveNext(out var child))
        {
            if (HasComp<GhostComponent>(child))
                continue;

            if (_player.TryGetSessionByEntity(child, out _) || TryComp<Content.Shared.Mind.Components.MindContainerComponent>(child, out var minds) && minds.HasMind)
            {
                found.Add(child);
                continue;
            }

            FindAboard(child, found);
        }
    }
}
