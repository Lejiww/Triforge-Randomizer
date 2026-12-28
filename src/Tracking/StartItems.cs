namespace Randomizer.Tracking;

/// <summary>What Link has on him in a seed's first save, by the names the seeds give the items (the ROM of a race says no more).</summary>
internal static class StartItems
{
    // The save's places.
    private const int Bow = 0x340, Boomerang = 0x341, Mushroom = 0x344, Flute = 0x34c, Gloves = 0x354, Sword = 0x359, Shield = 0x35a, Armor = 0x35b, Bottles = 0x35c,
        BigKeys = 0x366, Pieces = 0x36b, Hearts = 0x36c, Pendants = 0x374, Crystals = 0x37a, Magic = 0x37b, Keys = 0x37c, AnyKeys = 0x38b, Shared = 0x38c, Bows = 0x38e;

    private static readonly Dictionary<int, string> s_items = new()
    {
        [0x342] = "Hookshot", [0x345] = "FireRod", [0x346] = "IceRod", [0x347] = "Bombos", [0x348] = "Ether", [0x349] = "Quake", [0x34a] = "Lamp", [0x34b] = "Hammer",
        [0x34d] = "BugCatchingNet", [0x34e] = "BookOfMudora", [0x350] = "CaneOfSomaria", [0x351] = "CaneOfByrna", [0x352] = "Cape", [0x353] = "MagicMirror",
        [0x355] = "PegasusBoots", [0x356] = "Flippers", [0x357] = "MoonPearl",
    };

    // The places that hold two items: their bits in the randomizers' own byte, the last of each what the game's byte says.
    private static readonly (int Bit, int At, int Value, string Item)[] s_pairs =
    [
        (0x80, Boomerang, 1, "Boomerang"), (0x40, Boomerang, 2, "RedBoomerang"), (0x28, Mushroom, 1, "Mushroom"), (0x10, Mushroom, 2, "Powder"),
        (0x04, Flute, 1, "Shovel"), (0x02, Flute, 2, "OcarinaInactive"), (0x01, Flute, 3, "OcarinaActive"),
    ];

    // What the dungeons are won for: their bits.
    private static readonly (int Bit, int At, string Item)[] s_prizes =
    [
        (0x04, Pendants, "PendantOfCourage"), (0x02, Pendants, "PendantOfPower"), (0x01, Pendants, "PendantOfWisdom"), (0x02, Crystals, "Crystal1"), (0x10, Crystals, "Crystal2"),
        (0x40, Crystals, "Crystal3"), (0x20, Crystals, "Crystal4"), (0x04, Crystals, "Crystal5"), (0x01, Crystals, "Crystal6"), (0x08, Crystals, "Crystal7"),
    ];

    /// <summary>The dungeons in the game's order, as the seeds' items end with (the sewers and the castle are one).</summary>
    private static readonly string[] s_dungeons = ["H2", "H2", "P1", "P2", "A1", "D2", "D1", "D6", "D3", "D5", "P3", "D4", "D7", "A2"];

    /// <summary>All of it, the first hearts too; none without a first save.</summary>
    public static List<string> Of(GameRules rules)
    {
        var items = new List<string>();
        if (rules?.FirstSave is not { } save)
            return items;
        int At(int place) => save.GetValueOrDefault(place);
        void Add(string item, int count = 1) => items.AddRange(Enumerable.Repeat(item, Math.Max(count, 0)));
        foreach (var (place, item) in s_items)
            Add(item, At(place) != 0 ? 1 : 0);
        foreach (var (bit, place, value, item) in s_pairs)
            Add(item, (At(Shared) & bit) != 0 || At(place) == value ? 1 : 0);
        foreach (var (bit, place, item) in s_prizes)
            Add(item, (At(place) & bit) != 0 ? 1 : 0);
        Add("Bow", At(Bow) != 0 || (At(Bows) & 0x80) != 0 ? 1 : 0);
        Add("SilverArrowUpgrade", At(Bow) >= 3 || (At(Bows) & 0x40) != 0 ? 1 : 0);
        Add("ProgressiveSword", At(Sword) is < 0xff and var sword ? sword : 0);   // (0xff: a seed without one)
        Add("ProgressiveShield", At(Shield));
        Add("ProgressiveArmor", At(Armor));
        Add("ProgressiveGlove", At(Gloves));
        for (int i = 0; i < 4; i++)
            Add("Bottle", At(Bottles + i) != 0 ? 1 : 0);
        Add("PieceOfHeart", At(Pieces));
        Add("BossHeartContainer", At(Hearts) / 8);
        Add(At(Magic) >= 2 ? "QuarterMagic" : "HalfMagic", At(Magic) != 0 ? 1 : 0);
        Add("KeyGK", At(AnyKeys) is < 0xff and var any ? any : 0);
        int big = At(BigKeys) | At(BigKeys + 1) << 8;
        for (int d = 1; d < s_dungeons.Length; d++)
        {
            bool castle = d == 1;
            Add("BigKey" + s_dungeons[d], (big & 0x8000 >> d) != 0 || castle && (big & 0x8000) != 0 ? 1 : 0);
            Add("Key" + s_dungeons[d], castle ? Math.Max(At(Keys), At(Keys + 1)) : At(Keys + d));
        }
        return items;
    }
}
