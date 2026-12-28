using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The inverted world in the game (Archipelago's Rom.py set_inverted_mode and z3randomizer's inverted code, MIT): Link
/// starts in the dark world (Link's house where the bomb shop is), the doors, exits, starting points, the flute's
/// places, the holes and the warps under rocks of the inverted world, its overworld tiles (invertedmaps.asm, by
/// <see cref="InvertedMaps"/>). The game's tables are changed in place and put back before another seed.
/// Rom.py's addresses are the Japanese ROM's: here each one is the game's table and place it writes.
/// </summary>
internal static class Inverted
{
    private static readonly Dictionary<string, byte[]> s_saved = new();
    private static readonly List<(int Area, int X, int Y)> s_tiles = new();
    private static readonly HashSet<int> s_secretAreas = new();
    private static readonly List<(int Set, SpriteSheetId? Sheet)> s_spriteSets = new();
    private static bool s_on, s_holeTiles;
    private static IDisposable s_startingPoint;   // the dark sanctuary's start (a seed's)
    private static int s_warpTile = -1;

    // ---- the game's tables, changed in place (their bytes before kept once) -----------------------------------------
    private static byte[] Table(string asset)
    {
        var a = Game.Data.Assets.Get(asset);
        s_saved.TryAdd(asset, (byte[])a.Clone());
        return a;
    }

    private static void Set8(string asset, int i, int v)
    {
        var a = Table(asset);
        a[i] = (byte)v;
        Game.Data.Assets.Replace(asset, a);
    }

    private static void Set16(string asset, int i, int v)
    {
        var a = Table(asset);
        a[i * 2] = (byte)v;
        a[i * 2 + 1] = (byte)(v >> 8);
        Game.Data.Assets.Replace(asset, a);
    }

    private static void Append(string asset, params byte[] bytes)
    {
        var a = Table(asset);
        Game.Data.Assets.Replace(asset, a.Concat(bytes).ToArray());
    }

    // An exit's row (Rom.py's 13 values: room, area, vram, scroll y x, link y x, camera y x, unknown 1 2, door 1 2).
    private static void ExitRow(int exit, params int[] v)
    {
        Set16("kExitDataRooms", exit, v[0]);
        Set8("kExitData_ScreenIndex", exit, v[1]);
        Set16("kExitData_Map16LoadSrcOff", exit, v[2]);
        Set16("kExitData_ScrollY", exit, v[3]);
        Set16("kExitData_ScrollX", exit, v[4]);
        Set16("kExitData_YCoord", exit, v[5]);
        Set16("kExitData_XCoord", exit, v[6]);
        Set16("kExitData_CameraYScroll", exit, v[7]);
        Set16("kExitData_CameraXScroll", exit, v[8]);
        Set8("kExitData_Unk1", exit, v[9]);
        Set8("kExitData_Unk3", exit, v[10]);
        Set16("kExitData_NormalDoor", exit, v[11]);
        Set16("kExitData_FancyDoor", exit, v[12]);
    }

    private static void Door(int door, int entrance) => Set8("kOverworld_Entrance_Id", door, entrance);

    // A starting point (Rom.py 0x02D8D2...: rooms, relative coords, scroll x y, player y x, camera y x, blockset,
    // floor, palace, starting bg, quadrant 1 2, door settings, entrance, music)
    private static void StartingPoint(int i, int room, byte[] relative, int scrollX, int scrollY, int playerY, int playerX,
        int cameraY, int cameraX, int blockset, int floor, int palace, int bg, int quad1, int quad2, int doorSettings,
        int entrance, int music)
    {
        Set16("kStartingPoint_rooms", i, room);
        for (int k = 0; k < 8; k++)
            Set8("kStartingPoint_relativeCoords", i * 8 + k, relative[k]);
        Set16("kStartingPoint_scrollX", i, scrollX);
        Set16("kStartingPoint_scrollY", i, scrollY);
        Set16("kStartingPoint_playerY", i, playerY);
        Set16("kStartingPoint_playerX", i, playerX);
        Set16("kStartingPoint_cameraY", i, cameraY);
        Set16("kStartingPoint_cameraX", i, cameraX);
        Set8("kStartingPoint_blockset", i, blockset);
        Set8("kStartingPoint_floor", i, floor);
        Set8("kStartingPoint_palace", i, palace);
        Set8("kStartingPoint_startingBg", i, bg);
        Set8("kStartingPoint_quadrant1", i, quad1);
        Set8("kStartingPoint_quadrant2", i, quad2);
        Set16("kStartingPoint_doorSettings", i, doorSettings);
        Set8("kStartingPoint_entrance", i, entrance);
        Set8("kStartingPoint_musicTrack", i, music);
    }

