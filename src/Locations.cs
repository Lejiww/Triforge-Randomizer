using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Where each location of the randomizer is in this game: the item the game is about to give (Game.Events.Player.ItemGiving)
/// tells its source (a chest of a room, a person, a heart piece on the ground, a boss's heart, a prize...), and
/// <see cref="Of"/> names the location, as the randomizer's spoiler does. Chests are known by their room and rank in
/// it (from the randomizer's location table, ROM chest table order); the others by who gives what where.
/// </summary>
internal static class Locations
{
    // (location, room, which chest of the room)
    private static readonly (string name, int room, int index)[] kChests =
    {
        ("Turtle Rock - Crystaroller Room", 0x004, 0),
        ("Palace of Darkness - Shooter Room", 0x009, 0),
        ("Palace of Darkness - Stalfos Basement", 0x00a, 0),
        ("Sewers - Secret Room - Left", 0x011, 0),
        ("Sewers - Secret Room - Middle", 0x011, 1),
        ("Sewers - Secret Room - Right", 0x011, 2),
        ("Sanctuary", 0x012, 0),
        ("Turtle Rock - Big Key Chest", 0x014, 0),
        ("Palace of Darkness - Dark Maze - Top", 0x019, 0),
        ("Palace of Darkness - Dark Maze - Bottom", 0x019, 1),
        ("Palace of Darkness - Big Chest", 0x01a, 0),
        ("Palace of Darkness - Compass Chest", 0x01a, 1),
        ("Palace of Darkness - Harmless Hellway", 0x01a, 2),
        ("Ganon's Tower - Big Key Chest", 0x01c, 0),
        ("Ganon's Tower - Big Key Room - Left", 0x01c, 1),
        ("Ganon's Tower - Big Key Room - Right", 0x01c, 2),
        ("Ice Palace - Big Key Chest", 0x01f, 0),
        ("Turtle Rock - Big Chest", 0x024, 0),
        ("Tower of Hera - Big Chest", 0x027, 0),
        ("Tower of Hera - Compass Chest", 0x027, 1),
        ("Swamp Palace - Entrance", 0x028, 0),
        ("Palace of Darkness - The Arena - Ledge", 0x02a, 0),
        ("Palace of Darkness - The Arena - Bridge", 0x02a, 1),
        ("Palace of Darkness - Map Chest", 0x02b, 0),
        ("Ice Palace - Compass Chest", 0x02e, 0),
        ("Kakariko Well - Top", 0x02f, 0),
        ("Kakariko Well - Left", 0x02f, 1),
        ("Kakariko Well - Middle", 0x02f, 2),
        ("Kakariko Well - Right", 0x02f, 3),
        ("Kakariko Well - Bottom", 0x02f, 4),
        ("Sewers - Dark Cross", 0x032, 0),
        ("Swamp Palace - West Chest", 0x034, 0),
        ("Swamp Palace - Big Key Chest", 0x035, 0),
        ("Swamp Palace - Big Chest", 0x036, 0),
        ("Swamp Palace - Map Chest", 0x037, 0),
        ("Palace of Darkness - Big Key Chest", 0x03a, 0),
        ("Hookshot Cave - Top Right", 0x03c, 0),
        ("Hookshot Cave - Top Left", 0x03c, 1),
        ("Hookshot Cave - Bottom Left", 0x03c, 2),
        ("Hookshot Cave - Bottom Right", 0x03c, 3),
        ("Ganon's Tower - Mini Helmasaur Room - Left", 0x03d, 0),
        ("Ganon's Tower - Mini Helmasaur Room - Right", 0x03d, 1),
        ("Ganon's Tower - Pre-Moldorm Chest", 0x03d, 2),
        ("Ice Palace - Map Chest", 0x03f, 0),
        ("Thieves' Town - Big Chest", 0x044, 0),
        ("Thieves' Town - Blind's Cell", 0x045, 0),
        ("Swamp Palace - Compass Chest", 0x046, 0),
        ("Ganon's Tower - Moldorm Chest", 0x04d, 0),
        ("Secret Passage", 0x055, 0),
        ("Skull Woods - Big Key Chest", 0x057, 0),
        ("Skull Woods - Pot Prison", 0x057, 1),
        ("Skull Woods - Big Chest", 0x058, 0),
        ("Skull Woods - Map Chest", 0x058, 1),
        ("Skull Woods - Bridge Room", 0x059, 0),
        ("Ice Palace - Spike Room", 0x05f, 0),
        ("Thieves' Town - Attic", 0x065, 0),
        ("Swamp Palace - Waterfall Room", 0x066, 0),
        ("Skull Woods - Compass Chest", 0x067, 0),
        ("Skull Woods - Pinball Room", 0x068, 0),
        ("Palace of Darkness - Dark Basement - Left", 0x06a, 0),
        ("Palace of Darkness - Dark Basement - Right", 0x06a, 1),
        ("Hyrule Castle - Boomerang Chest", 0x071, 0),
        ("Hyrule Castle - Map Chest", 0x072, 0),
        ("Desert Palace - Big Chest", 0x073, 0),
        ("Desert Palace - Map Chest", 0x074, 0),
        ("Desert Palace - Big Key Chest", 0x075, 0),
        ("Swamp Palace - Flooded Room - Left", 0x076, 0),
        ("Swamp Palace - Flooded Room - Right", 0x076, 1),
        ("Tower of Hera - Map Chest", 0x077, 0),
        ("Ganon's Tower - DMs Room - Top Left", 0x07b, 0),
        ("Ganon's Tower - DMs Room - Top Right", 0x07b, 1),
        ("Ganon's Tower - DMs Room - Bottom Left", 0x07b, 2),
        ("Ganon's Tower - DMs Room - Bottom Right", 0x07b, 3),
        ("Ganon's Tower - Randomizer Room - Top Left", 0x07c, 0),
        ("Ganon's Tower - Randomizer Room - Top Right", 0x07c, 1),
        ("Ganon's Tower - Randomizer Room - Bottom Left", 0x07c, 2),
        ("Ganon's Tower - Randomizer Room - Bottom Right", 0x07c, 3),
        ("Ganon's Tower - Firesnake Room", 0x07d, 0),
        ("Ice Palace - Freezor Chest", 0x07e, 0),
        ("Hyrule Castle - Zelda's Cell", 0x080, 0),
        ("Desert Palace - Compass Chest", 0x085, 0),
        ("Tower of Hera - Big Key Chest", 0x087, 0),
        ("Ganon's Tower - Map Chest", 0x08b, 0),
        ("Ganon's Tower - Big Chest", 0x08c, 0),
        ("Ganon's Tower - Hope Room - Left", 0x08c, 1),
        ("Ganon's Tower - Hope Room - Right", 0x08c, 2),
        ("Ganon's Tower - Bob's Chest", 0x08c, 3),
        ("Ganon's Tower - Tile Room", 0x08d, 0),
        ("Ganon's Tower - Compass Room - Top Left", 0x09d, 0),
        ("Ganon's Tower - Compass Room - Top Right", 0x09d, 1),
        ("Ganon's Tower - Compass Room - Bottom Left", 0x09d, 2),
        ("Ganon's Tower - Compass Room - Bottom Right", 0x09d, 3),
        ("Ice Palace - Big Chest", 0x09e, 0),
        ("Misery Mire - Bridge Chest", 0x0a2, 0),
        ("Eastern Palace - Compass Chest", 0x0a8, 0),
        ("Eastern Palace - Big Chest", 0x0a9, 0),
        ("Eastern Palace - Map Chest", 0x0aa, 0),
        ("Ice Palace - Iced T Room", 0x0ae, 0),
        ("Misery Mire - Spike Chest", 0x0b3, 0),
        ("Turtle Rock - Chain Chomps", 0x0b6, 0),
        ("Turtle Rock - Roller Room - Left", 0x0b7, 0),
        ("Turtle Rock - Roller Room - Right", 0x0b7, 1),
        ("Eastern Palace - Big Key Chest", 0x0b8, 0),
        ("Eastern Palace - Cannonball Chest", 0x0b9, 0),
        ("Misery Mire - Compass Chest", 0x0c1, 0),
        ("Misery Mire - Main Lobby", 0x0c2, 0),
        ("Misery Mire - Big Chest", 0x0c3, 0),
        ("Misery Mire - Map Chest", 0x0c3, 1),
        ("Thieves' Town - Ambush Chest", 0x0cb, 0),
        ("Castle Tower - Dark Maze", 0x0d0, 0),
        ("Misery Mire - Big Key Chest", 0x0d1, 0),
        ("Turtle Rock - Eye Bridge - Top Right", 0x0d5, 0),
        ("Turtle Rock - Eye Bridge - Top Left", 0x0d5, 1),
        ("Turtle Rock - Eye Bridge - Bottom Right", 0x0d5, 2),
        ("Turtle Rock - Eye Bridge - Bottom Left", 0x0d5, 3),
        ("Turtle Rock - Compass Chest", 0x0d6, 0),
        ("Thieves' Town - Map Chest", 0x0db, 0),
        ("Thieves' Town - Big Key Chest", 0x0db, 1),
        ("Thieves' Town - Compass Chest", 0x0dc, 0),
        ("Castle Tower - Room 03", 0x0e0, 0),
        ("Paradox Cave Lower - Far Left", 0x0ef, 0),
        ("Paradox Cave Lower - Left", 0x0ef, 1),
        ("Paradox Cave Lower - Right", 0x0ef, 2),
        ("Paradox Cave Lower - Far Right", 0x0ef, 3),
        ("Paradox Cave Lower - Middle", 0x0ef, 4),
        ("Superbunny Cave - Top", 0x0f8, 0),
        ("Superbunny Cave - Bottom", 0x0f8, 1),
        ("Spiral Cave", 0x0fe, 0),
        ("Paradox Cave Upper - Left", 0x0ff, 0),
        ("Paradox Cave Upper - Right", 0x0ff, 1),
        ("Kakariko Tavern", 0x103, 0),
        ("Link's House", 0x104, 0),
        ("Sahasrahla's Hut - Left", 0x105, 0),
        ("Sahasrahla's Hut - Middle", 0x105, 1),
        ("Sahasrahla's Hut - Right", 0x105, 2),
        ("Brewery", 0x106, 0),
        ("Chicken House", 0x108, 0),
        ("Aginah's Cave", 0x10a, 0),
        ("Floodgate Chest", 0x10b, 0),
        ("Mimic Cave", 0x10c, 0),
        ("Mire Shed - Left", 0x10d, 0),
        ("Mire Shed - Right", 0x10d, 1),
        ("King's Tomb", 0x113, 0),
        ("Spike Cave", 0x117, 0),
        ("C-Shaped House", 0x11c, 0),
        ("Blind's Hideout - Top", 0x11d, 0),
        ("Blind's Hideout - Left", 0x11d, 1),
        ("Blind's Hideout - Right", 0x11d, 2),
        ("Blind's Hideout - Far Left", 0x11d, 3),
        ("Blind's Hideout - Far Right", 0x11d, 4),
        ("Hype Cave - Top", 0x11e, 0),
        ("Hype Cave - Middle Right", 0x11e, 1),
        ("Hype Cave - Middle Left", 0x11e, 2),
        ("Hype Cave - Bottom", 0x11e, 3),
        ("Ice Rod Cave", 0x120, 0),
        ("Mini Moldorm Cave - Far Left", 0x123, 0),
        ("Mini Moldorm Cave - Left", 0x123, 1),
        ("Mini Moldorm Cave - Right", 0x123, 2),
        ("Mini Moldorm Cave - Far Right", 0x123, 3),
        ("Pegasus Rocks", 0x124, 0),
    };

