// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>The shops: what they sell, for how much, and which of their places hold an item of the seed.</summary>
internal sealed class Shops(World world)
{
    private Wishes Options => world.Options;
    private PythonRandom Draws => world.All.Random;

    private sealed record Keeper(string Region, int Room, int Who, bool? Locked, (Thing Item, int Price, int Max)[] Wares, int Saved, ShopType Type = ShopType.Shop);

    private static readonly (Thing, int, int)[] s_plain = [(Thing.RedPotion, 150, 0), (Thing.SmallHeart, 10, 0), (Thing.Bombs10, 50, 0)],
        s_dark = [(Thing.RedPotion, 150, 0), (Thing.BlueShield, 50, 0), (Thing.Bombs10, 50, 0)],
        s_invertedHylia = [(Thing.BluePotion, 160, 0), (Thing.BlueShield, 50, 0), (Thing.Bombs10, 50, 0)];

    private static readonly Keeper[] s_keepers =
    [
        new("Cave Shop (Dark Death Mountain)", 0x0112, 0xC1, false, s_plain, 0),
        new("Red Shield Shop", 0x0110, 0xC1, false, [(Thing.RedShield, 500, 0), (Thing.Bee, 10, 0), (Thing.Arrows10, 30, 0)], 3),
        new("Dark Lake Hylia Shop", 0x010F, 0xC1, false, s_dark, 6),
        new("Dark World Lumberjack Shop", 0x010F, 0xC1, false, s_dark, 9),
        new("Village of Outcasts Shop", 0x010F, 0xC1, false, s_dark, 12),
        new("Dark World Potion Shop", 0x010F, 0xC1, false, s_dark, 15),
        new("Light World Death Mountain Shop", 0x00FF, 0xA0, false, s_plain, 18),
        new("Kakariko Shop", 0x011F, 0xA0, false, s_plain, 21),
        new("Cave Shop (Lake Hylia)", 0x0112, 0xA0, false, s_plain, 24),
        new("Potion Shop", 0x0109, 0xA0, true, [(Thing.RedPotion, 120, 0), (Thing.GreenPotion, 60, 0), (Thing.BluePotion, 160, 0)], 27),
        new("Capacity Upgrade", 0x0115, 0x04, true, [(Thing.BombUpgrade5, 100, 7), (Thing.ArrowUpgrade5, 100, 7)], 30, ShopType.UpgradeShop),
    ];

    /// <summary>How many places the shops could fill, and where the caves of choice are counted after them.</summary>
    public const int Slots = 11 * 3;

    /// <summary>The network's number of the first of them.</summary>
    public const int First = 0x400000;

    /// <summary>The network's number of each place of the shops.</summary>
    public static readonly Dictionary<string, int> Numbers = MakeNumbers();

    private static Dictionary<string, int> MakeNumbers()
    {
        const int first = First;
        var numbers = new Dictionary<string, int>();
        foreach (var keeper in s_keepers)
            for (int i = 0; i < keeper.Wares.Length; i++)
                numbers.Add(keeper.Region + Shop.SlotName(keeper.Type, i), first + numbers.Count);
        numbers.Add("Old Man Sword Cave", first + Slots);
        for (int i = 1; i <= 4; i++)
            numbers.Add("Take-Any #" + i, first + Slots + i);
        return numbers;
    }

    // what a shop may sell when its goods are drawn
    private static readonly (Thing, int, int)[] s_arrows = [(Thing.SingleArrow, 5, 0), (Thing.Arrows10, 50, 0)],
        s_others =
        [
            (Thing.SingleBomb, 10, 0), (Thing.Bombs3, 30, 0), (Thing.Bombs10, 50, 0), (Thing.RedPotion, 150, 0), (Thing.GreenPotion, 90, 0), (Thing.BluePotion, 190, 0),
            (Thing.RedShield, 500, 0), (Thing.BlueShield, 50, 0), (Thing.SmallHeart, 10, 0), (Thing.Apple, 50, 0), (Thing.Bee, 10, 0), (Thing.GoodBee, 100, 0),
            (Thing.Faerie, 100, 0), (Thing.MagicJar, 100, 0),
        ];

