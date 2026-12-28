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
        float elementalCooldown;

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
            base.OnTesselation(ref entityShape, shapePathForLogging);
            EnsureProceduralRig(forceRebind: true);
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
                AetherElementalAttacks.OnServerTick(this, dt, ref elementalCooldown);
            }
        }

        void EnsureProceduralRig(bool forceRebind)
        {
            if (Api?.Side != EnumAppSide.Client || AnimManager?.Animator == null) return;
            if (!forceRebind && AnimManager.HeadController is AetherProceduralRig) return;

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

            float s = Math.Max(1f, GetBehavior<EntityBehaviorAetherGrowth>()?.CurrentScale ?? 2.4f);
            double spread = Math.Min(5.5, 0.9 * s);
            var p = new SimpleParticleProperties(
                2, 3,
                ColorUtil.ToRgba(185, 168, 252, 248),
                new Vec3d(Pos.X - spread, Pos.Y + 0.4, Pos.Z - spread),
                new Vec3d(Pos.X + spread, Pos.Y + 0.8 + spread * 0.6, Pos.Z + spread),
                new Vec3f(-0.18f, 0.04f, -0.18f),
                new Vec3f(0.18f, 0.24f, 0.18f),
                1.45f,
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

            var p = new SimpleParticleProperties(
                1, 2,
                ColorUtil.ToRgba(175, 162, 248, 232),
                new Vec3d(Pos.X - 0.8, Pos.Y + 0.35, Pos.Z - 0.8),
                new Vec3d(Pos.X + 0.8, Pos.Y + 0.85, Pos.Z + 0.8),
                new Vec3f(-0.12f, 0.04f, -0.12f),
                new Vec3f(0.12f, 0.18f, 0.12f),
                1.05f,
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
            var p = new SimpleParticleProperties(1, 1, ColorUtil.ToRgba(175, 168, 250, 236),
                new Vec3d(Pos.X - 0.35, Pos.Y + 0.25, Pos.Z - 0.35), new Vec3d(Pos.X + 0.35, Pos.Y + 0.55, Pos.Z + 0.35),
                new Vec3f(-0.07f, 0.04f, -0.07f), new Vec3f(0.07f, 0.14f, 0.07f), 0.85f, -0.02f, 0.14f, 0.24f, EnumParticleModel.Quad);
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

    /// <summary>
    /// Live-tunable sky-flight & serene wild-gliding controller for rideable flying mounts.
    /// Wild/unmounted flyers soar gently in wide sky-circles above terrain; while ridden,
    /// Space ascends, Ctrl descends (Shift stays reserved for clean VS dismounting!), and WASD steers along rider yaw.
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
                else if (ctrl.CtrlKey || ctrl.Down) targetVy = -descendSpeed;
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
                    var growth = entity.GetBehavior<EntityBehaviorAetherGrowth>();
                    var ecology = entity.GetBehavior<EntityBehaviorAetherEcology>();
                    float scale = Math.Max(1.0f, growth?.CurrentScale ?? 1.0f);
                    float effClearance = hoverClearance + Math.Min(10f, (scale - 1f) * 2.2f);

                    int bx = (int)Math.Floor(entity.Pos.X);
                    int bz = (int)Math.Floor(entity.Pos.Z);
                    int groundY = entity.World.BlockAccessor.GetTerrainMapheightAt(new BlockPos(bx, 0, bz));

                    // Zero-DLL Fang & Forge Wing-Shred / Flash-Charge Aerial Grounding bridge (Calendar.TotalHours safe!)
                    double nowHours = entity.World.Calendar?.TotalHours ?? 0.0;
                    double groundedUntil = entity.WatchedAttributes.GetDouble("fangforgeGroundedUntil", 0.0);
                    double maxPlausible = Math.Max(0.5, (30.0 * Math.Max(1.0, entity.World.Calendar?.SpeedOfTime ?? 60.0)) / 3600.0);
                    if (groundedUntil > nowHours && groundedUntil <= nowHours + maxPlausible)
                    {
                        double dyGround = (groundY + 1.2) - entity.Pos.Y;
                        entity.Pos.Motion.X *= 0.72;
                        entity.Pos.Motion.Z *= 0.72;
                        entity.Pos.Motion.Y = GameMath.Clamp(dyGround * 0.14, -0.22, 0.02);
                        return;
                    }

                    double desiredYaw = entity.Pos.Yaw + turnDir * 0.14f * dt;
                    double desiredY = groundY + 1.0 + effClearance + Math.Sin(bobPhase) * 0.45;
                    double targetSpeed = wildGlideSpeed;

                    // Immediate tactical aerial combat reflex when wild & provoked (never overrides bonded rider!)
                    var provokedTarget = AetherElementalAttacks.GetActiveProvokedTarget(entity);
                    if (provokedTarget != null)
                    {
                        string sp = entity.Code?.Path ?? "";
                        bool isApexFlyer = sp is "sovereignwyrm" or "aurelung" or "prismwyvern" or "glacierstrigid";
                        if (isApexFlyer)
                        {
                            double combatOrbit = Math.Max(6.5, 4.5 + scale * 1.4);
                            desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, provokedTarget.Pos.X, provokedTarget.Pos.Z, combatOrbit, turnDir);
                            desiredY = Math.Max(groundY + 3.0, provokedTarget.Pos.Y + 3.4 + Math.Sin(bobPhase) * 0.8);
                            targetSpeed = wildGlideSpeed * 1.45;
                        }
                        else
                        {
                            // Gentle sky creatures (Galewing Manta / Lumenmoth) flare upward & away when hurt
                            double dx = entity.Pos.X - provokedTarget.Pos.X;
                            double dz = entity.Pos.Z - provokedTarget.Pos.Z;
                            desiredYaw = Math.Atan2(dx, dz);
                            desiredY = Math.Max(desiredY, provokedTarget.Pos.Y + 9.0);
                            targetSpeed = wildGlideSpeed * 1.5;
                        }
                    }
                    else if (ecology != null && ecology.TryGetActiveDirective(out string dir, out Vec3d dirTarget) && dirTarget != null)
                    {
                        if (dir == "avoid_village")
                        {
                            double dx = entity.Pos.X - dirTarget.X;
                            double dz = entity.Pos.Z - dirTarget.Z;
                            desiredYaw = Math.Atan2(dx, dz);
                            desiredY = Math.Max(desiredY, dirTarget.Y + 14.0 + Math.Min(8.0, scale * 2.0));
                            targetSpeed = wildGlideSpeed * 1.25;
                        }
                        else if (dir == "coil_peak" || dir == "patrol_perimeter")
                        {
                            double orbitR = dir == "coil_peak" ? Math.Max(18.0, 12.0 + scale * 3.4) : 24.0;
                            desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, dirTarget.X, dirTarget.Z, orbitR, turnDir);
                            double helixWave = Math.Sin(bobPhase * 0.35) * (dir == "coil_peak" ? 4.2 : 1.8);
                            desiredY = Math.Max(groundY + 5.0, dirTarget.Y + Math.Min(14.0, effClearance * 0.65) + helixWave);
                            targetSpeed = wildGlideSpeed * (dir == "coil_peak" ? 1.15 : 1.0);
                        }
                        else
                        {
                            // visit_village_hearth / forage / roost
                            desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, dirTarget.X, dirTarget.Z, 9.0, turnDir);
                            desiredY = Math.Max(groundY + 3.0, dirTarget.Y + 4.5 + Math.Sin(bobPhase) * 0.5);
                            targetSpeed = wildGlideSpeed * 0.85;
                        }
                    }
                    else if (ecology != null && (ecology.IsMountainCoiler || ((growth?.IsIndeterminate ?? false) && scale >= 2.2f)))
                    {
                        // Colossal Mountain-Coiler instinct: wrap gracefully in a giant helical orbit around the tallest local peak!
                        Vec3d peak = ecology.GetOrFindMountainPeakAnchor();
                        double orbitR = Math.Max(16.0, 11.0 + scale * 3.2);
                        desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, peak.X, peak.Z, orbitR, turnDir);
                        double helixWave = Math.Sin(bobPhase * 0.30) * 5.0;
                        desiredY = Math.Max(groundY + 5.5, peak.Y + 4.5 + helixWave);
                        targetSpeed = wildGlideSpeed * 1.12;
                    }
                    else if (ecology != null && ecology.IsBonded && ecology.IsFollowing)
                    {
                        var owner = entity.World.PlayerByUid(ecology.OwnerUid)?.Entity;
                        if (owner != null && owner.Pos.Dimension == entity.Pos.Dimension && entity.Pos.DistanceTo(owner.Pos) < 64.0)
                        {
                            desiredYaw = ComputeOrbitYaw(entity.Pos.X, entity.Pos.Z, owner.Pos.X, owner.Pos.Z, 7.5, turnDir);
                            desiredY = Math.Max(groundY + 3.0, owner.Pos.Y + 4.5 + Math.Sin(bobPhase) * 0.5);
                            targetSpeed = wildGlideSpeed * 1.3;
                        }
                    }

                    // Smoothly turn yaw so procedural banking & serpentine tail springs flow without snapping
                    double yawErr = WrapAngle(desiredYaw - entity.Pos.Yaw);
                    entity.Pos.Yaw += (float)GameMath.Clamp(yawErr, -0.85 * dt, 0.85 * dt);

                    double yaw = entity.Pos.Yaw;
                    double fx = Math.Sin(yaw);
                    double fz = Math.Cos(yaw);
                    double dy = desiredY - entity.Pos.Y;

                    entity.Pos.Motion.X += (fx * targetSpeed - entity.Pos.Motion.X) * Math.Min(1.0, dt * 2.5);
                    entity.Pos.Motion.Z += (fz * targetSpeed - entity.Pos.Motion.Z) * Math.Min(1.0, dt * 2.5);
                    entity.Pos.Motion.Y = GameMath.Clamp(dy * 0.06, -0.06, 0.08);
                }
            }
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
            while (rad > Math.PI) rad -= 2.0 * Math.PI;
            while (rad < -Math.PI) rad += 2.0 * Math.PI;
            return rad;
        }
    }
}
