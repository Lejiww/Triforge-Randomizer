using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The randomizer's items as the game gives them: a receipt id (shown over Link's head with its text, then its
/// effect), worked out when it is given for the progressive ones (the next sword, shield, mail, gloves, bow from what
/// Link has), plus what the game has no item for (capacity upgrades, half magic) done by the mod after.
/// </summary>
internal static class Items
{
    // Receipt ids of the game (zelda3 kMemoryLocationToGiveItemTo / kValueToGiveItemTo).
    private static readonly Dictionary<string, int> kIds = new()
    {
        ["L1SwordAndShield"] = 0x00, ["MasterSword"] = 0x01, ["L2Sword"] = 0x01, ["L3Sword"] = 0x02, ["L4Sword"] = 0x03,
        ["BlueShield"] = 0x04, ["RedShield"] = 0x05, ["MirrorShield"] = 0x06, ["FireRod"] = 0x07, ["IceRod"] = 0x08,
        ["Hammer"] = 0x09, ["HookShot"] = 0x0a, ["Hookshot"] = 0x0a, ["Bow"] = 0x0b, ["Boomerang"] = 0x0c,
        ["Powder"] = 0x0d, ["Bee"] = 0x0e, ["Bombos"] = 0x0f, ["Ether"] = 0x10, ["Quake"] = 0x11, ["Lamp"] = 0x12,
        ["Shovel"] = 0x13, ["OcarinaInactive"] = 0x14, ["Flute"] = 0x14, ["CaneOfSomaria"] = 0x15, ["Bottle"] = 0x16,
        ["PieceOfHeart"] = 0x17, ["CaneOfByrna"] = 0x18, ["Cape"] = 0x19, ["MagicMirror"] = 0x1a, ["PowerGlove"] = 0x1b,
        ["TitansMitt"] = 0x1c, ["BookOfMudora"] = 0x1d, ["Flippers"] = 0x1e, ["MoonPearl"] = 0x1f, ["Crystal"] = 0x20,
        ["BugCatchingNet"] = 0x21, ["BlueMail"] = 0x22, ["RedMail"] = 0x23, ["Key"] = 0x24, ["Compass"] = 0x25,
        ["HeartContainerNoAnimation"] = 0x26, ["Bomb"] = 0x27, ["ThreeBombs"] = 0x28, ["Mushroom"] = 0x29,
        ["RedBoomerang"] = 0x2a, ["BottleWithRedPotion"] = 0x2b, ["BottleWithGreenPotion"] = 0x2c,
        ["BottleWithBluePotion"] = 0x2d, ["RedPotion"] = 0x2e, ["GreenPotion"] = 0x2f, ["BluePotion"] = 0x30,
        ["TenBombs"] = 0x31, ["BigKey"] = 0x32, ["Map"] = 0x33, ["OneRupee"] = 0x34, ["FiveRupees"] = 0x35,
        ["TwentyRupees"] = 0x36, ["PendantOfCourage"] = 0x37, ["PendantOfWisdom"] = 0x38, ["PendantOfPower"] = 0x39,
        ["BowAndArrows"] = 0x3a, ["BowAndSilverArrows"] = 0x3b, ["BottleWithBee"] = 0x3c, ["BottleWithFairy"] = 0x3d,
        ["BossHeartContainer"] = 0x3e, ["HeartContainer"] = 0x3f, ["OneHundredRupees"] = 0x40, ["FiftyRupees"] = 0x41,
        ["Heart"] = 0x42, ["Arrow"] = 0x43, ["TenArrows"] = 0x44, ["SmallMagic"] = 0x45, ["ThreeHundredRupees"] = 0x46,
        ["TwentyRupees2"] = 0x47, ["BottleWithGoldBee"] = 0x48, ["L1Sword"] = 0x49, ["OcarinaActive"] = 0x4a,
        ["PegasusBoots"] = 0x4b,
    };

    // The items the game has none for: held up as a picture (ItemPictures), what they do done by the mod (OwnItems).
    private static readonly HashSet<string> s_own = new()
    {
        "BombUpgrade5", "BombUpgrade10", "BombUpgrade50", "ArrowUpgrade5", "ArrowUpgrade10", "ArrowUpgrade70", "HalfMagic", "QuarterMagic",
        "SilverArrowUpgrade", "Nothing", "Rupoor", "RedClock", "BlueClock", "GreenClock", "TriforcePiece", "Triforce", "PowerStar",
        "BeeTrap", "Faerie", "GoodBee", "MagicJar", "Apple", "Programmable1", "Programmable2", "Programmable3", "singleRNG", "multiRNG",
    };

