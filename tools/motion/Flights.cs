using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    /// <summary>
    /// Lets one wild flyer live on a server that is not there: real flight behaviour, real numbers of the species, hills, wind and,
    /// if wanted, a player who holds out food. Minutes of flight take a moment.
    /// </summary>
    public sealed class Flights
    {
        const double Dt = 1 / 30.0;

        public readonly EntityAgent Creature;
        readonly EntityBehaviorAetherFlight flight;
        readonly EntityBehaviorAetherEcology ecology;
        readonly Sky sky;
        readonly double sinks, slows, half;

        public double Airspeed { get; private set; }
        public double Above => Creature.Pos.Y - sky.Top(Creature.Pos.X, Creature.Pos.Z);
        public double Speed => 60 * Math.Sqrt(Creature.Pos.Motion.X * Creature.Pos.Motion.X + Creature.Pos.Motion.Z * Creature.Pos.Motion.Z);
        /// <summary>It is on its way down to a place that it chose.</summary>
        public bool Lands => ((AetherLanding)typeof(EntityBehaviorAetherFlight).GetField("landing", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(flight)).Comes;
        public string State => Creature.WatchedAttributes.GetString("aetherFlightState", "");
        public string Clip => Creature.AnimManager.IsAnimationActive("perch") ? "perch" : Creature.AnimManager.IsAnimationActive("fly") ? "fly" : "hover";

        /// <summary>From now on the wind blows like this, in blocks per second.</summary>
        public void Blows(double x, double z) => sky.Wind.Set(x, 0, z);

        /// <summary>From now on it has needs and hours of the day, from this hour on. An hour takes two minutes, as in the game.</summary>
        public void Lives(double hour) => sky.Hour = hour;
        /// <summary>A simulation decides what it does, as with Kin &amp; Craft.</summary>
        public void IsTold() { sky.Told = true; if (!AetherkinSystem.SimulationDecides(sky.Api)) throw new InvalidOperationException("the stand-in for the simulation does not decide"); }
        /// <summary>Where campfires burn.</summary>
        public System.Func<int, int, bool> Hearth { set => sky.Hearth = value; }
        /// <summary>A roof over all of the land, its top at this height.</summary>
        public int Roof { set => sky.Roof = value; }

        /// <summary>How fast the species has to fly for its wings to carry it. Nothing for those that float.</summary>
        public double CarriedAbove { get; }

        public Flights(string root, string species, System.Func<double, double, double> top, Vec3d wind, int seed = 1, EntityPlayer host = null, Entity other = null, System.Func<double, double, bool> water = null, double size = 1)
        {
            var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", species + ".json")));
            sky = new Sky(top, wind, seed, host, other, water);
            var type = typeof(AetherProceduralRig).Assembly.GetType("Aetherkin." + def["class"].ToString().Split('.').Last(), true);
            Creature = (EntityAgent)Activator.CreateInstance(type);
            Creature.Code = new AssetLocation("aetherkin", species); Creature.EntityId = seed;
            Creature.World = sky.World; Creature.Api = sky.Api;
            Creature.State = EnumEntityState.Active;
            Creature.SelectionBox = def["hitboxSize"] is { } b ? Cube(b) : def["collisionBoxSize"] is { } c ? Cube(c) : new Cuboidf(-0.5f, 0, -0.5f, 0.5f, 1, 0.5f);
            // The body the game stops at walls. It grows with the animal, up to a point
            half = Creature.SelectionBox.XSize / 2 * Math.Min(size, 2.2); Creature.CollisionBox = Creature.SelectionBox.Clone();
            if (size != 1) { Creature.SelectionBox = Creature.SelectionBox.Clone(); Creature.SelectionBox.Set(Creature.SelectionBox.X1 * (float)size, 0, Creature.SelectionBox.Z1 * (float)size, Creature.SelectionBox.X2 * (float)size, Creature.SelectionBox.Y2 * (float)size, Creature.SelectionBox.Z2 * (float)size); }
            slows = def["attributes"]?["physics"]?["airDragFallingFactor"] is not { } factor ? 1 : (double)factor;
            JsonObject Of(string code) => new(def["behaviorConfigs"][code] ?? throw new InvalidDataException($"{species} has no settings for {code}"));
            var props = new EntityProperties { Code = Creature.Code, Habitat = EnumHabitat.Air, Server = new EntityServerProperties(new JsonObject[0], null), Client = new EntityClientProperties(new JsonObject[0], null) };
            typeof(Entity).GetProperty("Properties").SetValue(Creature, props);
            Creature.WatchedAttributes.SetFloat("aetherScale", (float)size);
            Creature.Pos.SetPos(0, top(0, 0) + 8, 0);
            Creature.AnimManager = new Clips();
            if (def["behaviorConfigs"]["aetherflight"] == null) return;
            flight = new EntityBehaviorAetherFlight(Creature); ecology = new EntityBehaviorAetherEcology(Creature);
            props.Server.Behaviors.Add(flight); props.Server.Behaviors.Add(ecology);
            flight.Initialize(props, Of("aetherflight")); ecology.Initialize(props, Of("aetherecology"));
            var aero = AetherAtmosphere.GetProfile(species);
            CarriedAbove = aero.Mode == AetherFlightMode.AerodynamicWing ? Math.Sqrt(2 * aero.BaseMassKg * 9.81 / (1.225 * aero.BaseAreaM2 * aero.MaxLiftCoeff)) : 0;
        }

        /// <summary>From the eyes of a player to the nearest point of the creature.</summary>
        public double Reach(EntityPlayer from)
        {
            var b = Creature.SelectionBox; var p = Creature.Pos; double x = from.Pos.X, y = from.Pos.Y + 1.7, z = from.Pos.Z;
            double dx = x - Math.Clamp(x, p.X + b.X1, p.X + b.X2), dy = y - Math.Clamp(y, p.Y + b.Y1, p.Y + b.Y2), dz = z - Math.Clamp(z, p.Z + b.Z1, p.Z + b.Z2);
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        /// <summary>When it is awake: diurnal, nocturnal, crepuscular or all.</summary>
        public static string Awake(string root, string species) =>
            (string)JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", species + ".json")))["behaviorConfigs"]["aetherecology"]["circadian"];

        /// <summary>How big it usually is in the wild, against its data, and how big at most.</summary>
        public static (double Usual, double Largest) Sizes(string root, string species)
        {
            var grows = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", species + ".json")))["behaviorConfigs"]?["aethergrowth"];
            return grows == null ? (1, 1) : (Math.Clamp(1, (double)grows["minSpawnScale"], (double)grows["maxSpawnScale"]), (double)grows["maxSpawnScale"]);
        }

        public static string Food(string root, string species)
        {
            var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", species + ".json")));
            return (string)def["behaviorConfigs"]["aetherecology"]["dietKeywords"][0];
        }

        static Cuboidf Cube(JToken b) => new(-(float)b["x"] / 2, 0, -(float)b["x"] / 2, (float)b["x"] / 2, (float)b["y"], (float)b["x"] / 2);

        /// <summary>How fast it ran into a hillside, at most.</summary>
        public double Hit { get; private set; }

        /// <summary>How often it got into water.</summary>
        public int Dips { get; private set; }

        /// <summary>The game was slow and moves it twice for every time that it thinks.</summary>
        public bool Lags;

        /// <summary>No player is near: it thinks, and the game does not move it.</summary>
        public bool Sleeps;

        public void Step()
        {
            double dt = Lags ? 2 * Dt : Dt;
            if (!Lags || (moves++ & 1) == 0)
            {
                if (sky.Hour is { } hour) { sky.Hour = hour + dt / 120; ecology.OnGameTick((float)dt); }
                flight.OnGameTick((float)dt);
            }
            if (!Sleeps) Move();
            var m = Creature.Pos.Motion; Airspeed = Math.Sqrt(Math.Pow(m.X * 60 - sky.Wind.X, 2) + Math.Pow(m.Z * 60 - sky.Wind.Z, 2));
        }

        int moves; double rubs;

        /// <summary>
        /// One tick of the game's own physics for an animal of the air: friction on the ground, its drag in air or water, then the
        /// way down or up, then to both sides with the whole width of the body. The game lets an animal step up a block only when it
        /// walks, and the flight gives it no steps, so every block is a wall.
        /// </summary>
        void Move()
        {
            var p = Creature.Pos; var m = p.Motion; double fell = m.Y; bool wet = Creature.FeetInLiquid;
            if (Creature.OnGround) rubs = 0.15;
            if (rubs > 0) { rubs -= Dt; m.X *= 0.49; m.Z *= 0.49; }
            double drag = Math.Pow(wet ? 0.92 : 1 - 0.017 * slows, 33 * Dt); m.X *= drag; m.Y *= drag; m.Z *= drag;

            double y = p.Y + m.Y * 60 * Dt, ground = Floor(p.X - half, p.Z - half, p.X + half, p.Z + half, p.Y); bool lands = m.Y * 60 * Dt < -1e-4 && y <= ground;
            if (lands) { y = ground; m.Y = 0; }
            p.Y = y; Creature.CollidedVertically = lands; Creature.OnGround = lands && fell <= 0;

            bool wall = false; double way = m.X * 60 * Dt, to = Free(way, p.X, c => Floor(c + 0.5, p.Z - half, c + 0.5, p.Z + half, 999) > p.Y + 1e-4);
            if (to != p.X + way) { Hit = Math.Max(Hit, Math.Abs(m.X * 60)); m.X = 0; wall = true; }
            p.X = to; way = m.Z * 60 * Dt; to = Free(way, p.Z, c => Floor(p.X - half, c + 0.5, p.X + half, c + 0.5, 999) > p.Y + 1e-4);
            if (to != p.Z + way) { Hit = Math.Max(Hit, Math.Abs(m.Z * 60)); m.Z = 0; wall = true; }
            p.Z = to; Creature.CollidedHorizontally = wall;
            Creature.FeetInLiquid = sky.Water != null && sky.Water(p.X, p.Z) && p.Y < sky.Top(p.X, p.Z) - 0.05;
            if (Creature.FeetInLiquid && !wet) Dips++;
        }

        /// <summary>How far the side of the body gets before the first column that stops it.</summary>
        double Free(double way, double at, System.Func<int, bool> stops)
        {
            if (way > 0) for (int c = (int)Math.Ceiling(at + half - 1e-6); c < at + half + way; c++) if (stops(c)) return Math.Max(at, c - half - 1e-7);
            if (way < 0) for (int c = (int)Math.Floor(at - half + 1e-6) - 1; c + 1 > at - half + way; c--) if (stops(c)) return Math.Min(at, c + 1 + half + 1e-7);
            return at + way;
        }

        /// <summary>The highest ground under the body that is not above it. The bed of water is four blocks down.</summary>
        double Floor(double x1, double z1, double x2, double z2, double above)
        {
            double most = double.NegativeInfinity;
            for (int x = (int)Math.Floor(x1 + 1e-6); x < Math.Max(x2 - 1e-6, Math.Floor(x1 + 1e-6) + 0.5); x++)
                for (int z = (int)Math.Floor(z1 + 1e-6); z < Math.Max(z2 - 1e-6, Math.Floor(z1 + 1e-6) + 0.5); z++)
                {
                    double top = sky.Top(x, z) - (sky.Water != null && sky.Water(x, z) ? 4 : 0);
                    if (top <= above + 1e-4) most = Math.Max(most, top);
                }
            return most;
        }

        /// <summary>Somebody who counts what hits them.</summary>
        public sealed class Victim : EntityAgent
        {
            public double Hurt; public int Hits;
            public override bool Alive => true;
            public override bool ReceiveDamage(DamageSource source, float damage) { Hurt += damage; Hits++; return true; }
        }

        /// <summary>
        /// The creature is angry at somebody in front of it, who stands still or, once the breath is announced, walks round it.
        /// Returns seconds from the announcement to the hit, or -1, and whether it announced it at all.
        /// </summary>
        public static (double Lands, bool Announced, double Hurt) Breathes(string root, string species, bool stepsAside)
        {
            var victim = new Victim { EntityId = 77 }; var f = new Flights(root, species, (_, _) => 80, new Vec3d(), 1, null, victim) { };
            var c = (EntityAetherBase)f.Creature; c.Pos.SetPos(0, 80, 0); victim.Pos.SetPos(0, 80, 5);
            c.WatchedAttributes.SetLong("aetherProvokedTarget", 77); c.WatchedAttributes.SetDouble("aetherProvokedUntilHours", 0.001);
            var breather = new AetherElementalAttacks.Breather(); double began = -1;
            for (int i = 0; i < 60 * 3; i++)
            {
                breather.Tick(c, (float)(1 / 60.0));
                if (began < 0 && c.AnimManager.IsAnimationActive("breath")) began = i / 60.0;
                if (victim.Hits > 0) return (i / 60.0 - began, began >= 0, victim.Hurt);
                if (stepsAside && began >= 0) { double way = Math.Min(1.6, (i / 60.0 - began) * 4 / 5 * 2.2); victim.Pos.SetPos(5 * Math.Sin(way), 80, 5 * Math.Cos(way)); }
            }
            return (-1, began >= 0, 0);
        }

        /// <summary>A player who counts what hits them.</summary>
        public sealed class Somebody : EntityPlayer
        {
            public int Hits; public bool Lives = true, Spared;
            public override bool Alive => Lives;
            public override bool ReceiveDamage(DamageSource source, float damage) { if (Spared) return false; Hits++; return true; }
        }

        /// <summary>
        /// A flyer that breathes is angry at a player five blocks before it. What happens to them, from the first moment and in the
        /// moment the breath is announced? Returns how often it hits, and how far it pushes.
        /// </summary>
        public static (int Hits, double Push) BreathesAt(string root, string species, Action<EntityAgent, Somebody> first, Action<EntityAgent, Somebody> then)
        {
            var who = new Somebody { EntityId = 77 }; who.WatchedAttributes.SetString("playerUID", "somebody");
            var c = (EntityAetherBase)new Flights(root, species, (_, _) => 80, new Vec3d(), 1, null, who).Creature; c.Pos.SetPos(0, 80, 0); who.Pos.SetPos(0, 80, 5);
            c.WatchedAttributes.SetLong("aetherProvokedTarget", 77); c.WatchedAttributes.SetDouble("aetherProvokedUntilHours", 0.001);
            first?.Invoke(c, who); var breather = new AetherElementalAttacks.Breather(); bool announced = false;
            for (int i = 0; i < 60 * 3; i++)
            {
                breather.Tick(c, 1 / 60f);
                if (!announced && c.AnimManager.IsAnimationActive("breath")) { announced = true; then?.Invoke(c, who); }
            }
            return (who.Hits, who.Pos.Motion.Length());
        }

        /// <summary>A player who stands somewhere and holds something.</summary>
        public sealed class Holder : EntityPlayer
        {
            readonly ItemSlot slot = new DummySlot();
            public Holder(double x, double y, double z, string food)
            {
                State = EnumEntityState.Active; Pos.SetPos(x, y, z);
                if (food != null) slot.Itemstack = new ItemStack(new Item { Code = new AssetLocation("game", food), ItemId = 1 });
            }
            public override ItemSlot RightHandItemSlot => slot;
            public override ItemSlot LeftHandItemSlot => null;
            public override bool Alive => true;
        }

        sealed class Clips : AnimationManager
        {
            public override bool IsAnimationActive(params string[] codes) => codes.Any(ActiveAnimationsByAnimCode.ContainsKey);
            public override bool StartAnimation(string code) { ActiveAnimationsByAnimCode[code] = new AnimationMetaData { Code = code, Animation = code }; return true; }
            public override void StopAnimation(string code) => ActiveAnimationsByAnimCode.Remove(code);
        }

        sealed class Sky
        {
            public readonly System.Func<double, double, double> Top; public readonly System.Func<double, double, bool> Water; public readonly Vec3d Wind; public readonly IWorldAccessor World; public readonly ICoreAPI Api; public double? Hour; public System.Func<int, int, bool> Hearth; public int? Roof;

            /// <summary>As with Kin &amp; Craft: its simulation decides, and the creature does nothing on its own.</summary>
            public bool Told; object tells;
            object Tells()
            {
                if (tells != null) return tells; const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                var clock = Answers.To<Vintagestory.API.Server.IServerWorldAccessor>((_, _) => null); // it only asks for the time, and that is always 0
                var bridge = new AetherSocietyBridge(Answers.To<Vintagestory.API.Server.ICoreServerAPI>((m, _) => m == "get_World" ? clock : null)); typeof(AetherSocietyBridge).GetProperty("Active").SetValue(bridge, true);
                var mod = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AetherkinSystem)); typeof(AetherkinSystem).GetField("societyBridge", Any).SetValue(mod, bridge); return tells = mod;
            }

            public Sky(System.Func<double, double, double> top, Vec3d wind, int seed, EntityPlayer host, Entity other, System.Func<double, double, bool> water)
            {
                if (water != null) Water = (x, z) => water(Math.Floor(x), Math.Floor(z));
                Top = (x, z) => Math.Floor(top(Math.Floor(x), Math.Floor(z))); Wind = wind; var rand = new Random(seed);
                Block hearth = new Vintagestory.GameContent.BlockFirepit { Code = new AssetLocation("game", "firepit-lit"), BlockId = 3, BlockMaterial = EnumBlockMaterial.Wood }, air = new() { Code = new AssetLocation("game", "air") }, soil = new() { Code = new AssetLocation("game", "soil"), BlockId = 1, BlockMaterial = EnumBlockMaterial.Soil }, lake = new() { Code = new AssetLocation("game", "water"), BlockId = 2, BlockMaterial = EnumBlockMaterial.Water, MatterState = EnumMatterState.Liquid, LiquidLevel = 7 };
                bool Wet(BlockPos p) => Water != null && Water(p.X, p.Z) && p.Y < Top(p.X, p.Z) && p.Y >= Top(p.X, p.Z) - 4;
                var blocks = Answers.To<IBlockAccessor>((m, a) => m switch
                {
                    "GetRainMapHeightAt" when Roof is { } roof => roof - 1,
                    "GetBlock" when Roof is { } roof && a[0] is BlockPos p && p.Y == roof - 1 => a.Length > 1 && a[1] is BlockLayersAccess.Fluid ? air : soil,
                    "GetRainMapHeightAt" or "GetTerrainMapheightAt" => (int)(a.Length == 2 ? Top((int)a[0], (int)a[1]) : Top(((BlockPos)a[0]).X, ((BlockPos)a[0]).Z)) - 1,
                    "get_MapSizeY" => 256,
                    "GetWindSpeedAt" => new Vec3d(wind.X / 15, 0, wind.Z / 15),
                    "GetBlock" when a[0] is BlockPos p => a.Length > 1 && a[1] is BlockLayersAccess.Fluid ? (Wet(p) ? lake : air) : Wet(p) ? (a.Length > 1 ? air : lake) : p.Y >= Top(p.X, p.Z) ? air : Hearth?.Invoke(p.X, p.Z) == true ? hearth : soil,
                    "GetBlock" => soil,
                    _ => null
                });
                var players = host == null ? new IPlayer[0] : new[] { Player(host) };
                var calendar = Answers.To<IGameCalendar>((m, a) => m switch { "get_HourOfDay" => (float)(Hour.Value % 24), "get_TotalHours" => Hour.Value, "get_TotalDays" => Hour.Value / 24, "get_HoursPerDay" => 24f, "get_SpeedOfTime" => 60f, _ => null });
                var loader = Answers.To<IModLoader>((m, _) => m == "GetModSystem" && Told ? Tells() : null);
                World = Answers.To<IWorldAccessor>((m, a) => m switch
                {
                    "get_Calendar" => Hour == null ? null : calendar,
                    "get_Side" => EnumAppSide.Server, "get_BlockAccessor" => blocks, "get_Rand" => rand, "get_SeaLevel" => 60, "get_AllOnlinePlayers" => players, "PlayerByUid" => (string)a[0] == "somebody" ? players.FirstOrDefault() : null, "GetEntityById" => other,
                    _ => null
                });
                var kept = new Dictionary<string, object>();
                Api = Answers.To<ICoreAPI>((m, a) => m switch { "get_Side" => EnumAppSide.Server, "get_World" => World, "get_ObjectCache" => kept, "get_ModLoader" => loader, _ => null });
            }
        }

        /// <summary>The engine's own player with nothing in it but a body. An interface of the game that cannot be stood in for needs it.</summary>
        internal static IPlayer Player(EntityPlayer body)
        {
            const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            static object New(Type t) => System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t);
            var lib = Assembly.Load("VintagestoryLib"); Type player = lib.GetType("Vintagestory.Server.ServerPlayer", true), data = lib.GetType("Vintagestory.Server.ServerWorldPlayerData", true);
            object p = New(player), d = New(data);
            player.GetField("worlddata", Any).SetValue(p, d);
            foreach (var f in data.GetFields(Any)) if (f.FieldType == typeof(EntityPlayer)) f.SetValue(d, body);
            data.GetField("connected", Any).SetValue(d, true); data.GetField("GameMode", Any).SetValue(d, EnumGameMode.Survival); data.GetField("PlayerUID", Any).SetValue(d, "somebody");
            return (IPlayer)p;
        }

        /// <summary>Stands in for any interface: what is not answered is nothing.</summary>
        public class Answers : DispatchProxy
        {
            System.Func<string, object[], object> answer;
            public static T To<T>(System.Func<string, object[], object> answer) where T : class { var t = Create<T, Answers>(); ((Answers)(object)t).answer = answer; return t; }
            protected override object Invoke(MethodInfo m, object[] args) => answer(m.Name, args) ?? (m.ReturnType.IsValueType && m.ReturnType != typeof(void) ? Activator.CreateInstance(m.ReturnType) : null);
        }
    }
}
