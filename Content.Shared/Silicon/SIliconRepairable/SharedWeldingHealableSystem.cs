using Content.Shared.DoAfter;
using Robust.Shared.Serialization;

namespace Content.Shared.Silicon.WeldingHealing;

public abstract partial class SharedWeldingHealableSystem : EntitySystem
{
    [Serializable, NetSerializable]
    protected sealed partial class SiliconRepairFinishedEvent : SimpleDoAfterEvent
    {
        public float Delay;
    }

    // WOLFGATE(Wolfmed): W6, a repair pass on one body part of a wound host.
    [Serializable, NetSerializable]
    protected sealed partial class WoundRepairFinishedEvent : SimpleDoAfterEvent
    {
        public NetEntity Part;
        public float Delay;
    }
}

