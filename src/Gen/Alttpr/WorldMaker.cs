// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>
/// Makes a world's seed: its prizes, its bosses, its shops, its items (<see cref="Filler"/>), then all that is said in it.
/// The order everything is drawn in is the site's: the same draws make the same seed.
/// </summary>
internal sealed class WorldMaker(World world)
{
    private static readonly string[] s_bossesOutOfThePool = ["Agahnim", "Agahnim2"];
    private Dice Dice => world.Dice;

    private Item Of(Id id) => world.Item(id);

    /// <exception cref="Gen.FillException">These draws lead nowhere: others may.</exception>
    public void Make()
    {
        Equip();
        var (dungeon, advancement, nice, junk) = Prepare();
        new Filler(world).Fill(dungeon, advancement, nice, junk);
        Say();
        Credits();
        Hints.Apply(world, advancement);
    }

    /// <summary>What a new game starts with, when nothing else was asked for.</summary>
    public void Equip()
    {
        if (world.Equipped.Count == 0)
            world.Equipped.AddRange(new[]
            {
                Id.BossHeartContainer, Id.BossHeartContainer, Id.BossHeartContainer, Id.BombUpgrade10, Id.ArrowUpgrade10, Id.ArrowUpgrade10, Id.ArrowUpgrade10,
            }.Select(Of));
    }

