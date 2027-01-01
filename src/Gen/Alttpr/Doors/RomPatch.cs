// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
using System.Security.Cryptography;
using System.Text;

namespace Randomizer.Alttpr.Doors;

/// <summary>All that this world changes in the ROM. What is written twice at one place keeps its first rank.</summary>
internal sealed partial class RomPatch
{
    private readonly World world;
    private readonly Draws draws;
    private readonly StartingSave _save = new();
    private readonly Dictionary<int, int> _ranks = new();
    private readonly List<(int At, int[] Values)> _writes = new();

    /// <summary>The bow that is said to be the silver one.</summary>
    private Location _silverBow;

    public RomPatch(World world, Draws draws)
    {
        (this.world, this.draws) = (world, draws);
        WriteItems();
        WriteWays();
        WriteShops();
        WriteMedallions();
        if (world.Mode == "standard")
            _save.Story(0, 0, 0);
        else
        {
            _save.OpenCastleGate();
            _save.Story(2, 0x14, 1);
        }
        if (world.Mode == "inverted")
            SetInvertedMode();
        WriteRules();
        WriteDrops();
        WriteSettings();
        WriteTexts();
        Bytes(0x183000, _save.Bytes.ToArray());
        Bytes(0x7FC0, Encoding.ASCII.GetBytes("ER_0.6.3-p_None\0").Select(b => (int)b).ToArray());
        Bytes(0x180215, TitleCode());
    }

    public IEnumerable<(int At, byte[] Bytes)> Log => _writes.Select(w => (w.At, Array.ConvertAll(w.Values, v => (byte)v)));

    private void Bytes(int at, int[] values)
    {
        if (values.Length == 0)
            return;
        if (_ranks.TryGetValue(at, out int rank))
            _writes[rank] = (at, values);
        else
        {
            _ranks[at] = _writes.Count;
            _writes.Add((at, values));
        }
    }

    private void Byte(int at, int value) => Bytes(at, [value]);
    private void Flag(int at, bool on) => Bytes(at, [on ? 1 : 0]);
    private void Word(int at, int value) => Bytes(at, [value & 0xFF, value >> 8 & 0xFF]);
    private void Words(int at, int[] values) => Bytes(at, values.SelectMany(v => new[] { v & 0xFF, v >> 8 & 0xFF }).ToArray());
    private static int FromSnes(int address) => (address & 0x7F0000) >> 1 | address & 0x7FFF;

