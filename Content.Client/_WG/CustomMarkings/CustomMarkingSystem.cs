using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Content.Client._WG.BodyRig;
using Content.Client.Clickable;
using Content.Shared._WG.BodyRig;
using Content.Shared._WG.CustomMarkings;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Markings;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Graphics.RSI;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Client._WG.CustomMarkings;

/// <summary>
/// Where drawings lie on a body, for the character studio's canvas.
/// WG-PORT(CustomMarkings): Wolfgate's players also draw markings for their characters, which the server keeps. That is a
/// module of its own with its own tables, and isn't here: the library stays empty, nothing is saved or worn, and no
/// drawing cuts into a body.
/// </summary>
public sealed class CustomMarkingSystem : EntitySystem
{
    [Dependency] private BodyRigSystem _bodyRig = default!;
    [Dependency] private IClickMapManager _clickMap = default!;
    [Dependency] private MarkingManager _markings = default!;
    [Dependency] private SpriteSystem _sprite = default!;

    /// <summary>The shader a body layer is drawn with while part of it is erased.</summary>
    public static readonly ProtoId<ShaderPrototype> EraseShader = "WolfgateCustomMarkingErase";

    /// <summary>The shaders' parameters: the texture holding the mask, and where the mask lies in it.</summary>
    public const string EraseMaskParameter = "eraseMask";

    public const string EraseUVParameter = "eraseUV";

    private static readonly MarkingCategories[] HairCategories = { MarkingCategories.Hair, MarkingCategories.FacialHair };

    /// <summary>The layers hair, frills and ears are drawn on.</summary>
    private static readonly HumanoidVisualLayers[] HeadLayers =
    {
        HumanoidVisualLayers.FacialHair,
        HumanoidVisualLayers.Hair,
        HumanoidVisualLayers.HeadSide,
        HumanoidVisualLayers.HeadTop,
    };

    #region Left out with the markings

    public IReadOnlyList<CustomMarkingEntry>? Library => Array.Empty<CustomMarkingEntry>();

    public bool BodyReach => false;

    public bool EraseEnabled => false;

    public bool GlowEnabled => false;

#pragma warning disable CS0067 // Raised by what isn't here.
    public event Action<string>? ArtLoaded;

    public event Action? LibraryUpdated;

    public event Action<CustomMarkingSaveResultEvent>? SaveAnswered;
#pragma warning restore CS0067

    public void RequestLibrary()
    {
    }

    public int Save(int id, string name, CustomMarkingPlacement placement, CustomMarkingArt? art, int? slot = null)
    {
        return 0;
    }

    public void SetScope(int id, int? slot)
    {
    }

    public void Delete(int id)
    {
    }

    public void Remember(string hash, CustomMarkingArt art)
    {
    }

    public string? RegisterDraft(CustomMarkingArt art)
    {
        return null;
    }

    public void ForgetDraft(string key)
    {
    }

    public bool TryGetArt(string hash, [NotNullWhen(true)] out RSI? rsi)
    {
        rsi = null;
        return false;
    }

    public bool TryReadArt(string hash, [NotNullWhen(true)] out CustomMarkingArt? art)
    {
        art = null;
        return false;
    }

    public byte[]? GetSections(Entity<SpriteComponent?> sprite, CustomMarkingPlacement placement, int canvas = CustomMarkingRules.FrameSize)
    {
        return null;
    }

    public byte[]? GetBodyMask(Entity<SpriteComponent?> sprite)
    {
        return null;
    }

    public void GetErasable(Entity<SpriteComponent?> sprite, HashSet<int> indices)
    {
        indices.Clear();
    }

    #endregion

    /// <summary>The custom body a humanoid is drawn with now, or null for its species' own.</summary>
    public BodyRigVariant? RigOf(EntityUid uid)
    {
        return _bodyRig.TryGetWorn(uid, out var variant) ? variant : null;
    }

    /// <summary>
    /// Whether art on a canvas of a size is drawn on a humanoid: 32 always, a larger canvas only on a custom body of
    /// that size.
    /// </summary>
    public bool CanWear(EntityUid uid, int canvas)
    {
        return canvas == CustomMarkingRules.FrameSize || RigOf(uid)?.Canvas == canvas;
    }

    /// <summary>
    /// Where the middle of a drawing's canvas sits from the entity's position: on a 64 custom body a 64 drawing
    /// lies on the body's canvas, offset as its composites are; anything else is centred on the entity.
    /// </summary>
    public Vector2 CanvasOffset(EntityUid uid, int canvas)
    {
        return RigOf(uid) is { } rig && rig.Canvas == canvas ? BodyRigSystem.BodyOffset(rig.Rig) : Vector2.Zero;
    }

