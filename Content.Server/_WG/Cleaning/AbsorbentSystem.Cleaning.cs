using System.Numerics;
using Content.Server._WG.Cleaning;
using Content.Shared.FixedPoint;
using Content.Shared.Fluids;
using Content.Shared.Popups;
using Content.Shared.Timing;
using Content.Shared.Weapons.Melee;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Server.Fluids.EntitySystems;

// WOLFGATE(Cleaning): ported from Wolfgate's AbsorbentSystem.BloodTrail.cs; the blood splats of BloodTrail are left out.
public sealed partial class AbsorbentSystem
{
    [Dependency] private WGDecalCleaningSystem _wgDecalCleaning = default!;
    [Dependency] private SharedAudioSystem _wgAudio = default!;
    [Dependency] private SharedPopupSystem _wgPopups = default!;
    [Dependency] private SharedMeleeWeaponSystem _wgMelee = default!;
    [Dependency] private SharedTransformSystem _wgTransform = default!;
    [Dependency] private SharedMapSystem _wgMap = default!;
    [Dependency] private UseDelaySystem _wgUseDelay = default!;

    /// <summary>
    /// A mop used on bare floor washes the cleanable decals off that tile: footprints, blood and dirt lie where there is
    /// no puddle to mop. Returns true if the mop did anything.
    /// </summary>
    protected override bool WgTryMopFloor(Entity<AbsorbentComponent> ent, EntityUid user, EntityCoordinates location)
    {
        var used = ent.Owner;
        var absorber = ent.Comp;
        if (_wgTransform.GetGrid(location) is not { } gridUid || !TryComp(gridUid, out MapGridComponent? grid))
            return false;

        var tile = _wgMap.GetTileRef(gridUid, grid, location);
        if (!_wgDecalCleaning.HasCleanableDecals(gridUid, grid, tile.GridIndices))
            return false;

        if (!SolutionContainer.TryGetSolution(used, absorber.SolutionName, out var absorberSoln))
            return false;

        if (TryComp<UseDelayComponent>(used, out var useDelay) && _wgUseDelay.IsDelayed((used, useDelay)))
            return true;

        var solution = absorberSoln.Value.Comp.Solution;
        var absorbents = Puddle.GetAbsorbentReagents(solution);
        var available = solution.GetTotalPrototypeQuantity(absorbents);
        if (available == FixedPoint2.Zero)
        {
            _wgPopups.PopupEntity(Loc.GetString("mopping-system-no-water", ("used", used)), user, user);
            return true;
        }

        // The water goes over the tile as it does when mopping a puddle, and what the floor didn't take comes back.
        var water = solution.SplitSolutionWithOnly(FixedPoint2.Min(available, absorber.PickupAmount), absorbents);
        Puddle.DoTileReactions(tile, water);
        // Water only washes blood off by itself; the scrubbing takes the rest.
        var scrubbed = _wgDecalCleaning.CleanTile(gridUid, grid, tile.GridIndices, water.Volume.Float());
        water.RemoveSolution(FixedPoint2.New(scrubbed));
        SolutionContainer.AddSolution(absorberSoln.Value, water);
        SolutionContainer.UpdateChemicals(absorberSoln.Value);

        _wgAudio.PlayPvs(absorber.PickupSound, location);
        if (useDelay != null)
            _wgUseDelay.TryResetDelay((used, useDelay));

        var userXform = Transform(user);
        var localPos = Vector2.Transform(_wgTransform.ToMapCoordinates(location).Position,
            _wgTransform.GetInvWorldMatrix(userXform));
        _wgMelee.DoLunge(user, used, Angle.Zero, userXform.LocalRotation.RotateVec(localPos), null, false);
        return true;
    }
}
