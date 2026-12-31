using Content.Shared._Shitmed.Medical.Surgery.Conditions;

namespace Content.Shared._Shitmed.Medical.Surgery;

public abstract partial class SharedSurgerySystem
{
    /// <summary>Whether a part's stump has to be treated before anything can be attached to it.</summary>
    public bool WgStumpBlocksAttachment(EntityUid part) => WolfmedStumpBlocksAttachment(part);

    /// <summary>Attaches a limb.</summary>
    private void WgAttach(EntityUid body, EntityUid part, string slot, EntityUid limb) => _body.AttachPart(part, slot, limb);

    /// <summary>WG-PORT(BodyRig): only a custom body can lack a place for what a surgery attaches.</summary>
    private bool WgHasNoPlaceFor(EntityUid body, EntityUid part, SurgeryPartRemovedConditionComponent condition) => false;
}
