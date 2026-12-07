using System.Numerics;
using Content.Shared._Horizon.Parry;

namespace Content.Server._Horizon.Parry;

/// <summary>
/// Висит на игроке короткое время после взмаха: всё, что в него попадёт, будет отбито.
/// </summary>
[RegisterComponent]
public sealed partial class ParryActiveComponent : Component
{
    [ViewVariables]
    public EntityUid Weapon;

    /// <summary>
    /// Настройки парирования оружия, которым сделан взмах.
    /// </summary>
    [ViewVariables]
    public MeleeParryComponent Settings = default!;

    [ViewVariables]
    public TimeSpan EndTime;

    /// <summary>
    /// Эффект уже проигран за этот взмах.
    /// </summary>
    [ViewVariables]
    public bool EffectPlayed;
}

/// <summary>
/// Отбитый снаряд: висит в заморозке до <see cref="LaunchTime"/>, потом летит в <see cref="Direction"/>.
/// </summary>
[RegisterComponent]
public sealed partial class ParriedProjectileComponent : Component
{
    [ViewVariables]
    public EntityUid Parrier;

    [ViewVariables]
    public Vector2 Direction;

    [ViewVariables]
    public float Speed;

    [ViewVariables]
    public TimeSpan LaunchTime;

    [ViewVariables]
    public bool Launched;
}

/// <summary>
/// Метка на том, кто держит в руке оружие с <see cref="AutoParryComponent"/>.
/// </summary>
[RegisterComponent]
public sealed partial class AutoParryHolderComponent : Component;
