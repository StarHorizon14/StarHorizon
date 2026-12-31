using Content.Server.Body.Systems;
using Content.Server.Hands.Systems;
using Content.Server.Humanoid;
using Content.Shared._Horizon.Medical.Body;
using Content.Shared._Horizon.Medical.Surgery.Components;
using Content.Shared.Body.Components;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.Hands.Components;
using Content.Shared.Humanoid;
using Content.Shared.Interaction.Components;
using Robust.Server.Containers;
using Robust.Shared.Prototypes;

namespace Content.Server._Horizon.Medical.Limbs;

public sealed partial class LimbSystem //: SharedLimbSystem
{
    [Dependency] private readonly ContainerSystem _containers = null!;
    [Dependency] private readonly BodySystem _body = null!;
    [Dependency] private readonly HandsSystem _hands = null!;
    [Dependency] private readonly HumanoidAppearanceSystem _humanoidAppearanceSystem = null!;
    [Dependency] private readonly MetaDataSystem _metadata = null!;
    [Dependency] private readonly IPrototypeManager _prototype = null!;

    [Dependency] private readonly Content.Server._WG.Augments.WGAugmentSystem _wgAugments = null!; // WOLFGATE(Augments)

    private readonly EntProtoId _virtual = "PartVirtual";

    // StarHorizon: Shitmed attaches and detaches limbs itself (surgery, wounds, gibbing), so what a limb does is hung on
    // the body's part events instead of on this system's own AttachLimb and Amputate.
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<HumanoidAppearanceComponent, BodyPartAddedEvent>(OnPartAdded, after: [typeof(BodySystem)]);
        SubscribeLocalEvent<HumanoidAppearanceComponent, BodyPartRemovedEvent>(OnPartRemoved, after: [typeof(BodySystem)]);
    }

    private void OnPartAdded(Entity<HumanoidAppearanceComponent> body, ref BodyPartAddedEvent args)
    {
        if (TerminatingOrDeleted(body) || TerminatingOrDeleted(args.Part) || HasComp<CustomLimbComponent>(args.Part))
            return;

        AddLimbVisual(body, args.Part);
        AddLimb(body, args.Part);
    }

    private void OnPartRemoved(Entity<HumanoidAppearanceComponent> body, ref BodyPartRemovedEvent args)
    {
        if (TerminatingOrDeleted(body) || TerminatingOrDeleted(args.Part))
            return;

        _wgAugments.OnPartSevered(body, ref args); // WOLFGATE(Augments): warns the owner of paid-for augments
        if (TryComp<CustomLimbComponent>(args.Part, out var virtualLimb))
        {
            AmputateItemLimb(body, args.Part, args.Slot, virtualLimb);
            return;
        }

        RemoveLimbVisual(body, args.Part);
        RemoveLimb(body, args.Part);
    }

    public bool AttachLimb(Entity<HumanoidAppearanceComponent> body, string slot, Entity<BodyPartComponent> part, Entity<BodyPartComponent> limb)
    {
        return _body.AttachPart(part, slot, limb, part.Comp, limb.Comp);
    }

    public bool TryAttachLimb(Entity<HumanoidAppearanceComponent?> body, string slot, Entity<BodyPartComponent> part, Entity<BodyPartComponent> limb)
    {
        if (!Resolve(body.Owner, ref body.Comp, false))
            return false;

        return AttachLimb((body.Owner, body.Comp), slot, part, limb);
    }

    public bool AttachItem(EntityUid body, string slot, Entity<BodyPartComponent> part, Entity<MetaDataComponent> item)
    {
        var marker = EnsureComp<CustomLimbMarkerComponent>(item);

        var virtualItem = Spawn(_virtual);
        var virtualBodyPart = EnsureComp<BodyPartComponent>(virtualItem);
        var virtualCustomLimb = EnsureComp<CustomLimbComponent>(virtualItem);
        _metadata.SetEntityName(virtualItem, item.Comp.EntityName);

        marker.VirtualPart = virtualItem;
        virtualCustomLimb.Item = item;

        virtualBodyPart.PartType = BodyParts.GetBodyPart(slot);
        virtualBodyPart.Symmetry = slot.StartsWith("left") ? BodyPartSymmetry.Left
            : slot.StartsWith("right") ? BodyPartSymmetry.Right : BodyPartSymmetry.None;

        if (!_body.AttachPart(part, slot, virtualItem, part.Comp, virtualBodyPart))
        {
            QueueDel(virtualItem);
            return false;
        }
        AddItemLimb(body, slot, item);
        AddItemHand(body, item, SharedBodySystem.GetPartSlotContainerId(slot));
        return true;
    }

    public void Amputate(Entity<TransformComponent, HumanoidAppearanceComponent, BodyComponent> body, Entity<TransformComponent, MetaDataComponent, BodyPartComponent> limb)
    {
        if (!_containers.TryGetContainingContainer((limb.Owner, limb.Comp1, limb.Comp2), out var container)
         || _body.GetParentPartAndSlotOrNull(limb.Owner) is null)
            return;

        _containers.Remove(limb.Owner, container, destination: body.Comp1.Coordinates);
    }

    public bool TryAmputate(Entity<TransformComponent?, HumanoidAppearanceComponent?, BodyComponent?> body, Entity<TransformComponent?, MetaDataComponent?, BodyPartComponent?> limb)
    {
        if (!Resolve(body.Owner, ref body.Comp1, ref body.Comp2, ref body.Comp3, false))
            return false;

        if (!Resolve(limb.Owner, ref limb.Comp1, ref limb.Comp2, ref limb.Comp3, false))
            return false;

        Amputate((body.Owner, body.Comp1, body.Comp2, body.Comp3), (limb.Owner, limb.Comp1, limb.Comp2, limb.Comp3));
        return true;
    }

    private void AddItemLimb(EntityUid body, string slot, Entity<MetaDataComponent> item)
    {
        var layer = VisualLayers.GetLayer(slot);
        var visualizer = EnsureComp<CustomLimbVisualizerComponent>(body);
        visualizer.Layers[layer] = GetNetEntity(item);
        Dirty(body, visualizer);
    }

    private void AmputateItemLimb(EntityUid body, EntityUid limb, string containerId, CustomLimbComponent virtualLimb)
    {
        RemoveItemLimb(body, virtualLimb.Item, containerId);

        var visualizer = EnsureComp<CustomLimbVisualizerComponent>(body);

        var layer = VisualLayers.GetLayer(containerId.Replace(SharedBodySystem.PartSlotContainerIdPrefix, string.Empty));
        visualizer.Layers.Remove(layer);
        Dirty(body, visualizer);
        QueueDel(limb);
    }

    private void AddItemHand(EntityUid bodyId, EntityUid itemId, string handId)
    {
        if (!TryComp<HandsComponent>(bodyId, out var hands))
            return;

        if (!itemId.IsValid())
        {
            Log.Debug("no valid item");
            return;
        }

        _hands.AddHand(bodyId, handId, HandLocation.Middle);
        _hands.DoPickup(bodyId, handId, itemId, hands);
        EnsureComp<UnremoveableComponent>(itemId);
    }

    private void RemoveItemLimb(EntityUid bodyId, EntityUid itemId, string handId)
    {
        if (!bodyId.IsValid() || !itemId.IsValid())
            return;

        if (!TryComp<HandsComponent>(bodyId, out var hands)
            || !_hands.TryGetHand(bodyId, handId, out var hand))
            return;

        RemComp<UnremoveableComponent>(itemId);
        _hands.DoDrop(bodyId, handId);
        _hands.RemoveHand(bodyId, handId);
    }
}