    private (List<Item> Dungeon, List<Item> Advancement, List<Item> Nice, List<Item> Junk) Prepare()
    {
        string goal = world.Text("goal"), logic = world.Text("logic"), weapons = world.Text("mode.weapons");
        bool custom = world.Text("difficulty") == "custom", basic = world.Text("itemPlacement") == "basic";
        if (goal == "completionist")
            world.Set("accessibility", "locations");
        if (goal == "pedestal")
            world.Locations["Master Sword Pedestal"].SetItem(Of(Id.Triforce));
        else if (goal is "ganon" or "fast_ganon" or "dungeons" or "ganonhunt" or "completionist")
            world.Locations["Ganon"].SetItem(Of(Id.Triforce));

        var dungeon = world.DungeonPool();
        var advancement = world.AdvancementPool();
        var nice = world.NicePool();
        var junk = world.JunkPool();

        // (the glitches start with the boots)
        if (logic is "MajorGlitches" or "HybridMajorGlitches" or "OverworldGlitches" or "NoLogic" && !custom)
        {
            world.Equipped.Add(Of(Id.PegasusBoots));
            if (advancement.Remove(Of(Id.PegasusBoots)))
                junk.Add(Of(Id.TwentyRupees));
        }
        if (world.Text("mode.state") != "standard")
            world.Equipped.Add(Of(Id.RescueZelda));

        OpenShops();
        foreach (var medallion in world.GetRegion("Medallions").Locations.List)
            if (!medallion.HasItem())
                medallion.SetItem(Of(Dice.Between(0, 2) switch { 0 => Id.Ether, 1 => Id.Bombos, _ => Id.Quake }));
        PlaceBosses();
        PlacePrizes(5);
        foreach (var fountain in world.GetRegion("Fountains").Locations.List)
            if (!fountain.HasItem())
                fountain.SetItem(world.Bottle(filled: true));
        ShuffleDrops();

        world.Locations["Pyramid Fairy - Bow"].SetItem(Of(world.On("region.pyramidBowUpgrade") ? Id.BowAndSilverArrows : Id.BowAndArrows));

        bool heartsInPool = world.On("region.bossHeartsInPool", true);
        if (world.On("region.bossesHaveItem") || !heartsInPool)
        {
            var item = heartsInPool ? world.Item(world.Text("region.bossesHaveItem")) : Of(Id.BossHeartContainer);
            foreach (string place in new[]
            {
                "Desert Palace - Boss", "Eastern Palace - Boss", "Ice Palace - Boss", "Misery Mire - Boss", "Palace of Darkness - Boss",
                "Skull Woods - Boss", "Swamp Palace - Boss", "Thieves' Town - Boss", "Turtle Rock - Boss", "Tower of Hera - Boss",
            })
                world.Locations[place].SetItem(item);
        }

        // Swords, bottles, hearts and mails are not all needed: most of them come after the rest.
        static List<Item> TakeOut(List<Item> from, Predicate<Item> which)
        {
            var taken = from.FindAll(which);
            from.RemoveAll(which);
            return taken;
        }
        nice.AddRange(TakeOut(advancement, i => i.Id == Id.SilverArrowUpgrade));
        var swords = TakeOut(advancement, i => i.Is(Kind.Sword));
        var bottles = TakeOut(advancement, i => i.Is(Kind.Bottle));
        swords.AddRange(TakeOut(nice, i => i.Is(Kind.Sword)));
        var hearts = TakeOut(nice, i => i.Is(Kind.Health));
        var mails = TakeOut(nice, i => i.Is(Kind.Armor));
        hearts.AddRange(TakeOut(junk, i => i.Is(Kind.Health)));
        (basic ? advancement : nice).AddRange(hearts);
        (basic ? advancement : nice).AddRange(mails);

        Item Sword()
        {
            if (swords.Count == 0)
                return null;
            var sword = swords[^1];
            swords.RemoveAt(swords.Count - 1);
            return sword;
        }
        if (weapons == "swordless")
        {
            nice.AddRange(swords.Select(_ => Of(Id.TwentyRupees2)));
            var held = world.CollectItems();
            if (!held.Merge(advancement).Has(Id.ProgressiveBow, 2) && !held.Has(Id.SilverArrowUpgrade) && !held.Has(Id.BowAndSilverArrows)
                && !nice.Contains(Of(Id.SilverArrowUpgrade)) && !custom)
                advancement.Add(Of(Id.SilverArrowUpgrade));
        }
        else if (weapons == "vanilla")
        {
            world.Locations["Link's Uncle"].SetItem(Of(Id.UncleSword).To(Sword() ?? throw new Gen.FillException("no sword for the uncle")));
            world.Locations["Pyramid Fairy - Left"].SetItem(Sword());
            world.Locations["Blacksmith"].SetItem(Sword());
            var last = Sword();
            if (!world.Locations["Master Sword Pedestal"].HasItem(Of(Id.Triforce)))
                world.Locations["Master Sword Pedestal"].SetItem(last);
            else
                junk.Add(Of(Id.TwentyRupees));
        }
        else
        {
            if (Sword() is { } first)
            {
                var uncles = Of(Id.UncleSword).To(first);
                if (weapons == "assured")
                {
                    world.Equipped.Add(uncles);
                    junk.Add(Of(Id.FiftyRupees));
                }
                else
                    advancement.Add(uncles);
            }
            if (Sword() is { } master)
                advancement.Add(master);
            if (world.On("region.requireBetterSword") && Sword() is { } tempered)
                advancement.Add(tempered);
            if (swords.Count > 0 && world.On("region.takeAnys"))
            {
                Sword();   // (an old man has it)
                junk.Add(Of(Id.TwentyRupees));
            }
            nice.AddRange(swords);
        }
        if (bottles.Count > 0)
        {
            advancement.Add(bottles[^1]);
            bottles.RemoveAt(bottles.Count - 1);
        }
        nice.AddRange(bottles);

        if (world.On("rom.rupeeBow"))
            junk.AddRange(TakeOut(junk, i => i.Is(Kind.Arrow) || i.Is(Kind.ArrowUpgrade)).Select(_ => Of(Id.FiveRupees)));

        if (world.On("region.forceSkullWoodsKey") && dungeon.Remove(Of(Id.KeyD3)))
            world.Locations["Skull Woods - Pinball Room"].SetItem(Of(Id.KeyD3));

        // what may leave its dungeon
        if (world.On("region.wildBigKeys"))
            advancement.AddRange(TakeOut(dungeon, i => i.Is(Kind.BigKey)));
        if (world.On("region.wildKeys"))
            advancement.AddRange(TakeOut(dungeon, i => i.Is(Kind.Key) && (world.Text("mode.state") != "standard" || i.Id != Id.KeyH2 || logic == "NoLogic")));
        if (world.On("region.wildMaps"))
            advancement.AddRange(TakeOut(dungeon, i => i.Is(Kind.Map)));
        if (world.On("region.wildCompasses"))
            advancement.AddRange(TakeOut(dungeon, i => i.Is(Kind.Compass)));

        return (dungeon, Dice.Shuffle(advancement), Dice.Shuffle(nice), Dice.Shuffle(junk));
    }

