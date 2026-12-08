using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;

namespace Content.Client._Horizon.Administration.ConsoleEntityPicker;

/// <summary>
///     Клик ЛКМ по строке в списке автодополнения консоли вставляет этот вариант, как Tab.
///     Строка под курсором подсвечивается зелёным.
/// </summary>
public sealed partial class ConsoleEntityPickerSystem
{
    // Внутренний класс движка, поэтому ищем его по имени.
    private const string CompletionPopupType = "DebugConsoleCompletion";

    // Цвет строки-подсказки к аргументу (не вариант автодополнения).
    private static readonly Color CompletionHintColor = Color.Gray;

    private Popup? _completionPopup;
    private Label? _hoveredCompletion;
    private Color? _hoveredCompletionColor;

    private void UpdateCompletionHover()
    {
        var label = GetHoveredCompletion();
        if (label == _hoveredCompletion)
            return;

        if (_hoveredCompletion != null && !_hoveredCompletion.Disposed)
            _hoveredCompletion.FontColorOverride = _hoveredCompletionColor;

        _hoveredCompletion = label;
        _hoveredCompletionColor = label?.FontColorOverride;

        if (label != null)
            label.FontColorOverride = OutlineColor;
    }

    private void ClearCompletionHover()
    {
        if (_hoveredCompletion != null && !_hoveredCompletion.Disposed)
            _hoveredCompletion.FontColorOverride = _hoveredCompletionColor;

        _hoveredCompletion = null;
        _hoveredCompletionColor = null;
    }

    private Popup? GetCompletionPopup()
    {
        if (_completionPopup is { Disposed: false } cached && cached.Parent == _ui.ModalRoot)
            return cached;

        _completionPopup = null;
        foreach (var child in _ui.ModalRoot.Children)
        {
            if (child is Popup popup && child.GetType().Name == CompletionPopupType)
                return _completionPopup = popup;
        }

        return null;
    }

    /// <summary>Метка с вариантом автодополнения под курсором мыши.</summary>
    private Label? GetHoveredCompletion()
    {
        if (!_input.MouseScreenPosition.IsValid)
            return null;

        if (GetCompletionPopup() is not { Visible: true } popup || popup.ChildCount == 0)
            return null;

        // Popup > PanelContainer > BoxContainer со строками.
        var panel = popup.GetChild(0);
        if (panel.ChildCount == 0 || panel.GetChild(0) is not BoxContainer contents)
            return null;

        var mouse = (Vector2i) _input.MouseScreenPosition.Position;
        foreach (var row in contents.Children)
        {
            if (!row.Visible || !row.GlobalPixelRect.Contains(mouse))
                continue;

            // Строка либо метка, либо BoxContainer: значение - описание.
            var label = row as Label ?? (row.ChildCount > 0 ? row.GetChild(0) as Label : null);
            if (label == null)
                return null;

            // Наша подсветка уже перекрасила метку, смотрим на исходный цвет.
            var color = label == _hoveredCompletion ? _hoveredCompletionColor : label.FontColorOverride;
            return IsCompletionLabel(color) ? label : null;
        }

        return null;
    }

    private static bool IsCompletionLabel(Color? color)
    {
        return color != CompletionHintColor;
    }

    /// <returns>True, если клик пришёлся на вариант автодополнения и он вставлен.</returns>
    private bool TryClickCompletion()
    {
        if (_hoveredCompletion is not { Disposed: false } label || string.IsNullOrEmpty(label.Text))
            return false;

        if (GetConsole() is not { } console)
            return false;

        var bar = console.CommandBar;
        var value = CommandParsing.Escape(label.Text);
        if (value.Contains(' '))
            value = $"\"{value}\"";

        // Заменяем набираемое слово целиком, как это делает Tab.
        var cursor = bar.CursorPosition;
        var start = cursor;
        while (start > 0 && !char.IsWhiteSpace(bar.Text[start - 1]))
            start--;

        var hasSpaceAfter = cursor < bar.Text.Length && char.IsWhiteSpace(bar.Text[cursor]);

        bar.CursorPosition = cursor;
        bar.SelectionStart = start;
        bar.InsertAtCursor(value + (hasSpaceAfter ? "" : " "));
        bar.GrabKeyboardFocus();

        ClearCompletionHover();
        _completionPopup?.Close();
        return true;
    }
}
