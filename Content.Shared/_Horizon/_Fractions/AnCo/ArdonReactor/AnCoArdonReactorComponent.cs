using Robust.Shared.Serialization;

namespace Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Ардониевый реактор АнКо: четыре слота под стержни, слот под контейнер с ардоном (хладагент),
/// розжиг за счёт энергии сети, перегрев и взрыв. Логика тика - <see cref="AnCoArdonReactorModel"/>.
/// </summary>
[RegisterComponent]
public sealed partial class AnCoArdonReactorComponent : Component
{
    public const int RodCount = 4;
    public const string CoolantSlot = "coolant_slot";

    public static readonly string[] RodSlots = { "rod_slot_1", "rod_slot_2", "rod_slot_3", "rod_slot_4" };

    [ViewVariables]
    public AnCoReactorRod[] Rods =
    {
        new(), new(), new(), new(),
    };

    [ViewVariables]
    public AnCoReactorState State = AnCoReactorState.Off;

    [ViewVariables]
    public bool AutoMode;

    /// <summary>Прогресс розжига 0..1.</summary>
    [ViewVariables]
    public float IgnitionProgress;

    /// <summary>Сколько секунд реактор уже держится выше критической температуры.</summary>
    [ViewVariables]
    public float CriticalTime;

    [ViewVariables]
    public float UpdateAccumulator;

    [DataField]
    public AnCoReactorSettings Settings = new();

    /// <summary>Реагент-хладагент.</summary>
    [DataField]
    public string CoolantReagent = "Ardon";

    /// <summary>Имя раствора во вставленном контейнере.</summary>
    [DataField]
    public string CoolantSolution = "beaker";

    [DataField]
    public float UpdateInterval = 0.5f;
}

[DataDefinition, Serializable, NetSerializable]
public sealed partial class AnCoReactorSettings
{
    /// <summary>Мощность одного стержня при активности 1, Вт.</summary>
    [DataField]
    public float PowerPerRod = 100_000f;

    /// <summary>Потребление из сети во время розжига, Вт.</summary>
    [DataField]
    public float IgnitionPower = 200_000f;

    /// <summary>Время розжига при полном питании, с.</summary>
    [DataField]
    public float IgnitionTime = 10f;

    /// <summary>Нагрев стержня при t = 1 (т.е. 100%), К/с. Для t = (a - c*o) нагрев = t * HeatRate.</summary>
    [DataField]
    public float HeatRate = 10f;

    /// <summary>Скорость изменения уровня хладагента, доля в секунду (0.1 = 10% в секунду).</summary>
    [DataField]
    public float CoolantChangeRate = 0.1f;

    /// <summary>Остывание выключенного стержня хладагентом (доля избыточной температуры в секунду).</summary>
    [DataField]
    public float CoolRate = 0.08f;

    /// <summary>Пассивное остывание без хладагента.</summary>
    [DataField]
    public float PassiveCoolRate = 0.005f;

    /// <summary>Нагрев (0..1), ниже которого стержень затухает.</summary>
    [DataField]
    public float QuenchThreshold = 0.05f;

    /// <summary>Расход хладагента одним стержнем при полном контакте, ед/с.</summary>
    [DataField]
    public float CoolantPerSecond = 0.05f;

    [DataField]
    public float AmbientTemperature = 293.15f;

    [DataField]
    public float WarningTemperature = 900f;

    [DataField]
    public float CriticalTemperature = 1200f;

    /// <summary>Сколько секунд выше критической температуры до взрыва.</summary>
    [DataField]
    public float MeltdownTime = 10f;

    /// <summary>Доля от <see cref="WarningTemperature"/>, которую держит авторежим.</summary>
    [DataField]
    public float AutoSafeFraction = 0.7f;
}

[DataDefinition, Serializable, NetSerializable]
public sealed partial class AnCoReactorRod
{
    [DataField] public bool Present;
    [DataField] public bool Active;

    /// <summary>Уставка хладагента c (0..1). Фактический уровень <see cref="CoolantLevel"/> догоняет её со временем.</summary>
    [DataField] public float Coolant = 1f;

    /// <summary>Фактический уровень хладагента 0..1.</summary>
    [DataField] public float CoolantLevel = 1f;

    /// <summary>Активность a (0..1).</summary>
    [DataField] public float Decay;

    /// <summary>Открытость o стержня (0..1), меняется мгновенно.</summary>
    [DataField] public float Openness = 1f;

    /// <summary>Нагрев стержня 0..1 (0 - комнатная, 1 - порог предупреждения); от него зависит выработка.</summary>
    [DataField] public float Activity;

    [DataField] public float Temperature = 293.15f;

    public AnCoReactorRod Clone()
    {
        return new AnCoReactorRod
        {
            Present = Present,
            Active = Active,
            Coolant = Coolant,
            CoolantLevel = CoolantLevel,
            Decay = Decay,
            Openness = Openness,
            Activity = Activity,
            Temperature = Temperature,
        };
    }
}

[Serializable, NetSerializable]
public enum AnCoReactorState : byte
{
    Off,
    Igniting,
    Running,
    Overheat,
}

[Serializable, NetSerializable]
public enum AnCoReactorSlider : byte
{
    Coolant,
    Decay,
    Openness,
}

[Serializable, NetSerializable]
public enum AnCoReactorVisuals : byte
{
    Working,
}

[Serializable, NetSerializable]
public enum AnCoReactorVisualLayers : byte
{
    Working,
}
