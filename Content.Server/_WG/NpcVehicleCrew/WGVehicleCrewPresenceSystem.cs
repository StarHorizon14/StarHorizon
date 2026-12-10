using Content.Shared.Parallax.Biomes;
using Robust.Server.Player;

namespace Content.Server._WG.NpcVehicleCrew;

/// <summary>
/// StarHorizon: stands in for Wolfgate's Dormancy, which is not ported. As there, only planet ground sleeps: a crewed
/// vehicle on a planet drives and fights only while a player is near it, and one anywhere else always runs.
/// </summary>
public sealed class WGVehicleCrewPresenceSystem : EntitySystem
{
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    /// <summary>How near a player must be, in tiles.</summary>
    public const float Range = 64f;

    public bool IsActive(EntityUid uid)
    {
        var xform = Transform(uid);
        if (xform.MapUid is not { } map || !HasComp<BiomeComponent>(map))
            return true;

        var position = _transform.GetWorldPosition(xform);
        foreach (var session in _player.Sessions)
        {
            if (session.AttachedEntity is not { } body || TerminatingOrDeleted(body))
                continue;

            var bodyXform = Transform(body);
            if (bodyXform.MapUid != map)
                continue;

            if ((_transform.GetWorldPosition(bodyXform) - position).LengthSquared() <= Range * Range)
                return true;
        }

        return false;
    }
}
