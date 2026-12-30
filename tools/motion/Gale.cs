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

        // On level ground no hill comes to its help. The farthest it may be carried: up to 128 blocks from a player the game moves it, so that it can come back
        static readonly (string Name, bool Hills, double Wind, double Rises, bool Told, double Far)[] weathers =
        {
            ("level, 20 at once", false, 20, 0, false, 128), ("level, 24 at once", false, 24, 0, false, 256),
            ("hills, 20 rising", true, 20, 60, false, 128), ("hills, 24 rising", true, 24, 60, false, 256), ("hills, 24 at once", true, 24, 0, false, 256),
            ("hills, 3, to rest", true, 3, 0, true, 60), ("hills, 9, to rest", true, 9, 0, true, 60)
        };
        static readonly List<string> ways = new();

        static void Gales(string root, string[] species)
        {
            Console.WriteLine("\n15. A wind stronger than it flies, and a light one in which it is told to rest, from five places each. Seconds from the first place it chooses until it lies, the farthest it goes meanwhile, how hard it touches down. Then a tame one: how far a storm of two minutes carries it from its owner, and seconds until it is back.");
            Console.WriteLine($"{"",-18}" + string.Concat(weathers.Select(w => $" |{w.Name,18}")) + $" |{"comes back",14}");
            ways.Clear(); Each(species, s => Gales(root, s));
            foreach (var way in ways.Take(4)) Console.WriteLine(way);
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
                    System.Func<double, double, double> top = w.Hills ? Hilly : (_, _) => 80;
                    double x0 = from * 53, z0 = from * -31, x = x0, z = z0, decides = -1, lies = -1; int stalls = 0;
                    var f = new Flights(root, s, top, new Vec3d(w.Rises > 0 ? 0 : w.Wind * 0.8, 0, w.Rises > 0 ? 0 : w.Wind * 0.6), s.Length + from); var p = f.Creature.Pos; p.SetPos(x0, top(x0, z0) + 14, z0);
                    var fell = new double[4]; var way = new List<string>(); string clip = "";
                    for (int i = 0; i < (w.Rises + 120) * 30 && !(lies >= 0 && i > lies * 30 + 150); i++)
                    {
                        double t = i / 30.0, blows = w.Rises > 0 ? w.Wind * Math.Min(1, t / w.Rises) : w.Wind;
                        f.Blows(blows * 0.8, blows * 0.6);
                        if (w.Told && i == 150) f.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", p.X, p.Y, p.Z, 5);
                        fell[i & 3] = -60 * p.Motion.Y; f.Step(); if (f.State == "stalling") stalls++;
                        if (decides < 0 && f.Lands) { decides = t; x = p.X; z = p.Z; }
                        if (f.Clip != "perch") lies = -1; else if (lies < 0) { lies = t; hard = Math.Max(hard, fell.Max()); if (decides < 0) { decides = t; x = p.X; z = p.Z; } }
                        if (decides >= 0 && way.Count < 45 && (i % 30 == 0 || f.Clip != clip)) way.Add($"{t,7:0.0}{blows,7:0.0}{p.Y,8:0.0}{f.Above,7:0.0}{f.Speed,7:0.0}{f.Airspeed,7:0.0}{60 * p.Motion.Y,8:0.0}  {f.Clip}, {f.State}");
                        clip = f.Clip;
                    }
                    double away = Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Z - z, 2)); far = Math.Max(far, away);
                    string wrong = lies < 0 ? "does not come down" : away > w.Far ? $"is carried {away:0} blocks before it lies" : stalls > 0 ? "stalls on the way down" : f.Speed > 0.3 ? "slides while it lies" : null;
                    if (lies >= 0) { down++; took += lies - decides; }
                    if (wrong == null) continue;
                    if (lies < 0) wrong += f.Above < 0.2 ? ", on the ground but not at rest" : 60 * p.Motion.Y > 0.3 ? $", climbs {f.Above:0.0} over the ground" : 60 * p.Motion.Y < -0.3 ? $", sinks {f.Above:0.0} over the ground" : f.Speed < 0.5 ? $", hovers {f.Above:0.0} over the ground" + (f.Hit > 0 ? " at a hillside" : "") : $", drifts {f.Above:0.0} over the ground";
                    Fail($"{s}: {wrong.Split(',')[0]}, {w.Name}");
                    lock (ways) ways.Add($"\n{s}, {w.Name}, start {from}: {wrong}\nseconds   wind    MSL    AGL  speed    air  climbs\n" + string.Join("\n", way));
                }
                if (hard > 4) Fail($"{s}: touches down with {hard:0.0} blocks a second, {w.Name}");
                line += " |" + (down == 0 ? $"{"never",7}" : $"{took / down,7:0.0}") + $"{far,6:0}{hard,5:0.0}";
            }

            // A tame one that follows. Two minutes of storm, then calm: it comes back to its owner by itself
            var owner = new Flights.Holder(0, 80, 0, null); owner.WatchedAttributes.SetString("playerUID", "somebody");
            var tame = new Flights(root, s, (_, _) => 80, new Vec3d(), s.Length, owner); var c = tame.Creature; c.Pos.SetPos(6, 88, 0);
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
