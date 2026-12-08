using System.Numerics;
using Content.Shared.CCVar;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.Parry;

/// <summary>
/// Хитстоп парирования: мир застывает на последнем кадре, выцветает и вспыхивает белым,
/// от точки удара расходятся кольца и лучи, а потом картинка резко отпускается со вспышкой.
/// </summary>
public sealed class ParryFreezeOverlay : Overlay
{
    private static readonly ProtoId<ShaderPrototype> FreezeShader = "HorizonParryFreeze";

    [Dependency] private readonly IConfigurationManager _cfg = default!;
    [Dependency] private readonly IEntityManager _entMan = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;

    public override OverlaySpace Space => OverlaySpace.WorldSpace;

    private const float FlashTime = 0.3f;
    private const int RayCount = 12;

    private readonly ShaderInstance _shader;

    private TimeSpan _start;
    private float _freezeTime;
    private bool _active;
    private bool _captured;
    private Texture? _frame;
    private MapCoordinates _point;
    private Vector2 _direction;

    public ParryFreezeOverlay()
    {
        IoCManager.InjectDependencies(this);
        // Рисуем поверх остальных мировых оверлеев, чтобы застывший кадр закрывал всё.
        ZIndex = 1000;
        _shader = _proto.Index(FreezeShader).InstanceUnique();
    }

    public void Trigger(MapCoordinates point, Vector2 direction, float freezeTime)
    {
        _start = _timing.RealTime;
        _freezeTime = Math.Clamp(freezeTime, 0.05f, 0.4f);
        _point = point;
        _direction = direction.LengthSquared() > 0.0001f ? direction.Normalized() : Vector2.UnitY;
        _active = true;
        _captured = false;
        _frame = null;
        RequestScreenTexture = !_cfg.GetCVar(CCVars.ReducedMotion);
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        if (!_active)
            return false;

        if ((_timing.RealTime - _start).TotalSeconds > _freezeTime + FlashTime)
        {
            _active = false;
            _frame = null;
            RequestScreenTexture = false;
            return false;
        }

        // Только в собственном окне игрока, не в камерах и консолях.
        if (!_entMan.TryGetComponent(_player.LocalEntity, out EyeComponent? eye) || args.Viewport.Eye != eye.Eye)
            return false;

        return args.MapId == _point.MapId;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        // Первый кадр после удара запоминаем и держим его, пока идёт заморозка.
        if (!_captured && RequestScreenTexture && ScreenTexture != null)
        {
            _frame = ScreenTexture;
            _captured = true;
            RequestScreenTexture = false;
        }

        var handle = args.WorldHandle;
        var t = (float) (_timing.RealTime - _start).TotalSeconds;

        if (t < _freezeTime)
        {
            var progress = t / _freezeTime;

            if (_frame != null)
            {
                _shader.SetParameter("progress", progress);
                handle.UseShader(_shader);
                handle.DrawTextureRectRegion(_frame, args.WorldBounds);
                handle.UseShader(null);
            }
            else
            {
                // Без снимка экрана (reduced motion) — просто белая вспышка.
                handle.DrawRect(args.WorldBounds, Color.White.WithAlpha(0.5f * (1f - progress)));
            }

            DrawImpact(handle, progress, 1f);
            return;
        }

        // Отпускание: короткая белая вспышка и затухающая ударная волна.
        var release = (t - _freezeTime) / FlashTime;
        var fade = 1f - release;
        handle.DrawRect(args.WorldBounds, Color.White.WithAlpha(0.35f * fade * fade));
        DrawImpact(handle, 1f + release, fade);
    }

    /// <summary>
    /// Кольца и лучи от точки парирования. <paramref name="phase"/> растёт от 0 до 2 за весь эффект.
    /// </summary>
    private void DrawImpact(DrawingHandleWorld handle, float phase, float alpha)
    {
        var center = _point.Position;
        var white = Color.White;
        var gold = Color.FromHex("#ffd54a");

        // Ядро удара.
        var core = 0.35f * (1f - MathF.Min(phase, 1f) * 0.6f);
        handle.DrawCircle(center, core, white.WithAlpha(0.9f * alpha));

        // Две расходящиеся ударные волны.
        for (var i = 0; i < 2; i++)
        {
            var radius = 0.3f + (phase - i * 0.25f) * 1.6f;
            if (radius <= 0.3f)
                continue;

            var a = alpha * MathF.Max(0f, 1f - (phase - i * 0.25f) / 2f);
            handle.DrawCircle(center, radius, (i == 0 ? white : gold).WithAlpha(a), filled: false);
            handle.DrawCircle(center, radius + 0.04f, (i == 0 ? white : gold).WithAlpha(a * 0.5f), filled: false);
        }

        // Лучи-вспышка; самый длинный смотрит туда, куда полетел снаряд.
        var baseAngle = _direction.ToAngle();
        for (var i = 0; i < RayCount; i++)
        {
            var angle = baseAngle + Angle.FromDegrees(360.0 / RayCount * i + (i % 2 == 0 ? 0 : 7));
            var dir = angle.ToVec();
            var length = (i == 0 ? 2.6f : i % 2 == 0 ? 1.4f : 0.9f) * MathF.Min(phase * 2f, 1f);
            var start = center + dir * (0.25f + phase * 0.3f);
            var end = start + dir * length;
            handle.DrawLine(start, end, (i == 0 ? white : gold).WithAlpha(alpha * 0.9f));
        }
    }
}
