using Content.Shared.Emp;

namespace Content.Shared._WG.Modsuits.Modules;

public sealed partial class ModEmpPulseModuleSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ModEmpPulseModuleComponent, ModModuleUsedEvent>(OnUsed);
    }

    [Dependency] private SharedEmpSystem _emp = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    private void OnUsed(Entity<ModEmpPulseModuleComponent> ent, ref ModModuleUsedEvent args)
    {
        // StarHorizon: this fork's EmpPulse takes map coordinates and a duration in seconds
        _emp.EmpPulse(_transform.GetMapCoordinates(args.User), ent.Comp.Range, ent.Comp.EnergyConsumption, (float) ent.Comp.Duration.TotalSeconds);
        args.Handled = true;
    }
}
