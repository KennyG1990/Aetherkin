using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// The colours of the rare variants. A variant pulls the mean colour of the creature towards its own, so a gilded one is
    /// golden whatever its kind looks like, and its drawing stays. Worked out once for each kind and variant that is seen.
    /// No texture of its own: the drawing is multiplied by a colour when it is drawn, as the game does it for a creature that is hurt.
    /// </summary>
    public static class AetherCoat
    {
        /// <summary>Red, green and blue of a variant, how bright it is against the plain creature, and how far it pulls (0 to 1).</summary>
        readonly record struct Look(int R, int G, int B, float Bright, float Pull);

        static readonly Dictionary<string, Look> Looks = new(StringComparer.OrdinalIgnoreCase)
        {
            ["melanistic"] = new(60, 58, 75, 0.35f, 0.9f),
            ["gilded"] = new(235, 175, 60, 1.35f, 0.85f),
            ["frostfire"] = new(70, 160, 245, 1.3f, 0.85f),
            ["verdant"] = new(70, 190, 70, 1.2f, 0.85f),
            ["celestial"] = new(225, 215, 250, 2.2f, 0.8f)
        };

        static Dictionary<string, int[]> means;
        static readonly Dictionary<(string, string), Vec3f> known = new();

        /// <summary>What the colours of this creature are multiplied by, or null when it looks like all others of its kind.</summary>
        public static Vec3f Of(ICoreClientAPI api, Entity entity)
        {
            string morph = entity.WatchedAttributes.GetString(AetherBreeding.AttrMorph, "");
            if (morph.Length == 0 || !Looks.TryGetValue(morph, out var look)) return null;
            string path = entity.Properties?.Client?.FirstTexture?.Base?.Path;
            if (path == null) return null;
            string drawing = path[(path.LastIndexOf('/') + 1)..];
            if (known.TryGetValue((drawing, morph), out var factor)) return factor;
            means ??= api.Assets.TryGet(new AssetLocation("aetherkin", "config/coats.json"))?.ToObject<Dictionary<string, int[]>>() ?? new();
            return known[(drawing, morph)] = means.TryGetValue(drawing, out var mean) && mean?.Length == 3 ? For(mean, look) : null;
        }

        static Vec3f For(int[] mean, Look look)
        {
            float Light(float r, float g, float b) => 0.3f * r + 0.59f * g + 0.11f * b;
            float scale = Light(mean[0], mean[1], mean[2]) * look.Bright / Light(look.R, look.G, look.B);
            float To(int from, int own) => from * (1 - look.Pull) + own * scale * look.Pull;
            float r = To(mean[0], look.R), g = To(mean[1], look.G), b = To(mean[2], look.B);
            // A white creature has no room to get brighter, it would burn out
            float room = Math.Min(1, 225 / Math.Max(1, Math.Max(r, Math.Max(g, b))));
            float By(float to, int from) => GameMath.Clamp(to * room / Math.Max(1, from), 0.2f, 3.2f);
            return new Vec3f(By(r, mean[0]), By(g, mean[1]), By(b, mean[2]));
        }

        /// <summary>Another world can come with other drawings.</summary>
        public static void Forget() { means = null; known.Clear(); }
    }
}
