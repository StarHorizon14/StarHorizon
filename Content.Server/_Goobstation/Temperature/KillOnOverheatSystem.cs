using Content.Server.Temperature.Components;
using Content.Shared.IdentityManagement;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Content.Shared.Damage.Components;

namespace Content.Server._Goobstation.Temperature;

public sealed partial class KillOnOverheatSystem : EntitySystem
{
    [Dependency] private readonly MobStateSystem _mob = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly Content.Server._WG.Wolfmed.Life.WolfmedOverheatSystem _wolfmedOverheat = default!; // WOLFGATE(Wolfmed)

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<KillOnOverheatComponent, TemperatureComponent, MobStateComponent>();
        while (query.MoveNext(out var uid, out var comp, out var temp, out var mob))
        {
            if (mob.CurrentState == MobState.Dead
                || temp.CurrentTemperature < comp.OverheatThreshold
                || HasComp<GodmodeComponent>(uid))
                continue;

            if (_wolfmedOverheat.TryOverheat(uid, comp.OverheatPopup)) // WOLFGATE(Wolfmed): heat on the parts, not an instant kill
                continue;

            var msg = Loc.GetString(comp.OverheatPopup, ("name", Identity.Name(uid, EntityManager)));
            _popup.PopupEntity(msg, uid, PopupType.LargeCaution);
            _mob.ChangeMobState(uid, MobState.Dead, mob);
        }
    }
}
