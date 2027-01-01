using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin
{
    public readonly struct AetherWeatherProfile
    {
        public readonly string Kind;
        public readonly double BaseRadius;
        public readonly double BaseTempDeltaC;
        public readonly double BaseWindSpeed;
        public readonly double BaseUpdraft;
        public readonly double BasePrecip;
        public readonly double BaseFog;
        public readonly double BaseLightningChance;

        public AetherWeatherProfile(
            string kind,
            double baseRadius,
            double baseTempDeltaC,
            double baseWindSpeed,
            double baseUpdraft,
            double basePrecip,
            double baseFog,
            double baseLightningChance)
        {
            Kind = kind;
            BaseRadius = baseRadius;
            BaseTempDeltaC = baseTempDeltaC;
            BaseWindSpeed = baseWindSpeed;
            BaseUpdraft = baseUpdraft;
            BasePrecip = basePrecip;
            BaseFog = baseFog;
            BaseLightningChance = baseLightningChance;
        }
    }

    public sealed class AetherWeatherZone
    {
        public long EntityId;
        public string Species = "";
        public string Kind = "";
        public int Dimension;
        public Vec3d Pos = new();
        public double Radius;
        public double Intensity;
        public double TempDeltaC;
        public Vec3d Wind = new();
        public double Updraft;
        public double Precipitation;
        public double FogDensity;
        public double LightningChance;
        public float Scale = 1f;
        public double UpdatedAtSec;

        public Dictionary<string, object> ToInteropDict() => new()
        {
            ["entityId"] = EntityId,
            ["species"] = Species,
            ["kind"] = Kind,
            ["dimension"] = Dimension,
            ["x"] = Pos.X,
            ["y"] = Pos.Y,
            ["z"] = Pos.Z,
            ["radius"] = Radius,
            ["intensity"] = Intensity,
            ["tempDeltaC"] = TempDeltaC,
            ["windX"] = Wind.X,
            ["windY"] = Wind.Y,
            ["windZ"] = Wind.Z,
            ["updraft"] = Updraft,
            ["precipitation"] = Precipitation,
            ["fogDensity"] = FogDensity,
            ["lightningChance"] = LightningChance,
            ["scale"] = Scale
        };
    }

    public readonly struct AetherWeatherSample
    {
        public readonly bool Active;
        public readonly string DominantKind;
        public readonly long DominantEntityId;
        public readonly string DominantSpecies;
        public readonly int SourceCount;
        public readonly double Intensity;
        public readonly double TempDeltaC;
        public readonly double WindX;
        public readonly double WindY;
        public readonly double WindZ;
        public readonly double Precipitation;
        public readonly double FogDensity;
        public readonly double LightningChance;

        public AetherWeatherSample(
            bool active,
            string dominantKind,
            long dominantEntityId,
            string dominantSpecies,
            int sourceCount,
            double intensity,
            double tempDeltaC,
            double windX,
            double windY,
            double windZ,
            double precipitation,
            double fogDensity,
            double lightningChance)
        {
            Active = active;
            DominantKind = dominantKind;
            DominantEntityId = dominantEntityId;
            DominantSpecies = dominantSpecies;
            SourceCount = sourceCount;
            Intensity = intensity;
            TempDeltaC = tempDeltaC;
            WindX = windX;
            WindY = windY;
            WindZ = windZ;
            Precipitation = precipitation;
            FogDensity = fogDensity;
            LightningChance = lightningChance;
        }

        public static readonly AetherWeatherSample Inactive = new(false, "", 0, "", 0, 0, 0, 0, 0, 0, 0, 0, 0);

        public Dictionary<string, object> ToInteropDict() => new()
        {
            ["active"] = Active,
            ["dominantKind"] = DominantKind ?? "",
            ["dominantEntityId"] = DominantEntityId,
            ["dominantSpecies"] = DominantSpecies ?? "",
            ["sourceCount"] = SourceCount,
            ["intensity"] = Intensity,
            ["tempDeltaC"] = TempDeltaC,
            ["windX"] = WindX,
            ["windY"] = WindY,
            ["windZ"] = WindZ,
            ["precipitation"] = Precipitation,
            ["fogDensity"] = FogDensity,
            ["lightningChance"] = LightningChance
        };
    }

    /// <summary>
    /// Server-authoritative localized creature weather-forcing simulation &amp; zero-DLL Weather Bus:
    ///   - Elemental and apex Aetherkin naturally shape localized microclimates around themselves
    ///     (Boreal Frost Dragons drive freezing blizzards, Sovereign Wyrms amplify thunderstorms,
    ///     Sirocco Drakes spin dry desert sandstorms, Kiln Drakes radiate volcanic heat-domes).
    ///   - Publishes zero-DLL `ObjectCache["aetherkin.weather.influences"]` and `ObjectCache["aetherkin.weather.sample"]`
    ///     plus per-entity `WatchedAttributes` (`aetherWeather*`) so external weather visualization / shader /
    ///     atmosphere mods can render volumetric blizzards, cloud decks, dust walls, and storm lighting.
    ///   - Feeds directly into `AetherAtmosphere.SampleAt` (real colder/denser blizzard air &amp; crosswinds),
    ///     safely adjusts unshielded players' `EntityBehaviorBodyTemperature`, and emits lightweight vanilla
    ///     localized weather particles without adding custom shaders.
    /// </summary>
    public static class AetherWeatherManager
    {
        public const string KeyVersion = "aetherkin.weather.version";
        public const string KeyInfluences = "aetherkin.weather.influences";
        public const string KeySample = "aetherkin.weather.sample";

        public const string AttrKind = "aetherWeatherKind";
        public const string AttrRadius = "aetherWeatherRadius";
        public const string AttrIntensity = "aetherWeatherIntensity";
        public const string AttrTempDeltaC = "aetherWeatherTempDeltaC";
        public const string AttrPrecip = "aetherWeatherPrecip";
        public const string AttrFog = "aetherWeatherFog";

        static readonly object Sync = new();
        static readonly Dictionary<long, Entity> TrackedEntities = new();
        static readonly Dictionary<long, AetherWeatherZone> ActiveZones = new();

        static ICoreServerAPI sapi;
        static long tickListenerId;
        static double swirlPhase;

        /// <summary>Returns the localized weather-forcing profile for a species, or false for non-weather fauna.</summary>
        public static bool TryGetProfile(string speciesPath, out AetherWeatherProfile profile)
        {
            switch ((speciesPath ?? "").ToLowerInvariant())
            {
                case "borealdragon":
                    // True Frost Dragon: freezing blizzard squall, heavy snow whiteout, sharp air-density spike
                    profile = new AetherWeatherProfile("blizzard", 30.0, -24.0, 11.5, -1.1, 0.92, 0.80, 0.0);
                    return true;
                case "frostling":
                    // Juvenile frost drakeling: chilly localized frost flurry
                    profile = new AetherWeatherProfile("blizzard", 11.0, -8.5, 3.2, -0.2, 0.42, 0.28, 0.0);
                    return true;
                case "glacierstrigid":
                    // Alpine frost-owl griffin: crisp alpine snow squall
                    profile = new AetherWeatherProfile("blizzard", 18.0, -10.0, 5.8, 0.4, 0.55, 0.35, 0.0);
                    return true;
                case "siroccodrake":
                    // Arid badlands dragon: dry scorching sandstorm & convective thermal updraft
                    profile = new AetherWeatherProfile("sandstorm", 28.0, 17.5, 10.8, 1.3, 0.78, 0.74, 0.0);
                    return true;
                case "duneskink":
                    // Juvenile desert drakeling: warm shimmering dust eddy
                    profile = new AetherWeatherProfile("sandstorm", 10.0, 6.5, 2.8, 0.4, 0.30, 0.22, 0.0);
                    return true;
                case "sovereignwyrm":
                    // Colossal mountain-coiler storm serpent: towering thunderstorm cell with updrafts & lightning
                    profile = new AetherWeatherProfile("thunderstorm", 38.0, -5.5, 13.5, 1.6, 0.78, 0.48, 0.65);
                    return true;
                case "aurelung":
                    // Sky dragon: cloud-mist squall & barometric updraft
                    profile = new AetherWeatherProfile("squall", 22.0, -3.0, 7.2, 0.9, 0.48, 0.32, 0.16);
                    return true;
                case "kilndrake":
                    // Basalt pyroclastic drake: dry forge heat-dome & rising ember column
                    profile = new AetherWeatherProfile("heatwave", 17.0, 19.0, 3.6, 0.9, 0.0, 0.24, 0.0);
                    return true;
                case "tempestleviathan":
                    // Coastal ocean Monsoon Sea-Dragon: wind-whipped monsoon squall, driving spray & storm lightning
                    profile = new AetherWeatherProfile("squall", 32.0, -4.5, 11.0, 1.2, 0.88, 0.65, 0.22);
                    return true;
                case "tidenewt":
                    // Coastal amphibious drakeling: damp sea-spray mist eddy
                    profile = new AetherWeatherProfile("squall", 10.0, -1.5, 2.6, 0.2, 0.35, 0.24, 0.0);
                    return true;
                case "bogstalker":
                    // Heavy peat-bog Fen Basilisk: dense low-lying marsh fogbank & clammy drizzle
                    profile = new AetherWeatherProfile("squall", 24.0, -2.5, 2.2, 0.1, 0.32, 0.86, 0.0);
                    return true;
                case "mireling":
                    // Juvenile wetland bog hatchling: clinging marsh-mist pocket
                    profile = new AetherWeatherProfile("squall", 10.0, -1.0, 1.0, 0.0, 0.15, 0.45, 0.0);
                    return true;
                case "pyroclastwyvern":
                    // Volcanic basalt caldera wyvern: searing volcanic heat-dome, ash haze & powerful thermal updraft
                    profile = new AetherWeatherProfile("heatwave", 30.0, 22.0, 7.5, 1.8, 0.0, 0.62, 0.15);
                    return true;
                case "cinderwhelp":
                    // Juvenile obsidian caldera hatchling: warm ember thermal pocket & ash drift
                    profile = new AetherWeatherProfile("heatwave", 10.0, 7.5, 2.0, 0.5, 0.0, 0.25, 0.0);
                    return true;
                default:
                    profile = default;
                    return false;
            }
        }

        public static void Start(ICoreServerAPI api)
        {
            Clear();
            sapi = api;
            if (api == null || AetherkinSystem.Rests(api)) return;

            api.Event.OnEntitySpawn += OnEntityAdded;
            api.Event.OnEntityLoaded += OnEntityAdded;
            api.Event.OnEntityDespawn += OnEntityRemoved;
            tickListenerId = api.Event.RegisterGameTickListener(OnServerTick, 500);

            // Publish zero-DLL public Weather Bus delegates for external weather visualization / shader / physics mods
            api.ObjectCache[KeyVersion] = "1.0";
            api.ObjectCache[KeyInfluences] = new System.Func<List<Dictionary<string, object>>>(GetActiveInfluenceSnapshots);
            api.ObjectCache[KeySample] = new System.Func<Vec3d, int, Dictionary<string, object>>((pos, dim) => SampleAt(pos, dim).ToInteropDict());
        }

        public static void Clear(ICoreServerAPI expectedApi = null)
        {
            lock (Sync)
            {
                if (expectedApi != null && !ReferenceEquals(sapi, expectedApi)) return;
                var api = sapi;
                sapi = null;
                long lid = tickListenerId;
                tickListenerId = 0;
                swirlPhase = 0.0;
                TrackedEntities.Clear();
                ActiveZones.Clear();
                if (api != null)
                {
                    if (lid != 0) api.Event.UnregisterGameTickListener(lid);
                    api.Event.OnEntitySpawn -= OnEntityAdded;
                    api.Event.OnEntityLoaded -= OnEntityAdded;
                    api.Event.OnEntityDespawn -= OnEntityRemoved;
                    api.ObjectCache.Remove(KeyVersion);
                    api.ObjectCache.Remove(KeyInfluences);
                    api.ObjectCache.Remove(KeySample);
                }
            }
        }

        static void OnEntityAdded(Entity entity)
        {
            if (entity?.Code == null || entity.Code.Domain != "aetherkin") return;
            if (!TryGetProfile(entity.Code.Path, out _)) return;
            lock (Sync)
            {
                TrackedEntities[entity.EntityId] = entity;
            }
            if (AetherWeatherSources.MadeElsewhere(sapi)) ClearWeatherAttributes(entity); // saved with the world
        }

        static void OnEntityRemoved(Entity entity, EntityDespawnData reason)
        {
            if (entity == null) return;
            lock (Sync)
            {
                TrackedEntities.Remove(entity.EntityId);
                ActiveZones.Remove(entity.EntityId);
            }
            ClearWeatherAttributes(entity);
        }

        static void ClearWeatherAttributes(Entity e)
        {
            if (e?.WatchedAttributes == null) return;
            if (e.WatchedAttributes.GetFloat(AttrIntensity, 0f) > 0f || !string.IsNullOrEmpty(e.WatchedAttributes.GetString(AttrKind, "")))
            {
                e.WatchedAttributes.SetString(AttrKind, "");
                e.WatchedAttributes.SetFloat(AttrRadius, 0f);
                e.WatchedAttributes.SetFloat(AttrIntensity, 0f);
                e.WatchedAttributes.SetFloat(AttrTempDeltaC, 0f);
                e.WatchedAttributes.SetFloat(AttrPrecip, 0f);
                e.WatchedAttributes.SetFloat(AttrFog, 0f);
            }
        }

        /// <summary>Refreshes all tracked creature weather zones immediately (also callable directly by automated tests).</summary>
        public static void RefreshNow(float dt = 0.5f) => OnServerTick(dt);

        /// <summary>What a creature gives off at its size and in its mood.</summary>
        public readonly record struct Strength(float Scale, bool Agitated, double Radius, double Intensity, double Wind, double TempDeltaC, double Precipitation, double Fog);

        /// <param name="still">It gives off less, as one that stands.</param>
        public static Strength Measure(Entity ent, in AetherWeatherProfile prof, bool still)
        {
            float rawScale = ent.WatchedAttributes.GetFloat("aetherScale", 1.0f);
            float scale = float.IsFinite(rawScale) ? Math.Clamp(rawScale, 0.5f, 7.0f) : 1.0f;
            float tetherStrain = ent.WatchedAttributes.GetFloat("aetherTetherStrain", 0f);
            bool agitated = ent.WatchedAttributes.GetLong("aetherProvokedTarget", 0) != 0 || (float.IsFinite(tetherStrain) && tetherStrain > 0.15f);
            double sizeFactor = Math.Pow(scale, 0.52);
            double intensity = Math.Clamp(
                (0.62 + 0.14 * Math.Min(2.5, scale - 0.8)) * (agitated ? 1.28 : 1.0) * (still ? 0.72 : 1.0),
                0.22, 1.0);
            return new(scale, agitated,
                Math.Clamp(prof.BaseRadius * sizeFactor * (agitated ? 1.18 : 1.0), 8.0, 76.0),
                intensity,
                prof.BaseWindSpeed * Math.Clamp(0.65 + 0.35 * sizeFactor, 0.65, 1.85) * intensity,
                Math.Clamp(prof.BaseTempDeltaC * Math.Clamp(0.75 + 0.25 * sizeFactor, 0.75, 1.65) * intensity, -42.0, 32.0),
                Math.Clamp(prof.BasePrecip * intensity, 0.0, 1.0),
                Math.Clamp(prof.BaseFog * intensity, 0.0, 1.0));
        }

        /// <summary>
        /// Another mod makes the weather of the creatures in the ordinary world: nothing is left there of the one made here, also not of
        /// those that came with the world and still have the values they were saved with.
        /// </summary>
        static void StandBack()
        {
            lock (Sync) foreach (var ent in TrackedEntities.Values) if (ent.Pos.Dimension == 0) ClearWeatherAttributes(ent);
        }

        /// <summary>It gives off less: on land one that stands, of those that fly one that lies on the ground. Heat does not care.</summary>
        public static bool Still(Entity ent, in AetherWeatherProfile prof, bool stands) => prof.Kind != "heatwave" &&
            (ent.Properties?.Habitat == EnumHabitat.Air ? ent.WatchedAttributes.GetString(EntityBehaviorAetherFlight.AttrFlightState, "") == "grounded" : stands);

        static void OnServerTick(float dt)
        {
            var api = sapi;
            if (api == null || AetherkinSystem.Rests(api)) return;
            if (!AetherkinConfig.Current.EnableCreatureWeatherEffects)
            {
                lock (Sync)
                {
                    foreach (var ent in TrackedEntities.Values) ClearWeatherAttributes(ent);
                    ActiveZones.Clear();
                }
                return;
            }
            // The other mod knows only the ordinary world. In all others the weather is still made here
            bool elsewhere = AetherWeatherSources.MadeElsewhere(api); if (elsewhere) StandBack();
            double stepDt = double.IsFinite(dt) ? Math.Clamp(dt, 0.05, 1.0) : 0.5;
            swirlPhase = (swirlPhase + stepDt * 0.45) % (Math.PI * 2.0);
            double nowSec = (api.World?.ElapsedMilliseconds ?? 0L) / 1000.0;

            List<Entity> snapshot;
            lock (Sync)
            {
                if (TrackedEntities.Count == 0)
                {
                    ActiveZones.Clear();
                    return;
                }
                snapshot = new List<Entity>(TrackedEntities.Count);
                foreach (var ent in TrackedEntities.Values) if (!elsewhere || ent.Pos.Dimension != 0) snapshot.Add(ent);
            }

            var toRemove = new List<long>();
            var liveZones = new List<AetherWeatherZone>(snapshot.Count);

            foreach (var ent in snapshot)
            {
                if (ent == null || !ent.Alive || ent.State == EnumEntityState.Despawned)
                {
                    if (ent != null)
                    {
                        toRemove.Add(ent.EntityId);
                        ClearWeatherAttributes(ent);
                    }
                    continue;
                }

                string sp = ent.Code?.Path ?? "";
                if (!TryGetProfile(sp, out var prof))
                {
                    toRemove.Add(ent.EntityId);
                    continue;
                }

                var m = Measure(ent, prof, Still(ent, prof, ent.OnGround));
                double angle = swirlPhase + (ent.EntityId % 17) * 0.37, windX = Math.Cos(angle) * m.Wind, windZ = Math.Sin(angle) * m.Wind;
                double updraft = prof.BaseUpdraft * m.Intensity;
                double lightning = Math.Clamp(prof.BaseLightningChance * m.Intensity * (m.Agitated ? 1.35 : 0.85), 0.0, 1.0);

                var zone = new AetherWeatherZone
                {
                    EntityId = ent.EntityId,
                    Species = sp,
                    Kind = prof.Kind,
                    Dimension = ent.Pos.Dimension,
                    Pos = ent.Pos.XYZ.Clone(),
                    Radius = Math.Round(m.Radius, 1),
                    Intensity = Math.Round(m.Intensity, 3),
                    TempDeltaC = Math.Round(m.TempDeltaC, 1),
                    Wind = new Vec3d(Math.Round(windX, 2), Math.Round(updraft, 2), Math.Round(windZ, 2)),
                    Updraft = Math.Round(updraft, 2),
                    Precipitation = Math.Round(m.Precipitation, 3),
                    FogDensity = Math.Round(m.Fog, 3),
                    LightningChance = Math.Round(lightning, 3),
                    Scale = m.Scale,
                    UpdatedAtSec = nowSec
                };
                liveZones.Add(zone);

                // Sync throttled WatchedAttributes for inspection & external client mods
                SyncWeatherAttributes(ent, zone);
            }

            lock (Sync)
            {
                foreach (long deadId in toRemove)
                {
                    TrackedEntities.Remove(deadId);
                    ActiveZones.Remove(deadId);
                }
                ActiveZones.Clear();
                foreach (var z in liveZones)
                {
                    ActiveZones[z.EntityId] = z;
                }
            }

            if (liveZones.Count == 0) return;

            ApplyPlayerMicroclimateEffects(api, liveZones, stepDt);
            SpawnLocalizedWeatherParticles(api, liveZones);
        }

        static void SyncWeatherAttributes(Entity ent, AetherWeatherZone z)
        {
            if (ent?.WatchedAttributes == null) return;
            if (!string.Equals(ent.WatchedAttributes.GetString(AttrKind, ""), z.Kind, StringComparison.Ordinal))
                ent.WatchedAttributes.SetString(AttrKind, z.Kind);
            if (Math.Abs(ent.WatchedAttributes.GetFloat(AttrRadius, -1f) - (float)z.Radius) >= 1.0f)
                ent.WatchedAttributes.SetFloat(AttrRadius, (float)z.Radius);
            if (Math.Abs(ent.WatchedAttributes.GetFloat(AttrIntensity, -1f) - (float)z.Intensity) >= 0.05f)
                ent.WatchedAttributes.SetFloat(AttrIntensity, (float)z.Intensity);
            if (Math.Abs(ent.WatchedAttributes.GetFloat(AttrTempDeltaC, 0f) - (float)z.TempDeltaC) >= 0.8f)
                ent.WatchedAttributes.SetFloat(AttrTempDeltaC, (float)z.TempDeltaC);
            if (Math.Abs(ent.WatchedAttributes.GetFloat(AttrPrecip, -1f) - (float)z.Precipitation) >= 0.05f)
                ent.WatchedAttributes.SetFloat(AttrPrecip, (float)z.Precipitation);
            if (Math.Abs(ent.WatchedAttributes.GetFloat(AttrFog, -1f) - (float)z.FogDensity) >= 0.05f)
                ent.WatchedAttributes.SetFloat(AttrFog, (float)z.FogDensity);
        }

        static void ApplyPlayerMicroclimateEffects(ICoreServerAPI api, List<AetherWeatherZone> zones, double dt)
        {
            var players = api?.World?.AllOnlinePlayers;
            if (players == null) return;

            foreach (var pl in players)
            {
                var sp = pl as IServerPlayer;
                if (sp == null || sp.ConnectionState is not (EnumClientState.Connected or EnumClientState.Playing)) continue;
                var pe = sp.Entity;
                if (pe == null || !pe.Alive || pe.SidedProperties?.Behaviors == null) continue;
                var bt = pe.GetBehavior<EntityBehaviorBodyTemperature>();
                if (bt == null) continue;

                var sample = SampleFromList(zones, pe.Pos.XYZ, pe.Pos.Dimension);
                if (!sample.Active || Math.Abs(sample.TempDeltaC) < 4.0) continue;

                // Respect frost/heat armor mitigation (Boreal Frostguard / Ursine / Sirocco gear reduces microclimate exposure!)
                double mitigation = EstimateThermalArmorMitigation(pe, sample.TempDeltaC < 0.0);
                double effDelta = sample.TempDeltaC * (1.0 - mitigation);

                // Safe bounded adjustment to EntityBehaviorBodyTemperature (never mutates bodyTemp tree directly!)
                if (effDelta < -4.0)
                {
                    float chill = (float)Math.Clamp((-effDelta - 3.0) * 0.0045 * dt, 0.0, 0.08);
                    bt.CurBodyTemperature = Math.Max(33.2f, bt.CurBodyTemperature - chill);
                }
                else if (effDelta > 5.0 && bt.CurBodyTemperature < 37.2f)
                {
                    float warm = (float)Math.Clamp((effDelta - 4.0) * 0.005 * dt, 0.0, 0.08);
                    bt.CurBodyTemperature = Math.Min(37.2f, bt.CurBodyTemperature + warm);
                }
            }
        }

        static double EstimateThermalArmorMitigation(EntityPlayer pe, bool isCold)
        {
            var charInv = pe?.Player?.InventoryManager?.GetOwnInventory(GlobalConstants.characterInvClassName);
            if (charInv == null) return 0.0;
            double mit = 0.0;
            foreach (var slot in charInv)
            {
                string path = slot?.Itemstack?.Collectible?.Code?.Path?.ToLowerInvariant() ?? "";
                if (!path.Contains("armor")) continue;
                if (isCold && (path.Contains("boreal") || path.Contains("glacier") || path.Contains("strigid") || path.Contains("tempest") || path.Contains("bogveil") || path.Contains("canopy") || path.Contains("pyroclast") || path.Contains("ursine") || path.Contains("fur")))
                    mit += 0.28;
                else if (!isCold && (path.Contains("sirocco") || path.Contains("kiln") || path.Contains("pyroclast") || path.Contains("sovereign")))
                    mit += 0.25;
                else
                    mit += 0.08;
            }
            return Math.Clamp(mit, 0.0, 0.85);
        }

        static void SpawnLocalizedWeatherParticles(ICoreServerAPI api, List<AetherWeatherZone> zones)
        {
            var players = api?.World?.AllOnlinePlayers;
            if (players == null || players.Length == 0) return;

            foreach (var z in zones)
            {
                if (z.Intensity < 0.25) continue;
                bool playerNearby = false;
                foreach (var pl in players)
                {
                    var sp = pl as IServerPlayer;
                    if (sp == null || sp.ConnectionState is not (EnumClientState.Connected or EnumClientState.Playing)) continue;
                    var pe = sp.Entity;
                    if (pe == null || pe.Pos == null || pe.Pos.Dimension != z.Dimension) continue;
                    double d = pe.Pos.XYZ.DistanceTo(z.Pos);
                    if (d <= z.Radius + 28.0) { playerNearby = true; break; }
                }
                if (!playerNearby) continue;

                double spread = Math.Min(18.0, z.Radius * 0.55);
                int count = (int)Math.Clamp(Math.Round(10.0 * z.Intensity), 4, 16);
                float vx = (float)Math.Clamp(z.Wind.X * 0.35, -4.5, 4.5);
                float vy = (float)Math.Clamp(z.Updraft * 0.35, -2.0, 2.5);
                float vz = (float)Math.Clamp(z.Wind.Z * 0.35, -4.5, 4.5);

                Draw(api.World, z.Kind, count, 5, z.Pos.AddCopy(-spread, -2.0, -spread), z.Pos.AddCopy(spread, Math.Min(12.0, spread * 0.65), spread), vx, vy, vz);
            }
        }

        /// <summary>A few flakes, drops, grains or embers between two corners.</summary>
        public static void Draw(IWorldAccessor world, string kind, int count, int more, Vec3d from, Vec3d to, float vx, float vy, float vz)
        {
            int col;
            float gravity;
            float sizeMin, sizeMax;
            int glow = 80;

            switch (kind)
            {
                case "blizzard":
                    col = ColorUtil.ToRgba(210, 224, 244, 255);
                    gravity = 0.04f;
                    sizeMin = 0.20f; sizeMax = 0.42f;
                    glow = 120;
                    break;
                case "sandstorm":
                    col = ColorUtil.ToRgba(195, 214, 172, 112);
                    gravity = 0.01f;
                    sizeMin = 0.26f; sizeMax = 0.55f;
                    glow = 40;
                    break;
                case "thunderstorm":
                    col = ColorUtil.ToRgba(195, 162, 226, 255);
                    gravity = 0.14f;
                    sizeMin = 0.16f; sizeMax = 0.34f;
                    glow = 190;
                    break;
                case "heatwave":
                    col = ColorUtil.ToRgba(215, 255, 138, 48);
                    gravity = -0.05f;
                    sizeMin = 0.14f; sizeMax = 0.28f;
                    glow = 230;
                    break;
                default: // squall
                    col = ColorUtil.ToRgba(165, 206, 232, 245);
                    gravity = 0.06f;
                    sizeMin = 0.18f; sizeMax = 0.34f;
                    glow = 90;
                    break;
            }

            var p = new SimpleParticleProperties(
                count, count + more, col, from, to,
                new Vec3f(vx - 0.6f, vy - 0.4f, vz - 0.6f),
                new Vec3f(vx + 0.6f, vy + 0.5f, vz + 0.6f),
                1.15f, gravity, sizeMin, sizeMax, EnumParticleModel.Quad);
            p.VertexFlags = glow;
            p.SelfPropelled = true;
            world.SpawnParticles(p);
        }

        public static List<Dictionary<string, object>> GetActiveInfluenceSnapshots()
        {
            lock (Sync)
            {
                var list = new List<Dictionary<string, object>>(ActiveZones.Count);
                foreach (var z in ActiveZones.Values) list.Add(z.ToInteropDict());
                return list;
            }
        }

        public static AetherWeatherSample SampleAt(Vec3d worldPos, int dimension = 0, long excludeEntityId = 0)
        {
            if (worldPos == null) return AetherWeatherSample.Inactive;
            List<AetherWeatherZone> copy;
            lock (Sync)
            {
                if (ActiveZones.Count == 0) return AetherWeatherSample.Inactive;
                copy = new List<AetherWeatherZone>(ActiveZones.Values);
            }
            return SampleFromList(copy, worldPos, dimension, excludeEntityId);
        }

        static AetherWeatherSample SampleFromList(List<AetherWeatherZone> zones, Vec3d pos, int dimension, long excludeEntityId = 0)
        {
            if (zones == null || zones.Count == 0 || pos == null) return AetherWeatherSample.Inactive;

            int count = 0;
            double maxWeight = 0.0;
            string domKind = "";
            long domId = 0;
            string domSpecies = "";
            double sumTemp = 0.0;
            double sumWx = 0.0, sumWy = 0.0, sumWz = 0.0;
            double maxPrecip = 0.0, maxFog = 0.0, maxLight = 0.0;

            foreach (var z in zones)
            {
                if (excludeEntityId != 0 && z.EntityId == excludeEntityId) continue;
                if (z.Dimension != dimension || z.Radius <= 0.5) continue;
                double dist = pos.DistanceTo(z.Pos);
                if (!double.IsFinite(dist) || dist >= z.Radius) continue;

                // Smooth quadratic radial falloff: 1.0 at center -> 0.0 at edge
                double t = 1.0 - (dist / z.Radius);
                double falloff = t * t;
                double w = z.Intensity * falloff;
                if (w < 0.01) continue;

                count++;
                sumTemp += z.TempDeltaC * falloff;
                sumWx += z.Wind.X * falloff;
                sumWy += z.Updraft * falloff;
                sumWz += z.Wind.Z * falloff;
                if (z.Precipitation * falloff > maxPrecip) maxPrecip = z.Precipitation * falloff;
                if (z.FogDensity * falloff > maxFog) maxFog = z.FogDensity * falloff;
                if (z.LightningChance * falloff > maxLight) maxLight = z.LightningChance * falloff;

                if (w > maxWeight)
                {
                    maxWeight = w;
                    domKind = z.Kind;
                    domId = z.EntityId;
                    domSpecies = z.Species;
                }
            }

            if (count == 0) return AetherWeatherSample.Inactive;

            return new AetherWeatherSample(
                active: true,
                dominantKind: domKind,
                dominantEntityId: domId,
                dominantSpecies: domSpecies,
                sourceCount: count,
                intensity: Math.Round(Math.Clamp(maxWeight, 0.0, 1.0), 3),
                tempDeltaC: Math.Round(Math.Clamp(sumTemp, -45.0, 35.0), 2),
                windX: Math.Round(Math.Clamp(sumWx, -20.0, 20.0), 2),
                windY: Math.Round(Math.Clamp(sumWy, -6.0, 6.0), 2),
                windZ: Math.Round(Math.Clamp(sumWz, -20.0, 20.0), 2),
                precipitation: Math.Round(Math.Clamp(maxPrecip, 0.0, 1.0), 3),
                fogDensity: Math.Round(Math.Clamp(maxFog, 0.0, 1.0), 3),
                lightningChance: Math.Round(Math.Clamp(maxLight, 0.0, 1.0), 3));
        }
    }
}
