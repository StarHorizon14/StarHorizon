using System.Numerics;
using Content.Client.Parallax;
using Content.Client.Parallax.Managers;
using Content.Shared.CCVar;
using Content.Shared.Parallax.Biomes;
using Robust.Client.Graphics;
using Robust.Shared.Graphics;
using Robust.Shared.Map;

namespace Content.Client.Render3D;

// StarHorizon: the map's 2D parallax as the sky seen above and below in space (SS12 only drew procedural stars).
// The layers are drawn, exactly as ParallaxOverlay places them for an eye at the camera, into a square around the
// camera; raymarch.swsl lays that picture on a dome around the camera, so rays that leave the station see it in every
// direction, windows included.
public sealed partial class Render3DViewportControl
{
    private const int SkyPixels = 1536;
    private const float SkySpan = 64f;
    private const float SkyDepth = 8f; // the dome reaches at most SkyDepth / 0.35 = 23 tiles out, inside SkySpan / 2

    private IRenderTexture? _skyTarget;
    private bool _skyValid;

    private void UpdateSky(DrawingHandleScreen screen, MapId mapId)
    {
        _skyValid = false;
        if (!_cfg.GetCVar(CCVars.ParallaxEnabled))
            return;

        var mapSystem = _entMan.System<SharedMapSystem>();
        if (_entMan.HasComponent<BiomeComponent>(mapSystem.GetMapOrInvalid(mapId)))
            return;

        var layers = _entMan.System<ParallaxSystem>().GetParallaxLayers(mapId);
        if (layers.Length == 0)
            return;

        _skyTarget ??= _clyde.CreateRenderTarget(
            new Vector2i(SkyPixels, SkyPixels),
            new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba8Srgb),
            new TextureSampleParameters { Filter = true },
            "render3d-sky");

        var anchor = IoCManager.Resolve<IParallaxManager>().ParallaxAnchor;
        var position = new Vector2(Camera.Head.X, Camera.Head.Y);
        var left = position.X - SkySpan / 2f;
        var bottom = position.Y - SkySpan / 2f;
        var top = position.Y + SkySpan / 2f;
        var right = position.X + SkySpan / 2f;
        const float ppt = SkyPixels / SkySpan;
        var realTime = (float) _timing.RealTime.TotalSeconds;

        // world rectangle -> pixels of the target, north at the top
        UIBox2 ToPixels(Vector2 bl, Vector2 size) => new(
            (bl.X - left) * ppt,
            (top - (bl.Y + size.Y)) * ppt,
            (bl.X + size.X - left) * ppt,
            (top - bl.Y) * ppt);

        screen.RenderInRenderTarget(_skyTarget, () =>
        {
            foreach (var layer in layers)
            {
                var tex = layer.Texture;
                var size = tex.Size / (float) EyeManager.PixelsPerMeter * layer.Config.Scale;
                if (size.X <= 0.01f || size.Y <= 0.01f)
                    continue;

                // same placement as ParallaxOverlay.Draw
                var home = layer.Config.WorldHomePosition + anchor;
                var originBL = (position - home) * layer.Config.Slowness + layer.Config.Scrolling * realTime;
                originBL += home + layer.Config.WorldAdjustPosition - size / 2;

                if (layer.Config.Tiled)
                {
                    var flooredBL = (new Vector2(left, bottom) - originBL) / size;
                    flooredBL = flooredBL.Floored() * size + originBL;
                    for (var x = flooredBL.X; x < right; x += size.X)
                    {
                        for (var y = flooredBL.Y; y < top; y += size.Y)
                        {
                            screen.DrawTextureRect(tex, ToPixels(new Vector2(x, y), size));
                        }
                    }
                }
                else
                {
                    screen.DrawTextureRect(tex, ToPixels(originBL, size));
                }
            }
        }, Color.Black);

        _skyValid = true;
    }

    private void SetSkyParams(ShaderInstance sh)
    {
        if (_skyValid && _skyTarget != null)
        {
            sh.SetParameter("skyTex", _skyTarget.Texture);
            sh.SetParameter("skyParams", new Vector4(Camera.Head.X, Camera.Head.Y, 1f / SkySpan, SkyDepth));
        }
        else
        {
            sh.SetParameter("skyParams", Vector4.Zero);
        }
    }

    private void DisposeSky()
    {
        _skyTarget?.Dispose();
        _skyTarget = null;
        _skyValid = false;
    }
}
