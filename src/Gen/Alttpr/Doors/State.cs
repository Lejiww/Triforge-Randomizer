// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>What was found so far, and what can be reached with it.</summary>
internal sealed class State
{
    private readonly World _world;
    private readonly Dictionary<string, int> _items;
    private readonly HashSet<Region> _reached;
    private readonly HashSet<string> _events;
    private bool _stale = true;

    public State(World world)
    {
        (_world, _items, _reached, _events, Checked) = (world, new(), new(), new(), new());
        foreach (var item in world.PrecollectedItems)
            Collect(item, true);
    }

    private State(State other)
    {
        (_world, _items, _reached, _events, Checked) = (other._world, new(other._items), new(other._reached), new(other._events), new(other.Checked));
        _bottles = other._bottles;
    }

    public State Copy() => new(this);

    /// <summary>The places whose item was taken.</summary>
    public HashSet<Location> Checked { get; }

    /// <summary>How each place was reached the first time, when it is asked for.</summary>
    public Dictionary<object, Step> Path { get; init; }

    /// <summary>A region known to be of the light alone (of the dark, in the inverted world), or the pearl: Link is no rabbit there.</summary>
    public bool CanLift(Region region)
    {
        var (safe, rabbit) = _world.Mode != "inverted" ? (region.IsLightWorld, region.IsDarkWorld) : (region.IsDarkWorld, region.IsLightWorld);
        // (at best, a cave nobody saw the door of is of the safe world)
        return HasPearl() || !rabbit && (safe || _world.Guess == Archipelago.Guess.Best);
    }

    /// <summary>One can come into a cave by this side of it, whichever door leads there.</summary>
    public bool EntersBy(string region, string exit, params string[] own) => _world.Region(region).Entrances.Exists(e =>
        (e.Target is { } target ? target == Doors.ExitIds[exit].Room : _world.Shuffle == World.Vanilla && own.Contains(e.Name)
            || _world.Guess == Archipelago.Guess.Best && e.ParentRegion.Name == World.Unseen) && e.CanReach(this));

    public bool HasReached(Region region)
    {
        if (_stale)
            Update();
        return _reached.Contains(region);
    }

    private void Update()
    {
        _stale = false;
        for (int before = _reached.Count; ; before = _reached.Count)
        {
            foreach (var region in _world.Regions.Where(r => !_reached.Contains(r)).ToList())
                if (region.CanReachPrivate(this))
                    _reached.Add(region);
            if (_reached.Count <= before)
                return;
        }
    }

    public bool CanReach(Region region) => region.CanReach(this);
    public bool ReachesRegion(string name) => _world.Region(name).CanReach(this);
    public bool ReachesEntrance(string name) => _world.Entrance(name).CanReach(this);
    public bool ReachesLocation(string name) => _world.Location(name).CanReach(this);

    /// <summary>Takes what can be reached and opens the way.</summary>
    public void SweepForEvents(bool keysOnly = false)
    {
        var locations = _world.FilledLocations();
        for (int before = 0; ;)
        {
            var events = locations.Where(l => l.Event && (!keysOnly || l.Item.IsKey && !_world.IsWild(l.Item)) && l.CanReach(this)).ToList();
            foreach (var one in events)
                if (_events.Add(one.Name))
                    Collect(one.Item, true, one);
            if (events.Count <= before)
                return;
            before = events.Count;
        }
    }

    private void Add(string item)
    {
        _items[item] = _items.GetValueOrDefault(item) + 1;
        if (item.StartsWith("Bottle"))
            _bottles++;
    }

    private int _bottles;

    public void Collect(Item item, bool taken = false, Location location = null)
    {
        if (location != null)
            Checked.Add(location);
        var most = _world.Difficulty;
        string name = item.Name, gained = null;
        if (name.StartsWith("Progressive "))
        {
            if (name.Contains("Sword"))
                gained = Sword(most);
            else if (name.Contains("Glove"))
                gained = Has("Titans Mitts") ? null : Has("Power Glove") ? "Titans Mitts" : "Power Glove";
            else if (name.Contains("Shield"))
                gained = Shield(most);
            else if (name.Contains("Bow"))
                gained = Has("Silver Arrows") ? null : Has("Bow") ? "Silver Arrows" : "Bow";
        }
        else if (name.StartsWith("Bottle"))
            gained = _bottles < most.Bottles ? name : null;
        else if (taken || item.Advancement)
            gained = name;
        _stale = true;
        if (gained == null)
            return;
        Add(gained);
        if (!taken)
            SweepForEvents();
    }

    /// <summary>Takes one of the pool, for what could be reached with all of it: a bow stops where the pool's bows do.</summary>
    public void CollectOfPool(Item item)
    {
        var most = _world.Difficulty;
        string name = item.Name, gained = null;
        if (name.StartsWith("Progressive "))
        {
            if (name.Contains("Sword"))
                gained = Sword(most);
            else if (name.Contains("Glove"))
                gained = Has("Titans Mitts") ? null : Has("Power Glove") ? "Titans Mitts" : "Power Glove";
            else if (name.Contains("Shield"))
                gained = Shield(most);
            else if (name.Contains("Bow"))
                gained = Has("Silver Arrows") ? null : Has("Bow") && most.Bows >= 2 ? "Silver Arrows" : most.Bows >= 1 ? "Bow" : null;
        }
        else if (name.StartsWith("Bottle"))
            gained = _bottles < most.Bottles ? name : null;
        else if (item.Advancement || item.IsKey)
            gained = name;
        if (gained != null)
            Add(gained);
    }

