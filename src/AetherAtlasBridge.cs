using System;
using System.Collections.Generic;
using System.Reflection;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Zero-DLL runtime integration bridge to Atlas Core (`atlasphysics` / `ObjectCache["atlasphysics.api"]`).
    /// Never takes a compile-time dependency on AtlasCore.dll: gracefully no-ops when Atlas Core is absent,
    /// and when present lets landed Aetherkin ride moving airships cleanly, respect RopeWerks tethers,
    /// and publish real dynamic biological mass (`aetherMassKg`) for ship buoyancy &amp; deck trim.
    /// </summary>
    public static class AetherAtlasBridge
    {
        public const string AtlasApiCacheKey = "atlasphysics.api";
        public const string AetherMassMapCacheKey = "aetherkin.entityMassKg";
        public const string AttrMassKg = "aetherMassKg";

        static object cachedApi;
        static Type cachedApiType;
        static MethodInfo miAboard;
        static MethodInfo miIsOnRope;
        static PropertyInfo piBodyLinearVelocity;
        static PropertyInfo piBodyAirDensity;
        static PropertyInfo piBodyOutsideCelsius;
        static PropertyInfo piBodyWind;

        static object ResolveApi(ICoreAPI api)
        {
            if (api?.ObjectCache == null) return null;
            if (!api.ObjectCache.TryGetValue(AtlasApiCacheKey, out var obj) || obj == null) return null;
            if (!ReferenceEquals(obj, cachedApi))
            {
                cachedApi = obj;
                cachedApiType = obj.GetType();
                miAboard = cachedApiType.GetMethod("Aboard", new[] { typeof(Entity) });
                miIsOnRope = cachedApiType.GetMethod("IsOnRope", new[] { typeof(long) });
                piBodyLinearVelocity = null;
                piBodyAirDensity = null;
                piBodyOutsideCelsius = null;
                piBodyWind = null;
            }
            return cachedApi;
        }

        public static bool IsInstalled(ICoreAPI api) => ResolveApi(api) != null;

        /// <summary>True when this creature is currently tethered/hanging on an Atlas Core / RopeWerks rope.</summary>
        public static bool IsOnAtlasRope(Entity entity)
        {
            if (entity == null) return false;
            var atlas = ResolveApi(entity.Api);
            if (atlas == null || miIsOnRope == null) return false;
            try
            {
                return miIsOnRope.Invoke(atlas, new object[] { entity.EntityId }) is bool b && b;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the creature is currently standing/perched aboard a moving Atlas Core SubGridBody
        /// (e.g., a Horizons &amp; Hulls airship deck) and returns the deck's linear velocity &amp; atmosphere.
        /// </summary>
        public static bool TryGetAboardShip(Entity entity, out Vec3d deckVelocity, out double airDensity, out Vec3d shipWind)
        {
            deckVelocity = null;
            airDensity = double.NaN;
            shipWind = null;
            if (entity == null || entity.Api?.Side != EnumAppSide.Server) return false;

            var atlas = ResolveApi(entity.Api);
            if (atlas == null || miAboard == null) return false;

            try
            {
                object body = miAboard.Invoke(atlas, new object[] { entity });
                if (body == null) return false;

                var bt = body.GetType();
                piBodyLinearVelocity ??= bt.GetProperty("LinearVelocity");
                piBodyAirDensity ??= bt.GetProperty("AirDensity");
                piBodyOutsideCelsius ??= bt.GetProperty("OutsideCelsius");
                piBodyWind ??= bt.GetProperty("Wind");

                deckVelocity = piBodyLinearVelocity?.GetValue(body) as Vec3d;
                if (piBodyAirDensity?.GetValue(body) is double rho && rho > 0.05) airDensity = rho;
                shipWind = piBodyWind?.GetValue(body) as Vec3d;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Publishes real dynamic creature biological mass (kg) to WatchedAttributes and ObjectCache so
        /// Atlas Core / Horizons &amp; Hulls or companion mods can read exact scale-adjusted deck weight.
        /// </summary>
        public static double SyncBiologicalMass(Entity entity)
        {
            if (entity == null) return 50.0;
            double massKg = AetherAtmosphere.ComputeBiologicalMassKg(entity);
            if (entity.Api?.Side == EnumAppSide.Server)
            {
                float cur = entity.WatchedAttributes.GetFloat(AttrMassKg, -1f);
                if (Math.Abs(cur - (float)massKg) >= 1.0f)
                {
                    entity.WatchedAttributes.SetFloat(AttrMassKg, (float)massKg);
                }

                if (entity.Api.ObjectCache != null)
                {
                    if (!entity.Api.ObjectCache.TryGetValue(AetherMassMapCacheKey, out var obj) || obj is not Dictionary<long, double> map)
                    {
                        map = new Dictionary<long, double>();
                        entity.Api.ObjectCache[AetherMassMapCacheKey] = map;
                    }
                    map[entity.EntityId] = massKg;
                }
            }
            return massKg;
        }

        public static void RemoveEntity(Entity entity)
        {
            if (entity?.Api?.ObjectCache == null) return;
            if (entity.Api.ObjectCache.TryGetValue(AetherMassMapCacheKey, out var obj) && obj is Dictionary<long, double> map)
            {
                map.Remove(entity.EntityId);
            }
        }
    }
}
