// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>Lists the ROM is written with.</summary>
internal static class RomLists
{
    /// <summary>What the enemies leave: seven packs of eight, then what the others give.</summary>
    public static readonly byte[] Prizes =
    [
        0xD8, 0xD8, 0xD8, 0xD8, 0xD9, 0xD8, 0xD8, 0xD9, 0xDA, 0xD9, 0xDA, 0xDB, 0xDA, 0xD9, 0xDA, 0xDA, 0xE0, 0xDF, 0xDF, 0xDA, 0xE0, 0xDF, 0xD8, 0xDF, 0xDC,
        0xDC, 0xDC, 0xDD, 0xDC, 0xDC, 0xDE, 0xDC, 0xE1, 0xD8, 0xE1, 0xE2, 0xE1, 0xD8, 0xE1, 0xE2, 0xDF, 0xD9, 0xD8, 0xE1, 0xDF, 0xDC, 0xD9, 0xD8, 0xD8, 0xE3,
        0xE0, 0xDB, 0xDE, 0xD8, 0xDB, 0xE2, 0xD9, 0xDA, 0xDB, 0xD9, 0xDB, 0xD9, 0xDB,
    ];

    /// <summary>What is dug.</summary>
    public static readonly byte[] Digs =
    [
        0xB2, 0xD8, 0xD8, 0xD8, 0xD8, 0xD8, 0xD8, 0xD8, 0xD8, 0xD9, 0xD9, 0xD9, 0xD9, 0xD9, 0xDA, 0xDA, 0xDA, 0xDA, 0xDA, 0xDB, 0xDB, 0xDB, 0xDB, 0xDB, 0xDC,
        0xDC, 0xDC, 0xDC, 0xDC, 0xDD, 0xDD, 0xDD, 0xDD, 0xDD, 0xDE, 0xDE, 0xDE, 0xDE, 0xDE, 0xDF, 0xDF, 0xDF, 0xDF, 0xDF, 0xE0, 0xE0, 0xE0, 0xE0, 0xE0, 0xE1,
        0xE1, 0xE1, 0xE1, 0xE1, 0xE2, 0xE2, 0xE2, 0xE2, 0xE2, 0xE3, 0xE3, 0xE3, 0xE3, 0xE3,
    ];

    /// <summary>What falls out of the trees Link runs into.</summary>
    public static readonly byte[] Bonks =
    [
        0x79, 0xE3, 0x79, 0xAC, 0xAC, 0xE0, 0xDC, 0xAC, 0xE3, 0xE3, 0xDA, 0xE3, 0xDA, 0xD8, 0xAC, 0xAC, 0xE3, 0xD8, 0xE3, 0xE3, 0xE3, 0xE3, 0xE3, 0xE3, 0xDC,
        0xDB, 0xE3, 0xDA, 0x79, 0x79, 0xE3, 0xE3, 0xDA, 0x79, 0xAC, 0xAC, 0x79, 0xE3, 0x79, 0xAC, 0xAC, 0xE0, 0xDC, 0xE3, 0x79, 0xDE, 0xE3, 0xAC, 0xDB, 0x79,
        0xE3, 0xD8, 0xAC, 0x79, 0xE3, 0xDB, 0xDB, 0xE3, 0xE3, 0x79, 0xD8, 0xDD,
    ];

    /// <summary>Where each of them is in the ROM, in the same order.</summary>
    public static readonly int[] BonkPlaces =
    [
        0x4cf6c, 0x4cfba, 0x4cfe0, 0x4cffb, 0x4d018, 0x4d01b, 0x4d028, 0x4d03c, 0x4d059, 0x4d07a, 0x4d09e, 0x4d0a8, 0x4d0ab, 0x4d0ae, 0x4d0be, 0x4d0dd, 0x4d16a,
        0x4d1e5, 0x4d1ee, 0x4d20b, 0x4cbbf, 0x4cbbf, 0x4cc17, 0x4cc1a, 0x4cc4a, 0x4cc4d, 0x4cc53, 0x4cc69, 0x4cc6f, 0x4cc7c, 0x4ccef, 0x4cd51, 0x4cdc0, 0x4cdc3,
        0x4cdc6, 0x4ce37, 0x4d2de, 0x4d32f, 0x4d355, 0x4d367, 0x4d384, 0x4d387, 0x4d397, 0x4d39e, 0x4d3ab, 0x4d3ae, 0x4d3d1, 0x4d3d7, 0x4d3f8, 0x4d416, 0x4d420,
        0x4d423, 0x4d42d, 0x4d449, 0x4d48c, 0x4d4d9, 0x4d4dc, 0x4d4e3, 0x4d504, 0x4d507, 0x4d55e, 0x4d56a,
    ];

