using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// What creatures give off, for a mod that makes the weather out of it: cold, heat, wind, rain, fog and dust. There is one on
    /// the server and one on each player's computer. Nothing runs and nothing is sent. The list is made when somebody asks.
    /// While that mod makes the weather, it leaves an entry, and Aetherkin does not make any itself. Never both, never neither.
    /// </summary>
    public sealed class AetherWeatherSources : IDisposable
    {
        /// <summary>
        /// Ours, a System.Func&lt;int, double, double, double, double, double[], int&gt;: dimension, x, y, z, how many blocks far, a
        /// list to fill in. Returns how many sources are in it. Those whose edge reaches that far, and the nearest if not all fit.
        /// Ten numbers each: x, y, z, reach in blocks, degrees in the middle, hardest wind in blocks a second, rain or snow (0 to 1),
        /// fog or dust (0 to 1), kind, number of the creature. New ones only at the end. For the main thread only.
        /// </summary>
        public const string Ours = "aetherkin.weather.sources";
        /// <summary>
        /// Theirs, a System.Func&lt;int, double, double, double, long, double[], bool&gt;: dimension, x, y, z, number of a creature to
        /// leave out or 0, a list to fill in: degrees, wind to the east, upward and to the south in blocks a second, rain or snow, fog.
        /// </summary>
        public const string Theirs = "weatherwerks.creatures";
        public const int Numbers = 10;
        /// <summary>The kinds by their number in the list.</summary>
        static readonly string[] Kinds = { "blizzard", "sandstorm", "squall", "thunderstorm", "heatwave" };
        const int Sand = 1, Heat = 4;

        readonly ICoreAPI api;
        readonly List<Entity> all = new();
        readonly System.Func<int, double, double, double, double, double[], int> list;
        readonly long listener;

        public AetherWeatherSources(ICoreAPI api)
        {
            this.api = api;
            if (AetherkinSystem.Rests(api)) return;
            list = List;
            api.Event.OnEntitySpawn += Comes; api.Event.OnEntityLoaded += Comes; api.Event.OnEntityDespawn += Goes;
            api.ObjectCache[Ours] = list;
            if (api is ICoreClientAPI) listener = api.Event.RegisterGameTickListener(Dust, 500);
        }

        public void Dispose()
        {
            if (list == null) return;
            api.Event.OnEntitySpawn -= Comes; api.Event.OnEntityLoaded -= Comes; api.Event.OnEntityDespawn -= Goes;
            if (listener != 0) api.Event.UnregisterGameTickListener(listener);
            if (api.ObjectCache.TryGetValue(Ours, out object o) && ReferenceEquals(o, list)) api.ObjectCache.Remove(Ours);
            all.Clear();
        }

        void Comes(Entity entity)
        {
            if (entity?.Code?.Domain == "aetherkin" && AetherWeatherManager.TryGetProfile(entity.Code.Path, out _) && !all.Contains(entity)) all.Add(entity);
        }

        void Goes(Entity entity, EntityDespawnData reason) { all.Remove(entity); aboard.Remove(entity.EntityId); }

        readonly Dictionary<long, (long Asked, bool Is)> aboard = new();

        /// <summary>
        /// It is on the deck of a ship. Its wind would push that ship along with it for ever. Only the server knows, and it is asked
        /// once a second for each creature.
        /// </summary>
        bool Aboard(Entity one)
        {
            if (api.Side != EnumAppSide.Server) return false;
            long now = api.World.ElapsedMilliseconds;
            if (aboard.TryGetValue(one.EntityId, out var last) && now - last.Asked < 1000) return last.Is;
            bool on = AetherAtlasBridge.TryGetAboardShip(one, out _, out _, out _);
            aboard[one.EntityId] = (now, on); return on;
        }

        /// <summary>Another mod makes the weather of the creatures now.</summary>
        public static bool MadeElsewhere(ICoreAPI api) => Part(api) != null;

        static System.Func<int, double, double, double, long, double[], bool> Part(ICoreAPI api) =>
            api?.ObjectCache != null && api.ObjectCache.TryGetValue(Theirs, out object o) ? o as System.Func<int, double, double, double, long, double[], bool> : null;

        [ThreadStatic] static double[] whole, others;

        /// <summary>
        /// The part of the creatures in the weather at a place, when another mod makes it: of all but one, and what that one adds
        /// itself. False when Aetherkin makes the weather.
        /// </summary>
        public static bool Without(ICoreAPI api, Vec3d at, int dimension, long creature, out double[] ofOthers, out double[] ofItself)
        {
            others ??= new double[6]; whole ??= new double[6]; ofOthers = others; ofItself = whole;
            if (dimension != 0 || Part(api) is not { } part) return false; // it knows only the ordinary world
            Array.Clear(others); Array.Clear(whole);
            part(dimension, at.X, at.Y, at.Z, creature, others);
            if (creature == 0) return true;
            part(dimension, at.X, at.Y, at.Z, 0, whole);
            for (int i = 0; i < whole.Length; i++) whole[i] -= others[i];
            return true;
        }

        int List(int dimension, double x, double y, double z, double far, double[] into)
        {
            if (!AetherkinConfig.Current.EnableCreatureWeatherEffects) return 0;
            int room = (into?.Length ?? 0) / Numbers, n = 0;
            if (room == 0) return 0;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var one = all[i];
                if (one.State == EnumEntityState.Despawned || !one.Alive || one.Pos.Dimension != dimension) continue;
                double dx = one.Pos.X - x, dy = one.Pos.Y - y, dz = one.Pos.Z - z, away = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                if (!double.IsFinite(away)) continue;
                int at = n;
                if (n == room)
                {
                    // The nearest stay
                    double farthest = away; at = -1;
                    for (int k = 0; k < n; k++)
                    {
                        double kx = into[k * Numbers] - x, ky = into[k * Numbers + 1] - y, kz = into[k * Numbers + 2] - z, k2 = Math.Sqrt(kx * kx + ky * ky + kz * kz);
                        if (k2 > farthest) { farthest = k2; at = k; }
                    }
                    if (at < 0) continue;
                }
                if (!Gives(one, into, at * Numbers, away - far)) continue;
                if (at == n) n++;
                if (into[at * Numbers + 5] > 0 && Aboard(one)) into[at * Numbers + 5] = 0;
            }
            return n;
        }

        /// <summary>Writes the ten numbers of a creature, unless its edge does not reach as far as this.</summary>
        static bool Gives(Entity one, double[] into, int at, double reaches)
        {
            if (!AetherWeatherManager.TryGetProfile(one.Code.Path, out var of)) return false;
            // The players' computers do not know whether one on land stands, so those are a little weaker for good
            var s = AetherWeatherManager.Measure(one, of, AetherWeatherManager.Still(one, of, true));
            if (s.Radius < reaches) return false;
            int kind = Array.IndexOf(Kinds, of.Kind);
            // Real cold would freeze its rider and whoever lives beside its stable, and its rain would soak them. Mist is left
            bool tame = !s.Agitated && !string.IsNullOrEmpty(one.WatchedAttributes.GetString(EntityBehaviorAetherEcology.AttrOwnerUid, ""));
            double part = tame ? 0.25 : 1;
            into[at] = one.Pos.X; into[at + 1] = one.Pos.Y; into[at + 2] = one.Pos.Z; into[at + 3] = s.Radius;
            into[at + 4] = s.TempDeltaC * part; into[at + 5] = s.Wind * part;
            into[at + 6] = tame || kind is Sand or Heat ? 0 : s.Precipitation; // dust makes nothing wet
            into[at + 7] = s.Fog * (tame ? 0.5 : 1); into[at + 8] = kind; into[at + 9] = one.EntityId;
            return true;
        }

        readonly double[] near = new double[8 * Numbers], air = new double[6];

        /// <summary>
        /// What is seen of it, for this player only. The game draws rain and snow for the air the player is in, so from outside a
        /// storm would not be seen, and dust and embers it does not know at all. A tame one keeps a few flakes or drops round it that
        /// make nothing wet. It is a look and no weather.
        /// </summary>
        void Dust(float dt)
        {
            if (Part(api) is not { } part || (api as ICoreClientAPI)?.World.Player?.Entity?.Pos is not { } me || me.Dimension != 0) return;
            int n = List(me.Dimension, me.X, me.Y, me.Z, 28, near); var rand = api.World.Rand;
            for (int i = 0; i < n; i++)
            {
                int at = i * Numbers, kind = (int)near[at + 8]; double much = near[at + 7], falls = near[at + 6];
                if (falls > 0)
                {
                    // The nearer to the middle, the more of it the game draws itself
                    double dx = near[at] - me.X, dy = near[at + 1] - me.Y, dz = near[at + 2] - me.Z;
                    much = Math.Max(much, falls) * GameMath.Clamp((Math.Sqrt(dx * dx + dy * dy + dz * dz) / near[at + 3] - 0.5) / 0.4, 0, 1);
                }
                if (much < 0.05) continue;
                double spread = Math.Min(18, near[at + 3] * 0.55);
                for (int k = 0; k < 3; k++)
                {
                    // It flies the way the air goes at that place
                    var spot = new Vec3d(near[at] + (rand.NextDouble() * 2 - 1) * spread, near[at + 1] - 2 + rand.NextDouble() * Math.Min(14, spread * 0.65 + 2), near[at + 2] + (rand.NextDouble() * 2 - 1) * spread);
                    Array.Clear(air); part(me.Dimension, spot.X, spot.Y, spot.Z, 0, air);
                    AetherWeatherManager.Draw(api.World, Kinds[kind], (int)Math.Ceiling(5 * much), 2, spot, spot.AddCopy(3, 2, 3),
                        (float)GameMath.Clamp(air[1] * 0.5, -6, 6), (float)GameMath.Clamp(air[2] * 0.5, -2, 3), (float)GameMath.Clamp(air[3] * 0.5, -6, 6));
                }
            }
        }
    }
}
