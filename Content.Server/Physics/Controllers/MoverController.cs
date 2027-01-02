using Content.Shared._Horizon.Shuttles.Components;
using System.Numerics;
using System.Runtime.CompilerServices;
using Content.Server.Physics.Components; // Mono
using Content.Server._Horizon.Shuttles.Components; // Horizon
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Systems;
using Content.Shared.Friction;
using Content.Shared.Movement.Components;
using Content.Shared.Movement.Systems;
using Content.Shared.Shuttles.Components;
using Content.Shared.Shuttles.Systems;
using Content.Shared.Ghost; // Frontier
using Prometheus;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Events; // Mono
using Robust.Shared.Player;
using DroneConsoleComponent = Content.Server.Shuttles.DroneConsoleComponent;
using DependencyAttribute = Robust.Shared.IoC.DependencyAttribute;
using Robust.Shared.Map.Components;

namespace Content.Server.Physics.Controllers;

public sealed partial class MoverController : SharedMoverController
{
    private static readonly Gauge ActiveMoverGauge = Metrics.CreateGauge(
        "physics_active_mover_count",
        "Active amount of InputMovers being processed by MoverController");

    [Dependency] private Content.Server._WG.Dormancy.WGDormancySystem _wgDormancy = default!; // WOLFGATE(Dormancy): skips NPC bodies nobody is near
    [Dependency] private ThrusterSystem _thruster = default!;
    [Dependency] private SharedTransformSystem _xformSystem = default!;

    private Dictionary<EntityUid, (ShuttleComponent, List<(EntityUid, PilotComponent, InputMoverComponent, TransformComponent)>)> _shuttlePilots = new();

