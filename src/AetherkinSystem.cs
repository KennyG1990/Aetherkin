using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Aetherkin
{
    public class AetherkinSystem : ModSystem
    {
        ICoreServerAPI serverApi;
        ICoreClientAPI clientApi;
        AetherTide tide;
        AetherSocietyBridge societyBridge;
        AetherWeatherSources sources; // one on each side
        AetherFangForgeBridge fangForgeBridge;
        AetherkinConfigSync configSync;

        // Run after Kin & Craft's LinkedMods.Decide() so api.ObjectCache["villagers.off"] is populated.
        public override double ExecuteOrder() => 0.5;

        /// <summary>True when Kin &amp; Craft's Linked Mods toggle has switched Aetherkin off for this world.</summary>
        public static bool Rests(ICoreAPI api) =>
            SwitchedOff(api) is { } mods && Array.IndexOf(mods, "aetherkin") >= 0;

        /// <summary>Whether the simulation of Kin &amp; Craft decides what the creatures do. Else they decide for themselves.</summary>
        public static bool SimulationDecides(ICoreAPI api) =>
            api.ModLoader.GetModSystem<AetherkinSystem>()?.societyBridge?.Decides == true;

        /// <summary>
        /// The mods the player has switched off in Kin &amp; Craft. Kin &amp; Craft leaves this note before any mod starts, also
        /// when nothing is off, whatever its own mod ID and version are. Null without Kin &amp; Craft.
        /// </summary>
        public static string[] SwitchedOff(ICoreAPI api) =>
            api?.ObjectCache != null && api.ObjectCache.TryGetValue("villagers.off", out var off) ? off as string[] : null;

        public override void Start(ICoreAPI api)
        {
            if (api is ICoreClientAPI capi) capi.RegisterEntityRendererClass("AetherShape", typeof(AetherShapeRenderer));

            // Stage II Adults & Sky Mounts + Colossal Sovereign Wyrm
            api.RegisterEntity("Aetherkin.EntityChronofox", typeof(EntityChronofox));
            api.RegisterEntity("Aetherkin.EntityGlimmerkit", typeof(EntityGlimmerkit));
            api.RegisterEntity("Aetherkin.EntityGalewingManta", typeof(EntityGalewingManta));
            api.RegisterEntity("Aetherkin.EntityAurelung", typeof(EntityAurelung));
            api.RegisterEntity("Aetherkin.EntitySovereignWyrm", typeof(EntitySovereignWyrm));
            api.RegisterEntity("Aetherkin.EntityPrismWyvern", typeof(EntityPrismWyvern));
            api.RegisterEntity("Aetherkin.EntityLumenmoth", typeof(EntityLumenmoth));
            api.RegisterEntity("Aetherkin.EntityKilnDrake", typeof(EntityKilnDrake));
            api.RegisterEntity("Aetherkin.EntityTidehound", typeof(EntityTidehound));
            api.RegisterEntity("Aetherkin.EntityMossback", typeof(EntityMossback));

            // Stage I Juveniles completing all 8 Wave 1-2 evolution lines
            api.RegisterEntity("Aetherkin.EntityCloudling", typeof(EntityCloudling));
            api.RegisterEntity("Aetherkin.EntityQuartzHatchling", typeof(EntityQuartzHatchling));
            api.RegisterEntity("Aetherkin.EntityCinderNewt", typeof(EntityCinderNewt));
            api.RegisterEntity("Aetherkin.EntitySilkgrub", typeof(EntitySilkgrub));
            api.RegisterEntity("Aetherkin.EntityDriftRay", typeof(EntityDriftRay));
            api.RegisterEntity("Aetherkin.EntityKelpPup", typeof(EntityKelpPup));
            api.RegisterEntity("Aetherkin.EntityPebbleShell", typeof(EntityPebbleShell));

            // Wave 3 Alpine Tundra & Deep Cavern Families
            api.RegisterEntity("Aetherkin.EntityRimeOwlet", typeof(EntityRimeOwlet));
            api.RegisterEntity("Aetherkin.EntityGlacierStrigid", typeof(EntityGlacierStrigid));
            api.RegisterEntity("Aetherkin.EntityGeodeKit", typeof(EntityGeodeKit));
            api.RegisterEntity("Aetherkin.EntityQuartzback", typeof(EntityQuartzback));

            // Wave 4 Climate-Shaping Boreal Frost & Sirocco Desert Dragon Families
            api.RegisterEntity("Aetherkin.EntityFrostling", typeof(EntityFrostling));
            api.RegisterEntity("Aetherkin.EntityBorealDragon", typeof(EntityBorealDragon));
            api.RegisterEntity("Aetherkin.EntityDuneSkink", typeof(EntityDuneSkink));
            api.RegisterEntity("Aetherkin.EntitySiroccoDrake", typeof(EntitySiroccoDrake));

            // Wave 5 Coastal Monsoon Sea-Dragon & Peat Bog Basilisk Families
            api.RegisterEntity("Aetherkin.EntityTideNewt", typeof(EntityTideNewt));
            api.RegisterEntity("Aetherkin.EntityTempestLeviathan", typeof(EntityTempestLeviathan));
            api.RegisterEntity("Aetherkin.EntityMireling", typeof(EntityMireling));
            api.RegisterEntity("Aetherkin.EntityBogstalker", typeof(EntityBogstalker));

            // Wave 6 Volcanic Pyroclast Wyvern & Old-Growth Canopy Stag-Drake Families (33 total creatures)
            api.RegisterEntity("Aetherkin.EntityCinderWhelp", typeof(EntityCinderWhelp));
            api.RegisterEntity("Aetherkin.EntityPyroclastWyvern", typeof(EntityPyroclastWyvern));
            api.RegisterEntity("Aetherkin.EntityBrambleKit", typeof(EntityBrambleKit));
            api.RegisterEntity("Aetherkin.EntityCanopyStag", typeof(EntityCanopyStag));

            api.RegisterBlockClass("BlockAetherEgg", typeof(BlockAetherEgg));
            api.RegisterBlockEntityClass("AetherEgg", typeof(BlockEntityAetherEgg));
            api.RegisterBlockClass("BlockAetherPlant", typeof(BlockAetherPlant));
            api.RegisterBlockClass("BlockAetherKelp", typeof(BlockAetherKelp));
            api.RegisterItemClass("ItemAetherSeed", typeof(ItemAetherSeed));
            PlantLife.Forget();

            Vintagestory.GameContent.AiTaskRegistry.Register<AiTaskAetherStay>(AiTaskAetherStay.Code);
            Vintagestory.GameContent.AiTaskRegistry.Register<AiTaskAetherShy>("aethershy");
            api.RegisterEntityBehaviorClass("aetherflight", typeof(EntityBehaviorAetherFlight));
            api.RegisterEntityBehaviorClass("aetherlocomotion", typeof(EntityBehaviorAetherLocomotion));
            api.RegisterEntityBehaviorClass("aethergrowth", typeof(EntityBehaviorAetherGrowth));
            api.RegisterEntityBehaviorClass("aetherecology", typeof(EntityBehaviorAetherEcology));
            api.RegisterEntityBehaviorClass("aetherride", typeof(EntityBehaviorAetherRide));
            api.RegisterEntityBehaviorClass("aethergait", typeof(EntityBehaviorAetherGait));

            fangForgeBridge = new AetherFangForgeBridge();
            fangForgeBridge.Register(api);

            api.Logger.Notification("[aetherkin] Registered 33 Aetherkin creatures + Atlas-parity physics flight, weather-forcing, 6-mood vocalizer, growth, ecology & native config menu on {0}.", api.Side);
        }

        public override void AssetsFinalize(ICoreAPI api)
        {
            base.AssetsFinalize(api);
            AetherVocalizer.LoadConfig(api);
            if (api is ICoreServerAPI)
            {
                AetherkinConfig.LoadOrCreate(api);
                AetherkinConfig.ApplySpawnConditions(api);
                if (Rests(api))
                {
                    // The crafting grid finds recipes through an index of its own and asks only whether they are enabled
                    foreach (var r in api.World.GridRecipes) if (r.Name?.Domain == "aetherkin") r.Enabled = false;
                    int gone = api.World.GridRecipes.RemoveAll(r => r.Name?.Domain == "aetherkin");
                    api.Logger.Notification("[aetherkin] Resting: {0} recipes left out.", gone);
                }
            }
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            base.StartServerSide(api);
            serverApi = api;
            AetherkinConfig.LoadOrCreate(api);
            configSync = new AetherkinConfigSync();
            configSync.StartServer(api);
            if (!Rests(api) && AetherAtlasBridge.IsInstalled(api))
            {
                api.Logger.Notification("[aetherkin] Atlas Core detected (atlasphysics.api) — zero-DLL airship deck & physics bridge active.");
            }
            api.Event.SaveGameLoaded += () => AetherWilds.Counts(api);
            AetherWeatherManager.Start(api);
            sources = new AetherWeatherSources(api);
            societyBridge = new AetherSocietyBridge(api);
            societyBridge.Start();
            if (!Rests(api)) tide = new AetherTide(api);
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            base.StartClientSide(api);
            AetherkinConfig.LoadOrCreate(api);
            configSync = new AetherkinConfigSync();
            configSync.StartClient(api);
            sources = new AetherWeatherSources(api);
            AetherCoat.Forget();
            AetherFlow.Start(clientApi = api);
        }

        public override void Dispose()
        {
            configSync?.Dispose();
            configSync = null;
            sources?.Dispose();
            sources = null;
            if (serverApi != null)
            {
                AetherWeatherManager.Clear(serverApi);
                AetherVocalizer.ClearRuntimeState();
                AetherElementalAttacks.ClearRuntimeState();
                AetherAtlasBridge.ClearCache();
                AetherkinConfig.ClearBaselines();
                serverApi = null;
            }
            if (clientApi != null) AetherFlow.Stop(clientApi);
            clientApi = null;
            PlantLife.Forget();
            tide?.Dispose();
            tide = null;
            societyBridge?.Dispose();
            societyBridge = null;
            base.Dispose();
        }
    }
}
