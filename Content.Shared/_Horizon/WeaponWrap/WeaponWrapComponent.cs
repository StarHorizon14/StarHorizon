using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Обёртка, нанесённая на оружие.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
[Access(typeof(SharedWeaponWrapSystem))]
public sealed partial class WeaponWrapComponent : Component
{
    [DataField, AutoNetworkedField]
    public ProtoId<WeaponWrapPrototype>? Wrap;

    /// <summary>
    /// Можно ли снять обёртку. Заводские (случайные) обёртки снять нельзя.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool Removable = true;

    [DataField]
    public TimeSpan RemoveTime = TimeSpan.FromSeconds(4);

    /// <summary>
    /// Двуручный хват добавлен обёрткой (для музыки) — снимается вместе с ней.
    /// </summary>
    [DataField]
    public bool AddedWieldable;

    /// <summary>
    /// Убийства, засчитанные обёртке-трофею.
    /// </summary>
    [DataField, AutoNetworkedField]
    public int Kills;

    /// <summary>
    /// Выстрелы с этой обёрткой (для особого каждого N-го выстрела).
    /// </summary>
    [DataField]
    public int Shots;

    /// <summary>
    /// Эффект вокруг стрелка при двуручном хвате.
    /// </summary>
    [DataField]
    public EntityUid? WieldEffect;

    /// <summary>
    /// Владелец, которому обёртка выдала призрачный след.
    /// </summary>
    [DataField]
    public EntityUid? GhostHolder;
}
