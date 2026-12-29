using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Curves between the authored poses of a clip. The engine joins two key poses with a straight line, so a leg that
    /// swings from one end to the other turns round at full speed within one frame. This adds in-between poses on a
    /// curve through every authored pose, once per shape, before the engine resolves the clips. The shape files keep
    /// their few authored poses.
    /// </summary>
    public static class AetherClips
    {
        static readonly ConditionalWeakTable<Shape, object> done = new();

        public static void Smooth(Shape shape)
        {
            if (shape?.Animations == null || done.TryGetValue(shape, out _)) return;
            done.Add(shape, shape);
            foreach (var clip in shape.Animations) Smooth(clip);
            if (shape.Elements != null && shape.Animations.FirstOrDefault(a => a.Code == "die") is { KeyFrames: not null } die) LieDown(shape, die);
        }

        // ------------------------------------------------------------------------------------------------ falling and lying

        static readonly Regex limb = new("^(Leg|Paw|Talon|Wing|HindWing|Tail|Neck|Head|Whisker|Antenna|Ribbon|Seg|Ear|Fin_Seg|Elder.*Leg|AureElder.*Leg)");

        static double Volume(ShapeElement e) => e.From.Zip(e.To).Aggregate(1.0, (v, s) => v * Math.Max(0.4, Math.Abs(s.First - s.Second)));

        /// <summary>
        /// The body rests on the ground in every frame of the fall. The clip of the model says how the creature falls and
        /// lies (tools/lay_down.py); this takes up what is left between its poses, and what an elder has grown since.
        /// Crystals, ferns and spines may press into the ground.
        /// </summary>
        static void LieDown(Shape shape, Animation die)
        {
            var parts = new List<ShapeElement>();
            void Collect(ShapeElement[] among) { foreach (var e in among ?? Array.Empty<ShapeElement>()) { parts.Add(e); Collect(e.Children); } }
            Collect(shape.Elements);
            var body = parts.FirstOrDefault(e => e.Name == "Body");
            if (body == null) return;

            // The legs an elder has grown fall like the ones they were made from
            foreach (var e in parts)
            {
                var from = Regex.Match(e.Name ?? "", "^(?:Aure)?Elder[A-Za-z]*Leg[0-9]*([LR])(?:_(.+))?$");
                if (!from.Success) continue;
                string donor = from.Groups[2].Success ? from.Groups[2].Value : "LegF" + from.Groups[1].Value;
                foreach (var k in die.KeyFrames)
                    if (!k.Elements.ContainsKey(e.Name) && k.Elements.TryGetValue(donor, out var pose)) k.Elements[e.Name] = pose;
            }

            double heavy = 0.12 * parts.Max(Volume);
            var rests = parts.Where(e => Volume(e) >= heavy || limb.IsMatch(e.Name ?? "")).ToHashSet();
            var shown = new ElementPose();
            float[] use = Mat4f.Create(), above = null;
            foreach (var frame in die.KeyFrames.OrderBy(k => k.Frame).Skip(1))
            {
                if (!frame.Elements.TryGetValue("Body", out var asked) || asked.OffsetX == null || asked.RotationX == null) continue;
                double low = double.MaxValue;
                void Look(ShapeElement e, float[] m)
                {
                    shown.Clear();
                    if (frame.Elements.TryGetValue(e.Name ?? "", out var k))
                    {
                        shown.degX = (float)(k.RotationX ?? 0); shown.degY = (float)(k.RotationY ?? 0); shown.degZ = (float)(k.RotationZ ?? 0);
                        shown.translateX = (float)(k.OffsetX ?? 0) / 16; shown.translateY = (float)(k.OffsetY ?? 0) / 16; shown.translateZ = (float)(k.OffsetZ ?? 0) / 16;
                    }
                    var own = Mat4f.Create();
                    Mat4f.Identity(use);
                    Mat4f.Mul(own, m, e.GetLocalTransformMatrix(0, use, shown));
                    if (ReferenceEquals(e, body)) above = own;
                    if (rests.Contains(e))
                    {
                        double x = (e.To[0] - e.From[0]) / 16, y = (e.To[1] - e.From[1]) / 16, z = (e.To[2] - e.From[2]) / 16;
                        low = Math.Min(low, own[13] + Math.Min(0, own[1] * x) + Math.Min(0, own[5] * y) + Math.Min(0, own[9] * z));
                    }
                    foreach (var c in e.Children ?? Array.Empty<ShapeElement>()) Look(c, own);
                }
                foreach (var e in shape.Elements) Look(e, Mat4f.Create());
                if (low == double.MaxValue || above == null) continue;
                // A shift of the body turns with the body: straight up is the second row of its matrix
                double up = -low * 16, size = above[1] * above[1] + above[5] * above[5] + above[9] * above[9];
                asked.OffsetX += up * above[1] / size; asked.OffsetY += up * above[5] / size; asked.OffsetZ += up * above[9] / size;
            }
        }

        /// <summary>
        /// The engine lets all creatures of a species share one set of poses and fills it for each of them in turn. The rig
        /// reads the pose of its own creature one frame later, so every creature gets a set of its own.
        /// </summary>
        public static void OwnPoses(Entity creature, Shape shape)
        {
            if (creature.AnimManager?.Animator is not ClientAnimator shared || shape?.JointsById == null) return;
            var clips = shared.Animations.Select(a => a.Animation).ToArray();
            creature.AnimManager.Animator = ClientAnimator.CreateForEntity(creature, clips, shared.RootElements, shape.JointsById);
            // A clip that goes on in a new shape is worked out now and not when it is drawn: the rig looks at it before that
            foreach (var clip in clips)
                if (clip.PrevNextKeyFrameByFrame == null && clip.KeyFrames.Length > 0 && creature.AnimManager.ActiveAnimationsByAnimCode.ContainsKey(clip.Code))
                    clip.GenerateAllFrames(shared.RootElements, shape.JointsById);
        }

        static void Smooth(Animation clip)
        {
            var poses = clip?.KeyFrames;
            if (poses == null || poses.Length < 2 || poses.Any(p => p?.Elements == null)) return;
            poses = poses.OrderBy(p => p.Frame).ToArray();
            int length = clip.QuantityFrames, step = length <= 24 ? 1 : (int)Math.Round(length / 16.0);
            bool loops = clip.OnAnimationEnd == EnumEntityAnimationEndHandling.Repeat;
            int last = loops ? length - 1 : poses[^1].Frame;

            var frames = new SortedDictionary<int, AnimationKeyFrame>();
            foreach (var p in poses) frames[p.Frame] = p;
            for (int f = poses[0].Frame; f <= last; f += step)
                if (!frames.ContainsKey(f)) frames[f] = new AnimationKeyFrame { Frame = f, Elements = new Dictionary<string, AnimationKeyFrameElement>() };

            foreach (var bone in poses.SelectMany(p => p.Elements.Keys).Distinct().ToArray())
            {
                if (!loops)
                {
                    // A clip that runs once starts from rest, and ends at rest unless it holds its last pose
                    Rest(poses[0], bone);
                    if (clip.OnAnimationEnd != EnumEntityAnimationEndHandling.Hold) Rest(poses[^1], bone);
                }
                var keys = poses.Where(p => p.Elements.ContainsKey(bone)).Select(p => (p.Frame, Pose: p.Elements[bone])).ToArray();
                if (keys.Length < 2 || keys.Any(k => k.Pose.RotShortestDistanceX || k.Pose.RotShortestDistanceY || k.Pose.RotShortestDistanceZ)) continue;
                for (int group = 0; group < 3; group++)
                {
                    int g = group;
                    var set = keys.Where(k => Read(k.Pose, g, 0).HasValue && Read(k.Pose, g, 1).HasValue && Read(k.Pose, g, 2).HasValue).ToArray();
                    if (set.Length < 2) continue;
                    var at = set.Select(k => (double)k.Frame).ToArray();
                    var values = Enumerable.Range(0, 3).Select(axis => set.Select(k => Read(k.Pose, g, axis).Value).ToArray()).ToArray();
                    if (values.All(v => v.All(x => Math.Abs(x - v[0]) < 1e-6))) continue;
                    foreach (var (f, frame) in frames)
                    {
                        if (set.Any(k => k.Frame == f)) continue;
                        if (!frame.Elements.TryGetValue(bone, out var e)) frame.Elements[bone] = e = new AnimationKeyFrameElement();
                        for (int axis = 0; axis < 3; axis++) Write(e, g, axis, Curve(at, values[axis], f, length, loops));
                    }
                }
            }
            // After its last pose the engine turns back towards the first one, so a clip that holds its end needs a pose on its last frame
            if (!loops && poses[^1].Frame < length - 1)
            {
                var end = new AnimationKeyFrame { Frame = length - 1, Elements = new Dictionary<string, AnimationKeyFrameElement>() };
                foreach (var (bone, pose) in poses[^1].Elements)
                {
                    var e = end.Elements[bone] = new AnimationKeyFrameElement();
                    for (int g = 0; g < 3; g++) for (int axis = 0; axis < 3; axis++) if (Read(pose, g, axis) is double v) Write(e, g, axis, v);
                }
                frames[length - 1] = end;
            }
            clip.KeyFrames = frames.Values.Where(k => k.Elements.Count > 0).ToArray();
            clip.PrevNextKeyFrameByFrame = null;
        }

        static void Rest(AnimationKeyFrame pose, string bone)
        {
            if (!pose.Elements.ContainsKey(bone))
                pose.Elements[bone] = new AnimationKeyFrameElement { OffsetX = 0, OffsetY = 0, OffsetZ = 0, RotationX = 0, RotationY = 0, RotationZ = 0 };
        }

        /// <summary>A cubic through every pose. In a loop the slope runs on past the seam; a clip that ends starts and stops at rest.</summary>
        static double Curve(double[] at, double[] v, double f, int length, bool loops)
        {
            int n = at.Length;
            if (!loops && (f <= at[0] || f >= at[n - 1])) return f <= at[0] ? v[0] : v[n - 1];
            int i = n - 1;
            for (int k = 0; k < n - 1; k++) if (f >= at[k] && f < at[k + 1]) { i = k; break; }

            double T(int k) => at[((k % n) + n) % n] + Math.Floor(k / (double)n) * length;
            double V(int k) => v[((k % n) + n) % n];
            double Slope(int k) => !loops && (k <= 0 || k >= n - 1) ? 0 : (V(k + 1) - V(k - 1)) / (T(k + 1) - T(k - 1));

            double t0 = T(i), t1 = T(i + 1), h = t1 - t0, x = f < t0 ? f + length : f, u = (x - t0) / h;
            double u2 = u * u, u3 = u2 * u;
            return (2 * u3 - 3 * u2 + 1) * V(i) + (u3 - 2 * u2 + u) * h * Slope(i) + (3 * u2 - 2 * u3) * V(i + 1) + (u3 - u2) * h * Slope(i + 1);
        }

        static double? Read(AnimationKeyFrameElement e, int group, int axis) => (group * 3 + axis) switch
        {
            0 => e.OffsetX, 1 => e.OffsetY, 2 => e.OffsetZ,
            3 => e.RotationX, 4 => e.RotationY, 5 => e.RotationZ,
            6 => e.StretchX, 7 => e.StretchY, _ => e.StretchZ
        };

        static void Write(AnimationKeyFrameElement e, int group, int axis, double value)
        {
            switch (group * 3 + axis)
            {
                case 0: e.OffsetX = value; break;
                case 1: e.OffsetY = value; break;
                case 2: e.OffsetZ = value; break;
                case 3: e.RotationX = value; break;
                case 4: e.RotationY = value; break;
                case 5: e.RotationZ = value; break;
                case 6: e.StretchX = value; break;
                case 7: e.StretchY = value; break;
                default: e.StretchZ = value; break;
            }
        }
    }

    /// <summary>
    /// What the clips will do in the frame about to be drawn. The rig runs just before the engine moves the clips, so the
    /// pose at hand is one frame old. Whatever is scaled from that pose jerks when a slow frame is followed by a quick
    /// one. These are the engine's own sums (RunningAnimation.Progress, ElementPose.Add), done a moment earlier.
    /// </summary>
    public sealed class ComingPose
    {
        struct Part
        {
            public List<ElementPose> From, To;
            public float Between, Easing;
            public AnimationMetaData Meta;
        }

        Part[] parts = new Part[4];
        int count;
        float sum;

        public static int[] PathTo(ElementPose pose, List<ElementPose> among)
        {
            for (int i = 0; among != null && i < among.Count; i++)
            {
                if (ReferenceEquals(among[i], pose)) return new[] { i };
                if (PathTo(pose, among[i].ChildElementPoses) is { } rest) return new[] { i }.Concat(rest).ToArray();
            }
            return null;
        }

        /// <summary>Call this once the settings of the clips are final, before the engine's animator runs.</summary>
        public void Look(IAnimator animator, Dictionary<string, AnimationMetaData> active, float dt)
        {
            count = 0;
            sum = 0f;
            foreach (var clip in animator.Animations)
            {
                bool wanted = active.TryGetValue(clip.Animation.Code, out var asked), starts = wanted && !clip.Active;
                var meta = starts ? asked : clip.meta;
                if (meta == null || !starts && !clip.Running || clip.Animation.PrevNextKeyFrameByFrame == null) continue;

                int frames = clip.Animation.QuantityFrames;
                float step = dt * meta.GetCurrentAnimationSpeed(1f), easing = clip.EasingFactor;
                easing = GameMath.Clamp(wanted ? easing + (1f - easing) * step * meta.EaseInSpeed : easing - easing * step * meta.EaseOutSpeed, 0f, 1f);
                float at = (starts ? meta.StartFrameOnce : clip.CurrentFrame) + 30f * step * (clip.Animation.EaseAnimationSpeed ? easing : 1f);
                at = clip.Animation.OnAnimationEnd == EnumEntityAnimationEndHandling.Repeat ? at % frames : Math.Min(at, frames - 1);

                var pair = clip.Animation.PrevNextKeyFrameByFrame[(int)at % frames];
                int from = pair[0].FrameNumber, to = pair[1].FrameNumber;
                float length = to > from ? to - from : frames - from + to, past = at >= from ? at - from : frames - from + at;
                if (count == parts.Length) Array.Resize(ref parts, count * 2);
                parts[count++] = new Part { From = pair[0].RootElementTransforms, To = pair[1].RootElementTransforms, Between = past / length, Easing = easing, Meta = meta };
                if (meta.BlendMode != EnumAnimationBlendMode.Add) sum += meta.Weight * easing;
            }
        }

        float Share(in Part part) => part.Meta.BlendMode == EnumAnimationBlendMode.Add || sum == 0f ? part.Easing
            : Math.Min(1f, part.Easing / Math.Max(part.Meta.WeightCapFactor, sum / part.Meta.Weight));

        /// <summary>How much of the pose comes from this clip, 0 to 1.</summary>
        public float ShareOf(string code)
        {
            float share = 0f;
            for (int i = 0; i < count; i++) if (parts[i].Meta.Code == code) share += Share(parts[i]);
            return share;
        }

        public float DegX(ProceduralBone bone)
        {
            if (bone.Path == null) return bone.Pose.degX;
            Read(bone.Pose, bone.Path, scratch);
            return scratch.degX;
        }

        readonly ElementPose scratch = new();

        /// <summary>The whole pose of one part: what the clips will make of it, and what the rig has added to it.</summary>
        public void Read(ElementPose pose, int[] path, ElementPose into)
        {
            into.Clear();
            into.degOffX = pose.degOffX; into.degOffY = pose.degOffY; into.degOffZ = pose.degOffZ;
            for (int i = 0; i < count; i++)
            {
                List<ElementPose> from = parts[i].From, to = parts[i].To;
                int last = path.Length - 1;
                for (int k = 0; k < last; k++) { from = from[path[k]].ChildElementPoses; to = to[path[k]].ChildElementPoses; }
                into.Add(from[path[last]], to[path[last]], parts[i].Between, Share(parts[i]));
            }
        }
    }
}
