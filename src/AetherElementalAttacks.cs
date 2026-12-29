using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// Grounded Monster Hunter-style natural creature elemental retaliation (server-side, zero player magic!):
    ///   - Kiln Drake: wreathed in live forge embers when provoked; breathes a cone of fire (EnumDamageType.Fire).
    ///   - Tidehound: spits a pressurized water jet (EnumDamageType.BluntAttack + knockback).
    ///   - Sovereign Wyrm / Aurelung: unleashes storm-lightning breath arcs when wild &amp; provoked.
    ///   - Prism Wyvern: fires a refracted crystal-shard volley when wild &amp; provoked.
    /// Respects SOCIETY_SIM_BOUNDARY.md: immediate tactical combat reflex only (never harms bonded owner).
    /// </summary>
    public static class AetherElementalAttacks
    {
        public const string AttrProvokedTarget = "aetherProvokedTarget";
        public const string AttrProvokedUntilHours = "aetherProvokedUntilHours";

        static double NowHours(Entity e) => e.World?.Calendar?.TotalHours ?? 0.0;

        static double RealSecToHours(Entity e, double sec)
        {
            double spd = Math.Max(1.0, e.World?.Calendar?.SpeedOfTime ?? 60.0);
            return (sec * spd) / 3600.0;
        }

        public static void OnReceiveDamage(EntityAetherBase self, DamageSource src, float damage)
        {
            if (self?.Api?.Side != EnumAppSide.Server || !self.Alive || damage <= 0f) return;
            var attacker = src?.GetCauseEntity() as EntityAgent;
            if (attacker == null || attacker.EntityId == self.EntityId) return;

            var eco = self.GetBehavior<EntityBehaviorAetherEcology>();
            if (eco != null && eco.IsBonded && attacker is EntityPlayer ep && ep.PlayerUID == eco.OwnerUid)
            {
                // Bonded companions never retaliate against their own bonded partner!
                var emo = self.GetBehavior<EntityBehaviorEmotionStates>();
                emo?.ClearStates();
                return;
            }

            double until = NowHours(self) + RealSecToHours(self, 20.0);
            self.WatchedAttributes.SetLong(AttrProvokedTarget, attacker.EntityId);
            self.WatchedAttributes.SetDouble(AttrProvokedUntilHours, until);
            AetherVocalizer.EmitCall(self, AetherVocalMood.Angry, allowFamilyResponse: false, minCooldownSec: 5.0);
        }

        public static EntityAgent GetActiveProvokedTarget(Entity self)
        {
            long id = self.WatchedAttributes.GetLong(AttrProvokedTarget, 0);
            if (id == 0) return null;
            double until = self.WatchedAttributes.GetDouble(AttrProvokedUntilHours, 0.0);
            double now = NowHours(self);
            if (now > until || until > now + RealSecToHours(self, 60.0))
            {
                self.WatchedAttributes.SetLong(AttrProvokedTarget, 0);
                return null;
            }
            var target = self.World?.GetEntityById(id) as EntityAgent;
            if (target == null || !target.Alive || target.Pos.Dimension != self.Pos.Dimension || self.Pos.DistanceTo(target.Pos) > 30.0)
            {
                self.WatchedAttributes.SetLong(AttrProvokedTarget, 0);
                return null;
            }
            return target;
        }

        public static void OnServerTick(EntityAetherBase self, float dt, ref float cooldown)
        {
            if (self?.Api?.Side != EnumAppSide.Server || !self.Alive) return;
            if (cooldown > 0f)
            {
                cooldown -= dt;
                return;
            }

            var target = GetActiveProvokedTarget(self);
            if (target == null) return;

            string sp = self.Code?.Path ?? "";
            double dist = self.Pos.DistanceTo(target.Pos);

            switch (sp)
            {
                case "kilndrake":
                    if (dist <= 7.2)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Fire, 6.5f, 0.08,
                            ColorUtil.ToRgba(245, 255, 118, 28), 30, "aetherkin:sounds/creature/kilndrake-fire", 0.35f)) cooldown = 4.2f;
                    }
                    break;

                case "tidehound":
                    if (dist <= 8.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.BluntAttack, 4.5f, 0.42,
                            ColorUtil.ToRgba(235, 76, 212, 246), 26, "game:sounds/environment/largesplash1", 0.25f)) cooldown = 3.8f;
                    }
                    break;

                case "sovereignwyrm":
                    if (dist <= 13.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Electricity, 9.5f, 0.22,
                            ColorUtil.ToRgba(245, 134, 246, 255), 34, "aetherkin:sounds/creature/sovereignwyrm-storm", 0.45f)) cooldown = 4.6f;
                    }
                    break;

                case "aurelung":
                    if (dist <= 11.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Electricity, 6.5f, 0.18,
                            ColorUtil.ToRgba(235, 148, 250, 236), 28, "aetherkin:sounds/creature/sovereignwyrm-storm", 0.35f)) cooldown = 4.5f;
                    }
                    break;

                case "prismwyvern":
                    if (dist <= 11.0)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.PiercingAttack, 6.0f, 0.14,
                            ColorUtil.ToRgba(240, 214, 128, 255), 26, "game:sounds/effect/toolbreak", 0.30f)) cooldown = 4.2f;
                    }
                    break;

                case "glacierstrigid":
                    if (dist <= 11.0)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Frost, 6.5f, 0.24,
                            ColorUtil.ToRgba(240, 186, 244, 255), 28, "game:sounds/weather/wind-leafy", 0.32f)) cooldown = 4.4f;
                    }
                    break;

                case "quartzback":
                    if (dist <= 6.2)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Crushing, 7.5f, 0.35,
                            ColorUtil.ToRgba(240, 206, 152, 255), 24, "game:sounds/effect/toolbreak", 0.30f)) cooldown = 4.8f;
                    }
                    break;

                case "borealdragon":
                    // Cryogenic frost-breath burst (strictly wild creature biology, zero player magic!)
                    if (dist <= 12.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Frost, 8.5f, 0.26,
                            ColorUtil.ToRgba(245, 198, 248, 255), 34, "game:sounds/weather/wind-leafy", 0.38f)) cooldown = 4.4f;
                    }
                    break;

                case "siroccodrake":
                    // Scorching sand-squall gust (strictly wild creature biology, zero player magic!)
                    if (dist <= 12.0)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Fire, 7.5f, 0.38,
                            ColorUtil.ToRgba(240, 246, 184, 88), 32, "game:sounds/weather/wind-leafy", 0.38f)) cooldown = 4.2f;
                    }
                    break;

                case "tempestleviathan":
                    // Pressurized brine-jet spray (strictly wild marine creature biology, zero player magic!)
                    if (dist <= 12.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.PiercingAttack, 8.0f, 0.38,
                            ColorUtil.ToRgba(240, 128, 244, 248), 34, "game:sounds/environment/largesplash1", 0.36f)) cooldown = 4.3f;
                    }
                    break;

                case "bogstalker":
                    // Caustic marsh-bile splash (strictly wild amphibious basilisk biology, zero player magic!)
                    if (dist <= 9.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Poison, 6.5f, 0.22,
                            ColorUtil.ToRgba(238, 198, 246, 92), 28, "game:sounds/environment/largesplash1", 0.32f)) cooldown = 4.5f;
                    }
                    break;

                case "pyroclastwyvern":
                    // Molten pyroclastic cinder-cone breath (strictly wild volcanic wyvern biology, zero player magic!)
                    if (dist <= 12.0)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.Fire, 8.5f, 0.30,
                            ColorUtil.ToRgba(245, 255, 112, 28), 34, "aetherkin:sounds/creature/kilndrake-fire", 0.40f)) cooldown = 4.4f;
                    }
                    break;

                case "canopystag":
                    // Pressurized resin-thorn defensive volley (strictly wild woodland drake biology, zero player magic!)
                    if (dist <= 11.5)
                    {
                        if (PerformBreathAttack(self, target, EnumDamageType.PiercingAttack, 7.0f, 0.28,
                            ColorUtil.ToRgba(238, 232, 206, 86), 28, "game:sounds/weather/wind-leafy", 0.30f)) cooldown = 4.2f;
                    }
                    break;
            }
        }

        /// <summary>False while the creature still has to turn: it breathes where it looks, and it turns with its own weight.</summary>
        static bool PerformBreathAttack(
            EntityAetherBase self,
            EntityAgent target,
            EnumDamageType dmgType,
            float damage,
            double knockback,
            int particleRgba,
            int particleCount,
            string soundCode,
            float particleSize)
        {
            var body = self.GetBehavior<EntityBehaviorAetherLocomotion>();
            if (body != null ? !body.Faces(target.Pos.X - self.Pos.X, target.Pos.Z - self.Pos.Z) : !self.HasAimed(target)) return false;

            Vec3d from = self.Pos.XYZ.Add(0, Math.Max(0.55, self.Properties.EyeHeight), 0);
            Vec3d to = target.Pos.XYZ.Add(0, 0.9, 0);
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double dz = to.Z - from.Z;
            double len = Math.Max(0.1, Math.Sqrt(dx * dx + dy * dy + dz * dz));
            double ux = dx / len;
            double uy = dy / len;
            double uz = dz / len;


            // Stream elemental breath/jet particles from creature's jaws toward target
            var p = new SimpleParticleProperties(
                particleCount, particleCount + 8, particleRgba,
                from.AddCopy(ux * 0.6 - 0.25, uy * 0.6 - 0.2, uz * 0.6 - 0.25),
                from.AddCopy(ux * 0.6 + 0.25, uy * 0.6 + 0.2, uz * 0.6 + 0.25),
                new Vec3f((float)(ux * 6.5 - 0.8), (float)(uy * 6.5 - 0.4), (float)(uz * 6.5 - 0.8)),
                new Vec3f((float)(ux * 9.5 + 0.8), (float)(uy * 9.5 + 0.5), (float)(uz * 9.5 + 0.8)),
                0.70f, 0.02f, particleSize, particleSize * 1.7f, EnumParticleModel.Quad
            );
            p.VertexFlags = 235;
            p.SelfPropelled = true;
            self.World.SpawnParticles(p);

            self.World.PlaySoundAt(new AssetLocation(soundCode), self, null, true, 22f);

            var ds = new DamageSource
            {
                Source = EnumDamageSource.Entity,
                Type = dmgType,
                SourceEntity = self,
                CauseEntity = self,
                KnockbackStrength = (float)knockback
            };
            target.ReceiveDamage(ds, damage);
            if (knockback > 0.15)
            {
                target.Pos.Motion.X += ux * knockback;
                target.Pos.Motion.Y += 0.16;
                target.Pos.Motion.Z += uz * knockback;
            }
            return true;
        }
    }
}
