using System.Numerics;
using Robust.Shared.Map;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.Parry;

/// <summary>
/// Поднимается на оружии ближнего боя после подтверждённого обычного или широкого взмаха.
/// <see cref="Heavy"/> — широкий взмах (ПКМ).
/// </summary>
[ByRefEvent]
public record struct MeleeSwingEvent(EntityUid User, MapCoordinates Target, bool Heavy);

/// <summary>
/// Сервер говорит клиентам, что кто-то парировал: парирующий получает заморозку кадра и вспышку.
/// </summary>
[Serializable, NetSerializable]
public sealed class ParryEffectEvent : EntityEventArgs
{
    public NetEntity User;
    public NetCoordinates Coordinates;
    public Vector2 Direction;
    public float FreezeTime;

    public ParryEffectEvent(NetEntity user, NetCoordinates coordinates, Vector2 direction, float freezeTime)
    {
        User = user;
        Coordinates = coordinates;
        Direction = direction;
        FreezeTime = freezeTime;
    }
}
