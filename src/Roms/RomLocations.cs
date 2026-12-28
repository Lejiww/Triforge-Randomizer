namespace Randomizer.Roms;

/// <summary>
/// Where each location's item is in the randomizers' ROM (app/Region/ of alttp_vt_randomizer, worlds/alttp/Regions.py of
/// Archipelago): the chests by their place in the game's table, the others by the address of their item. Archipelago has
/// 13 of them elsewhere, and says for each item whose it is.
/// </summary>
internal static class RomLocations
{
    /// <summary>(location, its place in the chests' table)</summary>
    public static readonly (string Name, int Chest)[] Chests =
    {
        ("Sewers - Dark Cross", 0),
        ("Secret Passage", 1),
        ("Hyrule Castle - Boomerang Chest", 2),
        ("Eastern Palace - Compass Chest", 3),
        ("King's Tomb", 4),
        ("Eastern Palace - Big Chest", 5),
        ("Pyramid Fairy - Left", 6),
        ("Pyramid Fairy - Right", 7),
        ("Swamp Palace - Map Chest", 8),
        ("Swamp Palace - Big Chest", 9),
        ("Floodgate Chest", 10),
        ("Desert Palace - Big Chest", 11),
        ("Skull Woods - Compass Chest", 12),
        ("Ice Palace - Freezor Chest", 13),
        ("Skull Woods - Big Chest", 14),
        ("Skull Woods - Map Chest", 15),
        ("Skull Woods - Big Key Chest", 16),
        ("Skull Woods - Pot Prison", 17),
        ("Ice Palace - Big Key Chest", 18),
        ("Ice Palace - Big Chest", 20),
        ("Tower of Hera - Map Chest", 21),
        ("Waterfall Fairy - Left", 22),
        ("Eastern Palace - Cannonball Chest", 23),
        ("Desert Palace - Map Chest", 24),
        ("Eastern Palace - Big Key Chest", 25),
        ("Link's House", 26),
        ("Spiral Cave", 27),
        ("Desert Palace - Big Key Chest", 28),
        ("Mimic Cave", 29),
        ("Skull Woods - Pinball Room", 30),
        ("Desert Palace - Compass Chest", 31),
        ("Kakariko Tavern", 32),
        ("Waterfall Fairy - Right", 33),
        ("Ice Palace - Compass Chest", 34),
        ("Misery Mire - Spike Chest", 36),
        ("Ice Palace - Map Chest", 37),
        ("Ice Palace - Spike Room", 38),
        ("Ice Palace - Iced T Room", 39),
        ("Tower of Hera - Big Key Chest", 40),
        ("Chicken House", 41),
        ("Brewery", 42),
        ("C-Shaped House", 43),
        ("Aginah's Cave", 44),
        ("Eastern Palace - Map Chest", 45),
        ("Tower of Hera - Big Chest", 46),
        ("Tower of Hera - Compass Chest", 47),
        ("Skull Woods - Bridge Room", 48),
        ("Thieves' Town - Map Chest", 49),
        ("Thieves' Town - Big Key Chest", 50),
        ("Thieves' Town - Compass Chest", 51),
        ("Thieves' Town - Ambush Chest", 52),
        ("Thieves' Town - Attic", 53),
        ("Thieves' Town - Big Chest", 54),
        ("Thieves' Town - Blind's Cell", 55),
        ("Turtle Rock - Chain Chomps", 56),
        ("Turtle Rock - Big Chest", 57),
        ("Turtle Rock - Roller Room - Left", 58),
        ("Turtle Rock - Roller Room - Right", 59),
        ("Turtle Rock - Compass Chest", 60),
        ("Turtle Rock - Big Key Chest", 61),
        ("Turtle Rock - Eye Bridge - Top Right", 62),
        ("Turtle Rock - Eye Bridge - Top Left", 63),
        ("Turtle Rock - Eye Bridge - Bottom Right", 64),
        ("Turtle Rock - Eye Bridge - Bottom Left", 65),
        ("Turtle Rock - Crystaroller Room", 66),
        ("Palace of Darkness - Big Key Chest", 67),
        ("Palace of Darkness - The Arena - Ledge", 68),
        ("Palace of Darkness - The Arena - Bridge", 69),
        ("Palace of Darkness - Big Chest", 70),
        ("Palace of Darkness - Compass Chest", 71),
        ("Palace of Darkness - Harmless Hellway", 72),
        ("Palace of Darkness - Stalfos Basement", 73),
        ("Palace of Darkness - Dark Basement - Left", 74),
        ("Palace of Darkness - Dark Basement - Right", 75),
        ("Palace of Darkness - Map Chest", 76),
        ("Palace of Darkness - Dark Maze - Top", 77),
        ("Palace of Darkness - Dark Maze - Bottom", 78),
        ("Palace of Darkness - Shooter Room", 79),
        ("Misery Mire - Main Lobby", 80),
        ("Misery Mire - Bridge Chest", 81),
        ("Misery Mire - Compass Chest", 82),
        ("Misery Mire - Big Chest", 83),
        ("Misery Mire - Map Chest", 84),
        ("Misery Mire - Big Key Chest", 85),
        ("Mire Shed - Left", 87),
        ("Mire Shed - Right", 88),
        ("Sanctuary", 89),
        ("Superbunny Cave - Top", 90),
        ("Superbunny Cave - Bottom", 91),
        ("Sahasrahla's Hut - Left", 92),
        ("Sahasrahla's Hut - Middle", 93),
        ("Sahasrahla's Hut - Right", 94),
        ("Spike Cave", 95),
        ("Kakariko Well - Top", 96),
        ("Kakariko Well - Left", 97),
        ("Kakariko Well - Middle", 98),
        ("Kakariko Well - Right", 99),
        ("Kakariko Well - Bottom", 100),
        ("Swamp Palace - Entrance", 101),
        ("Swamp Palace - Compass Chest", 102),
        ("Swamp Palace - West Chest", 103),
        ("Swamp Palace - Big Key Chest", 104),
        ("Swamp Palace - Flooded Room - Left", 105),
        ("Swamp Palace - Flooded Room - Right", 106),
        ("Swamp Palace - Waterfall Room", 107),
        ("Castle Tower - Dark Maze", 108),
        ("Castle Tower - Room 03", 109),
        ("Ganon's Tower - DMs Room - Top Left", 110),
        ("Ganon's Tower - DMs Room - Top Right", 111),
        ("Ganon's Tower - DMs Room - Bottom Left", 112),
        ("Ganon's Tower - DMs Room - Bottom Right", 113),
        ("Ganon's Tower - Randomizer Room - Top Left", 114),
        ("Ganon's Tower - Randomizer Room - Top Right", 115),
        ("Ganon's Tower - Randomizer Room - Bottom Left", 116),
        ("Ganon's Tower - Randomizer Room - Bottom Right", 117),
        ("Ganon's Tower - Firesnake Room", 118),
        ("Ganon's Tower - Map Chest", 119),
        ("Ganon's Tower - Big Chest", 120),
        ("Ganon's Tower - Hope Room - Left", 121),
        ("Ganon's Tower - Hope Room - Right", 122),
        ("Ganon's Tower - Bob's Chest", 123),
        ("Ganon's Tower - Tile Room", 124),
        ("Ganon's Tower - Compass Room - Top Left", 125),
        ("Ganon's Tower - Compass Room - Top Right", 126),
        ("Ganon's Tower - Compass Room - Bottom Left", 127),
        ("Ganon's Tower - Compass Room - Bottom Right", 128),
        ("Ganon's Tower - Big Key Chest", 129),
        ("Ganon's Tower - Big Key Room - Left", 130),
        ("Ganon's Tower - Big Key Room - Right", 131),
        ("Ganon's Tower - Mini Helmasaur Room - Left", 133),
        ("Ganon's Tower - Mini Helmasaur Room - Right", 134),
        ("Ganon's Tower - Pre-Moldorm Chest", 135),
        ("Ganon's Tower - Moldorm Chest", 136),
        ("Hyrule Castle - Zelda's Cell", 137),
        ("Hyrule Castle - Map Chest", 138),
        ("Blind's Hideout - Top", 139),
        ("Blind's Hideout - Left", 140),
        ("Blind's Hideout - Right", 141),
        ("Blind's Hideout - Far Left", 142),
        ("Blind's Hideout - Far Right", 143),
        ("Hype Cave - Top", 144),
        ("Hype Cave - Middle Right", 145),
        ("Hype Cave - Middle Left", 146),
        ("Hype Cave - Bottom", 147),
        ("Paradox Cave Lower - Far Left", 148),
        ("Paradox Cave Lower - Left", 149),
        ("Paradox Cave Lower - Right", 150),
        ("Paradox Cave Lower - Far Right", 151),
        ("Paradox Cave Lower - Middle", 152),
        ("Paradox Cave Upper - Left", 153),
        ("Paradox Cave Upper - Right", 154),
        ("Pegasus Rocks", 155),
        ("Mini Moldorm Cave - Far Left", 156),
        ("Mini Moldorm Cave - Left", 157),
        ("Mini Moldorm Cave - Right", 158),
        ("Mini Moldorm Cave - Far Right", 159),
        ("Ice Rod Cave", 160),
        ("Hookshot Cave - Top Right", 161),
        ("Hookshot Cave - Top Left", 162),
        ("Hookshot Cave - Bottom Left", 163),
        ("Hookshot Cave - Bottom Right", 164),
        ("Sewers - Secret Room - Left", 165),
        ("Sewers - Secret Room - Middle", 166),
        ("Sewers - Secret Room - Right", 167),
    };

