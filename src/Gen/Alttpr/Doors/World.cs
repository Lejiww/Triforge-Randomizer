// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>What a pool holds at most of the things that grow, and the pieces a hunt asks.</summary>
internal sealed record Difficulty(int Swords, int Shields, int Armors, int Bows, int Bottles, int BossHearts, int HeartPieces);

/// <summary>The settings this randomizer is given, in its own words.</summary>
internal sealed record Wishes(string Mode, string Shuffle, string Accessibility, string Swords, string Goal, string Pool, string Functionality, int CrystalsForGanon,
    int CrystalsForTower, bool Retro = false, bool Keysanity = false, string Bosses = "none", bool Hints = false, bool ItemCounter = false, bool FastRom = true,
    string Pots = "off", bool WildMaps = false, bool WildKeys = false);

/// <summary>The world a seed is made of: its regions, the ways between them, what lies there.</summary>
internal sealed class World
{
    private static readonly Dictionary<string, Difficulty> s_difficulties = new()
    {
        ["normal"] = new(4, 3, 2, 2, 4, 255, 255), ["hard"] = new(3, 2, 0, 1, 4, 6, 16), ["expert"] = new(2, 1, 0, 1, 4, 2, 8),
    };

    private readonly Dictionary<string, Region> _regions = new();
    private readonly Dictionary<string, Entrance> _entrances = new();
    private readonly Dictionary<string, Location> _locations = new();
    private List<Location> _all;

    public World(Wishes wishes, Archipelago.Guess guess = Archipelago.Guess.None)
    {
        (Wishes, Guess) = (wishes, guess);
        Difficulty = s_difficulties.TryGetValue(wishes.Pool, out var most) ? most : throw new Gen.FillException("this pool is not known where entrances are shuffled");
        State = new State(this);
        foreach (var plan in Mode == "inverted" ? Alttpr.Doors.Regions.Inverted : Alttpr.Doors.Regions.Normal)
            Add(Made(plan));
        foreach (var (region, room, keeper, replaceable, wares) in Keepers)
        {
            var shop = Add(new Shop(Region(region), room, ShopType.Shop, keeper, replaceable));
            for (int i = 0; i < wares.Length; i++)
                shop.Wares[i] = new(wares[i].Item, wares[i].Price);
        }
        var upgrades = Add(new Shop(Region("Capacity Upgrade"), 0x0115, ShopType.UpgradeShop, 0x04, true));
        upgrades.Wares[0] = new("Bomb Upgrade (+5)", 100, 7);
        if (!Retro)
            upgrades.Wares[1] = new("Arrow Upgrade (+5)", 100, 7);
        foreach (var plan in Mode == "inverted" ? DungeonPlans.Inverted : DungeonPlans.Normal)
            Dungeons.Add(new Dungeon(plan, this));
        Alttpr.Doors.Pots.Add(this);
    }

    private static readonly (string Item, int Price)[] s_plain = [("Red Potion", 150), ("Small Heart", 10), ("Bombs (10)", 50)],
        s_dark = [("Red Potion", 150), ("Blue Shield", 50), ("Bombs (10)", 50)];

    /// <summary>Who sells what, before the seed changes it.</summary>
    private static readonly (string Region, int Room, int Keeper, bool Replaceable, (string Item, int Price)[] Wares)[] Keepers =
    [
        ("Cave Shop (Dark Death Mountain)", 0x0112, 0xC1, true, s_plain),
        ("Red Shield Shop", 0x0110, 0xC1, true, [("Red Shield", 500), ("Bee", 10), ("Arrows (10)", 30)]),
        ("Dark Lake Hylia Shop", 0x010F, 0xC1, true, s_dark),
        ("Dark World Lumberjack Shop", 0x010F, 0xC1, true, s_dark),
        ("Village of Outcasts Shop", 0x010F, 0xC1, true, s_dark),
        ("Dark World Potion Shop", 0x010F, 0xC1, true, s_dark),
        ("Light World Death Mountain Shop", 0x00FF, 0xA0, true, s_plain),
        ("Kakariko Shop", 0x011F, 0xA0, true, s_plain),
        ("Cave Shop (Lake Hylia)", 0x0112, 0xA0, true, s_plain),
        ("Potion Shop", 0x0109, 0xFF, false, [("Red Potion", 120), ("Green Potion", 60), ("Blue Potion", 160)]),
    ];

    /// <summary>The shops whose wares are written in a seed, in the order they are: the witch's never are.</summary>
    public static readonly string[] ShopNames = [.. Keepers.Select(k => k.Region).Where(r => r != "Potion Shop"), "Capacity Upgrade"];

    private static Region Made(Plan plan)
    {
        var region = new Region(plan.Name, plan.Type, plan.Hint);
        region.Exits.AddRange((plan.Exits ?? []).Select(e => new Entrance(e, region)));
        region.Locations.AddRange((plan.Locations ?? []).Select(l => new Location(l, Places.All[l], region)));
        return region;
    }

