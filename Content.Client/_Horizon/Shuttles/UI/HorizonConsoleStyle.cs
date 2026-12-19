using System.Linq;
using Content.Client._WG.CombatConsole;
using Content.Client._WG.Stylesheets;
using Content.Client.UserInterface.Controls;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._Horizon.Shuttles.UI;

/// <summary>
/// The look of the ship consoles: flat warm graphite cards, laid out like the map page, with the instrument console's
/// iron keys and their click sounds.
/// </summary>
public static class HorizonConsoleStyle
{
    // The warm graphite of the retro skin, whichever skin the player picked.
    private static Color PageFill => WolfgateSkins.Retro.Glass;
    private static Color CardFill => WolfgateSkins.Retro.GlassRaised;
    private static Color CardEdge => WolfgateSkins.Retro.Edge;
    private static Color CaptionColor => WolfgateSkins.Retro.TextMuted;
    public static Color TextColor => WolfgateSkins.Retro.Text;
    private static Color MutedColor => WolfgateSkins.Retro.TextMuted;

    /// <summary>Gives a whole console window the look: flat cards, iron keys and a graphite frame.</summary>
    public static void Dress(Control window)
    {
        Flatten(window);
        Keys(window);
        Frame(window);
    }

    /// <summary>Paints a window's own frame and title bar to match its cards.</summary>
    public static void Frame(Control window)
    {
        foreach (var control in WindowParts(window))
        {
            if (control is not PanelContainer panel)
                continue;
            StyleBoxFlat box;
            if (panel.HasStyleClass("AngleRect") || panel.HasStyleClass("windowPanel"))
            {
                // The window's own background is the page; the same class further in boxes a list.
                box = panel.Parent == window
                    ? new StyleBoxFlat { BackgroundColor = PageFill, BorderColor = CardEdge, BorderThickness = new Thickness(1) }
                    : CardBox(4, 4);
            }
            else if (panel.HasStyleClass("WindowHeadingBackground") || panel.HasStyleClass("windowHeader"))
                box = new StyleBoxFlat { BackgroundColor = CardFill };
            else if (panel.HasStyleClass("LowDivider"))
                box = new StyleBoxFlat { BackgroundColor = CardEdge, ContentMarginTopOverride = 1 };
            else
                continue;

            panel.PanelOverride = box;
            // The stock style tints these panels nearly black, which would darken our colours too.
            panel.ModulateSelfOverride = Color.White;
        }
    }

    private static IEnumerable<Control> WindowParts(Control root)
    {
        foreach (var child in root.Children)
        {
            yield return child;
            foreach (var inner in WindowParts(child))
            {
                yield return inner;
            }
        }
    }

    public static StyleBoxFlat CardBox(int horizontal = 8, int vertical = 5)
    {
        var box = new StyleBoxFlat { BackgroundColor = CardFill, BorderColor = CardEdge, BorderThickness = new Thickness(1) };
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, horizontal);
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, vertical);
        return box;
    }

    /// <summary>A sunken face for text fields, logs and bars.</summary>
    private static StyleBoxFlat InputBox(int padding = 5)
    {
        var box = new StyleBoxFlat { BackgroundColor = PageFill, BorderColor = CardEdge, BorderThickness = new Thickness(1) };
        box.SetContentMarginOverride(StyleBox.Margin.All, padding);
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
    /// Turns every captioned button under the control into an iron key and gives sliders their look and sound, including
    /// those added later.
    /// </summary>
    public static void Keys(Control root)
    {
        switch (root)
        {
            case Button { Text: { Length: > 0 } } button:
                // A key clips its caption by default, which lets an auto-sized one shrink to nothing.
                var clip = button.ClipText;
                WGInstrumentTheme.Switch(button);
                button.ClipText = clip;
                return;
            case CheckBox check:
                var clipCheck = check.ClipText;
                WGInstrumentTheme.Switch(check);
                check.ClipText = clipCheck;
                return;
            case CollapsibleHeading heading:
                heading.RemoveStyleClass(ContainerButton.StyleClassButton);
                heading.StyleBoxOverride = new WGConsoleStyleBox("button_up", false, false, compact: true);
                return;
            case Slider slider:
                WGInstrumentTheme.StyleSlider(slider);
                return;
            case OptionButton option:
                option.StyleBoxOverride = new WGConsoleStyleBox("button_up", false, false, compact: true);
                return;
            case LineEdit input:
                var field = InputBox();
                // A number box shares a slider's low row: no vertical padding to cut the digits.
                if (input.Parent is SpinBox)
                    field.SetContentMarginOverride(StyleBox.Margin.Vertical, 1);
                input.StyleBoxOverride = field;
                return;
            case OutputPanel output:
                output.StyleBoxOverride = InputBox();
                break;
            case ProgressBar progress:
                progress.BackgroundStyleBoxOverride = InputBox(1);
                progress.ForegroundStyleBoxOverride = new StyleBoxFlat { BackgroundColor = WolfgateSkins.Retro.Accent };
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