    /// <summary>(location, the address of its item, Archipelago's when it is another one, its player's in Archipelago's)</summary>
    public static readonly (string Name, int At, int ArchipelagoAt, int Player)[] Others =
    {
        ("Chest Game", 0x00eda8, 0x00eda8, 0x18636b),
        ("Master Sword Pedestal", 0x0289b0, 0x180018, 0x186369),
        ("Link's Uncle", 0x02df45, 0x18001d, 0x18635f),
        ("Bottle Merchant", 0x02eb18, 0x18001b, 0x186339),
        ("Sahasrahla", 0x02f1fc, 0x180008, 0x186365),
        ("Stumpy", 0x0330c7, 0x18000a, 0x18636a),
        ("Sick Kid", 0x0339cf, 0x180009, 0x186367),
        ("Purple Chest", 0x033d68, 0x18001a, 0x186359),
        ("Hobo", 0x033e7d, 0x180019, 0x186368),
        ("Catfish", 0x0ee185, 0x0ee185, 0x186361),
        ("King Zora", 0x0ee1c3, 0x0ee1c3, 0x186360),
        ("Old Man", 0x0f69fa, 0x180007, 0x186364),
        ("Lost Woods Hideout", 0x180000, 0x180000, 0x186348),
        ("Lumberjack Tree", 0x180001, 0x180001, 0x186349),
        ("Spectacle Rock Cave", 0x180002, 0x180002, 0x18634a),
        ("Cave 45", 0x180003, 0x180003, 0x18634b),
        ("Graveyard Ledge", 0x180004, 0x180004, 0x18634c),
        ("Checkerboard Cave", 0x180005, 0x180005, 0x18634d),
        ("Hammer Pegs", 0x180006, 0x180006, 0x18634e),
        ("Mini Moldorm Cave - NPC", 0x180010, 0x180010, 0x18635a),
        ("Hype Cave - NPC", 0x180011, 0x180011, 0x18635b),
        ("Library", 0x180012, 0x180012, 0x18635c),
        ("Mushroom", 0x180013, 0x180013, 0x186338),
        ("Potion Shop", 0x180014, 0x180014, 0x18635d),
        ("Magic Bat", 0x180015, 0x180015, 0x18635e),
        ("Ether Tablet", 0x180016, 0x180016, 0x18633b),
        ("Bombos Tablet", 0x180017, 0x180017, 0x18633c),
        ("Blacksmith", 0x18002a, 0x18001c, 0x186366),
        ("Spectacle Rock", 0x180140, 0x180140, 0x18634f),
        ("Floating Island", 0x180141, 0x180141, 0x186350),
        ("Maze Race", 0x180142, 0x180142, 0x186351),
        ("Desert Ledge", 0x180143, 0x180143, 0x186352),
        ("Lake Hylia Island", 0x180144, 0x180144, 0x186353),
        ("Sunken Treasure", 0x180145, 0x180145, 0x186354),
        ("Bumper Cave", 0x180146, 0x180146, 0x186355),
        ("Pyramid", 0x180147, 0x180147, 0x186356),
        ("Digging Game", 0x180148, 0x180148, 0x186357),
        ("Zora's Ledge", 0x180149, 0x180149, 0x186358),
        ("Flute Spot", 0x18014a, 0x18014a, 0x18633d),
        ("Eastern Palace - Boss", 0x180150, 0x180150, 0x18633e),
        ("Desert Palace - Boss", 0x180151, 0x180151, 0x18633f),
        ("Tower of Hera - Boss", 0x180152, 0x180152, 0x186340),
        ("Palace of Darkness - Boss", 0x180153, 0x180153, 0x186341),
        ("Swamp Palace - Boss", 0x180154, 0x180154, 0x186342),
        ("Skull Woods - Boss", 0x180155, 0x180155, 0x186343),
        ("Thieves' Town - Boss", 0x180156, 0x180156, 0x186344),
        ("Ice Palace - Boss", 0x180157, 0x180157, 0x186345),
        ("Misery Mire - Boss", 0x180158, 0x180158, 0x186346),
        ("Turtle Rock - Boss", 0x180159, 0x180159, 0x186347),
        ("Desert Palace - Torch", 0x180160, 0x18000b, 0x186362),
        ("Ganon's Tower - Bob's Torch", 0x180161, 0x18000c, 0x186363),
        ("Tower of Hera - Basement Cage", 0x180162, 0x18000d, 0x18633a),
    };

