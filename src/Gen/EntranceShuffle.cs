namespace Randomizer.Gen;

/// <summary>
/// A cave of the entrance shuffle as Archipelago's lists hold it: one exit as a string (<see cref="IsString"/>), or the
/// exits of a cave of several as a tuple (equal by value, as in Python; "1 exit left" is a tuple, not a string).
/// </summary>
internal sealed class Cave : IEquatable<Cave>
{
    public readonly string[] Exits;
    public readonly bool IsString;
    /// <summary>A Python list (unbias_some_entrances shuffles it), not a tuple.</summary>
    public readonly bool IsList;

    public Cave(string[] exits, bool isString, bool isList) { Exits = exits; IsString = isString; IsList = isList; }

    public int Length => Exits.Length;
    public string Last => Exits[^1];
    /// <summary>cave[:-1]: always a tuple.</summary>
    public Cave WithoutLast => new(Exits[..^1], false, false);
    public string Key => string.Join("|", Exits);

    public bool Equals(Cave other) => other != null && IsString == other.IsString && Exits.SequenceEqual(other.Exits);
    public override bool Equals(object obj) => Equals(obj as Cave);
    public override int GetHashCode() => Key.GetHashCode();
    public override string ToString() => IsString ? Exits[0] : "(" + string.Join(", ", Exits) + ")";
}

/// <summary>door_addresses: a door's slot in the overworld's door table (-1 for a hole: the fall hole table's addresses
/// instead) and the exit row it gives to an exit that leads to it.</summary>
internal sealed record Door(int Slot, int[] Holes, int[] Row);

internal static partial class EntranceData
{
    private static Cave S(string exit) => new(new[] { exit }, true, false);
    private static Cave T(params string[] exits) => new(exits, false, false);
    private static Cave L(params string[] exits) => new(exits, false, true);
}

/// <summary>
/// The entrance shuffle: Archipelago's EntranceShuffle.py (link_entrances, link_inverted_entrances and their helpers)
/// line for line, for alttpr.com's values (simple, restricted, full, crossed, insanity; Archipelago's dungeons_*
/// values are not offered). Archipelago's shuffle_ganon is always on (Ganon's Tower and the pyramid shuffled too).
/// The glitched logics' extra links are not here (glitches are not offered).
/// </summary>
internal sealed class EntranceShuffle
{
    private readonly World W;
    private readonly Rng R;
    private readonly int Shuffle;   // 1 simple, 2 restricted, 3 full, 4 crossed, 5 insanity
    private readonly bool Standard, Inverted, Open;

    private const int Simple = 1, Restricted = 2, Full = 3, Crossed = 4, Insanity = 5;

    private EntranceShuffle(World world, Rng rng)
    {
        W = world;
        R = rng;
        Shuffle = world.Settings["entrances"];
        Standard = world.Settings.Standard;
        Inverted = world.Settings.Inverted;
        Open = !Standard && !Inverted;
    }

    /// <summary>Links the world's doors (<paramref name="rng"/> null: as in the game).</summary>
    public static void Link(World world, Rng rng)
    {
        var es = new EntranceShuffle(world, rng);
        if (world.Settings.Inverted)
            es.LinkInverted();
        else
            es.LinkEntrances();
    }

    // ---- Python's lists ----------------------------------------------------------------------------------------
    private static T Pop<T>(List<T> list)
    {
        if (list.Count == 0)
            throw new FillException("entrance shuffle: pop from an empty list");
        var x = list[^1];
        list.RemoveAt(list.Count - 1);
        return x;
    }

    private static void Remove<T>(List<T> list, T x)
    {
        if (!list.Remove(x))
            throw new FillException($"entrance shuffle: {x} not in the list");
    }

    private static List<T> Cat<T>(params IEnumerable<T>[] lists) => lists.SelectMany(l => l).ToList();

    // ---- connect_* ----------------------------------------------------------------------------------------------
    private void ConnectSimple(string exit, string region) => W.Connect(exit, region);

    // connect_entrance: a door to a region, or to an exit's region (the exit's entrance id)
    private void ConnectEntrance(string entrance, string exitName)
    {
        var e = W.Exit(entrance);
        Region region;
        Exit exit = null;
        if (W.HasRegion(exitName))
            region = W.Region(exitName);
        else
        {
            exit = W.Exit(exitName);
            region = exit.Parent;
        }
        int? target = exit != null ? EntranceData.ExitIds[exit.Name].Entrance
                    : EntranceData.ExitIds.TryGetValue(region.Name, out var id) ? id.Entrance : null;
        var door = EntranceData.DoorAddresses[e.Name];
        W.Connect(entrance, region.Name);
        e.Slot = door.Slot;
        e.Holes = door.Holes;
        e.GameTarget = target;
        W.SetEntrance(e.Name, exit?.Name ?? region.Name, "entrance");
    }

    // connect_exit: an exit leads out of the door
    private void ConnectExit(string exitName, string entranceName)
    {
        var entrance = W.Exit(entranceName);
        var exit = W.Exit(exitName);
        W.Connect(exitName, entrance.Parent.Name);
        exit.Row = EntranceData.DoorAddresses[entrance.Name].Row;
        exit.GameTarget = EntranceData.ExitIds[exit.Name].Exit;
        W.SetEntrance(entrance.Name, exit.Name, "exit");
    }

    private void ConnectTwoWay(string entranceName, string exitName)
    {
        var entrance = W.Exit(entranceName);
        var exit = W.Exit(exitName);
        var door = EntranceData.DoorAddresses[entrance.Name];
        var ids = EntranceData.ExitIds[exit.Name];
        W.Connect(entranceName, exit.Parent.Name);
        W.Connect(exitName, entrance.Parent.Name);
        entrance.Slot = door.Slot;
        entrance.Holes = door.Holes;
        entrance.GameTarget = ids.Entrance;
        exit.Row = door.Row;
        exit.GameTarget = ids.Exit;
        W.SetEntrance(entrance.Name, exit.Name, "both");
    }

