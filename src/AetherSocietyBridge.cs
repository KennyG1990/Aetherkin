using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace Aetherkin
{
    /// <summary>
    /// Optional, zero-hard-dependency bridge connecting Aetherkin to Kin &amp; Craft (modid "villagersample")
    /// and its Society Sim village economy whenever both mods are enabled.
    ///
    /// Integration contract (verified against Kin &amp; Craft LinkedMods.cs &amp; TradeFiles.cs):
    ///   1. Declares "Moshine" in modinfo.json + assets/aetherkin/config/villagerlink.json so Kin &amp; Craft
    ///      automatically lists Aetherkin on its Linked Mods page with an admin toggle.
    ///   2. Honors Kin &amp; Craft's "villagers.off" ObjectCache switch (AetherkinSystem.Rests).
    ///   3. Supplies config/villagertrades/prismwright.json so Society Sim villagers adopt the "prism wright"
    ///      trade, craft Resonance Prisms / Temporal Collars / Sky-Harnesses, stock village chests, and
    ///      record witnessed crafting history in Society Sim conversations.
    ///   4. Runs a lightweight server-side village awareness monitor publishing live creature sightings
    ///      near living settlements to ObjectCache["aetherkin.society.snapshot"] + event bus
    ///      "aetherkin:village-sighting", and keeping wild high-flyers respectfully above village roofs.
    /// </summary>
    public sealed class AetherSocietyBridge : IDisposable
    {
        public const string KinAndCraftModId = "villagersample";
        public const string SnapshotCacheKey = "aetherkin.society.snapshot";
        public const string SightingEventName = "aetherkin:village-sighting";
        const double VillageSightRadius = 48.0;
        const double SightingCooldownHours = 2.0;

        readonly ICoreServerAPI sapi;
        readonly Dictionary<string, double> lastSightingHour = new(StringComparer.Ordinal);
        long tickListenerId;

        public bool Active { get; private set; }

        public AetherSocietyBridge(ICoreServerAPI api)
        {
            sapi = api;
        }

        public void Start()
        {
            if (AetherkinSystem.Rests(sapi))
            {
                sapi.Logger.Notification("[aetherkin] Resting — switched off via Kin & Craft Linked Mods.");
                return;
            }

            if (!sapi.ModLoader.IsModEnabled(KinAndCraftModId))
            {
                sapi.Logger.Notification("[aetherkin] Kin & Craft ({0}) not detected; running standalone.", KinAndCraftModId);
                return;
            }

            Active = true;
            tickListenerId = sapi.Event.RegisterGameTickListener(OnMonitorTick, 4000);
            sapi.Logger.Notification(
                "[aetherkin] Kin & Craft ({0}) detected — Society Sim bridge active (prismwright villager trade + village creature sighting bus).",
                KinAndCraftModId
            );
        }

        void OnMonitorTick(float dt)
        {
            if (!Active || sapi?.World?.LoadedEntities == null) return;

            var residents = new List<Entity>();
            var aetherkin = new List<Entity>();

            foreach (var kv in sapi.World.LoadedEntities)
            {
                var ent = kv.Value;
                if (ent == null || !ent.Alive || ent.Code == null) continue;
                string domain = ent.Code.Domain;
                if (domain == KinAndCraftModId && ent.Code.Path.StartsWith("resident", StringComparison.Ordinal))
                {
                    residents.Add(ent);
                }
                else if (domain == "aetherkin")
                {
                    aetherkin.Add(ent);
                }
            }

            if (residents.Count == 0 || aetherkin.Count == 0)
            {
                sapi.ObjectCache[SnapshotCacheKey] = Array.Empty<string>();
                return;
            }

            double nowHours = sapi.World.Calendar?.TotalHours ?? 0.0;
            double radiusSq = VillageSightRadius * VillageSightRadius;
            var sightings = new List<string>();

            foreach (var creature in aetherkin)
            {
                Entity nearestVillager = null;
                double bestDistSq = radiusSq;

                for (int i = 0; i < residents.Count; i++)
                {
                    var r = residents[i];
                    if (r.Pos.Dimension != creature.Pos.Dimension) continue;
                    double dSq = creature.Pos.SquareDistanceTo(r.Pos);
                    if (dSq < bestDistSq)
                    {
                        bestDistSq = dSq;
                        nearestVillager = r;
                    }
                }

                if (nearestVillager == null) continue;

                string species = creature.Code.Path;
                bool isJuvenile = creature.Properties?.Tags != null &&
                                  (species is "glimmerkit" or "cloudling" or "quartzhatchling" or "cindernewt" or "silkgrub" or "driftray" or "kelppup" or "pebbleshell");
                double dist = Math.Sqrt(bestDistSq);

                // Keep unmounted giant wild flyers gracefully soaring well above village roofs
                if (creature.Properties?.Habitat == EnumHabitat.Air && (species is "aurelung" or "prismwyvern" or "galewingmanta"))
                {
                    double roofClearY = nearestVillager.Pos.Y + 9.5;
                    if (creature.Pos.Y < roofClearY && creature.Pos.Motion.Y < 0.04)
                    {
                        creature.Pos.Motion.Y += 0.02;
                    }
                }

                // Publish snapshot & throttled village sighting event for Society Sim witnesses/chronicles
                int rx = (int)Math.Floor(nearestVillager.Pos.X / 48.0);
                int rz = (int)Math.Floor(nearestVillager.Pos.Z / 48.0);
                string key = $"{species}@{rx},{rz}";
                sightings.Add($"{species}:{(isJuvenile ? "juvenile" : "adult")}:{dist:F0}m");

                if (!lastSightingHour.TryGetValue(key, out double prev) || nowHours - prev >= SightingCooldownHours)
                {
                    lastSightingHour[key] = nowHours;
                    var data = new TreeAttribute();
                    data.SetString("species", species);
                    data.SetString("entityCode", creature.Code.ToString());
                    data.SetBool("juvenile", isJuvenile);
                    data.SetDouble("distance", dist);
                    data.SetDouble("x", creature.Pos.X);
                    data.SetDouble("y", creature.Pos.Y);
                    data.SetDouble("z", creature.Pos.Z);
                    data.SetString("witnessName", nearestVillager.GetName() ?? "villager");
                    data.SetDouble("hour", nowHours);
                    sapi.Event.PushEvent(SightingEventName, data);
                }
            }

            sapi.ObjectCache[SnapshotCacheKey] = sightings.ToArray();
        }

        public void Dispose()
        {
            if (tickListenerId != 0)
            {
                sapi.Event.UnregisterGameTickListener(tickListenerId);
                tickListenerId = 0;
            }
            Active = false;
        }
    }
}
