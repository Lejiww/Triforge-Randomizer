namespace Randomizer.Roms;

/// <summary>
/// The enemies of a ROM the enemies' randomizer went through (<see cref="EnemyWorld"/>). It rewrites the game's own lists in
/// their place; a patch of alttpr.com says only the bytes that change: the others are the game's
/// (<see cref="GameList"/>), at the places <see cref="SpriteLists"/> knows. The other ROMs change some areas' lists too:
/// what falls from the trees and rocks Link dashes into is there (<see cref="Seed.AreaLists"/>).
/// </summary>
internal static class RomEnemies
{
    internal const int HeaderBank = 0xb5e7;
    private const int Moved = 0x36;   // (it moves the rooms' headers to a bank of its own: the game's 4)
    private const int Sets = 0x5b97, AreaSets = 0x7a81, SpecialSets = 0x16576, Headers = 0x271e2, RoomCount = 296,
        AreaLists = 0x4c881, RoomLists = 0x4d62e, ListsEnd = 0x4ec9f, RainGuards = 0x4f7bd, Pots = 0xdb67, PotsEnd = 0xe6b0,
        Flags = 0x1b0100, BushTable = 0x1b0120, HeadersEnd = 0x1b1500, BushSecrets = 0xd7bbb,
        WoundsCall = 0x36da7, Tiles = 0x4ba2a, TileCount = 0x4ba1d,
        Health = 0x6b173, Touch = 0x6b266, GroupDamage = 0x3742d;
    private const int Before = 0x90, Rain = 0x40, Castle = Rain + 0x1b, CastleAfter = Rain + Before + 0x1b;

    internal enum List { Room, Area, Pots }

    /// <summary>The game's own list as it stores it, its end mark with it (a room, an area counted as in
    /// <see cref="SpriteLists.Areas"/>), given by the mod; null: patches that lack some of them are not read.</summary>
    public static Func<List, int, byte[]> GameList { get; set; }

    /// <summary>The game's own numbers of the enemies (the touch: the whole byte), given by the mod too.</summary>
    public static Gen.EnemyTables GameNumbers { get; set; }

    /// <summary>The enemies' randomizer went through it.</summary>
    public static bool In(RomImage rom) => rom.Byte(HeaderBank) == Moved;
    /// <summary>The terrorpins walk at random: a choice of the enemies' randomizer, else of Archipelago's own game.</summary>
    public static bool TerrorpinsWander(RomImage rom) => In(rom) ? rom.Flag(Flags + 6) : rom.Archipelago && rom.Flag(0x18637d);

    /// <summary>What a seed made of such a ROM keeps of it, besides the others' (<see cref="RomImage.Keep"/>).</summary>
    public static IEnumerable<(int At, int Count)> Kept(RomImage rom) => !In(rom) ? OwnAreas(rom).Count == 0 ? Array.Empty<(int, int)>() : new[] { (AreaLists, RoomLists - AreaLists), (RainGuards, 28) } : new[]
    {
        (HeaderBank, 1), (Sets, 576), (AreaSets, 0xc0), (SpecialSets, 2), (Headers, RoomCount * 2), (AreaLists, ListsEnd - AreaLists),
        (RainGuards, 28), (Pots, PotsEnd - Pots), (Flags, HeadersEnd - Flags), (BushSecrets, 16), (WoundsCall, 3), (Thief(rom), 1),
    };

    // the byte telling which type is hurt as a green eyegore besides the mimics: 4 bytes into its own piece of code
    private static int Thief(RomImage rom)
    {
        int to = rom.Word(WoundsCall) | rom.Byte(WoundsCall + 2) << 16;
        return ((to & 0x3f0000) >> 1 | to & 0x7fff) + 4;
    }

