namespace Randomizer.Board;

/// <summary>A case of the items: what it shows at each of its levels.</summary>
/// <param name="Id">Its name in the player's settings.</param>
/// <param name="Pictures">Its picture at each level, the first one's dimmed when Link has none.</param>
internal sealed record Slot(string Id, string Name, SlotKind Kind, params string[] Pictures)
{
    /// <summary>It counts how many (the bottles), instead of growing.</summary>
    public bool Counts { get; init; }

    /// <summary>Its picture says its level: no number on it.</summary>
    public bool Plain { get; init; }
}

internal enum SlotKind { Weapons, Tools, Magic, Worn }

/// <summary>The cases of the items there are.</summary>
internal static class Cases
{
    public static readonly Slot[] All =
    [
        new("bow", "Bow", SlotKind.Weapons, "Bow", "BowAndSilverArrows"), new("boomerang", "Boomerang", SlotKind.Weapons, "Boomerang", "RedBoomerang", "Boomerang+RedBoomerang") { Plain = true },
        new("hookshot", "Hookshot", SlotKind.Tools, "Hookshot"), new("bombs", "Bombs", SlotKind.Weapons, "Bomb"), new("mushroom", "Mushroom", SlotKind.Tools, "Mushroom"), new("powder", "Magic powder", SlotKind.Magic, "Powder"),
        new("fireRod", "Fire rod", SlotKind.Magic, "FireRod"), new("iceRod", "Ice rod", SlotKind.Magic, "IceRod"), new("bombos", "Bombos", SlotKind.Magic, "Bombos"), new("ether", "Ether", SlotKind.Magic, "Ether"),
        new("quake", "Quake", SlotKind.Magic, "Quake"), new("lamp", "Lamp", SlotKind.Tools, "Lamp"), new("hammer", "Hammer", SlotKind.Weapons, "Hammer"),
        new("shovel", "Shovel", SlotKind.Tools, "Shovel"), new("flute", "Flute", SlotKind.Tools, "OcarinaInactive"), new("net", "Bug net", SlotKind.Tools, "BugCatchingNet"), new("book", "Book", SlotKind.Tools, "BookOfMudora"),
        new("bottles", "Bottles", SlotKind.Tools, "Bottle") { Counts = true }, new("somaria", "Cane of Somaria", SlotKind.Magic, "CaneOfSomaria"), new("byrna", "Cane of Byrna", SlotKind.Magic, "CaneOfByrna"),
        new("cape", "Cape", SlotKind.Magic, "Cape"), new("mirror", "Mirror", SlotKind.Tools, "MagicMirror"), new("boots", "Pegasus boots", SlotKind.Worn, "PegasusBoots"), new("gloves", "Gloves", SlotKind.Worn, "PowerGlove", "TitansMitt"),
        new("flippers", "Flippers", SlotKind.Worn, "Flippers"), new("pearl", "Moon pearl", SlotKind.Worn, "MoonPearl"), new("sword", "Sword", SlotKind.Worn, "L1Sword", "L2Sword", "L3Sword", "L4Sword") { Plain = true },
        new("shield", "Shield", SlotKind.Worn, "BlueShield", "RedShield", "MirrorShield"), new("mail", "Mail", SlotKind.Worn, "BlueMail", "RedMail"), new("magic", "Magic", SlotKind.Magic, "HalfMagic", "QuarterMagic") { Plain = true },
    ];

    /// <summary>The cases in an order.</summary>
    public static Slot[] In(SlotOrder order) => order switch
    {
        SlotOrder.Race => Pick("bow", "boomerang", "hookshot", "bombs", "powder", "mushroom", "fireRod", "iceRod", "bombos", "ether", "quake", "shovel", "flute",
            "lamp", "hammer", "net", "book", "bottles", "boots", "gloves", "somaria", "byrna", "cape", "mirror", "flippers", "pearl", "sword", "shield", "mail", "magic"),
        SlotOrder.Kinds => All.OrderBy(s => s.Kind).ToArray(),
        SlotOrder.Keys => Pick("bow", "hookshot", "fireRod", "iceRod", "lamp", "hammer", "flute", "book", "somaria", "mirror", "boots", "gloves", "flippers", "pearl", "sword", "bombos", "ether", "quake"),
        _ => All,
    };

    private static Slot[] Pick(params string[] ids) => ids.Select(id => Array.Find(All, s => s.Id == id)).ToArray();
}

/// <summary>The order of the items, and which are there.</summary>
internal enum SlotOrder { Menu, Race, Kinds, Keys }

