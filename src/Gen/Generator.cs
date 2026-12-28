namespace Randomizer.Gen;

/// <summary>A generation that could not place every item: the generator tries again with the next numbers.</summary>
internal sealed class FillException : Exception
{
    public FillException(string message) : base(message) { }
}

/// <summary>A seed made by the generator: its world with every item placed, checked by the solver.</summary>
internal sealed class GeneratedSeed
{
    public Settings Settings;
    public int[] Code;
    public World World;
    public Solver.Report Report;
    /// <summary>How many tries it took (the first ones failed to place everything).</summary>
    public int Attempts;
    /// <summary>The texts of the hints, by the game's message number (Hints).</summary>
    public Dictionary<int, string> Hints = new();
    /// <summary>The seed's identity: the code and the settings, as the saves and the seed list know it.</summary>
    public string Hash => $"TF{SeedCode.ToNumber(Code):X9}-{Settings.Packed:X9}-{Generator.Version}";
}

/// <summary>
/// The seed generator (Archipelago's generation of A Link to the Past, MIT, for one world): the item pool, the
/// prizes, the dungeons' own items, then the progression items by assumed fill (each item goes where it can be
/// reached with every item still to place), then the rest; the solver then proves the seed.
/// </summary>
internal static class Generator
{
    /// <summary>Changes whenever a change of the generator changes the seeds a code makes.</summary>
    public const int Version = 2;

    private const int MaxAttempts = 50;