    private static readonly Dictionary<(int room, int index), string> s_chests =
        kChests.ToDictionary(c => (c.room, c.index), c => c.name);

    /// <summary>Every location the mod knows.</summary>
    public static IEnumerable<string> All =>
        kChests.Select(c => c.name).Concat(kHeartPiecesOutside.Values).Concat(kHeartPiecesInside.Values)
               .Concat(HiddenKeys.Values).Concat(kBosses.Values).Concat(kPrizes.Values).Concat(kGifts.Select(g => g.name))
               .Concat(new[] { "Cave 45", "Graveyard Ledge", "Chest Game", "Bombos Tablet", "Ether Tablet", "Flute Spot",
                               "Waterfall Fairy - Left", "Waterfall Fairy - Right", "Pyramid Fairy - Left",
                               "Pyramid Fairy - Right", "Desert Palace - Torch", "Tower of Hera - Basement Cage",
                               "Ganon's Tower - Bob's Torch", "Hype Cave - NPC", "Mini Moldorm Cave - NPC", "Magic Bat" })
               .Concat(SeedPots.Names.Except(HiddenKeys.Values));

    // Heart pieces lying in the overworld, by area.
    private static readonly Dictionary<int, string> kHeartPiecesOutside = new()
    {
        [0x03] = "Spectacle Rock", [0x05] = "Floating Island", [0x28] = "Maze Race", [0x30] = "Desert Ledge",
        [0x35] = "Lake Hylia Island", [0x3b] = "Sunken Treasure", [0x4a] = "Bumper Cave", [0x5b] = "Pyramid",
        [0x68] = "Digging Game", [0x81] = "Zora's Ledge",
    };

