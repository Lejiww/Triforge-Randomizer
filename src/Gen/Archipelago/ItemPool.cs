// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>Gathers what a player's world holds, puts in their places what has only one, and opens the shops and the caves of choice.</summary>
internal sealed class ItemPool(World world)
{
    private const int Places = 153;

    private readonly Multiworld _all = world.All;
    private readonly int _player = world.Player;
    private Wishes Options => world.Options;
    private PythonRandom Draws => _all.Random;

    /// <summary>What is done in one place and opens others.</summary>
    public static readonly (string Place, Thing What)[] Events =
    [
        ("Agahnim 1", Thing.BeatAgahnim1), ("Agahnim 2", Thing.BeatAgahnim2), ("Dark Blacksmith Ruins", Thing.PickUpPurpleChest), ("Frog", Thing.GetFrog),
        ("Missing Smith", Thing.ReturnSmith), ("Floodgate", Thing.OpenFloodgate), ("Flute Activation Spot", Thing.ActivatedFlute),
        ("Capacity Upgrade Shop", Thing.CapacityUpgradeShop),
    ];

    // what is cut when the pool is too full: Count of one become For of the next; with no next, one goes while there are more than Count
    private static readonly (Thing What, Thing? Into, int Count, int For)[] s_cuts =
    [
        (Thing.PieceOfHeart, Thing.BossHeartContainer, 4, 1), (Thing.ArrowUpgrade5, Thing.ArrowUpgrade10, 8, 4), (Thing.ArrowUpgrade5, Thing.ArrowUpgrade10, 7, 4),
        (Thing.ArrowUpgrade5, Thing.ArrowUpgrade10, 6, 3), (Thing.ArrowUpgrade10, Thing.ArrowUpgrade70, 4, 1), (Thing.BombUpgrade5, Thing.BombUpgrade10, 8, 4),
        (Thing.BombUpgrade5, Thing.BombUpgrade10, 7, 4), (Thing.BombUpgrade5, Thing.BombUpgrade10, 6, 3), (Thing.BombUpgrade10, Thing.BombUpgrade50, 5, 1),
        (Thing.BombUpgrade10, Thing.BombUpgrade50, 4, 1), (Thing.ProgressiveSword, null, 4, 0), (Thing.FighterSword, null, 1, 0), (Thing.MasterSword, null, 1, 0),
        (Thing.TemperedSword, null, 1, 0), (Thing.GoldenSword, null, 1, 0), (Thing.ProgressiveShield, null, 3, 0), (Thing.BlueShield, null, 1, 0),
        (Thing.RedShield, null, 1, 0), (Thing.MirrorShield, null, 1, 0), (Thing.ProgressiveMail, null, 2, 0), (Thing.BlueMail, null, 1, 0), (Thing.RedMail, null, 1, 0),
        (Thing.ProgressiveBow, null, 2, 0), (Thing.Bow, null, 1, 0), (Thing.SilverBow, null, 1, 0), (Thing.Lamp, null, 1, 0),
    ];

    private static readonly Thing[] s_beeable =
        [.. Items.Groups["Rupees"], Thing.Arrows10, Thing.SingleBomb, Thing.Bombs3, Thing.Bombs10, Thing.Nothing];

    /// <summary>A bee instead, as often as the player asked, and it stings as often as they asked.</summary>
    public static Thing Beemized(World world, Thing thing)
    {
        if (world.Shared != null || !s_beeable.Contains(thing))
            return thing;
        var (options, draws) = (world.Options, world.All.Random);
        if (options.BeemizerTotalChance == 0 || draws.Fraction() > options.BeemizerTotalChance / 100.0)
            return thing;
        return options.BeemizerTrapChance == 0 || draws.Fraction() > options.BeemizerTrapChance / 100.0 ? Thing.Bee : Thing.BeeTrap;
    }

    private static readonly Thing[] s_filler = Difficulty.All["normal"].Extras.SelectMany(e => e).ToArray();

    /// <summary>Something to fill a place with.</summary>
    public static Item Filler(World world) => world.Item(Beemized(world, world.All.Random.One(s_filler)));

