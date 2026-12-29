using Content.Shared.Mobs;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.ExpeditionEvac;

[Serializable, NetSerializable]
public enum ExpeditionEvacUiKey : byte
{
    Key,
}

/// <summary>What the rescue shuttle the console stands on is doing.</summary>
[Serializable, NetSerializable]
public enum ExpeditionEvacShuttleState : byte
{
    /// <summary>The console is not on a rescue shuttle.</summary>
    NotCertified,
    Ready,
    Inbound,
    OnSite,
    Returning,
}

/// <summary>A distress call of one evacuation implant.</summary>
[Serializable, NetSerializable]
public sealed class ExpeditionEvacCall
{
    public NetEntity Implant;
    public string Patient = string.Empty;
    public MobState State;
    public string Planet = string.Empty;

    /// <summary>When the expedition ends.</summary>
    public TimeSpan EndTime;

    /// <summary>A rescue shuttle is flying to this expedition or has already landed there.</summary>
    public bool Responding;

    /// <summary>The patient is on board of this shuttle.</summary>
    public bool Aboard;

    /// <summary>Distance and direction from this shuttle, when it stands on the same expedition.</summary>
    public int? Distance;
    public Direction Direction;
}

[Serializable, NetSerializable]
public sealed class ExpeditionEvacConsoleState(
    ExpeditionEvacShuttleState shuttle,
    TimeSpan? ftlEnd,
    List<ExpeditionEvacCall> calls) : BoundUserInterfaceState
{
    public readonly ExpeditionEvacShuttleState Shuttle = shuttle;

    /// <summary>End of the current FTL stage (including the drive's cooldown), if any.</summary>
    public readonly TimeSpan? FtlEnd = ftlEnd;
    public readonly List<ExpeditionEvacCall> Calls = calls;
}

/// <summary>Fly to the expedition this implant calls from.</summary>
[Serializable, NetSerializable]
public sealed class ExpeditionEvacRespondMessage(NetEntity implant) : BoundUserInterfaceMessage
{
    public readonly NetEntity Implant = implant;
}

/// <summary>Leave the expedition and return to where the shuttle came from.</summary>
[Serializable, NetSerializable]
public sealed class ExpeditionEvacDepartMessage : BoundUserInterfaceMessage;
