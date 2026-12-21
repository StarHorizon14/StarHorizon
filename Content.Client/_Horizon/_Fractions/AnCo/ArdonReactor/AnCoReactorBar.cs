using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>Плоская горизонтальная шкала в стиле консоли АнКо.</summary>
public sealed class AnCoReactorBar : Control
{
    public float Value;
    public Color FillColor = AnCoConsoleTheme.Heading;

    public AnCoReactorBar()
    {
        MinHeight = 10;
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        var box = PixelSizeBox;
        handle.DrawRect(box, AnCoConsoleTheme.MapBackground);

        var inset = MathF.Max(1f, 2f * UIScale);
        var inner = new UIBox2(box.Left + inset, box.Top + inset, box.Right - inset, box.Bottom - inset);
        var width = inner.Width * Math.Clamp(Value, 0f, 1f);
        if (width > 0)
            handle.DrawRect(new UIBox2(inner.Left, inner.Top, inner.Left + width, inner.Bottom), FillColor);

        handle.DrawRect(box, AnCoConsoleTheme.Border, false);
    }
}
