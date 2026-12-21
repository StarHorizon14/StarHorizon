using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.NightVision;

[RegisterComponent]
[NetworkedComponent]
public sealed partial class PNVComponent : Component
{
    [DataField] public EntProtoId ActionProto = "NVToggleAction";
    [DataField] public EntityUid? ActionContainer;

    /// <summary>
    /// Если задан — цвет ночного зрения носителя переопределяется этим цветом
    /// на время ношения предмета.
    /// </summary>
    [DataField] public Color? Color;
}
