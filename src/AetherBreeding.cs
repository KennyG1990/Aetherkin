using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Aetherkin
{
    /// <summary>
    /// AK-SPEC-21: Player Breeding, Persistent Clutch Eggs (`BlockAetherEgg` / `BlockEntityAetherEgg`),
    /// and Heritable Coat/Glow Morph Genetics across all 16 Aetherkin families (zero Harmony).
    /// </summary>
    public static class AetherBreeding
    {
        public const string AttrMorph = "aetherMorph";
        public const string AttrLastBredDay = "aetherLastBredDay";
        public const string AttrEggSpecies = "aetherEggSpecies";
        public const string AttrEggMorph = "aetherEggMorph";
        public const string AttrEggGen = "aetherEggGen";
        public const string AttrEggOwnerUid = "aetherEggOwnerUid";
        public const string AttrEggOwnerName = "aetherEggOwnerName";
        public const string AttrEggScale = "aetherEggScale";
        public const string AttrEggProgress = "aetherEggProgress";

        public const double BreedCooldownDays = 2.0;
        public const double BaseIncubationHours = 12.0;

        static readonly string[] RareMorphs = { "melanistic", "gilded", "frostfire", "verdant", "celestial" };

        static readonly Dictionary<string, (string JuvenileCode, string EggAffinity)> FamilyOffspring =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["aurelung"] = ("aetherkin:cloudling", "storm"),
                ["sovereignwyrm"] = ("aetherkin:cloudling", "storm"),
                ["chronofox"] = ("aetherkin:glimmerkit", "quartz"),
                ["prismwyvern"] = ("aetherkin:quartzhatchling", "quartz"),
                ["galewingmanta"] = ("aetherkin:driftray", "storm"),
                ["lumenmoth"] = ("aetherkin:silkgrub", "sylvan"),
                ["kilndrake"] = ("aetherkin:cindernewt", "pyro"),
                ["tidehound"] = ("aetherkin:kelppup", "tidal"),
                ["mossback"] = ("aetherkin:pebbleshell", "sylvan"),
                ["glacierstrigid"] = ("aetherkin:rimeowlet", "glacial"),
                ["quartzback"] = ("aetherkin:geodekit", "quartz"),
                ["borealdragon"] = ("aetherkin:frostling", "glacial"),
                ["siroccodrake"] = ("aetherkin:duneskink", "pyro"),
                ["tempestleviathan"] = ("aetherkin:tidenewt", "tidal"),
                ["bogstalker"] = ("aetherkin:mireling", "sylvan"),
                ["pyroclastwyvern"] = ("aetherkin:cinderwhelp", "pyro"),
                ["canopystag"] = ("aetherkin:bramblekit", "sylvan"),
            };

        public static bool TryGetOffspring(string adultSpecies, out string juvenileCode, out string eggAffinity)
        {
            if (!string.IsNullOrEmpty(adultSpecies) && FamilyOffspring.TryGetValue(adultSpecies, out var info))
            {
                juvenileCode = info.JuvenileCode;
                eggAffinity = info.EggAffinity;
                return true;
            }
            juvenileCode = null;
            eggAffinity = "storm";
            return false;
        }

        public static string EnsureMorphAssigned(Entity entity)
        {
            if (entity == null) return "standard";
            string cur = entity.WatchedAttributes.GetString(AttrMorph, "");
            if (!string.IsNullOrEmpty(cur)) return cur;
            float rareChance = AetherkinConfig.Current.RareCoatChance;
            bool hitRare = entity.World?.Rand != null && (Math.Abs(rareChance - 0.06f) < 1e-5f
                ? entity.World.Rand.NextDouble() < 0.06
                : rareChance > 0f && entity.World.Rand.NextDouble() < rareChance);
            string rolled = hitRare
                ? RareMorphs[entity.World.Rand.Next(RareMorphs.Length)]
                : "standard";
            if (entity.Api?.Side == EnumAppSide.Server)
            {
                entity.WatchedAttributes.SetString(AttrMorph, rolled);
            }
            return rolled;
        }

        public static string RollOffspringMorph(string morphA, string morphB, Random rand)
        {
            if (!AetherkinConfig.Current.EnableRareCoatInheritance) return "standard";
            string a = string.IsNullOrEmpty(morphA) ? "standard" : morphA;
            string b = string.IsNullOrEmpty(morphB) ? "standard" : morphB;
            bool aRare = !string.Equals(a, "standard", StringComparison.OrdinalIgnoreCase);
            bool bRare = !string.Equals(b, "standard", StringComparison.OrdinalIgnoreCase);

            if (aRare && bRare)
            {
                if (rand.NextDouble() < 0.82) return rand.NextDouble() < 0.5 ? a : b;
                return RareMorphs[rand.Next(RareMorphs.Length)];
            }
            if (aRare || bRare)
            {
                if (rand.NextDouble() < 0.65) return aRare ? a : b;
                return "standard";
            }
            // Two standard parents still have an 18% selective-breeding chance to express a rare coat morph!
            return rand.NextDouble() < 0.18 ? RareMorphs[rand.Next(RareMorphs.Length)] : "standard";
        }

        public static string FormatMorphLabel(string morph) => (morph ?? "standard").ToLowerInvariant() switch
        {
            "melanistic" => "Melanistic Obsidian",
            "gilded" => "Gilded Sovereign",
            "frostfire" => "Frostfire Iridescent",
            "verdant" => "Verdant Canopy",
            "celestial" => "Celestial Quartz",
            _ => "Standard"
        };

        /// <summary>
        /// Attempts courtship &amp; clutch egg laying when a bonded, well-fed adult is fed near
        /// another bonded, well-fed same-species adult off breeding cooldown.
        /// Returns true if an egg was laid (placed or given to player), false otherwise.
        /// </summary>
        public static bool TryCourtshipAndLayEgg(Entity parentA, IServerPlayer byPlayer, out BlockPos placedEggPos)
        {
            placedEggPos = null;
            if (!AetherkinConfig.Current.EnableBreeding) return false;
            if (parentA == null || !parentA.Alive || parentA.Api?.Side != EnumAppSide.Server) return false;

            var ecoA = parentA.GetBehavior<EntityBehaviorAetherEcology>();
            if (ecoA == null || ecoA.IsJuvenile || !ecoA.IsBonded || ecoA.Satiety < 0.78f) return false;

            string species = parentA.Code?.Path ?? "";
            if (!TryGetOffspring(species, out string juvenileCode, out string eggAffinity)) return false;

            double nowDay = parentA.World.Calendar?.TotalDays ?? 0.0;
            if (nowDay - parentA.WatchedAttributes.GetDouble(AttrLastBredDay, -99.0) < BreedCooldownDays) return false;

            // Locate a compatible bonded, well-fed, off-cooldown same-species partner within 14 blocks
            Entity parentB = null;
            var nearby = parentA.World.GetEntitiesAround(parentA.Pos.XYZ, 14f, 10f, e =>
                e != null && e.Alive && e.EntityId != parentA.EntityId &&
                string.Equals(e.Code?.Path, species, StringComparison.OrdinalIgnoreCase));

            foreach (var cand in nearby)
            {
                var ecoB = cand.GetBehavior<EntityBehaviorAetherEcology>();
                if (ecoB == null || ecoB.IsJuvenile || !ecoB.IsBonded || ecoB.Satiety < 0.78f) continue;
                if (nowDay - cand.WatchedAttributes.GetDouble(AttrLastBredDay, -99.0) < BreedCooldownDays) continue;
                parentB = cand;
                break;
            }
            if (parentB == null) return false;

            // Mark both parents on breeding cooldown & emit courtship duet!
            parentA.WatchedAttributes.SetDouble(AttrLastBredDay, nowDay);
            parentB.WatchedAttributes.SetDouble(AttrLastBredDay, nowDay);
            AetherVocalizer.EmitCall(parentA, AetherVocalMood.Mating, allowFamilyResponse: false, minCooldownSec: 1.0);
            AetherVocalizer.EmitCall(parentB, AetherVocalMood.Mating, allowFamilyResponse: false, minCooldownSec: 1.0);

            string morphA = EnsureMorphAssigned(parentA);
            string morphB = EnsureMorphAssigned(parentB);
            string childMorph = RollOffspringMorph(morphA, morphB, parentA.World.Rand);
            int genA = parentA.WatchedAttributes.GetInt("generation", 2);
            int genB = parentB.WatchedAttributes.GetInt("generation", 2);
            int childGen = Math.Max(genA, genB) + 1;
            float scaleA = parentA.WatchedAttributes.GetFloat("aetherBaseScale", 1.0f);
            float scaleB = parentB.WatchedAttributes.GetFloat("aetherBaseScale", 1.0f);
            float childScaleBoost = GameMath.Clamp((scaleA + scaleB) * 0.5f * 1.04f, 0.90f, 1.35f);

            string ownerUid = !string.IsNullOrEmpty(ecoA.OwnerUid) ? ecoA.OwnerUid : (byPlayer?.PlayerUID ?? "");
            string ownerName = !string.IsNullOrEmpty(ecoA.OwnerName) ? ecoA.OwnerName : (byPlayer?.PlayerName ?? "Keeper");

            var eggBlock = parentA.World.GetBlock(new AssetLocation($"aetherkin:aetheregg-{eggAffinity}"));
            if (eggBlock == null) return false;

            // Look for an open placement spot (preferring directly above a crafted Resonant Nesting Bed!)
            BlockPos targetPos = FindEggPlacementSpot(parentA.World.BlockAccessor, parentA.Pos.AsBlockPos);
            if (targetPos != null)
            {
                parentA.World.BlockAccessor.SetBlock(eggBlock.BlockId, targetPos);
                if (parentA.World.BlockAccessor.GetBlockEntity(targetPos) is BlockEntityAetherEgg be)
                {
                    be.ConfigureClutch(juvenileCode, childMorph, childGen, ownerUid, ownerName, childScaleBoost, 0.0);
                }
                placedEggPos = targetPos;
            }
            else if (byPlayer != null)
            {
                var stack = BuildStampedEggStack(eggBlock, juvenileCode, childMorph, childGen, ownerUid, ownerName, childScaleBoost, 0.0);
                if (!byPlayer.InventoryManager.TryGiveItemstack(stack, true))
                {
                    parentA.World.SpawnItemEntity(stack, parentA.Pos.XYZ.Add(0, 0.6, 0));
                }
            }

            // Courtship shimmer particles
            var burst = new SimpleParticleProperties(
                24, 30, ColorUtil.ToRgba(235, 255, 212, 134),
                parentA.Pos.XYZ.Add(-0.6, 0.4, -0.6),
                parentA.Pos.XYZ.Add(0.6, 1.4, 0.6),
                new Vec3f(-0.4f, 0.35f, -0.4f),
                new Vec3f(0.4f, 1.0f, 0.4f),
                1.1f, -0.04f, 0.22f, 0.42f, EnumParticleModel.Quad
            );
            burst.VertexFlags = 235;
            parentA.World.SpawnParticles(burst);

            byPlayer?.SendMessage(0,
                $"[Aetherkin] Courtship complete! Your {parentA.GetName()} pair laid a Gen {childGen} Clutch Egg ({FormatMorphLabel(childMorph)} morph)!",
                EnumChatType.Notification);
            return true;
        }

        public static ItemStack BuildStampedEggStack(Block eggBlock, string juvenileCode, string morph, int gen,
            string ownerUid, string ownerName, float scaleBoost, double progress)
        {
            var stack = new ItemStack(eggBlock, 1);
            stack.Attributes.SetString(AttrEggSpecies, juvenileCode ?? "aetherkin:glimmerkit");
            stack.Attributes.SetString(AttrEggMorph, morph ?? "standard");
            stack.Attributes.SetInt(AttrEggGen, Math.Max(2, gen));
            stack.Attributes.SetString(AttrEggOwnerUid, ownerUid ?? "");
            stack.Attributes.SetString(AttrEggOwnerName, ownerName ?? "Keeper");
            stack.Attributes.SetFloat(AttrEggScale, scaleBoost);
            stack.Attributes.SetDouble(AttrEggProgress, progress);
            return stack;
        }

        static BlockPos FindEggPlacementSpot(IBlockAccessor ba, BlockPos center)
        {
            if (ba == null || center == null) return null;
            // Priority 1: directly on top of a crafted aetherkin:nestbed within 6 blocks!
            for (int dx = -6; dx <= 6; dx++)
            {
                for (int dz = -6; dz <= 6; dz++)
                {
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        var p = center.AddCopy(dx, dy, dz);
                        var blk = ba.GetBlock(p);
                        if (blk?.Code?.Path == "nestbed")
                        {
                            var above = p.UpCopy();
                            if (ba.GetBlock(above).Replaceable >= 6000) return above;
                        }
                    }
                }
            }
            // Priority 2: nearest replaceable block over solid ground within 3 blocks
            for (int r = 0; r <= 3; r++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dz = -r; dz <= r; dz++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            var p = center.AddCopy(dx, dy, dz);
                            if (ba.GetBlock(p).Replaceable >= 6000 && ba.GetBlock(p.DownCopy()).SideSolid[BlockFacing.UP.Index])
                                return p;
                        }
                    }
                }
            }
            return null;
        }
    }

    public sealed class BlockAetherEgg : Block
    {
        public override void OnBlockPlaced(IWorldAccessor world, BlockPos blockPos, ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(world, blockPos, byItemStack);
            if (world.Side == EnumAppSide.Server &&
                byItemStack?.Attributes != null &&
                byItemStack.Attributes.HasAttribute(AetherBreeding.AttrEggSpecies) &&
                world.BlockAccessor.GetBlockEntity(blockPos) is BlockEntityAetherEgg be)
            {
                be.ConfigureClutch(
                    byItemStack.Attributes.GetString(AetherBreeding.AttrEggSpecies, "aetherkin:glimmerkit"),
                    byItemStack.Attributes.GetString(AetherBreeding.AttrEggMorph, "standard"),
                    byItemStack.Attributes.GetInt(AetherBreeding.AttrEggGen, 3),
                    byItemStack.Attributes.GetString(AetherBreeding.AttrEggOwnerUid, ""),
                    byItemStack.Attributes.GetString(AetherBreeding.AttrEggOwnerName, "Keeper"),
                    byItemStack.Attributes.GetFloat(AetherBreeding.AttrEggScale, 1.0f),
                    byItemStack.Attributes.GetDouble(AetherBreeding.AttrEggProgress, 0.0)
                );
            }
        }

        public override ItemStack[] GetDrops(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1f)
        {
            if (world.BlockAccessor.GetBlockEntity(pos) is BlockEntityAetherEgg be && !string.IsNullOrEmpty(be.JuvenileSpeciesCode))
            {
                return new[]
                {
                    AetherBreeding.BuildStampedEggStack(this, be.JuvenileSpeciesCode, be.Morph, be.Generation,
                        be.OwnerUid, be.OwnerName, be.ScaleBoost, be.IncubationProgress)
                };
            }
            return base.GetDrops(world, pos, byPlayer, dropQuantityMultiplier);
        }

        public override void GetHeldItemInfo(ItemSlot inSlot, StringBuilder dsc, IWorldAccessor world, bool withDebugInfo)
        {
            base.GetHeldItemInfo(inSlot, dsc, world, withDebugInfo);
            var attr = inSlot?.Itemstack?.Attributes;
            if (attr == null || !attr.HasAttribute(AetherBreeding.AttrEggSpecies)) return;
            string sp = attr.GetString(AetherBreeding.AttrEggSpecies, "");
            string morph = AetherBreeding.FormatMorphLabel(attr.GetString(AetherBreeding.AttrEggMorph, "standard"));
            int gen = attr.GetInt(AetherBreeding.AttrEggGen, 3);
            double pct = GameMath.Clamp(attr.GetDouble(AetherBreeding.AttrEggProgress, 0.0) * 100.0, 0.0, 100.0);
            dsc.AppendLine($"Clutch Lineage: {sp} · Gen {gen} · {morph} Morph");
            dsc.AppendLine($"Incubation: {pct:0}% (place atop a Resonant Nesting Bed for 2× hatch speed)");
        }
    }

    public sealed class BlockEntityAetherEgg : BlockEntity
    {
        public string JuvenileSpeciesCode { get; private set; } = "";
        public string Morph { get; private set; } = "standard";
        public int Generation { get; private set; } = 3;
        public string OwnerUid { get; private set; } = "";
        public string OwnerName { get; private set; } = "Keeper";
        public float ScaleBoost { get; private set; } = 1.0f;
        public double IncubationProgress { get; private set; }
        double lastCheckHours;
        bool hatched;

        public bool IsWarmNested
        {
            get
            {
                if (Api?.World?.BlockAccessor == null) return false;
                var below = Api.World.BlockAccessor.GetBlock(Pos.DownCopy());
                if (below?.Code?.Path == "nestbed") return true;
                foreach (var face in BlockFacing.HORIZONTALS)
                {
                    if (Api.World.BlockAccessor.GetBlock(Pos.AddCopy(face))?.Code?.Path == "nestbed")
                        return true;
                }
                return false;
            }
        }

        public override void Initialize(ICoreAPI api)
        {
            base.Initialize(api);
            if (api.Side == EnumAppSide.Server)
            {
                if (lastCheckHours <= 0.0) lastCheckHours = api.World.Calendar?.TotalHours ?? 0.0;
                RegisterGameTickListener(OnIncubationTick, 3000);
            }
        }

        public void ConfigureClutch(string juvenileCode, string morph, int gen, string ownerUid, string ownerName, float scaleBoost, double progress)
        {
            JuvenileSpeciesCode = juvenileCode ?? "aetherkin:glimmerkit";
            Morph = string.IsNullOrEmpty(morph) ? "standard" : morph;
            Generation = Math.Max(2, gen);
            OwnerUid = ownerUid ?? "";
            OwnerName = string.IsNullOrEmpty(ownerName) ? "Keeper" : ownerName;
            ScaleBoost = GameMath.Clamp(scaleBoost, 0.85f, 1.40f);
            IncubationProgress = GameMath.Clamp(progress, 0.0, 1.0);
            lastCheckHours = Api?.World?.Calendar?.TotalHours ?? 0.0;
            MarkDirty(true);
        }

        void OnIncubationTick(float dt)
        {
            if (hatched || Api?.Side != EnumAppSide.Server || string.IsNullOrEmpty(JuvenileSpeciesCode)) return;
            double nowH = Api.World.Calendar?.TotalHours ?? 0.0;
            double deltaH = Math.Max(0.0, nowH - lastCheckHours);
            lastCheckHours = nowH;
            if (deltaH > 0.0) AdvanceIncubation(deltaH);
        }

        /// <summary>Advances incubation by game hours (2x speed on/beside a Resonant Nesting Bed) and hatches at 100%.</summary>
        public Entity AdvanceIncubation(double deltaGameHours)
        {
            if (hatched || Api?.Side != EnumAppSide.Server || string.IsNullOrEmpty(JuvenileSpeciesCode)) return null;
            double speed = IsWarmNested ? 2.0 : 1.0;
            IncubationProgress = GameMath.Clamp(IncubationProgress + (deltaGameHours * speed) / AetherBreeding.BaseIncubationHours, 0.0, 1.0);
            MarkDirty(true);
            if (IncubationProgress >= 1.0)
            {
                return HatchNow();
            }
            return null;
        }

        public Entity HatchNow()
        {
            if (hatched || Api?.Side != EnumAppSide.Server || string.IsNullOrEmpty(JuvenileSpeciesCode)) return null;
            var et = Api.World.GetEntityType(new AssetLocation(JuvenileSpeciesCode));
            if (et == null) return null;

            hatched = true;
            double nowDay = Api.World.Calendar?.TotalDays ?? 0.0;
            var child = Api.World.ClassRegistry.CreateEntity(et);
            child.Pos.SetPos(Pos.X + 0.5, Pos.Y + 0.1, Pos.Z + 0.5);
            child.WatchedAttributes.SetString(AetherBreeding.AttrMorph, Morph);
            child.WatchedAttributes.SetInt("generation", Generation);
            child.WatchedAttributes.SetFloat(EntityBehaviorAetherGrowth.AttrBaseScale, ScaleBoost);
            child.WatchedAttributes.SetFloat(EntityBehaviorAetherGrowth.AttrScale, ScaleBoost);
            child.WatchedAttributes.SetDouble(EntityBehaviorAetherGrowth.AttrSpawnDay, nowDay);
            child.WatchedAttributes.SetFloat(EntityBehaviorAetherGrowth.AttrFedGrowth, 0f);
            child.WatchedAttributes.SetInt(EntityBehaviorAetherGrowth.AttrElderTier, 0);
            child.WatchedAttributes.SetFloat(EntityBehaviorAetherEcology.AttrSatiety, 0.85f);
            child.WatchedAttributes.SetFloat(EntityBehaviorAetherEcology.AttrEnergy, 0.90f);
            child.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrActivity, "Hatchling");
            if (!string.IsNullOrEmpty(OwnerUid))
            {
                child.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerUid, OwnerUid);
                child.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerName, OwnerName);
                child.WatchedAttributes.SetFloat(EntityBehaviorAetherEcology.AttrTrust, 65f);
                child.WatchedAttributes.SetBool(EntityBehaviorAetherEcology.AttrFollow, true);
                child.Attributes.SetBool("tamed", true);
            }

            Api.World.BlockAccessor.SetBlock(0, Pos);
            Api.World.SpawnEntity(child);
            Api.World.PlaySoundAt(new AssetLocation("game:sounds/block/ceramicbreak"), Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, null, true, 18f);
            AetherVocalizer.EmitCall(child, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 1.0);

            var owner = !string.IsNullOrEmpty(OwnerUid) ? Api.World.PlayerByUid(OwnerUid) as IServerPlayer : null;
            owner?.SendMessage(0,
                $"[Aetherkin] Clutch Egg hatched! A Gen {Generation} {child.GetName()} ({AetherBreeding.FormatMorphLabel(Morph)} morph) has bonded with you!",
                EnumChatType.Notification);
            return child;
        }

        public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
        {
            base.GetBlockInfo(forPlayer, dsc);
            if (string.IsNullOrEmpty(JuvenileSpeciesCode))
            {
                dsc.AppendLine("Unfertilized Decorative Clutch Egg");
                return;
            }
            string nestState = IsWarmNested ? "Warm Nest (2× speed)" : "Normal speed (place on Resonant Nesting Bed for 2×)";
            dsc.AppendLine($"Clutch Lineage: {JuvenileSpeciesCode} · Gen {Generation} · {AetherBreeding.FormatMorphLabel(Morph)} Morph");
            dsc.AppendLine($"Incubation: {(IncubationProgress * 100.0):0}% · {nestState}");
        }

        public override void ToTreeAttributes(ITreeAttribute tree)
        {
            base.ToTreeAttributes(tree);
            tree.SetString("juvSpecies", JuvenileSpeciesCode ?? "");
            tree.SetString("morph", Morph ?? "standard");
            tree.SetInt("gen", Generation);
            tree.SetString("ownerUid", OwnerUid ?? "");
            tree.SetString("ownerName", OwnerName ?? "Keeper");
            tree.SetFloat("scaleBoost", ScaleBoost);
            tree.SetDouble("progress", IncubationProgress);
            tree.SetDouble("lastCheckH", lastCheckHours);
        }

        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
        {
            base.FromTreeAttributes(tree, worldForResolving);
            JuvenileSpeciesCode = tree.GetString("juvSpecies", "");
            Morph = tree.GetString("morph", "standard");
            Generation = tree.GetInt("gen", 3);
            OwnerUid = tree.GetString("ownerUid", "");
            OwnerName = tree.GetString("ownerName", "Keeper");
            ScaleBoost = tree.GetFloat("scaleBoost", 1.0f);
            IncubationProgress = tree.GetDouble("progress", 0.0);
            lastCheckHours = tree.GetDouble("lastCheckH", 0.0);
        }
    }
}
