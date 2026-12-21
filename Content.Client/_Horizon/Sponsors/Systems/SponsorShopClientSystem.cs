using Content.Shared._Horizon.Sponsors;
using Content.Shared._Horizon.Sponsors.Systems;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.Sponsors.Systems;

public sealed class SponsorConnectClientSystem : EntitySystem
{
    public void SendSponsorCheckRequest()
    {
        RaiseNetworkEvent(new SponsorCheckRequestEvent());
    }

    public void SendSponsorBuyItemRequest(ProtoId<SponsorShopListingPrototype> listingId)
    {
        RaiseNetworkEvent(new SponsorBuyItemRequestEvent(listingId));
    }
}
