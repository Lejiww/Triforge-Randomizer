namespace Randomizer.Gen;

internal enum RegionKind { LightWorld, DarkWorld, Cave, Dungeon }

/// <summary>A rule on what Link has and can reach.</summary>
internal delegate bool Rule(State state);

internal sealed class Region
{
    public readonly int Index;
    public readonly string Name;
    public readonly RegionKind Kind;
    public readonly List<Location> Locations = new();
    public readonly List<Exit> Exits = new();
    /// <summary>The exits that lead here.</summary>
    public readonly List<Exit> Entrances = new();
    /// <summary>The dungeon it belongs to, null outside dungeons.</summary>
    public Dungeon Dungeon;
    /// <summary>Reached from the Light World (resp. Dark World) without crossing into the other world.</summary>
    public bool IsLightWorld, IsDarkWorld;

    public Region(int index, string name, RegionKind kind) { Index = index; Name = name; Kind = kind; }
    public override string ToString() => Name;
}

/// <summary>A way out of a region (a door, a drop, a mirror spot, a rule-gated path): Archipelago's Entrance.</summary>
internal sealed class Exit
{
    public readonly int Index;
    public readonly string Name;
    public readonly Region Parent;
    public Region Target;
    public Rule Rule = _ => true;
    // What the game's tables get (Archipelago's addresses and target; null: as in the game): a door's slot in the
    // overworld's door table (or the fall hole table's addresses) and the entrance id it takes to; an exit's row in
    // the exit table and the door's position it gives.
    public int Slot = -1;
    public int[] Holes, Row;
    public int? GameTarget;

    public Exit(int index, string name, Region parent) { Index = index; Name = name; Parent = parent; }
    public override string ToString() => Name;
}

internal sealed class Location
{
    public readonly int Index;
    public readonly string Name;
    public readonly Region Region;
    public Rule Rule = _ => true;
    /// <summary>Which items may be put here (prizes only crystals and pendants, Ganon only the Triforce...).</summary>
    public Func<ItemInfo, bool> ItemRule = _ => true;
    /// <summary>Items allowed here even when the location's own rule says it cannot be reached yet (self-locking keys).</summary>
    public Func<State, ItemInfo, bool> AlwaysAllow = (_, _) => false;
    public ItemInfo Item;
    public bool Locked;
    /// <summary>Not a place of the seed: an event (Agahnim, the frog...) or a key drop, its item the game's own.</summary>
    public bool Fixed;

    public Location(int index, string name, Region region) { Index = index; Name = name; Region = region; }

    public bool CanReach(State state) => state.CanReach(Region) && Rule(state);

    public bool CanFill(State state, ItemInfo item, bool checkAccess) =>
        AlwaysAllow(state, item) || (ItemRule(item) && (!checkAccess || CanReach(state)));

    public override string ToString() => Name;
}

internal sealed class Dungeon
{
    public readonly string Name;
    public readonly List<Region> Regions = new();
    /// <summary>The items that stay in it (standard dungeon items): keys found in its chests, big key, map, compass.</summary>
    public readonly List<ItemInfo> Items = new();
    /// <summary>Its boss (null for Hyrule Castle), and Ganon's Tower's three mini-bosses.</summary>
    public Boss Boss, Bottom, Middle, Top;

    public Dungeon(string name) { Name = name; }
    public override string ToString() => Name;
}

/// <summary>
/// The world of one seed: its regions, exits and locations (from <see cref="WorldData"/>), linked as in the game or
/// by the entrance shuffle (<see cref="EntranceShuffle"/>), with the rules of the settings (<see cref="Rules"/>) and
/// the items placed.
/// </summary>
internal sealed class World
{
    public readonly Settings Settings;
    public readonly List<Region> Regions = new();
    public readonly List<Exit> Exits = new();
    public readonly List<Location> Locations = new();
    public readonly Dictionary<string, Dungeon> Dungeons = new();
    private readonly Dictionary<string, Region> _regions = new();
    private readonly Dictionary<string, Exit> _exits = new();
    private readonly Dictionary<string, Location> _locations = new();

    /// <summary>The crystals that open Ganon's Tower and that Ganon needs (a "Random" setting drawn).</summary>
    public int TowerCrystals = 7, GanonCrystals = 7;
    /// <summary>The medallions that open Misery Mire and Turtle Rock.</summary>
    public string MireMedallion = "Ether", TurtleMedallion = "Quake";
    /// <summary>What the two fairy bottles are filled with (the waterfall's, the pyramid's).</summary>
    public string WaterfallBottle = "Bottle (Green Potion)", PyramidBottle = "Bottle (Green Potion)";
    /// <summary>Items Link starts with (the game's three hearts are not items).</summary>
    public readonly List<ItemInfo> StartItems = new();
    /// <summary>Every item the seed places (the pool, the dungeons' items, the prizes): the "all state" of the rules.</summary>
    public List<string> AllItems = new();
    /// <summary>The shops and what they sell (Shops: the game's, Retro's quiver and keys).</summary>
    public readonly List<Shop> Shops = Gen.Shops.Make();
    /// <summary>Retro's take-any caves.</summary>
    public readonly List<TakeAny> TakeAnys = new();
    /// <summary>The prizes' tables (shuffle prizes), null: the game's.</summary>
    public PrizeTables Prizes;
    /// <summary>The enemies' health and damage (Enemizer), null: the game's.</summary>
    public EnemyTables Enemies;
    /// <summary>Pot shuffle: room -> its pots (x, y, what it hides), null: the game's.</summary>
    public Dictionary<int, (int X, int Y, int Item)[]> Pots;
    /// <summary>Enemy shuffle: the sprite graphics groups and the rooms changed (null: the game's).</summary>
    public EnemyResult EnemyRooms;
    /// <summary>The entrance shuffle's links as the spoiler tells them (entrance, exit, direction "both", "entrance" or
    /// "exit"), in the order made; a door linked again replaces its line.</summary>
    public readonly List<(string Entrance, string Exit, string Direction)> EntranceLinks = new();
    // what the links change in the game (Archipelago's swamp_patch_required, powder_patch_required, ganon_at_pyramid,
    // ganonstower_vanilla)
    public bool SwampPatchRequired, PowderPatchRequired, GanonAtPyramid = true, GanonsTowerVanilla = true;
    /// <summary>Junk items the rules took the place of (an extra Turtle Rock key locked in its big key chest).</summary>
    public int TossJunkItems;