    // Heart pieces in caves, by room (room 0x11B: two caves, see Of).
    private static readonly Dictionary<int, string> kHeartPiecesInside = new()
    {
        [0xe1] = "Lost Woods Hideout", [0xe2] = "Lumberjack Tree", [0xea] = "Spectacle Rock Cave",
        [0x126] = "Checkerboard Cave", [0x127] = "Hammer Pegs",
    };

    /// <summary>
    /// The keys under pots and carried by enemies, by room: locations of the seeds that shuffle them (Archipelago's "Key
    /// Drop Shuffle"), the game's own keys in the others.
    /// </summary>
    public static readonly IReadOnlyDictionary<int, string> HiddenKeys = new Dictionary<int, string>
    {
        [0x72] = "Hyrule Castle - Map Guard Key Drop", [0x71] = "Hyrule Castle - Boomerang Guard Key Drop",
        [0x21] = "Sewers - Key Rat Key Drop", [0x80] = "Hyrule Castle - Big Key Drop",
        [0xba] = "Eastern Palace - Dark Square Pot Key", [0x99] = "Eastern Palace - Dark Eyegore Key Drop",
        [0x63] = "Desert Palace - Desert Tiles 1 Pot Key", [0x53] = "Desert Palace - Beamos Hall Pot Key",
        [0x43] = "Desert Palace - Desert Tiles 2 Pot Key",
        [0xc0] = "Castle Tower - Dark Archer Key Drop", [0xb0] = "Castle Tower - Circle of Pots Key Drop",
        [0x38] = "Swamp Palace - Pot Row Pot Key", [0x37] = "Swamp Palace - Trench 1 Pot Key",
        [0x36] = "Swamp Palace - Hookshot Pot Key", [0x35] = "Swamp Palace - Trench 2 Pot Key", [0x16] = "Swamp Palace - Waterway Pot Key",
        [0x56] = "Skull Woods - West Lobby Pot Key", [0x39] = "Skull Woods - Spike Corner Key Drop",
        [0xbc] = "Thieves' Town - Hallway Pot Key", [0xab] = "Thieves' Town - Spike Switch Pot Key",
        [0x0e] = "Ice Palace - Jelly Key Drop", [0x3e] = "Ice Palace - Conveyor Key Drop",
        [0x3f] = "Ice Palace - Hammer Block Key Drop", [0x9f] = "Ice Palace - Many Pots Pot Key",
        [0xb3] = "Misery Mire - Spikes Pot Key", [0xa1] = "Misery Mire - Fishbone Pot Key", [0xc1] = "Misery Mire - Conveyor Crystal Key Drop",
        [0xb6] = "Turtle Rock - Pokey 1 Key Drop", [0x13] = "Turtle Rock - Pokey 2 Key Drop",
        [0x8b] = "Ganon's Tower - Conveyor Cross Pot Key", [0x9b] = "Ganon's Tower - Double Switch Pot Key",
        [0x7b] = "Ganon's Tower - Conveyor Star Pits Pot Key", [0x3d] = "Ganon's Tower - Mini Helmasaur Key Drop",
    };

