// From Archipelago (BaseClasses.py, Main.py, worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Numerics;

namespace Randomizer.Archipelago;

/// <summary>One player's world: its regions, the ways between them, what lies there.</summary>
internal sealed class World
{
    private readonly Dictionary<string, Region> _regions = new();
    private readonly Dictionary<string, Entrance> _entrances = new();
    private readonly Dictionary<string, Location> _locations = new();

    public World(Multiworld all, int player, string name, Wishes options)
    {
        (All, Player, Name, Options) = (all, player, name, options);
        Random = new PythonRandom(all.Random.Bits(64));
        Bosses = new(this);
        Start = null;
    }

    public Multiworld All { get; }
    public int Player { get; }
    public string Name { get; }
    public Wishes Options { get; }

    /// <summary>The draws that are this world's alone.</summary>
    public PythonRandom Random { get; }
    public Bosses Bosses { get; }

    /// <summary>The players who share the items of this world, when it is not a player's.</summary>
    public SharedItems Shared { get; init; }

    public World Of(int player) => All.Worlds[player];

    /// <summary>Where the game starts.</summary>
    public Region Start { get; private set; }
    public List<Region> Regions { get; } = new();
    public Dictionary<string, Dungeon> Dungeons { get; } = new();
    public List<Shop> Shops { get; } = new();

    // what is decided as the world is made
    public Difficulty Difficulty { get; set; }
    /// <summary>What opens each of them (Nothing: not known, see <see cref="Guess"/>).</summary>
    public (Thing Mire, Thing TurtleRock) Medallions { get; set; } = (Thing.Ether, Thing.Quake);

    /// <summary>How what is not known of this world is taken, for one who plays it (none: everything is known).</summary>
    public Guess Guess { get; init; }

    /// <summary>A seed of the mod's first generator: the same rules but for a few of them (the sewers are dark during the escape too).</summary>
    public bool OfTheFirst { get; set; }
    public Thing WaterfallBottle { get; set; } = Thing.Bottle;
    public Thing PyramidBottle { get; set; } = Thing.Bottle;
    public List<string> EscapeAssist { get; } = new();
    public string ClockMode { get; set; } = "";
    public int TreasureHuntRequired { get; set; }
    public int TreasureHuntTotal { get; set; }
    public int LogicalHeartContainers { get; set; } = 10;
    public int LogicalHeartPieces { get; set; } = 24;
    public bool CanTakeDamage { get; set; } = true;
    public bool HasProgressiveBows { get; set; }
    public bool SwampPatchRequired { get; set; }
    public bool PowderPatchRequired { get; set; }
    public bool GanonAtPyramid { get; set; } = true;
    public bool GanonsTowerVanilla { get; set; } = true;

    /// <summary>A glitch that leaves a dungeon comes out where its door is.</summary>
    public bool FixFakeWorld { get; set; } = true;

    /// <summary>In a world made of what is known: the region the doors no one went through lead to.</summary>
    public const string Unseen = "Unseen";

    /// <summary>Whether one goes through the doors no one went through.</summary>
    public void OpenUnseen(bool open)
    {
        if (TryRegion(Unseen, out var unseen))
            foreach (var way in unseen.Exits)
                way.AccessRule = open ? null : _ => false;
    }
    public bool FixTrockDoors { get; set; }
    public bool FixSkullWoodsExit { get; set; }
    public bool FixPalaceOfDarknessExit { get; set; }
    public bool FixTrockExit { get; set; }

    /// <summary>These stay in a dungeon of this world, and these in their own.</summary>
    public HashSet<Thing> DungeonLocal { get; } = new();
    public HashSet<Thing> DungeonSpecific { get; } = new();

    /// <summary>What the doors are drawn from: a number, a word, or nothing when they lead where they always did.</summary>
    public PythonRandom Doors { get; set; }
    public string DoorSeed { get; set; }

    /// <summary>What is behind each pot, room by room, when it is mixed.</summary>
    public Dictionary<int, List<(int X, int Y, int Holds)>> Pots { get; set; }

    /// <summary>Who is where, when the enemies are mixed.</summary>
    public Foes Foes { get; set; }

