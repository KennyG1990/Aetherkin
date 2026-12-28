using System;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Aetherkin
{
    public class AetherkinSystem : ModSystem
    {
        AetherSocietyBridge societyBridge;
        AetherFangForgeBridge fangForgeBridge;

        // Run after Kin & Craft's LinkedMods.Decide() so api.ObjectCache["villagers.off"] is populated.
        public override double ExecuteOrder() => 0.5;

        /// <summary>True when Kin &amp; Craft's Linked Mods toggle has switched Aetherkin off for this world.</summary>
        public static bool Rests(ICoreAPI api) =>
            api?.ObjectCache != null &&
            api.ObjectCache.TryGetValue("villagers.off", out var off) &&
            off is string[] mods &&
            Array.IndexOf(mods, "aetherkin") >= 0;

        public override void Start(ICoreAPI api)
        {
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

            // Wave 3 Alpine Tundra & Deep Cavern Families (21 total creatures)
            api.RegisterEntity("Aetherkin.EntityRimeOwlet", typeof(EntityRimeOwlet));
            api.RegisterEntity("Aetherkin.EntityGlacierStrigid", typeof(EntityGlacierStrigid));
            api.RegisterEntity("Aetherkin.EntityGeodeKit", typeof(EntityGeodeKit));
            api.RegisterEntity("Aetherkin.EntityQuartzback", typeof(EntityQuartzback));

            api.RegisterEntityBehaviorClass("aetherflight", typeof(EntityBehaviorAetherFlight));
            api.RegisterEntityBehaviorClass("aethergrowth", typeof(EntityBehaviorAetherGrowth));
            api.RegisterEntityBehaviorClass("aetherecology", typeof(EntityBehaviorAetherEcology));

            fangForgeBridge = new AetherFangForgeBridge();
            fangForgeBridge.Register(api);

            api.Logger.Notification("[aetherkin] Registered 21 Aetherkin creatures + Atlas-parity physics flight, 6-mood vocalizer, growth & ecology on {0}.", api.Side);
        }

        public override void AssetsFinalize(ICoreAPI api)
        {
            base.AssetsFinalize(api);
            AetherVocalizer.LoadConfig(api);
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            base.StartServerSide(api);
            if (AetherAtlasBridge.IsInstalled(api))
            {
                api.Logger.Notification("[aetherkin] Atlas Core detected (atlasphysics.api) — zero-DLL airship deck & physics bridge active.");
            }
            societyBridge = new AetherSocietyBridge(api);
            societyBridge.Start();
        }

        public override void Dispose()
        {
            AetherVocalizer.ClearRuntimeState();
            AetherAtlasBridge.ClearCache();
            societyBridge?.Dispose();
            societyBridge = null;
            base.Dispose();
        }
    }
}
