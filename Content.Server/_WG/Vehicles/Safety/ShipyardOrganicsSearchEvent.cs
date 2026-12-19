namespace Content.Server._WG.Vehicles.Safety;

/// <summary>Raised on each entity aboard a hull by the shipyard's organics check, so a vehicle can name its occupants.</summary>
[ByRefEvent]
public record struct ShipyardOrganicsSearchEvent
{
    /// <summary>Set to the name of a living, sapient being found; stops the search.</summary>
    public string? Name;
}

/// <summary>
/// StarHorizon: raised by the shipyard just before a sold ship is deleted, while the grid is still intact.
/// Stands in for Wolfgate's _WG.Shipyard ShipSoldEvent, which this fork does not have.
/// </summary>
[ByRefEvent]
public record struct WGVehicleShipSoldEvent(EntityUid Shuttle, EntityUid Console);
