namespace Randomizer.Gen;

/// <summary>
/// What Link has and where he can go (Archipelago's CollectionState): item counts, reachable regions (worked out to
/// a fixed point, since rules may ask whether another place is reachable), and the locations whose items were taken
/// while sweeping. Only progression items count, as in Archipelago (so a boss heart never opens a way).
/// </summary>
internal sealed class State
{
    public readonly World World;
    private readonly int[] _counts;
    private readonly bool[] _reached;
    private readonly bool[] _swept;
    private bool _stale = true;
    // Exits from a reached region to one not reached yet: the only ones worth trying again.
    private readonly List<Exit> _frontier;

    public State(World world)
    {
        World = world;
        _counts = new int[ItemInfo.Count];
        _reached = new bool[world.Regions.Count];
        _swept = new bool[world.Locations.Count];
        _frontier = new List<Exit>();
        Reach(world.Region("Menu"));
        foreach (var item in world.StartItems)
            Collect(item);
    }

    private State(State other)
    {
        World = other.World;
        _counts = (int[])other._counts.Clone();
        _reached = (bool[])other._reached.Clone();
        _swept = (bool[])other._swept.Clone();
        _stale = other._stale;
        _frontier = new List<Exit>(other._frontier);
    }

    public State Copy() => new(this);

    // ---- items --------------------------------------------------------------------------------------------------
    private static readonly Dictionary<string, int> s_ids = ItemInfo.All.ToDictionary(i => i.Name, i => i.Id);
    private static int Id(string name) => s_ids.TryGetValue(name, out int id) ? id : throw new KeyException($"unknown item '{name}'");

    public int Count(string item) => _counts[Id(item)];
    public bool Has(string item, int count = 1) => _counts[Id(item)] >= count;
    public bool HasAny(params string[] items) => items.Any(i => Has(i));

    /// <summary>
    /// Collects an item: a progressive one becomes the next of its kind (World.collect_item), as far as the item
    /// pool's limits go (past them: the first of its kind again, which changes nothing).
    /// </summary>
    public void Collect(ItemInfo item)
    {
        if (!item.Progression)
            return;
        var pool = World.Settings.Pool;
        int swords = pool.SwordLimit, shields = pool.ShieldLimit, bows = World.Settings.BowLimit;
        string name = item.Name switch
        {
            "Progressive Sword" => Has("Golden Sword") ? null : Has("Tempered Sword") && swords >= 4 ? "Golden Sword"
                : Has("Master Sword") && swords >= 3 ? "Tempered Sword" : Has("Fighter Sword") && swords >= 2 ? "Master Sword"
                : swords >= 1 ? "Fighter Sword" : null,
            "Progressive Glove" => Has("Titans Mitts") ? null : Has("Power Glove") ? "Titans Mitts" : "Power Glove",
            "Progressive Shield" => Has("Mirror Shield") ? null : Has("Red Shield") && shields >= 3 ? "Mirror Shield"
                : Has("Blue Shield") && shields >= 2 ? "Red Shield" : shields >= 1 ? "Blue Shield" : null,
            // no glitches (or swordless): the second bow is always the silver one (Ganon needs it)
            "Progressive Bow" => Has("Silver Bow") ? null : Has("Bow") && bows >= 2 ? "Silver Bow" : bows >= 1 ? "Bow" : null,
            _ => item.Name,
        };
        if (name == null)
            return;
        _counts[Id(name)]++;
        _stale = true;
    }

    // (the game has four places for bottles: Easy's eight count as four)
    public int Bottles => Math.Min(Math.Min(World.Settings.Pool.BottleLimit, 4), ItemInfo.All.Where(i => i.IsBottle).Sum(i => _counts[i.Id]));
    public int Crystals => Enumerable.Range(1, 7).Count(n => Has("Crystal " + n));

    // ---- where Link can go --------------------------------------------------------------------------------------
    public bool CanReach(Region region)
    {
        if (_stale)
            UpdateReachable();
        return _reached[region.Index];
    }

    public bool CanReach(string region) => CanReach(World.Region(region));

    /// <summary>The regions reached (all_state.reachable_regions).</summary>
    public List<Region> ReachedRegions
    {
        get
        {
            if (_stale)
                UpdateReachable();
            return World.Regions.Where(r => _reached[r.Index]).ToList();
        }
    }

    /// <summary>Rules changed: work out the reachable regions again (from those reached).</summary>
    public void Refresh() => _stale = true;
    public bool CanReachLocation(string location) => World.Location(location).CanReach(this);
    public bool CanReachExit(string exit)
    {
        var e = World.Exit(exit);
        return CanReach(e.Parent) && e.Rule(this);
    }

    private bool _updating;

    private void Reach(Region r)
    {
        _reached[r.Index] = true;
        foreach (var e in r.Exits)
            if (e.Target != null && !_reached[e.Target.Index])
                _frontier.Add(e);
    }

    private void UpdateReachable()
    {
        if (_updating)
            return;   // a rule asked about a region during the update: it answers with what is known so far
        _updating = true;
        _stale = false;
        bool changed = true;
        while (changed)
        {
            changed = false;
            for (int i = 0; i < _frontier.Count; i++)
            {
                var e = _frontier[i];
                if (_reached[e.Target.Index])
                    continue;
                if (e.Rule(this))
                {
                    Reach(e.Target);
                    changed = true;
                }
            }
            _frontier.RemoveAll(e => _reached[e.Target.Index]);
        }
        _updating = false;
        if (_stale)
            UpdateReachable();
    }

