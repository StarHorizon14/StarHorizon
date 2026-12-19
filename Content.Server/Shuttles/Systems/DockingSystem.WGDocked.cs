namespace Content.Server.Shuttles.Systems;

// WOLFGATE(Encounters): Mono's docked-grid check, which encounters and crew pilots use
public sealed partial class DockingSystem
{
    /// <summary>
    /// Mono: Checks if two grids are docked together by examining if any docking port on gridA is connected to any docking port on gridB.
    /// </summary>
    public bool AreGridsDocked(EntityUid gridA, EntityUid gridB)
    {
        foreach (var dockA in GetDocks(gridA))
        {
            if (!dockA.Comp.Docked || dockA.Comp.DockedWith == null)
                continue;

            if (Transform(dockA.Comp.DockedWith.Value).GridUid == gridB)
                return true;
        }

        return false;
    }
}
