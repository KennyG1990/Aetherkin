using System;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    public readonly struct AetherGroundProfile
    {
        /// <summary>Maximum ground walk speed in blocks/sec.</summary>
        public readonly double WalkSpeedBps;
        /// <summary>Maximum ground gallop/sprint speed in blocks/sec.</summary>
        public readonly double SprintSpeedBps;
        /// <summary>Maximum reverse/back-step speed in blocks/sec.</summary>
        public readonly double ReverseSpeedBps;
        /// <summary>Muscle-limited linear acceleration in m/s^2 on dry traction (mu = 1.0).</summary>
        public readonly double MaxAccelMps2;
        /// <summary>Natural rolling/stride coasting deceleration in m/s^2 at mu = 1.0 when throttle is released.</summary>
        public readonly double CoastDecelMps2;
        /// <summary>Active braking deceleration in m/s^2 at mu = 1.0 when reining back hard.</summary>
        public readonly double BrakeDecelMps2;
        /// <summary>Maximum angular turn speed at low speed in rad/s.</summary>
        public readonly double MaxYawRateRad;
        /// <summary>Angular acceleration torque limit in rad/s^2 (eliminates instant turn snapping).</summary>
        public readonly double MaxYawAccelRad;
        /// <summary>Lateral cornering grip multiplier applied to mu * g (lower = wider RDR2-style drift on sharp jerk turns).</summary>
        public readonly double LateralGripMult;
        /// <summary>Natural stride length in blocks per animation cycle (used for foot-locked AnimationSpeed).</summary>
        public readonly double StrideLengthBlocks;

        public AetherGroundProfile(
            double walkSpeedBps,
            double sprintSpeedBps,
            double reverseSpeedBps,
            double maxAccelMps2,
            double coastDecelMps2,
            double brakeDecelMps2,
            double maxYawRateRad,
            double maxYawAccelRad,
            double lateralGripMult,
            double strideLengthBlocks)
        {
            WalkSpeedBps = walkSpeedBps;
            SprintSpeedBps = sprintSpeedBps;
            ReverseSpeedBps = reverseSpeedBps;
            MaxAccelMps2 = maxAccelMps2;
            CoastDecelMps2 = coastDecelMps2;
            BrakeDecelMps2 = brakeDecelMps2;
            MaxYawRateRad = maxYawRateRad;
            MaxYawAccelRad = maxYawAccelRad;
            LateralGripMult = lateralGripMult;
            StrideLengthBlocks = strideLengthBlocks;
        }

        public static AetherGroundProfile ForSpecies(string speciesPath, double totalMassKg, float scale)
        {
            double s = Math.Max(0.55, scale);
            double massRatio = Math.Max(0.25, totalMassKg / 120.0);
            double inertiaScale = Math.Pow(massRatio, 0.28);

            return (speciesPath ?? "").ToLowerInvariant() switch
            {
                // Heavy armored rideable mounts (weighty acceleration, noticeable coast/braking, sweeping gallop turns)
                "quartzback" => new(3.2, 7.6, 1.5, 4.1 / inertiaScale * 1.35, 3.1, 6.8, 1.55 / Math.Pow(s, 0.35), 5.6 / Math.Pow(s, 0.35), 1.05, 2.35 * s),
                "bogstalker" => new(3.4, 8.2, 1.6, 4.4 / inertiaScale * 1.35, 3.3, 7.2, 1.65 / Math.Pow(s, 0.35), 6.0 / Math.Pow(s, 0.35), 1.12, 2.45 * s),
                // Heavyweight wild land dragons & tortoises
                "kilndrake" => new(3.0, 7.0, 1.3, 3.6 / inertiaScale * 1.35, 2.9, 6.4, 1.40 / Math.Pow(s, 0.35), 5.0 / Math.Pow(s, 0.35), 1.00, 2.30 * s),
                "mossback" => new(2.2, 4.6, 1.0, 2.6 / inertiaScale * 1.35, 2.6, 5.4, 1.10 / Math.Pow(s, 0.35), 3.8 / Math.Pow(s, 0.35), 1.15, 2.00 * s),
                // Agile swift medium fauna
                "chronofox" => new(3.6, 8.8, 1.8, 8.4, 5.0, 9.8, 3.10, 13.5, 1.18, 1.75 * s),
                "tidehound" => new(3.8, 9.2, 1.8, 8.0, 4.8, 9.4, 2.85, 12.2, 1.14, 1.90 * s),
                // Nimble juveniles
                _ => new(2.8, 6.2, 1.2, 9.2, 5.4, 10.2, 3.45, 15.0, 1.20, 1.15 * s),
            };
        }
    }

    /// <summary>
    /// AK-SPEC-23: Newtonian terrestrial locomotion &amp; ground-mount inertia behavior for all 19 land Aetherkin species.
    ///
    /// Replaces Vintage Story's instant velocity/yaw snapping with real mass, surface traction (ice, snow, mud, sand,
    /// soil, stone, water, and moving Atlas Core airship decks), smooth acceleration ramps, momentum-preserving
    /// coasting &amp; active braking, rotational inertia, centripetal drift, and landing impact detection.
    /// Drives live physics telemetry directly into AetherProceduralRig so animations follow physics rather than snapping.
    /// </summary>
    public sealed class EntityBehaviorAetherLocomotion : EntityBehavior, IRenderer
    {
        public const string AttrPhysSpeed = "aetherPhysSpeed";
        public const string AttrPhysFwdAccel = "aetherPhysFwdAccel";
        public const string AttrPhysLatAccel = "aetherPhysLatAccel";
        public const string AttrPhysYawVel = "aetherPhysYawVel";
        public const string AttrPhysJerk = "aetherPhysJerk";
        public const string AttrPhysSlipDeg = "aetherPhysSlipDeg";
        public const string AttrPhysTraction = "aetherPhysTraction";
        public const string AttrPhysBraking = "aetherPhysBraking";
        public const string AttrLandingImpact = "aetherLandingImpact";
        public const string AttrLandingSeq = "aetherLandingSeq";

        const double VsTickRate = 60.0;
        const double GroundDragFactor = 0.30; // Matches VS PModuleOnGround default

        ICoreClientAPI capi;
        bool rendererRegistered;

        // Authoritative Newtonian horizontal velocity (blocks/s) & rotational state (rad, rad/s)
        double physVx;
        double physVz;
        double physYaw;
        double yawVelRad;
        double lastWalkVecX;
        double lastWalkVecZ;
        bool stateInitialized;
        bool mountStateInit;
        int lastObservedLandingSeq;
        double fallsFrom = double.NaN;
        int lastRemoteUdpTick = int.MinValue;
        double lastRemoteUdpAdvanceSec = -10.0;

        // Kinematics derivatives for AAA procedural animation (acceleration, lateral G, jerk, slip, landing)
        double prevFwdSpeed;
        double prevFwdAccel;
        double prevLatAccel;
        double prevVertVelBps;
        bool wasOnGround = true;

        // Autonomous steering target (set by AetherEcology / Society Sim directives on server)
        Vec3d autoTarget;
        double autoDesiredSpeedBps;
        double autoTargetExpireSec;
        double autoWithin = 2.0;
        bool wasAutoSteering;

        // Live client/server telemetry readable at 0ms latency by AetherProceduralRig
        public float LiveSpeedBps { get; private set; }
        public float LiveFwdAccel { get; private set; }
        public float LiveLatAccel { get; private set; }
        public float LiveYawVelDeg { get; private set; }
        public float LiveJerk { get; private set; }
        public float LiveSlipDeg { get; private set; }
        public float LiveTraction { get; private set; } = 0.92f;
        public bool LiveIsBraking { get; private set; }
        public float PendingLandingImpact { get; private set; }
        public double StrideLengthBlocks { get; private set; } = 1.8;

        // Throttled WatchedAttributes sync
        float lastSyncedSpeed = -1f;
        float lastSyncedFwdAccel = -99f;
        float lastSyncedLatAccel = -99f;
        float lastSyncedYawVel = -99f;
        float lastSyncedSlip = -99f;
        float lastSyncedTraction = -1f;
        bool lastSyncedBraking;
        float skidParticleCooldown;

        public double RenderOrder => 1.1; // Runs right AFTER EntityBehaviorRideable (1.0) on client frames
        public int RenderRange => 100;

        public EntityBehaviorAetherLocomotion(Entity entity) : base(entity) { }

        public override string PropertyName() => "aetherlocomotion";

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            physYaw = WrapAngle(entity.Pos?.Yaw ?? 0.0);
            lastObservedLandingSeq = entity.WatchedAttributes?.GetInt(AttrLandingSeq, 0) ?? 0;
            lastRemoteUdpTick = entity.Attributes?.GetInt("tick", 0) ?? 0;
            capi = entity.Api as ICoreClientAPI;
            if (capi != null && !rendererRegistered && !AetherkinSystem.Rests(entity.Api))
            {
                capi.Event.RegisterRenderer(this, EnumRenderStage.Before, "aetherlocomotion");
                rendererRegistered = true;
            }
        }

        public override void OnEntityDespawn(EntityDespawnData despawn)
        {
            base.OnEntityDespawn(despawn);
            if (capi != null && rendererRegistered)
            {
                capi.Event.UnregisterRenderer(this, EnumRenderStage.Before);
                rendererRegistered = false;
            }
        }

        public void Dispose()
        {
            if (capi != null && rendererRegistered)
            {
                capi.Event.UnregisterRenderer(this, EnumRenderStage.Before);
                rendererRegistered = false;
            }
        }

        /// <summary>Consumes any newly recorded vertical landing impact (0..1+) for procedural landing crouch.</summary>
        public float ConsumeLandingImpact()
        {
            float v = PendingLandingImpact;
            PendingLandingImpact = 0f;
            return v;
        }

        /// <summary>Sets a smooth physics steering goal for autonomous / Society Sim / bonded-follow ground movement.</summary>
        public void SetAutonomousTarget(Vec3d targetPos, double desiredSpeedBps, double holdSeconds = 2.6, double within = 2.0)
        {
            if (targetPos == null || entity?.World == null) return;
            autoTarget = targetPos.Clone();
            autoDesiredSpeedBps = Math.Max(0.0, desiredSpeedBps);
            autoWithin = within;
            autoTargetExpireSec = (entity.World.ElapsedMilliseconds / 1000.0) + Math.Max(0.4, holdSeconds);
        }

        double faceYaw;
        double faceSeconds;

        /// <summary>Whether the creature looks that way (within 60 degrees). If not, it starts to turn there.</summary>
        public bool Faces(double dx, double dz)
        {
            double want = Math.Atan2(dx, dz);
            if (Math.Abs(WrapAngle(want - entity.Pos.Yaw)) < Math.PI / 3) return true;
            faceYaw = want;
            faceSeconds = 0.25;
            return false;
        }

        void TurnToFace(AetherGroundProfile prof, double dt)
        {
            if (faceSeconds <= 0) return;
            faceSeconds -= dt;
            double rate = GameMath.Clamp(WrapAngle(faceYaw - entity.Pos.Yaw) * 5.0, -prof.MaxYawRateRad, prof.MaxYawRateRad);
            entity.Pos.Yaw = (float)WrapAngle(entity.Pos.Yaw + rate * dt);
        }

        public void ClearAutonomousTarget()
        {
            autoTarget = null;
            autoDesiredSpeedBps = 0.0;
            autoTargetExpireSec = 0.0;
        }

        /// <summary>Samples real surface traction coefficient mu directly from the block underfoot.</summary>
        public static double SampleSurfaceTraction(Entity ent)
        {
            if (ent?.World?.BlockAccessor == null || ent.Pos == null) return 0.92;
            if (ent.Swimming || ent.FeetInLiquid) return 0.48;
            try
            {
                int bx = (int)Math.Floor(ent.Pos.X);
                int by = (int)Math.Floor(ent.Pos.Y - 0.08);
                int bz = (int)Math.Floor(ent.Pos.Z);
                var blk = ent.World.BlockAccessor.GetBlock(new BlockPos(bx, Math.Max(0, by), bz, ent.Pos.Dimension));
                string path = blk?.Code?.Path?.ToLowerInvariant() ?? "";
                if (path.Contains("ice")) return 0.24;
                if (path.Contains("snow") || path.Contains("slush")) return 0.56;
                if (path.Contains("mud") || path.Contains("peat") || path.Contains("clay")) return 0.64;
                if (path.Contains("sand") || path.Contains("gravel")) return 0.76;
                if (path.Contains("stone") || path.Contains("cobble") || path.Contains("plank") || path.Contains("brick") || path.Contains("ashlar") || path.Contains("rock")) return 1.05;
                if (path.Contains("soil") || path.Contains("grass") || path.Contains("forest") || path.Contains("moss") || path.Contains("farmland")) return 0.92;
                float dragMul = blk?.DragMultiplier ?? 1f;
                return GameMath.Clamp(dragMul * 0.92, 0.24, 1.08);
            }
            catch
            {
                return 0.92;
            }
        }

        IMountableSeat FindActiveControlSeat()
        {
            var rideable = entity.GetBehavior<EntityBehaviorRideable>();
            if (rideable?.Seats == null) return null;
            foreach (var seat in rideable.Seats)
            {
                if (seat?.Passenger != null && seat.CanControl) return seat;
            }
            return null;
        }

        bool IsLocallyControlledMount(out IMountableSeat seat)
        {
            seat = FindActiveControlSeat();
            if (seat == null) return false;
            if (capi != null)
            {
                return capi.World?.Player?.Entity != null && seat.Passenger.EntityId == capi.World.Player.Entity.EntityId;
            }
            // Server-side test harness or non-player rider fallback
            return entity.Api?.Side == EnumAppSide.Server;
        }

        /// <summary>
        /// Client render-frame hook (RenderOrder 1.1, directly after EntityBehaviorRideable's 1.0):
        /// Replaces raw step-turning yaw snap on rideable terrestrial mounts with smooth rotational inertia!
        /// </summary>
        public void OnRenderFrame(float dt, EnumRenderStage stage)
        {
            if (capi == null || capi.IsGamePaused || !entity.Alive || AetherkinSystem.Rests(entity.Api)) return;
            if (!IsLocallyControlledMount(out var seat))
            {
                mountStateInit = false;
                return;
            }

            float stepDt = Math.Min(Math.Max(dt, 0.001f), 0.05f);
            if (!mountStateInit)
            {
                physYaw = WrapAngle(entity.Pos.Yaw);
                physVx = double.IsFinite(entity.Pos.Motion.X) ? entity.Pos.Motion.X * VsTickRate : 0.0;
                physVz = double.IsFinite(entity.Pos.Motion.Z) ? entity.Pos.Motion.Z * VsTickRate : 0.0;
                yawVelRad = 0.0;
                lastWalkVecX = 0.0;
                lastWalkVecZ = 0.0;
                mountStateInit = true;
                stateInitialized = true;
            }

            // Override EntityBehaviorRideable's raw instant yaw step with our real angular-inertia physYaw!
            float scale = Math.Max(0.6f, entity.WatchedAttributes.GetFloat("aetherScale", 1.0f));
            double totalMassKg = AetherAtmosphere.ComputeBiologicalMassKg(entity) + AetherAtmosphere.EstimateRiderPayloadKg(seat.Passenger);
            var prof = AetherGroundProfile.ForSpecies(entity.Code?.Path, totalMassKg, scale);
            double speed = Math.Sqrt(physVx * physVx + physVz * physVz);
            double traction = SampleSurfaceTraction(entity);

            var ctrl = seat.Controls;
            double turnInput = (ctrl.Left ? 1.0 : 0.0) - (ctrl.Right ? 1.0 : 0.0);
            IntegrateMountAngularInertia(turnInput, speed, traction, prof, stepDt);
            if (double.IsFinite(physYaw))
                entity.Pos.Yaw = (float)WrapAngle(physYaw);

            // Re-center rider yaw constraints on our smoothed physYaw (eliminates 1-frame Rideable camera jitter!)
            if (seat.Passenger is EntityPlayer ep && seat.Config != null)
            {
                float mountCenter = entity.Pos.Yaw + seat.Config.MountRotation.Y * GameMath.DEG2RAD;
                if (ep.BodyYawLimits != null) ep.BodyYawLimits.X = mountCenter;
                if (ep.HeadYawLimits != null) ep.HeadYawLimits.X = mountCenter;
            }

            // Re-apply physics WalkVector if EntityBehaviorGait's SetIdle() just cleared it on W release mid-coast!
            if (entity is EntityAgent ag && speed > 0.25 && double.IsFinite(lastWalkVecX) && double.IsFinite(lastWalkVecZ) &&
                (Math.Abs(lastWalkVecX) > 1e-5 || Math.Abs(lastWalkVecZ) > 1e-5))
            {
                ag.Controls.WalkVector.Set(lastWalkVecX, 0.0, lastWalkVecZ);
            }
        }

        void IntegrateMountAngularInertia(double turnInput, double speedBps, double traction, AetherGroundProfile prof, double dt)
        {
            // Wider physical turn radius at gallop & reduced cornering authority on ice!
            double speedTurnDamp = 1.0 / (1.0 + 0.085 * speedBps);
            double tractionFactor = GameMath.Clamp(0.45 + 0.55 * traction, 0.45, 1.05);
            double maxRate = prof.MaxYawRateRad * speedTurnDamp * tractionFactor;
            double desiredYawRate = turnInput * maxRate;
            double maxAccel = prof.MaxYawAccelRad * tractionFactor;

            double rateErr = desiredYawRate - yawVelRad;
            double alpha = GameMath.Clamp(rateErr * 7.5, -maxAccel, maxAccel);
            yawVelRad = GameMath.Clamp(yawVelRad + alpha * dt, -maxRate, maxRate);
            if (Math.Abs(turnInput) < 0.01 && Math.Abs(yawVelRad) < 0.015) yawVelRad = 0.0;
            physYaw = WrapAngle(physYaw + yawVelRad * dt);
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive || dt <= 0f || AetherkinSystem.Rests(entity.Api)) return;
            if (entity.Properties?.Habitat == EnumHabitat.Air) return;

            float stepDt = Math.Min(dt, 0.1f);
            if (!stateInitialized)
            {
                physYaw = entity.Pos.Yaw;
                physVx = entity.Pos.Motion.X * VsTickRate;
                physVz = entity.Pos.Motion.Z * VsTickRate;
                stateInitialized = true;
            }

            if (entity.Api.Side == EnumAppSide.Server && entity.Swimming && entity is EntityAgent swimmer) StayAfloat(swimmer, stepDt);

            // Detect vertical touchdown landing impact on both client and server (sequence-numbered so each landing fires ONCE!)
            double curVertVelBps = double.IsFinite(entity.Pos.Motion.Y) ? entity.Pos.Motion.Y * VsTickRate : 0.0;
            // One step down is a step, not a landing
            fallsFrom = entity.OnGround && wasOnGround || !double.IsFinite(fallsFrom) ? entity.Pos.Y : Math.Max(fallsFrom, entity.Pos.Y);
            if (!wasOnGround && entity.OnGround && prevVertVelBps < -1.8 && fallsFrom - entity.Pos.Y > 1.2)
            {
                float impact = GameMath.Clamp((float)((-prevVertVelBps - 1.5) / 8.5), 0.12f, 1.0f);
                PendingLandingImpact = Math.Max(PendingLandingImpact, impact);
                if (entity.Api.Side == EnumAppSide.Server)
                {
                    int nextSeq = entity.WatchedAttributes.GetInt(AttrLandingSeq, 0) + 1;
                    entity.WatchedAttributes.SetFloat(AttrLandingImpact, impact);
                    entity.WatchedAttributes.SetInt(AttrLandingSeq, nextSeq);
                }
            }
            if (entity.OnGround) fallsFrom = entity.Pos.Y;
            wasOnGround = entity.OnGround;
            prevVertVelBps = curVertVelBps;

            float scale = Math.Max(0.6f, entity.WatchedAttributes.GetFloat("aetherScale", 1.0f));
            double dryMassKg = AetherAtmosphere.ComputeBiologicalMassKg(entity);
            var seat = FindActiveControlSeat();
            double riderMassKg = seat?.Passenger != null ? AetherAtmosphere.EstimateRiderPayloadKg(seat.Passenger) : 0.0;
            double totalMassKg = Math.Max(4.0, dryMassKg + riderMassKg);
            var prof = AetherGroundProfile.ForSpecies(entity.Code?.Path, totalMassKg, scale);
            StrideLengthBlocks = prof.StrideLengthBlocks;

            double traction = SampleSurfaceTraction(entity);
            LiveTraction = (float)traction;

            bool mountedLocal = IsLocallyControlledMount(out var activeSeat);
            if (mountedLocal && activeSeat != null)
            {
                // P1-3: On server, if a real remote client is streaming authoritative MountPosition UDP packets
                // (entity.Attributes["tick"] is actively advancing), observe client-synced kinematics without
                // overwriting entity.Pos.Yaw! Keep server-side StepMountedGroundPhysics for headless/non-player riders.
                bool clientUdpAuthoritative = false;
                if (entity.Api.Side == EnumAppSide.Server)
                {
                    double nowSec = (entity.World?.ElapsedMilliseconds ?? 0L) / 1000.0;
                    int udpTick = entity.Attributes?.GetInt("tick", 0) ?? 0;
                    if (lastRemoteUdpTick != int.MinValue && udpTick != lastRemoteUdpTick)
                    {
                        lastRemoteUdpAdvanceSec = nowSec;
                    }
                    lastRemoteUdpTick = udpTick;
                    clientUdpAuthoritative = (nowSec - lastRemoteUdpAdvanceSec) <= 0.45;
                }

                if (clientUdpAuthoritative)
                {
                    mountStateInit = false;
                    ObserveNativeKinematics(prof, traction, stepDt);
                }
                else
                {
                    if (!mountStateInit)
                    {
                        physYaw = WrapAngle(entity.Pos.Yaw);
                        physVx = double.IsFinite(entity.Pos.Motion.X) ? entity.Pos.Motion.X * VsTickRate : 0.0;
                        physVz = double.IsFinite(entity.Pos.Motion.Z) ? entity.Pos.Motion.Z * VsTickRate : 0.0;
                        yawVelRad = 0.0;
                        lastWalkVecX = 0.0;
                        lastWalkVecZ = 0.0;
                        mountStateInit = true;
                    }
                    StepMountedGroundPhysics(activeSeat, prof, totalMassKg, traction, stepDt);
                }
            }
            else if (entity.Api.Side == EnumAppSide.Server && seat == null)
            {
                mountStateInit = false;
                lastWalkVecX = 0.0;
                lastWalkVecZ = 0.0;
                StepAutonomousServerPhysics(prof, totalMassKg, traction, stepDt);
            }
            else if (entity.Api.Side == EnumAppSide.Client)
            {
                mountStateInit = false;
                lastWalkVecX = 0.0;
                lastWalkVecZ = 0.0;
                physYaw = WrapAngle(entity.Pos.Yaw);
                physVx = 0.0;
                physVz = 0.0;
                yawVelRad = 0.0;
                // Remote observer / unmounted client: mirror synced server physics telemetry cleanly
                LiveSpeedBps = entity.WatchedAttributes.GetFloat(AttrPhysSpeed, (float)Math.Sqrt(entity.Pos.Motion.X * entity.Pos.Motion.X + entity.Pos.Motion.Z * entity.Pos.Motion.Z) * 60f);
                LiveFwdAccel = entity.WatchedAttributes.GetFloat(AttrPhysFwdAccel, 0f);
                LiveLatAccel = entity.WatchedAttributes.GetFloat(AttrPhysLatAccel, 0f);
                LiveYawVelDeg = entity.WatchedAttributes.GetFloat(AttrPhysYawVel, 0f);
                LiveJerk = entity.WatchedAttributes.GetFloat(AttrPhysJerk, 0f);
                LiveSlipDeg = entity.WatchedAttributes.GetFloat(AttrPhysSlipDeg, 0f);
                LiveIsBraking = entity.WatchedAttributes.GetBool(AttrPhysBraking, false);
                // P0-1: Trigger landing impact ONLY when server sequence increments (never re-arm forever!)
                int srvSeq = entity.WatchedAttributes.GetInt(AttrLandingSeq, 0);
                if (srvSeq != lastObservedLandingSeq)
                {
                    lastObservedLandingSeq = srvSeq;
                    float srvLanding = entity.WatchedAttributes.GetFloat(AttrLandingImpact, 0f);
                    if (srvLanding > 0.05f && float.IsFinite(srvLanding))
                        PendingLandingImpact = Math.Max(PendingLandingImpact, srvLanding);
                }
            }
        }

        void ObserveNativeKinematics(AetherGroundProfile prof, double traction, double dt)
        {
            double obsVx = double.IsFinite(entity.Pos.Motion.X) ? entity.Pos.Motion.X * VsTickRate : 0.0;
            double obsVz = double.IsFinite(entity.Pos.Motion.Z) ? entity.Pos.Motion.Z * VsTickRate : 0.0;
            double curYaw = WrapAngle(entity.Pos.Yaw);
            double dyaw = WrapAngle(curYaw - physYaw);
            double obsYawVel = GameMath.Clamp(dyaw / Math.Max(0.01, dt), -prof.MaxYawRateRad * 1.4, prof.MaxYawRateRad * 1.4);
            physYaw = curYaw;
            yawVelRad += (obsYawVel - yawVelRad) * Math.Min(1.0, dt * 8.0);

            double fwdX = Math.Sin(curYaw), fwdZ = Math.Cos(curYaw);
            double leftX = Math.Cos(curYaw), leftZ = -Math.Sin(curYaw);
            double vFwd = obsVx * fwdX + obsVz * fwdZ;
            double vLat = obsVx * leftX + obsVz * leftZ;
            double spd = Math.Sqrt(obsVx * obsVx + obsVz * obsVz);
            double fwdAcc = GameMath.Clamp((vFwd - prevFwdSpeed) / Math.Max(0.01, dt), -14.0, 14.0);
            double latAcc = vFwd * yawVelRad;
            double slipDeg = spd > 0.45 ? Math.Atan2(vLat, Math.Abs(vFwd) + 0.25) * (180.0 / Math.PI) : 0.0;
            physVx = obsVx;
            physVz = obsVz;
            UpdateTelemetry(spd, fwdAcc, latAcc, yawVelRad * (180.0 / Math.PI), slipDeg, traction, fwdAcc < -2.6 && spd > 1.2, dt);
        }

        void StepMountedGroundPhysics(IMountableSeat seat, AetherGroundProfile prof, double totalMassKg, double traction, double dt)
        {
            var agent = entity as EntityAgent;
            var ctrl = seat.Controls;

            // Server-side tick path (e.g., headless tests where OnRenderFrame does not run) also integrates yaw inertia
            if (entity.Api.Side == EnumAppSide.Server)
            {
                double turnInput = (ctrl.Left ? 1.0 : 0.0) - (ctrl.Right ? 1.0 : 0.0);
                double curSpd = Math.Sqrt(physVx * physVx + physVz * physVz);
                IntegrateMountAngularInertia(turnInput, curSpd, traction, prof, dt);
                entity.Pos.Yaw = (float)WrapAngle(physYaw);
            }

            // If we collided solidly into a block wall, damp velocity along blocked motion cleanly
            if (entity.CollidedHorizontally)
            {
                physVx *= 0.35;
                physVz *= 0.35;
            }

            double fwdX = Math.Sin(physYaw);
            double fwdZ = Math.Cos(physYaw);
            double leftX = Math.Cos(physYaw);
            double leftZ = -Math.Sin(physYaw);

            double vFwd = physVx * fwdX + physVz * fwdZ;
            double vLat = physVx * leftX + physVz * leftZ;

            double maxTractionAccel = traction * AetherAtmosphere.Gravity;
            double driveAccel = 0.0;
            bool braking = false;

            if (ctrl.Forward && !ctrl.Backward)
            {
                double targetSpeed = ctrl.Sprint ? prof.SprintSpeedBps : prof.WalkSpeedBps;
                if (entity.Swimming) targetSpeed *= 0.55;
                if (vFwd < targetSpeed)
                {
                    double maxAcc = Math.Min(prof.MaxAccelMps2, maxTractionAccel * 1.10);
                    driveAccel = GameMath.Clamp((targetSpeed - vFwd) * 2.4, 0.0, maxAcc);
                }
                else
                {
                    // Gentle natural coast-down when dropping from Sprint -> Walk!
                    double dec = Math.Min(prof.CoastDecelMps2 * traction, maxTractionAccel);
                    driveAccel = -Math.Min(vFwd - targetSpeed, dec * dt) / Math.Max(0.005, dt);
                }
            }
            else if (ctrl.Backward && !ctrl.Forward)
            {
                if (vFwd > 0.65)
                {
                    // Active braking (reining back hard from gallop/trot!) -> triggers PlantStop leg brace!
                    braking = true;
                    double maxBrake = Math.Min(prof.BrakeDecelMps2 * Math.Max(0.28, traction), maxTractionAccel * 1.25);
                    driveAccel = -Math.Min(vFwd / Math.Max(0.01, dt), maxBrake);
                }
                else
                {
                    double targetRev = -prof.ReverseSpeedBps;
                    double maxAcc = Math.Min(prof.MaxAccelMps2 * 0.55, maxTractionAccel);
                    driveAccel = GameMath.Clamp((targetRev - vFwd) * 2.5, -maxAcc, maxAcc);
                }
            }
            else
            {
                // Throttle released: real momentum coasting / natural braking (takes 0.7-2.5s depending on mass & ice/grass traction!)
                double coastDecel = Math.Min(prof.CoastDecelMps2 * Math.Max(0.24, traction), maxTractionAccel);
                if (Math.Abs(vFwd) > 0.08)
                {
                    braking = Math.Abs(vFwd) > 2.4;
                    double stepDec = Math.Min(Math.Abs(vFwd), coastDecel * dt);
                    driveAccel = -Math.Sign(vFwd) * (stepDec / Math.Max(0.005, dt));
                }
                else
                {
                    vFwd = 0.0;
                }
            }

            // Real Pacejka-style cornering compliance: builds organic 5-18 deg cornering slip at gallop G-load,
            // saturating at mu * g * LateralGripMult into wide 20-45 deg drifts on mud, snow, or ice!
            double cornerStiffness = (2.8 + 2.2 * traction) * prof.LateralGripMult;
            double maxLatGrip = traction * AetherAtmosphere.Gravity * prof.LateralGripMult;
            double latDecel = 0.0;
            if (Math.Abs(vLat) > 0.03)
            {
                latDecel = GameMath.Clamp(-vLat * cornerStiffness, -maxLatGrip, maxLatGrip);
            }
            else
            {
                vLat = 0.0;
            }

            vFwd += driveAccel * dt;
            vLat += latDecel * dt;

            // Clamp safely below terminal sprint ceiling
            double maxSpd = prof.SprintSpeedBps * 1.15;
            double newSpd = Math.Sqrt(vFwd * vFwd + vLat * vLat);
            if (newSpd > maxSpd)
            {
                vFwd *= maxSpd / newSpd;
                vLat *= maxSpd / newSpd;
                newSpd = maxSpd;
            }

            physVx = fwdX * vFwd + leftX * vLat;
            physVz = fwdZ * vFwd + leftZ * vLat;

            // Feed exact physics velocity into Vintage Story's native ControlledPhysics WalkVector (preserves step-up, collisions, slopes!)
            if (agent != null)
            {
                double walkSpeedMul = Math.Max(0.15, agent.GetWalkSpeedMultiplier(GroundDragFactor));
                double eqFactor = GroundDragFactor / (1.0 - GroundDragFactor); // 0.30 / 0.70
                double wx = (physVx / VsTickRate) * eqFactor / walkSpeedMul;
                double wz = (physVz / VsTickRate) * eqFactor / walkSpeedMul;
                if (!double.IsFinite(wx)) wx = 0.0;
                if (!double.IsFinite(wz)) wz = 0.0;
                lastWalkVecX = wx;
                lastWalkVecZ = wz;
                agent.Controls.WalkVector.Set(wx, 0.0, wz);

                // Keep stride animation smoothly alive while physically decelerating/coasting after W release!
                if (entity.Api.Side == EnumAppSide.Client && entity.AnimManager != null)
                {
                    bool shouldRun = newSpd > prof.WalkSpeedBps * 1.12;
                    bool shouldWalk = newSpd > 0.32 && !shouldRun;
                    if (shouldRun)
                    {
                        if (!entity.AnimManager.IsAnimationActive("run"))
                        {
                            entity.AnimManager.StopAnimation("walk");
                            entity.AnimManager.StopAnimation("idle");
                            entity.AnimManager.StartAnimation("run");
                        }
                    }
                    else if (shouldWalk)
                    {
                        if (!entity.AnimManager.IsAnimationActive("walk"))
                        {
                            entity.AnimManager.StopAnimation("run");
                            entity.AnimManager.StopAnimation("idle");
                            entity.AnimManager.StartAnimation("walk");
                        }
                    }
                    else if (newSpd <= 0.32 && !ctrl.Forward && !ctrl.Backward)
                    {
                        if (entity.AnimManager.IsAnimationActive("run")) entity.AnimManager.StopAnimation("run");
                        if (entity.AnimManager.IsAnimationActive("walk")) entity.AnimManager.StopAnimation("walk");
                    }
                }
            }

            // Compute real centripetal lateral G-force, slip angle, and jerk for AetherProceduralRig!
            double centripetalLat = vFwd * yawVelRad;
            double totalLatAccel = latDecel + centripetalLat;
            double slipDeg = newSpd > 0.45 ? Math.Atan2(vLat, Math.Abs(vFwd) + 0.25) * (180.0 / Math.PI) : 0.0;
            UpdateTelemetry(newSpd, driveAccel, totalLatAccel, yawVelRad * (180.0 / Math.PI), slipDeg, traction, braking, dt);

            // Emit subtle ground braking/skid dust particles on hard deceleration or sharp drift!
            if (entity.Api.Side == EnumAppSide.Client && entity.OnGround && (braking || Math.Abs(slipDeg) > 16.0) && newSpd > 2.2)
            {
                if ((skidParticleCooldown -= (float)dt) <= 0f)
                {
                    skidParticleCooldown = 0.09f;
                    SpawnSkidDust(traction);
                }
            }
        }

        /// <summary>
        /// The game holds an animal at the surface only while it is on its way somewhere, and lets it sink when it stops. Here it
        /// stays up: it treads water until it goes on, with its waterline a hand below the surface so that it keeps swimming.
        /// </summary>
        static void StayAfloat(EntityAgent agent, float dt)
        {
            if (agent.Controls.TriesToMove || agent.Properties.Habitat is EnumHabitat.Sea or EnumHabitat.Underwater) return;
            var pos = agent.Pos; int x = (int)pos.X, y = (int)pos.InternalY, z = (int)pos.Z; double top = (int)pos.Y;
            var blocks = agent.World.BlockAccessor;
            for (int i = 0; i < 3; i++)
            {
                var liquid = blocks.GetBlockRaw(x, y + i, z, 2);
                if (liquid?.IsLiquid() != true) break;
                top = (int)pos.Y + i + (liquid.LiquidLevel + 1) / 8.0;
            }
            agent.Controls.FlyVector.Set(0, 0, 0);
            pos.Motion.Y = Float(pos.Motion.Y, top - pos.Y - agent.SwimmingOffsetY - 0.08, dt);
        }

        /// <summary>The vertical motion of something that floats, in blocks per sixtieth of a second.</summary>
        /// <param name="depth">How far its waterline is under the surface, in blocks.</param>
        public static double Float(double motion, double depth, double dt)
        {
            double rises = GameMath.Clamp(2.5 * depth, -0.6, 1.0) / 60;
            // The game takes a third of the usual weight from it in every tick, and gets it back here
            return motion + (rises - motion) * Math.Min(1, dt * 6) + GlobalConstants.GravityPerSecond * 0.33 * dt;
        }

        /// <summary>It is angry or afraid. Then it neither rests nor eats, and goes where that takes it.</summary>
        public static bool InTrouble(Entity entity)
        {
            var feels = entity.GetBehavior<EntityBehaviorEmotionStates>();
            return feels != null && (feels.IsInEmotionState("aggressiveondamage") || feels.IsInEmotionState("fleeondamage"))
                || AetherElementalAttacks.GetActiveProvokedTarget(entity) != null; // which also ends when its time is over
        }

        void StepAutonomousServerPhysics(AetherGroundProfile prof, double totalMassKg, double traction, double dt)
        {
            double nowSec = (entity.World?.ElapsedMilliseconds ?? 0L) / 1000.0;
            bool hasTarget = autoTarget != null && nowSec <= autoTargetExpireSec;
            if (!hasTarget)
            {
                if (wasAutoSteering)
                {
                    wasAutoSteering = false;
                    if (entity is EntityAgent agStop) agStop.Controls.WalkVector.Set(0.0, 0.0, 0.0);
                    if (entity.AnimManager != null)
                    {
                        entity.AnimManager.StopAnimation("run");
                        entity.AnimManager.StopAnimation("walk");
                    }
                }
                TurnToFace(prof, dt);
                // Observe native VS AI velocity smoothly (zero interference with EntityBehaviorTaskAI!)
                ObserveNativeKinematics(prof, traction, dt);
                return;
            }
            wasAutoSteering = true;

            // P1-1: Never cancel active combat retaliation, fleeing, or water-escape AI! Yield cleanly to combat AI.
            bool inCombatOrFlee = InTrouble(entity);
            var taskAi = entity.GetBehavior<EntityBehaviorTaskAI>();
            if (!inCombatOrFlee && taskAi?.TaskManager?.ActiveTasksBySlot != null)
            {
                var slots = taskAi.TaskManager.ActiveTasksBySlot;
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] is AiTaskMeleeAttack or AiTaskSeekEntity or AiTaskFleeEntity or AiTaskGetOutOfWater)
                    {
                        inCombatOrFlee = true;
                        break;
                    }
                }
            }
            if (inCombatOrFlee)
            {
                wasAutoSteering = false;
                ClearAutonomousTarget();
                TurnToFace(prof, dt);
                ObserveNativeKinematics(prof, traction, dt);
                return;
            }
            // Only pause passive idle/wander tasks while our smooth Newtonian autonomous steering owns heading & WalkVector!
            if (taskAi?.TaskManager?.ActiveTasksBySlot != null)
            {
                var slots = taskAi.TaskManager.ActiveTasksBySlot;
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] is AiTaskWander or AiTaskIdle or AiTaskLookAround)
                        taskAi.TaskManager.StopTask(i);
                }
            }

            // Smooth Newtonian steering toward Society Sim / bonded-follow goal (NO yaw teleport or motion overwrite!)
            double dx = autoTarget.X - entity.Pos.X;
            double dz = autoTarget.Z - entity.Pos.Z;
            double dist = Math.Sqrt(dx * dx + dz * dz);

            double curSpd = Math.Sqrt(physVx * physVx + physVz * physVz);
            double desiredYaw = dist > 0.4 ? Math.Atan2(dx, dz) : physYaw;
            double yawErr = WrapAngle(desiredYaw - physYaw);

            // Angular PD torque with mass-scaled moment of inertia
            double speedTurnDamp = 1.0 / (1.0 + 0.08 * curSpd);
            double maxRate = prof.MaxYawRateRad * speedTurnDamp;
            double maxYawAcc = prof.MaxYawAccelRad;
            double targetRate = GameMath.Clamp(yawErr * 3.2, -maxRate, maxRate);
            double alpha = GameMath.Clamp((targetRate - yawVelRad) * 7.0, -maxYawAcc, maxYawAcc);
            yawVelRad = GameMath.Clamp(yawVelRad + alpha * dt, -maxRate, maxRate);
            physYaw = WrapAngle(physYaw + yawVelRad * dt);
            if (double.IsFinite(physYaw))
            {
                entity.Pos.Yaw = (float)physYaw;
            }

            // Arrival deceleration ramp (starts slowing smoothly before target so creature plants to a stop cleanly!)
            double stopDist = (curSpd * curSpd) / Math.Max(1.0, 2.0 * prof.CoastDecelMps2 * Math.Max(0.3, traction));
            double desiredSpeed = dist <= autoWithin ? 0.0 : autoDesiredSpeedBps;
            if (dist < stopDist + autoWithin + 0.2 && desiredSpeed > 0.0)
            {
                desiredSpeed *= GameMath.Clamp((dist - autoWithin + 0.6) / Math.Max(1.5, stopDist + 0.8), 0.0, 1.0);
            }
            // Slow down organically when turning sharply (> 45 deg off heading)
            double alignFactor = Math.Max(0.25, Math.Cos(Math.Min(Math.PI * 0.5, Math.Abs(yawErr))));
            desiredSpeed *= alignFactor;

            double fwdX2 = Math.Sin(physYaw), fwdZ2 = Math.Cos(physYaw);
            double leftX2 = Math.Cos(physYaw), leftZ2 = -Math.Sin(physYaw);
            double vFwd2 = physVx * fwdX2 + physVz * fwdZ2;
            double vLat2 = physVx * leftX2 + physVz * leftZ2;

            double maxTractionAcc = traction * AetherAtmosphere.Gravity;
            double accel;
            bool braking = false;
            if (desiredSpeed > vFwd2)
            {
                accel = Math.Min(prof.MaxAccelMps2, Math.Min(maxTractionAcc, (desiredSpeed - vFwd2) * 2.4));
            }
            else
            {
                double dec = Math.Min(prof.CoastDecelMps2 * Math.Max(0.25, traction), maxTractionAcc);
                double step = Math.Min(vFwd2 - desiredSpeed, dec * dt);
                accel = -step / Math.Max(0.005, dt);
                braking = vFwd2 > 2.0 && (vFwd2 - desiredSpeed) > 1.2;
            }

            double cornerStiff2 = (2.8 + 2.2 * traction) * prof.LateralGripMult;
            double maxLatGrip = traction * AetherAtmosphere.Gravity * prof.LateralGripMult;
            double latDec = Math.Abs(vLat2) > 0.03 ? GameMath.Clamp(-vLat2 * cornerStiff2, -maxLatGrip, maxLatGrip) : 0.0;

            vFwd2 = Math.Max(0.0, vFwd2 + accel * dt);
            vLat2 = Math.Abs(vLat2) > 0.04 ? (vLat2 + latDec * dt) : 0.0;

            physVx = fwdX2 * vFwd2 + leftX2 * vLat2;
            physVz = fwdZ2 * vFwd2 + leftZ2 * vLat2;

            // Feed exact velocity into VS ControlledPhysics WalkVector (so PModuleOnGround never eats velocity!)
            if (entity is EntityAgent autoAg)
            {
                double walkSpeedMul = Math.Max(0.15, autoAg.GetWalkSpeedMultiplier(GroundDragFactor));
                double eqFactor = GroundDragFactor / (1.0 - GroundDragFactor);
                double wx = (physVx / VsTickRate) * eqFactor / walkSpeedMul;
                double wz = (physVz / VsTickRate) * eqFactor / walkSpeedMul;
                if (!double.IsFinite(wx)) wx = 0.0;
                if (!double.IsFinite(wz)) wz = 0.0;
                autoAg.Controls.WalkVector.Set(wx, 0.0, wz);
            }
            if (double.IsFinite(physVx)) entity.Pos.Motion.X = physVx / VsTickRate;
            if (double.IsFinite(physVz)) entity.Pos.Motion.Z = physVz / VsTickRate;
            if (entity.CollidedHorizontally && entity.OnGround && vFwd2 > 0.4)
            {
                entity.Pos.Motion.Y = 0.24;
            }

            double newSpd2 = Math.Sqrt(physVx * physVx + physVz * physVz);
            // Drive real server walk/run clips so autonomous Society Sim & bonded creatures visibly trot/sprint!
            if (entity.AnimManager != null)
            {
                bool shouldRun = newSpd2 > prof.WalkSpeedBps * 1.05;
                bool shouldWalk = newSpd2 > 0.35 && !shouldRun;
                if (shouldRun)
                {
                    if (!entity.AnimManager.IsAnimationActive("run"))
                    {
                        entity.AnimManager.StopAnimation("walk");
                        entity.AnimManager.StopAnimation("idle");
                        entity.AnimManager.StartAnimation("run");
                    }
                }
                else if (shouldWalk)
                {
                    if (!entity.AnimManager.IsAnimationActive("walk"))
                    {
                        entity.AnimManager.StopAnimation("run");
                        entity.AnimManager.StopAnimation("idle");
                        entity.AnimManager.StartAnimation("walk");
                    }
                }
                else
                {
                    if (entity.AnimManager.IsAnimationActive("run")) entity.AnimManager.StopAnimation("run");
                    if (entity.AnimManager.IsAnimationActive("walk")) entity.AnimManager.StopAnimation("walk");
                }
            }

            double totalLat = latDec + vFwd2 * yawVelRad;
            double slipDeg2 = newSpd2 > 0.45 ? Math.Atan2(vLat2, Math.Abs(vFwd2) + 0.25) * (180.0 / Math.PI) : 0.0;
            UpdateTelemetry(newSpd2, accel, totalLat, yawVelRad * (180.0 / Math.PI), slipDeg2, traction, braking, dt);

            if (dist <= autoWithin && newSpd2 < 0.15)
            {
                wasAutoSteering = false;
                if (entity is EntityAgent agDone) agDone.Controls.WalkVector.Set(0.0, 0.0, 0.0);
                if (entity.AnimManager != null)
                {
                    entity.AnimManager.StopAnimation("run");
                    entity.AnimManager.StopAnimation("walk");
                }
                ClearAutonomousTarget();
            }
        }

        void UpdateTelemetry(double speedBps, double fwdAccel, double latAccel, double yawVelDeg, double slipDeg, double traction, bool braking, double dt)
        {
            double invDt = 1.0 / Math.Max(0.015, dt);
            double dAx = (fwdAccel - prevFwdAccel) * invDt;
            double dAy = (latAccel - prevLatAccel) * invDt;
            double jerkMag = GameMath.Clamp(Math.Sqrt(dAx * dAx + dAy * dAy), 0.0, 60.0);

            prevFwdSpeed = speedBps;
            prevFwdAccel = fwdAccel;
            prevLatAccel = latAccel;

            LiveSpeedBps = (float)speedBps;
            LiveFwdAccel = (float)GameMath.Clamp(fwdAccel, -16.0, 16.0);
            LiveLatAccel = (float)GameMath.Clamp(latAccel, -16.0, 16.0);
            LiveYawVelDeg = (float)GameMath.Clamp(yawVelDeg, -240.0, 240.0);
            LiveJerk = (float)jerkMag;
            LiveSlipDeg = (float)GameMath.Clamp(slipDeg, -75.0, 75.0);
            LiveTraction = (float)traction;
            LiveIsBraking = braking;

            if (entity.Api?.Side == EnumAppSide.Server && entity.WatchedAttributes != null)
            {
                if (Math.Abs(LiveSpeedBps - lastSyncedSpeed) >= 0.15f)
                {
                    lastSyncedSpeed = LiveSpeedBps;
                    entity.WatchedAttributes.SetFloat(AttrPhysSpeed, LiveSpeedBps);
                }
                if (Math.Abs(LiveFwdAccel - lastSyncedFwdAccel) >= 0.35f)
                {
                    lastSyncedFwdAccel = LiveFwdAccel;
                    entity.WatchedAttributes.SetFloat(AttrPhysFwdAccel, LiveFwdAccel);
                }
                if (Math.Abs(LiveLatAccel - lastSyncedLatAccel) >= 0.35f)
                {
                    lastSyncedLatAccel = LiveLatAccel;
                    entity.WatchedAttributes.SetFloat(AttrPhysLatAccel, LiveLatAccel);
                }
                if (Math.Abs(LiveYawVelDeg - lastSyncedYawVel) >= 4.0f)
                {
                    lastSyncedYawVel = LiveYawVelDeg;
                    entity.WatchedAttributes.SetFloat(AttrPhysYawVel, LiveYawVelDeg);
                }
                if (Math.Abs(LiveSlipDeg - lastSyncedSlip) >= 2.5f)
                {
                    lastSyncedSlip = LiveSlipDeg;
                    entity.WatchedAttributes.SetFloat(AttrPhysSlipDeg, LiveSlipDeg);
                }
                if (Math.Abs(LiveTraction - lastSyncedTraction) >= 0.05f)
                {
                    lastSyncedTraction = LiveTraction;
                    entity.WatchedAttributes.SetFloat(AttrPhysTraction, LiveTraction);
                }
                if (LiveIsBraking != lastSyncedBraking)
                {
                    lastSyncedBraking = LiveIsBraking;
                    entity.WatchedAttributes.SetBool(AttrPhysBraking, LiveIsBraking);
                }
            }
        }

        void SpawnSkidDust(double traction)
        {
            if (capi?.World == null) return;
            int col = traction < 0.60
                ? ColorUtil.ToRgba(195, 226, 240, 255)
                : ColorUtil.ToRgba(165, 178, 152, 118);
            var p = new SimpleParticleProperties(
                2, 4, col,
                entity.Pos.XYZ.AddCopy(-0.45, 0.05, -0.45),
                entity.Pos.XYZ.AddCopy(0.45, 0.25, 0.45),
                new Vec3f((float)(-physVx * 0.15) - 0.3f, 0.35f, (float)(-physVz * 0.15) - 0.3f),
                new Vec3f((float)(-physVx * 0.15) + 0.3f, 0.85f, (float)(-physVz * 0.15) + 0.3f),
                0.55f, 0.18f, 0.18f, 0.36f, EnumParticleModel.Quad
            );
            capi.World.SpawnParticles(p);
        }

        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            if (LiveSpeedBps > 0.4f || LiveTraction < 0.65f)
            {
                string footing = LiveTraction < 0.35f ? "Icy/Slippery" : LiveTraction < 0.68f ? "Soft/Muddy" : "Firm";
                infotext.AppendLine($"Locomotion: {LiveSpeedBps:0.0} b/s · Footing: {footing} (μ={LiveTraction:0.00})");
            }
        }

        static double WrapAngle(double rad)
        {
            if (!double.IsFinite(rad)) return 0.0;
            return Math.IEEERemainder(rad, 2.0 * Math.PI);
        }
    }
}
