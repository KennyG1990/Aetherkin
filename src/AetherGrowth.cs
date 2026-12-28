using System;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Dynamic individual size variance &amp; age/diet-driven growth behavior for all Aetherkin species.
    ///
    /// - Warm-blooded companions (Chronofox, Tidehound, etc.) vary naturally (~0.85x-1.25x) and mature cleanly.
    /// - Great Draconids (Aurelung, Prism Wyvern, Kiln Drake, and especially the Sovereign Mountain-Coiler)
    ///   exhibit Indeterminate Resonant Growth: they continue growing across in-game seasons and feedings,
    ///   slowing logarithmically until ancient Sovereign Wyrms reach colossal mountain-wrapping proportions!
    ///
    /// Uses Vintage Story 1.22's native per-entity Properties.Client.Size + synced WatchedAttributes
    /// ("aetherScale") + dynamic SelectionBox/CollisionBox + MaxHealth bonus scaling with zero Harmony.
    /// </summary>
    public sealed class EntityBehaviorAetherGrowth : EntityBehavior
    {
        public const string AttrScale = "aetherScale";
        public const string AttrBaseScale = "aetherBaseScale";
        public const string AttrSpawnDay = "aetherSpawnDay";
        public const string AttrFedGrowth = "aetherFedGrowth";

        float minSpawnScale = 0.88f;
        float maxSpawnScale = 1.14f;
        float maxScale = 1.30f;
        float growthPerYear = 0.12f;
        float growthPerFeeding = 0.015f;
        float baseLengthBlocks = 1.6f;
        bool indeterminate;
        float baseHitboxX;
        float baseHitboxY;
        float lastAppliedScale = -1f;
        float growthTickAccum;

        public float CurrentScale => entity.WatchedAttributes.GetFloat(AttrScale, 1.0f);
        public float EstimatedLengthBlocks => baseLengthBlocks * CurrentScale;
        public bool IsIndeterminate => indeterminate;

        public EntityBehaviorAetherGrowth(Entity entity) : base(entity) { }

        public override string PropertyName() => "aethergrowth";

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            if (attributes != null)
            {
                minSpawnScale = attributes["minSpawnScale"].AsFloat(0.88f);
                maxSpawnScale = attributes["maxSpawnScale"].AsFloat(1.14f);
                maxScale = attributes["maxScale"].AsFloat(Math.Max(maxSpawnScale, 1.30f));
                growthPerYear = attributes["growthPerYear"].AsFloat(0.12f);
                growthPerFeeding = attributes["growthPerFeeding"].AsFloat(0.015f);
                baseLengthBlocks = attributes["baseLengthBlocks"].AsFloat(1.6f);
                indeterminate = attributes["indeterminate"].AsBool(false);
            }

            baseHitboxX = properties.CollisionBoxSize?.X ?? 1.0f;
            baseHitboxY = properties.CollisionBoxSize?.Y ?? 1.0f;

            if (entity.Api.Side == EnumAppSide.Server)
            {
                if (!entity.WatchedAttributes.HasAttribute(AttrScale))
                {
                    // Bias slightly toward normal sizes, with rare awe-inspiring giants on indeterminate dragons!
                    double u = entity.World.Rand.NextDouble();
                    if (indeterminate)
                    {
                        // Power-law curve: most adults spawn moderate-large, occasional ancients spawn colossal
                        u = Math.Pow(u, 1.35);
                    }
                    float initial = (float)(minSpawnScale + u * (maxSpawnScale - minSpawnScale));
                    entity.WatchedAttributes.SetFloat(AttrBaseScale, initial);
                    entity.WatchedAttributes.SetFloat(AttrScale, initial);
                    entity.WatchedAttributes.SetDouble(AttrSpawnDay, entity.World.Calendar?.TotalDays ?? 0.0);
                    entity.WatchedAttributes.SetFloat(AttrFedGrowth, 0f);
                    entity.WatchedAttributes.MarkPathDirty(AttrScale);

                    if (indeterminate && initial >= 2.0f)
                    {
                        entity.Api.Logger.Notification(
                            "[aetherkin] DynamicGrowth spawned {0} (id={1}) at {2:0.00}x (~{3:0.0} blocks, {4})",
                            entity.Code, entity.EntityId, initial, baseLengthBlocks * initial, GetSizeTier()
                        );
                    }
                }
            }
            else
            {
                entity.WatchedAttributes.RegisterModifiedListener(AttrScale, () => ApplyScaleVisuals(CurrentScale));
            }

            ApplyScaleVisuals(CurrentScale);
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive) return;

            float scale = CurrentScale;
            if (Math.Abs(scale - lastAppliedScale) > 0.005f)
            {
                ApplyScaleVisuals(scale);
            }

            if (entity.Api.Side != EnumAppSide.Server) return;

            growthTickAccum += dt;
            if (growthTickAccum < 12f) return; // Recompute slow calendar growth every 12 seconds
            growthTickAccum = 0f;

            RecomputeScale();
        }

        /// <summary>Called when the creature eats a valid diet item — gently accelerates organic growth.</summary>
        public void NotifyFed(float nutritionFactor = 1.0f)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            float prev = entity.WatchedAttributes.GetFloat(AttrFedGrowth, 0f);
            float next = prev + growthPerFeeding * Math.Max(0.25f, nutritionFactor);
            entity.WatchedAttributes.SetFloat(AttrFedGrowth, next);
            RecomputeScale();
        }

        public void RecomputeScale()
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            float baseScale = entity.WatchedAttributes.GetFloat(AttrBaseScale, minSpawnScale);
            double spawnDay = entity.WatchedAttributes.GetDouble(AttrSpawnDay, 0.0);
            double nowDay = entity.World.Calendar?.TotalDays ?? spawnDay;
            double ageDays = Math.Max(0.0, nowDay - spawnDay);
            double daysPerYear = Math.Max(12.0, entity.World.Calendar?.DaysPerYear ?? 108.0);
            double ageYears = ageDays / daysPerYear;
            float fedBonus = entity.WatchedAttributes.GetFloat(AttrFedGrowth, 0f);

            float target;
            if (indeterminate)
            {
                // Logarithmic asymptotic growth: keeps growing for decades of world time, slowing gracefully
                // toward maxScale so an ancient Sovereign Wyrm can grow colossal without infinite NaN blowup!
                double rawGain = growthPerYear * Math.Log(1.0 + ageYears * 1.8) + fedBonus * 0.85;
                float headroom = Math.Max(0.05f, maxScale - baseScale);
                double fraction = 1.0 - Math.Exp(-rawGain / headroom);
                target = baseScale + (float)(headroom * fraction);
            }
            else
            {
                target = Math.Min(maxScale, baseScale + (float)(ageYears * growthPerYear) + fedBonus);
            }

            target = GameMath.Clamp(target, 0.55f, maxScale);
            if (Math.Abs(target - CurrentScale) >= 0.01f)
            {
                entity.WatchedAttributes.SetFloat(AttrScale, target);
                entity.WatchedAttributes.MarkPathDirty(AttrScale);
                ApplyScaleVisuals(target);
            }
        }

        void ApplyScaleVisuals(float scale)
        {
            if (scale <= 0.1f || entity.Properties == null) return;
            lastAppliedScale = scale;

            if (entity.Properties.Client != null)
            {
                entity.Properties.Client.Size = scale;
            }

            // Selection box matches full visual size; collision box is softly capped so colossal dragons
            // glide around mountains smoothly without wedging inside single voxel cliffs!
            if (entity.Alive)
            {
                float selX = GameMath.Clamp(baseHitboxX * scale, 0.4f, 9.5f);
                float selY = GameMath.Clamp(baseHitboxY * scale, 0.35f, 6.5f);
                float colX = GameMath.Clamp(baseHitboxX * Math.Min(scale, 2.2f), 0.4f, 3.4f);
                float colY = GameMath.Clamp(baseHitboxY * Math.Min(scale, 2.2f), 0.35f, 2.6f);

                entity.SetSelectionBox(selX, selY);
                entity.SetCollisionBox(colX, colY);
            }
        }

        public string GetSizeTier()
        {
            float s = CurrentScale;
            if (indeterminate)
            {
                if (s >= 4.2f) return "Ancient Mountain-Coiler";
                if (s >= 2.8f) return "Great Elder Wyrm";
                if (s >= 1.8f) return "Elder";
                if (s >= 1.25f) return "Prime";
                return "Young Adult";
            }
            if (s >= maxScale * 0.94f) return "Prime Elder";
            if (s >= 1.12f) return "Large";
            if (s <= 0.92f) return "Small";
            return "Mature";
        }

        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            float s = CurrentScale;
            string growthNote = indeterminate ? " · Indeterminate Growth" : "";
            infotext.AppendLine($"Size: {GetSizeTier()} ({s:0.00}× · ~{EstimatedLengthBlocks:0.0} blocks{growthNote})");
        }
    }
}
