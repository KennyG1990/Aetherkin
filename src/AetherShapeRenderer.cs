using Vintagestory.API.Client;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// The game's own renderer, with the body a little higher or lower than its position says. A step lifts a creature by a
    /// whole block at once; the body follows the line through the steps instead (AetherFooting).
    /// </summary>
    public class AetherShapeRenderer : EntityShapeRenderer
    {
        float lift, tilt, boxLow, boxHigh;
        Cuboidf box;

        public AetherShapeRenderer(Entity entity, ICoreClientAPI api) : base(entity, api) { }

        /// <summary>How much higher than its position the creature is drawn, in blocks, and how far it is tipped, nose up, in degrees.</summary>
        public void Place(double lift, double tilt = 0)
        {
            var now = entity.SelectionBox;
            if (now != null)
            {
                // What a player aims at goes with the body. When the creature grows, the game sets a new box
                if (!ReferenceEquals(now, box) || now.Y1 != boxLow || now.Y2 != boxHigh) { box = now; this.lift = 0; }
                now.Y1 += (float)lift - this.lift; now.Y2 += (float)lift - this.lift;
                boxLow = now.Y1; boxHigh = now.Y2;
            }
            this.lift = (float)lift; this.tilt = (float)tilt;
        }

        public override void DoRender3DOpaque(float dt, bool isShadowPass)
        {
            base.DoRender3DOpaque(dt, isShadowPass);
            ModelMat[13] += lift;
            if (tilt is > -0.05f and < 0.05f) return;
            Mat4f.Translate(ModelMat, ModelMat, 0.5f, 0, 0.5f); // the middle of the model
            Mat4f.RotateZ(ModelMat, ModelMat, -tilt * GameMath.DEG2RAD);
            Mat4f.Translate(ModelMat, ModelMat, -0.5f, 0, -0.5f);
        }
    }
}
