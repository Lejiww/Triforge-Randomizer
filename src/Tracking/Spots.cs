using Randomizer.Archipelago;
using Randomizer.Options;
using Shared = Randomizer.Alttpr.Doors.Doors;

namespace Randomizer.Tracking;

/// <summary>A square of the tracker's map: where it is (in pixels of the game's world), the seed's places it stands for, or
/// the door no one went through yet.</summary>
/// <param name="Door">The logic's name of a door that may lead anywhere, null for a square of places.</param>
internal sealed record MapSpot(string Name, bool Dark, int X, int Y, List<string> Places, string Door = null)
{
    /// <summary>What tells it from every other square.</summary>
    public string Key { get; init; } = Door ?? Name;

    /// <summary>The logic's name of a door the player knows, one more way into what another square stands for (or into a
    /// cave with nothing to find, that goes through); null for the others.</summary>
    public string Way { get; init; }

    /// <summary>The places inside: its own, or those the other square stands for.</summary>
    public List<string> Behind { get; init; } = Places;

    /// <summary>When the doors are mixed: the dungeon's letters (TR), null for a cave.</summary>
    public string Letters { get; init; }

    /// <summary>Which of its ways in this one is ("big chest"), null when it has only one.</summary>
    public string Side { get; init; }

    /// <summary>How many of its ways in were found, of how many (a dungeon's all together); 0: it has only one.</summary>
    public (int Found, int All) Ways { get; init; }
}

/// <summary>
/// Where the places of a seed are on the world's map: the ones under the sky where they are, the ones inside at the door that
/// leads to them, a dungeon's all together at its own. When the doors of a seed are mixed, the inside of one is on the map once
/// the player found the way to it, at the first of the doors that lead there; the others he found keep a square of their own.
/// </summary>
internal sealed class Spots
{
    // where they are in the game, those one does not go through a door to
    private static readonly Dictionary<string, (bool Dark, int X, int Y)> s_outside = new()
    {
        ["Mushroom"] = (false, 480, 336), ["Bottle Merchant"] = (false, 384, 1888), ["Flute Spot"] = (false, 1248, 2784), ["Sunken Treasure"] = (false, 1856, 3700),
        ["Purple Chest"] = (false, 1392, 3664), ["King Zora"] = (false, 3930, 420), ["Zora's Ledge"] = (false, 3930, 640), ["Hobo"] = (false, 2900, 2855),
        ["Lake Hylia Island"] = (false, 2960, 3376), ["Maze Race"] = (false, 112, 2864), ["Desert Ledge"] = (false, 96, 3744), ["Bombos Tablet"] = (false, 880, 3760),
        ["Master Sword Pedestal"] = (false, 160, 144), ["Ether Tablet"] = (false, 1712, 90), ["Spectacle Rock"] = (false, 2080, 352), ["Floating Island"] = (false, 3312, 90),
        ["Pyramid"] = (true, 2368, 1824), ["Catfish"] = (true, 3648, 688), ["Stumpy"] = (true, 1248, 2800), ["Digging Game"] = (true, 224, 2832),
        ["Bumper Cave"] = (true, 1408, 640),
    };

    // the holes, by the first of their addresses in the game's table
    private static readonly Dictionary<int, (bool Dark, int X, int Y)> s_holes = new()
    {
        [0xdb84c] = (true, 768, 400), [0xdb84d] = (true, 624, 580), [0xdb84f] = (true, 784, 548), [0xdb851] = (true, 480, 224), [0xdb853] = (false, 768, 400),
        [0xdb854] = (true, 2024, 1550), [0xdb857] = (false, 2624, 1048), [0xdb858] = (false, 2488, 1624), [0xdb859] = (false, 1312, 2120), [0xdb85b] = (false, 1216, 128),
        [0xdb85c] = (false, 80, 1656), [0xdb85e] = (false, 2112, 1056),
    };

    // the door a dungeon is known by, when it has several
    private static readonly string[] s_first = ["Hyrule Castle Entrance (South)", "Desert Palace Entrance (South)", "Skull Woods First Section Door", "Turtle Rock", "Paradox Cave (Middle)"],
        // (and by what is behind it, when the doors are mixed)
        s_front = ["Hyrule Castle Exit (South)", "Desert Palace Exit (South)", "Skull Woods First Section Exit", "Turtle Rock Exit (Front)", "Paradox Cave Exit (Middle)"];

