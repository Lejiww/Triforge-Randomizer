namespace Randomizer.Gen;

/// <summary>
/// An item pool difficulty (Archipelago's ItemPool.py difficulties, MIT): the items of the world besides the dungeons'
/// own, and the limits that the rules count with.
/// </summary>
internal sealed class Pool
{
    public string Name { get; private init; }
    public int BottleLimit { get; private init; }
    public int BottleCount { get; private init; }
    public string[] Bottles { get; private init; }
    public string[] BaseItems { get; private init; }
    public string[][] Extras { get; private init; }
    public int Shields { get; private init; }
    public int Mails { get; private init; }
    public string[] Magic { get; private init; }
    public int Swords { get; private init; }
    public int Bows { get; private init; }

    // The limits (progressive_*_limit): a progressive item past them counts no more (the logic) and gives the last
    // of its kind again (the game: basicsword[-1]...; the bottles' overflow, 20 rupees).
    public int SwordLimit { get; private init; }
    public int ShieldLimit { get; private init; }
    public int ArmorLimit { get; private init; }
    public int BowLimit { get; private init; }
    public string SwordOverflow { get; private init; }
    public string ShieldOverflow { get; private init; }
    public string ArmorOverflow { get; private init; }
    public string BowOverflow { get; private init; }

    /// <summary>The hearts the logic counts (logical_heart_containers / _pieces): the others are in the world all the same.</summary>
    public int HeartContainerLimit { get; private init; }
    public int HeartPieceLimit { get; private init; }

    private static readonly string[] kAlways =
    {
        "Bombos", "Book of Mudora", "Cane of Somaria", "Ether", "Fire Rod", "Flippers", "Flute", "Hammer", "Hookshot",
        "Ice Rod", "Lamp", "Cape", "Magic Powder", "Mushroom", "Pegasus Boots", "Quake", "Shovel", "Bug Catching Net",
        "Cane of Byrna", "Blue Boomerang", "Red Boomerang",
    };

    private static string[] Many(int n, string item) => Enumerable.Repeat(item, n).ToArray();
    private static string[] Join(params string[][] parts) => parts.SelectMany(p => p).ToArray();

    private static readonly string[] kNormalBottles =
        { "Bottle", "Bottle (Red Potion)", "Bottle (Green Potion)", "Bottle (Blue Potion)", "Bottle (Fairy)", "Bottle (Bee)", "Bottle (Good Bee)" };
    private static readonly string[] kHardBottles =
        { "Bottle", "Bottle (Red Potion)", "Bottle (Green Potion)", "Bottle (Blue Potion)", "Bottle (Bee)", "Bottle (Good Bee)" };

    private static readonly string[] kNormalBase = Join(new[] { "Single Arrow", "Sanctuary Heart Container", "Arrows (10)", "Bombs (10)" },
        Many(3, "Rupees (300)"), Many(10, "Boss Heart Container"), Many(24, "Piece of Heart"));

    private static readonly string[][] kNormalExtras =
    {
        Join(new[] { "Rupees (100)", "Rupees (300)", "Rupees (50)" }, Many(6, "Arrows (10)"), Many(6, "Bombs (3)")),
        Join(Many(10, "Bombs (3)"), Many(2, "Rupees (50)"), Many(2, "Arrows (10)"), new[] { "Rupee (1)" }),
        Join(Many(4, "Rupees (50)"), Many(3, "Rupees (20)"), new[] { "Arrows (10)", "Rupee (1)", "Rupees (5)" }),
        Join(Many(2, "Arrows (10)"), Many(2, "Rupees (20)"), new[] { "Rupees (5)" }),
        Join(Many(23, "Rupees (20)"), Many(2, "Rupees (5)")),
    };

    public static readonly Pool Easy = new()
    {
        Name = "easy",
        BottleLimit = 8,
        BottleCount = 8,
        Bottles = kNormalBottles,
        BaseItems = Join(new[] { "Sanctuary Heart Container", "Lamp" }, Many(5, "Rupees (300)"), Many(10, "Boss Heart Container"),
                         Many(24, "Piece of Heart")),
        Extras = new[]
        {
            Join(Many(12, "Piece of Heart"), Many(3, "Rupees (300)")),
            Join(new[] { "Rupees (100)" }, Many(7, "Arrows (10)"), Many(7, "Bombs (3)")),
            Join(Many(7, "Bombs (3)"), new[] { "Rupee (1)", "Rupees (50)", "Bombs (10)" }),
            Join(Many(2, "Rupees (50)"), Many(2, "Bombs (3)"), new[] { "Arrows (10)" }),
            Join(Many(4, "Rupees (50)"), Many(14, "Rupees (20)"), new[] { "Rupee (1)" }, Many(4, "Arrows (10)"), Many(2, "Rupees (5)")),
        },
        Shields = 6,
        Mails = 4,
        Magic = Many(2, "Magic Upgrade (1/2)"),
        Swords = 8,
        Bows = 4,
        SwordLimit = 8, ShieldLimit = 6, ArmorLimit = 4, BowLimit = 4,
        SwordOverflow = "Fighter Sword", ShieldOverflow = "Mirror Shield", ArmorOverflow = "Red Mail", BowOverflow = "Silver Bow",
        HeartContainerLimit = 10, HeartPieceLimit = 36,
    };

