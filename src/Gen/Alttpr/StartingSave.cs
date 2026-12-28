// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>The save a new game starts from: the items, the doors already open, where the story is.</summary>
internal sealed class StartingSave
{
    private const int Overworld = 0x280;
    private readonly int[] _bytes = new int[0x500];

    public StartingSave()
    {
        _bytes[0x20d] = _bytes[0x20f] = 0xf0;
        _bytes[0x379] = 0b0110_1000;
        _bytes[0x401] = _bytes[0x402] = 0xff;
    }

    public ReadOnlySpan<int> Bytes => _bytes;

    private void Mark(int at, int value)
    {
        if (value is < 0 or > 255)
            throw new Gen.FillException("a starting value does not fit in the save: " + value);
        _bytes[at] |= value;
    }

    public void Set(int at, int value) => _bytes[at] = value;
    public void OpenCastleGate() => Mark(Overworld + 0x1b, 0x20);
    public void OpenGanonsTower() => Mark(Overworld + 0x43, 0x20);
    public void OpenPyramid() => Mark(Overworld + 0x5b, 0x20);

    /// <summary>The bombed ways out of Turtle Rock.</summary>
    public void OpenTurtleRock() { Mark(0x47, 0x80); Mark(0x1ab, 0x80); }

    /// <summary>Agahnim's curtains and those of the Skull Woods, which only a sword cuts.</summary>
    public void OpenCurtains() { Mark(0x61, 0x80); Mark(0x93, 0x80); }

    public void Story(int progress, int flags, int entrance) { Mark(0x3c5, progress); Mark(0x3c6, flags); Mark(0x3c8, entrance); }

    public void Timer(int seconds)
    {
        for (int i = 0; i < 4; i++)
            _bytes[0x454 + i] = seconds * 60 >> i * 8 & 0xff;
    }

    private static readonly Dictionary<Id, int> s_bottles = new()
    {
        [Id.Bottle] = 2, [Id.BottleWithRedPotion] = 3, [Id.BottleWithGreenPotion] = 4, [Id.BottleWithBluePotion] = 5, [Id.BottleWithFairy] = 6,
        [Id.BottleWithBee] = 7, [Id.BottleWithGoldBee] = 8,
    };

    // The dungeons' bits, in two bytes: compasses 0x364, big keys 0x366, maps 0x368.
    private static readonly string[] s_dungeons = ["A2", "D7", "D4", "P3", "D5", "D3", "D6", "D1", "D2", "A1", "P2", "P1"];
    private static readonly string[] s_keys = ["P1", "P2", "A1", "D2", "D1", "D6", "D3", "D5", "P3", "D4", "D7", "A2"];

