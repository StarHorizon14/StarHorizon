using System.Linq;
using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;

namespace Content.Client._WG.Stylesheets;

/// <summary>
/// WG-PORT(Stylesheets): Wolfgate's retheme of the whole interface isn't here, only the rules its character studio is
/// drawn with. They match the studio's own style classes, so the rest of the interface keeps its look.
/// Colours, textures and type all come from the <see cref="WolfgateSkin"/> it is built with.
/// </summary>
public sealed partial class StyleWolfgate
{
    private readonly IResourceCache _resCache;
    private readonly WolfgateSkin _skin;
    private readonly StyleRule[] _rules;

    public WolfgateSkin Skin => _skin;

    // Palette shorthands so the rule files read the same whichever skin is active
    private Color Accent => _skin.Accent;
    private Color AccentDim => _skin.AccentDim;
    private Color Text => _skin.Text;
    private Color TextMuted => _skin.TextMuted;
    private Color TextDisabled => _skin.TextDisabled;
    private Color Ink => _skin.Ink;
    private Color Glass => _skin.Glass;
    private Color GlassRaised => _skin.GlassRaised;
    private Color GlassLight => _skin.GlassLight;
    private Color EdgeSoft => _skin.EdgeSoft;
    private Color EdgeLight => _skin.EdgeLight;
    private Color ButtonGoodDefault => _skin.ButtonGoodDefault;
    private Color ButtonGoodHovered => _skin.ButtonGoodHovered;
    private Color ButtonGoodDisabled => _skin.ButtonGoodDisabled;

    public StyleWolfgate(IResourceCache resCache, WolfgateSkin skin)
    {
        _resCache = resCache;
        _skin = skin;
        _rules = CreatorRules();
    }

    /// <summary>Returns the given sheet with the Wolfgate rules appended after it.</summary>
    public Stylesheet Apply(Stylesheet baseSheet)
    {
        return new Stylesheet(baseSheet.Rules.Concat(_rules).ToList());
    }

    /// <summary>Display face for titles and headings.</summary>
    private Font Display(int size)
    {
        return _resCache.GetFont(_skin.DisplayFonts, size);
    }

    private Texture Tex(string name)
    {
        return _resCache.GetTexture(_skin.TexturePath + name);
    }

    /// <summary>Nine-patch box from a skin texture with a uniform patch margin.</summary>
    private StyleBoxTexture Box(string name, float patch)
    {
        var box = new StyleBoxTexture { Texture = Tex(name) };
        box.SetPatchMargin(StyleBox.Margin.All, patch);
        return box;
    }

    private static StyleBoxFlat Flat(Color color, float vertical = 0, float horizontal = 0)
    {
        var box = new StyleBoxFlat { BackgroundColor = color };
        box.SetContentMarginOverride(StyleBox.Margin.Vertical, vertical);
        box.SetContentMarginOverride(StyleBox.Margin.Horizontal, horizontal);
        return box;
    }
}
