using System.Linq;
using System.Reflection;
using Content.Shared._Horizon.Medical.Limbs;
using Content.Shared.Body.Components;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.Hands.Components;
using Content.Shared.Humanoid;

namespace Content.Server._Horizon.Medical.Limbs;

public sealed partial class LimbSystem //: SharedLimbSystem
{
    private static readonly MethodInfo? SRaiseLocalEventRefMethod;
    static LimbSystem()
    {
        SRaiseLocalEventRefMethod = typeof(LimbSystem)
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(m => m is { Name: nameof(RaiseLocalEvent), IsGenericMethodDefinition: true })
            .FirstOrDefault(m =>
            {
                var pars = m.GetParameters();
                if (pars.Length != 3)
                    return false;

                if (pars[0].ParameterType != typeof(EntityUid))
                    return false;

                if (!pars[1].ParameterType.IsByRef)
                    return false;

                return pars[2].ParameterType == typeof(bool);
            });
    }

    private void AddLimb(EntityUid bodyId, Entity<BodyPartComponent> limb)
    {
        // A hand of its own is given by HandsSystem; one that came inside an attached arm raises no event of its own.
        switch (limb.Comp.PartType)
        {
            case BodyPartType.Arm:
                if (limb.Comp.Children.Keys.Count == 0)
                    _body.TryCreatePartSlot(limb, limb.Comp.Symmetry == BodyPartSymmetry.Left ? "left hand" : "right hand", BodyPartType.Hand, out _);

                foreach (var slotId in limb.Comp.Children.Keys)
                {
                    var slotFullId = SharedBodySystem.GetPartSlotContainerId(slotId);
                    if (!_containers.TryGetContainer(limb, slotFullId, out var child))
                        continue;

                    foreach (var containedEnt in child.ContainedEntities)
                    {
                        if (TryComp(containedEnt, out BodyPartComponent? innerPart)
                            && innerPart.PartType == BodyPartType.Hand)
                            _hands.AddHand(bodyId, slotFullId, limb.Comp.Symmetry == BodyPartSymmetry.Left ? HandLocation.Left : HandLocation.Right);
                    }
                }
                break;
            case BodyPartType.Leg:
                if (limb.Comp.Children.Keys.Count == 0)
                    _body.TryCreatePartSlot(limb, limb.Comp.Symmetry == BodyPartSymmetry.Left ? "left foot" : "right foot", BodyPartType.Foot, out _);
                break;
        }

        foreach (var comp in EntityManager.GetComponents(limb))
        {
            if (comp is not IImplantable)
                continue;
            {
                var eventType = typeof(LimbAttachedEvent<>).MakeGenericType(comp.GetType());
                var limbAttachedEvent = Activator.CreateInstance(eventType, [limb.Owner, comp]);

                if (limbAttachedEvent != null)
                {
                    var closedMethod = SRaiseLocalEventRefMethod!.MakeGenericMethod(eventType);
                    closedMethod.Invoke(this, [bodyId, limbAttachedEvent, false]);
                }
            }

            foreach (var face in comp.GetType().GetInterfaces().Where(x => x.IsAssignableTo(typeof(IImplantable))))
            {
                var eventType = typeof(LimbAttachedEvent<>).MakeGenericType(face);
                var limbAttachedEvent = Activator.CreateInstance(eventType, [limb.Owner, comp]);

                if (limbAttachedEvent == null)
                    continue;

                var closedMethod = SRaiseLocalEventRefMethod!.MakeGenericMethod(eventType);
                closedMethod.Invoke(this, [bodyId, limbAttachedEvent, false]);
            }
        }
    }

    // Hands and feet drop off a removed arm or leg by themselves, SharedBodySystem.RemovePartChildren.
    private void RemoveLimb(EntityUid bodyId, EntityUid limb)
    {
        foreach (var comp in EntityManager.GetComponents(limb))
        {
            if (comp is not IImplantable)
                continue;
            {
                var eventType = typeof(LimbRemovedEvent<>).MakeGenericType(comp.GetType());
                var limbAttachedEvent = Activator.CreateInstance(eventType, limb, comp);
                if (limbAttachedEvent != null)
                {
                    var closedMethod = SRaiseLocalEventRefMethod!.MakeGenericMethod(eventType);
                    closedMethod.Invoke(this, [bodyId, limbAttachedEvent, false]);
                }
            }
            foreach (var face in comp.GetType().GetInterfaces().Where(x => x.IsAssignableTo(typeof(IImplantable))))
            {
                var eventType = typeof(LimbRemovedEvent<>).MakeGenericType(face);
                var limbAttachedEvent = Activator.CreateInstance(eventType, limb, comp);
                if (limbAttachedEvent == null)
                    continue;

                var closedMethod = SRaiseLocalEventRefMethod!.MakeGenericMethod(eventType);
                closedMethod.Invoke(this, [bodyId, limbAttachedEvent, false]);
            }
        }
    }
}
