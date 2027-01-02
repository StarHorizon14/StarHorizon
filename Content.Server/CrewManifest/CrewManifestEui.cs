using Content.Server.EUI;
using Content.Shared.CrewManifest;
using Content.Shared.Eui;

namespace Content.Server.CrewManifest;

public sealed class CrewManifestEui : BaseEui
{
    private readonly CrewManifestSystem _crewManifest;

    /// <summary>
    ///     Station this EUI instance is currently tracking.
    /// </summary>
    private readonly EntityUid _station;

    /// <summary>
    ///     Current owner of this UI, if it has one. This is
    ///     to ensure that if a BUI is closed, the EUIs related
    ///     to the BUI are closed as well.
    /// </summary>
    public readonly EntityUid? Owner;

    private readonly bool _showHidden; // Horizon

    public CrewManifestEui(EntityUid station, EntityUid? owner, CrewManifestSystem crewManifestSystem, bool showHidden = false) // Horizon: showHidden
    {
        _station = station;
        Owner = owner;
        _showHidden = showHidden; // Horizon
        _crewManifest = crewManifestSystem;
    }

    public override CrewManifestEuiState GetNewState()
    {
        // Horizon: hidden roles
        var (name, entries) = _showHidden
            ? _crewManifest.GetCrewManifest(_station)
            : _crewManifest.GetVisibleCrewManifest(_station, _crewManifest.GetViewerJob(Player));
        return new(name, entries);
    }

    public override void Closed()
    {
        base.Closed();

        _crewManifest.CloseEui(_station, Player, Owner);
    }
}