    /// <summary>
    /// Takes every progression item Link can reach, again and again until nothing new is reachable
    /// (sweep_for_advancements). <paramref name="only"/> limits it to some locations (null: all filled ones).
    /// </summary>
    public void Sweep(Func<Location, bool> only = null)
    {
        var found = new List<Location>();
        do
        {
            found.Clear();
            foreach (var l in World.Locations)
                if (!_swept[l.Index] && l.Item is { Progression: true } && (only == null || only(l)) && l.CanReach(this))
                    found.Add(l);
            foreach (var l in found)
            {
                _swept[l.Index] = true;
                Collect(l.Item);
            }
        } while (found.Count > 0);
    }

    // ---- StateHelpers.py ----------------------------------------------------------------------------------------
    public bool IsNotBunny(Region region) => Has("Moon Pearl") || region.IsLightWorld;
    public bool CanLiftRocks => Has("Power Glove") || Has("Titans Mitts");
    public bool CanLiftHeavyRocks => Has("Titans Mitts");
    public bool HasSword => HasAny("Fighter Sword", "Master Sword", "Tempered Sword", "Golden Sword");
    public bool HasBeamSword => HasAny("Master Sword", "Tempered Sword", "Golden Sword");
    public bool HasMeleeWeapon => HasSword || Has("Hammer");
    public bool HasFireSource => Has("Fire Rod") || Has("Lamp");
    public bool CanMeltThings => Has("Fire Rod") || (Has("Bombos") && (World.Settings.Swordless || HasSword));
    public bool HasMireMedallion => Has(World.MireMedallion);
    public bool HasTurtleMedallion => Has(World.TurtleMedallion);
    public bool HasCrystals(int count) => Crystals >= count;
    public bool CanRetrieveTablet => Has("Book of Mudora") && (HasBeamSword || (World.Settings.Swordless && Has("Hammer")));

    /// <summary>The game's bomb bag holds 10 from the start; the fairy's upgrades add to it.</summary>
    public bool CanUseBombs(int quantity = 1)
    {
        int bombs = 10;
        if (Has("Capacity Upgrade Shop"))
            bombs += 40;
        return bombs >= Math.Min(quantity, 50);
    }

    public bool CanBombOrBonk => Has("Pegasus Boots") || CanUseBombs();
    public bool CanHoldArrows(int quantity) => quantity <= 30 || Has("Capacity Upgrade Shop");
    // (the rupee bow: once a reachable shop sells the quiver)
    public bool CanShootArrows(int count = 0) => (Has("Bow") || Has("Silver Bow"))
        && (World.Settings.RetroBow ? World.Sells("Single Arrow", unlimited: false).Any(CanReach) : CanHoldArrows(count));

    public bool CanActivateCrystalSwitch => HasMeleeWeapon || CanUseBombs() || CanShootArrows()
        || HasAny("Hookshot", "Cane of Somaria", "Cane of Byrna", "Fire Rod", "Ice Rod", "Blue Boomerang", "Red Boomerang");

    public bool CanKillMostThings(int enemies = 5) =>
        HasMeleeWeapon || Has("Cane of Somaria") || (Has("Cane of Byrna") && (enemies < 6 || CanExtendMagic()))
        || CanShootArrows() || Has("Fire Rod") || CanUseBombs(enemies * 4);

    public bool CanKillStandardStart(int enemies = 5) =>
        HasMeleeWeapon || Has("Cane of Somaria") || (Has("Cane of Byrna") && (enemies < 6 || CanExtendMagic()))
        || Has("Bow") || Has("Fire Rod") || CanUseBombs(enemies);

    /// <summary>Whether a shop Link can reach sells it without limit.</summary>
    public bool CanBuyUnlimited(string item) => World.Sells(item).Any(CanReach);

    public bool CanExtendMagic(int smallMagic = 16, bool fullRefill = false)
    {
        int magic = 8;
        if (Has("Magic Upgrade (1/4)"))
            magic = 32;
        else if (Has("Magic Upgrade (1/2)"))
            magic = 16;
        if (CanBuyUnlimited("Green Potion") || CanBuyUnlimited("Blue Potion"))
        {
            // the potions fill less with the harder item functionalities
            int func = World.Settings["func"];
            if (func == 2 && !fullRefill)
                magic += (int)(magic * 0.5 * Bottles);
            else if (func == 3 && !fullRefill)
                magic += (int)(magic * 0.25 * Bottles);
            else
                magic += magic * Bottles;
        }
        return magic >= smallMagic;
    }

    public int HeartCount => Math.Min(Count("Boss Heart Container"), World.Settings.Pool.HeartContainerLimit) + Count("Sanctuary Heart Container")
                             + Math.Min(Count("Piece of Heart"), World.Settings.Pool.HeartPieceLimit) / 4 + 3;
    public bool HasHearts(int count) => HeartCount >= count;

    public bool CanGetGoodBee
    {
        get
        {
            var cave = World.Region("Good Bee Cave");
            return Bottles > 0 && Has("Bug Catching Net") && (Has("Pegasus Boots") || (HasSword && Has("Quake")))
                   && CanReach(cave) && IsNotBunny(cave);
        }
    }
}