    public Func<State, bool> Won { get; set; } = _ => true;

    /// <summary>Whether Ganon's hole is open from the start.</summary>
    public bool PyramidOpen => Options.OpenPyramid switch
    {
        "goal" => KillsGanonOnly,
        "auto" => KillsGanonOnly && Options.EntranceShuffle is "vanilla" or "dungeons_simple" or "dungeons_full" or "dungeons_crossed",
        "open" => true,
        _ => false,
    };

    private bool KillsGanonOnly => Options.Goal is "crystals" or "ganon_triforce_hunt" or "local_ganon_triforce_hunt" or "ganon_pedestal";

    public Region Region(string name) => _regions.TryGetValue(name, out var region) ? region : throw new Gen.FillException("no region is called " + name);
    public bool HasRegion(string name) => _regions.ContainsKey(name);
    public bool TryRegion(string name, out Region region) => _regions.TryGetValue(name, out region);
    public Entrance Entrance(string name) => _entrances.TryGetValue(name, out var way) ? way : throw new Gen.FillException("no way in or out is called " + name);
    public Location Location(string name) => _locations.TryGetValue(name, out var location) ? location : throw new Gen.FillException("no place is called " + name);
    public bool TryLocation(string name, out Location location) => _locations.TryGetValue(name, out location);
    public IEnumerable<Entrance> Entrances => _entrances.Values;

    /// <summary>In the order they were made.</summary>
    public IEnumerable<Location> Locations => _all.Where(l => l != null);
    private readonly List<Location> _all = new();

    public Item Item(Thing kind) => new(kind, Player);
    public Boss Boss(string name) => Bosses.Of(name);

    public Region Add(Region region)
    {
        region.Index = Regions.Count;
        Regions.Add(region);
        _regions.Add(region.Name, region);
        Start ??= region;
        return region;
    }

    public Region Add(Plan plan)
    {
        var region = Add(new Region(plan.Name, plan.Type, plan.Hint, this));
        foreach (string exit in plan.Exits ?? [])
            AddExit(region, exit);
        foreach (string name in plan.Locations ?? [])
            Add(new Location(name, Places.Keys.TryGetValue(name, out var key) ? new Place(key.Hint, [key.At], [key.Owner]) : Places.All[name], region));
        return region;
    }

    public Entrance AddExit(Region region, string name)
    {
        var way = new Entrance(name, region);
        region.Exits.Add(way);
        _entrances.Add(name, way);
        return way;
    }

    public Location Add(Location location)
    {
        location.ParentRegion.Locations.Add(location);
        _locations.Add(location.Name, location);
        _all.Add(location);
        return location;
    }

    /// <summary>What is of the light and what is of the dark: each world's regions, and all one can come to without going through the other.</summary>
    public void MarkWorlds()
    {
        Mark(RegionType.LightWorld, RegionType.DarkWorld, r => r.IsLightWorld = true);
        Mark(RegionType.DarkWorld, RegionType.LightWorld, r => r.IsDarkWorld = true);
    }

    private void Mark(RegionType from, RegionType never, Action<Region> mark)
    {
        var queue = new Queue<Region>(Regions.Where(r => r.Type == from));
        var seen = queue.ToHashSet();
        // (what no one saw leads, at worst, where Link is a bunny and nowhere else; at best, never there)
        bool bunny = from == (Options.Mode == "inverted" ? RegionType.LightWorld : RegionType.DarkWorld);
        if ((Guess == Guess.Best && bunny || Guess == Guess.Worst) && TryRegion(Unseen, out var unseen) && seen.Add(unseen) && Guess == Guess.Worst && bunny)
            queue.Enqueue(unseen);
        while (queue.TryDequeue(out var region))
        {
            mark(region);
            foreach (var way in region.Exits)
                if (way.ConnectedRegion.Type != never && seen.Add(way.ConnectedRegion))
                    queue.Enqueue(way.ConnectedRegion);
        }
    }
}

/// <summary>What is not known is taken as the worst it can be, or as the best.</summary>
internal enum Guess { None, Worst, Best }

