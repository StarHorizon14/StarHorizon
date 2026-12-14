using System.Linq;
using Content.Client._WG.CombatConsole;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._Horizon.Shuttles.UI;

/// <summary>
/// The look of the ship consoles: the flat dark cards of the map page, with the instrument console's iron keys and
/// their click sounds.
/// </summary>
public static class HorizonConsoleStyle
{
    private static readonly Color CardFill = Color.FromHex("#0E1218");
    private static readonly Color CardEdge = Color.FromHex("#2A3344");
    private static readonly Color CaptionColor = Color.FromHex("#7E8BA0");
    private static readonly Color TextColor = Color.FromHex("#C5CEDB");
    private static readonly Color MutedColor = Color.FromHex("#8A96A8");

    public static StyleBoxFlat CardBox(int horizontal = 8, int vertical = 5)
    {
        var box = new StyleBoxFlat { BackgroundColor = CardFill, BorderColor = CardEdge, BorderThickness = new Thickness(1) };
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, horizontal);
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, vertical);
        return box;
    }

    /// <summary>Moves the controls into a new card, under an optional caption.</summary>
    public static PanelContainer Card(string? caption, params Control[] controls)
    {
        var body = new BoxContainer { Orientation = BoxContainer.LayoutOrientation.Vertical, SeparationOverride = 3 };
        if (caption != null)
            body.AddChild(new Label { Text = Loc.GetString(caption), FontColorOverride = CaptionColor });
        foreach (var control in controls)
        {
            WGInstrumentTheme.Detach(control);
            body.AddChild(control);
        }

        var card = new PanelContainer { PanelOverride = CardBox(), HorizontalExpand = true };
        card.AddChild(body);
        return card;
    }

    /// <summary>A scrolling column of cards, as wide as the map page's.</summary>
    public static ScrollContainer Column(params Control[] cards)
    {
        var box = new BoxContainer { Orientation = BoxContainer.LayoutOrientation.Vertical, SeparationOverride = 5 };
        foreach (var card in cards)
        {
            box.AddChild(card);
        }

        var scroll = new ScrollContainer
        {
            HScrollEnabled = false,
            VerticalExpand = true,
            MinWidth = 292,
            MaxWidth = 292,
        };
        scroll.AddChild(box);
        return scroll;
    }

    /// <summary>Keeps a toggle's full label width: no rocker switch, for keys that share a row.</summary>
    public static void NoRocker(params Control[] buttons)
    {
        foreach (var button in buttons)
        {
            button.AddStyleClass("WgNoRocker");
        }
    }

    /// <summary>
    /// Turns every captioned button under the control into an iron key and gives sliders their detent sound, including
    /// those added later.
    /// </summary>
    public static void Keys(Control root)
    {
        switch (root)
        {
            case Button { Text: { Length: > 0 } } button:
                WGInstrumentTheme.Switch(button);
                return;
            case CheckBox check:
                WGInstrumentTheme.Switch(check);
                return;
            case Slider slider:
                slider.OnReleased -= WGConsoleAudio.Release;
                slider.OnReleased += WGConsoleAudio.Release;
                return;
        }

        foreach (var child in root.Children.ToArray())
        {
            Keys(child);
        }

        root.OnChildAdded -= Keys;
        root.OnChildAdded += Keys;
    }

    /// <summary>Swaps the metal housings and glass of an instrument page for flat cards and plain text.</summary>
    public static void Flatten(Control root)
    {
        switch (root)
        {
            case BaseButton:
                return;
            case WGInstrumentPanel panel:
                panel.Flat = true;
                panel.PanelOverride = CardBox();
                break;
            case WGGlassReadout readout:
                readout.Flat = true;
                readout.PanelOverride = CardBox();
                break;
            case WGScreenBezel bezel:
                bezel.PanelOverride = CardBox(1, 1);
                break;
            case WGCrtGlass glass:
                glass.Visible = false;
                return;
            case PanelContainer { PanelOverride: WGConsoleFrameStyleBox } frame:
                frame.PanelOverride = CardBox(4, 4);
                break;
            case Label label:
                label.FontOverride = null;
                if (label.FontColorOverride == WGInstrumentTheme.Accent)
                    label.FontColorOverride = CaptionColor;
                else if (label.FontColorOverride == WGInstrumentTheme.Cream)
                    label.FontColorOverride = TextColor;
                else if (label.FontColorOverride == WGInstrumentTheme.Muted)
                    label.FontColorOverride = MutedColor;
                return;
        }

        foreach (var child in root.Children.ToArray())
        {
            Flatten(child);
        }
    }
}
