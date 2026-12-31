using System.Linq;
using Content.Shared._Onyx.Wounds;
using Content.Shared.Body.Components;
using Content.Shared.Body.Part;
using Content.Shared.Hands.Components;

namespace Content.Shared.Body.Systems;

// WG-PORT(BodyRig, Augments): neither module is in StarHorizon. The hooks they left in the Shitmed body code are answered
// here as for a body that is not a custom one, so the hooked files stay the same as Wolfgate's.
public partial class SharedBodySystem
{
    /// <summary>WG-PORT(Augments): set while a part is cut loose for an augment, which never happens here.</summary>
    protected bool WgCuttingLoose => false;

    /// <summary>Whether a body is drawn as a custom one. Never here.</summary>
    public bool WgHasCustomBody(EntityUid uid) => false;

    private bool WgServesAs(Entity<BodyComponent> body, BodyPartType type) => false;

    private bool WgDropWorn(Entity<BodyPartComponent> lost) => false;

    /// <summary>The part of a custom body that is one of its hands. Null for every other body.</summary>
    public EntityUid? WgPartOf(Entity<BodyComponent?> body, string hand) => null;

    /// <summary>The parts a body holds items with that aren't the hand of an arm. None here.</summary>
    public HashSet<EntityUid>? WgGraspers(Entity<BodyComponent> body) => null;

    /// <summary>The power to raise a hand's multiplier to. A human's two hands count in full.</summary>
    public float WgHandShare(EntityUid uid) => 1f;

    /// <summary>What to multiply something each leg adds by.</summary>
    public float WgLegShare(EntityUid uid, BodyComponent body) => 1f;

    /// <summary>Whether a body was made without hands. Never here.</summary>
    public bool WgIsHandless(EntityUid uid) => false;

    private void WgGoOnOneLeg(EntityUid uid, BodyComponent body, ref float walk, ref float sprint, ref float acceleration)
    {
    }

    /// <summary>Whether a part carries the body.</summary>
    public static bool WgIsMover(BodyComponent body, EntityUid part) => body.LegEntities.Contains(part);

    /// <summary>Whether limbs hang from a part.</summary>
    private static bool WgIsTrunk(BodyPartComponent? part) => part?.PartType is BodyPartType.Torso;

    /// <summary>The parts a body holds items with: its hands, and whatever else a custom body holds with.</summary>
    public List<(EntityUid Id, BodyPartComponent Component)> WgHolders(Entity<BodyComponent?> body)
    {
        var holders = new List<(EntityUid Id, BodyPartComponent Component)>();
        if (!Resolve(body, ref body.Comp, logMissing: false))
            return holders;

                foreach (var part in GetBodyChildren(body, body.Comp))
        {
            if (part.Component.PartType == BodyPartType.Hand)
                holders.Add(part);
        }

        return holders;
    }

    /// <summary>The parts that carry a body: its legs, and whatever else a custom body goes on.</summary>
    public List<(EntityUid Id, BodyPartComponent Component)> WgCarriers(Entity<BodyComponent?> body)
    {
        var carriers = new List<(EntityUid Id, BodyPartComponent Component)>();
        if (!Resolve(body, ref body.Comp, logMissing: false))
            return carriers;

        foreach (var part in GetBodyChildren(body, body.Comp))
        {
            if (part.Component.PartType == BodyPartType.Leg || body.Comp.LegEntities.Contains(part.Id))
                carriers.Add(part);
        }

        return carriers;
    }

    /// <summary>Whether a body has as many parts to carry it as it needs to go at full speed, and at least one.</summary>
    public bool WgCarriedWhole(Entity<BodyComponent?> body)
    {
        return Resolve(body, ref body.Comp, logMissing: false)
            && WgCarriers(body).Count >= Math.Max(1, body.Comp.RequiredLegs);
    }

    /// <summary>
    /// The limbs of a body: what hangs from its torso or from a segment, but its head. A hand on an arm and a foot on a
    /// leg are of that limb, not limbs themselves.
    /// </summary>
    public List<(EntityUid Id, BodyPartComponent Component)> WgLimbs(Entity<BodyComponent?> body)
    {
        var limbs = new List<(EntityUid Id, BodyPartComponent Component)>();
        if (!Resolve(body, ref body.Comp, logMissing: false))
            return limbs;

        foreach (var part in GetBodyChildren(body, body.Comp))
        {
            if (part.Component.PartType is BodyPartType.Torso or BodyPartType.Head or BodyPartType.Other)
                continue;

            if (GetParentPartOrNull(part.Id) is { } on && WgIsTrunk(CompOrNull<BodyPartComponent>(on)))
                limbs.Add(part);
        }

        return limbs;
    }

    /// <summary>Whether a part, or anything that hangs from it, holds items.</summary>
    public bool WgHolds(Entity<BodyComponent?> body, EntityUid part)
    {
        var holders = WgHolders(body);
        return GetBodyPartChildren(part).Any(below => holders.Exists(holder => holder.Id == below.Id));
    }

    /// <summary>Whether a part, or anything that hangs from it, carries the body.</summary>
    public bool WgCarries(Entity<BodyComponent?> body, EntityUid part)
    {
        var carriers = WgCarriers(body);
        return GetBodyPartChildren(part).Any(below => carriers.Exists(carrier => carrier.Id == below.Id));
    }

    /// <summary>The hands that hang from an arm, on it or on arms that do.</summary>
    private List<Entity<BodyPartComponent>> WgHandsOf(EntityUid arm)
    {
        return GetBodyPartChildren(arm)
            .Where(part => part.Component.PartType == BodyPartType.Hand)
            .Select(part => new Entity<BodyPartComponent>(part.Id, part.Component))
            .ToList();
    }

    /// <summary>Whether a hand can be used: it works, and so does every arm it hangs from.</summary>
    public bool WgHandWorks(Entity<BodyPartComponent> hand)
    {
        if (!hand.Comp.Enabled)
            return false;

        for (var on = GetParentPartOrNull(hand); on is { } part; on = GetParentPartOrNull(part))
        {
            if (TryComp(part, out BodyPartComponent? comp) && comp.PartType == BodyPartType.Arm && !comp.Enabled)
                return false;
        }

        return true;
    }

    /// <summary>The parts that can come off a body: every one but its torso and head.</summary>
    public List<(EntityUid Id, BodyPartComponent Component)> WgSeverable(Entity<BodyComponent?> body)
    {
        var parts = new List<(EntityUid Id, BodyPartComponent Component)>();
        if (!Resolve(body, ref body.Comp, logMissing: false))
            return parts;

        foreach (var part in GetBodyChildren(body, body.Comp))
        {
            if (part.Component.PartType is not (BodyPartType.Torso or BodyPartType.Head or BodyPartType.Other))
                parts.Add(part);
        }

        return parts;
    }
}
