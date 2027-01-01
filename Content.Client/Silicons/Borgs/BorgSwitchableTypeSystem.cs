using Content.Shared.Movement.Components;
using Content.Shared.Silicons.Borgs;
using Content.Shared.Silicons.Borgs.Components;
using Robust.Client.GameObjects;

namespace Content.Client.Silicons.Borgs;

/// <summary>
/// Client side logic for borg type switching. Sets up primarily client-side visual information.
/// </summary>
/// <seealso cref="SharedBorgSwitchableTypeSystem"/>
/// <seealso cref="BorgSwitchableTypeComponent"/>
public sealed partial class BorgSwitchableTypeSystem : SharedBorgSwitchableTypeSystem
{
    [Dependency] private BorgSystem _borgSystem = default!;
    [Dependency] private AppearanceSystem _appearance = default!;
    [Dependency] private SpriteSystem _sprite = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BorgSwitchableTypeComponent, AfterAutoHandleStateEvent>(AfterStateHandler);
        SubscribeLocalEvent<BorgSwitchableTypeComponent, ComponentStartup>(OnComponentStartup);
    }

    private void OnComponentStartup(Entity<BorgSwitchableTypeComponent> ent, ref ComponentStartup args)
    {
        UpdateEntityAppearance(ent);
    }

    private void AfterStateHandler(Entity<BorgSwitchableTypeComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        UpdateEntityAppearance(ent);
    }

    // Horizon - changed from prototype to skins
    public override void UpdateEntityAppearance(
        Entity<BorgSwitchableTypeComponent> entity,
        BorgTypePrototype prototype)
    {
        if (TryComp(entity, out SpriteComponent? sprite))
        {
            var skin = entity.Comp.SelectedBorgSkin;
            if (skin.Sprite is { } rsi)
            {
                _sprite.LayerSetRsi((entity, sprite), BorgVisualLayers.Body, rsi, skin.SpriteBodyState);
                _sprite.LayerSetRsi((entity, sprite), BorgVisualLayers.Light, rsi, skin.SpriteNoMindState);
                _sprite.LayerSetRsi((entity, sprite), BorgVisualLayers.LightStatus, rsi, skin.SpriteToggleLightState);

                // Offset the layers and not the whole sprite: animations reset the sprite offset.
                _sprite.LayerSetOffset((entity, sprite), BorgVisualLayers.Body, skin.SpriteOffset);
                _sprite.LayerSetOffset((entity, sprite), BorgVisualLayers.Light, skin.SpriteOffset);
                _sprite.LayerSetOffset((entity, sprite), BorgVisualLayers.LightStatus, skin.SpriteOffset);
            }
            else
            {
                _sprite.LayerSetRsiState((entity, sprite), BorgVisualLayers.Body, skin.SpriteBodyState);
                _sprite.LayerSetRsiState((entity, sprite), BorgVisualLayers.LightStatus, skin.SpriteToggleLightState);
            }
        }

        if (TryComp(entity, out BorgChassisComponent? chassis))
        {
            _borgSystem.SetMindStates(
                (entity.Owner, chassis),
                entity.Comp.SelectedBorgSkin.SpriteHasMindState,
                entity.Comp.SelectedBorgSkin.SpriteNoMindState);

            if (TryComp(entity, out AppearanceComponent? appearance))
            {
                // Queue update so state changes apply.
                _appearance.QueueUpdate(entity, appearance);
            }
        }

        if (entity.Comp.SelectedBorgSkin.SpriteBodyMovementState is { } movementState)
        {
            var spriteMovement = EnsureComp<SpriteMovementComponent>(entity);
            spriteMovement.NoMovementLayers.Clear();
            spriteMovement.NoMovementLayers["movement"] = new PrototypeLayerData
            {
                State = entity.Comp.SelectedBorgSkin.SpriteBodyState,
            };
            spriteMovement.MovementLayers.Clear();
            spriteMovement.MovementLayers["movement"] = new PrototypeLayerData
            {
                State = movementState,
            };
        }
        else
        {
            RemComp<SpriteMovementComponent>(entity);
        }

        base.UpdateEntityAppearance(entity, prototype);
    }
}
