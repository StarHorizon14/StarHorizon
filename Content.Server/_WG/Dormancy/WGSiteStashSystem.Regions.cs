using System.Numerics;
using Content.Server.NPC.HTN;
using Content.Shared._NF.Shipyard.Components;
using Robust.Shared.Map.Components;

namespace Content.Server._WG.Dormancy;

/// <summary>
/// WG-PORT(Planets): Wolfgate cuts a formed world into its sites, wrecks, tunnels and city blocks. A map with a biome
/// here has no such record and no edge, so it is cut into squares as NPCs turn up in them, and each camp's ship is added
/// by whoever sets it down.
/// </summary>
public sealed partial class WGSiteStashSystem
{
    /// <summary>Side of a square of open world, in metres, whose roaming mobs sleep together.</summary>
    public const float WildCellSize = 64f;

    private static readonly TimeSpan RegisterEvery = TimeSpan.FromSeconds(5);

    private readonly HashSet<(EntityUid Ground, Vector2i Cell)> _cells = new();
    private TimeSpan _nextRegister;

    /// <summary>Starts watching every square of a planet an NPC stands in.</summary>
    private void RegisterCells()
    {
        if (_timing.CurTime < _nextRegister)
            return;

        _nextRegister = _timing.CurTime + RegisterEvery;
        var query = EntityQueryEnumerator<HTNComponent, TransformComponent>();
        while (query.MoveNext(out _, out _, out var xform))
        {
            if (xform.MapUid is not { } ground || xform.ParentUid != ground || _dormancy.PlanetOf(ground) == null)
                continue;

            var cell = (xform.LocalPosition / WildCellSize).Floored();
            if (!_cells.Add((ground, cell)))
                continue;

            var corner = new Vector2(cell.X, cell.Y) * WildCellSize;
            _regions.Add(new WGStashRegion
            {
                Ground = ground,
                Cell = cell,
                Label = $"wild {cell}",
                Box = new Box2(corner, corner + new Vector2(WildCellSize)),
            });
        }
    }

    /// <summary>Watches a ship set down on a planet, so all of it sleeps while nobody is near.</summary>
    public void RegisterHull(EntityUid hull)
    {
        if (!_enabled
            || !TryComp<MapGridComponent>(hull, out var grid)
            || Transform(hull).MapUid is not { } ground
            || _dormancy.PlanetOf(ground) == null
            || _regions.Exists(region => region.Hull == hull))
            return;

        _regions.Add(new WGStashRegion
        {
            Ground = ground,
            Hull = hull,
            Label = $"ship {ToPrettyString(hull)}",
            Box = _transform.GetWorldMatrix(hull).TransformBox(grid.LocalAABB),
        });
    }

    /// <summary>Whether a ship still lies where it was set down; one a player has bought or flown off is theirs.</summary>
    private bool Lies(EntityUid hull, EntityUid ground)
    {
        return Transform(hull).MapUid == ground && !HasComp<ShuttleDeedComponent>(hull);
    }

    /// <summary>Stops watching a region and wakes what it paused.</summary>
    private void Forget(int index)
    {
        var region = _regions[index];
        WakeAll(region);
        if (region.Hull == null)
            _cells.Remove((region.Ground, region.Cell));

        _regions.RemoveAt(index);
    }
}
