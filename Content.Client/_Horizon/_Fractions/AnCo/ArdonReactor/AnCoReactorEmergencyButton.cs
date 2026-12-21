using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>Большая красная кнопка аварийного отключения.</summary>
public sealed class AnCoReactorEmergencyButton : Button
{
    private static readonly Color Fill = Color.FromHex("#8b0000");
    private static readonly Color FillHover = Color.FromHex("#b30000");

    public AnCoReactorEmergencyButton()
    {
        Label.FontOverride = AnCoConsoleTheme.Mono(18);
        Label.HorizontalAlignment = HAlignment.Center;
        ApplyMode();
    }

    protected override void DrawModeChanged()
    {
        base.DrawModeChanged();
        ApplyMode();
    }

    private void ApplyMode()
    {
        // См. AnCoConsoleButton: базовый конструктор вызывает DrawModeChanged() раньше, чем создан Label.
        if (Label == null!)
            return;

        var (background, border, text) = DrawMode switch
        {
            DrawModeEnum.Hover => (FillHover, AnCoConsoleTheme.Danger, AnCoConsoleTheme.Highlight),
            DrawModeEnum.Pressed => (AnCoConsoleTheme.Danger, AnCoConsoleTheme.Highlight, AnCoConsoleTheme.Background),
            DrawModeEnum.Disabled => (AnCoConsoleTheme.Panel, AnCoConsoleTheme.Muted, AnCoConsoleTheme.Disabled),
            _ => (Fill, AnCoConsoleTheme.Danger, AnCoConsoleTheme.Highlight),
        };

        var box = AnCoConsoleTheme.Box(background, border, 6);
        box.BorderThickness = new Thickness(2);
        StyleBoxOverride = box;
        Label.FontColorOverride = text;
    }
}