    private void Event(string place, Thing what)
    {
        var location = world.Location(place);
        _all.PushItem(location, world.Item(what), false);
        location.Locked = true;
    }

    public void Make()
    {
        if (Options.Timer is "ohko" or "timed_ohko")
            world.CanTakeDamage = false;
        _all.PushItem(world.Location("Ganon"), world.Item(Options.Goal is "pedestal" or "triforce_hunt" or "local_triforce_hunt" ? Thing.Nothing : Thing.Triforce), false);
        if (Options.Goal is "triforce_hunt" or "local_triforce_hunt")
        {
            var murahdahla = world.Add(new Location("Murahdahla", new Place(null), world.Region("Light World")));
            murahdahla.AccessRule = world.Bosses.HasTriforcePieces;
            Event("Murahdahla", Thing.Triforce);
        }
        world.Location("Ganon").Locked = true;
        foreach (var (place, what) in Events)
            Event(place, what);

        var (pool, placed, first, more) = Core();
        foreach (var thing in first)
            _all.PushPrecollected(world.Item(thing));
        if (Options.Mode == "standard" && !world.Bosses.HasMeleeWeapon(_all.State))
            FirstWeapon(pool, placed);
        foreach (var (place, thing) in placed)
            world.Location(place).PlaceLocked(world.Item(thing));

        var items = pool.Select(world.Item).ToList();
        // one progressive bow takes the other's number (Progressive Bow (Alt)): Ganon's words tell the two apart by it
        if (world.HasProgressiveBows && items.Find(i => i.Code == 0x64) is { } bow)
            bow.Code = 0x65;

        DungeonItems();
        new Shops(world).SetUp();
        int sold = SoldPlaces();
        double hundred = (Options.RetroBow ? 0.25 : 0) + (Options.SmallKeyShuffle == "universal" ? 0.5 : 0);
        for (int i = 0; i < sold; i++)
            items.Add(world.Item(Beemized(world, Draws.Fraction() < hundred ? Thing.Rupees100 : Thing.Rupees50)));

        Draws.Shuffle(items);
        int count = items.Count;
        var extra = Enumerable.Repeat(Thing.TriforcePiece, more).ToList();
        AddUpgrades(extra);
        items.AddRange(extra.Select(world.Item));
        Draws.Shuffle(items);
        Fit(items, count);

        if (Options.RandomizeCostTypes)
        {
            foreach (var heart in items.Where(i => i.Kind is Thing.BossHeartContainer or Thing.SanctuaryHeartContainer or Thing.PieceOfHeart))
                heart.Class = Class.Progression;
        }
        else if (items.Find(i => i.Kind == Thing.BossHeartContainer) is { } one)
            one.Class |= Class.Progression;
        else
            foreach (var piece in items.Where(i => i.Kind == Thing.PieceOfHeart).Take(4))
                piece.Class |= Class.Progression;

        world.Medallions = (Medallion(Options.MiseryMireMedallion), Medallion(Options.TurtleRockMedallion));
        world.Bosses.Place();
        if (Options.EnemyShuffle)
            world.Foes = Foes.Draw(world);
        _all.ItemPool.AddRange(items);
        if (Options.RetroCaves)
            TakeAnys();
    }

    private static Thing Medallion(string name) => name switch { "ether" => Thing.Ether, "bombos" => Thing.Bombos, _ => Thing.Quake };

    private bool WantsProgressive(PythonRandom draws) => Options.Progressive switch { "grouped_random" => draws.Below(2) == 0, "off" => false, _ => true };

