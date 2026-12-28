// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using static Randomizer.Alttpr.Doors.Lists;
using Shared = Randomizer.Alttpr.Doors.Doors;
using Cave = Randomizer.Alttpr.Doors.Cave;

namespace Randomizer.Archipelago;

/// <summary>Decides where each way in leads, and where one comes out again.</summary>
internal sealed partial class Links(World world, PythonRandom draws)
{
    private Wishes Options => world.Options;

    // the same door as the other randomizer's, one of them under another name
    public static Alttpr.Doors.Door DoorOf(string entrance) => Shared.DoorAddresses[entrance == "Village of Outcasts Shop" ? "Dark World Shop" : entrance];

    public static bool IsDoor(string entrance) => entrance == "Village of Outcasts Shop" || Shared.DoorAddresses.ContainsKey(entrance);

    private void Write(string entrance, string exit, string direction)
    {
        var log = world.All.Doors;
        int at = log.FindIndex(l => l.Player == world.Player && l.Entrance == entrance && l.Direction == direction);
        if (at < 0)
            log.Add((world.Player, entrance, exit, direction));
        else
            log[at] = (world.Player, entrance, exit, direction);
    }

    private void ConnectSimple(string exit, string region) => world.Entrance(exit).Connect(world.Region(region));

    /// <summary>A door or a hole leads to a region, or to where a way out is.</summary>
    public void ConnectEntrance(string entranceName, string exitName)
    {
        var entrance = world.Entrance(entranceName);
        var exit = world.HasRegion(exitName) ? null : world.Entrance(exitName);
        var region = exit?.ParentRegion ?? world.Region(exitName);
        entrance.Disconnect();
        if (!Shared.ExitIds.TryGetValue(exitName, out var ids) && exit != null)
            throw new KeyNotFoundException();   // (a door is no way out)
        entrance.Connect(region, DoorOf(entranceName), target: ids.Room);
        Write(entranceName, exitName, "entrance");
    }

    private void ConnectExit(string exitName, string entranceName)
    {
        var (entrance, exit) = (world.Entrance(entranceName), world.Entrance(exitName));
        exit.Disconnect();
        exit.Connect(entrance.ParentRegion, comesOut: DoorOf(entranceName).Out, target: Shared.ExitIds[exitName].Way);
        Write(entranceName, exitName, "exit");
    }

    private void ConnectTwoWay(string entranceName, string exitName)
    {
        var (entrance, exit) = (world.Entrance(entranceName), world.Entrance(exitName));
        entrance.Disconnect();
        exit.Disconnect();
        var (door, (room, way)) = (DoorOf(entranceName), Shared.ExitIds[exitName]);
        entrance.Connect(exit.ParentRegion, door, target: room);
        exit.Connect(entrance.ParentRegion, comesOut: door.Out, target: way);
        Write(entranceName, exitName, "both");
    }

    private void ConnectRandom(IReadOnlyList<string> exits, IEnumerable<string> targets, bool twoWay = false)
    {
        var drawn = targets.ToList();
        draws.Shuffle(drawn);
        for (int i = 0; i < Math.Min(exits.Count, drawn.Count); i++)
            if (twoWay)
                ConnectTwoWay(exits[i], drawn[i]);
            else
                ConnectEntrance(exits[i], drawn[i]);
    }

    /// <summary>As many as there are of both; what is left of one stays for later.</summary>
    private void ConnectDoors(List<string> doors, List<string> targets)
    {
        draws.Shuffle(doors);
        draws.Shuffle(targets);
        int count = Math.Min(doors.Count, targets.Count);
        for (int i = 0; i < count; i++)
            ConnectEntrance(doors[i], targets[i]);
        doors.RemoveRange(0, count);
        targets.RemoveRange(0, count);
    }

    /// <summary>The caves of most ways out first, each on one side of the world.</summary>
    private void ConnectCaves(List<string> light, List<string> dark, List<Cave> caves)
    {
        draws.Shuffle(light);
        draws.Shuffle(dark);
        draws.Shuffle(caves);
        foreach (var cave in caves.OrderByDescending(c => c.Count).ToList())
        {
            var side = draws.Between(0, 1) == 1 ? light : dark;
            if (side.Count < cave.Count)
                side = ReferenceEquals(side, dark) ? light : dark;
            foreach (string exit in cave)
                ConnectTwoWay(side.Pop(), exit);
        }
        caves.Clear();
    }