    // ---- bosses

    // The rooms where the fewest fit come first.
    private static readonly (string Region, string Level)[] s_arenas =
    [
        ("Ganons Tower", "top"), ("Ganons Tower", "middle"), ("Tower of Hera", ""), ("Skull Woods", ""), ("Eastern Palace", ""), ("Desert Palace", ""),
        ("Palace of Darkness", ""), ("Swamp Palace", ""), ("Thieves Town", ""), ("Ice Palace", ""), ("Misery Mire", ""), ("Turtle Rock", ""),
        ("Ganons Tower", "bottom"),
    ];

    /// <summary>Those another randomizer chose, as its spoiler says them.</summary>
    public static void SetBosses(World world, System.Text.Json.Nodes.JsonObject held)
    {
        foreach (string dungeon in new[] { "Eastern Palace", "Desert Palace", "Tower of Hera", "Palace of Darkness", "Swamp Palace", "Skull Woods", "Thieves Town",
            "Ice Palace", "Misery Mire", "Turtle Rock" })
            world.GetRegion(dungeon).SetBoss(world.Bosses[held[dungeon.Replace(" of ", " Of ")].GetValue<string>()]);
        foreach (string level in new[] { "Basement", "Middle", "Top" })
            world.GetRegion("Ganons Tower").SetBoss(world.Bosses[held["Ganons Tower " + level].GetValue<string>()], level == "Basement" ? "bottom" : level.ToLowerInvariant());
    }

    /// <summary>Who is fought where; its own boss in each room when they are not shuffled.</summary>
    public void PlaceBosses()
    {
        bool swordless = world.Text("mode.weapons") == "swordless";
        if (swordless)
            world.GetRegion("Ice Palace").SetBoss(world.Bosses["Kholdstare"]);
        var arenas = s_arenas.Where(a => !swordless || a.Region != "Ice Palace").ToList();
        var all = world.Bosses.Values.ToList();
        var placeable = all.FindAll(b => !s_bossesOutOfThePool.Contains(b.Name) && !(swordless && b.Name == "Kholdstare"));
        switch (world.Text("enemizer.bossShuffle"))
        {
            case "random":
                foreach (var (name, level) in arenas)
                {
                    Boss boss;
                    do
                        boss = Dice.One(all);
                    while (!world.GetRegion(name).CanPlaceBoss(boss.Name, level));
                    world.GetRegion(name).SetBoss(boss, level);
                }
                break;
            case "full":     // (each once, three of them twice)
                Deal(Dice.Shuffle(placeable.Concat(Dice.Some(placeable, 3))));
                break;
            case "simple":   // (as many of each as in the game)
                Deal(Dice.Shuffle(placeable.Concat(new[] { "Armos Knights", "Lanmolas", "Moldorm" }.Select(n => world.Bosses[n]))));
                break;
            default:
                foreach (var (name, level, boss) in new[]
                {
                    ("Eastern Palace", "", "Armos Knights"), ("Desert Palace", "", "Lanmolas"), ("Tower of Hera", "", "Moldorm"),
                    ("Palace of Darkness", "", "Helmasaur King"), ("Swamp Palace", "", "Arrghus"), ("Skull Woods", "", "Mothula"),
                    ("Thieves Town", "", "Blind"), ("Ice Palace", "", "Kholdstare"), ("Misery Mire", "", "Vitreous"), ("Turtle Rock", "", "Trinexx"),
                    ("Ganons Tower", "bottom", "Armos Knights"), ("Ganons Tower", "middle", "Lanmolas"), ("Ganons Tower", "top", "Moldorm"),
                })
                    world.GetRegion(name).SetBoss(world.Bosses[boss], level);
                break;
        }
        world.GetRegion("Hyrule Castle Tower").SetBoss(world.Bosses["Agahnim"]);
        world.GetRegion("Ganons Tower").SetBoss(world.Bosses["Agahnim2"]);

        void Deal(List<Boss> order)
        {
            var bosses = new Queue<Boss>(order);
            foreach (var (name, level) in arenas)
            {
                int refused = 0;
                while (!world.GetRegion(name).CanPlaceBoss(bosses.Peek().Name, level))
                {
                    if (++refused > bosses.Count)
                        throw new Gen.FillException("no boss left for " + name);
                    bosses.Enqueue(bosses.Dequeue());
                }
                world.GetRegion(name).SetBoss(bosses.Dequeue(), level);
            }
        }
    }

