using Content.Shared._Horizon.StationDeployment;
using Content.Shared._Horizon.StationDeployment.Prototypes;
using Robust.Client.Placement;
using Robust.Client.UserInterface;
using Robust.Shared.Enums;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.StationDeployment;

public sealed class StationPlacementBoundUserInterface : BoundUserInterface
{
    [Dependency] private readonly IPlacementManager _placement = default!;
    [Dependency] private readonly IPrototypeManager _prototype = default!;

    [ViewVariables]
    private StationPlacementWindow? _window;

    private StationPlacementHijack? _hijack;
    private StationPlacementBuiState? _state;

    public StationPlacementBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        IoCManager.InjectDependencies(this);
    }

    protected override void Open()
    {
        base.Open();

        _window = this.CreateWindow<StationPlacementWindow>();
        _window.OnFrame += OnFrame;
        _window.Confirm.OnPressed += _ => Confirm();
        _window.Cancel.OnPressed += _ => Cancel();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        if (state is not StationPlacementBuiState cast || _window == null)
            return;

        _state = cast;

        if (!_prototype.TryIndex(cast.PurchaseId, out var purchase))
            return;

        var name = Loc.GetString(purchase.Name);
        _window.Info.Text = !cast.Move
            ? Loc.GetString("station-placement-info-install", ("name", name), ("count", cast.Pending))
            : cast.Selected == null
                ? Loc.GetString("station-placement-info-select", ("name", name))
                : Loc.GetString("station-placement-info-move", ("name", name));

        BeginPlacing();
    }

    private void BeginPlacing()
    {
        StopPlacing();

        if (_state is not { } state ||
            !_prototype.TryIndex(state.PurchaseId, out var purchase) ||
            !_prototype.TryIndex(purchase.Entity, out var entity) ||
            !EntMan.TryGetEntity(state.Grid, out var grid))
        {
            return;
        }

        var moving = EntMan.GetEntity(state.Selected);
        var rules = EntMan.System<StationPlacementRulesSystem>();
        var hijack = new StationPlacementHijack(entity, grid.Value, rules.CanRotate(entity), state.Move && moving == null, moving);
        hijack.OnSelect += coordinates => SendMessage(new StationPlacementSelectMessage(EntMan.GetNetCoordinates(coordinates)));

        _hijack = hijack;
        _placement.BeginPlacing(new PlacementInformation
        {
            PlacementOption = nameof(AlignStationUpgrade),
            EntityType = entity.ID,
            IsTile = false,
        }, hijack);
    }

    private void StopPlacing()
    {
        if (_hijack is { IsRunning: true })
            _placement.Clear();

        _hijack = null;
    }

    private void OnFrame()
    {
        if (_window == null)
            return;

        // Right click drops the engine placement; bring the hologram back, unpinned.
        if (_hijack != null && !_placement.IsActive)
            BeginPlacing();

        _window.Confirm.Disabled = _hijack?.Pinned == null;
        _window.Cancel.Disabled = _hijack?.Pinned == null && _state?.Selected == null;
    }

    private void Confirm()
    {
        if (_hijack?.Pinned is not { } pinned)
            return;

        SendMessage(new StationPlacementConfirmMessage(EntMan.GetNetCoordinates(pinned), _placement.Direction));
        _hijack.Pinned = null;
    }

    private void Cancel()
    {
        if (_hijack?.Pinned != null)
            _hijack.Pinned = null;
        else if (_state?.Selected != null)
            SendMessage(new StationPlacementDeselectMessage());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        StopPlacing();
        _window?.Close();
        _window = null;
    }
}
