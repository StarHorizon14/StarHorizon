using Content.Client.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Robust.Client.UserInterface.StylesheetHelpers;

namespace Content.Client._WG.Stylesheets;

public sealed partial class StyleWolfgate
{
    public const string StyleClassCreatorCard = "CreatorCard";
    public const string StyleClassCreatorPreview = "CreatorPreview";
    public const string StyleClassCreatorHeading = "CreatorHeading";
    public const string StyleClassCreatorFieldLabel = "CreatorFieldLabel";
    public const string StyleClassCreatorWarning = "CreatorWarning";
    public const string StyleClassCreatorTabs = "CreatorTabs";
    public const string StyleClassCreatorPrimary = "CreatorPrimary";
    public const string StyleClassCreatorToggle = "CreatorToggle";
    public const string StyleClassCreatorSlot = "CreatorSlot";
    public const string StyleClassLinkButton = "LinkButton";
    public const string StyleClassCreatorBackdrop = "CreatorBackdrop";

    /// <summary>Bordered inset for a text field, so an editor reads as a box rather than loose text.</summary>
    public const string StyleClassCreatorInset = "CreatorInset";

    /// <summary>Translucent panel grouping a set of species cards.</summary>
    public const string StyleClassCreatorGroup = "CreatorGroup";

    /// <summary>Card title: the heading font at card scale, keeping the accent colour.</summary>
    public const string StyleClassCreatorCardTitle = "CreatorCardTitle";

    /// <summary>Square button holding one icon: the button face without its text padding.</summary>
    public const string StyleClassCreatorIconButton = "CreatorIconButton";

    /// <summary>Icon inside a creator button, tinted like its text; the disabled form dims with the button.</summary>
    public const string StyleClassCreatorIcon = "CreatorIcon";
    public const string StyleClassCreatorIconDisabled = "CreatorIconDisabled";

    /// <summary>Rules for the character creator: cards, headings, tabs, primary/toggle/link buttons and slot cards.</summary>
    private StyleRule[] CreatorRules()
    {
        var card = new StyleBoxFlat
        {
            BackgroundColor = GlassRaised.WithAlpha(0.85f),
            BorderColor = EdgeSoft,
            BorderThickness = new Thickness(1),
        };
        card.SetContentMarginOverride(StyleBox.Margin.All, 12);

        var preview = Box("window_panel.png", 9);

        var tabActive = new StyleBoxFlat { BackgroundColor = GlassLight, BorderColor = Accent, BorderThickness = new Thickness(0, 0, 0, 2) };
        tabActive.SetContentMarginOverride(StyleBox.Margin.Horizontal, 14);
        tabActive.SetContentMarginOverride(StyleBox.Margin.Vertical, 4);
        var tabInactive = new StyleBoxFlat { BackgroundColor = Glass, BorderColor = EdgeSoft, BorderThickness = new Thickness(0, 0, 0, 1) };
        tabInactive.SetContentMarginOverride(StyleBox.Margin.Horizontal, 14);
        tabInactive.SetContentMarginOverride(StyleBox.Margin.Vertical, 4);

        var linkBox = new StyleBoxFlat { BackgroundColor = Color.White.WithAlpha(0.16f) };
        linkBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, 6);
        linkBox.SetContentMarginOverride(StyleBox.Margin.Vertical, 2);

        var slotBox = Box("panel.png", 9);
        slotBox.SetContentMarginOverride(StyleBox.Margin.All, 4);

        // Inset field: sunken and outlined, so a text editor has an edge.
        var insetBox = new StyleBoxFlat
        {
            BackgroundColor = Ink.WithAlpha(0.55f),
            BorderColor = EdgeSoft,
            BorderThickness = new Thickness(1),
        };
        insetBox.SetContentMarginOverride(StyleBox.Margin.All, 4);

        // Group backpane: a tint rather than a solid card, so the tiles inside still read as the surface.
        var groupBox = new StyleBoxFlat
        {
            BackgroundColor = GlassLight.WithAlpha(0.35f),
            BorderColor = EdgeSoft,
            BorderThickness = new Thickness(1),
        };
        groupBox.SetContentMarginOverride(StyleBox.Margin.All, 10);

        // Icon button: the button face with the text padding taken off, leaving 7px around the icon.
        var iconButton = new StyleBoxTexture { Texture = Tex("button.png") };
        iconButton.SetPatchMargin(StyleBox.Margin.All, 10);
        iconButton.SetPadding(StyleBox.Margin.All, 1);
        iconButton.SetContentMarginOverride(StyleBox.Margin.All, 6);

