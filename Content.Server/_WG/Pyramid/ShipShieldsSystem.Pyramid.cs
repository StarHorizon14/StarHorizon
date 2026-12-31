using System.Numerics;
using Content.Shared._Crescent.ShipShields;
using Robust.Shared.Map.Components;

namespace Content.Server._Crescent.ShipShields;

/// <summary>WG-PORT(ShipShields): lets the Pyramid's missiles, which have no physics body, meet Crescent shields.</summary>
public sealed partial class ShipShieldsSystem
{
    /// <summary>Whether a world point is inside a grid's standing shield, an oval round its hull.</summary>
    public bool WgInsideShield(EntityUid grid, Vector2 worldPoint)
    {
        if (!HasComp<ShipShieldedComponent>(grid) || !TryComp<MapGridComponent>(grid, out var mapGrid))
            return false;

        var box = mapGrid.LocalAABB;
        var local = Vector2.Transform(worldPoint, _transformSystem.GetInvWorldMatrix(grid)) - box.Center;
        var x = local.X / MathF.Max(1f, (box.Width + Padding) / 2f);
        var y = local.Y / MathF.Max(1f, (box.Height + Padding) / 2f);
        return x * x + y * y <= 1f;
    }

    /// <summary>Charges a grid's shield generator for a hit; false when there is no working one to take it.</summary>
    public bool WgTryAbsorb(EntityUid grid, float damage)
    {
        if (!TryComp<ShipShieldedComponent>(grid, out var shielded) || shielded.Source is not { } source
            || TerminatingOrDeleted(source) || !TryComp<ShipShieldEmitterComponent>(source, out var emitter)
            || emitter.Recharging || emitter.Damage >= emitter.DamageLimit)
            return false;

        emitter.Damage += damage;
        return true;
    }
}
