using Content.Shared._Horizon.Mech.Components;
using Content.Shared.Damage;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
namespace Content.Shared._Horizon.Medical.Surgery.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class EyeImplantComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class SkinImplantComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class BoneImplantComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class VesselsImplantComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class BloodPumpImplantComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class HandImplantComponent : Component;



[RegisterComponent, NetworkedComponent]
public sealed partial class OrganBrainComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganAppendixComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganEarsComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganLungsComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganHeartComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganStomachComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganLiverComponent : Component;
[RegisterComponent, NetworkedComponent]
public sealed partial class OrganKidneysComponent : Component;


[RegisterComponent, NetworkedComponent]
public sealed partial class OrganTongueComponent : Component
{
    [DataField]
    public bool IsMuted;
}


[RegisterComponent, NetworkedComponent]
public sealed partial class OrganVisualizationComponent : Component
{
    [DataField]
    public HumanoidVisualLayers Layer;
    [DataField]
    public ProtoId<HumanoidSpeciesSpriteLayer> Prototype;
}


[RegisterComponent, NetworkedComponent]
public sealed partial class FunctionalOrganComponent : Component
{
    [DataField("comps")]
    public ComponentRegistry? Components;

    [DataField("speed")]
    public float? IncreasedSpeed;

    [DataField("armor")]
    public DamageModifierSet? IncreasedArmor;
}


[RegisterComponent, NetworkedComponent]
public sealed partial class OrganTransplantDamageComponent : Component
{
    [DataField]
    public DamageSpecifier? InsertDamage;
    [DataField]
    public DamageSpecifier? RemoveDamage;
}