    public static readonly Pool Normal = new()
    {
        Name = "normal",
        BottleLimit = 4,
        BottleCount = 4,
        Bottles = kNormalBottles,
        BaseItems = kNormalBase,
        Extras = kNormalExtras,
        Shields = 3,
        Mails = 2,
        Magic = new[] { "Magic Upgrade (1/2)", "Rupees (300)" },
        Swords = 4,
        Bows = 2,
        SwordLimit = 4, ShieldLimit = 3, ArmorLimit = 2, BowLimit = 2,
        SwordOverflow = "Golden Sword", ShieldOverflow = "Mirror Shield", ArmorOverflow = "Red Mail", BowOverflow = "Silver Bow",
        HeartContainerLimit = 10, HeartPieceLimit = 24,
    };

    public static readonly Pool Hard = new()
    {
        Name = "hard",
        BottleLimit = 4,
        BottleCount = 4,
        Bottles = kHardBottles,
        BaseItems = kNormalBase,
        Extras = kNormalExtras,
        Shields = 3,
        Mails = 2,
        Magic = new[] { "Magic Upgrade (1/2)", "Rupees (300)" },
        Swords = 4,
        Bows = 2,
        SwordLimit = 3, ShieldLimit = 2, ArmorLimit = 1, BowLimit = 1,
        SwordOverflow = "Tempered Sword", ShieldOverflow = "Red Shield", ArmorOverflow = "Blue Mail", BowOverflow = "Bow",
        HeartContainerLimit = 6, HeartPieceLimit = 16,
    };

    public static readonly Pool Expert = new()
    {
        Name = "expert",
        BottleLimit = 4,
        BottleCount = 4,
        Bottles = kHardBottles,
        BaseItems = kNormalBase,
        Extras = kNormalExtras,
        Shields = 3,
        Mails = 2,   // neither counts
        Magic = new[] { "Magic Upgrade (1/2)", "Rupees (300)" },
        Swords = 4,
        Bows = 2,
        SwordLimit = 2, ShieldLimit = 1, ArmorLimit = 0, BowLimit = 1,
        SwordOverflow = "Master Sword", ShieldOverflow = "Blue Shield", ArmorOverflow = "Rupees (20)", BowOverflow = "Bow",
        HeartContainerLimit = 2, HeartPieceLimit = 8,
    };

    public static readonly Pool[] All = { Easy, Normal, Hard, Expert };

    /// <summary>The pool of that name, the normal one when there is none.</summary>
    public static Pool Named(string name) => All.FirstOrDefault(p => p.Name == name) ?? Normal;

    /// <summary>Retro's universal keys and what fills the dungeons' places they leave (universal_keys).</summary>
    public string[] UniversalKeys => Name switch
    {
        "easy" => Many(29, "Small Key (Universal)"),
        "normal" => Join(Many(19, "Small Key (Universal)"), Many(10, "Rupees (20)")),
        _ => Join(Many(13, "Small Key (Universal)"), Many(16, "Rupees (5)")),
    };

    /// <summary>The number of items placed outside the dungeons' own (ItemPool.total_items_to_place).</summary>
    public const int TotalItems = 153;

    /// <summary>
    /// The world's items (get_pool_core with progressive items): <paramref name="random"/> picks the bottles and, when
    /// the extras do not fit whole, which of them.
    /// </summary>
    public List<string> Build(Rng random, Settings settings)
    {
        var pool = new List<string>(kAlways);
        pool.AddRange(Many(2, "Progressive Glove"));
        pool.Add("Magic Mirror");
        pool.Add("Moon Pearl");
        pool.AddRange(BaseItems);
        for (int i = 0; i < BottleCount; i++)
            pool.Add(random.Pick(Bottles));
        pool.AddRange(Many(Shields, "Progressive Shield"));
        pool.AddRange(Many(Mails, "Progressive Mail"));
        pool.AddRange(Magic);
        pool.AddRange(Many(Bows, "Progressive Bow"));
        // swordless: rupees instead of the swords (diff.swordless)
        pool.AddRange(settings.Swordless ? Many(Swords, "Rupees (20)") : Many(Swords, "Progressive Sword"));
        int extra = TotalItems - pool.Count;
        foreach (var e in Extras)
        {
            if (extra >= e.Length)
            {
                pool.AddRange(e);
                extra -= e.Length;
            }
            else
            {
                if (extra > 0)
                    pool.AddRange(random.Sample(e, extra));
                break;
            }
        }
        // the rupee bow: no arrows in the world (rupees instead)
        if (settings.RetroBow)
            for (int i = 0; i < pool.Count; i++)
                if (pool[i] is "Single Arrow" or "Arrows (10)" or "Arrow Upgrade (+5)" or "Arrow Upgrade (+10)" or "Arrow Upgrade (70)")
                    pool[i] = "Rupees (5)";
        return pool;
    }
}