    public static void Read(RomImage rom, Seed seed, IReadOnlyCollection<int> bossRooms)
    {
        // every type's health, its touch (the damage group and the game's flags), each group's damage by mail: the ones that change
        int[] Numbers(int at, int count, int[] own) => Enumerable.Range(0, count).Select(i => rom.Byte(at + i, -1) is var n && n == own?[i] ? -1 : n).ToArray();
        var numbers = new Gen.EnemyTables(Numbers(Health, Gen.EnemyStats.Types, GameNumbers?.Health), Numbers(Touch, Gen.EnemyStats.Types, GameNumbers?.DamageGroup),
            Numbers(GroupDamage, 30, GameNumbers?.GroupDamage));
        if (numbers.Health.Concat(numbers.DamageGroup).Concat(numbers.GroupDamage).Any(n => n >= 0))
            seed.Enemies = numbers;
        if (!In(rom))
        {
            seed.AreaLists = OwnAreas(rom);
            return;
        }
        var w = new EnemyWorld
        {
            Sets = rom.Bytes(Sets, 576),
            Bushes = rom.Flag(Flags) ? Enumerable.Range(0, 0xd0).Select(a => (byte)rom.Byte(BushTable + a)).ToArray() : null,
            BushSecrets = rom.Bytes(BushSecrets, 16),
            FlyingTiles = rom.Byte(TileCount) is > 0 and <= 22 and var n && rom.Has(Tiles, n) && rom.Has(Tiles + 22, n)
                ? Enumerable.Range(0, n * 2).Select(i => (byte)rom.Byte(Tiles + (i < n ? i : 22 + i - n))).ToArray() : null,
            Mimics = rom.Flag(Flags + 5), Thieves = rom.Byte(Thief(rom)) == 0xc4,
            MoldormEyes = rom.Byte(Flags + 2, 1) + 1,   // (Archipelago's draws eight and covers six of them at once)
        };
        int B(int at) => Known(rom, at);
        int P(int table, int i) => Pointer(B, table + i * 2);
        for (int room = 0; room < RoomCount; room++)
        {
            int header = P(Headers, room);
            int set = header < 0 ? -1 : rom.Byte((Moved << 15) + (header & 0x7fff) + 3, -1);
            if (set < 0)
                continue;
            if (bossRooms.Contains(room))
                w.Rooms[room] = new[] { (byte)set };
            else if (ListAt(B, P(RoomLists, room), 0x48000, 1) is { } sprites)
                w.Rooms[room] = Own(room, sprites.Prepend((byte)set).ToArray());
            if (ListAt(B, P(Pots, room), 0x8000, 0, 0xffff) is { } pots)
                w.Pots[room] = pots;
        }
        w.Areas = Areas(B, area => area >= 0x100 ? -1 : area is 0x80 or 0x81 ? rom.Byte(SpecialSets + area - 0x80, -1) : area is > 0x81 and < Before ? -1
            : rom.Byte(AreaSets + area + (area is >= 0x40 and < 0x80 ? 0x40 : area >= Before ? -0x50 : 0), -1));
        if (rom.Beta)
            BetaRom.ReadWorld(rom, w);
        seed.EnemyWorld = w;
    }

    // a byte of the lists: the ROM's, else the game's; -1: not known
    private static int Known(RomImage rom, int at) => rom.Byte(at, Game().TryGetValue(at, out byte own) ? own : -1);
    private static int Pointer(Func<int, int> b, int at) => b(at) is >= 0 and var low && b(at + 1) is >= 0 and var high ? low | high << 8 : -1;

    // the areas' lists as in EnemyWorld.Areas
    private static Dictionary<int, byte[]> Areas(Func<int, int> b, Func<int, int> set)
    {
        var areas = new Dictionary<int, byte[]>();
        for (int i = 0; i < SpriteLists.Areas.Length; i++)
        {
            int area = i < Rain ? 0x100 + i : i - Rain;
            if (ListAt(b, Pointer(b, AreaLists + i * 2), 0x48000, 0) is not { } sprites)
                continue;
            // (the inverted world's castle: its whirlpool made nothing, the mod hides it by itself)
            for (int at = 0; i == CastleAfter && at + 2 < sprites.Length; at += 3)
                if (sprites[at + 2] == 0xf3)
                    sprites[at + 2] = 0xba;
            areas[area] = sprites.Prepend(set(area) is >= 0 and var s ? (byte)s : (byte)0xff).ToArray();
        }
        return areas;
    }

    // the areas a ROM the enemies' randomizer did not go through has otherwise than both randomizers' base
    private static Dictionary<int, byte[]> s_base;
    private static Dictionary<int, byte[]> OwnAreas(RomImage rom)
    {
        if (GameList == null)
            return new();
        s_base ??= Areas(at => Game().TryGetValue(at, out byte own) ? own : -1, _ => -1);
        return Areas(at => Known(rom, at), _ => -1).Where(p => s_base.TryGetValue(p.Key, out var own) && !own.AsSpan().SequenceEqual(p.Value)).ToDictionary(p => p.Key, p => p.Value);
    }

    // The Tower of Hera's key: Archipelago puts another sprite for it, the mod gives it its own way.
    private static byte[] Own(int room, byte[] list)
    {
        for (int at = 2; room == 0x87 && at + 2 < list.Length; at += 3)
            if (list[at] == 0x1a && list[at + 1] == 0x08 && list[at + 2] == 0xeb)
                list[at + 2] = 0xe4;
        return list;
    }

    // a list as the game stores it, its first bytes (head) then 3 a sprite, its end mark left out; null: not all known
    private static byte[] ListAt(Func<int, int> b, int pointer, int bank, int head, int end = 0xff)
    {
        if (pointer < 0)
            return null;
        int at = bank + (pointer & 0x7fff);
        var list = new List<byte>();
        for (int i = 0; i < 3 * 80; i++)
        {
            int value = b(at + i);
            if (value < 0)
                return null;
            if (i >= head && (i - head) % 3 == 0 && (end == 0xff ? value == 0xff : value == 0xff && b(at + i + 1) == 0xff))
                return list.ToArray();
            list.Add((byte)value);
        }
        return null;
    }

