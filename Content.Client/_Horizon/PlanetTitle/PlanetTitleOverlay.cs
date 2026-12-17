using System.Numerics;
using Content.Client._Horizon.ShiftStartEffect;
using Robust.Client.Audio;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Shared.Enums;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.PlanetTitle;

/// <summary>
/// Название планеты при прилёте на экспедицию: только имя, без фона и остального, печатается по буквам со звуком печати
/// (как заголовок интро в начале смены), затем плавно гаснет.
/// </summary>
public sealed class PlanetTitleOverlay : Overlay
{
    [Dependency] private readonly IAudioManager _audio = default!;
    [Dependency] private readonly IClyde _clyde = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IResourceCache _cache = default!;

    public override OverlaySpace Space => OverlaySpace.ScreenSpace;

    private const float CharsPerSecond = 11f;
    private const float Hold = 2.2f;
    private const float FadeOut = 1f;
    // Центр названия по горизонтали, доля ширины окна.
    private const float CenterX = 0.55f;
    private const float EdgeMargin = 24f;
    // Не чаще ~22 щелчков в секунду.
    private const float TypeSoundInterval = 0.045f;

    /// <summary>Название доиграло, система может убрать оверлей.</summary>
    public bool Finished;

    public readonly string Title;

    private readonly TimeSpan _start;
    private readonly TypingSoundSynth _typing;
    private readonly Font _font;
    private int _typedPrev;
    private TimeSpan _nextSound;

    public PlanetTitleOverlay(string title)
    {
        IoCManager.InjectDependencies(this);
        Title = title.ToUpperInvariant();
        _start = _timing.RealTime;
        _typing = new TypingSoundSynth(_audio, _timing);
        _font = new VectorFont(_cache.GetResource<FontResource>("/Fonts/_Horizon/Pixelizer.ttf"), 56);
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        var t = (float) (_timing.RealTime - _start).TotalSeconds;
        var typeTime = Title.Length / CharsPerSecond;
        var total = typeTime + Hold + FadeOut;
        if (t >= total)
        {
            Finished = true;
            return;
        }

        var typed = Math.Min(Title.Length, (int) (t * CharsPerSecond) + 1);
        var alpha = Math.Clamp((total - t) / FadeOut, 0f, 1f);

        var size = (Vector2) args.ViewportBounds.Size;
        if (_clyde.MainWindow != null)
            size = Vector2.Min(size, (Vector2) _clyde.MainWindow.Size);

        var h = args.ScreenHandle;
        var width = h.GetDimensions(_font, Title, 1f).X;
        // Название намеренно сдвинуто правее центра (так оно выглядело из-за старого бага с размером вьюпорта),
        // но не уходит за правый край окна.
        var x = MathF.Min(size.X * CenterX - width / 2f, size.X - width - EdgeMargin);
        x = MathF.Max(x, EdgeMargin);
        h.DrawString(_font, new Vector2(x, size.Y * 0.4f), Title[..typed], Color.White.WithAlpha(alpha));

        // Щелчок печати на каждый новый символ.
        _typing.Update();
        var now = _timing.RealTime;
        var fresh = typed - _typedPrev;
        _typedPrev = typed;
        if (fresh > 0 && typed <= Title.Length && t < typeTime + 0.1f && now >= _nextSound)
        {
            _typing.Tick();
            _nextSound = now + TimeSpan.FromSeconds(TypeSoundInterval);
        }
    }

    /// <summary>Освобождает звуковые ресурсы, вызывается при удалении оверлея.</summary>
    public void Cleanup()
    {
        _typing.Dispose();
    }
}
