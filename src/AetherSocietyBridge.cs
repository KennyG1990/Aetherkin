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
    /// Optional, zero-hard-dependency two-way bridge connecting Aetherkin to Kin &amp; Craft
    /// and its Society Sim village economy whenever both mods are enabled.
    ///
    /// Integration contract:
    ///   1. Declares "Moshine" in modinfo.json + assets/aetherkin/config/villagerlink.json so Kin &amp; Craft
    ///      automatically lists Aetherkin on its Linked Mods page with an admin toggle.
    ///   2. Honors Kin &amp; Craft's "villagers.off" ObjectCache switch (AetherkinSystem.Rests).
    ///   3. Supplies config/villagertrades/prismwright.json so Society Sim villagers adopt the "prism wright"
    ///      trade, craft Resonance Prisms / Temporal Collars / Sky-Harnesses, stock village chests, and
    ///      record witnessed crafting history in Society Sim conversations.
    ///   4. Two-Way Ecological Behavior Bus:
    ///      - Publishes live creature actor state (scale, growth tier, diet, satiety, energy, activity, owner)
    ///        to ObjectCache["aetherkin.society.actors"] and prism demand counts to ObjectCache["aetherkin.society.demand"].
    ///      - Listens for external Society Sim directives via event "aetherkin:society-directive" and
    ///        ObjectCache["aetherkin.society.directives"].
    ///      - Issues logical village-coupled autonomous directives when Kin &amp; Craft residents are nearby:
    ///        colossal Sovereign Wyrms &amp; Elder Aurelungs coil around the highest local mountain peak outside town,
    ///        friendly companions visit village hearths at dusk, hungry herbivores forage outer glades, and
    ///        sky-mounts patrol settlement ridges well above roofs.
    /// </summary>
    public sealed class AetherSocietyBridge : IDisposable
    {
        /// <summary>
        /// Version of the exchange below (keys, events and their fields), as a number Kin &amp; Craft may leave beside its note.
        /// Without it the exchange is the first one. Raise it here only for a change an older Kin &amp; Craft cannot answer.
        /// </summary>
        public const string ContractCacheKey = "aetherkin.society.contract";
        public const int NeededContract = 1;

        public const string SnapshotCacheKey = "aetherkin.society.snapshot";
        public const string ActorsCacheKey = "aetherkin.society.actors";
        public const string DemandCacheKey = "aetherkin.society.demand";
        public const string DirectivesCacheKey = "aetherkin.society.directives";
        public const string BridgeStatusCacheKey = "aetherkin.society.bridgeStatus";
        public const string SightingEventName = "aetherkin:village-sighting";
        public const string DirectiveEventName = "aetherkin:society-directive";

        const double VillageSightRadius = 56.0;
        const double SightingCooldownHours = 2.0;
        const double ExternalSimStartupGraceSec = 24.0;
        const double ExternalSimActiveTtlSec = 90.0;
        const double SilenceSec = 300.0;

        readonly ICoreServerAPI sapi;
        readonly Dictionary<string, double> lastSightingHour = new(StringComparer.Ordinal);
        long tickListenerId;
        bool loggedFirstBusPublish;
        bool loggedFirstExternalDirective;
        bool loggedSilence;
        double startedAtRealSec;
        double quietSinceRealSec;
        double lastExternalDirectiveRealSec = -1.0;

        /// <summary>Stands still while the game is paused, as the simulation does.</summary>
        double NowRealSec() => sapi.World.ElapsedMilliseconds / 1000.0;

        public bool Active { get; private set; }
        public int ExternalDirectivesReceived { get; private set; }
        public bool ExternalSimActive =>
            lastExternalDirectiveRealSec > 0.0 && (NowRealSec() - lastExternalDirectiveRealSec) < ExternalSimActiveTtlSec;

        /// <summary>It is here and speaks. After five minutes in which it had nothing to say to creatures that wait, they decide for themselves.</summary>
        public bool Decides => Active && NowRealSec() - quietSinceRealSec <= SilenceSec;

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

            // The note tells that Kin & Craft is there, and the number whether it is understood. A mod ID tells neither.
            if (AetherkinSystem.SwitchedOff(sapi) == null)
            {
                sapi.Logger.Notification("[aetherkin] Kin & Craft is not here; the creatures live on their own.");
                return;
            }

            int contract = sapi.ObjectCache.TryGetValue(ContractCacheKey, out var said) && said is int number ? number : 1;
            if (contract < NeededContract)
            {
                sapi.Logger.Warning(
                    "[aetherkin] This Kin & Craft is too old for this Aetherkin (exchange {0}, needed {1}). Update Kin & Craft; until then the creatures live on their own.",
                    contract, NeededContract
                );
                return;
            }

            Active = true;
            startedAtRealSec = quietSinceRealSec = NowRealSec();
            lastExternalDirectiveRealSec = -1.0;
            ExternalDirectivesReceived = 0;
            loggedFirstExternalDirective = false;
            loggedSilence = false;
            sapi.Event.RegisterEventBusListener(OnExternalDirective, 0.5, DirectiveEventName);
            tickListenerId = sapi.Event.RegisterGameTickListener(OnMonitorTick, 4000);
            sapi.Logger.Notification(
                "[aetherkin] Kin & Craft is here (exchange {0}): creatures report to its simulation and follow it.", contract
            );
        }

        void OnExternalDirective(string eventName, ref EnumHandling handling, IAttribute data)
        {
            if (!Active || data is not ITreeAttribute tree) return;
            ApplyDirectiveTree(tree);
        }

        void ApplyDirectiveTree(ITreeAttribute tree)
        {
            if (tree == null || sapi?.World == null) return;
            long eid = tree.GetLong("entityId", 0);
            if (eid == 0) return;
            var ent = sapi.World.GetEntityById(eid);
            var eco = ent?.GetBehavior<EntityBehaviorAetherEcology>();
            if (eco == null) return;

            string directive = tree.GetString("directive", "");
            double tx = tree.GetDouble("x", ent.Pos.X);
            double ty = tree.GetDouble("y", ent.Pos.Y);
            double tz = tree.GetDouble("z", ent.Pos.Z);
            double durationHours = tree.GetDouble("durationHours", 1.5);
            eco.ApplySocietyDirective(directive, tx, ty, tz, durationHours, tree.GetLong("order", 0));

            lastExternalDirectiveRealSec = NowRealSec();
            ExternalDirectivesReceived++;
            if (!loggedFirstExternalDirective)
            {
                loggedFirstExternalDirective = true;
                sapi.Logger.Notification(
                    "[aetherkin] Live Society Sim WildlifeHost directive received ({0} -> {1} #{2}) — yielding autonomous behavior directly to Kin & Craft Society Sim.",
                    directive, ent.Code?.Path ?? "creature", eid
                );
            }
        }

        void DrainCachedDirectives()
        {
            if (!sapi.ObjectCache.TryGetValue(DirectivesCacheKey, out object raw) || raw == null) return;
            if (raw is ITreeAttribute single)
            {
                ApplyDirectiveTree(single);
            }
            else if (raw is IEnumerable<ITreeAttribute> batch)
            {
                foreach (var item in batch) ApplyDirectiveTree(item);
            }
            sapi.ObjectCache.Remove(DirectivesCacheKey);
        }

        /// <summary>By the class Kin &amp; Craft gives its villagers. What stands before the dot is a mod ID, and changes.</summary>
        static bool IsResident(Entity ent) => ent.Properties?.Class?.EndsWith(".Resident", StringComparison.Ordinal) == true;

        void OnMonitorTick(float dt)
        {
            if (!Active || sapi?.World?.LoadedEntities == null) return;

            DrainCachedDirectives();

            var residents = new List<Entity>();
            var aetherkin = new List<Entity>();

            foreach (var kv in sapi.World.LoadedEntities)
            {
                var ent = kv.Value;
                if (ent == null || !ent.Alive || ent.Code == null) continue;
                if (IsResident(ent))
                {
                    residents.Add(ent);
                }
                else if (ent.Code.Domain == "aetherkin")
                {
                    aetherkin.Add(ent);
                }
            }

            // Always publish live ecological actor records & Prism Wright demand for Society Sim
            var actors = new Dictionary<long, ITreeAttribute>(aetherkin.Count);
            var demand = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                ["aetherkin:resonanceprism-copper"] = 0,
                ["aetherkin:resonanceprism-brass"] = 0,
                ["aetherkin:temporalcollar"] = 0,
                ["aetherkin:skyharness"] = 0,
            };

            double nowHours = sapi.World.Calendar?.TotalHours ?? 0.0;
            float hourOfDay = sapi.World.Calendar?.HourOfDay ?? 12f;
            double radiusSq = VillageSightRadius * VillageSightRadius;
            var sightings = new List<string>();
            int waiting = 0;

            foreach (var creature in aetherkin)
            {
                var growth = creature.GetBehavior<EntityBehaviorAetherGrowth>();
                var eco = creature.GetBehavior<EntityBehaviorAetherEcology>();
                string species = creature.Code.Path;
                if (eco != null && (eco.OnItsOwn || !eco.TryGetActiveDirective(out _, out _))) waiting++;
                float scale = growth?.CurrentScale ?? 1.0f;
                bool isJuvenile = eco?.IsJuvenile ?? false;

                if (isJuvenile)
                {
                    demand["aetherkin:resonanceprism-copper"]++;
                    string cat = eco?.AscendCatalyst;
                    if (!string.IsNullOrEmpty(cat) && demand.ContainsKey(cat))
                        demand[cat]++;
                }
                else
                {
                    demand["aetherkin:resonanceprism-brass"]++;
                    if (creature.Properties?.Habitat == EnumHabitat.Air) demand["aetherkin:skyharness"]++;
                }

                // Publish rich Society Sim actor snapshot
                var rec = new TreeAttribute();
                rec.SetLong("entityId", creature.EntityId);
                rec.SetString("species", species);
                rec.SetString("entityCode", creature.Code.ToString());
                rec.SetFloat("scale", scale);
                rec.SetString("sizeTier", growth?.GetSizeTier() ?? "Mature");
                rec.SetFloat("lengthBlocks", growth?.EstimatedLengthBlocks ?? 1.6f);
                rec.SetBool("indeterminate", growth?.IsIndeterminate ?? false);
                rec.SetBool("juvenile", isJuvenile);
                rec.SetString("diet", eco?.DietDisplay ?? "Wild Forage");
                rec.SetFloat("satiety", eco?.Satiety ?? 0.7f);
                rec.SetFloat("energy", eco?.Energy ?? 0.8f);
                rec.SetFloat("trust", eco?.Trust ?? 0f);
                rec.SetBool("bonded", eco?.IsBonded ?? false);
                rec.SetString("owner", eco?.OwnerName ?? "");
                rec.SetString("activity", eco?.Activity ?? "Exploring");
                if (eco?.Order is { Number: not 0 } last) { rec.SetLong("order", last.Number); rec.SetString("orderState", last.State); }
                rec.SetDouble("x", creature.Pos.X);
                rec.SetDouble("y", creature.Pos.Y);
                rec.SetDouble("z", creature.Pos.Z);
                actors[creature.EntityId] = rec;

                if (residents.Count == 0) continue;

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

                double dist = Math.Sqrt(bestDistSq);
                rec.SetDouble("nearestVillageDist", dist);
                rec.SetString("nearestWitness", nearestVillager.GetName() ?? "villager");

                // Yield directly to Kin & Craft's live Society Sim WildlifeHost whenever active (and during its initial
                // 24s startup window) so local fallback never starves WildlifeClock.Step! Only fall back on older
                // Kin & Craft builds that do not emit aetherkin:society-directive events.
                bool allowLocalFallback = !ExternalSimActive && (NowRealSec() - startedAtRealSec) >= ExternalSimStartupGraceSec;
                if (allowLocalFallback && eco != null && !eco.TryGetActiveDirective(out _, out _))
                {
                    IssueVillageCoupledDirective(creature, eco, growth, nearestVillager, dist, hourOfDay);
                }

                // Keep unmounted giant wild flyers gracefully soaring well above village roofs
                if (creature.Properties?.Habitat == EnumHabitat.Air &&
                    (species is "sovereignwyrm" or "aurelung" or "prismwyvern" or "galewingmanta" or "glacierstrigid" or "borealdragon" or "siroccodrake" or "tempestleviathan" or "pyroclastwyvern" or "canopystag"))
                {
                    double roofClearY = nearestVillager.Pos.Y + Math.Max(10.0, 8.0 + scale * 2.2);
                    if (creature.Pos.Y < roofClearY && creature.Pos.Motion.Y < 0.04)
                    {
                        creature.Pos.Motion.Y += 0.025;
                    }
                }

                // Publish snapshot & throttled village sighting event for Society Sim witnesses/chronicles
                int rx = (int)Math.Floor(nearestVillager.Pos.X / 48.0);
                int rz = (int)Math.Floor(nearestVillager.Pos.Z / 48.0);
                string key = $"{species}@{rx},{rz}";
                sightings.Add($"{species}:{(isJuvenile ? "juvenile" : "adult")}:{scale:0.0}x:{dist:F0}m");

                if (!lastSightingHour.TryGetValue(key, out double prev) || nowHours - prev >= SightingCooldownHours)
                {
                    lastSightingHour[key] = nowHours;
                    var data = new TreeAttribute();
                    data.SetString("species", species);
                    data.SetString("entityCode", creature.Code.ToString());
                    data.SetBool("juvenile", isJuvenile);
                    data.SetFloat("scale", scale);
                    data.SetString("sizeTier", growth?.GetSizeTier() ?? "Mature");
                    data.SetString("diet", eco?.DietDisplay ?? "Wild Forage");
                    data.SetString("activity", eco?.Activity ?? "Exploring");
                    data.SetDouble("distance", dist);
                    data.SetDouble("x", creature.Pos.X);
                    data.SetDouble("y", creature.Pos.Y);
                    data.SetDouble("z", creature.Pos.Z);
                    data.SetString("witnessName", nearestVillager.GetName() ?? "villager");
                    data.SetDouble("hour", nowHours);
                    sapi.Event.PushEvent(SightingEventName, data);
                }
            }

            sapi.ObjectCache[ActorsCacheKey] = actors;
            sapi.ObjectCache[DemandCacheKey] = demand;
            sapi.ObjectCache[SnapshotCacheKey] = sightings.ToArray();
            var statusTree = new TreeAttribute();
            statusTree.SetBool("active", Active);
            statusTree.SetBool("externalSimActive", ExternalSimActive);
            statusTree.SetInt("externalDirectivesReceived", ExternalDirectivesReceived);
            statusTree.SetInt("trackedActors", actors.Count);
            statusTree.SetInt("nearSettlements", sightings.Count);
            sapi.ObjectCache[BridgeStatusCacheKey] = statusTree;

            // The simulation stands still while nobody plays, and has nothing to say to a creature that is still busy with its last directive.
            if (ExternalSimActive || waiting == 0 || sapi.World.AllOnlinePlayers.Length == 0)
            {
                quietSinceRealSec = NowRealSec();
                if (ExternalSimActive) loggedSilence = false;
            }
            else if (!loggedSilence && NowRealSec() - quietSinceRealSec > SilenceSec)
            {
                loggedSilence = true;
                sapi.Logger.Warning(
                    "[aetherkin] {0} creatures are loaded, but the simulation of Kin & Craft {1} for {2} minutes. They live on their own. If it stays so, Kin & Craft may be too old.",
                    actors.Count, ExternalDirectivesReceived == 0 ? "has sent them nothing" : "has fallen silent", (int)(SilenceSec / 60)
                );
            }

            if (!loggedFirstBusPublish && actors.Count > 0)
            {
                loggedFirstBusPublish = true;
                sapi.Logger.Notification(
                    "[aetherkin] Society Sim bus active: tracking {0} Aetherkin actors ({1} near settlements; demand copper={2} brass={3} harness={4}).",
                    actors.Count, sightings.Count,
                    demand["aetherkin:resonanceprism-copper"],
                    demand["aetherkin:resonanceprism-brass"],
                    demand["aetherkin:skyharness"]
                );
            }
        }

        void IssueVillageCoupledDirective(
            Entity creature,
            EntityBehaviorAetherEcology eco,
            EntityBehaviorAetherGrowth growth,
            Entity villager,
            double dist,
            float hourOfDay)
        {
            float scale = growth?.CurrentScale ?? 1.0f;
            bool isColossus = eco.IsMountainCoiler || ((growth?.IsIndeterminate ?? false) && scale >= 2.2f);
            bool isAir = creature.Properties?.Habitat == EnumHabitat.Air;

            if (isColossus && isAir)
            {
                // Colossal dragons coil around the tallest local mountain peak instead of crowding town roofs!
                Vec3d peak = eco.GetOrFindMountainPeakAnchor();
                double peakFromTown = peak.DistanceTo(villager.Pos.XYZ);
                if (peakFromTown >= 26.0)
                {
                    eco.ApplySocietyDirective("coil_peak", peak.X, peak.Y, peak.Z, durationHours: 2.0);
                }
                else
                {
                    eco.ApplySocietyDirective("avoid_village", villager.Pos.X, villager.Pos.Y, villager.Pos.Z, durationHours: 1.0);
                }
                return;
            }

            if (eco.Satiety < 0.40f)
            {
                // Hungry creatures forage in outer glades ~30 blocks away from village center
                double dx = creature.Pos.X - villager.Pos.X;
                double dz = creature.Pos.Z - villager.Pos.Z;
                double len = Math.Max(0.1, Math.Sqrt(dx * dx + dz * dz));
                double fx = villager.Pos.X + (dx / len) * 32.0;
                double fz = villager.Pos.Z + (dz / len) * 32.0;
                eco.ApplySocietyDirective("forage", fx, villager.Pos.Y, fz, durationHours: 1.2);
                return;
            }

            if (isAir)
            {
                if (dist < 22.0)
                {
                    eco.ApplySocietyDirective("avoid_village", villager.Pos.X, villager.Pos.Y, villager.Pos.Z, durationHours: 0.8);
                }
                else
                {
                    eco.ApplySocietyDirective("patrol_perimeter", villager.Pos.X, villager.Pos.Y + 12.0, villager.Pos.Z, durationHours: 1.5);
                }
                return;
            }

            // Friendly / bonded land companions stroll warmly near the village hearth during dusk/evening
            if ((eco.IsBonded || eco.Trust >= 20f) && (hourOfDay >= 17.5f || hourOfDay <= 7.0f) && dist > 10.0)
            {
                eco.ApplySocietyDirective("visit_village_hearth", villager.Pos.X, villager.Pos.Y, villager.Pos.Z, durationHours: 1.5);
            }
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
