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
        const int Points = 11, Middle = Points / 2;
        const double Steepest = 0.9, Follow = 9, Ease = 18, Shortest = 0.7, End = 0.2;

        readonly Entity entity;
        readonly double half, clearance, ahead;
        readonly double[] heights = new double[Points];
        readonly BlockPos at = new(0);
        double cooldown, y0, goal, goalGrade, aim, aimGrade, shown, shownSpeed, grade, gradeSpeed, airTime;
        bool started, jumped;

        /// <summary>How much higher than its position the body is drawn, in blocks.</summary>
        public double Lift { get; private set; }

        /// <summary>How far the body rises on a block forward.</summary>
        public double Grade => grade;

        /// <summary>The slope of the body, in degrees. Uphill is positive.</summary>
        public double SlopeDeg => Math.Atan(grade) * 180 / Math.PI;

        /// <summary>It stands or walks. A step down is walking as well, though nothing carries the creature for a moment.</summary>
        public bool Carried { get; private set; } = true;

        /// <param name="half">From the middle of the creature to its feet.</param>
        /// <param name="clearance">How far the edge of a step may stand out over the line.</param>
        /// <param name="ahead">How far the middle of the feet is before the joint the body turns on.</param>
        public AetherFooting(Entity entity, double half, double clearance, double ahead)
        {
            this.entity = entity;
            this.half = Math.Max(Shortest, half); // over less than that a stair is no slope, only one step after the other
            this.clearance = clearance;
            this.ahead = ahead;
        }

        public void ContinueFrom(AetherFooting old)
        {
            goal = old.goal; goalGrade = old.goalGrade; aim = old.aim; aimGrade = old.aimGrade; shown = old.shown; shownSpeed = old.shownSpeed; grade = old.grade; gradeSpeed = old.gradeSpeed;
            airTime = old.airTime; y0 = old.y0; started = old.started; jumped = old.jumped; Lift = old.Lift; Carried = old.Carried;
        }

        /// <param name="gap">Seconds since the creature was drawn last.</param>
        /// <param name="speed">Forward, in blocks per second.</param>
        /// <param name="level">Something needs the body right at its position, such as a rider.</param>
        public void Update(double dt, double gap, double speed, bool level)
        {
            double y = entity.Pos.Y, rising = entity.Pos.Motion.Y * 60;
            if (entity.OnGround) { airTime = 0; jumped = false; }
            else
            {
                airTime += dt;
                if (rising > 5) jumped = true; // the game lifts a creature over a step at 4.2 blocks a second, and a jump starts at 8.2
            }

            cooldown -= dt;
            if (cooldown <= 0 || !started) { cooldown = 0.05; Sample(); }

            Carried = !entity.Swimming && !jumped && (entity.OnGround || airTime < 0.12 || airTime < 0.6 && y - goal is > -1.1 and < 1.1);
            bool line = Carried && !level && entity.World?.BlockAccessor != null;
            double wanted = line ? Math.Clamp(goal, y - 0.8, y + 0.8) : y, wantedGrade = Carried ? goalGrade : 0;
            if (!started || gap > 0.3 || Math.Abs(shown - y) > 1.6)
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
            Lift = shown - y - ahead * grade / Math.Sqrt(1 + grade * grade);
        }

        void Sample()
        {
            var blocks = entity.World?.BlockAccessor;
            double y = entity.Pos.Y, x = entity.Pos.X, z = entity.Pos.Z;
            goal = y; goalGrade = 0;
            if (blocks == null) return;
            double fx = Math.Sin(entity.Pos.Yaw), fz = Math.Cos(entity.Pos.Yaw), apart = half / Middle;

            double middle = AetherGround.Foothold(blocks, x, y + 1.05, z, 3, entity.Pos.Dimension, at);
            if (!(Math.Abs(middle - y) <= 1.1)) middle = y;
            heights[Middle] = middle;
            for (int way = -1; way <= 1; way += 2)
            {
                double last = middle;
                bool ends = false;
                for (int i = 1; i <= Middle; i++)
                {
                    // Behind a wall or an edge the ground counts as level
                    double s = way * i * apart, h = ends ? double.NaN : AetherGround.Foothold(blocks, x + fx * s, last + 1.05, z + fz * s, 3, entity.Pos.Dimension, at);
                    if (Math.Abs(h - last) <= 1.05) last = h; else ends = true;
                    heights[Middle + way * i] = last;
                }
            }

            // The ends count most: that is where the feet are
            double weights = 0, sum = 0, along = 0, squares = 0;
            for (int i = 0; i < Points; i++)
            {
                double s = (i - Middle) * apart, weight = End + Math.Abs(i - Middle) / (double)Middle;
                weights += weight; sum += weight * heights[i]; along += weight * s * heights[i]; squares += weight * s * s;
            }
            goalGrade = Math.Clamp(along / squares, -Steepest, Steepest);
            goal = sum / weights;
            double over = 0;
            for (int i = 0; i < Points - 1; i++) over = Math.Max(over, Math.Max(heights[i], heights[i + 1]) - goal - goalGrade * (i + 0.5 - Middle) * apart); // the edge of a step is between two points
            goal += Math.Max(0, over - clearance);
        }
    }
}
