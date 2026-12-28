using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Boss shuffle in the game (after the Enemizer's boss patch, Archipelago's EnemizerPatches.py, MIT): each dungeon's
/// boss room gets the sprites of the seed's boss and its sprite graphics; Kholdstare's and Trinexx's shells (room
/// objects) are put in a room that gets them and taken out of their own when another boss is there. The rooms of the
/// seed before are put back as they were.
/// </summary>
internal static class BossRooms
{
    // each boss: its sprites (the room list's three bytes each: y, x, type) and its sprite graphics (header byte 3)
    private static readonly Dictionary<string, (byte[] Sprites, byte Graphics)> kBosses = new()
    {
        ["Armos Knights"] = (new byte[] { 0x05, 0x04, 0x53, 0x05, 0x07, 0x53, 0x05, 0x0A, 0x53, 0x08, 0x0A, 0x53, 0x08, 0x07, 0x53,
                                          0x08, 0x04, 0x53, 0x08, 0xE7, 0x19 }, 9),
        ["Arrghus"] = (new byte[] { 0x07, 0x07, 0x8C, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D,
                                    0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D,
                                    0x07, 0x07, 0x8D, 0x07, 0x07, 0x8D }, 20),
        ["Blind"] = (new byte[] { 0x05, 0x09, 0xCE }, 32),
        ["Helmasaur King"] = (new byte[] { 0x06, 0x07, 0x92 }, 21),
        ["Kholdstare"] = (new byte[] { 0x05, 0x07, 0xA3, 0x05, 0x07, 0xA4, 0x05, 0x07, 0xA2 }, 22),
        ["Lanmolas"] = (new byte[] { 0x07, 0x06, 0x54, 0x07, 0x09, 0x54, 0x09, 0x07, 0x54 }, 11),
        ["Moldorm"] = (new byte[] { 0x09, 0x09, 0x09 }, 12),
        ["Mothula"] = (new byte[] { 0x06, 0x08, 0x88 }, 26),
        ["Trinexx"] = (new byte[] { 0x05, 0x07, 0xCB, 0x05, 0x07, 0xCC, 0x05, 0x07, 0xCD }, 23),
        ["Vitreous"] = (new byte[] { 0x05, 0x07, 0xBD }, 22),
    };

    // each boss place: its room, where a shell goes (8-pixel tiles), whether the room's upper layer is cleared for it,
    // the sprites Ganon's Tower's rooms keep beside their boss, and where the arena is: the bosses' lists above are
    // placed in a room's top left quarter (cells 0-15), the Enemizer moving them to the arena's quarter (16 cells) or
    // its middle (0x68 pixels: 6 cells here) as the room is loaded
    private static readonly Dictionary<string, (int Room, int ShellX, int ShellY, bool ClearLayer2, byte[] Extra, int Dy, int Dx)> kPlaces = new()
    {
        ["Eastern Palace"] = (200, 0x2B, 0x28, false, null, 16, 16),
        ["Desert Palace"] = (51, 0x0B, 0x28, false, null, 16, 0),
        ["Tower of Hera"] = (7, 0x18, 0x16, false, null, 6, 6),
        ["Palace of Darkness"] = (90, 0x2B, 0x28, false, null, 16, 16),
        ["Swamp Palace"] = (6, 0x0B, 0x28, false, null, 16, 0),
        ["Skull Woods"] = (41, 0x2B, 0x28, false, null, 16, 16),
        ["Thieves Town"] = (172, 0x2B, 0x28, true, null, 16, 16),
        ["Ice Palace"] = (222, 0x2B, 0x08, true, null, 0, 16),
        ["Misery Mire"] = (144, 0x0B, 0x28, true, null, 16, 0),
        ["Turtle Rock"] = (164, 0x0B, 0x28, true, null, 16, 0),
        ["Ganons Tower bottom"] = (28, 0x2B, 0x28, false, new byte[] { 0x07, 0x07, 0xE3, 0x07, 0x08, 0xE3, 0x08, 0x07, 0xE3, 0x08, 0x08, 0xE3 }, 16, 16),
        ["Ganons Tower middle"] = (108, 0x0B, 0x28, false, new byte[] { 0x18, 0x17, 0xD1, 0x1C, 0x03, 0xC5 }, 16, 0),
        ["Ganons Tower top"] = (77, 0x18, 0x16, false, null, 6, 6),
    };

    /// <summary>The place whose boss waits in a room, null for the others.</summary>
    public static string PlaceOf(int room) => kPlaces.FirstOrDefault(p => p.Value.Room == room).Key;

