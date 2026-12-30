using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    /// <summary>
    /// Where the parts of a body are, from the engine's own matrices of every pose: limbs against the body, feet and dead
    /// bodies against the ground. The other checks compare angles only and pass a wing that hangs in the air beside its shoulder.
    /// Lengths in blocks, forward is -x of the model.
    /// </summary>
    public sealed class Body
    {
        const float Dt = 1f / 60f;

        /// <summary>A foot closer to the ground than this carries weight.</summary>
        const double Touching = 0.006, Standing = 0.0015;

        sealed class Part { public string Name, Limb; public ElementPose Pose, On, Parent; public bool Rests; }

        sealed class Foot { public double Down, Held, Slip, Last, Since, Low = 9, High = -9; public Vec3d At; public Part Sole; }

        readonly List<Part> parts = new();
        readonly Dictionary<string, Foot> feet = new();
        double watched;
        public double Speed { get; private set; }

        /// <summary>Furthest a part has been from the part it hangs on, by name.</summary>
        public readonly Dictionary<string, double> Gaps = new();
        /// <summary>How far the joint of a part has moved from the place its parent carries it to, by name. Moves a clip asks for do not count.</summary>
        public readonly Dictionary<string, double> Drift = new();
        /// <summary>How high the middle of the body comes, and how far its trunk is from the ground in the end.</summary>
        public double Highest { get; private set; } = -9;
        public double Trunk { get; private set; } = 9;
        /// <summary>Of the trunk and the limbs. Crystals, ferns and spines may press into the ground.</summary>
        public double Lowest { get; private set; } = 9;
        public string LowestPart { get; private set; } = "";
        /// <summary>How far down the mouth comes.</summary>
        public double Mouth { get; private set; } = 9;
        public bool HasFeet => feet.Count > 0;
        public double FeetDown => feet.Values.Average(f => f.Down) / Math.Max(watched, Dt);
        public double Slide => feet.Values.Sum(f => f.Slip) / Math.Max(Dt, feet.Values.Sum(f => f.Held));
        public double Lift => feet.Values.Max(f => f.High - f.Low);
        public double DeepestFoot => feet.Values.Min(f => f.Low);

        public Body(Stage stage)
        {
            Collect(stage.Animator.RootPoses, null, null, null);
            double heavy = 0.12 * parts.Max(p => Volume(p.Pose.ForElement));
            foreach (var p in parts) p.Rests = Volume(p.Pose.ForElement) >= heavy || Regex.IsMatch(p.Name, Limbs);
        }

        const string Limbs = "^(Leg|Paw|Talon|Wing|HindWing|Tail|Neck|Head|Whisker|Antenna|Ribbon|Seg|Ear|Fin_Seg|Elder.*Leg|AureElder.*Leg)";

        static double Volume(ShapeElement e) => e.From.Zip(e.To).Aggregate(1.0, (v, s) => v * Math.Max(0.4, Math.Abs(s.First - s.Second)));

        void Collect(List<ElementPose> poses, ElementPose parent, ElementPose on, string limb)
        {
            foreach (var p in poses)
            {
                string name = p.ForElement?.Name ?? "";
                string own = limb ?? (Regex.IsMatch(name, "^(Leg|Paw|Talon|Claw)") ? name : null);
                bool solid = IsSolid(p.ForElement);
                if (solid) parts.Add(new Part { Name = name, Pose = p, On = on, Parent = parent, Limb = own });
                if (p.ChildElementPoses != null) Collect(p.ChildElementPoses, p, solid ? p : on, own);
            }
        }

        /// <summary>A joint without faces or without size is not seen.</summary>
        static bool IsSolid(ShapeElement e) =>
            e?.From != null && e.To != null &&
            e.From.Zip(e.To).Any(s => Math.Abs(s.First - s.Second) > 0.01) &&
            (e.FacesResolved == null || e.FacesResolved.Any(f => f != null));

        /// <summary>A point of a part, given from 0 to 1 along its three edges.</summary>
        static Vec3d Point(float[] matrix, ShapeElement e, double i, double j, double k)
        {
            var v = Mat4f.MulWithVec4(matrix, new[]
            {
                (float)(i * (e.To[0] - e.From[0]) / 16), (float)(j * (e.To[1] - e.From[1]) / 16), (float)(k * (e.To[2] - e.From[2]) / 16), 1f
            });
            return new Vec3d(v[0], v[1], v[2]);
        }

        static Vec3d[] Corners(Part p) =>
            Enumerable.Range(0, 8).Select(i => Point(p.Pose.AnimModelMatrix, p.Pose.ForElement, i & 1, i >> 1 & 1, i >> 2)).ToArray();

        static double Drifts(Part p)
        {
            if (p.Parent == null || p.Pose.ForElement.RotationOrigin is not { } o) return 0;
            var from = p.Pose.ForElement.From;
            var held = Mat4f.MulWithVec4(p.Parent.AnimModelMatrix, new[] { (float)o[0] / 16, (float)o[1] / 16, (float)o[2] / 16, 1f });
            var own = Mat4f.MulWithVec4(p.Pose.AnimModelMatrix, new[] { (float)(o[0] - from[0]) / 16, (float)(o[1] - from[1]) / 16, (float)(o[2] - from[2]) / 16, 1f });
            double x = own[0] - held[0], y = own[1] - held[1], z = own[2] - held[2], asked = new Vec3d(p.Pose.translateX, p.Pose.translateY, p.Pose.translateZ).Length();
            return Math.Max(0, Math.Sqrt(x * x + y * y + z * z) - asked);
        }

        /// <summary>Shortest way from a part to the part it hangs on. 0 while they touch.</summary>
        static double Gap(Part p)
        {
            var inverse = Mat4f.Create();
            if (p.On == null || Mat4f.Invert(inverse, p.On.AnimModelMatrix) == null) return 0;
            var m = Mat4f.Create();
            Mat4f.Mul(m, inverse, p.Pose.AnimModelMatrix);
            var other = p.On.ForElement;
            double Outside(double q, int axis) => Math.Max(0, Math.Max(-q, q - (other.To[axis] - other.From[axis]) / 16));

            const int steps = 8;
            double best = double.MaxValue;
            for (int i = 0; i <= steps; i++)
                for (int j = 0; j <= steps; j++)
                    for (int k = 0; k <= steps; k++)
                    {
                        var v = Point(m, p.Pose.ForElement, (double)i / steps, (double)j / steps, (double)k / steps);
                        double x = Outside(v.X, 0), y = Outside(v.Y, 1), z = Outside(v.Z, 2);
                        best = Math.Min(best, x * x + y * y + z * z);
                    }
            return Math.Sqrt(best);
        }

        /// <summary>Call after each frame. The gaps cost most and change slowly, so they may be left out of some frames.</summary>
        public void Look(double speed, bool gaps)
        {
            watched += Dt;
            Trunk = 9;
            var lowest = new Dictionary<string, (double Y, Part Part)>();
            foreach (var p in parts)
            {
                var corners = Corners(p);
                double y = corners.Min(c => c.Y);
                if (p.Rests && !Regex.IsMatch(p.Name, Limbs)) Trunk = Math.Min(Trunk, y);
                if (Regex.IsMatch(p.Name, "^(Snout(Armor)?|Muzzle|Nose(Pad|Tip)?|Head)$")) Mouth = Math.Min(Mouth, y);
                if (p.Name == "Body") Highest = Math.Max(Highest, corners.Average(c => c.Y));
                if (p.Rests && y < Lowest) { Lowest = y; LowestPart = p.Name; }
                if (Drifts(p) is var d && d > Drift.GetValueOrDefault(p.Name)) Drift[p.Name] = d;
                if (p.Limb != null && (!lowest.TryGetValue(p.Limb, out var had) || y < had.Y - (Regex.IsMatch(had.Part.Name, "Foot|Paw|Claw") ? 0.001 : 0))) lowest[p.Limb] = (y, p); // of two as low, the foot
                if (gaps && Gap(p) is var g && g > Gaps.GetValueOrDefault(p.Name)) Gaps[p.Name] = g;
            }
            foreach (var (limb, foot) in lowest)
            {
                if (!feet.TryGetValue(limb, out var f)) feet[limb] = f = new Foot();
                f.Low = Math.Min(f.Low, foot.Y);
                f.High = Math.Max(f.High, foot.Y);
                if (foot.Y < Touching)
                {
                    f.Down += Dt;
                }
                // over the ground: what the foot moves in the model, less what the body moves the other way
                if (f.Sole == null && foot.Y < Standing) { f.Sole = foot.Part; f.At = null; f.Last = f.Since = 0; }
                if (f.Sole != null && Corners(f.Sole).Min(c => c.Y) is var low && low < Standing)
                {
                    var at = Point(f.Sole.Pose.AnimModelMatrix, f.Sole.Pose.ForElement, 0.5, 0, 0.5);
                    if (f.At != null)
                    {
                        // the first and the last frame belong to the landing and the lifting
                        if (++f.Since > 2) { f.Held += Dt; f.Slip += f.Last; }
                        f.Last = Math.Sqrt((at.X - f.At.X - speed * Dt) * (at.X - f.At.X - speed * Dt) + (at.Z - f.At.Z) * (at.Z - f.At.Z));
                    }
                    f.At = at;
                }
                else f.Sole = null;
            }
        }

        /// <summary>The gaps of the resting model. Some parts are made not to touch: ice on the edge of a wing, a glow.</summary>
        public static Dictionary<string, double> AtRest(Stage stage)
        {
            stage.Animator.OnFrame(new Dictionary<string, AnimationMetaData>(), Dt);
            var b = new Body(stage);
            b.Look(0, true);
            return b.Gaps;
        }

        /// <summary>The speeds of the creature's own AI tasks, in blocks per second.</summary>
        public static double Pace(string root, string species, string clip) =>
            JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", species + ".json"))).SelectTokens("$.server.behaviors[?(@.code=='taskai')].aitasks[*]")
                .Where(t => (string)t["animation"] == clip && (clip != "walk" || (string)t["code"] == "wander"))
                .Select(t => (double?)t["movespeed"] ?? 0).DefaultIfEmpty(0).Max() * 60 * 2.2;

        public static readonly string[] Clips = { "idle", "walk", "run", "sit", "eat", "hurt", "attack", "fly", "hover", "die" };

        /// <summary>One clip of one creature, watched for two and a half seconds once it has settled.</summary>
        public static Body Watch(string root, string species, string clip, int elder = 0) => Watch(root, species, clip, elder, 120);

        /// <summary>A creature at rest that dies: from the last moment it lives until it lies.</summary>
        public static (double Before, Body Fall) Falls(string root, string species, int elder)
        {
            var st = new Stage(root, species, true, elder);
            st.Play(st.Has("hover") ? "hover" : "idle");
            if (st.Has("hover")) st.Flight(0.4f, "hover");
            for (int i = 0; i < 90; i++) st.Frame(Dt);
            var alive = new Body(st);
            for (int i = 0; i < 90; i++) { st.Frame(Dt); alive.Look(0, false); }
            st.Creature.Alive = false;
            st.Play("die");
            var fall = new Body(st);
            for (int i = 0; i < 90; i++) { st.Frame(Dt); fall.Look(0, false); }
            return (alive.Highest, fall);
        }

        static Body Watch(string root, string species, string clip, int elder, int settle)
        {
            var st = new Stage(root, species, true, elder);
            if (!st.Has(clip)) return null;
            bool flyer = st.Has("hover"), blow = clip is "hurt" or "attack";
            string rest = flyer ? "hover" : "idle";
            if (blow || clip == "die") { st.Play(rest); for (int i = 0; i < 90; i++) st.Frame(Dt); }

            if (clip == "fly") st.Speed = 5;
            else if (clip is "walk" or "run")
                st.Speed = Pace(root, species, clip);
            if (flyer) st.Flight(0.4f, clip == "fly" ? "cruise" : "hover");
            if (clip == "die") st.Creature.Alive = false;
            st.Play(clip is "hurt" or "eat" ? new[] { rest, clip } : new[] { clip });
            if (!blow) for (int i = 0; i < settle; i++) st.Frame(Dt);

            var body = new Body(st) { Speed = st.Speed };
            for (int i = 0; i < (blow ? 40 : clip == "eat" ? 300 : 150); i++) { st.Frame(Dt); body.Look(st.Speed, i % 3 == 0); }
            return body;
        }
    }
}
