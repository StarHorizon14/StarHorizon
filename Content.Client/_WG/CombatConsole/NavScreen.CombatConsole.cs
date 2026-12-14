using Robust.Shared.Physics.Components;
using Content.Client._WG.CombatConsole;
using Content.Shared._WG.Shuttles;

namespace Content.Client.Shuttles.UI;

public sealed partial class NavScreen
{
    /// <summary>The ship's latest fuel reserves, or null while the helm has no telemetry; the console window keeps it current.</summary>
    public ShipFuelSummary? WgFuel { get; set; }

    private WGGaugeReading WgMotionReading(int axis)
    {
        double? value = null;
        if (_entManager.TryGetComponent(_shuttleEntity, out PhysicsComponent? physics) &&
            _entManager.TryGetComponent(_shuttleEntity, out TransformComponent? transform))
        {
            var velocity = (-_xformSystem.GetWorldRotation(transform)).RotateVec(physics.LinearVelocity);
            value = axis switch { -1 => velocity.Length(), 0 => velocity.X, 1 => velocity.Y,
                _ => -MathHelper.RadiansToDegrees(physics.AngularVelocity) };
        }
        var limit = WGGaugeScale.Ceiling(Math.Abs(value ?? 0), axis == 2 ? 90 : 100);
        return WGGaugeReading.Number(value, axis == -1 ? 0 : -limit, limit,
            axis == 2 ? "wg-gauge-unit-turn" : "wg-gauge-unit-speed", 1);
    }
}
