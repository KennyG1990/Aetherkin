using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Aetherkin.Motion
{
    /// <summary>
    /// A garden without a server: flat land or a sea bed, the real blocks and rules of the plants, and a year that goes by as fast as it
    /// can. Every plant is looked at as often as the game does it.
    /// </summary>
    public sealed class Garden
    {
        public const int Ground = 100; // the first block over the land
        const double Look = 0.21333;   // days between two looks at a block
        readonly Dictionary<(int, int, int), Block> stands = new(); readonly Dictionary<string, Block> named = new(); readonly List<Block> byId = new();
        readonly Block air, soil, field, lake, fresh, stone; readonly Random rand; readonly IBlockAccessor blocks;
        public readonly IWorldAccessor World; public readonly PlantKind Kind;

        public double Year, Warmth = 15, Rain = 0.5, Falls = 0.5; public int Sun = 22, Deep = 12, Seed = 7; public Vec3d Wind = new(); public System.Func<int, int, int> Roof; public System.Func<int, int, bool> Field; public bool Salt = true, Spreads = true;
        public string Fault { get; private set; }
        /// <summary>A creature that is about, or nothing. And the hours that went by.</summary>
        public Entity Visitor; public double Hours;

        public Garden(PlantKind kind, int dice)
        {
            Kind = kind; rand = new Random(dice);
            Block Add(Block b, string domain, string path) { b.Code = new AssetLocation(domain, path); b.BlockId = byId.Count; b.CollisionBoxes = null; byId.Add(b); named[domain + ":" + path] = b; return b; }
            air = Add(new Block { Replaceable = 9999 }, "game", "air"); soil = kind.Sea ? Add(new Block { Fertility = 10, Replaceable = 600 }, "game", "sandwavy-granite") /* the bed of the sea, as the world makes it */ : Add(new Block { Fertility = 150, Replaceable = 400 }, "game", "soil-medium-normal"); field = Add(new BlockFarmland { Fertility = 150, Replaceable = 400 }, "game", "farmland-dry-medium"); stone = Add(new Block { Replaceable = 100 }, "game", "rock-granite");
            lake = Add(new Block { Replaceable = 9000, LiquidCode = "saltwater", LiquidLevel = 7 }, "game", "saltwater-still-7"); fresh = Add(new Block { Replaceable = 9000, LiquidCode = "water", LiquidLevel = 7 }, "game", "water-still-7");
            soil.CollisionBoxes = field.CollisionBoxes = stone.CollisionBoxes = new[] { new Cuboidf(0, 0, 0, 1, 1, 1) };
            foreach (var stage in Enum.GetValues<PlantStage>()) foreach (bool tall in new[] { false, true }) foreach (bool stem in new[] { false, true })
            {
                string code = kind.BlockCode(stage, tall, stem); if (named.ContainsKey("aetherkin:" + code) || stem && !tall || tall && stage is PlantStage.Sprout or PlantStage.Young or PlantStage.Wilted) continue;
                Block b = Add(kind.Sea ? new BlockAetherKelp() : new BlockAetherPlant(), "aetherkin", code); b.Replaceable = 3000; b.Drops = Array.Empty<BlockDropItemStack>();
                b.GetType().GetProperty("Life").SetValue(b, PlantLife.Read(b));
            }
            blocks = Flights.Answers.To<IBlockAccessor>((m, a) => m switch
            {
                "GetBlock" when a[0] is BlockPos p => a.Length > 1 && a[1] is BlockLayersAccess.Fluid ? Fluid(p) : a.Length > 1 ? Solid(p.X, p.Y, p.Z) : Solid(p.X, p.Y, p.Z) is { Id: not 0 } s ? s : Fluid(p),
                "SetBlock" or "ExchangeBlock" => Put((int)a[0], (BlockPos)a[1]),
                "GetRainMapHeightAt" => Highest((BlockPos)a[0]),
                "GetLightLevel" => Sun, "GetWindSpeedAt" => Wind,
                "IsValidPos" => true,
                "GetClimateAt" => new ClimateCondition { Temperature = (float)Warmth, WorldgenRainfall = (float)Rain, Rainfall = (float)Falls },
                "WalkBlocks" => Walk((BlockPos)a[0], (BlockPos)a[1], (Action<Block, int, int, int>)a[2]),
                _ => null
            });
            var calendar = Flights.Answers.To<IGameCalendar>((m, a) => m switch { "GetSeasonRel" => (float)Year, "get_DaysPerMonth" => 9, "get_CalendarSpeedMul" => 0.5f, "get_HoursPerDay" => 24f, "get_TotalHours" => Hours, _ => null });
            var claims = Flights.Answers.To<ILandClaimAPI>((m, _) => m == "TryAccess" ? true : null);
            World = Flights.Answers.To<IWorldAccessor>((m, a) => m switch
            {
                "get_BlockAccessor" => blocks, "get_Calendar" => calendar, "get_Rand" => rand, "get_Api" => null, "get_Seed" => Seed, "get_SeaLevel" => 40 /* the reed only comes up by itself 40 blocks over the sea */, "get_Side" => EnumAppSide.Server, "get_Config" => Config(),
                "get_Claims" => claims, "GetNearestEntity" => Visitor is { } v && a[0] is Vec3d near && Math.Abs(v.Pos.X - near.X) <= (float)a[1] && Math.Abs(v.Pos.Z - near.Z) <= (float)a[1] && Math.Abs(v.Pos.Y - near.Y) <= (float)a[2] && ((ActionConsumable<Entity>)a[3])(v) ? v : null,
                "GetBlock" when a[0] is AssetLocation at => named.GetValueOrDefault(at.ToString()), "GetBlock" when a[0] is int id => byId[id],
                _ => null
            });
        }

        /// <summary>A block asks the game for its dust when it breaks.</summary>
        void Hand(Block b) => typeof(CollectibleObject).GetField("api", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(b, Flights.Answers.To<ICoreAPI>((m, _) => m switch { "get_World" => World, "get_Side" => EnumAppSide.Server, _ => null }));

        ITreeAttribute Config() { var c = new TreeAttribute(); c.SetBool("aetherkinPlantsSpread", Spreads); return c; }
        Block Solid(int x, int y, int z) => y < Ground ? Field?.Invoke(x, z) == true ? field : soil : Roof?.Invoke(x, z) == y ? stone : stands.GetValueOrDefault((x, y, z), air);
        Block Fluid(BlockPos p) => Kind.Sea && p.Y >= Ground && p.Y < Ground + Deep ? Salt ? lake : fresh : air;
        object Put(int id, BlockPos p) { if (id == 0) stands.Remove((p.X, p.Y, p.Z)); else stands[(p.X, p.Y, p.Z)] = byId[id]; return null; }
        object Highest(BlockPos p) { for (int y = Ground + 40; y >= Ground; y--) if (Solid(p.X, y, p.Z).Id != 0) return y; return Ground - 1; }
        object Walk(BlockPos from, BlockPos to, Action<Block, int, int, int> each)
        {
            for (int y = Math.Max(from.Y, Ground); y <= to.Y; y++) for (int x = from.X; x <= to.X; x++) for (int z = from.Z; z <= to.Z; z++) each(Solid(x, y, z), x, y, z);
            return null;
        }

        public void Set(int x, int z, PlantStage stage, bool tall = false) => Put(named["aetherkin:" + Kind.BlockCode(stage, tall)].Id, new BlockPos(x, Ground, z, 0));
        public PlantLife At(int x, int y, int z) => (stands.GetValueOrDefault((x, Ground + y, z)) as IAetherPlant)?.Life;
        public int High(int x, int z) { int h = 0; while (At(x, h, z) != null) h++; return h; }
        public PlantLife Top(int x, int z) => High(x, z) is > 0 and var h ? At(x, h - 1, z) : null;
        public int Plants => stands.Count(s => s.Value is IAetherPlant { Life.Stem: false });
        public IEnumerable<(int X, int Z)> Places => stands.Where(s => s.Key.Item2 == Ground && s.Value is IAetherPlant).Select(s => (s.Key.Item1, s.Key.Item3));

        /// <summary>Lets time go by. After each look nothing may hang in the air.</summary>
        public void Days(double days, Action each = null)
        {
            for (double d = 0; d < days; d += Look)
            {
                Year = (Year + Look / 108) % 1; Hours += Look * 24;
                foreach (var (at, block) in stands.ToArray())
                {
                    if (block is not IAetherPlant || !ReferenceEquals(stands.GetValueOrDefault(at), block)) continue;
                    var pos = new BlockPos(at.Item1, at.Item2, at.Item3, 0);
                    // Where water is in a block, the game looks at the water only. The kelp has its looks from the mod
                    if (Fluid(pos).Id != 0) AetherTide.Look(World, pos, rand);
                    else if (block.ShouldReceiveServerGameTicks(World, pos, rand, out object extra)) block.OnServerGameTick(World, pos, extra);
                }
                foreach (var ((x, y, z), block) in stands)
                    if (y > Ground && (stands.GetValueOrDefault((x, y - 1, z)) as IAetherPlant)?.Life.Stem != true) Fault ??= $"a piece at height {y - Ground} stands on nothing";
                    else if (block is IAetherPlant { Life.Stem: true } && !stands.ContainsKey((x, y + 1, z))) Fault ??= $"a stem at height {y - Ground} has no crown";
                each?.Invoke();
            }
        }

        /// <summary>Somebody cuts a piece, by hand or with a knife.</summary>
        public void Cut(int x, int y, int z, IPlayer player)
        {
            var pos = new BlockPos(x, Ground + y, z, 0); var block = stands[(x, Ground + y, z)]; Hand(block); block.OnBlockBroken(World, pos, player);
        }

        /// <summary>Somebody right-clicks a piece. Returns whether anything happened.</summary>
        public bool Touch(int x, int z, IPlayer player)
        {
            var block = stands[(x, Ground, z)]; Hand(block); return block.OnBlockInteractStart(World, player, new BlockSelection { Position = new BlockPos(x, Ground, z, 0) });
        }

        /// <summary>A piece goes without anybody who cut it, as in an explosion.</summary>
        public void Lose(int x, int y, int z) => stands.Remove((x, Ground + y, z));

        /// <summary>The nearest place to the middle whose plant is male or female.</summary>
        public (int X, int Z) Spot(bool male, int from = 0)
        {
            for (int r = from; ; r++) for (int z = -3; z <= 3; z++) if (Kind.IsMale(Seed, r, z) == male) return (r, z);
        }
    }

    public static class Plants
    {
        static readonly List<string> failures = new();
        static void Expect(bool good, string what) { if (!good) failures.Add(what); }

        static Garden New(PlantKind k, int dice) => new(k, dice) { Warmth = (Math.Max(k.Coldest, 0) + Math.Min(k.Warmest, 30)) / 2, Rain = (k.Driest + k.Wettest) / 2, Sun = Math.Min(22, k.Brightest) };

        public static int Run(string root, string game)
        {
            Console.WriteLine("Plants, each kind by itself on flat land.");
            foreach (var k in PlantKind.All)
            {
                // From a seed to a grown plant, and never in the wrong place
                var took = new List<double>();
                for (int i = 0; i < 40; i++)
                {
                    var g = New(k, i); g.Year = k.Wakes + 0.01; g.Set(0, 0, PlantStage.Sprout); double day = 0, grown = -1;
                    while (day < 54 && grown < 0) { g.Days(0.2); day += 0.21333; if (g.Top(0, 0) is not { Stage: PlantStage.Sprout or PlantStage.Young }) grown = day; }
                    took.Add(grown < 0 ? 99 : grown);
                }
                took.Sort(); int late = took.Count(t => t > 27);
                Console.WriteLine($"  {k.Code,-16} grown after {took[4]:0} to {took[35]:0} days, in the middle {took[20]:0}; {late} of 40 need longer than a season");
                Expect(took[20] is > 8 and < 24 && late <= 10, $"{k.Code}: takes {took[20]:0} days in the middle to grow, and {late} of 40 longer than a season");
                foreach (var (what, spoil) in new (string, Action<Garden>)[] { ("cold", g => g.Warmth = k.Coldest - 1), ("hot", g => g.Warmth = k.Warmest + 1), ("dry", g => g.Rain = k.Driest - 0.05), ("wet", g => g.Rain = k.Wettest + 0.05), ("dark", g => g.Sun = k.Darkest - 1), ("bright", g => g.Sun = k.Brightest + 1), ("fresh water", g => g.Salt = false) })
                {
                    if (what == "fresh water" ? !k.Sea : what is not ("cold" or "hot") && (k.Sea || what == "dry" && k.Driest <= 0 || what == "wet" && k.Wettest >= 1 || what == "dark" && k.Darkest <= 0 || what == "bright" && k.Brightest >= 22)) continue;
                    var g = New(k, 3); spoil(g); g.Year = k.Wakes + 0.01; g.Set(0, 0, PlantStage.Sprout); g.Days(60); Expect(g.At(0, 0, 0)?.Stage == PlantStage.Sprout, $"{k.Code}: grows although it is too {what}");
                }

                // Male and female
                int Of(int far, double wind = 0) => Enumerable.Range(0, 6).Count(i => SetsSeed(k, i, far, wind));
                int alone = Of(0), close = Of(3), with = k.Blown == 0 ? 0 : Of(k.Pollen + 3, 1), against = k.Blown == 0 ? 0 : Of(k.Pollen + 3, -1), beyond = Of(k.Pollen + k.Blown + 3, k.Blown > 0 ? 1 : 0);
                Console.WriteLine($"  {"",-16} with seeds, of 6 female ones: alone {alone}, a male one 3 blocks away {close}" + (k.Blown > 0 ? $", {k.Pollen + 3} blocks away with the wind {with} and against it {against}" : ""));
                Expect(alone == 0, $"{k.Code}: {alone} of 6 female plants set seed alone"); Expect(close >= 5, $"{k.Code}: only {close} of 6 female plants beside a male one set seed");
                Expect(beyond == 0, $"{k.Code}: {beyond} of 6 female plants set seed {k.Pollen + k.Blown + 3} blocks from a male one");
                if (k.Blown > 0) Expect(with >= 5 && against == 0, $"{k.Code}: with the wind {with} of 6 set seed, against it {against}");
                if (k.NeedsRain) { var g = New(k, 2); g.Falls = 0; g.Year = k.BloomsFrom; var she = g.Spot(false); var he = g.Spot(true, she.X + 1); g.Set(she.X, she.Z, PlantStage.Female); g.Set(he.X, he.Z, PlantStage.Male); bool seeds = false; g.Days(20, () => seeds |= g.Top(she.X, she.Z)?.Stage == PlantStage.Seeds); Expect(!seeds, $"{k.Code}: sets seed without rain"); }

                // A creature that carries pollen is about, or another one, or it is too far away, or the plants are
                {
                    int apart = PlantKind.Visits - 1; string who = k.Carriers.FirstOrDefault() ?? "lumenmoth"; int By(int far, string creature, double off, double up = 20) => Enumerable.Range(0, 6).Count(i => SetsSeed(k, i, far, 0, creature, off, up));
                    int near = By(apart, who, 10), nobody = By(apart, null, 0), other = By(apart, "mossback", 5), away = By(apart, who, PlantKind.Visits + 4), high = By(apart, who, 5, PlantKind.VisitsUp + 4), farther = By(PlantKind.Visits + 2, who, 5);
                    if (k.Carriers.Length > 0) Console.WriteLine($"  {"",-16} with a {who} about and the male one {apart} blocks away {near} of 6; without it {nobody}, with a mossback {other}, with it too far off {away}, too high {high}, plants too far apart {farther}");
                    Expect(k.Carriers.Length > 0 ? near >= 5 : near == 0, $"{k.Code}: with a {who} about {near} of 6 set seed {apart} blocks from a male one"); Expect(nobody + other + away + high + farther == 0, $"{k.Code}: pollen comes from too far away without a creature that carries it ({nobody}, {other}, {away}, {high}, {farther})");
                }
                ByHand(k);

                // A whole year: outside, and under a roof
                foreach (bool roof in new[] { false, true })
                {
                    if (roof && k.Sea) continue;
                    var g = New(k, 5); g.Spreads = false; if (roof) g.Roof = (_, _) => Garden.Ground + 8; g.Year = k.BloomsTo; for (int i = 0; i < 6; i++) g.Set(i * 12, 0, PlantStage.Grown);
                    g.Days((1 + k.Wakes - k.BloomsTo) * 108 - 1); int wilted = Enumerable.Range(0, 6).Count(i => g.Top(i * 12, 0)?.Stage == PlantStage.Wilted);
                    Expect(wilted == (k.Wilts && !roof ? 6 : 0), $"{k.Code}: {wilted} of 6 are wilted at the end of winter{(roof ? " under a roof" : "")}");
                    g.Days(50); int back = Enumerable.Range(0, 6).Count(i => g.Top(i * 12, 0) is { } t && t.Stage != PlantStage.Wilted); Expect(back == 6, $"{k.Code}: only {back} of 6 come back in spring{(roof ? " under a roof" : "")}");
                }

                // Large ones: their size, with room and without it
                if (k.Large > 0)
                {
                    string sizes = "";
                    foreach (var (what, set) in new (string, Action<Garden>)[] { ("in the open", _ => { }), ("under a roof 3 blocks up", g => g.Roof = (_, _) => Garden.Ground + 3), ("beside a wall", g => g.Roof = (x, _) => x % 12 == 1 ? Garden.Ground : -1), ("in water 4 blocks deep", g => g.Deep = 4) })
                    {
                        if (what.Contains("water") != k.Sea && what != "in the open" || what.StartsWith("beside") && !k.Wide || what.StartsWith("under") && k.Highest < 3) continue; // where it says nothing
                        var g = New(k, 8); g.Spreads = false; g.Field = (_, _) => !k.Sea; set(g); g.Year = k.Wakes; for (int i = 0; i < 8; i++) g.Set(i * 12, 0, PlantStage.Wilted);
                        g.Days(70); var high = Enumerable.Range(0, 8).Select(i => g.High(i * 12, 0)).ToArray(); sizes += $"; {what} {high.Min()} to {high.Max()}"; Expect(g.Fault == null, $"{k.Code}, {what}: {g.Fault}");
                        if (what == "in the open") Expect(high.Min() >= k.Lowest && high.Max() <= k.Highest && Enumerable.Range(0, 8).All(i => g.Top(i * 12, 0).Tall), $"{k.Code}: large ones are {high.Min()} to {high.Max()} blocks high");
                        else if (what.StartsWith("under")) Expect(high.Max() <= 3, $"{k.Code}: grows through a roof");
                        else if (what.StartsWith("beside")) Expect(Enumerable.Range(0, 8).All(i => !g.Top(i * 12, 0).Tall), $"{k.Code}: a wide blossom grows into the wall");
                        else Expect(high.Max() <= 3, $"{k.Code}: reaches the surface");
                    }
                    Console.WriteLine($"  {"",-16} blocks high from the second year{sizes}");
                }

                // In a greenhouse on farmland they keep their leaves, so they have no root to come back from. They get large in spring all the same
                if (k.Large > 0 && !k.Sea)
                {
                    var g = New(k, 8); g.Spreads = false; g.Field = (_, _) => true; g.Roof = (_, _) => Garden.Ground + 9; g.Year = k.Rests; for (int i = 0; i < 8; i++) g.Set(i * 12, 0, PlantStage.Grown);
                    g.Days((1 + k.Wakes - k.Rests) * 108 + 30); int large = Enumerable.Range(0, 8).Count(i => g.Top(i * 12, 0) is { Tall: true }); Expect(large >= 7 && g.Fault == null, $"{k.Code}: in a greenhouse {large} of 8 get large; {g.Fault}");
                }

                // The same in a cold spring: those outside come back large from their root then too
                if (k.Large > 0 && !k.Sea)
                {
                    var g = New(k, 9); g.Spreads = false; g.Field = (_, _) => true; g.Roof = (_, _) => Garden.Ground + 9; g.Warmth = k.Coldest - 1; g.Year = k.Rests; for (int i = 0; i < 8; i++) g.Set(i * 12, 0, PlantStage.Grown);
                    g.Days((1 + k.Wakes - k.Rests) * 108 + 10); int large = Enumerable.Range(0, 8).Count(i => g.Top(i * 12, 0) is { Tall: true }); Expect(large >= 7, $"{k.Code}: in a greenhouse and a cold spring {large} of 8 get large");
                }

                // An explosion takes the head
                if (k.Highest > 1)
                {
                    var g = New(k, 8); g.Spreads = false; g.Field = (_, _) => !k.Sea; g.Year = k.Wakes; g.Set(0, 0, PlantStage.Wilted); g.Days(50); int high = g.High(0, 0); g.Lose(0, high - 1, 0); g.Days(12);
                    Expect(g.High(0, 0) >= high - 1 && !g.Top(0, 0).Stem, $"{k.Code}: without its head it stays a bare stem of {g.High(0, 0)} pieces");
                }

                // Every corner of a large one on farmland moves like the height it has, and the lowest ones stand still
                if (k.Large > 0 && !k.Sea)
                {
                    var g = New(k, 8); g.Spreads = false; g.Field = (_, _) => true; g.Year = k.Wakes; g.Set(0, 0, PlantStage.Wilted); g.Days(40); var ys = new[] { 0f, 0.3f, 0.75f, 1f }; int high = g.High(0, 0);
                    for (int y = 0; y < high; y++)
                    {
                        var pos = new BlockPos(0, Garden.Ground + y, 0, 0); var mesh = new MeshData(4, 6) { Flags = new[] { 5 << 25, 5 << 25, 5 << 25, 5 << 25 }, VerticesCount = 4, xyz = ys.SelectMany(v => new[] { 0.1f, v, 0.9f }).ToArray() };
                        g.At(0, y, 0).Bends(g.World.BlockAccessor, pos, mesh); double deep = g.At(0, y, 0).Sinks(g.World.BlockAccessor, pos); Expect(Math.Abs(deep + 0.0625) < 1e-6, $"{k.Code}: piece {y} stands {deep:0.000} lower on farmland");
                        for (int c = 0; c < 4; c++)
                        {
                            int mode = mesh.Flags[c] >> 25 & 15, data = mesh.Flags[c] >> 29 & 7; double real = y + ys[c] + deep, moves = data + (real + 1) % 1;
                            Expect(y + ys[c] == 0 ? mode == 0 && data == 0 : mode == (int)EnumWindBitMode.TallBend && Math.Abs(moves - real) < 1e-5, $"{k.Code}: a corner {real:0.00} blocks high moves like one at {moves:0.00} (number {mode})");
                        }
                    }
                }

                // Cut at the bottom, cut in the middle, and the ground taken away
                {
                    var me = Flights.Player(new Flights.Holder(0, Garden.Ground, 0, null)); var g = New(k, 4); g.Spreads = false; g.Year = k.Wakes + 0.12; g.Set(0, 0, PlantStage.Grown); g.Cut(0, 0, 0, me); Expect(g.High(0, 0) == 1 && g.At(0, 0, 0).Stage == PlantStage.Young, $"{k.Code}: no root stays when it is cut");
                    g.Cut(0, 0, 0, me); Expect(g.High(0, 0) == 0, $"{k.Code}: the root cannot be pulled out");
                    if (k.Highest > 1)
                    {
                        g.Field = (_, _) => !k.Sea; g.Year = k.Wakes; g.Set(0, 0, PlantStage.Wilted); g.Days(50); int high = g.High(0, 0); g.Cut(0, 2, 0, me); Expect(g.High(0, 0) == 2 && !g.Top(0, 0).Stem, $"{k.Code}: cut at the third block, {g.High(0, 0)} pieces are left");
                        g.Days(12); Expect(g.High(0, 0) > 2, $"{k.Code}: does not grow again after it was cut higher up"); g.Cut(0, 0, 0, me); Expect(g.High(0, 0) == 1, $"{k.Code}: cut at the bottom, {g.High(0, 0)} pieces are left");
                        g.Set(0, 0, PlantStage.Wilted); g.Year = k.Wakes; g.Days(60); g.Cut(0, 0, 0, null); Expect(g.High(0, 0) == 0, $"{k.Code}: without ground {g.High(0, 0)} pieces are left hanging");
                    }
                }

                // A stand on its own ground over five years, and beside it farmland, and the setting off
                foreach (string how in new[] { "wild", "off", "farmland" })
                {
                    var g = New(k, 6); g.Spreads = how != "off"; int cx = 0, cz = 0, most = 0;
                    for (int x = 0; x < 600; x += 5) for (int z = 0; z < 600; z += 5) { int n = 0; for (int i = -6; i <= 6; i += 2) for (int j = -6; j <= 6; j += 2) if (k.OwnGround(g.Seed, x + i, z + j)) n++; if (n > most) (most, cx, cz) = (n, x, z); }
                    var dice = new Random(3); for (int i = 0; i < 200 && g.Plants < 14; i++) { int x = cx + dice.Next(-6, 7), z = cz + dice.Next(-6, 7); if (k.OwnGround(g.Seed, x, z)) g.Set(x, z, PlantStage.Grown); }
                    if (how == "farmland") g.Field = (x, z) => !g.Places.Contains((x, z)); var first = g.Places.ToHashSet(); int start = first.Count; g.Year = 0.3; string counts = start.ToString();
                    for (int y = 0; y < (how == "wild" ? 5 : 1); y++) { g.Days(108); counts += $", {g.Plants}"; }
                    int strange = g.Places.Count(p => !k.OwnGround(g.Seed, p.X, p.Z) && !first.Contains(p)), added = g.Places.Count(p => !first.Contains(p));
                    if (how == "wild") { Console.WriteLine($"  {"",-16} a stand, year by year: {counts}"); Expect(g.Plants >= start / 3 && g.Plants <= start * 5, $"{k.Code}: a stand of {start} has {g.Plants} plants after five years"); Expect(added > 0, $"{k.Code}: nothing comes up by itself"); }
                    else Expect(added == 0, $"{k.Code}: {added} plants come up {(how == "off" ? "although spreading is off" : "on farmland")}");
                    Expect(strange == 0, $"{k.Code}: {strange} plants come up off their own ground"); Expect(g.Fault == null, $"{k.Code}, {how}: {g.Fault}");
                }
            }
            Flows(root, game);
            Console.WriteLine(failures.Count == 0 ? $"\nPASS: {PlantKind.All.Length} plants" : $"\nFAIL: {failures.Count}\n  " + string.Join("\n  ", failures));
            return failures.Count == 0 ? 0 : 1;
        }

        /// <summary>
        /// The kelp in moving water. The lines for the graphics card go into the game's own text and change nothing else in it. They stay out
        /// when they do not fit. Each corner of a stem knows its height over the root, so the pieces hold together.
        /// </summary>
        static void Flows(string root, string game)
        {
            string text = File.ReadAllText(Path.Combine(game, "assets", "game", "shaderincludes", "vertexwarp.vsh")), with = AetherFlow.Into(text); const string east = "worldPos.x += bend + strength *", first = "uniform float windSpeed;";
            int Times(string t, string part) => (t.Length - t.Replace(part, "").Length) / part.Length;
            Expect(with != null, "the lines for moving water do not fit into the game's shader"); if (with == null) return;
            int at = Enumerable.Range(0, text.Length).First(i => text[i] != with[i]), more = with.Length - text.Length; Expect(with.Remove(at, more) == text, "the lines for moving water change something else in the game's shader");
            Expect(AetherFlow.Into(with) == null, "the lines go in twice"); Expect(AetherFlow.Into(text.Replace("int windData", "int otherData")) == null, "the lines go into a shader that they do not fit in");
            Expect(AetherFlow.Into(text.Replace("case 11:", "case 14: break;\n case 11:")) == null, "the lines take a number that somebody else has");
            Expect(Times(with, east) == Times(text, east) && Times(with, first) == Times(text, first), "WeatherWerks no longer finds the lines that it turns with the wind");
            foreach (string block in new[] { "aetherkelp", "aetherseaplant", "aetherseatall" }) Expect(!File.ReadAllText(Path.Combine(root, "assets", "aetherkin", "blocktypes", block + ".json")).Contains("vertexFlags"), $"{block} has a wind mode of its own, the game mixes it into every corner");

            var k = PlantKind.All.Single(k => k.Sea); var ready = typeof(AetherFlow).GetProperty("Ready"); var ys = new[] { 0f, 0.5f, 0.96875f, 1f };
            foreach (bool flows in new[] { true, false })
            {
                ready.SetValue(null, flows); var g = New(k, 8); g.Spreads = false; g.Year = k.Wakes; g.Deep = 14; for (int i = 0; i < 8; i++) g.Set(i * 12, 0, PlantStage.Wilted);
                g.Days(70); int most = 0;
                for (int i = 0; i < 8; i++) for (int y = 0; y < g.High(i * 12, 0); y++)
                {
                    // What was in the corners before must not shine through
                    var mesh = new MeshData(4, 6) { Flags = new[] { -1, 0, 11 << 25, 15 << 25 | 7 << 29 }, VerticesCount = 4, xyz = ys.SelectMany(v => new[] { 0.1f, v, 0.9f }).ToArray() }; int keep = mesh.Flags[0] & 0x1FFFFFF;
                    g.At(i * 12, y, 0).Bends(g.World.BlockAccessor, new BlockPos(i * 12, Garden.Ground + y, 0, 0), mesh); most = Math.Max(most, y + 1); Expect((mesh.Flags[0] & 0x1FFFFFF) == keep, "the glow of a corner changes with its movement");
                    for (int c = 0; c < 4; c++)
                    {
                        int mode = mesh.Flags[c] >> 25 & 15, data = mesh.Flags[c] >> 29 & 7; double up = ys[c] % 1 + data + (mode == AetherFlow.High ? 8 : 0);
                        if (flows) Expect(mode is AetherFlow.Low or AetherFlow.High && Math.Abs(up - y - ys[c]) < 1e-5, $"a corner {y + ys[c]} blocks over the root of the kelp moves like one at {up} (number {mode})");
                        else Expect(mode == (int)EnumWindBitMode.WaterPlant && data == Math.Min(7, c == 0 ? y : y + 1), $"without the lines a corner {y + ys[c]} blocks high has the number {mode} and the height {data}");
                    }
                }
                Expect(most > 8, $"the highest kelp of this check has only {most} blocks, so nothing here is over eight"); Console.WriteLine($"  kelp of up to {most} blocks {(flows ? "flows with the water" : "sways like the game's seaweed")}");
            }
            ready.SetValue(null, false);
        }

        /// <summary>Somebody carries pollen from a male plant to a female one with an empty hand.</summary>
        static void ByHand(PlantKind k)
        {
            var body = new Flights.Holder(0, Garden.Ground, 0, null); var hand = body.RightHandItemSlot; var me = Flights.Player(body); double middle = (k.BloomsFrom + k.BloomsTo) / 2;
            var g = New(k, 2); g.Year = middle; g.Set(0, 0, PlantStage.Male); void She(bool tall = false) => g.Set(40, 0, PlantStage.Female, tall); PlantStage Now() => g.At(40, 0, 0).Stage; She();
            Expect(!g.Touch(40, 0, me) && Now() == PlantStage.Female, $"{k.Code}: clean hands give pollen");
            hand.Itemstack = new ItemStack(new Item { Code = new AssetLocation("game", "stick"), ItemId = 1 }); Expect(!g.Touch(0, 0, me), $"{k.Code}: a full hand takes pollen"); hand.Itemstack = null;
            Expect(g.Touch(0, 0, me) && g.At(0, 0, 0).Stage == PlantStage.Male, $"{k.Code}: an empty hand takes no pollen");
            var other = PlantKind.All.First(o => o != k); var h = New(other, 2); h.Year = (other.BloomsFrom + other.BloomsTo) / 2; h.Set(0, 0, PlantStage.Female); Expect(!h.Touch(0, 0, me), $"{k.Code}: its pollen serves a {other.Code}");
            if (k.NeedsRain) { g.Falls = 0; Expect(!g.Touch(40, 0, me) && Now() == PlantStage.Female, $"{k.Code}: takes pollen when it is dry"); g.Falls = 0.5; }
            Expect(g.Touch(40, 0, me) && Now() == PlantStage.Seeds, $"{k.Code}: gets no seeds by hand");
            if (k.Large > 0) { She(true); Expect(g.Touch(40, 0, me) && g.At(40, 0, 0) is { Stage: PlantStage.Seeds, Tall: true }, $"{k.Code}: a large one gets no seeds by hand"); }
            She(); g.Year = k.BloomsTo + 0.001; Expect(!g.Touch(40, 0, me), $"{k.Code}: takes pollen after its time"); g.Year = middle;
            g.Hours += 5.9; Expect(g.Touch(40, 0, me), $"{k.Code}: the pollen is gone before six hours"); She(); g.Hours += 0.2; Expect(!g.Touch(40, 0, me) && Now() == PlantStage.Female, $"{k.Code}: the pollen is still good after six hours");
        }

        /// <summary>One female plant and one male one exactly so many blocks from it, or none at 0. With a wind of 1 it stands where the wind comes from.</summary>
        static bool SetsSeed(PlantKind k, int dice, int far, double wind, string creature = null, double off = 0, double up = 0)
        {
            var g = New(k, dice); g.Spreads = false; g.Wind = new Vec3d(wind, 0, 0); g.Year = k.BloomsFrom - 0.01; int x = 0; while (k.IsMale(g.Seed, x, dice) || far > 0 && !k.IsMale(g.Seed, x - far, dice)) x++;
            g.Set(x, dice, PlantStage.Grown); if (far > 0) g.Set(x - far, dice, PlantStage.Grown);
            if (creature != null) { g.Visitor = new EntityAgent { Code = new AssetLocation("aetherkin", creature), State = EnumEntityState.Active }; g.Visitor.Pos.SetPos(x + off, Garden.Ground + up, dice); }
            bool seeds = false; g.Days((k.Rests - k.BloomsFrom) * 108, () => seeds |= g.Top(x, dice)?.Stage == PlantStage.Seeds); return seeds;
        }
    }
}
