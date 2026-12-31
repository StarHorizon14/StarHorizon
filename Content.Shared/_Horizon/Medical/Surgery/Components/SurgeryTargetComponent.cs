#if HORIZON_SURGERY // StarHorizon: replaced by Shitmed + Wolfmed (_Shitmed/Surgery, _WG/Wolfmed)
using Robust.Shared.GameStates;
// Based on the RMC14.
// https://github.com/RMC-14/RMC-14
namespace Content.Shared._Horizon.Medical.Surgery.Components;

[RegisterComponent, NetworkedComponent]
[Access(typeof(SharedSurgerySystem))]
public sealed partial class SurgeryTargetComponent : Component;
#endif
