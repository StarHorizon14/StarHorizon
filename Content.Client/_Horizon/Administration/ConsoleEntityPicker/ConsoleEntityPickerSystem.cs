using Content.Client.Gameplay;
using Content.Client.Viewport;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.State;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.CustomControls;
using Robust.Shared.Input;
using Robust.Shared.Map;

namespace Content.Client._Horizon.Administration.ConsoleEntityPicker;

/// <summary>
///     Пока открыта консоль, объект под курсором подсвечивается зелёным, а клик ЛКМ вставляет его айди в строку консоли.
///     Если под курсором нет сущности, выбирается грид. Shift+ЛКМ выбирает грид, на котором стоит сущность.
/// </summary>
public sealed class ConsoleEntityPickerSystem : EntitySystem
{
    [Dependency] private readonly IInputManager _input = default!;
    [Dependency] private readonly IMapManager _mapManager = default!;
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IStateManager _state = default!;
    [Dependency] private readonly IUserInterfaceManager _ui = default!;

    private DebugConsole? _console;

    /// <summary>Сущность или грид под курсором, айди которой будет вставлен по клику.</summary>
    public EntityUid? Hovered { get; private set; }

    public override void Initialize()
    {
        base.Initialize();

        _input.FirstChanceOnKeyEvent += OnFirstChanceKeyEvent;
        _overlay.AddOverlay(new ConsoleEntityPickerOverlay(this));
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _input.FirstChanceOnKeyEvent -= OnFirstChanceKeyEvent;
        _overlay.RemoveOverlay<ConsoleEntityPickerOverlay>();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        Hovered = null;

        var console = GetConsole();
        if (console == null || !console.Visible || !console.IsInsideTree)
            return;

        Hovered = GetHoveredTarget(_input.IsKeyDown(Keyboard.Key.Shift));
    }

    private DebugConsole? GetConsole()
    {
        if (_console is { Disposed: false })
            return _console;

        // Выпадающая консоль добавляется движком прямо в корневой контрол.
        foreach (var child in _ui.RootControl.Children)
        {
            if (child is DropDownDebugConsole dropDown)
                return _console = FindConsole(dropDown);
        }

        return null;
    }

    private static DebugConsole? FindConsole(Control control)
    {
        foreach (var child in control.Children)
        {
            if (child is DebugConsole console)
                return console;

            if (FindConsole(child) is { } found)
                return found;
        }

        return null;
    }

    private EntityUid? GetHoveredTarget(bool preferGrid)
    {
        if (_state.CurrentState is not GameplayStateBase gameplay)
            return null;

        if (_ui.CurrentlyHovered is not IViewportControl vp || !_input.MouseScreenPosition.IsValid)
            return null;

        var mapPos = vp.PixelToMap(_input.MouseScreenPosition.Position);
        if (mapPos.MapId == MapId.Nullspace)
            return null;

        var entity = vp is ScalingViewport svp
            ? gameplay.GetClickedEntity(mapPos, svp.Eye)
            : gameplay.GetClickedEntity(mapPos);

        if (!preferGrid && entity != null)
            return entity;

        if (entity != null && Transform(entity.Value).GridUid is { } entGrid)
            return entGrid;

        if (_mapManager.TryFindGridAt(mapPos, out var grid, out _))
            return grid;

        return null;
    }

    private void OnFirstChanceKeyEvent(KeyEventArgs args, KeyEventType type)
    {
        if (type != KeyEventType.Down || args.Key != Keyboard.Key.MouseLeft)
            return;

        if (Hovered is not { } target || Deleted(target))
            return;

        // Не даём клику уйти в игру (взаимодействие, атака и т.п.) и не снимаем фокус с консоли.
        args.Handle();
        InsertId(target);
    }

    private void InsertId(EntityUid uid)
    {
        if (GetConsole() is not { } console)
            return;

        var bar = console.CommandBar;
        var id = GetNetEntity(uid).ToString();

        // Заменяем уже начатый аргумент целиком, иначе вставляем новый.
        var cursor = bar.CursorPosition;
        var start = cursor;
        while (start > 0 && !char.IsWhiteSpace(bar.Text[start - 1]))
            start--;

        // Не затираем саму команду, если курсор стоит прямо за ней.
        var isCommandName = string.IsNullOrWhiteSpace(bar.Text[..start]) && start != cursor;
        if (isCommandName)
            start = cursor;

        var needSpaceBefore = start > 0 && !char.IsWhiteSpace(bar.Text[start - 1]);
        var hasSpaceAfter = cursor < bar.Text.Length && char.IsWhiteSpace(bar.Text[cursor]);

        bar.CursorPosition = cursor;
        bar.SelectionStart = start;
        bar.InsertAtCursor((needSpaceBefore ? " " : "") + id + (hasSpaceAfter ? "" : " "));
        bar.GrabKeyboardFocus();
    }
}
