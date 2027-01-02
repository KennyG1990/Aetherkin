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

        /// <summary>
        /// Re-applies spawn conditions once the savegame's world configuration ("aetherkinCreatures") is loaded,
        /// composing idempotently with AetherkinConfig baselines so worldconfig and ModConfig never double-multiply.
        /// </summary>
        public static void Counts(ICoreServerAPI api)
        {
            if (api == null) return;
            float times = Math.Clamp((api.World?.Config?.GetAsString(Setting, "1") ?? "1").ToFloat(1), 0, 10);
            AetherkinConfig.ApplySpawnConditions(api);
            if (times != 1f)
            {
                api.Logger.Notification("[aetherkin] Wild creatures world setting: {0} times the usual number.", times);
            }
        }
    }
}