    /// <summary>The pool, what goes in one place only, what one starts with, and the pieces of the Triforce the pool had no room for.</summary>
    private (List<Thing> Pool, List<(string Place, Thing Thing)> Placed, List<Thing> First, int More) Core()
    {
        var level = world.Difficulty;
        var (pool, placed, first) = (new List<Thing>(Difficulty.Always), new List<(string Place, Thing Thing)>(), new List<Thing>());
        if (Options.GlitchesRequired is "overworld_glitches" or "hybrid_major_glitches" or "no_logic" && Options.GlitchBoots)
        {
            first.Add(Thing.PegasusBoots);
            pool.Remove(Thing.PegasusBoots);
            pool.Add(Thing.Rupees20);
        }
        pool.AddRange(WantsProgressive(Draws) ? [Thing.ProgressiveGlove, Thing.ProgressiveGlove] : [Thing.PowerGlove, Thing.TitansMitts]);
        pool.AddRange([Thing.MagicMirror, Thing.MoonPearl]);
        world.ClockMode = Options.Timer switch { "display" => "stopwatch", "ohko" => "ohko", _ => "" };
        pool.AddRange(level.Base);
        for (int i = 0; i < level.BottleCount; i++)
            pool.Add(Draws.One(level.Bottled));
        pool.AddRange(WantsProgressive(Draws) ? level.ProgressiveShield : level.BasicShield);
        pool.AddRange(WantsProgressive(Draws) ? level.ProgressiveArmor : level.BasicArmor);
        pool.AddRange(WantsProgressive(Draws) ? level.ProgressiveMagic : level.BasicMagic);
        if (WantsProgressive(Draws))
        {
            pool.AddRange(level.ProgressiveBow);
            world.HasProgressiveBows = true;
        }
        else if (Options.Swordless || Options.GlitchesRequired == "no_glitches")
        {
            Thing[] bows = [Thing.Bow, Thing.SilverBow];
            pool.AddRange(bows);
            if (Options.ItemPool == "easy")
                pool.AddRange(bows);
        }
        else
            pool.AddRange(level.BasicBow);
        pool.AddRange(Options.Swordless ? level.Swordless : WantsProgressive(Draws) ? level.ProgressiveSword : level.BasicSword);

        int left = Places - pool.Count;
        if (Options.Timer is "timed" or "timed_countdown")
        {
            pool.AddRange(level.TimedOther);
            left -= level.TimedOther.Length;
            world.ClockMode = Options.Timer == "timed" ? "stopwatch" : "countdown";
        }
        else if (Options.Timer == "timed_ohko")
        {
            pool.AddRange(level.TimedOhko);
            left -= level.TimedOhko.Length;
            world.ClockMode = "countdown-ohko";
        }

        int more = 0;
        if (Options.Goal.Contains("triforce_hunt"))
        {
            int required = Options.TriforcePiecesRequired;
            int total = Options.TriforcePiecesMode switch
            {
                "extra" => required + Options.TriforcePiecesExtra,
                "percentage" => (int)Math.Round(required * (Options.TriforcePiecesPercentage / 100.0)),
                _ => Options.TriforcePiecesAvailable,
            };
            int pieces = Math.Min(90, Math.Max(total, required)), core = Math.Min(left, pieces);
            more = pieces - core;
            pool.AddRange(Enumerable.Repeat(Thing.TriforcePiece, Math.Max(core, 0)));
            left -= core;
            (world.TreasureHuntRequired, world.TreasureHuntTotal) = (required % 999, total);
        }

        foreach (var extra in level.Extras)
        {
            if (left >= extra.Length)
            {
                pool.AddRange(extra);
                left -= extra.Length;
                continue;
            }
            if (left > 0)
                pool.AddRange(Draws.Some(extra, left));
            break;
        }
        if (Options.RetroBow)
            for (int i = 0; i < pool.Count; i++)
                if (pool[i] is Thing.SingleArrow or Thing.Arrows10 or Thing.ArrowUpgrade5 or Thing.ArrowUpgrade10 or Thing.ArrowUpgrade70)
                    pool[i] = Thing.Rupees5;
        if (Options.Goal == "pedestal")
        {
            placed.Add(("Master Sword Pedestal", Thing.Triforce));
            foreach (var rupees in (Thing[])[Thing.Rupees5, Thing.Rupees20, Thing.Rupees50, Thing.Rupees100, Thing.Rupees300])
                if (pool.Remove(rupees))
                    break;
        }
        if (Options.SmallKeyShuffle == "universal")
        {
            pool.AddRange(level.UniversalKeys);
            if (Options.Mode == "standard" && Options.KeyDropShuffle)
            {
                // four keys on the way of the escape
                var at = new List<string>();
                foreach (var next in (string[][])[["Secret Passage", "Hyrule Castle - Map Guard Key Drop"],
                    ["Hyrule Castle - Boomerang Guard Key Drop", "Hyrule Castle - Boomerang Chest", "Hyrule Castle - Map Chest"],
                    ["Hyrule Castle - Big Key Drop", "Hyrule Castle - Zelda's Chest", "Sewers - Dark Cross"], ["Sewers - Key Rat Key Drop"]])
                {
                    at.AddRange(next);
                    string place = Draws.One(at);
                    at.Remove(place);
                    placed.Add((place, Thing.SmallKeyUniversal));
                }
                pool.RemoveRange(pool.Count - 3, 3);
            }
        }
        return (pool, placed, first, more);
    }

