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

    /// <summary>Нагрев стержня при активности 1, К/с.</summary>
    [DataField]
    public float HeatRate = 40f;

    /// <summary>Доля избыточной температуры, снимаемая за секунду при полном контакте с хладагентом.</summary>
    [DataField]
    public float CoolRate = 0.08f;

    /// <summary>Пассивное остывание без хладагента.</summary>
    [DataField]
    public float PassiveCoolRate = 0.005f;

    /// <summary>Насколько полный контакт с хладагентом гасит распад (0..1).</summary>
    [DataField]
    public float DampFactor = 0.5f;

    /// <summary>Скорость, с которой активность стержня тянется к целевой, 1/с.</summary>
    [DataField]
    public float ResponseRate = 0.5f;

    /// <summary>Активность, ниже которой распад затухает.</summary>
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

    /// <summary>Количество хладагента 0..1.</summary>
    [DataField] public float Coolant = 1f;

    /// <summary>Уровень распада 0..1.</summary>
    [DataField] public float Decay;

    /// <summary>Открытость (контакт хладагента со стержнем) 0..1.</summary>
    [DataField] public float Openness = 1f;

    /// <summary>Фактическая активность распада.</summary>
    [DataField] public float Activity;

    [DataField] public float Temperature = 293.15f;

    public AnCoReactorRod Clone()
    {
        return new AnCoReactorRod
        {
            Present = Present,
            Active = Active,
            Coolant = Coolant,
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
