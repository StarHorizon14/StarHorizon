using Content.Server._NF.Bank;
using Content.Shared.FixedPoint;
using Content.Shared.Popups;
using Content.Shared.Store;
using Content.Shared.Store.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.Store;

/// <summary>
/// Bank payment and trade-token discount for stores with <see cref="StoreBankPaymentComponent"/>.
/// Called from StoreSystem (marked "Horizon") at UI update, purchase and withdraw time.
/// </summary>
public sealed class StoreBankPaymentSystem : EntitySystem
{
    [Dependency] private readonly BankSystem _bank = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;

    public const string DiscountModifierId = "TradeTokenDiscount";

    private int GetTokens(StoreComponent store, StoreBankPaymentComponent pay)
    {
        return store.Balance.TryGetValue(pay.DiscountCurrency, out var tokens) ? tokens.Int() : 0;
    }

    /// <summary>Current discount fraction (0..MaxDiscount) given the inserted tokens.</summary>
    public float GetDiscount(StoreComponent store, StoreBankPaymentComponent pay)
    {
        return Math.Clamp(GetTokens(store, pay) * pay.DiscountPerToken, 0f, pay.MaxDiscount);
    }

    /// <summary>Tokens actually needed for the current discount (extra tokens above the cap are not spent).</summary>
    private int TokensUsed(StoreComponent store, StoreBankPaymentComponent pay)
    {
        if (pay.DiscountPerToken <= 0f)
            return 0;

        var maxTokens = (int) MathF.Ceiling(pay.MaxDiscount / pay.DiscountPerToken - 0.0001f);
        return Math.Min(GetTokens(store, pay), maxTokens);
    }

    /// <summary>Re-applies the token discount as a cost modifier on every listing of the store.</summary>
    public void RefreshDiscount(EntityUid uid, StoreComponent store, StoreBankPaymentComponent pay)
    {
        var discount = GetDiscount(store, pay);

        foreach (var listing in store.FullListingsCatalog)
        {
            listing.RemoveCostModifier(DiscountModifierId);

            if (discount <= 0f || !listing.OriginalCost.TryGetValue(pay.BankCurrency, out var cost) || cost <= 0)
                continue;

            var reduction = MathF.Round(cost.Float() * discount);
            if (reduction <= 0)
                continue;

            listing.AddCostModifier(DiscountModifierId, new Dictionary<ProtoId<CurrencyPrototype>, FixedPoint2>
            {
                { pay.BankCurrency, -FixedPoint2.New(reduction) },
            });
        }
    }

    /// <summary>The buyer's bank balance shown in the store UI as the bank currency.</summary>
    public bool TryGetDisplayBalance(EntityUid? user, out int balance)
    {
        balance = 0;
        return user != null && _bank.TryGetBalance(user.Value, out balance);
    }

    /// <summary>
    /// Pays a listing: the bank currency is withdrawn from the buyer's bank account, other currencies from the
    /// store balance. Consumes the tokens used for the discount. Returns false (and nothing is charged) on failure.
    /// </summary>
    public bool TryPay(EntityUid uid, StoreComponent store, StoreBankPaymentComponent pay, EntityUid buyer,
        IReadOnlyDictionary<ProtoId<CurrencyPrototype>, FixedPoint2> cost)
    {
        // Other currencies still come from the store balance.
        foreach (var (currency, amount) in cost)
        {
            if (currency == pay.BankCurrency)
                continue;

            if (!store.Balance.TryGetValue(currency, out var balance) || balance < amount)
                return false;
        }

        var bankCost = cost.TryGetValue(pay.BankCurrency, out var c) ? (int) MathF.Ceiling(c.Float()) : 0;
        if (bankCost > 0)
        {
            if (!_bank.TryGetBalance(buyer, out var bankBalance) || bankBalance < bankCost
                || !_bank.TryBankWithdraw(buyer, bankCost))
            {
                _popup.PopupEntity(Loc.GetString("store-bank-payment-insufficient", ("cost", bankCost)), uid, buyer);
                return false;
            }
        }

        foreach (var (currency, amount) in cost)
        {
            if (currency == pay.BankCurrency)
                continue;

            store.Balance[currency] -= amount;
        }

        // Spend the tokens that gave the discount.
        var used = bankCost > 0 ? TokensUsed(store, pay) : 0;
        if (used > 0)
            store.Balance[pay.DiscountCurrency] -= used;

        return true;
    }
}
