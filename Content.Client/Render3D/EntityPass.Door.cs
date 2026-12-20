using System.Numerics;
using Content.Shared.Doors.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Graphics.RSI;
using Robust.Shared.Timing;

namespace Content.Client.Render3D;

// StarHorizon: sliding doors. A 2D door changes its picture while it opens; in 3D that reads as a flicker in a wall. A door
// that is opening, open or closing is drawn from its closed picture instead, slid open by how far the door has got: an
// airlock parts its two leaves into the walls on its sides, anything else (firelocks, shutters, blast doors) rises into
// the ceiling. The leaves are clipped to the door's own tile, so nothing sticks out where there is no wall to hide it.
public sealed partial class EntityPass
{
    private bool _fxDoorSlide;
    private IGameTiming? _timing;

    private void PrepareDoorSlide(ref EntityDraw3D e, SpriteComponent sprite)
    {
        if (!_fxDoorSlide || _classifier.GetDoor(e.Uid) is not { } door)
            return;

        if (DoorOpenAmount(door) is not { } open)
            return;

        if (!_sprite.LayerMapTryGet((e.Uid, sprite), DoorVisualLayers.Base, out var index, false))
            return;

        var layer = sprite[index];
        if (layer.ActualRsi is not { } rsi || !rsi.TryGetState(door.ClosedSpriteState, out var state))
            return;

        e.DoorClosed = state.GetFrame(RsiDirection.South, 0);
        e.DoorLayerBox = AtlasBounds.Unrotated(layer.CalculateBoundingBox(), sprite.Offset);
        e.DoorOpen = open;
        e.DoorSplit = _entMan.HasComponent<AirlockComponent>(e.Uid);
    }

    /// <summary>How far a moving or open door is open, 0 to 1; null when it stands closed (or welded, denying...).</summary>
    private float? DoorOpenAmount(DoorComponent door)
    {
        _timing ??= IoCManager.Resolve<IGameTiming>();
        switch (door.State)
        {
            case DoorState.Open:
                return 1f;

            case DoorState.Opening:
            {
                var one = (float) door.OpenTimeOne.TotalSeconds;
                var two = (float) door.OpenTimeTwo.TotalSeconds;
                var left = Remaining(door);
                var done = door.Partial ? one + two - left : one - left;
                return one + two <= 0f ? 1f : Math.Clamp(done / (one + two), 0f, 1f);
            }

            case DoorState.Closing:
            {
                var one = (float) door.CloseTimeOne.TotalSeconds;
                var two = (float) door.CloseTimeTwo.TotalSeconds;
                var left = Remaining(door);
                var done = door.Partial ? one + two - left : one - left;
                return one + two <= 0f ? 0f : 1f - Math.Clamp(done / (one + two), 0f, 1f);
            }

            default:
                return null;
        }
    }

    private float Remaining(DoorComponent door)
    {
        if (door.NextStateChange is not { } next)
            return 0f;

        return MathF.Max(0f, (float) (next - _timing!.CurTime).TotalSeconds);
    }

    /// <summary>A door that does not block sight (glass airlocks): its picture has see-through parts.</summary>
    private bool IsGlassDoor(EntityUid uid) => _classifier.GetDoor(uid) is { Occludes: false };

    private void AddSlidingDoor(ref EntityDraw3D e, Vector2 axis, float wallHeight, float atlasSize)
    {
        // the door's own tile of its picture, in the slot of the closed picture (as BuildQuads crops the live one)
        const float px = BillboardAtlas.PixelsPerTile;
        const float inset = 0.5f;
        var crop = AtlasBounds.TileCrop(e.Bounds);
        var slot = e.SlotDoor;
        var u0 = (slot.Left + (crop.Left - e.Bounds.Left) * px + inset) / atlasSize;
        var u1 = (slot.Left + (crop.Right - e.Bounds.Left) * px - inset) / atlasSize;
        var vTop = 1f - (slot.Top + (e.Bounds.Top - crop.Top) * px + inset) / atlasSize;
        var vBot = 1f - (slot.Top + (e.Bounds.Top - crop.Bottom) * px - inset) / atlasSize;

        var pos = e.Pos;
        var open = Math.Clamp(e.DoorOpen, 0f, 1f);
        var blend = IsGlassDoor(e.Uid);

        if (e.DoorSplit)
        {
            // two leaves of half the width each move apart by up to half the width; the part still in the doorway shows
            var s = open * 0.5f;
            var w = 0.5f - s;
            if (w < 0.01f)
                return;

            var uMid = (u0 + u1) * 0.5f;
            var du = (u1 - u0) * s; // the u that has slid into the wall

            // left leaf: doorway [-0.5, -s] shows its picture [s, 0.5]
            AddVerticalFace(pos + axis * (-0.5f + w * 0.5f), axis, w, 0f, wallHeight,
                new Vector2(u0 + du, vTop), new Vector2(uMid, vTop), new Vector2(uMid, vBot), new Vector2(u0 + du, vBot), pos, 1f, blend);
            // right leaf: doorway [s, 0.5] shows its picture [0.5, 1 - s]
            AddVerticalFace(pos + axis * (0.5f - w * 0.5f), axis, w, 0f, wallHeight,
                new Vector2(uMid, vTop), new Vector2(u1 - du, vTop), new Vector2(u1 - du, vBot), new Vector2(uMid, vBot), pos, 1f, blend);
            return;
        }

        // one leaf rises; the doorway [lift, wallHeight] shows the lower part of its picture
        var lift = open * wallHeight;
        if (wallHeight - lift < 0.01f)
            return;

        var vCut = vTop + (vBot - vTop) * open;
        AddVerticalFace(pos, axis, 1f, lift, wallHeight,
            new Vector2(u0, vCut), new Vector2(u1, vCut), new Vector2(u1, vBot), new Vector2(u0, vBot), pos, 1f, blend);
    }
}
