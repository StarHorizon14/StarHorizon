using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.ExpeditionMusic;

/// <summary>
/// Ключ шифрования с музыкой экспедиции: пока он вставлен в гарнитуру игрока, у того на экспедиции локально играет музыка.
/// Музыка сцен задаётся в прототипе ключа (один файл или коллекция звуков), сцена без музыки молчит.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class ExpeditionMusicKeyComponent : Component
{
    /// <summary>Полёт в БСС на экспедицию (по кругу).</summary>
    [DataField]
    public SoundSpecifier? Rig;

    /// <summary>Стингер, когда шаттл вышел из БСС на экспедиции (потом идёт фон).</summary>
    [DataField]
    public SoundSpecifier? Tittle;

    /// <summary>Фон экспедиции до финального отсчёта (перемешанно по кругу).</summary>
    [DataField]
    public SoundSpecifier? Ambiance;

    /// <summary>Идёт волна врагов, до финального отсчёта (перемешанно по кругу).</summary>
    [DataField]
    public SoundSpecifier? Wave;

    /// <summary>Финальный отсчёт экспедиции, вместо обычной музыки конца экспедиции (перемешанно по кругу).</summary>
    [DataField]
    public SoundSpecifier? Extraction;

    /// <summary>Шаттл ушёл в БСС с экспедиции (один раз).</summary>
    [DataField]
    public SoundSpecifier? Win;

    /// <summary>Смерть игрока на экспедиции (не чаще раза в 5 минут).</summary>
    [DataField]
    public SoundSpecifier? Loss;
}

/// <summary>
/// Шаттл в прыжке через БСС на экспедицию или с неё: у тех, кто на борту, играет музыка полёта или победы.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ExpeditionFlightComponent : Component
{
    /// <summary>Шаттл улетает с экспедиции.</summary>
    [DataField, AutoNetworkedField]
    public bool Leaving;
}
