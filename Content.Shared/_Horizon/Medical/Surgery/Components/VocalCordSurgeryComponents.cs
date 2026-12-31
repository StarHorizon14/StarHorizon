using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.Medical.Surgery.Components;

/// <summary>Surgery condition: the patient has at least one speech accent.</summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class SurgeryAnyAccentConditionComponent : Component;

/// <summary>Surgery step effect: removes every speech accent from the patient.</summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class SurgeryRemoveAccentComponent : Component;

/// <summary>On a head whose vocal cords are exposed for surgery.</summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class VocalCordsExposedComponent : Component;
