using System.Linq;
using System.Numerics;
using Content.Server._NF.Salvage.Expeditions;
using Content.Server._NF.Salvage.Expeditions.Structure;
using Content.Server.Salvage.Expeditions;
using Content.Shared._Horizon.ExpeditionHud;
using Content.Server.Shuttles.Components;
using Content.Shared.Station.Components;
using Robust.Server.GameObjects;
using Robust.Shared.Map.Components;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.ExpeditionHud;

/// <summary>
/// Собирает данные интерфейса экспедиции (<see cref="ExpeditionHudComponent"/>): задачи с прогрессом, время до
/// эвакуации и вылета, шаттл и цель компаса.
/// </summary>
public sealed class ExpeditionHudSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly TransformSystem _xform = default!;

    /// <summary>За сколько до конца экспедиции пора возвращаться на шаттл (как первое объявление отсчёта).</summary>
    public static readonly TimeSpan ReturnBefore = TimeSpan.FromMinutes(5);

    private static readonly TimeSpan UpdateInterval = TimeSpan.FromSeconds(0.5);
    private TimeSpan _nextUpdate;

    public override void Update(float frameTime)
    {
        if (_timing.CurTime < _nextUpdate)
            return;

        _nextUpdate = _timing.CurTime + UpdateInterval;

        var query = EntityQueryEnumerator<SalvageExpeditionComponent>();
        while (query.MoveNext(out var uid, out var expedition))
        {
            UpdateHud(uid, expedition);
        }
    }

    private void UpdateHud(EntityUid map, SalvageExpeditionComponent expedition)
    {
        var hud = EnsureComp<ExpeditionHudComponent>(map);
        var dirty = false;

        void Set<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            dirty = true;
        }

        Set(ref hud.EndTime, expedition.EndTime);
        Set(ref hud.ExtractionAt, expedition.EndTime - ReturnBefore);
        Set(ref hud.Completed, expedition.Completed);

        var objectives = new List<ExpeditionObjective>();
        if (TryComp<SalvageDestructionExpeditionComponent>(map, out var destruction))
            objectives.Add(Objective(hud, ExpeditionObjectiveKind.Destroy, destruction.Structures));
        if (TryComp<SalvageEliminationExpeditionComponent>(map, out var elimination))
            objectives.Add(Objective(hud, ExpeditionObjectiveKind.Eliminate, elimination.Megafauna));

        if (!objectives.SequenceEqual(hud.Objectives))
        {
            hud.Objectives = objectives;
            dirty = true;
        }

        var shuttle = FindShuttle(map, expedition);
        Set(ref hud.Shuttle, shuttle is { } s ? GetNetEntity(s) : null);

        // Компас: пора возвращаться - на шаттл, иначе на комплекс, пока задание не выполнено.
        var kind = ExpeditionCompassTarget.None;
        var target = Vector2.Zero;
        if (_timing.CurTime >= hud.ExtractionAt && shuttle is { } grid)
        {
            kind = ExpeditionCompassTarget.Shuttle;
            target = GridCenter(grid);
        }
        else if (!expedition.Completed && expedition.DungeonLocation != Vector2.Zero)
        {
            kind = ExpeditionCompassTarget.Dungeon;
            target = expedition.DungeonLocation;
        }

        Set(ref hud.CompassKind, kind);
        Set(ref hud.CompassTarget, target);

        if (dirty)
            Dirty(map, hud);
    }

    /// <summary>Грид корабля-станции, чья это экспедиция, если он на карте экспедиции.</summary>
    private EntityUid? FindShuttle(EntityUid map, SalvageExpeditionComponent expedition)
    {
        if (!TryComp<StationDataComponent>(expedition.Station, out var station))
            return null;

        foreach (var grid in station.Grids)
        {
            if (HasComp<ShuttleComponent>(grid) && Transform(grid).MapUid == map)
                return grid;
        }

        return null;
    }

    /// <summary>Центр грида в координатах карты (позиция грида - его начало координат, а не середина).</summary>
    private Vector2 GridCenter(EntityUid grid)
    {
        if (!TryComp<MapGridComponent>(grid, out var gridComp))
            return _xform.GetWorldPosition(grid);

        return Vector2.Transform(gridComp.LocalAABB.Center, _xform.GetWorldMatrix(grid));
    }

    private ExpeditionObjective Objective(ExpeditionHudComponent hud, ExpeditionObjectiveKind kind, List<EntityUid> targets)
    {
        // Убитые цели пропадают из списка, поэтому сколько их было всего, запоминаем по максимуму.
        var previous = hud.Objectives.FirstOrDefault(o => o.Kind == kind);
        var name = previous?.Name ?? string.Empty;
        foreach (var target in targets)
        {
            if (TryComp(target, out MetaDataComponent? meta))
            {
                name = meta.EntityName;
                break;
            }
        }

        var total = Math.Max(previous?.Total ?? 0, targets.Count);
        return new ExpeditionObjective { Kind = kind, Name = name, Total = total, Done = total - targets.Count };
    }
}
