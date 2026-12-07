using System.Numerics;
using Content.Shared._Horizon.Mirage;
using Robust.Client.ComponentTrees;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Client._Horizon.Mirage;

/// <summary>
/// Draws mirages as an "inverted camera": instead of rendering the target area into its own viewport every frame
/// (a full extra render pass with lighting per border), the tiles and sprites around the target are drawn straight
/// into the current viewport, moved over to the border by the matrix <c>inverse(target) * border</c>.
/// Only borders that are actually on screen cost anything, and the cost is a couple of tree lookups plus the draw calls.
/// Drawn below entities, so the viewer's own lighting and FOV apply to the mirage like to anything else at the border.
/// </summary>
public sealed class MirageBorderOverlay : Overlay
{
    private readonly IEntityManager _entManager;
    private readonly IMapManager _mapManager;
    private readonly ITileDefinitionManager _tileDefs;
    private readonly IResourceCache _cache;
    private readonly SharedTransformSystem _transform;
    private readonly SharedMapSystem _map;
    private readonly SpriteSystem _sprite;
    private readonly SpriteTreeSystem _spriteTree;

    private List<Entity<MapGridComponent>> _grids = new();
    private readonly List<Entity<SpriteComponent, TransformComponent>> _sprites = new();
    private readonly List<MirageSprite> _drawList = new();
    private readonly Dictionary<int, Texture?> _tileTextures = new();

    public override OverlaySpace Space => OverlaySpace.WorldSpaceBelowEntities;

    public MirageBorderOverlay(IEntityManager entManager)
    {
        _entManager = entManager;
        _mapManager = IoCManager.Resolve<IMapManager>();
        _tileDefs = IoCManager.Resolve<ITileDefinitionManager>();
        _cache = IoCManager.Resolve<IResourceCache>();
        _transform = entManager.System<SharedTransformSystem>();
        _map = entManager.System<SharedMapSystem>();
        _sprite = entManager.System<SpriteSystem>();
        _spriteTree = entManager.System<SpriteTreeSystem>();
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        var handle = args.WorldHandle;
        var eyeRot = args.Viewport.Eye?.Rotation ?? Angle.Zero;
        var xformQuery = _entManager.GetEntityQuery<TransformComponent>();

        var query = _entManager.EntityQueryEnumerator<MirageBorderComponent, TransformComponent>();
        while (query.MoveNext(out _, out var border, out var xform))
        {
            if (xform.MapID != args.MapId
                || border.Target is not { } target
                || !xformQuery.TryGetComponent(target, out var targetXform)
                || targetXform.MapID == MapId.Nullspace)
            {
                continue;
            }

            var size = Vector2.Clamp(border.Size, Vector2.One, new Vector2(SharedMirageBorderSystem.MaxSize));
            var area = Box2.CenteredAround(border.Offset, size);

            // Cull borders that are not on screen, they cost nothing.
            var (borderPos, borderRot) = _transform.GetWorldPositionRotation(xform);
            var borderBounds = new Box2Rotated(area.Translated(borderPos), borderRot, borderPos);
            if (!args.WorldAABB.Intersects(borderBounds.CalcBoundingBox()))
                continue;

            var (targetPos, targetRot) = _transform.GetWorldPositionRotation(targetXform);
            var targetInv = Matrix3Helpers.CreateInverseTransform(targetPos, targetRot);
            // target world -> target local -> border world. The "inverted camera".
            var mirage = Matrix3x2.Multiply(targetInv, Matrix3Helpers.CreateTransform(borderPos, borderRot));
            var targetBounds = new Box2Rotated(area.Translated(targetPos), targetRot, targetPos);

            DrawTiles(handle, targetXform.MapID, targetBounds, area, targetInv, mirage);
            DrawSprites(handle, targetXform.MapID, targetBounds, area, targetInv, mirage, borderRot - targetRot, eyeRot);
        }

        handle.SetTransform(Matrix3x2.Identity);
    }

