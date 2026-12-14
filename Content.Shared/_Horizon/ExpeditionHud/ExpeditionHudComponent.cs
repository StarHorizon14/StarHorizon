using System.Numerics;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.ExpeditionHud;

/// <summary>
/// Данные интерфейса экспедиции (в стиле Deep Rock Galactic): задачи с прогрессом, время до эвакуации и вылета,
/// компас. Висит на карте экспедиции, сервер обновляет, клиент рисует, пока игрок на этой карте.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ExpeditionHudComponent : Component
{
    /// <summary>Конец экспедиции: шаттл уходит в БСС.</summary>
    [DataField, AutoNetworkedField]
    public TimeSpan EndTime;

    /// <summary>С этого момента пора возвращаться на шаттл.</summary>
    [DataField, AutoNetworkedField]
    public TimeSpan ExtractionAt;

    [DataField, AutoNetworkedField]
    public List<ExpeditionObjective> Objectives = new();

    [DataField, AutoNetworkedField]
    public bool Completed;

    /// <summary>Шаттл экспедиции на этой карте (грид станции-корабля).</summary>
    [DataField, AutoNetworkedField]
    public NetEntity? Shuttle;

    /// <summary>Куда показывает компас (координаты карты) и что там.</summary>
    [DataField, AutoNetworkedField]
    public Vector2 CompassTarget;

    [DataField, AutoNetworkedField]
    public ExpeditionCompassTarget CompassKind;
}

[Serializable, NetSerializable]
public enum ExpeditionCompassTarget : byte
{
    /// <summary>Только стороны света.</summary>
    None,

    /// <summary>Комплекс, где цели задания.</summary>
    Dungeon,

    /// <summary>Свой шаттл: пора возвращаться.</summary>
    Shuttle,
}

[Serializable, NetSerializable]
public enum ExpeditionObjectiveKind : byte
{
    /// <summary>Уничтожить строения.</summary>
    Destroy,

    /// <summary>Убить мегафауну.</summary>
    Eliminate,
}

[Serializable, NetSerializable, DataDefinition]
public sealed partial class ExpeditionObjective : IEquatable<ExpeditionObjective>
{
    [DataField]
    public ExpeditionObjectiveKind Kind;

    /// <summary>Название цели (имя сущности).</summary>
    [DataField]
    public string Name = string.Empty;

    [DataField]
    public int Total;

    [DataField]
    public int Done;

    public bool Finished => Total > 0 && Done >= Total;

    public bool Equals(ExpeditionObjective? other)
    {
        return other != null && Kind == other.Kind && Name == other.Name && Total == other.Total && Done == other.Done;
    }

    public override bool Equals(object? obj) => Equals(obj as ExpeditionObjective);

    public override int GetHashCode() => HashCode.Combine(Kind, Name, Total, Done);
}
