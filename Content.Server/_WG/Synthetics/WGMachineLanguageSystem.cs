using Content.Server._Horizon.Language;
using Content.Shared._Horizon.Language;
using Content.Shared._WG.Biotype;
using Content.Shared.Humanoid;
using Robust.Shared.Prototypes;

namespace Content.Server._WG.Synthetics;

/// <summary>
/// Gives a body converted to the Synthetic biotype the machines' language on top of its own, and takes it from one made
/// flesh again. A body with it on its prototype, or of a species that speaks it, keeps it whatever it is.
/// </summary>
public sealed partial class WGMachineLanguageSystem : EntitySystem
{
    [Dependency] private IComponentFactory _factory = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private LanguageSystem _language = default!;

    private static readonly ProtoId<LanguagePrototype> Machine = "Trinary";

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGBiotypeAppliedEvent>(OnBiotypeApplied);
    }

    private void OnBiotypeApplied(ref WGBiotypeAppliedEvent args)
    {
        // A body without languages of its own is understood by everyone, and would lose that by getting one.
        if (TerminatingOrDeleted(args.Mob) || !TryComp<LanguageSpeakerComponent>(args.Mob, out var speaker))
            return;

        if (args.Biotype == WGBiotype.Synthetic)
        {
            _language.AddSpokenLanguage(args.Mob, Machine, comp: speaker);
        }
        else if (!BornToIt(args.Mob) && speaker.Languages.Remove(Machine))
        {
            if (speaker.CurrentLanguage == Machine.Id)
                _language.SelectDefaultLanguage(args.Mob, speaker);
            else
                _language.UpdateUi(args.Mob, speaker);
        }
    }

    /// <summary>Whether the mob's own prototype or species speaks the language, whatever its biotype.</summary>
    private bool BornToIt(EntityUid mob)
    {
        if (TryComp<HumanoidAppearanceComponent>(mob, out var humanoid)
            && _prototypes.TryIndex(humanoid.Species, out var species)
            && species.DefaultLanguages.Contains(Machine))
            return true;

        return Prototype(mob) is { } proto
               && proto.TryComp<LanguageSpeakerComponent>(out var born, _factory)
               && born.Languages.ContainsKey(Machine);
    }
}