    // ---- prizes

    private static readonly (string Place, Id Prize)[] s_crystals =
    [
        ("Palace of Darkness - Prize", Id.Crystal1), ("Swamp Palace - Prize", Id.Crystal2), ("Skull Woods - Prize", Id.Crystal3),
        ("Thieves' Town - Prize", Id.Crystal4), ("Ice Palace - Prize", Id.Crystal5), ("Misery Mire - Prize", Id.Crystal6), ("Turtle Rock - Prize", Id.Crystal7),
    ];
    private static readonly (string Place, Id Prize)[] s_pendants =
    [
        ("Eastern Palace - Prize", Id.PendantOfCourage), ("Desert Palace - Prize", Id.PendantOfPower), ("Tower of Hera - Prize", Id.PendantOfWisdom),
    ];

    private void PlacePrizes(int attempts)
    {
        var places = Dice.Some(world.Locations.List.Where(l => l.IsPrize), 15);
        var crystals = places.FindAll(l => l.Spot == Spot.PrizeCrystal);
        var pendants = places.FindAll(l => l.Spot == Spot.PrizePendant);
        foreach (var (theirs, setting) in new[] { (s_crystals, "prize.shuffleCrystals"), (s_pendants, "prize.shufflePendants") })
            if (!world.On(setting, true))
                foreach (var (place, prize) in theirs)
                    world.Locations[place].SetItem(Of(prize));

        var placed = places.Where(l => l.HasItem()).Select(l => l.Item.Id).ToHashSet();
        var left = Dice.Shuffle(new[]
        {
            Id.Crystal1, Id.Crystal2, Id.Crystal3, Id.Crystal4, Id.Crystal5, Id.Crystal6, Id.Crystal7,
            Id.PendantOfCourage, Id.PendantOfPower, Id.PendantOfWisdom,
        }.Where(id => !placed.Contains(id)).Select(Of));
        bool anywhere = world.On("prize.crossWorld", true);

        var prizes = anywhere ? left.ToList() : left.FindAll(i => i.Is(Kind.Crystal));
        if (Failed(crystals) || Failed(pendants, anywhere ? null : left.FindAll(i => i.Is(Kind.Pendant))))
            PlacePrizes(attempts - 1);

        // Each where it can be had with all the items and the prizes still to place; true: all is to be done again.
        bool Failed(List<Location> group, List<Item> others = null)
        {
            prizes = others ?? prizes;
            var empty = group.FindAll(l => !l.HasItem());
            foreach (var place in empty)
            {
                Item prize = null;
                Items assumed = null;
                for (int i = prizes.Count; i > 0 && prize is null; i--)
                {
                    prize = prizes[^1];
                    prizes.RemoveAt(prizes.Count - 1);
                    world.ResetCollected();
                    assumed = world.CollectItems(new Items(world.DungeonPool().Concat(world.AdvancementPool()).Concat(prizes)));
                    if (place.CanAccess(assumed))
                        continue;
                    prizes.Insert(0, prize);
                    prize = null;
                }
                if (prize is null)
                    continue;
                place.SetItem(prize);
                if (!world.WinsFrom(assumed))
                    return Again(place);
            }
            return group.Find(l => !l.HasItem()) is { } missing && Again(missing);

            bool Again(Location where)
            {
                if (attempts <= 0)
                    throw new Gen.FillException("cannot place the prize of " + where.Name);
                foreach (var place in empty)
                    place.SetItem(null);
                return true;
            }
        }
    }

