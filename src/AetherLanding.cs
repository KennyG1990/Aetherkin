using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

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
        const double Close = 18;     // blocks from where it belongs, when it only rests
        const double Alarmed = 12, Braves = 3; // seconds that it stays up after it was hurt, and in a storm

        enum Step { Flies, Comes, Lies }

        readonly Entity entity;
        Step step;
        double gust = double.NaN, looks, comes, calm, falls;
        Vec3d place, near;
        double fear;
        double spread = 1, tight, wants;
        bool firm = true, awake, stands;

        public AetherLanding(Entity entity) => this.entity = entity;

        public bool Lies => step == Step.Lies;
        public bool Comes => step == Step.Comes;

        /// <summary>It was moving down when it was last looked at.</summary>
        public bool Sinks { get; set; }

        /// <summary>
        /// It is on the ground. A slow server moves it twice between two looks. The first time the ground stops it, and the second
        /// time the game no longer says that it stands, because it does not move down any more.
        /// </summary>
        public bool Grounded => entity.OnGround || Sinks && entity.Pos.Motion.Y == 0;

        /// <summary>The wind is too strong for it, and there is no place yet. It stays as low as it is, so that the way down is short.</summary>
        public bool Seeks { get; private set; }

        /// <summary>Where the wind that matters to it is: on the ground it asks how it blows where it would fly.</summary>
        public Vec3d WindAt => Lies ? entity.Pos.XYZ.Add(0, Measures, 0) : entity.Pos.XYZ;

        /// <summary>Somebody rides it: it starts anew afterwards.</summary>
        public void Reset()
        {
            if (Lies) entity.AnimManager?.StopAnimation("perch");
            step = Step.Flies; gust = double.NaN; place = null; SitsOut = Flees = false; awake = true; fear = 0;
        }

        /// <summary>
        /// Something hurt it, whoever or whatever that was: fire, a shot from far away. It gets up and looks for another place, but in
        /// a storm it does not wait for long, or the wind carries it off.
        /// </summary>
        public void Startled() => fear = Alarmed;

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
        /// <param name="home">Where it belongs while its owner is away. It rests close by.</param>
        /// <returns>True in the moment it takes off.</returns>
        public bool Decide(double dt, double blows, double fastest, bool rests, bool kept, bool hurt, Entity leader, Vec3d home = null)
        {
            gust = double.IsNaN(gust) ? blows : gust + (blows - gust) * (1 - Math.Exp(-dt / 4));
            // Just loaded, and it stands: it stays down until it has felt the wind. In the first moments after loading the game says that
            // there is none, and whoever takes off then is carried away by the storm that comes a moment later
            if (!awake) { awake = true; if (!kept && Stands()) { step = Step.Lies; calm = falls = 0; } }
            bool strong = Math.Max(gust, 0.85 * blows) > (step == Step.Flies ? Storm : Calm) * fastest;
            near = strong ? null : home;
            fear = Math.Max(0, (strong ? Math.Min(fear, Braves) : fear) - dt); kept |= fear > 0;
            bool down = !kept && (rests || strong);
            bool tookOff = false;
            switch (step)
            {
                case Step.Flies:
                    if (!down) break;
                    bool looksRound = (looks -= dt) <= 0;
                    // It stands already: in a yard, on a deck, or where it lay before the world was loaded. No place is better than this one
                    if (Grounded && !entity.FeetInLiquid || looksRound && Stands()) { step = Step.Lies; calm = falls = 0; break; }
                    if (!looksRound) break;
                    looks = strong ? 0.5 : 3; // a storm does not wait, the night does
                    // It cannot fly to a place, or a ship would leave it behind there
                    if (hurt || Aboard(entity) || Aboard(leader)) break;
                    if ((place = Place()) != null) { step = Step.Comes; comes = 0; }
                    break;
                case Step.Comes:
                    if (!down || hurt) { step = Step.Flies; break; }
                    if (Grounded && !entity.FeetInLiquid) { step = Step.Lies; calm = falls = 0; break; }
                    comes += dt;
                    // A bank stops it over the water: it has to fly up over that first
                    bool bank = comes > 2 && !firm && Nears < 0.5;
                    // The wind carried it past, or the place is out of reach: it takes another one, a little lower by now
                    if (comes <= 25 && Away <= Reach && !entity.FeetInLiquid && !bank && !(comes > 2 && Away > 3 && Nears < -0.5)) break;
                    if (comes > 2 && !entity.FeetInLiquid && !bank && Place() is { } next) { place = next; comes = 0; break; }
                    step = Step.Flies; looks = bank ? 2 : 0.5;
                    break;
                default:
                    // A lull is not the end of a storm. What frightens it is no matter of waiting
                    calm = down || hurt ? 0 : calm + dt;
                    // Far from every player the game does not move it, and never says that it stands
                    stands = Grounded || Stands(); falls = stands ? 0 : falls + dt;
                    if (calm < (kept ? 0.01 : 5) && falls < 1 && !entity.FeetInLiquid) break;
                    step = Step.Flies; looks = 2;
                    entity.AnimManager?.StopAnimation("perch"); entity.AnimManager?.StartAnimation("hover");
                    tookOff = !hurt;
                    break;
            }
            SitsOut = Lies && !rests && strong;
            Flees = !Lies && down && strong;
            Seeks = step == Step.Flies && down && strong;
            return tookOff;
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
        /// <summary>The wind has become too strong for it and it is not down yet.</summary>
        public bool Flees { get; private set; }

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
            double drift = Math.Max(0, Nears), over = Over(), deep = GameMath.Clamp(2.8 + 0.5 * (drift - 4), 2.8, 8), soft = Math.Min(1.8, 0.5 + 0.15 * drift);
            double aim = 1.5 + Math.Min(6, 0.5 * drift), slope = Math.Min(0.6, 0.85 * deep / Math.Max(0.1, drift)), left = above - Math.Max(0, far - aim) * slope;
            // The next lines only work together, and together with the folding of the wings, the gas of the sky dragons and the drag
            // that the game does not add (airDragFallingFactor in the data of each flyer). One alone makes it worse: to go on sinking
            // over hills leaves it floating before a hillside, and to follow the slope alone strands more of them on a slow server.
            // tools/motion counts it, trial "gale"
            // Past the place, or held up by a hillside: down right here
            bool here = far < aim || comes > 1 && Nears <= 0 || comes > 2 && Nears < 0.5;
            double least = drift > 3 ? -soft : above > 1 ? 0 : 1.5; // driven by the wind it goes on sinking
            // On the slope it sinks as the slope does, and a little faster or slower when it is above or below it
            double goes = far > aim ? slope * drift : 0;
            sinks = here ? -GameMath.Clamp(over * 0.9, soft, deep) : GameMath.Clamp(-goes - left * 0.7, -deep, least);
            sinks = Math.Max(sinks, -(Math.Max(1.2, soft) + 0.9 * over)); // it rounds out over whatever ground is under it
            // Over water, lava and the tops of trees it stays two blocks up, until there is firm ground under it
            if (!firm) sinks = Math.Max(sinks, GameMath.Clamp((2 - over) * 0.9, -deep, 1.5));
        }

        /// <summary>
        /// How much of its wings it holds out, 1 for all of them. It folds them when it sinks more slowly than it wants to, as in
        /// the air that rises over a slope.
        /// </summary>
        public double Spread(double dt, double climbs, double sinks)
        {
            if (!Comes || double.IsNaN(sinks)) { Folds = false; tight = 0; wants = climbs; return spread = 1; }
            // It folds them on and on until it sinks as it wants to. In front of a hillside a small one is lifted by its whole weight
            // with a third of its wings held out
            // It cannot sink at once as fast as it wants to, and never quite as fast. That is no reason to fold them
            double more = (sinks - wants) * Math.Min(1, 3 * dt); wants += Math.Max(more, -3 * dt);
            double slow = climbs - wants * (wants < 0 ? 0.8 : 1);
            tight = GameMath.Clamp(tight + 0.8 * slow * dt, 0, 1 - Folded);
            spread += (GameMath.Clamp(1 - 0.6 * slow - tight, Folded, 1) - spread) * Math.Min(1, 5 * dt);
            Folds = spread < (Folds ? 0.85 : 0.6);
            return spread;
        }

        /// <summary>Its wings are folded, on the way down.</summary>
        public bool Folds { get; private set; }

        /// <summary>Blocks to the ground right under it, and whether that is firm. Under a roof or a tree top it is the floor there.</summary>
        double Over()
        {
            var blocks = entity.World.BlockAccessor; var at = entity.Pos;
            double top = at.Dimension == 0 ? AetherGround.Surface(blocks, at.X, at.Z) : double.NaN;
            if (double.IsNaN(top) || at.Y < top - 1.5) top = AetherGround.Below(blocks, at.X, at.Y + 0.5, at.Z, 12, at.Dimension);
            firm = double.IsNaN(top) || Bears(blocks, at.X, top, at.Z) && (at.Y - top > 5 || !Burns(blocks, at.X, top, at.Z, Half + 0.1));
            double over = Math.Max(0, at.Y - (double.IsNaN(top) ? place.Y : top));
            // When drifting quickly while still descending, project ahead to the kinematic touchdown point so a light
            // flyer rounds out before crossing a shore into water rather than overshooting into a lake.
            if (firm && over > 0.35 && at.Dimension == 0)
            {
                double vx = at.Motion.X * 60, vz = at.Motion.Z * 60, spd = Math.Sqrt(vx * vx + vz * vz);
                if (spd > 6.0)
                {
                    double sinkRate = Math.Max(2.5, -at.Motion.Y * 60);
                    double lookAhead = Math.Min(12.0, spd * Math.Min(1.0, over / sinkRate));
                    for (int step = 1; step <= 2 && firm; step++)
                    {
                        double dist = lookAhead * step * 0.5;
                        double fx = at.X + vx / spd * dist, fz = at.Z + vz / spd * dist;
                        double ftop = AetherGround.Surface(blocks, fx, fz);
                        if (!double.IsNaN(ftop) && !Bears(blocks, fx, ftop, fz)) firm = false;
                    }
                }
            }
            return over;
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
            motion.Y = stands || Grounded ? -0.02 : motion.Y - AetherAtmosphere.Gravity * dt / 60; Sinks = motion.Y < 0;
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
            double wide = Math.Max(1, Half + 0.5), top = AetherGround.Surface(blocks, x, z);
            if (double.IsNaN(top) || entity.Pos.Dimension != 0 || y < top - 1.5)
            {
                // Right below it. Beside that only when a fire burns there, or it would hang over a hearth all night
                for (int i = 0; i < 9; i++)
                {
                    double way = i * Math.PI / 4, off = i == 0 ? 0 : wide + 2.5, fx = x + Math.Sin(way) * off, fz = z + Math.Cos(way) * off;
                    double floor = AetherGround.Below(blocks, fx, y + 0.5, fz, 24, entity.Pos.Dimension, i > 0); if (double.IsNaN(floor)) { if (i == 0) return null; continue; }
                    bool burns = Burns(blocks, fx, floor, fz, wide); if (!burns && Bears(blocks, fx, floor, fz)) return new Vec3d(fx, floor, fz);
                    if (i == 0 && !burns) return null;
                }
                return null;
            }
            double speed = Math.Sqrt(vx * vx + vz * vz), ax = speed > 0.5 ? vx / speed : Math.Sin(entity.Pos.Yaw), az = speed > 0.5 ? vz / speed : Math.Cos(entity.Pos.Yaw);
            // Almost as far from where it belongs as it may be, and slow: it looks back there, for everything ahead is too far
            double back = near == null ? 0 : Math.Sqrt((near.X - x) * (near.X - x) + (near.Z - z) * (near.Z - z));
            if (back > Close - 6 && speed < 6) { ax = (near.X - x) / back; az = (near.Z - z) / back; }
            for (int i = 0; i < 12; i++)
            {
                // Straight ahead first, as far as it glides until it is down there
                double first = Math.Min(speed > 6 ? 36 : 30, 1 + speed * (0.5 + 0.35 * Math.Max(0, y - top))), ahead = first + i / 3 * 6, aside = i % 3 == 0 ? 0 : i % 3 == 1 ? 3 + i : -3 - i;
                if (ahead * ahead + aside * aside > Reach * Reach) ahead = Math.Max(1, first - i / 3 * 6); // no farther, so nearer
                if (ahead * ahead + aside * aside > Reach * Reach) continue;
                double px = x + ax * ahead + az * aside, pz = z + az * ahead - ax * aside;
                // Farther off it would turn back to where it belongs before it is down. One that is out there already may go down there
                if (near != null && (px - near.X) * (px - near.X) + (pz - near.Z) * (pz - near.Z) > Math.Max(Close * Close, back * back)) continue;
                double level = AetherGround.Surface(blocks, px, pz);
                if (double.IsNaN(level) || y - level > 60 || !Bears(blocks, px, level, pz)) continue;
                bool open = true;
                for (int k = 0; k < 4 && open; k++)
                {
                    double cx = px + (k < 2 ? wide : -wide), cz = pz + (k % 2 == 0 ? wide : -wide), at = AetherGround.Surface(blocks, cx, cz);
                    open = Math.Abs(at - level) < 1.1 && Bears(blocks, cx, at, cz); // NaN is not open
                }
                if (open && speed > 6.0)
                {
                    // When drifting fast in a storm, require downwind runout margin so the spot is not on the brink of water
                    double runout = Math.Min(5.0, 0.35 * speed);
                    double rx = px + ax * runout, rz = pz + az * runout, rat = AetherGround.Surface(blocks, rx, rz);
                    open = !double.IsNaN(rat) && Bears(blocks, rx, rat, rz);
                }
                if (open && !Burns(blocks, px, level, pz, wide)) return new Vec3d(px, level, pz);
            }
            return null;
        }

        /// <summary>Half of what its body takes up of the ground.</summary>
        double Half => 0.5 * (entity.SelectionBox?.XSize ?? 1);

        /// <summary>Whether there is a fire, a fireplace or lava under its body, a wing counts too. The game burns all that touches one.</summary>
        bool Burns(IBlockAccessor blocks, double x, double top, double z, double half)
        {
            int ground = (int)Math.Ceiling(top) - 1; var at = new BlockPos(0, 0, 0, entity.Pos.Dimension);
            for (int bx = (int)Math.Floor(x - half); bx <= (int)Math.Floor(x + half); bx++)
                for (int bz = (int)Math.Floor(z - half); bz <= (int)Math.Floor(z + half); bz++)
                    for (int up = 0; up < 3; up++)
                        if (blocks.GetBlock(at.Set(bx, ground + up, bz)) is BlockFirepit or { BlockMaterial: EnumBlockMaterial.Fire or EnumBlockMaterial.Lava }) return true;
            return false;
        }

        /// <summary>Firm ground: no water, no lava, no tree top and no fireplace.</summary>
        bool Bears(IBlockAccessor blocks, double x, double top, double z)
        {
            var at = new BlockPos((int)Math.Floor(x), (int)Math.Ceiling(top) - 1, (int)Math.Floor(z), entity.Pos.Dimension);
            if (blocks.GetBlock(at, BlockLayersAccess.Fluid).IsLiquid()) return false;
            var block = blocks.GetBlock(at, BlockLayersAccess.Solid);
            return block.Id != 0 && block is not BlockFirepit && block.BlockMaterial is not (EnumBlockMaterial.Leaves or EnumBlockMaterial.Plant or EnumBlockMaterial.Fire or EnumBlockMaterial.Lava);
        }
    }
}
