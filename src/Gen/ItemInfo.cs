namespace Randomizer.Gen;

/// <summary>The kinds of items.</summary>
internal enum ItemKind { Normal, SmallKey, BigKey, Map, Compass, Prize, Event }

/// <summary>
/// The generator's items, by the names of Archipelago's A Link to the Past world (worlds/alttp/Items.py, MIT): their
/// classification, and the name the spoiler (and so <see cref="Randomizer.Items"/>, the game's side) gives them.
/// </summary>
internal sealed class ItemInfo
{
    public readonly int Id;
    public readonly string Name;
    public readonly bool Progression;
    public readonly ItemKind Kind;
    /// <summary>The dungeon of a key, map or compass ("Eastern Palace"...), null for the others.</summary>
    public readonly string Dungeon;
    /// <summary>The item's name in the spoiler (alttpr's), e.g. "ProgressiveSword", "KeyP1".</summary>
    public readonly string SpoilerName;

    private ItemInfo(int id, string name, bool progression, ItemKind kind, string dungeon, string spoiler)
    {
        Id = id; Name = name; Progression = progression; Kind = kind; Dungeon = dungeon; SpoilerName = spoiler;
    }

    private static readonly List<ItemInfo> s_all = new();
    private static readonly Dictionary<string, ItemInfo> s_byName = new();

    public static IReadOnlyList<ItemInfo> All => s_all;
    public static int Count => s_all.Count;

    public static ItemInfo Get(string name) =>
        s_byName.TryGetValue(name, out var i) ? i : throw new KeyException($"unknown item '{name}'");

    public static bool Exists(string name) => s_byName.ContainsKey(name);

    private static void Add(string name, bool progression, string spoiler, ItemKind kind = ItemKind.Normal, string dungeon = null)
    {
        var info = new ItemInfo(s_all.Count, name, progression, kind, dungeon, spoiler);
        s_all.Add(info);
        s_byName[name] = info;
    }

    /// <summary>The dungeons with their items' spoiler suffix (alttpr: KeyP1 = Eastern Palace's small key...).</summary>
    public static readonly (string Dungeon, string Suffix)[] Dungeons =
    {
        ("Hyrule Castle", "H2"), ("Eastern Palace", "P1"), ("Desert Palace", "P2"), ("Tower of Hera", "P3"),
        ("Agahnims Tower", "A1"), ("Palace of Darkness", "D1"), ("Swamp Palace", "D2"), ("Skull Woods", "D3"),
        ("Thieves Town", "D4"), ("Ice Palace", "D5"), ("Misery Mire", "D6"), ("Turtle Rock", "D7"), ("Ganons Tower", "A2"),
    };

