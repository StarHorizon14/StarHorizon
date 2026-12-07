using System.Numerics;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.ResourceManagement;
using Robust.Shared.Enums;
using Robust.Shared.Map.Components;

namespace Content.Client._Horizon.Administration.ConsoleEntityPicker;

/// <summary>
///     Подсвечивает зелёным сущность или грид, айди которого вставится в консоль по клику, и подписывает его айди у курсора.
/// </summary>
public sealed class ConsoleEntityPickerOverlay : Overlay
{
    [Dependency] private readonly IEntityManager _entManager = default!;
    [Dependency] private readonly IInputManager _input = default!;

    private static readonly Color HighlightColor = Color.Lime;

    private readonly ConsoleEntityPickerSystem _system;
    private readonly SharedTransformSystem _xform;
    private readonly SpriteSystem _sprite;
    private readonly EntityLookupSystem _lookup;
    private readonly Font _font;

    public override OverlaySpace Space => OverlaySpace.WorldSpace | OverlaySpace.ScreenSpace;

    public ConsoleEntityPickerOverlay(ConsoleEntityPickerSystem system)
    {
        IoCManager.InjectDependencies(this);
        _system = system;
        _xform = _entManager.System<SharedTransformSystem>();
        _sprite = _entManager.System<SpriteSystem>();
        _lookup = _entManager.System<EntityLookupSystem>();

        var cache = IoCManager.Resolve<IResourceCache>();
        _font = new VectorFont(cache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Bold.ttf"), 10);

        ZIndex = 200;
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        return _system.Hovered is { } uid && _entManager.EntityExists(uid);
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (_system.Hovered is not { } uid)
            return;

        if (args.Space == OverlaySpace.WorldSpace)
            DrawWorld(args, uid);
        else if (args.Space == OverlaySpace.ScreenSpace)
            DrawScreen(args, uid);
    }

    private void DrawWorld(in OverlayDrawArgs args, EntityUid uid)
    {
        if (!_entManager.TryGetComponent(uid, out TransformComponent? xform) || xform.MapID != args.MapId)
            return;

        var handle = args.WorldHandle;

        if (_entManager.TryGetComponent(uid, out MapGridComponent? grid))
        {
            handle.SetTransform(_xform.GetWorldMatrix(xform));
            handle.DrawRect(grid.LocalAABB, HighlightColor.WithAlpha(0.12f));
            handle.DrawRect(grid.LocalAABB, HighlightColor.WithAlpha(0.9f), false);
            handle.SetTransform(Matrix3x2.Identity);
            return;
        }

        var (worldPos, worldRot) = _xform.GetWorldPositionRotation(xform);
        Box2Rotated box;
        if (_entManager.TryGetComponent(uid, out SpriteComponent? sprite))
            box = _sprite.CalculateBounds((uid, sprite), worldPos, worldRot, args.Viewport.Eye?.Rotation ?? default);
        else
            box = new Box2Rotated(_lookup.GetWorldAABB(uid, xform));

        if (box.Box.Width <= 0f || box.Box.Height <= 0f)
            box = new Box2Rotated(Box2.CenteredAround(worldPos, new Vector2(0.5f, 0.5f)));

        handle.DrawRect(box, HighlightColor.WithAlpha(0.25f));
        handle.DrawRect(box, HighlightColor.WithAlpha(0.9f), false);
    }

    private void DrawScreen(in OverlayDrawArgs args, EntityUid uid)
    {
        var mouse = _input.MouseScreenPosition;
        if (!mouse.IsValid)
            return;

        var netId = _entManager.GetNetEntity(uid);
        var name = _entManager.GetComponentOrNull<MetaDataComponent>(uid)?.EntityName ?? string.Empty;
        var kind = _entManager.HasComponent<MapGridComponent>(uid)
            ? Loc.GetString("console-entity-picker-grid")
            : Loc.GetString("console-entity-picker-entity");

        var text = Loc.GetString("console-entity-picker-label", ("kind", kind), ("id", netId.ToString()), ("name", name));
        var pos = mouse.Position + new Vector2(16, 16);

        args.ScreenHandle.DrawString(_font, pos + Vector2.One, text, Color.Black);
        args.ScreenHandle.DrawString(_font, pos, text, HighlightColor);
    }
}
