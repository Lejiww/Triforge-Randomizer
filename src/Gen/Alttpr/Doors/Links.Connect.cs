// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>Decides where each way in leads, and where one comes out again.</summary>
internal sealed partial class Links(World world, Draws draws)
{
    /// <summary>For the seed's log: each way that was connected, one line for a way in and the way out of it when they go together.</summary>
    public List<(string Entrance, string Exit, string Direction)> Log { get; } = new();

    private void Write(string entrance, string exit, string direction)
    {
        int at = Log.FindIndex(l => l.Entrance == entrance && l.Direction == direction);
        if (at < 0)
            Log.Add((entrance, exit, direction));
        else
            Log[at] = (entrance, exit, direction);
    }

    private void ConnectSimple(string exit, string region) => world.Entrance(exit).Connect(world.Region(region));

    /// <summary>The ways that no seed moves.</summary>
    public void ConnectFixed()
    {
        foreach (var (exit, region) in world.Mode == "inverted" ? Doors.InvertedMandatoryConnections : Doors.MandatoryConnections)
            ConnectSimple(exit, region);
    }

    /// <summary>A door or a hole leads to a region, or to where a way out is.</summary>
    private void ConnectEntrance(string entranceName, string exitName)
    {
        var entrance = world.Entrance(entranceName);
        var exit = world.HasRegion(exitName) ? null : world.Entrance(exitName);
        var region = exit?.ParentRegion ?? world.Region(exitName);
        ConnectEntrance(entrance, region, exit);
    }

    public void ConnectEntrance(Entrance entrance, Region region, Entrance exit = null)
    {
        entrance.Disconnect();
        string name = exit?.Name ?? region.Name;
        entrance.Connect(region, Doors.DoorAddresses[entrance.Name], target: Doors.ExitIds.TryGetValue(name, out var ids) ? ids.Room : null);
        Write(entrance.Name, name, "entrance");
    }

    private void ConnectExit(string exitName, string entranceName)
    {
        var (entrance, exit) = (world.Entrance(entranceName), world.Entrance(exitName));
        exit.Disconnect();
        exit.Connect(entrance.ParentRegion, comesOut: Doors.DoorAddresses[entranceName].Out, target: Doors.ExitIds[exitName].Way);
        Write(entranceName, exitName, "exit");
    }

    private void ConnectTwoWay(string entranceName, string exitName)
    {
        var (entrance, exit) = (world.Entrance(entranceName), world.Entrance(exitName));
        entrance.Disconnect();
        exit.Disconnect();
        var (door, (room, way)) = (Doors.DoorAddresses[entranceName], Doors.ExitIds[exitName]);
        entrance.Connect(exit.ParentRegion, door, target: room);
        exit.Connect(entrance.ParentRegion, comesOut: door.Out, target: way);
        Write(entranceName, exitName, "both");
    }

    private void ConnectRandom(IReadOnlyList<string> exits, IEnumerable<string> targets, bool twoWay = false)
    {
        var drawn = targets.ToList();
        draws.Shuffle(drawn);
        for (int i = 0; i < exits.Count; i++)
            if (twoWay)
                ConnectTwoWay(exits[i], drawn[i]);
            else
                ConnectEntrance(exits[i], drawn[i]);
    }

    private void ConnectDoors(List<string> doors, List<string> targets)
    {
        draws.Shuffle(doors);
        draws.Shuffle(targets);
        while (doors.Count > 0)
            ConnectEntrance(doors.Pop(), targets.Pop());
    }

    /// <summary>The caves of most ways out first, each on one side of the world.</summary>
    private void ConnectCaves(List<string> light, List<string> dark, List<Cave> caves)
    {
        draws.Shuffle(light);
        draws.Shuffle(dark);
        draws.Shuffle(caves);
        while (caves.Count > 0)
        {
            int at = 0;
            for (int i = 1; i < caves.Count; i++)
                if (caves[i].Count > caves[at].Count)
                    at = i;
            var cave = caves[at];
            caves.RemoveAt(at);
            var side = draws.Between(0, 1) == 0 ? light : dark;
            if (side.Count < cave.Count)
                side = ReferenceEquals(side, dark) ? light : dark;
            foreach (string exit in cave)
                ConnectTwoWay(side.Pop(), exit);
        }
    }

