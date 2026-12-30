using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// What an animal on land does with its own family: it keeps close to the others, and it plays. It creeps
    /// up on somebody's tail, pounces on it, darts off and starts again. Two that do so to each other chase each other.
    /// It only says where the body goes; how it gets there is up to its weight and its legs.
    /// </summary>
    public sealed class AetherCompany
    {
        const double Sees = 48;                    // blocks
        const double Strays = 8, Parts = 14;       // farther from the others than that, a young or a grown one goes to them
        const double Asks = 3;                     // seconds between two looks round; everybody shares one list
        const string ListKey = "aetherkin.company";

        sealed class Families { public double At = double.MinValue; public readonly Dictionary<string, List<EntityBehaviorAetherEcology>> Of = new(); }
        enum Game { None, Creeps, Pounces, Darts, Waits }

        readonly Entity entity;
        readonly string family;
        readonly bool together, plays, young;
        readonly AetherGroundProfile legs; // each species at its own pace
        Entity with, own; // whom it is busy with, and to whom it belongs
        Game game;
        int rounds;
        double left, step, nearest = double.MaxValue, stuck, apart, nextGame, nextWalk;
        Vec3d spot;

        /// <param name="together">It keeps close to the others of its family.</param>
        /// <param name="plays">It plays. With most families only the young do.</param>
        public AetherCompany(Entity entity, string family, bool together, bool plays, bool young)
        {
            this.entity = entity; this.family = family; this.together = together; this.plays = plays; this.young = young;
            legs = AetherGroundProfile.ForSpecies(entity.Code.Path, 100, 1);
            nextGame = Now + 20 + 100 * entity.World.Rand.NextDouble();
        }

        public string Family => family;
        public bool Plays => game != Game.None;
        double Now => entity.World.ElapsedMilliseconds / 1000.0;
        EntityBehaviorAetherLocomotion Body => entity.GetBehavior<EntityBehaviorAetherLocomotion>();

        /// <summary>Goes to the others when it has strayed too far from them.</summary>
        public bool Misses()
        {
            if (!together || Now < nextWalk) return false;
            // It stays with the one it has, also when a stranger is closer
            if (own is not { Alive: true, State: EnumEntityState.Active } || own.Pos.Dimension != entity.Pos.Dimension || Far(own) > 1.5 * Sees) own = Nearest(Sees, grown: true) ?? (young ? Nearest(Sees, grown: false) : null);
            with = own;
            return with != null && Far(with) > (young ? Strays : Parts);
        }

        /// <summary>In the mood for a game, with somebody near.</summary>
        public bool WantsToPlay()
        {
            if (!plays || Now < nextGame) return false;
            with = entity.World.Rand.NextDouble() < 0.6 ? Nearest(12, grown: false) ?? Nearest(12, grown: true) : Nearest(12, grown: true) ?? Nearest(12, grown: false);
            return with != null;
        }

        /// <summary>It walks to the others.</summary>
        /// <returns>Whether it is with them, or gives up.</returns>
        public bool Joins(double seconds)
        {
            if (with is not { Alive: true } && (with = Nearest(Sees, true) ?? Nearest(Sees, false)) == null) return true;
            double far = Far(with), near = young ? 3 : 5;
            if (far < nearest - 0.25) { nearest = far; stuck = 0; } else stuck += seconds;
            if (far > near + 1 && far < Sees * 1.5 && stuck < 12) { Body?.SetAutonomousTarget(with.Pos.XYZ, legs.WalkSpeedBps * (far > 12 ? young ? 1.2 : 0.95 : young ? 0.75 : 0.6), 2.6, near); return false; }
            nextWalk = Now + (stuck < 12 ? 6 : 60); // where it cannot get through, it does not try at once again
            Ends();
            return true;
        }

        /// <summary>It plays. The game itself goes on in <see cref="Step"/>.</summary>
        /// <returns>Whether the game is over.</returns>
        public bool PlaysOn()
        {
            if (game != Game.None) return false;
            if (rounds != 0) { Ends(); return true; }
            if (with is not { Alive: true } && !WantsToPlay()) return true;
            rounds = 3 + entity.World.Rand.Next(4);
            Next(Game.Creeps, 4);
            AetherVocalizer.EmitCall(entity, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 6.0);
            return false;
        }

        /// <summary>Whatever it did with the others is over.</summary>
        public void Ends()
        {
            if (game != Game.None || rounds != 0) nextGame = Now + 100 + 240 * entity.World.Rand.NextDouble();
            if (game != Game.None) Body?.ClearAutonomousTarget();
            game = Game.None; rounds = 0; nearest = double.MaxValue; stuck = 0;
        }

        /// <summary>One moment of the game, five times in a second.</summary>
        public void Step(double dt)
        {
            if (game == Game.None) return;
            left -= dt; step -= dt;
            if (step > 0) return;
            step = 0.2;
            var body = Body;
            if (body == null || with is not { Alive: true } || entity.Swimming || (apart = Far(with)) > 20 || EntityBehaviorAetherLocomotion.InTrouble(entity)) { game = Game.None; body?.ClearAutonomousTarget(); return; }
            // The tail tip of the other one
            double back = 0.5 * Length(with), yaw = with.Pos.Yaw;
            var tail = new Vec3d(with.Pos.X - Math.Sin(yaw) * back, with.Pos.Y, with.Pos.Z - Math.Cos(yaw) * back);
            double far = Far(tail);
            // From the front it goes round the other one to get at the tail
            double fx = Math.Sin(yaw), fz = Math.Cos(yaw), dx = entity.Pos.X - with.Pos.X, dz = entity.Pos.Z - with.Pos.Z;
            var aim = tail;
            if (dx * fx + dz * fz > -0.5 * back && apart < back + 2.5)
            {
                double beside = (dx * fz - dz * fx < 0 ? -1 : 1) * (0.5 * Length(entity) + 0.8);
                aim = new Vec3d(with.Pos.X + fz * beside - fx * back * 0.6, with.Pos.Y, with.Pos.Z - fx * beside - fz * back * 0.6);
            }
            switch (game)
            {
                case Game.Creeps:
                    if (far < 3.2 || left <= 0) Next(Game.Pounces, 1.6);
                    else body.SetAutonomousTarget(aim, legs.WalkSpeedBps * (far > 5 ? 1.15 : 0.45), 0.6, 0.4);
                    break;
                case Game.Pounces:
                    // It touches the other one and does not run through it
                    if (far < 0.8 || apart < 0.7 * back + 0.25 * Length(entity) || left <= 0) { spot = Spot(); Next(Game.Darts, 2.4); }
                    else body.SetAutonomousTarget(aim, Math.Min(5.5, 0.77 * legs.SprintSpeedBps), 0.6, 0.3);
                    break;
                case Game.Darts:
                    if (spot == null || Far(spot) < 0.9 || left <= 0) { body.ClearAutonomousTarget(); if (--rounds <= 0) { rounds = -1; game = Game.None; } else Next(Game.Waits, 0.6 + 1.6 * entity.World.Rand.NextDouble()); }
                    else body.SetAutonomousTarget(spot, Math.Min(5.0, 0.7 * legs.SprintSpeedBps), 0.6, 0.5);
                    break;
                case Game.Waits:
                    body.Faces(with.Pos.X - entity.Pos.X, with.Pos.Z - entity.Pos.Z);
                    if (left <= 0) Next(Game.Creeps, 4);
                    break;
            }
        }

        static double Length(Entity e) => e.GetBehavior<EntityBehaviorAetherGrowth>()?.EstimatedLengthBlocks ?? 1.5;

        void Next(Game next, double seconds) { game = next; left = seconds; }

        /// <summary>Somewhere round the other one where it can run to: level ground, no water.</summary>
        Vec3d Spot()
        {
            var rand = entity.World.Rand; var blocks = entity.World.BlockAccessor; var at = new BlockPos(entity.Pos.Dimension);
            for (int i = 0; i < 6; i++)
            {
                // Away from the other one, to either side
                double way = Math.Atan2(entity.Pos.X - with.Pos.X, entity.Pos.Z - with.Pos.Z) + (rand.NextDouble() - 0.5) * 3, far = 3.5 + 3 * rand.NextDouble(), x = with.Pos.X + Math.Sin(way) * far, z = with.Pos.Z + Math.Cos(way) * far;
                for (int up = 1; up >= -1; up--)
                {
                    at.Set((int)Math.Floor(x), (int)Math.Floor(entity.Pos.Y) + up, (int)Math.Floor(z));
                    if (blocks.GetBlock(at, BlockLayersAccess.Fluid).IsLiquid() || blocks.GetBlock(at).CollisionBoxes is { Length: > 0 }) continue;
                    at.Y--;
                    if (blocks.GetBlock(at).CollisionBoxes is { Length: > 0 }) return new Vec3d(x, at.Y + 1, z);
                }
            }
            return null;
        }

        double Far(Entity e) => Math.Sqrt(Math.Pow(e.Pos.X - entity.Pos.X, 2) + Math.Pow(e.Pos.Z - entity.Pos.Z, 2));
        double Far(Vec3d p) => Math.Sqrt(Math.Pow(p.X - entity.Pos.X, 2) + Math.Pow(p.Z - entity.Pos.Z, 2));

        Entity Nearest(double within, bool grown)
        {
            Entity best = null;
            foreach (var other in Kin())
            {
                var e = other.entity;
                if (e == entity || !e.Alive || other.IsJuvenile == grown || e.Pos.Dimension != entity.Pos.Dimension || Math.Abs(e.Pos.Y - entity.Pos.Y) > 12) continue;
                double far = Far(e);
                if (far < within) { within = far; best = e; }
            }
            return best;
        }

        /// <summary>Everybody of its family who is about.</summary>
        List<EntityBehaviorAetherEcology> Kin()
        {
            var cache = entity.Api.ObjectCache;
            if (!cache.TryGetValue(ListKey, out var kept) || kept is not Families all) cache[ListKey] = all = new Families();
            if (Now - all.At > Asks || Now < all.At)
            {
                all.At = Now; all.Of.Clear();
                foreach (var e in entity.World is Vintagestory.API.Server.IServerWorldAccessor server ? server.LoadedEntities.Values : Array.Empty<Entity>())
                {
                    if (e.Code?.Domain != "aetherkin" || e.GetBehavior<EntityBehaviorAetherEcology>() is not { Company.Family: { } name } eco) continue;
                    if (!all.Of.TryGetValue(name, out var list)) all.Of[name] = list = new();
                    list.Add(eco);
                }
            }
            return all.Of.TryGetValue(family, out var kin) ? kin : new();
        }
    }
}