    /// <summary>Archipelago's keys hidden in pots or carried by enemies ("key drop shuffle"), locations as the others when
    /// <see cref="KeyDropsOn"/> says so: (location, the address of its item, its player's the byte before).</summary>
    public static readonly (string Name, int At)[] KeyDrops =
    {
        ("Hyrule Castle - Map Guard Key Drop", 0x140037),
        ("Hyrule Castle - Boomerang Guard Key Drop", 0x140034),
        ("Sewers - Key Rat Key Drop", 0x14000d),
        ("Hyrule Castle - Big Key Drop", 0x14003d),
        ("Eastern Palace - Dark Square Pot Key", 0x14005b),
        ("Eastern Palace - Dark Eyegore Key Drop", 0x140049),
        ("Desert Palace - Desert Tiles 1 Pot Key", 0x140031),
        ("Desert Palace - Beamos Hall Pot Key", 0x14002b),
        ("Desert Palace - Desert Tiles 2 Pot Key", 0x140028),
        ("Castle Tower - Dark Archer Key Drop", 0x140061),
        ("Castle Tower - Circle of Pots Key Drop", 0x140052),
        ("Swamp Palace - Pot Row Pot Key", 0x140019),
        ("Swamp Palace - Trench 1 Pot Key", 0x140016),
        ("Swamp Palace - Hookshot Pot Key", 0x140013),
        ("Swamp Palace - Trench 2 Pot Key", 0x140010),
        ("Swamp Palace - Waterway Pot Key", 0x14000a),
        ("Skull Woods - West Lobby Pot Key", 0x14002e),
        ("Skull Woods - Spike Corner Key Drop", 0x14001c),
        ("Thieves' Town - Hallway Pot Key", 0x14005e),
        ("Thieves' Town - Spike Switch Pot Key", 0x14004f),
        ("Ice Palace - Jelly Key Drop", 0x140004),
        ("Ice Palace - Conveyor Key Drop", 0x140022),
        ("Ice Palace - Hammer Block Key Drop", 0x140025),
        ("Ice Palace - Many Pots Pot Key", 0x140046),
        ("Misery Mire - Spikes Pot Key", 0x140055),
        ("Misery Mire - Fishbone Pot Key", 0x14004c),
        ("Misery Mire - Conveyor Crystal Key Drop", 0x140064),
        ("Turtle Rock - Pokey 1 Key Drop", 0x140058),
        ("Turtle Rock - Pokey 2 Key Drop", 0x140007),
        ("Ganon's Tower - Conveyor Cross Pot Key", 0x140040),
        ("Ganon's Tower - Double Switch Pot Key", 0x140043),
        ("Ganon's Tower - Conveyor Star Pits Pot Key", 0x14003a),
        ("Ganon's Tower - Mini Helmasaur Key Drop", 0x14001f),
    };

