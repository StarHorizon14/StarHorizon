using System.Linq;
using System.Numerics;
using Content.Server._Mono.FireControl;
using Content.Server.Shuttles.Components;
using Content.Shared._Mono.FireControl;
using Content.Shared._WG.Encounters;
using Content.Shared.Maps;
using Content.Shared.Physics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Encounters.Systems;

/// <summary>
/// WG-PORT(Hardpoints): arms a StarHorizon hull, which has neither hardpoints nor, usually, any gun its gunnery console
/// could fire. Guns go on new plating outside the hull, clear of docks and thruster nozzles; a fire control server and a
/// gunnery console go near the helm where the hull has none.
/// </summary>
public sealed partial class WGPirateRetrofitSystem
{
    private static readonly EntProtoId GunneryConsole = "ComputerGunneryConsole";
    private const string OutsidePlating = "Plating";

    /// <summary>Clear tiles a gun needs in front of it.</summary>
    private const int FieldOfFire = 6;

    /// <summary>How far to each side and how far out a dock or a nozzle is kept clear.</summary>
    private const int LaneHalfWidth = 2;
    private const int LaneLength = 8;

    /// <summary>How far from the helm the gunnery machines may stand: they draw on the cables that feed it.</summary>
    private const int MachineReach = 8;

    /// <summary>Servers from the weakest, with the processing power of each.</summary>
    private static readonly (EntProtoId Proto, int Power)[] Servers =
    {
        ("GunneryServerLow", 24), ("GunneryServerMedium", 42), ("GunneryServerHigh", 60), ("GunneryServerUltra", 90),
    };

    private static readonly Vector2i[] Sides = { Vector2i.Up, Vector2i.Right, Vector2i.Down, Vector2i.Left };

    // Clockwise, so neighbours in the list are neighbours on the deck.
    private static readonly Vector2i[] Ring =
    {
        new(0, 1), new(1, 1), new(1, 0), new(1, -1), new(0, -1), new(-1, -1), new(-1, 0), new(-1, 1),
    };

    /// <summary>Mounts guns of the pool until the hull carries as many as the retrofit rolls. False if it ends up with none.</summary>
    private bool ArmOutside(Entity<MapGridComponent> grid, WGPirateRetrofitPrototype retrofit)
    {
        var target = _rng.Next(retrofit.MinGuns, Math.Max(retrofit.MinGuns, retrofit.MaxGuns) + 1);
        var (mounted, used) = GunsAboard(grid);
        var picks = new List<EntProtoId>();
        var power = ServerPower(grid) ?? Servers[^1].Power;
        while (mounted + picks.Count < target)
        {
            var fits = retrofit.Guns.Where(gun => _prototypes.HasIndex(gun) && used + Cost(gun) <= power).ToList();
            if (fits.Count == 0)
                break;

            var pick = Pick(fits);
            picks.Add(pick);
            used += Cost(pick);
        }

        var placed = PlaceOutside(grid, picks);
        if (mounted + placed.Count == 0 || !EnsureGunnery(grid))
        {
            // Guns nobody can fire would only be loot.
            foreach (var gun in placed)
            {
                Del(gun);
            }

            Log.Warning($"Could not arm {ToPrettyString(grid.Owner)}: {placed.Count} of {picks.Count} guns placed.");
            return false;
        }

        FinishGunnery(grid);
        return true;
    }

    /// <summary>Mounts each listed gun outside the hull; returns those that found room.</summary>
    private List<EntityUid> MountOutside(EntityUid uid, IReadOnlyList<EntProtoId> guns)
    {
        if (!TryComp<MapGridComponent>(uid, out var comp))
            return new List<EntityUid>();

        var grid = new Entity<MapGridComponent>(uid, comp);
        var placed = PlaceOutside(grid, guns.Where(gun => _prototypes.HasIndex(gun)).ToList());
        if (placed.Count > 0 && EnsureGunnery(grid))
            FinishGunnery(grid);
        return placed;
    }

    private void FinishGunnery(Entity<MapGridComponent> grid)
    {
        ChargeServers(grid.Owner);

        // A server not yet connected takes the guns itself once the ship has power.
        if (TryComp<FireControlGridComponent>(grid.Owner, out var control))
            _fireControl.RefreshControllables(grid.Owner, control);
    }

    /// <summary>The guns the hull already has that a gunnery console can fire, and the processing power they take.</summary>
    private (int Count, int Power) GunsAboard(EntityUid grid)
    {
        var count = 0;
        var power = 0;
        var children = Transform(grid).ChildEnumerator;
        while (children.MoveNext(out var uid))
        {
            if (!HasComp<FireControllableComponent>(uid) || !Transform(uid).Anchored)
                continue;

            count++;
            power += Cost(MetaData(uid).EntityPrototype?.ID);
        }

        return (count, power);
    }

