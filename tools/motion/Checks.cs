using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    public static class Checks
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

        public static int All(string root)
        {
            var species = Directory.GetFiles(Path.Combine(root, "assets", "aetherkin", "entities"), "*.json")
                .Select(Path.GetFileNameWithoutExtension).OrderBy(s => s).ToArray();
            Console.WriteLine("1. Steady gait. The rig keeps the whole swing of the clip and adds no kick of its own (degrees per second in one frame).");
            Console.WriteLine($"{"species",-18}{"gait",-6}{"clip kick",10}{"with rig",10}{"swing kept",12}{"residual",10}");
            Each(species, s => Steady(root, s));
            Console.WriteLine("\n2. The tail wave of a flyer stays the same however long the creature has been loaded (degrees per second in one frame).");
            Console.WriteLine($"{"species",-18}{"10 s",8}{"10 min",8}{"1 h",8}");
            Each(species, s => Ages(root, s));
            Console.WriteLine("\n3. No change of clip shows. Largest unexpected step of a bone in one frame, in degrees.");
            Console.WriteLine($"{"species",-18}{"steady",8}  {"start/stop",-24}{"hit",-24}{"grows",-24}{"dies",-24}{"sits",-24}{"from/to rest",-24}{"uneven frames",-24}");
            Each(species, s => Changes(root, s));
            Console.WriteLine("\n4. Every part stays on the body it belongs to, elder shapes included. Largest gap, and furthest a joint moves off its place, in blocks over all clips.");
            Console.WriteLine($"{"species",-18}{"grown",-34}{"elder 1",-34}{"elder 2",-34}{"elder 3",-34}");
            Each(species, s => Together(root, s));
            Console.WriteLine("\n5. Feet and ground: speeds in blocks per second, heights in blocks. A foot that stands may not slide, and dead bodies have to lie on the ground.");
            Console.WriteLine($"{"species",-18}{"walks",7}{"feet slide",12}{"feet down",11}{"lift",7}{"runs",7}{"feet slide",12}{"sits",8}{"lies dead",11}");
            Each(species, s => OnGround(root, s));
            Console.WriteLine("\n6. Stairs, six blocks up and down. How far the body tips to and fro on the way up and how steep it is (degrees), its largest jolt (blocks per second), how deep a foot goes into a step at worst, how often a foot is inside a step, and how often one is on the ground.");
            Console.WriteLine($"{"species",-18}{"tips",10}{"slope",10}{"jolt",12}{"deep",12}{"inside",9}{"feet down",12}");
            Each(species, s => Stairs(root, s));
            Console.WriteLine("\n7. Other cases");
            Each(species, s => Drawn(root, s));
            Say("Every part the rig moves is drawn moving, any species", !failures.Any(f => f.Contains("moves on paper")));
            Each(species, s => Tail(root, s));
            Say("In a turn a tail bends with the path flown, any species", !failures.Any(f => f.Contains("path flown")));
            Each(species, s => Two(root, s));
            Say("Two of a kind do not move each other, any species", !failures.Any(f => f.Contains("next to another")));
            Each(species, s => Attack(root, s));
            Slopes(root);
            Cost(root, "chronofox"); Cost(root, "sovereignwyrm"); Rebuilding(root, "sovereignwyrm");
            Console.WriteLine(failures.Count == 0 ? $"\nPASS: {species.Length} species" : $"\nFAIL: {failures.Count}\n  " + string.Join("\n  ", failures.Order()));
            return failures.Count == 0 ? 0 : 1;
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
            foreach (string clip in new[] { "idle", "walk", "run", "sit", "attack", "hurt" })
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
            string F(double v) => v.ToString("0.00");
            string gait = walk == null || !walk.HasFeet ? $"{"",56}"
                : $"{F(walk.Speed),7}{F(walk.Slide),12}{walk.FeetDown,11:P0}{F(walk.Lift),7}{F(run?.Speed ?? 0),7}{F(run?.Slide ?? 0),12}";
            Out.WriteLine($"{s,-18}{gait}{(sit == null || !sit.HasFeet ? "" : F(sit.DeepestFoot)),8}{F(dead.Lowest),11}  {dead.LowestPart}");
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

        static (double, string) Jump(Stage st, int frames, float dt, Action<int> act, bool? legs = null)
        {
            Vec3f[] a = null, b = null; double worst = 0; string at = "";
            for (int f = 0; f < frames; f++)
            {
                act?.Invoke(f); st.Frame(dt);
                var c = st.Bones.Select(Stage.Shown).ToArray();
                if (a != null)
                    for (int i = 0; i < c.Length; i++)
                    {
                        if (legs is { } only && only != Steps(st, st.Bones[i])) continue;
                        for (int k = 0; k < 3; k++)
                        {
                            double d = Math.Abs(c[i][k] - 2 * b[i][k] + a[i][k]);
                            if (d > worst) { worst = d; at = st.Bones[i].ForElement.Name + " f" + f; }
                        }
                    }
                a = b; b = c;
            }
            return (worst, at);
        }

        /// <summary>
        /// The change of a bone's speed from one frame to the next, as degrees in a frame of a sixtieth of a second. On frames of 4
        /// to 40 milliseconds, as a busy computer draws them, smooth motion scores at most 2.4 times what it does on even ones:
        /// the longest frame is that much longer.
        /// </summary>
        static (double, string) Paced(Stage st, float seconds, Random uneven, Action<float, float> act)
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
            return (worst, at);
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
        static void Attack(string root, string s)
        {
            var st = new Stage(root, s, true); if (!st.Has("attack")) return;
            st.Play("idle"); for (int i = 0; i < 120; i++) st.Frame(Dt);
            double strike = 0; var clip = st.Animator.GetAnimationState("attack"); st.Play("idle", "attack");
            var jump = Jump(st, 90, Dt, f => { if (clip.Running && clip.CurrentFrame is > 9 and < 11) strike = Math.Max(strike, clip.BlendedWeight); }, false);
            var again = new Stage(root, s, true); again.Play("idle"); for (int i = 0; i < 120; i++) again.Frame(Dt);
            again.Play("idle", "attack"); var legs = Jump(again, 90, Dt, null, true);
            Say($"{s}: the attack counts for {strike:P0} at its strike, largest step {jump.Item1:0.0} degrees at {jump.Item2}, of a leg {legs.Item1:0.0} at {legs.Item2}", strike > 0.8 && jump.Item1 < 8 && legs.Item1 < 22);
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

        /// <summary>Up six steps of a block each, along the top and down again, lifted and dropped as the game does it.</summary>
        static void Stairs(string root, string s)
        {
            var st = new Stage(root, s, true) { Speed = Math.Max(0.6, Body.Pace(root, s, "walk")) };
            if (st.Profile.IsFlyer || !st.Has("walk")) return;
            int Top(int z) => 4 + Math.Clamp(z - 4, 0, 6) - Math.Clamp(z - 14, 0, 6);
            st.Creature.World = World.Client(Ground.With(z => Top(z)));
            st.Creature.Pos.SetPos(0.5, 4, 0.5);
            st.Play("walk");
            const double Wide = 0.35;
            double fall = 0, last = double.NaN, lastSpeed = 0, jolt = 0, least = 90, most = -90, deep = 0; string deepest = ""; int watched = 0, near = 0, inside = 0;
            var feet = st.Bones.Where(b => Regex.IsMatch(b.ForElement.Name, "_Foot$|^Paw")).ToList();
            var body = st.Bones.First(b => b.ForElement.Name == "Body");
            for (int f = 0; f < 60 * 40 && st.Creature.Pos.Z < 24; f++)
            {
                var pos = st.Creature.Pos;
                double top = Math.Max(Top((int)Math.Floor(pos.Z - Wide)), Top((int)Math.Floor(pos.Z + Wide)));
                if (pos.Y < top) { pos.Y = Math.Min(top, pos.Y + 4.2 * Dt); fall = 0; }
                else if (pos.Y > top) { fall += 9.81 * Dt; pos.Y = Math.Max(top, pos.Y - fall * Dt); }
                st.Creature.OnGround = pos.Y <= top + 1e-6;
                if (st.Creature.OnGround) fall = 0;
                double z = pos.Z; st.Frame(Dt); pos.Motion.Y = -fall / 60;
                if (z < 1) continue;

                double lift = st.Rig.Lift, shown = pos.Y + lift, pitch = -(body.degZ + body.degOffZ);
                if (!double.IsNaN(last)) { double speed = (shown - last) / Dt; if (watched > 2) jolt = Math.Max(jolt, Math.Abs(speed - lastSpeed)); lastSpeed = speed; }
                last = shown; watched++;
                if (pos.Z is > 6 and < 8.5) { least = Math.Min(least, pitch); most = Math.Max(most, pitch); }
                foreach (var foot in feet)
                {
                    var e = foot.ForElement; double low = 99, ahead = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        var c = Mat4f.MulWithVec4(foot.AnimModelMatrix, new[] { (i & 1) * (float)(e.To[0] - e.From[0]) / 16, 0, (i >> 1) * (float)(e.To[2] - e.From[2]) / 16, 1f });
                        if (c[1] < low) low = c[1]; ahead += (0.5 - c[0]) / 4;
                    }
                    double under = Top((int)Math.Floor(pos.Z + ahead)), over = shown + low - under;
                    if (over < -deep) { deep = -over; deepest = $"{e.Name} at {pos.Z:0.0}"; }
                    if (over < 0.12) near++;
                    if (over < -0.06) inside++;
                }
            }
            Out.WriteLine($"{s,-18}{most - least,10:0.0}{(least + most) / 2,10:0.0}{jolt,12:0.00}{deep,12:0.00}{inside / (double)Math.Max(1, watched * feet.Count),9:P0}{near / (double)Math.Max(1, watched * feet.Count),12:P0}  {deepest}");
            if (most - least > 12) Fail($"{s}: the body tips by {most - least:0} degrees from step to step");
            if (jolt > 0.6) Fail($"{s}: the body jolts by {jolt:0.0} blocks a second on stairs");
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
            long bytes = GC.GetAllocatedBytesForCurrentThread(); var t = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 5000; i++) st.Rig.OnFrame(Dt);
            Out.WriteLine($"      The rig of one {s}: {t.Elapsed.TotalMicroseconds / 5000:0.0} microseconds and {(GC.GetAllocatedBytesForCurrentThread() - bytes) / 5000} bytes a frame");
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
            (double, string) Busy(Random frames)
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
            var sits = !st.Has("sit") ? (0, "-") : Jump(st, 300, Dt, f => st.Play(f is > 20 and < 160 ? "sit" : rest));

            string Cell((double Worst, string At) r, string what, double limit = 0)
            {
                bool good = r.Worst <= Math.Max(5, Math.Max(steady.Item1 * 1.25, limit));
                if (!good) Fail($"{s}: jumps when it {what}, {r.Worst:0.0} degrees at {r.At}");
                return $"{r.Worst,5:0.0}{(good ? " " : "!")}{r.At,-18}";
            }
            Out.WriteLine($"{s,-18}{steady.Item1,8:0.0}  {Cell(go, "starts or stops")}{Cell(hit, "is hit")}{Cell(grows, "grows", turning.Item1 * 1.25)}{Cell(dies, "dies")}{Cell(sits, "sits")}{Cell(bare, "plays one clip from and to rest")}{Cell(busy, "changes gait on uneven frames", 2.4 * evenly.Item1)}");
        }
    }
}
