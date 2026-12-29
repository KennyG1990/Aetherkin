using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// The legs of a land creature. A foot stays where it was put down until its turn comes, then swings forward to where the
    /// body will be and lands on whatever ground is there. Hip, knee and ankle are worked out from that. The clips move the
    /// body only. Stride length and the time on the ground follow from speed, gravity and the length of the leg, as measured
    /// on running animals (Alexander and Jayes 1983), and so does the change from walk to trot to gallop.
    ///
    /// Runs on the client, for creatures that are drawn, after the rig has posed the body and before the engine draws it.
    /// </summary>
    public sealed class AetherGait
    {
        const double Rad = Math.PI / 180.0;

        /// <summary>How far a leg opens without effort, as a share of its length.</summary>
        const double Straight = 0.95;

        /// <summary>How far it closes.</summary>
        const double Folded = 0.4;

        struct V
        {
            public double X, Y, Z;
            public V(double x, double y, double z) { X = x; Y = y; Z = z; }
            public static V operator +(V a, V b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
            public static V operator -(V a, V b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
            public static V operator *(V a, double k) => new(a.X * k, a.Y * k, a.Z * k);
            public double Flat => Math.Sqrt(X * X + Z * Z);
        }

        /// <summary>What a leg hangs on, from the root of the model down.</summary>
        sealed class Trunk
        {
            public ElementPose[] Poses;
            public int[][] Paths;
            public readonly float[] ToWorld = Mat4f.Create(), ToTrunk = Mat4f.Create();
        }

        sealed class Leg
        {
            public ProceduralBone Upper, Lower, Foot;
            public int[] LowerPath, FootPath;
            public Trunk On;
            public V Hip, Thigh, Shin;  // in blocks at scale 1, each in the frame of the part before it
            public V Neutral;           // the ankle of the model at rest; Y is its height over the sole
            public double Under;        // and where it is right under the hip, along the body
            public double Toes;         // from the ankle to the tip of the foot
            public bool Front, Left, Middle;
            public HashSet<string> OwnClips; // clips that move this leg themselves
            public double Walk, Trot, Gallop; // when it lands, as a share of the stride

            public bool Swings, Ready;
            public double Share, Pace, Lands; // Lands: the stride in which it comes down again
            public V From, To, Now;     // of the sole; From and To in the world, Now relative to the creature
            public V Shown;             // where it was drawn last
            public V HipAt;             // relative to the creature
            public V Slip;              // what is left of a change from one way of moving to another
            public double Yaw, FromYaw, Stretched, Toe;
        }

        /// <summary>A link of a tail with what it carries. It bends up before it would go into the ground.</summary>
        sealed class Link
        {
            public ProceduralBone Bone;
            public int[] Path;
            public Trunk On;            // of the first link only
            public V Low, High;         // the corners of the box around it, in its own frame
            public Link[] Next;
            public readonly float[] ToWorld = Mat4f.Create();
            public double Floor;        // under it, relative to the creature
            public float Asked, Given;  // the angle the rig wanted, and the one it got
        }

        enum Mode { Ground, Air, Water }

        readonly EntityAgent entity;
        readonly List<Leg> legs = new();
        readonly List<Trunk> trunks = new();
        readonly List<Link> tails = new();
        readonly ElementPose read = new();
        readonly float[] model = Mat4f.Create(), local = Mat4f.Create(), upper = Mat4f.Create(), lower = Mat4f.Create();
        readonly double legLength;
        readonly BlockPos at = new(0);
        double size = 1, line, rises; // the line of the ground under the body: its height over the position, and how fast it rises forward
        Mode mode = Mode.Ground;
        double clock, swim, airTime, stillTime, settled, hipHeight, lastX, lastY, lastZ, velX, velZ;
        bool started;

        public int Legs => legs.Count;

        /// <summary>The middle between the front and the hind feet, along the model, in blocks at scale 1.</summary>
        public double Middle { get; }

        /// <param name="bind">Gives the rig's bone of a pose, so that the rig goes on from where the leg is when it takes over.</param>
        public AetherGait(EntityAgent entity, AnimatorBase animator, System.Func<ElementPose, ProceduralBone> bind, AetherGait previous)
        {
            this.entity = entity;
            Find(animator.RootPoses, new List<ElementPose>(), animator, bind);
            if (legs.Count == 0) return;
            legLength = legs.Average(l => Length(l.Thigh) + Length(l.Shin));

            double middle = legs.Average(l => l.Neutral.Z), first = legs.Min(l => l.Neutral.X), last = legs.Max(l => l.Neutral.X);
            foreach (var leg in legs)
            {
                leg.Left = leg.Neutral.Z > middle;
                double along = last > first ? (leg.Neutral.X - first) / (last - first) : 0;
                leg.Front = along < 0.5;
                leg.Middle = along > 0.2 && along < 0.8;
            }
            Middle = (first + last) / 2;
            bool four = legs.All(l => !l.Middle);
            foreach (var leg in legs)
            {
                if (four)
                {
                    leg.Walk = leg.Front ? leg.Left ? 0.25 : 0.75 : leg.Left ? 0 : 0.5;
                    leg.Trot = leg.Front ? leg.Left ? 0.5 : 1.0 : leg.Left ? 0 : 0.5;
                    leg.Gallop = leg.Front ? leg.Left ? 0.45 : 0.65 : leg.Left ? 0 : 0.2;
                }
                // Six legs: three stand while three swing
                else leg.Walk = leg.Trot = leg.Gallop = leg.Left ^ leg.Middle ? 0 : 0.5;
            }
            if (previous != null) ContinueFrom(previous);
        }

        void ContinueFrom(AetherGait old)
        {
            mode = old.mode; clock = old.clock; swim = old.swim; airTime = old.airTime; stillTime = old.stillTime; settled = old.settled; hipHeight = old.hipHeight;
            lastX = old.lastX; lastY = old.lastY; lastZ = old.lastZ; velX = old.velX; velZ = old.velZ;
            foreach (var leg in legs)
            {
                var was = old.legs.FirstOrDefault(l => l.Upper.Name == leg.Upper.Name);
                if (was == null) { started = false; return; }
                leg.Swings = was.Swings; leg.Ready = was.Ready; leg.Share = was.Share; leg.Pace = was.Pace; leg.Lands = was.Lands;
                leg.From = was.From; leg.To = was.To; leg.Now = was.Now; leg.Slip = was.Slip; leg.Shown = was.Shown;
                leg.Yaw = was.Yaw; leg.FromYaw = was.FromYaw; leg.Toe = was.Toe;
            }
            started = old.started && legs.Count > 0;
        }

        static double Length(V v) => Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);

        static V At(double[] p) => p == null ? default : new V(p[0] / 16, p[1] / 16, p[2] / 16);

        void Find(List<ElementPose> poses, List<ElementPose> above, AnimatorBase animator, System.Func<ElementPose, ProceduralBone> bind)
        {
            foreach (var pose in poses)
            {
                var e = pose?.ForElement;
                if (e?.Name == null) continue;
                bool leg = e.Name.StartsWith("Leg", StringComparison.Ordinal) || e.Name.StartsWith("ElderMidLeg", StringComparison.Ordinal);
                var shin = leg ? pose.ChildElementPoses.FirstOrDefault(p => p.ForElement.Name.EndsWith("_Lower", StringComparison.Ordinal)) : null;
                var foot = shin?.ChildElementPoses.FirstOrDefault(p => p.ForElement.Name.EndsWith("_Foot", StringComparison.Ordinal) || p.ForElement.Name.Contains("Paw"));
                if (foot != null)
                {
                    var trunk = TrunkOf(above, animator);
                    ShapeElement thigh = pose.ForElement, calf = shin.ForElement, sole = foot.ForElement;
                    float[] rest = Mat4f.Create();
                    foreach (var p in above) Into(rest, p.ForElement);
                    double under = Times(rest, At(thigh.RotationOrigin)).X;
                    foreach (var part in new[] { thigh, calf, sole }) Into(rest, part);
                    var ankle = Mat4f.MulWithVec4(rest, new[] { (float)((sole.RotationOrigin[0] - sole.From[0]) / 16), (float)((sole.RotationOrigin[1] - sole.From[1]) / 16), (float)((sole.RotationOrigin[2] - sole.From[2]) / 16), 1f });
                    legs.Add(new Leg
                    {
                        Upper = bind(pose), Lower = bind(shin), Foot = bind(foot), On = trunk,
                        LowerPath = ComingPose.PathTo(shin, animator.RootPoses), FootPath = ComingPose.PathTo(foot, animator.RootPoses),
                        Hip = At(thigh.RotationOrigin),
                        Thigh = At(calf.RotationOrigin) + At(thigh.From) - At(thigh.RotationOrigin),
                        Shin = At(sole.RotationOrigin) + At(calf.From) - At(calf.RotationOrigin),
                        // over the ground when the sole is level, as it is in every step
                        Neutral = new V(ankle[0], (sole.RotationOrigin[1] - sole.From[1]) / 16 - Extent(sole, Mat4f.Create(), 1), ankle[2]),
                        Under = under,
                        Toes = Math.Max(0, ankle[0] - Extent(sole, rest, 0)),
                        OwnClips = animator.Animations.Select(a => a.Animation).Where(a => Moves(a, e.Name)).Select(a => a.Code).ToHashSet()
                    });
                    continue;
                }
                if (e.Name.StartsWith("Tail", StringComparison.Ordinal))
                {
                    var tail = LinkOf(pose, animator, bind);
                    tail.On = TrunkOf(above, animator);
                    tails.Add(tail);
                    continue;
                }
                if (pose.ChildElementPoses == null) continue;
                above.Add(pose);
                Find(pose.ChildElementPoses, above, animator, bind);
                above.RemoveAt(above.Count - 1);
            }
        }

        Trunk TrunkOf(List<ElementPose> above, AnimatorBase animator)
        {
            var trunk = trunks.FirstOrDefault(t => t.Poses.SequenceEqual(above));
            if (trunk == null) trunks.Add(trunk = new Trunk { Poses = above.ToArray(), Paths = above.Select(p => ComingPose.PathTo(p, animator.RootPoses)).ToArray() });
            return trunk;
        }

        static Link LinkOf(ElementPose pose, AnimatorBase animator, System.Func<ElementPose, ProceduralBone> bind)
        {
            // The engine draws a turn of its own only for a part that some clip names. The rest is carried by its link.
            bool Own(ElementPose p) => p.ForElement.Name.StartsWith("Tail", StringComparison.Ordinal) && animator.Animations.Any(a => Names(a.Animation, p.ForElement.Name));
            var links = pose.ChildElementPoses?.Where(Own).ToArray() ?? Array.Empty<ElementPose>();
            V low = new(double.MaxValue, double.MaxValue, double.MaxValue), high = new(double.MinValue, double.MinValue, double.MinValue);
            void Take(ShapeElement e, float[] m)
            {
                for (int i = 0; i < 8; i++)
                {
                    var c = Times(m, new V((i & 1) * (e.To[0] - e.From[0]) / 16, (i >> 1 & 1) * (e.To[1] - e.From[1]) / 16, (i >> 2) * (e.To[2] - e.From[2]) / 16));
                    low = new V(Math.Min(low.X, c.X), Math.Min(low.Y, c.Y), Math.Min(low.Z, c.Z)); high = new V(Math.Max(high.X, c.X), Math.Max(high.Y, c.Y), Math.Max(high.Z, c.Z));
                }
                foreach (var child in e.Children ?? Array.Empty<ShapeElement>())
                    if (!links.Any(l => ReferenceEquals(l.ForElement, child))) { var own = (float[])m.Clone(); Into(own, child); Take(child, own); }
            }
            Take(pose.ForElement, Mat4f.Create());
            return new Link { Bone = bind(pose), Path = ComingPose.PathTo(pose, animator.RootPoses), Low = low, High = high, Next = links.Select(l => LinkOf(l, animator, bind)).ToArray() };
        }

        static bool Names(Animation clip, string part) => clip?.KeyFrames != null && clip.KeyFrames.Any(k => k.Elements != null && k.Elements.ContainsKey(part));

        static bool Moves(Animation clip, string part) => clip?.KeyFrames != null && clip.Code != "die" && clip.KeyFrames.Any(k =>
            k.Elements != null && k.Elements.TryGetValue(part, out var e) && Math.Abs(e.RotationX ?? 0) + Math.Abs(e.RotationY ?? 0) + Math.Abs(e.RotationZ ?? 0) > 1);

        static void Into(float[] m, ShapeElement e, ElementPose pose = null, float[] use = null)
        {
            use ??= Mat4f.Create();
            Mat4f.Identity(use);
            Mat4f.Mul(m, m, e.GetLocalTransformMatrix(0, use, pose));
        }

        /// <summary>The least x (0) or y (1) of a part and all it carries.</summary>
        static float Extent(ShapeElement e, float[] m, int axis)
        {
            float least = float.MaxValue;
            for (int i = 0; i < 8; i++)
                least = Math.Min(least, Mat4f.MulWithVec4(m, new[] { (i & 1) == 0 ? 0 : (float)(e.To[0] - e.From[0]) / 16, (i & 2) == 0 ? 0 : (float)(e.To[1] - e.From[1]) / 16, (i & 4) == 0 ? 0 : (float)(e.To[2] - e.From[2]) / 16, 1f })[axis]);
            foreach (var c in e.Children ?? Array.Empty<ShapeElement>()) { var own = (float[])m.Clone(); Into(own, c); least = Math.Min(least, Extent(c, own, axis)); }
            return least;
        }

        // ------------------------------------------------------------------------------------------------------------ steps

        /// <param name="strides">Strides in a second at this speed.</param>
        /// <param name="turnRate">Degrees in a second.</param>
        /// <param name="stride">How far the walk or run clip is, 0 to 1, or below 0 when neither plays.</param>
        public void Step(float dt, float gap, ComingPose coming, double strides, double turnRate, float stride, System.Func<string, float> shareOf, double lift = 0, double grade = 0, bool carried = true)
        {
            if (legs.Count == 0) return;
            double scale = Math.Max(0.05, entity.Properties?.Client?.Size ?? 1f), long_ = legLength * scale;
            double x = entity.Pos.X, y = entity.Pos.Y, z = entity.Pos.Z, yaw = entity.Pos.Yaw;
            double dx = x - lastX, dz = z - lastZ;
            lastX = x; lastY = y; lastZ = z;
            var renderer = entity.Properties?.Client?.Renderer as EntityShapeRenderer;
            Place(scale, renderer, lift);
            foreach (var trunk in trunks)
            {
                Array.Copy(model, trunk.ToWorld, 16);
                for (int i = 0; i < trunk.Poses.Length; i++) { coming.Read(trunk.Poses[i], trunk.Paths[i], read); Into(trunk.ToWorld, trunk.Poses[i].ForElement, read, local); }
                Mat4f.Invert(trunk.ToTrunk, trunk.ToWorld);
            }
            size = scale;
            line = lift; rises = grade;
            foreach (var leg in legs) leg.HipAt = Times(leg.On.ToWorld, leg.Hip);

            // Not drawn for a while, or moved from one place to another at once: it stands as if it had always been there
            if (!started || gap > 0.3f || dx * dx + dz * dz > 4 + long_ * long_)
            {
                started = true; velX = velZ = 0; mode = Mode.Ground; clock = 0; stillTime = 1; hipHeight = 0;
                foreach (var leg in legs) { leg.Swings = false; leg.Ready = true; leg.Slip = default; leg.Stretched = leg.Toe = 0; Plant(leg, Stand(leg, scale, yaw) + new V(x, y, z), yaw); }
            }
            else
            {
                double take = 1 - Math.Exp(-dt * 14);
                velX += (dx / dt - velX) * take; velZ += (dz / dt - velZ) * take;
            }

            double speed = Math.Sqrt(velX * velX + velZ * velZ), froude = speed * speed / (AetherAtmosphere.Gravity * long_);
            double run = Smooth((froude - 0.5) / 3.0);
            airTime = entity.OnGround || carried || entity.Swimming ? 0 : airTime + dt;
            var next = entity.Swimming ? Mode.Water : airTime > 0.12 ? Mode.Air : Mode.Ground;
            bool changed = next != mode;
            if (changed && next == Mode.Ground)
                foreach (var leg in legs) { leg.Swings = false; leg.Ready = true; Plant(leg, leg.Now + new V(x, y, z), yaw); }
            mode = next;

            // In time with the clip, so that the body rises and falls with the steps
            clock += strides * dt;
            if (stride >= 0) clock += Math.IEEERemainder(stride - clock, 1) * Math.Min(1, dt * 2.5);

            if (mode == Mode.Ground) OnGround(dt, scale, long_, x, y, z, yaw, turnRate * Rad, speed, strides, froude, run);
            else if (mode == Mode.Water) InWater(dt, scale, long_, yaw, speed);
            else InAir(scale, long_, yaw);

            double hips = 0;
            foreach (var leg in legs)
            {
                if (changed) leg.Slip = leg.Shown - leg.Now;
                leg.Slip *= Math.Exp(-dt / 0.07);
                var shown = leg.Now + leg.Slip;
                leg.Shown = shown;
                Pose(leg, shown, scale, yaw, coming, shareOf, dt);
                hips += (leg.HipAt.Y - leg.Neutral.Y * scale) / legs.Count;
            }
            hipHeight = hips;
            foreach (var tail in tails) KeepUp(tail, tail.On.ToWorld, coming, x, y, z, dt);
        }

        /// <summary>The creature dies: the rig takes over from here.</summary>
        public void LetGo() { foreach (var tail in tails) LetGo(tail); }

        static void LetGo(Link link)
        {
            var pose = link.Bone.Pose;
            link.Bone.Put(pose.degOffX, pose.degOffY, pose.degOffZ);
            foreach (var next in link.Next) LetGo(next);
        }

        void KeepUp(Link link, float[] above, ComingPose coming, double x, double y, double z, double dt)
        {
            var pose = link.Bone.Pose; var e = pose.ForElement;
            if (pose.degOffZ == link.Given) pose.degOffZ = link.Asked; // nobody has moved it since
            link.Asked = pose.degOffZ;
            coming.Read(pose, link.Path, read);
            Array.Copy(above, link.ToWorld, 16);
            Into(link.ToWorld, e, read, local);

            var joint = Times(above, At(e.RotationOrigin));
            var end = Times(link.ToWorld, new V(link.High.X, link.Low.Y, (link.Low.Z + link.High.Z) / 2));
            var blocks = entity.World?.BlockAccessor;
            double floor = blocks == null ? 0 : AetherGround.Foothold(blocks, x + end.X, y + line + rises * (end.X * Math.Sin(entity.Pos.Yaw) + end.Z * Math.Cos(entity.Pos.Yaw)) + 0.6, z + end.Z, 2, entity.Pos.Dimension, at) - y;
            if (double.IsNaN(floor)) floor = -2; // over an edge, or in a wall
            link.Floor += (floor - link.Floor) * (1 - Math.Exp(-dt * 8));
            double raise = 0;
            for (int i = 0; i < 4; i++)
            {
                var c = Times(link.ToWorld, new V((i & 1) == 0 ? link.Low.X : link.High.X, link.Low.Y, (i & 2) == 0 ? link.Low.Z : link.High.Z));
                // It meets the ground softly: from a hand's breadth above it bends up more and more
                double level = (c - joint).Flat, near = 0.05 * size + 0.08 * level, below = link.Floor + near - c.Y, lift = below > 2 * near ? below - near : below * below / (4 * near);
                if (below > 0 && level > 0.02) raise = Math.Max(raise, Math.Atan2(c.Y + lift - joint.Y, level) - Math.Atan2(c.Y - joint.Y, level));
            }
            if (raise > 0)
            {
                pose.degOffZ += (float)(Math.Min(raise, 45 * Rad) / Rad);
                read.degOffZ = pose.degOffZ;
                Array.Copy(above, link.ToWorld, 16);
                Into(link.ToWorld, e, read, local);
            }
            link.Given = pose.degOffZ;
            foreach (var next in link.Next) KeepUp(next, link.ToWorld, coming, x, y, z, dt);
        }

        static double Smooth(double s) { s = Math.Clamp(s, 0, 1); return s * s * (3 - 2 * s); }

        /// <summary>From the model to the world around the creature, as EntityShapeRenderer.loadModelMatrix does it.</summary>
        void Place(double scale, EntityShapeRenderer renderer, double lift)
        {
            var shape = entity.Properties?.Client?.Shape;
            float half = (entity.SelectionBox?.Y2 ?? 0f) / 2f;
            Mat4f.Identity(model);
            Mat4f.Translate(model, model, 0f, half + (float)lift, 0f);
            Mat4f.RotateX(model, model, entity.Pos.Pitch + (shape?.rotateX ?? 0f) * GameMath.DEG2RAD);
            Mat4f.RotateY(model, model, entity.Pos.Yaw + ((shape?.rotateY ?? 0f) + 90f) * GameMath.DEG2RAD);
            Mat4f.RotateZ(model, model, entity.Pos.Roll + (float)(renderer?.stepPitch ?? 0) + (shape?.rotateZ ?? 0f) * GameMath.DEG2RAD);
            if (renderer is { shouldSwivelFromMotion: true }) Mat4f.RotateX(model, model, renderer.nowSwivelRad);
            Mat4f.Translate(model, model, 0f, -half, 0f);
            Mat4f.Scale(model, model, (float)scale, (float)scale, (float)scale);
            Mat4f.Translate(model, model, -0.5f, 0f, -0.5f);
        }

        /// <summary>Where a foot stands when the creature stands at ease, relative to the creature.</summary>
        /// <param name="under">1 to put it right under the hip: from there it reaches as far forward as back.</param>
        V Stand(Leg leg, double scale, double yaw, double under = 0)
        {
            double turn = yaw + ((entity.Properties?.Client?.Shape?.rotateY ?? 0f) + 90) * Rad, c = Math.Cos(turn), s = Math.Sin(turn);
            double px = (GameMath.Lerp(leg.Neutral.X, leg.Under, under) - 0.5) * scale, pz = (leg.Neutral.Z - 0.5) * scale;
            return new V(c * px + s * pz, 0, -s * px + c * pz);
        }

        void Plant(Leg leg, V at, double yaw)
        {
            double found = Found(leg, at.X, at.Z);
            at.Y = double.IsNaN(found) ? entity.Pos.Y : found;
            leg.From = leg.To = at;
            leg.Yaw = leg.FromYaw = yaw;
            leg.Swings = false;
            leg.Share = 0;
        }

        /// <summary>The ground under a foot, or NaN when the leg does not reach it: over an edge, or in front of a step too high for it.</summary>
        double Found(Leg leg, double x, double z)
        {
            double long_ = (Reach(leg.Thigh) + Reach(leg.Shin)) * size, sole = entity.Pos.Y + leg.HipAt.Y - leg.Neutral.Y * size;
            var blocks = entity.World?.BlockAccessor;
            double top = blocks == null ? entity.Pos.Y : AetherGround.Foothold(blocks, x, entity.Pos.Y + 1.6, z, 4, entity.Pos.Dimension, at);
            return sole - top > 0.3 * long_ && sole - top < 1.1 * long_ ? top : double.NaN;
        }

        /// <summary>Where the foot can stand, from the place wanted back to right under the hip. If there is nothing, it hangs.</summary>
        V Foothold(Leg leg, V wanted, V under)
        {
            for (double back = 0; back < 1.01; back += 0.25)
            {
                var place = wanted + (under - wanted) * back;
                place.Y = Found(leg, place.X, place.Z);
                if (!double.IsNaN(place.Y)) return place;
            }
            // Over a step it is drawn up, over a gap it hangs down
            double long_ = (Reach(leg.Thigh) + Reach(leg.Shin)) * size, hip = entity.Pos.Y + leg.HipAt.Y - leg.Neutral.Y * size;
            var blocks = entity.World?.BlockAccessor;
            double top = blocks == null ? double.NaN : AetherGround.Foothold(blocks, wanted.X, entity.Pos.Y + 1.6, wanted.Z, 4, entity.Pos.Dimension, at);
            wanted.Y = top > hip - 0.86 * long_ ? Math.Min(top, hip - (Folded + 0.05) * long_) : hip - 0.86 * long_;
            return wanted;
        }

        void OnGround(double dt, double scale, double long_, double x, double y, double z, double yaw, double turn, double speed, double strides, double froude, double run)
        {
            bool walks = speed > (stillTime > 0 ? 0.14 : 0.08);
            stillTime = walks ? 0 : stillTime + dt;
            settled += ((walks ? 0 : 1) - settled) * (1 - Math.Exp(-dt * 10));
            var here = new V(x, y, z);

            // How long a foot is on the ground: what animals do at this speed, and no longer than the leg can reach back
            double hip = Math.Min(hipHeight, long_ * Straight), reach = Math.Sqrt(Math.Max(0.04 * long_ * long_, long_ * long_ * 0.93 - hip * hip));
            double duty = Math.Clamp(0.52 * Math.Pow(Math.Max(froude, 0.002), -0.14), 0.25, 0.78);
            if (walks) duty = Math.Clamp(Math.Min(duty, 2 * reach * strides / speed), 0.14, 0.78);
            double under = walks ? Smooth(speed * duty / strides / (1.6 * reach)) : 0;
            double trot = Smooth((froude - 0.35) / 0.35), gallop = Smooth((froude - 1.8) / 1.4);

            foreach (var leg in legs)
            {
                var stand = Stand(leg, scale, yaw);
                if (walks)
                {
                    double lands = GameMath.Lerp(GameMath.Lerp(leg.Walk, leg.Trot, trot), leg.Gallop, gallop), stride = Math.Floor(clock - lands), phase = clock - lands - stride;
                    if (phase < duty) leg.Ready = true;
                    if (!leg.Swings && (leg.Ready && phase >= duty || leg.Stretched > 0.05)) { Lift(leg, yaw); leg.Lands = stride + 1; }
                    if (leg.Swings)
                    {
                        double usual = strides / (1 - duty), left = (leg.Lands + lands - clock) / strides;
                        leg.Pace = Math.Clamp((1 - leg.Share) / Math.Max(left, 0.001), usual * 0.6, usual * 1.8);
                    }
                }
                else if (!leg.Swings && MaySwing(leg))
                {
                    double off = (leg.To - here - stand).Flat, allowed = long_ * (stillTime > 0.5 ? 0.08 : 0.2);
                    if (off > allowed || leg.Stretched > 0.05 && off > allowed * 0.4) Lift(leg, yaw);
                    if (leg.Swings) leg.Pace = 1 / Math.Clamp(0.3 * Math.Sqrt(long_ / 0.4), 0.16, 0.6);
                }

                if (leg.Swings)
                {
                    leg.Share = Math.Min(1, leg.Share + leg.Pace * dt);
                    double s = leg.Share, left = (1 - s) / leg.Pace, stands = walks ? duty / (2 * strides) : Math.Abs(turn) > 0.1 ? 0.12 : 0;
                    if (s < 0.75)
                    {
                        var to = here + new V(velX, 0, velZ) * (walks ? left + stands : 0) + Stand(leg, scale, yaw + turn * (left + stands), under);
                        to = Foothold(leg, to, here + new V(leg.HipAt.X, 0, leg.HipAt.Z));
                        leg.To = leg.Share <= leg.Pace * dt ? to : leg.To + (to - leg.To) * (1 - Math.Exp(-dt * 25));
                        leg.Yaw = yaw + turn * (left + stands);
                    }
                    // It leaves with the speed of the body and has none over the ground when it arrives
                    double start = walks ? 1 - duty : 0, e = start * (s * s * s - 2 * s * s + s) + s * s * (3 - 2 * s);
                    double up = leg.To.Y - leg.From.Y, climb = up > 0 ? Smooth(s * 2) : Smooth(s * 2 - 1);
                    // Well below the hip, and the toes hang down no further than there is room for them
                    double high = long_ * (0.2 + 0.1 * run), room = Math.Max(0.06 * long_, hipHeight - (Folded + 0.02) * long_);
                    double lift = room * (1 - Math.Exp(-high / room)) * Math.Sin(Math.PI * Math.Pow(s, 0.85));
                    leg.Toe = Math.Min((12 + 14 * run) * Math.Sin(Math.PI * s) * (1 - s), Math.Asin(Math.Min(1, 0.35 * lift / Math.Max(0.001, leg.Toes * scale))) / Rad);
                    var at = leg.From + (leg.To - leg.From) * e;
                    at.Y = leg.From.Y + up * climb + lift;
                    leg.Now = at - here;
                    if (s >= 1) { leg.Swings = false; leg.Ready = false; leg.Share = 0; leg.From = leg.To; leg.FromYaw = leg.Yaw; leg.Stretched = 0; }
                }
                if (!leg.Swings) { leg.Now = leg.To - here; leg.Toe = 0; }
            }
        }

        void Lift(Leg leg, double yaw) { leg.Swings = true; leg.Ready = false; leg.Share = 0; leg.Stretched = 0; leg.FromYaw = leg.Yaw; leg.From = leg.To; }

        /// <summary>Standing, a creature lifts a foot only while the feet beside it, before it and behind it carry.</summary>
        bool MaySwing(Leg leg) => legs.All(o => !o.Swings || o.Left != leg.Left && o.Front != leg.Front && !o.Middle && !leg.Middle);

        void InAir(double scale, double long_, double yaw)
        {
            foreach (var leg in legs)
            {
                leg.Now = Stand(leg, scale, yaw);
                leg.Now.Y = hipHeight - long_ * 0.86;
                leg.Yaw = yaw; leg.Toe = 25; leg.Swings = false;
            }
        }

        /// <summary>A dog's paddle: back with the foot low and flat, forward again with the leg drawn up.</summary>
        void InWater(double dt, double scale, double long_, double yaw, double speed)
        {
            double pace = Math.Min(3.5, (0.8 + 0.5 * speed) * Math.Sqrt(0.4 / Math.Max(0.1, long_)));
            swim = (swim + pace * dt) % 1.0;
            double fx = Math.Sin(yaw), fz = Math.Cos(yaw), wide = long_ * Math.Min(0.42, 0.24 + 0.1 * speed);
            foreach (var leg in legs)
            {
                double p = (swim + leg.Trot) * 2 * Math.PI, along = wide * Math.Cos(p), up = Math.Max(0, -Math.Sin(p));
                var stand = Stand(leg, scale, yaw);
                leg.Now = new V(stand.X + fx * along, hipHeight - long_ * (0.88 - 0.34 * up * up), stand.Z + fz * along);
                leg.Yaw = yaw; leg.Toe = 30 * up; leg.Swings = false;
            }
        }

        // ------------------------------------------------------------------------------------------------------------- pose

        static V Times(float[] m, V v) => new(
            m[0] * v.X + m[4] * v.Y + m[8] * v.Z + m[12],
            m[1] * v.X + m[5] * v.Y + m[9] * v.Z + m[13],
            m[2] * v.X + m[6] * v.Y + m[10] * v.Z + m[14]);

        /// <summary>The angles of hip, knee and ankle that bring the sole to a place, given relative to the creature.</summary>
        void Pose(Leg leg, V sole, double scale, double yaw, ComingPose coming, System.Func<string, float> shareOf, double dt)
        {
            sole.Y += leg.Neutral.Y * scale;

            // A clip that strikes with this leg says where the foot goes. The ground still stops it.
            float own = 0f;
            foreach (var clip in leg.OwnClips) own += shareOf(clip);
            if (own > 0.001f)
            {
                Array.Copy(leg.On.ToWorld, lower, 16);
                foreach (var (bone, path) in new[] { (leg.Upper, leg.Upper.Path), (leg.Lower, leg.LowerPath) })
                {
                    coming.Read(bone.Pose, path, read);
                    read.degOffX = read.degOffY = read.degOffZ = 0;
                    Into(lower, bone.Pose.ForElement, read, local);
                }
                sole += (Times(lower, At(leg.Foot.Pose.ForElement.RotationOrigin)) - sole) * Math.Min(1f, own);
                if (mode == Mode.Ground) sole.Y = Math.Max(sole.Y, leg.To.Y - lastY + leg.Neutral.Y * scale);
            }

            double least = Math.Max(Math.Abs(Reach(leg.Thigh) - Reach(leg.Shin)) + 0.05 * (Reach(leg.Thigh) + Reach(leg.Shin)), Folded * (Reach(leg.Thigh) + Reach(leg.Shin)));
            if (mode == Mode.Ground)
            {
                // Down a stair the body sinks past a foot on the step behind: the foot comes along under it
                sole.Y -= (1 - settled) * Math.Max(0, sole.Y - (leg.HipAt.Y - (Folded + 0.04) * (Reach(leg.Thigh) + Reach(leg.Shin)) * scale));

                // Lying down, the hip comes too low for a foot right under it. The front feet go forward and the hind feet back, so
                // that the knees come up beside the body and not into the ground.
                V off = sole - leg.HipAt;
                double whole_ = (Reach(leg.Thigh) + Reach(leg.Shin)) * scale, low = settled * Smooth((0.7 + off.Y / whole_) / 0.25);
                if (low > 0)
                {
                    double fx = Math.Sin(yaw), fz = Math.Cos(yaw), along = off.X * fx + off.Z * fz, lies = 1.25 * least * scale;
                    double move = low * ((leg.Front ? 1 : -1) * Math.Sqrt(Math.Max(0.1 * lies * lies, lies * lies - off.Y * off.Y)) - along);
                    sole.X += fx * move; sole.Z += fz * move;
                }
            }
            V d = Times(leg.On.ToTrunk, sole) - leg.Hip, a = leg.Thigh, b = leg.Shin;
            double aside = a.Z + b.Z, la = Reach(a), lb = Reach(b);
            double far = Math.Sqrt(Math.Max(1e-6, d.X * d.X + d.Y * d.Y + d.Z * d.Z)), plane = Math.Sqrt(Math.Max(0, far * far - aside * aside));
            // A knee never locks: close to straight, the last bit of reach costs more and more, or it would snap open and shut
            double whole = la + lb, held = Math.Max(plane, least);
            if (held > Straight * whole) held = whole * (0.995 - (0.995 - Straight) * Math.Exp(-(held / whole - Straight) / (0.995 - Straight)));
            leg.Stretched = (plane > held * 1.015 + 0.003 || plane < least * 0.95 && settled < 0.1) && !leg.Swings ? leg.Stretched + dt : 0;
            if (held != plane) d *= Math.Sqrt(held * held + aside * aside) / far;

            double bend = Math.Acos(Math.Clamp((held * held - la * la - lb * lb) / (2 * la * lb), -1, 1));
            double knee = (leg.Front ? bend : -bend) + Math.Atan2(a.Y, a.X) - Math.Atan2(b.Y, b.X), ck = Math.Cos(knee), sk = Math.Sin(knee);
            double px = a.X + ck * b.X - sk * b.Y, py = a.Y + sk * b.X + ck * b.Y;
            // Sideways as far as the foot is off to the side. A leg that points straight back or forward has no such angle of its own.
            double drop = Math.Min(d.Y, -0.5 * held), side = Math.Atan2(d.Z, drop) - Math.Atan2(aside, -Math.Sqrt(Math.Max(1e-6, drop * drop + d.Z * d.Z - aside * aside)));
            // The height counts first: what is too much or too little for the leg goes along the body
            double fall = (d.Y + aside * Math.Sin(side)) / Math.Cos(side), ahead = Math.Abs(fall) < held ? Math.Sqrt(held * held - fall * fall) * (d.X < 0 ? -1 : 1) : 0;
            double swing = Math.Atan2(fall, ahead) - Math.Atan2(py, px);

            Set(leg.Upper, leg.Upper.Path, coming, side, 0, swing, upper, leg.On.ToWorld);
            Set(leg.Lower, leg.LowerPath, coming, 0, 0, knee, lower, upper);

            // The sole lies flat and keeps the way it was put down, as far as the ankle allows
            double turned = Math.Clamp(Math.IEEERemainder((leg.Swings ? GameMath.Lerp(leg.FromYaw, leg.FromYaw + Math.IEEERemainder(leg.Yaw - leg.FromYaw, 2 * Math.PI), Smooth(leg.Share)) : leg.Yaw) - yaw, 2 * Math.PI), -0.6, 0.6);
            double facing = yaw + turned + ((entity.Properties?.Client?.Shape?.rotateY ?? 0f) + 90) * Rad, cf = Math.Cos(facing), sf = Math.Sin(facing), ct = Math.Cos(leg.Toe * Rad), st = Math.Sin(leg.Toe * Rad);
            // columns of the turn wanted: Ry(facing) * Rz(toe)
            V wx = new(cf * ct, st, -sf * ct), wy = new(-cf * st, ct, sf * st), wz = new(sf, 0, cf);
            V lx = Column(lower, 0), ly = Column(lower, 4), lz = Column(lower, 8);
            double r00 = Dot(lx, wx), r01 = Dot(lx, wy), r02 = Dot(lx, wz), r12 = Dot(ly, wz), r22 = Dot(lz, wz);
            const double most = 80 * Rad, bent = 125 * Rad;
            Set(leg.Foot, leg.FootPath, coming, Math.Clamp(Math.Atan2(-r12, r22), -most, most), Math.Clamp(Math.Asin(Math.Clamp(r02, -1, 1)), -most, most), Math.Clamp(Math.Atan2(-r01, r00), -bent, bent), null, null);
        }

        static double Reach(V part) => Math.Sqrt(part.X * part.X + part.Y * part.Y);

        static double Dot(V a, V b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        static V Column(float[] m, int i) { var v = new V(m[i], m[i + 1], m[i + 2]); return v * (1 / Math.Max(1e-9, Length(v))); }

        /// <summary>Turns a part to these angles, whatever the clips do to it.</summary>
        void Set(ProceduralBone bone, int[] path, ComingPose coming, double x, double y, double z, float[] into, float[] above)
        {
            var e = bone.Pose.ForElement;
            coming.Read(bone.Pose, path, read);
            bone.Put(
                Turn(x / Rad - e.RotationX - read.degX),
                Turn(y / Rad - e.RotationY - read.degY),
                Turn(z / Rad - e.RotationZ - read.degZ));
            if (into == null) return;
            read.degOffX = bone.Pose.degOffX; read.degOffY = bone.Pose.degOffY; read.degOffZ = bone.Pose.degOffZ;
            Array.Copy(above, into, 16);
            Into(into, e, read, local);
        }

        static float Turn(double degrees) => (float)Math.IEEERemainder(degrees, 360);
    }
}
