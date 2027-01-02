using Content.Client._Horizon.FlavorText.UI;
using Content.Shared._Horizon.Achievements;
using Content.Shared._Horizon.FlavorText;
using Content.Shared._Horizon.Callsigns; // Horizon
using Robust.Client.UserInterface;

namespace Content.Client._Horizon.FlavorText;

public sealed partial class HorizonFlavorTextSystem : SharedHorizonFlavorTextSystem
{
    [Dependency] private readonly IUserInterfaceManager _ui = default!;
    [Dependency] private readonly CallsignSystem _callsign = default!; // Horizon

    public override void OpenFlavorMenu(EntityUid uid, EntityUid user, string description)
    {
        base.OpenFlavorMenu(uid, user, description);

        var oocDesc = CompOrNull<OocDescriptionComponent>(uid)?.Description ?? string.Empty;
        var erpDesc = CompOrNull<ERPDescriptionComponent>(uid)?.Description ?? string.Empty;
        var erpStatus = CompOrNull<ErpStatusComponent>(uid)?.Status ?? ErpStatus.No;
        var achievements = CompOrNull<AchievementHolderComponent>(uid)?.Achievements ?? new List<string>();

        _ui.GetUIController<FlavorTextMenuUiController>().OpenMenu(uid, _callsign.ExamineName(uid, user), description, erpDesc, oocDesc, erpStatus, achievements);
    }
}
