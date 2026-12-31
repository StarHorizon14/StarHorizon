using Content.Server.Emp;
using Content.Shared._WG.EnergyShield;

namespace Content.Server._WG.EnergyShield;

/// <summary>StarHorizon: hands EMPs, whose events are server-only in this fork, to the shared energy shields.</summary>
public sealed partial class WGEnergyShieldEmpSystem : EntitySystem
{
    [Dependency] private WGEnergyShieldSystem _shield = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WGEnergyShieldComponent, EmpPulseEvent>(OnEmp);
    }

    private void OnEmp(Entity<WGEnergyShieldComponent> ent, ref EmpPulseEvent args)
    {
        if (_shield.Pulse(ent))
            args.Affected = true;
    }
}
