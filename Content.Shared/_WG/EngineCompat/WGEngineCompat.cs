using System.Diagnostics.CodeAnalysis;
using Content.Shared.Charges.Components;
using Content.Shared.Charges.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

// The root namespace, so every Content.* file sees these extensions without a using.
namespace Content;

/// <summary>
/// StarHorizon: calls that Wolfgate's code makes on engine v295 and on Wolfgate's charges system, written against
/// StarHorizon's engine v268 and charges system. Each one only forwards to the API this fork has, so the ported code
/// can stay as Wolfgate wrote it. An instance method of the same name always wins over these, so if the engine is
/// updated the call goes to the engine's own method.
/// </summary>
public static class WGEngineCompat
{
    /// <summary>v295's name for <see cref="EntityPrototype.TryGetComponent{T}(out T, IComponentFactory)"/>.</summary>
    public static bool TryComp<T>(this EntityPrototype proto, [NotNullWhen(true)] out T? component, IComponentFactory factory)
        where T : IComponent, new()
    {
        return proto.TryGetComponent(out component, factory);
    }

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
