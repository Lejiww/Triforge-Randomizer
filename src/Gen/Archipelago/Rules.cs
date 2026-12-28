// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What each place and each way asks, as this randomizer's logic says it.</summary>
internal sealed partial class Rules(World world) : Knowing(world)
{
    private static readonly Func<State, bool> s_never = _ => false;

    private bool Glitched => Options.GlitchesRequired is "overworld_glitches" or "hybrid_major_glitches" or "no_logic";

    /// <summary>All of it. Alone with no logic, nothing is asked at all.</summary>
    public void SetAll()
    {
        if (Options.GlitchesRequired == "no_logic")
        {
            if (world.All.Players == 1)
            {
                foreach (var way in world.Region("Menu").Exits)
                    way.HidePath = true;
                return;
            }
            // with others, their items go by the rules of the most glitches, and nothing is promised to this one
            Options.Accessibility = "minimal";
            Options.ProgressionBalancing = 0;
        }
        else
            world.Won = state => state.Has(player, Thing.Triforce);

        foreach (string boss in s_bossPlaces)
            SetDefeatDungeonBossRule(world.Location(boss));
        FirstRules();
        GlobalRules();
        if (Options.Mode != "inverted")
            DefaultRules();
        switch (Options.Mode)
        {
            case "open":
                OpenRules();
                break;
            case "standard":
                StandardRules();
                break;
            default:
                OpenRules();
                InvertedRules();
                break;
        }

        NoGlitchesRules();
        if (Options.GlitchesRequired != "no_glitches")
            FakeFlipperRules();
        if (Glitched)
            OverworldGlitchesRules();
        if (Options.GlitchesRequired is "hybrid_major_glitches" or "no_logic")
        {
            UnderworldGlitchesRules();
            BombJumpRequirements();
        }
        else
            ForbidBombJumpRequirements();

        if (Options.Goal == "bosses")
            AddRule(world.Location("Ganon"), state => ReachesLocation(state, "Master Sword Pedestal") && state.Has(player, Thing.BeatAgahnim1)
                && state.Has(player, Thing.BeatAgahnim2) && HasCrystals(state, 7));
        else if (Options.Goal == "ganon")
            AddRule(world.Location("Ganon"), state => state.Has(player, Thing.BeatAgahnim2));

        if (Options.Mode != "inverted")
        {
            SetBigBombRules();
            if (Glitched && Options.EntranceShuffle != "insanity")
            {
                var path = MirrorlessPathToCourtyard();
                AddRule(world.Entrance("Pyramid Fairy"), state => ReachesEntrance(state, "Dark Death Mountain Offset Mirror") && path.TrueForAll(rule => rule(state)), "or");
            }
        }
        else
            SetInvertedBigBombRules();

        // the swamp asks for the mirror while its door and the dam's were not moved
        if (!world.SwampPatchRequired && Options.GlitchesRequired is not ("hybrid_major_glitches" or "no_logic"))
            AddRule(world.Entrance("Swamp Palace Moat"), state => state.Has(player, Thing.MagicMirror));

        // the tower's door may have to be used to come into Turtle Rock
        var tower = world.Entrance(Options.Mode == "inverted" ? "Inverted Ganons Tower" : "Ganons Tower");
        if (Options.CrystalsNeededForGt == 7 && !(Glitched && Options.Mode != "inverted"))
            SetRule(tower, s_never);
        SetTurtleRockKeyRules();
        SetRule(tower, state => HasCrystals(state, Options.CrystalsNeededForGt));
        if (Options.Mode != "inverted" && Glitched)
            AddRule(tower, state => ReachesEntrance(state, "Ganons Tower Ascent"), "or");

        SetBunnyRules(Options.Mode == "inverted");
    }

    private static readonly string[] s_bossPlaces =
    [
        "Agahnim 1", "Tower of Hera - Boss", "Tower of Hera - Prize", "Swamp Palace - Boss", "Swamp Palace - Prize", "Thieves' Town - Boss", "Thieves' Town - Prize",
        "Skull Woods - Boss", "Skull Woods - Prize", "Ice Palace - Boss", "Ice Palace - Prize", "Misery Mire - Boss", "Misery Mire - Prize", "Turtle Rock - Boss",
        "Turtle Rock - Prize", "Palace of Darkness - Boss", "Palace of Darkness - Prize",
    ];

