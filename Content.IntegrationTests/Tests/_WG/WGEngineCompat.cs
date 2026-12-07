using Content.IntegrationTests.Tests._WG;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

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
}