    public Wishes Wishes { get; }

    /// <summary>How what is not known of this world is taken, for one who plays it (none: everything is known).</summary>
    public Archipelago.Guess Guess { get; }

    /// <summary>In a world made of what is known: the region behind the doors nobody has used yet.</summary>
    public const string Unseen = "Unseen";

    /// <summary>Opens or closes the doors nobody has used yet.</summary>
    public void OpenUnseen(bool open)
    {
        foreach (var way in Region(Unseen).Exits)
            way.AccessRule = _ => open;
    }

    /// <summary>What is of the light for sure, when it is not all known.</summary>
    public HashSet<Region> SurelyLight { get; set; }
    /// <summary>The shuffle that leaves every door where it is.</summary>
    public const string Vanilla = "vanilla";
    public string Mode => Wishes.Mode;
    public string Shuffle => Wishes.Shuffle;
    public string Accessibility => Wishes.Accessibility;
    public string Swords => Wishes.Swords;
    public string Goal => Wishes.Goal;
    public string Functionality => Wishes.Functionality;
    public bool Retro => Wishes.Retro;
    public bool Keysanity => Wishes.Keysanity;

    /// <summary>An item of a dungeon that may be anywhere.</summary>
    public bool IsWild(Item item) => Keysanity || (item.IsMap || item.IsCompass) && Wishes.WildMaps || item.Type == "SmallKey" && Wishes.WildKeys;

    /// <summary>The keys of the pots are to be found, as the chests' are.</summary>
    public bool KeysOfPots => Alttpr.Doors.Pots.HasKeys(Wishes.Pots);
    public int CrystalsNeededForGanon => Wishes.CrystalsForGanon;
    public int CrystalsNeededForGt => Wishes.CrystalsForTower;

    /// <summary>The way out of the castle's sewers is lit.</summary>
    public bool SewerLightCone => Mode == "standard";
    public Difficulty Difficulty { get; }
    public List<Region> Regions { get; } = new();
    public List<Dungeon> Dungeons { get; } = new();
    public List<Shop> Shops { get; } = new();
    public List<Item> ItemPool { get; } = new();
    public List<Item> PrecollectedItems { get; } = new();
    public State State { get; }
    public (string Mire, string TurtleRock) Medallions { get; set; } = ("Ether", "Quake");
    public int TreasureHuntCount { get; set; }
    public bool SwampPatchRequired { get; set; }
    public bool PowderPatchRequired { get; set; }
    public bool GanonAtPyramid { get; set; } = true;
    public bool GanonsTowerVanilla { get; set; } = true;

    /// <summary>The parts of Turtle Rock one can be in without a key, once it was seen.</summary>
    public bool? CanAccessTrockEyebridge { get; set; }
    public bool? CanAccessTrockFront { get; set; }
    public bool? CanAccessTrockBigChest { get; set; }
    public bool? CanAccessTrockMiddle { get; set; }

    /// <summary>All that can be walked to from one world without entering the other: a cave may be of both.</summary>
    public void MarkWorlds()
    {
        Mark(RegionType.LightWorld, RegionType.DarkWorld, r => r.IsLightWorld = true);
        Mark(RegionType.DarkWorld, RegionType.LightWorld, r => r.IsDarkWorld = true);
    }

    private void Mark(RegionType from, RegionType not, Action<Region> mark)
    {
        var queue = new Queue<Region>(Regions.Where(r => r.Type == from));
        var seen = queue.ToHashSet();
        // (what no one saw leads, at worst, where Link is a rabbit and nowhere else; at best, never there)
        bool rabbit = from == (Mode == "inverted" ? RegionType.LightWorld : RegionType.DarkWorld);
        if ((Guess == Archipelago.Guess.Best && rabbit || Guess == Archipelago.Guess.Worst) && seen.Add(Region(Unseen)) && Guess == Archipelago.Guess.Worst && rabbit)
        {
            if (rabbit && from == RegionType.LightWorld)
                SurelyLight = Walked(queue, not);
            queue.Enqueue(Region(Unseen));
        }
        while (queue.TryDequeue(out var region))
        {
            mark(region);
            foreach (var exit in region.Exits)
                if (exit.ConnectedRegion.Type != not && seen.Add(exit.ConnectedRegion))
                    queue.Enqueue(exit.ConnectedRegion);
        }
    }

    private static HashSet<Region> Walked(IEnumerable<Region> from, RegionType not)
    {
        var queue = new Queue<Region>(from);
        var seen = queue.ToHashSet();
        while (queue.TryDequeue(out var region))
            foreach (var exit in region.Exits)
                if (exit.ConnectedRegion.Name != Unseen && exit.ConnectedRegion.Type != not && seen.Add(exit.ConnectedRegion))
                    queue.Enqueue(exit.ConnectedRegion);
        return seen;
    }