/// <summary>What is known of a dungeon.</summary>
internal sealed record DungeonState(string Letters, string Name, string Boss)
{
    public bool Beaten { get; init; }
    /// <summary>The picture of its prize, null while it was not seen; "" : it has none.</summary>
    public string Prize { get; init; } = "";
    /// <summary>The places left to open there, of how many.</summary>
    public int Left { get; init; }
    public int Places { get; init; }
    public int Keys { get; init; }
    public int AllKeys { get; init; }
    public bool BigKey { get; init; }
    public bool HasBigKey { get; init; } = true;
    public bool Map { get; init; }
    public bool Compass { get; init; }
    /// <summary>The medallion that opens it ("?": not read yet), null when it needs none.</summary>
    public string Medallion { get; init; }
}

/// <summary>An item found, when and where.</summary>
internal sealed record Found(string Picture, string Name, string Where, long Time);

/// <summary>A place of the map: where it is in its world (0 to 1), how many are left, and whether Link can go.</summary>
/// <param name="Mark">What the player wrote there: the picture of the item one needs, "" to come back to; null: nothing.</param>
internal sealed record MapPlace(bool Dark, float X, float Y, int Left, MapAnswer Answer, string Mark = null);

internal enum MapAnswer { Unknown, Yes, Part, No, Done }

/// <summary>Everything a scene may show of the game played. It holds only what the player has seen.</summary>
internal sealed record BoardState
{
    public Dictionary<string, int> Have { get; init; } = new();
    public List<string> Bottles { get; init; } = new();
    public List<DungeonState> Dungeons { get; init; } = new();
    public List<Found> Finds { get; init; } = new();
    public List<MapPlace> Map { get; init; } = new();
    public int PlacesFound { get; init; }
    public int Places { get; init; }

    /// <summary>The time played, in sixtieths of a second.</summary>
    public long Time { get; init; }
    public int Deaths { get; init; }
    public int Hearts { get; init; }

    /// <summary>What the seed asks for, in a few words, and how far it is.</summary>
    public string Goal { get; init; } = "";
    public string GoalPicture { get; init; }
    public int GoalHave { get; init; }
    /// <summary>0: nothing is counted; below: the seed does not say how many.</summary>
    public int GoalNeed { get; init; }
    public int Crystals { get; init; }
    public int Pendants { get; init; }

    public string SeedName { get; init; } = "";
    public string[] Code { get; init; } = [];
    public string Player { get; init; } = "";

    /// <summary>What was just found, by its case, and how far its moment is (0 to 1).</summary>
    public IReadOnlyDictionary<string, float> Fresh { get; init; } = s_none;
    private static readonly Dictionary<string, float> s_none = new();

    /// <summary>Nothing is known, nothing was found.</summary>
    public static readonly BoardState Nothing = new();

    public int Level(Slot slot) => Have.GetValueOrDefault(slot.Id);