    /// <summary>The byte that says whether the keys above are items of the seed.</summary>
    public const int KeyDropsOn = 0x140000;

    /// <summary>One where the game gives its own pendant or crystal, which is not counted among the seed's places (they are places
    /// like the others in the beta's seeds that put the prizes anywhere).</summary>
    public static bool IsOwnPrize(string name, GameRules rules) => name.EndsWith(" - Prize") && rules?.PrizesAnywhere != true;

    /// <summary>The dungeon prizes: (location, its place in the tables of prizes: what it gives, the map's picture...).</summary>
    public static readonly (string Name, int Place, string Original)[] Prizes =
    {
        ("Eastern Palace - Prize", 2, "PendantOfCourage"),
        ("Desert Palace - Prize", 3, "PendantOfPower"),
        ("Tower of Hera - Prize", 10, "PendantOfWisdom"),
        ("Palace of Darkness - Prize", 6, "Crystal1"),
        ("Swamp Palace - Prize", 5, "Crystal2"),
        ("Skull Woods - Prize", 8, "Crystal3"),
        ("Thieves' Town - Prize", 11, "Crystal4"),
        ("Ice Palace - Prize", 9, "Crystal5"),
        ("Misery Mire - Prize", 7, "Crystal6"),
        ("Turtle Rock - Prize", 12, "Crystal7"),
    };