    private readonly List<EntityUid> _removedInputSources = new(); // Mono

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<RelayInputMoverComponent, PlayerAttachedEvent>(OnRelayPlayerAttached);
        SubscribeLocalEvent<RelayInputMoverComponent, PlayerDetachedEvent>(OnRelayPlayerDetached);
        SubscribeLocalEvent<InputMoverComponent, PlayerAttachedEvent>(OnPlayerAttached);
        SubscribeLocalEvent<InputMoverComponent, PlayerDetachedEvent>(OnPlayerDetached);
        SubscribeLocalEvent<PilotedShuttleComponent, StartCollideEvent>(PilotedShuttleRelayEvent); // Mono
    }

    // Mono
    private void PilotedShuttleRelayEvent<TEvent>(Entity<PilotedShuttleComponent> entity, ref TEvent args)
    {
        foreach (var source in entity.Comp.InputSources)
        {
            var relayEv = new PilotedShuttleRelayedEvent<TEvent>(args);
            RaiseLocalEvent(source, ref relayEv);
        }
    }

    /// <summary>
    /// Mono: registers a non-player entity as an input source for a shuttle.
    /// It will be queried with <see cref="GetShuttleInputsEvent"/> every tick until it stops responding.
    /// </summary>
    public void AddPilot(EntityUid shuttleUid, EntityUid source)
    {
        var piloted = EnsureComp<PilotedShuttleComponent>(shuttleUid);
        piloted.InputSources.Add(source);
    }

    /// <summary>
    /// Mono: shuttle angular acceleration from its angular thrust.
    /// </summary>
    public float GetAngularAcceleration(ShuttleComponent shuttle, PhysicsComponent body)
    {
        return GetTorque(shuttle) * body.InvI; // WOLFGATE(Mono): shuttle.AngularThrust, now with the pilot's multiplier
    }

    // WOLFGATE(Mono) START: Mono's thrust queries, as AI pilots and steering plan with them.
    /// <summary>
    /// Get a shuttle's torque, with its current turning multiplier.
    /// </summary>
    public float GetTorque(ShuttleComponent shuttle)
    {
        return shuttle.AngularThrust * shuttle.AngularMultiplier;
    }

    /// <summary>
    /// Get shuttle thrust force in a given local direction, as the shuttle would get it now: with its current
    /// thrust multiplier, and with nothing along its velocity once it is at the most speed that direction allows.
    /// StarHorizon: Mono scales thrust down with speed; this fork caps speed instead (<see cref="ObtainMaxVel"/>),
    /// so the answer follows this fork's movement, the one the shuttle actually gets.
    /// </summary>
    public Vector2 GetDirectionThrust(Vector2 dir, ShuttleComponent shuttle, PhysicsComponent body, TransformComponent xform)
    {
        var thrust = GetDirectionThrust(dir, shuttle) * shuttle.AccelerationMultiplier;
        if (thrust.LengthSquared() == 0f)
            return Vector2.Zero;

        var localVel = (-xform.LocalRotation).RotateVec(body.LinearVelocity);
        if (localVel.LengthSquared() > 0f && Vector2.Dot(thrust, localVel) > 0f
            && localVel.Length() >= ObtainMaxVel(localVel, shuttle, body).Length())
        {
            var along = localVel.Normalized();
            thrust -= Vector2.Dot(thrust, along) * along;
        }

        return thrust;
    }

    /// <summary>
    /// Get shuttle acceleration in a given local direction.
    /// </summary>
    public Vector2 GetDirectionAccel(Vector2 dir, ShuttleComponent shuttle, PhysicsComponent body, TransformComponent xform)
    {
        return GetDirectionThrust(dir, shuttle, body, xform) * body.InvMass;
    }

    /// <summary>
    /// Get shuttle thrust force in a given world direction.
    /// </summary>
    public Vector2 GetWorldDirectionThrust(Vector2 dir, ShuttleComponent shuttle, PhysicsComponent body, TransformComponent xform)
    {
        return xform.LocalRotation.RotateVec(GetDirectionThrust((-xform.LocalRotation).RotateVec(dir), shuttle, body, xform));
    }

    /// <summary>
    /// Get shuttle acceleration in a given world direction.
    /// </summary>
    public Vector2 GetWorldDirectionAccel(Vector2 dir, ShuttleComponent shuttle, PhysicsComponent body, TransformComponent xform)
    {
        return GetWorldDirectionThrust(dir, shuttle, body, xform) * body.InvMass;
    }
    // WOLFGATE END

    /// <summary>
    /// Mono: shuttle thrust force in a given local direction.
    /// </summary>
    public Vector2 GetDirectionThrust(Vector2 dir, ShuttleComponent shuttle)
    {
        if (dir.LengthSquared() == 0f)
            return Vector2.Zero;

        dir = dir.Normalized();

        var horizIndex = dir.X > 0 ? 1 : 3; // east else west
        var vertIndex = dir.Y > 0 ? 2 : 0; // north else south
        var horizScale = MathF.Abs(shuttle.LinearThrust[horizIndex] / dir.X);
        var vertScale = MathF.Abs(shuttle.LinearThrust[vertIndex] / dir.Y);

        // prevent NaNs
        return dir * (dir.X == 0 ? vertScale : dir.Y == 0 ? horizScale : MathF.Min(horizScale, vertScale));
    }

    private void OnRelayPlayerAttached(Entity<RelayInputMoverComponent> entity, ref PlayerAttachedEvent args)
    {
        if (MoverQuery.TryGetComponent(entity.Comp.RelayEntity, out var inputMover))
            SetMoveInput((entity.Comp.RelayEntity, inputMover), MoveButtons.None);
    }

    private void OnRelayPlayerDetached(Entity<RelayInputMoverComponent> entity, ref PlayerDetachedEvent args)
    {
        if (MoverQuery.TryGetComponent(entity.Comp.RelayEntity, out var inputMover))
            SetMoveInput((entity.Comp.RelayEntity, inputMover), MoveButtons.None);
    }

    private void OnPlayerAttached(Entity<InputMoverComponent> entity, ref PlayerAttachedEvent args)
    {
        SetMoveInput(entity, MoveButtons.None);
    }

    private void OnPlayerDetached(Entity<InputMoverComponent> entity, ref PlayerDetachedEvent args)
    {
        SetMoveInput(entity, MoveButtons.None);
    }

    protected override bool CanSound()
    {
        return true;
    }

    private HashSet<EntityUid> _moverAdded = new();
    private List<Entity<InputMoverComponent>> _movers = new();

    private void InsertMover(Entity<InputMoverComponent> source)
    {
        if (TryComp(source, out MovementRelayTargetComponent? relay))
        {
            if (TryComp(relay.Source, out InputMoverComponent? relayMover))
            {
                InsertMover((relay.Source, relayMover));
            }
        }

        // Already added
        if (!_moverAdded.Add(source.Owner))
            return;

        _movers.Add(source);
    }

    public override void UpdateBeforeSolve(bool prediction, float frameTime)
    {
        base.UpdateBeforeSolve(prediction, frameTime);

        _moverAdded.Clear();
        _movers.Clear();
        var inputQueryEnumerator = AllEntityQuery<InputMoverComponent>();

        // Need to order mob movement so that movers don't run before their relays.
        while (inputQueryEnumerator.MoveNext(out var uid, out var mover))
        {
            if (IsPaused(uid) && !HasComp<GhostComponent>(uid)) // Frontier: Skip processing paused entities. Ghosts are excepted for mapping reasons
                continue; // Frontier

            // WOLFGATE(Dormancy): an NPC at rest with no input on planet ground no player is near has nothing to move
            if (mover.HeldMoveButtons == MoveButtons.None && !HasComp<MovementRelayTargetComponent>(uid) && _wgDormancy.MoverSleeps(uid))
                continue;

            InsertMover((uid, mover));
        }

        foreach (var mover in _movers)
        {
            HandleMobMovement(mover, frameTime);
        }

        ActiveMoverGauge.Set(_movers.Count);

        HandleShuttleMovement(frameTime);
    }

    public (Vector2 Strafe, float Rotation, float Brakes) GetPilotVelocityInput(PilotComponent component)
    {
        if (!Timing.InSimulation)
        {
            // Outside of simulation we'll be running client predicted movement per-frame.
            // So return a full-length vector as if it's a full tick.
            // Physics system will have the correct time step anyways.
            ResetSubtick(component);
            ApplyTick(component, 1f);
            return (component.CurTickStrafeMovement, component.CurTickRotationMovement, component.CurTickBraking);
        }

        float remainingFraction;

        if (Timing.CurTick > component.LastInputTick)
        {
            component.CurTickStrafeMovement = Vector2.Zero;
            component.CurTickRotationMovement = 0f;
            component.CurTickBraking = 0f;
            remainingFraction = 1;
        }
        else
        {
            remainingFraction = (ushort.MaxValue - component.LastInputSubTick) / (float) ushort.MaxValue;
        }

        ApplyTick(component, remainingFraction);

        // Logger.Info($"{curDir}{walk}{sprint}");
        return (component.CurTickStrafeMovement, component.CurTickRotationMovement, component.CurTickBraking);
    }

    private void ResetSubtick(PilotComponent component)
    {
        if (Timing.CurTick <= component.LastInputTick) return;

        component.CurTickStrafeMovement = Vector2.Zero;
        component.CurTickRotationMovement = 0f;
        component.CurTickBraking = 0f;
        component.LastInputTick = Timing.CurTick;
        component.LastInputSubTick = 0;
    }

    protected override void HandleShuttleInput(EntityUid uid, ShuttleButtons button, ushort subTick, bool state)
    {
        if (!TryComp<PilotComponent>(uid, out var pilot) || pilot.Console == null)
            return;

        ResetSubtick(pilot);

        if (subTick >= pilot.LastInputSubTick)
        {
            var fraction = (subTick - pilot.LastInputSubTick) / (float) ushort.MaxValue;

            ApplyTick(pilot, fraction);
            pilot.LastInputSubTick = subTick;
        }

        var buttons = pilot.HeldButtons;

        if (state)
        {
            buttons |= button;
        }
        else
        {
            buttons &= ~button;
        }

        pilot.HeldButtons = buttons;
    }

    private static void ApplyTick(PilotComponent component, float fraction)
    {
        var x = 0;
        var y = 0;
        var rot = 0;
        int brake;

        if ((component.HeldButtons & ShuttleButtons.StrafeLeft) != 0x0)
        {
            x -= 1;
        }

        if ((component.HeldButtons & ShuttleButtons.StrafeRight) != 0x0)
        {
            x += 1;
        }

        component.CurTickStrafeMovement.X += x * fraction;

        if ((component.HeldButtons & ShuttleButtons.StrafeUp) != 0x0)
        {
            y += 1;
        }

        if ((component.HeldButtons & ShuttleButtons.StrafeDown) != 0x0)
        {
            y -= 1;
        }

        component.CurTickStrafeMovement.Y += y * fraction;

        if ((component.HeldButtons & ShuttleButtons.RotateLeft) != 0x0)
        {
            rot -= 1;
        }

        if ((component.HeldButtons & ShuttleButtons.RotateRight) != 0x0)
        {
            rot += 1;
        }

        component.CurTickRotationMovement += rot * fraction;

        if ((component.HeldButtons & ShuttleButtons.Brake) != 0x0)
        {
            brake = 1;
        }
        else
        {
            brake = 0;
        }

        component.CurTickBraking += brake * fraction;
    }

    /// <summary>
    /// Helper function to extrapolate max velocity for a given Vector2 (really, its angle) and shuttle.
    /// </summary>
    private Vector2 ObtainMaxVel(Vector2 vel, ShuttleComponent shuttle, PhysicsComponent body, float? pilotCap = null) // mono. WOLFGATE(Mono): pilotCap
    {
        if (vel.Length() == 0f)
            return Vector2.Zero;

        vel.Normalize(); // Mono

        // this math could PROBABLY be simplified for performance
        // probably
        //             __________________________________
        //            / /    __   __ \2   /    __   __ \2
        // O = I : _ /  |I * | 1/H | |  + |I * |  0  | |
        //          V   \    |_ 0 _| /    \    |_1/V_| /

        var horizIndex = vel.X > 0 ? 1 : 3; // east else west
        var vertIndex = vel.Y > 0 ? 2 : 0; // north else south

        // Mono
        var horizThrust = vel.X * shuttle.LinearThrust[horizIndex];
        var vertThrust = vel.Y * shuttle.LinearThrust[vertIndex];

        // Mono - scale max velocity depending on TWR
        var thrust = MathF.Sqrt(horizThrust * horizThrust + vertThrust * vertThrust);
        var twr = thrust / body.Mass;
        var twrMult = MathF.Pow(twr / shuttle.BaseMaxVelocityTWR, shuttle.MaxVelocityScalingExponent);

        // Mono - minor optimisation
        var horizComp = vel.X == 0 ? 0 : vel.X * shuttle.BaseLinearThrust[horizIndex] / horizThrust; // Frontier: LinearThrust<BaseLinearThrust
        var vertComp = vel.Y == 0 ? 0 : vel.Y * shuttle.BaseLinearThrust[vertIndex] / vertThrust; // Frontier: LinearThrust<BaseLinearThrust

        // Mono
        return vel * MathF.Min(shuttle.BaseMaxLinearVelocity * twrMult / MathF.Sqrt(horizComp * horizComp + vertComp * vertComp), MathF.Min(shuttle.UpperMaxVelocity, MathF.Min(shuttle.SetMaxVelocity, pilotCap ?? float.MaxValue))); // WOLFGATE(Mono): an input source's speed cap
    }

    private void HandleShuttleMovement(float frameTime)
    {
        _shuttlePropulsion.Clear(); // WOLFGATE(TractorBeam)
        var newPilots = new Dictionary<EntityUid, (ShuttleComponent Shuttle, List<(EntityUid PilotUid, PilotComponent Pilot, InputMoverComponent Mover, TransformComponent ConsoleXform)>)>();

        // We just mark off their movement and the shuttle itself does its own movement
        var activePilotQuery = EntityQueryEnumerator<PilotComponent, InputMoverComponent>();
        var shuttleQuery = GetEntityQuery<ShuttleComponent>();
        while (activePilotQuery.MoveNext(out var uid, out var pilot, out var mover))
        {
            var consoleEnt = pilot.Console;

            // TODO: This is terrible. Just make a new mover and also make it remote piloting + device networks
            if (TryComp<DroneConsoleComponent>(consoleEnt, out var cargoConsole))
            {
                consoleEnt = cargoConsole.Entity;
            }

            if (!TryComp(consoleEnt, out TransformComponent? xform)) continue;

            var gridId = xform.GridUid;
            // This tries to see if the grid is a shuttle and if the console should work.
            if (!TryComp<MapGridComponent>(gridId, out var _) ||
                !shuttleQuery.TryGetComponent(gridId, out var shuttleComponent) ||
                !shuttleComponent.Enabled)
                continue;

            if (!newPilots.TryGetValue(gridId!.Value, out var pilots))
            {
                pilots = (shuttleComponent, new List<(EntityUid, PilotComponent, InputMoverComponent, TransformComponent)>());
                newPilots[gridId.Value] = pilots;
            }

            pilots.Item2.Add((uid, pilot, mover, xform));
        }

        // Mono: shuttles steered only by non-player input sources (autopilot) get processed with no player pilots
        var aiQuery = EntityQueryEnumerator<PilotedShuttleComponent, ShuttleComponent>();
        while (aiQuery.MoveNext(out var aiUid, out var aiPiloted, out var aiShuttle))
        {
            if (aiPiloted.InputSources.Count == 0)
            {
                aiPiloted.ActiveSources = 0;
                continue;
            }

            if (aiShuttle.Enabled && !newPilots.ContainsKey(aiUid))
                newPilots[aiUid] = (aiShuttle, new List<(EntityUid, PilotComponent, InputMoverComponent, TransformComponent)>());
        }

        // Horizon: FTL concentration brakes a shuttle with the engines even if nobody is at the helm
        var concentrationQuery = EntityQueryEnumerator<FtlConcentrationComponent, ShuttleComponent>();
        while (concentrationQuery.MoveNext(out var concentrationUid, out _, out var concentrationShuttle))
        {
            if (concentrationShuttle.Enabled && !newPilots.ContainsKey(concentrationUid))
                newPilots[concentrationUid] = (concentrationShuttle, new List<(EntityUid, PilotComponent, InputMoverComponent, TransformComponent)>());
        }

        // Reset inputs for non-piloted shuttles.
        foreach (var (shuttleUid, (shuttle, _)) in _shuttlePilots)
        {
            if (newPilots.ContainsKey(shuttleUid) || CanPilot(shuttleUid))
                continue;

            _thruster.DisableLinearThrusters(shuttle);
        }

        _shuttlePilots = newPilots;

        // Collate all of the linear / angular velocites for a shuttle
        // then do the movement input once for it.
        var xformQuery = GetEntityQuery<TransformComponent>();
        foreach (var (shuttleUid, (shuttle, pilots)) in _shuttlePilots)
        {
            if (Paused(shuttleUid) || CanPilot(shuttleUid) || !TryComp<PhysicsComponent>(shuttleUid, out var body))
                continue;

            var forceBefore = body.Force; // WOLFGATE(TractorBeam)
            var torqueBefore = body.Torque; // WOLFGATE(TractorBeam)

            var shuttleNorthAngle = _xformSystem.GetWorldRotation(shuttleUid, xformQuery);

            // Collate movement linear and angular inputs together
            var linearInput = Vector2.Zero;
            var brakeInput = 0f;
            var angularInput = 0f;
            var linearCount = 0;
            var brakeCount = 0;
            var angularCount = 0;
            var activeSources = 0; // Mono

            // WOLFGATE(Mono) START: the input sources' multipliers and speed cap, averaged; a player sets none
            var angularMul = 0f;
            var accelMul = 0f;
            var mulCount = 0;
            var setMaxVel = (float?) 0f;
            shuttle.LastThrust = Vector2.Zero;
            // WOLFGATE END

            foreach (var (pilotUid, pilot, _, consoleXform) in pilots)
            {
                var (strafe, rotation, brakes) = GetPilotVelocityInput(pilot);

                // WOLFGATE(Mono) START: a player's traits, augments and drugs change how they fly
                var pilotAngularMul = 1f;
                var pilotAccelMul = 1f;
                if (HasComp<ActorComponent>(pilotUid))
                {
                    ShuttleInput? given = brakes > 0f || strafe.Length() > 0f || rotation != 0f
                        ? new ShuttleInput(strafe, rotation, brakes)
                        : null;
                    var pilotEv = new GetShuttleInputsEvent(frameTime, shuttleUid, given, true);
                    RaiseLocalEvent(pilotUid, ref pilotEv);
                    (strafe, rotation, brakes) = pilotEv.Input ?? new ShuttleInput(Vector2.Zero, 0f, 0f);
                    pilotAngularMul = pilotEv.AngularMul;
                    pilotAccelMul = pilotEv.AccelMul;
                }
                // WOLFGATE END

                if (brakes > 0f || strafe.Length() > 0f || rotation != 0f) // Mono
                {
                    activeSources++;
                    // WOLFGATE(Mono): a player at the console has no speed cap
                    angularMul += pilotAngularMul;
                    accelMul += pilotAccelMul;
                    mulCount++;
                    setMaxVel = null;
                }

                if (brakes > 0f)
                {
                    brakeInput += brakes;
                    brakeCount++;
                }

                if (strafe.Length() > 0f)
                {
                    var offsetRotation = consoleXform.LocalRotation;
                    linearInput += offsetRotation.RotateVec(strafe);
                    linearCount++;
                }

                if (rotation != 0f)
                {
                    angularInput += rotation;
                    angularCount++;
                }
            }

            // Mono: gather input from non-player sources such as autopilots
            if (TryComp<PilotedShuttleComponent>(shuttleUid, out var piloted))
            {
                _removedInputSources.Clear();
                foreach (var source in piloted.InputSources)
                {
                    var inputsEv = new GetShuttleInputsEvent(frameTime, shuttleUid);
                    RaiseLocalEvent(source, ref inputsEv);

                    if (!inputsEv.GotInput)
                    {
                        _removedInputSources.Add(source);
                        continue;
                    }

                    if (inputsEv.Input is not { } input)
                        continue;

                    activeSources++;

                    // WOLFGATE(Mono) START
                    angularMul += inputsEv.AngularMul;
                    accelMul += inputsEv.AccelMul;
                    mulCount++;
                    if (setMaxVel != null && inputsEv.SetMaxVelocity != null)
                        setMaxVel += inputsEv.SetMaxVelocity;
                    else
                        setMaxVel = null;
                    // WOLFGATE END

                    // AI input is already in the shuttle's local frame.
                    var strafe = input.Strafe.LengthSquared() > 1f ? input.Strafe.Normalized() : input.Strafe;
                    var brakes = MathF.Min(input.Brakes, 1f);
                    var rotation = Math.Clamp(input.Rotation, -1f, 1f);

                    if (brakes > 0f)
                    {
                        brakeInput += brakes;
                        brakeCount++;
                    }

                    if (strafe.Length() > 0f)
                    {
                        linearInput += strafe;
                        linearCount++;
                    }

                    if (rotation != 0f)
                    {
                        angularInput += rotation;
                        angularCount++;
                    }
                }

                foreach (var source in _removedInputSources)
                {
                    piloted.InputSources.Remove(source);
                }

                piloted.ActiveSources = activeSources;
            }
            // End Mono

            // Horizon: FTL concentration holds the brakes like a pilot holding space
            if (HasComp<FtlConcentrationComponent>(shuttleUid))
            {
                brakeInput += 1f;
                brakeCount++;
            }

            // WOLFGATE(Mono) START
            if (mulCount == 0)
            {
                shuttle.AngularMultiplier = shuttle.AccelerationMultiplier = 1f;
                setMaxVel = null;
            }
            else
            {
                shuttle.AngularMultiplier = angularMul / mulCount;
                shuttle.AccelerationMultiplier = accelMul / mulCount;
                if (setMaxVel != null)
                    setMaxVel /= mulCount;
            }
            // WOLFGATE END

            // Don't slow down the shuttle if there's someone just looking at the console
            linearInput /= Math.Max(1, linearCount);
            angularInput /= Math.Max(1, angularCount);
            brakeInput /= Math.Max(1, brakeCount);

            // Handle shuttle movement
            if (brakeInput > 0f)
            {
                if (body.LinearVelocity.Length() > 0f)
                {
                    // Minimum brake velocity for a direction to show its thrust appearance.
                    const float appearanceThreshold = 0.1f;

                    // Get velocity relative to the shuttle so we know which thrusters to fire
                    var shuttleVelocity = (-shuttleNorthAngle).RotateVec(body.LinearVelocity);
                    var force = Vector2.Zero;

                    if (shuttleVelocity.X < 0f)
                    {
                        _thruster.DisableLinearThrustDirection(shuttle, DirectionFlag.West);

                        if (shuttleVelocity.X < -appearanceThreshold)
                            _thruster.EnableLinearThrustDirection(shuttle, DirectionFlag.East);

                        var index = (int) Math.Log2((int) DirectionFlag.East);
                        force.X += shuttle.LinearThrust[index];
                    }
                    else if (shuttleVelocity.X > 0f)
                    {
                        _thruster.DisableLinearThrustDirection(shuttle, DirectionFlag.East);

                        if (shuttleVelocity.X > appearanceThreshold)
                            _thruster.EnableLinearThrustDirection(shuttle, DirectionFlag.West);

                        var index = (int) Math.Log2((int) DirectionFlag.West);
                        force.X -= shuttle.LinearThrust[index];
                    }

                    if (shuttleVelocity.Y < 0f)
                    {
                        _thruster.DisableLinearThrustDirection(shuttle, DirectionFlag.South);

                        if (shuttleVelocity.Y < -appearanceThreshold)
                            _thruster.EnableLinearThrustDirection(shuttle, DirectionFlag.North);

                        var index = (int) Math.Log2((int) DirectionFlag.North);
                        force.Y += shuttle.LinearThrust[index];
                    }
                    else if (shuttleVelocity.Y > 0f)
                    {
                        _thruster.DisableLinearThrustDirection(shuttle, DirectionFlag.North);

                        if (shuttleVelocity.Y > appearanceThreshold)
                            _thruster.EnableLinearThrustDirection(shuttle, DirectionFlag.South);

                        var index = (int) Math.Log2((int) DirectionFlag.South);
                        force.Y -= shuttle.LinearThrust[index];
                    }

                    var impulse = force * brakeInput * ShuttleComponent.BrakeCoefficient * shuttle.AccelerationMultiplier; // WOLFGATE(Mono): AccelerationMultiplier
                    impulse = shuttleNorthAngle.RotateVec(impulse);
                    var forceMul = frameTime * body.InvMass;
                    var maxVelocity = (-body.LinearVelocity).Length() / forceMul;

                    // Don't overshoot
                    if (impulse.Length() > maxVelocity)
                        impulse = impulse.Normalized() * maxVelocity;

                    shuttle.LastThrust += impulse / body.FixturesMass; // WOLFGATE(Mono)
                    PhysicsSystem.ApplyForce(shuttleUid, impulse, body: body);
                }
                else
                {
                    _thruster.DisableLinearThrusters(shuttle);
                }

                if (body.AngularVelocity != 0f)
                {
                    var torque = GetTorque(shuttle) * brakeInput * (body.AngularVelocity > 0f ? -1f : 1f) * ShuttleComponent.BrakeCoefficient; // WOLFGATE(Mono): GetTorque
                    var torqueMul = body.InvI * frameTime;

                    if (body.AngularVelocity > 0f)
                    {
                        torque = MathF.Max(-body.AngularVelocity / torqueMul, torque);
                    }
                    else
                    {
                        torque = MathF.Min(-body.AngularVelocity / torqueMul, torque);
                    }

                    if (!torque.Equals(0f))
                    {
                        PhysicsSystem.ApplyTorque(shuttleUid, torque, body: body);
                        _thruster.SetAngularThrust(shuttle, true);
                    }
                }
                else
                {
                    _thruster.SetAngularThrust(shuttle, false);
                }
            }

            if (linearInput.Length().Equals(0f))
            {
                PhysicsSystem.SetSleepingAllowed(shuttleUid, body, true);

                if (brakeInput.Equals(0f))
                    _thruster.DisableLinearThrusters(shuttle);
            }
            else
            {
                PhysicsSystem.SetSleepingAllowed(shuttleUid, body, false);
                var angle = linearInput.ToWorldAngle();
                var linearDir = angle.GetDir();
                var dockFlag = linearDir.AsFlag();
                var totalForce = Vector2.Zero;

                // Won't just do cardinal directions.
                foreach (DirectionFlag dir in Enum.GetValues(typeof(DirectionFlag)))
                {
                    // Brain no worky but I just want cardinals
                    switch (dir)
                    {
                        case DirectionFlag.South:
                        case DirectionFlag.East:
                        case DirectionFlag.North:
                        case DirectionFlag.West:
                            break;
                        default:
                            continue;
                    }

                    if ((dir & dockFlag) == 0x0)
                    {
                        _thruster.DisableLinearThrustDirection(shuttle, dir);
                        continue;
                    }

                    var force = Vector2.Zero;
                    var index = (int) Math.Log2((int) dir);
                    var thrust = shuttle.LinearThrust[index];

                    switch (dir)
                    {
                        case DirectionFlag.North:
                            force.Y += thrust;
                            break;
                        case DirectionFlag.South:
                            force.Y -= thrust;
                            break;
                        case DirectionFlag.East:
                            force.X += thrust;
                            break;
                        case DirectionFlag.West:
                            force.X -= thrust;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException($"Attempted to apply thrust to shuttle {shuttleUid} along invalid dir {dir}.");
                    }

                    _thruster.EnableLinearThrustDirection(shuttle, dir);
                    var impulse = force * linearInput.Length() * shuttle.AccelerationMultiplier; // WOLFGATE(Mono): AccelerationMultiplier
                    totalForce += impulse;
                }

                var forceMul = frameTime * body.InvMass;

                var localVel = (-shuttleNorthAngle).RotateVec(body.LinearVelocity);
                // Mono - ObtainMaxVel takes body
                var maxVelocity = ObtainMaxVel(localVel, shuttle, body, setMaxVel); // max for current travel dir. WOLFGATE(Mono): setMaxVel
                var maxWishVelocity = ObtainMaxVel(totalForce, shuttle, body, setMaxVel); // WOLFGATE(Mono): setMaxVel
                var properAccel = (maxWishVelocity - localVel) / forceMul;

                var finalForce = Vector2Dot(totalForce, properAccel.Normalized()) * properAccel.Normalized();

                if (localVel.Length() >= maxVelocity.Length() && Vector2.Dot(totalForce, localVel) > 0f)
                    finalForce -= Vector2.Dot(totalForce, localVel.Normalized()) * localVel.Normalized(); // Frontier: instead of setting to zero, subtract the inline component

                if (finalForce.Length() > properAccel.Length())
                    finalForce = properAccel; // don't overshoot

                //Log.Info($"shuttle: maxVelocity {maxVelocity} totalForce {totalForce} finalForce {finalForce} forceMul {forceMul} properAccel {properAccel}");

                finalForce = shuttleNorthAngle.RotateVec(finalForce);

                shuttle.LastThrust += finalForce / body.FixturesMass; // WOLFGATE(Mono)
                if (finalForce.Length() > 0f)
                    PhysicsSystem.ApplyForce(shuttleUid, finalForce, body: body);
            }

            if (MathHelper.CloseTo(angularInput, 0f))
            {
                PhysicsSystem.SetSleepingAllowed(shuttleUid, body, true);

                if (brakeInput <= 0f)
                    _thruster.SetAngularThrust(shuttle, false);
            }
            else
            {
                PhysicsSystem.SetSleepingAllowed(shuttleUid, body, false);
                var torque = GetTorque(shuttle) * -angularInput; // WOLFGATE(Mono): GetTorque

                // Need to cap the velocity if 1 tick of input brings us over cap so we don't continuously
                // edge onto the cap over and over.
                var torqueMul = body.InvI * frameTime;

                torque = Math.Clamp(torque,
                    (-ShuttleComponent.MaxAngularVelocity - body.AngularVelocity) / torqueMul,
                    (ShuttleComponent.MaxAngularVelocity - body.AngularVelocity) / torqueMul);

                if (!torque.Equals(0f))
                {
                    PhysicsSystem.ApplyTorque(shuttleUid, torque, body: body);
                    _thruster.SetAngularThrust(shuttle, true);
                }
            }

            _shuttlePropulsion[shuttleUid] = (linearInput, angularInput, body.Force - forceBefore, body.Torque - torqueBefore); // WOLFGATE(TractorBeam)
        }
    }

    // .NET 8 seem to miscompile usage of Vector2.Dot above. This manual outline fixes it pending an upstream fix.
    // See PR #24008
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static float Vector2Dot(Vector2 value1, Vector2 value2)
    {
        return Vector2.Dot(value1, value2);
    }

    private bool CanPilot(EntityUid shuttleUid)
    {
        return TryComp<FTLComponent>(shuttleUid, out var ftl)
        && (ftl.State & (FTLState.Starting | FTLState.Travelling | FTLState.Arriving)) != 0x0
            || HasComp<PreventPilotComponent>(shuttleUid)
            || HasComp<LandedShuttleComponent>(shuttleUid); // Horizon: landed on a landing pad
    }

}
