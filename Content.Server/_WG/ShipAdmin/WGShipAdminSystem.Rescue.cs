using Content.Server._WG.Tether;
using Content.Server._WG.TractorBeam;
using Content.Server.Shuttles.Components;
using Content.Shared._WG.Tether;
using Content.Shared._WG.TractorBeam;
using Content.Shared.Database;
using Robust.Shared.Player;

namespace Content.Server._WG.ShipAdmin;

public sealed partial class WGShipAdminSystem
{
    [Dependency] private RopeSystem _ropes = default!;
    [Dependency] private TractorBeamSystem _tractors = default!;

    // WG-PORT(Planets): planets aren't ported, so no ship is ever on one and none is sent back to orbit.
    public bool IsOnPlanet(EntityUid grid) => false;

    /// <summary>Breaks the ropes and harpoons tying the ship to anything, and lets go of tractor beams on it or from it.</summary>
    private void ReleaseBindings(EntityUid grid)
    {
        var ropes = new List<EntityUid>();
        var ropeQuery = EntityQueryEnumerator<RopeComponent>();
        while (ropeQuery.MoveNext(out var uid, out var rope))
        {
            if (OnGrid(rope.BodyA, grid) || OnGrid(rope.BodyB, grid))
                ropes.Add(uid);
        }

        foreach (var rope in ropes)
            _ropes.BreakRope(rope);

        var beams = EntityQueryEnumerator<TractorBeamEmitterComponent, TransformComponent>();
        while (beams.MoveNext(out var uid, out var beam, out var xform))
        {
            if (beam.Target is not { } target)
                continue;

            if (xform.GridUid == grid || beam.SourceGrid == grid || OnGrid(target, grid))
                _tractors.Release(uid, beam);
        }
    }

    private bool OnGrid(EntityUid? uid, EntityUid grid)
    {
        return uid is { } ent && (ent == grid || CompOrNull<TransformComponent>(ent)?.GridUid == grid);
    }
}
