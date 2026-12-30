using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace Aetherkin.Motion
{
    public static partial class Checks
    {
        /// <summary>Only riding. Takes a second.</summary>
        public static int Riding(string root) { var species = Species(root); Rides(root, species); return End(species); }

        /// <summary>The game's own code for riding and for gaits, with the settings of every creature that can be ridden.</summary>
        static void Rides(string root, string[] species)
        {
            Console.WriteLine("\n17. Riding. The rider presses the space bar on the ground, in the air and in water. And a creature arrives from the server without its gait, or with one that it does not have. And it goes into water and out of it in every gait, also backwards.");
            int ridden = 0;
            foreach (string s in species)
            {
                var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", s + ".json")));
                var has = ((JArray)def["server"]["behaviors"]).Select(b => (string)b["code"]).ToArray(); string rides = has.FirstOrDefault(c => c is "rideable" or "aetherride"), gaits = has.FirstOrDefault(c => c is "gait" or "aethergait");
                if (rides == null) continue;
                ridden++;
                string Tried(Action what) { try { what(); return null; } catch (Exception e) { return $"{e.GetType().Name}: {e.Message}"; } }
                // The server looks for a jump on the ground only, the rider's own computer anywhere
                foreach (var (side, where) in new[] { (EnumAppSide.Server, "on the ground"), (EnumAppSide.Client, "on the ground"), (EnumAppSide.Client, "in the air"), (EnumAppSide.Client, "in water") })
                {
                    string went = Tried(() => Space(def, s, rides, gaits, side, where)); Say($"{s}: the space bar {where}, {side}" + (went == null ? "" : ", " + went), went == null);
                }
                foreach (var (sent, then) in new[] { (null, "walk"), ("gallop", "walk"), ("swimidle", "swimidle") })
                {
                    string code = null, went = Tried(() => code = Arrives(def, s, gaits, sent));
                    Say($"{s}: it walks, and the server sends {(sent == null ? "no gait" : "the gait " + sent)}: {went ?? code}", code == then);
                }
                string wet = Tried(() => Bathes(def, s, gaits)); Say($"{s}: into water and out of it in every gait" + (wet == null ? "" : ", " + wet), wet == null);
            }
            Say($"{ridden} creatures can be ridden", ridden == 14);
        }

        static EntityBehavior Made(string code, Entity of) => code switch
        {
            "rideable" => new EntityBehaviorRideable(of), "gait" => new EntityBehaviorGait(of), "aetherride" => new EntityBehaviorAetherRide(of), "aethergait" => new EntityBehaviorAetherGait(of),
            _ => throw new InvalidDataException(code)
        };

        /// <summary>A creature with nothing but its gaits, and what makes it one to ride, on one side of the game.</summary>
        static EntityAgent Mount(JObject def, string s, EnumAppSide side, Func<long> clock, params string[] codes)
        {
            var log = Flights.Answers.To<ILogger>((_, _) => null); ICoreAPI api = null; var rand = new Random(1);
            var world = Flights.Answers.To<IWorldAccessor>((m, _) => m switch { "get_Side" => side, "get_ElapsedMilliseconds" => clock(), "get_Rand" => rand, "get_Logger" => log, "get_Api" => api, _ => null });
            api = Flights.Answers.To<ICoreAPI>((m, _) => m switch { "get_Side" => side, "get_World" => world, "get_Logger" => log, _ => null });
            var e = new EntityAgent { Code = new AssetLocation("aetherkin", s), EntityId = 1, World = world, Api = api, State = EnumEntityState.Active, AnimManager = new Moves() };
            var props = new EntityProperties { Code = e.Code, Server = new EntityServerProperties(new JsonObject[0], null), Client = new EntityClientProperties(new JsonObject[0], null) };
            typeof(Entity).GetProperty("Properties").SetValue(e, props);
            var side2 = side == EnumAppSide.Server ? (EntitySidedProperties)props.Server : props.Client;
            foreach (string code in codes) { var b = Made(code, e); side2.Behaviors.Add(b); b.Initialize(props, new JsonObject(def["behaviorConfigs"][code])); }
            foreach (var b in side2.Behaviors) b.AfterInitialized(true);
            return e;
        }

        static void Space(JObject def, string s, string rides, string gaits, EnumAppSide side, string where)
        {
            long now = 10000; var e = Mount(def, s, side, () => now, gaits, rides); var ride = e.GetBehavior<EntityBehaviorRideable>();
            var seat = (EntitySeat)ride.Seats[0]; seat.Passenger = new Flights.Holder(0, 0, 0, null);
            var frame = typeof(EntityBehaviorRideable).GetMethod("UpdateAngleAndMotion", BindingFlags.Instance | BindingFlags.NonPublic).CreateDelegate<Action<float>>(ride); // what the game does before each picture
            void Ticks(int n) { for (int i = 0; i < n; i++) { now += 100; if (side == EnumAppSide.Client) frame(0.1f); ride.OnGameTick(0.1f); } }
            e.OnGround = where == "on the ground"; e.Swimming = where == "in water"; Ticks(5);
            seat.Controls.Jump = true; Ticks(20); e.OnGround = false; Ticks(20); seat.Controls.Jump = false; e.OnGround = true; e.Swimming = false; Ticks(20);
            if (ride.Controller != seat.Passenger) throw new InvalidOperationException("nobody steers it, so this says nothing");
        }

        static string Arrives(JObject def, string s, string gaits, string sent)
        {
            var e = Mount(def, s, EnumAppSide.Client, () => 10000, gaits); var gait = e.GetBehavior<EntityBehaviorGait>(); gait.CurrentGait = gait.Gaits["walk"];
            var other = new TreeAttribute(); other.SetFloat("aetherScale", 1); if (sent != null) other.SetString("currentgait", sent);
            using var reader = new BinaryReader(new MemoryStream(other.ToBytes())); e.WatchedAttributes.FromBytes(reader);
            return gait.CurrentGait.Code;
        }

        static void Bathes(JObject def, string s, string gaits)
        {
            foreach (string code in def["behaviorConfigs"][gaits]["gaits"].Where(g => (string)g["environment"] == null).Select(g => (string)g["code"]))
            {
                var e = Mount(def, s, EnumAppSide.Client, () => 10000, gaits); var gait = e.GetBehavior<EntityBehaviorGait>(); gait.CurrentGait = gait.Gaits[code];
                foreach (bool wet in new[] { true, false })
                {
                    e.Swimming = wet;
                    try { gait.UpdateGaitForEnvironment(); } catch (Exception x) { throw new InvalidOperationException($"{code} {(wet ? "into water" : "out of it")}: {x.GetType().Name}"); }
                    if (gait.CurrentGait.Environment != (wet ? EnumHabitat.Sea : EnumHabitat.Land)) throw new InvalidOperationException($"{code}: it is still in {gait.CurrentGait.Code}");
                }
            }
        }

        sealed class Moves : AnimationManager
        {
            public override bool StartAnimation(AnimationMetaData move) { ActiveAnimationsByAnimCode[move.Animation] = move; return true; }
            public override bool StartAnimation(string code) => true;
            public override void StopAnimation(string code) => ActiveAnimationsByAnimCode.Remove(code);
        }
    }
}