    static ItemInfo()
    {
        // (name, progression, spoiler name)
        (string, bool, string)[] items =
        {
            ("Bow", true, "Bow"), ("Progressive Bow", true, "ProgressiveBow"), ("Silver Bow", true, "BowAndSilverArrows"),
            ("Silver Arrows", true, "SilverArrowUpgrade"),
            ("Book of Mudora", true, "BookOfMudora"), ("Hammer", true, "Hammer"), ("Hookshot", true, "Hookshot"),
            ("Magic Mirror", true, "MagicMirror"), ("Flute", true, "OcarinaInactive"), ("Activated Flute", true, "OcarinaActive"),
            ("Pegasus Boots", true, "PegasusBoots"), ("Power Glove", true, "PowerGlove"), ("Titans Mitts", true, "TitansMitt"),
            ("Progressive Glove", true, "ProgressiveGlove"), ("Cape", true, "Cape"), ("Mushroom", true, "Mushroom"),
            ("Shovel", true, "Shovel"), ("Lamp", true, "Lamp"), ("Magic Powder", true, "Powder"), ("Moon Pearl", true, "MoonPearl"),
            ("Cane of Somaria", true, "CaneOfSomaria"), ("Cane of Byrna", true, "CaneOfByrna"), ("Fire Rod", true, "FireRod"),
            ("Ice Rod", true, "IceRod"), ("Flippers", true, "Flippers"), ("Bombos", true, "Bombos"), ("Ether", true, "Ether"),
            ("Quake", true, "Quake"), ("Bug Catching Net", true, "BugCatchingNet"),
            ("Blue Boomerang", true, "Boomerang"), ("Red Boomerang", true, "RedBoomerang"),
            ("Bottle", true, "Bottle"), ("Bottle (Red Potion)", true, "BottleWithRedPotion"),
            ("Bottle (Green Potion)", true, "BottleWithGreenPotion"), ("Bottle (Blue Potion)", true, "BottleWithBluePotion"),
            ("Bottle (Fairy)", true, "BottleWithFairy"), ("Bottle (Bee)", true, "BottleWithBee"),
            ("Bottle (Good Bee)", true, "BottleWithGoldBee"),
            ("Fighter Sword", true, "L1Sword"), ("Master Sword", true, "L2Sword"), ("Tempered Sword", true, "L3Sword"),
            ("Golden Sword", true, "L4Sword"), ("Progressive Sword", true, "ProgressiveSword"),
            ("Blue Shield", false, "BlueShield"), ("Red Shield", false, "RedShield"), ("Mirror Shield", true, "MirrorShield"),
            ("Progressive Shield", true, "ProgressiveShield"),
            ("Blue Mail", false, "BlueMail"), ("Red Mail", false, "RedMail"), ("Progressive Mail", false, "ProgressiveArmor"),
            ("Magic Upgrade (1/2)", true, "HalfMagic"), ("Magic Upgrade (1/4)", true, "QuarterMagic"),
            ("Boss Heart Container", false, "BossHeartContainer"), ("Sanctuary Heart Container", false, "HeartContainer"),
            ("Piece of Heart", false, "PieceOfHeart"),
            ("Single Arrow", false, "Arrow"), ("Arrows (10)", false, "TenArrows"),
            ("Single Bomb", false, "Bomb"), ("Bombs (3)", false, "ThreeBombs"), ("Bombs (10)", false, "TenBombs"),
            ("Rupee (1)", false, "OneRupee"), ("Rupees (5)", false, "FiveRupees"), ("Rupees (20)", false, "TwentyRupees"),
            ("Rupees (50)", false, "FiftyRupees"), ("Rupees (100)", false, "OneHundredRupees"),
            ("Rupees (300)", false, "ThreeHundredRupees"),
            ("Small Heart", false, "Heart"), ("Red Potion", false, "RedPotion"), ("Green Potion", false, "GreenPotion"),
            ("Blue Potion", false, "BluePotion"), ("Bee", false, "Bee"), ("Nothing", false, "Nothing"),
            ("Triforce", true, "Triforce"), ("Triforce Piece", true, "TriforcePiece"),
        };
        foreach (var (name, progression, spoiler) in items)
            Add(name, progression, spoiler);

        (string name, string spoiler)[] prizes =
        {
            ("Green Pendant", "PendantOfCourage"), ("Blue Pendant", "PendantOfPower"), ("Red Pendant", "PendantOfWisdom"),
            ("Crystal 1", "Crystal1"), ("Crystal 2", "Crystal2"), ("Crystal 3", "Crystal3"), ("Crystal 4", "Crystal4"),
            ("Crystal 5", "Crystal5"), ("Crystal 6", "Crystal6"), ("Crystal 7", "Crystal7"),
        };
        foreach (var (name, spoiler) in prizes)
            Add(name, true, spoiler, ItemKind.Prize);

        Add("Small Key (Universal)", true, "Key", ItemKind.Normal);   // Retro: one key for every dungeon
        foreach (var (dungeon, suffix) in Dungeons)
        {
            Add($"Small Key ({dungeon})", true, "Key" + suffix, ItemKind.SmallKey, dungeon);
            Add($"Big Key ({dungeon})", true, "BigKey" + suffix, ItemKind.BigKey, dungeon);
            Add($"Map ({dungeon})", false, "Map" + suffix, ItemKind.Map, dungeon);
            Add($"Compass ({dungeon})", false, "Compass" + suffix, ItemKind.Compass, dungeon);
        }

        foreach (var name in new[] { "Beat Agahnim 1", "Beat Agahnim 2", "Get Frog", "Return Smith", "Pick Up Purple Chest",
                                     "Open Floodgate", "Capacity Upgrade Shop" })
            Add(name, true, name, ItemKind.Event);
    }

    // Archipelago's "useful" items: not needed to go anywhere, but part of the inventory (hearts, mails).
    private static readonly HashSet<string> kUseful = new()
    {
        "Boss Heart Container", "Sanctuary Heart Container", "Piece of Heart", "Progressive Mail", "Blue Mail", "Red Mail",
    };

    /// <summary>Filler (rupees, ammunition, potions, maps, compasses...): what 100% Inventory may leave out of reach.</summary>
    public bool IsFiller => !Progression && !kUseful.Contains(Name) && Kind != ItemKind.Prize;

    public bool IsDungeonItem => Kind is ItemKind.SmallKey or ItemKind.BigKey or ItemKind.Map or ItemKind.Compass;
    public bool IsBottle => Name.StartsWith("Bottle");
    public override string ToString() => Name;
}

/// <summary>A name the generator does not know (a mistake in its tables, never the player's).</summary>
internal sealed class KeyException : Exception
{
    public KeyException(string message) : base(message) { }
}
