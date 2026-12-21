using Content.Shared.Charges.Components;
using Content.Shared.Charges.Systems;

// The root namespace, so every Content.* file sees these extensions without a using.
namespace Content;

/// <summary>
/// StarHorizon: Wolfgate's charges calls, written against StarHorizon's charges system. Each one only forwards to
/// the API this fork has, so the ported code can stay as Wolfgate wrote it.
/// </summary>
public static class WGEngineCompat
{
    /// <summary>Wolfgate's charges call: whether fewer than <paramref name="charges"/> are left.</summary>
    public static bool HasInsufficientCharges(this SharedChargesSystem system, EntityUid uid, int charges,
        LimitedChargesComponent? component = null)
    {
        // As in Wolfgate, a thing without limited charges never runs out; upstream counts it as -1 here.
        var left = system.GetCurrentCharges((uid, component, null));
        return left >= 0 && left < charges;
    }

    /// <summary>Wolfgate's charges call: spends charges, as many as there are if fewer are left.</summary>
    public static void UseCharges(this SharedChargesSystem system, EntityUid uid, int charges,
        LimitedChargesComponent? component = null)
    {
        // Upstream would give the component to a thing without one and leave it empty.
        if (system.GetCurrentCharges((uid, component, null)) >= 0)
            system.AddCharges(uid, -charges);
    }
}