    /// <param name="entranceRng">The entrance shuffle's numbers (null when the doors stay as in the game).</param>
    public World(Settings settings, Rng entranceRng = null)
    {
        Settings = settings;
        var regions = settings.Inverted ? WorldData.InvertedRegions : WorldData.Regions;
        foreach (var (name, kind, _, _) in regions)
        {
            var r = new Region(Regions.Count, name, kind);
            Regions.Add(r);
            _regions.Add(name, r);
        }
        foreach (var (name, _, locations, exits) in regions)
        {
            var r = _regions[name];
            foreach (var e in exits ?? Array.Empty<string>())
                AddExit(e, r);
            foreach (var l in locations ?? Array.Empty<string>())
                AddLocation(l, r);
        }
        foreach (var name in WorldData.Events)
            if (_locations.TryGetValue(name, out var l))
                l.Fixed = true;
        foreach (var (loc, _) in WorldData.KeyDrops)
            _locations[loc].Fixed = true;

        EntranceShuffle.Link(this, entranceRng);
        MarkWorlds();
        DungeonSetup.Create(this);
    }

    public Exit AddExit(string name, Region parent)
    {
        var e = new Exit(Exits.Count, name, parent);
        Exits.Add(e);
        _exits.Add(name, e);
        parent.Exits.Add(e);
        return e;
    }

    public Region AddRegion(string name, RegionKind kind)
    {
        var r = new Region(Regions.Count, name, kind);
        Regions.Add(r);
        _regions.Add(name, r);
        return r;
    }

    /// <summary>A location given its item before the fill, which leaves it there.</summary>
    public void LockItem(string location, string item)
    {
        var l = Location(location);
        l.Item = ItemInfo.Get(item);
        l.Locked = true;
    }

    public Location AddLocation(string name, Region region)
    {
        var l = new Location(Locations.Count, name, region);
        Locations.Add(l);
        _locations.Add(name, l);
        region.Locations.Add(l);
        return l;
    }

    /// <summary>Archipelago's Entrance.connect with no addresses: the game's tables keep their own values.</summary>
    public void Connect(string exit, string region)
    {
        var e = Exit(exit);
        e.Target?.Entrances.Remove(e);
        e.Target = Region(region);
        e.Target.Entrances.Add(e);
        e.Slot = -1;
        e.Holes = e.Row = null;
        e.GameTarget = null;
    }

    /// <summary>The spoiler's set_entrance.</summary>
    public void SetEntrance(string entrance, string exit, string direction)
    {
        int i = EntranceLinks.FindIndex(l => l.Entrance == entrance && l.Direction == direction);
        if (i >= 0)
            EntranceLinks[i] = (entrance, exit, direction);
        else
            EntranceLinks.Add((entrance, exit, direction));
    }

    public bool HasRegion(string name) => _regions.ContainsKey(name);

    public Region Region(string name) =>
        _regions.TryGetValue(name, out var r) ? r : throw new KeyException($"unknown region '{name}'");

    public Exit Exit(string name) =>
        _exits.TryGetValue(name, out var e) ? e : throw new KeyException($"unknown exit '{name}'");

    public Location Location(string name) =>
        _locations.TryGetValue(name, out var l) ? l : throw new KeyException($"unknown location '{name}'");

    /// <summary>The name of the item placed at a location, null when empty (rules that depend on the placement).</summary>
    public string ItemAt(string location) => Location(location).Item?.Name;

    // Regions.mark_light_world_regions: from each Light World region, never crossing into the Dark World (and back).
    private void MarkWorlds()
    {
        void Mark(RegionKind kind, RegionKind other, Action<Region> set)
        {
            var queue = new Queue<Region>(Regions.Where(r => r.Kind == kind));
            var seen = new HashSet<Region>(queue);
            while (queue.Count > 0)
            {
                var r = queue.Dequeue();
                set(r);
                foreach (var e in r.Exits)
                    if (e.Target != null && e.Target.Kind != other && seen.Add(e.Target))
                        queue.Enqueue(e.Target);
            }
        }
        Mark(RegionKind.LightWorld, RegionKind.DarkWorld, r => r.IsLightWorld = true);
        Mark(RegionKind.DarkWorld, RegionKind.LightWorld, r => r.IsDarkWorld = true);
    }

    /// <summary>The locations of the seed (not the events nor the key drops).</summary>
    public IEnumerable<Location> SeedLocations => Locations.Where(l => !l.Fixed);
}
