using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.Sponsors;

/// <summary>
///     StarHorizon: сопоставление админского ранга (имя из таблицы admin_rank) с тиром спонсорских бонусов.
///     Члены команды проекта с этим рангом получают бонусы указанного тира. Если у игрока есть и реальное
///     спонсорство, по каждому бонусу берётся лучшее из двух значений.
/// </summary>
[Prototype("staffSponsorRank")]
public sealed partial class StaffSponsorRankPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    ///     Имя админского ранга в БД (сравнивается без учёта регистра).
    /// </summary>
    [DataField(required: true)]
    public string Rank { get; private set; } = string.Empty;

    /// <summary>
    ///     Тир спонсорских бонусов (1–6, как у ролей спонсоров в Discord).
    /// </summary>
    [DataField(required: true)]
    public int Tier { get; private set; }

    /// <summary>
    ///     Цвет ника в OOC, если у игрока нет собственного спонсорского цвета.
    /// </summary>
    [DataField]
    public string? Color { get; private set; }
}
