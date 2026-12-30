using System;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.API.Util;

namespace Aetherkin
{
    /// <summary>
    /// How many wild creatures a world gets. The numbers with each species are for a usual world. The world setting makes more or
    /// fewer of all of them, both in new land and of those that come later. Whoever is there already stays.
    /// </summary>
    public static class AetherWilds
    {
        public const string Setting = "aetherkinCreatures";

        /// <summary>Once, before the first land of this start is made.</summary>
        public static void Counts(ICoreServerAPI api)
        {
            float times = Math.Clamp(api.World.Config.GetAsString(Setting, "1").ToFloat(1), 0, 10);
            if (times == 1) return;
            foreach (var type in api.World.EntityTypes)
            {
                if (type.Code?.Domain != "aetherkin" || type.Server?.SpawnConditions is not { } wild) continue;
                if (wild.Worldgen?.TriesPerChunk is { } tries) tries.avg *= times;
                if (wild.Runtime is not { } later) continue;
                later.MaxQuantity = Of(later.MaxQuantity, times);
                if (later.MaxQuantityByGroup is { } all) all.MaxQuantity = Of(all.MaxQuantity, times);
            }
            api.Logger.Notification("[aetherkin] Wild creatures: {0} times the usual number.", times);
        }

        static int Of(int usual, float times) => times <= 0 ? 0 : Math.Max(1, (int)Math.Round(usual * times));
    }
}
