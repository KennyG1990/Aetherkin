using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    /// <summary>One creature: the shipped shape, the shipped clip settings, the engine's animator and the mod's rig.</summary>
    public sealed class Stage
    {
        public readonly string Species;
        public readonly AetherRigProfile Profile;
        public readonly EntityAgent Creature;
        public ClientAnimator Animator { get; private set; }
        public AetherProceduralRig Rig { get; private set; }
        public readonly List<ElementPose> Bones = new();
        readonly Shape shape;
        readonly string form;
        public Dictionary<int, AnimationJoint> Joints => shape.JointsById;
        readonly Dictionary<string, AnimationMetaData> metas = new();
        readonly Dictionary<string, AnimationMetaData> active;
        public double Speed, Yaw, TurnRate, Climb;

        public Stage(string root, string species, bool withRig, int elder = 0)
        {
            Species = species; form = species + elder;
            string assets = Path.Combine(root, "assets", "aetherkin");
            var shape = JObject.Parse(File.ReadAllText(Path.Combine(assets, "shapes", "entity", species + ".json"))).ToObject<Shape>();
            if (elder > 0) AetherElderMorphology.Apply(shape, species, elder, 2.5f);
            var def = JObject.Parse(File.ReadAllText(Path.Combine(assets, "entities", species + ".json")));
            foreach (JObject a in def["client"]["animations"])
            {
                var m = a.ToObject<AnimationMetaData>();
                metas[m.Code] = m.Init();
            }

            string cls = def["class"].ToString().Split('.').Last();
            var type = typeof(AetherProceduralRig).Assembly.GetType("Aetherkin." + cls, true);
            Creature = (EntityAgent)Activator.CreateInstance(type);
            Creature.Code = new AssetLocation("aetherkin", species);
            Creature.World = World.Client(Ground.With(_ => 4)); Creature.Pos.Y = 4;
            Creature.OnGround = true;
            Creature.IsRendered = true;
            // Without a world the engine answers with the server's behaviour list; an empty one is all the rig asks for.
            var side = new JsonObject[0];
            typeof(Entity).GetProperty("Properties").SetValue(Creature, new EntityProperties
            {
                Code = Creature.Code, Client = new EntityClientProperties(side, null), Server = new EntityServerProperties(side, null)
            });
            Creature.WatchedAttributes.SetFloat("aetherScale", 1f);
            Profile = (AetherRigProfile)type.GetMethod("CreateRigProfile", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(Creature, null);

            this.shape = shape;
            active = Creature.AnimManager.ActiveAnimationsByAnimCode;
            Load();
            if (withRig) Rig = new AetherProceduralRig(Creature.AnimManager, Creature, Profile);
        }

        // What the engine's AnimationCache keeps: every later creature of a species is handed the poses of the first one
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, List<ElementPose>> cachedPoses = new();

        /// <summary>As EntityAetherBase.OnTesselation, AnimationManager.LoadAnimator and AnimationCache.InitManager do it.</summary>
        void Load()
        {
            AetherClips.Smooth(shape);
            shape.InitForAnimations(null, Species, "head");
            foreach (var r in Animator?.Animations ?? Array.Empty<RunningAnimation>())
                if (r.Active && active.TryGetValue(r.Animation.Code, out var m)) m.StartFrameOnce = r.CurrentFrame;
            var shared = new ClientAnimator(() => 1.0, shape.Animations, shape.Elements, shape.JointsById);
            if (cachedPoses.TryGetValue(form, out var poses)) shared.RootPoses = poses; else cachedPoses[form] = shared.RootPoses;
            Creature.AnimManager.Animator = shared;
            // Entity.OnTesselation forgets the worked-out frames of a cloned shape; an elder's shape is one
            if (Animator != null) foreach (var a in shape.Animations) a.PrevNextKeyFrameByFrame = null;
            AetherClips.OwnPoses(Creature, shape);
            Animator = (ClientAnimator)Creature.AnimManager.Animator;
            Bones.Clear(); Collect(Animator.RootPoses);
        }

        /// <summary>A growth step: the shape is built again, with a new animator and a new rig.</summary>
        public void Rebuild() { Load(); Rig = new AetherProceduralRig(Creature.AnimManager, Creature, Profile, Rig); }

        void Collect(List<ElementPose> poses)
        {
            foreach (var p in poses) { Bones.Add(p); if (p.ChildElementPoses != null) Collect(p.ChildElementPoses); }
        }

        public bool Has(string clip) => metas.ContainsKey(clip) && Animator.GetAnimationState(clip) != null;

        /// <summary>Plays exactly these clips, as the entity's own behaviors would.</summary>
        public void Play(params string[] clips)
        {
            foreach (var k in active.Keys.Where(k => !clips.Contains(k)).ToArray()) active.Remove(k);
            foreach (var c in clips) if (!active.ContainsKey(c)) active[c] = metas[c];
        }

        /// <summary>The engine's order: the head controller first, then the animator (AnimationManager.OnClientFrame).</summary>
        public void Frame(float dt)
        {
            Yaw += TurnRate * dt;
            Creature.Pos.Yaw = (float)Yaw;
            double vx = Math.Sin(Yaw) * Speed, vz = Math.Cos(Yaw) * Speed;
            Creature.Pos.X += vx * dt; Creature.Pos.Y += Climb * dt; Creature.Pos.Z += vz * dt;
            Creature.Pos.Motion.Set(vx / 60, Climb / 60, vz / 60);
            Rig?.OnFrame(dt);
            Animator.OnFrame(active, dt);
        }

        public void Flight(float effort, string state)
        {
            Creature.WatchedAttributes.SetFloat("aetherFlightEffort", effort);
            Creature.WatchedAttributes.SetString("aetherFlightState", state);
        }

        /// <summary>What the player sees: clip angle plus the rig's offset, for one bone.</summary>
        public static Vec3f Shown(ElementPose p) => new(p.degX + p.degOffX, p.degY + p.degOffY, p.degZ + p.degOffZ);
        public static Vec3f Clip(ElementPose p) => new(p.degX, p.degY, p.degZ);
    }
}
