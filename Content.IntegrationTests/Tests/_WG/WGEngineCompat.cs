using Content.IntegrationTests.Tests._WG;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using System.Diagnostics.CodeAnalysis;

namespace Content.IntegrationTests.Tests._WG;

/// <summary>
/// StarHorizon: compat helpers for ported Wolfgate tests.
/// </summary>
public static class WGEngineCompat
{
    /// <summary>StarHorizon: v268 names this TryGetComponent.</summary>
    public static bool TryComp<T>(this EntityPrototype proto, [NotNullWhen(true)] out T? component, IComponentFactory factory) where T : IComponent, new()
    {
        return proto.TryGetComponent(out component, factory);
    }
}