    private void DrawTiles(DrawingHandleWorld handle, MapId mapId, Box2Rotated bounds, Box2 area, Matrix3x2 targetInv, Matrix3x2 mirage)
    {
        var worldAABB = bounds.CalcBoundingBox();

        _grids.Clear();
        _mapManager.FindGridsIntersecting(mapId, bounds, ref _grids, approx: true, includeMap: true);

        foreach (var grid in _grids)
        {
            var gridMatrix = _transform.GetWorldMatrix(grid.Owner);
            var gridToTargetLocal = Matrix3x2.Multiply(gridMatrix, targetInv);
            handle.SetTransform(Matrix3x2.Multiply(gridMatrix, mirage));

            var tileSize = grid.Comp.TileSize;
            var enumerator = _map.GetTilesEnumerator(grid.Owner, grid.Comp, worldAABB);
            while (enumerator.MoveNext(out var tileRef))
            {
                var tile = tileRef.Tile;
                var local = (Vector2) tileRef.GridIndices * tileSize;

                // Whole tiles only, like the tgstation mirage.
                if (!area.Contains(Vector2.Transform(local + new Vector2(tileSize / 2f), gridToTargetLocal)))
                    continue;

                if (GetTileTexture(tile.TypeId) is not { } texture)
                    continue;

                // Tile variants sit side by side in one strip of square frames.
                var frame = texture.Height;
                var variant = tile.Variant * frame < texture.Width ? tile.Variant : 0;
                var subRegion = new UIBox2(variant * frame, 0, (variant + 1) * frame, frame);

                handle.DrawTextureRectRegion(texture, new Box2(local, local + new Vector2(tileSize)), subRegion: subRegion);
            }
        }
    }

    private Texture? GetTileTexture(int tileId)
    {
        if (_tileTextures.TryGetValue(tileId, out var texture))
            return texture;

        texture = null;
        if (_tileDefs.TryGetDefinition(tileId, out var def) && def.Sprite is { } sprite)
        {
            try
            {
                texture = _cache.GetResource<TextureResource>(sprite).Texture;
            }
            catch (Exception)
            {
                texture = null;
            }
        }

        _tileTextures[tileId] = texture;
        return texture;
    }

    private void DrawSprites(
        DrawingHandleWorld handle,
        MapId mapId,
        Box2Rotated bounds,
        Box2 area,
        Matrix3x2 targetInv,
        Matrix3x2 mirage,
        Angle rotOffset,
        Angle eyeRot)
    {
        _sprites.Clear();
        _drawList.Clear();
        _spriteTree.QueryAabb(_sprites, mapId, bounds);

        foreach (var (uid, sprite, xform) in _sprites)
        {
            if (!sprite.Visible)
                continue;

            var (worldPos, worldRot) = _transform.GetWorldPositionRotation(xform);
            if (!area.Contains(Vector2.Transform(worldPos, targetInv)))
                continue;

            var pos = Vector2.Transform(worldPos, mirage);
            _drawList.Add(new MirageSprite((uid, sprite), pos, worldRot + rotOffset, (eyeRot.RotateVec(pos)).Y));
        }

        _drawList.Sort(static (a, b) =>
        {
            var cmp = a.Sprite.Comp.DrawDepth.CompareTo(b.Sprite.Comp.DrawDepth);
            if (cmp != 0)
                return cmp;

            cmp = a.Sprite.Comp.RenderOrder.CompareTo(b.Sprite.Comp.RenderOrder);
            if (cmp != 0)
                return cmp;

            // Higher on screen is drawn first.
            return b.ScreenY.CompareTo(a.ScreenY);
        });

        foreach (var entry in _drawList)
        {
            _sprite.RenderSprite(entry.Sprite, handle, eyeRot, entry.Rotation, entry.Position);
        }
    }

    private readonly record struct MirageSprite(Entity<SpriteComponent> Sprite, Vector2 Position, Angle Rotation, float ScreenY);
}