    /// <summary>The room of the waterfall's fairy, with her chests.</summary>
    public static readonly byte[] Waterfall =
    [
        0xE1, 0x00, 0x10, 0xAC, 0x0D, 0x29, 0x9A, 0x01, 0x58, 0x98, 0x0F, 0x11, 0xB1, 0x61, 0xFC, 0x4D, 0x81, 0x20, 0xDA, 0x02, 0x2C, 0xE1, 0x61, 0xFC, 0xBE,
        0x81, 0x61, 0xB1, 0x62, 0x54, 0xDA, 0x02, 0xFD, 0x8D, 0x83, 0x44, 0xE1, 0x62, 0xFD, 0x1E, 0x83, 0x31, 0xA5, 0xC9, 0x31, 0xA4, 0x69, 0x31, 0xC0, 0x22,
        0x4D, 0xA4, 0x69, 0x31, 0xC6, 0xF9, 0x49, 0xC6, 0xF9, 0x10, 0x99, 0xA0, 0x5C, 0x99, 0xA2, 0x0B, 0x98, 0x60, 0x0D, 0xE8, 0xC0, 0x55, 0xE8, 0xC0, 0x0B,
        0x92, 0x00, 0x73, 0x98, 0x60, 0xFE, 0x69, 0x00, 0x98, 0xA3, 0x61, 0xFE, 0x6B, 0x81, 0xFE, 0xAB, 0x85, 0xA9, 0xC8, 0x61, 0xFE, 0xAE, 0x81, 0xFF, 0x69,
        0x02, 0xD8, 0xA3, 0x62, 0xFF, 0x6B, 0x83, 0xFF, 0x2B, 0x87, 0xC9, 0xC8, 0x62, 0xFF, 0x2E, 0x83, 0xFE, 0xA1, 0x00, 0xAA, 0x21, 0x61, 0xFE, 0xA6, 0x81,
        0xFF, 0x21, 0x02, 0xCA, 0x21, 0x62, 0xFF, 0x26, 0x83, 0xBB, 0x23, 0xFA, 0xC3, 0x23, 0xFA, 0xBB, 0x2B, 0xFA, 0xC3, 0x2B, 0xFA, 0xBB, 0x53, 0xFA, 0xC3,
        0x53, 0xFA, 0xB0, 0xA0, 0x3D, 0x98, 0x13, 0xC0, 0x98, 0x52, 0xC0, 0x88, 0x00, 0x60, 0x90, 0x00, 0x60, 0xE8, 0x00, 0x60, 0xF0, 0x00, 0x60, 0x98, 0xCA,
        0xC0, 0xD8, 0xCA, 0xC0, 0xD8, 0x13, 0xC0, 0xD8, 0x52, 0xC0, 0xFC, 0xBD, 0x85, 0xFD, 0x1D, 0x87, 0xFF, 0xFF, 0xFF, 0xFF, 0xF0, 0xFF, 0x80, 0x2E, 0x61,
        0x0E, 0x81, 0x0E, 0xFF, 0xFF,
    ];