    /// <summary>The ways in that lead nowhere else once taken: a cave must come out of each, and be entered from somewhere else.</summary>
    private void ConnectMandatoryExits(List<string> entrances, List<Cave> caves, List<string> mustBeExits)
    {
        var invalid = (Options.Mode == "inverted" ? Shared.InvertedMustExitInvalidConnections : Shared.MustExitInvalidConnections).ToDictionary(p => p.Key, p => p.Value.ToHashSet());
        if (Options.GlitchesRequired is "overworld_glitches" or "hybrid_major_glitches" or "no_logic")
            foreach (string entrance in Glitches.FreeExits(Options.Mode == "inverted"))
            {
                invalid[entrance] = [];
                if (mustBeExits.Remove(entrance))
                    entrances.Add(entrance);
            }
        draws.Shuffle(entrances);
        draws.Shuffle(caves);

        var invalidOfCave = new Dictionary<Cave, HashSet<string>>();
        // (asked about, a way in is known from then on)
        HashSet<string> Invalid(string entrance) => invalid.TryGetValue(entrance, out var set) ? set : invalid[entrance] = [];
        HashSet<string> OfCave(Cave cave) => invalidOfCave.TryGetValue(cave, out var set) ? set : [];
        void Forbid(string entrance, params HashSet<string>[] more) => invalid[entrance] = Invalid(entrance).Concat(more.SelectMany(m => m)).ToHashSet();

        if (Options.Mode == "inverted" && invalid.Keys.FirstOrDefault(e => world.Entrance(e).ConnectedRegion == world.Region("Inverted Agahnims Tower")) is { } tower)
            foreach (string exit in Invalid(tower).ToList())
                Forbid(exit, ["Inverted Ganons Tower", "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)"]);

        string Taken(Func<string, bool> can)
        {
            string entrance = entrances.FindLast(e => can(e)) ?? throw new Gen.FillException("no way in is left for a cave");
            entrances.Remove(entrance);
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
            caves.Remove(cave);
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
                caves.Remove(cave);
            }
    }

    /// <summary>The caves' ways out in an order that is drawn: which one a cave is entered by must not always be the same.</summary>
    private void UnbiasSomeEntrances(List<Cave> dungeons, List<Cave> caves, List<Cave> oldMan, List<Cave> three)
    {
        foreach (var list in (List<Cave>[])[dungeons, caves, oldMan, three])
            for (int i = 0; i < list.Count; i++)
                if (list[i].IsLoose)
                    list[i] = Cave.Of(draws.Some(list[i].ToList(), list[i].Count));

        // a cave's last way out must always be within reach: Turtle Rock's east ledge, which is not, goes first
        var turtle = dungeons[^1].ToList();
        int east = turtle.IndexOf("Turtle Rock Ledge Exit (East)");
        (turtle[0], turtle[east]) = (turtle[east], turtle[0]);
        dungeons[^1] = Cave.Of(turtle);
    }

    /// <summary>The ways the player linked, whatever was drawn.</summary>
    public void ConnectPlanned()
    {
        if (Options.PlandoConnections.Count == 0)
            return;
        foreach (var way in Options.PlandoConnections)
            try
            {
                switch (way.Direction)
                {
                    case "entrance":
                        ConnectEntrance(way.Entrance, way.Exit);
                        break;
                    case "exit":
                        ConnectExit(way.Exit, way.Entrance);
                        break;
                    default:
                        if (DoorOf(way.Entrance).Hole != null)
                            throw new KeyNotFoundException();   // (one does not come out of a hole)
                        ConnectTwoWay(way.Entrance, way.Exit);
                        break;
                }
            }
            catch (Exception e) when (e is KeyNotFoundException or InvalidOperationException or NullReferenceException or ArgumentException)
            {
                throw new NotSupportedException($"{way.Entrance} cannot lead to {way.Exit}");
            }
        world.MarkWorlds();
    }

    // the ways glitches open
    private void OverworldGlitchConnections()
    {
        bool inverted = Options.Mode == "inverted";
        foreach (var way in Glitches.BootsClipsLight(inverted).Concat(Glitches.BootsClipsDark(inverted)).Concat(Glitches.SpeedDrops(inverted))
            .Concat(inverted ? Glitches.MirrorOffsetsLight : Glitches.MirrorClips.Concat(Glitches.MirrorOffsetsDark)))
            world.AddExit(world.Region(way.From), way.Name).Connect(world.Region(way.To));
    }

    private void UnderworldGlitchConnections()
    {
        void Clip(string name, string from, string exit, string inside) => world.AddExit(world.Region(from), name)
            .Connect(ClipTo(world, exit, inside));

        // (all three are made before one leads anywhere)
        Clip("Kiki Skip", "Spectacle Rock Cave (Bottom)", "Palace of Darkness Exit", "Palace of Darkness (Entrance)");
        Clip("Mire to Hera Clip", "Misery Mire (West)", "Tower of Hera Exit", "Tower of Hera (Bottom)");
        Clip("Hera to Swamp Clip", "Misery Mire (West)", "Swamp Palace Exit", "Swamp Palace (Entrance)");
    }

    private static Region ClipTo(World world, string exit, string inside) => world.FixFakeWorld ? world.Entrance(exit).ConnectedRegion : world.Region(inside);

    /// <summary>The same clips once the doors of a world were moved.</summary>
    public static void MoveClips(World world)
    {
        foreach (var (name, exit, inside) in ((string, string, string)[])[("Kiki Skip", "Palace of Darkness Exit", "Palace of Darkness (Entrance)"),
            ("Mire to Hera Clip", "Tower of Hera Exit", "Tower of Hera (Bottom)"), ("Hera to Swamp Clip", "Swamp Palace Exit", "Swamp Palace (Entrance)")])
            if (world.Entrances.FirstOrDefault(e => e.Name == name) is { } clip)
            {
                clip.Disconnect();
                clip.Connect(ClipTo(world, exit, inside));
            }
    }
}
