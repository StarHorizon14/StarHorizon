using Content.Shared._Onyx.Wounds;
using Content.Shared._WG.Wolfmed.Medical;

namespace Content.Server._WG.Wolfmed.Medical;

/// <summary>The server half of <see cref="WolfmedReagentHealing"/>.</summary>
public sealed partial class WolfmedReagentHealingSystem : EntitySystem
{
    [Dependency] private WolfmedReagentDamageSystem _damage = default!;
    [Dependency] private WolfmedReagentWoundMendSystem _mend = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WoundHostComponent, WolfmedReagentChangeEvent>(OnChange);
        SubscribeLocalEvent<WoundHostComponent, WolfmedReagentHealedEvent>(OnHealed);
    }

    private void OnChange(Entity<WoundHostComponent> ent, ref WolfmedReagentChangeEvent args)
    {
        args.Change = _damage.ForWoundHost(ent, args.Change);
    }

    private void OnHealed(Entity<WoundHostComponent> ent, ref WolfmedReagentHealedEvent args)
    {
        _mend.Mend(ent, args.Types, args.Healed, args.Capabilities);
    }
}
