using System.Linq;
using Content.Server.Access.Components;
using Content.Shared.Access.Components;
using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Server.CrewManifest;

/// <summary>
/// WOLFGATE(Shipyard): Mono's job lookup from an ID card, which Wolfgate's shipyard uses to file a buyer's crew record.
/// </summary>
public sealed partial class CrewManifestSystem
{
    /// <summary>The job an ID card names: an agent card's preset job, else the job whose name the card's title shows.</summary>
    public ProtoId<JobPrototype>? GetJobFromID(IdCardComponent card)
    {
        ProtoId<JobPrototype>? job = null;

        if (TryComp<PresetIdCardComponent>(card.Owner, out var preset) && HasComp<AgentIDCardComponent>(card.Owner))
            job = preset.JobName;

        if (job != null)
            return job;

        // WG-PORT: nullable-safe lookup by the card's job title
        var wgJob = _prototypeManager.EnumeratePrototypes<JobPrototype>()
            .FirstOrDefault(p => p.LocalizedName == card.LocalizedJobTitle);
        return wgJob == null ? (ProtoId<JobPrototype>?) null : new ProtoId<JobPrototype>(wgJob.ID);
    }
}
