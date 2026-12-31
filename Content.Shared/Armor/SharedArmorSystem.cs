// Horizon
﻿using System.Diagnostics.CodeAnalysis;
using Content.Shared.Body.Components; // Horizon
using Content.Shared.Damage;
using Content.Shared.Examine;
using Content.Shared.Inventory;
using Content.Shared.Silicons.Borgs;
using Content.Shared.Verbs;
using Robust.Shared.Utility;

namespace Content.Shared.Armor;

/// <summary>
///     This handles logic relating to <see cref="ArmorComponent" />
/// </summary>
public abstract partial class SharedArmorSystem : EntitySystem
{
    [Dependency] private ExamineSystemShared _examine = default!;

    /// <inheritdoc />
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ArmorComponent, InventoryRelayedEvent<CoefficientQueryEvent>>(OnCoefficientQuery);
        SubscribeLocalEvent<ArmorComponent, InventoryRelayedEvent<DamageModifyEvent>>(OnDamageModify);
        SubscribeLocalEvent<ArmorComponent, DamageModifyEvent>(OnBodyDamageModify); // Horizon
        SubscribeLocalEvent<ArmorComponent, BorgModuleRelayedEvent<DamageModifyEvent>>(OnBorgDamageModify);
        SubscribeLocalEvent<ArmorComponent, GetVerbsEvent<ExamineVerb>>(OnArmorVerbExamine);
    }

    /// <summary>
    /// Get the total Damage reduction value of all equipment caught by the relay.
    /// </summary>
    /// <param name="ent">The item that's being relayed to</param>
    /// <param name="args">The event, contains the running count of armor percentage as a coefficient</param>
    private void OnCoefficientQuery(Entity<ArmorComponent> ent, ref InventoryRelayedEvent<CoefficientQueryEvent> args)
    {
        foreach (var armorCoefficient in ent.Comp.Modifiers.Coefficients)
        {
            args.Args.DamageModifiers.Coefficients[armorCoefficient.Key] = args.Args.DamageModifiers.Coefficients.TryGetValue(armorCoefficient.Key, out var coefficient) ? coefficient * armorCoefficient.Value : armorCoefficient.Value;
        }
    }

    private void OnDamageModify(EntityUid uid, ArmorComponent component, InventoryRelayedEvent<DamageModifyEvent> args)
    {
        if (TryApplyWoundHostArmor(uid, component, args)) return; // WOLFGATE(Wolfmed): HOOK 10

        args.Args.Damage = DamageSpecifier.ApplyModifierSet(args.Args.Damage,
            DamageSpecifier.PenetrateArmor(component.Modifiers, args.Args.ArmorPenetration)); // Goobstation added ArmorPenetration
    }

    private void OnBorgDamageModify(EntityUid uid, ArmorComponent component,
        ref BorgModuleRelayedEvent<DamageModifyEvent> args)
    {
        args.Args.Damage = DamageSpecifier.ApplyModifierSet(args.Args.Damage,
            DamageSpecifier.PenetrateArmor(component.Modifiers, args.Args.ArmorPenetration)); // Goobstation added ArmorPenetration
    }

    private void OnArmorVerbExamine(EntityUid uid, ArmorComponent component, GetVerbsEvent<ExamineVerb> args)
    {
        if (component.DoNotShowExamine && uid != args.User // Horizon Upstream
            || !args.CanInteract
            || !args.CanAccess
            || !component.ShowArmorOnExamine)
            return;

        var examineMarkup = GetArmorExamine(component.Modifiers);

        var ev = new ArmorExamineEvent(examineMarkup);
        RaiseLocalEvent(uid, ref ev);

        _examine.AddDetailedExamineVerb(args, component, examineMarkup,
            Loc.GetString("armor-examinable-verb-text"), "/Textures/Interface/VerbIcons/dot.svg.192dpi.png",
            Loc.GetString("armor-examinable-verb-message"));
    }

    /// <summary>
    /// Horizon: armor resist text as shown by the detailed examine verb, for callers that cannot use verbs
    /// (e.g. items inside the marketplace storage). Null if the item hides its armor values.
    /// </summary>
    public FormattedMessage? GetArmorExamineText(EntityUid uid, ArmorComponent? component = null)
    {
        if (!Resolve(uid, ref component, false) || !component.ShowArmorOnExamine)
            return null;

        var examineMarkup = GetArmorExamine(component.Modifiers);
        var ev = new ArmorExamineEvent(examineMarkup);
        RaiseLocalEvent(uid, ref ev);
        return examineMarkup;
    }

    private FormattedMessage GetArmorExamine(DamageModifierSet armorModifiers)
    {
        var msg = new FormattedMessage();
        msg.AddMarkupOrThrow(Loc.GetString("armor-examine"));

        foreach (var coefficientArmor in armorModifiers.Coefficients)
        {
            msg.PushNewline();

            // TODO: probably make these prototype fields or have a test that they all exist
            var armorType = Loc.GetString("armor-damage-type-" + coefficientArmor.Key.Id.ToLower());
            msg.AddMarkupOrThrow(Loc.GetString("armor-coefficient-value",
                ("type", armorType),
                ("value", MathF.Round((1f - coefficientArmor.Value) * 100, 1))
            ));
        }

        foreach (var flatArmor in armorModifiers.FlatReductions)
        {
            msg.PushNewline();

            var armorType = Loc.GetString("armor-damage-type-" + flatArmor.Key.Id.ToLower());
            msg.AddMarkupOrThrow(Loc.GetString("armor-reduction-value",
                ("type", armorType),
                ("value", flatArmor.Value)
            ));
        }

        return msg;
    }

    // Horizon start

    [SuppressMessage("Performance", "CA1822:Пометьте члены как статические")]
    public void ChangeComponentModifiers(Entity<ArmorComponent> ent, DamageModifierSet newModifiers)
    {
        // ReSharper disable once NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract
        ent.Comp.Modifiers ??= new DamageModifierSet();

        foreach (var (addType, addMod) in newModifiers.Coefficients)
        {
            ent.Comp.Modifiers.Coefficients[addType] = addMod;
        }
        foreach (var (addType, addMod) in newModifiers.FlatReductions)
        {
            ent.Comp.Modifiers.FlatReductions[addType] = addMod;
        }

        Dirty(ent.Owner, ent.Comp);
    }

    // WOLFGATE(Modsuits) START: MOD armor plating recomputes the whole set, so it replaces it instead of merging.
    public void SetModifiers(Entity<ArmorComponent> ent, DamageModifierSet modifiers)
    {
        ent.Comp.Modifiers = modifiers;
        Dirty(ent.Owner, ent.Comp);
    }
    // WOLFGATE END

     [SuppressMessage("Performance", "CA1822:Пометьте члены как статические")] // Horizon Upstream
     public void ChangeExamineState(Entity<ArmorComponent> ent, bool state)
     {
         ent.Comp.DoNotShowExamine = state;
         Dirty(ent.Owner, ent.Comp);
    }

    private void OnBodyDamageModify(EntityUid uid, ArmorComponent component, DamageModifyEvent args)
    {
        if (HasComp<BodyComponent>(uid))
            args.Damage = DamageSpecifier.ApplyModifierSet(args.Damage, component.Modifiers);
    }
    // Horizon end
}
