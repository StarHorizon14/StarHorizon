using Content.Shared.DoAfter;
using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.WeaponWrap;

[Serializable, NetSerializable]
public sealed partial class WeaponWrapApplyDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class WeaponWrapRemoveDoAfterEvent : SimpleDoAfterEvent;
