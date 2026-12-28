using Vintagestory.API.Common;

namespace Aetherkin
{
    public class AetherkinSystem : ModSystem
    {
        public override void Start(ICoreAPI api)
        {
            api.RegisterEntity("Aetherkin.EntityChronofox", typeof(EntityChronofox));
            api.RegisterEntity("Aetherkin.EntityGlimmerkit", typeof(EntityGlimmerkit));
            api.RegisterEntity("Aetherkin.EntityGalewingManta", typeof(EntityGalewingManta));
            api.RegisterEntity("Aetherkin.EntityAurelung", typeof(EntityAurelung));
            api.RegisterEntity("Aetherkin.EntityPrismWyvern", typeof(EntityPrismWyvern));
            api.RegisterEntity("Aetherkin.EntityLumenmoth", typeof(EntityLumenmoth));
            api.RegisterEntity("Aetherkin.EntityKilnDrake", typeof(EntityKilnDrake));
            api.RegisterEntity("Aetherkin.EntityTidehound", typeof(EntityTidehound));
            api.RegisterEntity("Aetherkin.EntityMossback", typeof(EntityMossback));
            api.RegisterEntityBehaviorClass("aetherflight", typeof(EntityBehaviorAetherFlight));
            api.Logger.Notification("[aetherkin] Registered 9 Aetherkin creatures on {0}.", api.Side);
        }
    }
}
