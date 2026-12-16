using Robust.Client.Graphics;

namespace Content.Client._WG.CombatConsole;

/// <summary>StarHorizon: a flat graphite card, or the dark face behind a radar.</summary>
public sealed class WGConsoleFrameStyleBox : StyleBox
{
    private readonly bool _housing;
    private readonly bool _bezel;

    public WGConsoleFrameStyleBox(int padding, bool housing = false, bool bezel = false)
    {
        _housing = housing;
        _bezel = bezel;
        SetContentMarginOverride(Margin.All, padding);
    }

    protected override void DoDraw(DrawingHandleScreen handle, UIBox2 box, float uiScale)
    {
        var skin = WGInstrumentTheme.Skin;
        handle.DrawRect(box, _bezel ? skin.Ink : _housing ? skin.GlassRaised : skin.Glass);
        handle.DrawRect(box, skin.Edge, false);
    }
}
