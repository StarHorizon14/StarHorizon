using Content.Shared.Strip.Components;

namespace Content.Shared._WG.Traits;

/// <summary>Shortens stripping for a body with <see cref="WGDeftHandsComponent"/>.</summary>
public sealed class WGDeftHandsSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGDeftHandsComponent, BeforeStripEvent>(OnBeforeStrip);
    }

    private void OnBeforeStrip(EntityUid uid, WGDeftHandsComponent component, BeforeStripEvent args)
    {
        args.Multiplier *= component.StripTimeMultiplier;
    }
}