    /// <summary>Processing power of the best server aboard, or null without one.</summary>
    private int? ServerPower(EntityUid grid)
    {
        var power = ProcessingPower(grid);
        return power == int.MaxValue ? null : power;
    }

    #region Guns

    private List<EntityUid> PlaceOutside(Entity<MapGridComponent> grid, IReadOnlyList<EntProtoId> guns)
    {
        var placed = new List<EntityUid>();
        if (guns.Count == 0)
            return placed;

        var spots = GunSpots(grid);
        var taken = new List<Vector2i>();
        var plating = new Tile(((ContentTileDefinition) _tileDefs[OutsidePlating]).TileId);
        foreach (var gun in guns)
        {
            var free = spots.Where(spot => taken.All(other => Apart(spot.Tile, other) >= 2)).ToList();
            if (free.Count == 0)
                break;

            // The first at random, each next one as far from the others as the hull allows, so they cover every side.
            var spot = taken.Count == 0
                ? Pick(free)
                : free.OrderByDescending(entry => taken.Min(other => (entry.Tile - other).LengthSquared)).First();
            taken.Add(spot.Tile);
            _map.SetTile(grid.Owner, grid.Comp, spot.Tile, plating);
            var uid = Spawn(gun, _map.GridTileToLocal(grid.Owner, grid.Comp, spot.Tile));
            _transform.SetLocalRotation(uid, ((Vector2) spot.Outward).ToWorldAngle());
            var xform = Transform(uid);
            if (!xform.Anchored)
                _transform.AnchorEntity((uid, xform), grid);
            placed.Add(uid);
        }

        return placed;
    }

    /// <summary>
    /// Empty tiles against the hull with open space in front, off the docks' and nozzles' lanes. Those that would stick
    /// out past a dock, and so keep the ship from docking, are used only when there is nothing else.
    /// </summary>
    private List<(Vector2i Tile, Vector2i Outward)> GunSpots(Entity<MapGridComponent> grid)
    {
        var hull = new HashSet<Vector2i>();
        var tiles = _map.GetAllTilesEnumerator(grid.Owner, grid.Comp);
        while (tiles.MoveNext(out var tile))
        {
            if (!tile.Value.Tile.IsEmpty)
                hull.Add(tile.Value.GridIndices);
        }

        var blocked = new HashSet<Vector2i>();
        var docks = new List<(Vector2i Tile, Vector2i Outward)>();
        var children = Transform(grid).ChildEnumerator;
        while (children.MoveNext(out var uid))
        {
            var xform = Transform(uid);
            if (!xform.Anchored)
                continue;

            var at = _map.TileIndicesFor(grid.Owner, grid.Comp, xform.Coordinates);
            if (HasComp<DockingComponent>(uid))
            {
                // A dock mates along its local -Y.
                var outward = Cardinal(xform.LocalRotation.RotateVec(new Vector2(0f, -1f)));
                docks.Add((at, outward));
                BlockLane(blocked, at, outward);
            }
            else if (HasComp<ThrusterComponent>(uid))
            {
                BlockLane(blocked, at, Cardinal(xform.LocalRotation.Opposite().ToWorldVec()));
            }
        }

        var clear = new List<(Vector2i, Vector2i)>();
        var proud = new List<(Vector2i, Vector2i)>();
        foreach (var tile in hull)
        {
            foreach (var side in Sides)
            {
                var spot = tile + side;
                if (hull.Contains(spot) || blocked.Contains(spot))
                    continue;

                var open = true;
                for (var i = 1; i <= FieldOfFire && open; i++)
                {
                    open = !hull.Contains(spot + side * i);
                }

                if (!open)
                    continue;

                if (docks.Any(dock => Along(spot - dock.Tile, dock.Outward) > 0))
                    proud.Add((spot, side));
                else
                    clear.Add((spot, side));
            }
        }

        var found = clear.Count > 0 ? clear : proud;
        // In a fixed order, so the seed decides the pick and not the order tiles came in.
        return found.OrderBy(entry => entry.Item1.X).ThenBy(entry => entry.Item1.Y)
            .ThenBy(entry => entry.Item2.X).ThenBy(entry => entry.Item2.Y).ToList();
    }

    private static void BlockLane(HashSet<Vector2i> blocked, Vector2i from, Vector2i outward)
    {
        var across = new Vector2i(outward.Y, outward.X);
        for (var i = 0; i <= LaneLength; i++)
        {
            for (var j = -LaneHalfWidth; j <= LaneHalfWidth; j++)
            {
                blocked.Add(from + outward * i + across * j);
            }
        }
    }