    public void Equip(IEnumerable<Item> items, World world)
    {
        bool rupeeBow = world.On("rom.rupeeBow");
        int rupees = 0, arrows = 0, bombs = 0;
        void Set(int at, int value) => _bytes[at] = value;
        void Add(int at, int count, int most) => _bytes[at] = Math.Min(_bytes[at] + count, most);
        var list = items.ToList();
        if (!list.Any(i => i.Is(Kind.Health)))
            _bytes[0x36c] = _bytes[0x36d] = 0x18;
        foreach (var id in list.Select(i => i.Target.Id))
            switch (id)
            {
                case Id.L1Sword: Set(0x359, 1); break;
                case Id.L1SwordAndShield: Set(0x359, 1); Set(0x35a, 1); break;
                case Id.L2Sword or Id.MasterSword: Set(0x359, 2); break;
                case Id.L3Sword: Set(0x359, 3); break;
                case Id.L4Sword: Set(0x359, 4); break;
                case Id.ProgressiveSword: Add(0x359, 1, 4); break;
                case Id.BlueShield: Set(0x35a, 1); break;
                case Id.RedShield: Set(0x35a, 2); break;
                case Id.MirrorShield: Set(0x35a, 3); break;
                case Id.ProgressiveShield: Add(0x35a, 1, 3); break;
                case Id.BlueMail: Set(0x35b, 1); break;
                case Id.RedMail: Set(0x35b, 2); break;
                case Id.ProgressiveArmor: Add(0x35b, 1, 2); break;
                case Id.PowerGlove: Set(0x354, 1); break;
                case Id.TitansMitt: Set(0x354, 2); break;
                case Id.ProgressiveGlove: Add(0x354, 1, 2); break;
                case Id.Bow:
                    Set(0x340, 1);
                    Mark(0x38e, rupeeBow ? 0 : 0x80);
                    break;
                case Id.BowAndArrows:
                    Set(0x340, 2);
                    Mark(0x38e, 0x80);
                    if (rupeeBow)
                        Set(0x377, 1);
                    break;
                case Id.SilverArrowUpgrade:
                    Mark(0x38e, 0x40);
                    if (rupeeBow)
                        Set(0x377, 1);
                    break;
                case Id.BowAndSilverArrows:
                    Set(0x340, 4);
                    Mark(0x38e, rupeeBow ? 0x40 : 0xc0);
                    if (rupeeBow)
                        Set(0x377, 1);
                    break;
                case Id.Hookshot: Set(0x342, 1); break;
                case Id.FireRod: Set(0x345, 1); break;
                case Id.IceRod: Set(0x346, 1); break;
                case Id.Bombos: Set(0x347, 1); break;
                case Id.Ether: Set(0x348, 1); break;
                case Id.Quake: Set(0x349, 1); break;
                case Id.Lamp: Set(0x34a, 1); break;
                case Id.Hammer: Set(0x34b, 1); break;
                case Id.BugCatchingNet: Set(0x34d, 1); break;
                case Id.BookOfMudora: Set(0x34e, 1); break;
                case Id.CaneOfSomaria: Set(0x350, 1); break;
                case Id.CaneOfByrna: Set(0x351, 1); break;
                case Id.Cape: Set(0x352, 1); break;
                case Id.MagicMirror: Set(0x353, 2); break;
                case Id.MoonPearl: Set(0x357, 1); break;
                case Id.HalfMagic: Set(0x37b, 1); break;
                case Id.QuarterMagic: Set(0x37b, 2); break;
                case Id.PegasusBoots: Set(0x355, 1); Mark(0x379, 0b0100); break;
                case Id.Flippers: Set(0x356, 1); Mark(0x379, 0b0010); break;
                // (two in a slot: the bits of what is owned)
                case Id.Boomerang: Set(0x341, 1); Mark(0x38c, 0x80); break;
                case Id.RedBoomerang: Set(0x341, 2); Mark(0x38c, 0x40); break;
                case Id.Mushroom: Set(0x344, 1); Mark(0x38c, 0x28); break;
                case Id.Powder: Set(0x344, 2); Mark(0x38c, 0x10); break;
                case Id.Shovel: Set(0x34c, 1); Mark(0x38c, 0x04); break;
                case Id.OcarinaInactive: Set(0x34c, 2); Mark(0x38c, 0x02); break;
                case Id.OcarinaActive: Set(0x34c, 3); Mark(0x38c, 0x01); break;
                case Id.Bomb: Add(0x343, 1, 99); Mark(0x38d, 2); break;
                case Id.ThreeBombs: Add(0x343, 3, 99); Mark(0x38d, 2); break;
                case Id.TenBombs: Add(0x343, 10, 99); Mark(0x38d, 2); break;
                case Id.Arrow: Add(0x377, 1, 99); break;
                case Id.TenArrows: Add(0x377, 10, 99); break;
                case Id.OneRupee: rupees += 1; break;
                case Id.FiveRupees: rupees += 5; break;
                case Id.TwentyRupees or Id.TwentyRupees2: rupees += 20; break;
                case Id.FiftyRupees: rupees += 50; break;
                case Id.OneHundredRupees: rupees += 100; break;
                case Id.ThreeHundredRupees: rupees += 300; break;
                case Id.HeartContainerNoAnimation or Id.BossHeartContainer or Id.HeartContainer: Add(0x36c, 8, 0xa0); Add(0x36d, 8, 0xa0); break;
                case Id.PieceOfHeart:
                    if (++_bytes[0x36b] >= 4)
                    {
                        Add(0x36c, 8, 0xa0);
                        _bytes[0x36b] = 0;
                    }
                    break;
                case Id.Heart: Add(0x36d, 8, 0xa0); break;
                case Id.SmallMagic: Add(0x36e, 0x10, 0x80); break;
                case Id.BombUpgrade5: bombs += 5; break;
                case Id.BombUpgrade10: bombs += 10; break;
                case Id.ArrowUpgrade5: arrows += 5; break;
                case Id.ArrowUpgrade10: arrows += 10; break;
                case Id.PendantOfCourage: Mark(0x374, 4); break;
                case Id.PendantOfWisdom: Mark(0x374, 1); break;
                case Id.PendantOfPower: Mark(0x374, 2); break;
                case Id.Crystal1: Mark(0x37a, 0x02); break;
                case Id.Crystal2: Mark(0x37a, 0x10); break;
                case Id.Crystal3: Mark(0x37a, 0x40); break;
                case Id.Crystal4: Mark(0x37a, 0x20); break;
                case Id.Crystal5: Mark(0x37a, 0x04); break;
                case Id.Crystal6: Mark(0x37a, 0x01); break;
                case Id.Crystal7: Mark(0x37a, 0x08); break;
                case Id.MapLW: Mark(0x368, 1); break;
                case Id.MapDW: Mark(0x368, 2); break;
                case Id.KeyH1 or Id.KeyH2: _bytes[0x37c]++; _bytes[0x37d]++; break;
                default:
                    if (s_bottles.TryGetValue(id, out int filled))
                    {
                        if (_bytes[0x34f] < 4)
                            Set(0x35c + _bytes[0x34f]++, filled);
                        break;
                    }
                    string name = id.ToString();
                    if (name.Length < 5)
                        break;
                    string dungeon = name[^2..];
                    if (name == "Key" + dungeon)
                    {
                        if (Array.IndexOf(s_keys, dungeon) is >= 0 and var key)
                            _bytes[0x37e + key]++;
                        break;
                    }
                    int at = name[..^2] switch { "Compass" => 0x364, "BigKey" => 0x366, "Map" => 0x368, _ => 0 };
                    if (at == 0)
                        break;
                    if (dungeon is "H1" or "H2")
                        Mark(at + 1, 0xc0);
                    else if (Array.IndexOf(s_dungeons, dungeon) is >= 0 and var bit)
                        Mark(at + (bit + 2) / 8, 1 << (bit + 2) % 8);
                    break;
            }
        _bytes[0x362] = _bytes[0x360] = rupees & 0xff;
        _bytes[0x363] = _bytes[0x361] = rupees >> 8;
        // what the end counts, the best of each
        _bytes[0x476] = System.Numerics.BitOperations.PopCount((uint)_bytes[0x37a]);
        _bytes[0x429] = System.Numerics.BitOperations.PopCount((uint)_bytes[0x374]);
        _bytes[0x417] = _bytes[0x359];
        _bytes[0x422] = _bytes[0x35a];
        _bytes[0x46e] = _bytes[0x35b];
        Mark(0x370, bombs);
        Mark(0x371, arrows);
        if (world.Text("mode.weapons") == "swordless")
            (_bytes[0x359], _bytes[0x417]) = (0xff, 0);
    }
}
