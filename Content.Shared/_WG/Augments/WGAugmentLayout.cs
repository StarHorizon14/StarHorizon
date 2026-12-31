using Content.Shared._WG.BodyRig;

namespace Content.Shared._WG.Augments;

/// <summary>Where augments go on a custom body: the part that is the limb of each place.</summary>
public static class WGAugmentLayout
{
    /// <summary>How many parts of a custom body hold items beyond a human's two.</summary>
    public static int SpareHands(BodyRigData rig)
    {
        return Math.Max(0, BodyRigRules.Count(rig, BodyRigAbility.Holds) - BodyRigRules.HumanHands);
    }
}
