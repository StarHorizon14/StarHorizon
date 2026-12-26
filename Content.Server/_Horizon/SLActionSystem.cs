using System.Linq;
using System.Reflection;
using Content.Server.Actions;
using Content.Shared._Horizon.Medical.Limbs;
using Content.Shared.Actions;
using Content.Shared.Actions.Components;
using Robust.Shared.Reflection;

namespace Content.Server._Horizon;
public sealed partial class SLActionSystem : EntitySystem
{
    [Dependency] private readonly IReflectionManager _reflection = default!;
    [Dependency] private readonly ActionContainerSystem _actionContainer = default!;
    [Dependency] private readonly ActionsSystem _actions = default!;

    private static MethodInfo? s_handlerMethod;
    public override void Initialize()
    {
        base.Initialize();

        if (s_handlerMethod == null)
        {
            s_handlerMethod = typeof(SLActionSystem).GetMethod(
                nameof(InitActionGeneric),
                BindingFlags.NonPublic | BindingFlags.Instance
            );
        }

        this.SubscribeAllComponents<IWithAction, MapInitEvent>(_reflection, s_handlerMethod!);
    }

    private void InitActionGeneric<T>(Entity<T> ent, ref MapInitEvent ev)
        where T : IWithAction, IComponent
    {
        var actionEnt = ent.Comp.ActionEntity; // (╯‵□′)╯︵┻━┻

        if (_actionContainer.EnsureAction(ent, ref actionEnt, out var action, ent.Comp.Action) && ent.Comp.EntityIcon)
            _actions.SetEntityIcon(new Entity<ActionComponent?>(actionEnt.Value, action), ent); // (╯‵□′)╯︵┻━┻ ┻━┻ ┻━┻

        ent.Comp.ActionEntity = actionEnt; //(ヘ･_･)ヘ┳━┳

        var initEv = new ActionProviderMapInitEvent();
        RaiseLocalEvent(ent, ref initEv);
    }
}

/// <summary>
/// Raised on an entity with an <see cref="IWithAction"/> component on map init, after its action was created.
/// <see cref="SLActionSystem"/> already owns the <see cref="MapInitEvent"/> subscription for these components,
/// so systems that need to do something on map init should subscribe to this event instead.
/// </summary>
[ByRefEvent]
public readonly record struct ActionProviderMapInitEvent;