    // A flute place (Rom.py 0x02E849...: area, vram, scroll y x, link y x, camera y x, unknown 1 2)
    private static readonly string[] kBird =
    {
        "kBirdTravel_ScreenIndex", "kBirdTravel_Map16LoadSrcOff", "kBirdTravel_ScrollY", "kBirdTravel_ScrollX",
        "kBirdTravel_LinkYCoord", "kBirdTravel_LinkXCoord", "kBirdTravel_CameraYScroll", "kBirdTravel_CameraXScroll",
    };

    // "add warps under rocks" (Rom.py 0x1BC67A...): the secrets replaced (area, the game's place, the warp's place) and
    // the new lists
    private static readonly (int Area, int X, int Y, int NewX, int NewY)[] kWarpsMoved =
    {
        (0x50, 26, 20, 23, 22), (0x79, 3, 41, 10, 59), (0x4e, 45, 40, 37, 58), (0x6f, 18, 22, 25, 23), (0x7e, 8, 24, 40, 30),
    };
    private static readonly (int Area, int X, int Y)[] kWarpsNew = { (0x73, 20, 5), (0x47, 18, 13), (0x47, 15, 13) };

    // ---- applying a seed ------------------------------------------------------------------------------------------
    public static void Apply(SeedRecord seed)
    {
        foreach (var (asset, bytes) in s_saved)
            Game.Data.Assets.Replace(asset, bytes);
        s_saved.Clear();
        foreach (var (area, x, y) in s_tiles)
            Game.World.Overworld.ResetTile((AreaId)area, x, y);
        s_tiles.Clear();
        foreach (int area in s_secretAreas)
            Game.World.Secrets.Reset((AreaId)area);
        s_secretAreas.Clear();
        s_on = false;
        s_holeTiles = false;
        s_warpTile = -1;
        Game.Rules.World.Inverted = false;
        Game.Rules.World.AgahnimDoorLocked = null;
        Game.Rules.World.MirrorBonk = null;
        s_startingPoint?.Dispose();
        s_startingPoint = null;
        Game.World.Entrances.StartAtExit = null;
        Game.World.Overworld.SetTileAttributes(AreaId.TurtleRock, null);
        Game.World.Overworld.ShowGameSprite(AreaId.HyruleCastle, 0x1e, 0x25);
        Game.Texts[MessageId.StartPlaceChoiceTwo].Reset();
        Game.Texts[MessageId.StartPlaceChoiceThree].Reset();
        Game.Texts[MessageId.SignVillageOfOutcasts].Reset();
        Game.Graphics.BackgroundSheets[BackgroundSheetId.HyruleCastleArea1].Reset();
        foreach (var (set, sheet) in s_spriteSets)
        {
            var s = Game.Graphics.SpriteSets.Get(set);
            Game.Graphics.SpriteSets.Set(set, s[0], s[1], sheet, s[3]);
        }
        s_spriteSets.Clear();
        if (seed?.Rules.Start != StoryStart.Inverted)
            return;
        s_on = true;
        // the game's rules turned around (bunny, mirror, flute, barrier, pyramid, pegs...), the castle's door with the
        // crystals (Rom.py 0x180169 = 2), Turtle Rock's own tile behavior (InvertedTileAttributeLookup)
        Game.Rules.World.Inverted = true;
        Game.Rules.World.AgahnimDoorLocked = CastleDoorLocked;
        Game.Rules.World.MirrorBonk = MirrorBonk;
        // AllowStartFromSingleEntranceCave: the dark sanctuary's starting point (1) is a cave of one door, Link comes out
        // of it at the door leading there (patch_shuffled_dark_sanc); ShouldStartatExit: with the game's doors, the
        // mountain cave's start (the spawn menu's third) is outside the old man's cave (Rom.py 0x308350)
        var sanctuary = seed.DarkSanctuary;
        s_startingPoint = Game.Events.World.StartingPointLoading.Subscribe(e =>
        {
            if (e.Point != 1 || sanctuary == null)
                return;
            var (normal, fancy) = Entrances.DoorFrameOf(sanctuary[0]);
            Game.World.Entrances.SetCaveExit(new[] { sanctuary[2], sanctuary[3], sanctuary[4], sanctuary[5], sanctuary[6], sanctuary[7],
                                              sanctuary[8], sanctuary[9], sanctuary[10], sanctuary[11], normal, fancy });
            Entrances.StartBehindDoor(sanctuary[0] + 1);
        });
        Game.World.Entrances.StartAtExit = seed.Entrances == null ? choice => choice == 2 : null;
        Game.World.Overworld.SetTileAttributes(AreaId.TurtleRock, TurtleRockAttributes());
        // remove castle gate warp (Rom.py 0x09D436: the whirlpool of the castle's gate after Agahnim)
        Game.World.Overworld.HideGameSprite(AreaId.HyruleCastle, 0x1e, 0x25);
        // castle hole graphics: map16 tiles 0xE3F-0xE47 and 0x493-0x494 redrawn (Rom.py 0x0FF1C8, 0x0FA480: kMap16ToMap8;
        // the Japanese ROM's 0xE39-0xE41 and 0x490-0x491)
        int[] hole = { 0x190F, 0x190F, 0x190F, 0x194C, 0x190F, 0x194B, 0x190F, 0x195C, 0x594B, 0x194C, 0x19EE, 0x19EE, 0x194B, 0x19EE, 0x19EE,
                       0x19EE, 0x594B, 0x190F, 0x595C, 0x190F, 0x190F, 0x195B, 0x190F, 0x190F, 0x19EE, 0x19EE, 0x195C, 0x19EE, 0x19EE, 0x19EE,
                       0x19EE, 0x595C, 0x595B, 0x190F, 0x190F, 0x190F };
        for (int i = 0; i < hole.Length; i++)
            Set16("kMap16ToMap8", 0xe3f * 4 + i, hole[i]);
        int[] edge = { 0x190F, 0x196B, 0x9D04, 0x9D04, 0x196B, 0x190F, 0x9D04, 0x9D04 };
        for (int i = 0; i < edge.Length; i++)
            Set16("kMap16ToMap8", 0x493 * 4 + i, edge[i]);
        // the castle hole's graphics (Rom.py 0x00D009...: graphics sheet 73 from z3randomizer's own)
        Game.Graphics.BackgroundSheets[BackgroundSheetId.HyruleCastleArea1].ReplaceRaw(CastleHoleSheet());
        // sprite sets 1 and 28 (the castle area's), their third sheet: the bat's (Rom.py 0x00DB9D, 0x00DC09); the enemies'
        // randomizers write theirs after it
        foreach (int set in new[] { 1, 28 })
        {
            var s = Game.Graphics.SpriteSets.Get(set);
            if (s[2] != Game.Graphics.SpriteSets.Original(set)[2])
                continue;
            s_spriteSets.Add((set, s[2]));
            Game.Graphics.SpriteSets.Set(set, s[0], s[1], SpriteSheetId.GanonBat, s[3]);
        }
        // a color of the castle's area (Rom.py 0x1BE8DA: kPalette_OverworldBgAux12[55])
        Set16("kPalette_OverworldBgAux12", 55, 0x39ad);
        // the question of where to start again, in Archipelago's words
        Game.Texts[MessageId.StartPlaceChoiceTwo].Text = "[Position 00][Speed 00]>[Name]'s house[2]  Dark Chapel[Choose2]";
        Game.Texts[MessageId.StartPlaceChoiceThree].Text = "[Position 00][Speed 00]>[Name]'s house[2]  Dark Chapel[3]  Mountain Cave[Choose3]";
        // the village of outcasts' sign (Rom.py write_strings: sign_village_of_outcasts)
        Game.Texts[MessageId.SignVillageOfOutcasts].Text = "attention\nferal ducks sighted\nhiding in statues\n\nflute players beware";
        bool vanillaDoors = seed.Entrances == null;

        if (vanillaDoors)
        {
            // Agahnim's Tower and Ganon's Tower change places
            Door(0x23, 0x37);
            Door(0x36, 0x24);
            Set16("kExitDataRooms", 0x38, 0x00e0);
            Set16("kExitDataRooms", 0x25, 0x000c);
            // so do the bomb shop and Link's house
            Set8("kExitData_ScreenIndex", 0x00, 0x6c);
            Door(0x00, 0x53);
            Door(0x52, 0x01);
            // the bumper cave and the old man's cave
            Door(0x15, 0x06);
            Set16("kExitDataRooms", 0x17, 0x00f0);
            Door(0x05, 0x16);
            Set16("kExitDataRooms", 0x07, 0x00fb);
            Door(0x2d, 0x17);
            Set16("kExitDataRooms", 0x2f, 0x00eb);
            Door(0x06, 0x2e);
            Set16("kExitDataRooms", 0x08, 0x00e6);
            Door(0x16, 0x5e);
            // the fairy of Dark Death Mountain to the old man's cave
            Door(0x6f, 0x07);
            ExitRow(0x18, 0x00f1, 0x43, 0x1400, 0x0294, 0x0600, 0x02e8, 0x0678, 0x0303, 0x0685, 0x0a, 0xf6, 0x0000, 0x0000);
        }
        // the pyramid's exit, and the secret room's
        ExitRow(0x3d, 0x0003, 0x5b, 0x0b0e, 0x075a, 0x0674, 0x07a8, 0x06e8, 0x07c7, 0x06f3, 0x06, 0xfa, 0x0000, 0x0000);
        // the sanctuary's starting point is the dark one's
        StartingPoint(1, 0x112, new byte[] { 0x22, 0x22, 0x22, 0x23, 0x04, 0x04, 0x04, 0x05 }, 0x0400, 0x222e, 0x229a, 0x0480,
            0x00a5, 0x007f, 0x14, 0x00, 0xff, 0x00, 0x02, 0x00, 0x0000, 0x5a, 0x12);
        // the old man's starting point stays his house, unless the doors are shuffled
        if (vanillaDoors)
            StartingPoint(6, 0x0f1, new byte[] { 0x1f, 0x1e, 0x1f, 0x1f, 0x03, 0x02, 0x03, 0x03 }, 0x0300, 0x1f10, 0x1fc0, 0x0378,
                0x0187, 0x017f, 0x06, 0x00, 0xff, 0x00, 0x22, 0x12, 0x0000, 0x07, 0x12);
        // Hyrule Castle's starting point once Agahnim is beaten
        ExitRow(0x06, 0x0020, 0x1b, 0x00ae, 0x0610, 0x077e, 0x0672, 0x07f8, 0x067d, 0x0803, 0x00, 0xf2, 0x0000, 0x0000);
        // the flute's places in the dark world: place 2 moved, place 9 (8) by the castle
        int[] fluteAreas = { 0x43, 0x56, 0x58, 0x6c, 0x6f, 0x70, 0x7b, 0x7f, 0x1b };
        for (int i = 0; i < fluteAreas.Length; i++)
            Set16(kBird[0], i, fluteAreas[i]);
        Set16(kBird[4], 2, 0x07c8);
        Set16(kBird[5], 2, 0x01f8);
        int[] spot9 = { 0x00ae, 0x0610, 0x077e, 0x0672, 0x07f8, 0x067d, 0x0803 };
        for (int t = 0; t < spot9.Length; t++)
            Set16(kBird[t + 1], 8, spot9[t]);
        Set8("kBirdTravel_Unk1", 8, 0x00);
        Set8("kBirdTravel_Unk3", 8, 0xf2);
        // the pyramid's holes moved to the castle, and one hole more there (new pyramid hole entrance)
        int[] holePos = { 0x00be, 0x00c0, 0x013e };
        for (int i = 0; i < 3; i++)
        {
            Set16("kFallHole_Pos", 8 + i, holePos[i]);
            Set16("kFallHole_Area", 8 + i, 0x1b);
        }
        Append("kFallHole_Pos", 0x40, 0x01);
        Append("kFallHole_Area", 0x1b, 0x00);
        // (its entrance: the pyramid's, or the one the entrance shuffle gave "Inverted Pyramid Hole": address 0x180340)
        int pyramid = seed.Entrances?.Holes.FirstOrDefault(h => h.Skip(1).Contains(0x180340))?[0] ?? 0x7b;
        Append("kFallHole_Entrances", (byte)pyramid);
        // add warps under rocks (the new lists of 0x73 and 0x47 in place of the areas' own)
        foreach (var w in kWarpsMoved)
        {
            var l = Game.World.Secrets.Get((AreaId)w.Area).ToList();
            int i = l.FindIndex(s => s.X == w.X && s.Y == w.Y);
            if (i >= 0)
                l[i] = new OverworldSecret(w.NewX, w.NewY, SecretKind.Warp);
            Game.World.Secrets.Set((AreaId)w.Area, l);
            s_secretAreas.Add(w.Area);
        }
        foreach (var g in kWarpsNew.GroupBy(w => w.Area))
        {
            Game.World.Secrets.Set((AreaId)g.Key, g.Select(w => new OverworldSecret(w.X, w.Y, SecretKind.Warp)));
            s_secretAreas.Add(g.Key);
        }
        // move pyramid exit door (to the castle)
        Set16("kOverworld_Entrance_Area", 0x35, 0x1b);
        Set16("kOverworld_Entrance_Pos", 0x35, 0x06a4);
        if (vanillaDoors)
        {
            Door(0x35, 0x36);
            // the pyramid's exit, to Hyrule Castle's area as it is here
            ExitRow(0x37, 0x0010, 0x1b, 0x0418, 0x0679, 0x06b4, 0x06c6, 0x0738, 0x06e6, 0x0733, 0x07, 0xf9, 0x0000, 0x0000);
        }

        // the overworld's tiles
        foreach (var (area, tiles) in seed.Origin == SeedOrigin.Archipelago ? InvertedMaps.Tiles.Concat(InvertedMaps.Archipelagos) : InvertedMaps.Tiles)
            foreach (var (x, y, tile) in tiles)
            {
                Game.World.Overworld.SetTile((AreaId)area, x, y, tile);
                s_tiles.Add((area, x, y));
            }
        Frame();
    }

