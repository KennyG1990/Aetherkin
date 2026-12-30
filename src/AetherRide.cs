using System.Linq;
using Vintagestory.API.Common;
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
    /// comes without one, or with one that it does not have, it keeps the gait that it is in. In water the game looks for a gait
    /// that goes the same way. None of these creatures swims backwards, so one that backs into water stops first.
    /// </summary>
    public class EntityBehaviorAetherGait : EntityBehaviorGait
    {
        public EntityBehaviorAetherGait(Entity entity) : base(entity) { }

        protected override void OnGaitChanged()
        {
            if (entity.WatchedAttributes.GetString("currentgait") is { } code && Gaits.ContainsKey(code)) base.OnGaitChanged();
        }

        public override void UpdateGaitForEnvironment()
        {
            var here = entity.Swimming ? EnumHabitat.Sea : EnumHabitat.Land;
            if (CurrentGait.Environment != here && !Gaits.Values.Any(g => g.Natural && g.Environment == here && g.Direction == CurrentGait.Direction)) SetIdle();
            base.UpdateGaitForEnvironment();
        }
    }
}