    /// <summary>
    /// Where a placement goes among a body's layers: just under the first layer that draws over it. Null, for the
    /// top, when the sprite has no such layer.
    /// </summary>
    public int? GetLayerIndex(Entity<SpriteComponent?> sprite, CustomMarkingPlacement placement)
    {
        var rig = RigOf(sprite.Owner) != null;
        int index;
        switch (placement)
        {
            case CustomMarkingPlacement.Behind:
                return rig
                    ? _sprite.LayerMapTryGet(sprite, BodyRigSystem.BehindKey, out index, false) ? index : 0
                    : _sprite.LayerMapTryGet(sprite, HumanoidVisualLayers.Chest, out index, false) ? index : 0;
            case CustomMarkingPlacement.Hair:
                var top = -1;
                foreach (var layer in HeadLayers)
                {
                    if (_sprite.LayerMapTryGet(sprite, layer, out index, false))
                        top = Math.Max(top, index);
                }

                return top < 0 ? null : top + 1;
            case CustomMarkingPlacement.Front:
                if (rig && _bodyRig.TryGetTop(sprite, BodyRigSystem.FrontKey, out index))
                    return index + 1;

                return null;
            default:
                if (rig && _bodyRig.TryGetTop(sprite, BodyRigSystem.BodyKey, out index))
                    return index + 1;

                return _sprite.LayerMapTryGet(sprite, "jumpsuit", out index, false) ? index : null;
        }
    }

    /// <summary>The sprite layers that draw a humanoid's hair and facial hair.</summary>
    public void GetHairLayers(Entity<SpriteComponent?> sprite, HashSet<int> indices)
    {
        indices.Clear();
        if (!TryComp<HumanoidAppearanceComponent>(sprite, out var humanoid))
            return;

        foreach (var category in HairCategories)
        {
            if (!humanoid.MarkingSet.Markings.TryGetValue(category, out var worn))
                continue;

            foreach (var marking in worn)
            {
                if (!_markings.TryGetMarking(marking, out var prototype))
                    continue;

                foreach (var specifier in prototype.Sprites)
                {
                    if (specifier is SpriteSpecifier.Rsi drawn
                        && _sprite.LayerMapTryGet(sprite, $"{prototype.ID}-{drawn.RsiState}", out var index, false))
                        indices.Add(index);
                }
            }
        }
    }

    /// <summary>A custom body's parts in one facing, all of them whether shown or lost, lowest drawn first.</summary>
    internal static int[] RigOrder(BodyRigData rig, int facing)
    {
        var order = new int[rig.Parts.Count];
        for (var i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }

        Array.Sort(order, (a, b) =>
        {
            var pa = rig.Parts[a];
            var pb = rig.Parts[b];
            var depth = pa.Depth[facing].CompareTo(pb.Depth[facing]);
            if (depth != 0)
                return depth;

            var within = pa.Order[facing].CompareTo(pb.Order[facing]);
            return within != 0 ? within : a.CompareTo(b);
        });

        return order;
    }

    /// <summary>
    /// Where a mirror stands to split a body down its middle in one facing, read off the torso: the sum of its
    /// leftmost and rightmost columns, in the form <see cref="CustomMarkingSketch.MirrorAxis"/> takes, on a
    /// drawing's canvas. Null for a body with no torso sprite.
    /// </summary>
    public int? MirrorAxis(Entity<SpriteComponent?> sprite, int facing, int canvas = CustomMarkingRules.FrameSize)
    {
        if (RigOf(sprite.Owner) is { } rig)
            return RigMirrorAxis(rig, facing, canvas);

        if (sprite.Comp is not { } comp
            || !_sprite.LayerMapTryGet(sprite, HumanoidVisualLayers.Chest, out var index, false)
            || comp[index] is not SpriteComponent.Layer layer
            || layer.ActualRsi is not { } rsi
            || !rsi.TryGetState(layer.State, out var state))
            return null;

        var direction = state.RsiDirections == RsiDirectionType.Dir1 ? RsiDirection.South : (RsiDirection) facing;
        var offset = (rsi.Size - new Vector2i(CustomMarkingRules.FrameSize, CustomMarkingRules.FrameSize)) / 2;
        return AxisOf(CustomMarkingRules.FrameSize,
            (x, y) => _clickMap.IsOpaque(rsi, layer.State, direction, 0, new Vector2i(x, y) + offset));
    }

    private static int? RigMirrorAxis(BodyRigVariant rig, int facing, int canvas)
    {
        var torso = rig.Rig.Parts.FindIndex(part => part.Kind == BodyRigKind.Torso);
        if (torso < 0)
            return null;

        // The human frame's corner for 32 art on a 64 body.
        var corner = canvas == rig.Canvas ? 0 : rig.Rig.FrameX;
        return AxisOf(rig.Canvas, (x, y) => BodyRigRules.Opaque(rig.Rig.Parts[torso], rig.Canvas, facing, x, y)) - corner * 2;
    }

    private static int? AxisOf(int size, Func<int, int, bool> opaque)
    {
        int? left = null;
        var right = 0;
        for (var x = 0; x < size; x++)
        {
            for (var y = 0; y < size; y++)
            {
                if (!opaque(x, y))
                    continue;

                left ??= x;
                right = x;
                break;
            }
        }

        return left + right;
    }

    /// <summary>Where a custom body's hair anchor takes art there in a facing, which is nowhere for art elsewhere.</summary>
    internal BodyRigPlace HairPlace(EntityUid uid, CustomMarkingPlacement placement, int canvas, int facing)
    {
        var place = new BodyRigPlace();
        if (placement == CustomMarkingPlacement.Hair && canvas == CustomMarkingRules.FrameSize && RigOf(uid) is { } rig)
            place.Add(rig.Rig.GetAnchor(BodyRigAnchorSlot.Hair), facing);

        return place;
    }
}
