using Randomizer.Gen;

namespace Randomizer.Roms;

/// <summary>
/// What a randomized ROM changes of the world, read in the game's own tables it writes over: the doors, holes and exits,
/// the shops and the caves of choice, the prizes, the bosses. Only what the ROM says is read: a patch leaves out what it
/// does not change.
/// </summary>
internal static class WorldRom
{
    public static void Read(RomImage rom, Seed seed)
    {
        ReadShops(rom, seed);
        ReadPrizes(rom, seed);
        ReadBosses(rom, seed);
        ReadEntrances(rom, seed);
        RomEnemies.Read(rom, seed, s_bossRooms.Select(b => b.Room).Union(Gen.EnemyData.BossRooms).ToHashSet());
    }

    // ---- the doors, holes and exits -------------------------------------------------------------------------------
    // The game's tables: the entrance behind each door of the overworld, the one below each hole, and for each exit where
    // Link comes out (EntranceRecord's 13 values, the room first and never written).
    internal const int Doors = 0xdbb73, DoorCount = 129, Holes = 0xdb84c, HoleCount = 19, ExitCount = 79,
        InvertedHole = 0x180340;   // (Ganon's, at the castle of the inverted world: a table of its own)
    private static readonly (int At, int Size)[] s_exitTables =
    {
        (0x15b8c, 1), (0x15bdb, 2), (0x15c79, 2), (0x15d17, 2), (0x15db5, 2), (0x15e53, 2), (0x15ef1, 2), (0x15f8f, 2),
        (0x1602d, 1), (0x1607c, 1), (0x160cb, 2), (0x16169, 2),
    };

    private static void ReadEntrances(RomImage rom, Seed seed)
    {
        bool shuffled = (rom.Byte(0x180211) & 0x02) != 0;   // (the game's type: "door/entrance randomization")
        bool inverted = rom.Flag(0x18004a);
        if (inverted)
            seed.DarkSanctuary = DarkSanctuary(rom);
        if (!shuffled)
            return;
        var e = seed.Entrances = new EntranceRecord
        {
            SwampPatch = rom.Flag(0x18003d),
            PowderPatch = rom.Byte(0x2f539) == 0xea,
            GanonAtPyramid = rom.Byte(0x180171, 1) != 0,
            SmithTravelsFreely = rom.Flag(0x18004c),
            CastleDoorsBlocked = rom.Flag(0x18008a),
        };
        for (int door = 0; door < DoorCount; door++)
            if (rom.Has(Doors + door))
                e.Doors.Add(new[] { door, rom.Byte(Doors + door) });
        for (int hole = 0; hole < HoleCount; hole++)
            if (rom.Has(Holes + hole))
                e.Holes.Add(new[] { rom.Byte(Holes + hole), Holes + hole });
        if (inverted && rom.Has(InvertedHole))
            e.Holes.Add(new[] { rom.Byte(InvertedHole), InvertedHole });
        for (int row = 0; row < ExitCount; row++)
            if (ExitRow(rom, row) is { } values)
                e.Exits.Add(values.Prepend(row).ToArray());
    }

    // [0 for the room, area, vram, scroll y x, Link y x, camera y x, unknown 1 2, door 1 2], null when the ROM leaves it
    internal static int[] ExitRow(RomImage rom, int row)
    {
        // (the inverted world only moves Link's house to the other one: the rest is the game's)
        var own = row == 0 && rom.Has(s_exitTables[0].At) ? EntranceData.DoorAddresses["Links House"].Row : null;
        var values = new int[13];
        for (int i = 0; i < s_exitTables.Length; i++)
        {
            var (at, size) = s_exitTables[i];
            bool said = rom.Has(at + row * size, size);
            if (!said && own == null)
                return null;
            values[i + 1] = !said ? own[i + 1] : size == 1 ? rom.Byte(at + row) : rom.Word(at + row * 2);
        }
        return values;
    }

    // Inverted's dark sanctuary: the door that leads there (+ 1) and the 13 values of the place Link comes out at; in a
    // ROM that says nothing of it, its own door.
    private const int SanctuaryMoved = 0x180241, SanctuaryDoor = 0x180248, SanctuaryRow = 0x180250;

    /// <summary>The dark sanctuary behind its own door.</summary>
    public static int[] OwnSanctuary => EntranceData.DoorAddresses["Dark Sanctuary Hint"] is var own ? own.Row.Prepend(own.Slot).ToArray() : null;

