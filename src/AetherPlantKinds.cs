using System;

namespace Aetherkin
{
    public enum PlantStage { Sprout, Young, Grown, Male, Female, Seeds, Wilted }

    /// <summary>
    /// What one of the five plants needs, and what it does when in the year. The year runs from 0 to 1 and begins in the middle of
    /// winter, on both halves of the world. Nothing in here touches the world, so it can be tried out without one.
    /// </summary>
    public sealed class PlantKind
    {
        public string Code { get; init; }
        public bool Sea { get; init; }

        // What it needs. Rain and light from 0 up: rain to 1, sunlight to 22
        public double Coldest { get; init; } = -50;
        public double Warmest { get; init; } = 60;
        public double Driest { get; init; }
        public double Wettest { get; init; } = 1;
        public int Darkest { get; init; }
        public int Brightest { get; init; } = 32;

        // The year
        public double Wakes { get; init; }
        public double BloomsFrom { get; init; }
        public double BloomsTo { get; init; }
        public double Rests { get; init; }
        public bool Wilts { get; init; } = true;

        // Size in blocks, from its second summer on. Of the wild ones only a part grows large
        public int Lowest { get; init; } = 1;
        public int Highest { get; init; } = 1;
        public double Large { get; init; }
        public bool Wide { get; init; }

        // How it spreads
        public int Throws { get; init; }
        public int Drifts { get; init; }
        public int Near { get; init; } = 4;
        public int Room { get; init; } = 3; // at most so many of its kind, that far round a place
        public double Own { get; init; } = 0.885; // how rare its own ground is: 3 in 100 blocks of land
        public double Lowland { get; init; } = double.NegativeInfinity; // blocks over the sea, below which none comes up by itself
        public bool Dry { get; init; } // comes up on sand and gravel as well

        // Its pollen: blocks in calm air, and what the wind adds to that
        public int Pollen { get; init; } = 5;
        public int Blown { get; init; }
        public bool NeedsRain { get; init; }

        // Creatures that brush its pollen off on other plants, while they are no farther than that from it
        public string[] Carriers { get; init; } = Array.Empty<string>();
        public const int Visits = 24, VisitsUp = 48;

        public static readonly PlantKind[] All =
        {
            new() { Code = "aetherbloom", Coldest = 5, Warmest = 30, Driest = 0.28, Darkest = 15, Wakes = 0.24, BloomsFrom = 0.42, BloomsTo = 0.66, Rests = 0.90,
                Lowest = 3, Highest = 4, Large = 0.125, Wide = true, Throws = 6, Drifts = 4, Room = 3, Pollen = 6, Carriers = new[] { "lumenmoth", "silkgrub" } },
            new() { Code = "canopyglowmoss", Coldest = 3, Warmest = 29, Driest = 0.38, Brightest = 20, Wakes = 0.20, BloomsFrom = 0.58, BloomsTo = 0.84, Rests = 0.95,
                Wilts = false, Throws = 1, Near = 3, Room = 8, Own = 0.911, Pollen = 4, NeedsRain = true },
            new() { Code = "cinderwort", Coldest = 10, Warmest = 48, Wettest = 0.55, Darkest = 16, Wakes = 0.28, BloomsFrom = 0.48, BloomsTo = 0.72, Rests = 0.93,
                Lowest = 1, Highest = 1, Large = 0.33, Throws = 4, Room = 4, Dry = true, Pollen = 4, Blown = 5, Carriers = new[] { "cindernewt", "cinderwhelp", "duneskink" } },
            new() { Code = "cloudspirereed", Coldest = -6, Warmest = 16, Driest = 0.2, Darkest = 15, Wakes = 0.22, BloomsFrom = 0.36, BloomsTo = 0.60, Rests = 0.88,
                Lowest = 4, Highest = 5, Large = 1, Throws = 1, Drifts = 7, Near = 3, Room = 6, Own = 0.922, Lowland = 40, Pollen = 4, Blown = 8 },
            new() { Code = "tideglass", Sea = true, Coldest = -2, Warmest = 36, Wakes = 0.20, BloomsFrom = 0.34, BloomsTo = 0.62, Rests = 0.95,
                Lowest = 5, Highest = 10, Large = 1, Throws = 5, Near = 4, Room = 4, Own = 0.77, Dry = true, Pollen = 8 },
        };

        public static PlantKind Of(string code) => Array.Find(All, k => k.Code == code);

