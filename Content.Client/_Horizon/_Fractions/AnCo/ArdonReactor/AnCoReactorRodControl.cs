using System.Numerics;
using Content.Client._Horizon._Fractions.AnCo.WeaponCaseHack;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Shared.Utility;

namespace Content.Client._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Стержень в окне реактора: спрайт стержня, яркость по состоянию, температура под ним.
/// Отсутствующий стержень - едва видный силуэт, как на макете.
/// </summary>
public sealed class AnCoReactorRodControl : Control
{
    private static readonly SpriteSpecifier RodSprite =
        new SpriteSpecifier.Rsi(new ResPath("/Textures/_Horizon/_Fractions/AnCo/Objects/Materials/ardon_rod.rsi"), "icon");

    private const float LabelHeight = 16f;

    private readonly Texture _texture;
    private AnCoReactorRod? _rod;
    private float _warning = 900f;
    private float _time;

    public AnCoReactorRodControl()
    {
        MinSize = new Vector2(72, 118);
        _texture = IoCManager.Resolve<IEntityManager>().System<SpriteSystem>().Frame0(RodSprite);
    }

    public void Update(AnCoReactorRod rod, float warningTemperature)
    {
        _rod = rod;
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

        // Целое кратное масштабирование, чтобы пиксель-арт не мылился.
        var texSize = (Vector2) _texture.Size;
        var factor = MathF.Max(1f, MathF.Floor(MathF.Min(area.X / texSize.X, area.Y / texSize.Y)));
        var size = texSize * factor;
        var pos = (area - size) / 2f;
        var box = UIBox2.FromDimensions(pos, size);

        Color modulate;
        if (_rod is not { Present: true } rod)
        {
            modulate = Color.White.WithAlpha(0.12f);
        }
        else if (rod.Active)
        {
            // Активный стержень пульсирует тем быстрее, чем выше распад, и белеет при перегреве.
            var pulse = 0.85f + 0.15f * MathF.Sin(_time * (2f + rod.Activity * 6f));
            var heat = Math.Clamp((rod.Temperature - 293.15f) / MathF.Max(1f, _warning - 293.15f), 0f, 1f);
            modulate = Color.InterpolateBetween(Color.White, AnCoConsoleTheme.Warning, heat * 0.6f);
            modulate = new Color(modulate.R * pulse, modulate.G * pulse, modulate.B * pulse);
        }
        else
        {
            modulate = Color.White.WithAlpha(0.5f);
        }

        handle.DrawTextureRect(_texture, box, modulate);

        // Подпись под стержнем.
        var font = AnCoConsoleTheme.Mono(11);
        string text;
        Color color;
        if (_rod is not { Present: true } r)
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