    // ---- shops

    private void OpenShops()
    {
        var shops = world.Shops;
        foreach (var shop in shops.Where(s => s.Kind != ShopKind.TakeAny))
            shop.Active = true;
        bool rupeeBow = world.On("rom.rupeeBow"), keysSold = world.On("rom.genericKeys"), takeAnys = world.On("region.takeAnys"), hard = world.On("shops.HardMode");
        if (hard)
            world.GetShop("Capacity Upgrade").ClearInventory();
        var insteadOfShields = world.Item(world.Text("item.overflow.replacement.Shield", "TwentyRupees2"));
        int shields = world.Number("item.overflow.count.Shield", 3);
        if (shields < 2)
            world.GetShop("Dark World Forest Shop").AddInventory(0, insteadOfShields, 500);
        if (shields < 1)
            foreach (string name in new[] { "Dark World Potion Shop", "Dark World Lumberjack Hut Shop", "Dark World Outcasts Shop", "Dark World Lake Hylia Shop" })
                world.GetShop(name).AddInventory(1, insteadOfShields, 50);
        if (!keysSold && !rupeeBow && !takeAnys)
            return;

        if (takeAnys)
        {
            foreach (var cave in Dice.Some(shops.Where(s => s.Kind == ShopKind.TakeAny), 4))
            {
                cave.Active = true;
                cave.Keeper = Shop.OldMan;
                cave.AddInventory(0, Of(Id.BluePotion), 0).AddInventory(1, Of(Id.BossHeartContainer), 0);
            }
            var swordCave = Dice.One(shops.FindAll(s => s.Kind == ShopKind.TakeAny && !s.Active));
            swordCave.Active = true;
            swordCave.Keeper = Shop.OldMan;
            swordCave.AddInventory(0, Of(world.Text("mode.weapons") is "swordless" or "vanilla" ? Id.ThreeHundredRupees : Id.ProgressiveSword), 0);
        }
        foreach (var shop in Dice.Some(shops.Where(s => s.Kind == ShopKind.Plain && (!world.IsInverted || s.Name != "Dark World Lake Hylia Shop")), 5))
        {
            shop.Active = true;
            if (rupeeBow)
                shop.AddInventory(0, Of(Id.ShopArrow), 80);
            if (keysSold)
                shop.AddInventory(1, Of(Id.ShopKey), 100);
            shop.AddInventory(2, Of(Id.TenBombs), 50);
        }
        if (!rupeeBow)
            return;
        var forest = world.GetShop("Dark World Forest Shop");
        forest.Active = true;
        foreach (var ware in forest.Wares.Where(w => w.Item.Is(Kind.Arrow)).ToList())
            forest.AddInventory(ware.Slot, Of(Id.ShopArrow), 80);
        var pond = world.GetShop("Capacity Upgrade").ClearInventory();
        if (!hard)
            pond.AddInventory(0, Of(Id.BombUpgrade5), 100, 7);
    }

    // ---- what the enemies drop: the game's own packs, in another order

    private static readonly string[][] s_packs =
    [
        ["Heart", "Heart", "Heart", "Heart", "RupeeGreen", "Heart", "Heart", "RupeeGreen"],
        ["RupeeBlue", "RupeeGreen", "RupeeBlue", "RupeeRed", "RupeeBlue", "RupeeGreen", "RupeeBlue", "RupeeBlue"],
        ["MagicRefillFull", "MagicRefillSmall", "MagicRefillSmall", "RupeeBlue", "MagicRefillFull", "MagicRefillSmall", "Heart", "MagicRefillSmall"],
        ["BombRefill1", "BombRefill1", "BombRefill1", "BombRefill4", "BombRefill1", "BombRefill1", "BombRefill8", "BombRefill1"],
        ["ArrowRefill5", "Heart", "ArrowRefill5", "ArrowRefill10", "ArrowRefill5", "Heart", "ArrowRefill5", "ArrowRefill10"],
        ["MagicRefillSmall", "RupeeGreen", "Heart", "ArrowRefill5", "MagicRefillSmall", "BombRefill1", "RupeeGreen", "Heart"],
        ["Heart", "Fairy", "MagicRefillFull", "RupeeRed", "BombRefill8", "Heart", "RupeeRed", "ArrowRefill10"],
    ];