    /// <summary>The shops as they are at first, and their places that hold an item.</summary>
    public void Create()
    {
        var keepers = s_keepers.ToArray();
        void Change(string region, Func<Keeper, Keeper> how) => keepers[Array.FindIndex(keepers, k => k.Region == region)] = how(keepers.First(k => k.Region == region));
        bool upgrades = Options.ShuffleCapacityUpgrades != "off";
        int places = 9 * 3;
        if (Options.IncludeWitchHut)
        {
            Change("Potion Shop", k => k with { Locked = false });
            places += 3;
        }
        if (upgrades)
            Change("Capacity Upgrade", k => k with { Locked = false });

        int slots = Math.Min(places, Options.ShopItemSlots);
        var chosen = Enumerable.Range(0, places).Select(i => i < slots).ToList();
        Draws.Shuffle(chosen);

        if (Options.RandomizeShopInventories != "default")
        {
            (Thing, int, int)[] goods = Options.RetroBow ? s_others : [.. s_arrows, .. s_others];
            var (light, dark) = (Draws.Some(goods, 3).ToArray(), Draws.Some(goods, 3).ToArray());
            for (int i = 0; i < keepers.Length; i++)
            {
                var keeper = keepers[i];
                if (keeper.Locked != false)
                    continue;
                var wares = Draws.Some(goods, keeper.Wares.Length).ToArray();
                if (Options.RandomizeShopInventories == "randomize_by_shop_type")
                    wares = ReferenceEquals(keeper.Wares, s_plain) ? light : ReferenceEquals(keeper.Wares, s_dark) ? dark : wares;
                keepers[i] = keeper with { Who = Draws.One([0xA0, 0xC1, 0xFF]), Wares = wares };
            }
        }
        if (Options.Mode == "inverted")   // (a blue potion has to be sold somewhere)
            Change("Dark Lake Hylia Shop", k => k with { Wares = s_invertedHylia, Locked = null });

        foreach (var keeper in keepers)
        {
            var region = world.Region(keeper.Region);
            var shop = new Shop(region, keeper.Type, keeper.Room, keeper.Who, true, keeper.Locked != false, keeper.Saved);
            region.Shop = shop;
            world.Shops.Add(shop);
            for (int i = 0; i < keeper.Wares.Length; i++)
            {
                var (item, price, max) = keeper.Wares[i];
                shop.Sell(i, new(item, price, max));
                if (keeper.Locked == true || slots == 0 && keeper.Type != ShopType.UpgradeShop)
                    continue;
                string name = keeper.Region + Shop.SlotName(keeper.Type, i);
                var (type, cost) = Price(null);
                bool sold = upgrades && keeper.Type == ShopType.UpgradeShop;
                if (!sold)
                {
                    sold = chosen[^1];
                    chosen.RemoveAt(chosen.Count - 1);
                }
                if (!sold)
                    continue;
                var spot = new Location(name, new Place("for sale", [Numbers[name]]), region) { Shop = shop, ShopSlot = i, ShopPriceType = type, ShopPrice = cost };
                spot.ItemRule = thing => !Forbidden(spot.ShopPriceType, thing.Name);
                spot.AccessRule = state => CanPay(state, spot);
                world.Add(spot);
            }
        }
    }

    private bool CanPay(State state, Location spot) => spot.ShopPriceType switch
    {
        PriceType.Hearts => world.Bosses.HasHearts(state, spot.ShopPrice / 8 + 1),
        PriceType.Bombs => world.Bosses.CanUseBombs(state, spot.ShopPrice),
        PriceType.Arrows => world.Bosses.CanHoldArrows(state, spot.ShopPrice),
        _ => true,
    };

    /// <summary>Nothing is sold for more of the same.</summary>
    private static bool Forbidden(PriceType type, string item) => type switch
    {
        PriceType.Rupees => item.Contains("Rupees"),
        PriceType.Hearts => item.Contains("Small Heart") || item.Contains("Apple"),
        PriceType.Magic => item.Contains("Magic Jar"),
        PriceType.Bombs => item.Contains("Bombs") || item.Contains("Single Bomb"),
        PriceType.Arrows => item.Contains("Arrows") || item.Contains("Single Arrow"),
        PriceType.BombUpgrade => item.Contains("Bomb Upgrade"),
        PriceType.ArrowUpgrade => item.Contains("Arrow Upgrade"),
        PriceType.Keys => item.Contains("Small Key"),
        _ => false,
    };

    /// <summary>A price in rupees, said in what it costs instead.</summary>
    private int Said(PriceType type, int price) => type switch
    {
        PriceType.Rupees => price,
        PriceType.Hearts => Math.Max(8, Math.Min(Options.ItemPool switch { "hard" => 9, "expert" => 7, _ => 19 }, price / 14) * 8),
        PriceType.Magic => Math.Max(8, Math.Min(15, price / 18) * 8),
        PriceType.Bombs => Math.Max(1, Math.Min(50, price / 5)),
        PriceType.Arrows => Math.Max(1, Math.Min(70, price / 4)),
        PriceType.HeartContainer => 8,
        PriceType.BombUpgrade or PriceType.ArrowUpgrade => 1,
        PriceType.Keys => Math.Max(1, Math.Min(3, price / 90 + 1)),
        PriceType.Potion => price / 5 % 5,
        _ => throw new Gen.FillException("a price is of no kind"),
    };

