using System.Numerics;
using Content.Shared._Horizon.StationDeployment.Components;
using Content.Shared.Maps;
using Content.Shared.Tag;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Horizon.StationDeployment;

/// <summary>
/// Placement rules shared by the client hologram and the server, plus keeping the placement camera on its grid.
/// </summary>
public sealed class StationPlacementRulesSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IPrototypeManager _protoMan = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly TagSystem _tag = default!;
    [Dependency] private readonly TurfSystem _turf = default!;

    private static readonly ProtoId<TagPrototype> UnstackableTag = "Unstackable";

    /// <summary>
    /// How far a fixture has to reach into a tile for that tile to count as occupied.
    /// </summary>
    private const float TileMargin = 0.05f;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StationPlacementEyeComponent, ComponentStartup>(OnEyeStartup);
        SubscribeLocalEvent<StationPlacementEyeComponent, MoveEvent>(OnEyeMove);
    }

    // Otherwise flying over space re-parents the camera to the map, fighting the clamp below.
    private void OnEyeStartup(Entity<StationPlacementEyeComponent> ent, ref ComponentStartup args)
    {
        Transform(ent.Owner).GridTraversal = false;
    }

    private void OnEyeMove(Entity<StationPlacementEyeComponent> ent, ref MoveEvent args)
    {
        if (_timing.ApplyingState ||
            ent.Comp.Grid is not { } grid ||
            !TryComp<MapGridComponent>(grid, out var gridComp))
        {
            return;
        }

        var xform = args.Component;
        var local = xform.ParentUid == grid
            ? xform.LocalPosition
            : Vector2.Transform(_transform.GetWorldPosition(xform), _transform.GetInvWorldMatrix(grid));

        var clamped = Vector2.Clamp(local, gridComp.LocalAABB.BottomLeft, gridComp.LocalAABB.TopRight);

        if (xform.ParentUid == grid && clamped == local)
            return;

        _transform.SetCoordinates(ent.Owner, new EntityCoordinates(grid, clamped));
    }

    /// <summary>
    /// Whether the prototype can be turned at all.
    /// </summary>
    public bool CanRotate(EntityPrototype proto)
    {
        return !proto.TryGetComponent<TransformComponent>("Transform", out var xform) || !xform.NoLocalRotation;
    }

    /// <summary>
    /// The tiles covered by the hard fixtures of a prototype placed on <paramref name="origin"/>.
    /// </summary>
    private HashSet<Vector2i> GetFootprint(EntityPrototype proto, Vector2i origin, Angle rotation, out int layer, out int mask)
    {
        layer = 0;
        mask = 0;
        var tiles = new HashSet<Vector2i> { origin };

        if (!proto.TryGetComponent<FixturesComponent>("Fixtures", out var fixtures))
            return tiles;

        var transform = new Robust.Shared.Physics.Transform(Vector2.Zero, (float) rotation.Theta);

        foreach (var fixture in fixtures.Fixtures.Values)
        {
            if (!fixture.Hard)
                continue;

            layer |= fixture.CollisionLayer;
            mask |= fixture.CollisionMask;

            for (var child = 0; child < fixture.Shape.ChildCount; child++)
            {
                var box = fixture.Shape.ComputeAABB(transform, child);
                var minX = (int) MathF.Floor(box.Left + 0.5f + TileMargin);
                var maxX = (int) MathF.Floor(box.Right + 0.5f - TileMargin);
                var minY = (int) MathF.Floor(box.Bottom + 0.5f + TileMargin);
                var maxY = (int) MathF.Floor(box.Top + 0.5f - TileMargin);

                for (var x = minX; x <= maxX; x++)
                {
                    for (var y = minY; y <= maxY; y++)
                    {
                        tiles.Add(origin + new Vector2i(x, y));
                    }
                }
            }
        }

        return tiles;
    }

    /// <summary>
    /// Whether the prototype fits on the tile. <paramref name="ignore"/> is the entity being moved.
    /// </summary>
    public bool CanPlace(EntProtoId protoId, Entity<MapGridComponent> grid, Vector2i origin, Angle rotation, EntityUid? ignore = null)
    {
        if (!_protoMan.TryIndex(protoId, out var proto))
            return false;

        if (!CanRotate(proto))
            rotation = Angle.Zero;

        var unstackable = proto.TryGetComponent<TagComponent>("Tag", out var tags) && _tag.HasTag(tags, UnstackableTag);

        foreach (var tile in GetFootprint(proto, origin, rotation, out var layer, out var mask))
        {
            if (!HasFloor(grid, tile))
                return false;

            var anchored = _map.GetAnchoredEntitiesEnumerator(grid.Owner, grid.Comp, tile);
            while (anchored.MoveNext(out var other))
            {
                if (other == ignore)
                    continue;

                if (HasComp<StationUpgradeEquipmentComponent>(other.Value))
                    return false;

                if (unstackable && _tag.HasTag(other.Value, UnstackableTag))
                    return false;

                if (TryComp<PhysicsComponent>(other.Value, out var body) &&
                    body.CanCollide &&
                    body.Hard &&
                    ((body.CollisionMask & layer) != 0 || (body.CollisionLayer & mask) != 0))
                {
                    return false;
                }
            }
        }

        // Docking ports have to face open space, otherwise nothing could ever dock to them.
        if (proto.Components.ContainsKey("Docking"))
        {
            var facing = rotation.ToWorldVec();
            var front = origin + new Vector2i((int) MathF.Round(facing.X), (int) MathF.Round(facing.Y));

            if (HasFloor(grid, front))
                return false;
        }

        return true;
    }

    private bool HasFloor(Entity<MapGridComponent> grid, Vector2i tile)
    {
        return _map.TryGetTileRef(grid.Owner, grid.Comp, tile, out var tileRef) &&
               !tileRef.Tile.IsEmpty &&
               !_turf.IsSpace(tileRef);
    }

    /// <summary>
    /// Finds installed upgrade equipment of the given prototype covering the tile.
    /// </summary>
    public EntityUid? FindEquipmentAt(EntProtoId protoId, EntityUid grid, Vector2i tile)
    {
        if (!_protoMan.TryIndex(protoId, out var proto))
            return null;

        var query = EntityQueryEnumerator<StationUpgradeEquipmentComponent, TransformComponent, MetaDataComponent>();
        while (query.MoveNext(out var uid, out _, out var xform, out var meta))
        {
            if (xform.GridUid != grid || !xform.Anchored || meta.EntityPrototype?.ID != protoId.Id)
                continue;

            if (!TryComp<MapGridComponent>(grid, out var gridComp))
                return null;

            var origin = _map.TileIndicesFor(grid, gridComp, xform.Coordinates);
            if (GetFootprint(proto, origin, xform.LocalRotation, out _, out _).Contains(tile))
                return uid;
        }

        return null;
    }
}
