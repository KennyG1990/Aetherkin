using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Aetherkin
{
    /// <summary>
    /// Lets the kelp live. The game looks at blocks by chance to let plants grow, but where there is water in a block it looks at the water
    /// only, and never at the plant in it. So the kelp gets its looks from here: as often as the game would, as far from the players, and only
    /// in chunks that have kelp. A chunk without any is asked again after a minute or two.
    /// </summary>
    public sealed class AetherTide : IDisposable
    {
        const int Size = GlobalConstants.ChunkSize, Every = 3000, Most = 200000; // milliseconds between two rounds, and the looks of a round, which only time that is moved on very fast would exceed
        readonly ICoreServerAPI api; readonly long listener; readonly Random rand = new();
        readonly Dictionary<Vec3i, (bool Kelp, long Until)> known = new(); readonly HashSet<Vec3i> done = new(); readonly List<int> palette = new(); bool[] kelp;

        public AetherTide(ICoreServerAPI api) { this.api = api; listener = api.Event.RegisterGameTickListener(Look, Every); }
        public void Dispose() => api.Event.UnregisterGameTickListener(listener);

        void Look(float dt)
        {
            var config = api.Server.Config; var players = new List<Vec3i>();
            foreach (var p in api.World.AllOnlinePlayers)
                if (p is IServerPlayer { ConnectionState: EnumClientState.Playing, Entity.Pos: { } at }) players.Add(new Vec3i((int)at.X / Size, at.AsBlockPos.InternalY / Size, (int)at.Z / Size));
            Round(players, config.BlockTickChunkRange, config.RandomBlockTicksPerChunk * api.World.Calendar.SpeedOfTime / 60.0 * Math.Min(dt * 1000, 2 * Every) / Math.Max(1, config.BlockTickInterval));
        }

        /// <summary>One round: so many looks at every chunk with kelp round these ones. Returns how many chunks that were.</summary>
        public int Round(List<Vec3i> middles, int range, double looks)
        {
            if (looks <= 0) return 0;
            if (kelp == null) { kelp = new bool[api.World.Blocks.Count]; foreach (var b in api.World.Blocks) kelp[b.Id] = b is BlockAetherKelp; }
            done.Clear(); if (known.Count > 50000) known.Clear(); long now = api.World.ElapsedMilliseconds; int found = 0, left = Most;
            foreach (var m in middles) for (int dy = -range; dy <= range; dy++) for (int dz = -range; dz <= range; dz++) for (int dx = -range; dx <= range; dx++)
            {
                var at = new Vec3i(m.X + dx, m.Y + dy, m.Z + dz); bool asked = known.TryGetValue(at, out var last) && now < last.Until;
                if (asked && !last.Kelp || !done.Add(at) || at.X < 0 || at.Y < 0 || at.Z < 0 || api.World.BlockAccessor.GetChunk(at.X, at.Y, at.Z) is not { } chunk) continue;
                if (!asked)
                {
                    chunk.Unpack_ReadOnly(); palette.Clear(); chunk.Data.FuzzyListBlockIds(palette); bool has = palette.Exists(id => id > 0 && id < kelp.Length && kelp[id]);
                    known[at] = (has, now + 60000 + rand.Next(60000)); if (!has) continue;
                }
                found++; int count = (int)looks + (rand.NextDouble() < looks % 1 ? 1 : 0);
                count = Math.Min(count, Math.Min(Size * Size * Size, left)); left -= count;
                for (; count > 0; count--)
                {
                    int x = rand.Next(Size), y = rand.Next(Size), z = rand.Next(Size), id = chunk.UnpackAndReadBlock((y * Size + z) * Size + x, BlockLayersAccess.Solid);
                    if (id > 0 && id < kelp.Length && kelp[id]) Look(api.World, new BlockPos(at.X * Size + x, at.Y * Size % BlockPos.DimensionBoundary + y, at.Z * Size + z, at.Y * Size / BlockPos.DimensionBoundary), rand);
                }
            }
            return found;
        }

        /// <summary>One look at one plant, as the game does it on land.</summary>
        public static void Look(IWorldAccessor world, BlockPos pos, Random rand)
        {
            if (world.BlockAccessor.GetBlock(pos, BlockLayersAccess.Solid) is BlockAetherKelp { Life: { } life } && life.Due(world, pos, rand)) life.Live(world, pos);
        }
    }
}
