// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>What is hidden in the world: the items, what always lies at the same place, what one starts with, what the shops sell.</summary>
internal sealed class Pool(World world, Draws draws, Links links)
{
    private static IEnumerable<string> Many(string item, int count) => Enumerable.Repeat(item, count);

    private static readonly string[] s_always =
    [
        "Bombos", "Book of Mudora", "Cane of Somaria", "Ether", "Fire Rod", "Flippers", "Ocarina", "Hammer", "Hookshot", "Ice Rod", "Lamp", "Cape", "Magic Powder",
        "Mushroom", "Pegasus Boots", "Quake", "Shovel", "Bug Catching Net", "Cane of Byrna", "Blue Boomerang", "Red Boomerang", "Progressive Glove",
        "Progressive Glove", "Magic Mirror", "Moon Pearl", "Magic Upgrade (1/2)", "Single Arrow", "Sanctuary Heart Container", "Arrows (10)", "Bombs (10)",
        .. Many("Rupees (300)", 4), .. Many("Boss Heart Container", 10), .. Many("Piece of Heart", 24),
    ];

    private static readonly string[] s_bottles =
        ["Bottle", "Bottle (Red Potion)", "Bottle (Green Potion)", "Bottle (Blue Potion)", "Bottle (Fairy)", "Bottle (Bee)", "Bottle (Good Bee)"];

    /// <summary>What fills the places that are left, one group after the other.</summary>
    private static readonly string[][] s_extras =
    [
        ["Rupees (100)", "Rupees (300)", "Rupees (50)", .. Many("Arrows (10)", 6), .. Many("Bombs (3)", 6)],
        [.. Many("Bombs (3)", 10), .. Many("Rupees (50)", 2), .. Many("Arrows (10)", 2), "Rupee (1)"],
        [.. Many("Rupees (50)", 4), .. Many("Rupees (20)", 3), "Arrows (10)", "Rupee (1)", "Rupees (5)"],
        [.. Many("Arrows (10)", 2), .. Many("Rupees (20)", 2), "Rupees (5)"],
        [.. Many("Rupees (20)", 23), .. Many("Rupees (5)", 2)],
    ];

    private const int Places = 153;

    /// <summary>What always gives the same thing: who is beaten, what is an errand.</summary>
    public void Events()
    {
        world.PushItem(world.Location("Ganon"), new Item(world.Goal is "pedestal" or "triforcehunt" ? "Nothing" : "Triforce"));
        if (world.Goal == "triforcehunt")
        {
            var brother = new Location("Murahdahla", new Place(null), world.Region(world.Mode == "inverted" ? "Light World" : "Hyrule Castle Courtyard"))
            {
                AccessRule = state => state.ItemCount("Triforce Piece") + state.ItemCount("Power Star") > world.TreasureHuntCount,
            };
            world.Add(brother);
            world.DynamicLocations.Add(brother);
            world.PushEvent("Murahdahla", "Triforce");
        }
        world.Location("Ganon").Event = true;
        world.PushEvent("Agahnim 1", "Beat Agahnim 1");
        world.PushEvent("Agahnim 2", "Beat Agahnim 2");
        world.PushEvent("Dark Blacksmith Ruins", "Pick Up Purple Chest");
        world.PushEvent("Frog", "Get Frog");
        world.PushEvent("Missing Smith", "Return Smith");
        world.PushEvent("Floodgate", "Open Floodgate");
    }

    /// <summary>All one can have in the end, for a world where no one knows what is where.</summary>
    public void Everything()
    {
        var (pool, placed) = Core();
        world.ItemPool.AddRange(Item.Of(pool.Concat(placed.Select(p => p.Item))));
        if (world.Swords == "assured")
            world.ItemPool.Add(new Item("Fighter Sword"));
        world.ItemPool.AddRange(world.Dungeons.SelectMany(d => d.Items).Where(world.IsWild));
    }

    // What the pots that are places hid, to be found too; the keys are their dungeons' own, unless one key opens every door.
    private IEnumerable<string> OfPots() => Pots.Of(world.Wishes.Pots).Where(p => p.Holds != 'n' && (!p.HasKey || world.Retro)).Select(p => Pots.ItemOf(p, true));

