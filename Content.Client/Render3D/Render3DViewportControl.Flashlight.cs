using Content.Shared._Horizon.CCVar;
using Content.Shared.Light.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Containers;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client.Render3D;

// StarHorizon: the flashlight of Goobstation's nullspace for the 3D view. While a flashlight the player holds or wears
// is on, a client-side cone light follows the camera's look direction. It is an ordinary 2D light, so the ground
// capture and with it the floor, walls and things in the 3D view are lit by it, and walls block it.
public sealed partial class Render3DViewportControl
{
    private static readonly EntProtoId FlashlightBeam = "Render3DFlashlightBeam";

    private EntityUid? _flashlight;

    private void UpdateFlashlight()
    {
        if (!_cfg.GetCVar(HorizonCCVars.Render3DFxFlashlight)
            || _player.LocalEntity is not { } player
            || !TryGetActiveLight(player, out var source))
        {
            DeleteFlashlight();
            return;
        }

        if (_flashlight is not { } beam || _entMan.Deleted(beam) || _entMan.GetComponent<TransformComponent>(beam).ParentUid != player)
        {
            DeleteFlashlight();
            beam = _entMan.SpawnEntity(FlashlightBeam, new EntityCoordinates(player, default));
            _flashlight = beam;
        }

        var lights = _entMan.System<PointLightSystem>();
        var light = _entMan.GetComponent<PointLightComponent>(beam);
        lights.SetColor(beam, source.Color, light);
        lights.SetRadius(beam, MathF.Max(source.Radius * 1.6f, 7f), light);
        lights.SetEnergy(beam, MathF.Max(source.Energy * 1.4f, 2f), light);

        // the cone points south at rotation zero (autoRot adds the entity's rotation); camera yaw zero looks north
        _xformSys!.SetWorldRotation(beam, new Angle(Camera.Yaw + Math.PI));
    }

    /// <summary>An enabled light on a flashlight in the player's hands, pockets or equipment slots.</summary>
    private bool TryGetActiveLight(EntityUid player, out PointLightComponent light)
    {
        light = default!;
        if (!_entMan.TryGetComponent(player, out ContainerManagerComponent? containers))
            return false;

        foreach (var container in containers.Containers.Values)
        {
            foreach (var item in container.ContainedEntities)
            {
                var on = _entMan.TryGetComponent(item, out HandheldLightComponent? handheld) && handheld.Activated
                         || _entMan.TryGetComponent(item, out UnpoweredFlashlightComponent? unpowered) && unpowered.LightOn;
                if (on && _entMan.TryGetComponent(item, out PointLightComponent? point) && point.Enabled)
                {
                    light = point;
                    return true;
                }
            }
        }

        return false;
    }

    private void DeleteFlashlight()
    {
        if (_flashlight is { } beam && !_entMan.Deleted(beam))
            _entMan.DeleteEntity(beam);

        _flashlight = null;
    }

    protected override void VisibilityChanged(bool newVisible)
    {
        base.VisibilityChanged(newVisible);
        if (!newVisible)
            DeleteFlashlight();
    }
}
