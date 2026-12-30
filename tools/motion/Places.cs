using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using V3 = Vintagestory.API.MathTools.Vec3d;

namespace Aetherkin.Motion
{
    /// <summary>
    /// One creature in a place. It is moved over the ground as the game moves it (EntityBehaviorControlledPhysics): a step holds it
    /// until it is lifted high enough, 4.2 blocks a second and not on the ground meanwhile. Over an edge it falls.
    /// </summary>
    public sealed class Walker
    {
        const double Rises = 4.2, Falls = 22, Highest = 1.13;

        public readonly Stage St;
        public readonly System.Func<int, float> Top;
        readonly double half;
        double falls;

        /// <summary>Forward, in blocks per second, where nothing is in the way.</summary>
        public double Speed;

        public Walker(string root, string species, System.Func<int, float> top)
        {
            St = new Stage(root, species, true); Top = top;
            var def = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(root, "assets", "aetherkin", "entities", species + ".json")));
            half = ((double?)(def["hitboxSize"] ?? def["collisionBoxSize"])?["x"] ?? 0.7) / 2;
            St.Creature.World = World.Client(Ground.With(top)); St.Creature.Pos.SetPos(0.5, top(0), 0.5);
            St.Creature.CollisionBox = new Cuboidf(-(float)half, 0, -(float)half, (float)half, 1, (float)half);
        }

        public EntityPos Pos => St.Creature.Pos;

        /// <summary>How high the middle of the drawn creature stands.</summary>
        public double Shown => Pos.Y + St.Rig.Lift;

        /// <summary>The highest ground under its box.</summary>
        double Under(double z) { double most = double.MinValue; for (int i = (int)Math.Floor(z - half); i <= (int)Math.Floor(z + half); i++) most = Math.Max(most, Top(i)); return most; }

        public void Frame(double dt)
        {
            double next = Under(Pos.Z + Speed * dt), up = 0; bool goes = true;
            if (next > Pos.Y + 1e-6)
            {
                goes = false; falls = 0;
                if (next <= Pos.Y + Highest) { up = Rises; Pos.Y = Math.Min(next, Pos.Y + Rises * dt); }
            }
            else if (Pos.Y > next + 1e-6) { falls += Falls * dt; Pos.Y = Math.Max(next, Pos.Y - falls * dt); if (Pos.Y <= next) falls = 0; }
            St.Creature.OnGround = up == 0 && Pos.Y <= next + 1e-6;
            St.Speed = goes ? Speed : 0; St.Climb = 0; St.Frame((float)dt);
            Pos.Motion.Y = (up - falls) / 60;
        }

        /// <summary>
        /// Points all over every part that is seen, over the ground under them. A point in the ground counts as deep as it is far from
        /// the air, which may be before a step and not over it.
        /// </summary>
        public IEnumerable<(string Part, double Over)> Points()
        {
            double tilt = St.Rig.Tilt * Math.PI / 180, cos = Math.Cos(tilt), sin = Math.Sin(tilt);
            foreach (var bone in St.Bones)
            {
                var e = bone.ForElement; if (e.FacesResolved == null || e.FacesResolved.All(f => f is not { Enabled: true })) continue;
                for (int i = 0; i < 125; i++)
                {
                    var c = Mat4f.MulWithVec4(bone.AnimModelMatrix, new[] { i % 5 * (float)(e.To[0] - e.From[0]) / 64, i / 5 % 5 * (float)(e.To[1] - e.From[1]) / 64, i / 25 * (float)(e.To[2] - e.From[2]) / 64, 1f });
                    double ahead = 0.5 - c[0], y = c[1];
                    double far = ahead * cos - y * sin, high = ahead * sin + y * cos;
                    double at = Pos.Z + far, level = Shown + high, over = level - Top((int)Math.Floor(at));
                    if (over < 0)
                        foreach (int way in new[] { -1, 1 })
                            if (level > Top((int)Math.Floor(at) + way) - 0.03) over = Math.Max(over, way < 0 ? Math.Floor(at) - at : at - Math.Floor(at) - 1);
                    yield return (e.Name, over);
                }
            }
        }
    }

    public static partial class Checks
    {
        /// <summary>Off a ledge of four blocks the body falls with the creature. It neither stays behind in the air nor snaps down.</summary>
        static void Ledge(string root, string s)
        {
            if (Flies(root, s)) return;
            string line = $"{s,-18}";
            foreach (string gait in new[] { "walk", "run" })
            {
                var w = new Walker(root, s, z => z < 6 ? 8 : 4); if (!w.St.Has(gait)) return;
                w.Speed = Math.Max(0.6, Body.Pace(root, s, gait)); w.St.Play(gait);
                double last = double.NaN, snaps = 0, most = 0;
                for (int f = 0; f < 60 * 30 && w.Pos.Z < 10; f++)
                {
                    w.Frame(Dt); double lift = w.St.Rig.Lift;
                    if (!double.IsNaN(last)) snaps = Math.Max(snaps, Math.Abs(lift - last));
                    last = lift; if (w.Pos.Y < 7 && w.Pos.Y > 4.8) most = Math.Max(most, Math.Abs(lift));
                }
                line += $"{most * 100,8:0}{snaps * 100,8:0}";
                if (snaps > 0.15) Fail($"{s}: off a ledge the body snaps by {snaps:0.00} blocks in a frame, {gait}");
                if (most > 0.5) Fail($"{s}: off a ledge the body hangs {most:0.00} blocks behind, {gait}");
            }
            Out.WriteLine(line);
        }

        static bool Flies(string root, string s) => new Stage(root, s, false).Profile.IsFlyer;

        /// <summary>A creature that dies on a stair or a hill lies on its edges, as steep as they are.</summary>
        static void DeadOnSlope(string root, string s)
        {
            string line = $"{s,-18}"; bool flies = Flies(root, s);
            foreach (var (kind, top) in new (string, System.Func<int, float>)[] { ("level ground", _ => 8), ("a hill", z => 8 + MathF.Floor(z / 3f)), ("a hill down", z => 40 - MathF.Floor(z / 3f)), ("a stair", z => 8 + z) })
            {
                double worst = 9, best = 9; string part = "";
                foreach (double where in new[] { 6.2, 6.7, 7.4 })
                {
                    var w = new Walker(root, s, top); w.St.Play(w.St.Has("walk") ? "walk" : "hover"); w.Speed = flies ? 0 : 1;
                    if (flies) w.Pos.SetPos(0.5, top((int)where), where); else for (int f = 0; f < 60 * 20 && w.Pos.Z < where; f++) w.Frame(Dt);
                    w.Speed = 0; w.St.Creature.WatchedAttributes.SetInt("entityDead", 1); typeof(Entity).GetProperty("Alive").SetValue(w.St.Creature, false); w.St.Play("die");
                    for (int f = 0; f < 240; f++) w.Frame(Dt);
                    var low = w.Points().Where(c => !c.Part.StartsWith("Whisker")).OrderBy(c => c.Over).First(); // hair may hang into a step
                    if (low.Over < worst) { worst = low.Over; part = low.Part; }
                    best = Math.Min(best, -low.Over);
                }
                line += $"{worst,8:0.00}{-best,7:0.00}";
                if (kind is "level ground" && (worst < -0.08 || -best > 0.08)) Fail($"{s}: dead on level ground its lowest part, {part}, is {worst:0.00} over it");
                if (kind is not "level ground" && (worst < -0.35 || -best > 0.45)) Fail($"{s}: dead on {kind} its lowest part, {part}, is between {worst:0.00} and {-best:0.00} over the ground");
            }
            Out.WriteLine(line);
        }

        /// <summary>
        /// The game draws a creature where the rig says, and a player aims at it there. The mount somebody rides themselves is drawn
        /// under their camera: its feet stand still there and not at its position.
        /// </summary>
        static void DrawnThere(string root)
        {
            var w = new Walker(root, "bogstalker", z => 8 + Math.Clamp(z - 3, 0, 9)); var c = w.St.Creature;
            c.SelectionBox = new Cuboidf(-0.5f, 0, -0.5f, 0.5f, 1.3f, 0.5f);
            var renderer = Renderer(c);
            w.Speed = 1; w.St.Play("walk"); double off = 0, most = 0;
            for (int f = 0; f < 60 * 9; f++)
            {
                w.Frame(Dt); var drawn = Mat4f.Create(); renderer.Shift(drawn); float lift = drawn[13];
                off = Math.Max(off, Math.Abs(lift - w.St.Rig.Lift) + Math.Abs(c.SelectionBox.Y1 - lift) + Math.Abs(c.SelectionBox.Y2 - 1.3 - lift)); most = Math.Max(most, Math.Abs(lift));
            }
            Say($"The renderer and the box a player aims at follow the body, up to {most:0.00} blocks, within {off:0.000}", off < 0.002 && most > 0.2);

            // Dead on a stair the drawn body has the slope the rig says, walkers and flyers
            foreach (string s in new[] { "bogstalker", "prismwyvern" })
            {
                var d = new Walker(root, s, z => 8 + z); d.Pos.SetPos(0.5, 14, 6.5); var dead = d.St.Creature; dead.SelectionBox = new Cuboidf(-0.5f, 0, -0.5f, 0.5f, 1.3f, 0.5f); var draws = Renderer(dead);
                Dies(d); for (int f = 0; f < 240; f++) d.Frame(Dt);
                var drawn = Mat4f.Create(); draws.Shift(drawn); double a = d.St.Rig.Tilt * Math.PI / 180, wrong = 0;
                foreach (float x in new[] { -1f, 2f })
                {
                    var p = Mat4f.MulWithVec4(drawn, new[] { x, 0.3f, 0.5f, 1f }); double ahead = 0.5 - x;
                    wrong = Math.Max(wrong, Math.Abs(0.5 - p[0] - (ahead * Math.Cos(a) - 0.3 * Math.Sin(a))) + Math.Abs(p[1] - d.St.Rig.Lift - (ahead * Math.Sin(a) + 0.3 * Math.Cos(a))));
                }
                typeof(Entity).GetProperty("Alive").SetValue(dead, true); dead.WatchedAttributes.SetInt("entityDead", 0); d.St.Play(d.St.Has("walk") ? "walk" : "hover"); for (int f = 0; f < 240; f++) d.Frame(Dt);
                var up = Mat4f.Create(); draws.Shift(up);
                Say($"{s} lies on a stair as it is drawn, tipped by {a * 180 / Math.PI:0} degrees, within {wrong:0.000} blocks, and stands up level", Math.Abs(a) > 0.3 && wrong < 0.002 && Math.Abs(up[1]) < 0.001);
            }

            var st = new Stage(root, "bogstalker", true) { Speed = 3.2 }; st.Play("walk"); var feet = Feet(st); var rides = new Rider(st.Creature);
            var was = new V3[feet.Count]; double slides = 0; int seen = 0; double camera = 0.5;
            st.Creature.Pos.SetPos(0.5, 4, 0.5);
            for (int f = 0; f < 60 * 6; f++)
            {
                // The position comes in jerks of three frames, the camera moves evenly
                camera += 3.2 * Dt; st.Speed = f % 3 == 0 ? 9.6 : 0; rides.CameraAt(0.5, 4, camera); st.Frame(Dt);
                for (int i = 0; i < feet.Count; i++)
                {
                    var e = feet[i].ForElement; var m = Mat4f.MulWithVec4(feet[i].AnimModelMatrix, new[] { (float)(e.To[0] - e.From[0]) / 32, 0, (float)(e.To[2] - e.From[2]) / 32, 1f });
                    var at = new V3(m[2], m[1], camera + 0.5 - m[0]);
                    if (f > 120 && at.Y < 0.02 && was[i].Y < 0.02) { slides += Math.Abs(at.Z - was[i].Z) + Math.Abs(at.X - was[i].X); seen++; }
                    was[i] = at;
                }
            }
            Say($"The feet of a mount its rider sees stand still: they move {slides / Math.Max(1, seen) * 100:0.00} centimetres in a frame", seen > 100 && slides / seen < 0.004);
        }

        static AetherShapeRenderer Renderer(EntityAgent c)
        {
            var renderer = (AetherShapeRenderer)RuntimeHelpers.GetUninitializedObject(typeof(AetherShapeRenderer));
            for (var t = typeof(AetherShapeRenderer); t != null; t = t.BaseType) t.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly)?.SetValue(renderer, c);
            c.Properties.Client.Renderer = renderer;
            return renderer;
        }

        static void Dies(Walker w)
        {
            w.Speed = 0; w.St.Creature.WatchedAttributes.SetInt("entityDead", 1); typeof(Entity).GetProperty("Alive").SetValue(w.St.Creature, false); w.St.Play("die");
        }

        /// <summary>Somebody digs the ground away under one end of a dead creature: it comes down there.</summary>
        static void Digs(string root)
        {
            double most = 0;
            foreach (int from in new[] { 5, 6, 7 }) // where the middle of the lying body is depends on the species
            {
                bool dug = false; var w = new Walker(root, "bogstalker", z => dug && z >= from ? 7 : 8); w.Pos.SetPos(0.5, 8, 6.5); Dies(w);
                for (int f = 0; f < 300; f++) w.Frame(Dt);
                double before = w.St.Rig.Tilt; dug = true;
                for (int f = 0; f < 150; f++) w.St.Frame(Dt);
                most = Math.Max(most, Math.Abs(w.St.Rig.Tilt - before));
            }
            Say($"The ground is dug away under one end of a dead creature: it tips by {most:0} degrees", most > 5);
        }

        /// <summary>On a stair the body takes the same way at 20 frames a second as at 60.</summary>
        static void SlowStairs(string root)
        {
            double worst = 0; string where = "";
            foreach (string s in new[] { "bogstalker", "chronofox", "bramblekit" })
            {
                double[] Way(int fps)
                {
                    var w = new Walker(root, s, z => 8 + Math.Clamp(z - 4, 0, 8)); w.Speed = 1; w.St.Play("walk"); var at = new double[60];
                    for (int f = 0; f < 14 * fps; f++) { w.Frame(1.0 / fps); int i = (int)Math.Round((w.Pos.Z - 0.5) * 4); if (i < 60 && Math.Abs(w.Pos.Z - 0.5 - i / 4.0) < 0.03) at[i] = w.Shown; }
                    return at;
                }
                var quick = Way(60); var slow = Way(20);
                for (int i = 8; i < 55; i++) if (quick[i] != 0 && slow[i] != 0 && Math.Abs(quick[i] - slow[i]) > worst) { worst = Math.Abs(quick[i] - slow[i]); where = $"{s} after {i / 4.0:0.0} blocks"; }
            }
            Say($"On a stair the body goes the same way at 20 frames a second as at 60, within {worst:0.00} blocks, {where}", worst < 0.15);
        }

        /// <summary>Just enough of a player who sits on a creature: a camera and a seat right at the creature.</summary>
        sealed class Rider
        {
            const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            readonly EntityPlayer body = (EntityPlayer)RuntimeHelpers.GetUninitializedObject(typeof(EntityPlayer));

            public Rider(EntityAgent mount)
            {
                static void Put(object o, string name, object value)
                {
                    for (var t = o.GetType(); t != null; t = t.BaseType)
                        if ((t.GetField(name, Any) ?? t.GetField($"<{name}>k__BackingField", Any)) is { } f) { f.SetValue(o, value); return; }
                    throw new InvalidOperationException($"The game has no {name} any more");
                }
                var under = Flights.Answers.To<IMountable>((m, _) => m == "get_Position" ? mount.Pos : null);
                var seat = Flights.Answers.To<IMountableSeat>((m, _) => m switch { "get_SeatPosition" => mount.Pos, "get_MountSupplier" => under, "get_Entity" => mount, _ => null });
                Put(body, "MountedOn", seat); Put(body, "CameraPos", new V3());
                var lib = Assembly.Load("VintagestoryLib");
                object player = RuntimeHelpers.GetUninitializedObject(lib.GetType("Vintagestory.Client.NoObf.ClientPlayer", true)), data = RuntimeHelpers.GetUninitializedObject(lib.GetType("Vintagestory.Client.NoObf.ClientWorldPlayerData", true));
                Put(data, "entityplayer", body); Put(player, "worlddata", data);
                var world = Flights.Answers.To<IClientWorldAccessor>((m, _) => m == "get_Player" ? player : null);
                mount.Api = Flights.Answers.To<ICoreClientAPI>((m, _) => m == "get_World" ? world : null);
            }

            public void CameraAt(double x, double y, double z) => body.CameraPos.Set(x, y, z);
        }
    }
}
