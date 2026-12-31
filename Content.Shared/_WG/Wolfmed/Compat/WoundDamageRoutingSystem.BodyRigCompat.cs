using Content.Shared.Body.Part;

namespace Content.Shared._Onyx.Wounds;

public sealed partial class WoundDamageRoutingSystem
{
    /// <summary>WG-PORT(BodyRig): the share of a custom body's spare limbs. 1 for every body here.</summary>
    private float WgLimbShare(Entity<WoundHostComponent> body) => 1f;

    private static bool IsWgLimb(BodyPartComponent part)
    {
        return part.PartType is not (BodyPartType.Torso or BodyPartType.Head);
    }
}
