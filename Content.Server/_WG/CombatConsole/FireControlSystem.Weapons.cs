// StarHorizon: the parts of Wolfgate's fire control the combat console reads that this fire control lacks.
using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Server._Mono.SpaceArtillery;
using Content.Shared.Shuttles.Components;
using Content.Shared.Weapons.Ranged;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Shared.Containers;

namespace Content.Server._Mono.FireControl;

public sealed partial class FireControlSystem
{
    [Dependency] private SharedContainerSystem _wgContainers = default!;

    /// <summary>The same grid checks <see cref="FireWeapons"/> makes before firing.</summary>
    public bool CanFireWeapons(EntityUid grid)
    {
        if (TerminatingOrDeleted(grid) || HasComp<FTLComponent>(grid) || HasComp<SpaceArtilleryDisabledGridComponent>(grid))
            return false;

        var gridXform = Transform(grid);
        return gridXform.MapUid == null || !HasComp<SalvageExpeditionComponent>(gridXform.MapUid.Value);
    }

    /// <summary>Rounds left in a weapon, and whether someone has to reload it by hand.</summary>
    private (int? AmmoCount, bool HasManualReload) GetWeaponAmmunitionInfo(EntityUid weapon)
    {
        if (TryComp<BasicEntityAmmoProviderComponent>(weapon, out var basic))
            return (basic.Count, !HasComp<RechargeBasicEntityAmmoComponent>(weapon));

        if (TryComp<BallisticAmmoProviderComponent>(weapon, out var ballistic))
            return (ballistic.Count, ballistic.Cycleable);

        if (HasComp<MagazineAmmoProviderComponent>(weapon) &&
            _wgContainers.TryGetContainer(weapon, "gun_magazine", out var container) &&
            container is ContainerSlot { ContainedEntity: { } magazine })
        {
            if (TryComp<BallisticAmmoProviderComponent>(magazine, out var rounds))
                return (rounds.Count, rounds.Cycleable);

            if (TryComp<BasicEntityAmmoProviderComponent>(magazine, out var loaded))
                return (loaded.Count, !HasComp<RechargeBasicEntityAmmoComponent>(magazine));
        }

        if (HasComp<ProjectileBatteryAmmoProviderComponent>(weapon) || HasComp<HitscanBatteryAmmoProviderComponent>(weapon))
        {
            var count = new GetAmmoCountEvent();
            RaiseLocalEvent(weapon, ref count);
            return (count.Count, true);
        }

        return (null, false);
    }
}
