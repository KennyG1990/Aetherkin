using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Where the ground is now. The engine's terrain height map is frozen when the world is made: it knows nothing of
    /// buildings, pits and caves, and under a sea it gives the sea floor.
    /// </summary>
    public static class AetherGround
    {
        /// <summary>The top of whatever the rain would land on: land, water, tree tops and roofs. NaN where nothing is loaded.</summary>
        public static double Surface(IBlockAccessor blocks, double x, double z)
        {
            int y = blocks.GetRainMapHeightAt((int)Math.Floor(x), (int)Math.Floor(z));
            return y <= 0 ? double.NaN : y + 1;
        }

        /// <summary>
        /// The first solid top or water below a height. NaN when there is none within reach, or when something solid stands
        /// taller than that height and wallsCount is set.
        /// </summary>
        public static double Below(IBlockAccessor blocks, double x, double y, double z, int reach, int dimension = 0, bool wallsCount = false)
        {
            var pos = new BlockPos((int)Math.Floor(x), (int)Math.Floor(y), (int)Math.Floor(z), dimension);
            for (int i = 0; i <= reach && pos.Y > 0; i++, pos.Y--)
            {
                var fluid = blocks.GetBlock(pos, BlockLayersAccess.Fluid);
                if (fluid != null && fluid.IsLiquid()) return pos.Y + 1;
                var block = blocks.GetBlock(pos, BlockLayersAccess.Solid);
                if (block == null || block.Id == 0) continue;
                var boxes = block.GetCollisionBoxes(blocks, pos);
                if (boxes == null || boxes.Length == 0) continue;
                double top = 0;
                foreach (var b in boxes) top = Math.Max(top, b.Y2);
                if (pos.Y + top <= y + 0.01) return pos.Y + top;
                if (wallsCount) return double.NaN;
            }
            return double.NaN;
        }

        /// <summary>
        /// What a foot stands on: the highest top right under it, at most at this height, so that it finds each tread of a stair.
        /// It goes through water. NaN when there is nothing in reach, or when it is inside a wall.
        /// </summary>
        public static double Foothold(IBlockAccessor blocks, double x, double y, double z, int reach, int dimension = 0, BlockPos pos = null)
        {
            pos ??= new BlockPos(dimension);
            pos.Set((int)Math.Floor(x), (int)Math.Floor(y), (int)Math.Floor(z));
            pos.dimension = dimension;
            double fx = x - pos.X, fz = z - pos.Z;
            for (int i = 0; i <= reach && pos.Y > 0; i++, pos.Y--)
            {
                var block = blocks.GetBlock(pos, BlockLayersAccess.Solid);
                if (block == null || block.Id == 0) continue;
                var boxes = block.GetCollisionBoxes(blocks, pos);
                if (boxes == null) continue;
                double top = double.NaN;
                foreach (var b in boxes)
                    if (fx >= b.X1 && fx <= b.X2 && fz >= b.Z1 && fz <= b.Z2 && !(b.Y2 <= top)) top = b.Y2;
                if (double.IsNaN(top)) continue;
                return pos.Y + top <= y + 0.01 ? pos.Y + top : double.NaN;
            }
            return double.NaN;
        }

        /// <summary>
        /// What a flyer keeps its distance from: the surface here and where it will be in the next three seconds, or the
        /// floor under it when it is below a roof, in a cave or under the trees.
        /// </summary>
        public static double FlightFloor(Entity e, double vx, double vz)
        {
            var blocks = e.World.BlockAccessor;
            double x = e.Pos.X, y = e.Pos.Y, z = e.Pos.Z, here = Surface(blocks, x, z);
            if (double.IsNaN(here) || e.Pos.Dimension != 0 || y < here - 1.5)
                return Below(blocks, x, y + 0.5, z, 40, e.Pos.Dimension);
            // At least every four blocks, so that it does not miss a single tree
            int looks = Math.Clamp((int)Math.Ceiling(0.75 * Math.Sqrt(vx * vx + vz * vz)), 4, 12);
            for (int i = 1; i <= looks; i++)
            {
                double t = 3.0 * i / looks;
                double ahead = Surface(blocks, x + vx * t, z + vz * t);
                if (ahead > here) here = ahead;
            }
            return here;
        }
    }
}
