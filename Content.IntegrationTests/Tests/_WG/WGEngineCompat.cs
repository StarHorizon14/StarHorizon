using Content.IntegrationTests.Tests._WG;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using System.Diagnostics.CodeAnalysis;

namespace Content.IntegrationTests.Tests._WG;

/// <summary>
/// StarHorizon: engine v268 creates grids through IMapManager, not SharedMapSystem. Lets the ported Wolfgate tests
/// keep their newer call shape. Only call it on the server thread, where IoC resolves the server's map manager.
/// </summary>
public static class WGEngineCompat
{
    public static Entity<MapGridComponent> CreateGridEntity(this SharedMapSystem maps, MapId map)
    {
        return IoCManager.Resolve<IMapManager>().CreateGridEntity(map);
    }

    public static Entity<MapGridComponent> CreateGridEntity(this SharedMapSystem maps, EntityUid map)
    {
        return IoCManager.Resolve<IMapManager>().CreateGridEntity(map);
    }

    /// <summary>StarHorizon: v268 names this TryGetComponent.</summary>
    public static bool TryComp<T>(this EntityPrototype proto, [NotNullWhen(true)] out T? component, IComponentFactory factory) where T : IComponent, new()
    {
        return proto.TryGetComponent(out component, factory);
    }
}