    private void ShuffleDrops()
    {
        if (world.On("customPrizePacks"))
            return;
        var packs = Dice.Shuffle(s_packs);
        for (int i = 0; i < packs.Count; i++)
            packs[i].CopyTo(world.Drops[i.ToString()], 0);
    }

    // ---- what is said

    private void Say()
    {
        var texts = world.TextsSaid;
        Location Where(Id id) => world.LocationsWith(Of(id)).FirstOrDefault();
        string RegionOf(Id id) => (Where(id) ?? throw new Gen.FillException("nowhere: " + id)).Region.Name;

        if (world.IsStandard && world.On("spoil.BootsLocation"))
        {
            var boots = Where(Id.PegasusBoots);
            texts["uncle_leaving_text"] = texts["sign_east_of_links_house"] =
                world.Equipped.Any(i => i.Id == Id.PegasusBoots) ? "Lonk! Boots\nare on\nyour feet."
                : boots == null ? "I couldn't\nfind the Boots\ntoday.\nRIP me."
                : boots.Name switch
                {
                    "Link's House" => "Lonk!\nYou'll never\nfind the boots.",
                    "Maze Race" => "Boots at race?\nSeed confirmed\nimpossible.",
                    "Link's Uncle" => "Ganon offered\nme the Boots.\nTime to run!",
                    _ => "Lonk! Boots\nare in the\n" + boots.Region.Name,
                };
        }
        else
            texts["uncle_leaving_text"] = Dice.First(Lines.Uncle);
        texts["sahasrahla_bring_courage"] = "Want something\nfor free? Go\nearn the green\npendant in\n" + RegionOf(Id.PendantOfCourage) + "\nand I'll give\nyou something.";
        texts["bomb_shop"] = "bring me the\ncrystals from\n" + RegionOf(Id.Crystal5) + "\nand\n" + RegionOf(Id.Crystal6) + "\nso I can make\na big bomb!";
        texts["blind_by_the_light"] = Dice.First(Lines.Blind);
        texts["kakariko_tavern_fisherman"] = Dice.First(Lines.TavernMan);
        texts["ganon_fall_in"] = Dice.First(Lines.Ganon);
        texts["ganon_phase_3_alt"] = "Got wax in\nyour ears?\nI cannot die!";

        // where the silver arrows are: the second of the two bows, whichever it is
        static string Arrows(Location place) => "Did you find\nthe arrows in\n" + (place.Region.Name == "Ganons Tower" ? "My tower?" : place.Region.Name);
        var silver = Where(Id.SilverArrowUpgrade) ?? Where(Id.BowAndSilverArrows);
        var bows = Dice.Some(world.LocationsWith(Of(Id.ProgressiveBow)), 2);
        if (bows.Count >= 2 && world.Number("item.overflow.count.Bow", 2) >= 2)
        {
            texts["ganon_phase_3_no_silvers"] = Arrows(bows[1]);
            bows[1].SetItem(new Item(Id.ProgressiveBow, Kind.Bow, 0x65));
            texts["ganon_phase_3_no_silvers_alt"] = Arrows(bows[0]);
        }
        else if (silver != null)
            texts["ganon_phase_3_no_silvers"] = texts["ganon_phase_3_no_silvers_alt"] = Arrows(silver);
        else
        {
            string none = Dice.First(Lines.NoSilvers);
            texts["ganon_phase_3_no_silvers"] = texts["ganon_phase_3_no_silvers_alt"] =
                world.Text("item.pool", "normal") == "crowd_control" ? "Chat said no\nto Silvers.\nIt's over Hero" : none;
        }

        int tower = world.Number("crystals.tower", 0), ganon = world.Number("crystals.ganon", 0), pieces = world.Number("item.Goal.Required", 0);
        if (tower < 7)
            texts["sign_ganons_tower"] = tower == 1 ? "You need 1 crystal to enter." : $"You need {tower} crystals to enter.";
        const string NotYet = "You think you\nare ready to\nface me?\n\nI will not die\n\nunless you\ncomplete your\ngoals. Dingus!";
        string goal = world.Text("goal"), crystals = ganon == 1 ? "Crystal" : "Crystals";
        string sign = goal switch
        {
            "ganon" => $"To beat Ganon you must collect {ganon} {crystals} and defeat his minion at the top of his tower.",
            "fast_ganon" => $"You need {ganon} {crystals} to beat Ganon.",
            "ganonhunt" => $"To beat Ganon you must collect {pieces} Triforce Pieces.",
            "pedestal" => "You need to get to the pedestal... Dingus!",
            "triforce-hunt" => "Go find the Triforce pieces... Dingus!",
            "dungeons" => "You need to defeat all of Ganon's bosses.",
            "completionist" => "You need to collect EVERY item and defeat EVERY boss.",
            _ => null,
        };
        if (sign != null)
            texts["sign_ganon"] = sign;
        texts["ganon_fall_in_alt"] = goal switch
        {
            "pedestal" => "You cannot\nkill me. You\nshould go for\nyour real goal\nIt's on the\npedestal.\n\nYou dingus!\n",
            "triforce-hunt" => "So you thought\nyou could come\nhere and beat\nme? I have\nhidden the\nTriforce\npieces well.\nWithout them,\nyou can't win!",
            _ => NotYet,
        };
        if (goal == "triforce-hunt")
            texts["murahdahla"] = "Hello @. I\nam Murahdahla, brother of\nSahasrahla and Aginah. Behold the power of\ninvisibility.\n\n\n\n… … …\n\n"
                + $"Wait! you can see me? I knew I should have\nhidden in  a hollow tree. If you bring\n{pieces} triforce pieces, I can reassemble it.";
        texts["end_triforce"] = "{NOBORDER}\n" + Dice.First(Lines.Triforce);
    }

