using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Complete player- and server-facing configuration for Aetherkin (persisted to ModConfig/AetherkinConfig.json,
    /// synced to multiplayer clients, and editable live through the native in-game Config Menu).
    /// </summary>
    public sealed class AetherkinConfig
    {
        public const string FileName = "AetherkinConfig.json";

        public sealed record SpeciesMeta(string Code, string DisplayName, bool IsRideable, bool IsFlyer, bool IsDragon, bool IsJuvenile);

        /// <summary>Authoritative catalog of all 33 Aetherkin species.</summary>
        public static readonly SpeciesMeta[] AllSpecies =
        {
            // Great Dragons & Wyverns (rideable sky mounts)
            new("sovereignwyrm",    "Sovereign Wyrm",       true,  true,  true,  false),
            new("aurelung",         "Aurelung",             true,  true,  true,  false),
            new("prismwyvern",      "Prism Wyvern",         true,  true,  true,  false),
            new("borealdragon",     "Boreal Dragon",        true,  true,  true,  false),
            new("siroccodrake",     "Sirocco Drake",        true,  true,  true,  false),
            new("tempestleviathan", "Tempest Leviathan",    true,  true,  true,  false),
            new("pyroclastwyvern",  "Pyroclast Wyvern",     true,  true,  true,  false),
            // Non-dragon flying mounts
            new("galewingmanta",    "Galewing Manta",       true,  true,  false, false),
            new("lumenmoth",        "Lumenmoth",            true,  true,  false, false),
            new("glacierstrigid",   "Glacier Strigid",      true,  true,  false, false),
            new("canopystag",       "Canopy Stag-Drake",    true,  true,  false, false),
            // Land & amphibious mounts
            new("kilndrake",        "Kiln Drake",           true,  false, false, false),
            new("quartzback",       "Quartzback",           true,  false, false, false),
            new("bogstalker",       "Bogstalker",           true,  false, false, false),
            // Non-rideable adult companions
            new("chronofox",        "Chronofox",            false, false, false, false),
            new("mossback",         "Mossback",             false, false, false, false),
            new("tidehound",        "Tidehound",            false, false, false, false),
            // Stage I juveniles
            new("cloudling",        "Cloudling",            false, true,  false, true),
            new("driftray",         "Driftray",             false, true,  false, true),
            new("rimeowlet",        "Rime Owlet",           false, true,  false, true),
            new("quartzhatchling",  "Quartz Hatchling",     false, false, false, true),
            new("cindernewt",       "Cinder Newt",          false, false, false, true),
            new("cinderwhelp",      "Cinder Whelp",         false, false, false, true),
            new("silkgrub",         "Silkgrub",             false, false, false, true),
            new("glimmerkit",       "Glimmerkit",           false, false, false, true),
            new("kelppup",          "Kelp Pup",             false, false, false, true),
            new("pebbleshell",      "Pebble Shell",         false, false, false, true),
            new("geodekit",         "Geode Kit",            false, false, false, true),
            new("frostling",        "Frostling",            false, false, false, true),
            new("duneskink",        "Dune Skink",           false, false, false, true),
            new("tidenewt",         "Tide Newt",            false, false, false, true),
            new("mireling",         "Mireling",             false, false, false, true),
            new("bramblekit",       "Bramble Kit",          false, false, false, true),
        };

        public static readonly SpeciesMeta[] RideableSpecies = Array.FindAll(AllSpecies, s => s.IsRideable);
        public static readonly SpeciesMeta[] AdultSpecies = Array.FindAll(AllSpecies, s => !s.IsJuvenile);
        public static readonly SpeciesMeta[] JuvenileSpecies = Array.FindAll(AllSpecies, s => s.IsJuvenile);

        static readonly Dictionary<string, SpeciesMeta> MetaByCode = BuildMetaMap();
        static readonly Dictionary<string, SpawnBaseline> SpawnBaselines = new(StringComparer.OrdinalIgnoreCase);
        static AetherkinConfig current = CreateDefault();

        public static AetherkinConfig Current => current;

        static Dictionary<string, SpeciesMeta> BuildMetaMap()
        {
            var map = new Dictionary<string, SpeciesMeta>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in AllSpecies) map[s.Code] = s;
            return map;
        }

        // --- 1. Spawning ---
        public bool EnableSpawning { get; set; } = true;
        public float SpawnRateMultiplier { get; set; } = 1.0f;
        public float WorldgenSpawnMultiplier { get; set; } = 1.0f;
        public float RuntimeSpawnMultiplier { get; set; } = 1.0f;
        public int MaxGlobalAetherkinRuntimeCap { get; set; } = 16;
        public bool AllowJuvenileSpawns { get; set; } = true;
        public bool AllowDragonSpawns { get; set; } = true;
        public float RareCoatChance { get; set; } = 0.06f;
        public Dictionary<string, bool> SpeciesSpawningEnabled { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // --- 2. Riding & Mounts ---
        public bool AllowRiding { get; set; } = true;
        public bool AllowFlyingMounts { get; set; } = true;
        public bool AllowLandMounts { get; set; } = true;
        public bool RequireBondToRide { get; set; } = true;
        public float MaxMountDistanceBlocks { get; set; } = 4.5f;
        public float MountSpeedMultiplier { get; set; } = 1.0f;
        public bool AllowRiderMountAttack { get; set; } = true;
        public float RiderMeleeCooldownSeconds { get; set; } = 1.5f;
        public float RiderAttackCooldownSeconds { get; set; } = 5.0f;
        public bool AllowMountAttackPvP { get; set; } = false;
        public Dictionary<string, bool> RideableSpeciesEnabled { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // --- 3. Taming, Growth & Ecology ---
        public float TrustGainMultiplier { get; set; } = 1.0f;
        public float GrowthSpeedMultiplier { get; set; } = 1.0f;
        public bool EnableIndeterminateDragonGrowth { get; set; } = true;
        public bool EnableBreeding { get; set; } = true;
        public bool EnableRareCoatInheritance { get; set; } = true;
        public bool EnableEthicalPerks { get; set; } = true;

        // --- 4. Combat, Weather & Atmosphere ---
        public bool EnableNaturalElementalRetaliation { get; set; } = true;
        public bool EnableCreatureWeatherEffects { get; set; } = true;
        public bool EnableVocalizations { get; set; } = true;
        public bool EnableFlyerSleep { get; set; } = true;

        public static AetherkinConfig CreateDefault()
        {
            var cfg = new AetherkinConfig();
            cfg.EnsureDefaultsAndClamp();
            return cfg;
        }

        public AetherkinConfig Clone()
        {
            string json = JsonConvert.SerializeObject(this);
            var copy = JsonConvert.DeserializeObject<AetherkinConfig>(json) ?? CreateDefault();
            copy.EnsureDefaultsAndClamp();
            return copy;
        }

        public void EnsureDefaultsAndClamp()
        {
            SpawnRateMultiplier = GameMath.Clamp(SpawnRateMultiplier, 0.0f, 3.0f);
            WorldgenSpawnMultiplier = GameMath.Clamp(WorldgenSpawnMultiplier, 0.0f, 3.0f);
            RuntimeSpawnMultiplier = GameMath.Clamp(RuntimeSpawnMultiplier, 0.0f, 3.0f);
            MaxGlobalAetherkinRuntimeCap = GameMath.Clamp(MaxGlobalAetherkinRuntimeCap, 0, 100);
            RareCoatChance = GameMath.Clamp(RareCoatChance, 0.0f, 1.0f);

            MaxMountDistanceBlocks = GameMath.Clamp(MaxMountDistanceBlocks, 2.0f, 12.0f);
            MountSpeedMultiplier = GameMath.Clamp(MountSpeedMultiplier, 0.5f, 2.0f);
            RiderMeleeCooldownSeconds = GameMath.Clamp(RiderMeleeCooldownSeconds, 0.6f, 10.0f);
            RiderAttackCooldownSeconds = GameMath.Clamp(RiderAttackCooldownSeconds, 2.0f, 30.0f);

            TrustGainMultiplier = GameMath.Clamp(TrustGainMultiplier, 0.25f, 5.0f);
            GrowthSpeedMultiplier = GameMath.Clamp(GrowthSpeedMultiplier, 0.0f, 5.0f);

            var cleanSpawn = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            if (SpeciesSpawningEnabled != null)
            {
                foreach (var kv in SpeciesSpawningEnabled) cleanSpawn[kv.Key] = kv.Value;
            }
            foreach (var sp in AllSpecies)
            {
                if (!cleanSpawn.ContainsKey(sp.Code)) cleanSpawn[sp.Code] = true;
            }
            SpeciesSpawningEnabled = cleanSpawn;

            var cleanRide = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            if (RideableSpeciesEnabled != null)
            {
                foreach (var kv in RideableSpeciesEnabled) cleanRide[kv.Key] = kv.Value;
            }
            foreach (var sp in RideableSpecies)
            {
                if (!cleanRide.ContainsKey(sp.Code)) cleanRide[sp.Code] = true;
            }
            RideableSpeciesEnabled = cleanRide;
        }

        public static void SetActive(AetherkinConfig cfg)
        {
            if (cfg == null) cfg = CreateDefault();
            cfg.EnsureDefaultsAndClamp();
            current = cfg;
        }

        public static AetherkinConfig LoadOrCreate(ICoreAPI api)
        {
            AetherkinConfig loaded = null;
            try
            {
                loaded = api.LoadModConfig<AetherkinConfig>(FileName);
            }
            catch (Exception ex)
            {
                api.Logger.Warning("[aetherkin] Failed to parse {0}, restoring defaults: {1}", FileName, ex.Message);
            }

            if (loaded == null) loaded = CreateDefault();
            loaded.EnsureDefaultsAndClamp();
            SetActive(loaded);

            try
            {
                api.StoreModConfig(loaded, FileName);
            }
            catch (Exception ex)
            {
                api.Logger.Warning("[aetherkin] Could not write {0}: {1}", FileName, ex.Message);
            }

            return loaded;
        }

        public static void Save(ICoreAPI api, AetherkinConfig cfg)
        {
            SetActive(cfg);
            if (api == null) return;
            try
            {
                api.StoreModConfig(current, FileName);
            }
            catch (Exception ex)
            {
                api.Logger.Warning("[aetherkin] Could not save {0}: {1}", FileName, ex.Message);
            }
        }

        public static bool TryGetSpeciesMeta(string speciesPath, out SpeciesMeta meta)
        {
            if (!string.IsNullOrEmpty(speciesPath) && MetaByCode.TryGetValue(speciesPath, out meta)) return true;
            meta = null;
            return false;
        }

        public bool CanSpawnSpecies(string speciesPath)
        {
            if (!EnableSpawning) return false;
            if (string.IsNullOrEmpty(speciesPath)) return false;

            if (TryGetSpeciesMeta(speciesPath, out var meta))
            {
                if (meta.IsJuvenile && !AllowJuvenileSpawns) return false;
                if (meta.IsDragon && !AllowDragonSpawns) return false;
            }

            if (SpeciesSpawningEnabled != null && SpeciesSpawningEnabled.TryGetValue(speciesPath, out bool enabled))
            {
                return enabled;
            }
            return true;
        }

        public bool CanRideSpecies(string speciesPath, out string disabledReason)
        {
            disabledReason = null;
            if (!AllowRiding)
            {
                disabledReason = "Riding Aetherkin mounts is disabled in mod config.";
                return false;
            }

            if (TryGetSpeciesMeta(speciesPath, out var meta))
            {
                if (meta.IsFlyer && !AllowFlyingMounts)
                {
                    disabledReason = $"Riding flying mounts ({meta.DisplayName}) is disabled in mod config.";
                    return false;
                }
                if (!meta.IsFlyer && !AllowLandMounts)
                {
                    disabledReason = $"Riding land mounts ({meta.DisplayName}) is disabled in mod config.";
                    return false;
                }
                if (RideableSpeciesEnabled != null && RideableSpeciesEnabled.TryGetValue(meta.Code, out bool allowed) && !allowed)
                {
                    disabledReason = $"Riding {meta.DisplayName} is disabled in mod config.";
                    return false;
                }
            }
            else if (!string.IsNullOrEmpty(speciesPath) && RideableSpeciesEnabled != null &&
                     RideableSpeciesEnabled.TryGetValue(speciesPath, out bool allowed) && !allowed)
            {
                disabledReason = $"Riding {speciesPath} is disabled in mod config.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Enforces a strict reach limit from the rider's eye to the nearest point on the mount's bounding box,
        /// with a hard center-distance sanity ceiling so scaled or desynced boxes can never permit remote mounting.
        /// </summary>
        public bool IsWithinMountDistance(EntityAgent rider, Entity mount, out double surfaceDistance)
        {
            surfaceDistance = double.PositiveInfinity;
            if (rider == null || mount == null) return false;
            if (rider.Pos.Dimension != mount.Pos.Dimension) return false;

            double eyeOffset = rider.LocalEyePos != null && rider.LocalEyePos.Y > 0.1
                ? rider.LocalEyePos.Y
                : (rider.Properties?.EyeHeight ?? 1.6);
            double px = rider.Pos.X;
            double py = rider.Pos.Y + eyeOffset;
            double pz = rider.Pos.Z;

            // Clamp effective bounding half-extents so even an ancient giant Wyrm requires standing near its body
            var box = mount.SelectionBox;
            double halfX = box != null ? GameMath.Clamp(box.XSize * 0.5, 0.35, 5.0) : 0.9;
            double halfZ = box != null ? GameMath.Clamp(box.ZSize * 0.5, 0.35, 5.0) : 0.9;
            double minY = box != null ? mount.Pos.Y + GameMath.Clamp(box.Y1, -2.0, 2.0) : mount.Pos.Y;
            double maxY = box != null ? mount.Pos.Y + GameMath.Clamp(box.Y2, 0.5, 6.5) : mount.Pos.Y + 1.6;

            double cx = GameMath.Clamp(px, mount.Pos.X - halfX, mount.Pos.X + halfX);
            double cy = GameMath.Clamp(py, minY, maxY);
            double cz = GameMath.Clamp(pz, mount.Pos.Z - halfZ, mount.Pos.Z + halfZ);

            double dx = px - cx;
            double dy = py - cy;
            double dz = pz - cz;
            surfaceDistance = Math.Sqrt(dx * dx + dy * dy + dz * dz);

            double maxReach = GameMath.Clamp(MaxMountDistanceBlocks, 2.0f, 12.0f);
            if (!double.IsFinite(surfaceDistance) || surfaceDistance > maxReach) return false;

            // Hard center-to-center guard against stale boxes
            double centerDist = rider.Pos.DistanceTo(mount.Pos);
            double hardCenterLimit = maxReach + Math.Max(halfX, halfZ) + 1.5;
            return double.IsFinite(centerDist) && centerDist <= hardCenterLimit;
        }

        sealed record SpawnBaseline(float WgAvg, float WgVar, double RtChance, int RtMax);

        /// <summary>
        /// Snapshots baseline spawn rates on first call and applies active AetherkinConfig multipliers, caps,
        /// and per-species spawn toggles directly to every Aetherkin EntityProperties.Server.SpawnConditions.
        /// Safe to call both during AssetsFinalize and live at runtime whenever the config changes.
        /// </summary>
        public static int ApplySpawnConditions(ICoreAPI api)
        {
            if (api?.World?.EntityTypes == null) return 0;
            bool resting = AetherkinSystem.Rests(api);
            var cfg = current;

            // Compose cleanly with optional world-creation "aetherkinCreatures" dropdown setting when present
            float worldCreaturesMult = 1.0f;
            string rawWorldMult = api.World.Config?.GetAsString("aetherkinCreatures", "1");
            if (!string.IsNullOrWhiteSpace(rawWorldMult) &&
                float.TryParse(rawWorldMult, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsedMult))
            {
                worldCreaturesMult = GameMath.Clamp(parsedMult, 0f, 10f);
            }

            bool spawningActive = !resting && cfg.EnableSpawning && worldCreaturesMult > 0f;
            float wgMult = spawningActive ? cfg.SpawnRateMultiplier * cfg.WorldgenSpawnMultiplier * worldCreaturesMult : 0f;
            float rtMult = spawningActive ? cfg.SpawnRateMultiplier * cfg.RuntimeSpawnMultiplier * worldCreaturesMult : 0f;
            int globalCap = spawningActive
                ? Math.Clamp((int)Math.Round(cfg.MaxGlobalAetherkinRuntimeCap * Math.Min(worldCreaturesMult, 4f)), 0, 160)
                : 0;

            int applied = 0;
            foreach (var et in api.World.EntityTypes)
            {
                if (et?.Code == null || et.Code.Domain != "aetherkin") continue;
                var sc = et.Server?.SpawnConditions;
                if (sc == null) continue;

                string sp = et.Code.Path;
                if (!SpawnBaselines.TryGetValue(sp, out var baseline))
                {
                    float baseWgAvg = sc.Worldgen?.TriesPerChunk?.avg ?? 0f;
                    float baseWgVar = sc.Worldgen?.TriesPerChunk?.var ?? 0f;
                    double baseRtCh = sc.Runtime?.Chance ?? 0.0;
                    int baseRtMax = sc.Runtime?.MaxQuantity ?? 0;
                    baseline = new SpawnBaseline(baseWgAvg, baseWgVar, baseRtCh, baseRtMax);
                    SpawnBaselines[sp] = baseline;
                }

                bool allowed = !resting && cfg.CanSpawnSpecies(sp);

                if (sc.Worldgen?.TriesPerChunk != null)
                {
                    sc.Worldgen.TriesPerChunk.avg = allowed ? baseline.WgAvg * wgMult : 0f;
                    sc.Worldgen.TriesPerChunk.var = allowed ? baseline.WgVar * wgMult : 0f;
                }

                if (sc.Runtime != null)
                {
                    sc.Runtime.Chance = allowed ? baseline.RtChance * rtMult : 0.0;
                    sc.Runtime.MaxQuantity = (!allowed || rtMult <= 0f || globalCap <= 0)
                        ? 0
                        : Math.Max(1, (int)Math.Round(baseline.RtMax * Math.Min(rtMult, 2.5f)));
                    sc.Runtime.MaxQuantityByGroup = new QuantityByGroup
                    {
                        Code = new AssetLocation("aetherkin:*"),
                        MaxQuantity = globalCap
                    };
                }

                applied++;
            }

            api.Logger.Notification(
                "[aetherkin] Applied spawn config to {0} species (enabled={1}, mult={2:0.00}x, wg={3:0.00}x, rt={4:0.00}x, globalCap={5}, riding={6}, maxMountDist={7:0.0}).",
                applied, cfg.EnableSpawning && !resting, cfg.SpawnRateMultiplier, cfg.WorldgenSpawnMultiplier,
                cfg.RuntimeSpawnMultiplier, globalCap, cfg.AllowRiding, cfg.MaxMountDistanceBlocks
            );
            return applied;
        }

        public static void ClearBaselines() => SpawnBaselines.Clear();
    }
}