/// <summary>What some players share: found by one, had by all.</summary>
internal sealed class SharedItems
{
    public SortedSet<int> Players { get; } = new();
    public HashSet<Thing> Pool { get; init; }
    public HashSet<Thing> Local { get; init; }
    public HashSet<Thing> NonLocal { get; init; }

    /// <summary>What each puts in the place of what is shared; none: anything.</summary>
    public Dictionary<int, Thing?> Replacements { get; } = new();

    /// <summary>The replacements are shared too.</summary>
    public bool? Replaced { get; init; }
}

/// <summary>One who plays: their name, their settings once drawn.</summary>
internal sealed record Player(string Name, Wishes Options);

/// <summary>All the worlds of a seed, whose items are mixed together.</summary>
internal sealed partial class Multiworld
{
    public Multiworld(BigInteger seed, IReadOnlyList<Player> players, bool race = false, Guess guess = Guess.None)
    {
        (Seed, Players, IsRace) = (seed, players.Count, race);
        Random = new PythonRandom(seed);
        var worlds = new List<World> { null };
        for (int i = 0; i < players.Count; i++)
            worlds.Add(new World(this, i + 1, players[i].Name, players[i].Options) { Guess = guess });
        Worlds = worlds.ToArray();
        AddShared(worlds);
        Worlds = worlds.ToArray();
        Precollected = Worlds.Select(_ => new List<Item>()).ToArray();
        LocalEarly = Worlds.Select(_ => new Dictionary<Thing, int>()).ToArray();
        State = new State(this);
    }

    public BigInteger Seed { get; }

    /// <summary>The seed's name: its files', and what some draws of their own start from.</summary>
    public string SeedName { get; init; }
    public bool IsRace { get; set; }

    /// <summary>Every way that was changed, for the seed's log: whose, from where to where, one way or "both".</summary>
    public List<(int Player, string Entrance, string Exit, string Direction)> Doors { get; } = new();

    /// <summary>The players; the worlds after them are those of what is shared.</summary>
    public int Players { get; }

    /// <summary>By player, from 1.</summary>
    public World[] Worlds { get; private set; }
    public IEnumerable<World> PlayerWorlds => Worlds.Skip(1).Take(Players);

    /// <summary>The draws that are everyone's.</summary>
    public PythonRandom Random { get; }
    public List<Item> ItemPool { get; private set; } = new();
    public List<Item>[] Precollected { get; }

    /// <summary>What must be found early, in the player's own world.</summary>
    public Dictionary<Thing, int>[] LocalEarly { get; }
    public State State { get; }

    public IEnumerable<Location> Locations() => Worlds.Skip(1).SelectMany(w => w.Locations);
    public List<Location> UnfilledLocations() => Locations().Where(l => l.Item == null).ToList();

    public void PushPrecollected(Item item)
    {
        Precollected[item.Player].Add(item);
        State.Collect(item);
    }

    public void PushItem(Location location, Item item, bool collect = true)
    {
        (location.Item, item.Location) = (item, location);
        if (!collect)
            return;
        if (State.Collect(item, location) && !location.Advancement)
            State.Sweep();
    }

    /// <summary>What everyone has with the whole pool.</summary>
    public State AllState(bool sweep = true)
    {
        var state = new State(this);
        foreach (var item in ItemPool)
            state.CollectOnly(item);
        foreach (var world in PlayerWorlds)
            foreach (var item in WorldMaker.BeforeTheFill(world))
                state.CollectOnly(item);
        if (sweep)
            state.Sweep();
        return state;
    }

    public bool Won(State state, int player) => Worlds[player].Won(state);
    public bool Won(State state)
    {
        for (int i = 1; i <= Players; i++)
            if (!Worlds[i].Won(state))
                return false;
        return true;
    }

    /// <summary>Whether everyone can reach their goal, from what is had.</summary>
    public bool CanBeWon(State from = null, IEnumerable<Location> locations = null)
    {
        if (from != null && Won(from))
            return true;
        var state = from?.Copy() ?? new State(this);
        if (Won(state))
            return true;
        bool won = false;
        state.Sweep(locations, state.Checked, () => won = Won(state));
        return won;
    }
}