    public static readonly Dictionary<string, int[]> Music = new()
    {
        ["Eastern Palace - Prize"] = [0x1559a],
        ["Desert Palace - Prize"] = [0x1559b, 0x1559c, 0x1559d, 0x1559e],
        ["Tower of Hera - Prize"] = [0x155c5, 0x1107a, 0x10b8c],
        ["Palace of Darkness - Prize"] = [0x155b8],
        ["Swamp Palace - Prize"] = [0x155b7],
        ["Thieves' Town - Prize"] = [0x155c6],
        ["Skull Woods - Prize"] = [0x155ba, 0x155bb, 0x155bc, 0x155bd, 0x15608, 0x15609, 0x1560a, 0x1560b],
        ["Ice Palace - Prize"] = [0x155bf],
        ["Misery Mire - Prize"] = [0x155b9],
        ["Turtle Rock - Prize"] = [0x155c7, 0x155a7, 0x155aa, 0x155ab],
    };

    /// <summary>The tiles that fly: how fast, where each is.</summary>
    public static readonly (byte Speed, byte[] At)[] FlyingTiles =
    [
        (0xe0, [1,5, 3,4, 5,3, 7,3, 3,2, 7,5, 6,4, 2,6, 5,6, 5,5, 8,2, 3,5, 8,6, 5,2, 3,3, 5,4]),
        (0xe0, [3,4, 2,3, 6,2, 6,4, 2,2, 5,2, 6,3, 2,4, 7,2, 3,6, 4,8, 8,7, 7,6, 7,8, 5,6, 7,7, 4,6, 4,7, 8,6]),
        (0xe0, [1,5, 4,4, 3,4, 6,2, 8,4, 1,2, 8,5, 7,5, 1,3, 6,5, 6,4, 1,4, 4,5, 4,2, 2,3, 7,2, 8,2, 8,3, 4,3, 6,3]),
        (0xe0, [2,2, 5,4, 3,2, 2,4, 5,2, 2,3, 1,2, 5,3, 3,6, 6,6, 7,8, 8,6, 6,7, 3,8, 4,8, 3,7, 6,8, 7,6, 7,7, 8,8]),
        (0xe0, [1,2, 2,3, 5,2, 7,2, 6,3, 7,4, 2,4, 5,4, 6,2, 3,2, 5,3, 7,3, 7,6, 4,8, 2,7, 6,7, 4,6, 8,8, 8,7, 3,8, 3,6, 6,8]),
        (0xe0, [4,1, 6,2, 2,3, 4,3, 3,4, 4,5, 5,6, 3,7, 1,4, 2,5, 5,1, 6,3, 2,2, 7,4, 5,4, 4,4, 6,5, 3,6, 5,7, 3,1, 3,5, 5,5]),
        (0xe0, [3,3, 5,7, 6,4, 2,6, 5,3, 3,7, 6,6, 2,4, 7,2, 2,5, 4,7, 5,1, 4,2, 6,5, 6,1, 4,3, 8,2]),
        (0xe0, [6,7, 8,6, 5,5, 5,3, 8,2, 3,6, 4,8, 7,8, 8,4, 6,2, 2,7, 3,8, 4,5, 5,4, 7,2, 8,7, 8,8, 8,3, 5,8, 2,8, 5,2, 8,5]),
        (0xe0, [2,2, 7,6, 7,2, 2,6, 3,3, 6,7, 6,3, 3,7, 2,3, 5,6, 7,3, 4,6, 2,5, 6,6, 7,5, 3,6, 4,5, 5,7, 5,5, 4,7, 3,2, 6,2]),
        (0xe0, [1,2, 3,3, 4,1, 3,5, 5,8, 6,7, 5,2, 7,2, 1,3, 2,7, 5,5, 5,3, 3,2, 4,3, 7,3, 2,3, 4,2, 3,8, 4,8, 6,3]),
        (0xe0, [3,7, 4,5, 5,4, 5,6, 3,3, 2,2, 3,2, 7,3, 6,7, 4,6, 6,3, 7,2, 2,3, 4,4, 3,6, 6,2, 6,6, 5,5]),
        (0xe0, [6,2, 5,1, 4,1, 3,1, 2,2, 2,6, 3,7, 4,7, 5,7, 6,6, 2,3, 6,5, 3,4, 5,4, 4,4, 4,0, 4,2, 4,3, 4,5, 4,6, 4,8]),
        (0xe0, [2,1, 6,3, 6,5, 4,6, 2,2, 6,6, 2,3, 3,5, 3,2, 3,3, 6,2, 5,5, 1,2, 3,6, 7,5, 7,1, 4,5, 8,2, 5,6, 2,5, 7,3, 7,2]),
        (0xe0, [8,3, 2,3, 5,7, 2,4, 8,4, 4,6, 6,6, 8,2, 2,2, 5,2, 7,1, 3,1, 3,5, 6,1, 7,5, 4,1]),
        (0xe0, [3,1, 5,2, 4,7, 2,5, 7,1, 7,5, 8,4, 1,2, 2,1, 1,4, 5,7, 6,1, 6,6, 4,2, 8,3, 1,3, 3,6, 8,2]),
        (0xe0, [5,8, 4,8, 3,8, 2,8, 1,7, 5,6, 4,6, 3,6, 2,6, 1,5, 7,7, 8,6, 7,5, 3,4, 3,3, 2,2, 3,1, 5,4, 5,3, 6,2]),
        (0xe0, [3,1, 6,4, 7,6, 8,3, 1,4, 3,7, 3,4, 2,2, 5,2, 6,1, 6,5, 6,7, 2,6, 7,2, 8,5, 1,3, 1,5, 4,2, 3,5, 4,6, 8,4, 5,6]),
        (0xe0, [3,7, 4,7, 5,7, 3,4, 4,4, 5,4, 3,1, 4,1, 5,1, 2,2, 6,6, 6,2, 2,6, 1,3, 7,5, 7,3, 1,5, 1,4, 6,5, 7,4, 2,5]),
        (0xe0, [2,7, 7,7, 1,3, 3,1, 8,3, 1,6, 4,5, 5,3, 1,4, 6,1, 6,4, 8,6, 3,4, 7,5, 4,1, 5,5, 2,2, 2,5, 7,2, 5,1, 4,3, 8,4]),
        (0xe0, [1,3, 2,5, 3,6, 5,5, 7,5, 7,2, 5,3, 3,2, 2,4, 1,5, 5,4, 6,2, 7,4, 8,1, 8,4, 4,2, 9,2, 2,3, 4,6, 9,3, 7,3, 6,6]),
        (0xe0, [5,1, 6,0, 7,2, 5,4, 4,4, 4,1, 3,5, 5,6, 3,2, 6,6, 7,5, 6,1, 4,8, 3,3, 5,7, 3,8, 2,7, 6,4, 4,0, 3,6, 7,3, 4,6]),
        (0xe0, [7,3, 7,4, 3,3, 3,4, 5,5, 5,6, 5,7, 4,6, 4,7, 6,7, 6,6, 8,6, 8,7, 8,8, 2,8, 2,7, 2,6, 2,1, 3,1, 7,1, 8,1, 5,8]),
        (0xe0, [2,1, 3,1, 6,2, 7,2, 6,3, 3,2, 3,3, 3,5, 4,5, 5,5, 2,6, 2,7, 1,7, 2,8, 1,8, 3,7, 4,7, 3,8]),
        (0xe0, [3,1, 5,3, 4,4, 4,6, 5,7, 6,8, 4,8, 6,6, 3,3, 5,1, 4,5, 3,2, 4,7, 4,1, 5,8, 5,2, 3,4, 5,6, 5,4]),
        (0xe0, [3,1, 4,2, 5,3, 4,4, 4,6, 5,7, 6,8, 4,8, 6,6, 3,3, 5,1, 4,5, 3,2, 4,3, 5,4, 5,6, 4,7, 5,8, 3,4, 5,2, 4,1]),
        (0xe0, [1,4, 1,5, 1,6, 1,7, 2,7, 3,7, 4,7, 5,6, 6,5, 7,4, 7,3, 7,2, 7,1, 6,1, 5,1, 4,1, 3,2, 2,3, 3,5, 4,4, 5,3]),
        (0xe0, [2,2, 7,2, 2,3, 7,3, 1,7, 8,7, 3,2, 6,2, 2,6, 7,6, 3,3, 6,3, 2,7, 7,7, 4,5, 5,7, 5,5, 4,7, 4,6, 5,6, 2,5, 7,5]),
        (0xe0, [2,7, 7,4, 6,1, 3,7, 2,4, 5,6, 4,2, 5,4, 3,6, 7,1, 3,3, 6,4, 4,6, 4,3, 6,2, 3,4, 6,5, 5,2, 4,5, 4,4, 5,3, 5,5]),
        (0xe0, [4,1, 2,3, 3,5, 5,6, 7,6, 7,3, 2,8, 3,2, 1,7, 1,4, 6,2, 8,5, 7,8, 4,6, 8,7, 5,1, 2,6, 8,4, 1,5, 6,5]),
        (0xe0, [1,8, 8,1, 8,2, 1,4, 7,1, 5,8, 7,3, 2,4, 6,2, 5,7, 6,4, 2,5, 5,3, 4,7, 5,5, 3,6, 4,4, 2,7, 4,6, 3,5]),
        (0xe0, [5,6, 6,4, 4,3, 3,1, 2,6, 5,3, 6,6, 6,1, 3,0, 4,7, 2,4, 3,8, 6,0, 3,7, 3,3]),
        (0xe0, [2,7, 2,6, 2,5, 2,4, 2,3, 2,2, 3,2, 4,2, 5,2, 6,2, 7,2, 7,3, 7,4, 7,5, 7,6, 7,7, 6,7, 5,7, 4,7, 3,7, 4,5, 5,4]),
        (0xe0, [4,2, 2,2, 7,5, 5,4, 3,2, 4,5, 4,7, 7,7, 2,7, 2,4, 7,2, 2,5, 5,7, 7,4, 5,2, 6,2, 3,7, 2,3, 7,6, 6,7, 7,3, 2,6]),
        (0xe0, [1,5, 7,5, 4,2, 3,5, 5,5, 4,3, 2,4, 6,4, 5,3, 2,5, 6,5, 3,3, 4,5, 5,4, 3,4, 4,4]),
        (0xe0, [4,2, 3,3, 4,3, 5,3, 6,5, 5,6, 6,6, 7,6, 3,6, 2,6, 2,5, 1,6]),
        (0xe0, [4,4, 5,4, 3,3, 6,5, 6,3, 3,5, 4,2, 5,6, 5,2, 4,6, 2,2, 7,7, 7,2, 2,7, 2,4, 7,5, 7,4, 2,5, 4,3, 5,5, 5,3, 4,5]),
        (0xe0, [7,2, 7,4, 7,5, 7,7, 6,3, 6,5, 5,2, 5,3, 5,4, 5,5, 5,6, 4,2, 4,3, 4,4, 4,5, 4,6, 3,3, 3,5, 2,2, 2,4, 2,5, 2,7]),
        (0xe0, [4,8, 3,6, 4,4, 5,2, 3,1, 4,3, 6,2, 4,1, 3,3, 5,4, 3,5, 4,7, 6,1, 3,8, 5,7, 3,2, 4,6, 3,4, 5,1]),
        (0xe0, [4,6, 6,4, 2,4, 3,7, 4,3, 5,7, 3,2, 5,4, 3,5, 5,5, 4,2, 6,3, 4,7, 3,4, 7,3, 4,5, 4,4]),
        (0xe0, [5,7, 6,7, 7,7, 1,3, 2,3, 3,3, 5,5, 6,5, 7,5, 1,7, 2,7, 3,7, 5,3, 6,3, 7,3, 3,4, 2,5, 1,6, 5,4, 5,6]),
    ];

