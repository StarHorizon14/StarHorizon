using Content.Shared.Construction;
using Content.Shared.Construction.Steps;
using Content.Shared.DoAfter;

namespace Content.Server.Construction;

// WOLFGATE(NpcCrew): Mono's event, raised on a construction when a tool step starts, so an NPC crew can see a stranger
// cutting into their ship. Mono's duration event is left out: nothing ported needs it.
public sealed class ConstructionToolUseStartedEvent(
    EntityUid user,
    EntityUid tool,
    ConstructionGraphEdge edge,
    ToolConstructionGraphStep step,
    DoAfterId doAfter) : EntityEventArgs
{
    public EntityUid User { get; } = user;
    public EntityUid Tool { get; } = tool;
    public ConstructionGraphEdge Edge { get; } = edge;
    public ToolConstructionGraphStep Step { get; } = step;
    public DoAfterId DoAfter { get; } = doAfter;
}