    public void Make()
    {
        Events();
        var (pool, placed) = Core();
        world.ItemPool.AddRange(Item.Of(pool));
        foreach (string item in (string[])["Bomb Upgrade (+10)", .. Many("Arrow Upgrade (+10)", 3)])
            world.PushPrecollected(new Item(item));
        if (world.Swords == "assured")
            world.PushPrecollected(new Item("Fighter Sword"));
        foreach (var (location, item) in placed)
            world.PushEvent(location, item);
        world.TreasureHuntCount = world.Goal switch { "triforcehunt" => 20, "ganonhunt" => 40, _ => 0 };
        world.ItemPool.AddRange(world.Dungeons.SelectMany(d => d.Items).Where(world.IsWild));
        world.ItemPool.AddRange(Item.Of(OfPots()));

        // (one heart, or what makes one, opens the way: some places ask four)
        bool pieces = world.Wishes.Pool == "expert";
        foreach (var heart in world.ItemPool.Where(i => i.Name == (pieces ? "Piece of Heart" : "Boss Heart Container")).Take(pieces ? 4 : 1))
            heart.Advancement = true;

        string[] medallions = ["Ether", "Quake", "Bombos"];
        string mire = medallions[draws.Between(0, 2)];
        world.Medallions = (mire, medallions[draws.Between(0, 2)]);
        Bosses.Place(world, draws);
        SetUpShops();
        if (world.Retro)
            SetUpTakeAnys();
        foreach (var shop in world.Shops)
            for (int i = 0; i < shop.Wares.Length; i++)
                if (shop.Wares[i] is { Given: true } ware)
                {
                    var place = new Location($"{shop.Region.Name} Item {i + 1}", new Place(null), shop.Region);
                    world.Add(place);
                    world.DynamicLocations.Add(place);
                    world.PushEvent(place.Name, ware.Item);
                }
    }

    private (List<string> Pool, List<(string Location, string Item)> Placed) Core()
    {
        var (pool, placed) = (s_always.ToList(), new List<(string, string)>());
        bool easy = world.Wishes.Pool == "normal", pedestal = world.Goal == "pedestal";
        var bottles = easy ? s_bottles : s_bottles.Where(b => b != "Bottle (Fairy)").ToArray();
        for (int i = 0; i < 4; i++)
            pool.Add(draws.One(bottles));
        pool.AddRange([.. Many("Progressive Shield", 3), .. Many("Progressive Armor", 2)]);
        if (world.Swords == "swordless")
            pool.AddRange(Many("Rupees (20)", 4));
        pool.AddRange(Many("Progressive Bow", 2));
        if (world.Swords == "assured")
            pool.AddRange([.. Many("Progressive Sword", 3), "Rupees (100)"]);
        else if (world.Swords == "vanilla")
        {
            var swords = Many("Progressive Sword", 4).ToList();
            draws.Shuffle(swords);   // (four of the same, but the original shuffles them: the draws must follow)
            foreach (string place in (string[])["Link's Uncle", "Blacksmith", "Pyramid Fairy - Left", "Master Sword Pedestal"])
                placed.Add((place, pedestal && place == "Master Sword Pedestal" ? "Triforce" : "Progressive Sword"));
        }
        else if (world.Swords != "swordless")
            pool.AddRange(Many("Progressive Sword", 4));

        int left = Places - pool.Count - placed.Count;
        int hunted = world.Goal switch { "triforcehunt" => 30, "ganonhunt" => 50, _ => 0 };
        pool.AddRange(Many("Triforce Piece", hunted));
        left -= hunted;
        foreach (var extra in s_extras)
            if (left > 0)
            {
                pool.AddRange(extra);
                left -= extra.Length;
            }
        if (pedestal && world.Swords != "vanilla")
            placed.Add(("Master Sword Pedestal", "Triforce"));
        if (world.Retro)
        {
            pool = pool.ConvertAll(i => i is "Single Arrow" or "Arrows (10)" ? "Rupees (5)" : i);
            pool.AddRange(easy ? [.. Many("Small Key (Universal)", 17), .. Many("Rupees (20)", 10)] : [.. Many("Small Key (Universal)", 12), .. Many("Rupees (5)", 15)]);
            if (world.Mode == "standard")
                placed.Add((draws.One((string[])["Secret Passage", "Hyrule Castle - Boomerang Chest", "Hyrule Castle - Map Chest", "Hyrule Castle - Zelda's Chest",
                    "Sewers - Dark Cross"]), "Small Key (Universal)"));
            else
                pool.Add("Small Key (Universal)");
        }
        return (pool, placed);
    }

