using System.Numerics;
using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Shared.Utility;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Стержень в окне реактора: спрайт стержня, яркость по состоянию, температура под ним.
/// Отсутствующий стержень - едва видный силуэт, как на макете.
/// </summary>
public sealed class AnCoReactorRodControl : Control
{
    private const float LabelHeight = 16f;

    // Лоток 12x20 (стержень выступает над ним), спрайт стержня 32x32, сам стержень 6x20 с (13,6).
    private static readonly Vector2 Frame = new(12, 20);
    private static readonly UIBox2 RodRegion = new(13, 6, 19, 17);
    private const float Scale = 3f;

    private const string TexturePath = "/Textures/_Horizon/_Fractions/AnCo/Interface/ArdonReactor/";

    private readonly Texture _rod;
    private readonly Texture _empty;
    private AnCoReactorRod? _state;
    private float _warning = 900f;
    private float _time;

    public AnCoReactorRodControl()
    {
        MinSize = new Vector2(Frame.X * 3, Frame.Y * 3 + LabelHeight);
        var cache = IoCManager.Resolve<IResourceCache>();
        _rod = cache.GetResource<RSIResource>("/Textures/_Horizon/_Fractions/AnCo/Objects/Materials/ardon_rod.rsi").RSI["icon"].Frame0;
        _empty = cache.GetResource<TextureResource>(TexturePath + "rod_empty.png");
    }

    public void Update(AnCoReactorRod rod, float warningTemperature)
    {
        _state = rod;
        _warning = warningTemperature;
    }

    protected override void FrameUpdate(Robust.Shared.Timing.FrameEventArgs args)
    {
        base.FrameUpdate(args);
        _time += args.DeltaSeconds;
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        var scale = UIScale;
        var labelHeight = LabelHeight * scale;
        var area = new Vector2(PixelSize.X, PixelSize.Y - labelHeight);

        // Тот же масштаб, что у ползунков (как на макете): целый, минимум 1.
        var factor = MathF.Max(1f, MathF.Floor(Scale * scale));
        var size = Frame * factor;
        var pos = new Vector2(MathF.Floor((area.X - size.X) / 2f), MathF.Floor((area.Y - size.Y) / 2f));
        var box = UIBox2.FromDimensions(pos, size);

        handle.DrawTextureRect(_empty, box, Color.White);

        if (_state is { Present: true } rod)
        {
            // Спрайт стержня АнКо торчит из лотка; при нагреве желтеет, активный слегка пульсирует.
            var heat = Math.Clamp((rod.Temperature - 293.15f) / MathF.Max(1f, _warning - 293.15f), 0f, 1f);
            var pulse = rod.Active ? 0.9f + 0.1f * MathF.Sin(_time * (2f + rod.Activity * 6f)) : 0.7f;
            var tint = Color.InterpolateBetween(Color.White, AnCoConsoleTheme.Warning, heat * 0.5f);
            var rodBox = UIBox2.FromDimensions(box.TopLeft + new Vector2(3, 1) * factor, RodRegion.Size * factor);
            handle.DrawTextureRectRegion(_rod, rodBox, RodRegion, new Color(tint.R * pulse, tint.G * pulse, tint.B * pulse));
        }

        // Подпись под стержнем.
        var font = AnCoConsoleTheme.Mono(11);
        string text;
        Color color;
        if (_state is not { Present: true } r)
        {
            text = Loc.GetString("anco-ardon-reactor-rod-empty");
            color = AnCoConsoleTheme.Muted;
        }
        else
        {
            text = Loc.GetString("anco-ardon-reactor-rod-temp", ("temp", (int) r.Temperature));
            color = r.Temperature >= _warning ? AnCoConsoleTheme.Danger : (r.Active ? AnCoConsoleTheme.Accent : AnCoConsoleTheme.Text);
        }

        var dims = handle.GetDimensions(font, text, scale);
        handle.DrawString(font, new Vector2((PixelSize.X - dims.X) / 2f, PixelSize.Y - labelHeight + (labelHeight - dims.Y) / 2f), text, scale, color);
    }
}
