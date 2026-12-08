using Robust.Client.UserInterface.Controls;

namespace Content.Client._NF.Shipyard.UI;

public sealed partial class ShipyardConsoleMenu
{
    // WOLFGATE(Traders) START: an NPC dealer only sells ships; the server refuses these two anyway.
    public void HideSellControls()
    {
        SellShipButton.Visible = false;
        UnassignDeedButton.Visible = false;

        // A dealer has no slot: the cash readout is what lies on its counter.
        if (CashSlotContainer.ChildCount > 0 && CashSlotContainer.GetChild(0) is Label cashTitle)
            cashTitle.Text = Loc.GetString("trader-shipyard-counter-cash-label");
    }
    // WOLFGATE END
}