    public static GeneratedSeed Generate(Settings settings, int[] code)
    {
        if (code.Length != SeedCode.Length || code.Any(c => c is < 0 or > 31))
            throw new ArgumentException("a seed code is 7 values of 0-31", nameof(code));
        if (settings.NotMade.Any())
            throw new NotSupportedException("no seed is made with these values of " + string.Join(", ", settings.NotMade.Select(d => d.Label)));
        var root = new Rng(SeedCode.ToNumber(code) * 0x9E3779B97F4A7C15UL ^ settings.Packed ^ ((ulong)Version << 56));
        FillException last = null;
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var rng = root.Fork("attempt " + attempt);
            try
            {
                var world = Build(settings, rng);
                var report = Solver.Check(world);
                if (report.Problems.Count > 0)
                    throw new FillException(string.Join("; ", report.Problems));
                Rules.AddForgotten(world);
                if (settings.Inverted && Solver.Check(world).Problems is { Count: > 0 } problems)
                    throw new FillException(string.Join("; ", problems));
                return new GeneratedSeed
                {
                    Settings = settings.Copy(), Code = (int[])code.Clone(), World = world, Report = report, Attempts = attempt,
                    Hints = Gen.Hints.Make(world, rng.Fork("hints")),
                };
            }
            catch (FillException e)
            {
                last = e;
            }
        }
        throw new FillException($"no seed after {MaxAttempts} tries: {last?.Message}");
    }

    private static readonly (string Location, string Item)[] kEvents =
    {
        ("Agahnim 1", "Beat Agahnim 1"), ("Agahnim 2", "Beat Agahnim 2"), ("Dark Blacksmith Ruins", "Pick Up Purple Chest"),
        ("Frog", "Get Frog"), ("Missing Smith", "Return Smith"), ("Floodgate", "Open Floodgate"),
        ("Flute Activation Spot", "Activated Flute"), ("Capacity Upgrade Shop", "Capacity Upgrade Shop"),
    };

    private static readonly string[] kPrizes =
    {
        "Red Pendant", "Blue Pendant", "Green Pendant", "Crystal 1", "Crystal 2", "Crystal 3", "Crystal 4", "Crystal 7", "Crystal 5", "Crystal 6",
    };

    private static readonly string[] kMedallions = { "Bombos", "Ether", "Quake" };

    private static readonly string[] kJunk =
    {
        "Rupees (20)", "Bombs (3)", "Arrows (10)", "Rupees (5)", "Rupee (1)", "Bombs (10)", "Single Arrow", "Rupees (50)", "Rupees (100)",
        "Single Bomb", "Bee", "Bee Trap", "Rupees (300)", "Nothing",
    };

    private static World Build(Settings settings, Rng rng)
    {
        var (world, pool) = Prepare(settings, rng);
        FillProgressionAndRest(world, pool, rng);
        return world;
    }

    /// <summary>
    /// A world made up to its last fill: its doors, bosses and numbers, the items the game places itself, its prizes and
    /// its dungeons' own items placed; the pool still to place (its progression and the rest).
    /// </summary>
    private static (World World, List<string> Pool) Prepare(Settings settings, Rng rng)
    {
        // the doors' links (entrance shuffle; with the doors as in the game no number is drawn: the seeds stay the same)
        var world = new World(settings, settings["entrances"] != 0 ? rng.Fork("entrances") : null);
        // boss shuffle: which boss waits in which dungeon (before the rules: they ask each dungeon's boss)
        BossShuffle.Place(world, settings["boss"], rng.Fork("bosses"));

        // generate_early: the fairies' bottles (no fairy in the Hard and Expert pools); the medallions of Misery Mire
        // and Turtle Rock
        var bottleFills = new[] { "Bottle (Red Potion)", "Bottle (Green Potion)", "Bottle (Blue Potion)", "Bottle (Bee)",
                                  "Bottle (Good Bee)", "Bottle (Fairy)" }.Take(settings["pool"] >= 2 ? 5 : 6).ToArray();
        world.WaterfallBottle = rng.Pick(bottleFills);
        world.PyramidBottle = rng.Pick(bottleFills);
        world.TowerCrystals = settings["tower"] == 8 ? rng.Below(8) : settings["tower"];
        world.GanonCrystals = settings["ganon"] == 8 ? rng.Below(8) : settings["ganon"];
        world.MireMedallion = rng.Pick(kMedallions);
        world.TurtleMedallion = rng.Pick(kMedallions);

        // the items the game places itself: the Triforce on Ganon (nothing for the goals without him), the events,
        // the keys enemies and pots drop
        int goal = settings["goal"];
        world.LockItem("Ganon", goal is 3 or 4 ? "Nothing" : "Triforce");
        foreach (var (location, item) in kEvents)
            world.LockItem(location, item);
        foreach (var (location, item) in WorldData.KeyDrops)
            world.LockItem(location, item);

        var pool = settings.Pool.Build(rng.Fork("pool"), settings);
        if (goal == 3)
        {
            // pedestal: the Triforce in the Master Sword's place, a rupee less in the pool (get_pool_core)
            world.LockItem("Master Sword Pedestal", "Triforce");
            foreach (var rupee in new[] { "Rupees (5)", "Rupees (20)", "Rupees (50)", "Rupees (100)", "Rupees (300)" })
                if (pool.Remove(rupee))
                    break;
        }
        else if (goal == 4)
        {
            // triforce hunt: pieces in place of filler; Murahdahla gives the Triforce for the pieces asked
            int pieces = 0;
            foreach (var junk in new[] { "Rupees (20)", "Rupees (5)", "Rupee (1)", "Arrows (10)", "Bombs (3)", "Rupees (50)", "Rupees (100)" })
                while (pieces < TriforcePiecesTotal && pool.Remove(junk))
                {
                    pool.Add("Triforce Piece");
                    pieces++;
                }
            var murahdahla = world.AddLocation("Murahdahla", world.Region("Light World"));
            murahdahla.Fixed = true;
            murahdahla.Rule = s => s.Count("Triforce Piece") >= TriforcePiecesRequired;
            murahdahla.ItemRule = i => i.Name == "Triforce";
            world.LockItem("Murahdahla", "Triforce");
        }
        // Retro: the universal keys in the dungeons' keys' places; the shops' quiver and keys
        if (settings.UniversalKeys)
            pool.AddRange(settings.Pool.UniversalKeys);
        if (settings.RetroBow || settings.UniversalKeys)
            Shops.SetUp(world, rng.Fork("shops"));
        // the swords: Assured, Link starts with the first one; Vanilla, the four where the game has them (as
        // progressive swords: the first one found is the fighter's, and so on)
        int swords = settings["weapons"];
        if (swords == 1)
        {
            pool.Remove("Progressive Sword");
            pool.Add("Rupees (20)");
            world.StartItems.Add(ItemInfo.Get("Progressive Sword"));
        }
        else if (swords == 2)
            foreach (var place in kVanillaSwords.Where(p => !world.Location(p).Locked))   // the pedestal's Triforce stays
            {
                pool.Remove("Progressive Sword");
                world.LockItem(place, "Progressive Sword");
            }
        if (settings.Standard && !world.Location("Link's Uncle").Locked && swords != 1)
        {
            // the uncle gives a weapon for the escape (generate_itempool)
            var weapons = new List<string>();
            foreach (var item in pool)
                if ((item == "Progressive Sword" || item == "Progressive Bow") && !weapons.Contains(item))
                    weapons.Add(item);
                else if (item is "Hammer" or "Fire Rod" or "Cane of Somaria" or "Cane of Byrna" or "Bombs (10)" && !weapons.Contains(item))
                    weapons.Add(item);
            var weapon = rng.Pick(weapons);
            world.LockItem("Link's Uncle", weapon);
            pool.Remove(weapon);
        }
        // Retro: five small caves made take-any caves (the old man's sword, the caves of choice)
        if (settings.TakeAnys)
            TakeAnys.SetUp(world, pool, rng.Fork("take any"));
        // the prizes of the enemies, trees, crab, fish (shuffle prizes)
        if (settings.ShufflePrizes)
            world.Prizes = PrizeShuffle.Make(rng.Fork("prizes"));
        // the enemies' health and damage (Enemizer)
        world.Enemies = EnemyStats.Make(settings, rng.Fork("enemy stats"));
        // what the pots hide, mixed in each room (pot shuffle)
        if (settings["pots"] == 1)
            world.Pots = PotShuffle.Make(settings.Retro, rng.Fork("pots"));
        // the enemies of the dungeons' rooms (enemy shuffle), once the bosses are known
        if (settings["enemy"] != 0)
            world.EnemyRooms = EnemyShuffle.Make(world, settings["mode"] == 0, rng.Fork("enemies"));
        var allDungeonItems = world.Dungeons.Values.SelectMany(d => d.Items).ToList();
        world.AllItems = pool.Concat(allDungeonItems.Select(i => i.Name)).Concat(kPrizes).ToList();
        // the dungeon items the settings send anywhere join the pool (keys with the progression, maps and compasses
        // with the rest); the others are placed in their dungeon first
        var dungeonItems = allDungeonItems.Where(settings.StaysInDungeon).ToList();
        pool.AddRange(allDungeonItems.Where(i => !settings.StaysInDungeon(i)).Select(i => i.Name));
        Rules.Apply(world);
        // toss_junk_item: a junk item out of the pool for each item the rules added
        for (int n = 0; n < world.TossJunkItems; n++)
        {
            var junk = kJunk.FirstOrDefault(pool.Contains)
                       ?? throw new FillException("Unable to find a junk item to toss to make room for a TR small key");
            pool.Remove(junk);
        }

        // pre_fill: the prizes, with every other item assumed
        var prizeLocations = WorldData.Prizes.Select(world.Location).ToList();
        var all = new State(world);
        foreach (var name in pool)
            all.Collect(ItemInfo.Get(name));
        foreach (var i in dungeonItems)
            all.Collect(i);   // (the others are in the pool, collected above)
        rng.Shuffle(prizeLocations);
        FillRestrictive(world, all, prizeLocations, kPrizes.Select(ItemInfo.Get).ToList(), rng);

        // fill_dungeons_restrictive: each dungeon's items in its own regions, the big keys first
        var dungeonLocations = world.SeedLocations.Where(l => l.Item == null && l.Region.Dungeon != null).ToList();
        foreach (var l in dungeonLocations)
        {
            var dungeon = l.Region.Dungeon;
            var old = l.ItemRule;
            l.ItemRule = i => (!i.IsDungeonItem || !settings.StaysInDungeon(i) || i.Dungeon == dungeon.Name) && old(i);
        }
        rng.Shuffle(dungeonLocations);
        var baseState = new State(world);
        foreach (var name in pool)
            baseState.Collect(ItemInfo.Get(name));
        baseState.Sweep();
        var ordered = dungeonItems.OrderBy(i => i.Kind switch { ItemKind.BigKey => 3, ItemKind.SmallKey => 2, _ => 1 }).ToList();
        FillRestrictive(world, baseState, dungeonLocations, ordered, rng);
        return (world, pool);
    }

    // a seed alone: its progression items by assumed fill, then the rest
    private static void FillProgressionAndRest(World world, List<string> pool, Rng rng)
    {
        // the progression items, then the rest
        var free = world.SeedLocations.Where(l => l.Item == null).ToList();
        rng.Shuffle(free);
        var items = pool.Select(ItemInfo.Get).ToList();
        rng.Shuffle(items);
        var progression = items.Where(i => i.Progression).ToList();
        var rest = items.Where(i => !i.Progression).ToList();
        FillRestrictive(world, new State(world), free, progression, rng, lockSpots: false);
        if (rest.Count != free.Count)
            throw new FillException($"{rest.Count} items left for {free.Count} locations");
        rng.Shuffle(free);
        for (int i = 0; i < rest.Count; i++)
        {
            if (!free[i].ItemRule(rest[i]))
                throw new FillException($"{rest[i]} cannot go to {free[i]}");
            free[i].Item = rest[i];
        }
    }

    /// <summary>Triforce hunt: the pieces placed, and how many of them Murahdahla asks for.</summary>
    public const int TriforcePiecesTotal = 30, TriforcePiecesRequired = 20;

    /// <summary>Where the game gives its swords: the uncle, the pedestal, the smiths, the pyramid's fairy.</summary>
    private static readonly string[] kVanillaSwords = { "Link's Uncle", "Master Sword Pedestal", "Blacksmith", "Pyramid Fairy - Left" };

    /// <summary>
    /// Archipelago's fill_restrictive (without swaps: a dead end fails the try): the items are placed from the last
    /// one, each at the first location of <paramref name="locations"/> that takes it and that can be reached with every
    /// item still to place collected. The prizes and the dungeons' own items are locked there (lock=True), the
    /// progression not (what the hints tell first).
    /// </summary>
    private static void FillRestrictive(World world, State baseState, List<Location> locations, List<ItemInfo> items, Rng rng,
                                        bool lockSpots = true)
    {
        bool beatableOnly = world.Settings["access"] == 2;
        var toPlace = new List<ItemInfo>(items);
        while (toPlace.Count > 0)
        {
            var item = toPlace[^1];
            toPlace.RemoveAt(toPlace.Count - 1);
            var state = baseState.Copy();
            foreach (var other in toPlace)
                state.Collect(other);
            state.Sweep();
            bool check = !beatableOnly || !state.Has("Triforce");
            int index = locations.FindIndex(l => l.CanFill(state, item, check));
            if (index < 0)
                throw new FillException($"no place for {item}");
            var spot = locations[index];
            locations.RemoveAt(index);
            spot.Item = item;
            spot.Locked = lockSpots;
        }
    }
}
