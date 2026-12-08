using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// При спавне оружие получает случайную обёртку из списка (или любую, если список пуст).
/// </summary>
[RegisterComponent]
public sealed partial class RandomWeaponWrapComponent : Component
{
    [DataField]
    public List<ProtoId<WeaponWrapPrototype>> Wraps = new();

    /// <summary>
    /// Шанс, что обёртка вообще будет.
    /// </summary>
    [DataField]
    public float Chance = 1f;

    [DataField]
    public bool Removable;
}
