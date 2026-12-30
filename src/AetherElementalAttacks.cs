using System;
using System.Collections.Generic;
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

            if (IsOwner(self, attacker))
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

        static bool IsOwner(Entity self, Entity who) =>
            who is EntityPlayer player && self.GetBehavior<EntityBehaviorAetherEcology>() is { IsBonded: true } eco && eco.OwnerUid == player.PlayerUID;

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
            if (target == null || !target.Alive || IsOwner(self, target) || target.Pos.Dimension != self.Pos.Dimension || self.Pos.DistanceTo(target.Pos) > 30.0)
            {
                self.WatchedAttributes.SetLong(AttrProvokedTarget, 0);
                return null;
            }
            return target;
        }

        /// <summary>What a creature breathes at whoever provoked it: how far it reaches, what it does, how it looks, and how long it rests after it.</summary>
        sealed record Breath(double Range, EnumDamageType Type, float Damage, double Knockback, int Colour, int Particles, string Sound, float Size, float Rests);

        static readonly Dictionary<string, Breath> Breaths = new()
        {
            ["kilndrake"] = new(7.2, EnumDamageType.Fire, 6.5f, 0.08, ColorUtil.ToRgba(245, 255, 118, 28), 30, "aetherkin:sounds/creature/kilndrake-fire", 0.35f, 4.2f), // furnace fire
            ["tidehound"] = new(8.5, EnumDamageType.BluntAttack, 4.5f, 0.42, ColorUtil.ToRgba(235, 76, 212, 246), 26, "game:sounds/environment/largesplash1", 0.25f, 3.8f), // a jet of water
            ["sovereignwyrm"] = new(13.5, EnumDamageType.Electricity, 9.5f, 0.22, ColorUtil.ToRgba(245, 134, 246, 255), 34, "aetherkin:sounds/creature/sovereignwyrm-storm", 0.45f, 4.6f), // lightning
            ["aurelung"] = new(11.5, EnumDamageType.Electricity, 6.5f, 0.18, ColorUtil.ToRgba(235, 148, 250, 236), 28, "aetherkin:sounds/creature/sovereignwyrm-storm", 0.35f, 4.5f), // lightning
            ["prismwyvern"] = new(11.0, EnumDamageType.PiercingAttack, 6.0f, 0.14, ColorUtil.ToRgba(240, 214, 128, 255), 26, "game:sounds/effect/toolbreak", 0.30f, 4.2f), // crystal splinters
            ["glacierstrigid"] = new(11.0, EnumDamageType.Frost, 6.5f, 0.24, ColorUtil.ToRgba(240, 186, 244, 255), 28, "game:sounds/weather/wind-leafy", 0.32f, 4.4f), // frost
            ["quartzback"] = new(6.2, EnumDamageType.Crushing, 7.5f, 0.35, ColorUtil.ToRgba(240, 206, 152, 255), 24, "game:sounds/effect/toolbreak", 0.30f, 4.8f), // rock splinters
            ["borealdragon"] = new(12.5, EnumDamageType.Frost, 8.5f, 0.26, ColorUtil.ToRgba(245, 198, 248, 255), 34, "game:sounds/weather/wind-leafy", 0.38f, 4.4f), // freezing breath
            ["siroccodrake"] = new(12.0, EnumDamageType.Fire, 7.5f, 0.38, ColorUtil.ToRgba(240, 246, 184, 88), 32, "game:sounds/weather/wind-leafy", 0.38f, 4.2f), // hot sand
            ["tempestleviathan"] = new(12.5, EnumDamageType.PiercingAttack, 8.0f, 0.38, ColorUtil.ToRgba(240, 128, 244, 248), 34, "game:sounds/environment/largesplash1", 0.36f, 4.3f), // a jet of brine
            ["bogstalker"] = new(9.5, EnumDamageType.Poison, 6.5f, 0.22, ColorUtil.ToRgba(238, 198, 246, 92), 28, "game:sounds/environment/largesplash1", 0.32f, 4.5f), // caustic bile
            ["pyroclastwyvern"] = new(12.0, EnumDamageType.Fire, 8.5f, 0.30, ColorUtil.ToRgba(245, 255, 112, 28), 34, "aetherkin:sounds/creature/kilndrake-fire", 0.40f, 4.4f), // molten cinders
            ["canopystag"] = new(11.5, EnumDamageType.PiercingAttack, 7.0f, 0.28, ColorUtil.ToRgba(238, 232, 206, 86), 28, "game:sounds/weather/wind-leafy", 0.30f, 4.2f), // resin and thorns
        };

        /// <summary>So long it draws its neck back and opens its mouth. The clip `breath` fits this (tools/strikes.py).</summary>
        public const float WindUp = 0.7f;

        const double Aims = 35 * GameMath.DEG2RAD; // it breathes where it looks, a little to the side at most
        static readonly float[] Bursts = { 0f, -0.12f, -0.24f };

        /// <summary>Where one creature is between two breaths. Runs on the server.</summary>
        public sealed class Breather
        {
            float rests, left;
            bool breathes;
            long at;

            /// <summary>It breathes or is about to: it should face its target now.</summary>
            public bool Soon => breathes || rests < 1.8f;

            public void Tick(EntityAetherBase self, float dt)
            {
                if (self?.Api?.Side != EnumAppSide.Server || !self.Alive || !Breaths.TryGetValue(self.Code?.Path ?? "", out var breath)) return;
                if (breathes)
                {
                    float before = left; left -= dt;
                    foreach (float burst in Bursts)
                        if (before > burst && left <= burst) Blow(self, self.World.GetEntityById(at) as EntityAgent, breath, burst == 0f);
                    if (left > WindUp - 1.6f) return;
                    breathes = false; self.AnimManager.StopAnimation("breath");
                }
                if (rests > 0f) { rests -= dt; return; }

                var target = GetActiveProvokedTarget(self);
                if (target == null || self.Pos.DistanceTo(target.Pos) > breath.Range) return;
                // It turns with its own weight and waits until it faces its target
                var body = self.GetBehavior<EntityBehaviorAetherLocomotion>();
                if (body != null ? !body.Faces(target.Pos.X - self.Pos.X, target.Pos.Z - self.Pos.Z) : !self.HasAimed(target)) return;
                breathes = true; left = WindUp; at = target.EntityId; rests = breath.Rests;
                self.AnimManager.StartAnimation("breath");
            }
        }

        /// <summary>One burst. The first one hurts whoever provoked it, if they are still in front of it and in reach.</summary>
        static void Blow(EntityAetherBase self, EntityAgent target, Breath breath, bool first)
        {
            double yaw = self.Pos.Yaw, ahead = (self.SelectionBox?.XSize ?? 1f) * 0.5 + 0.2;
            Vec3d from = self.Pos.XYZ.Add(Math.Sin(yaw) * ahead, Math.Max(0.55, self.Properties.EyeHeight), Math.Cos(yaw) * ahead);
            double way = yaw, up = 0; bool hits = false;
            if (target is { Alive: true })
            {
                double dx = target.Pos.X - self.Pos.X, dz = target.Pos.Z - self.Pos.Z, off = Math.IEEERemainder(Math.Atan2(dx, dz) - yaw, 2 * Math.PI);
                way = yaw + GameMath.Clamp(off, -Aims, Aims);
                up = Math.Atan2(target.Pos.Y + 0.9 - from.Y, Math.Max(0.5, Math.Sqrt(dx * dx + dz * dz) - ahead));
                // Right in front of its chest it is hard to miss; behind it nobody is hit
                hits = Math.Abs(off) <= (dx * dx + dz * dz < 4 ? Math.PI / 2 : Aims) && self.Pos.DistanceTo(target.Pos) <= breath.Range * 1.15 && target.Pos.Dimension == self.Pos.Dimension;
            }
            double ux = Math.Sin(way) * Math.Cos(up), uy = Math.Sin(up), uz = Math.Cos(way) * Math.Cos(up);

            var p = new SimpleParticleProperties(
                breath.Particles / 2, breath.Particles / 2 + 4, breath.Colour,
                from.AddCopy(-0.25, -0.2, -0.25), from.AddCopy(0.25, 0.2, 0.25),
                new Vec3f((float)(ux * 6.5 - 0.8), (float)(uy * 6.5 - 0.4), (float)(uz * 6.5 - 0.8)),
                new Vec3f((float)(ux * 9.5 + 0.8), (float)(uy * 9.5 + 0.5), (float)(uz * 9.5 + 0.8)),
                0.70f, 0.02f, breath.Size, breath.Size * 1.7f, EnumParticleModel.Quad
            ) { VertexFlags = 235, SelfPropelled = true };
            self.World.SpawnParticles(p);
            if (!first) return;

            self.World.PlaySoundAt(new AssetLocation(breath.Sound), self, null, true, 22f);
            if (!hits) return;
            bool hurt = target.ReceiveDamage(new DamageSource
            {
                Source = EnumDamageSource.Entity, Type = breath.Type, SourceEntity = self, CauseEntity = self, KnockbackStrength = (float)breath.Knockback
            }, breath.Damage);
            if (!hurt || breath.Knockback <= 0.15) return;
            target.Pos.Motion.X += ux * breath.Knockback;
            target.Pos.Motion.Y += 0.16;
            target.Pos.Motion.Z += uz * breath.Knockback;
        }
    }
}
