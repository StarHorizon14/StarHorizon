using Content.Shared.Store;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.Store;

/// <summary>
/// Makes a store (uplink-style order console) charge <see cref="BankCurrency"/> from the buyer's bank account
/// instead of its inserted balance. <see cref="DiscountCurrency"/> inserted into the store (trade tokens) gives a
/// percent discount and is consumed on purchase.
/// </summary>
[RegisterComponent]
public sealed partial class StoreBankPaymentComponent : Component
{
    /// <summary>Listing currency that is paid from the bank account.</summary>
    [DataField]
    public ProtoId<CurrencyPrototype> BankCurrency = "Speso";

    /// <summary>Currency inserted into the store that gives the discount.</summary>
    [DataField]
    public ProtoId<CurrencyPrototype> DiscountCurrency = "TradeToken";

    /// <summary>Discount per inserted token (0.02 = 2%).</summary>
    [DataField]
    public float DiscountPerToken = 0.02f;

    /// <summary>Maximum total discount (0.3 = 30%).</summary>
    [DataField]
    public float MaxDiscount = 0.30f;
}
