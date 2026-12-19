using Content.Server.Emp;
using Content.Shared._WG.Modsuits.Components;
using Content.Shared._WG.Modsuits.Modules;

namespace Content.Server._WG.Modsuits;

/// <summary>
/// StarHorizon: EmpAttemptEvent is server-only in this fork, while the ported MODsuit handlers are shared. An EMP
/// aimed straight at a suit or a ward module is forwarded as the shared ContainedEmpAttemptEvent, which
/// those handlers already answer the same way. A core needs no hook: EmpSystem asks the suit that contains it.
/// </summary>
public sealed class ModEmpBridgeSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ModSuitComponent, EmpAttemptEvent>(OnEmpAttempt);
        SubscribeLocalEvent<ModEmpWardComponent, EmpAttemptEvent>(OnEmpAttempt);
    }

    private void OnEmpAttempt(EntityUid uid, IComponent component, EmpAttemptEvent args)
    {
        var ev = new ContainedEmpAttemptEvent(uid);
        RaiseLocalEvent(uid, ref ev);
        if (ev.Cancelled)
            args.Cancel();
    }
}