    /// <summary>What a thing costs: its own price, or one drawn for a place whose item is not known yet.</summary>
    private (PriceType, int) Price(Ware ware, PriceType asked = PriceType.Rupees)
    {
        List<PriceType> types = [asked];
        if (asked == PriceType.Rupees && Options.RandomizeCostTypes)
        {
            types.AddRange([PriceType.Hearts, PriceType.Bombs, PriceType.Magic]);
            if (Options.SmallKeyShuffle == "universal")
                if (ware?.Item == Thing.SmallKeyUniversal)
                    types = [PriceType.Rupees, PriceType.Magic];
                else
                    types.Add(PriceType.Keys);
            if (!Options.RetroBow)
                types.Add(PriceType.Arrows);
            else if (ware?.Item == Thing.SingleArrow)
                types = [PriceType.Rupees, PriceType.Magic];
        }
        if (ware == null)
        {
            var type = world.Random.One(types);
            return (type, Said(type, Math.Min((int)(world.Random.Between(8, 56) * Options.ShopPriceModifier / 100.0) * 5, 9999)));
        }
        int price = ware.Price;
        if (Options.RandomizeShopPrices)
        {
            int step = price < 100 ? 2 : 5;
            price = (int)((double)price / step * (0.5 + world.Random.Fraction() * 1.5)) * step;
        }
        world.Random.Shuffle(types);
        foreach (var type in types)
            if (!Forbidden(type, Items.Name(ware.Item)))
                return (type, Said(type, price));
        throw new Gen.FillException($"nothing can pay for {Items.Name(ware.Item)}");
    }

    /// <summary>What the seed changes of them, once the pool is known.</summary>
    public void SetUp()
    {
        bool universal = Options.SmallKeyShuffle == "universal";
        if (Options.RetroBow)
        {
            var red = world.Region("Red Shield Shop").Shop;
            List<(Thing, int)> after = [(Thing.RedPotion, 150), (Thing.GreenPotion, 75), (Thing.BluePotion, 200), (Thing.Bombs10, 50), (Thing.BlueShield, 50), (Thing.SmallHeart, 10)];
            if (universal)
                after.Add((Thing.SmallKeyUniversal, 100));
            var (item, price) = Draws.One(after);
            red.Sell(2, new(Thing.SingleArrow, 80, 1, item, price));
            red.Locked = true;
        }
        if (universal || Options.RetroBow)
            foreach (var shop in Draws.Some(world.Shops.Where(s => s.Custom && !s.Locked && s.Type == ShopType.Shop).ToList(), 5))
            {
                shop.Locked = true;
                List<int> slots = [0, 1, 2];
                Draws.Shuffle(slots);
                int at = 0;
                if (universal)
                    shop.Sell(slots[at++], new(Thing.SmallKeyUniversal, 100));
                if (Options.RetroBow)
                    shop.SellFirst(slots[at], Thing.SingleArrow, 80);
            }
        if (Options.ShuffleCapacityUpgrades != "off")
            world.Region("Capacity Upgrade").Shop.Wares = new Ware[3];

        if (!Options.ShuffleShopInventories && !Options.RandomizeShopPrices && !Options.RandomizeCostTypes)
            return;
        var open = world.Shops.Where(s => s.Type == ShopType.Shop && !s.Locked).ToList();
        var wares = open.SelectMany(s => s.Wares).ToList();
        foreach (var ware in wares)
            (ware.PriceType, ware.Price) = Price(ware);
        if (!Options.ShuffleShopInventories)
            return;
        Draws.Shuffle(wares);
        for (int i = 0; i < open.Count; i++)
            open[i].Wares = wares.GetRange(i * 3, 3).ToArray();
    }

    /// <summary>The items the seed put there go in front of what each place sold.</summary>
    public static void Push(Multiworld all)
    {
        foreach (var world in all.PlayerWorlds)
            foreach (var shop in world.Shops)
                foreach (var spot in shop.Region.Locations)
                {
                    if (shop.Type == ShopType.TakeAny || spot.ShopSlot is not { } slot)
                        continue;
                    var item = spot.Item;
                    // (retro's arrows are there already)
                    if (world.Options.RetroBow && item.Kind == Thing.SingleArrow && item.Player == world.Player)
                        continue;
                    shop.SellFirst(slot, item.Kind, (int)Math.Round(spot.ShopPrice * Worth(item)), 1, item.Player == world.Player ? 0 : item.Player, spot.ShopPriceType);
                    spot.ShopPrice = shop.Wares[slot].Price = Math.Min(spot.ShopPrice, new Shops(world).Price(shop.Wares[slot], spot.ShopPriceType).Item2);
                }
    }

    private static double Worth(Item item)
    {
        string name = item.Name;
        bool Any(params ReadOnlySpan<string> words)
        {
            foreach (string word in words)
                if (name.Contains(word))
                    return true;
            return false;
        }
        return Any("Compass", "Map", "Single Bomb", "Single Arrow", "Piece of Heart") ? 0.125
            : Any("Arrow", "Bomb", "Clock") && name != "Bombos" && !name.Contains("(50)") ? 0.25
            : Any("Small Key", "Heart") ? 0.5 : 1;
    }
}
