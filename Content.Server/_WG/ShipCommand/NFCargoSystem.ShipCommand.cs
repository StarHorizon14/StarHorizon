using Content.Server._WG.ShipCommand;

namespace Content.Server._NF.Cargo.Systems;

// WOLFGATE(ShipCommand): StarHorizon sells and orders through the Frontier cargo consoles, so they turn the barred away too.
public sealed partial class NFCargoSystem
{
    [Dependency] private WGShipServiceSystem _wgShipServices = default!;

    /// <summary>True, with a popup, when a cargo console aboard a commanded ship turns the customer away.</summary>
    private bool WgShipRefuses(EntityUid console, EntityUid customer)
    {
        if (!_wgShipServices.Refuses(console, customer, out var reason))
            return false;

        _popup.PopupEntity(reason, console, customer);
        return true;
    }
}
