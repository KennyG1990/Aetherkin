using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin.Motion
{
    /// <summary>
    /// Offline regression checks for AetherkinConfig, calibrated spawn conditions, 50-block remote mount reach guard,
    /// per-species riding toggles, mounted natural melee/breath attacks (cooldown, stamina, friendly-fire, dim != 0),
    /// and Issue #93 (flyers in dimensions != 0 keep normal air density and do not drop).
    /// </summary>
    public static partial class Checks
    {
        public static int ConfigAndCombat(string root)
        {
            var species = Species(root);
            Console.WriteLine("\n18. Config, calibrated spawns, remote-mount reach guard, riding toggles, mounted melee/breath combat, and non-zero dimension flight (#93).");
            CheckCalibratedSpawns(root, species);
            CheckJuvenileClassificationParity(root, species);
            CheckFloraDaylightGlow(root);
            CheckSocietyBridgeAnnouncement(root);
            CheckConfigTogglesAndMountReach(root);
            CheckLandMountSpeedScaling(root);
            CheckDimensionFlight(root, species);
            CheckStormLandingsAndActivity(root);
            CheckMountedCombat(root);
            return End(species);
        }

        static void CheckCalibratedSpawns(string root, string[] species)
        {
            double wgSum = 0.0;
            int missingGroupCap = 0;
            int missingCompanions = 0;
            foreach (string s in species)
            {
                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", s + ".json")));
                var sc = def["server"]?["spawnconditions"];
                double avg = (double?)sc?["worldgen"]?["TriesPerChunk"]?["avg"] ?? 0.0;
                wgSum += avg;
                if (avg > 0.0 && sc?["worldgen"]?["companions"] is not JArray)
                {
                    missingCompanions++;
                    Fail($"{s}: worldgen.TriesPerChunk.avg={avg:0.0000} missing required worldgen.companions array");
                }
                var byGroup = sc?["runtime"]?["maxQuantityByGroup"];
                if ((string)byGroup?["code"] != "aetherkin:*" || ((int?)byGroup?["maxQuantity"] ?? 0) <= 0)
                    missingGroupCap++;
            }
            Say($"all {species.Length} species have aetherkin:* runtime maxQuantityByGroup cap", missingGroupCap == 0);
            Say($"all {species.Length} species with worldgen spawns define worldgen.companions array", missingCompanions == 0);
            Say($"calibrated worldgen sum avg = {wgSum:0.0000} (<= 0.20, ~10x below legacy 1.115)", wgSum > 0.04 && wgSum <= 0.20);

            // Dynamic ApplySpawnConditions test (zeroing + restoring + world-config composition)
            var saved = AetherkinConfig.Current.Clone();
            try
            {
                var etypes = new List<EntityProperties>();
                foreach (string s in species)
                {
                    var sc = new SpawnConditions
                    {
                        Worldgen = new WorldGenSpawnConditions { TriesPerChunk = NatFloat.createUniform(0.01f, 0f) },
                        Runtime = new RuntimeSpawnConditions { Chance = 0.001, MaxQuantity = 2 }
                    };
                    etypes.Add(new EntityProperties
                    {
                        Code = new AssetLocation("aetherkin", s),
                        Server = new EntityServerProperties(Array.Empty<JsonObject>(), null) { SpawnConditions = sc }
                    });
                }
                var worldCfg = new TreeAttribute();
                worldCfg.SetString("aetherkinCreatures", "1");
                var log = Flights.Answers.To<ILogger>((_, _) => null);
                var cache = new Dictionary<string, object>();
                ICoreAPI api = null;
                var world = Flights.Answers.To<IWorldAccessor>((m, _) => m switch
                {
                    "get_EntityTypes" => etypes,
                    "get_Config" => worldCfg,
                    "get_Logger" => log,
                    "get_Api" => api,
                    _ => null
                });
                api = Flights.Answers.To<ICoreAPI>((m, _) => m switch
                {
                    "get_Side" => EnumAppSide.Server,
                    "get_World" => world,
                    "get_Logger" => log,
                    "get_ObjectCache" => cache,
                    _ => null
                });

                AetherkinConfig.ClearBaselines();
                var cfg = AetherkinConfig.CreateDefault();
                AetherkinConfig.SetActive(cfg);
                int count = AetherkinConfig.ApplySpawnConditions(api);
                Say($"ApplySpawnConditions updated {count} species", count == 33);

                cfg.SpawnRateMultiplier = 0f;
                AetherkinConfig.SetActive(cfg);
                AetherkinConfig.ApplySpawnConditions(api);
                double zeroSum = etypes.Sum(e => (e.Server.SpawnConditions.Worldgen.TriesPerChunk.avg) + e.Server.SpawnConditions.Runtime.Chance);
                Say("SpawnRateMultiplier=0 zeros all 33 species worldgen & runtime chances", zeroSum == 0.0);

                cfg.SpawnRateMultiplier = 1f;
                cfg.AllowDragonSpawns = false;
                AetherkinConfig.SetActive(cfg);
                AetherkinConfig.ApplySpawnConditions(api);
                var wyrm = etypes.First(e => e.Code.Path == "sovereignwyrm");
                var fox = etypes.First(e => e.Code.Path == "chronofox");
                Say("AllowDragonSpawns=false disables sovereignwyrm while keeping chronofox active",
                    wyrm.Server.SpawnConditions.Worldgen.TriesPerChunk.avg == 0f && fox.Server.SpawnConditions.Worldgen.TriesPerChunk.avg > 0f);

                // Compose cleanly with optional aetherkinCreatures world config dropdown (and verify idempotency)
                cfg.AllowDragonSpawns = true;
                worldCfg.SetString("aetherkinCreatures", "0.3");
                AetherkinConfig.SetActive(cfg);
                AetherkinConfig.ApplySpawnConditions(api);
                double onceSum = etypes.Sum(e => e.Server.SpawnConditions.Worldgen.TriesPerChunk.avg);
                AetherkinConfig.ApplySpawnConditions(api);
                double twiceSum = etypes.Sum(e => e.Server.SpawnConditions.Worldgen.TriesPerChunk.avg);
                Say($"worldConfig aetherkinCreatures=0.3 composes idempotently (once={onceSum:0.0000}, twice={twiceSum:0.0000})",
                    onceSum > 0.0 && Math.Abs(onceSum - twiceSum) < 1e-6);

                worldCfg.SetString("aetherkinCreatures", "0");
                AetherkinConfig.SetActive(cfg);
                AetherkinConfig.ApplySpawnConditions(api);
                Say("worldConfig aetherkinCreatures=0 zeros spawns cleanly",
                    etypes.Sum(e => e.Server.SpawnConditions.Worldgen.TriesPerChunk.avg) == 0.0);
            }
            finally
            {
                AetherkinConfig.ClearBaselines();
                AetherkinConfig.SetActive(saved);
            }
        }

        static void CheckFloraDaylightGlow(string root)
        {
            // Bug #84: pale blossoms (Aetherbloom and Cloudspire Reed) must keep max face glow <= 25 across every stage & legacy grown shape
            string floraDir = Path.Combine(root, "assets", "aetherkin", "shapes", "block", "flora");
            int checkedFiles = 0, tooBright = 0;
            foreach (string path in Directory.GetFiles(floraDir, "*.json"))
            {
                string name = Path.GetFileName(path);
                if (!name.Contains("aetherbloom", StringComparison.OrdinalIgnoreCase) &&
                    !name.Contains("cloudspirereed", StringComparison.OrdinalIgnoreCase)) continue;
                checkedFiles++;
                var doc = JObject.Parse(File.ReadAllText(path));
                int maxGlow = MaxShapeGlow(doc["elements"]);
                if (maxGlow > 25)
                {
                    tooBright++;
                    Fail($"#84 {name}: face glow {maxGlow} exceeds daylight cap 25");
                }
            }
            Say($"#84 all {checkedFiles} Aetherbloom & Cloudspire Reed shapes keep face glow <= 25", checkedFiles >= 16 && tooBright == 0);
        }

        static int MaxShapeGlow(JToken elements)
        {
            int max = 0;
            if (elements is not JArray arr) return 0;
            foreach (var el in arr)
            {
                if (el["faces"] is JObject faces)
                    foreach (var prop in faces.Properties())
                        if (prop.Value is JObject face && face["glow"] != null)
                            max = Math.Max(max, (int)face["glow"]);
                max = Math.Max(max, MaxShapeGlow(el["children"]));
            }
            return max;
        }

        static void CheckSocietyBridgeAnnouncement(string root)
        {
            // AK-SPEC-30 (#59): bridge activates from ObjectCache["villagers.off"] + contract version, never by mod ID
            var log = Flights.Answers.To<ILogger>((_, _) => null);
            var events = Flights.Answers.To<IServerEventAPI>((m, _) => m == "RegisterGameTickListener" ? 1L : null);
            var world = Flights.Answers.To<IServerWorldAccessor>((m, _) => m switch { "get_ElapsedMilliseconds" => 5000L, _ => null });
            ICoreServerAPI MakeApi(Dictionary<string, object> cache) => Flights.Answers.To<ICoreServerAPI>((m, _) => m switch
            {
                "get_Side" => EnumAppSide.Server,
                "get_ObjectCache" => cache,
                "get_Logger" => log,
                "get_Event" => events,
                "get_World" => world,
                _ => null
            });

            var absent = new AetherSocietyBridge(MakeApi(new Dictionary<string, object>()));
            absent.Start();
            bool standaloneOk = !absent.Active;

            var oldContract = new AetherSocietyBridge(MakeApi(new Dictionary<string, object>
            {
                ["villagers.off"] = Array.Empty<string>(),
                [AetherSocietyBridge.ContractCacheKey] = 0
            }));
            oldContract.Start();
            bool oldRejected = !oldContract.Active;

            var validBridge = new AetherSocietyBridge(MakeApi(new Dictionary<string, object>
            {
                ["villagers.off"] = Array.Empty<string>(),
                [AetherSocietyBridge.ContractCacheKey] = AetherSocietyBridge.NeededContract
            }));
            validBridge.Start();
            bool validActive = validBridge.Active;
            validBridge.Dispose();

            var restingBridge = new AetherSocietyBridge(MakeApi(new Dictionary<string, object>
            {
                ["villagers.off"] = new[] { "aetherkin" }
            }));
            restingBridge.Start();
            bool restingOff = !restingBridge.Active;

            Say("#59 AetherSocietyBridge detects simulation by villagers.off + contract version (standalone, outdated, active, resting)",
                standaloneOk && oldRejected && validActive && restingOff);

            int leakedModIds = 0;
            foreach (string path in Directory.GetFiles(Path.Combine(root, "src"), "*.cs")
                .Concat(Directory.GetFiles(Path.Combine(root, "assets", "aetherkin"), "*.json", SearchOption.AllDirectories)))
            {
                string text = File.ReadAllText(path);
                if (text.Contains("kinandcraft", StringComparison.OrdinalIgnoreCase) ||
                    text.Contains("vsvillagers", StringComparison.OrdinalIgnoreCase))
                {
                    leakedModIds++;
                    Fail($"#59 hardcoded simulation mod ID found in {Path.GetRelativePath(root, path)}");
                }
            }
            Say("#59 zero hardcoded Kin & Craft mod IDs in src/ or assets/", leakedModIds == 0);
        }

        static void CheckConfigTogglesAndMountReach(string root)
        {
            var saved = AetherkinConfig.Current.Clone();
            try
            {
                var cfg = AetherkinConfig.CreateDefault();
                cfg.MaxMountDistanceBlocks = 4.5f;
                AetherkinConfig.SetActive(cfg);

                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", "sovereignwyrm.json")));
                var mount = Mount(def, "sovereignwyrm", EnumAppSide.Server, () => 10000, "aethergait", "aetherride");
                mount.SetSelectionBox(2.2f, 1.6f);
                mount.Pos.SetPos(100, 80, 100);
                var ride = mount.GetBehavior<EntityBehaviorAetherRide>();
                var rider = new Flights.Holder(150, 80, 100, null) { EntityId = 99 };

                // Negative: 50-block remote mount MUST be rejected across distance check, OnInteract, and AetherRideableSeat.CanMount
                bool farOk = cfg.IsWithinMountDistance(rider, mount, out double farDist);
                var handledFar = EnumHandling.PassThrough;
                ride.OnInteract(rider, null, null, EnumInteractMode.Interact, ref handledFar);
                bool seatFarOk = ride.Seats[0].CanMount(rider);
                Say($"50-block remote mount rejected (dist={farDist:0.0}m, OnInteract={handledFar}, seatCanMount={seatFarOk})",
                    !farOk && farDist > 40.0 && handledFar == EnumHandling.PreventDefault && !seatFarOk);

                // Negative: cross-dimension mount MUST be rejected even at matching X/Z
                rider.Pos.SetPos(101.5, 80, 100);
                rider.Pos.Dimension = 2;
                Say("cross-dimension mount rejected", !cfg.IsWithinMountDistance(rider, mount, out _));

                // Positive: close-range same-dimension mount MUST be allowed
                rider.Pos.Dimension = 0;
                rider.Pos.SetPos(102.5, 80, 100);
                bool nearOk = cfg.IsWithinMountDistance(rider, mount, out double nearDist);
                Say($"close-range mount allowed (surfaceDist={nearDist:0.0}m)", nearOk && nearDist <= 4.5);

                // Negative: global riding toggle, flying-mount toggle, and per-species toggle
                cfg.AllowRiding = false;
                Say("AllowRiding=false blocks sovereignwyrm & kilndrake",
                    !cfg.CanRideSpecies("sovereignwyrm", out _) && !cfg.CanRideSpecies("kilndrake", out _));

                cfg.AllowRiding = true;
                cfg.AllowFlyingMounts = false;
                Say("AllowFlyingMounts=false blocks sovereignwyrm while allowing kilndrake",
                    !cfg.CanRideSpecies("sovereignwyrm", out _) && cfg.CanRideSpecies("kilndrake", out _));

                cfg.AllowFlyingMounts = true;
                cfg.RideableSpeciesEnabled["sovereignwyrm"] = false;
                AetherkinConfig.SetActive(cfg);
                var handledDisabled = EnumHandling.PassThrough;
                ride.OnInteract(rider, null, null, EnumInteractMode.Interact, ref handledDisabled);
                Say("per-species riding disable blocks sovereignwyrm at close range while keeping aurelung enabled",
                    !cfg.CanRideSpecies("sovereignwyrm", out _) && cfg.CanRideSpecies("aurelung", out _)
                    && handledDisabled == EnumHandling.PreventDefault && !ride.Seats[0].CanMount(rider));
            }
            finally
            {
                AetherkinConfig.SetActive(saved);
            }
        }

        static void CheckJuvenileClassificationParity(string root, string[] species)
        {
            var saved = AetherkinConfig.Current.Clone();
            try
            {
                int mismatches = 0;
                foreach (string s in species)
                {
                    var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", s + ".json")));
                    bool jsonJuv = (bool?)def["behaviorConfigs"]?["aetherecology"]?["isJuvenile"] ?? false;
                    bool found = AetherkinConfig.TryGetSpeciesMeta(s, out var meta);
                    if (!found || meta.IsJuvenile != jsonJuv)
                    {
                        mismatches++;
                        Fail($"{s}: AetherkinConfig.IsJuvenile={(found ? meta.IsJuvenile.ToString() : "missing")} vs entity JSON isJuvenile={jsonJuv}");
                    }
                }
                Say($"all 33 species IsJuvenile flags match entity JSONs ({AetherkinConfig.AdultSpecies.Length} adults, {AetherkinConfig.JuvenileSpecies.Length} juveniles)",
                    mismatches == 0 && AetherkinConfig.AdultSpecies.Length == 17 && AetherkinConfig.JuvenileSpecies.Length == 16);

                var cfg = AetherkinConfig.CreateDefault();
                cfg.AllowJuvenileSpawns = false;
                bool allJuvBlocked = AetherkinConfig.JuvenileSpecies.All(sp => !cfg.CanSpawnSpecies(sp.Code));
                bool allAdultsAllowed = AetherkinConfig.AdultSpecies.All(sp => cfg.CanSpawnSpecies(sp.Code));
                bool glimmerBlocked = !cfg.CanSpawnSpecies("glimmerkit");
                Say("AllowJuvenileSpawns=false blocks all 16 juveniles (including glimmerkit) while keeping all 17 adults enabled",
                    allJuvBlocked && allAdultsAllowed && glimmerBlocked);
            }
            finally
            {
                AetherkinConfig.SetActive(saved);
            }
        }

        static void CheckLandMountSpeedScaling(string root)
        {
            var saved = AetherkinConfig.Current.Clone();
            try
            {
                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", "kilndrake.json")));
                long clockMs = 10_000;
                var log = Flights.Answers.To<ILogger>((_, _) => null);
                var cache = new Dictionary<string, object>();
                var rand = new Random(11);
                var grassBlock = new Block { Code = new AssetLocation("game", "soil-medium-normal"), BlockMaterial = EnumBlockMaterial.Soil };
                var blocks = Flights.Answers.To<IBlockAccessor>((m, _) => m switch
                {
                    "GetBlock" or "GetBlockRaw" => grassBlock,
                    "GetRainMapHeightAt" or "GetTerrainMapheightAt" => 79,
                    _ => null
                });
                ICoreAPI api = null;
                var world = Flights.Answers.To<IWorldAccessor>((m, _) => m switch
                {
                    "get_Side" => EnumAppSide.Server,
                    "get_ElapsedMilliseconds" => clockMs,
                    "get_Rand" => rand,
                    "get_Logger" => log,
                    "get_BlockAccessor" => blocks,
                    "get_Api" => api,
                    _ => null
                });
                api = Flights.Answers.To<ICoreAPI>((m, _) => m switch
                {
                    "get_Side" => EnumAppSide.Server,
                    "get_World" => world,
                    "get_Logger" => log,
                    "get_ObjectCache" => cache,
                    _ => null
                });

                var kiln = new EntityKilnDrake { Code = new AssetLocation("aetherkin", "kilndrake"), EntityId = 600, World = world, Api = api, State = EnumEntityState.Active, Alive = true, OnGround = true, AnimManager = new Moves() };
                var props = new EntityProperties { Code = kiln.Code, Server = new EntityServerProperties(Array.Empty<JsonObject>(), null), Client = new EntityClientProperties(Array.Empty<JsonObject>(), null) };
                typeof(Entity).GetProperty("Properties").SetValue(kiln, props);
                var gait = new EntityBehaviorAetherGait(kiln);
                var ride = new EntityBehaviorAetherRide(kiln);
                var loco = new EntityBehaviorAetherLocomotion(kiln);
                props.Server.Behaviors.Add(gait);
                props.Server.Behaviors.Add(ride);
                props.Server.Behaviors.Add(loco);
                gait.Initialize(props, new JsonObject(def["behaviorConfigs"]["aethergait"]));
                ride.Initialize(props, new JsonObject(def["behaviorConfigs"]["aetherride"]));
                loco.Initialize(props, new JsonObject(new JObject()));
                gait.AfterInitialized(true);
                ride.AfterInitialized(true);
                loco.AfterInitialized(true);
                kiln.Pos.SetPos(10, 80, 10);

                var rider = new Flights.Holder(10, 81, 10, null) { EntityId = 601 };
                var seat = (EntitySeat)ride.Seats[0];
                seat.Passenger = rider;
                seat.Controls.Forward = true;
                seat.Controls.Sprint = true;

                float MeasureSpeed(float mult)
                {
                    var cfg = AetherkinConfig.CreateDefault();
                    cfg.MountSpeedMultiplier = mult;
                    AetherkinConfig.SetActive(cfg);
                    for (int i = 0; i < 120; i++)
                    {
                        clockMs += 33;
                        loco.OnGameTick(0.033f);
                    }
                    return loco.LiveSpeedBps;
                }

                float spd1x = MeasureSpeed(1.0f);
                float spd15x = MeasureSpeed(1.5f);
                float spd06x = MeasureSpeed(0.6f);
                Say($"kilndrake mounted ground speed scales with MountSpeedMultiplier (0.6x={spd06x:0.00}, 1.0x={spd1x:0.00}, 1.5x={spd15x:0.00} b/s)",
                    spd1x > 3.0f && spd15x > spd1x * 1.35f && spd06x < spd1x * 0.72f);
            }
            finally
            {
                AetherkinConfig.SetActive(saved);
            }
        }

        static void CheckDimensionFlight(string root, string[] species)
        {
            // Bug #93: flyers outside dimension 0 must read local height Y (not Y + dim * 32768) and stay aloft
            int tested = 0;
            foreach (string s in species)
            {
                if (!new Stage(root, s, false).Profile.IsFlyer) continue;
                tested++;
                var d = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), s.Length + 9);
                d.Creature.Pos.SetPos(0.5, 88, 0.5);
                d.Creature.Pos.Dimension = 2;
                double low = 99;
                for (int i = 0; i < 20 * 30; i++)
                {
                    d.Step();
                    low = Math.Min(low, d.Above);
                }
                Say($"{s}: flies in dimension 2 without losing air (min AGL={low:0.0})", low >= 1.0);
            }
            Say($"Bug #93 verified across all {tested} flying species", tested == 14);
        }

        static void CheckStormLandingsAndActivity(string root)
        {
            // Bug #83 (AK-BUG-48): verify all four former storm-landing failures, narrow bank, open-ocean guard, and landing activity text
            // 1. Positive: Cloudling over lakes (wind 20 at once), starts 1 and 2 — zero water dips, within 128 blocks, soft touchdown
            foreach (int from in new[] { 1, 2 })
            {
                double x0 = from * 53, z0 = from * -31, x = x0, z = z0, decides = -1, lies = -1, meets = 0;
                var f = new Flights(root, "cloudling", (_, _) => 80, new Vec3d(16, 0, 12), "cloudling".Length + from, null, null, Lakes, Flights.Sizes(root, "cloudling").Usual);
                var p = f.Creature.Pos; p.SetPos(x0, 94, z0);
                var fell = new double[4];
                for (int i = 0; i < 120 * 30 && !(lies >= 0 && i > lies * 30 + 90); i++)
                {
                    double t = i / 30.0;
                    fell[i & 3] = -60 * p.Motion.Y;
                    f.Step();
                    if (decides < 0 && f.Lands) { decides = t; x = p.X; z = p.Z; }
                    if (f.Clip != "perch") lies = -1;
                    else if (lies < 0) { lies = t; meets = fell.Max(); if (decides < 0) { decides = t; x = p.X; z = p.Z; } }
                }
                double away = Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Z - z, 2));
                Say($"#83 cloudling lakes 20 at once start {from}: lands dry within 128m (dips={f.Dips}, away={away:0.0}m, touch={meets:0.0} b/s)",
                    lies >= 0 && f.Dips == 0 && away <= 128.0 && meets <= 4.0);
            }

            // 2. Positive: Cloudling still lands cleanly on narrow banks between lakes without dipping into water
            {
                static bool NarrowBanks(double x, double z) { double along = (0.8 * x + 0.6 * z) % 42; return (along < 0 ? along + 42 : along) < 30; }
                var f = new Flights(root, "cloudling", (_, _) => 80, new Vec3d(9.6, 0, 7.2), 19, null, null, NarrowBanks, Flights.Sizes(root, "cloudling").Usual);
                var p = f.Creature.Pos; p.SetPos(53, 94, -31);
                bool landed = false;
                for (int i = 0; i < 60 * 30 && !landed; i++)
                {
                    f.Step();
                    if (f.Clip == "perch") landed = true;
                }
                Say($"#83 cloudling lands dry on narrow 12-block banks in 12 b/s storm (landed={landed}, dips={f.Dips})",
                    landed && f.Dips == 0 && !NarrowBanks(p.X, p.Z));
            }

            // 3. Negative: Over open ocean (no dry land anywhere), Cloudling never dips or perches on water
            {
                var f = new Flights(root, "cloudling", (_, _) => 80, new Vec3d(16, 0, 12), 23, null, null, (_, _) => true, Flights.Sizes(root, "cloudling").Usual);
                var p = f.Creature.Pos; p.SetPos(0, 94, 0);
                bool perched = false;
                for (int i = 0; i < 30 * 30; i++)
                {
                    f.Step();
                    if (f.Clip == "perch") perched = true;
                }
                Say($"#83 cloudling over open ocean never dips or lands in water (dips={f.Dips}, perched={perched}, agl={f.Above:0.0})",
                    f.Dips == 0 && !perched && f.Above >= 0.5);
            }

            // 4. Positive: Rimeowlet and Tempest Leviathan in high mountains (peaks, 24 rising, start 4) — zero mid-flight stalls after launch & soft landing
            foreach (string sp in new[] { "rimeowlet", "tempestleviathan" })
            {
                System.Func<double, double, double> peaks = (x, z) => Hilly(x, z) + 100;
                double x0 = 4 * 53, z0 = 4 * -31;
                var f = new Flights(root, sp, peaks, new Vec3d(), sp.Length + 4, null, null, null, Flights.Sizes(root, sp).Usual);
                var p = f.Creature.Pos; p.SetPos(x0, peaks(x0, z0) + 14, z0);
                int lateStalls = 0, descentStalls = 0;
                double decides = -1, lies = -1, meets = 0;
                var fell = new double[4];
                for (int i = 0; i < 180 * 30 && !(lies >= 0 && i > lies * 30 + 90); i++)
                {
                    double t = i / 30.0, blows = 24.0 * Math.Min(1.0, t / 60.0);
                    f.Blows(blows * 0.8, blows * 0.6);
                    fell[i & 3] = -60 * p.Motion.Y;
                    f.Step();
                    if (f.State == "stalling")
                    {
                        if (decides >= 0) descentStalls++;
                        else if (t >= 2.0) lateStalls++;
                    }
                    if (decides < 0 && f.Lands) decides = t;
                    if (f.Clip != "perch") lies = -1;
                    else if (lies < 0) { lies = t; meets = fell.Max(); if (decides < 0) decides = t; }
                }
                Say($"#83 {sp} peaks 24 rising start 4: zero mid-flight/descent stalls and soft touchdown (late={lateStalls}, descent={descentStalls}, touch={meets:0.0} b/s)",
                    lies >= 0 && lateStalls == 0 && descentStalls == 0 && meets <= 4.0);
            }

                // 5. Positive + negative: Landing activity text updates immediately on storm descent, touchdown, takeoff, roost descent, and respects rider mount
            {
                var f = new Flights(root, "rimeowlet", (_, _) => 80, new Vec3d(1, 0, 0), 7, null, null, null, Flights.Sizes(root, "rimeowlet").Usual);
                var c = f.Creature;
                c.Pos.SetPos(0.5, 92, 0.5);
                f.Lives(2.0); // Rimeowlet is nocturnal: awake at 02:00
                for (int i = 0; i < 90; i++) f.Step(); // warm up steady flight

                // Sudden storm: after the next 4 Hz atmosphere sample (~0.3s, well before 2.0s ecology timer), activity must immediately say shelter-seeking!
                f.Blows(16, 12);
                for (int i = 0; i < 10; i++) f.Step();
                string duringStorm = c.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                bool sawStormSeek = duringStorm == "Looking for shelter from the wind";

                bool landed = false;
                for (int i = 0; i < 40 * 30 && !landed; i++)
                {
                    f.Step();
                    if (f.Clip == "perch") landed = true;
                }
                string onGroundStorm = c.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                bool sawWaiting = landed && onGroundStorm == "Waiting for the wind to drop";

                // Calm returns -> takes off and leaves "Waiting for the wind to drop"
                f.Blows(1, 0);
                bool tookOff = false;
                for (int i = 0; i < 20 * 30 && !tookOff; i++)
                {
                    f.Step();
                    if (f.Clip != "perch") tookOff = true;
                }
                for (int i = 0; i < 5; i++) f.Step();
                string afterTakeoff = c.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                bool clearedWaiting = tookOff && afterTakeoff != "Waiting for the wind to drop" && afterTakeoff != "Looking for shelter from the wind";
                Say($"#83 storm landing activity transitions immediately (seek='{duringStorm}', ground='{onGroundStorm}', takeoff='{afterTakeoff}')",
                    sawStormSeek && sawWaiting && clearedWaiting);

                // Roost directive (including Kin & Craft simulation mode): must say "Looking for a place to rest" while airborne, then "Resting" once perched
                var r = new Flights(root, "aurelung", (_, _) => 80, new Vec3d(1, 0, 0), 11, null, null, null, Flights.Sizes(root, "aurelung").Usual);
                r.Creature.Pos.SetPos(0.5, 92, 0.5);
                r.IsTold();
                r.Lives(12.0);
                var eco = r.Creature.GetBehavior<EntityBehaviorAetherEcology>();
                eco.ApplySocietyDirective("roost", 0.5, 80, 0.5, 500);
                string immediateRoost = r.Creature.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                bool sawDescentLook = false;
                bool roostLanded = false;
                for (int i = 0; i < 40 * 30 && !roostLanded; i++)
                {
                    r.Step();
                    if (r.Lands && r.Clip != "perch")
                        sawDescentLook = r.Creature.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "") == "Looking for a place to rest";
                    if (r.Clip == "perch") roostLanded = true;
                }
                string perchedRoost = r.Creature.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                Say($"#83 roost landing says looking while descending and Resting once perched (init='{immediateRoost}', descentOk={sawDescentLook}, perched='{perchedRoost}')",
                    immediateRoost == "Looking for a place to rest" && sawDescentLook && roostLanded && perchedRoost == "Resting");

                // Negative: NotifyLandingState must not overwrite "Carrying a rider" while a rider is mounted
                var ridden = new Flights(root, "aurelung", (_, _) => 80, new Vec3d(1, 0, 0), 13, null, null, null, Flights.Sizes(root, "aurelung").Usual);
                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", "aurelung.json")));
                var gaitBeh = new EntityBehaviorAetherGait(ridden.Creature);
                var rideBeh = new EntityBehaviorAetherRide(ridden.Creature);
                ridden.Creature.Properties.Server.Behaviors.Add(gaitBeh);
                ridden.Creature.Properties.Server.Behaviors.Add(rideBeh);
                gaitBeh.Initialize(ridden.Creature.Properties, new JsonObject(def["behaviorConfigs"]["aethergait"]));
                rideBeh.Initialize(ridden.Creature.Properties, new JsonObject(def["behaviorConfigs"]["aetherride"]));
                gaitBeh.AfterInitialized(true);
                rideBeh.AfterInitialized(true);
                ((EntitySeat)rideBeh.Seats[0]).Passenger = new Flights.Holder(0.5, 88, 0.5, null);
                ridden.Creature.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrActivity, "Carrying a rider");
                ridden.Creature.GetBehavior<EntityBehaviorAetherEcology>().NotifyLandingState(sitsOut: false, flees: true, comes: true, lies: false);
                string riddenActivity = ridden.Creature.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                Say($"#83 NotifyLandingState preserves 'Carrying a rider' when mounted (activity='{riddenActivity}')",
                    riddenActivity == "Carrying a rider");
            }
        }

        static void CheckMountedCombat(string root)
        {
            var saved = AetherkinConfig.Current.Clone();
            AetherElementalAttacks.ClearRuntimeState();
            try
            {
                var cfg = AetherkinConfig.CreateDefault();
                cfg.AllowRiderMountAttack = true;
                cfg.AllowMountAttackPvP = false;
                cfg.RiderMeleeCooldownSeconds = 1.5f;
                cfg.RiderAttackCooldownSeconds = 5.0f;
                AetherkinConfig.SetActive(cfg);

                long clockMs = 20_000;
                var spawnedEntities = new List<Entity>();
                var log = Flights.Answers.To<ILogger>((_, _) => null);
                var rand = new Random(7);
                ICoreAPI api = null;
                IWorldAccessor world = null;

                world = Flights.Answers.To<IWorldAccessor>((m, a) => m switch
                {
                    "get_Side" => EnumAppSide.Server,
                    "get_ElapsedMilliseconds" => clockMs,
                    "get_Rand" => rand,
                    "get_Logger" => log,
                    "get_Api" => api,
                    "GetEntitiesAround" => spawnedEntities.ToArray(),
                    "RegisterCallback" => 0L,
                    _ => null
                });
                api = Flights.Answers.To<ICoreAPI>((m, _) => m switch
                {
                    "get_Side" => EnumAppSide.Server,
                    "get_World" => world,
                    "get_Logger" => log,
                    _ => null
                });

                // Build a live Kiln Drake mount with melee + breath clips, rideable seat, & a target entity
                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", "kilndrake.json")));
                var kiln = new EntityKilnDrake { Code = new AssetLocation("aetherkin", "kilndrake"), EntityId = 500, World = world, Api = api, State = EnumEntityState.Active, Alive = true, AnimManager = new Moves() };
                var kilnProps = new EntityProperties
                {
                    Code = kiln.Code,
                    EyeHeight = 1.1,
                    Server = new EntityServerProperties(Array.Empty<JsonObject>(), null),
                    Client = new EntityClientProperties(Array.Empty<JsonObject>(), null)
                    {
                        Animations = new[]
                        {
                            new AnimationMetaData { Code = "attack", Animation = "attack" },
                            new AnimationMetaData { Code = "breath", Animation = "breath" }
                        }
                    }
                };
                typeof(Entity).GetProperty("Properties").SetValue(kiln, kilnProps);
                var kilnGait = new EntityBehaviorAetherGait(kiln);
                var kilnRide = new EntityBehaviorAetherRide(kiln);
                kilnProps.Server.Behaviors.Add(kilnGait);
                kilnProps.Server.Behaviors.Add(kilnRide);
                kilnGait.Initialize(kilnProps, new JsonObject(def["behaviorConfigs"]["aethergait"]));
                kilnRide.Initialize(kilnProps, new JsonObject(def["behaviorConfigs"]["aetherride"]));
                kilnGait.AfterInitialized(true);
                kilnRide.AfterInitialized(true);
                kiln.SetSelectionBox(1.35f, 1.1f);
                kiln.Pos.SetPos(10, 80, 10);
                kiln.Pos.Yaw = 0f; // facing +Z

                var enemy = new TestDamageTarget { Code = new AssetLocation("game", "drifter"), EntityId = 501, World = world, Api = api, State = EnumEntityState.Active, Alive = true };
                typeof(Entity).GetProperty("Properties").SetValue(enemy, new EntityProperties { Code = enemy.Code, Server = new EntityServerProperties(Array.Empty<JsonObject>(), null), Client = new EntityClientProperties(Array.Empty<JsonObject>(), null) });
                enemy.SetSelectionBox(0.8f, 1.8f);
                enemy.Pos.SetPos(10, 80, 13.0);

                var ally = new TestDamageTarget { Code = new AssetLocation("aetherkin", "chronofox"), EntityId = 502, World = world, Api = api, State = EnumEntityState.Active, Alive = true };
                var allyProps = new EntityProperties { Code = ally.Code, Server = new EntityServerProperties(Array.Empty<JsonObject>(), null), Client = new EntityClientProperties(Array.Empty<JsonObject>(), null) };
                typeof(Entity).GetProperty("Properties").SetValue(ally, allyProps);
                var allyEco = new EntityBehaviorAetherEcology(ally);
                allyProps.Server.Behaviors.Add(allyEco);
                ally.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerUid, "rider-1");
                ally.SetSelectionBox(0.7f, 0.8f);
                ally.Pos.SetPos(10, 80, 12.5);

                spawnedEntities.AddRange(new Entity[] { kiln, enemy, ally });

                // Positive: natural melee strike damages enemy in front, ignores bonded ally
                bool meleed = AetherElementalAttacks.ExecuteDirectedMelee(kiln, null, 0.0, 0.0, out int meleeHits);
                Say($"mounted natural melee hits hostile ({enemy.TotalDamage:0.0} dmg) and protects bonded companion ({ally.TotalDamage:0.0} dmg)",
                    meleed && meleeHits == 1 && enemy.TotalDamage > 5f && ally.TotalDamage == 0f);

                // Positive: natural breath hits hostile at range, ignores bonded ally
                enemy.TotalDamage = 0f;
                enemy.Pos.SetPos(10, 80, 15.0);
                bool breathed = AetherElementalAttacks.ExecuteDirectedBreath(kiln, null, 0.0, 0.0, out int breathHits);
                Say($"mounted natural breath hits hostile ({enemy.TotalDamage:0.0} dmg) and protects bonded companion ({ally.TotalDamage:0.0} dmg)",
                    breathed && breathHits == 1 && enemy.TotalDamage > 4f && ally.TotalDamage == 0f);

                // Positive: breath & melee work cleanly in dimension 2 (verifies InternalY fix!)
                enemy.TotalDamage = 0f;
                kiln.Pos.Dimension = 2;
                enemy.Pos.Dimension = 2;
                enemy.Pos.SetPos(10, 80, 13.0);
                bool dim2Melee = AetherElementalAttacks.ExecuteDirectedMelee(kiln, null, 0.0, 0.0, out int dim2MeleeHits);
                bool dim2Breath = AetherElementalAttacks.ExecuteDirectedBreath(kiln, null, 0.0, 0.0, out int dim2BreathHits);
                Say($"mounted melee & breath both hit in dimension 2 (meleeHits={dim2MeleeHits}, breathHits={dim2BreathHits})",
                    dim2Melee && dim2MeleeHits == 1 && dim2Breath && dim2BreathHits == 1);

                // Positive: all 14 rideable species have BOTH melee and breath attacks (including galewingmanta & lumenmoth without crashing on missing clips)
                kiln.Pos.Dimension = 0;
                enemy.Pos.Dimension = 0;
                enemy.Pos.SetPos(10, 80, 12.8);
                int all14Ok = 0;
                foreach (var sp in AetherkinConfig.RideableSpecies)
                {
                    kiln.Code = new AssetLocation("aetherkin", sp.Code);
                    bool mOk = AetherElementalAttacks.ExecuteDirectedMelee(kiln, null, 0.0, 0.0, out int mh);
                    bool bOk = AetherElementalAttacks.ExecuteDirectedBreath(kiln, null, 0.0, 0.0, out int bh);
                    if (mOk && mh >= 1 && bOk && bh >= 1) all14Ok++;
                }
                Say($"all {all14Ok}/14 rideable mounts execute both natural melee and breath attacks", all14Ok == 14);

                // Positive & negative: TryRiderAttack full seat + cooldown + stamina drain/reject/regen + config-disable flow
                kiln.Code = new AssetLocation("aetherkin", "kilndrake");
                var riderEntity = new EntityPlayer { EntityId = 503, World = world, Api = api, State = EnumEntityState.Active, Alive = true };
                riderEntity.Pos.SetPos(10, 81, 10);
                riderEntity.Pos.Yaw = 0f;
                riderEntity.Pos.Pitch = (float)Math.PI; // level aim
                ((EntitySeat)kilnRide.Seats[0]).Passenger = riderEntity;

                AetherElementalAttacks.ClearRuntimeState();
                float startStam = AetherElementalAttacks.GetMountStamina(kiln);
                bool firstMelee = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);
                float afterMeleeStam = AetherElementalAttacks.GetMountStamina(kiln);
                bool cdMelee = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out string cdMsg);
                Say($"TryRiderMelee succeeds once (stamina {startStam:0}->{afterMeleeStam:0}) and rejects immediate repeat during cooldown",
                    firstMelee && afterMeleeStam < startStam && !cdMelee && !string.IsNullOrEmpty(cdMsg));

                bool firstBreath = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: false, out _);
                float afterBreathStam = AetherElementalAttacks.GetMountStamina(kiln);
                bool cdBreath = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: false, out string breathCdMsg);
                Say($"TryRiderBreath succeeds (stamina -> {afterBreathStam:0}) and rejects repeat during breath cooldown",
                    firstBreath && afterBreathStam < afterMeleeStam && !cdBreath && !string.IsNullOrEmpty(breathCdMsg));

                // Advance past first melee's 1.5s cooldown so m2 and m3 succeed, then verify passive regeneration
                cfg.RiderMeleeCooldownSeconds = 0.6f;
                AetherkinConfig.SetActive(cfg);
                clockMs += 1550; // first melee CD (1.5s) expired
                bool m2 = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);
                clockMs += 650; // second melee CD (0.6s) expired
                bool m3 = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);
                float lowStam = AetherElementalAttacks.GetMountStamina(kiln);
                clockMs += 5000;
                float regenedStam = AetherElementalAttacks.GetMountStamina(kiln);
                Say($"mount stamina regenerates over time ({lowStam:0} -> {regenedStam:0})", m2 && m3 && regenedStam > lowStam + 30f);

                // Negative: breath while winded (stamina < 45) is rejected cleanly after breath + rapid melee combo
                AetherElementalAttacks.ClearRuntimeState();
                cfg.RiderAttackCooldownSeconds = 2.0f;
                cfg.RiderMeleeCooldownSeconds = 0.6f;
                AetherkinConfig.SetActive(cfg);
                bool comboOk = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: false, out _); // 100 -> 55
                comboOk &= AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);      // 55 -> 35
                clockMs += 650;
                comboOk &= AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);      // ~47 -> 27
                clockMs += 650;
                comboOk &= AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);      // ~39 -> 19
                clockMs += 650;
                comboOk &= AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out _);      // ~31 -> 11
                clockMs += 100; // breath 2.0s cooldown expired (total +2050ms), stamina ~13 < 45!
                bool bWinded = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: false, out string windedMsg);
                Say($"mount breath rejected when winded after combo (msg='{windedMsg}')",
                    comboOk && !bWinded && windedMsg != null && windedMsg.Contains("stamina", StringComparison.OrdinalIgnoreCase));

                // Negative: disabling AllowRiderMountAttack blocks both melee and breath
                cfg.AllowRiderMountAttack = false;
                AetherkinConfig.SetActive(cfg);
                clockMs += 10_000;
                bool disMelee = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: true, out string disMsg1);
                bool disBreath = AetherElementalAttacks.TryRiderAttack(kiln, riderEntity, null, isMelee: false, out string disMsg2);
                Say("AllowRiderMountAttack=false blocks both mounted melee and breath attacks",
                    !disMelee && !disBreath && !string.IsNullOrEmpty(disMsg1) && !string.IsNullOrEmpty(disMsg2));

                // Negative: another player is protected from mount attack when AllowMountAttackPvP=false
                var otherPlayer = new EntityPlayer { EntityId = 504, World = world, Api = api, State = EnumEntityState.Active, Alive = true };
                bool pvpBlocked = AetherElementalAttacks.IsFriendlyTarget(kiln, null, otherPlayer, allowMountPvP: false);
                bool pvpAllowed = !AetherElementalAttacks.IsFriendlyTarget(kiln, null, otherPlayer, allowMountPvP: true);
                Say("PvP friendly-fire guard blocks player damage when AllowMountAttackPvP=false and allows when true", pvpBlocked && pvpAllowed);

                // Negative: AetherRideableSeat.CanMount enforces RequireBondToRide & OwnerUid even at close range
                var eco = new EntityBehaviorAetherEcology(kiln);
                kilnProps.Server.Behaviors.Add(eco);
                eco.Initialize(kilnProps, new JsonObject(def["behaviorConfigs"]["aetherecology"]));
                cfg.AllowRiding = true;
                cfg.AllowLandMounts = true;
                cfg.RequireBondToRide = true;
                AetherkinConfig.SetActive(cfg);
                ((EntitySeat)kilnRide.Seats[0]).Passenger = null;
                riderEntity.Pos.SetPos(11.5, 80, 10);
                riderEntity.WatchedAttributes.SetString("playerUID", "rider-1");
                bool wildSeatBlocked = !kilnRide.Seats[0].CanMount(riderEntity);
                kiln.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerUid, "other-owner");
                bool foreignSeatBlocked = !kilnRide.Seats[0].CanMount(riderEntity);
                Say("AetherRideableSeat.CanMount blocks wild unbonded mounts and foreign-owned mounts at close range",
                    wildSeatBlocked && foreignSeatBlocked);

                // Positive: OnDespawn prunes mount stamina and attack cooldown state cleanly
                AetherElementalAttacks.OnDespawn(kiln.EntityId);
                float postDespawnStam = AetherElementalAttacks.GetMountStamina(kiln);
                Say($"AetherElementalAttacks.OnDespawn resets pruned mount state cleanly (stamina={postDespawnStam:0})",
                    Math.Abs(postDespawnStam - AetherElementalAttacks.MaxMountStamina) < 0.1f);
            }
            finally
            {
                AetherElementalAttacks.ClearRuntimeState();
                AetherkinConfig.SetActive(saved);
            }
        }

        sealed class TestDamageTarget : EntityAgent
        {
            public float TotalDamage;
            public override bool ReceiveDamage(DamageSource damageSource, float damage)
            {
                TotalDamage += damage;
                return damage > 0f;
            }
        }
    }
}