    /// <summary>The room whose boss guards a dungeon ("Thieves' Town"), -1 for a name that is none.</summary>
    public static int RoomOf(string dungeon) => kPlaces.TryGetValue(dungeon.Replace("'", ""), out var place) ? place.Room : -1;

    // each boss's own room (its sprite colors)
    private static readonly Dictionary<string, int> kHomes = new()
    {
        ["Armos Knights"] = 0xc8, ["Lanmolas"] = 0x33, ["Moldorm"] = 0x07, ["Helmasaur King"] = 0x5a, ["Arrghus"] = 0x06,
        ["Mothula"] = 0x29, ["Blind"] = 0xac, ["Kholdstare"] = 0xde, ["Vitreous"] = 0x90, ["Trinexx"] = 0xa4,
    };

    private const int TrinexxShell = 0xFF2, KholdstareShell = 0xF95, SkullWoodsRoom = 41;
    private const RoomId TrinexxRoom = RoomId.TurtleRockB3Trinexx, KholdstareRoom = RoomId.IcePalaceB7Kholdstare, ThievesTownRoom = RoomId.ThievesTownB1Blind,
        HeraRoom = RoomId.TowerOfHera6FMoldorm, GanonsTowerTopRoom = RoomId.GanonsTower6FMoldorm, SwampRoom = RoomId.SwampPalaceB1Arrghus;

    private static readonly Dictionary<int, RoomDefinition> s_before = new();

    /// <summary>The seed's bosses in their rooms (null or empty: the game's own back); <paramref name="world"/>: what its ROM's
    /// enemies' randomizer wrote (it touches the fights even when no boss moves), null when it did not go through it.</summary>
    public static void Apply(IReadOnlyDictionary<string, string> bosses, EnemyWorld world = null)
    {
        foreach (var (room, before) in s_before)
            Game.World.Rooms[(RoomId)room].Set(before);
        s_before.Clear();
        InTheGamesTable(Game.World.Rooms.ClearObjectsFrom);
        Game.Rules.Bosses.Reset();
        if (world != null)
        {
            Game.Rules.Bosses.HeartInMiddle = Game.Rules.Bosses.TrinexxNoIceFloor = Game.Rules.Bosses.VitreousEyesEmpty = true;
            Game.Rules.Bosses.HeartAtLinkRoom = HeraRoom;
            Game.Rules.Bosses.MoldormEyes = world.MoldormEyes;
        }
        if (bosses == null || bosses.Count == 0)
            return;
        // Blind fights at once anywhere but in Thieves' Town where he is the maiden still; the heart containers fall in
        // the middle of the screen (on Link in the Tower of Hera, whose middle is a pit)
        bool blindAtHome = bosses.GetValueOrDefault("Thieves Town") == "Blind";
        Game.Rules.Bosses.BlindAtOnce = r => !(r == ThievesTownRoom && blindAtHome);
        Game.Rules.Bosses.HeartInMiddle = true;
        Game.Rules.Bosses.HeartAtLinkRoom = HeraRoom;
        Game.Rules.Bosses.ArrghusOnGround = true;
        Game.Rules.Bosses.TrinexxNoIceFloor = true;   // (the Enemizer's, wherever Trinexx is)
        // Mothula's spikes run round an arena in a room's bottom right quarter: none in the rooms whose arena is in
        // their middle (the Tower of Hera's, Ganon's Tower's top: over the pit)
        Game.Rules.Bosses.MothulaNoSpikes = r => r == HeraRoom || r == GanonsTowerTopRoom;
        // the Swamp Palace's arena all water: any boss there goes through it as Arrghus does (the game: water walls)
        Game.Rules.Bosses.BossesWade = r => r == SwampRoom;
        // each boss in its own room's sprite colors (the room's palette sets them: Moldorm red in the Tower of Hera only)
        var homes = new Dictionary<int, int>();
        foreach (var (place, p) in kPlaces)
            if (bosses.TryGetValue(place, out var b) && kHomes.TryGetValue(b, out int home) && home != p.Room)
                homes[p.Room] = home;
        Game.Rules.Bosses.SpriteColorsOf = r => homes.TryGetValue((int)r, out int h) ? (RoomId)h : null;
        foreach (var (place, (room, shellX, shellY, clear, extra, dy, dx)) in kPlaces)
        {
            if (!bosses.TryGetValue(place, out var boss) || !kBosses.TryGetValue(boss, out var data))
                continue;
            s_before[room] = Game.World.Rooms[(RoomId)room].Definition;
            var def = Game.World.Rooms[(RoomId)room].Definition;
            def.Sprites.Clear();
            // the boss moved to the arena (its cells, the other bits kept), then the room's own sprites (Ganon's Tower)
            var b = data.Sprites;
            for (int i = 0; i + 2 < b.Length; i += 3)
                def.Sprites.Add(RoomSprite.FromStored((byte)(b[i] & 0xE0 | Math.Clamp((b[i] & 31) + dy, 0, 31)),
                                               (byte)(b[i + 1] & 0xE0 | Math.Clamp((b[i + 1] & 31) + dx, 0, 31)), b[i + 2]));
            var e = extra == null ? Array.Empty<byte>() : room == 28 && boss == "Arrghus" ? extra.Take(6).ToArray() : extra;
            if (room == SkullWoodsRoom)
                e = new byte[] { 0x16, 0xE7, 0x07 };   // the room's moving floor, whatever boss is there
            for (int i = 0; i + 2 < e.Length; i += 3)
                def.Sprites.Add(RoomSprite.FromStored(e[i], e[i + 1], e[i + 2]));
            def.SortsSpritesByFloor = false;
            def.Header[3] = world?.Rooms.GetValueOrDefault(room) is { Length: > 0 } own ? own[0] : data.Graphics;   // (its sets may be others)
            if (boss == "Trinexx" && room != (int)TrinexxRoom)
            {
                AddShell(def, shellX, shellY - 2, clear, TrinexxShell);
                def.Header[0] = 0x60;
                def.Header[4] = 0x04;
            }
            if (boss == "Kholdstare" && room != (int)KholdstareRoom)
            {
                AddShell(def, shellX, shellY, clear, KholdstareShell);
                def.Header[0] = 0xE0;
                def.Header[4] = 0x01;
            }
            if (boss != "Trinexx" && room == (int)TrinexxRoom)
                def.Objects[1].RemoveAll(o => ObjectId(o) == TrinexxShell);
            if (boss != "Kholdstare" && room == (int)KholdstareRoom)
                def.Objects[1].RemoveAll(o => ObjectId(o) == KholdstareShell);
            Game.World.Rooms[(RoomId)room].Set(def);
        }
        // the shells in their own rooms' graphics (the Enemizer's DMATrinexx and DMAKholdstare: their tiles only, moved
        // where the room uses them for its own floor or walls)
        InTheGamesTable(() =>
        {
            if (kPlaces.Any(p => p.Value.Room != (int)TrinexxRoom && bosses.GetValueOrDefault(p.Key) == "Trinexx"))
                Game.World.Rooms.ShowObjectFrom((RoomSpecialObject)(TrinexxShell & 0x7f), TrinexxRoom);
            if (kPlaces.Any(p => p.Value.Room != (int)KholdstareRoom && bosses.GetValueOrDefault(p.Key) == "Kholdstare"))
                Game.World.Rooms.ShowObjectFrom((RoomSpecialObject)(KholdstareShell & 0x7f), KholdstareRoom);
        });
    }