    private static int[] DarkSanctuary(RomImage rom)
    {
        if (!rom.Flag(SanctuaryMoved) || !rom.Has(SanctuaryRow, 17) || !rom.Has(SanctuaryRow + 18, 2))
            return OwnSanctuary;
        var row = new int[14];
        (row[0], row[1], row[2]) = (rom.Byte(SanctuaryDoor) - 1, rom.Word(SanctuaryRow), rom.Byte(SanctuaryRow + 2));
        for (int i = 0; i < 7; i++)
            row[3 + i] = rom.Word(SanctuaryRow + 3 + i * 2);
        // (two bytes, then the doors: a door's word, none here)
        (row[10], row[11]) = (rom.Byte(SanctuaryRow + 18), rom.Byte(SanctuaryRow + 19));
        return row;
    }

    // ---- the shops ------------------------------------------------------------------------------------------------
    // A shop is 8 bytes [number (0xff: the last), room, room, door + 1 (0: any), 0, flags | places, shopkeeper, its first
    // place in the save]; a ware is 8 [shop, item, price, price, how many, what is sold after, price, price], 9 in
    // Archipelago's with its player.
    private const int ShopTable = 0x184800, WareTable = 0x184900, CountedPlaces = 0x186560, TakeAny = 0x80, Upgrades = 0x10, AnyDoor = 0x40;

    private static void ReadShops(RomImage rom, Seed seed)
    {
        int ware = WareTable, wareSize = rom.Archipelago ? 9 : 8;
        int choices = 0;
        for (int shop = ShopTable; shop < WareTable && rom.Has(shop, 8); shop += 8)
        {
            bool counted = rom.Archipelago && rom.Flag(CountedPlaces + rom.Byte(shop + 7));
            int number = rom.Byte(shop), room = rom.Word(shop + 1), door = rom.Byte(shop + 3) - 1, flags = rom.Byte(shop + 5);
            if ((flags & AnyDoor) != 0)
                door = -1;
            var slots = new List<ShopSlotRecord>();
            for (; rom.Has(ware, wareSize) && rom.Byte(ware) == number && slots.Count < (flags & 3); ware += wareSize)
                slots.Add(Ware(rom, ware));
            string place = EntranceData.DoorAddresses.Where(d => d.Value.Row != null && d.Value.Slot == door).Select(d => d.Key).FirstOrDefault() ?? "";
            if ((flags & TakeAny) != 0)
                seed.TakeAnys.Add(new TakeAnyRecord
                {
                    Name = slots.Count == 1 ? "Old Man Sword Cave" : $"Take-Any #{++choices}", Cave = place, Door = door + 1,
                    Target = rom.Byte(Doors + door), Room = room, Items = slots.Select(s => s.Item).ToList(), Counted = counted,
                });
            else
                seed.Shops.Add(new ShopRecord
                {
                    Region = place, Room = room, Door = door, Slots = slots, Upgrades = (flags & Upgrades) != 0,
                    First = rom.Byte(shop + 7), DarkKeeper = (rom.Byte(shop + 6) & 7) == 1, Counted = counted,
                    Area = place.Length != 0 ? EntranceData.DoorAddresses[place].Row[1] : -1,
                });
            if (number == 0xff)
                break;
        }
    }

    private static ShopSlotRecord Ware(RomImage rom, int at)
    {
        int after = rom.Byte(at + 5);
        var (price, cost) = Price(rom.Word(at + 2));
        var (afterPrice, afterCost) = Price(rom.Word(at + 6));
        return new ShopSlotRecord
        {
            Item = Name(rom.Byte(at + 1)), Price = price, Cost = cost, Max = rom.Byte(at + 4),
            Replacement = after == 0xff ? null : Name(after), ReplacementPrice = after == 0xff ? 0 : afterPrice, ReplacementCost = after == 0xff ? ShopCost.Rupees : afterCost,
            Player = rom.Archipelago ? rom.Byte(at + 8) : 0,
        };
    }

    // (Archipelago: bit 15 for a price in something else than rupees, what it is in the 7 bits after)
    private static (int Price, ShopCost Cost) Price(int word) =>
        (word & 0x8000) == 0 ? (word, ShopCost.Rupees) : (word & 0xff, (ShopCost)(((word >> 8) & 0x7f) + 1));