    /// <summary>What one starts with: where the save keeps it, what it writes.</summary>
    public static readonly Dictionary<Thing, (int At, byte Value)> Held = new()
    {
        [Thing.BookOfMudora] = (0x34e, 0x1), [Thing.Hammer] = (0x34b, 0x1), [Thing.BugCatchingNet] = (0x34d, 0x1), [Thing.Hookshot] = (0x342, 0x1),
        [Thing.MagicMirror] = (0x353, 0x2), [Thing.Cape] = (0x352, 0x1), [Thing.Lamp] = (0x34a, 0x1), [Thing.MoonPearl] = (0x357, 0x1),
        [Thing.CaneOfSomaria] = (0x350, 0x1), [Thing.CaneOfByrna] = (0x351, 0x1), [Thing.FireRod] = (0x345, 0x1), [Thing.IceRod] = (0x346, 0x1),
        [Thing.Bombos] = (0x347, 0x1), [Thing.Ether] = (0x348, 0x1), [Thing.Quake] = (0x349, 0x1),
    };

    /// <summary>The same, for what is one bit among others.</summary>
    public static readonly Dictionary<Thing, (int At, byte Bit)> Marked = new()
    {
        [Thing.GreenPendant] = (0x374, 0x4), [Thing.RedPendant] = (0x374, 0x1), [Thing.BluePendant] = (0x374, 0x2), [Thing.Crystal1] = (0x37a, 0x2),
        [Thing.Crystal2] = (0x37a, 0x10), [Thing.Crystal3] = (0x37a, 0x40), [Thing.Crystal4] = (0x37a, 0x20), [Thing.Crystal5] = (0x37a, 0x4),
        [Thing.Crystal6] = (0x37a, 0x1), [Thing.Crystal7] = (0x37a, 0x8), [Thing.BigKeyEasternPalace] = (0x367, 0x20),
        [Thing.CompassEasternPalace] = (0x365, 0x20), [Thing.MapEasternPalace] = (0x369, 0x20), [Thing.BigKeyDesertPalace] = (0x367, 0x10),
        [Thing.CompassDesertPalace] = (0x365, 0x10), [Thing.MapDesertPalace] = (0x369, 0x10), [Thing.BigKeyTowerOfHera] = (0x366, 0x20),
        [Thing.CompassTowerOfHera] = (0x364, 0x20), [Thing.MapTowerOfHera] = (0x368, 0x20), [Thing.BigKeyHyruleCastle] = (0x367, 0xc0),
        [Thing.CompassHyruleCastle] = (0x365, 0xc0), [Thing.MapHyruleCastle] = (0x369, 0xc0), [Thing.BigKeyAgahnimsTower] = (0x367, 0x8),
        [Thing.CompassAgahnimsTower] = (0x365, 0x8), [Thing.MapAgahnimsTower] = (0x369, 0x8), [Thing.BigKeyPalaceOfDarkness] = (0x367, 0x2),
        [Thing.CompassPalaceOfDarkness] = (0x365, 0x2), [Thing.MapPalaceOfDarkness] = (0x369, 0x2), [Thing.BigKeyThievesTown] = (0x366, 0x10),
        [Thing.CompassThievesTown] = (0x364, 0x10), [Thing.MapThievesTown] = (0x368, 0x10), [Thing.BigKeySkullWoods] = (0x366, 0x80),
        [Thing.CompassSkullWoods] = (0x364, 0x80), [Thing.MapSkullWoods] = (0x368, 0x80), [Thing.BigKeySwampPalace] = (0x367, 0x4),
        [Thing.CompassSwampPalace] = (0x365, 0x4), [Thing.MapSwampPalace] = (0x369, 0x4), [Thing.BigKeyIcePalace] = (0x366, 0x40),
        [Thing.CompassIcePalace] = (0x364, 0x40), [Thing.MapIcePalace] = (0x368, 0x40), [Thing.BigKeyMiseryMire] = (0x367, 0x1),
        [Thing.CompassMiseryMire] = (0x365, 0x1), [Thing.MapMiseryMire] = (0x369, 0x1), [Thing.BigKeyTurtleRock] = (0x366, 0x8),
        [Thing.CompassTurtleRock] = (0x364, 0x8), [Thing.MapTurtleRock] = (0x368, 0x8), [Thing.BigKeyGanonsTower] = (0x366, 0x4),
        [Thing.CompassGanonsTower] = (0x364, 0x4), [Thing.MapGanonsTower] = (0x368, 0x4),
    };