    // Ganon holds the Triforce, the bosses the crystals and the pendants
    private void FirstRules()
    {
        AddItemRule(world.Location("Ganon"), item => item.Kind == Thing.Triforce && item.Player == player);
        foreach (var prize in world.Locations.Where(l => l.IsPrize))
            AddItemRule(prize, item => item.Type == "Crystal" && item.Player == player);
        foreach (var way in world.Region("Menu").Exits)
            way.HidePath = true;
        var oldMan = world.Location("Old Man");
        SetRule(world.Entrance("Old Man S&Q"), state => oldMan.CanReach(state));
    }

    // how the rules are said
    private static void SetRule(Location spot, Func<State, bool> rule) => spot.AccessRule = rule;
    private static void SetRule(Entrance spot, Func<State, bool> rule) => spot.AccessRule = rule;
    private static void AddRule(Location spot, Func<State, bool> rule, string combine = "and") => spot.AccessRule = Added(spot.AccessRule, rule, combine);
    private static void AddRule(Entrance spot, Func<State, bool> rule, string combine = "and") => spot.AccessRule = Added(spot.AccessRule, rule, combine);

    private static Func<State, bool> Added(Func<State, bool> old, Func<State, bool> rule, string how) =>
        old == null ? how == "and" ? rule : null : how == "and" ? state => rule(state) && old(state) : state => rule(state) || old(state);

    /// <summary>Another way: where nothing is asked, still nothing is.</summary>
    private static Func<State, bool> OrElse(Func<State, bool> old, Func<State, bool> rule) => old == null ? null : state => old(state) || rule(state);

    public static void AddItemRule(Location spot, Func<Item, bool> rule)
    {
        var old = spot.ItemRule;
        spot.ItemRule = old == null ? rule : item => rule(item) && old(item);
    }

    private void ForbidItem(Location spot, Thing thing) => AddItemRule(spot, item => item.Kind != thing || item.Player != player);

    private static void SetAlwaysAllow(Location spot, Func<State, Item, bool> rule) => spot.AlwaysAllow = rule;

    /// <summary>It may be behind its own door.</summary>
    private void AllowSelfLockingItem(Location spot, Thing thing)
    {
        if (world.Guess == Guess.None)   // (true of a seed, never of one who stands before that door)
            AddRule(spot, state => Holds(spot, thing), "or");
        spot.AlwaysAllow = (state, item) => item.Player == player && item.Kind == thing;
    }

    private bool Holds(Location spot, Thing thing) => spot.Item is { } item ? item.Kind == thing && item.Player == player : world.Guess == Guess.Best;
    private bool Holds(string place, Thing thing) => Holds(world.Location(place), thing);

    private bool AnyHolds(Thing thing, IReadOnlyList<string> places)
    {
        foreach (string place in places)
            if (Holds(place, thing))
                return true;
        return false;
    }

    private bool ReachesRegion(State state, string name) => world.Region(name).CanReach(state);
    private bool ReachesLocation(State state, string name) => world.Location(name).CanReach(state);
    private bool ReachesEntrance(State state, string name) => world.Entrance(name).CanReach(state);
    private bool GanonDefeatRule(State state) => world.Bosses.Ganon(state);

    private static void SetDefeatDungeonBossRule(Location spot) => AddRule(spot, state => spot.ParentRegion.Dungeon.Boss.CanDefeat(state));

    private void AddConnection(string from, string to, string way) => world.AddExit(world.Region(from), way).Connect(world.Region(to));

    // dark rooms
    private void AddLampRequirement(Entrance spot, bool torch = false) => spot.AccessRule = Lit(spot.AccessRule, torch);
    private void AddLampRequirement(Location spot, bool torch = false) => spot.AccessRule = Lit(spot.AccessRule, torch);

    private Func<State, bool> Lit(Func<State, bool> old, bool torch) => Options.DarkRoomLogic switch
    {
        "none" => old,
        "torches" when torch => Added(old, state => state.Has(player, Thing.Lamp) || state.Has(player, Thing.FireRod), "and"),
        _ => Added(old, state => state.Has(player, Thing.Lamp), "and"),
    };

