using Content.Shared._Horizon.Marketplace;
using Content.Shared.Stacks;
using Robust.Shared.Containers;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.Marketplace;

/// <summary>
/// Teleport delivery: an offer accepted from the PDA is teleported straight to the requester,
/// paid for with a bluespace crystal from the PDA. A bluespace flash goes off and then the parcel appears.
/// </summary>
public sealed partial class MarketplaceSystem
{
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    private static readonly EntProtoId DeliveryEffect = "EffectFlashBluespace";

    /// <summary>
    /// How long after the flash the parcel appears.
    /// </summary>
    private static readonly TimeSpan DeliveryDropDelay = TimeSpan.FromSeconds(0.5);

    private sealed class PendingDelivery
    {
        public EntityUid Recipient;
        public EntityUid Item;
        public string Network = string.Empty;
        public EntityCoordinates Fallback;
        public TimeSpan DropAt;
    }

    private readonly List<PendingDelivery> _deliveries = new();

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_deliveries.Count == 0)
            return;

        var now = _timing.CurTime;
        for (var i = _deliveries.Count - 1; i >= 0; i--)
        {
            var delivery = _deliveries[i];
            if (now < delivery.DropAt)
                continue;

            _deliveries.RemoveAt(i);
            DropParcel(delivery);
        }
    }

    private void InitializeDelivery()
    {
        SubscribeLocalEvent<MarketplaceCrystalSlotComponent, EntInsertedIntoContainerMessage>(OnCrystalsInserted);
        SubscribeLocalEvent<MarketplaceCrystalSlotComponent, EntRemovedFromContainerMessage>(OnCrystalsRemoved);
    }

    private void OnCrystalsInserted(Entity<MarketplaceCrystalSlotComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        if (args.Container.ID == MarketplaceCrystalSlotComponent.SlotId)
            RefreshPdaProgram(ent);
    }

    private void OnCrystalsRemoved(Entity<MarketplaceCrystalSlotComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        if (args.Container.ID == MarketplaceCrystalSlotComponent.SlotId)
            RefreshPdaProgram(ent);
    }

    /// <summary>
    /// Updates the marketplace program if it is the one open on this PDA, e.g. to show the new crystal count.
    /// </summary>
    private void RefreshPdaProgram(EntityUid pda)
    {
        if (TryComp<Content.Shared.CartridgeLoader.CartridgeLoaderComponent>(pda, out var loader)
            && loader.ActiveProgram is { } program
            && TryComp<MarketplaceCartridgeComponent>(program, out var cartridge))
        {
            UpdateCartridge((program, cartridge), pda);
        }
    }

    private int GetCrystalCount(EntityUid pda)
    {
        if (!TryComp<MarketplaceCrystalSlotComponent>(pda, out var slot) || slot.CrystalSlot.Item is not { } crystal)
            return 0;

        return TryComp<StackComponent>(crystal, out var stack) ? _stack.GetCount(crystal, stack) : 1;
    }

    private void OnCartridgeAccept(Entity<MarketplaceCartridgeComponent> ent,
        EntityUid pda,
        EntityUid user,
        MarketplaceCartridgeAcceptOfferEvent args)
    {
        var network = ent.Comp.Network;
        var storage = GetStorage(network);

        void Fail(string message, params (string, object)[] locArgs)
        {
            _popup.PopupEntity(Loc.GetString(message, locArgs), user, user);
            UpdateCartridge(ent, pda);
        }

        if (!storage.Comp.Offers.TryGetValue(args.OfferId, out var offer)
            || offer.Status != MarketplaceOfferStatus.Pending
            || !storage.Comp.Requests.TryGetValue(offer.RequestId, out var request)
            || TerminatingOrDeleted(offer.Item))
        {
            Fail("marketplace-offer-error-missing");
            return;
        }

        if (!IsCharacter(user, request.RequesterUserId, request.RequesterCharacterName))
        {
            Fail("marketplace-request-error-not-owner");
            return;
        }

        // Pay with bluespace crystals from the PDA's tray.
        if (!TryComp<MarketplaceCrystalSlotComponent>(pda, out var slot)
            || slot.CrystalSlot.Item is not { } crystal
            || GetCrystalCount(pda) < ent.Comp.DeliveryCost
            || !_stack.Use(crystal, ent.Comp.DeliveryCost))
        {
            Fail("marketplace-delivery-error-crystals", ("cost", ent.Comp.DeliveryCost));
            return;
        }

        PayForOffer(storage, offer, request, user, ent.Comp.TaxRate, ent.Comp.TaxAccount);
        StartDelivery(user, offer.Item, network);

        _popup.PopupEntity(Loc.GetString("marketplace-delivery-popup-sent", ("item", offer.Name)), user, user);

        _adminLog.Add(Content.Shared.Database.LogType.ATMUsage,
            Content.Shared.Database.LogImpact.Low,
            $"{ToPrettyString(user):actor} had {ToPrettyString(offer.Item):item} teleported to them for marketplace request #{request.Id}");

        UpdateAllUis(network);
    }

    private void StartDelivery(EntityUid recipient, EntityUid item, string network)
    {
        var coords = _transform.GetMoverCoordinates(recipient);
        _deliveries.Add(new PendingDelivery
        {
            Recipient = recipient,
            Item = item,
            Network = network,
            Fallback = coords,
            DropAt = _timing.CurTime + DeliveryDropDelay,
        });

        Spawn(DeliveryEffect, coords);
    }

    private void DropParcel(PendingDelivery delivery)
    {
        if (TerminatingOrDeleted(delivery.Item) || !_storages.TryGetValue(delivery.Network, out var storageUid))
            return;

        // The parcel follows the recipient; if they are gone, it lands where they ordered it.
        var recipientExists = !TerminatingOrDeleted(delivery.Recipient);
        var coords = recipientExists
            ? _transform.GetMoverCoordinates(delivery.Recipient)
            : delivery.Fallback;

        _container.Remove(delivery.Item, GetStorageContainer(storageUid), destination: coords);
        RemComp<MarketplaceListedItemComponent>(delivery.Item);

        if (recipientExists)
            _hands.PickupOrDrop(delivery.Recipient, delivery.Item, dropNear: true);
    }
}
