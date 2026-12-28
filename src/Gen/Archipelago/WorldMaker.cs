// From Archipelago (BaseClasses.py, Fill.py, Main.py, worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Numerics;

namespace Randomizer.Archipelago;

/// <summary>Everything that is done to a world, in the order it is done.</summary>
internal static class WorldMaker
{
    /// <summary>What the settings decide before the regions are made.</summary>
    public static void Prepare(World world, Dictionary<string, BigInteger> sharedDoors)
    {
        var (options, all) = (world.Options, world.All);
        bool far = options.EntranceShuffle is not ("vanilla" or "simple" or "restricted" or "dungeons_simple");
        world.FixTrockDoors = options.EntranceShuffle != "vanilla" || options.Mode == "inverted";
        (world.FixSkullWoodsExit, world.FixPalaceOfDarknessExit, world.FixTrockExit) = (far, far, far);

        List<Thing> bottles = [Thing.BottleRedPotion, Thing.BottleGreenPotion, Thing.BottleBluePotion, Thing.BottleBee, Thing.BottleGoodBee];
        if (options.ItemPool is not ("hard" or "expert"))
            bottles.Add(Thing.BottleFairy);
        world.WaterfallBottle = world.Random.One(bottles);
        world.PyramidBottle = world.Random.One(bottles);
        if (options.PotShuffle)
            world.Pots = Pots.Draw(world);

        const Thing castleKey = Thing.SmallKeyHyruleCastle, castleBigKey = Thing.BigKeyHyruleCastle;
        if (options.Mode == "standard")
        {
            if (options.SmallKeyShuffle != "original_dungeon")
            {
                if (options.SmallKeyShuffle is not ("universal" or "own_dungeons" or "start_with"))
                    all.LocalEarly[world.Player][castleKey] = 1;
                options.LocalItems.Add(castleKey);
                options.NonLocalItems.Remove(castleKey);
            }
            if (options.BigKeyShuffle != "original_dungeon")
            {
                options.LocalItems.Add(castleBigKey);
                options.NonLocalItems.Remove(castleBigKey);
            }
        }

        // what the doors are drawn from: players who gave the same word, and the same settings, get the same doors
        string doors = all.Random.Seed64().ToString();
        if (options.EntranceShuffle == "vanilla")
            (world.DoorSeed, world.Doors) = ("vanilla", new PythonRandom("vanilla"));
        else if (options.EntranceShuffleSeed == "random")
            (world.DoorSeed, world.Doors) = (doors, new PythonRandom(doors));
        else if (all.IsRace || options.EntranceShuffleSeed.Length == 0 || !options.EntranceShuffleSeed.All(char.IsAsciiDigit))
        {
            string together = string.Join("|", options.EntranceShuffle, options.EntranceShuffleSeed, options.RetroCaves, options.Mode, options.GlitchesRequired);
            if (!sharedDoors.TryGetValue(together, out var seed))
                sharedDoors[together] = seed = all.Random.Seed64();
            (world.DoorSeed, world.Doors) = (seed.ToString(), new PythonRandom(seed.ToString()));
        }
        else
            (world.DoorSeed, world.Doors) = (options.EntranceShuffleSeed, new PythonRandom(BigInteger.Parse(options.EntranceShuffleSeed)));

        foreach (var (shuffle, group) in ((string, string)[])[(options.SmallKeyShuffle, "Small Keys"), (options.BigKeyShuffle, "Big Keys"),
            (options.CompassShuffle, "Compasses"), (options.MapShuffle, "Maps")])
        {
            var things = Items.Groups[group];
            switch (shuffle)
            {
                case "own_world":
                    options.LocalItems.UnionWith(things);
                    break;
                case "different_world":
                    options.NonLocalItems.UnionWith(things);
                    if (options.Mode == "standard")
                        options.NonLocalItems.Remove(castleKey);
                    break;
                case "original_dungeon":
                    world.DungeonLocal.UnionWith(things);
                    world.DungeonSpecific.UnionWith(things);
                    break;
                case "own_dungeons":
                    world.DungeonLocal.UnionWith(things);
                    options.LocalItems.UnionWith(world.DungeonLocal);
                    break;
            }
        }

        world.Difficulty = Difficulty.All[options.ItemPool];
        (world.LogicalHeartPieces, world.LogicalHeartContainers) = (world.Difficulty.HeartPieces, world.Difficulty.BossHearts);
        if (options.Goal is "local_triforce_hunt" or "local_ganon_triforce_hunt")
            options.LocalItems.Add(Thing.TriforcePiece);
        options.NonLocalItems.ExceptWith(Items.Pendants);
        options.NonLocalItems.ExceptWith(Items.Crystals);
    }

