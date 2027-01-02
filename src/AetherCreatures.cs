using System;
using System.Text;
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
        AetherProceduralRig rig;
        readonly AetherElementalAttacks.Breather breather = new();
        long aimingSince;

        /// <summary>
        /// Up to here a creature is in the water when it swims. The game takes it from the bottom of the box a player aims at,
        /// but that box goes up and down with the body on a slope (AetherShapeRenderer), and swimming may not.
        /// </summary>
        public override double SwimmingOffsetY => (SelectionBox.Y2 - SelectionBox.Y1) * 0.66;

        /// <summary>A flyer about to breathe leaves its circle and flies at its target.</summary>
        public bool AboutToBreathe => breather.Soon;

        /// <summary>For flyers. One that cannot bring its head round within four seconds breathes from where it is.</summary>
        public bool HasAimed(Entity target)
        {
            long now = World.ElapsedMilliseconds;
            double off = GameMath.AngleRadDistance(Pos.Yaw, (float)Math.Atan2(target.Pos.X - Pos.X, target.Pos.Z - Pos.Z));
            if (now - aimingSince > 6000) aimingSince = now;
            if (Math.Abs(off) > Math.PI / 6 && now - aimingSince < 4000) return false;
            aimingSince = 0;
            return true;
        }

        float vocalTimer = 8f;
        float massSyncAccum = 1f;

        protected abstract AetherRigProfile CreateRigProfile();

        public override double FrustumSphereRadius
        {
            get
            {
                float s = GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1f;
                return Math.Max(base.FrustumSphereRadius, s * 9.0);
            }
        }

        public override bool ReceiveDamage(DamageSource damageSource, float damage)
        {
            bool res = base.ReceiveDamage(damageSource, damage);
            if (res && Api?.Side == EnumAppSide.Server)
            {
                AetherElementalAttacks.OnReceiveDamage(this, damageSource, damage);
            }
            return res;
        }

        public override void OnTesselation(ref Shape entityShape, string shapePathForLogging)
        {
            AetherClips.Smooth(entityShape); // before the engine resolves the clips
            base.OnTesselation(ref entityShape, shapePathForLogging);
            if (Api?.Side == EnumAppSide.Client) AetherClips.OwnPoses(this, entityShape);
            EnsureProceduralRig(forceRebind: true);
        }

        public override void OnEntityDespawn(EntityDespawnData despawn)
        {
            base.OnEntityDespawn(despawn);
            if (Api?.Side == EnumAppSide.Server)
            {
                AetherAtlasBridge.RemoveEntity(this);
                AetherVocalizer.OnDespawn(EntityId);
                AetherElementalAttacks.OnDespawn(EntityId);
            }
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side == EnumAppSide.Client)
            {
                EnsureProceduralRig(forceRebind: false);
            }
            else if (Api?.Side == EnumAppSide.Server && Alive)
            {
                breather.Tick(this, dt);
                AetherVocalizer.OnServerTick(this, dt, ref vocalTimer);
                if ((massSyncAccum += dt) >= 0.75f)
                {
                    massSyncAccum = 0f;
                    AetherAtlasBridge.SyncBiologicalMass(this);
                }
            }
        }

        void EnsureProceduralRig(bool forceRebind)
        {
            if (Api?.Side != EnumAppSide.Client || AnimManager?.Animator == null) return;
            if (!forceRebind && AnimManager.HeadController is AetherProceduralRig) return;

            // A creature that grew keeps moving as it was
            AnimManager.HeadController = rig = new AetherProceduralRig(AnimManager, this, CreateRigProfile(), rig);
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

    /// <summary>Colossal 12-segment indeterminate storm-serpent that coils around entire mountain peaks.</summary>
    public class EntitySovereignWyrm : EntityAetherBase
    {
        float stormAccum;

        public override bool ApplyGravity => !Alive;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.SovereignWyrm();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            stormAccum += dt;
            if (stormAccum < 0.14f) return;
            stormAccum = 0f;

            bool venting = WatchedAttributes.GetString("aetherFlightState", "") == "venting";
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 2.4f);
            double spread = Math.Min(5.5, 0.9 * s);
            var p = new SimpleParticleProperties(
                venting ? 5 : 2, venting ? 8 : 3,
                venting ? ColorUtil.ToRgba(210, 238, 248, 255) : ColorUtil.ToRgba(185, 168, 252, 248),
                new Vec3d(Pos.X - spread, Pos.Y + 0.4, Pos.Z - spread),
                new Vec3d(Pos.X + spread, Pos.Y + 0.8 + spread * 0.6, Pos.Z + spread),
                new Vec3f(-0.18f, venting ? 0.35f : 0.04f, -0.18f),
                new Vec3f(0.18f, venting ? 0.85f : 0.24f, 0.18f),
                venting ? 0.85f : 1.45f,
                -0.015f,
                0.28f * Math.Min(2.2f, s * 0.55f),
                0.52f * Math.Min(2.2f, s * 0.55f),
                EnumParticleModel.Quad
            );
            p.VertexFlags = 215;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Rideable jade-and-gold Eastern sky-serpent with serpentine 5-link spring wave and cloud wisps.</summary>
    public class EntityAurelung : EntityAetherBase
    {
        float wispAccum;

        public override bool ApplyGravity => !Alive;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Aurelung();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            wispAccum += dt;
            if (wispAccum < 0.16f) return;
            wispAccum = 0f;

            bool venting = WatchedAttributes.GetString("aetherFlightState", "") == "venting";
            var p = new SimpleParticleProperties(
                venting ? 4 : 1, venting ? 6 : 2,
                venting ? ColorUtil.ToRgba(210, 236, 248, 255) : ColorUtil.ToRgba(175, 162, 248, 232),
                new Vec3d(Pos.X - 0.8, Pos.Y + 0.35, Pos.Z - 0.8),
                new Vec3d(Pos.X + 0.8, Pos.Y + 0.85, Pos.Z + 0.8),
                new Vec3f(-0.12f, venting ? 0.28f : 0.04f, -0.12f),
                new Vec3f(0.12f, venting ? 0.68f : 0.18f, 0.12f),
                venting ? 0.72f : 1.05f,
                -0.02f,
                0.22f, 0.38f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 195;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Rideable crystalline amethyst wyvern with prism wing-blades and shimmering violet motes.</summary>
    public class EntityPrismWyvern : EntityAetherBase
    {
        float prismAccum;

        public override bool ApplyGravity => !Alive;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.PrismWyvern();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            prismAccum += dt;
            if (prismAccum < 0.20f) return;
            prismAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(195, 214, 138, 255),
                new Vec3d(Pos.X - 0.9, Pos.Y + 0.25, Pos.Z - 0.9),
                new Vec3d(Pos.X + 0.9, Pos.Y + 0.85, Pos.Z + 0.9),
                new Vec3f(-0.08f, -0.05f, -0.08f),
                new Vec3f(0.08f, 0.14f, 0.08f),
                0.95f,
                0.0f,
                0.14f, 0.26f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 220;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Rideable velvety emerald-and-gold canopy glider moth shedding warm golden lantern pollen.</summary>
    public class EntityLumenmoth : EntityAetherBase
    {
        float pollenAccum;

        public override bool ApplyGravity => !Alive;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Lumenmoth();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            pollenAccum += dt;
            if (pollenAccum < 0.18f) return;
            pollenAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(190, 248, 222, 118),
                new Vec3d(Pos.X - 0.85, Pos.Y + 0.15, Pos.Z - 0.85),
                new Vec3d(Pos.X + 0.85, Pos.Y + 0.55, Pos.Z + 0.85),
                new Vec3f(-0.06f, -0.10f, -0.06f),
                new Vec3f(0.06f, 0.02f, 0.06f),
                1.25f,
                0.01f,
                0.12f, 0.22f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 225;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Heavy basalt-and-ember forge drake trailing warm glowing sparks.</summary>
    public class EntityKilnDrake : EntityAetherBase
    {
        float emberAccum;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.KilnDrake();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            emberAccum += dt;
            if (emberAccum < 0.24f) return;
            emberAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(210, 255, 142, 42),
                new Vec3d(Pos.X - 0.45, Pos.Y + 0.45, Pos.Z - 0.45),
                new Vec3d(Pos.X + 0.45, Pos.Y + 0.90, Pos.Z + 0.45),
                new Vec3f(-0.08f, 0.28f, -0.08f),
                new Vec3f(0.08f, 0.65f, 0.08f),
                0.85f,
                -0.06f,
                0.14f, 0.26f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 240;
            p.SelfPropelled = true;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Sleek sea-teal and coral-finned coastal hound shedding aqua sea-spray motes.</summary>
    public class EntityTidehound : EntityAetherBase
    {
        float mistAccum;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Tidehound();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            mistAccum += dt;
            if (mistAccum < 0.28f) return;
            mistAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 1,
                ColorUtil.ToRgba(175, 112, 238, 242),
                new Vec3d(Pos.X - 0.35, Pos.Y + 0.35, Pos.Z - 0.35),
                new Vec3d(Pos.X + 0.35, Pos.Y + 0.65, Pos.Z + 0.35),
                new Vec3f(-0.07f, 0.14f, -0.07f),
                new Vec3f(0.07f, 0.32f, 0.07f),
                0.70f,
                0.04f,
                0.14f, 0.22f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 185;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Gentle armored living-garden forest tortoise shedding warm golden mushroom spores.</summary>
    public class EntityMossback : EntityAetherBase
    {
        float sporeAccum;

        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Mossback();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;

            sporeAccum += dt;
            if (sporeAccum < 0.34f) return;
            sporeAccum = 0f;

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(175, 224, 242, 118),
                new Vec3d(Pos.X - 0.55, Pos.Y + 0.95, Pos.Z - 0.55),
                new Vec3d(Pos.X + 0.55, Pos.Y + 1.35, Pos.Z + 0.55),
                new Vec3f(-0.04f, 0.08f, -0.04f),
                new Vec3f(0.04f, 0.22f, 0.04f),
                1.30f,
                -0.01f,
                0.12f, 0.22f,
                EnumParticleModel.Quad
            );
            p.VertexFlags = 205;
            Api.World.SpawnParticles(p);
        }
    }

    // --- Stage I Juvenile Entities ---

    /// <summary>Stage I hovering jade sky-serpent hatchling (ascends to Aurelung).</summary>
    public class EntityCloudling : EntityAetherBase
    {
        float moteAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Cloudling();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.26f) return;
            moteAccum = 0f;
            bool venting = WatchedAttributes.GetString("aetherFlightState", "") == "venting";
            var p = new SimpleParticleProperties(
                venting ? 3 : 1, venting ? 4 : 1,
                venting ? ColorUtil.ToRgba(210, 236, 248, 255) : ColorUtil.ToRgba(175, 168, 250, 236),
                new Vec3d(Pos.X - 0.35, Pos.Y + 0.25, Pos.Z - 0.35), new Vec3d(Pos.X + 0.35, Pos.Y + 0.55, Pos.Z + 0.35),
                new Vec3f(-0.07f, venting ? 0.24f : 0.04f, -0.07f), new Vec3f(0.07f, venting ? 0.52f : 0.14f, 0.07f),
                venting ? 0.65f : 0.85f, -0.02f, 0.14f, 0.24f, EnumParticleModel.Quad);
            p.VertexFlags = 195;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I wingless amethyst crystal hatchling (ascends to Prism Wyvern).</summary>
    public class EntityQuartzHatchling : EntityAetherBase
    {
        float moteAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.QuartzHatchling();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.32f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(190, 218, 146, 255),
                new Vec3d(Pos.X - 0.25, Pos.Y + 0.22, Pos.Z - 0.25), new Vec3d(Pos.X + 0.25, Pos.Y + 0.45, Pos.Z + 0.25),
                new Vec3f(-0.04f, 0.08f, -0.04f), new Vec3f(0.04f, 0.22f, 0.04f), 0.70f, 0.0f, 0.12f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 215;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I flame-tailed russet salamander (ascends to Kiln Drake).</summary>
    public class EntityCinderNewt : EntityAetherBase
    {
        float moteAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.CinderNewt();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.28f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(210, 255, 166, 54),
                new Vec3d(Pos.X - 0.25, Pos.Y + 0.22, Pos.Z - 0.25), new Vec3d(Pos.X + 0.25, Pos.Y + 0.48, Pos.Z + 0.25),
                new Vec3f(-0.05f, 0.18f, -0.05f), new Vec3f(0.05f, 0.42f, 0.05f), 0.65f, -0.04f, 0.12f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 235;
            p.SelfPropelled = true;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I bioluminescent canopy caterpillar (ascends to Lumenmoth).</summary>
    public class EntitySilkgrub : EntityAetherBase
    {
        float moteAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Silkgrub();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.36f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(185, 224, 248, 152),
                new Vec3d(Pos.X - 0.25, Pos.Y + 0.18, Pos.Z - 0.25), new Vec3d(Pos.X + 0.25, Pos.Y + 0.40, Pos.Z + 0.25),
                new Vec3f(-0.03f, 0.08f, -0.03f), new Vec3f(0.03f, 0.20f, 0.03f), 0.85f, -0.01f, 0.10f, 0.18f, EnumParticleModel.Quad);
            p.VertexFlags = 210;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I cute hovering baby sky-manta (ascends to Galewing Manta).</summary>
    public class EntityDriftRay : EntityAetherBase
    {
        float moteAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.DriftRay();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.28f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(180, 108, 242, 248),
                new Vec3d(Pos.X - 0.40, Pos.Y + 0.15, Pos.Z - 0.40), new Vec3d(Pos.X + 0.40, Pos.Y + 0.42, Pos.Z + 0.40),
                new Vec3f(-0.06f, -0.04f, -0.06f), new Vec3f(0.06f, 0.06f, 0.06f), 0.90f, 0.0f, 0.12f, 0.22f, EnumParticleModel.Quad);
            p.VertexFlags = 205;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I fluffy amphibious coastal otter-pup (ascends to Tidehound).</summary>
    public class EntityKelpPup : EntityAetherBase
    {
        float moteAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.KelpPup();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.34f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(175, 118, 242, 244),
                new Vec3d(Pos.X - 0.25, Pos.Y + 0.22, Pos.Z - 0.25), new Vec3d(Pos.X + 0.25, Pos.Y + 0.46, Pos.Z + 0.25),
                new Vec3f(-0.05f, 0.10f, -0.05f), new Vec3f(0.05f, 0.24f, 0.05f), 0.65f, 0.03f, 0.11f, 0.19f, EnumParticleModel.Quad);
            p.VertexFlags = 185;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I single-mushroom baby forest tortoise (ascends to Mossback).</summary>
    public class EntityPebbleShell : EntityAetherBase
    {
        float moteAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.PebbleShell();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.38f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(180, 236, 244, 128),
                new Vec3d(Pos.X - 0.25, Pos.Y + 0.45, Pos.Z - 0.25), new Vec3d(Pos.X + 0.25, Pos.Y + 0.68, Pos.Z + 0.25),
                new Vec3f(-0.03f, 0.06f, -0.03f), new Vec3f(0.03f, 0.16f, 0.03f), 1.05f, -0.01f, 0.10f, 0.18f, EnumParticleModel.Quad);
            p.VertexFlags = 205;
            Api.World.SpawnParticles(p);
        }
    }

    // --- Wave 3 Alpine Tundra & Deep Cavern Families ---

    /// <summary>Stage I hovering alpine frost-quartz owlet fledgling (ascends to Glacier Strigid).</summary>
    public class EntityRimeOwlet : EntityAetherBase
    {
        float moteAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.RimeOwlet();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((moteAccum += dt) < 0.28f) return;
            moteAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(185, 186, 246, 255),
                new Vec3d(Pos.X - 0.35, Pos.Y + 0.22, Pos.Z - 0.35), new Vec3d(Pos.X + 0.35, Pos.Y + 0.55, Pos.Z + 0.35),
                new Vec3f(-0.06f, -0.04f, -0.06f), new Vec3f(0.06f, 0.08f, 0.06f), 0.85f, 0.01f, 0.12f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 210;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II rideable horned frost-owl griffin &amp; Indeterminate Elder of alpine peaks.</summary>
    public class EntityGlacierStrigid : EntityAetherBase
    {
        float frostAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.GlacierStrigid();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((frostAccum += dt) < 0.20f) return;
            frostAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(190, 178, 244, 255),
                new Vec3d(Pos.X - 0.95, Pos.Y + 0.25, Pos.Z - 0.95), new Vec3d(Pos.X + 0.95, Pos.Y + 0.85, Pos.Z + 0.95),
                new Vec3f(-0.08f, -0.06f, -0.08f), new Vec3f(0.08f, 0.10f, 0.08f), 1.05f, 0.01f, 0.14f, 0.26f, EnumParticleModel.Quad);
            p.VertexFlags = 220;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I skittish limestone &amp; quartz cavern pangolin pup (ascends to Quartzback).</summary>
    public class EntityGeodeKit : EntityAetherBase
    {
        float dustAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.GeodeKit();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((dustAccum += dt) < 0.34f) return;
            dustAccum = 0f;
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(185, 198, 168, 255),
                new Vec3d(Pos.X - 0.28, Pos.Y + 0.22, Pos.Z - 0.28), new Vec3d(Pos.X + 0.28, Pos.Y + 0.48, Pos.Z + 0.28),
                new Vec3f(-0.04f, 0.06f, -0.04f), new Vec3f(0.04f, 0.18f, 0.04f), 0.75f, 0.0f, 0.11f, 0.19f, EnumParticleModel.Quad);
            p.VertexFlags = 210;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II rideable heavy armored subterranean crystal-pangolin mount &amp; guardian.</summary>
    public class EntityQuartzback : EntityAetherBase
    {
        float geodeAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Quartzback();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((geodeAccum += dt) < 0.26f) return;
            geodeAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(195, 196, 152, 255),
                new Vec3d(Pos.X - 0.65, Pos.Y + 0.55, Pos.Z - 0.65), new Vec3d(Pos.X + 0.65, Pos.Y + 1.05, Pos.Z + 0.65),
                new Vec3f(-0.06f, 0.08f, -0.06f), new Vec3f(0.06f, 0.24f, 0.06f), 0.95f, -0.01f, 0.14f, 0.24f, EnumParticleModel.Quad);
            p.VertexFlags = 225;
            Api.World.SpawnParticles(p);
        }
    }

    // --- Wave 4 Climate-Shaping Boreal Frost & Sirocco Desert Dragon Families ---

    /// <summary>Stage I frost-maned glacier drakeling (ascends to Boreal Dragon).</summary>
    public class EntityFrostling : EntityAetherBase
    {
        float frostAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Frostling();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((frostAccum += dt) < 0.30f) return;
            frostAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(195, 196, 248, 255),
                new Vec3d(Pos.X - 0.32, Pos.Y + 0.22, Pos.Z - 0.32), new Vec3d(Pos.X + 0.32, Pos.Y + 0.56, Pos.Z + 0.32),
                new Vec3f(-0.06f, -0.03f, -0.06f), new Vec3f(0.06f, 0.12f, 0.06f), 0.85f, 0.01f, 0.12f, 0.22f, EnumParticleModel.Quad);
            p.VertexFlags = 215;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder 4-legged winged Boreal Frost Dragon sky-mount &amp; blizzard-maker.</summary>
    public class EntityBorealDragon : EntityAetherBase
    {
        float frostAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.BorealDragon();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((frostAccum += dt) < 0.16f) return;
            frostAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(3.4, 0.95 * s);
            var p = new SimpleParticleProperties(2, 3, ColorUtil.ToRgba(205, 198, 248, 255),
                new Vec3d(Pos.X - spread, Pos.Y + 0.25, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.15, Pos.Z + spread),
                new Vec3f(-0.14f, -0.06f, -0.14f), new Vec3f(0.14f, 0.14f, 0.14f), 1.15f, 0.02f, 0.16f, 0.32f, EnumParticleModel.Quad);
            p.VertexFlags = 225;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I copper heat-finned desert drakeling (ascends to Sirocco Drake).</summary>
    public class EntityDuneSkink : EntityAetherBase
    {
        float dustAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.DuneSkink();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((dustAccum += dt) < 0.32f) return;
            dustAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(185, 242, 188, 96),
                new Vec3d(Pos.X - 0.30, Pos.Y + 0.18, Pos.Z - 0.30), new Vec3d(Pos.X + 0.30, Pos.Y + 0.48, Pos.Z + 0.30),
                new Vec3f(-0.07f, 0.06f, -0.07f), new Vec3f(0.07f, 0.20f, 0.07f), 0.78f, -0.01f, 0.12f, 0.22f, EnumParticleModel.Quad);
            p.VertexFlags = 180;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder high-aspect sun-sail Sirocco Desert Dragon sky-mount &amp; sandstorm-maker.</summary>
    public class EntitySiroccoDrake : EntityAetherBase
    {
        float sandAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.SiroccoDrake();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((sandAccum += dt) < 0.18f) return;
            sandAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(3.2, 0.90 * s);
            var p = new SimpleParticleProperties(2, 3, ColorUtil.ToRgba(195, 248, 198, 102),
                new Vec3d(Pos.X - spread, Pos.Y + 0.20, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.05, Pos.Z + spread),
                new Vec3f(-0.16f, 0.05f, -0.16f), new Vec3f(0.16f, 0.22f, 0.16f), 1.05f, -0.01f, 0.16f, 0.32f, EnumParticleModel.Quad);
            p.VertexFlags = 200;
            Api.World.SpawnParticles(p);
        }
    }

    // --- Wave 5 Coastal Monsoon Sea-Dragon & Peat Bog Basilisk Families ---

    /// <summary>Stage I coral-frilled amphibious coastal drakeling (ascends to Tempest Leviathan).</summary>
    public class EntityTideNewt : EntityAetherBase
    {
        float sprayAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.TideNewt();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((sprayAccum += dt) < 0.32f) return;
            sprayAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(190, 142, 246, 248),
                new Vec3d(Pos.X - 0.30, Pos.Y + 0.20, Pos.Z - 0.30), new Vec3d(Pos.X + 0.30, Pos.Y + 0.50, Pos.Z + 0.30),
                new Vec3f(-0.06f, 0.04f, -0.06f), new Vec3f(0.06f, 0.14f, 0.06f), 0.80f, 0.02f, 0.11f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 205;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder wave-skimming hydrofoil Monsoon Sea-Dragon sky-mount &amp; coastal squall-maker.</summary>
    public class EntityTempestLeviathan : EntityAetherBase
    {
        float sprayAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.TempestLeviathan();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((sprayAccum += dt) < 0.16f) return;
            sprayAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(3.6, 1.0 * s);
            var p = new SimpleParticleProperties(2, 3, ColorUtil.ToRgba(200, 144, 248, 250),
                new Vec3d(Pos.X - spread, Pos.Y + 0.20, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.15, Pos.Z + spread),
                new Vec3f(-0.15f, -0.04f, -0.15f), new Vec3f(0.15f, 0.16f, 0.15f), 1.10f, 0.03f, 0.16f, 0.30f, EnumParticleModel.Quad);
            p.VertexFlags = 220;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I mossy willow-green bog hatchling (ascends to Bogstalker).</summary>
    public class EntityMireling : EntityAetherBase
    {
        float mistAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Mireling();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((mistAccum += dt) < 0.34f) return;
            mistAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(185, 224, 248, 122),
                new Vec3d(Pos.X - 0.30, Pos.Y + 0.18, Pos.Z - 0.30), new Vec3d(Pos.X + 0.30, Pos.Y + 0.48, Pos.Z + 0.30),
                new Vec3f(-0.04f, 0.04f, -0.04f), new Vec3f(0.04f, 0.14f, 0.04f), 0.90f, -0.01f, 0.11f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 215;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder heavy amphibious Fen Basilisk land mount with glowing marsh-lantern throat sacs.</summary>
    public class EntityBogstalker : EntityAetherBase
    {
        float lanternAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.Bogstalker();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((lanternAccum += dt) < 0.22f) return;
            lanternAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(2.4, 0.72 * s);
            var p = new SimpleParticleProperties(1, 3, ColorUtil.ToRgba(195, 234, 250, 128),
                new Vec3d(Pos.X - spread, Pos.Y + 0.40, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.15, Pos.Z + spread),
                new Vec3f(-0.06f, 0.04f, -0.06f), new Vec3f(0.06f, 0.18f, 0.06f), 1.15f, -0.01f, 0.14f, 0.28f, EnumParticleModel.Quad);
            p.VertexFlags = 225;
            Api.World.SpawnParticles(p);
        }
    }

    // --- Wave 6 Volcanic Pyroclast Wyvern & Old-Growth Canopy Stag-Drake Families ---

    /// <summary>Stage I obsidian-plated basalt hatchling with spine ember vents (ascends to Pyroclast Wyvern).</summary>
    public class EntityCinderWhelp : EntityAetherBase
    {
        float emberAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.CinderWhelp();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((emberAccum += dt) < 0.30f) return;
            emberAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(210, 255, 134, 42),
                new Vec3d(Pos.X - 0.30, Pos.Y + 0.24, Pos.Z - 0.30), new Vec3d(Pos.X + 0.30, Pos.Y + 0.56, Pos.Z + 0.30),
                new Vec3f(-0.05f, 0.08f, -0.05f), new Vec3f(0.05f, 0.24f, 0.05f), 0.78f, -0.04f, 0.11f, 0.20f, EnumParticleModel.Quad);
            p.VertexFlags = 230;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder basalt-plated Pyroclast Wyvern thermal sky-mount &amp; caldera heat-dome maker.</summary>
    public class EntityPyroclastWyvern : EntityAetherBase
    {
        float emberAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.PyroclastWyvern();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((emberAccum += dt) < 0.16f) return;
            emberAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(3.6, 1.0 * s);
            var p = new SimpleParticleProperties(2, 3, ColorUtil.ToRgba(215, 255, 128, 38),
                new Vec3d(Pos.X - spread, Pos.Y + 0.25, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.15, Pos.Z + spread),
                new Vec3f(-0.14f, 0.08f, -0.14f), new Vec3f(0.14f, 0.28f, 0.14f), 1.05f, -0.03f, 0.16f, 0.32f, EnumParticleModel.Quad);
            p.VertexFlags = 235;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage I mossy woodland fawn-drake with amber resin spots (ascends to Canopy Stag-Drake).</summary>
    public class EntityBrambleKit : EntityAetherBase
    {
        float sporeAccum;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.BrambleKit();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((sporeAccum += dt) < 0.34f) return;
            sporeAccum = 0f;
            var p = new SimpleParticleProperties(1, 2, ColorUtil.ToRgba(195, 242, 204, 88),
                new Vec3d(Pos.X - 0.28, Pos.Y + 0.20, Pos.Z - 0.28), new Vec3d(Pos.X + 0.28, Pos.Y + 0.50, Pos.Z + 0.28),
                new Vec3f(-0.04f, 0.04f, -0.04f), new Vec3f(0.04f, 0.14f, 0.04f), 0.90f, -0.01f, 0.11f, 0.19f, EnumParticleModel.Quad);
            p.VertexFlags = 210;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>Stage II/Elder antlered old-growth Canopy Stag-Drake glider sky-mount.</summary>
    public class EntityCanopyStag : EntityAetherBase
    {
        float pollenAccum;
        public override bool ApplyGravity => !Alive;
        protected override AetherRigProfile CreateRigProfile() => AetherRigProfile.CanopyStag();

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (Api?.Side != EnumAppSide.Client || !Alive) return;
            if ((pollenAccum += dt) < 0.20f) return;
            pollenAccum = 0f;
            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 1.0f);
            double spread = Math.Min(3.2, 0.90 * s);
            var p = new SimpleParticleProperties(1, 3, ColorUtil.ToRgba(195, 244, 210, 96),
                new Vec3d(Pos.X - spread, Pos.Y + 0.25, Pos.Z - spread), new Vec3d(Pos.X + spread, Pos.Y + 1.05, Pos.Z + spread),
                new Vec3f(-0.10f, -0.02f, -0.10f), new Vec3f(0.10f, 0.12f, 0.10f), 1.10f, 0.0f, 0.14f, 0.26f, EnumParticleModel.Quad);
            p.VertexFlags = 215;
            Api.World.SpawnParticles(p);
        }
    }

    /// <summary>
    /// Atlas Core-parity physics-integrated flight controller for all flying Aetherkin:
    ///   - Class I (`AerodynamicWing`): True aerodynamic wing lift, induced drag, real stall speed,
    ///     flapping thrust stamina, mountain ridge updrafts, wind airspeed, and Fang &amp; Forge `wings` shred gravity drop.
    ///   - Class II (`BarometricSerpentine` — Cloudling, Aurelung, Sovereign Wyrm): Wingless dragon flight via
    ///     Archimedes-assisted segmented H2 Zephyr Swim-Bladders (scaled by Atlas Core's exact Air.Density &amp;
    ///     top-of-world warm inversion ceiling) + Chrysopelea lifting-body ribs &amp; S-wave fin aero-swimming!
    ///   - Zero-DLL Atlas Core integration (`AetherAtlasBridge`): respects RopeWerks tethers and moving airship decks.
    /// </summary>
    public class EntityBehaviorAetherFlight : EntityBehavior, IRenderer
    {
        public const string AttrFlightEffort = "aetherFlightEffort";
        public const string AttrFlightState = "aetherFlightState";
        public const string AttrAirDensity = "aetherAirDensity";
        public const string AttrBuoyancyTrim = "aetherBuoyancyTrim";
        public const string AttrTetherStrain = "aetherTetherStrain";
        public const string AttrAirbraking = "aetherAirbraking";

        const double VsTickRate = 60.0;
        const double HydrogenDensity = 0.089;

        ICoreClientAPI capi;
        bool rendererRegistered;
        double clientYaw;
        double clientYawVelRad;
        bool clientYawInit;
        double clientPhysVx;
        double clientPhysVy;
        double clientPhysVz;
        bool clientFlightInit;
        int lastRemoteUdpTick = int.MinValue;
        double lastRemoteUdpAdvanceSec = -10.0;
        double prevObsYaw;
        bool hasPrevObsYaw;

        public double RenderOrder => 1.1; // Runs right AFTER EntityBehaviorRideable (1.0) on client frames
        public int RenderRange => 128;

        float cruiseSpeed = 0.28f;
        float ascendSpeed = 0.15f;
        float descendSpeed = 0.14f;
        float hoverClearance = 3.2f;
        float bobPhase;
        float turnDir = 1f;

        AetherAeroProfile aero;
        float atmoSampleAccum = 1.0f;
        double cachedOutsideC = 15.0;
        double cachedAirDensity = AetherAtmosphere.SeaLevelRefDensity;
        Vec3d cachedWind = new();
        readonly Vec3d windOfOthers = new(); // the part of it that other creatures make
        double cachedRidgeUpdraft;

        // AK-SPEC-23: Rotational inertia & linear acceleration/jerk telemetry for smooth AAA flight feel!
        double yawVelRad;
        double prevFwdSpeedBps;
        double prevFwdAccel;
        double prevLatAccel;
        float clientSmoothedAirspeed;
        bool clientFlyingClip;

        /// <summary>It lies on the ground because the wind is too strong for it.</summary>
        public bool SitsOutTheWind => landing?.SitsOut == true;
        /// <summary>It is on its way down because of the wind, or still looks for a place.</summary>
        public bool FleesTheWind => landing?.Flees == true;
        public bool ComesDown => landing?.Comes == true;
        public bool LiesDown => landing?.Lies == true;

        int lastLandingActivityMask = -1;

        public float LiveSpeedBps { get; private set; }
        public float LiveFwdAccel { get; private set; }
        public float LiveLatAccel { get; private set; }
        public float LiveYawVelDeg { get; private set; }
        public float LiveJerk { get; private set; }
        public float LiveSlipDeg { get; private set; }
        public bool LiveAirbraking { get; private set; }

        float lastSyncedEffort = -1f;
        string lastSyncedState = "";
        float lastSyncedRho = -1f;
        float lastSyncedTrim = -1f;
        float lastSyncedTetherStrain = -1f;
        float lastSyncedYawVel = -99f;
        float lastSyncedFwdAccel = -99f;
        float lastSyncedLatAccel = -99f;
        float lastSyncedSlip = -99f;
        float lastSyncedSpeed = -1f;
        bool lastSyncedAirbraking;
        float tetherRoarCooldown;
        double flightFloor = double.NaN;
        float floorAge = 1f;
        double floorX, floorZ;
        AetherRange range;
        AetherLanding landing;

        public EntityBehaviorAetherFlight(Entity entity) : base(entity) { }

        public override string PropertyName() => "aetherflight";

        /// <summary>Nobody has to have done it: a fire hurts as well.</summary>
        public override void OnEntityReceiveDamage(DamageSource damageSource, ref float damage)
        {
            if (damage > 0f && damageSource?.Type != EnumDamageType.Heal && entity.Api?.Side == EnumAppSide.Server) landing?.Startled();
        }

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            if (attributes != null)
            {
                cruiseSpeed = attributes["cruiseSpeed"].AsFloat(0.28f);
                ascendSpeed = attributes["ascendSpeed"].AsFloat(0.15f);
                descendSpeed = attributes["descendSpeed"].AsFloat(0.14f);
                hoverClearance = attributes["hoverClearance"].AsFloat(3.2f);
            }
            aero = AetherAtmosphere.GetProfile(entity.Code?.Path);
            range = new AetherRange(entity);
            landing = new AetherLanding(entity);
            bobPhase = (float)((entity.EntityId % 31) * 0.21);
            turnDir = (entity.EntityId % 2 == 0) ? 1f : -1f;
            capi = entity.Api as ICoreClientAPI;
            lastRemoteUdpTick = entity.Attributes?.GetInt("tick", 0) ?? 0;
            if (capi != null && !rendererRegistered && !AetherkinSystem.Rests(entity.Api))
            {
                capi.Event.RegisterRenderer(this, EnumRenderStage.Before, "aetherflightyaw");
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

        public void OnRenderFrame(float dt, EnumRenderStage stage)
        {
            if (capi == null || capi.IsGamePaused || !entity.Alive || AetherkinSystem.Rests(entity.Api)) return;
            var rideable = entity.GetBehavior<EntityBehaviorRideable>();
            IMountableSeat activeSeat = null;
            if (rideable?.Seats != null)
            {
                foreach (var s in rideable.Seats)
                {
                    if (s?.Passenger != null && s.CanControl && capi.World?.Player?.Entity != null && s.Passenger.EntityId == capi.World.Player.Entity.EntityId)
                    {
                        activeSeat = s;
                        break;
                    }
                }
            }
            if (activeSeat == null)
            {
                clientYawInit = false;
                clientFlightInit = false;
                clientFlyingClip = false;
                clientSmoothedAirspeed = 0f;
                return;
            }

            float stepDt = Math.Min(Math.Max(dt, 0.001f), 0.05f);
            if (!clientYawInit)
            {
                clientYaw = WrapAngle(entity.Pos.Yaw);
                clientYawVelRad = 0.0;
                clientYawInit = true;
            }

            // Mirror server rotational inertia at full render framerate so EntityBehaviorRideable never snaps dragon yaw!
            var ctrl = activeSeat.Controls;
            bool steering = ctrl.Forward || ctrl.Backward || ctrl.Left || ctrl.Right || clientSmoothedAirspeed > 1.2f;
            double totalMassKg = AetherAtmosphere.ComputeBiologicalMassKg(entity) + AetherAtmosphere.EstimateRiderPayloadKg(activeSeat.Passenger);
            double massInertiaFactor = Math.Pow(Math.Max(12.0, totalMassKg) / 140.0, 0.28);
            double speedTurnScale = 1.0 / (1.0 + 0.042 * clientSmoothedAirspeed);
            double maxYawRate = GameMath.Clamp(2.15 / massInertiaFactor * speedTurnScale, 0.52, 2.75);
            double maxYawAccel = GameMath.Clamp(8.0 / massInertiaFactor, 2.0, 12.5);

            if (steering)
            {
                double yawErr = WrapAngle(activeSeat.Passenger.Pos.Yaw - clientYaw);
                double desiredRate = GameMath.Clamp(yawErr * 3.4, -maxYawRate, maxYawRate);
                double alpha = GameMath.Clamp((desiredRate - clientYawVelRad) * 6.8, -maxYawAccel, maxYawAccel);
                clientYawVelRad = GameMath.Clamp(clientYawVelRad + alpha * stepDt, -maxYawRate, maxYawRate);
            }
            else
            {
                double alpha = GameMath.Clamp(-clientYawVelRad * 6.0, -maxYawAccel, maxYawAccel);
                clientYawVelRad += alpha * stepDt;
                if (Math.Abs(clientYawVelRad) < 0.01) clientYawVelRad = 0.0;
            }
            clientYaw = WrapAngle(clientYaw + clientYawVelRad * stepDt);
            if (double.IsFinite(clientYaw))
                entity.Pos.Yaw = (float)clientYaw;
            if (activeSeat.Passenger is EntityPlayer ep && activeSeat.Config != null)
            {
                float mountCenter = entity.Pos.Yaw + activeSeat.Config.MountRotation.Y * GameMath.DEG2RAD;
                if (ep.BodyYawLimits != null) ep.BodyYawLimits.X = mountCenter;
                if (ep.HeadYawLimits != null) ep.HeadYawLimits.X = mountCenter;
            }
            // Keep EntityBehaviorGait from overriding flight velocity or engaging creative-mode AirDragFlying brake!
            if (entity is EntityAgent ag)
            {
                ag.Controls.IsFlying = true;
                ag.Controls.Gliding = true;
                ag.Controls.WalkVector.Set(0.0, 0.0, 0.0);
                ag.Controls.FlyVector.Set(0.0, 0.0, 0.0);
            }
        }

        void SyncTelemetry(float effort, string state, double rho, double trim, float tetherStrain = 0f)
        {
            effort = GameMath.Clamp(effort, 0f, 1f);
            if (Math.Abs(effort - lastSyncedEffort) >= 0.06f)
            {
                lastSyncedEffort = effort;
                entity.WatchedAttributes.SetFloat(AttrFlightEffort, effort);
            }
            if (!string.Equals(state, lastSyncedState, StringComparison.Ordinal))
            {
                lastSyncedState = state;
                entity.WatchedAttributes.SetString(AttrFlightState, state);
            }
            float fRho = (float)Math.Round(rho, 3);
            if (Math.Abs(fRho - lastSyncedRho) >= 0.02f)
            {
                lastSyncedRho = fRho;
                entity.WatchedAttributes.SetFloat(AttrAirDensity, fRho);
            }
            float fTrim = (float)Math.Round(trim, 3);
            if (Math.Abs(fTrim - lastSyncedTrim) >= 0.02f)
            {
                lastSyncedTrim = fTrim;
                entity.WatchedAttributes.SetFloat(AttrBuoyancyTrim, fTrim);
            }
            float fStrain = GameMath.Clamp(tetherStrain, 0f, 1f);
            if (Math.Abs(fStrain - lastSyncedTetherStrain) >= 0.04f || (fStrain == 0f && lastSyncedTetherStrain > 0f))
            {
                lastSyncedTetherStrain = fStrain;
                entity.WatchedAttributes.SetFloat(AttrTetherStrain, fStrain);
            }
            if (Math.Abs(LiveSpeedBps - lastSyncedSpeed) >= 0.25f)
            {
                lastSyncedSpeed = LiveSpeedBps;
                entity.WatchedAttributes.SetFloat(EntityBehaviorAetherLocomotion.AttrPhysSpeed, LiveSpeedBps);
            }
            if (Math.Abs(LiveFwdAccel - lastSyncedFwdAccel) >= 0.35f)
            {
                lastSyncedFwdAccel = LiveFwdAccel;
                entity.WatchedAttributes.SetFloat(EntityBehaviorAetherLocomotion.AttrPhysFwdAccel, LiveFwdAccel);
            }
            if (Math.Abs(LiveLatAccel - lastSyncedLatAccel) >= 0.35f)
            {
                lastSyncedLatAccel = LiveLatAccel;
                entity.WatchedAttributes.SetFloat(EntityBehaviorAetherLocomotion.AttrPhysLatAccel, LiveLatAccel);
            }
            if (Math.Abs(LiveYawVelDeg - lastSyncedYawVel) >= 4.0f)
            {
                lastSyncedYawVel = LiveYawVelDeg;
                entity.WatchedAttributes.SetFloat(EntityBehaviorAetherLocomotion.AttrPhysYawVel, LiveYawVelDeg);
            }
            if (Math.Abs(LiveSlipDeg - lastSyncedSlip) >= 2.5f)
            {
                lastSyncedSlip = LiveSlipDeg;
                entity.WatchedAttributes.SetFloat(EntityBehaviorAetherLocomotion.AttrPhysSlipDeg, LiveSlipDeg);
            }
            if (LiveAirbraking != lastSyncedAirbraking)
            {
                lastSyncedAirbraking = LiveAirbraking;
                entity.WatchedAttributes.SetBool(AttrAirbraking, LiveAirbraking);
            }
        }

        /// <summary>
        /// A dead flyer falls. The game knows no gravity for animals of the air, so it kept its last motion for good. Its weight
        /// pulls it down, and its limp wings slow it: a tenth of their area stands in the stream.
        /// </summary>
        void Falls(double dt)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            if (entity is EntityAgent agent) agent.Controls.IsFlying = agent.Controls.Gliding = false;
            double scale = Math.Max(0.5, entity.WatchedAttributes.GetFloat("aetherScale", 1f)), mass = AetherAtmosphere.ComputeBiologicalMassKg(entity);
            double air = Math.Max(0.15, cachedAirDensity) * 0.5 * 0.1 * aero.BaseAreaM2 * Math.Pow(scale, 1.95) / Math.Max(0.1, mass);
            var motion = entity.Pos.Motion;
            motion.Scale((float)(1 / (1 + air * motion.Length() * 60 * dt)));
            motion.Y -= AetherAtmosphere.Gravity * (entity.FeetInLiquid ? 0.33 : 1) * dt / 60;
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive) { Falls(Math.Min(dt, 0.1f)); return; }
            if (dt <= 0f || AetherkinSystem.Rests(entity.Api)) return;

            float stepDt = Math.Min(dt, 0.1f);
            var agent = entity as EntityAgent;
            var activeSeat = AetherSeat.Steered(entity);

            bobPhase += stepDt * 1.65f;

            // Suppress VS's duplicate built-in gravity (EnumHabitat.Air) AND disable creative AirDragFlying brake (Gliding=true)
            // so our exact 9.81 m/s^2 Atlas-parity aerodynamic integrator owns all 3 velocity axes on both controlling client & server!
            if (agent != null)
            {
                agent.Controls.IsFlying = true;
                agent.Controls.Gliding = true;
                agent.Controls.WalkVector.Set(0.0, 0.0, 0.0);
                agent.Controls.FlyVector.Set(0.0, 0.0, 0.0);
            }

            bool isLocalClientMount = capi != null && activeSeat?.Passenger != null &&
                capi.World?.Player?.Entity != null &&
                activeSeat.Passenger.EntityId == capi.World.Player.Entity.EntityId;

            // Remote / unmounted client observer: mirror server-synced physics telemetry cleanly
            if (entity.Api.Side == EnumAppSide.Client && !isLocalClientMount)
            {
                clientFlightInit = false;
                clientFlyingClip = false;
                float obsSpeed = (float)Math.Sqrt(entity.Pos.Motion.X * entity.Pos.Motion.X + entity.Pos.Motion.Z * entity.Pos.Motion.Z) * 60f;
                float syncedSpeed = entity.WatchedAttributes.GetFloat(EntityBehaviorAetherLocomotion.AttrPhysSpeed, obsSpeed);
                float curAirspeed = Math.Max(obsSpeed, syncedSpeed);
                clientSmoothedAirspeed += (curAirspeed - clientSmoothedAirspeed) * Math.Min(1f, stepDt * 6.5f);

                LiveSpeedBps = clientSmoothedAirspeed;
                LiveFwdAccel = entity.WatchedAttributes.GetFloat(EntityBehaviorAetherLocomotion.AttrPhysFwdAccel, 0f);
                LiveLatAccel = entity.WatchedAttributes.GetFloat(EntityBehaviorAetherLocomotion.AttrPhysLatAccel, 0f);
                LiveYawVelDeg = entity.WatchedAttributes.GetFloat(EntityBehaviorAetherLocomotion.AttrPhysYawVel, 0f);
                LiveSlipDeg = entity.WatchedAttributes.GetFloat(EntityBehaviorAetherLocomotion.AttrPhysSlipDeg, 0f);
                LiveAirbraking = entity.WatchedAttributes.GetBool(AttrAirbraking, false);
                return;
            }

            if (activeSeat == null)
            {
                hasPrevObsYaw = false;
            }

            // On Server: if a live controlling client is streaming authoritative MountPosition UDP packets
            // (entity.Attributes["tick"] actively advancing), observe client-synced kinematics without fighting UDP Pos/Yaw!
            if (entity.Api.Side == EnumAppSide.Server && activeSeat?.Passenger != null)
            {
                flightFloor = double.NaN; floorAge = 1f; // the rider decides; when it flies alone again it looks anew
                range.Settle(); landing.Reset(); lastLandingActivityMask = -1;
                // The engine stops every clip of a creature that is mounted, and its gait starts none until it moves
                if (entity.AnimManager?.IsAnimationActive("fly", "hover") == false) entity.AnimManager.StartAnimation("hover");
                double nowSec = (entity.World?.ElapsedMilliseconds ?? 0L) / 1000.0;
                int udpTick = entity.Attributes?.GetInt("tick", 0) ?? 0;
                if (lastRemoteUdpTick != int.MinValue && udpTick != lastRemoteUdpTick)
                {
                    lastRemoteUdpAdvanceSec = nowSec;
                }
                lastRemoteUdpTick = udpTick;
                if ((nowSec - lastRemoteUdpAdvanceSec) <= 0.45)
                {
                    double obsVx = double.IsFinite(entity.Pos.Motion.X) ? entity.Pos.Motion.X * VsTickRate : 0.0;
                    double obsVz = double.IsFinite(entity.Pos.Motion.Z) ? entity.Pos.Motion.Z * VsTickRate : 0.0;
                    double obsSpd = Math.Sqrt(obsVx * obsVx + obsVz * obsVz);
                    double yawC = WrapAngle(entity.Pos.Yaw);
                    if (!hasPrevObsYaw)
                    {
                        prevObsYaw = yawC;
                        hasPrevObsYaw = true;
                        yawVelRad = 0.0;
                    }
                    else
                    {
                        double dyaw = WrapAngle(yawC - prevObsYaw);
                        double obsYawVel = GameMath.Clamp(dyaw / Math.Max(0.015, stepDt), -3.2, 3.2);
                        yawVelRad += (obsYawVel - yawVelRad) * Math.Min(1.0, stepDt * 8.0);
                        prevObsYaw = yawC;
                    }
                    double fX = Math.Sin(yawC), fZ = Math.Cos(yawC);
                    double lX = Math.Cos(yawC), lZ = -Math.Sin(yawC);
                    double vF = obsVx * fX + obsVz * fZ;
                    double vL = obsVx * lX + obsVz * lZ;
                    bool srvBrake = activeSeat.Controls.Backward && vF > 1.2;
                    double obsFwdAcc = GameMath.Clamp((vF - prevFwdSpeedBps) / Math.Max(0.015, stepDt), -18.0, 18.0);
                    double obsLatAcc = GameMath.Clamp(vF * yawVelRad, -18.0, 18.0);
                    prevFwdSpeedBps = vF;
                    LiveSpeedBps = (float)obsSpd;
                    LiveFwdAccel = (float)obsFwdAcc;
                    LiveLatAccel = (float)obsLatAcc;
                    LiveYawVelDeg = (float)(yawVelRad * (180.0 / Math.PI));
                    LiveSlipDeg = obsSpd > 0.6 ? (float)GameMath.Clamp(Math.Atan2(vL, Math.Abs(vF) + 0.35) * (180.0 / Math.PI), -75.0, 75.0) : 0f;
                    LiveAirbraking = srvBrake;
                    if ((atmoSampleAccum += stepDt) >= 0.25f)
                    {
                        atmoSampleAccum = 0f;
                        AetherAtmosphere.SampleAt(entity.World, entity.Pos.XYZ, out cachedOutsideC, out cachedAirDensity, out cachedWind, out cachedRidgeUpdraft, entity.Pos.Dimension, entity.EntityId);
                    }
                    AetherAtlasBridge.SyncBiologicalMass(entity);
                    AetherAtlasBridge.TryReadExternalTetherForce(entity, out _, out float srvTetherStrain, out _, out _);
                    string srvState = aero.Mode == AetherFlightMode.BarometricSerpentine ? "swimming" : (obsSpd > 3.0 ? "gliding" : "flapping");
                    float srvEff = GameMath.Clamp(Math.Max((float)(obsSpd / Math.Max(4.0, aero.CruiseAirspeed) * 0.65), srvTetherStrain), 0.15f, 1.0f);
                    double srvTrim = aero.Mode == AetherFlightMode.BarometricSerpentine ? aero.SeaLevelBuoyancy : 0.0;
                    SyncTelemetry(srvEff, srvState, cachedAirDensity, srvTrim, srvTetherStrain);
                    return;
                }
            }

            // Check external harpoon/rope tether forces (shipped Atlas Core #81 `atlasTetherFx/Fy/Fz/N` or Fang & Forge)
            bool hasExternalTether = AetherAtlasBridge.TryReadExternalTetherForce(entity, out Vec3d tetherForceN, out float tetherStrain, out Vec3d tetherAnchor, out bool tetherAppliedByAtlas);
            if (tetherRoarCooldown > 0f) tetherRoarCooldown -= stepDt;

            // Classic passive rope hanging (no dynamic tether force): yield cleanly to Atlas Core RopeYard
            if (AetherAtlasBridge.IsOnAtlasRope(entity) && !hasExternalTether)
            {
                if (entity.Api.Side == EnumAppSide.Server)
                {
                    landing.Rises(); lastLandingActivityMask = -1;
                    SyncTelemetry(0.15f, "tethered", cachedAirDensity, 0.0, 0.25f);
                }
                return;
            }

            // 1. Sample exact Atlas Core parity atmosphere (throttled ~4 Hz + shared ship atmosphere when aboard!)
            // Exclude own entityId from localized weather sampling so a dragon never rides a perpetual-motion self-updraft!
            if ((atmoSampleAccum += stepDt) >= 0.25f)
            {
                atmoSampleAccum = 0f;
                AetherAtmosphere.SampleAt(entity.World, landing.WindAt, out cachedOutsideC, out cachedAirDensity, out cachedWind, out cachedRidgeUpdraft, entity.Pos.Dimension, entity.EntityId, windOfOthers);
                if (AetherAtlasBridge.TryGetAboardShip(entity, out _, out double shipRho, out var shipWind))
                {
                    if (!double.IsNaN(shipRho)) cachedAirDensity = shipRho;
                    if (shipWind != null) { cachedWind = shipWind; windOfOthers.Set(0, 0, 0); }
                }
            }

            // 2. Compute true biological mass, rider armor payload, scale-adjusted wing/fin area, and combat damage state
            var growth = entity.GetBehavior<EntityBehaviorAetherGrowth>();
            var ecology = entity.GetBehavior<EntityBehaviorAetherEcology>();
            float scale = Math.Max(0.6f, growth?.CurrentScale ?? 1.0f);
            double dryMassKg = entity.Api.Side == EnumAppSide.Server
                ? AetherAtlasBridge.SyncBiologicalMass(entity)
                : AetherAtmosphere.ComputeBiologicalMassKg(entity);
            double riderMassKg = activeSeat?.Passenger != null ? AetherAtmosphere.EstimateRiderPayloadKg(activeSeat.Passenger) : 0.0;
            double totalMassKg = Math.Max(4.0, dryMassKg + riderMassKg);

            double nowHours = entity.World.Calendar?.TotalHours ?? 0.0;
            double maxPlausible = Math.Max(0.5, (30.0 * Math.Max(1.0, entity.World.Calendar?.SpeedOfTime ?? 60.0)) / 3600.0);
            double groundedUntil = entity.WatchedAttributes.GetDouble("fangforgeGroundedUntil", 0.0);
            double bladderVentedUntil = entity.WatchedAttributes.GetDouble("fangforgeBladderVentedUntil", 0.0);
            bool combatGrounded = groundedUntil > nowHours && groundedUntil <= nowHours + maxPlausible;
            bool bladderRuptured = (bladderVentedUntil > nowHours && bladderVentedUntil <= nowHours + maxPlausible) || combatGrounded;
            bool wingsShredded = entity.WatchedAttributes.GetBool("fangforgeWingsShredded", false);

            // Whoever holds out food. It looks round once in a tick, however often that is asked
            EntityPlayer feeder = null; bool looked = false;
            EntityPlayer Feeder() { if (!looked) { looked = true; feeder = range.Host(stepDt, ecology); } return feeder; }

            // On the ground: too much wind for it, or it rests
            var provokedTarget = activeSeat?.Passenger == null ? AetherElementalAttacks.GetActiveProvokedTarget(entity) : null;
            bool lands = entity.Api.Side == EnumAppSide.Server && activeSeat?.Passenger == null;
            if (lands)
            {
                // Whoever follows its owner does not lie down for the night, and nobody rests while somebody holds out food
                var leader = ecology is { IsFollowing: true } ? ecology.Owner : null;
                if (leader != null && (leader.Pos.Dimension != entity.Pos.Dimension || entity.Pos.DistanceTo(leader.Pos) >= 64.0)) leader = null;
                bool rests = AetherkinConfig.Current.EnableFlyerSleep && leader == null && ecology != null && ecology.TryGetActiveDirective(out string told, out _) && told == "roost" && ecology.FromHome < 20.0 && Feeder() == null;
                // The storm a dragon makes is no reason for the others round it to stay on the ground
                double blows = Math.Sqrt(Math.Pow(cachedWind.X - windOfOthers.X, 2) + Math.Pow(cachedWind.Z - windOfOthers.Z, 2));
                bool lay = landing.Lies;
                if (landing.Decide(stepDt, blows, aero.CruiseAirspeed * 1.4, rests, provokedTarget != null || hasExternalTether, bladderRuptured || wingsShredded, leader, rests ? ecology.Home : null))
                {
                    // Up with a jump. Then the wings carry it
                    entity.Pos.Motion.Y = 3.0 / VsTickRate;
                    flightFloor = double.NaN; floorAge = 1f;
                }
                int landingMask = (landing.SitsOut ? 1 : 0) | (landing.Flees ? 2 : 0) | (landing.Comes ? 4 : 0) | (landing.Lies ? 8 : 0);
                if (landingMask != lastLandingActivityMask)
                {
                    lastLandingActivityMask = landingMask;
                    ecology?.NotifyLandingState(landing.SitsOut, landing.Flees, landing.Comes, landing.Lies);
                }
                if (landing.Lies)
                {
                    if (!lay && ecology is { IsBonded: true }) AetherSeat.LiesDown(entity, entity.World.PlayerByUid(ecology.OwnerUid)?.Entity);
                    landing.Hold(stepDt, cachedWind, totalMassKg, 1.0 - 0.56 * aero.SeaLevelBuoyancy, Math.Max(0.15, cachedAirDensity), Math.Max(0.5, aero.BaseAreaM2 * Math.Pow(scale, 1.95)));
                    yawVelRad = prevFwdSpeedBps = prevFwdAccel = prevLatAccel = 0.0;
                    LiveSpeedBps = (float)(Math.Sqrt(entity.Pos.Motion.X * entity.Pos.Motion.X + entity.Pos.Motion.Z * entity.Pos.Motion.Z) * VsTickRate);
                    LiveFwdAccel = LiveLatAccel = LiveYawVelDeg = LiveSlipDeg = LiveJerk = 0f; LiveAirbraking = false;
                    SyncTelemetry(0f, "grounded", cachedAirDensity, 0.0);
                    return;
                }
            }
            double landVx = 0.0, landVz = 0.0, landSinks = double.NaN;

            // 3. Determine pilot/AI desired heading, thrust effort, and climb/dive demand
            double desiredFwd = 0.0;
            double desiredStrafe = 0.0;
            double desiredVertVel = 0.0; // blocks/s
            bool sprintBoost = false;
            bool deliberateVent = false;
            bool airbraking = false;
            bool hasSteeringGoal = false;
            double desiredYawGoal = entity.Pos.Yaw;

            double vx0 = entity.Pos.Motion.X * VsTickRate;
            double vz0 = entity.Pos.Motion.Z * VsTickRate;
            if (isLocalClientMount)
            {
                if (!clientFlightInit)
                {
                    clientPhysVx = double.IsFinite(vx0) ? vx0 : 0.0;
                    clientPhysVy = double.IsFinite(entity.Pos.Motion.Y) ? entity.Pos.Motion.Y * VsTickRate : 0.0;
                    clientPhysVz = double.IsFinite(vz0) ? vz0 : 0.0;
                    clientFlightInit = true;
                }
                else
                {
                    if (entity.CollidedHorizontally) { clientPhysVx *= 0.35; clientPhysVz *= 0.35; }
                    if (entity.CollidedVertically) clientPhysVy *= 0.25;
                }
                vx0 = clientPhysVx;
                vz0 = clientPhysVz;
            }
            double curHorizSpd0 = Math.Sqrt(vx0 * vx0 + vz0 * vz0);

            // How fast it has to fly for the wings to carry it. A sky dragon floats and needs no speed
            double massInertiaFactor = Math.Pow(Math.Max(12.0, totalMassKg) / 140.0, 0.28);
            double carriedAbove = aero.Mode == AetherFlightMode.AerodynamicWing
                ? Math.Sqrt(2.0 * totalMassKg * AetherAtmosphere.Gravity / Math.Max(0.1, Math.Max(0.15, cachedAirDensity) * Math.Max(0.5, aero.BaseAreaM2 * Math.Pow(scale, 1.95)) * aero.MaxLiftCoeff))
                : 0.0;
            double wildSpeed = 0.0, wildSlowest = 0.0;

            if (activeSeat?.Passenger != null)
            {
                EntityControls ctrl = activeSeat.Controls;
                double riderYaw = activeSeat.Passenger.Pos.Yaw;
                desiredFwd = (ctrl.Forward ? 1.0 : 0.0) - (ctrl.Backward ? 1.0 : 0.0);
                desiredStrafe = (ctrl.Left ? 1.0 : 0.0) - (ctrl.Right ? 1.0 : 0.0);
                sprintBoost = ctrl.Sprint;

                // AK-SPEC-23: Never teleport entity.Pos.Yaw! Steer smoothly toward rider's look yaw with mass-scaled rotational inertia!
                if (Math.Abs(desiredFwd) > 0.01 || Math.Abs(desiredStrafe) > 0.01 || curHorizSpd0 > 1.2)
                {
                    desiredYawGoal = riderYaw;
                    hasSteeringGoal = true;
                }

                double maxClimb = Math.Max(3.5, ascendSpeed * VsTickRate * 0.72);
                double maxDive = Math.Max(4.0, descendSpeed * VsTickRate * 0.85);
                // Note: In Vintage Story, Left Ctrl is bound to BOTH Sprint AND CtrlKey!
                // Never treat holding Sprint while flying forward as a dive command — only descend on CtrlKey while
                // hovering (!Forward) or explicit Down, and allow gentle mouse-pitch climb/dive outside a +/-13 deg deadzone!
                bool descendCmd = ctrl.Down || (ctrl.CtrlKey && !ctrl.Forward);
                if (ctrl.Jump || ctrl.Up)
                {
                    desiredVertVel = maxClimb;
                }
                else if (descendCmd)
                {
                    desiredVertVel = -maxDive;
                    deliberateVent = true;
                }
                else if (ctrl.Forward && activeSeat.Passenger != null)
                {
                    double lookUpSin = Math.Sin(activeSeat.Passenger.Pos.Pitch); // VS Pitch=PI is level, <PI up (+), >PI down (-)
                    if (Math.Abs(lookUpSin) > 0.23)
                    {
                        double pitchFactor = GameMath.Clamp((Math.Abs(lookUpSin) - 0.23) / 0.55, 0.0, 1.0);
                        desiredVertVel = lookUpSin > 0.0 ? (maxClimb * 0.85 * pitchFactor) : (-maxDive * 0.85 * pitchFactor);
                        deliberateVent = desiredVertVel < -2.2;
                    }
                    else
                    {
                        desiredVertVel = Math.Sin(bobPhase) * 0.22;
                    }
                }
                else
                {
                    desiredVertVel = Math.Sin(bobPhase) * 0.25;
                }
            }
            else
            {
                // Wild / autonomous steering produces desired heading & altitude target — physics still executes the forces!
                if ((floorAge += stepDt) >= 0.25f)
                {
                    // Up at once for what is ahead, down slowly, so gaps between tree tops do not pull it down
                    if (Math.Abs(entity.Pos.X - floorX) + Math.Abs(entity.Pos.Z - floorZ) > 24) flightFloor = double.NaN; // teleported
                    floorX = entity.Pos.X; floorZ = entity.Pos.Z;
                    // It looks where it flies, and also where it is about to fly when it has just begun to move
                    double faster = Math.Max(0.0, 0.65 * aero.CruiseAirspeed - curHorizSpd0);
                    double floor = AetherGround.FlightFloor(entity, vx0 + Math.Sin(entity.Pos.Yaw) * faster, vz0 + Math.Cos(entity.Pos.Yaw) * faster);
                    if (double.IsNaN(floor)) floor = double.IsNaN(flightFloor) ? entity.Pos.Y - hoverClearance : flightFloor;
                    flightFloor = double.IsNaN(flightFloor) ? floor : Math.Max(floor, flightFloor - 1.5 * floorAge);
                    floorAge = 0f;
                }
                double groundY = flightFloor - 1.0;
                float effClearance = hoverClearance + Math.Min(10f, (scale - 1f) * 2.2f);

                double desiredYaw;
                double desiredY = groundY + 1.5 + effClearance + Math.Sin(bobPhase) * 0.55;
                double wildEffort = 0.65; // the share of its cruising speed
                double circle = 0.0;      // how wide it circles round something

                double sinks = double.NaN;
                if (lands && landing.Comes)
                {
                    landing.Approach(cachedWind, aero.CruiseAirspeed, out desiredYaw, out landVx, out landVz, out sinks);
                    landSinks = sinks; wildEffort = 0.0;
                }
                else if (hasExternalTether && tetherAnchor != null)
                {
                    // Harpooned wild flyers physically fight the tether line! Massive dragons surge outward to break free or drag boats!
                    double dx = entity.Pos.X - tetherAnchor.X;
                    double dz = entity.Pos.Z - tetherAnchor.Z;
                    desiredYaw = dx * dx + dz * dz > 0.25 ? Math.Atan2(dx, dz) : entity.Pos.Yaw;
                    desiredY = Math.Max(groundY + 5.0, tetherAnchor.Y + 6.5 + Math.Sin(bobPhase * 2.2) * 1.4);
                    wildEffort = 1.0;
                    if (tetherRoarCooldown <= 0f)
                    {
                        tetherRoarCooldown = 4.2f;
                        AetherVocalizer.EmitCall(entity, AetherVocalMood.Angry, allowFamilyResponse: true, minCooldownSec: 2.5);
                    }
                }
                else if (provokedTarget != null)
                {
                    string sp = entity.Code?.Path ?? "";
                    bool isApexFlyer = sp is "sovereignwyrm" or "aurelung" or "prismwyvern" or "glacierstrigid" or "borealdragon" or "siroccodrake" or "tempestleviathan" or "pyroclastwyvern" or "canopystag";
                    if (isApexFlyer)
                    {
                        double combatOrbit = Math.Max(6.5, 4.5 + scale * 1.4);
                        desiredYaw = entity is EntityAetherBase { AboutToBreathe: true }
                            ? Math.Atan2(provokedTarget.Pos.X - entity.Pos.X, provokedTarget.Pos.Z - entity.Pos.Z)
                            : ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, provokedTarget.Pos.X, provokedTarget.Pos.Z, combatOrbit, turnDir);
                        circle = combatOrbit;
                        desiredY = Math.Max(groundY + 3.0, provokedTarget.Pos.Y + 3.4 + Math.Sin(bobPhase) * 0.8);
                        wildEffort = 0.95;
                    }
                    else
                    {
                        double dx = entity.Pos.X - provokedTarget.Pos.X;
                        double dz = entity.Pos.Z - provokedTarget.Pos.Z;
                        desiredYaw = Math.Atan2(dx, dz);
                        desiredY = Math.Max(desiredY, provokedTarget.Pos.Y + 9.0);
                        wildEffort = 1.0;
                    }
                }
                else if (ecology != null && !(!ecology.IsBonded && ecology.TryGetActiveDirective(out string flees, out _) && flees == "avoid_village") && Feeder() is { } host)
                {
                    // Somebody holds out its food: it comes down, slows down and stays in front of them within reach
                    double dx = host.Pos.X - entity.Pos.X, dz = host.Pos.Z - entity.Pos.Z, far = Math.Sqrt(dx * dx + dz * dz);
                    double left = far - 1.4 - (entity.SelectionBox?.XSize ?? 1f) * 0.5;
                    desiredYaw = far > 0.3 ? Math.Atan2(dx, dz) : entity.Pos.Yaw;
                    desiredY = Math.Max(flightFloor + 0.15, host.Pos.Y + 0.4 + Math.Max(0.0, left - 3.0) * 0.4) + Math.Sin(bobPhase) * 0.08;
                    double turned = Math.Cos(WrapAngle(desiredYaw - entity.Pos.Yaw)); // it does not rush off while it turns round
                    wildEffort = GameMath.Clamp(left * 0.8 * GameMath.Clamp(turned, 0.2, 1.0) / aero.CruiseAirspeed, 0.0, 0.75);
                    if (far < 0.3 + (entity.SelectionBox?.XSize ?? 1f) * 0.5 && entity.Pos.Y > host.Pos.Y + 1.0)
                    {
                        // Right above them it does not come down on their head: it flies on a little and turns
                        desiredYaw = entity.Pos.Yaw;
                        desiredY = Math.Max(desiredY, host.Pos.Y + 2.6);
                        wildEffort = 0.25;
                    }
                }
                else if (ecology is { IsFollowing: true, Owner: { } owner } &&
                    owner.Pos.Dimension == entity.Pos.Dimension && entity.Pos.DistanceTo(owner.Pos) < 64.0)
                {
                    circle = 8.5;
                    desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, owner.Pos.X, owner.Pos.Z, circle, turnDir);
                    desiredY = Math.Max(groundY + 3.0, owner.Pos.Y + 4.5 + Math.Sin(bobPhase) * 0.5);
                    wildEffort = 0.82;
                    range.Settle();
                }
                else if (ecology != null && ecology.TryGetActiveDirective(out string dir, out Vec3d dirTarget) && dirTarget != null && ecology.FromHome < (dir == "roost" ? 20.0 : 40.0) && !(dir == "roost" && ecology.RestsWhereItLikes))
                {
                    if (dir == "avoid_village")
                    {
                        desiredYaw = Math.Atan2(entity.Pos.X - dirTarget.X, entity.Pos.Z - dirTarget.Z);
                        desiredY = Math.Max(desiredY, dirTarget.Y + 14.0 + Math.Min(8.0, scale * 2.0));
                        wildEffort = 0.85;
                    }
                    else if (dir == "coil_peak" || dir == "patrol_perimeter")
                    {
                        double orbitR = dir == "coil_peak" ? Math.Max(18.0, 12.0 + scale * 3.4) : 24.0;
                        desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, dirTarget.X, dirTarget.Z, orbitR, turnDir);
                        circle = orbitR;
                        double helixWave = Math.Sin(bobPhase * 0.35) * (dir == "coil_peak" ? 4.2 : 1.8);
                        desiredY = Math.Max(groundY + 5.0, dirTarget.Y + Math.Min(14.0, effClearance * 0.65) + helixWave);
                        wildEffort = 0.78;
                    }
                    else if (dir == "roost")
                    {
                        desiredYaw = entity.Pos.Yaw + turnDir * 0.06 * stepDt;
                        desiredY = Math.Max(groundY + 2.5, groundY + 2.8 + Math.Sin(bobPhase * 0.5) * 0.35);
                        wildEffort = 0.0; // rests on the spot
                    }
                    else
                    {
                        circle = 12.0;
                        desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, dirTarget.X, dirTarget.Z, circle, turnDir);
                        desiredY = Math.Max(groundY + 3.0, dirTarget.Y + 4.5 + Math.Sin(bobPhase) * 0.5);
                        wildEffort = 0.60;
                    }
                }
                else if (ecology is { IsBonded: false } && (ecology.IsMountainCoiler || ((growth?.IsIndeterminate ?? false) && scale >= 2.2f)))
                {
                    Vec3d peak = ecology.GetOrFindMountainPeakAnchor();
                    double orbitR = Math.Max(16.0, 11.0 + scale * 3.2);
                    desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, peak.X, peak.Z, orbitR, turnDir);
                    circle = orbitR;
                    double helixWave = Math.Sin(bobPhase * 0.30) * 5.0;
                    desiredY = Math.Max(groundY + 5.5, peak.Y + 4.5 + helixWave);
                    wildEffort = 0.78;
                }
                else
                {
                    desiredYaw = range.Heading(stepDt, curHorizSpd0, ecology?.Home);
                    if (range.Stops) wildEffort = 0.0; else desiredY += range.Rise;
                }

                // It travels fast enough for its wings to carry it, but not faster than it can follow a tight circle, and slower
                // when the ground before it rises more steeply than it climbs
                wildSpeed = aero.CruiseAirspeed * wildEffort;
                if (wildEffort >= 0.6) wildSpeed = Math.Max(wildSpeed, 1.15 * carriedAbove);
                if (circle > 0.0)
                {
                    double turns = GameMath.Clamp(1.55 / massInertiaFactor / (1.0 + 0.042 * wildSpeed), 0.52, 2.75);
                    wildSpeed = Math.Min(wildSpeed, 0.7 * turns * circle);
                }
                if (desiredY - entity.Pos.Y > 5.0) wildSpeed *= Math.Max(0.3, 5.0 / (desiredY - entity.Pos.Y));
                if (wildSpeed >= 1.1 * carriedAbove) wildSlowest = 1.1 * carriedAbove;

                desiredYawGoal = desiredYaw;
                hasSteeringGoal = true;
                desiredFwd = 1.0;
                if (landing.Seeks) desiredY = Math.Min(desiredY, Math.Max(groundY + 4.0, entity.Pos.Y)); // it looks for a place to land and does not climb away from it
                desiredVertVel = double.IsNaN(sinks) ? GameMath.Clamp((desiredY - entity.Pos.Y) * 0.65, -3.5, 4.2) : sinks;
                deliberateVent = desiredVertVel < -1.8 || landing.Comes && desiredVertVel < 0; // it floats, so also for a slow way down to the ground
            }

            // 3.5. Rotational Inertia Integrator (tau = I * alpha): heavier & larger dragons sweep gracefully instead of snapping!
            double speedTurnScale = 1.0 / (1.0 + 0.042 * curHorizSpd0);
            double maxYawRate = GameMath.Clamp((activeSeat?.Passenger != null ? 2.15 : 1.55) / massInertiaFactor * speedTurnScale, 0.52, 2.75);
            double maxYawAccel = GameMath.Clamp((activeSeat?.Passenger != null ? 8.0 : 6.2) / massInertiaFactor, 2.0, 12.5);

            if (isLocalClientMount)
            {
                // Controlling client already integrates yaw at full 60-144 FPS in OnRenderFrame (RenderOrder 1.1)!
                yawVelRad = clientYawVelRad;
            }
            else
            {
                if (hasSteeringGoal)
                {
                    double yawErr = WrapAngle(desiredYawGoal - entity.Pos.Yaw);
                    double desiredRate = GameMath.Clamp(yawErr * (activeSeat?.Passenger != null ? 3.4 : 2.8), -maxYawRate, maxYawRate);
                    double alpha = GameMath.Clamp((desiredRate - yawVelRad) * 6.8, -maxYawAccel, maxYawAccel);
                    yawVelRad = GameMath.Clamp(yawVelRad + alpha * stepDt, -maxYawRate, maxYawRate);
                }
                else
                {
                    // Smoothly arrest turn rate when hovering with no steering input
                    double alpha = GameMath.Clamp(-yawVelRad * 6.0, -maxYawAccel, maxYawAccel);
                    yawVelRad += alpha * stepDt;
                    if (Math.Abs(yawVelRad) < 0.01) yawVelRad = 0.0;
                }
                if (double.IsFinite(entity.Pos.Yaw + yawVelRad * stepDt))
                    entity.Pos.Yaw = (float)WrapAngle(entity.Pos.Yaw + yawVelRad * stepDt);
            }

            // 4. REAL FORCE INTEGRATION (blocks/sec & Newtons, exact Atlas Core Air.Density & Gravity = 9.81!)
            double vx = vx0;
            double vy = isLocalClientMount ? clientPhysVy : (entity.Pos.Motion.Y * VsTickRate);
            double vz = vz0;

            // Apparent airspeed relative to local wind (plus orographic ridge updraft!)
            double relVx = vx - cachedWind.X;
            double relVy = vy - cachedRidgeUpdraft;
            double relVz = vz - cachedWind.Z;
            double horizAirspeed = Math.Sqrt(relVx * relVx + relVz * relVz);
            double totalAirspeed = Math.Sqrt(relVx * relVx + relVy * relVy + relVz * relVz);

            double yawCur = entity.Pos.Yaw;
            double fwdX = Math.Sin(yawCur);
            double fwdZ = Math.Cos(yawCur);
            double leftX = Math.Cos(yawCur);
            double leftZ = -Math.Sin(yawCur);

            // Decompose current velocity into heading-forward & heading-lateral components (for coasting, airbraking, & keel drift!)
            double vFwdCur = vx * fwdX + vz * fwdZ;
            double vLatCur = vx * leftX + vz * leftZ;
            bool mountedCoasting = activeSeat?.Passenger != null && Math.Abs(desiredFwd) < 0.05 && Math.Abs(desiredStrafe) < 0.05;
            airbraking = activeSeat?.Passenger != null && desiredFwd < -0.1 && vFwdCur > 1.2;

            double rho = Math.Max(0.15, cachedAirDensity);
            double densityRatio = rho / AetherAtmosphere.SeaLevelRefDensity;
            double weightN = totalMassKg * AetherAtmosphere.Gravity;
            double areaEff = Math.Max(0.5, aero.BaseAreaM2 * Math.Pow(scale, 1.95));
            double horizAccelGain = GameMath.Clamp(2.15 / massInertiaFactor, 0.72, 2.45);
            double heldOut = landing.Spread(stepDt, vy, landSinks); // the share of its wings that it shows the air

            double fxN = 0.0;
            double fyN = -weightN; // Real downward gravity EVERY tick!
            double fzN = 0.0;
            double effortOut = 0.0;
            double buoyancyTrimOut = 0.0;
            string flightStateOut = "gliding";

            if (aero.Mode == AetherFlightMode.BarometricSerpentine)
            {
                // === CLASS II: WINGLESS SKY DRAGONS (Archimedes H2 Swim-Bladders + Chrysopelea Lifting-Body Aero-Swimming) ===
                double archRatio = Math.Max(0.0, (rho - HydrogenDensity) / (AetherAtmosphere.SeaLevelRefDensity - HydrogenDensity));
                // To go down it lets out as much gas as that takes and no more, so that it does not drop like a stone
                double full = dryMassKg * AetherAtmosphere.Gravity * aero.SeaLevelBuoyancy * archRatio;
                double needed = weightN + totalMassKg * GameMath.Clamp((desiredVertVel - vy) * 2.8, -10.0, 12.0);
                double ventFactor = bladderRuptured ? 0.35 : (deliberateVent ? GameMath.Clamp(needed / Math.Max(1.0, full), 0.56, 1.0) : 1.0);
                double rawBuoyancyTrim = aero.SeaLevelBuoyancy * archRatio * ventFactor;
                double buoyancyN = dryMassKg * AetherAtmosphere.Gravity * rawBuoyancyTrim;
                fyN += buoyancyN;
                buoyancyTrimOut = buoyancyN / Math.Max(1.0, weightN);

                double ribLiftN = 0.5 * rho * horizAirspeed * horizAirspeed * (areaEff * 0.42) * 0.55 * (bladderRuptured ? 0.55 : 1.0);
                ribLiftN = Math.Min(ribLiftN, weightN * (bladderRuptured ? 0.25 : 0.45));
                fyN += ribLiftN * heldOut;

                double maxWaveThrustN = dryMassKg * AetherAtmosphere.Gravity * aero.MaxThrustToWeight * densityRatio * (bladderRuptured ? 0.35 : 1.0);
                double targetSpeed = (activeSeat?.Passenger != null
                    ? (sprintBoost ? aero.CruiseAirspeed * 1.40 : aero.CruiseAirspeed) * AetherkinConfig.Current.MountSpeedMultiplier
                    : wildSpeed);

                double appliedHorizN = 0.0;
                if (mountedCoasting)
                {
                    // Natural momentum coasting: let aerodynamic drag bleed speed smoothly; gently stabilize only below 1.2 b/s!
                    if (curHorizSpd0 < 1.2 && curHorizSpd0 > 0.05)
                    {
                        fxN -= totalMassKg * vx * 0.85;
                        fzN -= totalMassKg * vz * 0.85;
                    }
                }
                else if (airbraking)
                {
                    // Active serpentine S-flare airbrake opposes forward velocity smoothly
                    double brakeAcc = GameMath.Clamp(-vFwdCur * 2.2, -9.0 / massInertiaFactor, 0.0);
                    double brakeN = totalMassKg * brakeAcc;
                    fxN += fwdX * brakeN;
                    fzN += fwdZ * brakeN;
                    appliedHorizN = Math.Abs(brakeN);
                }
                else
                {
                    double carried = activeSeat?.Passenger != null ? 0.25 : 0.0;
                    double goalVx = (fwdX * desiredFwd + leftX * desiredStrafe) * targetSpeed + cachedWind.X * carried;
                    double goalVz = (fwdZ * desiredFwd + leftZ * desiredStrafe) * targetSpeed + cachedWind.Z * carried;
                    if (activeSeat?.Passenger == null) { goalVx += landVx; goalVz += landVz; HoldCourse(ref goalVx, ref goalVz, wildSlowest, vx, vz); }
                    double reqAx = GameMath.Clamp((goalVx - vx) * horizAccelGain, -10.5 / massInertiaFactor, 10.5 / massInertiaFactor);
                    double reqAz = GameMath.Clamp((goalVz - vz) * horizAccelGain, -10.5 / massInertiaFactor, 10.5 / massInertiaFactor);
                    double reqHorizN = totalMassKg * Math.Sqrt(reqAx * reqAx + reqAz * reqAz);
                    double horizScale = reqHorizN > maxWaveThrustN && reqHorizN > 1e-4 ? (maxWaveThrustN / reqHorizN) : 1.0;
                    fxN += totalMassKg * reqAx * horizScale;
                    fzN += totalMassKg * reqAz * horizScale;
                    appliedHorizN = reqHorizN * horizScale;
                }

                // Aerodynamic keel force smoothly bends side-slip momentum into sweeping turn arcs!
                if (Math.Abs(vLatCur) > 0.15)
                {
                    double keelMag = Math.Min(totalMassKg * Math.Abs(vLatCur) * 2.2, 0.5 * rho * areaEff * 0.55 * Math.Abs(vLatCur) * (Math.Abs(vLatCur) + 2.2));
                    fxN -= leftX * Math.Sign(vLatCur) * keelMag;
                    fzN -= leftZ * Math.Sign(vLatCur) * keelMag;
                }

                double vertDemandN = totalMassKg * GameMath.Clamp((desiredVertVel - vy) * 2.8, -10.0, 12.0);
                double apparentGravityRemN = Math.Max(0.0, -fyN);
                double totalVertWaveReq = Math.Max(0.0, apparentGravityRemN + vertDemandN);
                double appliedVertWaveN = Math.Min(totalVertWaveReq, maxWaveThrustN);
                fyN += appliedVertWaveN;

                effortOut = maxWaveThrustN > 1e-3
                    ? GameMath.Clamp((appliedVertWaveN + appliedHorizN * 0.45) / maxWaveThrustN, 0.08, 1.0)
                    : 0.0;

                if (bladderRuptured || (deliberateVent && vy < -1.2))
                    flightStateOut = "venting";
                else if (landing.Grounded && horizAirspeed < 0.8)
                    flightStateOut = "grounded";
                else
                    flightStateOut = "swimming";
            }
            else
            {
                // === CLASS I: TRUE AERODYNAMIC WINGED FLYERS (Lift, Drag, Stall, Flapping Thrust, Ridge Soaring) ===
                double wingAreaEff = areaEff * (wingsShredded ? 0.45 : 1.0);
                double stallSpeed = Math.Sqrt((2.0 * weightN) / Math.Max(0.1, rho * wingAreaEff * aero.MaxLiftCoeff));

                double stallFactor = horizAirspeed >= stallSpeed
                    ? 1.0
                    : Math.Pow(horizAirspeed / Math.Max(0.5, stallSpeed), 2.0);
                double targetCl = GameMath.Clamp(0.85 + desiredVertVel * 0.14, 0.25, aero.MaxLiftCoeff);
                double neededCl = horizAirspeed > 0.5
                    ? Math.Min(aero.MaxLiftCoeff, weightN / Math.Max(1.0, 0.5 * rho * horizAirspeed * horizAirspeed * wingAreaEff))
                    : 0.0;
                double effCl = desiredVertVel >= -0.2 ? Math.Max(targetCl, neededCl) : targetCl;
                double wingLiftN = 0.5 * rho * horizAirspeed * horizAirspeed * wingAreaEff * effCl * stallFactor;
                double maxUsefulWingLift = weightN * (1.0 + GameMath.Clamp(desiredVertVel * 0.12, -0.35, 0.55));
                wingLiftN = Math.Min(wingLiftN, Math.Max(0.0, maxUsefulWingLift));

                double updraftLiftN = 0.5 * rho * cachedRidgeUpdraft * Math.Max(2.0, horizAirspeed) * wingAreaEff * 0.45;

                double energy = ecology?.Energy ?? 0.85f;
                double staminaMult = activeSeat?.Passenger != null ? GameMath.Clamp(0.45 + energy * 0.65, 0.45, 1.05) : 1.0;
                double maxFlapThrustN = dryMassKg * AetherAtmosphere.Gravity * aero.MaxThrustToWeight * densityRatio * staminaMult;
                if (densityRatio < 0.68)
                {
                    maxFlapThrustN *= GameMath.Clamp((densityRatio - 0.45) / 0.23, 0.15, 1.0);
                }
                if (wingsShredded || combatGrounded)
                {
                    wingLiftN = Math.Min(wingLiftN * 0.30, weightN * 0.22);
                    updraftLiftN *= 0.20;
                    maxFlapThrustN = Math.Min(maxFlapThrustN * 0.35, weightN * 0.40);
                }
                fyN += (wingLiftN + updraftLiftN) * heldOut;

                double targetSpeed = (activeSeat?.Passenger != null
                    ? (sprintBoost ? aero.CruiseAirspeed * 1.42 : aero.CruiseAirspeed) * AetherkinConfig.Current.MountSpeedMultiplier
                    : wildSpeed);
                if (wingsShredded || combatGrounded) targetSpeed *= 0.45;

                if (mountedCoasting)
                {
                    // Real aerodynamic glide coasting when rider lets off throttle (gently arrests only below 1.2 b/s hover!)
                    if (curHorizSpd0 < 1.2 && curHorizSpd0 > 0.05)
                    {
                        fxN -= totalMassKg * vx * 0.90;
                        fzN -= totalMassKg * vz * 0.90;
                    }
                }
                else if (airbraking)
                {
                    // Active Airbrake Flare: cupped wings + reverse-flap backstroke brake cleanly even in tailwinds!
                    double brakeAcc = GameMath.Clamp(-vFwdCur * 2.6, -11.5 / massInertiaFactor, 0.0);
                    fxN += fwdX * totalMassKg * brakeAcc;
                    fzN += fwdZ * totalMassKg * brakeAcc;
                }
                else
                {
                    double carried = activeSeat?.Passenger != null ? 0.30 : 0.0;
                    double goalVx = (fwdX * desiredFwd + leftX * desiredStrafe) * targetSpeed + cachedWind.X * carried;
                    double goalVz = (fwdZ * desiredFwd + leftZ * desiredStrafe) * targetSpeed + cachedWind.Z * carried;
                    if (activeSeat?.Passenger == null) { goalVx += landVx; goalVz += landVz; HoldCourse(ref goalVx, ref goalVz, wildSlowest, vx, vz); }
                    double reqAx = GameMath.Clamp((goalVx - vx) * horizAccelGain, -12.0 / massInertiaFactor, 12.0 / massInertiaFactor);
                    double reqAz = GameMath.Clamp((goalVz - vz) * horizAccelGain, -12.0 / massInertiaFactor, 12.0 / massInertiaFactor);
                    double reqHorizN = totalMassKg * Math.Sqrt(reqAx * reqAx + reqAz * reqAz);
                    double horizScale = reqHorizN > maxFlapThrustN * 0.85 && reqHorizN > 1e-4 ? (maxFlapThrustN * 0.85 / reqHorizN) : 1.0;
                    fxN += totalMassKg * reqAx * horizScale;
                    fzN += totalMassKg * reqAz * horizScale;
                }

                // Aerodynamic keel / dihedral restoring force curves momentum naturally through banked turns!
                if (Math.Abs(vLatCur) > 0.15)
                {
                    double keelMag = Math.Min(totalMassKg * Math.Abs(vLatCur) * 2.4, 0.5 * rho * wingAreaEff * 0.32 * Math.Abs(vLatCur) * (Math.Abs(vLatCur) + 2.5));
                    double keelX = -leftX * Math.Sign(vLatCur) * keelMag;
                    double keelZ = -leftZ * Math.Sign(vLatCur) * keelMag;
                    // Never let ground-frame sideslip keel brake a turning wild flyer's airspeed down into a stall!
                    if (activeSeat?.Passenger == null && wildSlowest > 0.0 && horizAirspeed > 0.5 && horizAirspeed < stallSpeed * 1.35)
                    {
                        double airDot = (keelX * relVx + keelZ * relVz) / horizAirspeed;
                        if (airDot < 0.0)
                        {
                            keelX -= airDot * (relVx / horizAirspeed);
                            keelZ -= airDot * (relVz / horizAirspeed);
                        }
                    }
                    fxN += keelX;
                    fzN += keelZ;
                }

                double vertDemandN = totalMassKg * GameMath.Clamp((desiredVertVel - vy) * 3.0, -11.0, 13.0);
                double deficitN = Math.Max(0.0, (-fyN) + vertDemandN);
                double appliedFlapVertN = Math.Min(deficitN, maxFlapThrustN);
                fyN += appliedFlapVertN;

                effortOut = maxFlapThrustN > 1e-3
                    ? GameMath.Clamp(appliedFlapVertN / maxFlapThrustN, 0.0, 1.0)
                    : 1.0;

                // It stalls when neither the air nor its wing beats can hold it. Letting itself down slowly is not a stall
                bool stalling = !landing.Grounded && (wingsShredded || combatGrounded || (horizAirspeed < stallSpeed * 0.85 && fyN < -weightN * 0.15 && deficitN > maxFlapThrustN));
                if (stalling)
                {
                    flightStateOut = "stalling";
                    fxN += fwdX * weightN * 0.18;
                    fzN += fwdZ * weightN * 0.18;
                }
                else if (landing.Grounded && horizAirspeed < 0.8)
                {
                    flightStateOut = "grounded";
                }
                else if (landing.Folds)
                {
                    flightStateOut = "diving";
                }
                else if (effortOut < 0.28 && horizAirspeed >= stallSpeed * 0.90)
                {
                    flightStateOut = "gliding";
                }
                else
                {
                    flightStateOut = "flapping";
                }
            }

            // 5. Quadratic aerodynamic drag opposing relative airflow (exact Atlas Core q = 0.5 * rho * v^2 * C_D * S!)
            if (totalAirspeed > 0.05)
            {
                // Only widen wing area into a 2.4x flare parachute when moving INTO the air (headwind/calm),
                // never opening a downwind spinnaker sail when flying in a strong storm tailwind!
                bool airbrakeOpposesMotion = airbraking && (vx * relVx + vz * relVz) > 0.0;
                double dragArea = (wingsShredded || combatGrounded) ? areaEff * 0.42 : (airbrakeOpposesMotion ? areaEff * 2.4 : areaEff * heldOut);
                double inducedDragCoeff = aero.AspectRatio > 0.5 ? (0.35 / (Math.PI * 0.85 * aero.AspectRatio)) : 0.02;
                double cd = aero.DragCoeff + inducedDragCoeff;
                double dragMag = 0.5 * rho * totalAirspeed * (totalAirspeed + 0.5) * dragArea * cd;
                double maxDrag = totalMassKg * totalAirspeed / Math.Max(0.02, stepDt) * 0.45;
                if (dragMag > maxDrag) dragMag = maxDrag;
                fxN -= dragMag * (relVx / totalAirspeed);
                double vertDragN = -dragMag * (relVy / totalAirspeed);
                if ((wingsShredded || combatGrounded) && vertDragN > 0.0) vertDragN *= 0.25;
                fyN += vertDragN;
                fzN -= dragMag * (relVz / totalAirspeed);
            }

            // 5.5. External Harpoon / Rope Tether Force (Newton's 3rd-Law coupling with Atlas Core ships & Fang & Forge winches!)
            if (hasExternalTether && tetherForceN != null)
            {
                if (!tetherAppliedByAtlas)
                {
                    double maxTetherAccel = 22.0;
                    double maxTetherForceN = totalMassKg * maxTetherAccel;
                    double mag = tetherForceN.Length();
                    if (mag > 1e-3 && double.IsFinite(mag))
                    {
                        double scaleF = mag > maxTetherForceN ? (maxTetherForceN / mag) : 1.0;
                        fxN += tetherForceN.X * scaleF;
                        fyN += tetherForceN.Y * scaleF;
                        fzN += tetherForceN.Z * scaleF;
                    }
                }
                effortOut = Math.Max(effortOut, Math.Clamp(tetherStrain, 0.35, 1.0));
            }

            // 6. Integrate real acceleration a = F / m into VS Motion
            double axMps2 = fxN / totalMassKg;
            double ayMps2 = fyN / totalMassKg;
            double azMps2 = fzN / totalMassKg;
            vx += axMps2 * stepDt;
            vy += ayMps2 * stepDt;
            vz += azMps2 * stepDt;

            double maxHoriz = Math.Max(14.0, aero.CruiseAirspeed * 1.95);
            double curHoriz = Math.Sqrt(vx * vx + vz * vz);
            if (curHoriz > maxHoriz)
            {
                vx *= maxHoriz / curHoriz;
                vz *= maxHoriz / curHoriz;
                curHoriz = maxHoriz;
            }
            vy = GameMath.Clamp(vy, -18.0, 12.0);
            if (entity.OnGround && vy < 0.0) vy = 0.0;

            if (isLocalClientMount)
            {
                clientPhysVx = double.IsFinite(vx) ? vx : 0.0;
                clientPhysVy = double.IsFinite(vy) ? vy : 0.0;
                clientPhysVz = double.IsFinite(vz) ? vz : 0.0;
            }
            if (double.IsFinite(vx)) entity.Pos.Motion.X = vx / VsTickRate;
            if (double.IsFinite(vy)) entity.Pos.Motion.Y = vy / VsTickRate;
            landing.Sinks = entity.Pos.Motion.Y < 0.0;
            if (double.IsFinite(vz)) entity.Pos.Motion.Z = vz / VsTickRate;

            // Update live kinematics telemetry for procedural rig (acceleration, centripetal G, jerk, aerodynamic slip)
            double newFwd = vx * fwdX + vz * fwdZ;
            double newLat = vx * leftX + vz * leftZ;
            double fwdAccOut = GameMath.Clamp((newFwd - prevFwdSpeedBps) / Math.Max(0.015, stepDt), -18.0, 18.0);
            double latAccOut = GameMath.Clamp(axMps2 * leftX + azMps2 * leftZ + newFwd * yawVelRad, -18.0, 18.0);
            double invDt = 1.0 / Math.Max(0.015, stepDt);
            double jerkOut = GameMath.Clamp(Math.Sqrt(Math.Pow((fwdAccOut - prevFwdAccel) * invDt, 2) + Math.Pow((latAccOut - prevLatAccel) * invDt, 2)), 0.0, 60.0);
            double slipDegOut = curHoriz > 0.6 ? Math.Atan2(newLat, Math.Abs(newFwd) + 0.35) * (180.0 / Math.PI) : 0.0;

            prevFwdSpeedBps = newFwd;
            prevFwdAccel = fwdAccOut;
            prevLatAccel = latAccOut;

            LiveSpeedBps = (float)curHoriz;
            LiveFwdAccel = (float)fwdAccOut;
            LiveLatAccel = (float)latAccOut;
            LiveYawVelDeg = (float)(yawVelRad * (180.0 / Math.PI));
            LiveJerk = (float)jerkOut;
            LiveSlipDeg = (float)GameMath.Clamp(slipDegOut, -75.0, 75.0);
            LiveAirbraking = airbraking;

            if (isLocalClientMount)
            {
                clientSmoothedAirspeed += (LiveSpeedBps - clientSmoothedAirspeed) * Math.Min(1f, stepDt * 6.5f);
                EntityControls ctrl = activeSeat.Controls;
                bool throttling = ctrl.Forward || ctrl.Jump || ctrl.Up || ctrl.Sprint;
                if (!clientFlyingClip && (clientSmoothedAirspeed > 3.0f || (throttling && effortOut > 0.40)))
                    clientFlyingClip = true;
                else if (clientFlyingClip && clientSmoothedAirspeed < 1.55f && !throttling)
                    clientFlyingClip = false;

                string anim = clientFlyingClip ? "fly" : "hover";
                if (entity.AnimManager != null && !entity.AnimManager.IsAnimationActive(anim))
                {
                    entity.AnimManager.StopAnimation(clientFlyingClip ? "hover" : "fly");
                    entity.AnimManager.StartAnimation(anim);
                }
            }
            else
            {
                SyncTelemetry((float)effortOut, flightStateOut, rho, buoyancyTrimOut, hasExternalTether ? tetherStrain : 0f);
                if (activeSeat?.Passenger == null) PlayWildClip(horizAirspeed, carriedAbove > 0.0 ? carriedAbove : aero.CruiseAirspeed * 0.35);
            }
        }

        /// <summary>A flyer nobody rides also flies with its flying clip, not only with the hovering one.</summary>
        void PlayWildClip(double airspeed, double carriedAbove)
        {
            var anims = entity.AnimManager;
            if (anims == null) return;
            bool flying = anims.IsAnimationActive("fly");
            if (!flying && airspeed > 0.8 * carriedAbove) { anims.StopAnimation("hover"); anims.StartAnimation("fly"); }
            else if (flying && airspeed < 0.55 * carriedAbove) { anims.StopAnimation("fly"); anims.StartAnimation("hover"); }
        }

        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            if (aero.Mode == AetherFlightMode.Terrestrial) return;
            float rho = entity.WatchedAttributes.GetFloat(AttrAirDensity, (float)AetherAtmosphere.SeaLevelRefDensity);
            string state = entity.WatchedAttributes.GetString(AttrFlightState, "gliding");
            float mass = entity.WatchedAttributes.GetFloat(AetherAtlasBridge.AttrMassKg, (float)aero.BaseMassKg);
            float strain = entity.WatchedAttributes.GetFloat(AttrTetherStrain, 0f);
            string tetherNote = strain > 0.04f ? $" · Tethered ({(int)Math.Round(strain * 100f)}% strain)" : "";
            if (aero.Mode == AetherFlightMode.BarometricSerpentine)
            {
                int trimPct = (int)Math.Round(entity.WatchedAttributes.GetFloat(AttrBuoyancyTrim, (float)aero.SeaLevelBuoyancy) * 100f);
                infotext.AppendLine($"Flight: Barometric Aero-Swimming ({state}) · Swim-Bladder Trim {trimPct}% · Air {rho:0.00} kg/m³ · {mass:0} kg{tetherNote}");
            }
            else
            {
                infotext.AppendLine($"Flight: Aerodynamic Wings ({state}) · Air {rho:0.00} kg/m³ · {mass:0} kg{tetherNote}");
            }
        }

        /// <summary>
        /// A wild flyer flies as fast through the air as it takes to get where it wants over the ground, and before the wind not
        /// slower than its wings need. In a wind that is stronger than its fastest flight it is carried off.
        /// When turning sharply in air-velocity space, winged flyers step around the outside of their stall circle instead of
        /// cutting across a chord through zero airspeed.
        /// </summary>
        void HoldCourse(ref double goalVx, ref double goalVz, double slowest, double curVx, double curVz)
        {
            double fx = Math.Sin(entity.Pos.Yaw), fz = Math.Cos(entity.Pos.Yaw), missing = slowest - (goalVx - cachedWind.X) * fx - (goalVz - cachedWind.Z) * fz;
            if (slowest > 0.0 && missing > 0.0) { goalVx += fx * missing; goalVz += fz * missing; }
            double airX = goalVx - cachedWind.X, airZ = goalVz - cachedWind.Z;
            double airspeed = Math.Sqrt(airX * airX + airZ * airZ), fastest = aero.CruiseAirspeed * 1.4;
            if (airspeed > fastest)
            {
                airX *= fastest / airspeed;
                airZ *= fastest / airspeed;
                airspeed = fastest;
            }
            if (slowest > 0.0 && airspeed > 0.5)
            {
                double curAirX = curVx - cachedWind.X, curAirZ = curVz - cachedWind.Z;
                double curAir = Math.Sqrt(curAirX * curAirX + curAirZ * curAirZ);
                if (curAir > 0.5 * slowest)
                {
                    double curAng = Math.Atan2(curAirX, curAirZ);
                    double turnAng = WrapAngle(Math.Atan2(airX, airZ) - curAng);
                    const double MaxChordTurnRad = 0.65; // ~37 deg: keeps banked turn outside stall disk and compensates turn load factor
                    if (Math.Abs(turnAng) > MaxChordTurnRad)
                    {
                        double stepAng = curAng + Math.Sign(turnAng) * MaxChordTurnRad;
                        double targetAir = Math.Min(fastest, Math.Max(airspeed, slowest * 1.12));
                        airX = Math.Sin(stepAng) * targetAir;
                        airZ = Math.Cos(stepAng) * targetAir;
                    }
                }
            }
            goalVx = cachedWind.X + airX;
            goalVz = cachedWind.Z + airZ;
        }

        static double ComputeOrbitYaw(double ex, double ez, double cx, double cz, double radius, float dir)
        {
            double rx = ex - cx;
            double rz = ez - cz;
            double dist = Math.Sqrt(rx * rx + rz * rz);
            if (dist < 0.01) return 0.0;
            // Unit radial outward vector (rx/dist, rz/dist) and tangent vector
            double ux = rx / dist;
            double uz = rz / dist;
            double tx = -uz * dir;
            double tz = ux * dir;
            // Radial pull toward desired orbital radius
            double radialWeight = GameMath.Clamp((radius - dist) / Math.Max(6.0, radius), -0.85, 0.85);
            double vx = tx + ux * radialWeight;
            double vz = tz + uz * radialWeight;
            return Math.Atan2(vx, vz);
        }

        static double WrapAngle(double rad)
        {
            if (!double.IsFinite(rad)) return 0.0;
            return Math.IEEERemainder(rad, 2.0 * Math.PI);
        }
    }
}
