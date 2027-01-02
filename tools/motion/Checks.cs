using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    public static partial class Checks
    {
        const float Dt = 1f / 60f;

        static readonly List<string> failures = new();

        /// <summary>What one species has to say, kept together while several are worked on at once.</summary>
        [ThreadStatic] static StringWriter own;
        static TextWriter Out => own ?? Console.Out;

        static void Fail(string what) { lock (failures) if (!failures.Contains(what)) failures.Add(what); }

        /// <summary>Four species at a time: quick, and the computer stays usable.</summary>
        static void Each(string[] species, Action<string> check)
        {
            var said = new string[species.Length];
            System.Threading.Tasks.Parallel.For(0, species.Length, new() { MaxDegreeOfParallelism = 4 }, i =>
            {
                own = new StringWriter();
                try { check(species[i]); said[i] = own.ToString(); } finally { own = null; }
            });
            foreach (var text in said) Console.Write(text);
        }

        static string Mark(bool good, string what)
        {
            if (!good) Fail(what);
            return good ? "" : "  <-- FAIL";
        }

        static string[] Species(string root) => Directory.GetFiles(Path.Combine(root, "assets", "aetherkin", "entities"), "*.json")
            .Select(Path.GetFileNameWithoutExtension).OrderBy(s => s).ToArray();

        static int End(string[] species)
        {
            Console.WriteLine(failures.Count == 0 ? $"\nPASS: {species.Length} species" : $"\nFAIL: {failures.Count}\n  " + string.Join("\n  ", failures.Order()));
            return failures.Count == 0 ? 0 : 1;
        }

        /// <summary>Only the flight of wild flyers.</summary>
        public static int Flying(string root) { var species = Species(root); Wild(root, species); return End(species); }

        /// <summary>Only what makes a flyer get up that lies on the ground, and where a companion rests. Some seconds.</summary>
        public static int Rests(string root) { var species = Species(root); Rests(root, species); return End(species); }

        /// <summary>Only what a creature reports about the orders of Kin &amp; Craft. Takes a second.</summary>
        public static int Reporting(string root) { Orders(root); return End(new[] { "prismwyvern" }); }

        /// <summary>One flyer gets orders with a number. What does it say about each?</summary>
        static void Orders(string root)
        {
            Console.WriteLine("\n16. Orders of Kin & Craft with a number, and what the creature says about them.");
            Flights With(EntityPlayer host = null) { var f = new Flights(root, "prismwyvern", (_, _) => 80, new Vec3d(2, 0, 1), 3, host); f.Lives(12); return f; }
            static EntityBehaviorAetherEcology Mind(Flights f) => f.Creature.GetBehavior<EntityBehaviorAetherEcology>();
            static string After(Flights f, double seconds) { for (int i = 0; i < seconds * 30; i++) f.Step(); var o = Mind(f).Order; return o.Number + " " + o.State; }
            void Is(string what, string says, string wanted) => Say($"{what}: {says}" + (says == wanted ? "" : $", should be {wanted}"), says == wanted);

            var a = With(); a.Creature.WatchedAttributes.SetFloat("aetherSatiety", 0.6f); Mind(a).ApplySocietyDirective("forage", 5, 80, 0, 1, 7);
            Is("Taken up", After(a, 0), "7 going"); Is("Sent to food near by", After(a, 5), "7 there"); Is("Full", After(a, 40), "7 done"); Is("Its time is up, and it was full before", After(a, 90), "7 done");
            Mind(a).Undertakes("patrol_perimeter", 5, 80, 0, 0.25); Is("Then it takes up something by itself", After(a, 10), "7 done"); Is("And has finished that too", After(a, 25), "7 done");
            Mind(a).ApplySocietyDirective("patrol_perimeter", 5, 80, 0, 0.25, 8); Is("Circling", After(a, 10), "8 there"); Is("The time of the round is up", After(a, 25), "8 done");
            Mind(a).ApplySocietyDirective("coil_peak", 5, 80, 0, 0.5, 13); Is("Round a mountain top", After(a, 20), "13 there");
            Mind(a).ApplySocietyDirective("avoid_village", a.Creature.Pos.X + 5, 80, a.Creature.Pos.Z, 0.5, 14); Is("Still close to the village", After(a, 2.1), "14 going"); Is("Away from it", After(a, 25), "14 there");
            Mind(a).ApplySocietyDirective("forage", 2000, 80, 0, 0.25, 9); Is("Too far to arrive", After(a, 40), "9 broken");
            Mind(a).ApplySocietyDirective("forage", 2000, 80, 0, 1, 15); After(a, 5); Mind(a).Undertakes("patrol_perimeter", 5, 80, 0, 0.25); Is("Something of its own while an order is open", After(a, 10), "15 broken");
            Mind(a).ApplySocietyDirective("roost", a.Creature.Pos.X, 80, a.Creature.Pos.Z, 2, 10); Is("Lies down to rest", After(a, 90), "10 there"); Is("Rested until the order was over", After(a, 170), "10 done");
            Mind(a).ApplySocietyDirective("forage", 5, 80, 0, 1); Is("An order without a number", After(a, 5), "0 ");

            var owner = new Flights.Holder(10, 80, 0, null); var b = With(owner); b.Creature.WatchedAttributes.SetString("aetherOwnerUid", "somebody");
            Mind(b).ApplySocietyDirective("forage", 5, 80, 0, 1, 11); Is("Its owner is there", After(b, 5), "11 refused");
            b.Creature.WatchedAttributes.SetBool("aetherFollow", false); b.Creature.WatchedAttributes.SetFloat("aetherSatiety", 0.6f);
            Mind(b).ApplySocietyDirective("forage", 5, 80, 0, 1, 12); After(b, 5); b.Creature.WatchedAttributes.SetBool("aetherFollow", true); Is("Its owner calls while it eats", After(b, 5), "12 broken");
        }

        /// <summary>Only falls, dead bodies on slopes, the renderer and riders.</summary>
        public static int Placing(string root) { var species = Species(root); Placed(root, species); return End(species); }

        static void Placed(string root, string[] species)
        {
            Console.WriteLine("\n13. Off a ledge of four blocks: how far the body hangs behind in the fall and its largest step in a frame (centimetres), walking and running.");
            Each(species, s => Ledge(root, s));
            Console.WriteLine("\n    Dead: how far the lowest part is over the ground, from and to in three places (blocks), on level ground, uphill, downhill and on a stair.");
            Each(species, s => DeadOnSlope(root, s));
            DrawnThere(root); SlowStairs(root); Digs(root);
            foreach (string s in species)
            {
                string Read(params string[] at) => File.ReadAllText(Path.Combine(new[] { root, "assets", "aetherkin" }.Concat(at).ToArray()));
                var type = Newtonsoft.Json.Linq.JObject.Parse(Read("entities", s + ".json")); string shape = Read("shapes", "entity", s + ".json");
                if ((string)type["client"]["renderer"] is var name && name != "AetherShape") Fail($"{s}: the game draws it with {name}, which knows nothing of steps and slopes");
                // What it wears says what it does. The Sovereign Wyrm is ridden bareback.
                bool saddle = shape.Contains("\"name\": \"Saddle"), rides = type["server"]["behaviors"].Any(b => (string)b["code"] == "aetherride"), rider = shape.Contains("\"code\": \"Rider\"");
                if (saddle != rides && s != "sovereignwyrm") Fail($"{s}: {(saddle ? "it wears a saddle and nobody can ride it" : "it can be ridden and wears no saddle")}");
                if (rides != rider) Fail($"{s}: {(rides ? "it can be ridden and has no place for a rider" : "it has a place for a rider and cannot be ridden")}");
            }
        }

        /// <summary>Only attacks and hits.</summary>
        public static int Fighting(string root) { var species = Species(root); Fights(root, species); return End(species); }

        static void Fights(string root, string[] species)
        {
            Console.WriteLine("\n11. Attacks. How far the head draws back and how far it strikes from there (centimetres), when it is furthest (seconds), the largest step of a bone and of a leg in a frame (degrees); first the bite or blow, then the breath.");
            Each(species, s => Attack(root, s));
            Console.WriteLine("\n    A blow of 6 from the front, from behind, from the right and from the left. How far it tips the body and the largest step of a bone in a frame (degrees).");
            Each(species, s => Blow(root, s));
            Each(species, s =>
            {
                if (!new Stage(root, s, false).Has("breath")) return;
                var stays = Flights.Breathes(root, s, false); var goes = Flights.Breathes(root, s, true);
                bool good = stays.Announced && Math.Abs(stays.Lands - AetherElementalAttacks.WindUp) < 0.05 && goes.Announced && goes.Lands < 0;
                if (!good) Fail($"{s}: its breath lands after {stays.Lands:0.00} seconds, and {(goes.Lands < 0 ? "misses" : "hits")} who goes round it");
                Out.WriteLine($"{(good ? "ok  " : "FAIL")}  {s}: its breath is announced, lands after {stays.Lands:0.00} seconds and misses who goes round it");
            });
            const string dragon = "borealdragon";
            (int Hits, double Push) At(Action<EntityAgent, Flights.Somebody> first, Action<EntityAgent, Flights.Somebody> then) => Flights.BreathesAt(root, dragon, first, then);
            Say("A breath hits a player and pushes them", At(null, null) is { Hits: 1, Push: > 0.1 });
            Say("It spares its owner, also when it was angry before they bonded", At((c, _) => c.WatchedAttributes.SetString("aetherOwnerUid", "somebody"), null).Hits == 0 && At((c, _) => c.WatchedAttributes.SetString("aetherOwnerUid", "another"), null).Hits == 1);
            Say("It does not hit who is dead by then or in another dimension", At(null, (_, w) => w.Lives = false).Hits == 0 && At(null, (_, w) => w.Pos.Dimension = 1).Hits == 0);
            Say("Close behind it nobody is hit, right before its chest they are", At(null, (_, w) => w.Pos.SetPos(0, 80, -1.9)).Hits == 0 && At(null, (_, w) => w.Pos.SetPos(1, 80, 1.5)).Hits == 1);
            Say("Who cannot be hurt is not pushed either", At((_, w) => w.Spared = true, null) is { Hits: 0, Push: < 0.001 });
        }

        static void Wild(string root, string[] species)
        {
            Console.WriteLine("\n9. Wild flight over hills, ten minutes each in calm air and in winds of 6, 12, 20 and 24 blocks a second, the last three growing in the first minute, the last one in gusts. The speed below which its wings do not carry it, how fast it flies through the air (middle value) and how often it is carried on the way, how often it glides, the farthest from home, the lowest over the ground (blocks), changes of clip in a minute, and how much of the time it flies and lies on the ground.");
            Each(species, s => Wild(root, s));
            Console.WriteLine("\n10. Somebody 20 blocks off holds out its food: seconds until it can be reached, how much of the time it stays within reach, farthest and fastest meanwhile. Then somebody with a stick: how often it is within reach.");
            Each(species, s => Comes(root, s));
            Each(species, s => Over(root, s));
            Console.WriteLine("\n    Its hours of rest without Kin & Craft, over hills: seconds until it lies down, how much of the next minutes it lies there, how fast it comes down, and seconds until it is up again when they are over.");
            Each(species, s => Sleeps(root, s));
            Rests(root, species);
            Console.WriteLine("\n    Killed 40 blocks over the ground in full flight: how far it still rises, seconds until it lands, and how fast it is then.");
            Each(species, s => Drops(root, s));
            Gales(root, species);
            Say("A flyer right above somebody with food comes down beside them, any species", !failures.Any(f => f.Contains("on the head")));
        }

        /// <summary>A flyer that is killed in the air falls down. The game itself would let it fly on for good.</summary>
        static void Drops(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            var f = new Flights(root, s, (_, _) => 80, new Vec3d(4, 0, 0)); for (int i = 0; i < 30 * 20; i++) f.Step();
            var c = f.Creature; c.Pos.Y = 120; c.Pos.Motion.Y = 4 / 60.0; c.WatchedAttributes.SetInt("entityDead", 1); typeof(Vintagestory.API.Common.Entities.Entity).GetProperty("Alive").SetValue(c, false);
            double top = 120, lands = -1, fast = 0;
            for (int i = 0; i < 30 * 30 && lands < 0; i++) { double y = c.Pos.Y; f.Step(); top = Math.Max(top, c.Pos.Y); if (c.OnGround) lands = i / 30.0; else fast = (y - c.Pos.Y) * 30; }
            Out.WriteLine($"{s,-18}{top - 120,8:0.0}{lands,8:0.0}{fast,8:0.0}");
            if (lands is < 2 or > 10 || top > 122) Fail($"{s}: killed in the air it rises by {top - 120:0.0} blocks and lands after {lands:0.0} seconds");
        }

        /// <summary>Nobody tells it to rest. In its hours of rest it finds a place by itself, stays there, and gets up afterwards. Over the sea it flies on.</summary>
        static void Sleeps(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            string awake = Flights.Awake(root, s);
            (double rests, double wakes) = awake switch { "diurnal" => (23.0, 36.0), "nocturnal" => (9.0, 23.0), "crepuscular" => (11.3, 18.0), _ => (23.0, 36.0) };
            static double Hills(double x, double z) => 80 + 9 * Math.Sin(x / 23) * Math.Cos(z / 19) + (Math.Sin(x / 61 + z / 47) > 0.85 ? 14 : 0);
            var f = new Flights(root, s, Hills, new Vec3d(2, 0, 1), s.Length); for (int i = 0; i < 600; i++) f.Step();
            f.Lives(rests); double lies = -1, sank = 0, falls = 0, up = -1; int there = 0, after = 0;
            for (int i = 0; i < 360 * 30; i++)
            {
                double y = f.Creature.Pos.Y; f.Step();
                if (lies < 0 && f.Clip == "perch") { lies = i / 30.0; falls = sank; }
                sank = (y - f.Creature.Pos.Y) * 30; if (lies >= 0) { after++; if (f.Clip == "perch") there++; }
            }
            if (awake == "all") { Out.WriteLine($"{s,-18}   never"); if (lies >= 0) Fail($"{s}: lies down, though it is awake day and night"); return; }
            f.Lives(wakes); for (int i = 0; i < 60 * 30 && up < 0; i++) { f.Step(); if (f.Clip != "perch") up = i / 30.0; }
            double stays = (double)there / Math.Max(1, after);
            Out.WriteLine($"{s,-18}{lies,8:0.0}{stays,8:P0}{falls,8:0.0}{up,8:0.0}");
            if (lies < 0 || lies > 120) Fail($"{s}: does not lie down in its hours of rest ({lies:0} s)"); else if (stays < 0.98) Fail($"{s}: gets up again and again in its hours of rest, lies {stays:P0} of the time");
            if (falls > 4) Fail($"{s}: comes down to rest with {falls:0.0} blocks a second");
            if (up < 0) Fail($"{s}: does not get up when its hours of rest are over");
        }

        static void Rests(string root, string[] species)
        {
            Console.WriteLine("\n    It lies there and rests. Seconds until it is up after a burn, a knock, hunger, when the ground under it is gone and when water rises, each without anybody who did it, and until it lies again. Then a burn in a storm of 20, and how far that carries it. A healing may not wake it.");
            Each(species, s => Wakes(root, s));
            Console.WriteLine("\n    A companion that was told to stay, alone in its hours of rest, three starts: seconds until it lies, how often it broke off on the way down, and the farthest it lies from its place.");
            Each(species, s => RestsAtHome(root, s));
            Each(species, s => BesideFires(root, s));
        }

        /// <summary>A flyer that lies on the ground gets up when something hurts it, also when nobody is there who did it, and when it cannot lie there any more.</summary>
        static void Wakes(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            string line = $"{s,-18}";
            foreach (string what in new[] { "a burn", "a knock", "hunger", "no ground", "water", "a healing", "a burn in a storm" })
            {
                double deep = 0; bool wet = false, storm = what.EndsWith("storm");
                var f = new Flights(root, s, (_, _) => 80 - deep, storm ? new Vec3d(16, 0, 12) : new Vec3d(2, 0, 1), s.Length, null, null, (_, _) => wet); var p = f.Creature.Pos; p.SetPos(0.5, 88, 0.5);
                if (!storm) f.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", 0.5, 80, 0.5, 500);
                int i = 0; for (; i < 120 * 30 && f.Clip != "perch"; i++) f.Step(); for (int k = 0; k < 60; k++) f.Step();
                if (f.Clip != "perch") { Fail($"{s}: does not lie down before the trial with {what}"); continue; }
                double x = p.X, z = p.Z;
                if (what == "no ground") deep = 20; /* in the second that it waits it falls 6 */ else if (what == "water") { deep = -1; wet = true; }
                else
                {
                    float much = 0.5f; var source = new DamageSource { Source = what == "a knock" ? EnumDamageSource.Fall : what == "hunger" ? EnumDamageSource.Internal : EnumDamageSource.Block,
                        Type = what == "a knock" ? EnumDamageType.Gravity : what == "hunger" ? EnumDamageType.Hunger : what == "a healing" ? EnumDamageType.Heal : EnumDamageType.Fire };
                    foreach (var b in f.Creature.Properties.Server.Behaviors) b.OnEntityReceiveDamage(source, ref much);
                }
                double up = -1, lies = -1, far = 0; int steady = 0;
                for (int k = 1; k <= 120 * 30 && lies < 0; k++)
                {
                    f.Step(); far = Math.Max(far, Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Z - z, 2)));
                    if (f.Clip != "perch") { if (up < 0) up = k / 30.0; steady = 0; } else if (up >= 0 && ++steady > 30) lies = k / 30.0 - 1;
                    if (up < 0 && k > 10 * 30) break;
                }
                if (what == "a healing") { if (up >= 0) Fail($"{s}: gets up when it is healed"); continue; }
                line += $"{what,18}:{up,5:0.0}{lies,6:0.0}" + (storm ? $"{far,5:0} blocks" : "");
                if (up is < 0 or > 2.5) Fail($"{s}: lies on after {what} ({up:0.0} s)");
                else if (what == "water") { if (lies >= 0) Fail($"{s}: lies down in the water"); }
                else if (lies < 0) Fail($"{s}: does not lie down again after {what}");
                else if (storm && far > 256) Fail($"{s}: gets up in a storm because of a burn and is carried {far:0} blocks");
            }
            Out.WriteLine(line);
        }

        /// <summary>Its owner is away. It lies down close to its place without turning back again and again on the way down.</summary>
        static void RestsAtHome(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer || Flights.Awake(root, s) is not { } awake || awake == "all") return;
            string line = $"{s,-18}";
            for (int from = 0; from < 3; from++)
            {
                var f = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), s.Length + from); var p = f.Creature.Pos;
                f.Creature.WatchedAttributes.SetString("aetherOwnerUid", "another"); f.Creature.WatchedAttributes.SetBool("aetherFollow", false); f.Lives(awake == "nocturnal" ? 2.0 : awake == "crepuscular" ? 8.0 : 12.0); f.Step();
                double x = p.X, z = p.Z, lies = -1; int broke = 0; for (int i = 0; i < 30 * (20 + 7 * from); i++) f.Step();
                f.Lives(awake == "nocturnal" ? 9.0 : awake == "crepuscular" ? 11.3 : 23.0); bool comes = false;
                for (int i = 0; i < 180 * 30 && lies < 0; i++) { f.Step(); if (f.Clip == "perch") lies = i / 30.0; else { if (comes && !f.Lands) broke++; comes = f.Lands; } }
                double far = Math.Sqrt(Math.Pow(p.X - x, 2) + Math.Pow(p.Z - z, 2)); line += $"{lies,8:0.0}{broke,4}{far,6:0.0}";
                if (lies < 0) Fail($"{s}: told to stay, it does not lie down in its hours of rest, start {from}"); else if (broke > 2) Fail($"{s}: told to stay, it breaks off {broke} times on its way down to rest, start {from}");
                else if (far > 24) Fail($"{s}: told to stay, it rests {far:0} blocks from its place, start {from}");
            }
            Out.WriteLine(line);
        }

        /// <summary>
        /// Campfires all over the land, eight blocks apart. The game burns whatever touches one, so a wide flyer may not lie down with a wing in it.
        /// And one that a simulation told to rest, and that is a little farther off than it may rest and looks away, goes down soon all the same.
        /// </summary>
        static void BesideFires(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return; int burns = 0, lies = 0;
            // Six starts anywhere, and four that lead to a place right beside a fire: the middle of the body is off it, and a wing is not. It
            // begins with a place one block towards south, so that is where it would lie without looking at what is under its wings
            var starts = Enumerable.Range(0, 6).Select(n => (X: 0.5 + n, Z: 0.5 + n * 2.0)).Concat(new (double X, double Z)[] { (2.5, 2.5), (4.5, 2.5), (3.5, 1.5), (3.5, 3.5) }).ToArray();
            for (int from = 0; from < starts.Length; from++)
            {
                bool Fire(double x, double z) => ((int)Math.Floor(x) % 8 + 8) % 8 == 3 && ((int)Math.Floor(z) % 8 + 8) % 8 == 3;
                var f = new Flights(root, s, (x, z) => Fire(x, z) ? 81 : 80, new Vec3d(2, 0, 1), s.Length + from) { Hearth = (x, z) => Fire(x, z) }; var p = f.Creature.Pos; p.SetPos(starts[from].X, 88, starts[from].Z);
                f.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", 0.5, 80, 0.5, 500);
                for (int i = 0; i < 90 * 30 && f.Clip != "perch"; i++) f.Step();
                if (f.Clip != "perch") continue; lies++; double wide = f.Creature.SelectionBox.XSize / 2; bool on = false;
                for (double x = p.X - wide; x <= p.X + wide + 0.01; x += wide / 8) for (double z = p.Z - wide; z <= p.Z + wide + 0.01; z += wide / 8) on |= Fire(x, z);
                if (on) burns++;
            }
            if (burns > 0) Fail($"{s}: lies down in a campfire, {burns} of {lies} times"); if (lies < 7) Fail($"{s}: finds a place between campfires only {lies} of {starts.Length} times");
            // A hall with a hearth in the middle, and it hangs right over it: it lies down beside the fire and does not hang there all night
            var h = new Flights(root, s, (_, _) => 80, new Vec3d(), s.Length + 9) { Hearth = (x, z) => x == 0 && z == 0, Roof = 92 }; var hp = h.Creature.Pos; hp.SetPos(0.5, 86, 0.5); h.IsTold();
            h.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", 0.5, 80, 0.5, 500); int t = 0; while (t < 60 * 30 && h.Clip != "perch") { h.Step(); t++; }
            double off = Math.Max(Math.Abs(hp.X - 0.5), Math.Abs(hp.Z - 0.5)) - 0.5 - h.Creature.SelectionBox.XSize / 2; string hall = h.Clip == "perch" ? $"in a hall it lies after {t / 30.0:0.0} s, {off:0.0} blocks beside the hearth" : "not down in a hall with a hearth";
            if (h.Clip != "perch") Fail($"{s}: hangs over a hearth in a hall for a minute"); else if (off < 0) Fail($"{s}: lies down on a hearth in a hall"); else if (Math.Abs(hp.Y - 80) > 0.6) Fail($"{s}: lies {hp.Y - 80:0.0} blocks over the floor of a hall");
            // Another dimension: there is air as well
            var d = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), s.Length + 9); d.Creature.Pos.SetPos(0.5, 88, 0.5); d.Creature.Pos.Dimension = 2; double low = 99; for (int i = 0; i < 20 * 30; i++) { d.Step(); low = Math.Min(low, d.Above); }
            if (low < 1) Fail($"{s}: finds no air in another dimension and drops to the ground");
            Out.WriteLine($"{s,-18}{hall}; in another dimension it flies at least {low:0.0} blocks high");
            if (Flights.Awake(root, s) is not { } awake || awake == "all") return;
            var far = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), s.Length + 3); var at = far.Creature.Pos; far.Creature.WatchedAttributes.SetString("aetherOwnerUid", "another"); far.Creature.WatchedAttributes.SetBool("aetherFollow", false);
            far.Lives(awake == "nocturnal" ? 2.0 : awake == "crepuscular" ? 8.0 : 12.0); far.Step(); double hx = at.X, hy = at.Y, hz = at.Z; for (int i = 0; i < 30 * 10; i++) far.Step();
            far.Lives(awake == "nocturnal" ? 9.0 : awake == "crepuscular" ? 11.3 : 23.0); at.SetPos(hx + 19, 88, hz); at.Yaw = (float)Math.PI / 2; at.Motion.Set(0, 1e-4, 0); far.IsTold(); // not quite still: a flyer that sank and stops dead has met the ground
            if (far.Clip == "perch") Fail($"{s}: lies already before the trial far from its place begins");
            far.Creature.GetBehavior<EntityBehaviorAetherEcology>().ApplySocietyDirective("roost", hx, hy, hz, 500); double begins = -1, down = -1; for (int i = 0; i < 90 * 30 && down < 0; i++) { far.Step(); if (begins < 0 && far.Lands) begins = i / 30.0; if (far.Clip == "perch") down = i / 30.0; }
            Out.WriteLine($"{s,-18}{burns,4} of {lies} in a fire; 19 blocks off it has a place after {begins,5:0.0} s and lies after {down,5:0.0} s"); if (begins < 0 || begins > 8 || down < 0) Fail($"{s}: with its back to its place it hangs in the air, {begins:0.0} s until it goes down and {down:0.0} s until it lies");
        }

        /// <summary>It starts right above the player with its food. It may not come down on their head. A bonded one does not come to strangers.</summary>
        static void Over(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            var host = new Flights.Holder(0, 80, 0, Flights.Food(root, s)); var f = new Flights(root, s, (_, _) => 80, new Vec3d(), 3, host); int on = 0, near = 0;
            f.Creature.Pos.SetPos(0.1, 86, 0.1);
            for (int i = 0; i < 60 * 30; i++)
            {
                f.Step(); var b = f.Creature.SelectionBox; var p = f.Creature.Pos;
                if (Math.Abs(p.X) < b.X2 && Math.Abs(p.Z) < b.X2 && p.Y < 81.8) on++;
                if (f.Reach(host) < 4.5) near++;
            }
            if (on > 90) Fail($"{s}: comes down on the head of who feeds it and stays there for {on / 30.0:0} of 60 seconds");
            if (near < 60 * 30 * 0.8) Fail($"{s}: from right above it reaches who feeds it only {near / 18.0:0}% of the time");
            f = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), 3, new Flights.Holder(16, 80, 12, Flights.Food(root, s))); near = 0;
            f.Creature.WatchedAttributes.SetString("aetherOwnerUid", "another");
            for (int i = 0; i < 60 * 30; i++) { f.Step(); if (Math.Abs(f.Creature.Pos.X - 16) < 4 && Math.Abs(f.Creature.Pos.Z - 12) < 4 && f.Creature.Pos.Y < 84) near++; }
            if (near > 60 * 30 * 0.3) Fail($"{s}: is bonded and comes to a stranger with food");
            // It follows its owner, and the simulation wants it elsewhere
            var owner = new Flights.Holder(10, 80, 0, null); f = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), 3, owner); double far = 0;
            f.Creature.WatchedAttributes.SetString("aetherOwnerUid", "somebody");
            foreach (var b in f.Creature.Properties.Server.Behaviors) if (b is EntityBehaviorAetherEcology life) life.ApplySocietyDirective("forage", 300, 80, 0, 5);
            for (int i = 0; i < 60 * 30; i++) { f.Step(); far = Math.Max(far, f.Creature.Pos.DistanceTo(owner.Pos)); }
            if (far > 45) Fail($"{s}: leaves its owner for an order of the simulation, by {far:0} blocks");
            // It was told to stay, with orders that would lead it away, and without
            foreach (string order in new[] { "", "forage", "patrol_perimeter", "roost" })
            {
                f = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), 3); far = 0; f.Creature.WatchedAttributes.SetString("aetherOwnerUid", "somebody"); f.Creature.WatchedAttributes.SetBool("aetherFollow", false);
                if (order != "") foreach (var b in f.Creature.Properties.Server.Behaviors) if (b is EntityBehaviorAetherEcology life) life.ApplySocietyDirective(order, 300, 80, 0, 500);
                for (int i = 0; i < 30 * 60 * 10; i++) { f.Step(); far = Math.Max(far, Math.Sqrt(f.Creature.Pos.X * f.Creature.Pos.X + f.Creature.Pos.Z * f.Creature.Pos.Z)); }
                if (far > 60) Fail($"{s}: was told to stay and gets {far:0} blocks away, with {(order == "" ? "no order" : "the order " + order)}");
            }
        }

        public static int All(string root)
        {
            var species = Species(root);
            Console.WriteLine("1. Steady gait. The rig keeps the whole swing of the clip and adds no kick of its own (degrees per second in one frame).");
            Console.WriteLine($"{"species",-18}{"gait",-6}{"clip kick",10}{"with rig",10}{"swing kept",12}{"residual",10}");
            Each(species, s => Steady(root, s));
            Console.WriteLine("\n2. The tail wave of a flyer stays the same however long the creature has been loaded (degrees per second in one frame).");
            Console.WriteLine($"{"species",-18}{"10 s",8}{"10 min",8}{"1 h",8}");
            Each(species, s => Ages(root, s));
            Console.WriteLine("\n3. No change of clip shows. Largest unexpected step of a bone in one frame, in degrees.");
            Console.WriteLine($"{"species",-18}{"steady",8}  {"start/stop",-24}{"hit",-24}{"grows",-24}{"dies",-24}{"sits",-24}{"eats",-24}{"eats higher up",-24}{"from/to rest",-24}{"uneven frames",-24}");
            Each(species, s => Changes(root, s));
            Console.WriteLine("\n4. Every part stays on the body it belongs to, elder shapes included. Largest gap, and furthest a joint moves off its place, in blocks over all clips.");
            Console.WriteLine($"{"species",-18}{"grown",-34}{"elder 1",-34}{"elder 2",-34}{"elder 3",-34}");
            Each(species, s => Together(root, s));
            Console.WriteLine("\n5. Feet and ground: speeds in blocks per second, heights in blocks. A foot that stands may not slide, and dead bodies have to lie on the ground.");
            Console.WriteLine($"{"species",-18}{"walks",7}{"feet slide",12}{"feet down",11}{"lift",7}{"runs",7}{"feet slide",12}{"sits",8}{"mouth",8}{"lies dead",11}");
            Each(species, s => OnGround(root, s));
            Console.WriteLine("\n6. Uneven ground, five steps up and down. How far the body tips to and fro and how steep it is (degrees), its largest jolt (blocks per second), the most a thigh turns in a frame (degrees), and how often a foot is in the ground and on it.");
            Console.WriteLine($"{"species",-18}{"stairs: tips",12}{"slope",4}{"jolt",8}{"thigh",8}{"in",8}{"on",8}   {"hill: jolt, thigh, in, on",-29}  {"half blocks: jolt, thigh, in, on",-29}");
            Each(species, s => Uneven(root, s));
            Console.WriteLine("\n    The same at a run. First how far a thigh turns in a frame on level ground, last how often each does so by 10 degrees more on ten steps.");
            Each(species, s => Uneven(root, s, "run"));
            Console.WriteLine("\n7. Along an edge, one side higher by some centimetres. How often a foot is on the ground and how deep in it on average (centimetres), standing, walking, running on level ground and running along the edge.");
            Each(species, s => Edge(root, s));
            Console.WriteLine("\n8. Half a turn on the spot. How fast (degrees per second), how a standing foot slides (blocks per second), and seconds with fewer than two feet on the ground.");
            Each(species, s => Turns(root, s));
            Wild(root, species);
            Fights(root, species);
            Console.WriteLine("\n12. The same walk and turn at 60, 30, 15, 10 and 7 frames a second: the pace of the clip and how far the body leans (degrees).");
            Each(species, s => Slowly(root, s));
            Placed(root, species);
            Water(root, species); Orders(root); Rides(root, species);
            Console.WriteLine("\n15. Other cases");
            Each(species, s => Drawn(root, s));
            Say("Every part the rig moves is drawn moving, any species", !failures.Any(f => f.Contains("moves on paper")));
            Each(species, s => Tail(root, s));
            Say("In a turn a tail bends with the path flown, any species", !failures.Any(f => f.Contains("path flown")));
            Each(species, s => Two(root, s));
            Say("Two of a kind do not move each other, any species", !failures.Any(f => f.Contains("next to another")));
            Slopes(root);
            Cost(root, "chronofox"); Cost(root, "sovereignwyrm"); Rebuilding(root, "sovereignwyrm");
            return End(species);
        }

        /// <summary>No limb, neck, tail or wing may come off by more than this beyond the resting model, in blocks.</summary>
        const double Loose = 0.05;

        /// <summary>The joint of a part stays where its parent holds it, up to the engine's rounding.</summary>
        const double Slack = 0.005;

        static void Together(string root, string s)
        {
            var line = new StringWriter(); line.Write($"{s,-18}");
            for (int elder = 0; elder <= (AetherElderMorphology.ComputeElderTier(s, 99f, true) > 0 ? 3 : 0); elder++)
            {
                var rest = Body.AtRest(new Stage(root, s, false, elder));
                (double gap, string where) worst = (0, ""), drift = (0, "");
                foreach (var clip in Body.Clips)
                {
                    if (Body.Watch(root, s, clip, elder) is not { } seen) continue;
                    foreach (var (part, gap) in seen.Gaps)
                        if (gap - rest.GetValueOrDefault(part) > worst.gap) worst = (gap - rest.GetValueOrDefault(part), $"{part} {clip}");
                    foreach (var (part, way) in seen.Drift) if (way > drift.gap) drift = (way, $"{part} {clip}");
                }
                string who = s + (elder > 0 ? " elder " + elder : "");
                string text = $"{worst.gap:0.00} {drift.gap:0.00} {(drift.gap > Slack ? drift.where : "")}"
                    + Mark(worst.gap <= Loose, $"{who}: {worst.where} comes off by {worst.gap:0.00}")
                    + Mark(drift.gap <= Slack, $"{who}: the joint of {drift.where} moves away by {drift.gap:0.00}");
                line.Write($"{text,-34}");
            }
            Out.WriteLine(line);
        }

        /// <summary>The engine draws a part apart from its parent only if some clip names it. What the rig adds to any other part is lost.</summary>
        static void Drawn(string root, string s)
        {
            foreach (var (clip, speed) in new[] { ("idle", 0.0), ("walk", 1.2), ("run", 5.0), ("fly", 5.0), ("hover", 0.0) })
            {
                var st = new Stage(root, s, true) { Speed = speed, TurnRate = 0.7 };
                if (!st.Has(clip)) continue;
                if (st.Profile.IsFlyer) st.Flight(0.5f, clip == "fly" ? "cruise" : "hover");
                st.Play(clip);
                for (int i = 0; i < 180; i++)
                {
                    st.Frame(Dt);
                    foreach (var b in st.Bones)
                        if (Math.Max(Math.Abs(b.degOffX), Math.Max(Math.Abs(b.degOffY), Math.Abs(b.degOffZ))) > 3
                            && !(st.Joints.TryGetValue(b.ForElement.JointId, out var joint) && ReferenceEquals(joint.Element, b.ForElement)))
                            Fail($"{s}: {b.ForElement.Name} moves on paper only");
                }
            }
        }

        /// <summary>A steady turn of 30 degrees a second at a cruising speed. A body that follows its own head bends by turn rate, length and speed.</summary>
        static void Tail(string root, string s)
        {
            const double rate = 30, speed = 2.5;
            var st = new Stage(root, s, true) { Speed = speed, TurnRate = rate * Math.PI / 180 };
            if (st.Profile.IsFlyer) st.Flight(0.4f, "cruise");
            st.Play(st.Has("fly") ? "fly" : "walk");
            foreach (var chain in st.Profile.TailChains)
            {
                var links = chain.Select(n => st.Bones.FirstOrDefault(b => b.ForElement.Name == n)).Where(b => b != null).ToArray();
                if (links.Length < 2) continue;
                double length = links.Sum(b => Enumerable.Range(0, 3).Max(a => Math.Abs(b.ForElement.To[a] - b.ForElement.From[a]))) / 16;
                for (int i = 0; i < 480; i++) st.Frame(Dt);
                double bend = 0;
                for (int i = 0; i < 900; i++) { st.Frame(Dt); bend -= links.Sum(b => b.degOffY) / 900; } // with the turn
                double path = rate * length / speed;
                if (bend > path * 1.1 + 6 || bend < path * 0.5) Fail($"{s}: {chain[0]} bends {bend:0} degrees in a turn, the path flown {path:0}");
            }
        }

        static void OnGround(string root, string s)
        {
            var dead = Body.Watch(root, s, "die");
            bool flies = new Stage(root, s, true).Profile.IsFlyer;
            for (int elder = 0; elder <= (AetherElderMorphology.ComputeElderTier(s, 99f, true) > 0 ? 3 : 0); elder++)
            {
                string who = s + (elder > 0 ? " elder " + elder : "");
                var lies = elder == 0 ? dead : Body.Watch(root, s, "die", elder);
                var (before, fall) = Body.Falls(root, s, elder);
                if (Math.Abs(lies.Lowest) > 0.06) Fail($"{who}: lies {lies.Lowest:0.00} over the ground when dead, {lies.LowestPart}");
                if (lies.Trunk > (elder > 0 ? 0.3 : 0.2)) Fail($"{who}: the trunk is {lies.Trunk:0.00} over the ground when dead");
                if (fall.Highest > before + 0.15) Fail($"{who}: is thrown up by {fall.Highest - before:0.00} when it dies");
                if (fall.Lowest < -0.12) Fail($"{who}: goes {-fall.Lowest:0.00} into the ground as it falls, {fall.LowestPart}");
            }
            var walk = Body.Watch(root, s, "walk"); var run = Body.Watch(root, s, "run"); var sit = Body.Watch(root, s, "sit");
            foreach (var (how, body) in new[] { ("walks", walk), ("runs", run) })
                if (body is { HasFeet: true } && body.Slide > 0.05) Fail($"{s}: a standing foot slides {body.Slide:0.00} blocks a second when it {how}");
            if (!flies) foreach (var (how, body, least) in new[] { ("stands", Body.Watch(root, s, "idle"), 0.95), ("walks", walk, 0.35), ("runs", run, 0.1) })
                if (body is { HasFeet: true } && body.FeetDown < least) Fail($"{s}: its feet are on the ground only {body.FeetDown:P0} of the time when it {how}");
            foreach (string clip in new[] { "idle", "walk", "run", "sit", "eat", "attack", "hurt" })
                if (Body.Watch(root, s, clip) is { HasFeet: true } alive && !flies && alive.Lowest < -0.05) Fail($"{s}: {alive.LowestPart} is {-alive.Lowest:0.00} in the ground, {clip}");
            for (int elder = 1; elder <= 3 && walk is { HasFeet: true } && !flies && AetherElderMorphology.ComputeElderTier(s, 99f, true) > 0; elder++)
                foreach (string clip in new[] { "walk", "run", "sit" })
                    if (Body.Watch(root, s, clip, elder) is { } old)
                    {
                        if (clip != "sit" && old.Slide > 0.05) Fail($"{s} elder {elder}: a standing foot slides {old.Slide:0.00} blocks a second, {clip}");
                        if (old.Lowest < -0.08) Fail($"{s} elder {elder}: {old.LowestPart} is {-old.Lowest:0.00} in the ground, {clip}");
                        if (clip == "walk" && old.FeetDown < 0.2) Fail($"{s} elder {elder}: the feet are on the ground only {old.FeetDown:P0} of the time");
                    }
            if (sit is { HasFeet: true } && sit.DeepestFoot < -0.05) Fail($"{s}: a foot is {-sit.DeepestFoot:0.00} in the ground when it sits");
            var eats = Body.Watch(root, s, "eat");
            if (!flies && eats == null) Fail($"{s}: has no way to eat");
            if (eats is { HasFeet: true } && (eats.Slide > 0.05 || eats.FeetDown < 0.9)) Fail($"{s}: when it eats its feet slide {eats.Slide:0.00} blocks a second and stand {eats.FeetDown:P0} of the time");
            foreach (var (how, body) in new[] { ("stands", Body.Watch(root, s, "idle")), ("walks", walk), ("runs", run) })
                if (!flies && body != null && body.Mouth < -0.03) Fail($"{s}: its nose is {-body.Mouth:0.00} in the ground when it {how}");
            if (eats != null && eats.Mouth is < -0.05 or > 0.06) Fail($"{s}: when it eats its mouth is {eats.Mouth:0.00} over the ground");
            string F(double v) => v.ToString("0.00");
            string gait = walk == null || !walk.HasFeet ? $"{"",56}"
                : $"{F(walk.Speed),7}{F(walk.Slide),12}{walk.FeetDown,11:P0}{F(walk.Lift),7}{F(run?.Speed ?? 0),7}{F(run?.Slide ?? 0),12}";
            Out.WriteLine($"{s,-18}{gait}{(sit == null || !sit.HasFeet ? "" : F(sit.DeepestFoot)),8}{(eats == null ? "" : F(eats.Mouth)),8}{F(dead.Lowest),11}  {dead.LowestPart}");
        }

        /// <summary>Largest change of angular speed between two frames, in degrees per second, over all bones and axes.</summary>
        sealed class Kick
        {
            readonly List<ElementPose> bones; readonly System.Func<ElementPose, Vec3f> read;
            Vec3f[] a, b; public double Worst; public string Bone = ""; 
            public Kick(List<ElementPose> bones, System.Func<ElementPose, Vec3f> read) { this.bones = bones; this.read = read; }
            public void Sample()
            {
                var c = bones.Select(read).ToArray();
                if (a != null)
                    for (int i = 0; i < c.Length; i++)
                        for (int k = 0; k < 3; k++)
                        {
                            double d = Math.Abs(c[i][k] - 2 * b[i][k] + a[i][k]) / Dt;
                            if (d > Worst) { Worst = d; Bone = bones[i].ForElement.Name; }
                        }
                a = b; b = c;
            }
        }

        static void Steady(string root, string s)
        {
            var st = new Stage(root, s, true);
            foreach (var (clip, speed) in st.Profile.IsFlyer ? new[] { ("fly", 9.0) } : new[] { ("walk", 2.2), ("run", 6.0) })
            {
                st = new Stage(root, s, true) { Speed = speed };
                if (!st.Has(clip)) continue;
                if (st.Profile.IsFlyer) st.Flight(0.5f, "flapping");
                st.Play(clip);
                for (int i = 0; i < 300; i++) st.Frame(Dt);
                var legs = st.Bones.Where(b => b.ForElement.Name.StartsWith("Leg", StringComparison.OrdinalIgnoreCase) || b.ForElement.Name.StartsWith("Wing")).ToList();
                var lo = legs.ToDictionary(b => b, _ => (1e9f, 1e9f)); var hi = legs.ToDictionary(b => b, _ => (-1e9f, -1e9f));
                var rest = st.Bones.Where(b => !Steps(st, b)).ToList(); var raw = new Kick(rest, Stage.Clip); var shown = new Kick(rest, Stage.Shown);
                double inertia = 0;
                for (int i = 0; i < 240; i++)
                {
                    st.Frame(Dt); raw.Sample(); shown.Sample(); inertia = Math.Max(inertia, st.Rig.MaxActiveInertialDeg);
                    foreach (var b in legs)
                    {
                        // swing axis: Z for legs, X for wings
                        bool wing = b.ForElement.Name.StartsWith("Wing");
                        float c = wing ? b.degX : b.degZ, v = c + (wing ? b.degOffX : b.degOffZ);
                        lo[b] = (Math.Min(lo[b].Item1, c), Math.Min(lo[b].Item2, v)); hi[b] = (Math.Max(hi[b].Item1, c), Math.Max(hi[b].Item2, v));
                    }
                }
                var big = legs.Where(b => hi[b].Item1 - lo[b].Item1 > 10).ToList();
                double kept = big.Count == 0 ? double.NaN : big.Average(b => (hi[b].Item2 - lo[b].Item2) / (hi[b].Item1 - lo[b].Item1));
                bool good = shown.Worst <= raw.Worst * 1.25 + (st.Profile.IsFlyer ? 30 : 60) && !(kept < 0.95) && inertia < 0.5;
                Out.WriteLine($"{s,-18}{clip,-6}{raw.Worst,10:0}{shown.Worst,10:0}{kept,12:P0}{inertia,10:0.0}  {shown.Bone}{Mark(good, $"{s} {clip}: gait")}");
            }
        }

        /// <summary>The same small change of effort on a creature that has been loaded for a while.</summary>
        static void Ages(string root, string s)
        {
            var probe = new Stage(root, s, true);
            if (!probe.Profile.IsFlyer) return;
            var res = new List<double>();
            foreach (int seconds in new[] { 10, 600, 3600 })
            {
                var st = new Stage(root, s, true) { Speed = 6 };
                st.Flight(0.50f, "flapping"); st.Play("fly");
                for (int i = 0; i < seconds * 20; i++) st.Rig.OnFrame(0.05f);
                for (int i = 0; i < 120; i++) st.Frame(Dt);
                var off = new Kick(st.Bones, b => new Vec3f(b.degOffX, b.degOffY, b.degOffZ));
                for (int i = 0; i < 360; i++)
                {
                    if (i % 30 == 0) st.Flight(0.50f + 0.06f * ((i / 30) % 2), "flapping");
                    st.Frame(Dt); off.Sample();
                }
                res.Add(off.Worst);
            }
            Out.WriteLine($"{s,-18}{res[0],8:0}{res[1],8:0}{res[2],8:0}{Mark(res.Max() < res[0] * 1.15 + 3, $"{s}: wave grows with age")}");
        }
    
        /// <summary>Largest unexpected step in one frame: the change of a bone's angle minus the change one frame before.</summary>
        /// <summary>The legs of a land creature: they follow the ground, and with it every move of the body, not a clip.</summary>
        static bool Steps(Stage st, ElementPose part) => !st.Profile.IsFlyer && Regex.IsMatch(part.ForElement.Name, "^(ElderMid)?Leg|^Paw");

        /// <summary>The largest unexpected step of a bone in one frame. Legs move much faster than the rest and count on their own.</summary>
        readonly record struct Leap(double Worst, string At, double Leg = 0, string LegAt = "-");

        static Leap Jump(Stage st, int frames, float dt, Action<int> act)
        {
            Vec3f[] a = null, b = null; double worst = 0, leg = 0; string at = "", legAt = "";
            for (int f = 0; f < frames; f++)
            {
                act?.Invoke(f); st.Frame(dt);
                var c = st.Bones.Select(Stage.Shown).ToArray();
                if (a != null)
                    for (int i = 0; i < c.Length; i++)
                    {
                        bool steps = Steps(st, st.Bones[i]);
                        for (int k = 0; k < 3; k++)
                        {
                            double d = Math.Abs(c[i][k] - 2 * b[i][k] + a[i][k]);
                            if (steps) d = Math.Abs(Math.IEEERemainder(c[i][k] - b[i][k], 360) - Math.IEEERemainder(b[i][k] - a[i][k], 360)); // a leg is set, all round
                            if (!steps && d > worst) { worst = d; at = st.Bones[i].ForElement.Name + " f" + f; }
                            if (steps && d > leg) { leg = d; legAt = st.Bones[i].ForElement.Name + " f" + f; }
                        }
                    }
                a = b; b = c;
            }
            return new(worst, at, leg, legAt);
        }

        /// <summary>
        /// The change of a bone's speed from one frame to the next, as degrees in a frame of a sixtieth of a second. On frames of 4
        /// to 40 milliseconds, as a busy computer draws them, smooth motion scores at most 2.4 times what it does on even ones:
        /// the longest frame is that much longer.
        /// </summary>
        static Leap Paced(Stage st, float seconds, Random uneven, Action<float, float> act)
        {
            Vec3f[] a = null, b = null; double worst = 0; string at = ""; float before = 1;
            for (float t = 0; t < seconds;)
            {
                float now = uneven == null ? Dt : uneven.Next(8) == 0 ? 0.040f : 0.004f + (float)uneven.NextDouble() * 0.016f;
                act(t, now); st.Frame(now);
                var c = st.Bones.Select(Stage.Shown).ToArray();
                if (a != null) for (int i = 0; i < c.Length; i++) for (int k = 0; k < 3 && !Steps(st, st.Bones[i]); k++)
                {
                    double d = Math.Abs((c[i][k] - b[i][k]) / now - (b[i][k] - a[i][k]) / before) * Dt;
                    if (d > worst) { worst = d; at = $"{st.Bones[i].ForElement.Name} {t:0.00}s"; }
                }
                a = b; b = c; before = now; t += now;
            }
            return new(worst, at);
        }

        static void Say(string what, bool good)
        {
            if (!good) Fail(what);
            Out.WriteLine($"{(good ? "ok  " : "FAIL")}  {what}");
        }

        /// <summary>One creature glides or walks, alone and then beside one of its kind that does something else.</summary>
        static void Two(string root, string s)
        {
            List<Vec3f[]> Run(bool company)
            {
                var a = new Stage(root, s, true) { Speed = 5 }; var b = company ? new Stage(root, s, true) { Speed = 2 } : null; bool fly = a.Profile.IsFlyer;
                a.Flight(0.3f, "gliding"); a.Play(fly ? "fly" : "run");
                var seen = new List<Vec3f[]>();
                for (int i = 0; i < 240; i++)
                {
                    a.Frame(Dt); seen.Add(a.Bones.Select(Stage.Shown).ToArray());
                    if (b == null || i < 60) continue;
                    b.Flight(1f, "flapping"); b.Play(fly ? "hover" : "walk"); b.Frame(Dt * 1.3f);
                }
                return seen;
            }
            var alone = Run(false); var beside = Run(true); double worst = 0;
            for (int f = 0; f < alone.Count; f++) for (int i = 0; i < alone[f].Length; i++) for (int k = 0; k < 3; k++) worst = Math.Max(worst, Math.Abs(alone[f][i][k] - beside[f][i][k]));
            if (worst > 0.1) Fail($"{s} moves differently next to another one, by {worst:0.0} degrees");
        }

        /// <summary>A bite nobody sees is as wrong as one that snaps.</summary>
        /// <summary>
        /// Every attack has to be seen: the head draws back, is furthest from there when the damage lands, and nothing jumps. Bites
        /// land after 0.43 seconds, a breath leaves the mouth after 0.7.
        /// </summary>
        static void Attack(string root, string s)
        {
            string line = $"{s,-18}";
            foreach (var (code, lands) in new[] { ("attack", 0.43), ("breath", AetherElementalAttacks.WindUp) })
            {
                var st = new Stage(root, s, true); if (!st.Has(code)) { line += $"{"-",40}"; continue; }
                string rest = st.Has("idle") ? "idle" : "hover";
                if (rest == "hover") st.Flight(0.5f, "flapping");
                st.Play(rest); for (int i = 0; i < 240; i++) st.Frame(Dt);
                var head = st.Bones.First(b => b.ForElement.Name == "Head"); var clip = st.Animator.GetAnimationState(code);
                Vec3d Nose() { var c = Mat4f.MulWithVec4(head.AnimModelMatrix, new[] { 0f, (float)(head.ForElement.To[1] - head.ForElement.From[1]) / 32, (float)(head.ForElement.To[2] - head.ForElement.From[2]) / 32, 1f }); return new(c[0], c[1], c[2]); }
                Vec3d at = Nose(), drawn = at; double back = 0, strike = 0, when = 0, counts = 0; st.Play(rest, code);
                var jump = Jump(st, 120, Dt, f =>
                {
                    double t = f * Dt; var now = Nose(); if (!clip.Running && t > 0.2) { st.Play(rest); return; }
                    if (t < lands - 0.1 && now.DistanceTo(at) > back) { back = now.DistanceTo(at); drawn = now; }
                    if (t > lands - 0.1 && t < lands + 0.4 && now.DistanceTo(drawn) > strike) { strike = now.DistanceTo(drawn); when = t; }
                    if (Math.Abs(t - lands) < 0.04) counts = Math.Max(counts, clip.BlendedWeight);
                });
                line += $"{back * 100,8:0}{strike * 100,8:0}{when,8:0.00}{jump.Worst,8:0.0}{jump.Leg,8:0.0}";
                if (counts < 0.8) Fail($"{s}: {code} counts for only {counts:P0} when it lands");
                if (back < 0.1 || strike < 0.15) Fail($"{s}: {code} can hardly be seen: the head draws back {back * 100:0} centimetres and strikes {strike * 100:0}");
                if (when < lands - 0.08 || when > lands + 0.3) Fail($"{s}: {code} is furthest from where it drew back after {when:0.00} seconds and lands after {lands:0.00}");
                if (jump.Worst > 12) Fail($"{s}: {code} jumps by {jump.Worst:0.0} degrees at {jump.At}");
                if (jump.Leg > 22) Fail($"{s}: {code} makes a leg jump by {jump.Leg:0.0} degrees at {jump.LegAt}");
            }
            if (line.Contains('.')) Out.WriteLine(line);
        }

        /// <summary>On a slow computer a creature takes the same steps and leans the same.</summary>
        static void Slowly(string root, string s)
        {
            string line = $"{s,-18}"; double pace0 = 0, lean0 = 0;
            foreach (int fps in new[] { 60, 30, 15, 10, 7 })
            {
                var st = new Stage(root, s, true) { TurnRate = 34 * Math.PI / 180 }; bool flies = st.Profile.IsFlyer; string gait = flies ? "fly" : "walk"; if (!st.Has(gait)) return;
                st.Speed = flies ? 6 : 1.1; st.Play(gait); if (flies) st.Flight(0.4f, "flapping");
                double from = 0, lean = 0; int n = 0; var body = st.Bones.First(b => b.ForElement.Name == "Body"); var clip = st.Animator.GetAnimationState(gait);
                for (int i = 0; i < 10 * fps; i++) { st.Frame(1f / fps); if (i < 4 * fps) continue; from += clip.meta?.AnimationSpeed ?? 0; lean += body.degOffX; n++; }
                double pace = from / n; lean /= n; if (fps == 60) { pace0 = pace; lean0 = lean; }
                line += $"{pace,8:0.00}{lean,7:0.0}";
                if (Math.Abs(pace - pace0) > 0.05 * pace0 || Math.Abs(lean - lean0) > Math.Max(0.5, 0.05 * Math.Abs(lean0))) Fail($"{s}: at {fps} frames a second it steps at {pace:0.00} instead of {pace0:0.00} and leans {lean:0.0} instead of {lean0:0.0} degrees");
            }
            Out.WriteLine(line);
        }

        /// <summary>A blow pushes the body away from where it comes from, a heavy animal less.</summary>
        static void Blow(string root, string s)
        {
            string line = $"{s,-18}";
            foreach (var (from, away) in new[] { ("front", Math.PI), ("behind", 0), ("right", Math.PI / 2), ("left", -Math.PI / 2) })
            {
                var st = new Stage(root, s, true); string rest = st.Has("idle") ? "idle" : "hover"; if (rest == "hover") st.Flight(0.5f, "flapping");
                st.Creature.WatchedAttributes.SetFloat("onHurtDir", -999f);
                st.Play(rest); for (int i = 0; i < 240; i++) st.Frame(Dt);
                var body = st.Bones.First(b => b.ForElement.Name == "Body"); double x = body.degOffX, z = body.degOffZ, mostX = 0, mostZ = 0;
                st.Creature.WatchedAttributes.SetFloat("onHurt", 6); st.Creature.WatchedAttributes.SetFloat("onHurtDir", (float)(away + st.Yaw)); st.Creature.WatchedAttributes.SetInt("onHurtCounter", 1);
                var jump = Jump(st, 90, Dt, _ => { double dx = body.degOffX - x, dz = body.degOffZ - z; if (Math.Abs(dx) > Math.Abs(mostX)) mostX = dx; if (Math.Abs(dz) > Math.Abs(mostZ)) mostZ = dz; });
                bool along = from is "front" or "behind"; double most = along ? mostZ : mostX;
                line += $"{most,9:0.0}{jump.Worst,6:0.0}";
                if (Math.Abs(most) < 2.5 || Math.Sign(most) != (from is "front" ? -1 : from is "behind" ? 1 : from is "right" ? 1 : -1)) Fail($"{s}: a blow from the {from} tips it by {most:0.0} degrees");
                if (jump.Worst > 9) Fail($"{s}: jumps when a blow comes from the {from}, {jump.Worst:0.0} degrees at {jump.At}");
            }
            Out.WriteLine(line);
        }

        static void Slopes(string root)
        {
            var st = new Stage(root, "chronofox", true);
            double Slope(System.Func<int, float> topAt)
            {
                st.Creature.World = World.Client(Ground.With(topAt)); st.Creature.Pos.SetPos(0.5, 10, 0.5); st.Creature.Pos.Yaw = 0;
                var footing = new AetherFooting(st.Creature, 0.7, 0.15, 0);
                for (int i = 0; i < 60; i++) footing.Update(Dt, Dt, 0, false);
                return footing.SlopeDeg;
            }
            Say("Level ground is level", Math.Abs(Slope(z => 10)) < 0.1);
            Say("Uphill the nose goes up and downhill it goes down", Slope(z => 10 + z) > 25 && Slope(z => 10 - z) < -25);
            Say("A wall, a fence and an edge are not slopes", new[] { 12f, 13f, 11.5f, 6f }.All(top => Math.Abs(Slope(z => z >= 1 ? top : 10)) < 0.1));
        }

        static List<ElementPose> Feet(Stage st) => st.Bones.Where(b => Regex.IsMatch(b.ForElement.Name, "_Foot$|^Paw")).ToList();

        static double Sole(ElementPose foot)
        {
            var e = foot.ForElement;
            return Enumerable.Range(0, 4).Min(i => Mat4f.MulWithVec4(foot.AnimModelMatrix, new[] { (i & 1) * (float)(e.To[0] - e.From[0]) / 16, 0, (i >> 1) * (float)(e.To[2] - e.From[2]) / 16, 1f })[1]);
        }

        /// <summary>
        /// Up, along the top and down again, lifted and dropped as the game does it: a stair with a step on every block, a hill
        /// with one on every third, and half blocks.
        /// </summary>
        static void Uneven(string root, string s, string gait = "walk")
        {
            string line = $"{s,-18}"; double even = 0;
            if (new Stage(root, s, true) is var any && (any.Profile.IsFlyer || !any.Has(gait))) return;
            if (gait == "run")
            {
                // Short legs turn far in a frame on level ground too
                var plain = new Walker(root, s, _ => 4) { Speed = Math.Max(0.6, Body.Pace(root, s, gait)) }; plain.St.Play(gait);
                var on = plain.St.Bones.Where(b => Regex.IsMatch(b.ForElement.Name, "^Leg.._?(Upper)?$")).ToList(); var had = new double[on.Count];
                for (int f = 0; f < 240; f++)
                {
                    plain.Frame(Dt);
                    for (int i = 0; i < on.Count; i++) { double now = on[i].degZ + on[i].degOffZ; if (f > 60) even = Math.Max(even, Math.Abs(Math.IEEERemainder(now - had[i], 360))); had[i] = now; }
                }
                line += $"{even,8:0}";
            }
            foreach (var (kind, run, rise) in new[] { ("stairs", 1, 1f), ("hill", 3, 1f), ("slabs", 3, 0.5f) })
            {
                const int Steps = 5; int flat = 4 + Steps * run, end = flat + 4 + Steps * run;
                float Top(int z) => 4 + rise * (Math.Clamp((int)Math.Floor((z - 4) / (double)run) + 1, 0, Steps) - Math.Clamp((int)Math.Floor((z - flat - 4) / (double)run) + 1, 0, Steps));
                var w = new Walker(root, s, Top); var st = w.St;
                st.Play("idle"); for (int f = 0; f < 30; f++) w.Frame(Dt);
                var rest = Feet(st).Select(Sole).ToArray(); // some stand on claws
                w.Speed = Math.Max(0.6, Body.Pace(root, s, gait)); st.Play(gait);
                double last = double.NaN, lastSpeed = 0, jolt = 0, least = 90, most = -90, whirl = 0; string whirled = ""; int watched = 0, near = 0, inside = 0, whips = 0; bool runs = gait == "run";
                var feet = Feet(st);
                var thighs = st.Bones.Where(b => Regex.IsMatch(b.ForElement.Name, "^Leg.._?(Upper)?$")).ToList(); var was = new double[thighs.Count];
                var body = st.Bones.First(b => b.ForElement.Name == "Body");
                for (int f = 0; f < 60 * 90 && st.Creature.Pos.Z < end + 1; f++)
                {
                    var pos = st.Creature.Pos;
                    double z = pos.Z; w.Frame(Dt);
                    for (int i = 0; i < thighs.Count; i++)
                    {
                        double now = thighs[i].degZ + thighs[i].degOffZ, turned = Math.Abs(Math.IEEERemainder(now - was[i], 360));
                        if (f > 5 && turned > whirl) { whirl = turned; whirled = $"{thighs[i].ForElement.Name} at {pos.Z:0.0}"; }
                        if (f > 5 && turned > Math.Max(60, even + 10)) whips++;
                        was[i] = now;
                    }
                    if (z < 1) continue;

                    double lift = st.Rig.Lift, shown = pos.Y + lift, pitch = -(body.degZ + body.degOffZ);
                    if (!double.IsNaN(last)) { double speed = (shown - last) / Dt; if (watched > 2) jolt = Math.Max(jolt, Math.Abs(speed - lastSpeed)); lastSpeed = speed; }
                    last = shown; watched++;
                    if (pos.Z > 6 && pos.Z < flat - 1.5) { least = Math.Min(least, pitch); most = Math.Max(most, pitch); }
                    for (int n = 0; n < feet.Count; n++)
                    {
                        var foot = feet[n]; var e = foot.ForElement; double low = 99, ahead = 0;
                        for (int i = 0; i < 4; i++)
                        {
                            var c = Mat4f.MulWithVec4(foot.AnimModelMatrix, new[] { (i & 1) * (float)(e.To[0] - e.From[0]) / 16, 0, (i >> 1) * (float)(e.To[2] - e.From[2]) / 16, 1f });
                            if (c[1] < low) low = c[1]; ahead += (0.5 - c[0]) / 4;
                        }
                        double at = pos.Z + ahead, level = shown + low - rest[n], over = level - Top((int)Math.Floor(at));
                        // In the front of a step it is as deep as it is behind that front
                        if (over < 0)
                            foreach (int way in new[] { -1, 1 })
                                if (level > Top((int)Math.Floor(at) + way) - 0.03) over = Math.Max(over, way < 0 ? Math.Floor(at) - at : at - Math.Floor(at) - 1);
                        if (over < 0.1) near++;
                        if (over < -0.06) inside++;
                    }
                }
                double seen = Math.Max(1, watched * feet.Count);
                line += $"{(kind == "stairs" ? $"{most - least,8:0.0}{(least + most) / 2,8:0.0}" : "")}{jolt,8:0.00}{whirl,8:0}{(feet.Count == 0 ? "" : $"{inside / seen:P0}"),8}{(feet.Count == 0 ? "" : $"{near / seen:P0}"),8}";
                if (runs)
                {
                    double each = whips / (double)Math.Max(1, thighs.Count);
                    line += $"{each,8:0.0}";
                    if (each > 1.5) Fail($"{s}: at a run each leg whips round {each:0.0} times on ten steps, {kind}");
                    if (feet.Count > 0 && inside / seen > 0.2) Fail($"{s}: at a run a foot is in the ground {inside / seen:P0} of the time, {kind}");
                    continue;
                }
                if (kind == "stairs" && most - least > 12) Fail($"{s}: the body tips by {most - least:0} degrees from step to step");
                if (jolt > 0.6) Fail($"{s}: the body jolts by {jolt:0.0} blocks a second, {kind}");
                if (whirl > 40) Fail($"{s}: a leg turns by {whirl:0} degrees in one frame, {kind}, {whirled}");
                if (feet.Count > 0 && inside / seen > 0.12) Fail($"{s}: a foot is in the ground {inside / seen:P0} of the time, {kind}");
                if (feet.Count > 0 && near / seen < 0.4) Fail($"{s}: the feet are on the ground only {near / seen:P0} of the time, {kind}");
            }
            Out.WriteLine(line);
        }

        static void Wild(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            static double Hills(double x, double z) => 80 + 9 * Math.Sin(x / 23) * Math.Cos(z / 19) + (Math.Sin(x / 61 + z / 47) > 0.85 ? 14 : 0);
            string line = $"{s,-18}";
            foreach (double wind in new[] { 0.0, 6, 12, 20, 24 })
            {
                var f = new Flights(root, s, Hills, new Vec3d(wind * 0.8, 0, wind * 0.6), s.Length, null, null, null, Flights.Sizes(root, s).Usual); int lies = 0; double slides = 0, lands = 0, sank = 0;
                var air = new List<double>(); int carried = 0, way = 0, glides = 0, changes = 0, all = 0; double far = 0, low = 99; int stalls = 0; string clip = f.Clip;
                for (int i = 0; i < 600 * 30; i++)
                {
                    if (wind > 6)
                    {
                        double blows = wind * Math.Min(1, i / 1800.0) * (wind > 20 ? 1 + 0.07 * Math.Sin(i / 41.0) + 0.03 * Math.Sin(i / 13.0) : 1);
                        f.Blows(blows * 0.8, blows * 0.6);
                    }
                    double height = f.Creature.Pos.Y; f.Step(); var p = f.Creature.Pos;
                    if (f.Clip == "perch") { if (clip != "perch") lands = Math.Max(lands, sank); else if (lies > 30) slides = Math.Max(slides, f.Speed); if (i >= 300) lies++; }
                    sank = (height - p.Y) * 30;
                    if (!double.IsFinite(p.X + p.Y + p.Z)) { Fail($"{s}: flies to nowhere, wind {wind}"); break; }
                    if (i < 300) { clip = f.Clip; continue; }
                    all++; far = Math.Max(far, Math.Sqrt(p.X * p.X + p.Z * p.Z)); low = Math.Min(low, f.Above);
                    if (f.Clip != clip) { changes++; clip = f.Clip; }
                    if (f.Clip == "fly") { way++; air.Add(f.Airspeed); if (f.Airspeed >= f.CarriedAbove) carried++; if (f.State == "gliding") glides++; }
                    if (f.State == "stalling") stalls++;
                }
                air.Sort();
                line += $"{(wind == 0 ? $"{f.CarriedAbove,6:0.0}" : "")}{(air.Count > 0 ? air[air.Count / 2] : 0),7:0.0}{(double)carried / Math.Max(1, way),6:P0}{(double)glides / Math.Max(1, way),6:P0}{far,6:0}{low,6:0.0}{changes / 9.8,6:0.0}{(double)way / all,6:P0}{(double)lies / all,6:P0} |";
                if (stalls > 0) Fail($"{s}: stalls for {stalls / 30.0:0.0} seconds, wind {wind}");
                if (lands > 4) Fail($"{s}: comes down on the ground with {lands:0.0} blocks a second, wind {wind}");
                if (slides > 0.3) Fail($"{s}: slides over the ground while it lies, {slides:0.0} blocks a second, wind {wind}");
                if (wind == 0 && lies > 0) Fail($"{s}: lies on the ground in calm air");
                if (wind > 6)
                {
                    // It comes down before the wind takes it away. The wyrm circles round the highest mountain it finds
                    if (far > (s == "sovereignwyrm" ? 160 : 100)) Fail($"{s}: is carried {far:0} blocks away by a wind of {wind}");
                    continue;
                }
                if (lies > all / 2) continue;
                if (air.Count == 0 || air[air.Count / 2] < 1.05 * f.CarriedAbove || (double)carried / way < 0.9) Fail($"{s}: flies too slowly for its wings, wind {wind}");
                if (changes / 9.8 > 8) Fail($"{s}: changes between flying and hovering {changes / 9.8:0} times a minute, wind {wind}");
                if (wind == 0 && (far > (s == "sovereignwyrm" ? 130 : 75) || low < 1.5)) // the wyrm circles round the highest mountain it finds
                    Fail($"{s}: goes {far:0} blocks away and down to {low:0.0} over the ground");
            }
            Out.WriteLine(line);
            // It stands in a yard with walls round it when a storm blows, as after its rider got off or after the world was loaded
            var yard = new Flights(root, s, (x, z) => Math.Abs(x) < 2 && Math.Abs(z) < 2 ? 80 : 84, new Vec3d(16, 0, 12), 1); var at = yard.Creature.Pos; at.SetPos(0.5, 80, 0.5);
            int up = 0; for (int i = 0; i < 60 * 30; i++) { yard.Step(); if (i > 60 && yard.Clip != "perch") up++; }
            if (up > 0 || Math.Abs(at.X - 0.5) + Math.Abs(at.Z - 0.5) > 1) Fail($"{s}: does not stay in its yard in a storm, up for {up / 30.0:0.0} seconds, {Math.Abs(at.X - 0.5) + Math.Abs(at.Z - 0.5):0.0} blocks away");
            // Its wings are torn while it lies there. It does not try to fly, neither in the storm nor after it
            yard.Creature.WatchedAttributes.SetBool("fangforgeWingsShredded", true); up = 0;
            for (int i = 0; i < 40 * 30; i++) { if (i == 600) yard.Blows(0, 0); yard.Step(); if (yard.Clip != "perch") up++; }
            if (up > 0) Fail($"{s}: takes off with torn wings, up for {up / 30.0:0.0} seconds");
        }

        /// <summary>Somebody stands 20 blocks off and holds something. It comes for its food, stays within reach, and comes for nothing else.</summary>
        static void Comes(string root, string s)
        {
            if (!new Stage(root, s, false).Profile.IsFlyer) return;
            string line = $"{s,-18}";
            foreach (bool food in new[] { true, false })
            {
                var host = new Flights.Holder(16, 80, 12, food ? Flights.Food(root, s) : "stick");
                var f = new Flights(root, s, (_, _) => 80, new Vec3d(2, 0, 1), 3, host);
                double arrives = -1, farthest = 0, fastest = 0; int near = 0, after = 0;
                for (int i = 0; i < 90 * 30; i++)
                {
                    f.Step(); double reach = f.Reach(host);
                    if (arrives < 0 && reach < 4) arrives = i / 30.0;
                    if (arrives < 0 || i / 30.0 < arrives + 3) continue;
                    after++; if (reach < 4.5) near++;
                    farthest = Math.Max(farthest, reach); fastest = Math.Max(fastest, f.Speed);
                }
                if (!food) { line += $"{(double)near / Math.Max(1, after),12:P0}"; if (after > 0 && (double)near / after > 0.3) Fail($"{s}: comes to somebody without food"); continue; }
                line += $"{arrives,8:0.0}{(double)near / Math.Max(1, after),8:P0}{farthest,8:0.0}{fastest,8:0.0}";
                if (arrives < 0 || arrives > 25 || (double)near / Math.Max(1, after) < 0.95) Fail($"{s}: does not come and stay for its food ({arrives:0} s, {(double)near / Math.Max(1, after):P0})");
            }
            Out.WriteLine(line);
        }

        /// <summary>
        /// Along an edge, the feet of one side higher than those of the other by a little of what a leg can reach. Each foot has to
        /// find the ground under it: feet that all keep the height of the body are in the ground on one side or over it on the other.
        /// </summary>
        static void Edge(string root, string s)
        {
            var st = new Stage(root, s, true); var feet = Feet(st);
            if (st.Profile.IsFlyer || feet.Count == 0) return;
            st.Play("idle"); for (int i = 0; i < 30; i++) st.Frame(Dt);
            var rest = feet.Select(Sole).ToArray();
            var hip = st.Bones.First(b => Regex.IsMatch(b.ForElement.Name, "^Leg.._?(Upper)?$")).AnimModelMatrix[13];
            float step = (float)Math.Round(0.2 * hip, 3); float Top(int x, int z) => x < 0 ? 4 : 4 - step;
            string line = $"{s,-18}{step * 100,8:0.0}";
            double even = 0; // at a run, the share of the time a foot is down on level ground
            foreach (string way in new[] { "stands", "walks", "runs level", "runs" })
            {
                string gait = way == "stands" ? "idle" : way == "walks" ? "walk" : "run"; if (!st.Has(gait)) break;
                float Under(int x, int z) => way == "runs level" ? 4 : Top(x, z);
                st = new Stage(root, s, true) { Speed = gait == "idle" ? 0 : Math.Max(0.6, Body.Pace(root, s, gait)) }; feet = Feet(st);
                st.Creature.World = World.Client(Ground.With(Under)); st.Creature.Pos.SetPos(0, 4, 0.5); st.Play(gait);
                double inside = 0; int near = 0, all = 0;
                for (int f = 0; f < 240; f++)
                {
                    st.Creature.OnGround = true; st.Frame(Dt);
                    if (f < 90) continue;
                    for (int n = 0; n < feet.Count; n++)
                    {
                        var e = feet[n].ForElement; var c = Mat4f.MulWithVec4(feet[n].AnimModelMatrix, new[] { (float)(e.To[0] - e.From[0]) / 32, 0, (float)(e.To[2] - e.From[2]) / 32, 1f });
                        double over = 4 + st.Rig.Lift + Sole(feet[n]) - rest[n] - Under((int)Math.Floor(c[2] - 0.5), 0);
                        all++; if (Math.Abs(over) < 0.25 * step) near++;
                        if (over < 0) inside -= over;
                    }
                }
                double down = (double)near / all, least = way == "stands" ? 0.95 : way == "walks" ? 0.45 : 0.8 * even;
                line += $"{down,10:P0}{inside / all * 100,8:0.0}";
                if (way == "runs level") { even = down; continue; }
                if (down < least) Fail($"{s}: its feet are on the ground only {down:P0} of the time when it {way} along an edge");
                if (inside / all > (gait == "run" ? 0.15 : 0.1) * step) Fail($"{s}: its feet are {inside / all * 100:0.0} centimetres in the ground on average when it {way} along an edge");
            }
            Out.WriteLine(line);
        }

        /// <summary>Half a turn on the spot, as fast as the creature turns. The feet step round and do not slide.</summary>
        static void Turns(string root, string s)
        {
            var st = new Stage(root, s, true);
            if (st.Profile.IsFlyer || !st.Bones.Any(b => Regex.IsMatch(b.ForElement.Name, "_Foot$|^Paw"))) return;
            double rate = AetherGroundProfile.ForSpecies(s, 120, 1f).MaxYawRateRad;
            st.Play("idle"); for (int i = 0; i < 120; i++) st.Frame(Dt);
            var feet = Feet(st); var was = new Vec3d[feet.Count];
            double slip = 0, held = 0, high = 0; st.TurnRate = rate;
            var rest = feet.Select(b => (double)Mat4f.MulWithVec4(b.AnimModelMatrix, new[] { (float)(b.ForElement.To[0] - b.ForElement.From[0]) / 32, 0, (float)(b.ForElement.To[2] - b.ForElement.From[2]) / 32, 1f })[1]).ToArray(); // some stand on claws
            for (int f = 0; f < Math.PI / rate / Dt; f++)
            {
                st.Frame(Dt);
                double turn = st.Yaw + Math.PI / 2, cos = Math.Cos(turn), sin = Math.Sin(turn); int down = 0;
                for (int i = 0; i < feet.Count; i++)
                {
                    var e = feet[i].ForElement; var c = Mat4f.MulWithVec4(feet[i].AnimModelMatrix, new[] { (float)(e.To[0] - e.From[0]) / 32, 0, (float)(e.To[2] - e.From[2]) / 32, 1f });
                    var at = new Vec3d(cos * (c[0] - 0.5) + sin * (c[2] - 0.5), c[1] - rest[i], cos * (c[2] - 0.5) - sin * (c[0] - 0.5));
                    if (at.Y < 0.02) down++;
                    if (was[i] != null && at.Y < 0.004 && was[i].Y < 0.004) { slip += Math.Sqrt((at.X - was[i].X) * (at.X - was[i].X) + (at.Z - was[i].Z) * (at.Z - was[i].Z)); held += Dt; }
                    was[i] = at;
                }
                if (down < 2) high += Dt;
            }
            Out.WriteLine($"{s,-18}{rate * 180 / Math.PI,10:0}{slip / Math.Max(held, Dt),10:0.00}{high,10:0.00}");
            if (slip / Math.Max(held, Dt) > 0.12) Fail($"{s}: a standing foot slides {slip / Math.Max(held, Dt):0.00} blocks a second as it turns on the spot");
            if (high > 0.15) Fail($"{s}: fewer than two feet carry it for {high:0.00} seconds as it turns on the spot");
        }

        /// <summary>A creature that reaches an elder size gets its own shape, whose clips the engine works out again when they first play.</summary>
        static void Rebuilding(string root, string s)
        {
            var st = new Stage(root, s, true); double worst = 0;
            foreach (var a in st.Animator.Animations.Select(r => r.Animation))
            {
                double best = double.MaxValue; // the best of three: the rest is what else the computer does
                for (int i = 0; i < 3; i++)
                {
                    a.PrevNextKeyFrameByFrame = null; var t = System.Diagnostics.Stopwatch.StartNew();
                    a.GenerateAllFrames(st.Animator.RootElements, st.Joints); best = Math.Min(best, t.Elapsed.TotalMilliseconds);
                }
                worst = Math.Max(worst, best);
            }
            Say($"The slowest clip of a new {s} shape takes {worst:0.0} ms to work out, once", worst < 25);
        }

        static void Cost(string root, string s)
        {
            var st = new Stage(root, s, true); st.Play(st.Profile.IsFlyer ? "fly" : "run"); st.Speed = 5;
            for (int i = 0; i < 2000; i++) st.Frame(Dt);
            var t = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 5000; i++) st.Rig.OnFrame(Dt);
            Out.WriteLine($"      The rig of one {s}: {t.Elapsed.TotalMicroseconds / 5000:0.0} microseconds");
        }

        /// <summary>One bone through a start and a stop, frame by frame: to see where a jump comes from.</summary>
        public static void Trace(string root, string s, string bone, int from, int to)
        {
            var st = new Stage(root, s, true); bool fly = st.Profile.IsFlyer;
            if (fly) st.Flight(0.5f, "gliding");
            string rest = fly ? "hover" : "idle", slow = fly ? "hover" : "walk", fast = fly ? "fly" : "run";
            st.Play(rest); for (int i = 0; i < 240; i++) st.Frame(Dt);
            var p = st.Bones.First(b => b.ForElement.Name == bone);
            for (int f = 0; f < to; f++)
            {
                double want = f < 60 ? 2 : f < 240 ? (fly ? 9 : 6) : 0;
                st.Speed += Math.Clamp(want - st.Speed, -8 * Dt, 6 * Dt);
                st.Play(st.Speed > 3 ? fast : st.Speed > .3 ? slow : rest);
                st.Frame(Dt);
                if (f >= from) Out.WriteLine($"f{f} v{st.Speed:0.00} {st.Rig.CurrentState,-12} clip {p.degX,7:0.0} {p.degZ,7:0.0}  rig {p.degOffX,6:0.0} {p.degOffZ,6:0.0}  breaks {st.Rig.BlendBreaks} | " +
                    string.Join("  ", st.Animator.Animations.Where(a => a.Running).Select(a => $"{a.Animation.Code} {a.CurrentFrame:0.0}/{a.Animation.QuantityFrames} e{a.EasingFactor:0.00} x{a.meta.AnimationSpeed:0.00}")));
            }
        }

        static void Changes(string root, string s)
        {
            Stage New() { var n = new Stage(root, s, true); if (n.Profile.IsFlyer) n.Flight(0.5f, "gliding"); return n; }
            var st = New(); bool fly = st.Profile.IsFlyer;
            double top = fly ? 9 : Math.Max(3.5, Body.Pace(root, s, "run"));
            string rest = fly ? "hover" : "idle", slow = fly ? "hover" : "walk", fast = fly ? "fly" : "run";
            void Settle(Stage x, string clip, double v) { x.Play(clip); x.Speed = v; for (int i = 0; i < 240; i++) x.Frame(Dt); }

            Settle(st, rest, 0);
            var go = Jump(st, 420, Dt, f =>
            {
                double want = f < 60 ? 2 : f < 240 ? top : 0;
                st.Speed += Math.Clamp(want - st.Speed, -8 * Dt, 6 * Dt);
                st.Play(st.Speed > 3 ? fast : st.Speed > .3 ? slow : rest);
            });
            st = New(); Settle(st, fast, top);
            var steady = Jump(st, 90, Dt, null);
            Leap Busy(Random frames)
            {
                var x = New(); Settle(x, rest, 0);
                return Paced(x, 5, frames, (t, dt) =>
                {
                    double want = t < 1 ? 2 : t < 3.5 ? top : 0;
                    x.Speed += Math.Clamp(want - x.Speed, -8 * dt, 6 * dt);
                    x.Play(t % 1 < 0.08 ? slow : x.Speed > 3 ? fast : x.Speed > .3 ? slow : rest);
                });
            }
            var evenly = Busy(null); var busy = Busy(new Random(2));
            st = New(); Settle(st, rest, 0);
            var bare = Jump(st, 240, Dt, f => { if (f is < 60 or > 180) st.Play(); else st.Play(slow); });
            st = New(); Settle(st, rest, 0);
            var hit = Jump(st, 120, Dt, f => { if (f == 20) st.Play(rest, "hurt"); });
            st = New(); Settle(st, fast, top); st.TurnRate = .8; for (int i = 0; i < 120; i++) st.Frame(Dt);
            var turning = Jump(st, 90, Dt, null); var grows = Jump(st, 90, Dt, f => { if (f == 30) st.Rebuild(); });
            st = New(); Settle(st, fast, top);
            var dies = Jump(st, 120, Dt, f => { if (f == 20) { st.Creature.Alive = false; st.Speed = 0; st.Play("die"); } });
            st = New(); Settle(st, rest, 0);
            string low = fly ? "perch" : "sit";
            var sits = !st.Has(low) ? new Leap(0, "-") : Jump(st, 300, Dt, f => { bool down = f is > 20 and < 160; if (fly) st.Flight(down ? 0 : 0.5f, down ? "grounded" : "gliding"); st.Play(down ? low : rest); });

            st = New(); Settle(st, slow, 1);
            var eats = !st.Has("eat") ? new Leap(0, "-") : Jump(st, 480, Dt, f => { st.Speed = f < 20 ? 1 : f < 30 ? 1 - (f - 20) * 0.1f : 0; if (f < 30) st.Play(slow); else if (f < 330) st.Play(rest, "eat"); else st.Play(rest); });

            // The ground is higher where its head comes down: a step before it, or a slope it looks up
            var climbs = new Leap(0, "-");
            if (st.Has("eat"))
                foreach (var under in new System.Func<int, float>[] { z => z >= 1 ? 5 : 4, z => z >= 2 ? 5 : 4, z => z >= 1 ? 4.5f : 4, z => 4 + z * 0.5f })
                {
                    st = New(); st.Creature.World = World.Client(Ground.With(under)); st.Creature.Pos.SetPos(0.5, 4, 0.5); Settle(st, rest, 0);
                    var r = Jump(st, 900, Dt, f => { if (f % 450 < 300) st.Play(rest, "eat"); else st.Play(rest); });
                    climbs = new Leap(Math.Max(climbs.Worst, r.Worst), r.Worst > climbs.Worst ? r.At : climbs.At, Math.Max(climbs.Leg, r.Leg), r.Leg > climbs.Leg ? r.LegAt : climbs.LegAt);
                }

            string Cell(Leap r, string what, double limit = 0)
            {
                bool good = r.Worst <= Math.Max(5, Math.Max(steady.Worst * 1.25, limit)), leg = r.Leg <= Math.Max(30, Math.Max(steady.Leg, turning.Leg) * 1.25);
                if (!good) Fail($"{s}: jumps when it {what}, {r.Worst:0.0} degrees at {r.At}");
                if (!leg) Fail($"{s}: a leg jumps when it {what}, {r.Leg:0.0} degrees at {r.LegAt}");
                return $"{r.Worst,5:0.0}{(good && leg ? " " : "!")}{r.At,-18}";
            }
            Out.WriteLine($"{s,-18}{steady.Worst,8:0.0}  {Cell(go, "starts or stops")}{Cell(hit, "is hit")}{Cell(grows, "grows", turning.Worst * 1.25)}{Cell(dies, "dies")}{Cell(sits, "sits")}{Cell(eats, "eats")}{Cell(climbs, "eats from higher ground")}{Cell(bare, "plays one clip from and to rest")}{Cell(busy, "changes gait on uneven frames", 2.4 * evenly.Worst)}");
        }
    }
}