    /// <summary>The regions, the shops, the dungeons, and where the doors lead.</summary>
    public static void MakeRegions(World world)
    {
        bool inverted = world.Options.Mode == "inverted";
        foreach (var plan in inverted ? Regions.Inverted : Regions.Normal)
            world.Add(plan);
        new Shops(world).Create();
        foreach (var plan in inverted ? DungeonPlans.Inverted : DungeonPlans.Normal)
            world.Dungeons.Add(plan.Name, new Dungeon(plan, world));
        var tower = world.Dungeons[inverted ? "Inverted Ganons Tower" : "Ganons Tower"].Bosses;
        (tower["bottom"], tower["middle"], tower["top"]) = (world.Boss("Armos Knights"), world.Boss("Lanmolas"), world.Boss("Moldorm"));

        if (world.Options.GlitchesRequired is not ("no_glitches" or "minor_glitches")
            && world.Options.EntranceShuffle is "vanilla" or "dungeons_simple" or "dungeons_full" or "simple" or "restricted" or "full")
            world.FixFakeWorld = false;

        var links = new Links(world, world.Doors);
        if (inverted)
            links.LinkInvertedEntrances();
        else
            links.LinkEntrances();
        world.MarkWorlds();
        links.ConnectPlanned();
    }

    private static readonly Thing[] s_prizes = [Thing.RedPendant, Thing.BluePendant, Thing.GreenPendant, Thing.Crystal1, Thing.Crystal2, Thing.Crystal3,
        Thing.Crystal4, Thing.Crystal7, Thing.Crystal5, Thing.Crystal6];

    private static readonly string[] s_prizePlaces = ["Turtle Rock - Prize", "Eastern Palace - Prize", "Desert Palace - Prize", "Tower of Hera - Prize",
        "Palace of Darkness - Prize", "Thieves' Town - Prize", "Skull Woods - Prize", "Swamp Palace - Prize", "Ice Palace - Prize", "Misery Mire - Prize"];

    /// <summary>What is put in its place before the rest: the prizes, and what stays in its dungeon.</summary>
    public static IEnumerable<Item> BeforeTheFill(World world) =>
        s_prizes.Select(world.Item).Concat(world.Dungeons.Values.SelectMany(d => d.Own()).Where(i => world.DungeonLocal.Contains(i.Kind)));

    /// <summary>The crystals and the pendants, to the dungeons.</summary>
    public static void PlacePrizes(World world)
    {
        var all = world.All;
        var state = all.AllState(false);
        var prizes = s_prizes.Select(world.Item).ToList();
        foreach (var prize in prizes)
            state.Remove(prize);
        state.Sweep();
        var places = s_prizePlaces.Select(world.Location).ToList();
        prizes.RemoveAll(p => places.Exists(l => l.Item?.Kind == p.Kind));
        places.RemoveAll(l => l.Item != null);
        for (int tries = 5; ; tries--)
            try
            {
                var (left, free) = (prizes.ToList(), places.ToList());
                all.Random.Shuffle(free);
                all.Fill(state, free, left, alone: true, locks: true);
                break;
            }
            catch (Gen.FillException) when (tries > 1)
            {
                foreach (var place in places)
                    place.Item = null;
            }
        if (world.Options.Mode == "standard" && world.Options.SmallKeyShuffle is not ("original_dungeon" or "universal" or "own_dungeons"))
            all.LocalEarly[world.Player][Thing.SmallKeyHyruleCastle] = 1;
    }