    /// <summary>The same, and what the menu remembers of it.</summary>
    public static readonly Dictionary<Thing, (int At, byte Value, int Seen, byte Bit)> Both = new()
    {
        [Thing.Flippers] = (0x356, 0x1, 0x379, 0x2), [Thing.PegasusBoots] = (0x355, 0x1, 0x379, 0x4), [Thing.Shovel] = (0x34c, 0x1, 0x38c, 0x4),
        [Thing.Flute] = (0x34c, 0x2, 0x38c, 0x2), [Thing.ActivatedFlute] = (0x34c, 0x3, 0x38c, 0x1), [Thing.Mushroom] = (0x344, 0x1, 0x38c, 0x28),
        [Thing.MagicPowder] = (0x344, 0x2, 0x38c, 0x10), [Thing.BlueBoomerang] = (0x341, 0x1, 0x38c, 0x80), [Thing.RedBoomerang] = (0x341, 0x2, 0x38c, 0x40),
    };

    /// <summary>Where the keys are counted.</summary>
    public static readonly Dictionary<Thing, int[]> Keys = new()
    {
        [Thing.SmallKeyEasternPalace] = [0x37e], [Thing.SmallKeyDesertPalace] = [0x37f], [Thing.SmallKeyTowerOfHera] = [0x386],
        [Thing.SmallKeyAgahnimsTower] = [0x380], [Thing.SmallKeyPalaceOfDarkness] = [0x382], [Thing.SmallKeyThievesTown] = [0x387],
        [Thing.SmallKeySkullWoods] = [0x384], [Thing.SmallKeySwampPalace] = [0x381], [Thing.SmallKeyIcePalace] = [0x385], [Thing.SmallKeyMiseryMire] = [0x383],
        [Thing.SmallKeyTurtleRock] = [0x388], [Thing.SmallKeyGanonsTower] = [0x389], [Thing.SmallKeyUniversal] = [0x38b],
        [Thing.SmallKeyHyruleCastle] = [0x37c, 0x37d],
    };