    // (no cone of light comes with this randomizer: each of them is dark)
    private void AddConditionalLamps()
    {
        foreach (string way in (string[])["Misery Mire (Vitreous)", "Turtle Rock (Dark Room) (North)", "Turtle Rock (Dark Room) (South)", "Palace of Darkness Big Key Door",
            "Palace of Darkness Maze Door"])
            AddLampRequirement(world.Entrance(way));
        AddLampRequirement(world.Location("Palace of Darkness - Dark Basement - Left"), true);
        AddLampRequirement(world.Location("Palace of Darkness - Dark Basement - Right"), true);
        AddLampRequirement(world.Entrance("Agahnim 1"));
        foreach (string place in (string[])["Castle Tower - Dark Maze", "Castle Tower - Dark Archer Key Drop", "Castle Tower - Circle of Pots Key Drop", "Old Man"])
            AddLampRequirement(world.Location(place));
        foreach (string way in (string[])["Old Man Cave Exit (East)", "Death Mountain Return Cave Exit (East)", "Death Mountain Return Cave Exit (West)",
            "Old Man House Front to Back", "Old Man House Back to Front"])
            AddLampRequirement(world.Entrance(way));
        AddLampRequirement(world.Location("Eastern Palace - Dark Square Pot Key"));
        AddLampRequirement(world.Location("Eastern Palace - Dark Eyegore Key Drop"), true);
        AddLampRequirement(world.Location("Eastern Palace - Big Key Chest"));
        AddLampRequirement(world.Location("Eastern Palace - Boss"), true);
        AddLampRequirement(world.Location("Eastern Palace - Prize"), true);
        if (Options.Mode == "standard" && !world.OfTheFirst)
            return;
        AddLampRequirement(world.Location("Sewers - Dark Cross"));
        AddLampRequirement(world.Entrance("Sewers Back Door"));
        AddLampRequirement(world.Entrance("Throne Room"));
    }

    /// <summary>What the ways ask from the castle's secret passage to its courtyard.</summary>
    private List<Func<State, bool>> MirrorlessPathToCourtyard()
    {
        var start = world.Entrance("Hyrule Castle Secret Entrance Drop");
        var target = world.Region("Hyrule Castle Courtyard");
        // (what is only known in part may have no such way: each region is then looked at once)
        HashSet<Region> seen = [start.ParentRegion, start.ConnectedRegion];
        var queue = new Queue<(Region At, List<Func<State, bool>> Path)>([(start.ConnectedRegion, [])]);
        while (queue.TryDequeue(out var step))
            foreach (var way in step.At.Exits)
                if (!seen.Contains(way.ConnectedRegion))
                {
                    List<Func<State, bool>> path = way.AccessRule == null ? step.Path : [.. step.Path, way.AccessRule];
                    if (way.ConnectedRegion == target)
                        return path;
                    if (world.Guess != Guess.None)
                        seen.Add(way.ConnectedRegion);
                    if (world.Guess == Guess.Best && way.ConnectedRegion.Name == World.Unseen)
                        return [];
                    queue.Enqueue((way.ConnectedRegion, path));
                }
        if (world.Guess != Guess.None)   // (none that is known)
            return [s_never];
        throw new Gen.FillException("no way goes from the secret passage to the castle's courtyard");
    }

