using Content.Client.Shuttles.UI;
using Content.Shared._Horizon.Shuttles.Events; // Horizon
using Content.Shared._Mono.Shuttles;
using Content.Shared.Shuttles.BUIStates;
using Content.Shared.Shuttles.Events;
using JetBrains.Annotations;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Map;

namespace Content.Client.Shuttles.BUI;

[UsedImplicitly]
public sealed partial class ShuttleConsoleBoundUserInterface : BoundUserInterface // Frontier: added partial
{
    [ViewVariables]
    private ShuttleConsoleWindow? _window;

    public ShuttleConsoleBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<ShuttleConsoleWindow>();

        _window.RequestFTL += OnFTLRequest;
        _window.RequestBeaconFTL += OnFTLBeaconRequest;
        _window.RequestAutopilot += OnAutopilotRequest; // Mono
        _window.DockRequest += OnDockRequest;
        _window.UndockRequest += OnUndockRequest;
        // Horizon
        _window.UndockAllRequest += OnUndockAllRequest;
        // Lua: fire control
        _window.NavContainer.NavRadar.OnRadarClick += (coords) =>
        {
            var netCoords = EntMan.GetNetCoordinates(coords);
            if (_window.NavContainer.NavRadar.IsMouseDown())
            {
                var selected = _window.NavContainer.GetSelectedWeapons();
                if (selected.Count > 0) SendMessage(new ShuttleConsoleFireMessage(selected, netCoords));
            }
            else
            { SendMessage(new ShuttleConsoleFireMessage(new List<NetEntity>(), netCoords)); }
        };
        _window.OnWeaponSelectionChanged += () =>
        {
            if (_window?.NavContainer == null) return;
            var hasSelected = _window.NavContainer.GetSelectedWeapons().Count > 0;
            _window.NavContainer.NavRadar.DefaultCursorShape = hasSelected ? Control.CursorShape.Crosshair : Control.CursorShape.Arrow;
        };
        _window.OnFireControlRefresh += () =>
        { SendMessage(new ShuttleConsoleRefreshFireControlMessage()); };
        // End Lua
        NfOpen(); // Frontier
        WgAccessOpen(); // WOLFGATE(ShipAccess)
        WgHailOpen(); // WOLFGATE(Hailing): the hail window and its requests
        WgShipOpen(); // WOLFGATE(Shuttles): the ship tab
        WgBoardingOpen(); // WOLFGATE(BoardingAction): the banner's release button
        WgCockpitAutoEnter(); // WOLFGATE(Cockpit): enter the cockpit by itself when the helm opens while buckled.
        // Horizon: landing pads
        _window.NavContainer.OnLandingRequest += land =>
        {
            SendMessage(new ShuttleConsoleLandingRequest { Land = land });
        };
        // End Horizon
    }

    // Mono
    private void OnAutopilotRequest(MapCoordinates coords, Angle angle, float safety)
    {
        SendMessage(new ShuttleConsoleAutopilotPositionMessage()
        {
            Coordinates = coords,
            Angle = angle,
            Safety = safety, // Horizon
        });
    }


    // Frontier
    private void OnUndockAllRequest(List<NetEntity> dockEntities)
    {
        SendMessage(new UndockAllRequestMessage(dockEntities));
    }
    // End Frontier

    private void OnUndockRequest(NetEntity entity)
    {
        SendMessage(new UndockRequestMessage()
        {
            DockEntity = entity,
        });
    }

    private void OnDockRequest(NetEntity entity, NetEntity target)
    {
        SendMessage(new DockRequestMessage()
        {
            DockEntity = entity,
            TargetDockEntity = target,
        });
    }

    private void OnFTLBeaconRequest(NetEntity ent, Angle angle)
    {
        SendMessage(new ShuttleConsoleFTLBeaconMessage()
        {
            Beacon = ent,
            Angle = angle,
        });
    }

    private void OnFTLRequest(MapCoordinates obj, Angle angle)
    {
        SendMessage(new ShuttleConsoleFTLPositionMessage()
        {
            Coordinates = obj,
            Angle = angle,
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _window?.Dispose();
        }
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (state is not ShuttleBoundUserInterfaceState cState)
            return;

        _window?.UpdateState(Owner, cState);
        _window?.WgUpdateCockpitAutopilot(cState.CockpitAutopilotActive); // WOLFGATE(Cockpit)
    }
}
