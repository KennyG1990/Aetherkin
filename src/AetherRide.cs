using Vintagestory.API.Common.Entities;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// Riding as the game has it, without its jump. The game takes the space bar for a jump and looks up movements of
    /// that name, which none of these creatures has. A flyer takes off by its own flight, and one on land steps over a whole block.
    /// </summary>
    public class EntityBehaviorAetherRide : EntityBehaviorRideable
    {
        public EntityBehaviorAetherRide(Entity entity) : base(entity) { }

        protected override void UpdateRidingState()
        {
            if (jumpNow && !(Controls.ContainsKey("jump") && ebg.Gaits.ContainsKey("jump"))) jumpNow = false;
            base.UpdateRidingState();
        }
    }

    /// <summary>
    /// The gaits as the game has them. The server says which one a creature is in, and the game looks it up unseen. When a creature
    /// comes without one, or with one that it does not have, it keeps the gait that it is in.
    /// </summary>
    public class EntityBehaviorAetherGait : EntityBehaviorGait
    {
        public EntityBehaviorAetherGait(Entity entity) : base(entity) { }

        protected override void OnGaitChanged()
        {
            if (entity.WatchedAttributes.GetString("currentgait") is { } code && Gaits.ContainsKey(code)) base.OnGaitChanged();
        }
    }
}
