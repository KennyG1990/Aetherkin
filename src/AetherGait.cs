using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Client;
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

            public bool Swings, Ready, Finds; // Finds: there is ground where it is going
            public double Share, Pace, Lands; // Lands: the stride in which it comes down again
            public V From, To, Now;     // of the sole; From and To in the world, Now relative to the creature
            public V Aim;               // moves to To when that changes on the way, and is there when the foot lands
            public V Shown;             // where it was drawn last
            public V HipAt;             // relative to the creature
            public V Slip;              // what is left of a change from one way of moving to another
            public double Yaw, FromYaw, Stretched, Toe, Off; // Off: how far the foot is from where it would stand now
            public double HipTurn = double.NaN, KneeTurn; // the angles of the last frame
            public double Waits, Sinks, Over; // the share of the swing in which it only goes up, from which it goes down, and how far it steps over something
        }

        /// <summary>A link of a tail, or the neck and the head, with what it carries. It bends up before it would go into the ground.</summary>
        sealed class Link
        {
            public ProceduralBone Bone;
            public int[] Path;
            public Trunk On;            // of the first link only
            public V Low, High;         // the corners of the box around it, in its own frame
            public Link[] Next;
            public readonly float[] ToWorld = Mat4f.Create();
            public double Floor, FloorSpeed; // under it, relative to the creature, and how fast that rises
            public int Up = 1;          // the way it turns to come up: a tail one way, a head the other
            public float Asked, Given;  // the angle the rig wanted, and the one it got
        }

        enum Mode { Ground, Air, Water }

        /// <summary>In water: how far the legs are in their stroke, 0 to 1, and how much they trail beside a body that swims by itself.</summary>
        public double Paddle, Trails;

        /// <summary>It swims.</summary>
        public bool Afloat;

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
        double clock, airTime, stillTime, settled, hipHeight, lastX, lastY, lastZ, velX, velZ;
        double changedSeat;
        bool started, ridden;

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
            mode = old.mode; clock = old.clock; airTime = old.airTime; stillTime = old.stillTime; settled = old.settled; hipHeight = old.hipHeight;
            lastX = old.lastX; lastY = old.lastY; lastZ = old.lastZ; velX = old.velX; velZ = old.velZ;
            foreach (var leg in legs)
            {
                var was = old.legs.FirstOrDefault(l => l.Upper.Name == leg.Upper.Name);
                if (was == null) { started = false; return; }
                leg.Swings = was.Swings; leg.Ready = was.Ready; leg.Finds = was.Finds; leg.Share = was.Share; leg.Pace = was.Pace; leg.Lands = was.Lands; leg.Waits = was.Waits; leg.Sinks = was.Sinks; leg.Over = was.Over;
                leg.From = was.From; leg.To = was.To; leg.Aim = was.Aim; leg.HipTurn = was.HipTurn; leg.KneeTurn = was.KneeTurn; leg.Now = was.Now; leg.Slip = was.Slip; leg.Shown = was.Shown;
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
                bool head = e.Name is "Neck" or "Head";
                if (head || e.Name.StartsWith("Tail", StringComparison.Ordinal))
                {
                    var tail = LinkOf(pose, animator, bind, head ? -1 : 1);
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

        static Link LinkOf(ElementPose pose, AnimatorBase animator, System.Func<ElementPose, ProceduralBone> bind, int up)
        {
            // The engine draws a turn of its own only for a part that some clip names. The rest is carried by its link.
            bool Own(ElementPose p) => (up < 0 ? p.ForElement.Name == "Head" : p.ForElement.Name.StartsWith("Tail", StringComparison.Ordinal)) && animator.Animations.Any(a => Names(a.Animation, p.ForElement.Name));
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
            return new Link { Bone = bind(pose), Path = ComingPose.PathTo(pose, animator.RootPoses), Low = low, High = high, Up = up, Next = links.Select(l => LinkOf(l, animator, bind, up)).ToArray() };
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
            double yaw = entity.Pos.Yaw;
            bool before = ridden;
            var (x, y, z) = DrawnAt();
            double dx = x - lastX, dz = z - lastZ;
            // Somebody mounts it or gets down: it is drawn from elsewhere for a moment, and its feet go with it instead of running
            if (ridden != before) changedSeat = 0.6;
            if ((changedSeat -= dt) > 0 && started)
            {
                double sx = dx - velX * dt, sz = dz - velZ * dt, off = Math.Sqrt(sx * sx + sz * sz), may = 0.5 * dt;
                if (off > may)
                {
                    var shift = new V(sx, 0, sz) * (1 - may / off);
                    foreach (var leg in legs) { leg.From += shift; leg.To += shift; leg.Aim += shift; }
                    dx -= shift.X; dz -= shift.Z;
                }
            }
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
                foreach (var leg in legs) { leg.Swings = false; leg.Ready = true; leg.Slip = default; leg.Stretched = leg.Toe = 0; leg.HipTurn = double.NaN; Plant(leg, Stand(leg, scale, yaw) + new V(x, y, z), yaw); }
            }
            else
            {
                dt = Math.Max(dt, gap); // what it missed while it was out of view
                double take = 1 - Math.Exp(-dt * 14);
                velX += (dx / dt - velX) * take; velZ += (dz / dt - velZ) * take;
            }

            double speed = Math.Sqrt(velX * velX + velZ * velZ), froude = speed * speed / (AetherAtmosphere.Gravity * long_);
            double run = Smooth((froude - 0.5) / 3.0);
            airTime = entity.OnGround || carried || Afloat ? 0 : airTime + dt;
            var next = Afloat ? Mode.Water : airTime > 0.12 ? Mode.Air : Mode.Ground;
            bool changed = next != mode;
            if (changed && next == Mode.Ground)
                foreach (var leg in legs) { leg.Swings = false; leg.Ready = true; Plant(leg, leg.Now + new V(x, y, z), yaw); }
            mode = next;

            // In time with the clip, so that the body rises and falls with the steps
            clock += strides * dt;
            if (stride >= 0) clock += Math.IEEERemainder(stride - clock, 1) * Math.Min(1, dt * 2.5);

            if (mode == Mode.Ground) OnGround(dt, scale, long_, x, y, z, yaw, turnRate * Rad, speed, strides, froude, run, stride >= 0);
            else if (mode == Mode.Water) InWater(dt, scale, long_, yaw, speed);
            else InAir(scale, long_, yaw);

            double hips = 0;
            foreach (var leg in legs)
            {
                if (changed) leg.Slip = leg.Shown - leg.Now;
                leg.Slip *= Math.Exp(-dt / 0.07);
                var shown = leg.Now + leg.Slip;
                // A foot off the ground never comes up beside its hip: the leg would whip round there
                if (leg.Swings || mode != Mode.Ground) shown.Y = Math.Min(shown.Y, OverSole(leg, scale) - (Folded + 0.04) * long_);
                leg.Shown = shown;
                Pose(leg, shown, scale, yaw, coming, shareOf, dt, run);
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
            bool head = link.Up < 0;
            var end = Times(link.ToWorld, new V(head ? link.Low.X : link.High.X, link.Low.Y, (link.Low.Z + link.High.Z) / 2));
            double Even(V at) => line + rises * (at.X * Math.Sin(entity.Pos.Yaw) + at.Z * Math.Cos(entity.Pos.Yaw)); // the ground there, if it goes on as it is
            double lowest = double.MaxValue;
            for (int i = 0; i < 4; i++) lowest = Math.Min(lowest, Times(link.ToWorld, new V((i & 1) == 0 ? link.Low.X : link.High.X, link.Low.Y, (i & 2) == 0 ? link.Low.Z : link.High.Z)).Y);
            // Most heads are held high, and nobody has to look for the ground under them
            bool high = head && (mode != Mode.Ground || lowest - Even(end) > 0.25 + 0.4 * size);
            double raise = 0;
            if (high && (double.IsNaN(link.Floor) || link.Floor < lowest - 0.3 * size)) { link.Floor = double.NaN; link.FloorSpeed = 0; }
            else
            {
                var blocks = entity.World?.BlockAccessor;
                double floor = high ? double.NaN : blocks == null ? 0 : AetherGround.Foothold(blocks, x + end.X, y + Even(end) + 0.6, z + end.Z, 2, entity.Pos.Dimension, at) - y;
                if (double.IsNaN(floor)) floor = head ? lowest - 0.4 * size : -2; // over an edge, or in a wall
                if (double.IsNaN(link.Floor)) link.Floor = Math.Min(floor, lowest - 0.3 * size); // it comes to bear little by little
                // Over a step the ground changes at once. It follows without a jerk, as a spring does that does not swing: up in
                // good time, down at leisure, so that nothing nods above the very edge
                double stiff = floor > link.Floor ? 12 : 4, left = link.Floor - floor, pull = link.FloorSpeed + stiff * left, fades = Math.Exp(-stiff * dt);
                link.Floor = floor + (left + pull * dt) * fades; link.FloorSpeed = (link.FloorSpeed - stiff * pull * dt) * fades;
                for (int i = 0; i < 4; i++)
                {
                    if (head && (i & 1) == 1) continue; // behind its joint
                    var c = Times(link.ToWorld, new V((i & 1) == 0 ? link.Low.X : link.High.X, link.Low.Y, (i & 2) == 0 ? link.Low.Z : link.High.Z));
                    // A tail meets the ground softly: from a hand's breadth above it bends up more and more. A mouth may touch it,
                    // and slows down where the ground is higher than under its feet.
                    double level = (c - joint).Flat, near = head ? 0.015 * size + 0.02 * level + 0.25 * Math.Clamp(link.Floor - Even(c), 0, size) : 0.05 * size + 0.08 * level, below = link.Floor + near - c.Y, lift = below > 2 * near ? below - near : below * below / (4 * near);
                    if (below <= 0 || level < 0.02) continue;
                    // What hangs straight down from its joint does not come up by a turn, and it may not whip round there
                    double turn = Math.Atan2(c.Y + lift - joint.Y, level) - Math.Atan2(c.Y - joint.Y, level);
                    raise = Math.Max(raise, head ? turn * Smooth(level / (0.6 * Length(c - joint))) : turn);
                }
            }
            if (raise > 0)
            {
                pose.degOffZ += link.Up * (float)(Math.Min(raise, 45 * Rad) / Rad);
                read.degOffZ = pose.degOffZ;
                Array.Copy(above, link.ToWorld, 16);
                Into(link.ToWorld, e, read, local);
            }
            link.Given = pose.degOffZ;
            foreach (var next in link.Next) KeepUp(next, link.ToWorld, coming, x, y, z, dt);
        }

        static double Smooth(double s) { s = Math.Clamp(s, 0, 1); return s * s * (3 - 2 * s); }

        /// <summary>
        /// Where the game draws the creature. That is its position, but the mount somebody rides themselves is drawn under the
        /// camera, which moves more smoothly than the position does.
        /// </summary>
        (double, double, double) DrawnAt()
        {
            var rider = (entity.Api as ICoreClientAPI)?.World?.Player?.Entity;
            var seat = rider?.MountedOn;
            ridden = seat != null && seat.Entity == entity && rider.CameraPos != null;
            if (!ridden) return (entity.Pos.X, entity.Pos.Y, entity.Pos.Z);
            var sits = seat.SeatPosition; var stands = seat.MountSupplier.Position;
            return (rider.CameraPos.X - sits.X + stands.X, rider.CameraPos.Y - (entity.Pos.InternalY - entity.Pos.Y) - sits.Y + stands.Y, rider.CameraPos.Z - sits.Z + stands.Z);
        }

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
            at.Y = double.IsNaN(found) ? lastY : found;
            leg.From = leg.To = at;
            leg.Yaw = leg.FromYaw = yaw;
            leg.Swings = false;
            leg.Share = 0;
        }

        /// <summary>The ground under a foot, or NaN when the leg does not reach it: over an edge, or in front of a step too high for it.</summary>
        double Found(Leg leg, double x, double z)
        {
            double long_ = (Reach(leg.Thigh) + Reach(leg.Shin)) * size, sole = lastY + leg.HipAt.Y - leg.Neutral.Y * size;
            var blocks = entity.World?.BlockAccessor;
            double top = blocks == null ? lastY : AetherGround.Foothold(blocks, x, lastY + 1.6, z, 4, entity.Pos.Dimension, at);
            return sole - top > 0.3 * long_ && sole - top < 1.1 * long_ ? top : double.NaN;
        }

        /// <summary>Where the foot can stand, from the place wanted back to right under the hip. If there is nothing, it hangs.</summary>
        bool Foothold(Leg leg, ref V wanted, V under)
        {
            double fx = Math.Sin(entity.Pos.Yaw) * leg.Toes * size, fz = Math.Cos(entity.Pos.Yaw) * leg.Toes * size;
            V tight = default; bool any = false;
            for (double back = 0; back < 1.01; back += 0.25)
            {
                var place = wanted + (under - wanted) * back;
                place.Y = Found(leg, place.X, place.Z);
                if (double.IsNaN(place.Y)) continue;
                // Not with the toes in the next step, if there is a better place
                double before = Found(leg, place.X + fx, place.Z + fz);
                if (double.IsNaN(before) || before < place.Y + 0.1) { wanted = place; return true; }
                if (!any) { tight = place; any = true; }
            }
            if (any) { wanted = tight; return true; }
            // Over a step it is drawn up, over a gap it hangs down
            double long_ = (Reach(leg.Thigh) + Reach(leg.Shin)) * size, hip = lastY + leg.HipAt.Y - leg.Neutral.Y * size;
            var blocks = entity.World?.BlockAccessor;
            double top = blocks == null ? double.NaN : AetherGround.Foothold(blocks, wanted.X, lastY + 1.6, wanted.Z, 4, entity.Pos.Dimension, at);
            wanted.Y = top > hip - 0.86 * long_ ? Math.Min(top, hip - (Folded + 0.05) * long_) : hip - 0.86 * long_;
            return false;
        }

        void OnGround(double dt, double scale, double long_, double x, double y, double z, double yaw, double turn, double speed, double strides, double froude, double run, bool goes)
        {
            // Without a clip of walking, something only pushes it a little
            bool walks = speed > (stillTime > 0 ? 0.14 : 0.08) * (goes ? 1 : 3);
            stillTime = walks ? 0 : stillTime + dt;
            settled += ((walks || goes ? 0 : 1) - settled) * (1 - Math.Exp(-dt * 10)); // lifted onto a step it stops for a moment, and does not sit down
            var here = new V(x, y, z);

            // How long a foot is on the ground: what animals do at this speed, and no longer than the leg can reach back
            double hip = Math.Min(hipHeight, long_ * Straight), reach = Math.Sqrt(Math.Max(0.04 * long_ * long_, long_ * long_ * 0.93 - hip * hip));
            double duty = Math.Clamp(0.52 * Math.Pow(Math.Max(froude, 0.002), -0.14), 0.25, 0.78);
            if (walks) duty = Math.Clamp(Math.Min(duty, 2 * reach * strides / speed), 0.14, 0.78);
            double under = walks ? Smooth(speed * duty / strides / (1.6 * reach)) : 0;
            double trot = Smooth((froude - 0.35) / 0.35), gallop = Smooth((froude - 1.8) / 1.4);

            if (!walks) foreach (var leg in legs) leg.Off = (leg.To - here - Stand(leg, scale, yaw)).Flat;
            foreach (var leg in legs)
            {
                if (walks)
                {
                    double lands = GameMath.Lerp(GameMath.Lerp(leg.Walk, leg.Trot, trot), leg.Gallop, gallop), stride = Math.Floor(clock - lands), phase = clock - lands - stride;
                    if (phase < duty) leg.Ready = true;
                    if (!leg.Swings && (leg.Ready && phase >= duty || leg.Stretched > 0.05 || leg.Stretched > 0 && phase > 0.5 * duty)) { Lift(leg, yaw); leg.Lands = stride + 1; }
                    if (leg.Swings)
                    {
                        double usual = strides / (1 - duty), left = (leg.Lands + lands - clock) / strides;
                        leg.Pace = Math.Clamp((1 - leg.Share) / Math.Max(left, 0.001), usual * 0.6, usual * 1.8);
                    }
                }
                else if (!leg.Swings && MaySwing(leg))
                {
                    double off = leg.Off, allowed = long_ * (stillTime > 0.5 || Math.Abs(turn) > 0.3 ? 0.08 : 0.2);
                    if (off > allowed || leg.Stretched > 0.05 && off > allowed * 0.4) Lift(leg, yaw);
                    // Turning, the other feet stand meanwhile, and may not be left behind further than the leg reaches
                    if (leg.Swings)
                    {
                        leg.Pace = 1 / Math.Min(Math.Clamp(0.3 * Math.Sqrt(long_ / 0.4), 0.16, 0.6), Math.Max(0.07, 0.24 * long_ / Math.Max(1e-6, Math.Abs(turn) * Stand(leg, scale, yaw).Flat)));
                        // and one foot at a time would not keep up
                        if (Math.Abs(turn) > 0.3) foreach (var o in legs) if (!o.Swings && Together(o, leg)) { Lift(o, yaw); o.Pace = leg.Pace; }
                    }
                }

                if (leg.Swings)
                {
                    leg.Share = Math.Min(1, leg.Share + leg.Pace * dt);
                    double s = leg.Share, left = (1 - s) / leg.Pace, stands = walks ? duty / (2 * strides) : Math.Abs(turn) > 0.1 ? 0.6 / leg.Pace : 0;
                    if (s < 0.7)
                    {
                        var to = here + new V(velX, 0, velZ) * (walks ? left + stands : 0) + Stand(leg, scale, yaw + turn * (left + stands), under);
                        bool first = leg.Share <= leg.Pace * dt;
                        bool found = Foothold(leg, ref to, here + new V(leg.HipAt.X, 0, leg.HipAt.Z) + new V(velX, 0, velZ) * (walks ? left : 0)); // under the hip when it lands
                        if (found || first || !leg.Finds) leg.To = to;
                        leg.Finds = found || !first && leg.Finds;
                        if (first) leg.Aim = to;
                        leg.Yaw = yaw + turn * (left + stands);
                        if (first) LookAhead(leg, scale, walks ? 1 - duty : 0, run);
                    }
                    leg.Aim += (leg.To - leg.Aim) * (s >= 1 ? 1 : 1 - Math.Exp(-dt * Math.Max(14, 4 / Math.Max(left, 0.01))));

                    // It goes up before a step first, but not so long that the body leaves it behind
                    if (s < leg.Waits && (leg.HipAt.X + x - leg.From.X) * Math.Sin(yaw) + (leg.HipAt.Z + z - leg.From.Z) * Math.Cos(yaw) > 0.3 * long_) leg.Waits = s;
                    // It leaves with the speed of the body and has none over the ground when it arrives
                    double start = walks ? 1 - duty : 0, e = Along(Math.Max(0, (s - leg.Waits) / (1 - leg.Waits)), start);
                    double up = leg.Aim.Y - leg.From.Y, climb = up > 0 ? Smooth(s * 2) : Smooth((s - leg.Sinks) / (1 - leg.Sinks));
                    // Well below the hip, and the toes hang down no further than there is room for them
                    double high = long_ * (0.2 + 0.1 * run), room = Math.Max(0.06 * long_, Math.Min(hipHeight, OverSole(leg, scale)) - (Folded + 0.02) * long_);
                    double lift = room * (1 - Math.Exp(-high / room)) * Math.Sin(Math.PI * Math.Pow(s, 0.85));
                    leg.Toe = Math.Min((12 + 14 * run) * Math.Sin(Math.PI * s) * (1 - s), Math.Asin(Math.Min(1, 0.35 * lift / Math.Max(0.001, leg.Toes * scale))) / Rad);
                    var at = leg.From + (leg.Aim - leg.From) * e;
                    at.Y = leg.From.Y + up * climb + lift + leg.Over * 4 * s * (1 - s);
                    leg.Now = at - here;
                    if (s >= 1) { leg.Swings = false; leg.Ready = false; leg.Share = 0; leg.From = leg.To; leg.FromYaw = leg.Yaw; leg.Stretched = 0; }
                }
                if (!leg.Swings) { leg.Now = leg.To - here; leg.Toe = 0; }
            }
        }

        /// <summary>How far a foot is on its way after a share of its swing.</summary>
        static double Along(double s, double start) => start * (s * s * s - 2 * s * s + s) + s * s * (3 - 2 * s);

        /// <summary>The edges on the way of a foot: it goes up before a step and comes down behind one.</summary>
        void LookAhead(Leg leg, double scale, double start, double run)
        {
            leg.Waits = 0; leg.Sinks = 0.5; leg.Over = 0;
            var blocks = entity.World?.BlockAccessor;
            V way = leg.To - leg.From;
            if (blocks == null || way.Flat < 0.01) return;
            const int Looks = 6;
            double toes = leg.Toes * scale / way.Flat, rises = 1, sinks = 0, top = double.MinValue;
            for (int i = 1; i <= Looks; i++)
            {
                double e = (double)i / Looks, h = AetherGround.Foothold(blocks, leg.From.X + way.X * e, lastY + 1.6, leg.From.Z + way.Z * e, 4, entity.Pos.Dimension, at);
                if (double.IsNaN(h)) continue;
                top = Math.Max(top, h);
                if (h > leg.From.Y + 0.05) rises = Math.Min(rises, e - 1.0 / Looks - toes);
                if (h > leg.To.Y + 0.05) sinks = Math.Max(sinks, e + 0.5 * toes);
            }
            double When(double e) { double from = 0, to = 1; for (int i = 0; i < 7; i++) { double s = (from + to) / 2; if (Along(s, start) < e) from = s; else to = s; } return (from + to) / 2; }
            // Up after half the swing. When the edge comes sooner, it goes up first and forward then
            double edge = When(rises);
            if (edge < 0.5) leg.Waits = (1 - run) * Math.Min(0.45, (0.5 - edge) / (1 - edge));
            leg.Sinks = Math.Clamp(When(sinks), 0.4, 0.7);
            leg.Over = Math.Clamp(top - Math.Max(leg.From.Y, leg.To.Y), 0, 0.5 * (Reach(leg.Thigh) + Reach(leg.Shin)) * scale); // over more than that no leg comes
        }

        void Lift(Leg leg, double yaw) { leg.Swings = true; leg.Ready = false; leg.Share = 0; leg.Stretched = 0; leg.FromYaw = leg.Yaw; leg.From = leg.To; }

        /// <summary>Two feet across from each other: the other two carry the creature.</summary>
        static bool Together(Leg a, Leg b) => a.Left != b.Left && a.Front != b.Front && !a.Middle && !b.Middle;

        /// <summary>
        /// Standing, a creature lifts a foot only while the feet beside it, before it and behind it carry. Of those, the one goes
        /// first that is furthest behind.
        /// </summary>
        bool MaySwing(Leg leg)
        {
            bool joins = false, first = true;
            foreach (var o in legs)
            {
                if (o == leg) continue;
                if (Together(o, leg)) { joins |= o.Swings; continue; }
                if (o.Swings) return false;
                first &= o.Off <= leg.Off;
            }
            return joins || first;
        }

        /// <summary>How high the hip is over the creature's feet, less the height of the ankle.</summary>
        static double OverSole(Leg leg, double scale) => leg.HipAt.Y - leg.Neutral.Y * scale;

        void InAir(double scale, double long_, double yaw)
        {
            foreach (var leg in legs)
            {
                leg.Now = Stand(leg, scale, yaw);
                leg.Now.Y = OverSole(leg, scale) - long_ * 0.86;
                leg.Yaw = yaw; leg.Toe = 25; leg.Swings = false;
            }
        }

        /// <summary>A dog's paddle: back with the foot low and flat, forward again with the leg drawn up.</summary>
        void InWater(double dt, double scale, double long_, double yaw, double speed)
        {
            double fx = Math.Sin(yaw), fz = Math.Cos(yaw), wide = long_ * Math.Min(0.42, 0.24 + 0.1 * speed) * (1 - 0.55 * Trails);
            foreach (var leg in legs)
            {
                double p = (Paddle + leg.Trot) * 2 * Math.PI, along = wide * Math.Cos(p), up = Math.Max(0, -Math.Sin(p));
                var stand = Stand(leg, scale, yaw);
                along -= 0.4 * Trails * long_;
                leg.Now = new V(stand.X + fx * along, OverSole(leg, scale) - long_ * (0.88 - 0.34 * up * up - 0.2 * Trails), stand.Z + fz * along);
                leg.Yaw = yaw; leg.Toe = 30 * up + 25 * Trails; leg.Swings = false;
            }
        }

        // ------------------------------------------------------------------------------------------------------------- pose

        static V Times(float[] m, V v) => new(
            m[0] * v.X + m[4] * v.Y + m[8] * v.Z + m[12],
            m[1] * v.X + m[5] * v.Y + m[9] * v.Z + m[13],
            m[2] * v.X + m[6] * v.Y + m[10] * v.Z + m[14]);

        /// <summary>The angles of hip, knee and ankle that bring the sole to a place, given relative to the creature.</summary>
        void Pose(Leg leg, V sole, double scale, double yaw, ComingPose coming, System.Func<string, float> shareOf, double dt, double run)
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
            bool pressed = false;
            if (mode == Mode.Ground)
            {
                // Down a stair the body sinks past a foot on the step behind: the foot comes along under it
                double down = (leg.Swings ? 1 : 1 - settled) * Math.Max(0, sole.Y - (leg.HipAt.Y - (Folded + 0.04) * (Reach(leg.Thigh) + Reach(leg.Shin)) * scale));
                sole.Y -= down;
                pressed = down > 0.02 * scale;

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
            leg.Stretched = (plane > held * 1.015 + 0.003 || (pressed || plane < least * 0.95) && settled < 0.1) && !leg.Swings ? leg.Stretched + dt : 0;
            if (held != plane) d *= Math.Sqrt(held * held + aside * aside) / far;

            double bend = Math.Acos(Math.Clamp((held * held - la * la - lb * lb) / (2 * la * lb), -1, 1));
            double knee = (leg.Front ? bend : -bend) + Math.Atan2(a.Y, a.X) - Math.Atan2(b.Y, b.X), ck = Math.Cos(knee), sk = Math.Sin(knee);
            double px = a.X + ck * b.X - sk * b.Y, py = a.Y + sk * b.X + ck * b.Y;
            // Sideways as far as the foot is off to the side. A leg that points straight back or forward has no such angle of its own.
            double drop = Math.Min(d.Y, -0.5 * held), side = Math.Atan2(d.Z, drop) - Math.Atan2(aside, -Math.Sqrt(Math.Max(1e-6, drop * drop + d.Z * d.Z - aside * aside)));
            // The height counts first: what is too much or too little for the leg goes along the body
            double fall = (d.Y + aside * Math.Sin(side)) / Math.Cos(side), ahead = Math.Abs(fall) < held ? Math.Sqrt(held * held - fall * fall) * (d.X < 0 ? -1 : 1) : 0;
            double swing = Math.Atan2(fall, ahead) - Math.Atan2(py, px);

            // Where the ground asks for more than a leg can do, it takes a few frames instead of one
            if (!double.IsNaN(leg.HipTurn))
            {
                double fastest = (2000 + 2400 * run) * Rad * dt;
                swing = leg.HipTurn + Math.Clamp(Math.IEEERemainder(swing - leg.HipTurn, 2 * Math.PI), -fastest, fastest);
                knee = leg.KneeTurn + Math.Clamp(Math.IEEERemainder(knee - leg.KneeTurn, 2 * Math.PI), -1.3 * fastest, 1.3 * fastest);
            }
            leg.HipTurn = swing; leg.KneeTurn = knee;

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
