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
        public const string AttrAtlasMassKg = "atlasMassKg";

        static readonly object ApiSync = new();
        static object cachedApi;
        static Type cachedApiType;
        static MethodInfo miAboard;
        static MethodInfo miIsOnRope;
        static PropertyInfo piBodyLinearVelocity;
        static PropertyInfo piBodyAirDensity;
        static PropertyInfo piBodyOutsideCelsius;
        static PropertyInfo piBodyWind;

        public static void ClearCache()
        {
            lock (ApiSync)
            {
                cachedApi = null;
                cachedApiType = null;
                miAboard = null;
                miIsOnRope = null;
                piBodyLinearVelocity = null;
                piBodyAirDensity = null;
                piBodyOutsideCelsius = null;
                piBodyWind = null;
            }
        }

        static object ResolveApi(ICoreAPI api)
        {
            if (api?.ObjectCache == null) return null;
            if (!api.ObjectCache.TryGetValue(AtlasApiCacheKey, out var obj) || obj == null) return null;
            lock (ApiSync)
            {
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
        }

        public static bool IsInstalled(ICoreAPI api) => ResolveApi(api) != null;

        /// <summary>True when this creature is currently tethered/hanging on an Atlas Core / RopeWerks rope.</summary>
        public static bool IsOnAtlasRope(Entity entity)
        {
            if (entity == null || entity.Api?.Side != EnumAppSide.Server) return false;
            MethodInfo fn;
            object atlas;
            lock (ApiSync)
            {
                atlas = ResolveApi(entity.Api);
                fn = miIsOnRope;
            }
            if (atlas == null || fn == null) return false;
            try
            {
                return fn.Invoke(atlas, new object[] { entity.EntityId }) is bool b && b;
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

            MethodInfo fn;
            object atlas;
            lock (ApiSync)
            {
                atlas = ResolveApi(entity.Api);
                fn = miAboard;
            }
            if (atlas == null || fn == null) return false;

            try
            {
                object body = fn.Invoke(atlas, new object[] { entity });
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
                    entity.WatchedAttributes.SetDouble(AttrAtlasMassKg, massKg);
                }
                else if (!entity.WatchedAttributes.HasAttribute(AttrAtlasMassKg))
                {
                    entity.WatchedAttributes.SetDouble(AttrAtlasMassKg, massKg);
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

        /// <summary>
        /// Zero-DLL hook reading live harpoon/rope tether force vectors (Newtons) acting on a creature.
        /// Prefers native Atlas Core `#81` (`RopeTie.Entity`) attributes (`atlasTetherFx/Fy/Fz/N`, where Atlas Core
        /// already integrated the tether impulse directly into `entity.Pos.Motion`), then legacy `atlasTetherForceX/Y/Z`,
        /// and falls back seamlessly to Fang &amp; Forge's mass-ratio harpoon solver (`fangforgeTetherForceX/Y/Z`).
        /// </summary>
        public static bool TryReadExternalTetherForce(
            Entity entity,
            out Vec3d forceN,
            out float strain,
            out Vec3d anchorPos,
            out bool forceAlreadyAppliedToMotion)
        {
            forceN = new Vec3d();
            strain = 0f;
            anchorPos = null;
            forceAlreadyAppliedToMotion = false;
            if (entity == null) return false;

            // 1a. Shipped Atlas Core #81 (`RopeYard.cs`) native entity tether attributes (`atlasTetherFx/Fy/Fz/N`).
            // Atlas Core already applies dv to `entity.Pos.Motion`, so we set forceAlreadyAppliedToMotion = true
            // to drive procedural struggle, angry vocalizations, and outward surge without double-applying F/m!
            double atlasMagN = entity.WatchedAttributes.GetDouble("atlasTetherN", 0.0);
            if (!double.IsFinite(atlasMagN)) atlasMagN = 0.0;
            if (atlasMagN > 1.0)
            {
                double ax = entity.WatchedAttributes.GetDouble("atlasTetherFx", 0.0);
                double ay = entity.WatchedAttributes.GetDouble("atlasTetherFy", 0.0);
                double az = entity.WatchedAttributes.GetDouble("atlasTetherFz", 0.0);
                if (!double.IsFinite(ax)) ax = 0.0;
                if (!double.IsFinite(ay)) ay = 0.0;
                if (!double.IsFinite(az)) az = 0.0;
                forceN.Set(ax, ay, az);
                forceAlreadyAppliedToMotion = true;

                float ffStrain = entity.WatchedAttributes.GetFloat("fangforgeTetherStrain", 0f);
                if (float.IsFinite(ffStrain) && ffStrain > 0.01f)
                {
                    strain = GameMath.Clamp(ffStrain, 0f, 1f);
                }
                else
                {
                    double massKg = Math.Max(20.0, entity.WatchedAttributes.GetDouble(AttrAtlasMassKg, AetherAtmosphere.ComputeBiologicalMassKg(entity)));
                    double est = atlasMagN / (massKg * AetherAtmosphere.Gravity * 2.0);
                    strain = double.IsFinite(est) ? GameMath.Clamp((float)est, 0.15f, 1f) : 0.25f;
                }

                double nowH1 = entity.World?.Calendar?.TotalHours ?? 0.0;
                double maxP1 = Math.Max(0.25, (20.0 * Math.Max(1.0, entity.World?.Calendar?.SpeedOfTime ?? 60.0)) / 3600.0);
                double ffU1 = entity.WatchedAttributes.GetDouble("fangforgeTetherUntil", 0.0);
                bool ffAnchorFresh = double.IsFinite(ffU1) && ffU1 > nowH1 && ffU1 <= nowH1 + maxP1 &&
                                     entity.WatchedAttributes.HasAttribute("fangforgeTetherAnchorX");
                if (ffAnchorFresh)
                {
                    double anx = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorX", entity.Pos.X);
                    double any = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorY", entity.Pos.Y);
                    double anz = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorZ", entity.Pos.Z);
                    if (double.IsFinite(anx) && double.IsFinite(any) && double.IsFinite(anz))
                        anchorPos = new Vec3d(anx, any, anz);
                }
                else if (ax * ax + ay * ay + az * az > 1e-4)
                {
                    // Tether force pulls creature TOWARD the anchor, so +unit(forceN) points toward anchor!
                    double len = Math.Sqrt(ax * ax + ay * ay + az * az);
                    anchorPos = entity.Pos.XYZ.AddCopy((ax / len) * 12.0, (ay / len) * 12.0, (az / len) * 12.0);
                }
                return true;
            }

            // 1b. Alternate external tether force convention (`atlasTetherActive` / `atlasTetherForceX/Y/Z`)
            double lx = entity.WatchedAttributes.GetDouble("atlasTetherForceX", 0.0);
            double ly = entity.WatchedAttributes.GetDouble("atlasTetherForceY", 0.0);
            double lz = entity.WatchedAttributes.GetDouble("atlasTetherForceZ", 0.0);
            if (!double.IsFinite(lx)) lx = 0.0;
            if (!double.IsFinite(ly)) ly = 0.0;
            if (!double.IsFinite(lz)) lz = 0.0;
            bool hasAltForce = (lx * lx + ly * ly + lz * lz) > 1e-4;
            if (entity.WatchedAttributes.GetBool("atlasTetherActive", false) || hasAltForce)
            {
                forceN.Set(lx, ly, lz);
                float rawStrain = entity.WatchedAttributes.GetFloat("atlasTetherStrain", hasAltForce ? 0.25f : 0f);
                strain = float.IsFinite(rawStrain) ? GameMath.Clamp(rawStrain, 0f, 1f) : 0f;
                if (entity.WatchedAttributes.HasAttribute("atlasTetherAnchorX"))
                {
                    double anx = entity.WatchedAttributes.GetDouble("atlasTetherAnchorX", entity.Pos.X);
                    double any = entity.WatchedAttributes.GetDouble("atlasTetherAnchorY", entity.Pos.Y);
                    double anz = entity.WatchedAttributes.GetDouble("atlasTetherAnchorZ", entity.Pos.Z);
                    if (double.IsFinite(anx) && double.IsFinite(any) && double.IsFinite(anz))
                        anchorPos = new Vec3d(anx, any, anz);
                }
                return true;
            }

            // 2. Live Fang & Forge harpoon tether attributes (works on Atlas Core v0.3.0-rc.9 & standalone!)
            double nowH = entity.World?.Calendar?.TotalHours ?? 0.0;
            double maxPlausible = Math.Max(0.25, (20.0 * Math.Max(1.0, entity.World?.Calendar?.SpeedOfTime ?? 60.0)) / 3600.0);
            double ffUntil = entity.WatchedAttributes.GetDouble("fangforgeTetherUntil", 0.0);
            if (double.IsFinite(ffUntil) && ffUntil > nowH && ffUntil <= nowH + maxPlausible)
            {
                double fx = entity.WatchedAttributes.GetDouble("fangforgeTetherForceX", 0.0);
                double fy = entity.WatchedAttributes.GetDouble("fangforgeTetherForceY", 0.0);
                double fz = entity.WatchedAttributes.GetDouble("fangforgeTetherForceZ", 0.0);
                if (!double.IsFinite(fx)) fx = 0.0;
                if (!double.IsFinite(fy)) fy = 0.0;
                if (!double.IsFinite(fz)) fz = 0.0;
                forceN.Set(fx, fy, fz);
                float rawStrain = entity.WatchedAttributes.GetFloat("fangforgeTetherStrain", 0.05f);
                strain = float.IsFinite(rawStrain) ? GameMath.Clamp(rawStrain, 0f, 1f) : 0f;
                if (entity.WatchedAttributes.HasAttribute("fangforgeTetherAnchorX"))
                {
                    double anx = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorX", entity.Pos.X);
                    double any = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorY", entity.Pos.Y);
                    double anz = entity.WatchedAttributes.GetDouble("fangforgeTetherAnchorZ", entity.Pos.Z);
                    if (double.IsFinite(anx) && double.IsFinite(any) && double.IsFinite(anz))
                        anchorPos = new Vec3d(anx, any, anz);
                }
                return true;
            }

            return false;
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
