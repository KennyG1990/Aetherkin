using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ProtoBuf;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin
{
    [ProtoContract]
    public sealed class AetherkinConfigPacket
    {
        [ProtoMember(1)]
        public string Json { get; set; } = "";

        [ProtoMember(2)]
        public bool CanEdit { get; set; }
    }

    public enum AetherMountAttackKind
    {
        Breath = 0,
        Melee = 1
    }

    [ProtoContract]
    public sealed class AetherkinMountAttackPacket
    {
        [ProtoMember(1)]
        public long MountEntityId { get; set; }

        [ProtoMember(2)]
        public int AttackKind { get; set; }
    }

    /// <summary>
    /// Handles multiplayer server-authoritative configuration sync, admin updates, rider mount-attack packets,
    /// client hotkeys/commands to open the native Config GUI, and server diagnostic / selftest commands.
    /// Zero third-party mod dependencies.
    /// </summary>
    public sealed class AetherkinConfigSync : IDisposable
    {
        public const string ChannelName = "aetherkin:config";
        public const string HotkeyConfig = "aetherkin-config";
        public const string HotkeyMountAttack = "aetherkin-mountattack";
        public const string HotkeyMountMelee = "aetherkin-mountmelee";

        ICoreServerAPI sapi;
        ICoreClientAPI capi;
        IServerNetworkChannel serverChannel;
        IClientNetworkChannel clientChannel;
        AetherkinConfigGui configGui;

        public bool ClientCanEdit { get; private set; } = true;

        public void StartServer(ICoreServerAPI api)
        {
            sapi = api;
            serverChannel = api.Network.RegisterChannel(ChannelName)
                .RegisterMessageType<AetherkinConfigPacket>()
                .RegisterMessageType<AetherkinMountAttackPacket>()
                .SetMessageHandler<AetherkinConfigPacket>(OnClientConfigUpdate)
                .SetMessageHandler<AetherkinMountAttackPacket>(OnClientMountAttack);

            api.Event.PlayerJoin += OnPlayerJoin;
            RegisterServerCommands(api);
        }

        public void StartClient(ICoreClientAPI api)
        {
            capi = api;
            clientChannel = api.Network.RegisterChannel(ChannelName)
                .RegisterMessageType<AetherkinConfigPacket>()
                .RegisterMessageType<AetherkinMountAttackPacket>()
                .SetMessageHandler<AetherkinConfigPacket>(OnServerConfigSync);

            api.Input.RegisterHotKey(HotkeyConfig, "Aetherkin: Mod Config Menu", GlKeys.K, HotkeyType.GUIOrOtherControls, ctrlPressed: true, shiftPressed: true);
            api.Input.SetHotKeyHandler(HotkeyConfig, _ =>
            {
                ToggleConfigDialog();
                return true;
            });

            api.Input.RegisterHotKey(HotkeyMountAttack, "Aetherkin: Mount Breath Attack", GlKeys.R, HotkeyType.CharacterControls);
            api.Input.SetHotKeyHandler(HotkeyMountAttack, _ => RequestMountAttack(AetherMountAttackKind.Breath));

            api.Input.RegisterHotKey(HotkeyMountMelee, "Aetherkin: Mount Bite / Claw Attack", GlKeys.V, HotkeyType.CharacterControls);
            api.Input.SetHotKeyHandler(HotkeyMountMelee, _ => RequestMountAttack(AetherMountAttackKind.Melee));

            api.ChatCommands.Create("aetherkinconfig")
                .WithAlias("akconfig")
                .WithDescription("Open the native Aetherkin Mod Configuration Menu.")
                .HandleWith(_ =>
                {
                    ToggleConfigDialog();
                    return TextCommandResult.Success();
                });
        }

        void OnPlayerJoin(IServerPlayer player)
        {
            if (serverChannel == null || player == null) return;
            bool canEdit = player.HasPrivilege(Privilege.controlserver);
            serverChannel.SendPacket(new AetherkinConfigPacket
            {
                Json = JsonConvert.SerializeObject(AetherkinConfig.Current),
                CanEdit = canEdit
            }, player);
        }

        void OnClientConfigUpdate(IServerPlayer fromPlayer, AetherkinConfigPacket pkt)
        {
            if (sapi == null || fromPlayer == null || pkt == null) return;
            if (!fromPlayer.HasPrivilege(Privilege.controlserver))
            {
                fromPlayer.SendMessage(GlobalConstants.GeneralChatGroup, "[Aetherkin] Only server administrators can change server config.", EnumChatType.CommandError);
                OnPlayerJoin(fromPlayer);
                return;
            }

            try
            {
                var updated = JsonConvert.DeserializeObject<AetherkinConfig>(pkt.Json);
                if (updated == null) return;
                ApplyAndBroadcastServerConfig(updated);
                fromPlayer.SendMessage(GlobalConstants.GeneralChatGroup, "[Aetherkin] Configuration saved and synced to all players.", EnumChatType.Notification);
            }
            catch (Exception ex)
            {
                sapi.Logger.Warning("[aetherkin] Rejected malformed config update from {0}: {1}", fromPlayer.PlayerName, ex.Message);
            }
        }

        public void ApplyAndBroadcastServerConfig(AetherkinConfig updated)
        {
            if (sapi == null || updated == null) return;
            AetherkinConfig.Save(sapi, updated);
            AetherkinConfig.ApplySpawnConditions(sapi);
            BroadcastConfigToAll();
        }

        void BroadcastConfigToAll()
        {
            if (sapi == null || serverChannel == null) return;
            string json = JsonConvert.SerializeObject(AetherkinConfig.Current);
            foreach (var p in sapi.World.AllOnlinePlayers)
            {
                if (p is IServerPlayer sp)
                {
                    serverChannel.SendPacket(new AetherkinConfigPacket
                    {
                        Json = json,
                        CanEdit = sp.HasPrivilege(Privilege.controlserver)
                    }, sp);
                }
            }
        }

        void OnClientMountAttack(IServerPlayer fromPlayer, AetherkinMountAttackPacket pkt)
        {
            if (sapi == null || fromPlayer?.Entity == null || AetherkinSystem.Rests(sapi)) return;
            var mountedOn = fromPlayer.Entity.MountedOn?.Entity as EntityAetherBase;
            if (mountedOn == null) return;
            if (pkt != null && pkt.MountEntityId != 0 && mountedOn.EntityId != pkt.MountEntityId) return;

            var kind = (AetherMountAttackKind)(pkt?.AttackKind ?? 0);
            bool ok = kind == AetherMountAttackKind.Melee
                ? AetherElementalAttacks.TryRiderMelee(mountedOn, fromPlayer, out string feedback)
                : AetherElementalAttacks.TryRiderBreath(mountedOn, fromPlayer, out feedback);
            if (!ok && !string.IsNullOrEmpty(feedback))
            {
                fromPlayer.SendMessage(GlobalConstants.GeneralChatGroup, $"[Aetherkin] {feedback}", EnumChatType.Notification);
            }
        }

        void OnServerConfigSync(AetherkinConfigPacket pkt)
        {
            if (pkt == null || string.IsNullOrWhiteSpace(pkt.Json)) return;
            try
            {
                var synced = JsonConvert.DeserializeObject<AetherkinConfig>(pkt.Json);
                if (synced != null)
                {
                    AetherkinConfig.SetActive(synced);
                    ClientCanEdit = pkt.CanEdit;
                    configGui?.RefreshFromActiveConfig();
                }
            }
            catch (Exception ex)
            {
                capi?.Logger.Warning("[aetherkin] Could not apply synced server config: {0}", ex.Message);
            }
        }

        public void ToggleConfigDialog()
        {
            if (capi == null) return;
            configGui ??= new AetherkinConfigGui(capi, this);
            if (configGui.IsOpened()) configGui.TryClose();
            else
            {
                configGui.ReloadDraftFromActive();
                configGui.TryOpen();
            }
        }

        public bool SendClientConfigUpdate(AetherkinConfig updated)
        {
            if (capi == null || updated == null) return false;
            updated.EnsureDefaultsAndClamp();
            AetherkinConfig.SetActive(updated);
            if (clientChannel != null && clientChannel.Connected)
            {
                clientChannel.SendPacket(new AetherkinConfigPacket
                {
                    Json = JsonConvert.SerializeObject(updated),
                    CanEdit = ClientCanEdit
                });
                return true;
            }
            AetherkinConfig.Save(capi, updated);
            return false;
        }

        bool RequestMountAttack(AetherMountAttackKind kind)
        {
            if (capi?.World?.Player?.Entity == null || clientChannel == null || !clientChannel.Connected) return false;
            var mount = capi.World.Player.Entity.MountedOn?.Entity as EntityAetherBase;
            if (mount == null) return false;
            clientChannel.SendPacket(new AetherkinMountAttackPacket
            {
                MountEntityId = mount.EntityId,
                AttackKind = (int)kind
            });
            return true;
        }

        void RegisterServerCommands(ICoreServerAPI api)
        {
            var parsers = api.ChatCommands.Parsers;
            api.ChatCommands.Create("aetherkin")
                .WithAlias("ak")
                .WithDescription("Manage Aetherkin configuration, spawn controls, riding toggles, and live server diagnostics.")
                .RequiresPrivilege(Privilege.chat)
                .BeginSubCommand("config")
                    .WithDescription("Show active Aetherkin config summary (use 'reload' or 'reset' with admin privilege).")
                    .RequiresPrivilege(Privilege.chat)
                    .WithArgs(parsers.OptionalWordRange("action", "show", "reload", "reset"))
                    .HandleWith(args => HandleConfigCommand(api, args))
                .EndSubCommand()
                .BeginSubCommand("spawnrate")
                    .WithDescription("Set global Aetherkin spawn rate multiplier (0.0 to 3.0) and persist immediately.")
                    .RequiresPrivilege(Privilege.controlserver)
                    .WithArgs(parsers.Float("multiplier"))
                    .HandleWith(args =>
                    {
                        var cfg = AetherkinConfig.Current.Clone();
                        cfg.SpawnRateMultiplier = (float)args[0];
                        ApplyAndBroadcastServerConfig(cfg);
                        return TextCommandResult.Success($"[Aetherkin] SpawnRateMultiplier set to {AetherkinConfig.Current.SpawnRateMultiplier:0.00}x and synced.");
                    })
                .EndSubCommand()
                .BeginSubCommand("riding")
                    .WithDescription("Enable/disable riding globally or for a specific mount species (e.g. /ak riding off, /ak riding sovereignwyrm off).")
                    .RequiresPrivilege(Privilege.controlserver)
                    .WithArgs(parsers.Word("target"), parsers.OptionalWordRange("state", "on", "off"))
                    .HandleWith(args => HandleRidingCommand(args))
                .EndSubCommand()
                .BeginSubCommand("mountdist")
                    .WithDescription("Set maximum mount distance in blocks (2.0 to 12.0).")
                    .RequiresPrivilege(Privilege.controlserver)
                    .WithArgs(parsers.Float("blocks"))
                    .HandleWith(args =>
                    {
                        var cfg = AetherkinConfig.Current.Clone();
                        cfg.MaxMountDistanceBlocks = (float)args[0];
                        ApplyAndBroadcastServerConfig(cfg);
                        return TextCommandResult.Success($"[Aetherkin] MaxMountDistanceBlocks set to {AetherkinConfig.Current.MaxMountDistanceBlocks:0.0} blocks.");
                    })
                .EndSubCommand()
                .BeginSubCommand("counts")
                    .WithDescription("Count loaded Aetherkin vs total entities on the server.")
                    .RequiresPrivilege(Privilege.controlserver)
                    .HandleWith(_ => HandleCountsCommand(api))
                .EndSubCommand()
                .BeginSubCommand("selftest")
                    .WithDescription("Run live server verification of spawns, 50-block mount guard, per-species riding disable, config save/reload, and mount attack.")
                    .RequiresPrivilege(Privilege.controlserver)
                    .HandleWith(_ => RunSelfTest(api))
                .EndSubCommand();
        }

        TextCommandResult HandleConfigCommand(ICoreServerAPI api, TextCommandCallingArgs args)
        {
            string action = (args[0] as string ?? "show").ToLowerInvariant();
            if (action == "reload")
            {
                if (!args.Caller.HasPrivilege(Privilege.controlserver))
                    return TextCommandResult.Error("Requires controlserver privilege.");
                var reloaded = AetherkinConfig.LoadOrCreate(api);
                AetherkinConfig.ApplySpawnConditions(api);
                BroadcastConfigToAll();
                return TextCommandResult.Success($"[Aetherkin] Reloaded {AetherkinConfig.FileName} (spawnMult={reloaded.SpawnRateMultiplier:0.00}x, riding={reloaded.AllowRiding}, maxMountDist={reloaded.MaxMountDistanceBlocks:0.0}).");
            }
            if (action == "reset")
            {
                if (!args.Caller.HasPrivilege(Privilege.controlserver))
                    return TextCommandResult.Error("Requires controlserver privilege.");
                ApplyAndBroadcastServerConfig(AetherkinConfig.CreateDefault());
                return TextCommandResult.Success("[Aetherkin] Restored default configuration and synced to all clients.");
            }

            var c = AetherkinConfig.Current;
            int disabledMounts = 0;
            foreach (var sp in AetherkinConfig.RideableSpecies)
                if (c.RideableSpeciesEnabled.TryGetValue(sp.Code, out bool on) && !on) disabledMounts++;
            int disabledSpecies = 0;
            foreach (var sp in AetherkinConfig.AllSpecies)
                if (c.SpeciesSpawningEnabled.TryGetValue(sp.Code, out bool on) && !on) disabledSpecies++;

            bool biomesLoaded = api.ModLoader?.IsModEnabled("biomes") == true;
            return TextCommandResult.Success(
                $"[Aetherkin Config] Spawning={c.EnableSpawning} (mult={c.SpawnRateMultiplier:0.00}x, wg={c.WorldgenSpawnMultiplier:0.00}x, rt={c.RuntimeSpawnMultiplier:0.00}x, cap={c.MaxGlobalAetherkinRuntimeCap}, disabledSpecies={disabledSpecies}, biomesCompat={(biomesLoaded ? "active" : "standby")}) | " +
                $"Riding={c.AllowRiding} (fly={c.AllowFlyingMounts}, land={c.AllowLandMounts}, requireBond={c.RequireBondToRide}, maxReach={c.MaxMountDistanceBlocks:0.0}m, speed={c.MountSpeedMultiplier:0.00}x, disabledMounts={disabledMounts}, mountAttack={c.AllowRiderMountAttack} [V:{c.RiderMeleeCooldownSeconds:0.0}s / R:{c.RiderAttackCooldownSeconds:0.0}s], pvp={c.AllowMountAttackPvP}) | " +
                $"Ecology (trust={c.TrustGainMultiplier:0.00}x, growth={c.GrowthSpeedMultiplier:0.00}x, breeding={c.EnableBreeding}, weather={c.EnableCreatureWeatherEffects}, vocals={c.EnableVocalizations}). Open GUI with Ctrl+Shift+K or .aetherkinconfig."
            );
        }

        TextCommandResult HandleRidingCommand(TextCommandCallingArgs args)
        {
            string target = (args[0] as string ?? "").Trim().ToLowerInvariant();
            string stateStr = (args[1] as string ?? "").Trim().ToLowerInvariant();
            var cfg = AetherkinConfig.Current.Clone();

            if (target is "on" or "off")
            {
                cfg.AllowRiding = target == "on";
                ApplyAndBroadcastServerConfig(cfg);
                return TextCommandResult.Success($"[Aetherkin] Global riding set to {cfg.AllowRiding}.");
            }
            if (target is "fly" or "flying")
            {
                cfg.AllowFlyingMounts = stateStr != "off";
                ApplyAndBroadcastServerConfig(cfg);
                return TextCommandResult.Success($"[Aetherkin] Flying mounts set to {cfg.AllowFlyingMounts}.");
            }
            if (target is "land")
            {
                cfg.AllowLandMounts = stateStr != "off";
                ApplyAndBroadcastServerConfig(cfg);
                return TextCommandResult.Success($"[Aetherkin] Land mounts set to {cfg.AllowLandMounts}.");
            }
            if (AetherkinConfig.TryGetSpeciesMeta(target, out var meta) && meta.IsRideable)
            {
                bool on = stateStr != "off";
                cfg.RideableSpeciesEnabled[meta.Code] = on;
                ApplyAndBroadcastServerConfig(cfg);
                return TextCommandResult.Success($"[Aetherkin] Riding {meta.DisplayName} ({meta.Code}) set to {on}.");
            }
            return TextCommandResult.Error($"Unknown riding target '{target}'. Use on/off, fly/land, or a rideable species code (e.g. sovereignwyrm, aurelung, kilndrake).");
        }

        static TextCommandResult HandleCountsCommand(ICoreServerAPI api)
        {
            int total = 0, aether = 0;
            var bySpecies = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var ent in api.World.LoadedEntities.Values)
            {
                if (ent == null || !ent.Alive) continue;
                total++;
                if (ent.Code?.Domain == "aetherkin")
                {
                    aether++;
                    string sp = ent.Code.Path;
                    bySpecies[sp] = bySpecies.TryGetValue(sp, out int n) ? n + 1 : 1;
                }
            }
            var sb = new StringBuilder();
            sb.Append($"[Aetherkin Counts] Loaded: {aether} Aetherkin / {total} total entities.");
            if (bySpecies.Count > 0)
            {
                sb.Append(" Breakdown: ");
                bool first = true;
                foreach (var kv in bySpecies)
                {
                    if (!first) sb.Append(", ");
                    sb.Append(kv.Key).Append('=').Append(kv.Value);
                    first = false;
                }
            }
            return TextCommandResult.Success(sb.ToString());
        }

        TextCommandResult RunSelfTest(ICoreServerAPI api)
        {
            var savedConfig = AetherkinConfig.Current.Clone();
            bool hadWorldCreatures = api.World?.Config?.HasAttribute(AetherWilds.Setting) == true;
            string savedWorldCreatures = hadWorldCreatures ? api.World.Config.GetAsString(AetherWilds.Setting, "1") : null;
            var failures = new List<string>();
            var passes = new List<string>();
            Entity testMount = null;
            Entity testTarget = null;
            Entity testBreathTarget = null;
            Entity testRider = null;

            try
            {
                // 1. Verify all 33 entity types exist & have calibrated spawn conditions + global runtime cap
                int speciesFound = 0;
                double sumWgAvg = 0.0;
                foreach (var sp in AetherkinConfig.AllSpecies)
                {
                    var et = api.World.GetEntityType(new AssetLocation("aetherkin", sp.Code));
                    if (et == null) { failures.Add($"Missing entity type aetherkin:{sp.Code}"); continue; }
                    speciesFound++;
                    var sc = et.Server?.SpawnConditions;
                    if (sc?.Worldgen?.TriesPerChunk != null) sumWgAvg += sc.Worldgen.TriesPerChunk.avg;
                    if (sc?.Runtime?.MaxQuantityByGroup == null || sc.Runtime.MaxQuantityByGroup.Code?.ToString() != "aetherkin:*")
                        failures.Add($"Missing global maxQuantityByGroup cap on {sp.Code}");
                }
                if (speciesFound == 33) passes.Add($"33/33 species registered (sumWgAvg={sumWgAvg:0.0000})");
                if (sumWgAvg > 0.25 && savedConfig.SpawnRateMultiplier <= 1.05f)
                    failures.Add($"Calibrated sumWgAvg too high: {sumWgAvg:0.0000}");

                // 2. Verify dynamic spawn config toggle (0x multiplier zeros all spawn rates; restoring recovers them)
                var zeroCfg = savedConfig.Clone();
                zeroCfg.SpawnRateMultiplier = 0f;
                AetherkinConfig.SetActive(zeroCfg);
                AetherkinConfig.ApplySpawnConditions(api);
                double zeroSum = 0.0;
                foreach (var sp in AetherkinConfig.AllSpecies)
                {
                    var et = api.World.GetEntityType(new AssetLocation("aetherkin", sp.Code));
                    zeroSum += (et?.Server?.SpawnConditions?.Worldgen?.TriesPerChunk?.avg ?? 0f) + (et?.Server?.SpawnConditions?.Runtime?.Chance ?? 0.0);
                }
                if (zeroSum == 0.0) passes.Add("SpawnRateMultiplier=0 cleanly zeros all 33 species");
                else failures.Add($"SpawnRateMultiplier=0 left residual spawn chance {zeroSum}");

                AetherkinConfig.SetActive(savedConfig);
                AetherkinConfig.ApplySpawnConditions(api);

                // 3. Spawn a live Sovereign Wyrm + test agent + test target to verify mount distance, riding disable, and natural breath
                int cx = api.WorldManager.MapSizeX / 2;
                int cz = api.WorldManager.MapSizeZ / 2;
                int cy = Math.Max(115, api.World.BlockAccessor.GetTerrainMapheightAt(new BlockPos(cx, 0, cz, 0)) + 2);

                var wyrmType = api.World.GetEntityType(new AssetLocation("aetherkin:sovereignwyrm"));
                var foxType = api.World.GetEntityType(new AssetLocation("aetherkin:chronofox"));
                testMount = api.World.ClassRegistry.CreateEntity(wyrmType);
                testMount.Pos.SetPos(cx + 0.5, cy, cz + 0.5);
                api.World.SpawnEntity(testMount);

                testRider = api.World.ClassRegistry.CreateEntity(foxType);
                testRider.Pos.SetPos(cx + 50.5, cy, cz + 0.5); // 50 blocks away!
                api.World.SpawnEntity(testRider);

                var cfg = AetherkinConfig.Current;
                // Negative test A: 50-block mount distance MUST be rejected!
                bool farAllowed = cfg.IsWithinMountDistance(testRider as EntityAgent, testMount, out double farDist);
                if (!farAllowed && farDist > 40.0) passes.Add($"50-block mount REJECTED (surfaceDist={farDist:0.0}m exceeds max={cfg.MaxMountDistanceBlocks:0.0}m)");
                else failures.Add($"50-block mount was NOT rejected (allowed={farAllowed}, dist={farDist:0.0})");

                // Positive test A: within reach (2.5 blocks from center) MUST be allowed!
                testRider.Pos.SetPos(cx + 2.5, cy, cz + 0.5);
                bool nearAllowed = cfg.IsWithinMountDistance(testRider as EntityAgent, testMount, out double nearDist);
                if (nearAllowed) passes.Add($"Close-range mount ALLOWED (surfaceDist={nearDist:0.0}m)");
                else failures.Add($"Close-range mount unexpectedly rejected (surfaceDist={nearDist:0.0}m)");

                // Negative test B: global AllowRiding=false and per-species disable MUST reject!
                var noRide = savedConfig.Clone();
                noRide.AllowRiding = false;
                if (!noRide.CanRideSpecies("sovereignwyrm", out _)) passes.Add("Global AllowRiding=false blocks mounting");
                else failures.Add("Global AllowRiding=false failed to block sovereignwyrm");

                var noWyrm = savedConfig.Clone();
                noWyrm.AllowRiding = true;
                noWyrm.RideableSpeciesEnabled["sovereignwyrm"] = false;
                if (!noWyrm.CanRideSpecies("sovereignwyrm", out _) && noWyrm.CanRideSpecies("kilndrake", out _))
                    passes.Add("Per-species disable blocks sovereignwyrm while keeping kilndrake rideable");
                else
                    failures.Add("Per-species riding disable check failed");

                // Negative test C: EntityBehaviorAetherRide.OnInteract & TryMount block far or disabled mounts
                var rideBeh = testMount.GetBehavior<EntityBehaviorAetherRide>();
                if (rideBeh != null)
                {
                    testRider.Pos.SetPos(cx + 50.5, cy, cz + 0.5);
                    AetherkinConfig.SetActive(savedConfig);
                    var handledFar = EnumHandling.PassThrough;
                    rideBeh.OnInteract(testRider as EntityAgent, null, null, EnumInteractMode.Interact, ref handledFar);
                    bool farTryMount = rideBeh.TryMount(testRider as EntityAgent);
                    if (handledFar == EnumHandling.PreventDefault && !farTryMount)
                        passes.Add("EntityBehaviorAetherRide.OnInteract & TryMount rejected 50-block mount");
                    else
                        failures.Add($"EntityBehaviorAetherRide failed 50-block rejection (handled={handledFar}, tryMount={farTryMount})");

                    testRider.Pos.SetPos(cx + 2.5, cy, cz + 0.5);
                    AetherkinConfig.SetActive(noWyrm);
                    var handledDisabled = EnumHandling.PassThrough;
                    rideBeh.OnInteract(testRider as EntityAgent, null, null, EnumInteractMode.Interact, ref handledDisabled);
                    bool disabledTryMount = rideBeh.TryMount(testRider as EntityAgent);
                    if (handledDisabled == EnumHandling.PreventDefault && !disabledTryMount)
                        passes.Add("EntityBehaviorAetherRide blocked species-disabled mount even at close range");
                    else
                        failures.Add($"EntityBehaviorAetherRide allowed species-disabled mount (handled={handledDisabled}, tryMount={disabledTryMount})");

                    AetherkinConfig.SetActive(savedConfig);
                }
                else
                {
                    failures.Add("Sovereign Wyrm missing EntityBehaviorAetherRide");
                }

                // 4. Positive + negative tests for natural mounted melee & breath attacks, friendly-fire guard, and dim != 0 atmosphere (#93)
                testTarget = api.World.ClassRegistry.CreateEntity(foxType);
                testTarget.Pos.SetPos(cx + 0.5, cy, cz + 3.5);
                api.World.SpawnEntity(testTarget);
                testMount.Pos.Yaw = 0f; // facing +Z toward test targets

                if (testMount is EntityAetherBase aetherMount)
                {
                    // 4a. Natural melee bite/claw attack
                    float hpBeforeMelee = testTarget.GetBehavior<EntityBehaviorHealth>()?.Health ?? 0f;
                    bool meleed = AetherElementalAttacks.ExecuteDirectedMelee(aetherMount, null, 0f, 0f, out int meleeHits);
                    float hpAfterMelee = testTarget.GetBehavior<EntityBehaviorHealth>()?.Health ?? 0f;
                    if (meleed && meleeHits >= 1 && hpAfterMelee < hpBeforeMelee)
                        passes.Add($"Mount natural melee attack hit target ({hpBeforeMelee:0.0} to {hpAfterMelee:0.0} HP)");
                    else
                        failures.Add($"Mount melee attack failed (meleed={meleed}, hits={meleeHits}, hp {hpBeforeMelee:0.0} to {hpAfterMelee:0.0})");

                    // 4b. Natural breath attack: spawn fresh target AFTER melee at cz + 9.5 (well outside max 4x melee reach, inside 13.5m breath range)
                    testBreathTarget = api.World.ClassRegistry.CreateEntity(foxType);
                    testBreathTarget.Pos.SetPos(cx + 0.5, cy, cz + 9.5);
                    api.World.SpawnEntity(testBreathTarget);

                    float hpBeforeBreath = testBreathTarget.GetBehavior<EntityBehaviorHealth>()?.Health ?? 0f;
                    bool breathed = AetherElementalAttacks.ExecuteDirectedBreath(aetherMount, null, 0f, 0f, out int breathHits);
                    float hpAfterBreath = testBreathTarget.GetBehavior<EntityBehaviorHealth>()?.Health ?? 0f;
                    if (breathed && breathHits >= 1 && hpAfterBreath < hpBeforeBreath)
                        passes.Add($"Mount natural breath attack hit target ({hpBeforeBreath:0.0} to {hpAfterBreath:0.0} HP)");
                    else
                        failures.Add($"Mount breath attack failed (breathed={breathed}, hits={breathHits}, hp {hpBeforeBreath:0.0} to {hpAfterBreath:0.0})");

                    // 4c. Friendly-fire protection (bonded companion cannot be hit when PvP disabled)
                    testTarget.WatchedAttributes.SetString(EntityBehaviorAetherEcology.AttrOwnerUid, "ally-uid");
                    bool friendlyBlocked = AetherElementalAttacks.IsFriendlyTarget(aetherMount, null, testTarget, allowMountPvP: false);
                    if (friendlyBlocked)
                        passes.Add("Friendly-fire protection blocks damage to bonded companions");
                    else
                        failures.Add("Friendly-fire guard failed to protect bonded companion");
                }

                // 4d. Issue #93: atmosphere in dimension 2 must keep normal air density (not vacuum at 65,536m)
                AetherAtmosphere.SampleAt(api.World, new Vec3d(cx + 0.5, cy + 2 * BlockPos.DimensionBoundary, cz + 0.5),
                    out _, out double dim2Density, out _, out _, dimension: 2);
                if (dim2Density > 0.70)
                    passes.Add($"Dimension-2 atmosphere healthy (rho={dim2Density:0.00} kg/m3)");
                else
                    failures.Add($"Dimension-2 atmosphere vacuum regression (rho={dim2Density:0.0000} kg/m3)");

                // 4e. Growing plants (0.10.0-rc.1): verify plant blocks & seeds registered and AetherWilds.Counts is idempotent
                string[] requiredPlantBlocks =
                {
                    "aetherkin:aetherplant-aetherbloom-sprout",
                    "aetherkin:aetherplant-canopyglowmoss-sprout",
                    "aetherkin:aetherplant-cinderwort-sprout",
                    "aetherkin:aetherplant-cloudspirereed-sprout",
                    "aetherkin:aetherseaplant-tideglass-sprout"
                };
                string[] requiredSeedItems =
                {
                    "aetherkin:aetherseed-aetherbloom",
                    "aetherkin:aetherseed-canopyglowmoss",
                    "aetherkin:aetherseed-cinderwort",
                    "aetherkin:aetherseed-cloudspirereed",
                    "aetherkin:aetherseed-tideglass"
                };
                int missingFlora = 0;
                foreach (var code in requiredPlantBlocks)
                    if (api.World.GetBlock(new AssetLocation(code)) == null) missingFlora++;
                foreach (var code in requiredSeedItems)
                    if (api.World.GetItem(new AssetLocation(code)) == null) missingFlora++;
                if (missingFlora == 0)
                    passes.Add("All 5 growing plant species and seed items registered");
                else
                    failures.Add($"Missing {missingFlora} growing plant block or seed registrations");

                var wildsTestCfg = AetherkinConfig.CreateDefault();
                AetherkinConfig.SetActive(wildsTestCfg);
                api.World.Config.SetString(AetherWilds.Setting, "1");
                AetherkinConfig.ApplySpawnConditions(api);
                double beforeWilds = api.World.GetEntityType(new AssetLocation("aetherkin:chronofox"))?.Server?.SpawnConditions?.Worldgen?.TriesPerChunk?.avg ?? 0.0;
                api.World.Config.SetString(AetherWilds.Setting, "0.3");
                AetherWilds.Counts(api);
                double afterWilds1 = api.World.GetEntityType(new AssetLocation("aetherkin:chronofox"))?.Server?.SpawnConditions?.Worldgen?.TriesPerChunk?.avg ?? 0.0;
                AetherWilds.Counts(api);
                double afterWilds2 = api.World.GetEntityType(new AssetLocation("aetherkin:chronofox"))?.Server?.SpawnConditions?.Worldgen?.TriesPerChunk?.avg ?? 0.0;
                if (beforeWilds > 0.0 && afterWilds1 > 0.0 && afterWilds1 < beforeWilds * 0.5 && Math.Abs(afterWilds2 - afterWilds1) < 1e-6)
                    passes.Add($"AetherWilds.Counts scales cleanly and is idempotent (1x={beforeWilds:0.0000}, 0.3x={afterWilds1:0.0000}, repeat={afterWilds2:0.0000})");
                else
                    failures.Add($"AetherWilds.Counts scaling or idempotency failed (1x={beforeWilds:0.0000}, first={afterWilds1:0.0000}, second={afterWilds2:0.0000})");

                // 4f. Issue #83: flyer landing status text reflects storm descent, shelter, roost descent, and resting immediately
                var mountEco = testMount?.GetBehavior<EntityBehaviorAetherEcology>();
                if (mountEco != null)
                {
                    mountEco.NotifyLandingState(sitsOut: false, flees: true, comes: true, lies: false);
                    string stormDesc = testMount.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                    mountEco.NotifyLandingState(sitsOut: true, flees: false, comes: false, lies: true);
                    string stormRest = testMount.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                    mountEco.NotifyLandingState(sitsOut: false, flees: false, comes: true, lies: false);
                    string roostDesc = testMount.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                    mountEco.NotifyLandingState(sitsOut: false, flees: false, comes: false, lies: true);
                    string roostRest = testMount.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrActivity, "");
                    if (stormDesc == "Looking for shelter from the wind" &&
                        stormRest == "Waiting for the wind to drop" &&
                        roostDesc == "Looking for a place to rest" &&
                        roostRest == "Resting")
                        passes.Add("Flyer landing activity text updates immediately across storm and roost phases");
                    else
                        failures.Add($"Flyer landing activity mismatch (stormDesc={stormDesc}, stormRest={stormRest}, roostDesc={roostDesc}, roostRest={roostRest})");
                }
                else
                {
                    failures.Add("Sovereign Wyrm missing EntityBehaviorAetherEcology for landing activity check");
                }

                // 5. Config save & reload roundtrip
                var roundtrip = savedConfig.Clone();
                roundtrip.MaxMountDistanceBlocks = 4.0f;
                AetherkinConfig.Save(api, roundtrip);
                var reloaded = AetherkinConfig.LoadOrCreate(api);
                if (Math.Abs(reloaded.MaxMountDistanceBlocks - 4.0f) < 0.01f)
                    passes.Add("ModConfig JSON save/reload roundtrip verified");
                else
                    failures.Add($"Config roundtrip mismatch: expected 4.0, got {reloaded.MaxMountDistanceBlocks}");
            }
            catch (Exception ex)
            {
                failures.Add($"Exception: {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                // Restore original world & mod config and clean up temporary test entities
                if (api.World?.Config != null)
                {
                    if (hadWorldCreatures)
                        api.World.Config.SetString(AetherWilds.Setting, savedWorldCreatures);
                    else
                        api.World.Config.RemoveAttribute(AetherWilds.Setting);
                }
                AetherkinConfig.Save(api, savedConfig);
                AetherkinConfig.ApplySpawnConditions(api);
                if (testMount != null && testMount.State != EnumEntityState.Despawned) api.World.DespawnEntity(testMount, new EntityDespawnData { Reason = EnumDespawnReason.Removed });
                if (testTarget != null && testTarget.State != EnumEntityState.Despawned) api.World.DespawnEntity(testTarget, new EntityDespawnData { Reason = EnumDespawnReason.Removed });
                if (testBreathTarget != null && testBreathTarget.State != EnumEntityState.Despawned) api.World.DespawnEntity(testBreathTarget, new EntityDespawnData { Reason = EnumDespawnReason.Removed });
                if (testRider != null && testRider.State != EnumEntityState.Despawned) api.World.DespawnEntity(testRider, new EntityDespawnData { Reason = EnumDespawnReason.Removed });
            }

            if (failures.Count == 0)
            {
                return TextCommandResult.Success($"[Aetherkin SelfTest PASSED] {passes.Count} checks OK: " + string.Join(" | ", passes));
            }
            return TextCommandResult.Error($"[Aetherkin SelfTest FAILED] {failures.Count} failure(s): " + string.Join(" ; ", failures));
        }

        public void Dispose()
        {
            if (sapi != null)
            {
                sapi.Event.PlayerJoin -= OnPlayerJoin;
                sapi = null;
            }
            configGui?.TryClose();
            configGui?.Dispose();
            configGui = null;
            serverChannel = null;
            clientChannel = null;
            capi = null;
        }
    }
}
