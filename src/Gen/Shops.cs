namespace Randomizer.Gen;

/// <summary>A shop's place: its item and price; a limited one (<see cref="Max"/> 1) becomes the replacement once bought.</summary>
internal sealed record ShopSlot(string Item, int Price, int Max = 0, string Replacement = null, int ReplacementPrice = 0);

/// <summary>A shop of the world: its region, its room and the overworld area of its door (the game tells them apart
/// so), its three places.</summary>
internal sealed class Shop
{
    public string Region { get; init; }
    public int Room { get; init; }
    public int Area { get; init; }
    public bool Custom { get; init; } = true;
    public bool Locked { get; set; }
    public ShopSlot[] Slots { get; init; }

    public bool Has(string item) => Slots.Any(s => s?.Item == item);
    public bool HasUnlimited(string item) => Slots.Any(s => s?.Item == item && s.Max == 0) || Slots.Any(s => s?.Replacement == item);
}

/// <summary>The game's shops (Archipelago's Shops.py shop_table, MIT) and Retro's wares (set_up_shops): the rupee
/// quiver ("Single Arrow", 80, once) in the Red Shield Shop and in five shops, the universal small key (100).</summary>
internal static class Shops
{
    private static ShopSlot[] Basic() => new[] { new ShopSlot("Red Potion", 150), new ShopSlot("Small Heart", 10), new ShopSlot("Bombs (10)", 50) };
    private static ShopSlot[] Dark() => new[] { new ShopSlot("Red Potion", 150), new ShopSlot("Blue Shield", 50), new ShopSlot("Bombs (10)", 50) };

    /// <summary>The shops as the game has them (EntranceShuffle.py door_addresses: room, area).</summary>
    public static List<Shop> Make() => new()
    {
        new() { Region = "Cave Shop (Dark Death Mountain)", Room = 0x112, Area = 0x45, Slots = Basic() },
        new() { Region = "Red Shield Shop", Room = 0x110, Area = 0x5a,
                Slots = new[] { new ShopSlot("Red Shield", 500), new ShopSlot("Bee", 10), new ShopSlot("Arrows (10)", 30) } },
        new() { Region = "Dark Lake Hylia Shop", Room = 0x10f, Area = 0x75, Slots = Dark() },
        new() { Region = "Dark World Lumberjack Shop", Room = 0x10f, Area = 0x42, Slots = Dark() },
        new() { Region = "Village of Outcasts Shop", Room = 0x10f, Area = 0x58, Slots = Dark() },
        new() { Region = "Dark World Potion Shop", Room = 0x10f, Area = 0x56, Slots = Dark() },
        new() { Region = "Light World Death Mountain Shop", Room = 0x0ff, Area = -1, Slots = Basic() },   // (in Paradox Cave)
        new() { Region = "Kakariko Shop", Room = 0x11f, Area = 0x18, Slots = Basic() },
        new() { Region = "Cave Shop (Lake Hylia)", Room = 0x112, Area = 0x35, Slots = Basic() },
        new() { Region = "Potion Shop", Room = 0x109, Area = 0x16, Locked = true,
                Slots = new[] { new ShopSlot("Red Potion", 120), new ShopSlot("Green Potion", 60), new ShopSlot("Blue Potion", 160) } },
    };

    /// <summary>set_up_shops for Retro: the quiver and the universal keys.</summary>
    public static void SetUp(World world, Rng rng)
    {
        var s = world.Settings;
        if (!s.RetroBow && !s.UniversalKeys)
            return;
        if (s.RetroBow)
        {
            var rss = world.Shops.First(sh => sh.Region == "Red Shield Shop");
            // arrows are of no use with the rupee bow: once the quiver is bought, something else in its place
            var replacements = new List<(string, int)> { ("Red Potion", 150), ("Green Potion", 75), ("Blue Potion", 200), ("Bombs (10)", 50),
                                                          ("Blue Shield", 50), ("Small Heart", 10) };
            if (s.UniversalKeys)
                replacements.Add(("Small Key (Universal)", 100));
            var (item, price) = rng.Pick(replacements);
            rss.Slots[2] = new ShopSlot("Single Arrow", 80, 1, item, price);
            rss.Locked = true;
        }
        var shops = world.Shops.Where(sh => sh.Custom && !sh.Locked).ToList();
        foreach (var shop in rng.Sample(shops, 5))
        {
            shop.Locked = true;
            var slots = new List<int> { 0, 1, 2 };
            rng.Shuffle(slots);
            int next = 0;
            if (s.UniversalKeys)
                shop.Slots[slots[next++]] = new ShopSlot("Small Key (Universal)", 100);
            if (s.RetroBow)
            {
                int at = slots[next++];
                var old = shop.Slots[at];
                shop.Slots[at] = new ShopSlot("Single Arrow", 80, 1, old?.Item, old?.Price ?? 0);
            }
        }
    }

    /// <summary>The regions of the shops that sell the item (without limit: as many as Link wants).</summary>
    public static IEnumerable<Region> Sells(this World world, string item, bool unlimited = true) =>
        world.Shops.Where(sh => unlimited ? sh.HasUnlimited(item) : sh.Has(item)).Select(sh => world.Region(sh.Region));
}