    private string Sword(Difficulty most) =>
        Has("Golden Sword") ? null
        : Has("Tempered Sword") && most.Swords >= 4 ? "Golden Sword"
        : Has("Master Sword") && most.Swords >= 3 ? "Tempered Sword"
        : Has("Fighter Sword") && most.Swords >= 2 ? "Master Sword"
        : most.Swords >= 1 ? "Fighter Sword" : null;

    private string Shield(Difficulty most) =>
        Has("Mirror Shield") ? null
        : Has("Red Shield") && most.Shields >= 3 ? "Mirror Shield"
        : Has("Blue Shield") && most.Shields >= 2 ? "Red Shield"
        : most.Shields >= 1 ? "Blue Shield" : null;

    public bool Has(string item) => _items.ContainsKey(item);
    public bool Has(string item, int count) => ItemCount(item) >= count;
    public int ItemCount(string item) => _items.GetValueOrDefault(item);

    /// <summary>So many of a dungeon's keys: one key for all of them is sold in shops when keys are universal.</summary>
    public bool HasKey(string item, int count = 1) => (_world.Retro ? CanBuyUnlimited("Small Key (Universal)") : ItemCount(item) >= count)
        // (at best, a key found opens the very door that is asked: which ones were opened is not known)
        || _world.Guess == Archipelago.Guess.Best && (Has(item) || Has("Small Key (Universal)"));

    public bool CanBuyUnlimited(string item)
    {
        foreach (var shop in _world.Shops)
            if (shop.HasUnlimited(item) && shop.Region.CanReach(this))
                return true;
        return false;
    }

    private static readonly string[] s_crystals = ["Crystal 1", "Crystal 2", "Crystal 3", "Crystal 4", "Crystal 5", "Crystal 6", "Crystal 7"];

    public bool HasCrystals(int count) => s_crystals.Count(Has) >= count;
    public bool CanLiftRocks() => Has("Power Glove") || Has("Titans Mitts");
    public bool CanLiftHeavyRocks() => Has("Titans Mitts");
    public bool HasBottle() => _bottles > 0;

    /// <summary>Only the hearts that count for the way are seen.</summary>
    public bool HasHearts(int count) => Math.Min(ItemCount("Boss Heart Container"), _world.Difficulty.BossHearts) + ItemCount("Sanctuary Heart Container")
        + Math.Min(ItemCount("Piece of Heart"), _world.Difficulty.HeartPieces) / 4 + 3 >= count;

    /// <summary>So much magic in all, what bottles can be filled with counted.</summary>
    public bool CanExtendMagic(int wanted = 16, bool fullrefill = false)
    {
        int magic = Has("Magic Upgrade (1/4)") ? 32 : Has("Magic Upgrade (1/2)") ? 16 : 8;
        if (CanBuyUnlimited("Green Potion") || CanBuyUnlimited("Blue Potion"))
            magic += _world.Functionality switch
            {
                "hard" when !fullrefill => magic * _bottles / 2,
                "expert" when !fullrefill => magic * _bottles / 4,
                _ => magic * _bottles,
            };
        return magic >= wanted;
    }

    public bool CanKillMostThings(int enemies = 5) =>
        HasBluntWeapon() || Has("Cane of Somaria") || Has("Cane of Byrna") && (enemies < 6 || CanExtendMagic()) || CanShootArrows() || Has("Fire Rod")
        || Has("Bombs (10)") && enemies < 6;

    public bool CanShootArrows() => Has("Bow") && (!_world.Retro || CanBuyUnlimited("Single Arrow"));

    public bool CanGetGoodBee()
    {
        var cave = _world.Region("Good Bee Cave");
        return HasBottle() && Has("Bug Catching Net") && (HasBoots() || HasSword() && Has("Quake")) && cave.CanReach(this) && IsNotBunny(cave);
    }

    public bool HasSword() => Has("Fighter Sword") || HasBeamSword();
    public bool HasBeamSword() => Has("Master Sword") || Has("Tempered Sword") || Has("Golden Sword");
    public bool HasBluntWeapon() => HasSword() || Has("Hammer");
    public bool HasMirror() => Has("Magic Mirror");
    public bool HasBoots() => Has("Pegasus Boots");
    public bool HasPearl() => Has("Moon Pearl");
    public bool HasFireSource() => Has("Fire Rod") || Has("Lamp");

    public bool CanFlute()
    {
        var world = _world.Region("Light World");
        return Has("Ocarina") && world.CanReach(this) && IsNotBunny(world);
    }

    public bool CanMeltThings() => Has("Fire Rod") || Has("Bombos") && HasSword();
    private bool IsNotBunny(Region region) => HasPearl() || (_world.Mode != "inverted" ? region.IsLightWorld : region.IsDarkWorld);

    // (what is reached while it is being looked for counts as it is)
    public bool CanReachLightWorld() => _reached.Any(r => _world.SurelyLight?.Contains(r) ?? r.IsLightWorld);

    public bool Swordless => _world.Swords == "swordless";
    public bool HasMiseryMireMedallion() => HasMedallion(_world.Medallions.Mire);
    public bool HasTurtleRockMedallion() => HasMedallion(_world.Medallions.TurtleRock);

    // (one that was not read: any of them at best, all of them at worst)
    private bool HasMedallion(string medallion) => medallion != null ? Has(medallion)
        : _world.Guess == Archipelago.Guess.Best ? Has("Ether") || Has("Bombos") || Has("Quake") : Has("Ether") && Has("Bombos") && Has("Quake");
}
