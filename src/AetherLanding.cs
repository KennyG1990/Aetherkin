using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// How a flyer nobody rides comes down and lies on the ground: when the wind grows too strong for it, and when it is told to
    /// rest. It chooses open, level ground near by, turns into the wind, lets itself down, folds its wings and holds on. On the
    /// ground its weight holds it against the drag of its folded body, so only a wind that can move that weight moves it.
    /// A wind that is stronger than it flies carries it along. Then it cannot stop over a place: it goes down on the slope that it
    /// can follow at that pace, folds its wings to sink where the air rises, and never climbs back to a slope it is below already.
    /// </summary>
    public sealed class AetherLanding
    {
        // Shares of its fastest flight. Below the lower one it flies again
        const double Storm = 0.9, Calm = 0.65;
        // The wind right over the ground against that at the height it is measured at, and what a folded body shows of its wings
        const double Sheltered = 0.5, Folded = 0.12, Grip = 0.9;
        const double Measures = 8;   // blocks above it, where the wind is measured while it lies
        const double Reach = 40;     // blocks to a place, at most

        enum Step { Flies, Comes, Lies }

        readonly Entity entity;
        Step step;
        double gust = double.NaN, looks, comes, calm, falls;
        Vec3d place;
        double spread = 1, tight;

        public AetherLanding(Entity entity) => this.entity = entity;

        public bool Lies => step == Step.Lies;
        public bool Comes => step == Step.Comes;

        /// <summary>Where the wind that matters to it is: on the ground it asks how it blows where it would fly.</summary>
        public Vec3d WindAt => Lies ? entity.Pos.XYZ.Add(0, Measures, 0) : entity.Pos.XYZ;

        /// <summary>Somebody rides it: it starts anew afterwards.</summary>
        public void Reset()
        {
            if (Lies) entity.AnimManager?.StopAnimation("perch");
            step = Step.Flies; gust = double.NaN; place = null; SitsOut = false;
        }

        /// <summary>Something else holds it from now on, such as a rope.</summary>
        public void Rises()
        {
            if (Lies) entity.AnimManager?.StartAnimation("hover");
            Reset();
        }

        /// <summary>Decides whether it wants to be on the ground, and looks for a place.</summary>
        /// <param name="blows">The wind, in blocks per second.</param>
        /// <param name="fastest">Its fastest flight, in blocks per second.</param>
        /// <param name="rests">It is told to rest.</param>
        /// <param name="kept">Something keeps it in the air: a fight, or a line it hangs on.</param>
        /// <param name="hurt">It cannot fly now. On the ground it stays there.</param>
        /// <param name="leader">Whom it follows.</param>
        /// <returns>True in the moment it takes off.</returns>
        public bool Decide(double dt, double blows, double fastest, bool rests, bool kept, bool hurt, Entity leader)
        {
            gust = double.IsNaN(gust) ? blows : gust + (blows - gust) * (1 - Math.Exp(-dt / 4));
            bool strong = Math.Max(gust, 0.85 * blows) > (step == Step.Flies ? Storm : Calm) * fastest, down = !kept && (rests || strong);
            SitsOut = Lies && !rests && strong;
            switch (step)
            {
                case Step.Flies:
                    if (!down) return false;
                    bool looksRound = (looks -= dt) <= 0;
                    // It stands already: in a yard, on a deck, or where it lay before the world was loaded. No place is better than this one
                    if (entity.OnGround && !entity.FeetInLiquid || looksRound && Stands()) { step = Step.Lies; calm = falls = 0; return false; }
                    if (!looksRound) return false;
                    looks = strong ? 0.5 : 3; // a storm does not wait, the night does
                    // It cannot fly to a place, or a ship would leave it behind there
                    if (hurt || Aboard(entity) || Aboard(leader)) return false;
                    if ((place = Place()) != null) { step = Step.Comes; comes = 0; }
                    return false;
                case Step.Comes:
                    if (!down || hurt) { step = Step.Flies; return false; }
                    if (entity.OnGround && !entity.FeetInLiquid) { step = Step.Lies; calm = falls = 0; return false; }
                    // The wind carried it past, or the place is out of reach: it takes another one, a little lower by now
                    if ((comes += dt) > 25 || Away > Reach || entity.FeetInLiquid || comes > 2 && Away > 3 && Nears < -0.5) { step = Step.Flies; looks = comes > 2 ? 0 : 0.5; }
                    return false;
                default:
                    // A lull is not the end of a storm. What frightens it is no matter of waiting
                    calm = down || hurt ? 0 : calm + dt;
                    falls = entity.OnGround ? 0 : falls + dt;
                    if (calm < (kept ? 0.01 : 5) && falls < 1 && !entity.FeetInLiquid) return false;
                    step = Step.Flies; looks = 2;
                    entity.AnimManager?.StopAnimation("perch"); entity.AnimManager?.StartAnimation("hover");
                    return !hurt;
            }
        }

        internal static bool Aboard(Entity who) => who != null && AetherAtlasBridge.TryGetAboardShip(who, out _, out _, out _);

        /// <summary>Firm ground right under it. After loading the game does not know yet that it stands.</summary>
        bool Stands()
        {
            var blocks = entity.World.BlockAccessor; var at = entity.Pos;
            double top = AetherGround.Below(blocks, at.X, at.Y + 0.5, at.Z, 1, at.Dimension);
            return Math.Abs(at.Y - top) < 0.5 && Bears(blocks, at.X, top, at.Z); // NaN is no ground
        }

        /// <summary>Whether it is on the ground because of the wind.</summary>
        public bool SitsOut { get; private set; }

        /// <summary>Blocks per second towards the place.</summary>
        double Nears => ((place.X - entity.Pos.X) * entity.Pos.Motion.X + (place.Z - entity.Pos.Z) * entity.Pos.Motion.Z) * 60 / Math.Max(0.01, Away);

        double Away => place == null ? 0 : Math.Sqrt(Math.Pow(place.X - entity.Pos.X, 2) + Math.Pow(place.Z - entity.Pos.Z, 2));

        /// <summary>The way down: where it looks, how fast it goes over the ground, and how fast it sinks.</summary>
        public void Approach(Vec3d wind, double cruise, out double yaw, out double vx, out double vz, out double sinks)
        {
            double dx = place.X - entity.Pos.X, dz = place.Z - entity.Pos.Z, far = Away, above = entity.Pos.Y - place.Y;
            double pace = Math.Min(far * 0.8, 0.65 * cruise);
            vx = far < 0.05 ? 0 : dx / far * pace;
            vz = far < 0.05 ? 0 : dz / far * pace;
            double blows = wind.X * wind.X + wind.Z * wind.Z;
            yaw = blows > 4 ? Math.Atan2(-wind.X, -wind.Z) : far > 2 ? Math.Atan2(dx, dz) : entity.Pos.Yaw;
            // It comes in on a slope. The faster it drifts, the deeper it may sink, or the ground drops away under it, and the
            // sooner it begins to set down
            double drift = Math.Max(0, Nears), over = Over, deep = GameMath.Clamp(2.8 + 0.5 * (drift - 4), 2.8, 8), soft = Math.Min(1.8, 0.5 + 0.15 * drift);
            double aim = 1.5 + Math.Min(6, 0.5 * drift), slope = Math.Min(0.6, 0.85 * deep / Math.Max(0.1, drift)), left = above - Math.Max(0, far - aim) * slope;
            // The next lines only work together, and together with the folding of the wings and the gas of the sky dragons. To go on
            // sinking alone makes it worse over hills: held up in front of a hillside, it then floats just above the ground
            // Past the place, or held up by a hillside: down right here
            bool here = far < aim || comes > 1 && Nears <= 0 || comes > 2 && Nears < 0.5;
            double least = drift > 3 ? -soft : above > 1 ? 0 : 1.5; // driven by the wind it goes on sinking
            sinks = here ? -GameMath.Clamp(over * 0.9, soft, deep) : GameMath.Clamp(-left * 0.7, -deep, least);
            sinks = Math.Max(sinks, -(Math.Max(1.2, soft) + 0.9 * over)); // it rounds out over whatever ground is under it
        }

        /// <summary>
        /// How much of its wings it holds out, 1 for all of them. It folds them when it sinks more slowly than it wants to, as in
        /// the air that rises over a slope.
        /// </summary>
        public double Spread(double dt, double climbs, double sinks)
        {
            if (!Comes || double.IsNaN(sinks)) { Folds = false; tight = 0; return spread = 1; }
            // It folds them on and on until it sinks as it wants to. In front of a hillside a small one is lifted by its whole weight
            // with a third of its wings held out
            double slow = climbs - sinks;
            tight = GameMath.Clamp(tight + 0.8 * slow * dt, 0, 1 - Folded);
            spread += (GameMath.Clamp(1 - 0.6 * slow - tight, Folded, 1) - spread) * Math.Min(1, 5 * dt);
            Folds = spread < (Folds ? 0.85 : 0.6);
            return spread;
        }

        /// <summary>Its wings are folded, on the way down.</summary>
        public bool Folds { get; private set; }

        /// <summary>Blocks to the ground right under it. Under a roof, to the place it goes to.</summary>
        double Over
        {
            get
            {
                double top = entity.Pos.Dimension == 0 ? AetherGround.Surface(entity.World.BlockAccessor, entity.Pos.X, entity.Pos.Z) : double.NaN;
                return Math.Max(0, entity.Pos.Y - (double.IsNaN(top) || entity.Pos.Y < top - 1.5 ? place.Y : top));
            }
        }

        /// <summary>It lies still as long as its weight holds it. A wind that can move it pushes it along the ground.</summary>
        /// <param name="rests">The part of its weight that rests on the ground. A sky dragon keeps some of its gas.</param>
        public void Hold(double dt, Vec3d wind, double massKg, double rests, double airDensity, double wingArea)
        {
            var motion = entity.Pos.Motion;
            double vx = motion.X * 60, vz = motion.Z * 60, wx = wind.X * Sheltered - vx, wz = wind.Z * Sheltered - vz, blows = Math.Sqrt(wx * wx + wz * wz);
            double drag = 0.5 * airDensity * blows * blows * wingArea * Folded, holds = Grip * rests * massKg * AetherAtmosphere.Gravity;
            double stays = Math.Exp(-8 * dt), push = drag > holds && blows > 0.1 ? (drag - holds) / massKg * dt / blows : 0;
            motion.X = (vx * (push > 0 ? 1 : stays) + wx * push) / 60;
            motion.Z = (vz * (push > 0 ? 1 : stays) + wz * push) / 60;
            motion.Y = entity.OnGround ? -0.02 : motion.Y - AetherAtmosphere.Gravity * dt / 60;
            if (entity.AnimManager is { } clips && !clips.IsAnimationActive("perch"))
            {
                clips.StopAnimation("fly"); clips.StopAnimation("hover");
                clips.StartAnimation("perch");
            }
        }

        /// <summary>
        /// Open, level ground it can reach on its way: first where it drifts to, then to both sides. Under a roof or in a cave
        /// it takes the floor below it.
        /// </summary>
        Vec3d Place()
        {
            var blocks = entity.World.BlockAccessor;
            double x = entity.Pos.X, y = entity.Pos.Y, z = entity.Pos.Z, vx = entity.Pos.Motion.X * 60, vz = entity.Pos.Motion.Z * 60;
            double wide = Math.Max(1, 0.5 * (entity.SelectionBox?.XSize ?? 1) + 0.5), top = AetherGround.Surface(blocks, x, z);
            if (double.IsNaN(top) || entity.Pos.Dimension != 0 || y < top - 1.5)
            {
                double floor = AetherGround.Below(blocks, x, y + 0.5, z, 24, entity.Pos.Dimension);
                return double.IsNaN(floor) || !Bears(blocks, x, floor, z) ? null : new Vec3d(x, floor, z);
            }
            double speed = Math.Sqrt(vx * vx + vz * vz), ax = speed > 0.5 ? vx / speed : Math.Sin(entity.Pos.Yaw), az = speed > 0.5 ? vz / speed : Math.Cos(entity.Pos.Yaw);
            for (int i = 0; i < 12; i++)
            {
                // Straight ahead first, as far as it glides until it is down there
                double first = Math.Min(speed > 6 ? 36 : 30, 1 + speed * (0.5 + 0.35 * Math.Max(0, y - top))), ahead = first + i / 3 * 6, aside = i % 3 == 0 ? 0 : i % 3 == 1 ? 3 + i : -3 - i;
                if (ahead * ahead + aside * aside > Reach * Reach) ahead = Math.Max(1, first - i / 3 * 6); // no farther, so nearer
                if (ahead * ahead + aside * aside > Reach * Reach) continue;
                double px = x + ax * ahead + az * aside, pz = z + az * ahead - ax * aside, level = AetherGround.Surface(blocks, px, pz);
                if (double.IsNaN(level) || y - level > 60 || !Bears(blocks, px, level, pz)) continue;
                bool open = true;
                for (int k = 0; k < 4 && open; k++)
                {
                    double at = AetherGround.Surface(blocks, px + (k < 2 ? wide : -wide), pz + (k % 2 == 0 ? wide : -wide));
                    open = Math.Abs(at - level) < 1.1; // NaN is not open
                }
                if (open) return new Vec3d(px, level, pz);
            }
            return null;
        }

        /// <summary>Firm ground: no water, no lava and no tree top.</summary>
        bool Bears(IBlockAccessor blocks, double x, double top, double z)
        {
            var at = new BlockPos((int)Math.Floor(x), (int)Math.Ceiling(top) - 1, (int)Math.Floor(z), entity.Pos.Dimension);
            if (blocks.GetBlock(at, BlockLayersAccess.Fluid).IsLiquid()) return false;
            var block = blocks.GetBlock(at, BlockLayersAccess.Solid);
            return block.Id != 0 && block.BlockMaterial is not (EnumBlockMaterial.Leaves or EnumBlockMaterial.Plant or EnumBlockMaterial.Fire or EnumBlockMaterial.Lava);
        }
    }
}
