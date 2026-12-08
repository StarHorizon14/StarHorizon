#nullable enable
using System.Collections.Generic;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Systems;

namespace Content.IntegrationTests.Tests._WG.CargoLoad;

/// <summary>
/// WOLFGATE(Tests): the deck helpers of Wolfgate's CargoSetTest, which the ported BoardingAction and ShipCommand
/// tests share. StarHorizon has no CargoLoad module, so only the grid and port helpers come across.
/// </summary>
internal static class CargoDeck
{
    public const string Port = "AirlockShuttle";

    /// <summary>A square dynamic grid of the test map's tile, its corner at <paramref name="origin"/>.</summary>
    public static EntityUid Create(IEntityManager entMan, TestMapData map, Vector2 origin, int size = 10)
    {
        var mapSys = entMan.System<SharedMapSystem>();
        var grid = mapSys.CreateGridEntity(map.MapId);
        var tiles = new List<(Vector2i, Tile)>();
        for (var x = 0; x < size; x++)
        {
            for (var y = 0; y < size; y++)
            {
                tiles.Add((new Vector2i(x, y), map.Tile.Tile));
            }
        }

        mapSys.SetTiles(grid.Owner, grid.Comp, tiles);
        entMan.System<SharedTransformSystem>().SetWorldPosition(grid.Owner, origin);
        entMan.System<SharedPhysicsSystem>().SetBodyType(grid.Owner, BodyType.Dynamic);
        return grid.Owner;
    }

    /// <summary>A port on a grid; 0 degrees faces south (-Y), 90 east, 180 north, -90 west.</summary>
    public static EntityUid AddPort(IEntityManager entMan, EntityUid grid, Vector2 at, float degrees)
    {
        var port = entMan.SpawnEntity(Port, new EntityCoordinates(grid, at));
        entMan.System<SharedTransformSystem>().SetLocalRotation(port, Angle.FromDegrees(degrees));
        return port;
    }

    /// <summary>Docks two ports the way a finished docking leaves them.</summary>
    public static void Dock(IEntityManager entMan, EntityUid portA, EntityUid portB)
    {
        entMan.System<DockingSystem>().Dock((portA, entMan.GetComponent<DockingComponent>(portA)),
            (portB, entMan.GetComponent<DockingComponent>(portB)));
    }
}