        /// <summary>The codes of its blocks. The grown plant keeps the code that it had before plants grew, so old worlds stay as they are.</summary>
        public string BlockCode(PlantStage stage, bool tall = false, bool stem = false) =>
            tall ? $"{(Sea ? "aetherseatall" : "aethertall")}-{Code}-{(stem ? "stem" : stage == PlantStage.Grown ? "crown" : stage.ToString().ToLowerInvariant())}"
            : stage == PlantStage.Grown ? $"{(Sea ? "aetherkelp" : "aetherflora")}-{Code}"
            : $"{(Sea ? "aetherseaplant" : "aetherplant")}-{Code}-{stage.ToString().ToLowerInvariant()}";

        public bool Sleeps(double year) => year >= Rests || year < Wakes;
        /// <summary>The first week of its spring.</summary>
        public bool Awakens(double year) => year >= Wakes && year < Wakes + 0.07;
        public bool InBloom(double year) => year >= BloomsFrom && year < BloomsTo;

        /// <summary>How many months the next step takes on average from here, or infinity when there is none now.</summary>
        /// <param name="rises">It is a large one that has not reached its size.</param>
        public double Months(PlantStage stage, double year, bool rises = false)
        {
            if (Sleeps(year)) return stage is PlantStage.Sprout or PlantStage.Young or PlantStage.Wilted || !Wilts && stage == PlantStage.Grown ? double.PositiveInfinity : 0.25;
            return stage switch
            {
                PlantStage.Sprout => 0.7,
                PlantStage.Young => 1.0,
                PlantStage.Wilted => 0.25,
                PlantStage.Seeds => 0.45, // one seed falls
                _ when rises => 0.2,
                PlantStage.Grown => InBloom(year) ? 0.25 : double.PositiveInfinity,
                _ => 0.5
            };
        }

        /// <summary>What it lacks here and now, as the end of a key for the texts, or nothing.</summary>
        /// <param name="wet">Rain, or the water in the farmland when that is more.</param>
        public string Lacks(double warmth, double wet, int sun)
        {
            if (warmth < Coldest) return "cold";
            if (warmth > Warmest) return "hot";
            if (Sea) return null;
            return wet < Driest ? "dry" : wet > Wettest ? "wet" : sun < Darkest ? "dark" : sun > Brightest ? "bright" : null;
        }

        /// <summary>A number from 0 to 1 that belongs to one place in one world for good. It decides what nobody has to store.</summary>
        public double Fate(int seed, int x, int z, string about)
        {
            uint h = 2166136261;
            void Mix(uint v) { h = (h ^ v) * 16777619; h ^= h >> 15; }
            foreach (char c in Code) Mix(c); foreach (char c in about) Mix(c);
            Mix((uint)seed); Mix((uint)x); Mix((uint)z * 2654435761); h *= 2246822519; h ^= h >> 13; h *= 3266489917; h ^= h >> 16;
            return h / 4294967296.0;
        }

        public bool IsMale(int seed, int x, int z) => Fate(seed, x, z, "sex") < 0.5;
        public int FullSize(int seed, int x, int z) => Lowest + (int)(Fate(seed, x, z, "size") * (Highest - Lowest + 1));
        public bool GrowsLarge(int seed, int x, int z, bool tended) => Large > 0 && (tended || Fate(seed, x, z, "large") < Large);

        const int Patch = 26;

        /// <summary>
        /// Its own ground: patches as large as a stand, and about a hundred blocks apart. Only there does it come up without anybody who
        /// sows it, and only there do old ones die. Otherwise a stand would move on by some blocks each year, over the whole map.
        /// </summary>
        public bool OwnGround(int seed, int x, int z)
        {
            int px = (int)Math.Floor(x / (double)Patch), pz = (int)Math.Floor(z / (double)Patch);
            double fx = x / (double)Patch - px, fz = z / (double)Patch - pz; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz);
            double a = Fate(seed, px, pz, "ground"), b = Fate(seed, px + 1, pz, "ground"), c = Fate(seed, px, pz + 1, "ground"), d = Fate(seed, px + 1, pz + 1, "ground");
            return a + (b - a) * fx + (c - a) * fz + (a - b - c + d) * fx * fz > Own;
        }

        /// <summary>Whether pollen gets from a male plant to a female one so many blocks away. The wind carries it farther with it, and not against it.</summary>
        public bool Carries(double x, double z, double windX, double windZ)
        {
            double far = Math.Sqrt(x * x + z * z), blows = Math.Sqrt(windX * windX + windZ * windZ);
            double along = far < 0.01 || blows < 0.01 ? 0 : (x * windX + z * windZ) / (far * blows);
            return far <= Pollen + Blown * Math.Max(0, along) * Math.Min(1, blows);
        }

        /// <summary>How likely a step is in one look, when it takes so many months on average.</summary>
        public static double Chance(double months, double daysPerLook, double daysPerMonth) =>
            double.IsPositiveInfinity(months) ? 0 : 1 - Math.Exp(-daysPerLook / (months * Math.Max(1, daysPerMonth)));
    }
}