        return new StyleRule[]
        {
            Element<PanelContainer>().Class(StyleClassCreatorBackdrop)
                .Prop(PanelContainer.StylePropertyPanel, Flat(Ink.WithAlpha(0.94f))),
            Element<PanelContainer>().Class(StyleClassCreatorCard)
                .Prop(PanelContainer.StylePropertyPanel, card),
            Element<PanelContainer>().Class(StyleClassCreatorPreview)
                .Prop(PanelContainer.StylePropertyPanel, preview),
            Element<Label>().Class(StyleClassCreatorHeading)
                .Prop(Label.StylePropertyFont, Display(16))
                .Prop(Label.StylePropertyFontColor, Accent),
            Element<Label>().Class(StyleClassCreatorFieldLabel)
                .Prop(Label.StylePropertyFontColor, TextMuted),
            Element<RichTextLabel>().Class(StyleClassCreatorWarning)
                .Prop(Label.StylePropertyFont, _resCache.NotoStack(size: 10)),
            Element<TabContainer>().Class(StyleClassCreatorTabs)
                .Prop("font", Display(15))
                .Prop("tab-font-color", Text)
                .Prop(TabContainer.StylePropertyTabFontColorInactive, TextMuted)
                .Prop(TabContainer.StylePropertyTabStyleBox, tabActive)
                .Prop(TabContainer.StylePropertyTabStyleBoxInactive, tabInactive),

            // Primary action (save): good-green with a display label
            Element<Button>().Class(StyleClassCreatorPrimary).Pseudo(ContainerButton.StylePseudoClassNormal)
                .Prop(Control.StylePropertyModulateSelf, ButtonGoodDefault),
            Element<Button>().Class(StyleClassCreatorPrimary).Pseudo(ContainerButton.StylePseudoClassHover)
                .Prop(Control.StylePropertyModulateSelf, ButtonGoodHovered),
            Element<Button>().Class(StyleClassCreatorPrimary).Pseudo(ContainerButton.StylePseudoClassDisabled)
                .Prop(Control.StylePropertyModulateSelf, ButtonGoodDisabled),
            Child().Parent(Element<Button>().Class(StyleClassCreatorPrimary)).Child(Element<Label>())
                .Prop(Label.StylePropertyFont, Display(16)),

            // Toggle: lit accent when on
            Element<Button>().Class(StyleClassCreatorToggle).Pseudo(ContainerButton.StylePseudoClassPressed)
                .Prop(Control.StylePropertyModulateSelf, AccentDim),
            Child().Parent(Element<Button>().Class(StyleClassCreatorToggle).Pseudo(ContainerButton.StylePseudoClassPressed)).Child(Element<Label>())
                .Prop(Label.StylePropertyFontColor, Text),

            // Link-style buttons
            Element<Button>().Class(StyleClassLinkButton)
                .Prop(ContainerButton.StylePropertyStyleBox, linkBox),
            Element<Button>().Class(StyleClassLinkButton).Pseudo(ContainerButton.StylePseudoClassNormal)
                .Prop(Control.StylePropertyModulateSelf, Color.Transparent),
            Element<Button>().Class(StyleClassLinkButton).Pseudo(ContainerButton.StylePseudoClassHover)
                .Prop(Control.StylePropertyModulateSelf, Accent),
            Element<Button>().Class(StyleClassLinkButton).Pseudo(ContainerButton.StylePseudoClassPressed)
                .Prop(Control.StylePropertyModulateSelf, AccentDim),
            Element<Button>().Class(StyleClassLinkButton).Pseudo(ContainerButton.StylePseudoClassDisabled)
                .Prop(Control.StylePropertyModulateSelf, Color.Transparent),
            Child().Parent(Element<Button>().Class(StyleClassLinkButton)).Child(Element<Label>())
                .Prop(Label.StylePropertyFontColor, TextMuted),
            Child().Parent(Element<Button>().Class(StyleClassLinkButton).Pseudo(ContainerButton.StylePseudoClassHover)).Child(Element<Label>())
                .Prop(Label.StylePropertyFontColor, Accent),

            // Character slot cards: the selected slot (pressed) is tinted with the selection colour
            Element<ContainerButton>().Class(StyleClassCreatorSlot)
                .Prop(ContainerButton.StylePropertyStyleBox, slotBox),
            Element<ContainerButton>().Class(StyleClassCreatorSlot).Pseudo(ContainerButton.StylePseudoClassNormal)
                .Prop(Control.StylePropertyModulateSelf, EdgeSoft),
            Element<ContainerButton>().Class(StyleClassCreatorSlot).Pseudo(ContainerButton.StylePseudoClassHover)
                .Prop(Control.StylePropertyModulateSelf, EdgeLight),
            Element<ContainerButton>().Class(StyleClassCreatorSlot).Pseudo(ContainerButton.StylePseudoClassPressed)
                .Prop(Control.StylePropertyModulateSelf, AccentDim),
            Element<ContainerButton>().Class(StyleClassCreatorSlot).Pseudo(ContainerButton.StylePseudoClassDisabled)
                .Prop(Control.StylePropertyModulateSelf, Ink),

            Element<PanelContainer>().Class(StyleClassCreatorInset)
                .Prop(PanelContainer.StylePropertyPanel, insetBox),
            Element<PanelContainer>().Class(StyleClassCreatorGroup)
                .Prop(PanelContainer.StylePropertyPanel, groupBox),
            Element<Label>().Class(StyleClassCreatorCardTitle)
                .Prop(Label.StylePropertyFont, Display(13))
                .Prop(Label.StylePropertyFontColor, Accent),
            Element<ContainerButton>().Class(ContainerButton.StyleClassButton).Class(StyleClassCreatorIconButton)
                .Prop(ContainerButton.StylePropertyStyleBox, iconButton),
            Element<TextureRect>().Class(StyleClassCreatorIcon)
                .Prop(Control.StylePropertyModulateSelf, Text),
            Element<TextureRect>().Class(StyleClassCreatorIconDisabled)
                .Prop(Control.StylePropertyModulateSelf, TextDisabled),
        };
    }
}