    private void SetUpShops()
    {
        foreach (var shop in world.Shops)
            shop.Active = true;
        if (!world.Retro)
            return;
        world.Region("Red Shield Shop").Shop.Wares[2] = new("Single Arrow", 80);
        foreach (var shop in draws.Some(world.Shops.Where(s => s.Replaceable && s.Type == ShopType.Shop).ToList(), 5))
            shop.Wares = [new("Single Arrow", 80), new("Small Key (Universal)", 100), new("Bombs (10)", 50)];
    }

    private static readonly string[] s_takeAnys =
    [
        "Snitch Lady (East)", "Snitch Lady (West)", "Bush Covered House", "Light World Bomb Hut", "Fortune Teller (Light)", "Lake Hylia Fortune Teller", "Lumberjack House",
        "Bonk Fairy (Light)", "Bonk Fairy (Dark)", "Lake Hylia Healer Fairy", "Swamp Healer Fairy", "Desert Healer Fairy", "Dark Lake Hylia Healer Fairy",
        "Dark Lake Hylia Ledge Healer Fairy", "Dark Desert Healer Fairy", "Dark Death Mountain Healer Fairy", "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave",
        "Kakariko Gamble Game", "50 Rupee Cave", "Lost Woods Gamble", "Hookshot Fairy", "Palace of Darkness Hint", "East Dark World Hint", "Archery Game",
        "Dark Lake Hylia Ledge Hint", "Dark Lake Hylia Ledge Spike Cave", "Fortune Teller (Dark)", "Dark Sanctuary Hint", "Dark Desert Hint",
    ];

    /// <summary>Five caves that hold nothing of worth: one gives a sword, the others a heart or a potion.</summary>
    private void SetUpTakeAnys()
    {
        // (such a cave takes the place of the one behind the door: none whose pots hold something of the seed)
        var regions = draws.Some(s_takeAnys.Where(r => (world.Mode != "inverted" || r != "Dark Sanctuary Hint") && !world.Region(r).Locations.Exists(l => l.IsPot)).ToList(), 5);
        var old = Cave("Old Man Sword Cave", "the sword cave", 0xE2, () => (0x58, 0x0112));
        var swords = world.ItemPool.Where(i => i.Type == "Sword").ToList();
        if (swords.Count > 0)
        {
            var sword = draws.One(swords);
            world.ItemPool.Remove(sword);
            world.ItemPool.Add(new Item("Rupees (20)"));
            old.Wares[0] = new(sword.Name, 0, Given: true);
        }
        else
            old.Wares[0] = new("Rupees (300)", 0);
        for (int i = 1; i <= 4; i++)
        {
            var cave = Cave("Take-Any #" + i, "a cave of choice", 0xE3, () => draws.One(((int, int)[])[(0x58, 0x0112), (0x60, 0x010F), (0x46, 0x011F)]));
            cave.Wares[0] = new("Blue Potion", 0);
            cave.Wares[1] = new("Boss Heart Container", 0);
        }

        Shop Cave(string name, string hint, int keeper, Func<(int Target, int Room)> look)
        {
            var region = new Region(name, RegionType.Cave, hint);
            world.Add(region);
            world.DynamicRegions.Add(region);
            var (target, room) = look();
            var entrance = world.Region(regions.Pop()).Entrances[0];
            links.ConnectEntrance(entrance, region);
            entrance.Target = target;
            var shop = world.Add(new Shop(region, room, ShopType.TakeAny, keeper, true));
            shop.Active = true;
            return shop;
        }
    }
}