    private void Credits()
    {
        void Say(string scene, params string[] ways) => world.Credits[scene] = Dice.First(ways);
        Say("castle", "the return of the king", "fellowship of the ring", "the two towers");
        Say("sanctuary", "the loyal priest", "read a book", "sits in own pew", "heal plz");
        Say("kakariko",
            "sahasralah", "sabotaging", "sacahuista", "sacahuiste", "saccharase", "saccharide", "saccharify",
            "saccharine", "saccharins", "sacerdotal", "sackcloths", "salmonella", "saltarelli", "saltarello",
            "saltations", "saltbushes", "saltcellar", "saltshaker", "salubrious", "sandgrouse", "sandlotter",
            "sandstorms", "sandwiched", "sauerkraut", "schipperke", "schismatic", "schizocarp", "schmalzier",
            "schmeering", "schmoosing", "shibboleth", "shovelnose", "sahananana", "sarararara", "salamander",
            "sharshalah", "shahabadoo", "sassafrass", "saddlebags", "sandalwood", "shagadelic", "sandcastle",
            "saltpeters", "shabbiness", "shlrshlrsh", "sassyralph", "sallyacorn", "sahasrahbot", "sasharalla");
        world.Credits["kakariko"] += "'s homecoming";
        Say("lumberjacks", "twin lumberjacks", "fresh flapjacks", "two woodchoppers", "double lumberman", "lumberclones", "woodfellas", "dos axes");
        if (Dice.Between(0, 1) == 1)
            world.Credits["smithy"] = "the dwarven breadsmiths";
        Say("bridge", "the lost old man", "gary the old man", "Your ad here");
        Say("woods", "the forest thief", "dancing pickles", "flying vultures");
        Say("well", "venus. queen of faeries", "Venus was her name", "I'm your Venus", "Yeah, baby, she's got it", "Venus, I'm your fire",
            "Venus, At your desire", "Venus Love Chain", "Venus Crescent Beam");
    }
}