    private static readonly Dictionary<string, (int At, int ArchipelagoAt, int Player)> s_at =
        Chests.Select(c => (c.Name, At: RomImage.Chests + 2 + c.Chest * 3, Player: RomImage.ChestPlayers + 2 + c.Chest * 3))
            .Select(c => (c.Name, c.At, c.At, c.Player)).Concat(Others).Concat(KeyDrops.Select(k => (k.Name, k.At, k.At, k.At - 1)))
            .ToDictionary(o => o.Item1, o => (o.Item2, o.Item3, o.Item4));

    // (only in Archipelago's beta, for a seed that shuffles them: BetaRom)
    private static readonly Dictionary<string, (int At, int Player)> s_prizes = Prizes.Select((p, i) => (p.Name, BetaRom.Prize(i))).ToDictionary(p => p.Name, p => p.Item2);

    /// <summary>The locations that hold an item in this ROM, the chests first.</summary>
    public static IEnumerable<string> Of(RomImage rom) =>
        (rom.Archipelago && rom.Flag(KeyDropsOn) ? s_at.Keys : s_at.Keys.SkipLast(KeyDrops.Length)).Concat(BetaRom.PrizesShuffled(rom) ? s_prizes.Keys : Array.Empty<string>());

    /// <summary>The addresses of the items written alone, neither in the chests' table nor in the randomizers' own, and of
    /// the prizes' tables.</summary>
    public static IEnumerable<int> Alone(RomImage rom) =>
        Others.Select(o => rom.Archipelago ? o.ArchipelagoAt : o.At).Where(at => at is < 0x180000 and not (>= 0xeda1 and < 0xeda9))
            .Concat(Prizes.SelectMany(p => new[] { 0x1209b + p.Place, 0xc6fc + p.Place }));

    /// <summary>The address of a location's item in this ROM.</summary>
    public static int At(string location, bool archipelago) =>
        s_prizes.TryGetValue(location, out var prize) ? prize.At : archipelago ? s_at[location].ArchipelagoAt : s_at[location].At;

    /// <summary>The address of the player whose item it is (Archipelago; 0: this ROM's own).</summary>
    public static int Player(string location) => s_prizes.TryGetValue(location, out var prize) ? prize.Player : s_at[location].Player;

    /// <summary>The dungeon a location is in, by the end of its items' names ("P1": KeyP1, MapP1...), null outside.</summary>
    public static string Dungeon(string location) => location switch
    {
        "Sanctuary" or "Link's Uncle" or "Secret Passage" => "H2",
        _ => s_dungeons.FirstOrDefault(d => location.StartsWith(d.Start)).Suffix,
    };

    private static readonly (string Start, string Suffix)[] s_dungeons =
    {
        ("Sewers - ", "H2"), ("Hyrule Castle - ", "H2"), ("Eastern Palace - ", "P1"), ("Desert Palace - ", "P2"),
        ("Tower of Hera - ", "P3"), ("Castle Tower - ", "A1"), ("Palace of Darkness - ", "D1"), ("Swamp Palace - ", "D2"),
        ("Skull Woods - ", "D3"), ("Thieves' Town - ", "D4"), ("Ice Palace - ", "D5"), ("Misery Mire - ", "D6"),
        ("Turtle Rock - ", "D7"), ("Ganon's Tower - ", "A2"),
    };
}