    // the letters the players of randomizers know them by
    private static readonly Dictionary<string, string> s_letters = new()
    {
        ["Hyrule Castle"] = "HC", ["Eastern Palace"] = "EP", ["Desert Palace"] = "DP", ["Tower of Hera"] = "TH", ["Castle Tower"] = "AT", ["Agahnims Tower"] = "AT",
        ["Palace of Darkness"] = "PD", ["Swamp Palace"] = "SP", ["Skull Woods"] = "SW", ["Thieves Town"] = "TT", ["Thieves' Town"] = "TT", ["Ice Palace"] = "IP",
        ["Misery Mire"] = "MM", ["Turtle Rock"] = "TR", ["Ganons Tower"] = "GT", ["Ganon's Tower"] = "GT",
    };

    // the ways in whose name does not say enough
    private static readonly Dictionary<string, string> s_sides = new()
    {
        ["Turtle Rock Ledge Exit (East)"] = "big chest", ["Turtle Rock Isolated Ledge Exit"] = "eye bridge", ["Skull Woods First Section Exit"] = "first part",
        ["Skull Woods Second Section Exit (East)"] = "second part, east", ["Skull Woods Second Section Exit (West)"] = "second part, west", ["Skull Woods Final Section Exit"] = "last part",
        ["Spectacle Rock Cave Exit"] = "bottom", ["Spiral Cave Exit"] = "bottom",
    };

    // The game's own doors, and the places behind them: a world for the inverted ones, another for all the others.
    private static readonly Dictionary<bool, World> s_worlds = new();

    private static World WorldOf(bool inverted)
    {
        lock (s_worlds)
        {
            if (s_worlds.TryGetValue(inverted, out var made))
                return made;
            var set = OptionLists.Archipelago.Default.Copy();
            set["mode"] = inverted ? "inverted" : "open";
            var world = new Multiworld(1, [new Player("Link", new Wishes(set) { EntranceShuffle = "vanilla" })]).Worlds[1];
            WorldMaker.Prepare(world, new());
            WorldMaker.MakeRegions(world);
            return s_worlds[inverted] = world;
        }
    }

    /// <summary>An inside: rooms one goes through without going out, the doors of the game that lead there.</summary>
    private sealed class Inside
    {
        public string Name;
        public readonly List<string> Doors = new(), Places = new();
    }

    private readonly Ways _ways;
    private readonly List<Inside> _insides = new();
    private readonly Dictionary<string, Inside> _by = new();   // by its regions, its ways out, its doors
    private readonly List<MapSpot> _under = new();
    private readonly List<TakeAnyRecord> _caves;
    private readonly Dictionary<string, int> _ends;   // how many doors lead to each (a dungeon's parts together)

