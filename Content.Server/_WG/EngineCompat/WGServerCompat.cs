using Content.Server._NF.Bank;

// The root namespace, so every Content.* file sees these extensions without a using.
namespace Content;

/// <summary>
/// StarHorizon: server calls that Wolfgate's code makes on Wolfgate's own versions of shared systems, written against
/// StarHorizon's. Each one only forwards to the API this fork has, so the ported code can stay as Wolfgate wrote it.
/// </summary>
public static class WGServerCompat
{
    /// <summary>
    /// Wolfgate's deposit, which can skip the deposit tax. StarHorizon's deposit has no tax, so the flag changes nothing.
    /// </summary>
    public static bool TryBankDeposit(this BankSystem bank, EntityUid mobUid, int amount, bool tax)
    {
        return bank.TryBankDeposit(mobUid, amount);
    }
}
