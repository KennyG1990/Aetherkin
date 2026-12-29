using Vintagestory.API.Client;
using Vintagestory.API.Common.Entities;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// The game's own renderer, with the body a little higher or lower than its position says. A step lifts a creature by a
    /// whole block at once; the body follows the line through the steps instead (AetherFooting).
    /// </summary>
    public class AetherShapeRenderer : EntityShapeRenderer
    {
        /// <summary>In blocks.</summary>
        public float Lift;

        public AetherShapeRenderer(Entity entity, ICoreClientAPI api) : base(entity, api) { }

        public override void DoRender3DOpaque(float dt, bool isShadowPass)
        {
            base.DoRender3DOpaque(dt, isShadowPass);
            ModelMat[13] += Lift;
        }
    }
}
