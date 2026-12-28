namespace Randomizer.Tracking;

/// <summary>The places of a seed that count: those an item is found at, what its shops sell once, its caves of choice.</summary>
internal static class Checks
{
    // (what is not a place: the pendants and crystals where the game gives them, the medallions of the two doors, what the fairies put in a bottle)
    private static bool IsPlace(string name, GameRules rules) => !Roms.RomLocations.IsOwnPrize(name, rules) && !name.EndsWith(" Medallion") && !name.EndsWith(" Bottle");

    public static List<string> Of(SeedRecord record) => record == null ? [] :
        [.. record.Items.Keys.Where(name => IsPlace(name, record.Rules)), .. Sold(record).Select(s => s.Name), .. record.TakeAnys.Where(t => t.Counted && !record.Items.ContainsKey(t.Name)).Select(t => t.Name)];

    /// <summary>The places of the shops that count, with their number among all that is sold.</summary>
    public static IEnumerable<(string Name, int Place)> Sold(SeedRecord record) => record.Shops.Where(s => s.Counted && s.First >= 0).SelectMany(Of);

    /// <summary>Those of a shop.</summary>
    public static IEnumerable<(string Name, int Place)> Of(ShopRecord shop) =>
        from i in Enumerable.Range(0, shop.Slots.Count) where shop.Slots[i].Max > 0
        let name = s_names.Value.GetValueOrDefault(shop.First + i) where name != null
        select (name, shop.First + i);

    private static readonly Lazy<Dictionary<int, string>> s_names = new(() => Archipelago.Shops.Numbers.ToDictionary(n => n.Value - Archipelago.Shops.First, n => n.Key));
}
