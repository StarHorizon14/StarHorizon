using Content.Shared._WG.Augments;
using Content.Shared.Body.Components;
using Content.Shared.Humanoid;
using Content.Shared.Preferences;

namespace Content.Server._WG.Augments;

public sealed partial class WGAugmentSystem
{
    [Dependency] private SharedHumanoidAppearanceSystem _humanoid = default!;

    // WG-PORT(TraitLimbs): StarHorizon has neither Bionic Legs nor Prybar Prosthetics, so the limbs those fit are left out.

    /// <summary>
    /// Puts the profile's augments back after its traits ran. A trait that fits its own limbs deletes the old ones with
    /// the hands, feet and implants on them; installing again only adds what is missing.
    /// </summary>
    internal void ReapplyOverTraits(EntityUid body, HumanoidCharacterProfile profile)
    {
        if (WGAugmentRules.ClaimedSlots(profile.TraitPreferences, _proto).Count == 0
            || !TryComp<HumanoidAppearanceComponent>(body, out var humanoid)
            || !TryComp<BodyComponent>(body, out var bodyComp))
            return;

        Apply((body, bodyComp), profile);
        _humanoid.ApplyAugmentVisuals(body, profile, humanoid, keepUnpicked: true);
    }
}
