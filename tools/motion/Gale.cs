using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    public static partial class Checks
    {
        /// <summary>Only how flyers come down when the wind is stronger than they fly.</summary>
        public static int Gales(string root) { var species = Species(root); Gales(root, species); return End(species); }

        static double Hilly(double x, double z) => 80 + 9 * Math.Sin(x / 23) * Math.Cos(z / 19) + (Math.Sin(x / 61 + z / 47) > 0.85 ? 14 : 0);

        // Water of 45 blocks and land of 40, one after the other in the direction of the wind
        static bool Lakes(double x, double z) { double along = (0.8 * x + 0.6 * z) % 85; return (along < 0 ? along + 85 : along) < 45; }

        // On level ground no hill comes to its help. The farthest it may be carried: up to 128 blocks from a player the game moves it, so that it can come back
        static readonly (string Name, char Land, double Wind, double Rises, bool Told, double Far, bool Large, bool Lags)[] weathers =
        {
            ("level, 20 at once", 'l', 20, 0, false, 128, false, false), ("level, 24 at once", 'l', 24, 0, false, 256, false, false),
            ("hills, 20 rising", 'h', 20, 60, false, 128, false, false), ("hills, 24 rising", 'h', 24, 60, false, 256, false, false), ("hills, 24 at once", 'h', 24, 0, false, 256, false, false),
            ("calm, to rest", 'l', 0, 0, true, 60, false, false), ("hills, 3, to rest", 'h', 3, 0, true, 60, false, false), ("hills, 9, to rest", 'h', 9, 0, true, 60, false, false),
            ("lakes, 20 at once", 'w', 20, 0, false, 128, false, false), ("lakes, 24 rising", 'w', 24, 60, false, 256, false, false),
            ("peaks, 24 rising", 'm', 24, 60, false, 256, false, false), ("largest, 20", 'h', 20, 60, false, 128, true, false), ("slow server, 20", 'l', 20, 0, false, 128, false, true)
        };
        static readonly List<string> ways = new(), seen = new(), still = new(), lost = new();
        const double Starts = 2; // seconds until a flyer that is put into the air at a standstill has to fly

        /// <summary>
        /// Misses that are known, by species, weather, place it starts from and what goes wrong, and how bad at most. All at the usual
        /// size. Card AK-BUG-48. Everything else is a failure, and so is one of these when it grows worse.
        /// </summary>
        static readonly (string Species, string Weather, int From, string What, double Most)[] known =
        {
            ("cloudling", "lakes, 20 at once", 1, "is carried {0:0} blocks before it lies", 132),
            ("cloudling", "lakes, 20 at once", 2, "gets into the water {0:0} times", 1),
            ("rimeowlet", "peaks, 24 rising", 4, "stalls in flight, before it looks for a place, for {0:0.0} seconds", 0.6),
            ("tempestleviathan", "peaks, 24 rising", 4, "stalls in flight, before it looks for a place, for {0:0.0} seconds", 1.0)
        };

        static void Gales(string root, string[] species)
        {
            Console.WriteLine("\n15. A wind stronger than it flies, and a light one in which it is told to rest, from five places each. Seconds from the first place it chooses until it lies, the farthest it goes meanwhile, how hard it touches down. Then a tame one: how far a storm of two minutes carries it from its owner, and seconds until it is back.");
            Console.WriteLine($"{"",-18}" + string.Concat(weathers.Select(w => $" |{w.Name,18}")) + $" |{"comes back",14}");
            ways.Clear(); seen.Clear(); still.Clear(); lost.Clear(); Each(species, s => Gales(root, s));
            Console.WriteLine($"Known and no failure, {seen.Count} of {known.Length} (AK-BUG-48): {string.Join("; ", seen.Order())}");
            Console.WriteLine($"No lift in the first {Starts:0} seconds, as each trial begins at a standstill, and no failure, {still.Count}: {string.Join("; ", still.Order())}");
            foreach (var way in ways.Take(4).Concat(lost)) Console.WriteLine(way);
            Each(species, s => Loaded(root, s));
        }

        /// <summary>
        /// The world is loaded while it lies on the ground. In a storm it stays there, although the game says for a moment that there is
        /// no wind, and also when a player comes near only later. In calm air it gets up.
        /// </summary>
        static void Loaded(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            foreach (var (how, wind, late, sleeps) in new[] { ("the wind comes a moment later", 20.0, 0.2, 0.0), ("a player comes after 8 seconds", 20.0, 0.0, 8.0), ("both", 20.0, 0.2, 8.0), ("in calm air", 0.0, 0.0, 0.0) })
            {
                var f = new Flights(root, s, (_, _) => 80, new Vec3d(), s.Length, null, null, null, Flights.Sizes(root, s).Usual); var p = f.Creature.Pos; p.SetPos(0.5, 80, 0.5); double far = 0; int up = 0;
                for (int i = 0; i < 20 * 30; i++)
                {
                    double t = i / 30.0, blows = t < late ? 0 : wind; f.Sleeps = t < sleeps; f.Blows(blows * 0.8, blows * 0.6); f.Step();
                    far = Math.Max(far, Math.Sqrt(Math.Pow(p.X - 0.5, 2) + Math.Pow(p.Z - 0.5, 2))); if (f.Clip != "perch") up++;
                }
                if (wind == 0) { if (f.Clip == "perch" || f.Above < 1) Fail($"{s}: stays on the ground after loading, {how}"); }
                else if (up > 1 || far > 1) Fail($"{s}: after loading in a storm it gets up for {up / 30.0:0.0} seconds and is carried {far:0} blocks, {how}");
            }
        }

        static void Gales(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            string line = $"{s,-18}";
            foreach (var w in weathers)
            {
                double took = 0, far = 0, hard = 0; int down = 0;
                for (int from = 0; from < 5; from++)
                {
                    System.Func<double, double, double> top = w.Land switch { 'h' => Hilly, 'm' => (x, z) => Hilly(x, z) + 100, _ => (_, _) => 80 }; var (usual, largest) = Flights.Sizes(root, s);
                    double x0 = from * 53, z0 = from * -31, x = x0, z = z0, decides = -1, lies = -1, meets = 0; int stalls = 0, early = 0, late = 0, folds = 0;
                    var f = new Flights(root, s, top, new Vec3d(w.Rises > 0 ? 0 : w.Wind * 0.8, 0, w.Rises > 0 ? 0 : w.Wind * 0.6), s.Length + from, null, null, w.Land == 'w' ? Lakes : null, w.Large ? largest : usual) { Lags = w.Lags }; var p = f.Creature.Pos; p.SetPos(x0, top(x0, z0) + 14, z0);
                    var fell = new double[4]; List<string> way = new(), dips = new(); string clip = "";
                    for (int i = 0; i < (w.Rises + 120) * 30 && !(lies >= 0 && i > lies * 30 + 150); i++)
                    {
                        double t = i / 30.0, blows = w.Rises > 0 ? w.Wind * Math.Min(1, t / w.Rises) : w.Wind;
                        f.Blows(blows * 0.8, blows * 0.6);
                        if (w.Told && i == 150) f.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", p.X, p.Y, p.Z, 5);
                        fell[i & 3] = -60 * p.Motion.Y; f.Step(); if (f.State == "stalling") { if (decides >= 0) stalls++; else if (t < Starts) early++; else { late++; if (dips.Count < 40) dips.Add($"{t,7:0.0}{blows,7:0.0}{p.Y,8:0.0}{f.Above,7:0.0}{f.Speed,7:0.0}{f.Airspeed,7:0.0}{60 * p.Motion.Y,8:0.0}  no lift"); } } else if (f.State == "diving") folds++;
                        if (decides < 0 && f.Lands) { decides = t; x = p.X; z = p.Z; }
                        if (f.Clip != "perch") lies = -1; else if (lies < 0) { lies = t; meets = fell.Max(); hard = Math.Max(hard, meets); if (decides < 0) { decides = t; x = p.X; z = p.Z; } }
                        if (decides >= 0 && way.Count < 45 && (i % 30 == 0 || f.Clip != clip)) way.Add($"{t,7:0.0}{blows,7:0.0}{p.Y,8:0.0}{f.Above,7:0.0}{f.Speed,7:0.0}{f.Airspeed,7:0.0}{60 * p.Motion.Y,8:0.0}  {f.Clip}, {f.State}");
                        clip = f.Clip;
                    }
                    if (early > 0) lock (ways) still.Add($"{s}, {w.Name}, start {from}: {early / 30.0:0.0} seconds");
                    double away = Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Z - z, 2)); far = Math.Max(far, away);
                    // The game hurts nobody who falls less than 3.5 blocks or lands with less than about 11 blocks a second, and flyers never
                    var (what, much) = lies < 0 ? ("does not come down", 0) : f.Dips > 0 ? ("gets into the water {0:0} times", f.Dips) : away > w.Far ? ("is carried {0:0} blocks before it lies", away) : stalls > 0 ? ("stalls on the way down for {0:0.0} seconds", stalls / 30.0)
                        : late > 0 ? ("stalls in flight, before it looks for a place, for {0:0.0} seconds", late / 30.0)
                        : meets > 4 ? ("touches down with {0:0.0} blocks a second", meets) : f.Speed > 0.3 ? ("slides while it lies", 0) : w.Wind <= 3 && folds > 15 ? ("folds its wings for {0:0.0} seconds without need", folds / 30.0) : (null, 0.0);
                    string wrong = what == null ? null : string.Format(what, much);
                    if (lies >= 0) { down++; took += lies - decides; }
                    if (wrong == null) continue;
                    if (known.Any(k => k.Species == s && k.Weather == w.Name && k.From == from && k.What == what && much <= k.Most)) { lock (ways) { seen.Add($"{s}, {w.Name}, start {from}: {wrong}"); if (dips.Count > 0) lost.Add($"\n{s}, {w.Name}, start {from}: {wrong}\nseconds   wind    MSL    AGL  speed    air  climbs\n" + string.Join("\n", dips)); } continue; }
                    if (lies < 0) wrong += f.Above < 0.2 ? ", on the ground but not at rest" : 60 * p.Motion.Y > 0.3 ? $", climbs {f.Above:0.0} over the ground" : 60 * p.Motion.Y < -0.3 ? $", sinks {f.Above:0.0} over the ground" : f.Speed < 0.5 ? $", hovers {f.Above:0.0} over the ground" + (f.Hit > 0 ? " at a hillside" : "") : $", drifts {f.Above:0.0} over the ground";
                    Fail($"{s}: {wrong.Split(',')[0]}, {w.Name}");
                    lock (ways) ways.Add($"\n{s}, {w.Name}, start {from}: {wrong}\nseconds   wind    MSL    AGL  speed    air  climbs\n" + string.Join("\n", way));
                }
                line += " |" + (down == 0 ? $"{"never",7}" : $"{took / down,7:0.0}") + $"{far,6:0}{hard,5:0.0}";
            }

            // A tame one that follows. Two minutes of storm, then calm: it comes back to its owner by itself
            var owner = new Flights.Holder(0, 80, 0, null); owner.WatchedAttributes.SetString("playerUID", "somebody");
            var tame = new Flights(root, s, (_, _) => 80, new Vec3d(), s.Length, owner, null, null, Flights.Sizes(root, s).Usual); var c = tame.Creature; c.Pos.SetPos(6, 88, 0);
            c.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerUid, "somebody"); c.Attributes.SetDouble("aetherPostX", 0); c.Attributes.SetDouble("aetherPostZ", 0);
            double most = 0, back = -1, start = 0;
            for (int i = 0; i < 360 * 30 && back < 0; i++)
            {
                double t = i / 30.0, blows = t < 10 ? 0 : t < 40 ? 22 * (t - 10) / 30 : t < 160 ? 22 : 2; tame.Blows(blows * 0.8, blows * 0.6); tame.Step();
                double away = Math.Sqrt(c.Pos.X * c.Pos.X + c.Pos.Z * c.Pos.Z); most = Math.Max(most, away); if (t >= 160 && start == 0) start = t;
                if (t > 160 && away < 16 && tame.Clip != "perch") back = t - start;
            }
            if (most > 128) Fail($"{s}: a storm carries a tame one {most:0} blocks from its owner"); if (back < 0) Fail($"{s}: a tame one does not come back after a storm");
            Out.WriteLine(line + $" |{most,6:0}" + (back < 0 ? $"{"never",8}" : $"{back,8:0}"));
        }
    }
}
