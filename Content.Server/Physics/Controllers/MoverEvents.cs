using System.Numerics;

// Mono - whole file

namespace Content.Server.Physics.Controllers;

/// <summary>
///     Shuttle input in the shuttle's local frame.
/// </summary>
public record struct ShuttleInput(Vector2 Strafe, float Rotation, float Brakes);

/// <summary>
///     Raised on non-player input sources (e.g. AI steerers) registered in <see cref="PilotedShuttleComponent"/>.
///     If GotInput is false, the source is removed from the shuttle's input sources.
///     WOLFGATE(Mono): also queries for multipliers to acceleration and turning and a cap on speed.
/// </summary>
[ByRefEvent]
public record struct GetShuttleInputsEvent(float FrameTime, EntityUid ShuttleUid, ShuttleInput? Input = null, bool GotInput = false)
{
    // WOLFGATE(Mono) START
    /// <summary>Multiplier to the shuttle's turning while this source steers it.</summary>
    public float AngularMul = 1f;

    /// <summary>Multiplier to the shuttle's thrust while this source steers it.</summary>
    public float AccelMul = 1f;

    /// <summary>A cap on the shuttle's speed this source asks for; null for none.</summary>
    public float? SetMaxVelocity = null;
    // WOLFGATE END
}

/// <summary>
///     An event raised on a piloted shuttle, relayed to each of its input sources.
/// </summary>
[ByRefEvent]
public record struct PilotedShuttleRelayedEvent<TEvent>(TEvent Args);
