namespace Randomizer.Roms;

/// <summary>
/// The items' numbers in the randomizers' ROM (alttp_vt_randomizer's app/Item.php, Archipelago's Items.py: the same ones,
/// Archipelago has five more, its beta the pendants, the crystals and the key rings), named as alttpr.com's spoiler and the
/// mod do (<see cref="Randomizer.Items"/>).
/// </summary>
internal static class RomItems
{
    private static readonly Dictionary<int, string> s_names = new()
    {
        [0x00] = "L1SwordAndShield", [0x01] = "L2Sword", [0x02] = "L3Sword", [0x03] = "L4Sword", [0x04] = "BlueShield",
        [0x05] = "RedShield", [0x06] = "MirrorShield", [0x07] = "FireRod", [0x08] = "IceRod", [0x09] = "Hammer",
        [0x0a] = "Hookshot", [0x0b] = "Bow", [0x0c] = "Boomerang", [0x0d] = "Powder", [0x0e] = "Bee", [0x0f] = "Bombos",
        [0x10] = "Ether", [0x11] = "Quake", [0x12] = "Lamp", [0x13] = "Shovel", [0x14] = "OcarinaInactive",
        [0x15] = "CaneOfSomaria", [0x16] = "Bottle", [0x17] = "PieceOfHeart", [0x18] = "CaneOfByrna", [0x19] = "Cape",
        [0x1a] = "MagicMirror", [0x1b] = "PowerGlove", [0x1c] = "TitansMitt", [0x1d] = "BookOfMudora", [0x1e] = "Flippers",
        [0x1f] = "MoonPearl", [0x20] = "Crystal", [0x21] = "BugCatchingNet", [0x22] = "BlueMail", [0x23] = "RedMail",
        [0x24] = "Key", [0x25] = "Compass", [0x26] = "HeartContainerNoAnimation", [0x27] = "Bomb", [0x28] = "ThreeBombs",
        [0x29] = "Mushroom", [0x2a] = "RedBoomerang", [0x2b] = "BottleWithRedPotion", [0x2c] = "BottleWithGreenPotion",
        [0x2d] = "BottleWithBluePotion", [0x2e] = "RedPotion", [0x2f] = "GreenPotion", [0x30] = "BluePotion", [0x31] = "TenBombs",
        [0x32] = "BigKey", [0x33] = "Map", [0x34] = "OneRupee", [0x35] = "FiveRupees", [0x36] = "TwentyRupees",
        [0x37] = "PendantOfCourage", [0x38] = "PendantOfWisdom", [0x39] = "PendantOfPower", [0x3a] = "BowAndArrows",
        [0x3b] = "BowAndSilverArrows", [0x3c] = "BottleWithBee", [0x3d] = "BottleWithFairy", [0x3e] = "BossHeartContainer",
        [0x3f] = "HeartContainer", [0x40] = "OneHundredRupees", [0x41] = "FiftyRupees", [0x42] = "Heart", [0x43] = "Arrow",
        [0x44] = "TenArrows", [0x45] = "SmallMagic", [0x46] = "ThreeHundredRupees", [0x47] = "TwentyRupees2",
        [0x48] = "BottleWithGoldBee", [0x49] = "L1Sword", [0x4a] = "OcarinaActive", [0x4b] = "PegasusBoots",
        [0x4c] = "BombUpgrade50", [0x4d] = "ArrowUpgrade70", [0x4e] = "HalfMagic", [0x4f] = "QuarterMagic", [0x50] = "MasterSword",
        [0x51] = "BombUpgrade5", [0x52] = "BombUpgrade10", [0x53] = "ArrowUpgrade5", [0x54] = "ArrowUpgrade10",
        [0x55] = "Programmable1", [0x56] = "Programmable2", [0x57] = "Programmable3", [0x58] = "SilverArrowUpgrade",
        [0x59] = "Rupoor", [0x5a] = "Nothing", [0x5b] = "RedClock", [0x5c] = "BlueClock", [0x5d] = "GreenClock",
        [0x5e] = "ProgressiveSword", [0x5f] = "ProgressiveShield", [0x60] = "ProgressiveArmor", [0x61] = "ProgressiveGlove",
        [0x62] = "singleRNG", [0x63] = "multiRNG", [0x64] = "ProgressiveBow",
        [0x6a] = "Triforce", [0x6b] = "PowerStar", [0x6c] = "TriforcePiece",
        [0xb0] = "BeeTrap", [0xb1] = "Faerie", [0xb2] = "GoodBee", [0xb3] = "MagicJar", [0xb4] = "Apple",
        [0xb9] = "Crystal1", [0xba] = "Crystal2", [0xbb] = "Crystal3", [0xbc] = "Crystal4", [0xbd] = "Crystal5", [0xbe] = "Crystal6", [0xbf] = "Crystal7",
        [KeyRing] = "KeyRing",
    };

    /// <summary>All the small keys of the dungeon it lies in.</summary>
    public const int KeyRing = 0xce;

    /// <summary>What the name of a ring, all the small keys of a dungeon in one item, begins with.</summary>
    public const string Ring = "KeyRing";

    private const int FirstRing = 0xc0;

    /// <summary>The dungeon whose keys a ring holds (its number in the game: 0 the sewers), -1 for the other items.</summary>
    public static int DungeonOfRing(string item) => Number(item) is >= FirstRing and < KeyRing and var ring ? ring - FirstRing : -1;