    /// <summary>In Standard, one's uncle gives something to fight with.</summary>
    private void FirstWeapon(List<Thing> pool, List<(string Place, Thing Thing)> placed)
    {
        var weapons = new List<Thing>();
        bool sword = false, bow = false;
        foreach (var thing in pool)
            switch (thing)
            {
                case Thing.ProgressiveSword or Thing.FighterSword or Thing.MasterSword or Thing.TemperedSword or Thing.GoldenSword:
                    if (!sword)
                        weapons.Add(thing);
                    sword = true;
                    break;
                case Thing.ProgressiveBow or Thing.Bow:
                    if (!bow)
                        weapons.Add(thing);
                    bow = true;
                    break;
                case Thing.Hammer or Thing.FireRod or Thing.CaneOfSomaria or Thing.CaneOfByrna:
                case Thing.Bombs10 when !Options.BomblessStart:
                case Thing.BombUpgrade10 or Thing.BombUpgrade50 when Options.BomblessStart:
                    if (!weapons.Contains(thing))
                        weapons.Add(thing);
                    break;
            }
        var weapon = Draws.One(weapons);
        placed.Add(("Link's Uncle", weapon));
        pool.Remove(weapon);

        // what is used up (arrows, bombs, magic) does not run out during the escape when the enemies have more health
        if (weapon is not (Thing.Bow or Thing.ProgressiveBow or Thing.Bombs10 or Thing.BombUpgrade10 or Thing.BombUpgrade50 or Thing.CaneOfSomaria or Thing.CaneOfByrna)
            || Options.EnemyHealth is "default" or "easy")
            return;
        if (!Options.BomblessStart || weapon is Thing.BombUpgrade10 or Thing.BombUpgrade50)
            world.EscapeAssist.Add("bombs");
        else if (weapon is Thing.Bow or Thing.ProgressiveBow)
            world.EscapeAssist.Add("arrows");
        else if (weapon is Thing.CaneOfSomaria or Thing.CaneOfByrna)
            world.EscapeAssist.Add("magic");
    }

    private void DungeonItems()
    {
        var items = world.Dungeons.Values.SelectMany(d => d.Own()).Where(i => !world.DungeonLocal.Contains(i.Kind)).ToList();
        foreach (var (name, key) in Archipelago.Places.Keys)
        {
            var drop = world.Item(key.Key);
            if (!Options.KeyDropShuffle)
            {
                if (items.FindIndex(drop.Is) is >= 0 and var at)
                    items.RemoveAt(at);
                else
                {
                    string own = drop.Name[(drop.Name.IndexOf('(') + 1)..^1];
                    if (Options.Mode == "inverted" && own is "Agahnims Tower" or "Ganons Tower")
                        own = "Inverted " + own;
                    var dungeon = world.Dungeons[own];
                    if (dungeon.SmallKeys.FindIndex(drop.Is) is >= 0 and var small)
                        dungeon.SmallKeys.RemoveAt(small);
                    else if (drop.Is(dungeon.BigKey))
                        dungeon.BigKey = null;
                }
                var location = world.Location(name);
                location.PlaceLocked(drop);
                location.At = null;
            }
            else if (drop.Type == "SmallKey" && Options.SmallKeyShuffle == "universal")
                _all.ItemPool.Add(world.Item(Beemized(world, Thing.SmallKeyUniversal)));
        }

        var extras = world.Difficulty.Extras.SelectMany(e => e).ToArray();
        List<Thing> instead = [.. extras, .. extras];
        Draws.Shuffle(instead);
        for (int i = items.Count - 1; i >= 0; i--)
            if (items[i].Type switch
            {
                "SmallKey" => Options.SmallKeyShuffle, "BigKey" => Options.BigKeyShuffle, "Compass" => Options.CompassShuffle, "Map" => Options.MapShuffle, _ => null,
            } == "start_with")
            {
                _all.PushPrecollected(items[i]);
                items.RemoveAt(i);
                _all.ItemPool.Add(world.Item(instead[^1]));
                instead.RemoveAt(instead.Count - 1);
            }
        _all.ItemPool.AddRange(items);
    }

