using Content.Client.Administration.Managers;
using Content.Client.Gameplay;
using Content.Client.Outline;
using Content.Client.Viewport;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.State;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.CustomControls;
using Robust.Shared.Input;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.Administration.ConsoleEntityPicker;

/// <summary>
///     Пока открыта консоль, объект под курсором обводится зелёным, а клик ЛКМ вставляет его айди в строку консоли.
///     Колесо мыши перебирает все объекты под курсором. Если объектов нет, выбирается грид.
///     Shift+ЛКМ выбирает грид, на котором стоит объект.
///     Выбор объектов доступен только активным администраторам.
///     Клик по варианту в списке автодополнения консоли вставляет его (доступно всем).
/// </summary>
public sealed partial class ConsoleEntityPickerSystem : EntitySystem
{
    [Dependency] private readonly IClientAdminManager _admin = default!;
    [Dependency] private readonly IInputManager _input = default!;
    [Dependency] private readonly SharedMapSystem _mapManager = default!;
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IStateManager _state = default!;
    [Dependency] private readonly IUserInterfaceManager _ui = default!;
    [Dependency] private readonly InteractionOutlineSystem _interactionOutline = default!;

    private static readonly ProtoId<ShaderPrototype> OutlineShader = "SelectionOutline";
    private static readonly Color OutlineColor = Color.Lime;
    private const float OutlineWidth = 2f;

    private DebugConsole? _console;

    /// <summary>Консоль открыта.</summary>
    private bool _consoleOpen;

    /// <summary>Консоль открыта, и игрок - активный администратор.</summary>
    private bool _active;

    /// <summary>Объекты под курсором, сверху вниз.</summary>
    private readonly List<EntityUid> _candidates = new();

    /// <summary>Объект, выбранный колесом мыши. Сохраняется, пока он остаётся под курсором.</summary>
    private EntityUid? _selected;

    private EntityUid? _outlined;
    private ShaderInstance? _shader;
    private int _shaderScale;

    /// <summary>Сущность или грид под курсором, айди которой будет вставлен по клику.</summary>
    public EntityUid? Hovered { get; private set; }

    /// <summary>Объекты под курсором, между которыми можно переключаться колесом мыши.</summary>
    public IReadOnlyList<EntityUid> Candidates => _candidates;

    /// <summary>Индекс <see cref="Hovered"/> в <see cref="Candidates"/>, или -1, если выбран грид.</summary>
    public int HoveredIndex { get; private set; } = -1;

    /// <summary>На <see cref="Hovered"/> наложена обводка шейдером, рамку рисовать не нужно.</summary>
    public bool HoveredOutlined => _outlined != null && _outlined == Hovered;

    public override void Initialize()
    {
        base.Initialize();

        _input.FirstChanceOnKeyEvent += OnFirstChanceKeyEvent;
        ScalingViewport.WheelScrolled += OnWheelScrolled;
        _overlay.AddOverlay(new ConsoleEntityPickerOverlay(this));
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _input.FirstChanceOnKeyEvent -= OnFirstChanceKeyEvent;
        ScalingViewport.WheelScrolled -= OnWheelScrolled;
        _overlay.RemoveOverlay<ConsoleEntityPickerOverlay>();
        SetOutline(null, 1);
        ClearCompletionHover();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        Hovered = null;
        HoveredIndex = -1;

        var console = GetConsole();
        _consoleOpen = console != null && console.Visible && console.IsInsideTree;

        if (_consoleOpen)
            UpdateCompletionHover();
        else
            ClearCompletionHover();

        var active = _consoleOpen && _admin.IsActive();
        if (active != _active)
        {
            _active = active;
            // Штатная обводка при наведении перебивала бы нашу.
            _interactionOutline.SetEnabled(!active);
        }

        if (!active)
        {
            _candidates.Clear();
            _selected = null;
            SetOutline(null, 1);
            return;
        }

        var renderScale = UpdateHovered(_input.IsKeyDown(Keyboard.Key.Shift));
        SetOutline(Hovered, renderScale);
    }

    #region Selection

    /// <returns>Масштаб рендера вьюпорта под курсором.</returns>
    private int UpdateHovered(bool preferGrid)
    {
        _candidates.Clear();

        if (_state.CurrentState is not GameplayStateBase gameplay)
            return 1;

        if (_ui.CurrentlyHovered is not IViewportControl vp || !_input.MouseScreenPosition.IsValid)
            return 1;

        var mapPos = vp.PixelToMap(_input.MouseScreenPosition.Position);
        if (mapPos.MapId == MapId.Nullspace)
            return 1;

        var renderScale = 1;
        if (vp is ScalingViewport svp)
        {
            renderScale = svp.CurrentRenderScale;
            _candidates.AddRange(gameplay.GetClickableEntities(mapPos, svp.Eye));
        }
        else
        {
            _candidates.AddRange(gameplay.GetClickableEntities(mapPos));
        }

        var index = _selected is { } selected ? _candidates.IndexOf(selected) : -1;
        if (index < 0)
        {
            index = 0;
            _selected = null;
        }

        var entity = _candidates.Count > 0 ? _candidates[index] : (EntityUid?) null;

        if (!preferGrid && entity != null)
        {
            Hovered = entity;
            HoveredIndex = index;
            return renderScale;
        }

        if (entity != null && Transform(entity.Value).GridUid is { } entGrid)
            Hovered = entGrid;
        else if (_mapManager.TryFindGridAt(mapPos, out var grid, out _))
            Hovered = grid;

        return renderScale;
    }

    private void OnWheelScrolled(ScalingViewport viewport, GUIMouseWheelEventArgs args)
    {
        if (!_active || _candidates.Count < 2 || HoveredIndex < 0 || args.Delta.Y == 0)
            return;

        // Колесо вниз - следующий объект (ниже в стопке), вверх - предыдущий.
        var step = args.Delta.Y < 0 ? 1 : -1;
        var index = (HoveredIndex + step + _candidates.Count) % _candidates.Count;
        _selected = _candidates[index];
        args.Handle();
    }

    #endregion

    #region Outline

    private void SetOutline(EntityUid? uid, int renderScale)
    {
        // Грид обводится контуром в оверлее.
        if (uid != null && HasComp<Robust.Shared.Map.Components.MapGridComponent>(uid))
            uid = null;

        if (uid == _outlined && (uid == null || renderScale == _shaderScale))
            return;

        ClearOutline();

        if (uid == null || !TryComp(uid, out SpriteComponent? sprite) || sprite.PostShader != null)
            return;

        _shader = _proto.Index(OutlineShader).InstanceUnique();
        _shader.SetParameter("outline_color", OutlineColor);
        _shader.SetParameter("outline_width", OutlineWidth * renderScale);
        _shaderScale = renderScale;

        sprite.PostShader = _shader;
        _outlined = uid;
    }

    private void ClearOutline()
    {
        if (_outlined is { } old && TryComp(old, out SpriteComponent? sprite) && sprite.PostShader == _shader)
            sprite.PostShader = null;

        _shader?.Dispose();
        _shader = null;
        _outlined = null;
    }

    #endregion

    #region Console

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

    private void OnFirstChanceKeyEvent(KeyEventArgs args, KeyEventType type)
    {
        if (type != KeyEventType.Down || args.Key != Keyboard.Key.MouseLeft)
            return;

        if (!_consoleOpen)
            return;

        if (TryClickCompletion())
        {
            args.Handle();
            return;
        }

        if (!_active || Hovered is not { } target || Deleted(target))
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

    #endregion
}
