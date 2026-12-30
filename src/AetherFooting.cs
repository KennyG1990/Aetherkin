using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// The ground under a whole creature, from before its front feet to behind its hind feet, taken as one line. The body lies
    /// on that line: up a stair it leans into the climb and rises evenly, though its position goes up a block at a time.
    /// </summary>
    public sealed class AetherFooting
    {
        const double Steepest = 0.9, Follow = 9, Ease = 18, Shortest = 0.7, End = 0.2, Furthest = 1, SteepestLying = 1.2, Touches = 0.2;

        readonly Entity entity;
        readonly double clearance, ahead;
        double half, centre;
        bool settled;
        readonly bool lies;
        readonly int middle;
        readonly double[] heights;
        readonly (double Along, double High)[] edges;
        readonly BlockPos at = new(0);
        double cooldown, x0, y0, z0, goal, goalGrade, aim, aimGrade, shown, shownSpeed, grade, gradeSpeed, airTime, highest, stood = double.MinValue;
        bool started, jumped, found;

        /// <summary>How much higher than its position the body is drawn, in blocks.</summary>
        public double Lift { get; private set; }

        /// <summary>How far the body rises on a block forward.</summary>
        public double Grade => grade;

        /// <summary>The slope of the body, in degrees. Uphill is positive.</summary>
        public double SlopeDeg => Math.Atan(grade) * 180 / Math.PI;

        /// <summary>It swims.</summary>
        public bool Afloat;

        /// <summary>It stands or walks. A step down is walking as well, though nothing carries the creature for a moment.</summary>
        public bool Carried { get; private set; } = true;

        /// <param name="half">From the middle of the creature to its feet.</param>
        /// <param name="clearance">How far the edge of a step may stand out over the line.</param>
        /// <param name="ahead">How far the middle of the feet is before the joint the body turns on.</param>
        public AetherFooting(Entity entity, double half, double clearance, double ahead) : this(entity, half, clearance, ahead, false) { }

        /// <summary>For a dead creature: it lies on the edges of the steps, without legs that hold it over them.</summary>
        public static AetherFooting Lying(Entity entity) => new(entity, 0.3, 0, 0, true);

        /// <summary>How far the dead body reaches before and behind the position of the creature.</summary>
        /// <param name="settled">It no longer changes, and the ground under it needs a look only now and then.</param>
        public void Reaches(double front, double back, bool settled) { half = (front + back) / 2; centre = (front - back) / 2; this.settled = settled; }

        AetherFooting(Entity entity, double half, double clearance, double ahead, bool lies)
        {
            this.lies = lies;
            heights = new double[lies ? 45 : 11];
            middle = heights.Length / 2;
            edges = lies ? new (double, double)[heights.Length * 2] : null;
            this.entity = entity;
            this.half = lies ? half : Math.Max(Shortest, half); // over less than that a stair is no slope, only one step after the other
            this.clearance = clearance;
            this.ahead = ahead;
        }

        public void ContinueFrom(AetherFooting old)
        {
            goal = old.goal; goalGrade = old.goalGrade; aim = old.aim; aimGrade = old.aimGrade; shown = old.shown; shownSpeed = old.shownSpeed; grade = old.grade; gradeSpeed = old.gradeSpeed;
            airTime = old.airTime; stood = old.stood; x0 = old.x0; y0 = old.y0; z0 = old.z0; started = old.started; jumped = old.jumped; Lift = old.Lift; Carried = old.Carried;
        }

        /// <param name="gap">Seconds since the creature was drawn last.</param>
        /// <param name="speed">Forward, in blocks per second.</param>
        /// <param name="level">Something needs the body right at its position, such as a rider.</param>
        public void Update(double dt, double gap, double speed, bool level)
        {
            double y = entity.Pos.Y, rising = entity.Pos.Motion.Y * 60, moved = y - y0;
            double away = Math.Abs(entity.Pos.X - x0) + Math.Abs(entity.Pos.Z - z0);
            x0 = entity.Pos.X; z0 = entity.Pos.Z;
            double down = Math.Min(0, goalGrade * speed); // what the slope takes it down in a second
            if (entity.OnGround) { airTime = 0; jumped = false; stood = y; }
            else
            {
                airTime += dt;
                // The game lifts a creature over a step at 4.2 blocks a second, and a jump starts at 8.2. A smaller hop goes higher
                // than any ground there is
                if (rising > 5 || rising > 2 && found && y > highest + 0.12) jumped = true;
                if (y < stood - 1.15 + down * airTime) jumped = true; // that was more than a step down the slope: it falls until it lands
            }

            cooldown -= dt;
            if (cooldown <= 0 || !started || lies && moved != 0) { cooldown = lies ? settled ? 1 : 0.1 : 0.05; Sample(); }

            // Coming down faster than from a step it still falls, whatever the server says: the news of its landing is here before
            // the picture is
            bool falls = moved < (down - 8) * dt && started;
            Carried = !Afloat && !entity.Swimming && !jumped && !falls && (entity.OnGround || airTime < 0.12 || airTime < 0.6 && found && y - goal is > -1.1 and < 1.1);
            bool line = Carried && !level && found; // on the deck of a ship it stands at its position
            double wanted = line ? Math.Clamp(goal, y - (lies ? 2 : 0.8), y + (lies ? 2 : 0.8)) : y, wantedGrade = Carried ? goalGrade : 0;
            // The game never moves a creature this fast: it was put somewhere else, and stands there as it stood before
            if (Math.Abs(moved) > Math.Max(0.6, 30 * dt)) { shown += moved; aim += moved; y0 = y; }
            if (!started || gap > 0.3 || away > 2 + 30 * dt)
            {
                started = true;
                shown = aim = wanted; y0 = y; grade = aimGrade = wantedGrade; shownSpeed = gradeSpeed = 0;
            }

            for (double left = dt; left > 1e-6; left -= 0.02)
            {
                double step = Math.Min(left, 0.02);
                // The line jumps when the next step comes into reach. Eased first, the body sets off without a kick
                double ease = 1 - Math.Exp(-step * Ease);
                aimGrade += (wantedGrade - aimGrade) * ease;
                gradeSpeed += ((aimGrade - grade) * Follow * Follow - 2 * Follow * gradeSpeed) * step;
                grade += gradeSpeed * step;
                if (!line) continue;
                aim += (wanted - aim) * ease + grade * speed * step;
                shownSpeed += ((aim - shown) * Follow * Follow - 2 * Follow * shownSpeed) * step;
                shown += (shownSpeed + grade * speed) * step;
            }

            // Nothing to stand on: what is left fades, and the body falls and flies with its position
            if (!line) { shown = y + (shown - y0) * Math.Exp(-dt * 10); aim = shown; shownSpeed = 0; }
            y0 = y;
            shown = Math.Clamp(shown, y - (lies ? 2 : Furthest), y + (lies ? 2 : Furthest));
            Lift = shown - y - (lies ? 0 : ahead * grade / Math.Sqrt(1 + grade * grade));
        }

        void Sample()
        {
            var blocks = entity.World?.BlockAccessor;
            double y = entity.Pos.Y, x = entity.Pos.X, z = entity.Pos.Z;
            goal = highest = y; goalGrade = 0; found = false;
            if (blocks == null) return;
            double fx = Math.Sin(entity.Pos.Yaw), fz = Math.Cos(entity.Pos.Yaw), apart = half / middle;

            double under = AetherGround.Foothold(blocks, x, y + 1.05, z, 3, entity.Pos.Dimension, at);
            found = Math.Abs(under - y) <= 1.1;
            // A wide creature still stands on one step when its middle is over the second one down
            double box = (entity.CollisionBox?.XSize ?? 0) / 2;
            for (int way = -1; !found && way <= 1 && box > 0; way += 2)
            {
                double edge = AetherGround.Foothold(blocks, x + fx * way * box, y + 1.05, z + fz * way * box, 3, entity.Pos.Dimension, at);
                if (!(Math.Abs(edge - y) <= 1.1)) continue;
                double next = AetherGround.Foothold(blocks, x, edge + 1.05, z, 3, entity.Pos.Dimension, at);
                if (Math.Abs(next - edge) <= 1.05) { under = next; found = true; }
            }
            if (!found) under = y;
            // From the position of the creature to the middle of what lies there
            for (double left = Math.Abs(centre); left > 0; left -= apart)
            {
                double step = Math.Sign(centre) * Math.Min(left, apart); x += fx * step; z += fz * step;
                double h = AetherGround.Foothold(blocks, x, under + 1.05, z, 3, entity.Pos.Dimension, at);
                if (Math.Abs(h - under) <= 1.05) under = h;
            }
            heights[middle] = highest = under;
            for (int way = -1; way <= 1; way += 2)
            {
                double last = under;
                bool ends = false;
                for (int i = 1; i <= middle; i++)
                {
                    // Behind a wall or an edge the ground counts as level
                    double s = way * i * apart, h = ends ? double.NaN : AetherGround.Foothold(blocks, x + fx * s, last + 1.05, z + fz * s, 3, entity.Pos.Dimension, at);
                    if (Math.Abs(h - last) <= 1.05) last = h; else ends = true;
                    heights[middle + way * i] = last; highest = Math.Max(highest, last);
                }
            }

            if (lies) { Rest(blocks, x, z, fx, fz, apart); return; }

            // The ends count most: that is where the feet are
            double weights = 0, sum = 0, along = 0, squares = 0;
            for (int i = 0; i < heights.Length; i++)
            {
                double s = (i - middle) * apart, weight = End + Math.Abs(i - middle) / (double)middle;
                weights += weight; sum += weight * heights[i]; along += weight * s * heights[i]; squares += weight * s * s;
            }
            goalGrade = Math.Clamp(along / squares, -Steepest, Steepest);
            goal = sum / weights;
            double over = 0;
            for (int i = 0; i < heights.Length - 1; i++) over = Math.Max(over, Math.Max(heights[i], heights[i + 1]) - goal - goalGrade * (i + 0.5 - middle) * apart); // the edge of a step is between two points
            goal += Math.Max(0, over - clearance);
        }

        /// <summary>A stiff body rests on two points, one on each side of its middle: the two that hold it highest.</summary>
        void Rest(IBlockAccessor blocks, double x, double z, double fx, double fz, double apart)
        {
            int count = 0;
            for (int i = 0; i < heights.Length; i++)
            {
                edges[count++] = ((i - middle) * apart, heights[i]);
                if (i == heights.Length - 1 || Math.Abs(heights[i + 1] - heights[i]) < 0.1) continue;
                double low = i, high = i + 1, top = Math.Max(heights[i], heights[i + 1]); bool climbs = heights[i + 1] > heights[i];
                for (int n = 0; n < 4; n++)
                {
                    double s = ((low + high) / 2 - middle) * apart;
                    if (Math.Abs(AetherGround.Foothold(blocks, x + fx * s, top + 0.05, z + fz * s, 3, entity.Pos.Dimension, at) - top) < 0.05 == climbs) high = (low + high) / 2; else low = (low + high) / 2;
                }
                double edge = ((climbs ? low : high) - middle) * apart;
                // Nothing lies on its very end: there it lies before the step and touches it
                if (climbs ? half - edge < Touches : half + edge < Touches) { if (climbs) break; count = 0; }
                else edges[count++] = (edge, top);
            }

            double best = double.MinValue;
            for (int i = 0; i < count; i++)
                for (int k = i + 1; k < count; k++)
                {
                    var (a, ha) = edges[i]; var (b, hb) = edges[k];
                    if (a > 0 || b < 0 || b - a < 0.01) continue;
                    double level = ha - a * (hb - ha) / (b - a);
                    if (level > best) { best = level; goalGrade = (hb - ha) / (b - a); }
                }
            goalGrade = Math.Clamp(goalGrade, -SteepestLying, SteepestLying);
            goal = double.MinValue;
            for (int i = 0; i < count; i++) goal = Math.Max(goal, edges[i].High - goalGrade * edges[i].Along);
            goal -= goalGrade * centre; // the body turns on the position of the creature
        }
    }
}