    /// <param name="ways">The doors of the seed, null when they lead where they always did.</param>
    /// <param name="places">The places of the seed that count (<see cref="Checks"/>).</param>
    public Spots(SeedRecord record, Ways ways, IEnumerable<string> places)
    {
        _ways = record.Entrances == null ? null : ways;
        var world = WorldOf(record.Rules.Start == StoryStart.Inverted);
        var counted = places.ToHashSet();
        var of = new Dictionary<Region, Inside>();
        foreach (var start in world.Regions.Where(IsInside))
        {
            if (of.ContainsKey(start))
                continue;
            var inside = new Inside();
            var next = new Queue<Region>([start]);
            of[start] = inside;
            while (next.TryDequeue(out var region))
            {
                _by[region.Name] = inside;
                foreach (var way in region.Exits)
                    _by[way.Name] = inside;
                foreach (var beside in region.Exits.Where(e => !Links.IsDoor(e.Name)).Select(e => e.ConnectedRegion).Concat(region.Entrances.Where(e => !Links.IsDoor(e.Name)).Select(e => e.ParentRegion)))
                    if (beside != null && IsInside(beside) && of.TryAdd(beside, inside))
                        next.Enqueue(beside);
            }
            _insides.Add(inside);
        }
        foreach (var door in world.Entrances.Where(e => e.ConnectedRegion != null && Links.IsDoor(e.Name) && of.ContainsKey(e.ConnectedRegion)))
        {
            of[door.ConnectedRegion].Doors.Add(door.Name);
            _by[door.Name] = of[door.ConnectedRegion];
        }
        foreach (var location in world.Locations)
        {
            string name = Gen.SpoilerWriter.LocationName(location.Name);
            if (!counted.Remove(name))
                continue;
            if (of.TryGetValue(location.ParentRegion, out var inside))
                inside.Places.Add(name);
            else if (s_outside.TryGetValue(name, out var at))
                _under.Add(new(name, at.Dark, at.X, at.Y, [name]));
            else
                counted.Add(name);
        }
        // (what a shop sells, and the caves of choice: not places of the world above)
        foreach (string name in counted.ToList())
            if (name.LastIndexOf(' ') is > 0 and var cut && _by.TryGetValue(name[..cut], out var shop))
            {
                shop.Places.Add(name);
                counted.Remove(name);
            }
        if (SeedLogic.PotsOf(record) != Alttpr.Doors.Pots.Off)
            foreach (var pot in Alttpr.Doors.Pots.All)
                if (counted.Contains(pot.Name) && Alttpr.Doors.Pots.RegionOf(pot) is var region && (_by.GetValueOrDefault(region) ?? _by.GetValueOrDefault("Inverted " + region)
                    ?? _by.GetValueOrDefault(region + (pot.Name.Contains("(top)") ? " (Top)" : " (Bottom)"))) is { } place)   // (a cave the map has in two)
                {
                    place.Places.Add(pot.Name);
                    counted.Remove(pot.Name);
                }
        _caves = record.TakeAnys.FindAll(t => counted.Remove(t.Name));
        // (the sanctuary has a door of its own, its chest is not looked for in the castle)
        if (_insides.Find(i => i.Places.Contains("Sanctuary")) is { } castle)
        {
            castle.Places.Remove("Sanctuary");
            castle.Doors.Remove("Sanctuary");
            var sanctuary = new Inside { Name = "Sanctuary", Places = { "Sanctuary" }, Doors = { "Sanctuary" } };
            _insides.Add(sanctuary);
            foreach (string own in s_sanctuary)
                _by[own] = sanctuary;
        }
        foreach (var inside in _insides)
        {
            inside.Doors.Sort((a, b) => Rank(a).CompareTo(Rank(b)));
            inside.Name ??= inside.Places.Count > 0 && inside.Places[0].IndexOf(" - ") is > 0 and var dash ? DungeonOf(inside.Places[0][..dash]) : inside.Doors.FirstOrDefault() ?? "";
        }
        // (nothing to find there, and one comes out where one went in)
        _insides.RemoveAll(i => i.Places.Count == 0 && i.Doors.Count < 2);
        _ends = _insides.GroupBy(i => i.Name).ToDictionary(g => g.Key, g => g.Sum(i => i.Doors.Count));
        Left = counted;
    }

    private static readonly string[] s_sanctuary = ["Sanctuary", "Sanctuary Exit"];

    private static string DungeonOf(string prefix) => prefix is "Sewers" or "Hyrule Castle" ? "Hyrule Castle" : prefix.StartsWith("Paradox Cave") ? "Paradox Cave" : prefix;

    private static int Rank(string door) => s_first.Contains(door) ? 0 : Links.DoorOf(door).Hole == null ? 1 : 2;

    private static bool IsInside(Region region) => region.Type is RegionType.Cave or RegionType.Dungeon;

    // the doors by their place in the game's table (a door of an inverted world is where the game's own is)
    private static readonly Lazy<Dictionary<int, string>> s_doors = new(() =>
        Shared.DoorAddresses.Where(d => d.Value.Hole == null).GroupBy(d => d.Value.Id).ToDictionary(g => g.Key, g => g.First().Key));

    /// <summary>The places this map does not know.</summary>
    public IReadOnlyCollection<string> Left { get; }

    /// <summary>Where a door or a hole is.</summary>
    public static (bool Dark, int X, int Y) At(string door) => Links.DoorOf(door) is var at && at.Hole != null
        ? door == "Inverted Pyramid Hole" ? (false, 2024, 1590) : s_holes[at.Hole.First(s_holes.ContainsKey)] : (at.Out[1] >= 0x40, at.Out[6], at.Out[5]);