    /// <summary>What a bottle holds.</summary>
    public static readonly Dictionary<Thing, byte> Bottles = new()
    {
        [Thing.Bottle] = 2, [Thing.BottleRedPotion] = 3, [Thing.BottleGreenPotion] = 4, [Thing.BottleBluePotion] = 5, [Thing.BottleFairy] = 6,
        [Thing.BottleBee] = 7, [Thing.BottleGoodBee] = 8,
    };

    /// <summary>How many rupees.</summary>
    public static readonly Dictionary<Thing, int> Rupees = new()
    {
        [Thing.Rupee1] = 1, [Thing.Rupees5] = 5, [Thing.Rupees20] = 20, [Thing.Rupees50] = 50, [Thing.Rupees100] = 100, [Thing.Rupees300] = 300,
    };

    /// <summary>How many more bombs one can have.</summary>
    public static readonly Dictionary<Thing, int> BombRoom = new()
    {
        [Thing.BombUpgrade5] = 5, [Thing.BombUpgrade10] = 10, [Thing.BombUpgrade50] = 50,
    };

    /// <summary>How many more arrows.</summary>
    public static readonly Dictionary<Thing, int> ArrowRoom = new()
    {
        [Thing.ArrowUpgrade5] = 5, [Thing.ArrowUpgrade10] = 10, [Thing.ArrowUpgrade70] = 70,
    };

    /// <summary>How many bombs.</summary>
    public static readonly Dictionary<Thing, int> Bombs = new()
    {
        [Thing.SingleBomb] = 1, [Thing.Bombs3] = 3, [Thing.Bombs10] = 10,
    };

    /// <summary>How many arrows.</summary>
    public static readonly Dictionary<Thing, int> Arrows = new()
    {
        [Thing.SingleArrow] = 1, [Thing.Arrows10] = 10,
    };
}
