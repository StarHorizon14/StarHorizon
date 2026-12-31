#if HORIZON_SURGERY // StarHorizon: replaced by Shitmed + Wolfmed (_Shitmed/Surgery, _WG/Wolfmed)
namespace Content.Shared._Horizon.Medical.Surgery;
// Based on the RMC14.
// https://github.com/RMC-14/RMC-14
public enum StepInvalidReason
{
    None,
    NeedsOperatingTable,
    Armor,
    MissingTool,
    DisabledTool,
    TooHigh,
}
#endif
