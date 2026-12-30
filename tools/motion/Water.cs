using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    public static partial class Checks
    {
        /// <summary>Only swimming.</summary>
        public static int Swimming(string root) { var species = Species(root); Water(root, species); return End(species); }

        static void Water(string root, string[] species)
        {
            Console.WriteLine("\n14. In water. How far the body is tipped, nose up (degrees), how far the middle of the head is over the water (centimetres), how far a foot swings (share of the leg) and strokes in a second, resting, at 0.6 and at 1.5 blocks a second; then the largest step of a bone going in and coming out (degrees).");
            Each(species, s => Swims(root, s));
            Floats(); Bank(root);
        }

        /// <summary>
        /// Large creatures walk down a bank into water and stop at many places. The game tells from the height of the box a player
        /// aims at whether a creature swims (Entity.SwimmingOffsetY). It does so once, and does not change its mind again and again.
        /// </summary>
        static void Bank(string root)
        {
            const int water = 14; // the first block of air over the water
            foreach (var (s, grown) in new[] { ("bogstalker", 1.0), ("bogstalker", 1.3), ("quartzback", 1.33), ("mossback", 1.35), ("kilndrake", 1.35), ("chronofox", 1.0) })
            {
                float tall = (float)(grown * (double)JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", s + ".json")))["hitboxSize"]["y"]); int most = 0, going = 0; double where = 0;
                for (double stop = 14; stop < 23; stop += 0.25)
                {
                    float Top(int z) => 20 - Math.Max(0, z / 2);
                    var w = new Walker(root, s, z => Top(z)); var c = w.St.Creature; c.SelectionBox = new Cuboidf(-0.5f, 0, -0.5f, 0.5f, tall, 0.5f); Renderer(c);
                    w.Pos.SetPos(0.5, Top((int)stop - 4), stop - 4); w.St.Play("walk"); w.Speed = 1; int on = 0, off = 0; bool was = false;
                    for (int f = 0; f < 60 * 8; f++)
                    {
                        if (w.Speed > 0 && w.Pos.Z >= stop) { w.Speed = 0; w.St.Play("idle"); }
                        int at = (int)(w.Pos.Y + c.SwimmingOffsetY); c.Swimming = at < water && at >= Top((int)w.Pos.Z); c.FeetInLiquid = w.Pos.Y < water;
                        if (c.Swimming != was) { if (w.Speed > 0) on++; else off++; } was = c.Swimming;
                        w.Frame(Dt);
                    }
                    going = Math.Max(going, on); if (off > most) { most = off; where = stop; }
                }
                Say($"{s} at {grown} of its size goes down a bank into water: swims and stands in turn {going} times on the way and {most} times where it stops", going <= 3 && most <= 1);
            }
        }

        static void Swims(string root, string s)
        {
            var st = new Stage(root, s, true); if (st.Profile.IsFlyer) return;
            var def = JObject.Parse(File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "entities", s + ".json"))); float tall = (float)def["hitboxSize"]["y"];
            var body = st.Bones.First(b => b.ForElement.Name == "Body"); var head = st.Bones.First(b => b.ForElement.Name == "Head"); var feet = Feet(st);
            var all = st.Bones.ToList(); var was = new double[all.Count, 3]; double step = 0; string stepped = ""; var line = $"{s,-18}";
            st.Creature.SelectionBox = new Cuboidf(-0.3f, 0, -0.3f, 0.3f, tall, 0.3f);
            void Go(string clip, double speed, bool water, double seconds, Action each, bool watch)
            {
                st.Play(clip); st.Speed = speed; st.Creature.Swimming = st.Creature.FeetInLiquid = water;
                for (int f = 0; f < seconds * 60; f++)
                {
                    st.Creature.OnGround = !water; st.Frame(Dt);
                    for (int i = 0; i < all.Count; i++)
                    {
                        var b = all[i]; bool leg = Regex.IsMatch(b.ForElement.Name, "^(Leg|Paw)"); double[] now = { b.degX + b.degOffX, b.degY + b.degOffY, b.degZ + b.degOffZ };
                        for (int a = 0; a < 3; a++) { double d = Math.Abs(Math.IEEERemainder(now[a] - was[i, a], 360)); if (watch && !leg && d > step) { step = d; stepped = $"{b.ForElement.Name} after {f / 60.0:0.0} seconds of {clip}{(water ? " in water" : "")}"; } was[i, a] = now[a]; }
                    }
                    each?.Invoke();
                }
            }
            Go("walk", 1, false, 2, null, false);
            double legs = feet.Count == 0 ? 0 : st.Bones.First(b => Regex.IsMatch(b.ForElement.Name, "^Leg.._?(Upper)?$")).AnimModelMatrix[13];
            foreach (double speed in new[] { 0, 0.6, 1.5 })
            {
                double tip = 0, over = 0, near = 9, far = -9, turns = 0; int n = 0; string clip = speed == 0 ? "idle" : speed < 1 ? "walk" : st.Has("run") ? "run" : "walk";
                Go(clip, speed, true, 2, null, speed == 0);
                if (st.Rig.CurrentState != AetherFlowState.Swim) Fail($"{s}: in water the rig is in {st.Rig.CurrentState}");
                double last = 0; bool up = false;
                Go(clip, speed, true, 6, () =>
                {
                    n++; tip -= body.degZ + body.degOffZ;
                    var e = head.ForElement; var c = Mat4f.MulWithVec4(head.AnimModelMatrix, new[] { (float)(e.To[0] - e.From[0]) / 32, (float)(e.To[1] - e.From[1]) / 32, (float)(e.To[2] - e.From[2]) / 32, 1f });
                    over += c[1] + st.Rig.Lift - 0.66 * tall;
                    if (feet.Count == 0) return;
                    double at = 0.5 - feet[0].AnimModelMatrix[12]; near = Math.Min(near, at); far = Math.Max(far, at);
                    if (up != at > last) { up = at > last; if (up) turns++; } last = at;
                }, true);
                tip /= n; over = over / n * 100; double swing = legs == 0 ? 0 : (far - near) / legs;
                line += $"{tip,7:0.0}{over,6:0}{swing,7:0.00}{turns / 6,6:0.0}   ";
                if (tip < -4 || tip > 22) Fail($"{s}: in water its body is tipped by {tip:0} degrees at {speed} blocks a second");
                if (over < 0) Fail($"{s}: the middle of its head is {-over:0} centimetres under water at {speed} blocks a second");
                if (legs > 0 && (swing < 0.15 || turns / 6 is < 0.4 or > 4)) Fail($"{s}: at {speed} blocks a second in water a foot swings by {swing:0.00} of the leg, {turns / 6:0.0} times a second");
            }
            Go("walk", 1, false, 2, null, true);
            Go("run", 2, true, 1, null, true); // it stops at once: there is no ground to brake on
            for (int f = 0; f < 60; f++) { st.Speed = Math.Max(0, 2 - f / 6.0); st.Frame(Dt); if (st.Rig.CurrentState != AetherFlowState.Swim) { Fail($"{s}: it brakes in water as if there were ground: {st.Rig.CurrentState}"); break; } }
            line += $"{step,7:0.0}";
            if (step > 9) Fail($"{s}: going into the water or out of it a bone jumps by {step:0.0} degrees, {stepped}");
            Out.WriteLine(line);
        }

        /// <summary>The forces of the game on an animal that has stopped in water (PModuleGravity, PModuleInLiquid, PModuleMotionDrag), and ours.</summary>
        static void Floats()
        {
            foreach (int ticks in new[] { 20, 30, 60 })
            {
                double y = -3, motion = 0, dt = 1.0 / ticks, worst = 0, up = 0; double reached = -1;
                for (double t = 0; t < 20; t += dt)
                {
                    motion = EntityBehaviorAetherLocomotion.Float(motion, -y, dt);
                    motion -= GlobalConstants.GravityPerSecond * 0.33 * dt; motion *= Math.Pow(GlobalConstants.WaterDrag, dt * 33);
                    y += motion * 60 * dt; up = Math.Max(up, motion * 60);
                    if (reached < 0 && Math.Abs(y) < 0.1) reached = t; if (reached >= 0 && t > reached + 1) worst = Math.Max(worst, Math.Abs(y));
                }
                Say($"An animal that stops three blocks under water comes up in {reached:0.0} seconds, at most {up:0.0} blocks a second, and stays within {worst * 100:0} centimetres of its waterline, at {ticks} ticks", reached is > 1 and < 8 && worst < 0.1 && up < 1.5);
            }
        }
    }
}
