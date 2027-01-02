using System.Linq;
using Content.Shared.Access.Components;
using Content.Shared.CrewManifest;
using Content.Shared.Mind;
using Content.Shared.PDA;
using Content.Shared.Roles;
using Content.Shared.Roles.Jobs;
using Robust.Shared.Player;

namespace Content.Server.CrewManifest;

/// <summary>
/// Скрывает роли из <see cref="DepartmentPrototype.ManifestHiddenRoles"/> от всех, кроме носителей ролей того же списка.
/// Фильтр серверный, поэтому скрытые записи не доходят до клиента.
/// </summary>
public sealed partial class CrewManifestSystem
{
    [Dependency] private SharedJobSystem _jobs = default!;
    [Dependency] private SharedMindSystem _minds = default!;

    /// <summary>
    /// Манифест станции, каким его видит игрок с ролью <paramref name="viewerJob"/>.
    /// </summary>
    public (string name, CrewManifestEntries? entries) GetVisibleCrewManifest(EntityUid station, string? viewerJob)
    {
        var (name, entries) = GetCrewManifest(station);
        if (entries == null)
            return (name, null);

        var hidden = new HashSet<string>();
        foreach (var department in _prototypeManager.EnumeratePrototypes<DepartmentPrototype>())
        {
            if (viewerJob != null && department.ManifestHiddenRoles.Any(role => role.Id == viewerJob))
                continue;

            foreach (var role in department.ManifestHiddenRoles)
                hidden.Add(role.Id);
        }

        // Новый объект: исходный лежит в общем кэше.
        return (name, new CrewManifestEntries
        {
            Entries = entries.Entries.Where(entry => !hidden.Contains(entry.JobPrototype)).ToArray(),
        });
    }

    /// <summary>Роль игрока или null, если он ещё в лобби.</summary>
    public string? GetViewerJob(ICommonSession? session)
    {
        if (!_minds.TryGetMind(session, out var mindId, out _))
            return null;

        _jobs.MindTryGetJobId(mindId, out var job);
        return job?.Id;
    }

    /// <summary>
    /// Скрываемая роль, которую показывает ID-карта в КПК, или null.
    /// Сверяем по иконке: при спавне <see cref="IdCardComponent.JobPrototype"/> на карту не записывается, а иконка ставится всегда.
    /// </summary>
    public string? GetPdaJob(EntityUid pda)
    {
        if (!TryComp<PdaComponent>(pda, out var pdaComp) || !TryComp<IdCardComponent>(pdaComp.ContainedId, out var card))
            return null;

        foreach (var department in _prototypeManager.EnumeratePrototypes<DepartmentPrototype>())
        {
            foreach (var role in department.ManifestHiddenRoles)
            {
                if (_prototypeManager.TryIndex(role, out var job) && job.Icon == card.JobIcon)
                    return role.Id;
            }
        }

        return null;
    }
}