    private void ScrambleHoles()
    {
        var holeEntrances = new List<(string, string)>
        {
            ("Kakariko Well Cave", "Kakariko Well Drop"), ("Bat Cave Cave", "Bat Cave Drop"), ("North Fairy Cave", "North Fairy Cave Drop"),
            ("Lost Woods Hideout Stump", "Lost Woods Hideout Drop"), ("Lumberjack Tree Cave", "Lumberjack Tree Tree"), ("Sanctuary", "Sanctuary Grave"),
        };
        var holeTargets = new List<(string, string)>
        {
            ("Kakariko Well Exit", "Kakariko Well (top)"), ("Bat Cave Exit", "Bat Cave (right)"), ("North Fairy Cave Exit", "North Fairy Cave"),
            ("Lost Woods Hideout Exit", "Lost Woods Hideout (top)"), ("Lumberjack Tree Exit", "Lumberjack Tree (top)"),
        };
        // (shuffle_ganon)
        holeTargets.Add(("Pyramid Exit", "Pyramid"));

        if (Standard)
        {
            // cannot move uncle cave
            ConnectTwoWay("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Exit");
            ConnectEntrance("Hyrule Castle Secret Entrance Drop", "Hyrule Castle Secret Entrance");
        }
        else
        {
            holeEntrances.Add(("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Drop"));
            holeTargets.Add(("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance"));
        }

        // do not shuffle sanctuary into pyramid hole unless shuffle is crossed
        if (Shuffle == Crossed)
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        R.Shuffle(holeTargets);
        var (exit, target) = Pop(holeTargets);
        ConnectTwoWay("Pyramid Entrance", exit);
        ConnectEntrance("Pyramid Hole", target);
        if (Shuffle != Crossed)
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));

        R.Shuffle(holeTargets);
        foreach (var (entrance, drop) in holeEntrances)
        {
            var (e, t) = Pop(holeTargets);
            ConnectTwoWay(entrance, e);
            ConnectEntrance(drop, t);
        }
    }

    private void ScrambleInvertedHoles()
    {
        var holeEntrances = new List<(string, string)>
        {
            ("Kakariko Well Cave", "Kakariko Well Drop"), ("Bat Cave Cave", "Bat Cave Drop"), ("North Fairy Cave", "North Fairy Cave Drop"),
            ("Lost Woods Hideout Stump", "Lost Woods Hideout Drop"), ("Lumberjack Tree Cave", "Lumberjack Tree Tree"), ("Sanctuary", "Sanctuary Grave"),
        };
        var holeTargets = new List<(string, string)>
        {
            ("Kakariko Well Exit", "Kakariko Well (top)"), ("Bat Cave Exit", "Bat Cave (right)"), ("North Fairy Cave Exit", "North Fairy Cave"),
            ("Lost Woods Hideout Exit", "Lost Woods Hideout (top)"), ("Lumberjack Tree Exit", "Lumberjack Tree (top)"),
        };
        holeTargets.Add(("Pyramid Exit", "Pyramid"));

        holeEntrances.Add(("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Drop"));
        holeTargets.Add(("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance"));

        // do not shuffle sanctuary into pyramid hole unless shuffle is crossed
        if (Shuffle == Crossed)
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        R.Shuffle(holeTargets);
        var (exit, target) = Pop(holeTargets);
        ConnectTwoWay("Inverted Pyramid Entrance", exit);
        ConnectEntrance("Inverted Pyramid Hole", target);
        if (Shuffle != Crossed)
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));

        R.Shuffle(holeTargets);
        foreach (var (entrance, drop) in holeEntrances)
        {
            var (e, t) = Pop(holeTargets);
            ConnectTwoWay(entrance, e);
            ConnectEntrance(drop, t);
        }
    }

    private void ConnectRandom(IReadOnlyList<string> exits, IReadOnlyList<string> targets, bool twoWay)
    {
        var t = targets.ToList();
        R.Shuffle(t);
        foreach (var (exit, target) in exits.Zip(t))
            if (twoWay)
                ConnectTwoWay(exit, target);
            else
                ConnectEntrance(exit, target);
    }

    /// <summary>A defaultdict(set): reading a missing key adds it (as in Python, "key in dict" sees it then).</summary>
    private sealed class SetDict<TKey> where TKey : notnull
    {
        private readonly Dictionary<TKey, HashSet<string>> _d = new();

        public HashSet<string> this[TKey key]
        {
            get
            {
                if (!_d.TryGetValue(key, out var s))
                    _d[key] = s = new HashSet<string>();
                return s;
            }
            set => _d[key] = value;
        }

        public bool Contains(TKey key) => _d.ContainsKey(key);
        public IEnumerable<TKey> Keys => _d.Keys.ToList();

        public static SetDict<TKey> From(Dictionary<TKey, string[]> d)
        {
            var s = new SetDict<TKey>();
            foreach (var (k, v) in d)
                s._d[k] = new HashSet<string>(v);
            return s;
        }
    }

    private static HashSet<string> Union(params HashSet<string>[] sets)
    {
        var u = new HashSet<string>();
        foreach (var s in sets)
            u.UnionWith(s);
        return u;
    }

    private void ConnectMandatoryExits(List<string> entrances, List<Cave> caves, List<string> mustBeExits)
    {
        // Keeps track of entrances that cannot be used to access each exit / cave
        var invalidConnections = SetDict<string>.From(Inverted ? EntranceData.Inverted_Must_Exit_Invalid_Connections
                                                               : EntranceData.Must_Exit_Invalid_Connections);
        var invalidCaveConnections = new SetDict<string>();

        R.Shuffle(entrances);
        R.Shuffle(caves);

        // Handle inverted Aga Tower - if it depends on connections, then so does Hyrule Castle Ledge
        if (Inverted)
            foreach (var entrance in invalidConnections.Keys)
                if (W.Exit(entrance).Target == W.Region("Inverted Agahnims Tower"))
                {
                    foreach (var exit in invalidConnections[entrance].ToList())
                        invalidConnections[exit] = Union(invalidConnections[exit],
                            new HashSet<string> { "Inverted Ganons Tower", "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)" });
                    break;
                }

        var usedCaves = new List<Cave>();
        int requiredEntrances = 0;   // Number of entrances reserved for used_caves
        while (mustBeExits.Count > 0)
        {
            var exit = Pop(mustBeExits);
            // find multi exit cave
            Cave cave = null;
            foreach (var candidate in caves)
                if (!candidate.IsString && (usedCaves.Contains(candidate) || candidate.Length < entrances.Count - requiredEntrances - 1))
                {
                    cave = candidate;
                    break;
                }
            if (cave == null)
                throw new FillException("entrance shuffle: no more caves left");

            // all caves are sorted so that the last exit is always reachable
            ConnectTwoWay(exit, cave.Last);
            if (cave.Length == 2)
            {
                var entrance = Last(entrances, e => !invalidConnections[exit].Contains(e) && !invalidCaveConnections[cave.Key].Contains(e));
                entrances.Remove(entrance);
                ConnectTwoWay(entrance, cave.Exits[0]);
                if (usedCaves.Contains(cave))
                {
                    requiredEntrances -= 2;
                    usedCaves.Remove(cave);
                }
                if (invalidConnections.Contains(entrance))
                    foreach (var exit2 in invalidConnections[entrance].ToList())
                        invalidConnections[exit2] = Union(invalidConnections[exit2], invalidConnections[exit], invalidCaveConnections[cave.Key]);
            }
            else if (cave.Last == "Spectacle Rock Cave Exit")   // Spectacle rock only has one exit
            {
                var caveEntrances = new List<string>();
                foreach (var caveExit in cave.Exits[..^1])
                {
                    var entrance = Last(entrances, e => !invalidConnections[exit].Contains(e));
                    caveEntrances.Add(entrance);
                    entrances.Remove(entrance);
                    ConnectTwoWay(entrance, caveExit);
                    if (!invalidConnections.Contains(entrance))
                        invalidConnections[exit] = new HashSet<string>();
                }
                if (caveEntrances.All(invalidConnections.Contains))
                {
                    var newInvalid = new HashSet<string>(invalidConnections[caveEntrances[0]]);
                    newInvalid.IntersectWith(invalidConnections[caveEntrances[1]]);
                    foreach (var exit2 in newInvalid)
                        invalidConnections[exit2] = Union(invalidConnections[exit2], invalidConnections[exit]);
                }
            }
            else   // save for later so we can connect to multiple exits
            {
                if (usedCaves.Contains(cave))
                {
                    requiredEntrances -= 1;
                    usedCaves.Remove(cave);
                }
                else
                    requiredEntrances += cave.Length - 1;
                caves.Add(cave.WithoutLast);
                R.Shuffle(caves);
                usedCaves.Add(cave.WithoutLast);
                invalidCaveConnections[cave.WithoutLast.Key] = Union(invalidCaveConnections[cave.Key], invalidConnections[exit]);
            }
            caves.Remove(cave);
        }
        foreach (var cave in usedCaves)
            if (caves.Contains(cave))   // check if we placed multiple entrances from this 3 or 4 exit
            {
                foreach (var caveExit in cave.Exits)
                {
                    var entrance = Last(entrances, e => !invalidCaveConnections[cave.Key].Contains(e));
                    invalidCaveConnections[cave.Key] = new HashSet<string>();
                    entrances.Remove(entrance);
                    ConnectTwoWay(entrance, caveExit);
                }
                caves.Remove(cave);
            }
    }

    // next(e for e in entrances[::-1] if ...)
    private static string Last(List<string> list, Func<string, bool> ok)
    {
        for (int i = list.Count - 1; i >= 0; i--)
            if (ok(list[i]))
                return list[i];
        throw new FillException("entrance shuffle: no entrance left for a must-exit");
    }

    private void ConnectCaves(List<string> lwEntrances, List<string> dwEntrances, List<Cave> caves)
    {
        R.Shuffle(lwEntrances);
        R.Shuffle(dwEntrances);
        R.Shuffle(caves);
        // connect highest exit count caves first, prevent issue where we have 2 or 3 exits across worlds left to fill
        var sorted = caves.OrderByDescending(c => c.IsString ? 1 : c.Length).ToList();   // (a stable sort, as Python's)
        foreach (var cave in sorted)
        {
            var target = R.Below(2) == 1 ? lwEntrances : dwEntrances;
            // check if we can still fit the cave into our target group
            if (target.Count < cave.Length)
                target = target == dwEntrances ? lwEntrances : dwEntrances;   // need to use other set
            foreach (var exit in cave.Exits)
                ConnectTwoWay(Pop(target), exit);
        }
        caves.Clear();   // (the callers count on the list being emptied)
    }

    private void ConnectDoors(List<string> doors, List<string> targets)
    {
        R.Shuffle(doors);
        R.Shuffle(targets);
        int placing = Math.Min(doors.Count, targets.Count);
        foreach (var (door, target) in doors.Zip(targets))
            ConnectEntrance(door, target);
        doors.RemoveRange(0, placing);
        targets.RemoveRange(0, placing);
    }

    private void SkullWoodsShuffle()
    {
        ConnectRandom(new[] { "Skull Woods First Section Hole (East)", "Skull Woods First Section Hole (West)", "Skull Woods First Section Hole (North)", "Skull Woods Second Section Hole" },
                      new[] { "Skull Woods First Section (Left)", "Skull Woods First Section (Right)", "Skull Woods First Section (Top)", "Skull Woods Second Section (Drop)" }, false);
        ConnectRandom(new[] { "Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)" },
                      new[] { "Skull Woods First Section Exit", "Skull Woods Second Section Exit (East)", "Skull Woods Second Section Exit (West)" }, true);
    }

    private void SimpleShuffleDungeons()
    {
        SkullWoodsShuffle();

        var dungeonEntrances = new List<string> { "Eastern Palace", "Tower of Hera", "Thieves Town", "Skull Woods Final Section", "Palace of Darkness", "Ice Palace", "Misery Mire", "Swamp Palace" };
        var dungeonExits = new List<string> { "Eastern Palace Exit", "Tower of Hera Exit", "Thieves Town Exit", "Skull Woods Final Section Exit", "Palace of Darkness Exit", "Ice Palace Exit", "Misery Mire Exit", "Swamp Palace Exit" };

        if (!Inverted)
        {
            dungeonEntrances.Add("Ganons Tower");   // (shuffle_ganon)
            dungeonExits.Add("Ganons Tower Exit");
        }
        else
        {
            dungeonEntrances.Add("Inverted Agahnims Tower");
            dungeonExits.Add("Inverted Agahnims Tower Exit");
        }

        // shuffle up single entrance dungeons
        ConnectRandom(dungeonEntrances, dungeonExits, true);

        // mix up 4 door dungeons
        var multiDungeons = new List<string> { "Desert", "Turtle Rock" };
        if (Open || Inverted)   // (inverted and shuffle_ganon)
            multiDungeons.Add("Hyrule Castle");
        R.Shuffle(multiDungeons);

        string dpTarget = multiDungeons[0];
        string trTarget = multiDungeons[1];
        // place hyrule castle as intended unless open or inverted (with shuffle_ganon)
        string hcTarget = !Open && !Inverted ? "Hyrule Castle" : multiDungeons[2];

        string aga = Inverted ? "Inverted Ganons Tower" : "Agahnims Tower";   // (the dp / tr branches of both modes)
        if (!Inverted)
        {
            if (hcTarget == "Hyrule Castle")
            {
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Hyrule Castle Entrance (East)", "Hyrule Castle Exit (East)");
                ConnectTwoWay("Hyrule Castle Entrance (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Agahnims Tower", "Agahnims Tower Exit");
            }
            else if (hcTarget == "Desert")
            {
                ConnectTwoWay("Desert Palace Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Desert Palace Entrance (East)", "Hyrule Castle Exit (East)");
                ConnectTwoWay("Desert Palace Entrance (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Desert Palace Entrance (North)", "Agahnims Tower Exit");
            }
            else if (hcTarget == "Turtle Rock")
            {
                ConnectTwoWay("Turtle Rock", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Turtle Rock Isolated Ledge Entrance", "Hyrule Castle Exit (East)");
                ConnectTwoWay("Dark Death Mountain Ledge (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Dark Death Mountain Ledge (East)", "Agahnims Tower Exit");
            }
        }
        else
        {
            if (hcTarget == "Hyrule Castle")
            {
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Hyrule Castle Entrance (East)", "Hyrule Castle Exit (East)");
                ConnectTwoWay("Hyrule Castle Entrance (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Inverted Ganons Tower", "Inverted Ganons Tower Exit");
            }
            else if (hcTarget == "Desert")
            {
                ConnectTwoWay("Desert Palace Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Desert Palace Entrance (East)", "Hyrule Castle Exit (East)");
                ConnectTwoWay("Desert Palace Entrance (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Desert Palace Entrance (North)", "Inverted Ganons Tower Exit");
            }
            else if (hcTarget == "Turtle Rock")
            {
                ConnectTwoWay("Turtle Rock", "Hyrule Castle Exit (South)");
                ConnectTwoWay("Turtle Rock Isolated Ledge Entrance", "Inverted Ganons Tower Exit");
                ConnectTwoWay("Dark Death Mountain Ledge (West)", "Hyrule Castle Exit (West)");
                ConnectTwoWay("Dark Death Mountain Ledge (East)", "Hyrule Castle Exit (East)");
            }
        }

        if (dpTarget == "Hyrule Castle")
        {
            ConnectTwoWay("Hyrule Castle Entrance (South)", "Desert Palace Exit (South)");
            ConnectTwoWay("Hyrule Castle Entrance (East)", "Desert Palace Exit (East)");
            ConnectTwoWay("Hyrule Castle Entrance (West)", "Desert Palace Exit (West)");
            ConnectTwoWay(aga, "Desert Palace Exit (North)");
        }
        else if (dpTarget == "Desert")
        {
            ConnectTwoWay("Desert Palace Entrance (South)", "Desert Palace Exit (South)");
            ConnectTwoWay("Desert Palace Entrance (East)", "Desert Palace Exit (East)");
            ConnectTwoWay("Desert Palace Entrance (West)", "Desert Palace Exit (West)");
            ConnectTwoWay("Desert Palace Entrance (North)", "Desert Palace Exit (North)");
        }
        else if (dpTarget == "Turtle Rock")
        {
            ConnectTwoWay("Turtle Rock", "Desert Palace Exit (South)");
            ConnectTwoWay("Turtle Rock Isolated Ledge Entrance", "Desert Palace Exit (East)");
            ConnectTwoWay("Dark Death Mountain Ledge (West)", "Desert Palace Exit (West)");
            ConnectTwoWay("Dark Death Mountain Ledge (East)", "Desert Palace Exit (North)");
        }

        if (trTarget == "Hyrule Castle")
        {
            ConnectTwoWay("Hyrule Castle Entrance (South)", "Turtle Rock Exit (Front)");
            ConnectTwoWay("Hyrule Castle Entrance (East)", "Turtle Rock Ledge Exit (East)");
            ConnectTwoWay("Hyrule Castle Entrance (West)", "Turtle Rock Ledge Exit (West)");
            ConnectTwoWay(aga, "Turtle Rock Isolated Ledge Exit");
        }
        else if (trTarget == "Desert")
        {
            ConnectTwoWay("Desert Palace Entrance (South)", "Turtle Rock Exit (Front)");
            ConnectTwoWay("Desert Palace Entrance (North)", "Turtle Rock Ledge Exit (East)");
            ConnectTwoWay("Desert Palace Entrance (West)", "Turtle Rock Ledge Exit (West)");
            ConnectTwoWay("Desert Palace Entrance (East)", "Turtle Rock Isolated Ledge Exit");
        }
        else if (trTarget == "Turtle Rock")
        {
            ConnectTwoWay("Turtle Rock", "Turtle Rock Exit (Front)");
            ConnectTwoWay("Turtle Rock Isolated Ledge Entrance", "Turtle Rock Isolated Ledge Exit");
            ConnectTwoWay("Dark Death Mountain Ledge (West)", "Turtle Rock Ledge Exit (West)");
            ConnectTwoWay("Dark Death Mountain Ledge (East)", "Turtle Rock Ledge Exit (East)");
        }
    }

    // unbias_some_entrances: the exits of the caves held as lists in a random order (Turtle Rock's east ledge first)
    private (List<Cave> Dungeon, List<Cave> Caves, List<Cave> OldManHouse, List<Cave> ThreeExits) UnbiasSomeEntrances(
        Cave[] dungeonBase)
    {
        List<Cave> ShuffleLists(IEnumerable<Cave> ls) =>
            ls.Select(c => c.IsList ? new Cave(R.Sample(c.Exits, c.Length).ToArray(), false, true) : c).ToList();

        var dungeon = ShuffleLists(dungeonBase);
        var caves = ShuffleLists(EntranceData.Cave_Exits_Base);
        var oldMan = ShuffleLists(EntranceData.Old_Man_House_Base);
        var three = ShuffleLists(EntranceData.Cave_Three_Exits_Base);

        // paradox fixup
        if (three[1].Exits[0] == "Paradox Cave Exit (Bottom)")
        {
            int i = 1 + R.Below(2);
            var e = three[1].Exits.ToArray();
            e[0] = e[i];
            e[i] = "Paradox Cave Exit (Bottom)";
            three[1] = new Cave(e, false, three[1].IsList);
        }

        // TR fixup
        var tr = dungeon[^1].Exits;
        int k = Array.IndexOf(tr, "Turtle Rock Ledge Exit (East)");
        if (k < 0)
            throw new InvalidOperationException("TR entrance shuffle fixup didn't happen");
        if (k != 0)
        {
            tr[k] = tr[0];
            tr[0] = "Turtle Rock Ledge Exit (East)";
        }

        // tuplize_lists_in_list
        List<Cave> Tuples(List<Cave> ls) => ls.Select(c => c.IsList ? new Cave(c.Exits, false, false) : c).ToList();
        return (Tuples(dungeon), Tuples(caves), Tuples(oldMan), Tuples(three));
    }

    // ---- link_entrances -----------------------------------------------------------------------------------------
    private void LinkEntrances()
    {
        ConnectTwoWay("Links House", "Links House Exit");   // (never shuffled)
        ConnectExit("Chris Houlihan Room Exit", "Links House");   // (always where Link's house is)

        // (as in the game: no random numbers drawn)
        var (dungeonExitsBase, caveExits, oldManHouseBase, caveThreeExits) = Shuffle == 0 ? default : UnbiasSomeEntrances(EntranceData.Dungeon_Exits_Base);

        // setup mandatory connections
        foreach (var (exit, region) in WorldData.Mandatory)
            ConnectSimple(exit, region);

        if (Shuffle == 0)
        {
            // if we do not shuffle, set default connections
            foreach (var (exit, region) in WorldData.Default)
                ConnectSimple(exit, region);
            foreach (var (exit, region) in WorldData.DefaultDungeon)
                ConnectSimple(exit, region);
        }
        else if (Shuffle == Simple)
        {
            SimpleShuffleDungeons();

            var oldManEntrances = EntranceData.Old_Man_Entrances.ToList();
            var caves = caveExits.ToList();
            var threeExitCaves = caveThreeExits.ToList();

            var singleDoors = EntranceData.Single_Cave_Doors.ToList();
            var bombShopDoors = EntranceData.Bomb_Shop_Single_Cave_Doors.ToList();
            var blacksmithDoors = EntranceData.Blacksmith_Single_Cave_Doors.ToList();
            var doorTargets = EntranceData.Single_Cave_Targets.ToList();

            // we shuffle all 2 entrance caves as pairs as a start
            // start with the ones that need to be directed
            var twoDoorCaves = EntranceData.Two_Door_Caves_Directional.ToList();
            R.Shuffle(twoDoorCaves);
            R.Shuffle(caves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = Pop(twoDoorCaves);
                var c = Pop(caves);
                ConnectTwoWay(entrance1, c.Exits[0]);
                ConnectTwoWay(entrance2, c.Exits[1]);
            }

            // now the remaining pairs
            twoDoorCaves = EntranceData.Two_Door_Caves.ToList();
            R.Shuffle(twoDoorCaves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = Pop(twoDoorCaves);
                var c = Pop(caves);
                ConnectTwoWay(entrance1, c.Exits[0]);
                ConnectTwoWay(entrance2, c.Exits[1]);
            }

            // at this point only Light World death mountain entrances remain
            // place old man, has limited options
            var remainingEntrances = new List<string> { "Old Man Cave (West)", "Old Man House (Bottom)", "Death Mountain Return Cave (West)", "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Paradox Cave (Top)",
                                                        "Fairy Ascension Cave (Bottom)", "Fairy Ascension Cave (Top)", "Spiral Cave", "Spiral Cave (Bottom)" };
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            remainingEntrances.AddRange(oldManEntrances);
            R.Shuffle(remainingEntrances);
            var oldManEntrance = Pop(remainingEntrances);
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");

            // add old man house to ensure it is always somewhere on light death mountain
            caves.AddRange(oldManHouseBase);
            caves.AddRange(threeExitCaves);

            // connect rest
            ConnectCaves(remainingEntrances, new List<string>(), caves);

            // scramble holes
            ScrambleHoles();

            // place blacksmith, has limited options
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Big Bomb Shop");
            singleDoors.AddRange(bombShopDoors);

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            // place remaining doors
            ConnectDoors(singleDoors, doorTargets);
        }
        else if (Shuffle == Restricted)
        {
            SimpleShuffleDungeons();

            var lwEntrances = Cat(EntranceData.LW_Entrances, EntranceData.LW_Single_Cave_Doors, EntranceData.Old_Man_Entrances);
            var dwEntrances = Cat(EntranceData.DW_Entrances, EntranceData.DW_Single_Cave_Doors);
            var dwMustExits = EntranceData.DW_Entrances_Must_Exit.ToList();
            var oldManEntrances = EntranceData.Old_Man_Entrances.ToList();
            var caves = Cat(caveExits, caveThreeExits);

            var bombShopDoors = Cat(EntranceData.Bomb_Shop_Single_Cave_Doors, EntranceData.Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Single_Cave_Targets.ToList();

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            // in restricted, the only mandatory exits are in dark world
            ConnectMandatoryExits(dwEntrances, caves, dwMustExits);

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(lwEntrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            Remove(lwEntrances, oldManExit);

            // place blacksmith, has limited options
            var allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            lwEntrances.Remove(blacksmithHut);
            dwEntrances.Remove(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Big Bomb Shop");
            lwEntrances.Remove(bombShop);
            dwEntrances.Remove(bombShop);

            // place the old man cave's entrance somewhere in the light world
            R.Shuffle(lwEntrances);
            var oldManEntrance = Pop(lwEntrances);
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");

            // place Old Man House in Light World
            ConnectCaves(lwEntrances, new List<string>(), oldManHouseBase.ToList());   // (a copy: the list is emptied)

            // now scramble the rest
            ConnectCaves(lwEntrances, dwEntrances, caves);

            // scramble holes
            ScrambleHoles();

            var doors = Cat(lwEntrances, dwEntrances);

            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else if (Shuffle == Full)
        {
            SkullWoodsShuffle();

            var lwEntrances = Cat(EntranceData.LW_Entrances, EntranceData.LW_Dungeon_Entrances, EntranceData.LW_Single_Cave_Doors, EntranceData.Old_Man_Entrances);
            var dwEntrances = Cat(EntranceData.DW_Entrances, EntranceData.DW_Dungeon_Entrances, EntranceData.DW_Single_Cave_Doors);
            var dwMustExits = Cat(EntranceData.DW_Entrances_Must_Exit, EntranceData.DW_Dungeon_Entrances_Must_Exit);
            var lwMustExits = EntranceData.LW_Dungeon_Entrances_Must_Exit.ToList();
            var oldManEntrances = Cat(EntranceData.Old_Man_Entrances, new[] { "Tower of Hera" });
            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits);
            var bombShopDoors = Cat(EntranceData.Bomb_Shop_Single_Cave_Doors, EntranceData.Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Single_Cave_Targets.ToList();
            var oldManHouse = oldManHouseBase.ToList();

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            if (Standard)
                // must connect front of hyrule castle to do escape
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                caves.Add(new Cave(R.Sample(new[] { "Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, 3).ToArray(), false, false));
                lwEntrances.Add("Hyrule Castle Entrance (South)");
            }

            // (shuffle_ganon)
            dwEntrances.Add("Ganons Tower");
            caves.Add(Str("Ganons Tower Exit"));

            // we randomize which world requirements we fulfill first so we get better dungeon distribution
            // we also place the Old Man House at this time to make sure he can be connected to the desert one way
            if (R.Below(2) == 0)
            {
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))   // if the cave wasn't placed we get here
                    ConnectCaves(lwEntrances, new List<string>(), oldManHouse);
                ConnectMandatoryExits(dwEntrances, caves, dwMustExits);
            }
            else
            {
                ConnectMandatoryExits(dwEntrances, caves, dwMustExits);
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))   // if the cave wasn't placed we get here
                    ConnectCaves(lwEntrances, new List<string>(), oldManHouse);
            }
            if (Standard)
                // rest of hyrule castle must be in light world
                ConnectCaves(lwEntrances, new List<string>(), new List<Cave> { new(new[] { "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, false, false) });

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(lwEntrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            Remove(lwEntrances, oldManExit);

            // place blacksmith, has limited options
            var allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            lwEntrances.Remove(blacksmithHut);
            dwEntrances.Remove(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Big Bomb Shop");
            lwEntrances.Remove(bombShop);
            dwEntrances.Remove(bombShop);

            // place the old man cave's entrance somewhere in the light world
            var oldManEntrance = Pop(lwEntrances);
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");

            // now scramble the rest
            ConnectCaves(lwEntrances, dwEntrances, caves);

            // scramble holes
            ScrambleHoles();

            var doors = Cat(lwEntrances, dwEntrances);

            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else if (Shuffle == Crossed)
        {
            SkullWoodsShuffle();

            var entrances = Cat(EntranceData.LW_Entrances, EntranceData.LW_Dungeon_Entrances, EntranceData.LW_Single_Cave_Doors, EntranceData.Old_Man_Entrances,
                                EntranceData.DW_Entrances, EntranceData.DW_Dungeon_Entrances, EntranceData.DW_Single_Cave_Doors);
            var mustExits = Cat(EntranceData.DW_Entrances_Must_Exit, EntranceData.DW_Dungeon_Entrances_Must_Exit, EntranceData.LW_Dungeon_Entrances_Must_Exit);

            var oldManEntrances = Cat(EntranceData.Old_Man_Entrances, new[] { "Tower of Hera" });
            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits, oldManHouseBase);
            var bombShopDoors = Cat(EntranceData.Bomb_Shop_Single_Cave_Doors, EntranceData.Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Single_Cave_Targets.ToList();

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            if (Standard)
                // must connect front of hyrule castle to do escape
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                caves.Add(new Cave(R.Sample(new[] { "Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, 3).ToArray(), false, false));
                entrances.Add("Hyrule Castle Entrance (South)");
            }

            // (shuffle_ganon)
            entrances.Add("Ganons Tower");
            caves.Add(Str("Ganons Tower Exit"));

            // place must-exit caves
            ConnectMandatoryExits(entrances, caves, mustExits);

            if (Standard)
                // rest of hyrule castle must be dealt with
                ConnectCaves(entrances, new List<string>(), new List<Cave> { new(new[] { "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, false, false) });

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(entrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            Remove(entrances, oldManExit);

            // place blacksmith, has limited options
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(entrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            Remove(entrances, blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(entrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Big Bomb Shop");
            Remove(entrances, bombShop);

            // place the old man cave's entrance somewhere
            R.Shuffle(entrances);
            var oldManEntrance = Pop(entrances);
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");

            // now scramble the rest
            ConnectCaves(entrances, new List<string>(), caves);

            // scramble holes
            ScrambleHoles();

            // place remaining doors
            ConnectDoors(entrances, doorTargets);
        }
        else if (Shuffle == Insanity)
        {
            var entrances = Cat(EntranceData.LW_Entrances, EntranceData.LW_Dungeon_Entrances, EntranceData.DW_Entrances, EntranceData.DW_Dungeon_Entrances, EntranceData.Old_Man_Entrances,
                new[] { "Skull Woods Second Section Door (East)", "Skull Woods First Section Door", "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave" });
            var entrancesMustExits = Cat(EntranceData.DW_Entrances_Must_Exit, EntranceData.DW_Dungeon_Entrances_Must_Exit, EntranceData.LW_Dungeon_Entrances_Must_Exit,
                new[] { "Skull Woods Second Section Door (West)" });

            var doors = Cat(EntranceData.LW_Entrances, EntranceData.LW_Dungeon_Entrances, EntranceData.LW_Dungeon_Entrances_Must_Exit,
                new[] { "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave" }, EntranceData.Old_Man_Entrances,
                EntranceData.DW_Entrances, EntranceData.DW_Dungeon_Entrances, EntranceData.DW_Entrances_Must_Exit, EntranceData.DW_Dungeon_Entrances_Must_Exit,
                new[] { "Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)" },
                EntranceData.LW_Single_Cave_Doors, EntranceData.DW_Single_Cave_Doors);

            // the doors the bomb shop can be behind: those the rules know the big bomb's way from
            var bombShopDoors = Cat(EntranceData.Bomb_Shop_Single_Cave_Doors, EntranceData.Bomb_Shop_Multi_Cave_Doors,
                new[] { "Desert Palace Entrance (East)", "Turtle Rock Isolated Ledge Entrance", "Bumper Cave (Top)", "Hookshot Cave Back Entrance" });
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Single_Cave_Targets.ToList();

            R.Shuffle(doors);

            var oldManEntrances = Cat(EntranceData.Old_Man_Entrances, new[] { "Tower of Hera" });

            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits,
                new[] { "Old Man House Exit (Bottom)", "Old Man House Exit (Top)", "Skull Woods First Section Exit", "Skull Woods Second Section Exit (East)", "Skull Woods Second Section Exit (West)",
                        "Kakariko Well Exit", "Bat Cave Exit", "North Fairy Cave Exit", "Lost Woods Hideout Exit", "Lumberjack Tree Exit", "Sanctuary Exit" }.Select(Str));

            // shuffle up holes
            var holeEntrances = new List<string> { "Kakariko Well Drop", "Bat Cave Drop", "North Fairy Cave Drop", "Lost Woods Hideout Drop", "Lumberjack Tree Tree", "Sanctuary Grave",
                "Skull Woods First Section Hole (East)", "Skull Woods First Section Hole (West)", "Skull Woods First Section Hole (North)", "Skull Woods Second Section Hole" };
            var holeTargets = new List<string> { "Kakariko Well (top)", "Bat Cave (right)", "North Fairy Cave", "Lost Woods Hideout (top)", "Lumberjack Tree (top)", "Sewer Drop", "Skull Woods Second Section (Drop)",
                "Skull Woods First Section (Left)", "Skull Woods First Section (Right)", "Skull Woods First Section (Top)" };

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            if (Standard)
            {
                // cannot move uncle cave
                ConnectEntrance("Hyrule Castle Secret Entrance Drop", "Hyrule Castle Secret Entrance");
                ConnectExit("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance Stairs");
                ConnectEntrance("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Exit");
            }
            else
            {
                holeEntrances.Add("Hyrule Castle Secret Entrance Drop");
                holeTargets.Add("Hyrule Castle Secret Entrance");
                doors.Add("Hyrule Castle Secret Entrance Stairs");
                entrances.Add("Hyrule Castle Secret Entrance Stairs");
                caves.Add(Str("Hyrule Castle Secret Entrance Exit"));
            }

            // (shuffle_ganon)
            entrances.Add("Ganons Tower");
            caves.Add(Str("Ganons Tower Exit"));
            caves.Add(Str("Pyramid Exit"));
            holeEntrances.Add("Pyramid Hole");
            holeTargets.Add("Pyramid");
            entrancesMustExits.Add("Pyramid Entrance");
            doors.Add("Ganons Tower");
            doors.Add("Pyramid Entrance");

            R.Shuffle(holeEntrances);
            R.Shuffle(holeTargets);
            R.Shuffle(entrances);

            // fill up holes
            foreach (var hole in holeEntrances)
                ConnectEntrance(hole, Pop(holeTargets));

            // hyrule castle handling
            if (Standard)
            {
                // must connect front of hyrule castle to do escape
                ConnectEntrance("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectExit("Hyrule Castle Exit (South)", "Hyrule Castle Entrance (South)");
                caves.Add(new Cave(new[] { "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, false, false));
            }
            else
            {
                doors.Add("Hyrule Castle Entrance (South)");
                entrances.Add("Hyrule Castle Entrance (South)");
                caves.Add(new Cave(new[] { "Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, false, false));
            }

            // now let's deal with mandatory reachable stuff
            foreach (var entrance in entrancesMustExits)
                ConnectReachableExit(entrance, caves, doors);

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(entrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            Remove(entrances, oldManExit);

            ConnectExit("Old Man Cave Exit (East)", oldManExit);
            ConnectEntrance(Pop(doors), "Old Man Cave Exit (East)");
            caves.Add(Str("Old Man Cave Exit (West)"));

            // place blacksmith, has limited options
            blacksmithDoors = blacksmithDoors.Where(doors.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            Remove(doors, blacksmithHut);

            // place the bomb shop, which has limited options
            bombShopDoors = bombShopDoors.Where(doors.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Big Bomb Shop");
            Remove(doors, bombShop);

            // handle remaining caves
            foreach (var cave in caves)
                foreach (var exit in cave.Exits)
                {
                    ConnectExit(exit, Pop(entrances));
                    ConnectEntrance(Pop(doors), exit);
                }

            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else
            throw new NotSupportedException($"entrance shuffle {Shuffle}");

        // check for swamp palace fix
        if (W.Exit("Dam").Target.Name != "Dam" || W.Exit("Swamp Palace").Target.Name != "Swamp Palace (Entrance)")
            W.SwampPatchRequired = true;

        // check for potion shop location
        if (W.Exit("Potion Shop").Target.Name != "Potion Shop")
            W.PowderPatchRequired = true;

        // check for ganon location
        if (W.Exit("Pyramid Hole").Target.Name != "Pyramid")
            W.GanonAtPyramid = false;

        // check for Ganon's Tower location
        if (W.Exit("Ganons Tower").Target.Name != "Ganons Tower (Entrance)")
            W.GanonsTowerVanilla = false;
    }

    private static Cave Str(string exit) => new(new[] { exit }, true, false);

    // insanity's extract_reachable_exit and connect_reachable_exit
    private Cave ExtractReachableExit(List<Cave> caveList)
    {
        R.Shuffle(caveList);
        Cave candidate = null;
        foreach (var cave in caveList)
            if (!cave.IsString && cave.Length > 1)
            {
                // special handling: TRock has two entries that we should consider entrance only
                if ((cave.Exits[0] == "Turtle Rock Exit (Front)" || cave.Exits[0] == "Spectacle Rock Cave Exit (Peak)") && cave.Length == 2)
                    continue;
                candidate = cave;
                break;
            }
        if (candidate == null)
            throw new FillException("entrance shuffle: no suitable cave");
        caveList.Remove(candidate);
        return candidate;
    }

    private void ConnectReachableExit(string entrance, List<Cave> caves, List<string> doors)
    {
        var cave = ExtractReachableExit(caves);
        var exit = cave.Last;
        ConnectExit(exit, entrance);
        ConnectEntrance(Pop(doors), exit);
        // rest of cave now is forced to be in this world
        caves.Add(cave.WithoutLast);
    }

    // ---- link_inverted_entrances --------------------------------------------------------------------------------
    // the dark sanctuary behind a door: its exit leads to that door's region
    private void ConnectDarkSanctuary(string sancDoor)
    {
        ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
        W.Connect("Inverted Dark Sanctuary Exit", W.Exit(sancDoor).Parent.Name);
    }

    private string PlaceLinksHouse(IEnumerable<string> candidates)
    {
        var excluded = Cat(EntranceData.Inverted_Dark_Sanctuary_Doors, EntranceData.Isolated_LH_Doors);
        var linksHouseDoors = candidates.Where(i => !excluded.Contains(i)).ToList();
        var linksHouse = R.Pick(linksHouseDoors);
        ConnectTwoWay(linksHouse, "Inverted Links House Exit");
        return linksHouse;
    }

    private void LinkInverted()
    {
        // Link's house shuffled freely, Houlihan set in mandatory_connections
        var (dungeonExitsBase, caveExits, oldManHouseBase, caveThreeExits) = Shuffle == 0 ? default : UnbiasSomeEntrances(EntranceData.Inverted_Dungeon_Exits_Base);

        // setup mandatory connections
        foreach (var (exit, region) in WorldData.InvertedMandatory)
            ConnectSimple(exit, region);

        if (Shuffle == 0)
        {
            // if we do not shuffle, set default connections
            foreach (var (exit, region) in WorldData.InvertedDefault)
                ConnectSimple(exit, region);
            foreach (var (exit, region) in WorldData.InvertedDefaultDungeon)
                ConnectSimple(exit, region);
        }
        else if (Shuffle == Simple)
        {
            SimpleShuffleDungeons();

            var oldManEntrances = EntranceData.Inverted_Old_Man_Entrances.ToList();
            var caves = caveExits.ToList();
            var threeExitCaves = caveThreeExits.ToList();

            var singleDoors = EntranceData.Single_Cave_Doors.ToList();
            var bombShopDoors = EntranceData.Inverted_Bomb_Shop_Single_Cave_Doors.ToList();
            var blacksmithDoors = EntranceData.Blacksmith_Single_Cave_Doors.ToList();
            var doorTargets = EntranceData.Inverted_Single_Cave_Targets.ToList();

            // we shuffle all 2 entrance caves as pairs as a start
            // start with the ones that need to be directed
            var twoDoorCaves = EntranceData.Inverted_Two_Door_Caves_Directional.ToList();
            R.Shuffle(twoDoorCaves);
            R.Shuffle(caves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = Pop(twoDoorCaves);
                var c = Pop(caves);
                ConnectTwoWay(entrance1, c.Exits[0]);
                ConnectTwoWay(entrance2, c.Exits[1]);
            }

            // now the remaining pairs
            twoDoorCaves = EntranceData.Inverted_Two_Door_Caves.ToList();
            R.Shuffle(twoDoorCaves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = Pop(twoDoorCaves);
                var c = Pop(caves);
                ConnectTwoWay(entrance1, c.Exits[0]);
                ConnectTwoWay(entrance2, c.Exits[1]);
            }

            // place links house
            var linksHouse = PlaceLinksHouse(Cat(bombShopDoors, blacksmithDoors));
            bombShopDoors.Remove(linksHouse);
            blacksmithDoors.Remove(linksHouse);
            oldManEntrances.Remove(linksHouse);

            // place dark sanc
            var sancDoors = EntranceData.Inverted_Dark_Sanctuary_Doors.Where(bombShopDoors.Contains).ToList();
            var sancDoor = R.Pick(sancDoors);
            Remove(bombShopDoors, sancDoor);
            ConnectDarkSanctuary(sancDoor);

            var lwDmEntrances = new List<string> { "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Paradox Cave (Top)", "Old Man House (Bottom)",
                "Fairy Ascension Cave (Bottom)", "Fairy Ascension Cave (Top)", "Spiral Cave (Bottom)", "Old Man Cave (East)",
                "Death Mountain Return Cave (East)", "Spiral Cave", "Old Man House (Top)", "Spectacle Rock Cave",
                "Spectacle Rock Cave Peak", "Spectacle Rock Cave (Bottom)" };

            // place old man, bumper cave bottom to DDM entrances not in east bottom
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay("Bumper Cave (Bottom)", "Old Man Cave Exit (West)");
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            if (oldManExit == "Spike Cave")
            {
                Remove(bombShopDoors, "Spike Cave");
                bombShopDoors.AddRange(oldManEntrances);
            }

            // add old man house to ensure it is always somewhere on light death mountain
            caves.AddRange(oldManHouseBase);
            caves.AddRange(threeExitCaves);

            // connect rest
            ConnectCaves(lwDmEntrances, new List<string>(), caves);

            // scramble holes
            ScrambleInvertedHoles();

            // place blacksmith, has limited options
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            singleDoors.AddRange(bombShopDoors);

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            // place remaining doors
            ConnectDoors(singleDoors, doorTargets);
        }
        else if (Shuffle == Restricted)
        {
            SimpleShuffleDungeons();

            var lwEntrances = Cat(EntranceData.Inverted_LW_Entrances, EntranceData.Inverted_LW_Single_Cave_Doors);
            var dwEntrances = Cat(EntranceData.Inverted_DW_Entrances, EntranceData.Inverted_DW_Single_Cave_Doors, EntranceData.Inverted_Old_Man_Entrances);
            var lwMustExits = EntranceData.Inverted_LW_Entrances_Must_Exit.ToList();
            var oldManEntrances = EntranceData.Inverted_Old_Man_Entrances.ToList();
            var caves = Cat(caveExits, caveThreeExits, oldManHouseBase);
            var bombShopDoors = Cat(EntranceData.Inverted_Bomb_Shop_Single_Cave_Doors, EntranceData.Inverted_Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Inverted_Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Inverted_Single_Cave_Targets.ToList();

            // place links house
            var linksHouse = PlaceLinksHouse(Cat(lwEntrances, dwEntrances, lwMustExits));
            if (!lwEntrances.Remove(linksHouse) && !dwEntrances.Remove(linksHouse))
                lwMustExits.Remove(linksHouse);

            // place dark sanc
            var sancDoors = EntranceData.Inverted_Dark_Sanctuary_Doors.Where(dwEntrances.Contains).ToList();
            var sancDoor = R.Pick(sancDoors);
            Remove(dwEntrances, sancDoor);
            ConnectDarkSanctuary(sancDoor);

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            // place must exits
            ConnectMandatoryExits(lwEntrances, caves, lwMustExits);

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(dwEntrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            Remove(dwEntrances, oldManExit);

            // place blacksmith, has limited options
            var allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            lwEntrances.Remove(blacksmithHut);
            dwEntrances.Remove(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            lwEntrances.Remove(bombShop);
            dwEntrances.Remove(bombShop);

            // place the old man cave's entrance somewhere in the dark world
            R.Shuffle(dwEntrances);
            var oldManEntrance = Pop(dwEntrances);
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");

            // now scramble the rest
            ConnectCaves(lwEntrances, dwEntrances, caves);

            // scramble holes
            ScrambleInvertedHoles();

            var doors = Cat(lwEntrances, dwEntrances);
            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else if (Shuffle == Full)
        {
            SkullWoodsShuffle();

            var lwEntrances = Cat(EntranceData.Inverted_LW_Entrances, EntranceData.Inverted_LW_Dungeon_Entrances, EntranceData.Inverted_LW_Single_Cave_Doors);
            var dwEntrances = Cat(EntranceData.Inverted_DW_Entrances, EntranceData.Inverted_DW_Dungeon_Entrances, EntranceData.Inverted_DW_Single_Cave_Doors, EntranceData.Inverted_Old_Man_Entrances);
            var lwMustExits = Cat(EntranceData.Inverted_LW_Dungeon_Entrances_Must_Exit, EntranceData.Inverted_LW_Entrances_Must_Exit);
            var oldManEntrances = Cat(EntranceData.Inverted_Old_Man_Entrances, EntranceData.Old_Man_Entrances, new[] { "Inverted Agahnims Tower", "Tower of Hera" });
            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits);
            var bombShopDoors = Cat(EntranceData.Inverted_Bomb_Shop_Single_Cave_Doors, EntranceData.Inverted_Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Inverted_Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Inverted_Single_Cave_Targets.ToList();
            var oldManHouse = oldManHouseBase.ToList();

            // randomize which desert ledge door is a must-exit
            if (R.Below(2) == 0)
            {
                lwMustExits.Add("Desert Palace Entrance (North)");
                lwEntrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                lwMustExits.Add("Desert Palace Entrance (West)");
                lwEntrances.Add("Desert Palace Entrance (North)");
            }

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            lwEntrances.Add("Hyrule Castle Entrance (South)");

            // (shuffle_ganon)
            lwEntrances.Add("Inverted Ganons Tower");
            caves.Add(Str("Inverted Ganons Tower Exit"));
            var hcLedgeEntrances = new List<string> { "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower" };

            // shuffle aga door first. if it's on hc ledge, then one other hc ledge door has to be must_exit
            var agaDoors = Cat(lwEntrances, dwEntrances);
            R.Shuffle(agaDoors);
            var agaDoor = Pop(agaDoors);

            if (hcLedgeEntrances.Contains(agaDoor))
            {
                Remove(lwEntrances, agaDoor);
                Remove(hcLedgeEntrances, agaDoor);

                R.Shuffle(hcLedgeEntrances);
                var hcLedgeMustExit = Pop(hcLedgeEntrances);
                Remove(lwEntrances, hcLedgeMustExit);
                lwMustExits.Add(hcLedgeMustExit);
            }
            else if (lwEntrances.Contains(agaDoor))
                lwEntrances.Remove(agaDoor);
            else
                Remove(dwEntrances, agaDoor);

            ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
            Remove(caves, Str("Inverted Agahnims Tower Exit"));

            // place links house
            var linksHouse = PlaceLinksHouse(Cat(lwEntrances, dwEntrances, lwMustExits));
            lwEntrances.Remove(linksHouse);
            dwEntrances.Remove(linksHouse);
            lwMustExits.Remove(linksHouse);

            // place dark sanc
            var sancDoors = EntranceData.Inverted_Dark_Sanctuary_Doors.Where(dwEntrances.Contains).ToList();
            var sancDoor = R.Pick(sancDoors);
            Remove(dwEntrances, sancDoor);
            ConnectDarkSanctuary(sancDoor);

            // place old man house
            // no dw must exits in inverted, but we randomize whether cave is in light or dark world
            if (R.Below(2) == 0)
            {
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))   // if the cave wasn't placed we get here
                    ConnectCaves(lwEntrances, new List<string>(), oldManHouse);
            }
            else
            {
                ConnectCaves(dwEntrances, new List<string>(), oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
            }

            // put all HC exits in LW in inverted full shuffle
            ConnectCaves(lwEntrances, new List<string>(), new List<Cave> { new(new[] { "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)", "Hyrule Castle Exit (South)" }, false, false) });

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            var dwlw = Cat(dwEntrances, lwEntrances);
            oldManEntrances = oldManEntrances.Where(dwlw.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            string oldManWorld = null;
            if (dwEntrances.Remove(oldManExit))
                oldManWorld = "dark";
            else if (lwEntrances.Remove(oldManExit))
                oldManWorld = "light";

            // place blacksmith, has limited options
            var allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            lwEntrances.Remove(blacksmithHut);
            dwEntrances.Remove(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);

            // place bomb shop, has limited options
            allEntrances = Cat(lwEntrances, dwEntrances);
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(allEntrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            lwEntrances.Remove(bombShop);
            dwEntrances.Remove(bombShop);

            // place the old man cave's entrance somewhere in the same world he'll exit from
            if (oldManWorld == "light")
            {
                R.Shuffle(lwEntrances);
                ConnectTwoWay(Pop(lwEntrances), "Old Man Cave Exit (West)");
            }
            else if (oldManWorld == "dark")
            {
                R.Shuffle(dwEntrances);
                ConnectTwoWay(Pop(dwEntrances), "Old Man Cave Exit (West)");
            }

            // now scramble the rest
            ConnectCaves(lwEntrances, dwEntrances, caves);

            // scramble holes
            ScrambleInvertedHoles();

            var doors = Cat(lwEntrances, dwEntrances);

            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else if (Shuffle == Crossed)
        {
            SkullWoodsShuffle();

            var entrances = Cat(EntranceData.Inverted_LW_Entrances, EntranceData.Inverted_LW_Dungeon_Entrances, EntranceData.Inverted_LW_Single_Cave_Doors, EntranceData.Inverted_Old_Man_Entrances,
                                EntranceData.Inverted_DW_Entrances, EntranceData.Inverted_DW_Dungeon_Entrances, EntranceData.Inverted_DW_Single_Cave_Doors);
            var mustExits = Cat(EntranceData.Inverted_LW_Entrances_Must_Exit, EntranceData.Inverted_LW_Dungeon_Entrances_Must_Exit);

            var oldManEntrances = Cat(EntranceData.Inverted_Old_Man_Entrances, EntranceData.Old_Man_Entrances, new[] { "Inverted Agahnims Tower", "Tower of Hera" });
            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits, oldManHouseBase);
            var bombShopDoors = Cat(EntranceData.Inverted_Bomb_Shop_Single_Cave_Doors, EntranceData.Inverted_Bomb_Shop_Multi_Cave_Doors);
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Inverted_Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Inverted_Single_Cave_Targets.ToList();

            // randomize which desert ledge door is a must-exit
            if (R.Below(2) == 0)
            {
                mustExits.Add("Desert Palace Entrance (North)");
                entrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                mustExits.Add("Desert Palace Entrance (West)");
                entrances.Add("Desert Palace Entrance (North)");
            }

            caves.Add(new Cave(R.Sample(new[] { "Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, 3).ToArray(), false, false));
            entrances.Add("Hyrule Castle Entrance (South)");

            // (shuffle_ganon)
            entrances.Add("Inverted Ganons Tower");
            caves.Add(Str("Inverted Ganons Tower Exit"));
            var hcLedgeEntrances = new List<string> { "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower" };

            // shuffle aga door. if it's on hc ledge, then one other hc ledge door has to be must_exit
            var agaDoor = R.Pick(entrances.ToList());

            if (hcLedgeEntrances.Contains(agaDoor))
            {
                Remove(hcLedgeEntrances, agaDoor);

                R.Shuffle(hcLedgeEntrances);
                var hcLedgeMustExit = Pop(hcLedgeEntrances);
                Remove(entrances, hcLedgeMustExit);
                mustExits.Add(hcLedgeMustExit);
            }

            Remove(entrances, agaDoor);
            ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
            Remove(caves, Str("Inverted Agahnims Tower Exit"));

            // place links house
            var linksHouse = PlaceLinksHouse(Cat(entrances, mustExits));
            if (!entrances.Remove(linksHouse))
                mustExits.Remove(linksHouse);

            // place dark sanc
            var sancDoors = EntranceData.Inverted_Dark_Sanctuary_Doors.Where(entrances.Contains).ToList();
            var sancDoor = R.Pick(sancDoors);
            Remove(entrances, sancDoor);
            ConnectDarkSanctuary(sancDoor);

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            // place must-exit caves
            ConnectMandatoryExits(entrances, caves, mustExits);

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(entrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            Remove(entrances, oldManExit);

            // place blacksmith, has limited options
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            blacksmithDoors = blacksmithDoors.Where(entrances.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            Remove(entrances, blacksmithHut);

            // place bomb shop, has limited options
            // cannot place it anywhere already taken (or that are otherwise not eligible for placement)
            bombShopDoors = bombShopDoors.Where(entrances.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            Remove(entrances, bombShop);

            // place the old man cave's entrance somewhere
            R.Shuffle(entrances);
            ConnectTwoWay(Pop(entrances), "Old Man Cave Exit (West)");

            // now scramble the rest
            ConnectCaves(entrances, new List<string>(), caves);

            // scramble holes
            ScrambleInvertedHoles();

            // place remaining doors
            ConnectDoors(entrances, doorTargets);
        }
        else if (Shuffle == Insanity)
        {
            var entrances = Cat(EntranceData.Inverted_LW_Entrances, EntranceData.Inverted_LW_Dungeon_Entrances, EntranceData.Inverted_DW_Entrances, EntranceData.Inverted_DW_Dungeon_Entrances,
                EntranceData.Inverted_Old_Man_Entrances, EntranceData.Old_Man_Entrances,
                new[] { "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)", "Skull Woods First Section Door", "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave",
                        "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave", "Hyrule Castle Entrance (South)" });
            var entrancesMustExits = Cat(EntranceData.Inverted_LW_Entrances_Must_Exit, EntranceData.Inverted_LW_Dungeon_Entrances_Must_Exit);

            var doors = Cat(EntranceData.Inverted_LW_Entrances, EntranceData.Inverted_LW_Dungeon_Entrances, EntranceData.Inverted_LW_Entrances_Must_Exit, EntranceData.Inverted_LW_Dungeon_Entrances_Must_Exit,
                new[] { "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave", "Hyrule Castle Secret Entrance Stairs" },
                EntranceData.Inverted_Old_Man_Entrances, EntranceData.Inverted_DW_Entrances, EntranceData.Inverted_DW_Dungeon_Entrances,
                new[] { "Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)" },
                EntranceData.Inverted_LW_Single_Cave_Doors, EntranceData.Inverted_DW_Single_Cave_Doors, new[] { "Desert Palace Entrance (West)", "Desert Palace Entrance (North)" });

            // randomize which desert ledge door is a must-exit
            if (R.Below(2) == 0)
            {
                entrancesMustExits.Add("Desert Palace Entrance (North)");
                entrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                entrancesMustExits.Add("Desert Palace Entrance (West)");
                entrances.Add("Desert Palace Entrance (North)");
            }

            // the doors the bomb shop can be behind: those the rules know the big bomb's way from
            var bombShopDoors = Cat(EntranceData.Inverted_Bomb_Shop_Single_Cave_Doors, EntranceData.Inverted_Bomb_Shop_Multi_Cave_Doors,
                new[] { "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance" });
            var blacksmithDoors = Cat(EntranceData.Blacksmith_Single_Cave_Doors, EntranceData.Inverted_Blacksmith_Multi_Cave_Doors);
            var doorTargets = EntranceData.Inverted_Single_Cave_Targets.ToList();

            R.Shuffle(doors);

            var oldManEntrances = Cat(EntranceData.Inverted_Old_Man_Entrances, EntranceData.Old_Man_Entrances, new[] { "Tower of Hera", "Inverted Agahnims Tower" });

            var caves = Cat(caveExits, dungeonExitsBase, caveThreeExits,
                new[] { "Old Man House Exit (Bottom)", "Old Man House Exit (Top)", "Skull Woods First Section Exit", "Skull Woods Second Section Exit (East)", "Skull Woods Second Section Exit (West)",
                        "Kakariko Well Exit", "Bat Cave Exit", "North Fairy Cave Exit", "Lost Woods Hideout Exit", "Lumberjack Tree Exit", "Sanctuary Exit" }.Select(Str));

            // shuffle up holes
            var holeEntrances = new List<string> { "Kakariko Well Drop", "Bat Cave Drop", "North Fairy Cave Drop", "Lost Woods Hideout Drop", "Lumberjack Tree Tree", "Sanctuary Grave",
                "Skull Woods First Section Hole (East)", "Skull Woods First Section Hole (West)", "Skull Woods First Section Hole (North)", "Skull Woods Second Section Hole" };
            var holeTargets = new List<string> { "Kakariko Well (top)", "Bat Cave (right)", "North Fairy Cave", "Lost Woods Hideout (top)", "Lumberjack Tree (top)", "Sewer Drop", "Skull Woods Second Section (Drop)",
                "Skull Woods First Section (Left)", "Skull Woods First Section (Right)", "Skull Woods First Section (Top)" };

            // the tavern's back door is never shuffled
            ConnectDoors(new List<string> { "Tavern North" }, new List<string> { "Tavern" });

            holeEntrances.Add("Hyrule Castle Secret Entrance Drop");
            holeTargets.Add("Hyrule Castle Secret Entrance");
            entrances.Add("Hyrule Castle Secret Entrance Stairs");
            caves.Add(Str("Hyrule Castle Secret Entrance Exit"));

            // (shuffle_ganon)
            entrances.Add("Inverted Ganons Tower");
            caves.Add(Str("Inverted Ganons Tower Exit"));
            caves.Add(Str("Pyramid Exit"));
            holeEntrances.Add("Inverted Pyramid Hole");
            holeTargets.Add("Pyramid");
            doors.Add("Inverted Ganons Tower");
            doors.Add("Inverted Pyramid Entrance");

            R.Shuffle(holeEntrances);
            R.Shuffle(holeTargets);
            R.Shuffle(entrances);

            // fill up holes
            foreach (var hole in holeEntrances)
                ConnectEntrance(hole, Pop(holeTargets));

            doors.Add("Hyrule Castle Entrance (South)");
            caves.Add(new Cave(new[] { "Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)" }, false, false));

            // place links house and dark sanc
            var linksHouse = PlaceLinksHouse(Cat(entrances, entrancesMustExits));
            if (!entrances.Remove(linksHouse))
                entrancesMustExits.Remove(linksHouse);
            Remove(doors, linksHouse);

            var sancDoors = EntranceData.Inverted_Dark_Sanctuary_Doors.Where(entrances.Contains).ToList();
            var sancDoor = R.Pick(sancDoors);
            Remove(entrances, sancDoor);
            Remove(doors, sancDoor);
            ConnectDarkSanctuary(sancDoor);

            // connect mandatory exits
            foreach (var entrance in entrancesMustExits)
                ConnectReachableExit(entrance, caves, doors);

            // place old man, has limited options
            // exit has to come from specific set of doors, the entrance is free to move about
            oldManEntrances = oldManEntrances.Where(entrances.Contains).ToList();
            R.Shuffle(oldManEntrances);
            var oldManExit = Pop(oldManEntrances);
            Remove(entrances, oldManExit);

            ConnectExit("Old Man Cave Exit (East)", oldManExit);
            ConnectEntrance(Pop(doors), "Old Man Cave Exit (East)");
            caves.Add(Str("Old Man Cave Exit (West)"));

            // place blacksmith, has limited options
            blacksmithDoors = blacksmithDoors.Where(doors.Contains).ToList();
            R.Shuffle(blacksmithDoors);
            var blacksmithHut = Pop(blacksmithDoors);
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            Remove(doors, blacksmithHut);

            // place the bomb shop, which has limited options
            bombShopDoors = bombShopDoors.Where(doors.Contains).ToList();
            R.Shuffle(bombShopDoors);
            var bombShop = Pop(bombShopDoors);
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            Remove(doors, bombShop);

            // handle remaining caves
            foreach (var cave in caves)
                foreach (var exit in cave.Exits)
                {
                    ConnectExit(exit, Pop(entrances));
                    ConnectEntrance(Pop(doors), exit);
                }

            // place remaining doors
            ConnectDoors(doors, doorTargets);
        }
        else
            throw new NotSupportedException($"entrance shuffle {Shuffle}");

        // patch swamp drain
        if (W.Exit("Dam").Target.Name != "Dam" || W.Exit("Swamp Palace").Target.Name != "Swamp Palace (Entrance)")
            W.SwampPatchRequired = true;

        // check for potion shop location
        if (W.Exit("Potion Shop").Target.Name != "Potion Shop")
            W.PowderPatchRequired = true;

        // check for ganon location
        if (W.Exit("Inverted Pyramid Hole").Target.Name != "Pyramid")
            W.GanonAtPyramid = false;

        // check for Ganon's Tower location
        if (W.Exit("Inverted Ganons Tower").Target.Name != "Ganons Tower (Entrance)")
            W.GanonsTowerVanilla = false;
    }
}
