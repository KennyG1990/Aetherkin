using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// Optional, zero-hard-dependency bridge plugging Aetherkin into Fang &amp; Forge (modid "fangforge")
    /// whenever both mods are enabled.
    ///
    /// - Registers Aetherkin's custom weapon trait &amp; armor set bonus delegates into Fang &amp; Forge's
    ///   ObjectCache buses (`fangforge.weaponTraits`, `fangforge.armorBonuses`) with zero reference
    ///   to FangAndForge.dll.
    /// - All 29 creature drop tables, armor sets, weapon lines &amp; trophy jewels are discovered
    ///   automatically by Fang &amp; Forge from `assets/aetherkin/config/fangforge/packs/*.json`.
    /// </summary>
    public sealed class AetherFangForgeBridge
    {
        public const string FangForgeModId = "fangforge";
        public bool Active { get; private set; }

        public void Register(ICoreAPI api)
        {
            if (api == null || AetherkinSystem.Rests(api) || !api.ModLoader.IsModEnabled(FangForgeModId))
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
                    if (pl == null || !pl.Alive) return;
                    double stab = pl.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    if (stab < 0.95)
                    {
                        pl.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + 0.008));
                    }
                };

                // Physical arctic thermal insulation for Boreal Frostguard 3pc (safe EntityBehaviorBodyTemperature!)
                armorHooks["aetherkin:boreal_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt == null) return;
                    if (bt.CurBodyTemperature < 36.4f)
                    {
                        bt.CurBodyTemperature = Math.Min(36.9f, bt.CurBodyTemperature + 0.14f);
                    }
                };

                // Physical desert heat-venting lining for Sirocco Sunscale 3pc (safe EntityBehaviorBodyTemperature!)
                armorHooks["aetherkin:sirocco_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt == null) return;
                    if (bt.CurBodyTemperature > 37.2f)
                    {
                        bt.CurBodyTemperature = Math.Max(36.9f, bt.CurBodyTemperature - 0.12f);
                    }
                };

                // Physical storm-sealed sea-scale insulation for Monsoon Tideplate 3pc (safe EntityBehaviorBodyTemperature!)
                armorHooks["aetherkin:tempest_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt == null) return;
                    if (bt.CurBodyTemperature < 36.5f)
                    {
                        bt.CurBodyTemperature = Math.Min(36.9f, bt.CurBodyTemperature + 0.11f);
                    }
                };

                // Physical wax-sealed bog-bark warmth for Bogveil Scale 3pc (safe EntityBehaviorBodyTemperature!)
                armorHooks["aetherkin:bogveil_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt == null) return;
                    if (bt.CurBodyTemperature < 36.4f)
                    {
                        bt.CurBodyTemperature = Math.Min(36.8f, bt.CurBodyTemperature + 0.09f);
                    }
                };

                // Physical volcanic basalt insulation & thermal venting for Pyroclast Basaltplate 3pc
                armorHooks["aetherkin:pyroclast_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt == null) return;
                    if (bt.CurBodyTemperature > 37.1f)
                        bt.CurBodyTemperature = Math.Max(36.9f, bt.CurBodyTemperature - 0.14f);
                    else if (bt.CurBodyTemperature < 36.5f)
                        bt.CurBodyTemperature = Math.Min(36.9f, bt.CurBodyTemperature + 0.12f);
                };

                // Physical woodland resin-lined endurance for Sylvan Canopy-Guard 3pc
                armorHooks["aetherkin:canopy_3pc"] = ctx =>
                {
                    var pl = api.World?.PlayerByUid(ctx.GetString("playerUid"))?.Entity;
                    if (pl == null || !pl.Alive || pl.SidedProperties?.Behaviors == null) return;
                    var bt = pl.GetBehavior<EntityBehaviorBodyTemperature>();
                    if (bt != null && bt.CurBodyTemperature < 36.4f)
                    {
                        bt.CurBodyTemperature = Math.Min(36.8f, bt.CurBodyTemperature + 0.08f);
                    }
                    var hunger = pl.GetBehavior<EntityBehaviorHunger>();
                    if (hunger != null && pl.Controls.Sprint && hunger.Saturation < hunger.MaxSaturation * 0.92f)
                    {
                        hunger.Saturation = Math.Min(hunger.MaxSaturation, hunger.Saturation + 0.55f);
                    }
                };
            }

            api.Logger.Notification(
                "[aetherkin] Fang & Forge ({0}) detected on {1} — 103 creature materials, Crown carving, Boreal/Sirocco/Tempest/Bogveil/Pyroclast/Canopy/Sovereign armor hooks active.",
                FangForgeModId, api.Side
            );
        }
    }
}
