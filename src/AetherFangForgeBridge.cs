using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

namespace Aetherkin
{
    /// <summary>
    /// Optional, zero-hard-dependency bridge plugging Aetherkin into Fang &amp; Forge (modid "fangforge")
    /// whenever both mods are enabled.
    ///
    /// - Registers Aetherkin's custom weapon trait &amp; armor set bonus delegates into Fang &amp; Forge's
    ///   ObjectCache buses (`fangforge.weaponTraits`, `fangforge.armorBonuses`) with zero reference
    ///   to FangAndForge.dll.
    /// - All 17 creature drop tables, Sovereign Stormguard set &amp; Aetherkin weapon lines are discovered
    ///   automatically by Fang &amp; Forge from `assets/aetherkin/config/fangforge/packs/aetherkin.json`.
    /// </summary>
    public sealed class AetherFangForgeBridge
    {
        public const string FangForgeModId = "fangforge";
        public bool Active { get; private set; }

        public void Register(ICoreAPI api)
        {
            if (api == null || !api.ModLoader.IsModEnabled(FangForgeModId))
            {
                return;
            }

            Active = true;

            if (api.ObjectCache.TryGetValue("fangforge.weaponTraits", out var wObj) &&
                wObj is Dictionary<string, Action<ITreeAttribute>> traits)
            {
                traits["aetherkin:temporal_stability_on_kill"] = ctx =>
                {
                    if (ctx.GetString("trigger") != "kill") return;
                    var attacker = api.World?.GetEntityById(ctx.GetLong("attackerId"));
                    if (attacker == null) return;
                    double stab = attacker.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    attacker.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + ctx.GetDouble("value", 0.02)));
                };

                traits["aetherkin:sovereign_storm_burst"] = ctx =>
                {
                    if (ctx.GetString("trigger") != "kill") return;
                    var attacker = api.World?.GetEntityById(ctx.GetLong("attackerId"));
                    if (attacker == null) return;
                    double stab = attacker.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    attacker.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + ctx.GetDouble("value", 0.03)));
                };
            }

            if (api.ObjectCache.TryGetValue("fangforge.armorBonuses", out var aObj) &&
                aObj is Dictionary<string, Action<ITreeAttribute>> armorHooks)
            {
                armorHooks["aetherkin:sovereign_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null) return;
                    double stab = pl.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    if (stab < 0.95)
                    {
                        pl.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + 0.008));
                    }
                };
            }

            api.Logger.Notification(
                "[aetherkin] Fang & Forge ({0}) detected on {1} — 71 creature materials, Crown carving & Sovereign Stormguard hooks active.",
                FangForgeModId, api.Side
            );
        }
    }
}
