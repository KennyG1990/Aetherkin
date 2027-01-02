using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>A block that is a plant of this mod, or a piece of a large one.</summary>
    public interface IAetherPlant { PlantLife Life { get; } }

    /// <summary>
    /// How a plant lives in the world. Nothing is stored for a single plant: its block says how far it is, its place decides whether it is
    /// male and how large it gets, and everything happens when the game looks at the block, as it does for grass, about five times a day.
    /// Of a large plant only the lowest piece does anything.
    /// </summary>
    public sealed class PlantLife
    {
        public PlantKind Kind { get; private init; }
        public PlantStage Stage { get; private init; }
        public bool Tall { get; private init; }
        public bool Stem { get; private init; }

        const int Most = 12; // pieces that are counted, more than the highest has
        static double daysPerLook;

        /// <summary>Reads what a block is from its code.</summary>
        public static PlantLife Read(Block block)
        {
            string[] parts = block.Code.Path.Split('-'); var kind = PlantKind.Of(parts[1]); bool tall = parts[0] is "aethertall" or "aetherseatall"; string what = parts.Length > 2 ? parts[2] : "grown";
            return new PlantLife { Kind = kind, Tall = tall, Stem = what == "stem", Stage = what is "stem" or "crown" ? PlantStage.Grown : Enum.Parse<PlantStage>(what, true) };
        }

        public static PlantLife At(IBlockAccessor blocks, BlockPos pos) => (blocks.GetBlock(pos) as IAetherPlant)?.Life;

        /// <summary>It stands on its own, so it can be cut, and creatures can eat it.</summary>
        public bool IsRipe => !Stem && Stage is PlantStage.Grown or PlantStage.Male or PlantStage.Female or PlantStage.Seeds;

        bool Same(PlantLife other) => other is { Tall: true } && other.Kind == Kind;

        /// <summary>The highest piece over this one, and how many there are from here.</summary>
        (int High, PlantLife Top, BlockPos At) Crown(IBlockAccessor blocks, BlockPos pos)
        {
            var at = pos.Copy(); var top = this; int high = 1;
            while (Tall && top.Stem && high < Most) { var next = At(blocks, at.UpCopy()); if (!Same(next)) break; at.Up(); top = next; high++; }
            return (high, top, at);
        }

        static void Set(IWorldAccessor world, BlockPos pos, string code)
        {
            var block = world.GetBlock(new AssetLocation("aetherkin", code)); if (block != null) world.BlockAccessor.SetBlock(block.Id, pos);
        }

        /// <summary>The game asks this away from its main thread, for every plant it looks at. Most of the time nothing is due.</summary>
        public bool Due(IWorldAccessor world, BlockPos pos, Random rand)
        {
            var blocks = world.BlockAccessor;
            if (Tall && Same(At(blocks, pos.DownCopy()))) return false;
            var (high, top, _) = Crown(blocks, pos);
            double year = world.Calendar.GetSeasonRel(pos);
            double months = Kind.Months(top.Stage, year, Tall && (top.Stem || high < Kind.FullSize(world.Seed, pos.X, pos.Z)) || Rises(blocks, pos, world.Seed, year));
            return rand.NextDouble() < PlantKind.Chance(months, DaysPerLook(world), world.Calendar.DaysPerMonth);
        }

        /// <summary>A small one that kept its leaves in winter, under a roof or a tree, becomes a large one when spring begins. The others do it when they come back from their root.</summary>
        bool Rises(IBlockAccessor blocks, BlockPos pos, int seed, double year) =>
            !Tall && Stage == PlantStage.Grown && Kind.Awakens(year) && Kind.GrowsLarge(seed, pos.X, pos.Z, blocks.GetBlock(pos.DownCopy()) is BlockFarmland);

        /// <summary>The days between two looks at the same block. It follows from the settings of the server.</summary>
        static double DaysPerLook(IWorldAccessor world)
        {
            if (daysPerLook > 0) return daysPerLook;
            var config = (world.Api as ICoreServerAPI)?.Server?.Config; double looks = config?.RandomBlockTicksPerChunk ?? 16, every = config?.BlockTickInterval ?? 300;
            return daysPerLook = 32768 / Math.Max(1, looks) * every / 1000 * 60 * world.Calendar.CalendarSpeedMul / 3600 / Math.Max(1, world.Calendar.HoursPerDay);
        }

        public static void Forget() { daysPerLook = 0; seen = null; seenLife = null; until = 0; said = null; }

        /// <summary>The next step of its life. Here on the main thread it is allowed to change the world.</summary>
        public void Live(IWorldAccessor world, BlockPos pos)
        {
            var blocks = world.BlockAccessor; if (Tall && Same(At(blocks, pos.DownCopy()))) return;
            var (high, top, crown) = Crown(blocks, pos); int seed = world.Seed; double year = world.Calendar.GetSeasonRel(pos);
            bool tended = blocks.GetBlock(pos.DownCopy()) is BlockFarmland;

            if (Kind.Sleeps(year))
            {
                if (top.Stage is PlantStage.Sprout or PlantStage.Young or PlantStage.Wilted) return;
                // Under a roof there is no winter. The sea has none either, but its storms tear the kelp off
                if (Kind.Wilts && (Kind.Sea || blocks.GetRainMapHeightAt(pos) <= crown.Y)) { Fall(world, pos, crown); Set(world, pos, Kind.BlockCode(PlantStage.Wilted)); }
                else if (top.Stage == PlantStage.Grown) return;
                else if (!Kind.Wilts && Dies(world, pos, tended)) blocks.SetBlock(0, pos);
                else Set(world, crown, Kind.BlockCode(PlantStage.Grown, Tall));
                return;
            }
            if (top.Stage == PlantStage.Wilted)
            {
                if (Dies(world, pos, tended)) blocks.SetBlock(0, pos);
                else Set(world, pos, Kind.GrowsLarge(seed, pos.X, pos.Z, tended) && HasRoom(blocks, pos.UpCopy(), pos) ? Kind.BlockCode(PlantStage.Grown, true) : Kind.BlockCode(PlantStage.Young));
                return;
            }
            if (top.Stage == PlantStage.Seeds) { Throw(world, pos); return; }
            if (top.Stage == PlantStage.Male) { if (!Kind.InBloom(year)) Set(world, crown, Kind.BlockCode(PlantStage.Grown, Tall)); if (!Tall) return; }
            if (top.Stage == PlantStage.Female && (!Kind.InBloom(year) || GetsPollen(world, crown, tended)))
            {
                Set(world, crown, Kind.BlockCode(Kind.InBloom(year) ? PlantStage.Seeds : PlantStage.Grown, Tall)); return;
            }

            var above = crown.UpCopy();
            // Like those that come back from their root, it asks for nothing now. Its time is short, and a cold week would cost it the year
            if (Rises(blocks, pos, seed, year) && HasRoom(blocks, above, pos)) { Set(world, pos, Kind.BlockCode(PlantStage.Grown, true)); return; }
            if (Lacks(blocks, pos, tended) != null) return;
            if (top.Stage is PlantStage.Sprout or PlantStage.Young) { Set(world, pos, Kind.BlockCode(top.Stage == PlantStage.Sprout ? PlantStage.Young : PlantStage.Grown)); return; }
            // Its head is gone without a cut, after an explosion for example
            if (top.Stem) { Set(world, crown, Kind.BlockCode(PlantStage.Grown, true)); return; }
            if (Tall && high < Kind.FullSize(seed, pos.X, pos.Z) && HasRoom(blocks, above, above))
            {
                // First the piece below, so that the new crown stands on something from the beginning
                int crowned = blocks.GetBlock(crown).Id; blocks.ExchangeBlock(world.GetBlock(new AssetLocation("aetherkin", Kind.BlockCode(PlantStage.Grown, true, true))).Id, crown); blocks.SetBlock(crowned, above);
            }
            else if (top.Stage == PlantStage.Grown && Kind.InBloom(year)) Set(world, crown, Kind.BlockCode(Kind.IsMale(seed, pos.X, pos.Z) ? PlantStage.Male : PlantStage.Female, Tall));
        }

        /// <summary>
        /// Where many stand, one in three does not come back in spring, and seeds take its place. The last ones of a stand live on, so
        /// that it does not end by chance. So does what stands off its own ground, or on farmland.
        /// </summary>
        bool Dies(IWorldAccessor world, BlockPos pos, bool tended) =>
            !tended && Kind.OwnGround(world.Seed, pos.X, pos.Z) && world.Rand.NextDouble() < 1 / 3.0 && Neighbours(world.BlockAccessor, pos) - 1 >= Kind.Room / 2.0;

        /// <summary>Takes away everything over the lowest piece.</summary>
        static void Fall(IWorldAccessor world, BlockPos pos, BlockPos crown)
        {
            for (var at = crown.Copy(); at.Y > pos.Y; at.Down()) world.BlockAccessor.SetBlock(0, at);
        }

        /// <summary>Whether its next piece finds room. Kelp ends one block under the surface, and a wide blossom needs the blocks round it as well.</summary>
        bool HasRoom(IBlockAccessor blocks, BlockPos piece, BlockPos blossom)
        {
            if (!IsFree(blocks, piece) || Kind.Sea && !Water(blocks, piece.UpCopy())) return false;
            for (int i = 0; Kind.Wide && i < 9; i++) if (i != 4 && blocks.GetBlock(blossom.AddCopy(i % 3 - 1, 0, i / 3 - 1)) is { CollisionBoxes.Length: > 0 }) return false;
            return true;
        }

        static bool Water(IBlockAccessor blocks, BlockPos pos) => blocks.GetBlock(pos, BlockLayersAccess.Fluid) is { LiquidCode: "saltwater" or "water" };

        /// <summary>Air or water, or grass and snow, which a plant may take the place of. Loose stones, a fire and what somebody laid down stay.</summary>
        public bool IsFree(IBlockAccessor blocks, BlockPos pos)
        {
            var there = blocks.GetBlock(pos, BlockLayersAccess.Solid);
            return (there.Id == 0 || there.Replaceable >= 6000 && there.BlockMaterial is EnumBlockMaterial.Plant or EnumBlockMaterial.Snow && there is not IAetherPlant) && (Kind.Sea ? Water(blocks, pos) : blocks.GetBlock(pos, BlockLayersAccess.Fluid).Id == 0);
        }

        /// <summary>What it lacks at this place now, as the end of a key for the texts, or nothing.</summary>
        public string Lacks(IBlockAccessor blocks, BlockPos pos, bool tended)
        {
            if (Kind.Sea && blocks.GetBlock(pos, BlockLayersAccess.Fluid).LiquidCode != "saltwater") return "salt";
            var climate = blocks.GetClimateAt(pos, EnumGetClimateMode.NowValues); if (climate == null) return null;
            double wet = climate.WorldgenRainfall; // wet farmland makes up for rain that is missing, but it never is too much
            if (wet < Kind.Driest && tended && blocks.GetBlockEntity(pos.DownCopy()) is BlockEntityFarmland field) wet = Math.Clamp(field.MoistureLevel, wet, Kind.Wettest);
            return Kind.Lacks(climate.Temperature, wet, blocks.GetLightLevel(pos, EnumLightLevelType.OnlySunLight));
        }

        /// <summary>A female plant looks for a male one in bloom whose pollen gets here.</summary>
        public bool GetsPollen(IWorldAccessor world, BlockPos pos, bool tended)
        {
            var blocks = world.BlockAccessor;
            if (Kind.NeedsRain && !IsWet(blocks, pos, tended)) return false;
            var wind = Kind.Blown > 0 ? blocks.GetWindSpeedAt(pos) : null;
            if (HasMale(blocks, pos, Kind.Pollen + Kind.Blown, (x, z) => Kind.Carries(x, z, wind?.X ?? 0, wind?.Z ?? 0))) return true;
            // Too far for that. No creature is sent from one to the other: it is enough that one of those that live on them is about
            return Kind.Carriers.Length > 0 && world.GetNearestEntity(pos.ToVec3d(), PlantKind.Visits, PlantKind.VisitsUp, Carries) != null
                && HasMale(blocks, pos, PlantKind.Visits, (x, z) => x * x + z * z <= PlantKind.Visits * PlantKind.Visits);
        }

        bool Carries(Entity e) => e.Alive && e.Code?.Domain == "aetherkin" && Array.IndexOf(Kind.Carriers, e.Code.Path) >= 0;

        static bool RainsOn(IBlockAccessor blocks, BlockPos pos) => blocks.GetClimateAt(pos, EnumGetClimateMode.NowValues)?.Rainfall > 0.1;
        bool IsWet(IBlockAccessor blocks, BlockPos pos, bool tended) => RainsOn(blocks, pos) || tended && Lacks(blocks, pos, true) != "dry";

        /// <summary>Whether a male one blooms so near that its pollen gets here.</summary>
        bool HasMale(IBlockAccessor blocks, BlockPos pos, int far, System.Func<int, int, bool> gets)
        {
            bool found = false;
            blocks.WalkBlocks(pos.AddCopy(-far, -4, -far), pos.AddCopy(far, 4, far), (block, x, y, z) =>
            {
                if (!found && block is IAetherPlant { Life: { Stage: PlantStage.Male } life } && life.Kind == Kind) found = gets(pos.X - x, pos.Z - z);
            });
            return found;
        }

        // ---- Pollen by hand ----

        const string OnHands = "aetherkinPollen", Until = "aetherkinPollenUntil";
        const double Lasts = 6; // hours of the game

        bool OnHandsOf(IWorldAccessor world, IPlayer player) => player?.Entity?.WatchedAttributes is { } who && who.GetString(OnHands) == Kind.Code && world.Calendar.TotalHours < who.GetDouble(Until);

        /// <summary>What an empty hand does at this blossom: `take` its pollen, `give` it some, or nothing.</summary>
        string ByHand(IWorldAccessor world, BlockPos pos, IPlayer player)
        {
            if (Stem || Stage is not (PlantStage.Male or PlantStage.Female) || player?.Entity?.RightHandItemSlot?.Empty != true || !Kind.InBloom(world.Calendar.GetSeasonRel(pos))) return null;
            return Stage == PlantStage.Male ? "take" : OnHandsOf(world, player) ? "give" : null;
        }

        /// <summary>Somebody touches it with an empty hand. A male one leaves its pollen there, and a female one gets seeds from it.</summary>
        public bool Touch(IWorldAccessor world, BlockPos pos, IPlayer player)
        {
            string does = ByHand(world, pos, player); if (does == null) return false;
            if (does == "give" && player != null && world.Claims != null && !world.Claims.TryAccess(player, pos, EnumBlockAccessFlags.Use)) return false;
            var blocks = world.BlockAccessor;
            if (does == "give" && Kind.NeedsRain && !IsWet(blocks, pos, blocks.GetBlock(pos.DownCopy()) is BlockFarmland))
            {
                (world.Api as ICoreClientAPI)?.TriggerIngameError(this, "aetherkin-pollen", Lang.Get("aetherkin:pollen-dry")); return false;
            }
            world.PlaySoundAt(new AssetLocation("game:sounds/block/plant"), pos, 0.4, player);
            var at = pos.ToVec3d(); world.SpawnParticles(12, ColorUtil.ToRgba(190, 248, 222, 118), at.AddCopy(0.2, 0.4, 0.2), at.AddCopy(0.8, 1.0, 0.8), new Vec3f(-0.2f, -0.05f, -0.2f), new Vec3f(0.2f, 0.15f, 0.2f), 1.5f, 0.02f, 0.15f, EnumParticleModel.Quad, player);
            if (world.Side != EnumAppSide.Server) return true;
            if (does == "give") Set(world, pos, Kind.BlockCode(PlantStage.Seeds, Tall));
            else { player.Entity.WatchedAttributes.SetString(OnHands, Kind.Code); player.Entity.WatchedAttributes.SetDouble(Until, world.Calendar.TotalHours + Lasts); }
            return true;
        }

        /// <summary>The help beside the crosshair.</summary>
        public WorldInteraction[] Helps(IWorldAccessor world, BlockPos pos, IPlayer player, WorldInteraction[] usual) =>
            ByHand(world, pos, player) is { } does ? usual.Append(new WorldInteraction { ActionLangCode = "aetherkin:blockhelp-pollen-" + does, MouseButton = EnumMouseButton.Right, RequireFreeHand = true }).ToArray() : usual;

        /// <summary>One seed falls. It comes up only on the plant's own ground, on land that nobody made, and not where many stand already.</summary>
        void Throw(IWorldAccessor world, BlockPos pos)
        {
            if (!world.Config.GetBool("aetherkinPlantsSpread", true)) return;
            var blocks = world.BlockAccessor; var rand = world.Rand; BlockPos at = null;
            for (int i = 0; i < 4 && at == null; i++) // most of what falls beside its own ground is not worth a look at the world
            {
                double way = rand.NextDouble() * GameMath.TWOPI, far = 1 + rand.NextDouble() * (Kind.Throws - 1), x = Math.Sin(way) * far, z = Math.Cos(way) * far;
                if (Kind.Drifts > 0 && rand.NextDouble() < 0.3 && blocks.GetWindSpeedAt(pos) is { } wind) { x += GameMath.Clamp(wind.X, -1, 1) * Kind.Drifts; z += GameMath.Clamp(wind.Z, -1, 1) * Kind.Drifts; }
                int px = pos.X + (int)Math.Round(x), pz = pos.Z + (int)Math.Round(z);
                if ((px != pos.X || pz != pos.Z) && Kind.OwnGround(world.Seed, px, pz)) at = new BlockPos(px, pos.Y + 3, pz, pos.dimension);
            }
            if (at == null) return;
            for (int i = 0; i < 7; i++, at.Down())
                if (IsFree(blocks, at) && IsNatural(blocks.GetBlock(at.DownCopy(), BlockLayersAccess.Solid)))
                {
                    if (at.Y - world.SeaLevel >= Kind.Lowland && (!Kind.Sea || IsDeepEnough(blocks, at)) && Neighbours(blocks, at) < Kind.Room) Set(world, at, Kind.BlockCode(PlantStage.Sprout));
                    return;
                }
        }

        /// <summary>Two to twelve blocks of water over it, as where the world puts it.</summary>
        static bool IsDeepEnough(IBlockAccessor blocks, BlockPos pos)
        {
            int deep = 0; for (var at = pos.Copy(); deep < 13 && Water(blocks, at); at.Up()) deep++; return deep is >= 2 and <= 12;
        }

        int Neighbours(IBlockAccessor blocks, BlockPos pos)
        {
            int count = 0, near = Kind.Near;
            blocks.WalkBlocks(pos.AddCopy(-near, -2, -near), pos.AddCopy(near, Kind.Highest + 1, near), (block, x, y, z) => { if (block is IAetherPlant { Life: { Stem: false } life } && life.Kind == Kind) count++; });
            return count;
        }

        /// <summary>Ground as the world made it. Farmland, paths and floors are none. The bed of the sea is a sand of its own, with waves on it.</summary>
        bool IsNatural(Block ground)
        {
            string path = ground.Code?.Path ?? "";
            return path.StartsWith("soil-", StringComparison.Ordinal) || path.StartsWith("forestfloor", StringComparison.Ordinal)
                || Kind.Dry && (path.StartsWith("sand-", StringComparison.Ordinal) || path.StartsWith("sandwavy-", StringComparison.Ordinal) || path.StartsWith("gravel-", StringComparison.Ordinal) || path.StartsWith("muddygravel", StringComparison.Ordinal));
        }

        /// <summary>A piece of a large plant stands on the piece below it.</summary>
        public bool StandsOnItself(IBlockAccessor blocks, BlockPos pos) => Tall && At(blocks, pos.DownCopy()) is { Stem: true } below && below.Kind == Kind;

        // ---- Cutting, digging and eating ----

        static bool Digs(IPlayer player) => player?.InventoryManager?.ActiveTool == EnumTool.Shovel;

        /// <summary>What it gives. With a shovel in the ground that is the plant with its root, otherwise what grew on it.</summary>
        public ItemStack[] Gives(IWorldAccessor world, BlockPos pos, IPlayer player, ItemStack[] usual)
        {
            if (player == null || usual == null) return usual;
            var rest = usual.Where(s => s.Block is not IAetherPlant);
            if (!Digs(player) || StandsOnItself(world.BlockAccessor, pos)) return rest.ToArray();
            var grown = world.GetBlock(new AssetLocation("aetherkin", Kind.BlockCode(PlantStage.Grown))); var seed = world.GetItem(new AssetLocation("aetherkin", "aetherseed-" + Kind.Code));
            var root = Stage is PlantStage.Sprout or PlantStage.Young ? seed == null ? null : new ItemStack(seed) : grown == null ? null : new ItemStack(grown);
            return root == null ? rest.ToArray() : rest.Append(root).ToArray();
        }

        /// <summary>Everything over a piece that is taken away comes down with it, and gives what it has.</summary>
        public void Fell(IWorldAccessor world, BlockPos pos, IPlayer player)
        {
            if (!Tall) return;
            bool gives = world.Side == EnumAppSide.Server && player?.WorldData?.CurrentGameMode != EnumGameMode.Creative; var (_, _, crown) = Crown(world.BlockAccessor, pos);
            for (var at = crown.Copy(); at.Y > pos.Y; at.Down())
            {
                var block = world.BlockAccessor.GetBlock(at);
                if (gives) foreach (var stack in block.Drops.Select(d => d.GetNextItemStack()).Where(s => s != null)) world.SpawnItemEntity(stack, at.ToVec3d().Add(0.5, 0.3, 0.5));
                world.BlockAccessor.SetBlock(0, at);
            }
        }

        /// <summary>What stays after somebody took a piece away: the root in the ground, or the rest of a large plant, which grows on.</summary>
        public void Leaves(IWorldAccessor world, BlockPos pos, IPlayer player)
        {
            var below = pos.DownCopy();
            if (StandsOnItself(world.BlockAccessor, pos)) world.BlockAccessor.ExchangeBlock(world.GetBlock(new AssetLocation("aetherkin", Kind.BlockCode(PlantStage.Grown, true))).Id, below);
            else if (player != null && player.WorldData?.CurrentGameMode != EnumGameMode.Creative && (IsRipe || Stem) && !Digs(player)) Set(world, pos, Kind.BlockCode(PlantStage.Young));
        }

        /// <summary>A creature has eaten it. The root stays and grows again.</summary>
        public static void Graze(IWorldAccessor world, BlockPos pos)
        {
            if (At(world.BlockAccessor, pos) is { Tall: false, IsRipe: true } life) Set(world, pos, life.Kind.BlockCode(PlantStage.Young));
        }

        /// <summary>Sows it on the ground below a place. Returns the end of a key for the texts when that cannot be.</summary>
        public static string Sow(IWorldAccessor world, BlockPos pos, PlantKind kind)
        {
            var blocks = world.BlockAccessor; if (blocks.GetBlock(pos.DownCopy()).Fertility <= 0) return "ground";
            var sprout = world.GetBlock(new AssetLocation("aetherkin", kind.BlockCode(PlantStage.Sprout))) as IAetherPlant; if (sprout == null) return "ground";
            if (!blocks.IsValidPos(pos)) return "room";
            if (!sprout.Life.IsFree(blocks, pos)) return kind.Sea && !Water(blocks, pos) ? "water" : "room";
            blocks.SetBlock(((Block)sprout).Id, pos); return null;
        }

        // ---- What a player sees ----

        static BlockPos seen; static PlantLife seenLife; static long until; static string said;

        /// <summary>What somebody reads who looks at it: what it waits for, or what it lacks, and that they have its pollen on their hands.</summary>
        public string Tells(IWorldAccessor world, BlockPos pos, IPlayer player) => Tells(world, pos) + "\n" + (OnHandsOf(world, player) ? Lang.Get("aetherkin:pollen-hands") + "\n" : "");

        /// <summary>Worked out once a second.</summary>
        string Tells(IWorldAccessor world, BlockPos pos)
        {
            if (seen != null && ReferenceEquals(seenLife, this) && seen.Equals(pos) && world.ElapsedMilliseconds < until) return said;
            var blocks = world.BlockAccessor; var root = pos.Copy(); while (Tall && pos.Y - root.Y < Most && Same(At(blocks, root.DownCopy()))) root.Down();
            var (high, top, crown) = Crown(blocks, pos); double year = world.Calendar.GetSeasonRel(pos); bool tended = blocks.GetBlock(root.DownCopy()) is BlockFarmland; string key;
            if (Kind.Sleeps(year)) key = top.Stage == PlantStage.Wilted ? "wilted" : "winter";
            else if (top.Stage == PlantStage.Wilted) key = "wakes";
            else if (top.Stage == PlantStage.Seeds) key = "seeds";
            else if (Lacks(blocks, root, tended) is { } lack) key = "lacks-" + lack;
            else if (top.Stage == PlantStage.Female && Kind.InBloom(year)) key = GetsPollen(world, crown, tended) ? "pollen" : Kind.NeedsRain ? "rain" : "alone";
            else if (top.Stage is PlantStage.Sprout or PlantStage.Young || Tall && crown.Y - root.Y + 1 < Kind.FullSize(world.Seed, root.X, root.Z) && HasRoom(blocks, crown.UpCopy(), crown.UpCopy())) key = "grows";
            else key = top.Stage == PlantStage.Male ? "male" : year < Kind.BloomsTo ? "blooms" : "done";
            seen = pos.Copy(); seenLife = this; until = world.ElapsedMilliseconds + 1000; return said = Lang.Get("aetherkin:plant-" + key);
        }

        /// <summary>
        /// The pieces of one stem bend as one: every corner bends as far as its height over the ground says, whichever piece it belongs to.
        /// The graphics card takes the part below a whole block from the place itself, so it counts here how deep the plant stands.
        /// </summary>
        public void Bends(IBlockAccessor blocks, BlockPos pos, MeshData mesh)
        {
            int below = Below(blocks, pos); double deep = Tall && !Kind.Sea ? Sinks(blocks, pos) : 0;
            for (int i = 0; i < mesh.FlagsCount; i++)
            {
                double y = mesh.xyz[i * 3 + 1]; int up = below + (int)Math.Floor(y + deep + 0.001);
                if (Kind.Sea && AetherFlow.Ready) { AetherFlow.Corner(ref mesh.Flags[i], up); continue; }
                // The game's own movement for plants in water goes by whole blocks only
                if (Kind.Sea) AetherFlow.Corner(ref mesh.Flags[i], (int)EnumWindBitMode.WaterPlant, Math.Clamp(y <= 0.01 ? below : Tall ? below + 1 : 2, 0, 7));
                else if (below + y < 0.01) AetherFlow.Corner(ref mesh.Flags[i], 0, 0); // it stands in the ground
                else AetherFlow.Corner(ref mesh.Flags[i], (int)EnumWindBitMode.TallBend, Math.Clamp(up, 0, 7));
            }
        }

        /// <summary>The pieces below this one.</summary>
        int Below(IBlockAccessor blocks, BlockPos pos)
        {
            int below = 0; if (Tall) for (var at = pos.DownCopy(); below < Most && Same(At(blocks, at)); at.Down()) below++;
            return below;
        }

        /// <summary>Farmland is lower than a block. All pieces of a large plant stand lower on it, not only the first one as the game would have it.</summary>
        public float Sinks(IBlockAccessor blocks, BlockPos pos) => blocks.GetBlock(pos.DownCopy(1 + Below(blocks, pos))) is BlockFarmland ? -0.0625f : 0;
    }

    /// <summary>One of the four plants on land.</summary>
    public class BlockAetherPlant : BlockPlant, IAetherPlant, IDrawYAdjustable
    {
        public PlantLife Life { get; private set; }
        public override void OnLoaded(ICoreAPI api) { base.OnLoaded(api); Life = PlantLife.Read(this); }

        public override bool CanPlantStay(IBlockAccessor blocks, BlockPos pos) => Life.StandsOnItself(blocks, pos) || base.CanPlantStay(blocks, pos);
        public override bool ShouldReceiveServerGameTicks(IWorldAccessor world, BlockPos pos, Random offThreadRandom, out object extra) { extra = null; return Life.Due(world, pos, offThreadRandom); }
        public override void OnServerGameTick(IWorldAccessor world, BlockPos pos, object extra = null) { if (world.BlockAccessor.GetBlock(pos).Id == Id) Life.Live(world, pos); }

        float IDrawYAdjustable.AdjustYPosition(BlockPos pos, Block[] chunkExtBlocks, int extIndex3d) => Life.Tall ? Life.Sinks(api.World.BlockAccessor, pos) : AdjustYPosition(pos, chunkExtBlocks, extIndex3d);

        /// <summary>A new part of the world gets them on their own ground only. There a stand fills up again.</summary>
        public override bool TryPlaceBlockForWorldGen(IBlockAccessor blocks, BlockPos pos, BlockFacing face, IRandom rand, BlockPatchAttributes attributes = null) =>
            Life.Kind.OwnGround(api.World.Seed, pos.X, pos.Z) && base.TryPlaceBlockForWorldGen(blocks, pos, face, rand, attributes);

        public override ItemStack[] GetDrops(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1f) => Life.Gives(world, pos, byPlayer, base.GetDrops(world, pos, byPlayer, dropQuantityMultiplier));
        public override void OnBlockBroken(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1f)
        {
            Life.Fell(world, pos, byPlayer); base.OnBlockBroken(world, pos, byPlayer, dropQuantityMultiplier); Life.Leaves(world, pos, byPlayer);
        }

        public override string GetPlacedBlockInfo(IWorldAccessor world, BlockPos pos, IPlayer forPlayer) => Life.Tells(world, pos, forPlayer) + base.GetPlacedBlockInfo(world, pos, forPlayer);
        public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel) => Life.Touch(world, blockSel.Position, byPlayer) || base.OnBlockInteractStart(world, byPlayer, blockSel);
        public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer) => Life.Helps(world, selection.Position, forPlayer, base.GetPlacedBlockInteractionHelp(world, selection, forPlayer));
        public override void OnJsonTesselation(ref MeshData sourceMesh, ref int[] lightRgbsByCorner, BlockPos pos, Block[] chunkExtBlocks, int extIndex3d)
        {
            if (Life.Tall) Life.Bends(api.World.BlockAccessor, pos, sourceMesh); else base.OnJsonTesselation(ref sourceMesh, ref lightRgbsByCorner, pos, chunkExtBlocks, extIndex3d);
        }
    }

    /// <summary>The kelp. The game treats what stands in water as a kind of its own, and does not look at it. AetherTide does that.</summary>
    public class BlockAetherKelp : BlockWaterPlant, IAetherPlant
    {
        public PlantLife Life { get; private set; }
        public override void OnLoaded(ICoreAPI api) { base.OnLoaded(api); Life = PlantLife.Read(this); }

        public override bool CanPlantStay(IBlockAccessor blocks, BlockPos pos) => Life.StandsOnItself(blocks, pos) || base.CanPlantStay(blocks, pos);

        public override bool TryPlaceBlockForWorldGenUnderwater(IBlockAccessor blocks, BlockPos pos, BlockFacing face, IRandom rand, int minWaterDepth, int maxWaterDepth, BlockPatchAttributes attributes = null) =>
            Life.Kind.OwnGround(api.World.Seed, pos.X, pos.Z) && base.TryPlaceBlockForWorldGenUnderwater(blocks, pos, face, rand, minWaterDepth, maxWaterDepth, attributes);

        public override ItemStack[] GetDrops(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1f) => Life.Gives(world, pos, byPlayer, base.GetDrops(world, pos, byPlayer, dropQuantityMultiplier));
        public override void OnBlockBroken(IWorldAccessor world, BlockPos pos, IPlayer byPlayer, float dropQuantityMultiplier = 1f)
        {
            Life.Fell(world, pos, byPlayer); base.OnBlockBroken(world, pos, byPlayer, dropQuantityMultiplier); Life.Leaves(world, pos, byPlayer);
        }

        public override string GetPlacedBlockInfo(IWorldAccessor world, BlockPos pos, IPlayer forPlayer) => Life.Tells(world, pos, forPlayer) + base.GetPlacedBlockInfo(world, pos, forPlayer);
        public override bool OnBlockInteractStart(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel) => Life.Touch(world, blockSel.Position, byPlayer) || base.OnBlockInteractStart(world, byPlayer, blockSel);
        public override WorldInteraction[] GetPlacedBlockInteractionHelp(IWorldAccessor world, BlockSelection selection, IPlayer forPlayer) => Life.Helps(world, selection.Position, forPlayer, base.GetPlacedBlockInteractionHelp(world, selection, forPlayer));
        public override void OnJsonTesselation(ref MeshData sourceMesh, ref int[] lightRgbsByCorner, BlockPos pos, Block[] chunkExtBlocks, int extIndex3d)
        {
            Life.Bends(api.World.BlockAccessor, pos, sourceMesh);
        }
    }

    /// <summary>A seed or a spore. It is sown on the ground, and farmland is not needed.</summary>
    public class ItemAetherSeed : Item
    {
        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        {
            var kind = PlantKind.Of(Variant["species"]); var world = byEntity.World; var player = (byEntity as EntityPlayer)?.Player;
            if (blockSel == null || kind == null || player == null) { base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling); return; }
            // Something like grass stands on the ground there: then the ground below it is meant
            var pos = blockSel.Position.Copy(); if (world.BlockAccessor.GetBlock(pos).Replaceable < 6000) pos.Add(blockSel.Face);
            handling = EnumHandHandling.PreventDefault;
            if (!world.Claims.TryAccess(player, pos, EnumBlockAccessFlags.BuildOrBreak)) { slot.MarkDirty(); return; }
            string not = PlantLife.Sow(world, pos, kind);
            if (not != null) { (api as ICoreClientAPI)?.TriggerIngameError(this, "aetherkin-sow", Lang.Get("aetherkin:sow-" + not)); return; }
            world.PlaySoundAt(new AssetLocation("game:sounds/block/plant"), pos, 0.4, player);
            if (player.WorldData.CurrentGameMode != EnumGameMode.Creative) { slot.TakeOut(1); slot.MarkDirty(); }
        }

        public override WorldInteraction[] GetHeldInteractionHelp(ItemSlot inSlot) =>
            base.GetHeldInteractionHelp(inSlot).Append(new WorldInteraction { ActionLangCode = "heldhelp-plant", MouseButton = EnumMouseButton.Right }).ToArray();
    }
}
