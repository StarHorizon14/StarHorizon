using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.Parry;

/// <summary>
/// Автопарирование: пока оружие в руке, любой снаряд или лазер, летящий в владельца,
/// оружие пытается отбить само, принудительно делая широкий взмах (ПКМ).
/// Если взмах ещё на перезарядке, попадание проходит.
/// Настройки самого парирования берутся из <see cref="MeleeParryComponent"/>, если он есть, иначе стандартные.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class AutoParryComponent : Component
{
    /// <summary>
    /// Шанс, что оружие среагирует на попадание (0–1).
    /// </summary>
    [DataField]
    public float Chance = 1f;
}