    /// <summary>A game half played, for the previews.</summary>
    /// <param name="later">A little later, so many times.</param>
    public static BoardState Sample(int later = 0) => new()
    {
        Have = new()
        {
            ["bow"] = 2, ["hookshot"] = 1, ["bombs"] = 1, ["powder"] = 1, ["fireRod"] = 1, ["ether"] = 1, ["quake"] = 1, ["lamp"] = 1, ["hammer"] = 1, ["flute"] = 1, ["book"] = 1, ["bottles"] = later > 2 ? 3 : 2, ["somaria"] = 1,
            ["mirror"] = 1, ["boots"] = 1, ["gloves"] = 2, ["flippers"] = 1, ["pearl"] = 1, ["sword"] = 3, ["shield"] = 2, ["mail"] = 1, ["magic"] = 1, ["boomerang"] = 3,
        },
        Bottles = ["BottleWithFairy", "BottleWithRedPotion"],
        Dungeons =
        [
            new("HC", "Castle", null) { Left = 2, Places = 8, Keys = 1, AllKeys = 1, HasBigKey = false }, new("EP", "Eastern", "Armos Knights") { Prize = "PendantOfCourage", Beaten = true, Places = 6, BigKey = true, Map = true, Compass = true },
            new("DP", "Desert", "Lanmolas") { Prize = "Crystal1", Beaten = true, Places = 6, Keys = 1, AllKeys = 1, BigKey = true, Map = true }, new("TH", "Hera", "Moldorm") { Prize = "PendantOfPower", Left = 3, Places = 6, AllKeys = 1, Compass = true },
            new("AT", "Castle tower", "Agahnim") { Beaten = true, Places = 2, Keys = 2, AllKeys = 2, HasBigKey = false }, new("PD", "Darkness", "Helmasaur King") { Prize = "Crystal5", Beaten = true, Places = 14, Keys = 6, AllKeys = 6, BigKey = true, Map = true, Compass = true },
            new("SP", "Swamp", "Arrghus") { Prize = "Crystal1", Left = 6, Places = 10, Keys = 1, AllKeys = 1, Map = true }, new("SW", "Skull", "Mothula") { Prize = "Crystal1", Beaten = true, Left = 2, Places = 8, Keys = 2, AllKeys = 3, BigKey = true },
            new("TT", "Thieves", "Blind") { Prize = "PendantOfWisdom", Left = 5, Places = 8, AllKeys = 1, Map = true, Compass = true }, new("IP", "Ice", "Kholdstare") { Prize = null, Left = 8, Places = 8, AllKeys = 2 },
            new("MM", "Mire", "Vitreous") { Prize = "Crystal6", Left = 4, Places = 8, Keys = 2, AllKeys = 3, BigKey = true, Medallion = "Ether" }, new("TR", "Turtle", "Trinexx") { Prize = null, Left = 12, Places = 12, AllKeys = 4, Medallion = "?" },
            new("GT", "Ganon's tower", "Agahnim") { Left = 27, Places = 27, AllKeys = 4 },
        ],
        Finds =
        [
            new("L3Sword", "Tempered sword", "Pyramid fairy", 262300), new("MoonPearl", "Moon pearl", "King Zora", 231480), new("TitansMitt", "Titan's mitts", "Swamp palace", 205020), new("PegasusBoots", "Pegasus boots", "Sahasrahla", 151200),
            new("Hookshot", "Hookshot", "Mimic cave", 122040), new("OcarinaInactive", "Flute", "Lost woods", 98700), new("Lamp", "Lamp", "Link's house", 2280),
        ],
        Map =
        [
            .. new (bool, float, float, int, MapAnswer)[]
            {
                (false, 0.12f, 0.08f, 1, MapAnswer.Yes), (false, 0.3f, 0.12f, 2, MapAnswer.Done), (false, 0.45f, 0.07f, 3, MapAnswer.No), (false, 0.62f, 0.1f, 4, MapAnswer.Yes), (false, 0.85f, 0.08f, 2, MapAnswer.Part), (false, 0.95f, 0.14f, 1, MapAnswer.Yes),
                (false, 0.1f, 0.45f, 3, MapAnswer.Yes), (false, 0.2f, 0.52f, 1, MapAnswer.Done), (false, 0.5f, 0.42f, 2, MapAnswer.Part), (false, 0.94f, 0.4f, 6, MapAnswer.Done), (false, 0.54f, 0.68f, 1, MapAnswer.Done), (false, 0.08f, 0.76f, 6, MapAnswer.Yes),
                (false, 0.34f, 0.7f, 1, MapAnswer.Yes), (false, 0.75f, 0.82f, 1, MapAnswer.No), (false, 0.46f, 0.92f, 2, MapAnswer.Yes), (false, 0.66f, 0.3f, 1, MapAnswer.Unknown), (true, 0.14f, 0.1f, 8, MapAnswer.Part), (true, 0.55f, 0.06f, 27, MapAnswer.No),
                (true, 0.94f, 0.07f, 12, MapAnswer.Unknown), (true, 0.12f, 0.47f, 8, MapAnswer.Yes), (true, 0.5f, 0.45f, 2, MapAnswer.Done), (true, 0.94f, 0.4f, 14, MapAnswer.Done), (true, 0.45f, 0.92f, 10, MapAnswer.Yes), (true, 0.8f, 0.86f, 8, MapAnswer.Part),
                (true, 0.08f, 0.82f, 8, MapAnswer.Yes), (true, 0.3f, 0.68f, 1, MapAnswer.Yes), (true, 0.9f, 0.18f, 1, MapAnswer.No), (true, 0.33f, 0.16f, 1, MapAnswer.Yes), (true, 0.2f, 0.6f, 2, MapAnswer.Done), (true, 0.56f, 0.7f, 1, MapAnswer.Done),
            }.Select(m => new MapPlace(m.Item1, m.Item2, m.Item3, m.Item4, m.Item5)),
        ],
        PlacesFound = 127, Places = 216, Time = 283_455 + later * 6, Deaths = 2, Hearts = 11, Goal = "Defeat Ganon", GoalPicture = "Crystal1", GoalHave = 3, GoalNeed = 7, Crystals = 3, Pendants = 1, SeedName = "Sunday race",
        Code = ["Bow", "Bombos", "Mushroom", "PegasusBoots", "MoonPearl"], Player = "Your name",
    };
}