    // What lies in a room without a chest, but the keys above: (room, its bit in what the game keeps of the room).
    private static readonly Dictionary<string, (int Room, int Bit)> s_lying = new()
    {
        ["Lost Woods Hideout"] = (0xe1, 0x200), ["Lumberjack Tree"] = (0xe2, 0x200), ["Cave 45"] = (0x11b, 0x400), ["Graveyard Ledge"] = (0x11b, 0x200),
        ["Checkerboard Cave"] = (0x126, 0x200), ["Mini Moldorm Cave - NPC"] = (0x123, 0x400), ["Hype Cave - NPC"] = (0x11e, 0x400), ["Spectacle Rock Cave"] = (0xea, 0x400),
        ["Hammer Pegs"] = (0x127, 0x400), ["Chest Game"] = (0x106, 0x400), ["Desert Palace - Torch"] = (0x73, 0x400), ["Tower of Hera - Basement Cage"] = (0x87, 0x400),
        ["Ganon's Tower - Bob's Torch"] = (0x8c, 0x400), ["Waterfall Fairy - Left"] = (0x114, 0x10), ["Waterfall Fairy - Right"] = (0x114, 0x20),
        ["Pyramid Fairy - Left"] = (0x116, 0x10), ["Pyramid Fairy - Right"] = (0x116, 0x20),
    };