    // the dungeons as the tables of maps, compasses and big keys count them (0x72 on); the small keys count the other way
    private static readonly string[] s_dungeons = { "A2", "D7", "D4", "P3", "D5", "D3", "D6", "D1", "D2", "A1", "P2", "P1", "H1", "H2" };

    static RomItems()
    {
        for (int i = 0; i < s_dungeons.Length; i++)
        {
            s_names[0x72 + i] = "Map" + s_dungeons[i];
            s_names[0x82 + i] = "Compass" + s_dungeons[i];
            s_names[0x92 + i] = "BigKey" + s_dungeons[i];
            s_names[0xad - i] = "Key" + s_dungeons[i];
            s_names[0xcd - i] = "KeyRing" + s_dungeons[i];
        }
        s_numbers = s_names.ToDictionary(kv => kv.Value, kv => kv.Key);
    }

    private static readonly Dictionary<string, int> s_numbers;

    /// <summary>The second progressive bow has a number of its own, to say where the silver arrows are: the same item.</summary>
    public const int SecondBow = 0x65;

    /// <summary>The key that opens any dungeon's doors (Retro).</summary>
    public const int UniversalKey = 0xaf;

    /// <summary>The item of a number, null for a number neither has.</summary>
    public static string Name(int number) =>
        s_names.GetValueOrDefault(number switch { SecondBow => 0x64, UniversalKey => 0x24, 0xb6 => 0x37, 0xb7 => 0x39, 0xb8 => 0x38, _ => number });

    // Archipelago's names of the items Gen.ItemInfo does not have
    private static readonly Dictionary<string, string> s_archipelago = new()
    {
        ["Progressive Bow (Alt)"] = "ProgressiveBow", ["Master Sword"] = "MasterSword", ["Small Key (Universal)"] = "Key",
        ["Arrow Upgrade (+5)"] = "ArrowUpgrade5", ["Arrow Upgrade (+10)"] = "ArrowUpgrade10", ["Arrow Upgrade (70)"] = "ArrowUpgrade70",
        ["Bomb Upgrade (+5)"] = "BombUpgrade5", ["Bomb Upgrade (+10)"] = "BombUpgrade10", ["Bomb Upgrade (50)"] = "BombUpgrade50",
        ["Red Clock"] = "RedClock", ["Blue Clock"] = "BlueClock", ["Green Clock"] = "GreenClock", ["Rupoor"] = "Rupoor", ["Power Star"] = "PowerStar",
        ["Single RNG"] = "singleRNG", ["Multi RNG"] = "multiRNG",
        ["Bee Trap"] = "BeeTrap", ["Faerie"] = "Faerie", ["Good Bee"] = "GoodBee", ["Magic Jar"] = "MagicJar", ["Apple"] = "Apple",
        // (its beta's)
        ["Pendant of Courage"] = "PendantOfCourage", ["Pendant of Power"] = "PendantOfPower", ["Pendant of Wisdom"] = "PendantOfWisdom",
        ["Crystal (Palace of Darkness)"] = "Crystal1", ["Crystal (Swamp Palace)"] = "Crystal2", ["Crystal (Skull Woods)"] = "Crystal3",
        ["Crystal (Thieves' Town)"] = "Crystal4", ["Crystal (Ice Palace)"] = "Crystal5", ["Crystal (Misery Mire)"] = "Crystal6",
        ["Crystal (Turtle Rock)"] = "Crystal7",
        ["Small Key Ring (Hyrule Castle)"] = "KeyRingH2", ["Small Key Ring (Eastern Palace)"] = "KeyRingP1", ["Small Key Ring (Desert Palace)"] = "KeyRingP2",
        ["Small Key Ring (Tower of Hera)"] = "KeyRingP3", ["Small Key Ring (Agahnims Tower)"] = "KeyRingA1", ["Small Key Ring (Palace of Darkness)"] = "KeyRingD1",
        ["Small Key Ring (Swamp Palace)"] = "KeyRingD2", ["Small Key Ring (Skull Woods)"] = "KeyRingD3", ["Small Key Ring (Thieves Town)"] = "KeyRingD4",
        ["Small Key Ring (Ice Palace)"] = "KeyRingD5", ["Small Key Ring (Misery Mire)"] = "KeyRingD6", ["Small Key Ring (Turtle Rock)"] = "KeyRingD7",
        ["Small Key Ring (Ganons Tower)"] = "KeyRingA2",
    };

    /// <summary>An item by Archipelago's name of it, null when it is none of this game's.</summary>
    public static string OfArchipelago(string name) =>
        s_archipelago.TryGetValue(name, out var item) ? item : Gen.ItemInfo.Exists(name) ? Gen.ItemInfo.Get(name).SpoilerName : null;

    /// <summary>Archipelago's name of an item, itself when it has none.</summary>
    public static string ToArchipelago(string item) =>
        Gen.ItemInfo.All.FirstOrDefault(i => i.SpoilerName == item)?.Name ?? s_archipelago.FirstOrDefault(kv => kv.Value == item).Key ?? item;

    /// <summary>The item's number, -1 for a name neither has.</summary>
    public static int Number(string name) => s_numbers.GetValueOrDefault(name, -1);
}