    /// <summary>The squares, of what the player saw of the doors; what is behind none of those he went through is left out.</summary>
    public (List<MapSpot> Squares, List<string> Hidden) See(Sight sight)
    {
        var squares = new List<MapSpot>(_under);
        var hidden = new List<string>();
        foreach (var cave in _caves)
            if (sight.Doors.Contains(cave.Door - 1) && s_doors.Value.TryGetValue(cave.Door - 1, out string way))
                squares.Add(Square(cave.Name, way, [cave.Name]));
            else
                hidden.Add(cave.Name);
        if (_ways == null)
        {
            // (a dungeon's parts are one)
            foreach (var group in _insides.Where(i => i.Places.Count > 0).GroupBy(i => i.Name))
            {
                var parts = group.OrderBy(i => i.Doors.Count == 0 ? 3 : Rank(i.Doors[0])).ToList();
                squares.Add(Square(group.Key, parts[0].Doors[0], parts.SelectMany(p => p.Places).ToList()));
            }
            return (squares, hidden);
        }
        // (the doors that were not mixed: everyone knows where they lead)
        var found = new Dictionary<Inside, List<(string Door, bool Mixed)>>();
        foreach (string door in _ways.Doors)
        {
            bool mixed = _ways.Mixed.Contains(door);
            if (mixed && !_ways.Known(door, sight))
            {
                var (dark, x, y) = At(door);
                squares.Add(new(door, dark, x, y, [], door));
                continue;
            }
            if (Behind(door, mixed) is { } inside && _insides.Contains(inside))
                (found.TryGetValue(inside, out var ways) ? ways : found[inside] = new()).Add((door, mixed));
        }
        var ends = found.GroupBy(f => f.Key.Name).ToDictionary(g => g.Key, g => g.Sum(f => f.Value.Count));
        foreach (var inside in _insides)
        {
            if (!found.TryGetValue(inside, out var ways))
            {
                hidden.AddRange(inside.Places);
                continue;
            }
            bool first = inside.Places.Count > 0;   // (the places are at one of them, the others say where they lead)
            foreach (var (door, mixed) in ways.OrderBy(w => w.Mixed ? Front(w.Door) : Rank(w.Door)))
            {
                if (first || mixed)
                    squares.Add(Square(inside.Name, door, first ? inside.Places : []) with
                    {
                        Key = first ? $"{inside.Name}, {inside.Doors.FirstOrDefault()}" : "way " + door, Way = first ? null : door, Behind = inside.Places,
                        Letters = mixed ? s_letters.GetValueOrDefault(inside.Name) : null, Side = mixed && _ends[inside.Name] > 1 ? SideOf(door) : null,
                        Ways = mixed && _ends[inside.Name] > 1 ? (ends[inside.Name], _ends[inside.Name]) : default,
                    });
                first = false;
            }
        }
        return (squares, hidden);
    }

    // The same as Rank, by what is behind a mixed door.
    private int Front(string door) => _ways.Behind(door) is not { } to ? 1 : s_front.Contains(to) ? 0 : Shared.ExitIds[to].Way != null ? 1 : 2;

    // Which way in it is: said in its name, or a hole.
    private string SideOf(string door)
    {
        if (_ways.Behind(door) is not { } to)
            return null;
        if (s_sides.TryGetValue(to, out string side))
            return side;
        string said = to.IndexOf('(') is > 0 and var open ? to[(open + 1)..].TrimEnd(')').ToLowerInvariant() : null;
        return Shared.ExitIds[to].Way != null ? said : said is null or "drop" || !to.StartsWith("Skull") ? "hole" : "hole, " + said;
    }

    /// <summary>The doors the player went through whose square is not on the map, though it leads to a dungeon or goes through.</summary>
    public IEnumerable<string> Lost(List<MapSpot> squares, Sight sight) => _ways == null ? []
        : _ways.Doors.Where(d => _ways.Mixed.Contains(d) && _ways.Known(d, sight) && Behind(d, true) is { } inside && _insides.Contains(inside)
            && At(d) is var at && !squares.Exists(s => s.Dark == at.Dark && s.X == at.X && s.Y == at.Y && s.Name == inside.Name));

    private Inside Behind(string door, bool mixed) =>
        !mixed ? _by.GetValueOrDefault(door) : _ways.Behind(door) is { } to ? _by.GetValueOrDefault(to) ?? _by.GetValueOrDefault(_ways.RegionOf(to) ?? "") : null;

    private static MapSpot Square(string name, string door, List<string> places)
    {
        var (dark, x, y) = At(door);
        return new(name, dark, x, y, places);
    }
}