    private static Vector2i Cardinal(Vector2 direction)
    {
        return Math.Abs(direction.X) > Math.Abs(direction.Y)
            ? new Vector2i(Math.Sign(direction.X), 0)
            : new Vector2i(0, Math.Sign(direction.Y));
    }

    private static int Along(Vector2i offset, Vector2i axis) => offset.X * axis.X + offset.Y * axis.Y;

    private static int Apart(Vector2i a, Vector2i b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    #endregion

    #region Gunnery

    /// <summary>Puts a server and a gunnery console aboard where there is none. False if there is no room or no helm.</summary>
    private bool EnsureGunnery(Entity<MapGridComponent> grid)
    {
        var hasConsole = false;
        EntityUid? helm = null;
        var children = Transform(grid).ChildEnumerator;
        while (children.MoveNext(out var uid))
        {
            if (!Transform(uid).Anchored)
                continue;

            hasConsole |= HasComp<FireControlConsoleComponent>(uid);
            if (HasComp<ShuttleConsoleComponent>(uid) && (helm is not { } other || Order(uid, other) < 0))
                helm = uid;
        }

        if (ServerPower(grid) == null)
        {
            var needed = GunsAboard(grid).Power;
            var server = Servers.FirstOrDefault(entry => entry.Power >= needed);
            if (!PlaceMachine(grid, helm, server.Power == 0 ? Servers[^1].Proto : server.Proto))
                return false;
        }

        return hasConsole || PlaceMachine(grid, helm, GunneryConsole);
    }

    /// <summary>Stands a machine on the free floor tile nearest the helm that leaves the way past it open.</summary>
    private bool PlaceMachine(Entity<MapGridComponent> grid, EntityUid? helm, EntProtoId machine)
    {
        if (helm is not { } console)
            return false;

        var centre = _map.TileIndicesFor(grid.Owner, grid.Comp, Transform(console).Coordinates);
        var floor = new HashSet<Vector2i>();
        for (var x = -MachineReach - 1; x <= MachineReach + 1; x++)
        {
            for (var y = -MachineReach - 1; y <= MachineReach + 1; y++)
            {
                var tile = centre + new Vector2i(x, y);
                if (IsFreeFloor(grid, tile))
                    floor.Add(tile);
            }
        }

        // The tiles round the helm are the pilot's and the radio operator's.
        var spots = floor.Where(tile => Apart(tile, centre) >= 2 && Apart(tile, centre) <= MachineReach && LeavesPassage(tile, floor))
            .OrderBy(tile => (tile - centre).LengthSquared).ThenBy(tile => tile.X).ThenBy(tile => tile.Y).ToList();
        if (spots.Count == 0)
            return false;

        var uid = Spawn(machine, _map.GridTileToLocal(grid.Owner, grid.Comp, spots[0]));
        var xform = Transform(uid);
        if (!xform.Anchored)
            _transform.AnchorEntity((uid, xform), grid);
        return true;
    }

    /// <summary>Whether a tile is floor with nothing solid or door-like standing on it.</summary>
    private bool IsFreeFloor(Entity<MapGridComponent> grid, Vector2i tile)
    {
        if (!_map.TryGetTileRef(grid.Owner, grid.Comp, tile, out var tileRef) || tileRef.Tile.IsEmpty)
            return false;

        foreach (var uid in _map.GetAnchoredEntities(grid.Owner, grid.Comp, tile))
        {
            if (HasComp<Content.Shared.Doors.Components.DoorComponent>(uid)
                || TryComp<PhysicsComponent>(uid, out var body) && body.CanCollide && body.Hard
                && (body.CollisionLayer & (int) (CollisionGroup.Impassable | CollisionGroup.MidImpassable | CollisionGroup.TableLayer)) != 0)
                return false;
        }

        return true;
    }

    /// <summary>Whether the free tiles round one still touch each other once it is filled, so no route is cut.</summary>
    private static bool LeavesPassage(Vector2i tile, HashSet<Vector2i> floor)
    {
        if (!Sides.Any(side => floor.Contains(tile + side)))
            return false;

        // Runs of free tiles on the ring round it; a corner tile alone is no way through.
        var gaps = 0;
        for (var i = 0; i < Ring.Length; i++)
        {
            var here = floor.Contains(tile + Ring[i]);
            var next = floor.Contains(tile + Ring[(i + 1) % Ring.Length]);
            if (here && !next)
                gaps++;
        }

        return gaps <= 1;
    }

    #endregion
}
