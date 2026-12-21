using Robust.Shared.Prototypes;
using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.CursedKatana;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class CursedUserComponent : Component
{
    [DataField("ownerUid")]
    public EntityUid OwnerUid;

    [DataField("katanaUid")]
    public EntityUid? KatanaUid;

    [DataField("maskUid")]
    public EntityUid? MaskUid;

    [DataField("demonMaskPrototype")]
    public EntProtoId DemonMaskPrototype = "DemonMask";

    [ViewVariables(VVAccess.ReadWrite)]
    [DataField("getDemonMaskAction")]
    public EntProtoId GetDemonMaskAction = "ActionGetDemonMask";

    [DataField, AutoNetworkedField]
    public EntityUid? GetDemonMaskActionEntity;
}