    // use new castle hole graphics (z3randomizer's data/sheet73.gfx, MIT, the game's sheet 73 with these): the hole's
    // edges drawn for z3randomizer (tiles 11, 12, 27, 28, 43, 3bpp) and tile 44 taken from the game's sheet 3 (tile 21)
    private static readonly (int Tile, byte[] Bits)[] kCastleHoleTiles =
    {
        (11, new byte[] { 0xFF, 0xDE, 0xFF, 0xED, 0xFD, 0xF1, 0xF1, 0xF1, 0xF3, 0x92, 0xBB, 0x00, 0x3F, 0x00, 0x3F, 0x00, 0x21, 0x33, 0x3F, 0x3F, 0x5E, 0xC4, 0xC0, 0xC0 }),
        (12, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xB3, 0xFF, 0x4D, 0x4D, 0x0C, 0x4C, 0x00, 0xCE, 0x00, 0x00, 0x00, 0x00, 0x4C, 0xFE, 0xBF, 0xB3, 0x31 }),
        (27, new byte[] { 0xFF, 0xFE, 0xFE, 0xFC, 0xFC, 0xE0, 0xF1, 0x90, 0xF3, 0x70, 0xFF, 0xF8, 0xFF, 0xF8, 0xFF, 0xFE, 0x01, 0x03, 0x1F, 0x7E, 0xFC, 0x78, 0x00, 0x00 }),
        (28, new byte[] { 0xFF, 0x00, 0xFF, 0xB8, 0xFF, 0xF0, 0xF7, 0xE0, 0xE7, 0xC0, 0xCF, 0x88, 0xFF, 0x70, 0xFF, 0xE3, 0x00, 0x00, 0x08, 0x18, 0x38, 0x78, 0xF0, 0x60 }),
        (43, new byte[] { 0xFF, 0x00, 0xFF, 0x31, 0xFF, 0xF3, 0xFF, 0xF3, 0xFF, 0xF7, 0xFF, 0xF7, 0xFF, 0xE3, 0xFF, 0xDF, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }),
    };

    // InvertedTileAttributeLookup: before Turtle Rock, five of the 512 kinds of tiles behave otherwise than elsewhere.
    private static byte[] TurtleRockAttributes()
    {
        var tiles = Game.Data.Assets.Get("kMap8DataToTileAttr");
        tiles[0x120] = tiles[0x124] = tiles[0x125] = tiles[0x130] = 0;
        tiles[0x135] = 0x29;
        return tiles;
    }

    private static byte[] CastleHoleSheet()
    {
        var sheet = Game.Graphics.BackgroundSheets[BackgroundSheetId.HyruleCastleArea1].OriginalRaw;
        foreach (var (tile, bits) in kCastleHoleTiles)
            bits.CopyTo(sheet, tile * 24);
        Array.Copy(Game.Graphics.BackgroundSheets[BackgroundSheetId.CaveCommon2].OriginalRaw, 21 * 24, sheet, 44 * 24, 24);
        return sheet;
    }

    // MirrorBonk (inverted.asm): in the dark world, the places the mirror from the light world bonks Link back from
    // (X1, X2, Y1, Y2: x1 < x < x2, y1 < y < y2)
    private static readonly (int X1, int X2, int Y1, int Y2)[] kBonks =
    {
        (0x0290, 0x02C8, 0x0CA8, 0x0CF8),   // Desert checkerboard cave2
        (0x05F8, 0x0A00, 0x0600, 0x0660),   // Castle Top
        (0x05B0, 0x06A0, 0x0660, 0x0830),   // Castle Top
        (0x06A0, 0x0770, 0x0660, 0x0680),   // Castle Top
        (0x0880, 0x0950, 0x0660, 0x0688),   // Castle Top
        (0x0950, 0x0A00, 0x0660, 0x0830),   // Castle Top
        (0x07B8, 0x0848, 0x08E0, 0x0970),   // Castle Bridge
        (0x02EF, 0x0321, 0x0C16, 0x0CA2),   // Desert (Mazeblock cave)
        (0x0048, 0x008F, 0x0B10, 0x0B48),
        (0x0358, 0x0440, 0x0E08, 0x0ED0),
        (0x03B8, 0x0420, 0x0ED0, 0x0FE8),
        (0x0360, 0x03C8, 0x0EC0, 0x0F20),
        (0x0C68, 0x0D00, 0x0D78, 0x0DC8),
        (0x0F40, 0x0F70, 0x0618, 0x0640),   // the entrance of the Palace of Darkness, the Eastern Palace's in the light world
        (0x0E28, 0x0E78, 0x0298, 0x02E8),
        (0x0F10, 0x0F80, 0x01F8, 0x0238),
        (0x0AA8, 0x0B90, 0x02C8, 0x0320),
        (0x0D18, 0x0D80, 0x0040, 0x0070),
        (0x0EF0, 0x0F30, 0x0120, 0x0160),
        (0x0AD0, 0x0B00, 0x0B50, 0x0B70),   // Bridge Left
        (0x0B30, 0x0B60, 0x0B50, 0x0B70),   // Bridge Right
        (0x0678, 0x06F0, 0x0010, 0x0040),   // Ether Island
        (0x02A8, 0x02E8, 0x0C90, 0x0CC0),   // Desert Checkerboard Cave3
    };

    private static bool MirrorBonk(int x, int y) =>
        ((int)Game.World.OverworldArea & 0x40) != 0 && kBonks.Any(b => x > b.X1 && x < b.X2 && y > b.Y1 && y < b.Y2);

    /// <summary>Link is before the castle's tower, not another of its doors.</summary>
    public static bool AtTowerDoor => Game.Link.X is >= 1992 and < 2088 && Game.Link.Y < 1720;

    // LockAgahnimDoors, style 2 (inverted: the castle's top door is Ganon's Tower's): shut without the tower's
    // crystals; with them, the seal breaks the first time (the door shut that frame), then it opens
    private static bool? CastleDoorLocked()
    {
        if (!AtTowerDoor)
            return false;   // (another door: open)
        if (!Game.Story.RuleHolds(StoryRule.GanonsTower))
            return true;
        if (Game.Rules.World.TowerSealBroken)
            return false;
        if (!Game.Link.IsCarrying)
            Game.Rules.World.BreakTowerSeal();
        return true;
    }

    /// <summary>The tiles that follow the story: the castle hole once Agahnim 2 opened it, the pyramid's warp tile once
    /// Agahnim is beaten (checked each frame, shown the next time the area loads).</summary>
    public static void Frame()
    {
        if (!s_on)
            return;
        bool hole = (Game.World.Areas[AreaId.Pyramid].Flags & 0x20) != 0;
        if (hole != s_holeTiles)
        {
            s_holeTiles = hole;
            foreach (var (x, y, tile) in InvertedMaps.CastleHole)
            {
                if (hole)
                    Game.World.Overworld.SetTile(AreaId.HyruleCastle, x, y, tile);
                else
                    Game.World.Overworld.ResetTile(AreaId.HyruleCastle, x, y);
                if (!hole)   // (the base tiles of the inverted world under it)
                    foreach (var (bx, by, bt) in InvertedMaps.Tiles[0x1b].Where(t => t.X == x && t.Y == y))
                        Game.World.Overworld.SetTile(AreaId.HyruleCastle, bx, by, bt);
                s_tiles.Add((0x1b, x, y));
            }
        }
        int warp = Game.Story.Progress >= StoryProgress.AgahnimBeaten ? 0x0212 : 0x0034;
        if (warp != s_warpTile)
        {
            s_warpTile = warp;
            Game.World.Overworld.SetTile(AreaId.Pyramid, InvertedMaps.PyramidWarpX, InvertedMaps.PyramidWarpY, warp);
            s_tiles.Add((0x5b, InvertedMaps.PyramidWarpX, InvertedMaps.PyramidWarpY));
        }
    }
}
