using System.Numerics;
using Content.Client.IconSmoothing; // StarHorizon
using Robust.Client.GameObjects;
using Robust.Client.ResourceManagement; // StarHorizon
using Robust.Shared.Serialization.TypeSerializers.Implementations; // StarHorizon
using Robust.Shared.Utility; // StarHorizon
using Robust.Client.Graphics;
using Robust.Shared.Graphics;
using Robust.Shared.Graphics.RSI; // StarHorizon
using Robust.Shared.Prototypes;

namespace Content.Client.Render3D;

/// <summary>
///     Atlas of wall textures for the raymarcher: one slot per wall prototype, filled from the prototype's icon.
///     Slot 0 is reserved for "no wall"; slots are numbered 1..255 left-to-right, top-to-bottom.
/// </summary>
public sealed class WallAtlas : IDisposable
{
    public const int SlotsPerRow = 16;
    public const int SlotPixels = 32;
    public const int MaxSlots = SlotsPerRow * SlotsPerRow - 1;

    private readonly IClyde _clyde;
    private readonly IPrototypeManager _protos;
    private readonly SpriteSystem _sprite;

    private IRenderTexture? _target;
    private readonly Dictionary<string, int> _slots = new();
    private readonly List<(string Proto, int Slot)> _pending = new();
    private int _next = 1;

    public Texture? Texture => _target?.Texture;

    public WallAtlas(IClyde clyde, IPrototypeManager protos, SpriteSystem sprite)
    {
        _clyde = clyde;
        _protos = protos;
        _sprite = sprite;
    }

    /// <summary>Slot for a wall prototype, allocating (and queueing its icon for drawing) on first use.</summary>
    public int GetSlot(string? protoId)
    {
        if (string.IsNullOrEmpty(protoId))
            return 1;

        if (_slots.TryGetValue(protoId, out var slot))
            return slot;

        // StarHorizon: a diagonal wall stands as a whole block here, and its picture is a half tile triangle, which
        // striped the block; it borrows the picture of its straight wall (WallSolidDiagonal -> WallSolid).
        if (StraightWall(protoId) is { } straight)
        {
            slot = GetSlot(straight);
            _slots[protoId] = slot;
            return slot;
        }

        if (_next > MaxSlots)
        {
            // Out of slots: reuse the first one rather than crash. Wall variety above 255 prototypes doesn't occur.
            _slots[protoId] = 1;
            return 1;
        }

        slot = _next++;
        _slots[protoId] = slot;
        _pending.Add((protoId, slot));
        return slot;
    }

    /// <summary>Draws queued icons into the atlas. Must be called while drawing (inside a control's Draw).</summary>
    public void Flush(DrawingHandleScreen handle)
    {
        if (_target == null)
        {
            var size = SlotsPerRow * SlotPixels;
            _target = _clyde.CreateRenderTarget(
                new Vector2i(size, size),
                new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba8Srgb),
                new TextureSampleParameters { Filter = false },
                "render3d-wall-atlas");

            // Everything pending is (re)drawn into a fresh target, including slots from before it was created.
            _pending.Clear();
            foreach (var (proto, slot) in _slots)
            {
                _pending.Add((proto, slot));
            }
        }

        if (_pending.Count == 0)
            return;

        var pending = _pending.ToArray();
        _pending.Clear();

        // The atlas is persistent: draw only the new slots on top of the existing contents (no clear).
        handle.RenderInRenderTarget(_target, () =>
        {
            foreach (var (protoId, slot) in pending)
            {
                if (!_protos.TryIndex<EntityPrototype>(protoId, out var proto))
                    continue;

                var col = slot % SlotsPerRow;
                var row = slot / SlotsPerRow;
                var dest = UIBox2.FromDimensions(new Vector2(col * SlotPixels, row * SlotPixels), new Vector2(SlotPixels, SlotPixels));

                // StarHorizon: a smoothed wall's icon is the lone piece with a border on every side, which made each
                // wall block look separate; use its fully connected smoothing state instead.
                if (TryGetConnected(proto, out var corners))
                {
                    foreach (var corner in corners)
                    {
                        handle.DrawTextureRect(corner, dest, Color.White);
                    }

                    continue;
                }

                Texture tex;
                try
                {
                    tex = _sprite.Frame0(proto);
                }
                catch (Exception)
                {
                    continue;
                }

                handle.DrawTextureRect(tex, dest, Color.White);
            }
        }, null);
    }

    // StarHorizon: the straight wall a diagonal one is drawn with, if there is one
    private string? StraightWall(string protoId)
    {
        if (!protoId.Contains("Diagonal")
            || !_protos.TryIndex<EntityPrototype>(protoId, out var proto)
            || !proto.TryComp<IconSmoothComponent>(out var smooth, IoCManager.Resolve<IComponentFactory>())
            || smooth.Mode != IconSmoothingMode.Diagonal)
        {
            return null;
        }

        var straight = protoId.Replace("Diagonal", "");
        return _protos.HasIndex<EntityPrototype>(straight) ? straight : null;
    }

    // StarHorizon: the four corner frames of "<base>7" (every neighbour filled) of a corner-smoothed wall.
    private bool TryGetConnected(EntityPrototype proto, out Texture[] corners)
    {
        corners = Array.Empty<Texture>();
        var factory = IoCManager.Resolve<IComponentFactory>();
        if (!proto.TryComp<IconSmoothComponent>(out var smooth, factory)
            || smooth.Mode != IconSmoothingMode.Corners
            || !proto.TryComp<IconComponent>(out var icon, factory))
        {
            return false;
        }

        var path = SpriteSpecifierSerializer.TextureRoot / icon.Icon.RsiPath;
        if (!IoCManager.Resolve<IResourceCache>().TryGetResource<RSIResource>(path, out var rsi)
            || !rsi.RSI.TryGetState(smooth.StateBase + "7", out var state)
            || state.RsiDirections != RsiDirectionType.Dir4)
        {
            return false;
        }

        corners = new[]
        {
            state.GetFrame(RsiDirection.South, 0),
            state.GetFrame(RsiDirection.North, 0),
            state.GetFrame(RsiDirection.East, 0),
            state.GetFrame(RsiDirection.West, 0),
        };
        return true;
    }

    public void Dispose()
    {
        _target?.Dispose();
        _target = null;
        _slots.Clear();
        _pending.Clear();
        _next = 1;
    }
}
