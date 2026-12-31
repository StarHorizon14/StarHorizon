using System.Linq;
using Content.Shared._Horizon.Medical.Surgery.Components;
using Content.Shared._Shitmed.Medical.Surgery;
using Content.Shared._Shitmed.Medical.Surgery.Conditions;
using Robust.Shared.Reflection;

namespace Content.Server._Horizon.Medical.Surgery;

/// <summary>
/// Horizon's vocal cord surgery on Shitmed's surgery steps. Server only: most accents exist only there,
/// so the client could not tell whether the surgery is available.
/// </summary>
public sealed class VocalCordSurgerySystem : EntitySystem
{
    [Dependency] private readonly IReflectionManager _reflection = default!;

    private List<Type> _accents = new();

    public override void Initialize()
    {
        base.Initialize();

        _accents = _reflection.FindTypesWithAttribute<RegisterComponentAttribute>()
            .Where(type => type.Name.EndsWith("AccentComponent"))
            .ToList();

        SubscribeLocalEvent<SurgeryAnyAccentConditionComponent, SurgeryValidEvent>(OnValid);
        SubscribeLocalEvent<SurgeryRemoveAccentComponent, SurgeryStepEvent>(OnStep);
    }

    private void OnValid(Entity<SurgeryAnyAccentConditionComponent> ent, ref SurgeryValidEvent args)
    {
        foreach (var accent in _accents)
        {
            if (HasComp(args.Body, accent))
                return;
        }

        args.Cancelled = true;
    }

    private void OnStep(Entity<SurgeryRemoveAccentComponent> ent, ref SurgeryStepEvent args)
    {
        foreach (var accent in _accents)
        {
            if (HasComp(args.Body, accent))
                RemComp(args.Body, accent);
        }
    }
}
