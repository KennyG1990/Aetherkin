using System;
using System.Reflection;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin.Motion
{
    /// <summary>The smallest world that answers the rig: it is the client, and every call it does not know returns nothing.</summary>
    public class World : DispatchProxy
    {
        public IBlockAccessor Blocks;

        public static IWorldAccessor Client(IBlockAccessor blocks = null)
        {
            var w = Create<IWorldAccessor, World>();
            ((World)(object)w).Blocks = blocks;
            return w;
        }

        protected override object Invoke(MethodInfo m, object[] args) => m.Name switch
        {
            "get_Side" => EnumAppSide.Client,
            "get_BlockAccessor" => Blocks,
            _ => m.ReturnType.IsValueType && m.ReturnType != typeof(void) ? Activator.CreateInstance(m.ReturnType) : null
        };
    }

    /// <summary>Ground whose top depends only on z. Half a block more than a whole number is a fence: one block with a tall box.</summary>
    public class Ground : DispatchProxy
    {
        System.Func<int, int, float> topAt;

        public static IBlockAccessor With(System.Func<int, float> topAt) => With((x, z) => topAt(z));

        public static IBlockAccessor With(System.Func<int, int, float> topAt)
        {
            var g = Create<IBlockAccessor, Ground>();
            ((Ground)(object)g).topAt = topAt;
            return g;
        }

        protected override object Invoke(MethodInfo m, object[] args)
        {
            var pos = args.Length > 0 && args[0] is BlockPos p ? p : args.Length > 2 && args[0] is int x && args[1] is int y && args[2] is int z ? new BlockPos(x, y, z, 0) : null;
            if (!m.Name.StartsWith("GetBlock") || m.ReturnType != typeof(Block) || pos == null) return m.ReturnType.IsValueType && m.ReturnType != typeof(void) ? Activator.CreateInstance(m.ReturnType) : null;
            float top = topAt(pos.X, pos.Z); int last = (int)Math.Floor(top) - 1;
            if (args.Length > 1 && args[1] is int layer && layer == BlockLayersAccess.Fluid || pos.Y > last) return new Block { BlockId = 0 };
            return new Block { BlockId = 1, CollisionBoxes = new[] { new Cuboidf(0, 0, 0, 1, pos.Y == last ? top - last : 1, 1) } };
        }
    }
}
