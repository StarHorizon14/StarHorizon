using Content.Shared.FixedPoint;
using Content.Shared._Onyx.Medical;
using Content.Shared._Shitmed.Targeting;
using Robust.Shared.Serialization;

namespace Content.Shared.MedicalScanner;

/// <summary>
/// On interacting with an entity retrieves the entity UID for use with getting the current damage of the mob.
/// </summary>
[Serializable, NetSerializable]
public sealed class HealthAnalyzerScannedUserMessage : BoundUserInterfaceMessage
{
    public HealthAnalyzerUiState State;

    public HealthAnalyzerScannedUserMessage(HealthAnalyzerUiState state)
    {
        State = state;
    }
}

/// <summary>
/// Contains the current state of a health analyzer control. Used for the health analyzer and cryo pod.
/// </summary>
[Serializable, NetSerializable]
public struct HealthAnalyzerUiState
{
    public readonly NetEntity? TargetEntity;
    public float Temperature;
    public float BloodLevel;
    public bool? ScanMode;
    public bool? Bleeding;
    public bool? Unrevivable;
    public bool? Unclonable; // Frontier
    public bool Printable; // Frontier
    public Dictionary<TargetBodyPart, TargetIntegrity>? Body; // Shitmed Change
    public NetEntity? Part; // Shitmed Change
    public HealthAnalyzerWoundDiagnostics? WoundDiagnostics; // WOLFGATE(Wolfmed): EXT 2, per-part wound findings, null for non-wound-hosts.
    public List<HealthAnalyzerOrganInfo>? Organs; // WOLFGATE(Wolfmed): EXT 2, organ health rows, null for non-wound-hosts.
    public List<HealthAnalyzerChemicalInfo>? Chemicals; // WOLFGATE(Wolfmed): EXT 2, bloodstream/chemical/stomach/lung contents.
    public Content.Shared._WG.WolfChem.Narcotics.WGAnalyzerConditions? Conditions; // WOLFGATE(WolfChem): drug levels, held effects and dependence
    public List<Robust.Shared.Prototypes.ProtoId<Content.Shared._WG.Augments.WGAugmentPrototype>>? Augments; // WOLFGATE(Augments): the cyberware in the body, for the organs tab
    public FixedPoint2? VitalDamage; // WOLFGATE(Wolfmed): EXT 2, the damage figure that decides crit on a wound host.

    public HealthAnalyzerUiState() {}

    public HealthAnalyzerUiState(NetEntity? targetEntity, float temperature, float bloodLevel, bool? scanMode, bool? bleeding, bool? unrevivable, bool? unclonable, bool printable = false) // Frontier: added unclonable, printable
    {
        TargetEntity = targetEntity;
        Temperature = temperature;
        BloodLevel = bloodLevel;
        ScanMode = scanMode;
        Bleeding = bleeding;
        Unrevivable = unrevivable;
        Unclonable = unclonable; // Frontier
        Printable = printable; // Frontier
    }
}

// Shitmed Change Start
[Serializable, NetSerializable]
public sealed class HealthAnalyzerPartMessage(NetEntity? owner, TargetBodyPart? bodyPart) : BoundUserInterfaceMessage
{
    public readonly NetEntity? Owner = owner;
    public readonly TargetBodyPart? BodyPart = bodyPart;
}
// Shitmed Change End
