using Robust.Shared.GameStates;
using Robust.Shared.Utility;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Снаряд из оружия с особой обёрткой: свой спрайт и радужный след (рисует клиент).
/// Вешается на снаряды при выстреле, см. <see cref="WeaponWrapPrototype.ProjectileSprite"/> и
/// <see cref="WeaponWrapPrototype.RainbowTrail"/>.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class RainbowTrailComponent : Component
{
    /// <summary>
    /// RSI снаряда (путь от /Textures). Null — родной спрайт снаряда.
    /// </summary>
    [DataField, AutoNetworkedField]
    public ResPath? Sprite;

    [DataField, AutoNetworkedField]
    public string State = "star";

    /// <summary>
    /// Рисовать ли радужный след.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool Trail = true;

    /// <summary>
    /// RSI куска следа (путь от /Textures). Null — спрайт прототипа <see cref="Segment"/> (радуга).
    /// </summary>
    [DataField, AutoNetworkedField]
    public ResPath? TrailSprite;

    [DataField, AutoNetworkedField]
    public string TrailState = "trail";

    /// <summary>
    /// Цвета, по кругу перебираемые кусками следа. Пусто — без тонирования.
    /// </summary>
    [DataField, AutoNetworkedField]
    public List<Color> Colors = new();

    /// <summary>
    /// Масштаб снаряда и ширины следа (особый выстрел крупнее).
    /// </summary>
    [DataField, AutoNetworkedField]
    public float Scale = 1f;

    /// <summary>
    /// Снаряд вызывает у цели глитч (только сервер).
    /// </summary>
    [DataField]
    public float HitGlitchTime;

    /// <summary>
    /// Прототип куска следа (клиентская сущность со спрайтом радуги длиной в тайл).
    /// </summary>
    [DataField]
    public string Segment = "RainbowTrailSegment";

    /// <summary>
    /// Длина одного куска следа в тайлах.
    /// </summary>
    [DataField]
    public float Step = 0.25f;

    /// <summary>
    /// Сколько секунд кусок следа гаснет.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float Lifetime = 0.6f;
}