    /// <summary>What was added to the world's plan.</summary>
    public List<Region> DynamicRegions { get; } = new();
    public List<Location> DynamicLocations { get; } = new();

    public Region Region(string name) => _regions.TryGetValue(name, out var region) ? region : throw new Gen.FillException("no region is called " + name);
    public bool HasRegion(string name) => _regions.ContainsKey(name);
    public Entrance Entrance(string name) => _entrances.TryGetValue(name, out var entrance) ? entrance : throw new Gen.FillException("no way in or out is called " + name);
    public Location Location(string name) => _locations.TryGetValue(name, out var location) ? location : throw new Gen.FillException("no place is called " + name);
    public Dungeon Dungeon(string name) => Dungeons.Find(d => d.Name == name);

    public void Add(Region region)
    {
        region.World = this;
        Regions.Add(region);
        _regions.TryAdd(region.Name, region);
        foreach (var exit in region.Exits)
            _entrances.TryAdd(exit.Name, exit);
        foreach (var location in region.Locations)
            _locations.TryAdd(location.Name, location);
        _all = null;
    }

    public void Add(Location location)
    {
        location.ParentRegion.Locations.Add(location);
        _locations.TryAdd(location.Name, location);
        _all = null;
    }

    public IEnumerable<Entrance> Entrances => _entrances.Values;

    public void Add(Entrance entrance) => _entrances.TryAdd(entrance.Name, entrance);

    public Shop Add(Shop shop)
    {
        shop.Region.Shop = shop;
        Shops.Add(shop);
        return shop;
    }

    public List<Location> GetLocations() => _all ??= Regions.SelectMany(r => r.Locations).ToList();
    public List<Location> UnfilledLocations() => GetLocations().Where(l => l.Item == null).ToList();
    public List<Location> FilledLocations() => GetLocations().Where(l => l.Item != null).ToList();
    public List<Location> FindItems(string name) => GetLocations().Where(l => l.Item?.Name == name).ToList();
    public IEnumerable<Item> Items => FilledLocations().Select(l => l.Item).Concat(ItemPool);

    public void PushPrecollected(Item item)
    {
        PrecollectedItems.Add(item);
        State.Collect(item, true);
    }

    public void PushItem(Location location, Item item)
    {
        if (!location.CanFill(State, item, false))
            throw new Gen.FillException($"{item} cannot be at {location}");
        location.Item = item;
    }

    /// <summary>What always gives the same thing, taken as soon as it can be.</summary>
    public void PushEvent(string location, string item)
    {
        PushItem(Location(location), new Item(item));
        Location(location).Event = true;
    }

    private static readonly string[] s_keys =
    [
        "Small Key (Escape)", "Big Key (Eastern Palace)", "Big Key (Desert Palace)", "Small Key (Desert Palace)", "Big Key (Tower of Hera)", "Small Key (Tower of Hera)",
        .. Enumerable.Repeat("Small Key (Agahnims Tower)", 2), "Big Key (Palace of Darkness)", .. Enumerable.Repeat("Small Key (Palace of Darkness)", 6),
        "Big Key (Thieves Town)", "Small Key (Thieves Town)", "Big Key (Skull Woods)", .. Enumerable.Repeat("Small Key (Skull Woods)", 3), "Big Key (Swamp Palace)",
        "Small Key (Swamp Palace)", "Big Key (Ice Palace)", .. Enumerable.Repeat("Small Key (Ice Palace)", 2), "Big Key (Misery Mire)", "Big Key (Turtle Rock)",
        "Big Key (Ganons Tower)", .. Enumerable.Repeat("Small Key (Misery Mire)", 3), .. Enumerable.Repeat("Small Key (Turtle Rock)", 4),
        .. Enumerable.Repeat("Small Key (Ganons Tower)", 4),
    ];

    /// <summary>What one has with the whole pool, and every key when it is asked.</summary>
    public State GetAllState(bool keys = false)
    {
        var state = new State(this);
        foreach (var item in keys ? ItemPool.Concat(Item.Of(s_keys)).Concat(KeysOfPots ? Item.Of(Alttpr.Doors.Pots.Keys.Keys.SelectMany(Alttpr.Doors.Pots.KeysOf)) : []) : ItemPool)
            state.CollectOfPool(item);
        state.SweepForEvents();
        return state;
    }

    public bool CanBeatGame(State from = null)
    {
        var state = from?.Copy() ?? new State(this);
        if (state.Has("Triforce"))
            return true;
        var left = GetLocations().Where(l => l.Item != null && (l.Item.Advancement || l.Event) && !state.Checked.Contains(l)).ToList();
        while (left.Count > 0)
        {
            var sphere = left.Where(l => l.CanReach(state)).ToList();
            if (sphere.Count == 0)
                return false;
            var taken = sphere.ToHashSet();
            left.RemoveAll(taken.Contains);
            foreach (var location in sphere)
                state.Collect(location.Item, true, location);
            if (state.Has("Triforce"))
                return true;
        }
        return false;
    }
}