    /// <summary>Turtle Rock's doors: how many keys each asks depends on where one can come in from.</summary>
    private void SetTurtleRockKeyRules()
    {
        const Thing key = Thing.SmallKeyTurtleRock, big = Thing.BigKeyTurtleRock;
        var (chompNorth, chompSouth) = (world.Entrance("Turtle Rock (Chain Chomp Room) (North)"), world.Entrance("Turtle Rock (Chain Chomp Room) (South)"));
        var (pokeySouth, pokeyNorth) = (world.Entrance("Turtle Rock (Pokey Room) (South)"), world.Entrance("Turtle Rock (Pokey Room) (North)"));
        var (stairs, toPokey, bigDoor) = (world.Entrance("Turtle Rock Dark Room Staircase"), world.Entrance("Turtle Rock Entrance to Pokey Room"),
            world.Entrance("Turtle Rock Big Key Door"));
        foreach (var door in (Entrance[])[stairs, chompNorth, chompSouth, toPokey, pokeySouth, pokeyNorth, bigDoor])
            SetRule(door, s_never);

        // (what is not known: at worst one comes in from everywhere, at best by the ways that were seen alone)
        if (world.Guess == Guess.Worst)
            world.OpenUnseen(true);
        else if (world.Guess == Guess.Best)
            world.OpenUnseen(false);
        var all = world.All.AllState();
        all.ForgetReached(player);
        bool back = ReachesRegion(all, "Turtle Rock (Eye Bridge)"), front = ReachesRegion(all, "Turtle Rock (Entrance)"),
            bigChest = ReachesRegion(all, "Turtle Rock (Big Chest)"), middle = ReachesRegion(all, "Turtle Rock (Second Section)");

        string[] frontLocked = ["Turtle Rock - Compass Chest", "Turtle Rock - Roller Room - Left", "Turtle Rock - Roller Room - Right"];
        if (middle && !back && !front)
        {
            var before = all.Reached(player);
            SetRule(chompSouth, _ => true);
            SetRule(pokeySouth, _ => true);
            all.Explore(player);
            var after = all.Reached(player);
            frontLocked = world.Regions.Where(r => r.Index < after.Length && after[r.Index] && !before[r.Index]).SelectMany(r => r.Locations).Select(l => l.Name).ToArray();
        }

        if (world.Guess != Guess.None)
            world.OpenUnseen(world.Guess == Guess.Best);

        SetRule(bigDoor, state => state.Has(player, big) && CanKillMostThings(state, 10) && CanBombOrBonk(state));
        SetRule(stairs, state => HasKey(state, key, 5));
        var chest = world.Location("Turtle Rock - Big Key Chest");
        if (back)
        {
            // the doors may be opened in any order
            SetRule(chest, state => HasKey(state, key, 6) || Holds(chest, key));
            SetRule(chompSouth, state => HasKey(state, key, 5));
            SetRule(pokeySouth, state => HasKey(state, key, 6));
            SetRule(chompNorth, state => HasKey(state, key, 6));
            SetRule(pokeyNorth, state => HasKey(state, key, 6));
            SetRule(toPokey, state => HasKey(state, key, 5));
        }
        else
        {
            string[] orPokey = [.. frontLocked, "Turtle Rock - Pokey 1 Key Drop"];
            SetRule(chompSouth, state => HasKey(state, key, AnyHolds(big, orPokey) ? 3 : 5));
            SetRule(pokeySouth, state => HasKey(state, key, AnyHolds(big, frontLocked) ? 4 : 6));
            SetRule(chompNorth, state => HasKey(state, key, 3));
            SetRule(pokeyNorth, state => HasKey(state, key, 2));
            SetRule(toPokey, state => HasKey(state, key, 1));
            SetRule(chest, state => HasKey(state, key, Holds(chest, key) ? 0 : Holds(chest, big) ? 4 : 6));

            // come to by its middle only, the big key must not be where it could be out of reach for good
            if (!front && Options.SmallKeyShuffle == "original_dungeon" && world.Guess == Guess.None)
            {
                ForbidItem(chest, big);
                if (!bigChest)
                {
                    ForbidItem(world.Location("Turtle Rock - Chain Chomps"), big);
                    ForbidItem(world.Location("Turtle Rock - Pokey 2 Key Drop"), big);
                }
                if (Options.Accessibility == "full")
                {
                    if (Options.BigKeyShuffle != "original_dungeon" && bigChest)
                        foreach (string place in (string[])["Turtle Rock - Chain Chomps", "Turtle Rock - Compass Chest", "Turtle Rock - Pokey 1 Key Drop",
                            "Turtle Rock - Pokey 2 Key Drop", "Turtle Rock - Roller Room - Left", "Turtle Rock - Roller Room - Right"])
                            ForbidItem(world.Location(place), big);
                    else
                    {
                        // one key more, in this chest
                        chest.PlaceLocked(world.Item(key));
                        TossJunkItem();
                    }
                }
            }
        }
        if (Options.Accessibility != "full")
            SetAlwaysAllow(chest, (state, item) => item.Kind == key && item.Player == player && ReachesRegion(state, "Turtle Rock (Second Section)"));
    }

    private static readonly Thing[] s_junk =
        [Thing.Rupees20, Thing.Bombs3, Thing.Arrows10, Thing.Rupees5, Thing.Rupee1, Thing.Bombs10, Thing.SingleArrow, Thing.Rupees50, Thing.Rupees100, Thing.SingleBomb,
            Thing.Bee, Thing.BeeTrap, Thing.Rupees300, Thing.Nothing];

    /// <summary>Makes room for an item: the least of the pool goes.</summary>
    private void TossJunkItem()
    {
        var pool = world.All.ItemPool;
        foreach (var kind in s_junk)
            if (pool.FindIndex(i => i.Kind == kind && i.Player == player) is >= 0 and var at)
            {
                // (the first equal to it, that is it)
                pool.RemoveAt(at);
                return;
            }
        throw new Gen.FillException("nothing in the pool can make room for a key of Turtle Rock");
    }
}
