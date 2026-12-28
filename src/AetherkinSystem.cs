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
            api.RegisterEntityBehaviorClass("aetherflight", typeof(EntityBehaviorAetherFlight));
            api.Logger.Notification("[aetherkin] Prototype creatures registered on {0}.", api.Side);
        }
    }
}
