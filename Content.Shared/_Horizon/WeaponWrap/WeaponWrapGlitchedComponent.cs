using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Цель, в которую попал снаряд обёртки «Глитч-вирус»: клиент рисует её с помехами до <see cref="End"/>.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class WeaponWrapGlitchedComponent : Component
{
    [DataField, AutoNetworkedField, AutoPausedField]
    public TimeSpan End;
}