    /// <summary>The ways in that lead nowhere else once taken: a cave must come out of each, and be entered from somewhere else.</summary>
    private void ConnectMandatoryExits(List<string> entrances, List<Cave> caves, List<string> mustBeExits)
    {
        draws.Shuffle(entrances);
        draws.Shuffle(caves);
        var invalid = (world.Mode == "inverted" ? Doors.InvertedMustExitInvalidConnections : Doors.MustExitInvalidConnections).ToDictionary(p => p.Key, p => p.Value.ToHashSet());
        var invalidOfCave = new Dictionary<Cave, HashSet<string>>();
        // (asked about, a way in is known from then on)
        HashSet<string> Invalid(string entrance) => invalid.TryGetValue(entrance, out var set) ? set : invalid[entrance] = [];
        HashSet<string> OfCave(Cave cave) => invalidOfCave.TryGetValue(cave, out var set) ? set : [];
        void Forbid(string entrance, params HashSet<string>[] more) => invalid[entrance] = Invalid(entrance).Concat(more.SelectMany(m => m)).ToHashSet();

        if (world.Mode == "inverted" && invalid.Keys.FirstOrDefault(e => world.Entrance(e).ConnectedRegion == world.Region("Inverted Agahnims Tower")) is { } tower)
            foreach (string exit in Invalid(tower).ToList())
                Forbid(exit, ["Inverted Ganons Tower", "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)"]);

        string Taken(Func<string, bool> can)
        {
            string entrance = entrances.FindLast(e => can(e)) ?? throw new Gen.FillException("no way in is left for a cave");
            entrances.Drop(entrance);
            return entrance;
        }

        var used = new List<Cave>();
        int kept = 0;   // the ways in the used caves still need
        while (mustBeExits.Count > 0)
        {
            string exit = mustBeExits.Pop();
            var cave = caves.Find(c => !c.Alone && (used.Contains(c) || c.Count < entrances.Count - kept - 1)) ?? throw new Gen.FillException("no more caves left");
            // (the last way out of a cave can always be reached)
            ConnectTwoWay(exit, cave[^1]);
            if (cave.Count == 2)
            {
                string entrance = Taken(e => !Invalid(exit).Contains(e) && !OfCave(cave).Contains(e));
                ConnectTwoWay(entrance, cave[0]);
                if (used.Remove(cave))
                    kept -= 2;
                if (invalid.ContainsKey(entrance))
                    foreach (string other in Invalid(entrance).ToList())
                        Forbid(other, Invalid(exit), OfCave(cave));
            }
            else if (cave[^1] == "Spectacle Rock Cave Exit")   // (one way out alone)
            {
                var ways = new List<string>();
                foreach (string way in cave.ButLast())
                {
                    string entrance = Taken(e => !Invalid(exit).Contains(e));
                    ways.Add(entrance);
                    ConnectTwoWay(entrance, way);
                    if (!invalid.ContainsKey(entrance))
                        invalid[exit] = [];
                }
                if (ways.TrueForAll(invalid.ContainsKey))
                    foreach (string other in Invalid(ways[0]).Intersect(Invalid(ways[1])).ToList())
                        Forbid(other, Invalid(exit));
            }
            else
            {
                if (used.Remove(cave))
                    kept--;
                else
                    kept += cave.Count - 1;
                var rest = cave.ButLast();
                caves.Add(rest);
                draws.Shuffle(caves);
                used.Add(rest);
                invalidOfCave[rest] = OfCave(cave).Concat(Invalid(exit)).ToHashSet();
            }
            caves.Drop(cave);
        }
        foreach (var cave in used)
            if (caves.Contains(cave))
            {
                foreach (string way in cave)
                {
                    string entrance = Taken(e => !OfCave(cave).Contains(e));
                    invalidOfCave[cave] = [];
                    ConnectTwoWay(entrance, way);
                }
                caves.Drop(cave);
            }
    }

    /// <summary>The caves' ways out in an order that is drawn: which one a cave is entered by must not always be the same.</summary>
    private void UnbiasSomeEntrances(List<Cave> dungeons, List<Cave> caves, List<Cave> oldMan, List<Cave> three)
    {
        var drawn = new Dictionary<Cave, List<string>>(ReferenceEqualityComparer.Instance);
        foreach (var list in (List<Cave>[])[dungeons, caves, oldMan, three])
            foreach (var cave in list.Where(c => c.IsLoose))
                drawn[cave] = draws.Some(cave.ToList(), cave.Count);

        var paradox = drawn[three[1]];
        if (paradox[0] == "Paradox Cave Exit (Bottom)")
        {
            int other = draws.Between(1, 2);
            (paradox[0], paradox[other]) = (paradox[other], paradox[0]);
        }
        var turtle = drawn[dungeons[^1]];
        int east = turtle.IndexOf("Turtle Rock Ledge Exit (East)");
        (turtle[0], turtle[east]) = (turtle[east], turtle[0]);

        foreach (var list in (List<Cave>[])[dungeons, caves, oldMan, three])
            for (int i = 0; i < list.Count; i++)
                if (list[i].IsLoose)
                    list[i] = Cave.Of(drawn[list[i]]);
    }
}