    // Triforge up to 1.0.8 moves the shells' tiles, and puts them back, in the game's own table only: it stops when another
    // mod has put one of its own in its place (Open Dungeons does, for the rooms it joins). The game's is there meanwhile;
    // what the other mod changed in its own comes back over it.
    private static void InTheGamesTable(Action change)
    {
        const string Table = "kPredefinedTileData";
        var assets = Game.Data.Assets;
        byte[] theirs = assets.Get(Table);
        assets.Restore(Table);
        byte[] before = assets.Get(Table);
        try
        {
            change();
        }
        finally
        {
            byte[] now = assets.Get(Table);
            for (int i = 0; i < Math.Min(theirs.Length, now.Length); i++)
                if (theirs[i] == before[i])
                    theirs[i] = now[i];
            if (!theirs.AsSpan().SequenceEqual(now))
                assets.Replace(Table, theirs);
        }
    }

    // a subtype 3 object on the room's upper layer (its other objects taken away for some rooms); the upper layer's
    // floor empty as the Enemizer has it (15), the room's own floor kept (the Enemizer's 0 left some rooms' corners,
    // drawn in the color of their own floor, standing out: Thieves' Town's)
    private static void AddShell(RoomDefinition def, int x, int y, bool clear, int id)
    {
        def.Floor2 = 15;
        if (clear)
            def.Objects[1].Clear();
        def.Objects[1].Add(RoomObject.FromStored((byte)((x << 2) & 0xFC | id & 3), (byte)((y << 2) & 0xFC | (id >> 2) & 3), (byte)(0xF0 | (id >> 4) & 0x0F)));
    }

    private static int ObjectId(RoomObject o) =>
        o.B0 >= 0xFC ? (o.B2 & 0x3F) + 0x100
        : o.B2 >= 0xF8 ? 0xF00 | (o.B2 & 0x0F) << 4 | (o.B1 & 3) << 2 | o.B0 & 3
        : o.B2;
}
