using Content.Server.Shuttles.Components;
using Content.Shared.Shuttles.Components;

namespace Content.Server.Shuttles.Systems;

// WOLFGATE(BoardingAction): Mono's walks over docked shuttles. Mono jumps a docked group together unless one of them
// is FTL-locked; StarHorizon undocks everything when a ship jumps (TrySetupFTL), so the group that jumps is the ship.
public sealed partial class ShuttleSystem
{
    /// <summary>
    /// The shuttles that jump with this one: only itself here, as a jump undocks the rest.
    /// </summary>
    public void GetAllDockedShuttles(EntityUid shuttleUid, HashSet<EntityUid> dockedShuttles)
    {
        dockedShuttles.Add(shuttleUid);
    }

    /// <summary>
    /// Recursively gets all shuttles docked to the target shuttle, and those docked to them.
    /// </summary>
    public void GetAllDockedShuttlesIgnoringFTLLock(EntityUid shuttleUid, HashSet<EntityUid> dockedShuttles)
    {
        if (!dockedShuttles.Add(shuttleUid))
            return;

        foreach (var dock in _dockSystem.GetDocks(shuttleUid))
        {
            if (!dock.Comp.Docked || dock.Comp.DockedWith is not { } other)
                continue;

            var dockedGridUid = _transform.GetParentUid(other);
            if (dockedGridUid == EntityUid.Invalid || !HasComp<ShuttleComponent>(dockedGridUid))
                continue;

            GetAllDockedShuttlesIgnoringFTLLock(dockedGridUid, dockedShuttles);
        }
    }
}
