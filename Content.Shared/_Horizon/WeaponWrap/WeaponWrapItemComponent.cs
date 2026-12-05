using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Рулон плёнки, которым можно обернуть оружие. Тратится при нанесении.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class WeaponWrapItemComponent : Component
{
    /// <summary>
    /// Ключ слоя спрайта рулона, на который накладывается шейдер обёртки.
    /// </summary>
    public const string FilmLayer = "film";

    [DataField(required: true), AutoNetworkedField]
    public ProtoId<WeaponWrapPrototype> Wrap;

    [DataField]
    public TimeSpan ApplyTime = TimeSpan.FromSeconds(3);

    [DataField]
    public SoundSpecifier ApplySound = new SoundPathSpecifier("/Audio/Effects/unwrap.ogg");
}
