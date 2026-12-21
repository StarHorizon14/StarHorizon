using Robust.Shared.Prototypes;
using Content.Shared.Tools;

namespace Content.Shared._NF.Digging.Components;

[RegisterComponent]
public sealed partial class EarthDiggingComponent : Component
{
    [ViewVariables, DataField]
    public bool ToolComponentNeeded = true;

    [ViewVariables, DataField()]
    public ProtoId<ToolQualityPrototype> QualityNeeded = "Digging";

    [ViewVariables, DataField]
    public float Delay = 2f;

}
