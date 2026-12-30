using System;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// What an animal on land makes of an order of the simulation. It walks to its food, eats until it is full and stays about
    /// for a while, and then the simulation decides anew. Or it lies down and rests until the order is over.
    /// </summary>
    public sealed class AetherErrand
    {
        /// <summary>Blocks per second, seconds, and hunger stilled in a second of eating (1 is all of it).</summary>
        const double Walks = 2.1, LooksUp = 12, Meal = 8, Gives = 0.03;

        readonly Entity entity;
        string order = "";
        double until, nearest, stuck, ate, stays;
        BlockPos grazes; // the plant that it eats
        double restsUntil, calmAt;
        Vec3d place;
        double within;
        enum Step { Walks, There, Done }
        Step step;

        public AetherErrand(Entity entity) => this.entity = entity;

        double Now => entity.World.ElapsedMilliseconds / 1000.0;

        /// <summary>What its body does now because of the order: the clip `sit` or `eat`, or nothing.</summary>
        public string Clip
        {
            get
            {
                if (entity.Swimming || entity.FeetInLiquid || Now < calmAt || EntityBehaviorAetherLocomotion.InTrouble(entity)) return null;
                if (order == "roost" || order == "" && Now < restsUntil) return "sit";
                if (step != Step.There) return null;
                return order == "forage" ? "eat" : order == "visit_village_hearth" ? "sit" : null;
            }
        }

        /// <summary>It has done what it was told, and does what it likes.</summary>
        public bool Strolls => step == Step.Done || step == Step.There && Clip == null;

        /// <summary>It is where it was sent. Who rests is there as soon as it lies.</summary>
        public bool Arrived => order == "roost" ? Clip == "sit" : step != Step.Walks;

        /// <summary>Somebody hurt it: it does not lie down again at once.</summary>
        public void Startled() => calmAt = Now + LooksUp;

        /// <summary>No order. At once when its owner calls or somebody rides it; else it rises when no new order comes.</summary>
        public void Nothing(bool atOnce = false)
        {
            if (atOnce) restsUntil = 0;
            order = "";
        }

        /// <summary>It carries out its order for that many seconds.</summary>
        /// <param name="home">The place it does not leave farther than that, or nothing.</param>
        /// <param name="hungry">Its hunger, from 0 to 1 when it is full; what it eats is added.</param>
        /// <returns>Whether it is done, before the time of the order is over.</returns>
        public bool Tick(string what, Vec3d target, double ends, double seconds, string[] diet, Vec3d home, double near, ref float hungry)
        {
            var loco = entity.GetBehavior<EntityBehaviorAetherLocomotion>();
            if (what != order || ends != until) Begin(what, target, ends, diet, home, near);
            if (EntityBehaviorAetherLocomotion.InTrouble(entity)) { stuck = 0; nearest = double.MaxValue; return false; } // first things first
            if (what == "roost")
            {
                // The next order comes a few seconds after this one ends. Meanwhile it does not get up and lie down again.
                restsUntil = Now + LooksUp;
                loco?.ClearAutonomousTarget();
                return false;
            }
            switch (step)
            {
                case Step.Walks:
                    double dx = place.X - entity.Pos.X, dz = place.Z - entity.Pos.Z, far = Math.Sqrt(dx * dx + dz * dz);
                    if (far < nearest - 0.25) { nearest = far; stuck = 0; } else stuck += seconds;
                    // Something is in its way: it takes what it finds here
                    if (far <= within + 0.4 || stuck > 8) { step = Step.There; if (far > within + 1.5) grazes = null; loco?.ClearAutonomousTarget(); }
                    else loco?.SetAutonomousTarget(place, Walks, 2.6, within);
                    break;
                case Step.There when what == "forage":
                    // It eats when its body does. Something that keeps it from eating for long does not keep it hungry for ever.
                    if (entity.GetBehavior<EntityBehaviorTaskAI>()?.TaskManager.IsTaskActive<AiTaskAetherStay>() == false) { stuck += seconds; if (stuck < 30) break; }
                    ate += seconds;
                    float before = hungry;
                    hungry = (float)Math.Min(1, hungry + seconds * Gives);
                    if (hungry > before) entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(hungry - before);
                    if (ate >= Meal && grazes != null) { PlantLife.Graze(entity.World, grazes); grazes = null; }
                    if (ate >= Meal && hungry >= 0.995f) { step = Step.Done; stays = 12 + entity.World.Rand.NextDouble() * 30; }
                    break;
                case Step.Done:
                    // Full, it does for a while what it likes
                    stays -= seconds;
                    if (stays > 0) break;
                    Nothing();
                    return true;
            }
            return false;
        }

        void Begin(string what, Vec3d target, double ends, string[] diet, Vec3d home, double near)
        {
            order = what; until = ends; step = Step.Walks; stuck = ate = 0; grazes = null; nearest = double.MaxValue; restsUntil = 0;
            place = target; within = 2;
            double away = Math.Sqrt(Math.Pow(entity.Pos.X - target.X, 2) + Math.Pow(entity.Pos.Z - target.Z, 2));
            if (what == "avoid_village") place = away < 0.1 ? target.AddCopy(24, 0, 0) : new Vec3d(entity.Pos.X + (entity.Pos.X - target.X) / away * 24, entity.Pos.Y, entity.Pos.Z + (entity.Pos.Z - target.Z) / away * 24);
            if (what == "visit_village_hearth") within = 3;
            if (what != "forage") return;
            // Its mouth reaches the ground a little less than half its length before the middle of its body
            within = Math.Max(0.5, 0.42 * (entity.GetBehavior<EntityBehaviorAetherGrowth>()?.EstimatedLengthBlocks ?? 1.5));
            var food = Food(entity.World.BlockAccessor, target, entity.Pos.Dimension, diet, home, near); place = food ?? target;
            grazes = food == null ? null : new BlockPos((int)Math.Floor(food.X), (int)Math.Floor(food.Y), (int)Math.Floor(food.Z), entity.Pos.Dimension);
        }

        /// <summary>The nearest thing it eats around a place, or nothing. What stands in the water it leaves alone.</summary>
        public static Vec3d Food(IBlockAccessor blocks, Vec3d around, int dimension, string[] diet, Vec3d home = null, double near = 0)
        {
            var wants = diet.SelectMany(d => d switch
            {
                "berry" or "fruit" => new[] { "fruitingbush" },
                "mushroom" => new[] { "mushroom" },
                "flower" or "honey" => new[] { "flower" },
                "vegetable" => new[] { "herb", "tallgrass", "fern" },
                "cattail" or "peat" => new[] { "tallplant", "reedpapyrus" },
                "cactus" => new[] { "barrelcactus" },
                "quartz" or "clearquartz" or "stone" or "charcoal" or "coal" => new[] { "loosestones", "looseores", "looseflints" },
                "resin" => new[] { "tallgrass", "fern" },
                _ => Array.Empty<string>()
            }).Distinct().ToArray();
            if (wants.Length == 0) return null;
            Vec3d best = null; double least = double.MaxValue;
            var at = new BlockPos((int)Math.Floor(around.X), (int)Math.Floor(around.Y), (int)Math.Floor(around.Z), dimension);
            blocks.WalkBlocks(at.AddCopy(-7, -3, -7), at.AddCopy(7, 3, 7), (block, x, y, z) =>
            {
                if (block.Id == 0 || block.Code == null) return;
                string path = block.Code.Path; double off = Math.Pow(x + 0.5 - around.X, 2) + Math.Pow(z + 0.5 - around.Z, 2);
                if (off < least && (block.Code.Domain == "aetherkin" && (path.StartsWith("aetherflora", StringComparison.Ordinal) || block is IAetherPlant { Life: { IsRipe: true, Tall: false } }) || Array.Exists(wants, w => path.StartsWith(w, StringComparison.Ordinal)))) 
                {
                    if (home != null && Math.Pow(x + 0.5 - home.X, 2) + Math.Pow(z + 0.5 - home.Z, 2) > near * near) return;
                    if (blocks.GetBlock(new BlockPos(x, y, z, dimension), BlockLayersAccess.Fluid).IsLiquid()) return;
                    least = off; best = new Vec3d(x + 0.5, y, z + 0.5);
                }
            });
            return best;
        }
    }

    /// <summary>
    /// It stays where it is and rests or eats, as its errand says. This is a task like those of the game, so everything
    /// urgent comes before it: to flee, to defend itself, to get out of the water.
    /// </summary>
    public sealed class AiTaskAetherStay : AiTaskBase
    {
        public const string Code = "aetherstay";
        public AetherErrand Errand { get; init; }
        string clip;

        public AiTaskAetherStay(EntityAgent entity, JsonObject task, JsonObject ai) : base(entity, task, ai) => Priority = 1.4f;

        public override bool ShouldExecute() => entity.OnGround && Errand.Clip != null;

        public override void StartExecute()
        {
            base.StartExecute();
            pathTraverser.Stop();
            entity.Controls.WalkVector.Set(0, 0, 0);
            entity.AnimManager.StartAnimation(clip = Errand.Clip);
        }

        public override bool ContinueExecute(float dt) => Errand.Clip == clip;

        public override void FinishExecute(bool cancelled)
        {
            base.FinishExecute(cancelled);
            entity.AnimManager.StopAnimation(clip);
        }

        public override void OnEntityHurt(DamageSource source, float damage) => Errand.Startled();
    }

    /// <summary>It runs from whoever comes close, but not from a player who sneaks up with something it eats.</summary>
    public sealed class AiTaskAetherShy : AiTaskFleeEntity
    {
        public AiTaskAetherShy(EntityAgent entity, JsonObject task, JsonObject ai) : base(entity, task, ai) { }

        public override bool CanSensePlayer(EntityPlayer player, double range) =>
            !(player.Controls.Sneak && entity.GetBehavior<EntityBehaviorAetherEcology>()?.Eats(player.RightHandItemSlot?.Itemstack) == true)
            && base.CanSensePlayer(player, range);
    }
}