    private const string OfBoss = " - Boss";

    // The game's own mark that nothing is left there, the chest open, the thing gone from where it lay: its bit in what the game
    // keeps of the room, or the area's. (Those who give something have none: the seed's own list says it.)
    private static (int Room, int Bit, int Area) MarkOf(string location)
    {
        var chest = Array.Find(kChests, c => c.name == location);
        var (room, bit) = chest.name != null ? (chest.room, 0x10 << chest.index)
            : HiddenKeys.FirstOrDefault(k => k.Value == location) is { Value: not null } key ? (key.Key, 0x400)
            : location.EndsWith(OfBoss) && BossRooms.RoomOf(location[..^OfBoss.Length]) is >= 0 and var lair ? (lair, 0x800) : s_lying.GetValueOrDefault(location);
        int area = location switch
        {
            "Flute Spot" => 0x2a, "Master Sword Pedestal" => 0x80,
            _ => kHeartPiecesOutside.FirstOrDefault(h => h.Value == location) is { Value: not null } piece ? piece.Key : -1,
        };
        return (room, bit, area);
    }

    /// <summary>Marks a place emptied, in the game file played.</summary>
    public static void MarkTaken(string location)
    {
        var (room, bit, area) = MarkOf(location);
        if (bit != 0)
            Game.World.Rooms[(RoomId)room].Flags |= bit;
        else if (area >= 0)
            Game.World.Areas[(AreaId)area].Flags |= 0x40;
    }

    /// <summary>The game file played marks a place emptied.</summary>
    public static bool IsMarkedTaken(string location)
    {
        var (room, bit, area) = MarkOf(location);
        return bit != 0 ? (Game.World.Rooms[(RoomId)room].Flags & bit) != 0 : area >= 0 && (Game.World.Areas[(AreaId)area].Flags & 0x40) != 0;
    }

    // Dungeons as the game counts them (cur_palace_index_x2 / 2).
    private static readonly Dictionary<int, string> kBosses = new()
    {
        [2] = "Eastern Palace - Boss", [3] = "Desert Palace - Boss", [10] = "Tower of Hera - Boss",
        [6] = "Palace of Darkness - Boss", [5] = "Swamp Palace - Boss", [8] = "Skull Woods - Boss",
        [11] = "Thieves' Town - Boss", [9] = "Ice Palace - Boss", [7] = "Misery Mire - Boss", [12] = "Turtle Rock - Boss",
    };

    public static readonly Dictionary<int, string> kPrizes = new()
    {
        [2] = "Eastern Palace - Prize", [3] = "Desert Palace - Prize", [10] = "Tower of Hera - Prize",
        [6] = "Palace of Darkness - Prize", [5] = "Swamp Palace - Prize", [8] = "Skull Woods - Prize",
        [11] = "Thieves' Town - Prize", [9] = "Ice Palace - Prize", [7] = "Misery Mire - Prize", [12] = "Turtle Rock - Prize",
    };

