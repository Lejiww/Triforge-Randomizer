// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal enum ShopType { Shop, TakeAny, UpgradeShop }

/// <summary>What a thing in a shop costs.</summary>
internal enum PriceType { Rupees, Hearts, Magic, Bombs, Arrows, HeartContainer, BombUpgrade, ArrowUpgrade, Keys, Potion, Item }

/// <summary>What a place of a shop sells: how many times at most (none: always), what comes after, who it is for.</summary>
internal sealed class Ware(Thing item, int price, int max = 0, Thing? replacement = null, int replacementPrice = 0, int player = 0,
    PriceType priceType = PriceType.Rupees, PriceType replacementPriceType = PriceType.Rupees)
{
    public Thing Item => item;
    public int Price { get; set; } = price;
    public PriceType PriceType { get; set; } = priceType;
    public int Max => max;
    public Thing? Replacement => replacement;
    public int ReplacementPrice => replacementPrice;
    public PriceType ReplacementPriceType => replacementPriceType;
    public int Player => player;
}

internal sealed class Shop(Region region, ShopType type, int room, int keeper, bool custom, bool locked, int saved)
{
    public Region Region => region;
    public ShopType Type => type;
    public int Room => room;
    public int Keeper => keeper;
    public bool Custom => custom;
    public bool Locked { get; set; } = locked;

    /// <summary>Where the game counts what was bought here.</summary>
    public int Saved => saved;
    public Ware[] Wares { get; set; } = new Ware[3];

    public static string SlotName(ShopType type, int slot) => type switch
    {
        ShopType.TakeAny => "",
        ShopType.UpgradeShop => slot == 0 ? " Left" : " Right",
        _ => slot switch { 0 => " Left", 1 => " Center", _ => " Right" },
    };

    public int Count => Array.FindLastIndex(Wares, w => w != null) + 1;

    public bool HasUnlimited(Thing item) => Array.Exists(Wares, w => w != null && (w.Max > 0 ? w.Replacement == item : w.Item == item));
    public bool Has(Thing item) => Array.Exists(Wares, w => w != null && (w.Item == item || w.Replacement == item));

    public void Sell(int slot, Ware ware) => Wares[slot] = ware;

    /// <summary>Sold first, what was there after it.</summary>
    public void SellFirst(int slot, Thing item, int price, int max = 1, int player = 0, PriceType priceType = PriceType.Rupees)
    {
        var was = Wares[slot];
        Wares[slot] = new(item, price, max, was?.Item, was?.Price ?? 0, player, priceType, was?.PriceType ?? PriceType.Rupees);
    }
}

/// <summary>A dungeon to make: its boss, its parts, what is its own.</summary>
internal sealed record DungeonPlan(string Name, string Boss, string[] Regions, Thing? BigKey, Thing[] SmallKeys, Thing[] Rest);

internal sealed class Dungeon
{
    public Dungeon(DungeonPlan plan, World world)
    {
        (Name, World) = (plan.Name, world);
        BigKey = plan.BigKey is { } key ? Own(key) : null;
        SmallKeys = world.Options.SmallKeyShuffle == "universal" ? [] : plan.SmallKeys.Select(Own).ToList();
        Rest = plan.Rest.Select(Own).ToList();
        Regions = plan.Regions.Select(world.Region).ToList();
        foreach (var region in Regions)
            region.Dungeon = this;
        if (plan.Boss != null)
            Boss = world.Boss(plan.Boss);
    }

    private Item Own(Thing kind) => new(kind, World.Player) { Dungeon = this };

    public string Name { get; }
    public World World { get; }
    public int Player => World.Player;
    public List<Region> Regions { get; }
    public Item BigKey { get; set; }
    public List<Item> SmallKeys { get; }
    public List<Item> Rest { get; }

    /// <summary>The boss; of those met again in the tower, by their floor.</summary>
    public Boss Boss { get; set; }
    public Dictionary<string, Boss> Bosses { get; } = new();

    public IEnumerable<Item> Keys => BigKey == null ? SmallKeys : SmallKeys.Append(BigKey);
    public IEnumerable<Item> Own() => Rest.Concat(Keys);
    public bool Owns(Item item) => item.Player == Player && Own().Any(i => i.Kind == item.Kind);

    public override string ToString() => Name;
}
