using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    public enum AetherFlightMode
    {
        Terrestrial = 0,
        AerodynamicWing = 1,
        BarometricSerpentine = 2
    }

    public readonly struct AetherAeroProfile
    {
        public readonly AetherFlightMode Mode;
        /// <summary>Base dry biological mass in kg at scale 1.0 (scales with scale^2.65 for hollow flyers, scale^2.9 for dense land fauna).</summary>
        public readonly double BaseMassKg;
        /// <summary>Aerodynamic wing area in m^2 at scale 1.0 (AerodynamicWing) or lifting rib/fin area (BarometricSerpentine).</summary>
        public readonly double BaseAreaM2;
        /// <summary>Wing aspect ratio AR = b^2 / S (higher = more efficient soaring, lower induced drag).</summary>
        public readonly double AspectRatio;
        /// <summary>Baseline drag coefficient C_D0 at zero lift.</summary>
        public readonly double DragCoeff;
        /// <summary>Maximum lift coefficient C_Lmax before aerodynamic stall.</summary>
        public readonly double MaxLiftCoeff;
        /// <summary>Sea-level static buoyancy trim fraction (0.0 for winged flyers; 0.86-0.91 for wingless Lung dragons via Zephyr Swim-Bladders).</summary>
        public readonly double SeaLevelBuoyancy;
        /// <summary>Maximum powered thrust-to-weight multiple at sea level (flapping downstroke or anguilliform S-wave fin thrust).</summary>
        public readonly double MaxThrustToWeight;
        /// <summary>Natural target cruising airspeed in blocks/sec.</summary>
        public readonly double CruiseAirspeed;

        public AetherAeroProfile(
            AetherFlightMode mode,
            double baseMassKg,
            double baseAreaM2,
            double aspectRatio,
            double dragCoeff,
            double maxLiftCoeff,
            double seaLevelBuoyancy,
            double maxThrustToWeight,
            double cruiseAirspeed)
        {
            Mode = mode;
            BaseMassKg = baseMassKg;
            BaseAreaM2 = baseAreaM2;
            AspectRatio = aspectRatio;
            DragCoeff = dragCoeff;
            MaxLiftCoeff = maxLiftCoeff;
            SeaLevelBuoyancy = seaLevelBuoyancy;
            MaxThrustToWeight = maxThrustToWeight;
            CruiseAirspeed = cruiseAirspeed;
        }
    }

    /// <summary>
    /// Exact atmospheric physics mirror of Atlas Core (`AtlasCore.Physics.Air`) so Aetherkin creatures
    /// fly inside the exact same gravity, altitude air-density lapse, thermal inversion ceiling,
    /// and wind field whether `atlasphysics` is installed or Aetherkin runs standalone.
    /// </summary>
    public static class AetherAtmosphere
    {
        public const double Gravity = 9.81;
        public const double MetresPerBlock = 25.0; // Matches AtlasCore.Physics.Air.Metres
        public const double LapseCoolerPerBlock = 0.158; // Matches AtlasCore.Physics.Air.Cooler
        public const double StiffWindBlocksPerSec = 15.0; // Matches AtlasCore.Physics.Air.StiffWind
        public const double SeaLevelRefDensity = 1.225;
        const double GasConstant = 287.05;
        const double SeaPressure = 101325.0;

        /// <summary>Top-of-world warm inversion layer matching AtlasCore.Physics.Air.Outside.</summary>
        public static double OutsideCelsius(double climateCelsius, double y, double worldHeight) =>
            climateCelsius + 110.0 * GameMath.Clamp((y - (worldHeight - 56.0)) / 32.0, 0.0, 1.0);

        /// <summary>Air density in kg/m^3 at effective temperature and height above sea level (blocks).</summary>
        public static double Density(double celsius, double aboveSeaBlocks) =>
            SeaPressure * Math.Exp(-Math.Max(-80.0, aboveSeaBlocks) * MetresPerBlock / 8400.0) /
            (GasConstant * Math.Max(150.0, celsius + 273.15));

        /// <summary>Samples real local climate temperature, warm top-of-world inversion, air density, wind vector, and ridge updraft.</summary>
        public static void SampleAt(
            IWorldAccessor world,
            Vec3d pos,
            out double outsideC,
            out double airDensity,
            out Vec3d windVel,
            out double ridgeUpdraft,
            int dimension = 0,
            long excludeWeatherEntityId = 0,
            Vec3d windOfOthers = null)
        {
            windOfOthers?.Set(0, 0, 0);
            outsideC = 15.0;
            airDensity = SeaLevelRefDensity;
            windVel = new Vec3d();
            ridgeUpdraft = 0.0;
            if (world?.BlockAccessor == null || pos == null) return;

            var ba = world.BlockAccessor;
            int mapY = Math.Max(128, ba.MapSizeY);
            int seaY = world.SeaLevel;
            int bx = (int)Math.Floor(pos.X);
            // The game counts another dimension as 32768 blocks of height. There is no air up there, and a storm for ever
            double y = pos.Y - dimension * (double)BlockPos.DimensionBoundary;
            int by = GameMath.Clamp((int)Math.Floor(y), 1, mapY - 1);
            int bz = (int)Math.Floor(pos.Z);

            double climate = 15.0;
            try
            {
                climate = ba.GetClimateAt(new BlockPos(bx, by, bz), EnumGetClimateMode.NowValues)?.Temperature ?? 15.0;
            }
            catch { }

            outsideC = OutsideCelsius(climate, y, mapY);
            double aboveSea = y - seaY;
            // Combine altitude pressure lapse with top-of-world warm inversion temperature
            airDensity = Density(outsideC, aboveSea);

            try
            {
                var w = ba.GetWindSpeedAt(dimension == 0 ? pos : new Vec3d(pos.X, y, pos.Z));
                // The game already lets it blow harder higher up. Atlas Core takes it the same way for ships
                windVel.Set(w.X * StiffWindBlocksPerSec, 0.0, w.Z * StiffWindBlocksPerSec);
            }
            catch { }

            // When another mod makes the weather of the creatures, the total has them already, also this one. It does not fly in
            // the storm that it makes itself, so its own part is taken off again
            bool elsewhere = AetherWeatherSources.Without(world.Api, pos, dimension, excludeWeatherEntityId, out var ofOthers, out var ofItself);
            if (elsewhere)
            {
                outsideC -= ofItself[0];
                airDensity = Density(outsideC, aboveSea);
                windVel.X -= ofItself[1];
                windVel.Z -= ofItself[3];
                windOfOthers?.Set(ofOthers[1], 0, ofOthers[3]);
                ridgeUpdraft = GameMath.Clamp(ofOthers[2], -5.0, 6.5);
            }

            // Blend active localized creature microclimates (excluding self so dragons don't ride their own storm!)
            var weatherMod = elsewhere ? AetherWeatherSample.Inactive : AetherWeatherManager.SampleAt(pos, dimension, excludeWeatherEntityId);
            if (weatherMod.Active)
            {
                outsideC += weatherMod.TempDeltaC;
                airDensity = Density(outsideC, aboveSea);
                windVel.X += weatherMod.WindX;
                windVel.Z += weatherMod.WindZ;
                windOfOthers?.Set(weatherMod.WindX, 0, weatherMod.WindZ);
                ridgeUpdraft = GameMath.Clamp(ridgeUpdraft + weatherMod.WindY, -5.0, 6.5);
            }

            // Orographic ridge updraft: wind blowing uphill pushes air upward over ridges & mountain slopes!
            double wMag = Math.Sqrt(windVel.X * windVel.X + windVel.Z * windVel.Z);
            if (wMag > 0.35 && dimension == 0) // the map of the land is that of the ordinary world
            {
                double wx = windVel.X / wMag;
                double wz = windVel.Z / wMag;
                int hDownwind = ba.GetTerrainMapheightAt(new BlockPos((int)Math.Floor(pos.X + wx * 6.0), 0, (int)Math.Floor(pos.Z + wz * 6.0)));
                int hUpwind = ba.GetTerrainMapheightAt(new BlockPos((int)Math.Floor(pos.X - wx * 6.0), 0, (int)Math.Floor(pos.Z - wz * 6.0)));
                double slope = (hDownwind - hUpwind) / 12.0;
                int groundY = ba.GetTerrainMapheightAt(new BlockPos(bx, 0, bz));
                double agl = Math.Max(0.0, pos.Y - groundY);
                if (slope > 0.08 && agl < 42.0)
                {
                    double heightFade = 1.0 - agl / 42.0;
                    ridgeUpdraft = GameMath.Clamp(ridgeUpdraft + wMag * slope * 0.55 * heightFade, -5.0, 6.5);
                }
            }
        }

        /// <summary>Returns the exact biological &amp; aerodynamic profile for any Aetherkin species.</summary>
        public static AetherAeroProfile GetProfile(string speciesPath) => (speciesPath ?? "").ToLowerInvariant() switch
        {
            // Class I: True Aerodynamic Winged Flyers (pneumatic hollow bones + high-camber feathered/membrane airfoils)
            "tempestleviathan" => new(AetherFlightMode.AerodynamicWing, 335, 70.0, 7.0, 0.038, 2.35, 0.0, 2.30, 11.4),
            "pyroclastwyvern" => new(AetherFlightMode.AerodynamicWing, 345, 72.0, 6.4, 0.041, 2.35, 0.0, 2.40, 11.2),
            "canopystag" => new(AetherFlightMode.AerodynamicWing, 225, 62.0, 7.8, 0.033, 2.42, 0.0, 2.25, 10.8),
            "borealdragon" => new(AetherFlightMode.AerodynamicWing, 310, 68.0, 6.6, 0.040, 2.30, 0.0, 2.35, 11.0),
            "siroccodrake" => new(AetherFlightMode.AerodynamicWing, 195, 56.0, 8.2, 0.032, 2.40, 0.0, 2.20, 11.8),
            "prismwyvern" => new(AetherFlightMode.AerodynamicWing, 180, 44.0, 6.2, 0.042, 2.25, 0.0, 2.25, 10.5),
            "glacierstrigid" => new(AetherFlightMode.AerodynamicWing, 155, 46.0, 7.6, 0.036, 2.35, 0.0, 2.45, 9.8),
            "galewingmanta" => new(AetherFlightMode.AerodynamicWing, 170, 62.0, 5.4, 0.040, 2.40, 0.0, 2.40, 8.8),
            "lumenmoth" => new(AetherFlightMode.AerodynamicWing, 72, 42.0, 4.0, 0.068, 2.45, 0.0, 3.60, 6.8),
            "rimeowlet" => new(AetherFlightMode.AerodynamicWing, 12, 5.5, 6.4, 0.052, 2.25, 0.0, 1.85, 6.0),
            "driftray" => new(AetherFlightMode.AerodynamicWing, 14, 7.2, 5.0, 0.050, 2.35, 0.0, 1.80, 5.6),

            // Class II: Wingless Sky Dragons (Archimedes Segmented H2 Swim-Bladders + Chrysopelea Lifting-Body Aero-Swimming)
            "cloudling" => new(AetherFlightMode.BarometricSerpentine, 14, 1.8, 3.2, 0.075, 1.45, 0.90, 0.50, 5.2),
            "aurelung" => new(AetherFlightMode.BarometricSerpentine, 260, 14.5, 3.6, 0.058, 1.50, 0.89, 0.62, 10.2),
            "sovereignwyrm" => new(AetherFlightMode.BarometricSerpentine, 225, 16.0, 3.8, 0.055, 1.55, 0.90, 0.58, 12.0),

            // Class III: Terrestrial & Amphibious Fauna (real gravity & deck weight for Atlas Core!)
            "kilndrake" => new(AetherFlightMode.Terrestrial, 540, 0, 0, 0, 0, 0, 0, 0),
            "mossback" => new(AetherFlightMode.Terrestrial, 490, 0, 0, 0, 0, 0, 0, 0),
            "bogstalker" => new(AetherFlightMode.Terrestrial, 460, 0, 0, 0, 0, 0, 0, 0),
            "quartzback" => new(AetherFlightMode.Terrestrial, 420, 0, 0, 0, 0, 0, 0, 0),
            "tidehound" => new(AetherFlightMode.Terrestrial, 68, 0, 0, 0, 0, 0, 0, 0),
            "chronofox" => new(AetherFlightMode.Terrestrial, 26, 0, 0, 0, 0, 0, 0, 0),
            "quartzhatchling" => new(AetherFlightMode.Terrestrial, 18, 0, 0, 0, 0, 0, 0, 0),
            "cindernewt" => new(AetherFlightMode.Terrestrial, 16, 0, 0, 0, 0, 0, 0, 0),
            "pebbleshell" => new(AetherFlightMode.Terrestrial, 22, 0, 0, 0, 0, 0, 0, 0),
            "geodekit" => new(AetherFlightMode.Terrestrial, 15, 0, 0, 0, 0, 0, 0, 0),
            "frostling" => new(AetherFlightMode.Terrestrial, 16, 0, 0, 0, 0, 0, 0, 0),
            "tidenewt" => new(AetherFlightMode.Terrestrial, 15, 0, 0, 0, 0, 0, 0, 0),
            "duneskink" => new(AetherFlightMode.Terrestrial, 14, 0, 0, 0, 0, 0, 0, 0),
            "mireling" => new(AetherFlightMode.Terrestrial, 13, 0, 0, 0, 0, 0, 0, 0),
            "cinderwhelp" => new(AetherFlightMode.Terrestrial, 16, 0, 0, 0, 0, 0, 0, 0),
            "bramblekit" => new(AetherFlightMode.Terrestrial, 13, 0, 0, 0, 0, 0, 0, 0),
            "kelppup" => new(AetherFlightMode.Terrestrial, 12, 0, 0, 0, 0, 0, 0, 0),
            "glimmerkit" => new(AetherFlightMode.Terrestrial, 7, 0, 0, 0, 0, 0, 0, 0),
            "silkgrub" => new(AetherFlightMode.Terrestrial, 6, 0, 0, 0, 0, 0, 0, 0),
            _ => new(AetherFlightMode.Terrestrial, 50, 0, 0, 0, 0, 0, 0, 0),
        };

        /// <summary>Computes live biological dry mass in kg accounting for dynamic AetherGrowth scale.</summary>
        public static double ComputeBiologicalMassKg(Entity entity)
        {
            if (entity == null) return 50.0;
            var prof = GetProfile(entity.Code?.Path);
            float scale = Math.Max(0.5f, entity.WatchedAttributes.GetFloat("aetherScale", 1.0f));
            // Hollow pneumatic flyers scale slightly sub-cubically (2.55) thanks to air sacs; dense land beasts scale 2.85
            double exp = prof.Mode == AetherFlightMode.Terrestrial ? 2.85 : 2.55;
            return Math.Round(prof.BaseMassKg * Math.Pow(scale, exp), 1);
        }

        /// <summary>Estimates rider + worn armor mass in kg (light cloth ~75 kg; full heavy plate ~118 kg).</summary>
        public static double EstimateRiderPayloadKg(Entity rider)
        {
            if (rider == null) return 0.0;
            double mass = 76.0;
            if (rider is EntityPlayer ep && ep.Player?.InventoryManager != null)
            {
                var charInv = ep.Player.InventoryManager.GetOwnInventory(Vintagestory.API.Config.GlobalConstants.characterInvClassName);
                if (charInv != null)
                {
                    foreach (var slot in charInv)
                    {
                        var st = slot?.Itemstack;
                        if (st?.Collectible?.Code == null) continue;
                        string p = st.Collectible.Code.Path.ToLowerInvariant();
                        if (!p.Contains("armor")) continue;
                        if (p.Contains("plate") || p.Contains("quartzback") || p.Contains("kiln") || p.Contains("sovereign") || p.Contains("boreal") || p.Contains("tempest") || p.Contains("pyroclast") || p.Contains("clockwork") || p.Contains("steel") || p.Contains("iron"))
                            mass += 14.0;
                        else if (p.Contains("scale") || p.Contains("chain") || p.Contains("brigandine") || p.Contains("ursine") || p.Contains("sirocco") || p.Contains("bogveil") || p.Contains("canopy"))
                            mass += 9.5;
                        else
                            mass += 4.5;
                    }
                }
            }
            return mass;
        }
    }
}