    // People and things giving an item: (location, the game's item, sprite type or -1 for any).
    private static readonly (string name, int item, int sprite)[] kGifts =
    {
        ("Link's Uncle", 0x00, -1), ("Master Sword Pedestal", 0x01, -1), ("Blacksmith", 0x02, -1),
        ("Mushroom", 0x29, -1), ("Potion Shop", 0x0d, -1), ("Sahasrahla", 0x4b, -1), ("Sick Kid", 0x21, -1),
        ("Stumpy", 0x13, -1), ("Old Man", 0x1a, -1), ("Library", 0x1d, -1), ("King Zora", 0x1e, -1),
        ("Catfish", 0x11, -1), ("Bottle Merchant", 0x16, 0x75), ("Hobo", 0x16, 0x2b), ("Purple Chest", 0x16, 0x39),
    };

    /// <summary>The location the item comes from, or null (not a location: a refill, a shop, the 4th piece's heart...).</summary>
    public static string Of(ItemGivingArgs a, Func<string, int> taken) => Of(a.Source, a.Original, taken);

    /// <summary>The same, from where the item comes and the item the game gives there.</summary>
    public static string Of(ItemSource s, ReceiptId item, Func<string, int> taken)
    {
        if (s.Pot is { } pot)
            return SeedPots.NameOf(pot);
        int original = (int)item, room = s.Room is { } sr ? (int)sr.Id : -1, area = s.Area is { } sa ? (int)sa.Id : -1, dungeon = s.Dungeon is { } sd ? (int)sd.Id : -1;
        switch (s.Kind)
        {
            case ItemSourceKind.Chest:
                return s_chests.TryGetValue((room, s.ChestIndex), out var chest) ? chest
                    // the ponds' chests, in the seeds of the randomizers (RomRules)
                    : room is 0x114 or 0x116 ? (room == 0x114 ? "Waterfall Fairy" : "Pyramid Fairy") + (s.ChestIndex == 0 ? " - Left" : " - Right") : null;
            case ItemSourceKind.GameChest:
                return "Chest Game";
            case ItemSourceKind.Sprite:
                switch (s.SpriteType is { } type ? (int)type : -1)
                {
                    case 0xeb:   // a heart piece
                        if (room == 0x11b)   // Cave 45 (west half, from area 0x32) and the graveyard ledge's cave (east)
                            return ((s.Sprite?.X ?? 0) & 0x1ff) < 0x100 ? "Cave 45" : "Graveyard Ledge";
                        if (room == 0x87)
                            return "Tower of Hera - Basement Cage";
                        return room >= 0 ? kHeartPiecesInside.GetValueOrDefault(room)
                                           : kHeartPiecesOutside.GetValueOrDefault(area);
                    case 0xea when original == 0x3e:   // a boss's heart container
                        return kBosses.GetValueOrDefault(dungeon);
                    case 0xe4 or 0xe5 or 0x3b when room is 0x73 or 0x87 or 0x8c:   // a key lying there or dashed out of a torch
                        return room switch
                        {
                            0x73 => "Desert Palace - Torch", 0x87 => "Tower of Hera - Basement Cage", _ => "Ganon's Tower - Bob's Torch",
                        };
                    case 0xe4 or 0xe5 when HiddenKeys.TryGetValue(room, out var key):
                        return key;
                }
                if (room == 0x114 || room == 0x116)   // the fairies' ponds: two gifts each, the first one first
                {
                    string pond = room == 0x114 ? "Waterfall Fairy" : "Pyramid Fairy";
                    return taken(pond + " - Left") == 0 ? pond + " - Left" : taken(pond + " - Right") == 0 ? pond + " - Right" : null;
                }
                if (original == 0x46)
                    return room == 0x11e ? "Hype Cave - NPC" : room == 0x123 ? "Mini Moldorm Cave - NPC" : null;
                foreach (var g in kGifts)
                    if (g.item == original && (g.sprite < 0 || g.sprite == (int?)s.SpriteType))
                        return g.name;
                return null;
            default:
                return original switch
                {
                    0x0f => "Bombos Tablet",
                    0x10 => "Ether Tablet",
                    0x14 when area == 0x2a => "Flute Spot",
                    0x20 or 0x37 or 0x38 or 0x39 => kPrizes.GetValueOrDefault(dungeon),
                    _ => null,
                };
        }
    }
}
