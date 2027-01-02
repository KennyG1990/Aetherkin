using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    /// <summary>What creatures give off, for a mod that makes the weather out of it. Sums only: no server and no other mod.</summary>
    static class Air
    {
        static int bad;
        static void Check(bool good, string what) { Console.WriteLine((good ? "ok    " : "FAIL  ") + what); if (!good) bad++; }
        static bool Near(double a, double b, double by = 0.01) => Math.Abs(a - b) <= by;

        static readonly Dictionary<string, object> cache = new();
        static EntityDelegate loaded; static EntityDespawnDelegate gone;
        static ICoreAPI api; static IWorldAccessor world;
        static long number, clock = 5000;

        /// <summary>Stands in for the mod with the ships: it knows who is aboard.</summary>
        public sealed class Ships { public Entity On; public object Aboard(Entity who) => ReferenceEquals(who, On) ? new object() : null; }

        static EntityAgent Put(string species, double x, double y, double z, float size = 1, bool tame = false, bool angry = false, bool flies = true)
        {
            var e = new EntityAgent { Code = new AssetLocation("aetherkin", species), EntityId = ++number, World = world, Api = api, State = EnumEntityState.Active };
            typeof(Entity).GetProperty("Properties").SetValue(e, new EntityProperties { Code = e.Code, Habitat = flies ? EnumHabitat.Air : EnumHabitat.Land });
            e.Pos.SetPos(x, y, z); e.WatchedAttributes.SetFloat("aetherScale", size);
            if (tame) e.WatchedAttributes.SetString("aetherOwnerUid", "somebody"); if (angry) e.WatchedAttributes.SetLong("aetherProvokedTarget", 5);
            loaded(e); return e;
        }

        public static int Run()
        {
            Vec3d blows = new(6, 0, -3);
            var events = Flights.Answers.To<Vintagestory.API.Common.IEventAPI>((m, a) =>
            {
                if (m == "add_OnEntityLoaded") loaded = (EntityDelegate)a[0]; if (m == "add_OnEntityDespawn") gone = (EntityDespawnDelegate)a[0]; return null;
            });
            var blocks = Flights.Answers.To<IBlockAccessor>((m, a) => m switch { "GetRainMapHeightAt" or "GetTerrainMapheightAt" => 79, "get_MapSizeY" => 256, "GetWindSpeedAt" => new Vec3d(blows.X / 15, 0, blows.Z / 15), _ => null });
            world = Flights.Answers.To<IWorldAccessor>((m, a) => m switch { "get_BlockAccessor" => blocks, "get_SeaLevel" => 60, "get_Api" => api, "get_Rand" => new Random(1), "get_ElapsedMilliseconds" => clock, _ => null });
            api = Flights.Answers.To<ICoreAPI>((m, a) => m switch { "get_Side" => EnumAppSide.Server, "get_World" => world, "get_ObjectCache" => cache, "get_Event" => events, _ => null });
            var ours = new AetherWeatherSources(api);
            Check(cache.TryGetValue("aetherkin.weather.sources", out object o) && o is System.Func<int, double, double, double, double, double[], int>, "the list is offered under the agreed name and form");
            var list = (System.Func<int, double, double, double, double, double[], int>)o; var into = new double[2560];
            double[] Of(Entity e) { int n = list(0, 0, 0, 0, 1e7, into); for (int i = 0; i < n; i++) if ((long)into[i * 10 + 9] == e.EntityId) return into.Skip(i * 10).Take(10).ToArray(); return null; }

            var wild = Of(Put("borealdragon", 0, 90, 0)); var big = Of(Put("borealdragon", 500, 90, 0, 4)); var tame = Of(Put("borealdragon", 0, 90, 900, 1, true)); var cross = Of(Put("borealdragon", 0, 90, 1800, 1, true, true));
            Check(Near(wild[3], 30) && Near(wild[4], -15.6, 0.1) && Near(wild[5], 7.5, 0.1), $"a wild Boreal Dragon: reach {wild[3]:0.#}, {wild[4]:0.#} degrees, wind {wild[5]:0.#}");
            Check(Near(big[3], 62, 1) && Near(big[4], -29.4, 0.3) && Near(big[5], 15.3, 0.3), $"at size 4: reach {big[3]:0.#}, {big[4]:0.#} degrees, wind {big[5]:0.#}");
            Check(Near(tame[4], wild[4] / 4) && Near(tame[5], wild[5] / 4) && wild[6] > 0.3 && tame[6] == 0 && Near(tame[7], wild[7] / 2) && Near(tame[3], wild[3]), "a tame one: a quarter of the degrees and the wind, no snow, half of the mist, the same reach");
            Check(cross[4] < wild[4] && cross[5] > wild[5] && cross[3] > wild[3] && cross[6] > wild[6], "a tame one that is angry gives off all of it");
            // One of them stands on the deck of a ship
            var sails = Put("borealdragon", 0, 90, 2700); double free = Of(sails)[5]; cache["atlasphysics.api"] = new Ships { On = sails }; double soon = Of(sails)[5]; clock += 1100; var on = Of(sails); var other = Of(Put("borealdragon", 0, 90, 2800));
            Check(free > 7 && soon == free && on[5] == 0 && Near(on[4], wild[4]) && Near(other[5], wild[5]), $"aboard a ship it gives no wind any more ({free:0.#} before, {on[5]:0.#} after a second), its cold stays");
            cache.Remove("atlasphysics.api"); clock += 1100; Check(Of(sails)[5] == free, "and off the ship it does again");
            var sand = Of(Put("siroccodrake", 3000, 90, 0)); var ash = Of(Put("pyroclastwyvern", 3500, 90, 0));
            Check(sand[6] == 0 && sand[7] > 0.3 && sand[8] == 1 && sand[4] > 0 && ash[6] == 0 && ash[7] > 0.3 && ash[8] == 4, "dust and ash make nothing wet");
            var bog = Put("bogstalker", 4000, 80, 0, flies: false); double lies = Of(bog)[7]; bog.OnGround = true; double stands = Of(bog)[7]; var kiln = Of(Put("kilndrake", 4500, 80, 0, flies: false));
            Check(Near(lies, stands) && Near(lies, 0.86 * 0.648 * 0.72, 0.01) && Near(kiln[4], 12.3, 0.1), "whether one stands makes no difference, on land they are weaker for good, and heat is not");
            var rests = Put("borealdragon", 5000, 80, 0); double flies = Of(rests)[4]; rests.WatchedAttributes.SetString("aetherFlightState", "grounded"); double lying = Of(rests)[4];
            Check(Near(flies, wild[4]) && Near(lying, flies * 0.72, 0.1), $"a flyer that lies on the ground gives 72 % of it ({lying:0.0} of {flies:0.0} degrees)"); rests.WatchedAttributes.SetString("aetherFlightState", "gliding");
            Check(Of(Put("glimmerkit", 0, 80, 0, flies: false)) == null, "one that makes no weather is not in the list");
            int few = list(0, 0, 90, 0, 10, into); Check(few == 1, $"asked for 10 blocks round the first one: {few} in the list");
            Check(list(1, 0, 90, 0, 1e7, into) == 0, "nothing in another dimension");
            var small = new double[20]; int two = list(0, 0, 90, 0, 1e7, small); Check(two == 2 && Near(small[2] + small[12] + small[0] + small[10], 500), "with room for two the nearest two stay");
            Check(list(0, 0, 90, 0, 1e7, new double[9]) == 0 && list(0, 0, 90, 0, 1e7, null) == 0, "no room, no list, no error");

            // The flight of a dragon in the weather of another mod, which has the dragon's own part in it already
            void Air(long without, Vec3d others, out double degrees, out Vec3d wind, out double up) => AetherAtmosphere.SampleAt(world, new Vec3d(0, 90, 0), out degrees, out _, out wind, out up, 0, without, others);
            var theirs = new Vec3d(9, 9, 9); Air(1, theirs, out double calm, out var still, out _);
            Check(Near(still.X, 6) && Near(still.Z, -3) && theirs.Length() == 0, "without the other mod it flies in the wind of the game");
            cache["weatherwerks.creatures"] = (System.Func<int, double, double, double, long, double[], bool>)((d, x, y, z, without, f) => { f[0] = without == 1 ? -4 : -20; f[1] = without == 1 ? 2 : 10; f[2] = without == 1 ? 1 : -3; f[3] = without == 1 ? 0 : 5; return true; });
            blows.Set(16, 0, 2); // the total: 6 and -3 of the game, 10 and 5 of all creatures
            Air(1, theirs, out double cold, out var wind, out double up); Air(0, theirs, out _, out var whole, out _);
            Check(Near(wind.X, 8) && Near(wind.Z, -3), $"with it, its own part is taken off: wind {wind.X:0.#} and {wind.Z:0.#}, 8 and -3 expected");
            Check(Near(cold - calm, 16) && Near(up, 1), $"also the cold ({cold - calm:0.#} degrees, 16 expected) and the rising air ({up:0.#}, 1 expected)");
            Check(Near(whole.X, 16) && Near(whole.Z, 2), "whoever is no creature gets the whole wind");
            Check(!AetherWeatherSources.Without(api, new Vec3d(0, 90, 0), 2, 1, out _, out _) && AetherWeatherSources.Without(api, new Vec3d(0, 90, 0), 0, 1, out _, out _), "in another dimension the weather is not theirs");
            Air(1, theirs, out _, out _, out _); Check(Near(theirs.X, 2) && Near(theirs.Z, 0), "the part of the others is known by itself, so nobody lands because a dragon flies past");
            Check(AetherWeatherSources.MadeElsewhere(api), "the entry of the other mod is found"); cache["weatherwerks.creatures"] = "something else"; Check(!AetherWeatherSources.MadeElsewhere(api), "an entry of another form counts for nothing");
            cache.Remove("weatherwerks.creatures"); Check(!AetherWeatherSources.MadeElsewhere(api), "and when it is gone, Aetherkin does it again");

            // What a question costs
            // WeatherWerks asks four times a second. With 20 creatures that may cost half a millisecond of each second, on a busy computer too, and
            // the world that stands in here answers more slowly than the real one
            // First until the computer has it ready to run at full speed, then the best of five rounds
            for (int i = 0; i < 4000; i++) list(0, 0, 0, 0, 1e7, into);
            System.Threading.Thread.Sleep(400);
            foreach (int n in new[] { 20, 60, 256 })
            {
                ours.Dispose(); cache.Clear(); ours = new AetherWeatherSources(api); list = (System.Func<int, double, double, double, double, double[], int>)cache["aetherkin.weather.sources"];
                for (int i = 0; i < n; i++) Put(i % 2 == 0 ? "borealdragon" : "tempestleviathan", i * 200, 90, i * 90, 1 + i % 4, i % 3 == 0);
                double best = 1e9; int found = 0; for (int r = 0; r < 5; r++) { long t = Stopwatch.GetTimestamp(); for (int k = 0; k < 200; k++) found = list(0, 0, 0, 0, 1e7, into); best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalMilliseconds / 200); }
                Check(found == n && (n > 20 || best < 0.125), $"{n} creatures: {best:0.0000} ms a question, {best * 4:0.00} ms of each second" + (n == 20 ? ", 0.5 allowed" : ""));
            }
            var last = Put("borealdragon", 0, 90, 0); int before = list(0, 0, 0, 0, 1e7, into); gone(last, null); Check(list(0, 0, 0, 0, 1e7, into) <= before && Of(last) == null, "one that is gone is out of the list");
            ours.Dispose(); Check(!cache.ContainsKey("aetherkin.weather.sources"), "when the mod stops, the list goes");
            Console.WriteLine(bad == 0 ? "PASS" : $"FAIL: {bad}"); return bad == 0 ? 0 : 1;
        }
    }
}
