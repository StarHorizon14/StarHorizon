using Content.Server.Emp;
using Content.Shared._WG.Augments;

namespace Content.Server._WG.Augments;

/// <summary>An EMP scrambles a smartlink until it wears off. StarHorizon raises EMP events on the server only.</summary>
public sealed class WGSmartlinkEmpSystem : EntitySystem
{
    [Dependency] private readonly WGSmartlinkSystem _smartlink = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGSmartlinkComponent, EmpPulseEvent>(OnEmpPulse);
        SubscribeLocalEvent<WGSmartlinkComponent, EmpDisabledRemoved>(OnEmpOver);
    }

    private void OnEmpPulse(Entity<WGSmartlinkComponent> ent, ref EmpPulseEvent args)
    {
        args.Affected = true;
        args.Disabled = true;
        _smartlink.SetScrambled(ent, true);
    }

    private void OnEmpOver(Entity<WGSmartlinkComponent> ent, ref EmpDisabledRemoved args)
    {
        if (LifeStage(ent) < EntityLifeStage.Terminating)
            _smartlink.SetScrambled(ent, false);
    }
}
