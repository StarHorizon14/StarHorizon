using Content.Server.Atmos.Components;

namespace Content.Server.Atmos.EntitySystems;

public sealed partial class AtmosphereSystem
{
    /// <summary>Runs <c>fixgridatmos</c> on a grid with an atmosphere, for Shipmaster's repair.</summary>
    public void WgFixGridAtmos(EntityUid grid)
    {
        if (!HasComp<GridAtmosphereComponent>(grid))
            return;

        var id = GetNetEntity(grid).ToString();
        FixGridAtmosCommand(_consoleHost.LocalShell, id, new[] { id });
    }
}
