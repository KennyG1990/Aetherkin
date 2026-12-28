using System;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Aetherkin
{
    /// <summary>
    /// Logical creature ecology, diets, feeding, Resonance Prism bonding, Stage I -> Stage II live Ascension,
    /// non-lethal partner perks, and Society Sim behavioral directive execution for all Aetherkin.
    /// </summary>
    public sealed class EntityBehaviorAetherEcology : EntityBehavior
    {
        public const string AttrSatiety = "aetherSatiety";
        public const string AttrEnergy = "aetherEnergy";
        public const string AttrTrust = "aetherTrust";
        public const string AttrOwnerUid = "aetherOwnerUid";
        public const string AttrOwnerName = "aetherOwnerName";
        public const string AttrFollow = "aetherFollow";
        public const string AttrActivity = "aetherActivity";
        public const string AttrLastHarvestDay = "aetherLastHarvestDay";
        public const string AttrDirective = "aetherDirective";
        public const string AttrDirectiveX = "aetherDirectiveX";
        public const string AttrDirectiveY = "aetherDirectiveY";
        public const string AttrDirectiveZ = "aetherDirectiveZ";
        public const string AttrDirectiveUntil = "aetherDirectiveUntil";

        string[] dietKeywords = Array.Empty<string>();
        string dietDisplay = "Berries & Quartz";
        string ascendsTo;
        string ascendCatalyst = "aetherkin:resonanceprism-brass";
        string perkKind = "none";
        string circadian = "diurnal"; // diurnal | crepuscular | nocturnal | all
        int bondTrustNeeded = 60;
        bool isJuvenile;
        bool mountainCoiler;

        float tickAccum;
        Vec3d peakAnchor;

        public string[] DietKeywords => dietKeywords;
        public string DietDisplay => dietDisplay;
        public float Satiety => entity.WatchedAttributes.GetFloat(AttrSatiety, 0.72f);
        public float Energy => entity.WatchedAttributes.GetFloat(AttrEnergy, 0.85f);
        public float Trust => entity.WatchedAttributes.GetFloat(AttrTrust, 0f);
        public string OwnerUid => entity.WatchedAttributes.GetString(AttrOwnerUid, "");
        public string OwnerName => entity.WatchedAttributes.GetString(AttrOwnerName, "");
        public bool IsBonded => !string.IsNullOrEmpty(OwnerUid);
        public bool IsFollowing => entity.WatchedAttributes.GetBool(AttrFollow, true);
        public bool IsJuvenile => isJuvenile;
        public bool IsMountainCoiler => mountainCoiler;
        public string Activity => entity.WatchedAttributes.GetString(AttrActivity, "Exploring");

        public EntityBehaviorAetherEcology(Entity entity) : base(entity) { }

        public override string PropertyName() => "aetherecology";

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            if (attributes != null)
            {
                dietKeywords = attributes["dietKeywords"].AsArray(Array.Empty<string>());
                dietDisplay = attributes["dietDisplay"].AsString("Wild Forage");
                ascendsTo = attributes["ascendsTo"].AsString(null);
                ascendCatalyst = attributes["ascendCatalyst"].AsString("aetherkin:resonanceprism-brass");
                perkKind = attributes["perkKind"].AsString("none");
                circadian = attributes["circadian"].AsString("diurnal");
                bondTrustNeeded = attributes["bondTrustNeeded"].AsInt(60);
                isJuvenile = attributes["isJuvenile"].AsBool(false);
                mountainCoiler = attributes["mountainCoiler"].AsBool(false);
            }

            if (entity.Api.Side == EnumAppSide.Server)
            {
                if (!entity.WatchedAttributes.HasAttribute(AttrSatiety))
                {
                    entity.WatchedAttributes.SetFloat(AttrSatiety, 0.65f + (float)entity.World.Rand.NextDouble() * 0.25f);
                    entity.WatchedAttributes.SetFloat(AttrEnergy, 0.75f + (float)entity.World.Rand.NextDouble() * 0.20f);
                    entity.WatchedAttributes.SetFloat(AttrTrust, 0f);
                    entity.WatchedAttributes.SetString(AttrActivity, mountainCoiler ? "Seeking mountain peak" : "Foraging");
                }
            }
        }

        /// <summary>Accepts a logical behavioral directive from Society Sim / Kin &amp; Craft.</summary>
        public void ApplySocietyDirective(string directive, double tx, double ty, double tz, double durationHours)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            double until = (entity.World.Calendar?.TotalHours ?? 0.0) + Math.Max(0.25, durationHours);
            entity.WatchedAttributes.SetString(AttrDirective, directive ?? "");
            entity.WatchedAttributes.SetDouble(AttrDirectiveX, tx);
            entity.WatchedAttributes.SetDouble(AttrDirectiveY, ty);
            entity.WatchedAttributes.SetDouble(AttrDirectiveZ, tz);
            entity.WatchedAttributes.SetDouble(AttrDirectiveUntil, until);
            entity.WatchedAttributes.SetString(AttrActivity, FormatDirectiveLabel(directive));
        }

        public bool TryGetActiveDirective(out string directive, out Vec3d target)
        {
            directive = entity.WatchedAttributes.GetString(AttrDirective, "");
            target = null;
            if (string.IsNullOrEmpty(directive)) return false;
            double until = entity.WatchedAttributes.GetDouble(AttrDirectiveUntil, 0.0);
            double now = entity.World.Calendar?.TotalHours ?? 0.0;
            if (now > until)
            {
                entity.WatchedAttributes.SetString(AttrDirective, "");
                return false;
            }
            target = new Vec3d(
                entity.WatchedAttributes.GetDouble(AttrDirectiveX, entity.Pos.X),
                entity.WatchedAttributes.GetDouble(AttrDirectiveY, entity.Pos.Y),
                entity.WatchedAttributes.GetDouble(AttrDirectiveZ, entity.Pos.Z)
            );
            return true;
        }

        public Vec3d GetOrFindMountainPeakAnchor()
        {
            if (peakAnchor != null) return peakAnchor;
            var ba = entity.World?.BlockAccessor;
            if (ba == null) return entity.Pos.XYZ;

            // Sample surrounding 64-block radius in 8-block steps to find the tallest local peak to coil around!
            int cx = (int)Math.Floor(entity.Pos.X);
            int cz = (int)Math.Floor(entity.Pos.Z);
            int bestX = cx, bestZ = cz;
            int bestY = ba.GetTerrainMapheightAt(new BlockPos(cx, 0, cz));
            for (int dx = -64; dx <= 64; dx += 8)
            {
                for (int dz = -64; dz <= 64; dz += 8)
                {
                    int h = ba.GetTerrainMapheightAt(new BlockPos(cx + dx, 0, cz + dz));
                    if (h > bestY)
                    {
                        bestY = h;
                        bestX = cx + dx;
                        bestZ = cz + dz;
                    }
                }
            }
            peakAnchor = new Vec3d(bestX + 0.5, bestY + 1.0, bestZ + 0.5);
            return peakAnchor;
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive || entity.Api.Side != EnumAppSide.Server) return;

            tickAccum += dt;
            if (tickAccum < 2.0f) return;
            float elapsed = tickAccum;
            tickAccum = 0f;

            // 1. Update realistic physiological metabolism (hunger + circadian energy)
            float sat = GameMath.Clamp(Satiety - elapsed * 0.00045f, 0f, 1f);
            float hour = entity.World.Calendar?.HourOfDay ?? 12f;
            bool restHours = circadian switch
            {
                "diurnal" => hour < 5.5f || hour > 21.0f,
                "nocturnal" => hour > 7.5f && hour < 18.0f,
                "crepuscular" => hour > 10.5f && hour < 15.5f,
                _ => false
            };
            float eng = GameMath.Clamp(Energy + (restHours ? 0.004f : -0.0008f) * elapsed, 0.1f, 1f);
            entity.WatchedAttributes.SetFloat(AttrSatiety, sat);
            entity.WatchedAttributes.SetFloat(AttrEnergy, eng);

            // 2. Wild natural grazing when hungry in preferred habitat so wild creatures self-sustain & grow
            if (sat < 0.25f && entity.World.Rand.NextDouble() < 0.08)
            {
                entity.WatchedAttributes.SetFloat(AttrSatiety, Math.Min(1f, sat + 0.35f));
                entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(0.35f);
            }

            // 3. Determine logical current activity (Society Sim directive -> Bonded Follow -> Mountain Coil -> Need state)
            if (TryGetActiveDirective(out string dir, out Vec3d dirTarget))
            {
                entity.WatchedAttributes.SetString(AttrActivity, FormatDirectiveLabel(dir));
                SteerGroundToward(dirTarget, speed: 0.025);
            }
            else if (IsBonded && IsFollowing && entity.Properties.Habitat != EnumHabitat.Air)
            {
                var owner = entity.World.PlayerByUid(OwnerUid)?.Entity;
                if (owner != null && owner.Pos.Dimension == entity.Pos.Dimension)
                {
                    double dist = entity.Pos.DistanceTo(owner.Pos);
                    if (dist > 4.5 && dist < 42.0)
                    {
                        SteerGroundToward(owner.Pos.XYZ, speed: 0.032);
                        entity.WatchedAttributes.SetString(AttrActivity, $"Following {OwnerName}");
                        return;
                    }
                }
                entity.WatchedAttributes.SetString(AttrActivity, sat < 0.35f ? "Hungry · Seeking food" : "At ease beside bond");
            }
            else if (mountainCoiler)
            {
                entity.WatchedAttributes.SetString(AttrActivity, "Coiling around mountain summit");
            }
            else if (sat < 0.35f)
            {
                entity.WatchedAttributes.SetString(AttrActivity, $"Foraging ({dietDisplay})");
            }
            else if (restHours)
            {
                entity.WatchedAttributes.SetString(AttrActivity, "Resting");
            }
            else
            {
                entity.WatchedAttributes.SetString(AttrActivity, entity.Properties.Habitat == EnumHabitat.Air ? "Riding thermals" : "Roaming territory");
            }
        }

        void SteerGroundToward(Vec3d target, double speed)
        {
            if (target == null || entity.Properties.Habitat == EnumHabitat.Air) return;
            double dx = target.X - entity.Pos.X;
            double dz = target.Z - entity.Pos.Z;
            double horiz = Math.Sqrt(dx * dx + dz * dz);
            if (horiz < 2.2) return;
            entity.Pos.Yaw = (float)Math.Atan2(dx, dz);
            entity.Pos.Motion.X = (dx / horiz) * speed;
            entity.Pos.Motion.Z = (dz / horiz) * speed;
        }

        public override void OnInteract(EntityAgent byEntity, ItemSlot slot, Vec3d hitPosition, EnumInteractMode mode, ref EnumHandling handled)
        {
            if (mode != EnumInteractMode.Interact || !entity.Alive) return;
            var player = (byEntity as EntityPlayer)?.Player as IServerPlayer;
            if (entity.Api.Side != EnumAppSide.Server || player == null) return;

            var stack = slot?.Itemstack;
            string itemCode = stack?.Collectible?.Code?.ToString() ?? "";

            // 1. Live Stage I -> Stage II Ascension!
            if (isJuvenile && !string.IsNullOrEmpty(ascendsTo) && stack != null && MatchesCatalyst(itemCode))
            {
                if (!IsBonded)
                {
                    player.SendMessage(0, $"[Aetherkin] Bond with this {entity.GetName()} using a Copper Resonance Prism before Ascension.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (TryAscend(player, slot))
                {
                    handled = EnumHandling.PreventDefault;
                    return;
                }
            }

            // 2. Resonance Prism Attunement / Bonding!
            if (itemCode.StartsWith("aetherkin:resonanceprism-", StringComparison.Ordinal))
            {
                HandlePrismInteract(player, itemCode);
                handled = EnumHandling.PreventDefault;
                return;
            }

            // 3. Diet-Aware Hand-Feeding (builds Trust, restores Satiety, accelerates dynamic Growth!)
            if (stack != null && MatchesDiet(stack))
            {
                HandleFeed(player, slot);
                handled = EnumHandling.PreventDefault;
                return;
            }

            // 4. Empty-Hand Interaction on Bonded Companions: Sneak = Follow/Stay toggle; Normal = Ethical Perk Harvest!
            if (stack == null && IsBonded && OwnerUid == player.PlayerUID)
            {
                if (byEntity.Controls.Sneak)
                {
                    bool nextFollow = !IsFollowing;
                    entity.WatchedAttributes.SetBool(AttrFollow, nextFollow);
                    player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is now {(nextFollow ? "following you" : "staying here")}.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (TryGrantEthicalPerk(player, byEntity))
                {
                    handled = EnumHandling.PreventDefault;
                    return;
                }
            }
        }

        bool MatchesDiet(ItemStack stack)
        {
            if (stack?.Collectible == null) return false;
            string code = stack.Collectible.Code?.Path?.ToLowerInvariant() ?? "";
            var nut = stack.Collectible.NutritionProps;
            for (int i = 0; i < dietKeywords.Length; i++)
            {
                string kw = dietKeywords[i];
                if (code.Contains(kw, StringComparison.Ordinal)) return true;
                if (nut != null)
                {
                    if (kw == "meat" && nut.FoodCategory == EnumFoodCategory.Protein) return true;
                    if (kw == "fruit" && nut.FoodCategory == EnumFoodCategory.Fruit) return true;
                    if (kw == "vegetable" && nut.FoodCategory == EnumFoodCategory.Vegetable) return true;
                    if (kw == "grain" && nut.FoodCategory == EnumFoodCategory.Grain) return true;
                }
            }
            return false;
        }

        bool MatchesCatalyst(string itemCode)
        {
            if (string.IsNullOrEmpty(itemCode)) return false;
            if (itemCode == ascendCatalyst) return true;
            // Brass Prism also works as a universal Ascension catalyst alongside species collars/harnesses
            return itemCode == "aetherkin:resonanceprism-brass";
        }

        void HandleFeed(IServerPlayer player, ItemSlot slot)
        {
            slot.TakeOut(1);
            slot.MarkDirty();

            float newSat = Math.Min(1.0f, Satiety + 0.38f);
            float newTrust = Math.Min(100f, Trust + 22f);
            entity.WatchedAttributes.SetFloat(AttrSatiety, newSat);
            entity.WatchedAttributes.SetFloat(AttrTrust, newTrust);
            entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(1.0f);

            SpawnBurst(ColorUtil.ToRgba(220, 128, 250, 232), 14);
            entity.World.PlaySoundAt(new AssetLocation("game:sounds/player/eat"), entity, null, true, 12f);

            string bondHint = IsBonded
                ? $"Satiety {(int)(newSat * 100)}% — growing stronger!"
                : newTrust >= bondTrustNeeded
                    ? $"Trust {(int)newTrust}/100 — ready to bond with a Resonance Prism!"
                    : $"Trust {(int)newTrust}/{bondTrustNeeded} (favorite diet: {dietDisplay}).";
            player.SendMessage(0, $"[Aetherkin] Fed {entity.GetName()}. {bondHint}", EnumChatType.Notification);
        }

        void HandlePrismInteract(IServerPlayer player, string prismCode)
        {
            bool isBrass = prismCode.EndsWith("-brass", StringComparison.Ordinal);
            if (!isJuvenile && !isBrass && bondTrustNeeded >= 80)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} needs a Brass Resonance Prism to hold its full adult resonance.", EnumChatType.Notification);
                return;
            }
            if (IsBonded && OwnerUid == player.PlayerUID)
            {
                player.SendMessage(0, $"[Aetherkin] Your prism hums warmly in tune with {entity.GetName()} ({Activity}).", EnumChatType.Notification);
                SpawnBurst(ColorUtil.ToRgba(220, 96, 244, 255), 12);
                return;
            }
            if (Trust < bondTrustNeeded)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} isn't ready to bond yet (Trust {(int)Trust}/{bondTrustNeeded}). Offer: {dietDisplay}.", EnumChatType.Notification);
                return;
            }

            entity.WatchedAttributes.SetString(AttrOwnerUid, player.PlayerUID);
            entity.WatchedAttributes.SetString(AttrOwnerName, player.PlayerName);
            entity.WatchedAttributes.SetBool(AttrFollow, true);
            entity.WatchedAttributes.SetInt("generation", Math.Max(2, entity.WatchedAttributes.GetInt("generation", 0)));
            entity.Attributes.SetBool("tamed", true);

            SpawnBurst(ColorUtil.ToRgba(240, 86, 252, 248), 28);
            entity.World.PlaySoundAt(new AssetLocation("game:sounds/effect/translocate-active"), entity, null, true, 16f);
            player.SendMessage(0, $"[Aetherkin] Resonance Bond formed with {entity.GetName()}! (Sneak + right-click to toggle Follow/Stay.)", EnumChatType.Notification);
        }

        bool TryAscend(IServerPlayer player, ItemSlot slot)
        {
            var adultType = entity.World.GetEntityType(new AssetLocation(ascendsTo));
            if (adultType == null) return false;

            var adult = entity.World.ClassRegistry.CreateEntity(adultType);
            adult.Pos.SetFrom(entity.Pos);
            adult.WatchedAttributes.SetString(AttrOwnerUid, OwnerUid);
            adult.WatchedAttributes.SetString(AttrOwnerName, OwnerName);
            adult.WatchedAttributes.SetFloat(AttrTrust, 100f);
            adult.WatchedAttributes.SetFloat(AttrSatiety, 1.0f);
            adult.WatchedAttributes.SetInt("generation", Math.Max(2, entity.WatchedAttributes.GetInt("generation", 0)));
            adult.Attributes.SetBool("tamed", true);

            if (slot.Itemstack?.Collectible?.Code?.ToString() != "aetherkin:resonanceprism-brass")
            {
                slot.TakeOut(1);
                slot.MarkDirty();
            }

            SpawnBurst(ColorUtil.ToRgba(255, 164, 255, 246), 42);
            entity.World.PlaySoundAt(new AssetLocation("game:sounds/effect/translocate-active"), entity, null, true, 20f);
            entity.Die(EnumDespawnReason.Removed, null);
            entity.World.SpawnEntity(adult);
            player.SendMessage(0, $"[Aetherkin] Ascension complete! Your companion has matured into {adult.GetName()}!", EnumChatType.Notification);
            return true;
        }

        bool TryGrantEthicalPerk(IServerPlayer player, EntityAgent byEntity)
        {
            if (perkKind == "none") return false;
            double nowDay = entity.World.Calendar?.TotalDays ?? 0.0;
            double lastDay = entity.WatchedAttributes.GetDouble(AttrLastHarvestDay, -99.0);
            if (nowDay - lastDay < 0.85) return false;
            if (Satiety < 0.40f)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is too hungry ({dietDisplay}) to share a gift right now.", EnumChatType.Notification);
                return true;
            }

            bool granted = false;
            string giftText = null;
            switch (perkKind)
            {
                case "rift_calm":
                {
                    double stab = byEntity.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    byEntity.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + 0.12));
                    GiveItem(player, "aetherkin:fox-phasetuft", 1);
                    giftText = "calmed the temporal air (+12% stability) and shed a Phase-Tuft Fur";
                    granted = true;
                    break;
                }
                case "garden_mushrooms":
                    granted = GiveItem(player, "aetherkin:moss-sporecap", 2) || GiveItem(player, "game:mushroom-bolete-normal", 2);
                    giftText = "shared 2 luminous Spore-Cap Clusters from its living carapace";
                    break;
                case "forge_warmth":
                    granted = GiveItem(player, "aetherkin:kiln-embercoal", 2) || GiveItem(player, "game:charcoal", 2);
                    giftText = "warmed your hands and shed 2 glowing Ember-Core Coals";
                    break;
                case "luminous_silk":
                    granted = GiveItem(player, "aetherkin:moth-silk", 2) || GiveItem(player, "game:flaxfibers", 2);
                    giftText = "shed 2 bundles of Luminous Moth-Silk";
                    break;
                case "quartz_shed":
                {
                    string sp = entity.Code?.Path ?? "";
                    string mat = sp == "sovereignwyrm" ? "aetherkin:lung-jadescale" : "aetherkin:prism-shard";
                    granted = GiveItem(player, mat, 2) || GiveItem(player, "game:clearquartz", 1);
                    giftText = sp == "sovereignwyrm"
                        ? "shed 2 resonant Royal Jade Scales"
                        : "shed 2 luminous Amethyst Prism Shards";
                    break;
                }
                case "wind_gift":
                {
                    string sp = entity.Code?.Path ?? "";
                    string mat = sp is "tidehound" or "kelppup"
                        ? "aetherkin:tide-coralfrill"
                        : sp is "galewingmanta" or "driftray"
                            ? "aetherkin:manta-spur"
                            : "aetherkin:lung-jadescale";
                    granted = GiveItem(player, mat, 2) || GiveItem(player, "game:feather", 2);
                    giftText = "shared 2 resonant molted materials with you";
                    break;
                }
            }

            if (granted)
            {
                entity.WatchedAttributes.SetDouble(AttrLastHarvestDay, nowDay);
                SpawnBurst(ColorUtil.ToRgba(235, 248, 232, 134), 18);
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} {giftText}.", EnumChatType.Notification);
                return true;
            }
            return false;
        }

        bool GiveItem(IServerPlayer player, string code, int qty)
        {
            var obj = (CollectibleObject)entity.World.GetItem(new AssetLocation(code)) ?? entity.World.GetBlock(new AssetLocation(code));
            if (obj == null) return false;
            var stack = new ItemStack(obj, qty);
            if (!player.InventoryManager.TryGiveItemstack(stack, true))
            {
                entity.World.SpawnItemEntity(stack, entity.Pos.XYZ.Add(0, 0.6, 0));
            }
            return true;
        }

        void SpawnBurst(int rgba, int count)
        {
            var p = new SimpleParticleProperties(
                count, count + 4, rgba,
                entity.Pos.XYZ.Add(-0.5, 0.3, -0.5),
                entity.Pos.XYZ.Add(0.5, 1.1, 0.5),
                new Vec3f(-0.4f, 0.3f, -0.4f),
                new Vec3f(0.4f, 1.1f, 0.4f),
                0.95f, -0.05f, 0.18f, 0.36f, EnumParticleModel.Quad
            );
            p.VertexFlags = 225;
            p.SelfPropelled = true;
            entity.World.SpawnParticles(p);
        }

        static string FormatDirectiveLabel(string dir) => dir switch
        {
            "coil_peak" => "Mountain-Coiling (Society Sim)",
            "visit_village_hearth" => "Visiting village hearth (Society Sim)",
            "forage" => "Foraging preferred flora (Society Sim)",
            "patrol_perimeter" => "Patrolling settlement ridge (Society Sim)",
            "avoid_village" => "Soaring clear of settlement (Society Sim)",
            "roost" => "Roosting peacefully (Society Sim)",
            _ => string.IsNullOrEmpty(dir) ? "Exploring" : dir
        };

        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            infotext.AppendLine($"Diet: {dietDisplay} · Satiety {(int)(Satiety * 100)}%");
            if (IsBonded)
            {
                string mode = entity.Properties.Habitat == EnumHabitat.Air ? "Bonded Mount" : (IsFollowing ? "Following" : "Staying");
                infotext.AppendLine($"Bonded to {OwnerName} ({mode}) · {Activity}");
            }
            else
            {
                infotext.AppendLine($"Wild · Trust {(int)Trust}/{bondTrustNeeded} · {Activity}");
            }
        }
    }
}