    // ---- for the generator of alttpr.com's seeds -------------------------------------------------------------------

    /// <summary>The game as alttpr.com's ROMs have it (the Japanese one, with their base), for its seeds' enemies
    /// (Gen.Alttpr.Foes).</summary>
    /// <param name="sets">The 144 sets of four sheets the sprites are drawn with.</param>
    /// <param name="areaSets">The set of each area: 64 before Agahnim, 64 after him, 64 of the dark world, the two apart.</param>
    /// <param name="room">What a room is made of (what follows it does not matter).</param>
    /// <param name="chests">The chests: room and item, three bytes each.</param>
    public static Alttpr.GameRom SiteGame(byte[] sets, byte[] areaSets, byte[] chests, Func<int, byte[]> header, Func<int, byte[]> room, Func<int, byte[]> sheet) => new(
        Game().Select(b => (b.Key, new[] { b.Value })).Concat(Alttpr.Foes.Lairs.Places.Select(p => (p.At, RoomAlone(room(p.Room))))).Concat(new[]
        {
            (Sets, sets), (Sets + 1 * 4 + 3, new byte[] { 0x3f }), (Sets + 28 * 4 + 3, new byte[] { 0x3f }),   // (Murahdahla's pictures, at the castle)
            (Sets + 125 * 4, new byte[1]),                                                                     // (the other versions' own ending)
            (AreaSets, areaSets[..0xc0]), (SpecialSets, areaSets[0xc0..]), (Health, GameNumbers.Health.Select(h => (byte)h).ToArray()),
            (Touch, GameNumbers.DamageGroup.Select(t => (byte)t).ToArray()),
            (0xeda1, new byte[] { 0x40, 0x41, 0x34, 0x42, 0x43, 0x44, 0x27, 0x17 }),   // (the chest game's prizes)
            (RomImage.ChestPlayers, new byte[0x230]),   // (whose the items are: this player's own)
            (0x301fc, new byte[] { 0xe1 }), (0x180175, new byte[1]),   // (the arrows are arrows)
            (RomImage.Chests, chests), (0x180000, new byte[32]), (0x180140, new byte[32]),   // (the randomizer's own items: none yet)
        }), header, sheet);

    // its floors and layout, then three layers: objects of three bytes, doors of two after a mark
    private static byte[] RoomAlone(byte[] room)
    {
        int at = 2;
        for (int layer = 0; layer < 3; layer++, at += 2)
        {
            bool doors = false;
            while (room[at] != 0xff || room[at + 1] != 0xff)
                if (room[at] == 0xf0 && room[at + 1] == 0xff)
                    (doors, at) = (true, at + 2);
                else
                    at += doors ? 2 : 3;
        }
        return room[..at];
    }

    // ---- the game's own lists where a ROM keeps them ----------------------------------------------------------------
    private static Dictionary<int, byte> s_game;

    private static Dictionary<int, byte> Game()
    {
        if (s_game != null || GameList == null)
            return s_game ?? new();
        var game = new Dictionary<int, byte>();   // (its own until it is whole: several seeds may be read at once)
        void Put(int at, params byte[] bytes)
        {
            for (int i = 0; i < bytes.Length; i++)
                game[at + i] = bytes[i];
        }
        void Lists(List kind, int table, ushort[] places, int bank)
        {
            for (int i = 0; i < places.Length; i++)
            {
                Put(table + i * 2, (byte)places[i], (byte)(places[i] >> 8));
                if (GameList(kind, i) is { } list)
                    Put(bank + (places[i] & 0x7fff) + (kind == List.Area && i is Castle or CastleAfter ? 3 : 0), list);
            }
        }
        Lists(List.Area, AreaLists, SpriteLists.Areas, 0x48000);
        Lists(List.Room, RoomLists, SpriteLists.Rooms, 0x48000);
        Lists(List.Pots, Pots, SpriteLists.Pots, 0x8000);
        // what alttpr.com's base changes in them (hooks.asm): one more guard under the rain; the castle's Murahdahla, first of
        // its list, in the place of a heart of the area next to it
        Put(RainGuards, Guards(GameList(List.Area, 0x1b)));
        Put(0x4d0ac, 0x18, 0x0f, 0x43, 0xff, 0x12, 0x19, 0x16);
        Put(0x4d421, 0x18, 0x0f, 0x45, 0xff, 0x12, 0x19, 0x16);
        return s_game = game;
    }

    /// <summary>The castle's guards under the rain with the randomizers' own, on the way in from the east.</summary>
    internal static byte[] Guards(byte[] game) => game == null ? Array.Empty<byte>() : game.SkipLast(1).Concat(new byte[] { 0x2a, 0x3c, 0x3f, 0xff }).ToArray();
}
