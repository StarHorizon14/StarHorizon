using Content.Client._NF.Shipyard.UI;
using Content.Client._WG.ShipPreview.UI; // WOLFGATE(ShipPreview)
using Content.Shared.Containers.ItemSlots;
using Content.Shared._Lua.Shipyard.BUIStates;
using Content.Shared._Lua.Shipyard.Events;
using Content.Shared._NF.Shipyard.BUI;
using Content.Shared._NF.Shipyard.Components;
using Content.Shared._NF.Shipyard.Events;
using Content.Shared._NF.Shipyard.Prototypes; // Frontier (#4209)
using Robust.Shared.Prototypes; // Frontier (#4209)
using static Robust.Client.UserInterface.Controls.BaseButton;
using Robust.Client.UserInterface;

namespace Content.Client._NF.Shipyard.BUI;

public sealed class ShipyardConsoleBoundUserInterface : BoundUserInterface
{
    private ShipyardConsoleMenu? _menu;
    private ShipPreviewWindow? _previewWindow; // WOLFGATE(ShipPreview): one window, reused between ships
    // private ShipyardRulesPopup? _rulesWindow; // Frontier
    public int Balance { get; private set; }

    public int? ShipSellValue { get; private set; }

    public ShipyardConsoleBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();
        if (_menu == null)
        {
            _menu = this.CreateWindow<ShipyardConsoleMenu>();
            _menu.OnOrderApproved += ApproveOrder;
            _menu.OnSellShip += SellShip;
            _menu.OnPreviewShip += PreviewShip; // WOLFGATE(ShipPreview)
            _menu.OnUnassignDeed += UnassignDeed;
            _menu.OnRenameShip += RenameShip;
            _menu.OnDockPortSelected += SelectDockPort;
            _menu.TargetIdButton.OnPressed += _ => SendMessage(new ItemSlotButtonPressedEvent(ShipyardConsoleComponent.TargetIdCardSlotId));
            _menu.Owner = Owner;    // Horizon
            // WOLFGATE(Traders) START: an NPC dealer only sells; the card is theirs to hold and the server refuses both buttons.
            if (EntMan.HasComponent<Content.Shared._WG.Traders.TraderComponent>(Owner))
            {
                _menu.HideSellControls();
                _menu.TargetIdButton.Disabled = true;
            }
            // WOLFGATE END

            // Disable the NFSD popup for now.
            // var rules = new FormattedMessage();
            // _rulesWindow = new ShipyardRulesPopup(this);
            // if (ShipyardConsoleUiKey.Security == (ShipyardConsoleUiKey) UiKey)
            // {
            //     rules.AddText(Loc.GetString($"shipyard-rules-default1"));
            //     rules.PushNewline();
            //     rules.AddText(Loc.GetString($"shipyard-rules-default2"));
            //     _rulesWindow.ShipRules.SetMessage(rules);
            //     _rulesWindow.OpenCentered();
            // }
        }
    }

    private void Populate(List<string> availablePrototypes, List<string> unavailablePrototypes, bool freeListings, bool validId, List<ProtoId<ShuttleAtmospherePrototype>>? atmospheres)
    {
        if (_menu == null)
            return;

        _menu.PopulateProducts(availablePrototypes, unavailablePrototypes, freeListings, validId);
        _menu.PopulateCategories(availablePrototypes, unavailablePrototypes);
        _menu.PopulateClasses(availablePrototypes, unavailablePrototypes);
        _menu.PopulateEngines(availablePrototypes, unavailablePrototypes);
        _menu.PopulateAtmos(atmospheres); // Frontier (#4209)
        _menu.PopulateSortByTypes();
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        ShipyardConsoleInterfaceState? baseState = null;
        ShipyardConsoleLuaDockSelectState? dockState = null;

        if (state is ShipyardConsoleLuaDockSelectState lua)
        {
            baseState = lua.BaseState;
            dockState = lua;
        }
        else if (state is ShipyardConsoleInterfaceState plain) { baseState = plain; }
        else { return; }

        Balance = baseState.Balance;
        ShipSellValue = baseState.ShipSellValue;
        Populate(baseState.ShipyardPrototypes.available, baseState.ShipyardPrototypes.unavailable, baseState.FreeListings, baseState.IsTargetIdPresent, baseState.AtmosPrototypes);
        _menu?.UpdateState(baseState);
        if (dockState != null) _menu?.UpdateDockSelect(dockState.DockNavState, dockState.SelectedDockPort);
        else _menu?.UpdateDockSelect(null, null);
    }

    private void ApproveOrder(ButtonEventArgs args)
    {
        if (args.Button.Parent?.Parent is not VesselRow row || row.Vessel == null)
        {
            return;
        }

        var vesselId = row.Vessel.ID;
        // Frontier (#4209): выбранная атмосфера шаттла, null - по умолчанию
        SendMessage(new ShipyardConsolePurchaseMessage(vesselId, _menu?.SelectedAtmosphere));
        _menu?.ResetAtmosphere();
    }
    private void SellShip(ButtonEventArgs args)
    {
        //reserved for a sanity check, but im not sure what since we check all the important stuffs on server already
        SendMessage(new ShipyardConsoleSellMessage());
    }

    private void UnassignDeed(ButtonEventArgs args)
    {
        SendMessage(new ShipyardConsoleUnassignDeedMessage());
    }

    private void RenameShip(string newName)
    {
        SendMessage(new ShipyardConsoleRenameMessage(newName));
    }

    // WOLFGATE(ShipPreview) START
    private void PreviewShip(VesselPrototype vessel)
    {
        if (_previewWindow is not { IsOpen: true })
        {
            _previewWindow = ShipPreviewWindow.Open(vessel);
            return;
        }

        _previewWindow.SetVessel(vessel);
        _previewWindow.MoveToFront();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        // Closing the window releases the preview map.
        if (disposing)
            _previewWindow?.Close();
    }
    // WOLFGATE END

    private void SelectDockPort(NetEntity? port)
    { SendMessage(new SelectDockPortMessage(port)); }
}
