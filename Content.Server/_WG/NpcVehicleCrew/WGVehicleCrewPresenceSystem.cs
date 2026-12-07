using Robust.Server.Player;

namespace Content.Server._WG.NpcVehicleCrew;

/// <summary>
/// StarHorizon: stands in for Wolfgate's Dormancy, which is not ported. A crewed vehicle drives and fights only while a
/// player is near it on its map; otherwise it parks where it is, so no crew drives round unseen.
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
        if (xform.MapUid is not { } map)
            return false;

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