    /// <summary>How many places of the shops are left to fill.</summary>
    private int SoldPlaces()
    {
        int sold = Math.Min(Options.ShopItemSlots, Options.IncludeWitchHut ? 30 : 27);
        if (Options.RetroBow)
        {
            sold = 0;
            foreach (var spot in world.Shops.Where(s => s.Type == ShopType.Shop).SelectMany(s => s.Region.Locations).Where(l => l.ShopSlot != null))
                if (spot.Shop.Wares[spot.ShopSlot.Value].Item == Thing.SingleArrow)
                    spot.PlaceLocked(world.Item(Thing.SingleArrow));
                else
                    sold++;
        }
        return Options.ShuffleCapacityUpgrades == "off" ? sold : sold + 2;
    }

    private void AddUpgrades(List<Thing> extra)
    {
        string shuffle = Options.ShuffleCapacityUpgrades;
        if (shuffle == "off" && !Options.BomblessStart)
            return;
        bool progressive = WantsProgressive(world.Random);
        Thing bombs = progressive ? Thing.BombUpgrade5 : Thing.BombUpgrade10, arrows = progressive ? Thing.ArrowUpgrade5 : Thing.ArrowUpgrade10;
        if (shuffle == "on_combined")
            extra.Add(Thing.BombUpgrade50);
        else if (shuffle == "on")
        {
            extra.AddRange(Enumerable.Repeat(Thing.BombUpgrade5, 6));
            extra.Add(bombs);
            if (Options.BomblessStart)
                extra.Add(bombs);
        }
        else
            extra.Add(Thing.BombUpgrade10);
        if (shuffle == "off" || Options.RetroBow)
            return;
        if (shuffle == "on_combined")
            extra.Add(Thing.ArrowUpgrade70);
        else
            extra.AddRange([.. Enumerable.Repeat(Thing.ArrowUpgrade5, 6), arrows]);
    }

    /// <summary>No more than there are places: what is worth nothing goes first, then what there is too much of.</summary>
    private void Fit(List<Item> items, int count)
    {
        var gone = new List<Item>();
        while (items.Count > count)
        {
            int junk = items.FindIndex(i => i.Class is Class.Filler or Class.Trap);
            if (junk >= 0)
            {
                gone.Add(items[junk]);
                items.RemoveAt(junk);
                continue;
            }
            while (items.Count > count)
                Cut(items, gone);
        }
        if (items.Count < count)
            items.AddRange(gone.GetRange(gone.Count - (count - items.Count), count - items.Count));
    }

    private void Cut(List<Item> items, List<Item> gone)
    {
        foreach (var (what, into, count, more) in s_cuts)
        {
            bool cut;
            if (into is { } next)
            {
                cut = items.Count(i => i.Kind == what) >= count;
                if (cut)
                {
                    for (int i = 0; i < count; i++)
                    {
                        items.RemoveAt(items.FindIndex(x => x.Kind == what));
                        gone.Add(world.Item(what));
                    }
                    for (int i = 0; i < more; i++)
                        items.Add(world.Item(next));
                }
                // (counted so even when nothing is cut)
                if (what == Thing.PieceOfHeart && world.LogicalHeartPieces != 0)
                {
                    world.LogicalHeartPieces -= count;
                    world.LogicalHeartContainers += more;
                }
            }
            else if (cut = items.Count(i => i.Kind == what) > count)
            {
                items.RemoveAt(items.FindIndex(x => x.Kind == what));
                gone.Add(world.Item(what));
            }
            if (cut)
                return;
        }
        var bottles = items.FindAll(i => Items.Bottles.Contains(i.Kind));
        if (bottles.Count <= 4)
            throw new Gen.FillException($"there is no room for all the items of player {_player}");
        var bottle = Draws.One(bottles);
        items.RemoveAt(items.FindIndex(bottle.Is));
        gone.Add(bottle);
    }

