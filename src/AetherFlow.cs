using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// What stands in water flows with it. The root holds, every part follows the one below it a little later, and a whole bed moves like
    /// one field. The graphics card does it, with a few lines that are added to the part of the game's shaders that moves plants. They are
    /// for plants with the numbers 14 and 15, which the game does not use. If they no longer fit in there, or somebody else has taken the
    /// numbers, nothing is added and the plants sway like the game's own seaweed.
    /// </summary>
    public sealed class AetherFlow : IAssetOrigin
    {
        /// <summary>Two numbers, because a corner can only carry a height of up to seven blocks. The second one begins at eight.</summary>
        public const int Low = 14, High = 15;
        const string Category = "shaderincludes", Part = Category + "/vertexwarp.vsh", Mark = "// Aetherkin: what stands in water flows with it";
        static readonly Regex height = new(@"int\s+windData\s*=[^;\n]*;"), taken = new(@"(windMode\s*==|case)\s*1[45]\b");
        static readonly string[] needed = { "uniform float waterWaveCounter;", "uniform float windSpeed;", "uniform float windWaveIntensity", "uniform vec3 playerpos;", "vec4 applyVertexWarping(int renderFlags, vec4 worldPos)", "int windMode =" };

        // "up" is the height over the root in blocks, "far" how far a stem of that height swings. The long swell needs six seconds, and
        // there is a current that turns within half a minute. The numbers for the time all go into 6000 without a rest, where the game's
        // clock starts again, so nothing jumps there.
        const string Lines = @"
		if (windMode > 13) { " + Mark + @"
			float up = fract(ceil((worldPos.y + playerpos.y) * 10000.0) / 10000.0) + float(windData) + (windMode == 15 ? 8.0 : 0.0);
			float t = waterWaveCounter;
			vec2 at = worldPos.xz + playerpos.xz;
			float rough = min(abs(windSpeed), 1.5);
			float far = (0.75 + 0.7 * rough) * windWaveIntensity * 0.2 * up * up / (up + 0.6);
			vec2 go = far * vec2(
				0.55 * sin(1.400103 * t - 0.35 * up + 0.19 * at.x + 0.07 * at.y) + 0.30 * sin(2.270325 * t - 0.60 * up + 0.31 * at.y + 1.7) + 0.35 * sin(0.230383 * t + 0.05 * at.x + 0.04 * at.y),
				0.40 * sin(1.100605 * t - 0.40 * up + 0.13 * at.y - 0.09 * at.x + 2.1) + 0.20 * sin(2.000148 * t - 0.70 * up + 0.23 * at.x) + 0.30 * sin(0.290074 * t + 0.06 * at.y + 1.3));
			go += 0.03 * min(up, 1.0) * (1.0 + rough) * vec2(sin(4.099779 * t - 1.9 * up + 2.3 * at.x + 1.1 * at.y), sin(3.699750 * t - 2.3 * up - 1.2 * at.x + 2.1 * at.y));
			worldPos.xz += go;
			worldPos.y -= 0.55 * dot(go, go) / max(up, 0.5);
			return worldPos;
		}";

        /// <summary>The lines are in the shaders that are loaded now.</summary>
        public static bool Ready { get; private set; }

        readonly IAssetManager assets; readonly ILogger log;
        AetherFlow(ICoreClientAPI api) { assets = api.Assets; log = api.Logger; }

        /// <summary>The game loads its shaders again when all mods have started, and after some changes of the settings. Each time it asks every source of files, this one last.</summary>
        public static void Start(ICoreClientAPI api) { Stop(api); api.Assets.Origins.Add(new AetherFlow(api)); }
        public static void Stop(ICoreClientAPI api) { Ready = false; api.Assets.Origins.RemoveAll(o => o is AetherFlow); }

        /// <summary>The game's text with the lines in it, or null if they do not fit there.</summary>
        public static string Into(string text)
        {
            if (text == null || taken.IsMatch(text) || height.Matches(text).Count != 1) return null;
            foreach (string part in needed) if (!text.Contains(part)) return null;
            var at = height.Match(text); return text.Insert(at.Index + at.Length, Lines);
        }

        void Add()
        {
            Ready = false; var asset = assets.TryGet(new AssetLocation("game", Part)); string text = asset?.ToText();
            if (text != null && text.Contains(Mark)) { Ready = true; return; }
            text = Into(text); if (text == null) { log.Notification("[aetherkin] The shader for plants is not as expected. The kelp sways like the game's seaweed."); return; }
            asset.Data = Encoding.UTF8.GetBytes(text); asset.IsPatched = true; Ready = true;
        }

        /// <summary>One corner of a plant in water, so many blocks over its root.</summary>
        public static void Corner(ref int flags, int up)
        {
            up = GameMath.Clamp(up, 0, 15); Corner(ref flags, up < 8 ? Low : High, up & 7);
        }
        /// <summary>The game's own functions only add to what is there already.</summary>
        public static void Corner(ref int flags, int mode, int data) =>
            flags = flags & ~(VertexFlags.WindModeBitsMask | VertexFlags.WindDataBitsMask) | mode << VertexFlags.WindModeBitsPos | data << VertexFlags.WindDataBitsPos;

        // A source of files without files of its own
        public string OriginPath => "aetherkin-flow";
        public void LoadAsset(IAsset asset) { }
        public bool TryLoadAsset(IAsset asset) => false;
        public List<IAsset> GetAssets(AssetCategory category, bool shouldLoad = true) { if (category?.Code == Category) Add(); return new(); }
        public List<IAsset> GetAssets(AssetLocation baseLocation, bool shouldLoad = true) { if (baseLocation?.Path.StartsWith(Category) == true) Add(); return new(); }
        public bool IsAllowedToAffectGameplay() => true;
    }
}