    /// <summary>Five drawings of the title screen, from all that was written.</summary>
    private int[] TitleCode()
    {
        string all = "[{" + string.Join(", ", _writes.Select(w => $"\"{w.At}\": [{string.Join(", ", w.Values)}]")) + "}]";
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(all));
        int last = hash[^4] << 24 | hash[^3] << 16 | hash[^2] << 8 | hash[^1];
        return [last >> 20 & 0x1F, last >> 15 & 0x1F, last >> 10 & 0x1F, last >> 5 & 0x1F, last & 0x1F];
    }

    private static readonly Dictionary<string, int[]> s_music = new()
    {
        ["Eastern Palace - Prize"] = [0x1559A], ["Desert Palace - Prize"] = [0x1559B, 0x1559C, 0x1559D, 0x1559E],
        ["Tower of Hera - Prize"] = [0x155C5, 0x1107A, 0x10B8C], ["Palace of Darkness - Prize"] = [0x155B8], ["Swamp Palace - Prize"] = [0x155B7],
        ["Thieves' Town - Prize"] = [0x155C6], ["Skull Woods - Prize"] = [0x155BA, 0x155BB, 0x155BC, 0x155BD, 0x15608, 0x15609, 0x1560A, 0x1560B],
        ["Ice Palace - Prize"] = [0x155BF], ["Misery Mire - Prize"] = [0x155B9], ["Turtle Rock - Prize"] = [0x155C7, 0x155A7, 0x155AA, 0x155AB],
    };

    private void WriteItems()
    {
        if (world.FindItems("Progressive Bow") is { Count: > 1 } bows)
        {
            _silverBow = draws.One(bows);
            _silverBow.Item.Code = 0x65;
        }
        int[] musics = [0x11, 0x16];
        foreach (var location in world.GetLocations())
            if (location.Address is { } at)
                Byte(at, location.Item?.Code ?? 0x5A);
            else if (location.Prize != null)
            {
                foreach (var (address, value) in location.Prize.Zip(location.Item.Prize))
                    Byte(address, value);
                int music = world.Keysanity ? draws.One(musics) : location.Item.Name.Contains("Pendant") ? 0x11 : 0x16;
                foreach (int address in s_music[location.Name])
                    Byte(address, music);
            }
        if (world.Keysanity)
            Byte(0x155C9, draws.One(musics));
        foreach (var (at, bytes) in Pots.Written(world))
            Bytes(at, bytes.Select(b => (int)b).ToArray());
    }

    // (exits that cannot be reached from another: the original corrects no offset there)
    private static readonly string[] s_plainExits =
    [
        "Eastern Palace Exit", "Tower of Hera Exit", "Thieves Town Exit", "Skull Woods Final Section Exit", "Ice Palace Exit", "Misery Mire Exit",
        "Palace of Darkness Exit", "Swamp Palace Exit", "Ganons Tower Exit", "Desert Palace Exit (North)", "Agahnims Tower Exit", "Spiral Cave Exit (Top)",
        "Superbunny Cave Exit (Bottom)", "Turtle Rock Ledge Exit (East)",
    ];

    private void WriteWays()
    {
        bool moved = world.Shuffle is not ("simple" or "restricted" or World.Vanilla);
        foreach (var exit in world.Regions.SelectMany(r => r.Exits))
            if (exit.Target is not { } way)
                continue;
            else if (exit.Out is [var room, var area, var picture, var scrollY, var scrollX, var linkY, var linkX, var viewY, var viewX, var camera1, var camera2, var door1, var door2])
            {
                Byte(0x15B8C + way, area);
                Word(0x15BDB + 2 * way, picture);
                Word(0x15C79 + 2 * way, scrollY);
                Word(0x15D17 + 2 * way, scrollX);
                Word(0x15DB5 + 2 * way, world.Shuffle != "insanity" && s_plainExits.Contains(exit.Name) ? linkY : room switch
                {
                    0x0059 when moved => 0x00F8, 0x004A when moved => 0x0640, 0x00D6 when moved => 0x0134, 0x000C => 0x00A4, _ => linkY,
                });
                Word(0x15E53 + 2 * way, linkX);
                Word(0x15EF1 + 2 * way, viewY);
                Word(0x15F8F + 2 * way, viewX);
                Byte(0x1602D + way, camera1);
                Byte(0x1607C + way, camera2);
                Word(0x160CB + 2 * way, door1);
                Word(0x16169 + 2 * way, door2);
            }
            else if (exit.Door.Hole != null)
                foreach (int address in exit.Door.Hole)
                    Byte(address, way);
            else
                Byte(0xDBB73 + exit.Door.Id, way);
        if (world.Mode != "inverted")
            return;

        // (the dark sanctuary, where a game starts)
        var sanctuary = Doors.DoorAddresses[world.Region("Inverted Dark Sanctuary").Entrances[0].Name];
        Byte(0x180241, 1);
        Byte(0x180248, sanctuary.Id + 1);
        Word(0x180250, sanctuary.Out[0]);
        Byte(0x180252, sanctuary.Out[1]);
        Words(0x180253, sanctuary.Out[2..9]);
        Bytes(0x180262, [sanctuary.Out[9], sanctuary.Out[10], 0]);
    }

    private void WriteShops()
    {
        var shops = world.Shops.Where(s => s.Replaceable && s.Active).ToList();
        var (keepers, wares) = (new List<int>(), new List<int>());
        for (int i = 0, saved = 0; i < shops.Count; i++)
        {
            int number = i == shops.Count - 1 ? 0xFF : i;
            keepers.AddRange(shops[i].Bytes(number, saved));
            saved += shops[i].Type == ShopType.TakeAny ? 1 : shops[i].Count;
            foreach (var ware in shops[i].Wares.TakeWhile(w => w != null))
                wares.AddRange([number, Code(ware.Item), ware.Price & 0xFF, ware.Price >> 8, ware.Max, ware.Replacement == null ? 0xFF : Code(ware.Replacement),
                    ware.ReplacementPrice & 0xFF, ware.ReplacementPrice >> 8]);
        }
        Bytes(0x184800, keepers.ToArray());
        Bytes(0x184900, [.. wares, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF]);

        static int Code(string item) => new Item(item).Code;
    }

    private void WriteMedallions()
    {
        // (the mire asks Ether and the rock Quake as they are)
        if (world.Medallions.Mire != "Ether")
        {
            Byte(0x180022, world.Medallions.Mire == "Bombos" ? 0x00 : 0x02);
            Byte(0x4FF2, 0x31);
            Byte(0x50D1, world.Medallions.Mire == "Bombos" ? 0x80 : 0x88);
            Byte(0x51B0, 0x00);
        }
        if (world.Medallions.TurtleRock != "Quake")
        {
            Byte(0x180023, world.Medallions.TurtleRock == "Bombos" ? 0x00 : 0x01);
            Byte(0x5020, 0x31);
            Byte(0x50FF, world.Medallions.TurtleRock == "Bombos" ? 0x90 : 0x98);
            Byte(0x51DE, 0x00);
        }
    }

    private const int TwentyRupees = 0x47;
    private bool Swordless => world.Swords == "swordless";

    private void WriteRules()
    {
        // the uncle shows no sword he does not give
        if (world.Location("Link's Uncle").Item?.Name is not ("Master Sword" or "Tempered Sword" or "Fighter Sword" or "Golden Sword" or "Progressive Sword"))
        {
            foreach (int at in (int[])[0x6D263, 0x6D26B, 0x6D293])
                Bytes(at, [0x00, 0x00, 0xF6, 0xFF, 0x00, 0x0E]);
            Bytes(0x6D29B, [0x00, 0x00, 0xF7, 0xFF, 0x00, 0x0E]);
            foreach (int at in (int[])[0x6D2B3, 0x6D2BB])
                Bytes(at, [0x00, 0x00, 0xF6, 0xFF, 0x02, 0x0E]);
            foreach (int at in (int[])[0x6D2E3, 0x6D2EB])
                Bytes(at, [0x00, 0x00, 0xF7, 0xFF, 0x02, 0x0E]);
            foreach (int at in (int[])[0x6D31B, 0x6D323])
                Bytes(at, [0x00, 0x00, 0xE4, 0xFF, 0x08, 0x0E]);
        }
        Flag(0x180038, world.SewerLightCone);

        // what the items do: the cane of Byrna, the powder's fairies, the potions, the cape, the net, what stuns, the silver arrows
        bool hard = world.Functionality == "hard", expert = world.Functionality == "expert", harder = hard || expert;
        Flag(0x18004F, !harder);
        Byte(0x36DD0, harder ? 0xD8 : 0xE3);
        Byte(0x180084, hard ? 0x38 : expert ? 0x20 : 0xA0);
        Byte(0x180085, hard ? 0x40 : expert ? 0x20 : 0x80);
        Bytes(0x3ADA7, harder ? [0x02, 0x04, 0x08] : [0x04, 0x08, 0x10]);
        Byte(0x34FD6, harder ? 0x80 : 0xF0);
        Word(0x180036, 10);
        Byte(0x180180, hard ? 0x02 : expert ? 0x00 : 0x03);
        Flag(0x180181, harder);
        Byte(0x180182, 0x01);
        Bytes(0x45C42, [0x04, 0x02, 0x01]);

        var most = world.Difficulty;
        Bytes(0x180090, [most.Swords, TwentyRupees, most.Shields, TwentyRupees, most.Armors, TwentyRupees, most.Bottles, TwentyRupees]);
        Bytes(0x180098, [Swordless ? 2 : most.Bows, TwentyRupees]);
    }

    private static readonly int[] s_drops =
    [
        0xD8, 0xD8, 0xD8, 0xD8, 0xD9, 0xD8, 0xD8, 0xD9, 0xDA, 0xD9, 0xDA, 0xDB, 0xDA, 0xD9, 0xDA, 0xDA, 0xE0, 0xDF, 0xDF, 0xDA, 0xE0, 0xDF, 0xD8, 0xDF,
        0xDC, 0xDC, 0xDC, 0xDD, 0xDC, 0xDC, 0xDE, 0xDC, 0xE1, 0xD8, 0xE1, 0xE2, 0xE1, 0xD8, 0xE1, 0xE2, 0xDF, 0xD9, 0xD8, 0xE1, 0xDF, 0xDC, 0xD9, 0xD8,
        0xD8, 0xE3, 0xE0, 0xDB, 0xDE, 0xD8, 0xDB, 0xE2, 0xD9, 0xDA, 0xDB, 0xD9, 0xDB, 0xD9, 0xDB,
    ];

    private static readonly int[] s_bonked =
    [
        0x79, 0xE3, 0x79, 0xAC, 0xAC, 0xE0, 0xDC, 0xAC, 0xE3, 0xE3, 0xDA, 0xE3, 0xDA, 0xD8, 0xAC, 0xAC, 0xE3, 0xD8, 0xE3, 0xE3, 0xE3, 0xE3, 0xE3, 0xE3, 0xDC, 0xDB,
        0xE3, 0xDA, 0x79, 0x79, 0xE3, 0xE3, 0xDA, 0x79, 0xAC, 0xAC, 0x79, 0xE3, 0x79, 0xAC, 0xAC, 0xE0, 0xDC, 0xE3, 0x79, 0xDE, 0xE3, 0xAC, 0xDB, 0x79, 0xE3, 0xD8,
        0xAC, 0x79, 0xE3, 0xDB, 0xDB, 0xE3, 0xE3, 0x79, 0xD8, 0xDD,
    ];

    private static readonly int[] s_bonkedAt =
    [
        0x4CF6C, 0x4CFBA, 0x4CFE0, 0x4CFFB, 0x4D018, 0x4D01B, 0x4D028, 0x4D03C, 0x4D059, 0x4D07A, 0x4D09E, 0x4D0A8, 0x4D0AB, 0x4D0AE, 0x4D0BE, 0x4D0DD, 0x4D16A,
        0x4D1E5, 0x4D1EE, 0x4D20B, 0x4CBBF, 0x4CBBF, 0x4CC17, 0x4CC1A, 0x4CC4A, 0x4CC4D, 0x4CC53, 0x4CC69, 0x4CC6F, 0x4CC7C, 0x4CCEF, 0x4CD51, 0x4CDC0, 0x4CDC3,
        0x4CDC6, 0x4CE37, 0x4D2DE, 0x4D32F, 0x4D355, 0x4D367, 0x4D384, 0x4D387, 0x4D397, 0x4D39E, 0x4D3AB, 0x4D3AE, 0x4D3D1, 0x4D3D7, 0x4D3F8, 0x4D416, 0x4D420,
        0x4D423, 0x4D42D, 0x4D449, 0x4D48C, 0x4D4D9, 0x4D4DC, 0x4D4E3, 0x4D504, 0x4D507, 0x4D55E, 0x4D56A,
    ];

    private void WriteDrops()
    {
        for (int i = 0; i < 1024; i++)   // (the numbers the game draws from)
            Byte(0x178000 + i, draws.Between(0, 255));
        var drops = s_drops.ToList();
        var last = draws.Some(drops, 7);
        var packs = drops.Take(56).Chunk(8).ToList();
        draws.Shuffle(packs);
        // (hard: no fairy, no full magic; a bow that spends rupees: no arrows)
        int Drop(int drop) => drop switch
        {
            0xE0 when world.Functionality is "hard" or "expert" => 0xDF, 0xE3 when world.Functionality is "hard" or "expert" => 0xD8,
            0xE1 when world.Retro => 0xDA, 0xE2 when world.Retro => 0xDB, _ => drop,
        };
        drops = packs.SelectMany(p => p).Concat(last).Select(Drop).ToList();
        Bytes(0x180100, [0xB2, .. Enumerable.Repeat(0xD8, 8), .. Enumerable.Range(0xD9, 11).SelectMany(d => Enumerable.Repeat(Drop(d), 5))]);

        // the trees one pulls, the first and the last of a crab, who was stunned, the fish that is saved, then the seven packs
        foreach (int at in (int[])[0xEFBD4, 0xEFBD5, 0xEFBD6, 0x329C8, 0x329C4, 0x37993, 0xE82CC])
            Byte(at, drops.Pop());
        Bytes(0x37A78, drops.ToArray());
        foreach (var (drop, at) in s_bonked.Zip(s_bonkedAt))
            Byte(at, drop);
    }

    private static readonly int[] s_waterfall =
    [
        225, 0, 16, 172, 13, 41, 154, 1, 88, 152, 15, 17, 177, 97, 252, 77, 129, 32, 218, 2, 44, 225, 97, 252, 190, 129, 97, 177, 98, 84, 218, 2, 253, 141, 131, 68, 225,
        98, 253, 30, 131, 49, 165, 201, 49, 164, 105, 49, 192, 34, 77, 164, 105, 49, 198, 249, 73, 198, 249, 16, 153, 160, 92, 153, 162, 11, 152, 96, 13, 232, 192, 85,
        232, 192, 11, 146, 0, 115, 152, 96, 254, 105, 0, 152, 163, 97, 254, 107, 129, 254, 171, 133, 169, 200, 97, 254, 174, 129, 255, 105, 2, 216, 163, 98, 255, 107,
        131, 255, 43, 135, 201, 200, 98, 255, 46, 131, 254, 161, 0, 170, 33, 97, 254, 166, 129, 255, 33, 2, 202, 33, 98, 255, 38, 131, 187, 35, 250, 195, 35, 250, 187,
        43, 250, 195, 43, 250, 187, 83, 250, 195, 83, 250, 176, 160, 61, 152, 19, 192, 152, 82, 192, 136, 0, 96, 144, 0, 96, 232, 0, 96, 240, 0, 96, 152, 202, 192, 216,
        202, 192, 216, 19, 192, 216, 82, 192, 252, 189, 133, 253, 29, 135, 255, 255, 255, 255, 240, 255, 128, 46, 97, 14, 129, 14, 255, 255,
    ];

    private void WriteSettings()
    {
        var most = world.Difficulty;
        bool inverted = world.Mode == "inverted", retro = world.Retro, keysanity = world.Keysanity;
        // what an item becomes once there are too many: the lamp, the upgrades, the silver arrows, the hearts
        Bytes(0x184000,
        [
            0x12, 0x01, 0x35, 0xFF, 0x51, 0x06, 0x52, 0xFF, 0x53, 0x06, 0x54, 0xFF, 0x58, 0x01, retro ? 0x36 : 0x43, 0xFF,
            0x3E, most.BossHearts, TwentyRupees, 0xFF, 0x17, most.HeartPieces, TwentyRupees, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF,
        ]);
        int[] bottles = world.Wishes.Pool == "normal" ? [0x16, 0x2B, 0x2C, 0x2D, 0x3C, 0x3D, 0x48] : [0x16, 0x2B, 0x2C, 0x2D, 0x3C, 0x48];
        Byte(0x348FF, draws.One(bottles));
        Byte(0x3493B, draws.One(bottles));

        // the fairies' chests, and what they give for what is thrown to them
        Bytes(0x1FC16, [0xB1, 0xC6, 0xF9, 0xC9, 0xC6, 0xF9]);
        Byte(0x34914, 0x3A);
        Byte(0x180028, 0x49);
        Bytes(0xE9AE, [0x14, 0x01]);
        Bytes(0xE9CF, [0x14, 0x01]);
        Bytes(0x1F714, s_waterfall);
        Byte(0x348DB, 0x3A);
        Byte(0x348EB, 0x05);
        Bytes(0x01F810, [0x1A, 0x1E, 0x01, 0x1A, 0x1E, 0x01]);
        Byte(0x180029, 0x01);

        // without swords: the hammer hurts Ganon, the medallions and the tablets need none, the curtains are cut
        Flag(0x18003F, Swordless);
        Flag(0x180041, Swordless);
        Flag(0x180044, Swordless);
        if (Swordless)
            _save.OpenCurtains();

        // no clock; the pieces to find; not a race
        Bytes(0x180190, [0, 0, 0]);
        foreach (int at in (int[])[0x180200, 0x180204, 0x180208])
            Bytes(at, [0, 0, 0, 0]);
        _save.Timer(0);
        Bytes(0x180165, [0x0E, 0x28]);
        Byte(0x180167, world.TreasureHuntCount % 256);
        Byte(0x180194, 1);
        Bytes(0x180213, [0x00, 0x01]);
        Byte(0x180211, world.Shuffle == World.Vanilla ? 4 : 6);   // (its kind: the items, the doors)

        Byte(0x1800A2, 0x01);
        Byte(0x180169, inverted ? 0x02 : 0x01);
        Flag(0x180171, world.GanonAtPyramid);
        Byte(0x180173, 0x01);
        Byte(0x180195, 0x08);
        Bytes(0x18016B, [0x04, 0x02, 0x01]);
        Bytes(0x18016E, [0x04, 0x08, 0x10]);
        Bytes(0x50563, [0x3F, 0x14]);
        Byte(0x50599, 0x00);
        Bytes(0xE9A5, [0x7E, 0x00, 0x24]);
        Byte(0x18008B, 0x00);
        if (world.CrystalsNeededForGt == 0)
            _save.OpenGanonsTower();
        Byte(0xF5D73, 0xF0);
        Byte(0xF5F10, 0xF0);
        Byte(0x180086, 0x00);
        Byte(0x1800A0, 0x01);
        Byte(0x1800A1, 0x01);
        Byte(0x180174, 0x01);
        Byte(0x18017E, 0x01);
        Byte(0x159A8, 0x04);
        Equip();

        // the two worlds, turned over or not: the whirlpools, the mirror, what it leaves
        Flag(0x18004A, inverted);
        Byte(0x18005D, 0x00);
        Byte(0x2AF79, inverted ? 0xF0 : 0xD0);
        Byte(0x3A943, inverted ? 0xF0 : 0xD0);
        Byte(0x3A96D, inverted ? 0xD0 : 0xF0);
        Byte(0x3A9A7, 0xD0);
        Bytes(0x180080, [50, 50, 70, 70]);
        Byte(0x18004D, 0x00);

        // what makes Ganon mortal
        Byte(0x1801A8, world.Goal switch { "pedestal" or "triforcehunt" => 0x01, "dungeons" => 0x02, "crystals" => 0x04, "completionist" => 0x0B, "ganonhunt" => 0x05, _ => 0x03 });
        Byte(0x18019A, world.CrystalsNeededForGt);
        Byte(0x1801A6, world.CrystalsNeededForGanon);
        Byte(0x1801A2, 0x00);
        Byte(0x18008A, 0x01);

        // the keys, maps and compasses found anywhere: said, shown on the map and in the menu
        bool maps = keysanity || world.Wishes.WildMaps, keys = world.Wishes.WildKeys;   // (the maps, the compasses, the small keys may leave their dungeons)
        Byte(0x18016A, keysanity ? 0xFF : maps ? keys ? 0x17 : 0x16 : 0x00);
        Flag(0x18003B, maps);
        Flag(0x18003C, maps);
        Byte(0x180045, keysanity ? 0x0F : maps ? keys ? 0x0D : 0x0C : 0x00);
        Word(0x18017A, maps ? Revealed("Green Pendant") : 0);
        Word(0x18017C, maps ? Revealed("Crystal 5") | Revealed("Crystal 6") : 0);

        // one key for all, and a bow that spends rupees
        Flag(0x180172, retro);
        Flag(0x180175, retro);
        Byte(0x180176, retro ? 0x0A : 0x00);
        Byte(0x180178, retro ? 0x32 : 0x00);
        Byte(0x301FC, retro ? 0xDA : 0xE1);
        Byte(0x30052, retro ? 0xDB : 0xE2);
        Bytes(0xECB4E, retro ? [0xA9, 0x00, 0xEA, 0xEA] : [0xAF, 0x77, 0xF3, 0x7E]);
        Bytes(0xF0D96, retro ? [0xA9, 0x00, 0xEA, 0xEA] : [0xAF, 0x77, 0xF3, 0x7E]);
        Bytes(0xEDA5, retro ? [0x35, 0x41] : [0x43, 0x44]);

        int dug = draws.Between(1, 30);
        Byte(0x180020, dug);
        Byte(0xEFD95, dug);
        Byte(0x1800A3, 0x01);
        Byte(0x1800A4, 0x01);
        Byte(0x180042, 0x01);

        // the uncle has no shield
        foreach (int at in (int[])[0x6D253, 0x6D25B, 0x6D283])
            Bytes(at, [0x00, 0x00, 0xF6, 0xFF, 0x00, 0x0E]);
        Bytes(0x6D28B, [0x00, 0x00, 0xF7, 0xFF, 0x00, 0x0E]);
        Bytes(0x6D2CB, [0x00, 0x00, 0xF6, 0xFF, 0x02, 0x0E]);
        Bytes(0x6D2FB, [0x00, 0x00, 0xF7, 0xFF, 0x02, 0x0E]);
        Bytes(0x6D313, [0x00, 0x00, 0xE4, 0xFF, 0x08, 0x0E]);

        // the way out of the castle: enough arrows or magic to go on with what the uncle gave
        string given = world.Mode == "standard" ? world.Location("Link's Uncle").Item?.Name : null;
        bool bow = given is "Bow" or "Progressive Bow", rod = given is "Cane of Somaria" or "Cane of Byrna" or "Fire Rod";
        Byte(0x18004E, bow ? 1 : rod ? 4 : 0);
        Word(0x180183, 300);
        Bytes(0x180185, [rod ? 0x80 : 0, 0, bow ? 70 : 0]);
        Bytes(0x180188, [rod ? 0x20 : 0, 0, bow ? 10 : 0]);
        Bytes(0x18018B, [rod ? 0x20 : 0, 0, bow ? 10 : 0]);

        Flag(0x18003D, world.SwampPatchRequired);
        Bytes(0x02F539, world.PowderPatchRequired ? [0xEA, 0xEA, 0xEA, 0xEA, 0xEA] : [0xAD, 0xBF, 0x0A, 0xF0, 0x4F]);
        if (world.Shuffle is not ("simple" or World.Vanilla) || inverted)   // the smith follows into caves of several ways
            Byte(0x18004C, 0x01);
        Byte(0x4E3BB, world.Location("Tower of Hera - Basement Cage").Item?.Name == "Small Key (Tower of Hera)" ? 0xE4 : 0xEB);
        _save.OpenTurtleRock();
        Word(0x180196, world.FilledLocations().Count - 17);
        Flag(0x180039, world.TreasureHuntCount == 0 && (world.Wishes.ItemCounter || world.Goal == "completionist"));
        Flag(0x187032, world.Wishes.FastRom);
    }

    private void Equip()
    {
        for (int at = 0x340; at < 0x38F; at++)
            _save.Set(at, 0);
        _save.Set(0x36C, 0x18);
        _save.Set(0x36D, 0x18);
        _save.Set(0x379, 0x68);
        _save.Set(0x370, 10);   // (ten bombs and thirty arrows more than the least)
        _save.Set(0x371, 30);
        if (world.Swords == "assured")
        {
            _save.Set(0x359, 1);
            _save.Set(0x417, 1);
        }
        else if (Swordless)
            _save.Set(0x359, 0xFF);
    }

    private static readonly Dictionary<string, int> s_revealed = new()
    {
        ["Eastern Palace"] = 0x2000, ["Desert Palace"] = 0x1000, ["Tower of Hera"] = 0x0020, ["Palace of Darkness"] = 0x0200, ["Thieves Town"] = 0x0010,
        ["Skull Woods"] = 0x0080, ["Swamp Palace"] = 0x0400, ["Ice Palace"] = 0x0040, ["Misery Mire"] = 0x0100, ["Turtle Rock"] = 0x0008,
    };

    /// <summary>The dungeon whose prize it is, as the map of the save marks it.</summary>
    private int Revealed(string prize) =>
        world.FindItems(prize) is [var location, ..] && location.ParentRegion.Dungeon is { } dungeon ? s_revealed.GetValueOrDefault(dungeon.Name) : 0;
}
