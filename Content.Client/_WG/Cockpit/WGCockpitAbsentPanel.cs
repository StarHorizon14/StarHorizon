using Robust.Client.UserInterface;

namespace Content.Client._WG.Cockpit;

/// <summary>Stands in for a panel whose system this build does not have; the cockpit hides it and gives its room away.</summary>
public sealed class WGCockpitAbsentPanel : Control, IWGCockpitOptionalPage
{
    public bool Available => false;
}
