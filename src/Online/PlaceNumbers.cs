using Randomizer.Roms;

namespace Randomizer.Online;

/// <summary>The numbers Archipelago's network gives this game's locations and items.</summary>
internal static class PlaceNumbers
{
    /// <summary>What the network calls this game.</summary>
    public const string Game = "A Link to the Past";

    private const int FirstShop = 0x400000, FirstPrize = 1573269;

    private static readonly Dictionary<string, int> s_places = Archipelago.Places.All.Where(p => p.Value.At is { Length: 1 }).Select(p => (Name: p.Key, Number: p.Value.At[0]))
        .Concat(Archipelago.Places.Keys.Select(k => (Name: k.Key, Number: k.Value.At))).Select(p => (Name: Gen.SpoilerWriter.LocationName(p.Name), p.Number))
        .Concat(Archipelago.Shops.Numbers.Select(s => (Name: s.Key, Number: s.Value))).ToDictionary(p => p.Name, p => p.Number);

    private static readonly Dictionary<int, string> s_names = s_places.ToDictionary(p => p.Value, p => p.Key);

    /// <summary>A location's number, null for what the network does not count.</summary>
    /// <param name="prizes">The dungeons' prizes are places as the others are (the game of Archipelago's beta).</param>
    public static int? Of(string location, bool prizes = false) => s_places.TryGetValue(location, out int number) ? number
        : prizes && Array.FindIndex(RomLocations.Prizes, p => p.Name == location) is >= 0 and int rank ? FirstPrize + rank : null;

    /// <summary>The location of a number, null: none of this game's.</summary>
    public static string Name(long number) => number >= FirstPrize && number < FirstPrize + RomLocations.Prizes.Length ? RomLocations.Prizes[number - FirstPrize].Name
        : number is > 0 and <= int.MaxValue ? s_names.GetValueOrDefault((int)number) : null;

    /// <summary>The number of a shop's place, by its rank among all of them.</summary>
    public static int OfSold(int place) => FirstShop + place;

    /// <summary>The rank of the shop's place a number is, null for the other locations.</summary>
    public static int? Sold(int number) => number - FirstShop is >= 0 and < Archipelago.Shops.Slots and var place ? place : null;

    /// <summary>The item of a number, "Nothing" for one this game does not have.</summary>
    public static string Item(long number) => number is >= 0 and <= 0xff && RomItems.Name((int)number) is { } item ? item : "Nothing";

    // (rupees, bombs, hearts, bees, clocks...: found anywhere, or never missed)
    private static readonly HashSet<long> s_fillings = [0x0e, 0x17, 0x27, 0x28, 0x2e, 0x2f, 0x30, 0x31, 0x34, 0x35, 0x36, 0x3e, 0x3f, 0x40, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46, 0x47,
        0x4c, 0x4d, 0x51, 0x52, 0x53, 0x54, 0x59, 0x5a, 0x5b, 0x5c, 0x5d, 0x62, 0x63, 0x6a];

    /// <summary>An item a player looks for, not one that only fills the chests.</summary>
    public static bool IsLookedFor(long number) => number is > 0 and < 0xb0 && !s_fillings.Contains(number) || number is >= FirstPrizeItem and <= LastRing;

    // (the beta's: the pendants, the crystals, the key rings)
    private const int FirstPrizeItem = 0xb6, LastRing = 0xcd;

    private static readonly Dictionary<string, long[]> s_families = new()
    {
        ["Swords"] = [0x02, 0x03, 0x49, 0x50, 0x5e], ["Shields"] = [0x04, 0x05, 0x06, 0x5f], ["Mails"] = [0x22, 0x23, 0x60], ["Gloves"] = [0x1b, 0x1c, 0x61], ["Bows"] = [0x0b, 0x3b, 0x58, 0x64, 0x65],
        ["Bottles"] = [0x16, 0x2b, 0x2c, 0x2d, 0x3c, 0x3d, 0x48], ["Boomerangs"] = [0x0c, 0x2a],
    };

    /// <summary>The name Archipelago gives all the forms of an item, null when it has only one.</summary>
    public static string Family(long number) => s_families.FirstOrDefault(f => f.Value.Contains(number)).Key;

    /// <summary>Every location's number, by its name.</summary>
    public static IEnumerable<KeyValuePair<string, int>> All => s_places;
}
