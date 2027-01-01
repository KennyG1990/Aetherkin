using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Aetherkin
{
    public enum AetherVocalMood
    {
        Random = 0,
        Happy = 1,
        Angry = 2,
        Sad = 3,
        Mating = 4,
        Contact = 5
    }

    public sealed class FamilyVocalSet
    {
        public string[] Random { get; set; } = Array.Empty<string>();
        public string[] Happy { get; set; } = Array.Empty<string>();
        public string[] Angry { get; set; } = Array.Empty<string>();
        public string[] Sad { get; set; } = Array.Empty<string>();
        public string[] Mating { get; set; } = Array.Empty<string>();
        public string[] Contact { get; set; } = Array.Empty<string>();
        public float BasePitch { get; set; } = 1.0f;
        public float JuvenilePitchOffset { get; set; } = 0.28f;
        public float Range { get; set; } = 22f;
    }

    public sealed class VocalizationConfig
    {
        public Dictionary<string, FamilyVocalSet> Families { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> SpeciesFamily { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 6-mood Creature Communication &amp; Call-and-Response Vocalizer (`angry`, `sad`, `happy`, `mating`,
    /// `random`, and family `contact` answer-back calls) driven by `config/aetherkin/vocalizations.json`.
    /// Every family gets a distinct voice &amp; pitch curve (juveniles chirp higher, colossal Elders rumble
    /// deeper), and nearby same-family creatures organically answer each other's calls!
    /// </summary>
    public static class AetherVocalizer
    {
        public const string AttrLastVocalMood = "aetherLastVocalMood";
        public const string AttrLastVocalAtHours = "aetherLastVocalAtHours";

        static VocalizationConfig config = new();
        static readonly Dictionary<long, double> cooldownUntilSec = new();
        static readonly Dictionary<long, (AetherVocalMood Mood, double PlayAtSec)> pendingResponses = new();

        public static void ClearRuntimeState()
        {
            cooldownUntilSec.Clear();
            pendingResponses.Clear();
        }

        public static void LoadConfig(ICoreAPI api)
        {
            ClearRuntimeState();
            if (api == null) return;
            try
            {
                var asset = api.Assets.TryGet(new AssetLocation("aetherkin:config/aetherkin/vocalizations.json"));
                if (asset != null)
                {
                    var loaded = JsonConvert.DeserializeObject<VocalizationConfig>(asset.ToText());
                    if (loaded != null)
                    {
                        config = loaded;
                        api.Logger.Notification("[aetherkin] Loaded vocalization profiles for {0} creature families ({1} species mapped).",
                            config.Families.Count, config.SpeciesFamily.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                api.Logger.Warning("[aetherkin] Could not parse vocalizations.json: {0}", ex.Message);
            }
        }

        public static string GetFamily(string speciesPath)
        {
            if (string.IsNullOrEmpty(speciesPath)) return "";
            return config.SpeciesFamily.TryGetValue(speciesPath, out var fam) ? fam : "";
        }

        public static bool EmitCall(Entity self, AetherVocalMood mood, bool allowFamilyResponse = true, double minCooldownSec = 2.5)
        {
            if (self?.Api?.Side != EnumAppSide.Server || !self.Alive || !AetherkinConfig.Current.EnableVocalizations) return false;
            string sp = self.Code?.Path ?? "";
            string family = GetFamily(sp);
            if (string.IsNullOrEmpty(family) || !config.Families.TryGetValue(family, out var set)) return false;

            double nowSec = self.World.ElapsedMilliseconds / 1000.0;
            if (cooldownUntilSec.TryGetValue(self.EntityId, out double cd) && nowSec < cd)
                return false;

            string[] pool = mood switch
            {
                AetherVocalMood.Angry => set.Angry,
                AetherVocalMood.Sad => set.Sad,
                AetherVocalMood.Happy => set.Happy,
                AetherVocalMood.Mating => set.Mating,
                AetherVocalMood.Contact => set.Contact?.Length > 0 ? set.Contact : set.Random,
                _ => set.Random
            };
            if (pool == null || pool.Length == 0) pool = set.Random;
            if (pool == null || pool.Length == 0) return false;

            var rand = self.World.Rand;
            string soundPath = pool[rand.Next(pool.Length)];
            if (string.IsNullOrWhiteSpace(soundPath)) return false;

            // Organic pitch scaling: juveniles chirp higher; colossal Indeterminate Elders rumble deeper; mood nudges inflection!
            var eco = self.GetBehavior<EntityBehaviorAetherEcology>();
            float scale = Math.Max(0.7f, self.WatchedAttributes.GetFloat("aetherScale", 1.0f));
            float pitch = set.BasePitch;
            if (eco != null && eco.IsJuvenile) pitch += set.JuvenilePitchOffset;
            pitch -= GameMath.Clamp((scale - 1.0f) * 0.11f, 0f, 0.34f);
            pitch += mood switch
            {
                AetherVocalMood.Happy => 0.11f,
                AetherVocalMood.Angry => -0.10f,
                AetherVocalMood.Sad => -0.14f,
                AetherVocalMood.Mating => 0.06f,
                _ => 0f
            };
            pitch += (float)(rand.NextDouble() * 0.12 - 0.06);
            pitch = GameMath.Clamp(pitch, 0.45f, 1.85f);

            float vol = mood == AetherVocalMood.Angry || mood == AetherVocalMood.Mating ? 1.0f : 0.78f;
            float range = set.Range + (mood == AetherVocalMood.Angry || mood == AetherVocalMood.Mating ? 10f : 0f);

            self.World.PlaySoundAt(new AssetLocation(soundPath), self, null, pitch, range, vol);
            cooldownUntilSec[self.EntityId] = nowSec + minCooldownSec;
            self.WatchedAttributes.SetString(AttrLastVocalMood, mood.ToString().ToLowerInvariant());
            self.WatchedAttributes.SetDouble(AttrLastVocalAtHours, self.World.Calendar?.TotalHours ?? 0.0);

            // Social call-and-response: alert nearby kin within 28 blocks to answer back naturally 0.9-2.2s later!
            if (allowFamilyResponse && mood is AetherVocalMood.Random or AetherVocalMood.Happy or AetherVocalMood.Mating or AetherVocalMood.Contact)
            {
                TriggerFamilyResponse(self, family, mood, nowSec);
            }
            return true;
        }

        static void TriggerFamilyResponse(Entity caller, string family, AetherVocalMood callerMood, double nowSec)
        {
            var nearby = caller.World.GetEntitiesAround(caller.Pos.XYZ, 28f, 18f, e =>
                e != null && e.Alive && e.EntityId != caller.EntityId &&
                string.Equals(GetFamily(e.Code?.Path), family, StringComparison.OrdinalIgnoreCase));

            if (nearby == null || nearby.Length == 0) return;

            var responder = nearby[caller.World.Rand.Next(nearby.Length)];
            if (pendingResponses.ContainsKey(responder.EntityId)) return;

            AetherVocalMood replyMood = callerMood == AetherVocalMood.Mating
                ? AetherVocalMood.Mating
                : AetherVocalMood.Contact;
            double delay = 0.9 + caller.World.Rand.NextDouble() * 1.3;
            pendingResponses[responder.EntityId] = (replyMood, nowSec + delay);
        }

        /// <summary>Called periodically from EntityAetherBase server tick to handle queued call-responses &amp; ambient mood calls.</summary>
        public static void OnServerTick(Entity self, float dt, ref float vocalTimer)
        {
            if (self?.Api?.Side != EnumAppSide.Server || !self.Alive) return;

            double nowSec = self.World.ElapsedMilliseconds / 1000.0;
            if (pendingResponses.TryGetValue(self.EntityId, out var pending) && nowSec >= pending.PlayAtSec)
            {
                pendingResponses.Remove(self.EntityId);
                EmitCall(self, pending.Mood, allowFamilyResponse: false, minCooldownSec: 3.0);
                return;
            }

            vocalTimer -= dt;
            if (vocalTimer > 0f) return;
            vocalTimer = 14f + (float)self.World.Rand.NextDouble() * 20f;

            // Choose contextually natural mood:
            // 1. Provoked -> Angry warning
            if (AetherElementalAttacks.GetActiveProvokedTarget(self) != null)
            {
                EmitCall(self, AetherVocalMood.Angry, allowFamilyResponse: false, minCooldownSec: 4.5);
                return;
            }

            var eco = self.GetBehavior<EntityBehaviorAetherEcology>();
            var hp = self.GetBehavior<Vintagestory.GameContent.EntityBehaviorHealth>();
            float hpRatio = hp != null && hp.MaxHealth > 0 ? hp.Health / hp.MaxHealth : 1f;

            // 2. Wounded or hungry -> Sad / distressed whine
            if (hpRatio < 0.35f || (eco != null && eco.Satiety < 0.24f))
            {
                if (self.World.Rand.NextDouble() < 0.65)
                {
                    EmitCall(self, AetherVocalMood.Sad, allowFamilyResponse: true, minCooldownSec: 9.0);
                }
                return;
            }

            // 3. Well-fed adult near same-family adult -> Courtship / Mating duet call!
            if (eco != null && !eco.IsJuvenile && eco.Satiety >= 0.72f && self.World.Rand.NextDouble() < 0.32)
            {
                string fam = GetFamily(self.Code?.Path);
                var mate = self.World.GetEntitiesAround(self.Pos.XYZ, 20f, 12f, e =>
                    e != null && e.Alive && e.EntityId != self.EntityId &&
                    string.Equals(GetFamily(e.Code?.Path), fam, StringComparison.OrdinalIgnoreCase) &&
                    !(e.GetBehavior<EntityBehaviorAetherEcology>()?.IsJuvenile ?? true));
                if (mate != null && mate.Length > 0)
                {
                    EmitCall(self, AetherVocalMood.Mating, allowFamilyResponse: true, minCooldownSec: 18.0);
                    return;
                }
            }

            // 4. Bonded & high satiety -> Occasional Happy trill, else Random ambient call-and-response!
            if (eco != null && eco.IsBonded && eco.Satiety >= 0.70f && self.World.Rand.NextDouble() < 0.35)
            {
                EmitCall(self, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 10.0);
            }
            else if (self.World.Rand.NextDouble() < 0.45)
            {
                EmitCall(self, AetherVocalMood.Random, allowFamilyResponse: true, minCooldownSec: 10.0);
            }
        }

        public static void OnDespawn(long entityId)
        {
            cooldownUntilSec.Remove(entityId);
            pendingResponses.Remove(entityId);
        }
    }
}
