using Content.Shared._Horizon.Medical.Limbs;
using Content.Shared.Actions.Components;
using Content.Shared.Body.Components;

namespace Content.Server._Horizon.Medical.Limbs;
public sealed partial class CyberLimbSystem //: EntitySystem
{
    public void InitializeToggleable()
    {
        base.Initialize();
        SubscribeLocalEvent<BodyComponent, LimbAttachedEvent<IWithAction>>(IWithActionAttached);
        SubscribeLocalEvent<BodyComponent, LimbRemovedEvent<IWithAction>>(IWithActionRemoved);
    }

    private void IWithActionRemoved(Entity<BodyComponent> ent, ref LimbRemovedEvent<IWithAction> args)
    {
        // A limb that comes off with its tools out takes them along, or their hands would stay on the body.
        if (TryComp<LimbWithItemsComponent>(args.Limb, out var limb) && limb.Toggled)
            SetLimbToggled((args.Limb, limb), ent, false);

        _actions.RemoveProvidedActions(ent.Owner, args.Limb);
    }

    private void IWithActionAttached(Entity<BodyComponent> ent, ref LimbAttachedEvent<IWithAction> args)
    {
        if (!HasComp<ActionsComponent>(ent) || !HasComp<ActionsContainerComponent>(args.Limb))
            return;

        _actions.GrantContainedActions(_slEnt.Entity<ActionsComponent>(ent),
            _slEnt.Entity<ActionsContainerComponent>(args.Limb));
    }
}
