#if !WG_PORT_WOLFMED
using Content.Shared.Damage;
using Content.Shared.Mobs.Systems;
using Robust.Shared.Map;

namespace Content.Server._WG.NpcCrew.Systems;

/// <summary>
/// WG-PORT(Wolfmed): stands in for Wolfgate's crew medics, whose triage, surgery, autodocs and cloning are built on
/// Wolfmed, Shitmed and Onyx wounds, none of them in StarHorizon. Medics here treat nobody: they keep to their other
/// duties, and the systems asking about care get "no one is being treated". The real system is in the
/// WGCrewMedicSystem*.cs files, behind WG_PORT_WOLFMED.
/// </summary>
public sealed partial class WGCrewMedicSystem : EntitySystem
{
    [Dependency] private MobStateSystem _mobState = default!;

    /// <summary>Where a medic would go next: never, as there is no one he can treat.</summary>
    public bool Destination(EntityUid mob, out EntityCoordinates coordinates)
    {
        coordinates = default;
        return false;
    }

    /// <summary>Does a medic's next step; done at once, as there is none.</summary>
    public bool Perform(EntityUid mob) => true;

    /// <summary>Treats a crewman's own wounds; he has nothing to do it with.</summary>
    public bool TreatSelf(EntityUid uid, DamageableComponent? damageable = null) => false;

    /// <summary>Whether a crewman is down: in crit or dead.</summary>
    public bool IsDown(EntityUid patient) => _mobState.IsIncapacitated(patient);

    /// <summary>Whether a medic has the crewman in hand: never.</summary>
    public bool UnderCare(EntityUid patient) => false;
}
#endif
