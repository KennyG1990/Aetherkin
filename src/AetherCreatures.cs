using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>Base entity that binds AetherProceduralRig on tesselation and survives vs-live hot-reloads.</summary>
    public abstract class EntityAetherBase : EntityAgent
    {
        bool loggedRigAttach;

        protected abstract AetherRigProfile CreateRigProfile();

        public override void OnTesselation(ref Shape entityShape, string shapePathForLogging)
        {
            base.OnTesselation(ref entityShape, shapePathForLogging);
            EnsureProceduralRig();
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side == EnumAppSide.Client)
            {
                EnsureProceduralRig();
            }
        }

        void EnsureProceduralRig()
        {
            if (Api?.Side != EnumAppSide.Client || AnimManager?.Animator == null) return;
            if (AnimManager.HeadController is AetherProceduralRig) return;

            var rig = new AetherProceduralRig(AnimManager, this, CreateRigProfile());
            AnimManager.HeadController = rig;
            if (!loggedRigAttach)
            {
                loggedRigAttach = true;
                Api.Logger.Notification("[aetherkin] ProceduralRig attached to {0} (id={1})", Code, EntityId);
            }
        }
    }

    /// <summary>Adult twin-tailed temporal spirit fox with procedural spine/tail springs and cyan motes.</summary>
    public class EntityChronofox : EntityAetherBase
    {
        float moteAccum;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Chronofox();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            moteAccum += dt;
            if (moteAccum < 0.22f) return;
            moteAccum = 0f;

            var rand = Api.World.Rand;
            double yaw = Pos.Yaw;
            double backX = -Math.Sin(yaw) * 0.55;
            double backZ = -Math.Cos(yaw) * 0.55;
            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(200, 62, 238, 245),
                new Vec3d(Pos.X + backX, Pos.Y + 0.48, Pos.Z + backZ),
                new Vec3d(Pos.X + backX + (rand.NextDouble() - 0.5) * 0.28, Pos.Y + 0.72, Pos.Z + backZ + (rand.NextDouble() - 0.5) * 0.28),
                new Vec3f(-0.08f, 0.25f, -0.08f),
                new Vec3f(0.08f, 0.55f, 0.08f),
                0.75f,
                -0.05f,
                0.18f, 0.32f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 200;
            p.SelfPropelled = true;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Juvenile Stage-1 spirit-fox starter with playful procedural ear/tail springs and sparkles.</summary>
    public class EntityGlimmerkit : EntityAetherBase
    {
        float moteAccum;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Glimmerkit();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            moteAccum += dt;
            if (moteAccum < 0.30f) return;
            moteAccum = 0f;

            var rand = Api.World.Rand;
            double yaw = Pos.Yaw;
            double backX = -Math.Sin(yaw) * 0.34;
            double backZ = -Math.Cos(yaw) * 0.34;
            var p = new SimpleParticleProperties(
                1, 1,
                ColorUtil.ToRgba(190, 96, 248, 240),
                new Vec3d(Pos.X + backX, Pos.Y + 0.34, Pos.Z + backZ),
                new Vec3d(Pos.X + backX + (rand.NextDouble() - 0.5) * 0.16, Pos.Y + 0.52, Pos.Z + backZ + (rand.NextDouble() - 0.5) * 0.16),
                new Vec3f(-0.05f, 0.22f, -0.05f),
                new Vec3f(0.05f, 0.42f, 0.05f),
                0.65f,
                -0.04f,
                0.14f, 0.24f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 190;
            p.SelfPropelled = true;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Rideable bioluminescent sky-manta with aerodynamic banking, swinging brass lantern, and starlight motes.</summary>
    public class EntityGalewingManta : EntityAetherBase
    {
        float starAccum;

        public override bool ApplyGravity => !Alive;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.GalewingManta();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            starAccum += dt;
            if (starAccum < 0.18f) return;
            starAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(185, 88, 232, 238),
                new Vec3d(Pos.X - 0.9, Pos.Y + 0.15, Pos.Z - 0.9),
                new Vec3d(Pos.X + 0.9, Pos.Y + 0.45, Pos.Z + 0.9),
                new Vec3f(-0.1f, -0.06f, -0.1f),
                new Vec3f(0.1f, 0.08f, 0.1f),
                1.1f,
                0.0f,
                0.16f, 0.28f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 210;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>
    /// Live-tunable sky-flight & serene wild-gliding controller for rideable flying mounts.
    /// Wild/unmounted mantas soar gently in wide sky-circles above terrain; while ridden,
    /// Space ascends, Shift/Ctrl descends, and WASD steers along rider yaw.
    /// </summary>
    public class EntityBehaviorAetherFlight : EntityBehavior
    {
        float cruiseSpeed = 0.28f;
        float wildGlideSpeed = 0.045f;
        float ascendSpeed = 0.15f;
        float descendSpeed = 0.14f;
        float hoverClearance = 3.2f;
        float bobPhase;
        float turnDir = 1f;

        public EntityBehaviorAetherFlight(Entity entity) : base(entity) { }

        public override string PropertyName() => "aetherflight";

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            if (attributes != null)
            {
                cruiseSpeed = attributes["cruiseSpeed"].AsFloat(0.28f);
                wildGlideSpeed = attributes["wildGlideSpeed"].AsFloat(0.045f);
                ascendSpeed = attributes["ascendSpeed"].AsFloat(0.15f);
                descendSpeed = attributes["descendSpeed"].AsFloat(0.14f);
                hoverClearance = attributes["hoverClearance"].AsFloat(3.2f);
            }
            bobPhase = (float)((entity.EntityId % 31) * 0.21);
            turnDir = (entity.EntityId % 2 == 0) ? 1f : -1f;
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive) return;

            var agent = entity as EntityAgent;
            var rideable = entity.GetBehavior<EntityBehaviorRideable>();
            IMountableSeat activeSeat = null;

            if (rideable?.Seats != null)
            {
                foreach (var seat in rideable.Seats)
                {
                    if (seat?.Passenger != null && seat.CanControl)
                    {
                        activeSeat = seat;
                        break;
                    }
                }
            }

            bobPhase += dt * 1.65f;

            if (activeSeat?.Passenger != null)
            {
                if (agent != null) agent.Controls.IsFlying = true;

                EntityControls ctrl = activeSeat.Controls;
                double yaw = activeSeat.Passenger.Pos.Yaw;
                double forward = (ctrl.Forward ? 1.0 : 0.0) - (ctrl.Backward ? 1.0 : 0.0);
                double strafe = (ctrl.Left ? 1.0 : 0.0) - (ctrl.Right ? 1.0 : 0.0);

                if (Math.Abs(forward) > 0.01 || Math.Abs(strafe) > 0.01)
                {
                    entity.Pos.Yaw = (float)yaw;
                }

                double speed = ctrl.Sprint ? cruiseSpeed * 1.45 : cruiseSpeed;
                // VS entity forward at Pos.Yaw (matches EntityPos.HorizontalAheadCopy & EntityShapeRenderer)
                double fx = Math.Sin(yaw);
                double fz = Math.Cos(yaw);
                double lx = Math.Cos(yaw);
                double lz = -Math.Sin(yaw);

                double targetVx = (fx * forward + lx * strafe) * speed;
                double targetVz = (fz * forward + lz * strafe) * speed;
                double targetVy = 0.0;
                if (ctrl.Jump || ctrl.Up) targetVy = ascendSpeed;
                else if (ctrl.Sneak || ctrl.Down || ctrl.CtrlKey) targetVy = -descendSpeed;
                else targetVy = Math.Sin(bobPhase) * 0.008;

                float blend = Math.Min(1f, dt * 6.5f);
                entity.Pos.Motion.X += (targetVx - entity.Pos.Motion.X) * blend;
                entity.Pos.Motion.Y += (targetVy - entity.Pos.Motion.Y) * blend;
                entity.Pos.Motion.Z += (targetVz - entity.Pos.Motion.Z) * blend;

                if (entity.Api.Side == EnumAppSide.Client)
                {
                    bool moving = Math.Abs(forward) > 0.05 || Math.Abs(strafe) > 0.05 || Math.Abs(targetVy) > 0.03;
                    string anim = moving ? "fly" : "hover";
                    if (!entity.AnimManager.IsAnimationActive(anim))
                    {
                        entity.AnimManager.StopAnimation(moving ? "hover" : "fly");
                        entity.AnimManager.StartAnimation(anim);
                    }
                }
            }
            else
            {
                if (agent != null) agent.Controls.IsFlying = true;

                if (entity.Api.Side == EnumAppSide.Server)
                {
                    entity.Pos.Yaw += turnDir * 0.14f * dt;
                    double yaw = entity.Pos.Yaw;
                    double fx = Math.Sin(yaw);
                    double fz = Math.Cos(yaw);

                    int bx = (int)Math.Floor(entity.Pos.X);
                    int bz = (int)Math.Floor(entity.Pos.Z);
                    int groundY = entity.World.BlockAccessor.GetTerrainMapheightAt(new BlockPos(bx, 0, bz));
                    double desiredY = groundY + 1.0 + hoverClearance + Math.Sin(bobPhase) * 0.45;
                    double dy = desiredY - entity.Pos.Y;

                    entity.Pos.Motion.X += (fx * wildGlideSpeed - entity.Pos.Motion.X) * Math.Min(1.0, dt * 2.5);
                    entity.Pos.Motion.Z += (fz * wildGlideSpeed - entity.Pos.Motion.Z) * Math.Min(1.0, dt * 2.5);
                    entity.Pos.Motion.Y = GameMath.Clamp(dy * 0.06, -0.05, 0.07);
                }
            }
        }
    }
}
