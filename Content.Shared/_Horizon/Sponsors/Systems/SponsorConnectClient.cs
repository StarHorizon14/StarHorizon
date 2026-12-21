using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.Sponsors.Systems
{
    [Serializable, NetSerializable]
    public sealed class SponsorCheckRequestEvent : EntityEventArgs
    {
    }

    [Serializable, NetSerializable]
    public sealed class SponsorCheckResponseEvent : EntityEventArgs
    {
        public bool IsSponsor { get; }
        public int Balance { get; }
        public int DiscountPercent { get; }

        public SponsorCheckResponseEvent(bool isSponsor, int balance, int discountPercent = 0)
        {
            IsSponsor = isSponsor;
            Balance = balance;
            DiscountPercent = discountPercent;
        }
    }

    [Serializable, NetSerializable]
    public sealed class SponsorBuyItemRequestEvent : EntityEventArgs
    {
        public ProtoId<SponsorShopListingPrototype> ListingId { get; }

        public SponsorBuyItemRequestEvent(ProtoId<SponsorShopListingPrototype> listingId)
        {
            ListingId = listingId;
        }
    }

    [Serializable, NetSerializable]
    public sealed class SponsorBuyItemResponseEvent : EntityEventArgs
    {
        public int UpdatedBalance { get; }

        public SponsorBuyItemResponseEvent(int updatedBalance)
        {
            UpdatedBalance = updatedBalance;
        }
    }
}
