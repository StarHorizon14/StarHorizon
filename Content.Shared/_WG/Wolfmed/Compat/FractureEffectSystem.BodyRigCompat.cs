using Content.Shared.Body.Components;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.Hands.Components;

namespace Content.Shared._Onyx.Wounds;

// What the injuries of a custom body's parts slow: whatever carries it, and whatever holds the item it works with.
public sealed partial class FractureEffectSystem
{
    /// <summary>Whether a part slows the body when hurt.</summary>
    private bool WgMoves(Entity<WoundHostComponent> body, EntityUid part, BodyPartComponent comp)
    {
        return body.Comp.MobilityParts.Contains(comp.PartType)
               || TryComp(body, out BodyComponent? bodyComp) && SharedBodySystem.WgIsMover(bodyComp, part);
    }

    /// <summary>How much an injury of a part counts: as a leg's or an arm's, for what serves as one.</summary>
    private static float WgScale(WoundHostComponent host, BodyPartType type, EffectKind kind)
    {
        if (kind == EffectKind.Mobility && !host.MobilityParts.Contains(type))
            type = BodyPartType.Leg;
        else if (kind == EffectKind.Manipulation && !host.ManipulationParts.Contains(type))
            type = BodyPartType.Arm;

        return host.PartEffectScales.GetValueOrDefault(type, 1f);
    }

    /// <summary>WG-PORT(BodyRig): only a custom body answers this by the part that holds the item.</summary>
    private bool WgTryGetMultiplier(Entity<WoundHostComponent> body, ref GetManipulationDurationMultiplierEvent args) => false;
}
