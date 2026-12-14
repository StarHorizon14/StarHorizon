using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.Parry;

/// <summary>
/// Оружие ближнего боя, которым можно парировать снаряды: удар в момент подлёта пули
/// отбивает её туда, куда целится игрок, с заморозкой кадра.
/// Любой острый предмет (<c>Sharp</c>) парирует и без этого компонента, с настройками по умолчанию;
/// компонент нужен, чтобы поменять настройки или дать парирование чему-то не острому.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class MeleeParryComponent : Component
{
    /// <summary>
    /// Сколько секунд после взмаха действует окно парирования.
    /// </summary>
    [DataField]
    public float Window = 0.1f;

    /// <summary>
    /// Парировать можно только широким взмахом (ПКМ).
    /// </summary>
    [DataField]
    public bool HeavyOnly = true;

    /// <summary>
    /// Радиус, в котором взмах цепляет летящие снаряды.
    /// </summary>
    [DataField]
    public float Range = 1.6f;

    /// <summary>
    /// Ширина сектора перед игроком (в градусах), в котором снаряды можно отбить.
    /// </summary>
    [DataField]
    public float Arc = 150f;

    /// <summary>
    /// Множитель урона отбитого снаряда.
    /// </summary>
    [DataField]
    public float DamageMultiplier = 2f;

    /// <summary>
    /// Множитель скорости отбитого снаряда.
    /// </summary>
    [DataField]
    public float SpeedMultiplier = 1.5f;

    /// <summary>
    /// Минимальная скорость отбитого снаряда.
    /// </summary>
    [DataField]
    public float MinSpeed = 20f;

    /// <summary>
    /// Сколько секунд снаряд висит в воздухе, прежде чем полететь обратно (хитстоп).
    /// </summary>
    [DataField]
    public float FreezeTime = 0.2f;

    /// <summary>
    /// Можно ли отражать лазеры (хитскан).
    /// </summary>
    [DataField]
    public bool ParryHitscan = true;

    /// <summary>
    /// Во сколько раз одно отражение изнашивает оружие сильнее обычного удара
    /// (в единицах <c>WeaponWear.WearPerUse</c>).
    /// </summary>
    [DataField]
    public float WearMultiplier = 2f;

    [DataField]
    public SoundSpecifier ParrySound = new SoundPathSpecifier("/Audio/_Horizon/Effects/parry.ogg", AudioParams.Default.WithVolume(3f).WithMaxDistance(12f));

    /// <summary>
    /// Дополнительный звук поверх основного, по желанию.
    /// </summary>
    [DataField]
    public SoundSpecifier? ParrySoundLayer;

    [DataField]
    public EntProtoId? ParryEffect = "HorizonEffectParryFlash";
}