    private static readonly string[] s_takeAnys = ((string[])
    [
        "Snitch Lady (East)", "Snitch Lady (West)", "Bush Covered House", "Light World Bomb Hut", "Fortune Teller (Light)", "Lake Hylia Fortune Teller",
        "Lumberjack House", "Bonk Fairy (Light)", "Bonk Fairy (Dark)", "Lake Hylia Healer Fairy", "Swamp Healer Fairy", "Desert Healer Fairy",
        "Dark Lake Hylia Healer Fairy", "Dark Lake Hylia Ledge Healer Fairy", "Dark Desert Healer Fairy", "Dark Death Mountain Healer Fairy", "Long Fairy Cave",
        "Good Bee Cave", "20 Rupee Cave", "Kakariko Gamble Game", "50 Rupee Cave", "Lost Woods Gamble", "Hookshot Fairy", "Palace of Darkness Hint",
        "East Dark World Hint", "Archery Game", "Dark Lake Hylia Ledge Hint", "Dark Lake Hylia Ledge Spike Cave", "Fortune Teller (Dark)", "Dark Sanctuary Hint",
        "Dark Desert Hint",
    ]).Order(StringComparer.Ordinal).ToArray(), s_takeAnysInverted = s_takeAnys.Where(t => t is not ("Dark Sanctuary Hint" or "Archery Game")).ToArray();

    /// <summary>The caves where one takes one thing: a sword in the first, a heart or a potion in the four others.</summary>
    private void TakeAnys()
    {
        var caves = Draws.Some(Options.Mode == "inverted" ? s_takeAnysInverted : s_takeAnys, 5);
        var links = new Links(world, Draws);
        Shop Open(string name, string hint, int room, int keeper, int target, int saved)
        {
            var region = world.Add(new Region(name, RegionType.Cave, hint, world));
            var way = world.Region(caves[^1]).Entrances[0];
            caves.RemoveAt(caves.Count - 1);
            links.ConnectEntrance(way.Name, name);
            way.Target = target;
            region.Shop = new Shop(region, ShopType.TakeAny, room, keeper, true, true, saved);
            world.Shops.Add(region.Shop);
            return region.Shop;
        }
        Location Hold(Shop shop, int slot) =>
            world.Add(new Location(shop.Region.Name, new Place(null, [Shops.Numbers[shop.Region.Name]]), shop.Region) { ShopSlot = slot });

        var swords = Open("Old Man Sword Cave", "the sword cave", 0x0112, 0xE2, 0x58, Shops.Slots);
        var at = Enumerable.Range(0, _all.ItemPool.Count).Where(i => _all.ItemPool[i] is { Type: "Sword" } item && item.Player == _player).ToList();
        if (at.Count > 0)
        {
            int which = Draws.One(at);
            var sword = _all.ItemPool[which];
            _all.ItemPool.RemoveAt(which);
            _all.ItemPool.Add(world.Item(Thing.Rupees20));
            swords.Sell(0, new(sword.Kind, 0));
            Hold(swords, 0).PlaceLocked(sword);
        }
        else
            swords.Sell(0, new(Thing.Rupees300, 0));
        for (int i = 1; i <= 4; i++)
        {
            // (the kind of cave is drawn before which one it is)
            var (target, room) = Draws.One([(0x58, 0x0112), (0x60, 0x010F), (0x46, 0x011F)]);
            var cave = Open("Take-Any #" + i, "a cave of choice", room, 0xE3, target, Shops.Slots + i);
            cave.Sell(0, new(Thing.BluePotion, 0));
            cave.Sell(1, new(Thing.BossHeartContainer, 0));
            Hold(cave, 1).PlaceLocked(world.Item(Thing.BossHeartContainer));
        }
    }
}
