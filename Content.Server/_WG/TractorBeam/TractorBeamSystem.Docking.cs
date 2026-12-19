using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Systems;
using Content.Shared.Shuttles.Components;

namespace Content.Server._WG.TractorBeam;

// StarHorizon: Mono's ShuttleSystem.GetAllDockedShuttlesIgnoringFTLLock is not in this fork, so the walk lives here.
public sealed partial class TractorBeamSystem
{
    [Dependency] private DockingSystem _beamDocking = default!;

    /// <summary>Adds the shuttle and every shuttle docked to it, directly or through others, whatever their FTL lock.</summary>
    private void GetDockedShuttles(EntityUid shuttleUid, HashSet<EntityUid> dockedShuttles)
    {
        if (!dockedShuttles.Add(shuttleUid))
            return;

        foreach (var (_, dock) in _beamDocking.GetDocks(shuttleUid))
        {
            if (!dock.Docked || dock.DockedWith is not { } other)
                continue;

            var grid = Transform(other).ParentUid;
            if (grid.IsValid() && HasComp<ShuttleComponent>(grid))
                GetDockedShuttles(grid, dockedShuttles);
        }
    }
}