    // (the shops name their wares as Archipelago does)
    private static string Name(int item) => RomItems.Name(item) is { } name ? RomItems.ToArchipelago(name) : $"0x{item:x2}";

    // ---- the prizes -----------------------------------------------------------------------------------------------
    private const int Packs = 0x37a78, TreePulls = 0xefbd4, CrabLast = 0x329c4, CrabFirst = 0x329c8, Stun = 0x37993, Fish = 0xe82cc;

    private static void ReadPrizes(RomImage rom, Seed seed)
    {
        if (rom.Bytes(Packs, 56) is { } packs && rom.Bytes(TreePulls, 3) is { } trees && rom.Has(CrabFirst) && rom.Has(CrabLast) && rom.Has(Stun) && rom.Has(Fish))
            seed.Prizes = new PrizeTables(packs, trees, (byte)rom.Byte(CrabFirst), (byte)rom.Byte(CrabLast), (byte)rom.Byte(Stun), (byte)rom.Byte(Fish));
    }

    // ---- the bosses -----------------------------------------------------------------------------------------------
    // The rooms' lists of sprites: a word per room; a boss moved is the list of its own room given to another.
    private const int SpriteLists = 0x4d62e;
    private static readonly (string Place, int Room)[] s_bossRooms =
    {
        ("Eastern Palace", 200), ("Desert Palace", 51), ("Tower of Hera", 7), ("Palace of Darkness", 90), ("Swamp Palace", 6), ("Skull Woods", 41),
        ("Thieves Town", 172), ("Ice Palace", 222), ("Misery Mire", 144), ("Turtle Rock", 164),
        ("Ganons Tower bottom", 28), ("Ganons Tower middle", 108), ("Ganons Tower top", 77),
    };
    private static readonly Dictionary<int, string> s_bossLists = new()
    {
        [0xe887] = "Armos Knights", [0xd997] = "Arrghus", [0xe654] = "Blind", [0xe049] = "Helmasaur King", [0xea01] = "Kholdstare",
        [0xdccb] = "Lanmolas", [0xd9c3] = "Moldorm", [0xdc31] = "Mothula", [0xe5ba] = "Trinexx", [0xe457] = "Vitreous",
    };
    // (Ganon's Tower's rooms keep other sprites beside their boss: a list of their own, the boss first)
    private static readonly Dictionary<int, string> s_bossSprites = new()
    {
        [0x53] = "Armos Knights", [0x8c] = "Arrghus", [0xce] = "Blind", [0x92] = "Helmasaur King", [0xa3] = "Kholdstare",
        [0x54] = "Lanmolas", [0x09] = "Moldorm", [0x88] = "Mothula", [0xcb] = "Trinexx", [0xbd] = "Vitreous",
    };

    private static void ReadBosses(RomImage rom, Seed seed)
    {
        foreach (var (place, room) in s_bossRooms)
        {
            int list = rom.Word(SpriteLists + room * 2, -1);
            if (list < 0)
                continue;
            int at = 0x48000 + (list & 0x7fff);   // (bank 9)
            if ((s_bossLists.GetValueOrDefault(list) ?? s_bossSprites.GetValueOrDefault(rom.Byte(at + 3, -1))) is { } boss)
                seed.Bosses[place] = boss;
        }
        // nothing moved: the game's own bosses
        if (s_bossRooms.All(b => seed.Bosses.GetValueOrDefault(b.Place, s_own[b.Place]) == s_own[b.Place]))
            seed.Bosses.Clear();
    }

    private static readonly Dictionary<string, string> s_own = new()
    {
        ["Eastern Palace"] = "Armos Knights", ["Desert Palace"] = "Lanmolas", ["Tower of Hera"] = "Moldorm", ["Palace of Darkness"] = "Helmasaur King",
        ["Swamp Palace"] = "Arrghus", ["Skull Woods"] = "Mothula", ["Thieves Town"] = "Blind", ["Ice Palace"] = "Kholdstare",
        ["Misery Mire"] = "Vitreous", ["Turtle Rock"] = "Trinexx",
        ["Ganons Tower bottom"] = "Armos Knights", ["Ganons Tower middle"] = "Lanmolas", ["Ganons Tower top"] = "Moldorm",
    };
}