    /// <summary>What stays in a dungeon goes there, everyone's together.</summary>
    public static void PlaceDungeonItems(Multiworld all)
    {
        bool IsLocal(Item item) => item.Player <= all.Players && all.Worlds[item.Player].DungeonLocal.Contains(item.Kind);
        bool IsSpecific(Item item) => item.Player <= all.Players && all.Worlds[item.Player].DungeonSpecific.Contains(item.Kind);
        var worlds = all.PlayerWorlds.ToList();
        var items = worlds.SelectMany(w => w.Dungeons.Values).SelectMany(d => d.Own()).Where(IsLocal).ToList();
        if (items.Count == 0)
            return;
        var places = worlds.SelectMany(w => w.Dungeons.Values).SelectMany(d => d.Regions).SelectMany(r => r.Locations)
            .Where(l => l.Item == null && !(l.World.Options.RestrictDungeonItemOnBoss && l.Name.EndsWith(" - Boss"))).ToList();
        if (worlds.Exists(w => w.DungeonSpecific.Count > 0))
            foreach (var place in places)
            {
                var (dungeon, old) = (place.ParentRegion.Dungeon, place.ItemRule);
                place.ItemRule = item => (!IsSpecific(item) || item.Dungeon == dungeon) && (old == null || old(item));
            }
        all.Random.Shuffle(places);

        // the last are placed first: what has the fewest places
        items = items.OrderBy(i => i.Type switch { "BigKey" => 3, "SmallKey" => 2, _ => 1 } + (IsSpecific(i) ? 5 : 0)).ToList();
        var state = new State(all);
        foreach (var item in all.ItemPool)
            state.CollectOnly(item);
        var players = items.Select(i => i.Player).Distinct().Order().ToList();
        var others = players.SelectMany(p => BeforeTheFill(all.Worlds[p])).Where(i => i.Type != "Crystal").ToList();
        foreach (var item in items)
            if (others.FindIndex(item.Is) is >= 0 and var at)
                others.RemoveAt(at);
        foreach (var item in others)
            state.CollectOnly(item);
        state.Sweep();

        // the keys go to their places even for those who only want to win
        foreach (int player in players)
            if (state.Has(player, Thing.Triforce))
                state.Remove(all.Worlds[player].Item(Thing.Triforce));
        foreach (var world in worlds)
            if (!world.Options.KeyDropShuffle)
                foreach (var (name, key) in Places.Keys)
                {
                    state.Remove(world.Item(key.Key));
                    state.Taken.Remove(world.Location(name));
                }
        all.Fill(state, places, items, locks: true, allowExcluded: true);
    }

    /// <summary>What is worth nothing goes to the tower of Ganon first, the more so the later it opens.</summary>
    public static void FillTower(Multiworld all, List<Item> filler, List<Location> places)
    {
        var counts = new List<(int Player, int Count)>();
        foreach (var world in all.PlayerWorlds)
        {
            var options = world.Options;
            if (!world.GanonsTowerVanilla || options.GlitchesRequired is "overworld_glitches" or "hybrid_major_glitches" or "no_logic")
                continue;
            int crystals = options.CrystalsNeededForGt;
            counts.Add((world.Player, options.Goal.Contains("triforce_hunt") && (options.Goal.Contains("local") || all.Players == 1)
                ? all.Random.Between(crystals * 2, crystals * 4) : all.Random.Between(0, crystals * 2)));
        }
        foreach (var (player, count) in counts)
        {
            var tower = places.FindAll(l => l.Player == player && l.Name.Contains("Ganons Tower"));
            all.Random.Shuffle(tower);
            for (int left = count; tower.Count > 0 && filler.Count > 0 && left > 0;)
            {
                var spot = tower[^1];
                tower.RemoveAt(tower.Count - 1);
                int at = filler.FindIndex(spot.Accepts);
                if (at < 0)
                    continue;
                all.PushItem(spot, filler[at], false);
                filler.RemoveAt(at);
                places.Remove(spot);
                left--;
            }
        }
    }
}
