using System.Numerics;
using Content.Shared._Horizon.CCVar;

namespace Content.Client.Render3D;

// StarHorizon: camera motion ported from Goobstation's nullspace (NullspaceSystem.View): the eye dips and sways with
// each step, nods a little with the dip, leans into strafing and breathes when standing still. Lengths are in tiles.
public sealed partial class Render3DViewportControl
{
    private const float MotionWalkStride = 0.65f;
    private const float MotionRunStride = 0.9f;
    private const float MotionRunSpeed = 3.5f;

    private Vector2 _motionLast;
    private bool _motionHasLast;
    private Vector2 _motionVelocity;
    private float _motionPhase;
    private float _motionAmp;
    private float _motionRoll;

    private (Vector3 Offset, float Pitch, float Roll) Motion(Vector2 eyePos, Camera3D cam)
    {
        var dt = (float) _timing.FrameTime.TotalSeconds;
        if (!_cfg.GetCVar(HorizonCCVars.Render3DFxMotion) || dt <= 0f || dt > 0.25f)
        {
            _motionHasLast = false;
            _motionAmp = 0f;
            _motionRoll = 0f;
            return default;
        }

        // a teleport or a camera change is not walking
        if (!_motionHasLast || (eyePos - _motionLast).Length() > 1f)
        {
            _motionLast = eyePos;
            _motionHasLast = true;
        }

        var displacement = eyePos - _motionLast;
        _motionLast = eyePos;
        var speed = displacement.Length() / dt;
        _motionVelocity = Vector2.Lerp(_motionVelocity, displacement / dt, 1f - MathF.Exp(-20f * dt));

        var running = speed > MotionRunSpeed;
        _motionPhase += speed * dt * MathF.PI / (running ? MotionRunStride : MotionWalkStride);
        _motionPhase %= MathF.PI * 64f;

        var firstPerson = cam.Mode == CameraMode.FirstPerson;
        var targetAmp = speed < 0.2f ? 0f : running ? 0.05f : 0.028f;
        if (!firstPerson)
            targetAmp *= 0.5f;
        _motionAmp = Damp(_motionAmp, targetAmp, 8f, dt);

        var (sy, cy) = MathF.SinCos((float) cam.Yaw);
        var flatRight = new Vector2(cy, sy);
        _motionRoll = Damp(_motionRoll, -Vector2.Dot(_motionVelocity, flatRight) * (firstPerson ? 0.008f : 0.004f), 6f, dt);

        var time = (float) (_timing.RealTime.TotalSeconds % 3600.0);
        var bob = -_motionAmp * (1f - MathF.Abs(MathF.Sin(_motionPhase)));
        var sway = _motionAmp * 0.55f * MathF.Cos(_motionPhase);
        var idle = MathF.Sin(time * 1.3f) * 0.004f;

        var offset = new Vector3(flatRight.X * sway, flatRight.Y * sway, bob + idle);
        return (offset, bob * 0.4f, _motionRoll + sway * 0.25f);
    }

    private static float Damp(float current, float target, float rate, float dt)
    {
        return current + (target - current) * (1f - MathF.Exp(-rate * dt));
    }
}
