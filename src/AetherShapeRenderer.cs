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
        float lift, tilt, boxLift, boxLow, boxHigh;
        Cuboidf box;

        public AetherShapeRenderer(Entity entity, ICoreClientAPI api) : base(entity, api) { }

        /// <summary>How much higher than its position the creature is drawn, in blocks, and how far it is tipped, nose up, in degrees.</summary>
        public void Place(double lift, double tilt = 0)
        {
            this.lift = (float)lift; this.tilt = (float)tilt;
            Aim(this.lift);
        }

        /// <summary>What a player aims at goes with the body.</summary>
        void Aim(float high)
        {
            var now = entity.SelectionBox;
            if (now == null) return;
            // When the creature grows, the game sets a new box
            if (!ReferenceEquals(now, box) || now.Y1 != boxLow || now.Y2 != boxHigh) { box = now; boxLift = 0; }
            now.Y1 += high - boxLift; now.Y2 += high - boxLift;
            boxLow = now.Y1; boxHigh = now.Y2; boxLift = high;
        }

        public override void Dispose()
        {
            Aim(0);
            base.Dispose();
        }

        public override void DoRender3DOpaque(float dt, bool isShadowPass)
        {
            base.DoRender3DOpaque(dt, isShadowPass);
            Shift(ModelMat);
        }

        /// <summary>
        /// A rare variant is drawn in its own colours. The game sets everything up for the body and draws an empty one,
        /// then the body is drawn with the colour changed. All others go the way of the game.
        /// </summary>
        public override void DoRender3DOpaqueBatched(float dt, bool isShadowPass)
        {
            if (--looks < 0) { looks = 60; coat = AetherCoat.Of(capi, entity); }
            var body = meshRefOpaque;
            if (isShadowPass || coat == null || body == null || isSpectator || entity.AnimManager?.Animator == null) { base.DoRender3DOpaqueBatched(dt, isShadowPass); return; }
            meshRefOpaque = nothing;
            try { base.DoRender3DOpaqueBatched(dt, false); }
            finally { meshRefOpaque = body; }
            painted.Set(color.R * coat.X, color.G * coat.Y, color.B * coat.Z, color.A); // red while it is hurt, as before
            capi.Render.CurrentActiveShader.Uniform("renderColor", painted);
            capi.Render.RenderMultiTextureMesh(body, "entityTex", 0);
        }
        static readonly MultiTextureMeshRef nothing = new(System.Array.Empty<MeshRef>(), System.Array.Empty<int>());
        readonly Vec4f painted = new();
        Vec3f coat; int looks;

        /// <summary>Moves the matrix the creature is drawn with.</summary>
        public void Shift(float[] ModelMat)
        {
            ModelMat[13] += lift;
            if (tilt is > -0.05f and < 0.05f) return;
            Mat4f.Translate(ModelMat, ModelMat, 0.5f, 0, 0.5f); // the middle of the model
            Mat4f.RotateZ(ModelMat, ModelMat, -tilt * GameMath.DEG2RAD);
            Mat4f.Translate(ModelMat, ModelMat, -0.5f, 0, -0.5f);
        }
    }
}
