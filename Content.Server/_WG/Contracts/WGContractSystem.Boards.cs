using System.Linq;
using Content.Shared._WG.Contracts;
using Content.Shared.Doors.Components;
using Content.Shared.Physics;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Contracts;

/// <summary>
/// WG-PORT(Contracts): Wolfgate maps its contract boards onto its stations. StarHorizon's stations have none, so each
/// missing board is put up against a wall near the station's warp point when the station is there. A board mapped by
/// hand counts, and none is added beside it.
/// </summary>
public sealed partial class WGContractSystem
{
    private static readonly EntProtoId CentralBoard = "WGContractBoard";

    /// <summary>Stations and boards already seen to this round, so a board taken down by an admin stays down.</summary>
    private readonly HashSet<(EntityUid Station, string Board)> _boarded = new();

    private void PlaceBoards()
    {
        var homes = ContractorHomes();
        foreach (var contractor in _proto.EnumeratePrototypes<WGContractorPrototype>().OrderBy(c => c.Order))
        {
            if (!homes.TryGetValue(contractor.ID, out var station))
                continue;

            // Only one public board: cargo for public contracts is handed out where it stands.
            var central = contractor.Board == WGContractBoards.Central;
            if (central && (BoardStation() != null || _boarded.Any(b => b.Board == WGContractBoards.Central)))
                continue;

            if (!_boarded.Add((station, contractor.Board)) || HasBoard(station, contractor.Board))
                continue;

            EntProtoId proto = central ? CentralBoard : $"{CentralBoard}{contractor.Board}";
            if (!_proto.HasIndex(proto) || BoardSpot(station) is not { } spot)
            {
                Log.Warning($"No place or prototype for the {contractor.Board} contract board on {ToPrettyString(station)}.");
                continue;
            }

            var board = Spawn(proto, spot);
            _transform.AnchorEntity(board);
            Log.Info($"Put up {ToPrettyString(board)} on {ToPrettyString(station)}.");
        }
    }

    private bool HasBoard(EntityUid station, string kind)
    {
        var query = EntityQueryEnumerator<WGContractBoardComponent>();
        while (query.MoveNext(out var uid, out var board))
        {
            if (board.Board == kind && _station.GetOwningStation(uid) == station)
                return true;
        }

        return false;
    }

    /// <summary>
    /// The nearest tile to where the station hands out cargo with a wall behind it and open floor in front and to both
    /// sides, so the board blocks no way through; else the nearest clear tile.
    /// </summary>
    private EntityCoordinates? BoardSpot(EntityUid station)
    {
        if (Anchor(station) is not { } anchor || !TryComp<MapGridComponent>(anchor.EntityId, out var comp))
            return null;

        var grid = anchor.EntityId;
        var start = _map.TileIndicesFor(grid, comp, anchor);
        var seen = new HashSet<Vector2i> { start };
        var queue = new Queue<Vector2i>();
        queue.Enqueue(start);
        while (queue.Count > 0 && seen.Count <= DropSearchTiles)
        {
            var tile = queue.Dequeue();
            if (IsBoardSpot(grid, comp, tile))
                return _map.GridTileToLocal(grid, comp, tile);

            foreach (var direction in new Vector2i[] { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) })
            {
                var next = tile + direction;
                if (!seen.Add(next) || !_map.TryGetTileRef(grid, comp, next, out var tileRef) || _turf.IsSpace(tileRef)
                    || _turf.IsTileBlocked(grid, next, CollisionGroup.Impassable, comp))
                    continue;

                queue.Enqueue(next);
            }
        }

        return anchor;
    }

    private bool IsBoardSpot(EntityUid grid, MapGridComponent comp, Vector2i tile)
    {
        // The board faces south, so its wall is to the north.
        var wall = tile + new Vector2i(0, 1);
        if (!_turf.IsTileBlocked(grid, wall, CollisionGroup.Impassable, comp))
            return false;

        for (var x = -1; x <= 1; x++)
        {
            for (var y = -1; y <= 0; y++)
            {
                if (!IsClearTile(grid, comp, tile + new Vector2i(x, y)))
                    return false;
            }
        }

        // Nor beside or in front of a door.
        for (var x = -2; x <= 2; x++)
        {
            for (var y = -2; y <= 1; y++)
            {
                foreach (var anchored in _map.GetAnchoredEntities(grid, comp, tile + new Vector2i(x, y)))
                {
                    if (HasComp<DoorComponent>(anchored))
                        return false;
                }
            }
        }

        return true;
    }
}
