using Content.Shared._Horizon.StationDeployment;
using Robust.Client.Placement;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Client._Horizon.StationDeployment;

/// <summary>
/// Snaps the station upgrade hologram to the station grid's tiles and colours it by the same rules
/// the server checks. Found by the placement manager by type name.
/// </summary>
public sealed class AlignStationUpgrade : PlacementMode
{
    [Dependency] private readonly IEntityManager _entity = default!;

    /// <summary>
    /// The tile under the mouse, even while the hologram is pinned elsewhere.
    /// </summary>
    public EntityCoordinates Cursor;

    public AlignStationUpgrade(PlacementManager pMan) : base(pMan)
    {
        IoCManager.InjectDependencies(this);
        ValidPlaceColor = ValidPlaceColor.WithAlpha(0.6f);
        InvalidPlaceColor = InvalidPlaceColor.WithAlpha(0.6f);
    }

    public override void AlignPlacementMode(ScreenCoordinates mouseScreen)
    {
        if (pManager.Hijack is not StationPlacementHijack hijack ||
            !_entity.TryGetComponent<MapGridComponent>(hijack.Grid, out var grid))
        {
            return;
        }

        var map = _entity.System<SharedMapSystem>();
        var mouse = pManager.EyeManager.PixelToMap(mouseScreen);
        var tile = map.WorldToTile(hijack.Grid, grid, mouse.Position);

        Cursor = map.GridTileToLocal(hijack.Grid, grid, tile);
        MouseCoords = hijack.Pinned ?? Cursor;
    }

    public override bool IsValidPosition(EntityCoordinates position)
    {
        if (pManager.Hijack is not StationPlacementHijack hijack ||
            !_entity.TryGetComponent<MapGridComponent>(hijack.Grid, out var grid) ||
            position.EntityId != hijack.Grid)
        {
            return false;
        }

        var tile = _entity.System<SharedMapSystem>().TileIndicesFor(hijack.Grid, grid, position);
        var rules = _entity.System<StationPlacementRulesSystem>();

        return hijack.Selecting
            ? rules.FindEquipmentAt(hijack.Prototype, hijack.Grid, tile) != null
            : rules.CanPlace(hijack.Prototype, (hijack.Grid, grid), tile, pManager.Direction.ToAngle(), hijack.Moving);
    }
}