    /// <summary>One of the randomizers' own: nothing of the game's is given for it.</summary>
    public static bool IsOwn(string item) => s_own.Contains(item);

    /// <summary>Held up as a picture, given by the mod (<see cref="OwnItems.Got"/>): the randomizers' own, the key rings, a pendant or a
    /// crystal found elsewhere than as a dungeon's prize (the game's would begin the scene that ends one).</summary>
    public static bool IsPictured(string item) => IsOwn(item) || item.StartsWith(Roms.RomItems.Ring) || DungeonPrizes.Of(item) != null;

    /// <summary>How many of the seed's shields Link was given (null: the one he has says which is next).</summary>
    public static Func<int> ShieldsHad { get; set; }
    public static int ShieldsGot => ShieldsHad?.Invoke() ?? Game.Items[Equipment.Shield].OwnedLevel;

    /// <summary>The rules of the seed played (the game's own when there is none): how many swords, shields, mails, bows and
    /// bottles count, and what one past them gives.</summary>
    public static GameRules Rules { get; set; } = new();

    // The level Link has of a kind (Game.Items): the next one's receipt, or the one given past the limit.
    private static int Next(int level, ItemLimit limit, int next) => level < limit.Count ? next : limit.Past;

    private static int BottlesHeld => Game.Items.Bottles.Count(b => b.Content != BottleContent.None);

    /// <summary>The receipt of a bottle by what it holds.</summary>
    public static int Bottle(string item) => kIds.GetValueOrDefault(item, 0x2c);

    /// <summary>A bottle past those the seed counts is another item.</summary>
    public static string NotTooMany(string item) => item.StartsWith("Bottle") && BottlesHeld >= Rules.Bottles ? Rules.BottlePast : item;

    /// <summary>
    /// The receipt id that gives <paramref name="item"/> now, -1 for an item the mod does not know. Dungeon items
    /// ("KeyP1", "BigKeyD3", "MapH2"...) are the game's own, put in their dungeon by <see cref="DungeonItems"/>.
    /// </summary>
    public static int Receipt(string item)
    {
        // a bottle past the pool's limit, or with Link's four places full: 20 rupees (in the seeds played as their ROMs do,
        // NotTooMany says what comes instead, and the fifth bottle of a pool of eight is held up and gives nothing)
        if (!Rules.AsTheirRoms && item.StartsWith("Bottle") && BottlesHeld >= Math.Min(Rules.Bottles, 4))
            return 0x36;
        if (kIds.TryGetValue(item, out int id))
            return id;
        if (item.StartsWith(Roms.RomItems.Ring))
            return 0x24;
        foreach (var (prefix, dungeonItem) in kDungeonItems)
            if (item.StartsWith(prefix) && item.Length <= prefix.Length + 2)
                return dungeonItem;
        if (item.StartsWith("Crystal"))
            return 0x20;
        return item switch
        {
            "ProgressiveSword" => Game.Items[Equipment.Sword] is var sword && sword.IsAtSmiths ? 0x49
                : Next(sword.OwnedLevel, Rules.Swords, sword.OwnedLevel switch { 0 => 0x49, 1 => 0x01, 2 => 0x02, _ => 0x03 }),
            "ProgressiveShield" => ShieldsGot is var sh
                ? Next(sh, Rules.Shields, sh switch { 0 => 0x04, 1 => 0x05, _ => 0x06 }) : 0,
            "ProgressiveArmor" => Game.Items[Equipment.Armor].OwnedLevel is var ar ? Next(ar, Rules.Mails, ar == 0 ? 0x22 : 0x23) : 0,
            "ProgressiveGlove" => Game.Items[Equipment.Gloves].Level == 0 ? 0x1b : 0x1c,
            "ProgressiveBow" => Game.Items[ItemId.Bow].Level is var bw
                ? Next(bw >= 3 ? 2 : bw >= 1 ? 1 : 0, Rules.Bows, bw == 0 ? 0x3a : 0x3b) : 0,
            _ => IsOwn(item) ? 0x34 : -1,   // (its picture is held up, not the rupee)
        };
    }

    private static readonly (string prefix, int id)[] kDungeonItems =
    {
        ("BigKey", 0x32), ("Key", 0x24), ("Map", 0x33), ("Compass", 0x25),
    };
}
