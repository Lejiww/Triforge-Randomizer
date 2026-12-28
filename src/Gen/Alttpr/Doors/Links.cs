// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Links
{
    public void LinkEntrances()
    {
        ConnectTwoWay("Links House", "Links House Exit");
        ConnectExit("Chris Houlihan Room Exit", "Links House");
        var dungeonSets = Doors.DungeonExitsBase.ToList();
        var caveSets = Doors.CaveExitsBase.ToList();
        var oldManSets = Doors.OldManHouseBase.ToList();
        var threeSets = Doors.CaveThreeExitsBase.ToList();
        UnbiasSomeEntrances(dungeonSets, caveSets, oldManSets, threeSets);
        ConnectFixed();
        if (world.Shuffle == "simple")
        {
            SimpleShuffleDungeons();
            List<string> oldManEntrances = [.. Doors.OldManEntrances];
            List<Cave> caves = [.. caveSets];
            List<Cave> threeExitCaves = [.. threeSets];
            List<string> singleDoors = [.. Doors.SingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors];
            List<string> blacksmithDoors = [.. Doors.BlacksmithSingleCaveDoors];
            List<string> doorTargets = [.. Doors.SingleCaveTargets];
            List<(string, string)> twoDoorCaves = [.. Doors.TwoDoorCavesDirectional];
            draws.Shuffle(twoDoorCaves);
            draws.Shuffle(caves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = twoDoorCaves.Pop();
                var (exit1, exit2) = caves.Pop();
                ConnectTwoWay(entrance1, exit1);
                ConnectTwoWay(entrance2, exit2);
            }
            twoDoorCaves = [.. Doors.TwoDoorCaves];
            draws.Shuffle(twoDoorCaves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = twoDoorCaves.Pop();
                var (exit1, exit2) = caves.Pop();
                ConnectTwoWay(entrance1, exit1);
                ConnectTwoWay(entrance2, exit2);
            }
            List<string> remainingEntrances = ["Old Man Cave (West)", "Old Man House (Bottom)", "Death Mountain Return Cave (West)",
                "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Paradox Cave (Top)", "Fairy Ascension Cave (Bottom)", "Fairy Ascension Cave (Top)",
                "Spiral Cave", "Spiral Cave (Bottom)"];
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            remainingEntrances.AddRange(oldManEntrances);
            draws.Shuffle(remainingEntrances);
            var oldManEntrance = remainingEntrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            caves.AddRange([.. oldManSets]);
            caves.AddRange([.. threeExitCaves]);
            ConnectCaves(remainingEntrances, [], caves);
            ScrambleHoles();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            bombShopDoors.AddRange(blacksmithDoors);
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Big Bomb Shop");
            singleDoors.AddRange(bombShopDoors);
            ConnectDoors(["Tavern North"], ["Tavern"]);
            ConnectDoors(singleDoors, doorTargets);
        }
        else if (world.Shuffle == "restricted")
        {
            SimpleShuffleDungeons();
            List<string> lwEntrances = [.. Doors.LWEntrances, .. Doors.LWSingleCaveDoors, .. Doors.OldManEntrances];
            List<string> dwEntrances = [.. Doors.DWEntrances, .. Doors.DWSingleCaveDoors];
            List<string> dwMustExits = [.. Doors.DWEntrancesMustExit];
            List<string> oldManEntrances = [.. Doors.OldManEntrances];
            List<Cave> caves = [.. caveSets, .. threeSets];
            List<string> singleDoors = [.. Doors.SingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Doors.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Doors.BlacksmithSingleCaveDoors, .. Doors.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Doors.SingleCaveTargets];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            ConnectMandatoryExits(dwEntrances, caves, dwMustExits);
            oldManEntrances = oldManEntrances.Where(door => lwEntrances.Contains(door)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            lwEntrances.Drop(oldManExit);
            List<string> allEntrances = [.. lwEntrances, .. dwEntrances];
            blacksmithDoors = blacksmithDoors.Where(door => allEntrances.Contains(door)).ToList();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            if (lwEntrances.Contains(blacksmithHut))
                lwEntrances.Drop(blacksmithHut);
            if (dwEntrances.Contains(blacksmithHut))
                dwEntrances.Drop(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);
            allEntrances = [.. lwEntrances, .. dwEntrances];
            bombShopDoors = bombShopDoors.Where(door => allEntrances.Contains(door)).ToList();
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Big Bomb Shop");
            if (lwEntrances.Contains(bombShop))
                lwEntrances.Drop(bombShop);
            if (dwEntrances.Contains(bombShop))
                dwEntrances.Drop(bombShop);
            draws.Shuffle(lwEntrances);
            var oldManEntrance = lwEntrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectCaves(lwEntrances, [], [.. oldManSets]);
            ConnectCaves(lwEntrances, dwEntrances, caves);
            ScrambleHoles();
            List<string> doors = [.. lwEntrances, .. dwEntrances];
            ConnectDoors(doors, doorTargets);
        }
        else if (world.Shuffle == "full")
        {
            SkullWoodsShuffle();
            List<string> lwEntrances = [.. Doors.LWEntrances, .. Doors.LWDungeonEntrances, .. Doors.LWSingleCaveDoors, .. Doors.OldManEntrances];
            List<string> dwEntrances = [.. Doors.DWEntrances, .. Doors.DWDungeonEntrances, .. Doors.DWSingleCaveDoors];
            List<string> dwMustExits = [.. Doors.DWEntrancesMustExit, .. Doors.DWDungeonEntrancesMustExit];
            List<string> lwMustExits = [.. Doors.LWDungeonEntrancesMustExit];
            List<string> oldManEntrances = [.. Doors.OldManEntrances, "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Doors.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Doors.BlacksmithSingleCaveDoors, .. Doors.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Doors.SingleCaveTargets];
            List<Cave> oldManHouse = [.. oldManSets];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            if (world.Mode == "standard")
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                caves.Add(Cave.Of(draws.Some(["Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"], 3)));
                lwEntrances.Add("Hyrule Castle Entrance (South)");
            }
            dwEntrances.Add("Ganons Tower");
            caves.Add("Ganons Tower Exit");
            if (draws.Between(0, 1) == 0)
            {
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))
                    ConnectCaves(lwEntrances, [], oldManHouse);
                ConnectMandatoryExits(dwEntrances, caves, dwMustExits);
            }
            else
            {
                ConnectMandatoryExits(dwEntrances, caves, dwMustExits);
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))
                    ConnectCaves(lwEntrances, [], oldManHouse);
            }
            if (world.Mode == "standard")
                ConnectCaves(lwEntrances, [], [Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)")]);
            oldManEntrances = oldManEntrances.Where(door => lwEntrances.Contains(door)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            lwEntrances.Drop(oldManExit);
            List<string> allEntrances = [.. lwEntrances, .. dwEntrances];
            blacksmithDoors = blacksmithDoors.Where(door => allEntrances.Contains(door)).ToList();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            if (lwEntrances.Contains(blacksmithHut))
                lwEntrances.Drop(blacksmithHut);
            if (dwEntrances.Contains(blacksmithHut))
                dwEntrances.Drop(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);
            allEntrances = [.. lwEntrances, .. dwEntrances];
            bombShopDoors = bombShopDoors.Where(door => allEntrances.Contains(door)).ToList();
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Big Bomb Shop");
            if (lwEntrances.Contains(bombShop))
                lwEntrances.Drop(bombShop);
            if (dwEntrances.Contains(bombShop))
                dwEntrances.Drop(bombShop);
            var oldManEntrance = lwEntrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectCaves(lwEntrances, dwEntrances, caves);
            ScrambleHoles();
            List<string> doors = [.. lwEntrances, .. dwEntrances];
            ConnectDoors(doors, doorTargets);
        }
        else if (world.Shuffle == "crossed")
        {
            SkullWoodsShuffle();
            List<string> entrances = [.. Doors.LWEntrances, .. Doors.LWDungeonEntrances, .. Doors.LWSingleCaveDoors, .. Doors.OldManEntrances,
                .. Doors.DWEntrances, .. Doors.DWDungeonEntrances, .. Doors.DWSingleCaveDoors];
            List<string> mustExits = [.. Doors.DWEntrancesMustExit, .. Doors.DWDungeonEntrancesMustExit, .. Doors.LWDungeonEntrancesMustExit];
            List<string> oldManEntrances = [.. Doors.OldManEntrances, "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets, .. oldManSets];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Doors.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Doors.BlacksmithSingleCaveDoors, .. Doors.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Doors.SingleCaveTargets];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            if (world.Mode == "standard")
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                caves.Add(Cave.Of(draws.Some(["Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"], 3)));
                entrances.Add("Hyrule Castle Entrance (South)");
            }
            entrances.Add("Ganons Tower");
            caves.Add("Ganons Tower Exit");
            ConnectMandatoryExits(entrances, caves, mustExits);
            if (world.Mode == "standard")
                ConnectCaves(entrances, [], [Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)")]);
            oldManEntrances = oldManEntrances.Where(door => entrances.Contains(door)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            entrances.Drop(oldManExit);
            blacksmithDoors = blacksmithDoors.Where(door => entrances.Contains(door)).ToList();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            entrances.Drop(blacksmithHut);
            bombShopDoors.AddRange(blacksmithDoors);
            bombShopDoors = bombShopDoors.Where(door => entrances.Contains(door)).ToList();
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Big Bomb Shop");
            entrances.Drop(bombShop);
            draws.Shuffle(entrances);
            var oldManEntrance = entrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectCaves(entrances, [], caves);
            ScrambleHoles();
            ConnectDoors(entrances, doorTargets);
        }
        else if (world.Shuffle == "insanity")
        {
            List<string> entrances = [.. Doors.LWEntrances, .. Doors.LWDungeonEntrances, .. Doors.DWEntrances, .. Doors.DWDungeonEntrances,
                .. Doors.OldManEntrances, "Skull Woods Second Section Door (East)", "Skull Woods First Section Door", "Kakariko Well Cave",
                "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave"];
            List<string> entrancesMustExits = [.. Doors.DWEntrancesMustExit, .. Doors.DWDungeonEntrancesMustExit, .. Doors.LWDungeonEntrancesMustExit,
                "Skull Woods Second Section Door (West)"];
            List<string> doors = [.. Doors.LWEntrances, .. Doors.LWDungeonEntrances, .. Doors.LWDungeonEntrancesMustExit, "Kakariko Well Cave",
                "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave", .. Doors.OldManEntrances,
                .. Doors.DWEntrances, .. Doors.DWDungeonEntrances, .. Doors.DWEntrancesMustExit, .. Doors.DWDungeonEntrancesMustExit,
                "Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)",
                .. Doors.LWSingleCaveDoors, .. Doors.DWSingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Doors.BombShopMultiCaveDoors, "Desert Palace Entrance (East)",
                "Turtle Rock Isolated Ledge Entrance", "Bumper Cave (Top)", "Hookshot Cave Back Entrance"];
            List<string> blacksmithDoors = [.. Doors.BlacksmithSingleCaveDoors, .. Doors.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Doors.SingleCaveTargets];
            draws.Shuffle(doors);
            List<string> oldManEntrances = [.. Doors.OldManEntrances, "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets, "Old Man House Exit (Bottom)", "Old Man House Exit (Top)",
                "Skull Woods First Section Exit", "Skull Woods Second Section Exit (East)", "Skull Woods Second Section Exit (West)",
                "Kakariko Well Exit", "Bat Cave Exit", "North Fairy Cave Exit", "Lost Woods Hideout Exit", "Lumberjack Tree Exit", "Sanctuary Exit"];
            List<string> holeEntrances = ["Kakariko Well Drop", "Bat Cave Drop", "North Fairy Cave Drop", "Lost Woods Hideout Drop",
                "Lumberjack Tree Tree", "Sanctuary Grave", "Skull Woods First Section Hole (East)", "Skull Woods First Section Hole (West)",
                "Skull Woods First Section Hole (North)", "Skull Woods Second Section Hole"];
            List<string> holeTargets = ["Kakariko Well (top)", "Bat Cave (right)", "North Fairy Cave", "Lost Woods Hideout (top)",
                "Lumberjack Tree (top)", "Sewer Drop", "Skull Woods Second Section (Drop)", "Skull Woods First Section (Left)",
                "Skull Woods First Section (Right)", "Skull Woods First Section (Top)"];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            if (world.Mode == "standard")
            {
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
                caves.Add("Hyrule Castle Secret Entrance Exit");
            }
            entrances.Add("Ganons Tower");
            caves.AddRange(["Ganons Tower Exit", "Pyramid Exit"]);
            holeEntrances.Add("Pyramid Hole");
            holeTargets.Add("Pyramid");
            entrancesMustExits.Add("Pyramid Entrance");
            doors.AddRange(["Ganons Tower", "Pyramid Entrance"]);
            draws.Shuffle(holeEntrances);
            draws.Shuffle(holeTargets);
            draws.Shuffle(entrances);
            foreach (string hole in holeEntrances)
                ConnectEntrance(hole, holeTargets.Pop());
            if (world.Mode == "standard")
            {
                ConnectEntrance("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
                ConnectExit("Hyrule Castle Exit (South)", "Hyrule Castle Entrance (South)");
                caves.Add(Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
            }
            else
            {
                doors.Add("Hyrule Castle Entrance (South)");
                entrances.Add("Hyrule Castle Entrance (South)");
                caves.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
            }
            Cave ExtractReachableExit(List<Cave> cavelist)
            {
                draws.Shuffle(cavelist);
                Cave candidate = null;
                foreach (Cave cave in cavelist)
                {
                    if (!cave.Alone && cave.Count > 1)
                    {
                        if (cave[0] is "Turtle Rock Exit (Front)" or "Spectacle Rock Cave Exit (Peak)" && cave.Count == 2)
                            continue;
                        candidate = cave;
                        break;
                    }
                }
                if (candidate == null)
                    throw new Gen.FillException("No suitable cave.");
                cavelist.Drop(candidate);
                return candidate;
            }
            void ConnectReachableExit(string entrance, List<Cave> caves, List<string> doors)
            {
                var cave = ExtractReachableExit(caves);
                var exit = cave[^1];
                cave = cave.ButLast();
                ConnectExit(exit, entrance);
                ConnectEntrance(doors.Pop(), exit);
                caves.Add(cave);
            }
            foreach (string entrance in entrancesMustExits)
                ConnectReachableExit(entrance, caves, doors);
            oldManEntrances = oldManEntrances.Where(entrance => entrances.Contains(entrance)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            entrances.Drop(oldManExit);
            ConnectExit("Old Man Cave Exit (East)", oldManExit);
            ConnectEntrance(doors.Pop(), "Old Man Cave Exit (East)");
            caves.Add("Old Man Cave Exit (West)");
            blacksmithDoors = blacksmithDoors.Where(door => doors.Contains(door)).ToList();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            doors.Drop(blacksmithHut);
            bombShopDoors = bombShopDoors.Where(door => doors.Contains(door)).ToList();
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Big Bomb Shop");
            doors.Drop(bombShop);
            foreach (Cave cave in caves)
            {
                foreach (string exit in cave)
                {
                    ConnectExit(exit, entrances.Pop());
                    ConnectEntrance(doors.Pop(), exit);
                }
            }
            ConnectDoors(doors, doorTargets);
        }
        else
            throw new Gen.FillException($"no entrance shuffle is called {world.Shuffle}");
        if (world.Entrance("Dam").ConnectedRegion.Name != "Dam" || world.Entrance("Swamp Palace").ConnectedRegion.Name != "Swamp Palace (Entrance)")
            world.SwampPatchRequired = true;
        if (world.Entrance("Potion Shop").ConnectedRegion.Name != "Potion Shop")
            world.PowderPatchRequired = true;
        if (world.Entrance("Pyramid Hole").ConnectedRegion.Name != "Pyramid")
            world.GanonAtPyramid = false;
        if (world.Entrance("Ganons Tower").ConnectedRegion.Name != "Ganons Tower (Entrance)")
            world.GanonsTowerVanilla = false;
    }

    private void ScrambleHoles()
    {
        List<(string, string)> holeEntrances = [("Kakariko Well Cave", "Kakariko Well Drop"), ("Bat Cave Cave", "Bat Cave Drop"),
            ("North Fairy Cave", "North Fairy Cave Drop"), ("Lost Woods Hideout Stump", "Lost Woods Hideout Drop"),
            ("Lumberjack Tree Cave", "Lumberjack Tree Tree"), ("Sanctuary", "Sanctuary Grave")];
        List<(string, string)> holeTargets = [("Kakariko Well Exit", "Kakariko Well (top)"), ("Bat Cave Exit", "Bat Cave (right)"),
            ("North Fairy Cave Exit", "North Fairy Cave"), ("Lost Woods Hideout Exit", "Lost Woods Hideout (top)"),
            ("Lumberjack Tree Exit", "Lumberjack Tree (top)")];
        holeTargets.Add(("Pyramid Exit", "Pyramid"));
        if (world.Mode == "standard")
        {
            ConnectTwoWay("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Exit");
            ConnectEntrance("Hyrule Castle Secret Entrance Drop", "Hyrule Castle Secret Entrance");
        }
        else
        {
            holeEntrances.Add(("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Drop"));
            holeTargets.Add(("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance"));
        }
        if (world.Shuffle == "crossed")
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        draws.Shuffle(holeTargets);
        var (exit, target) = holeTargets.Pop();
        ConnectTwoWay("Pyramid Entrance", exit);
        ConnectEntrance("Pyramid Hole", target);
        if (world.Shuffle != "crossed")
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        draws.Shuffle(holeTargets);
        foreach (var (entrance, drop) in holeEntrances)
        {
            (exit, target) = holeTargets.Pop();
            ConnectTwoWay(entrance, exit);
            ConnectEntrance(drop, target);
        }
    }

    private void SkullWoodsShuffle()
    {
        ConnectRandom(["Skull Woods First Section Hole (East)", "Skull Woods First Section Hole (West)", "Skull Woods First Section Hole (North)",
            "Skull Woods Second Section Hole"], ["Skull Woods First Section (Left)", "Skull Woods First Section (Right)",
            "Skull Woods First Section (Top)", "Skull Woods Second Section (Drop)"]);
        ConnectRandom(["Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)"],
            ["Skull Woods First Section Exit", "Skull Woods Second Section Exit (East)", "Skull Woods Second Section Exit (West)"], true);
    }

    private void SimpleShuffleDungeons()
    {
        SkullWoodsShuffle();
        List<string> dungeonEntrances = ["Eastern Palace", "Tower of Hera", "Thieves Town", "Skull Woods Final Section", "Palace of Darkness",
            "Ice Palace", "Misery Mire", "Swamp Palace"];
        List<string> dungeonExits = ["Eastern Palace Exit", "Tower of Hera Exit", "Thieves Town Exit", "Skull Woods Final Section Exit",
            "Palace of Darkness Exit", "Ice Palace Exit", "Misery Mire Exit", "Swamp Palace Exit"];
        if (world.Mode != "inverted")
        {
            dungeonEntrances.Add("Ganons Tower");
            dungeonExits.Add("Ganons Tower Exit");
        }
        else
        {
            dungeonEntrances.Add("Inverted Agahnims Tower");
            dungeonExits.Add("Inverted Agahnims Tower Exit");
        }
        ConnectRandom(dungeonEntrances, dungeonExits, true);
        List<string> multiDungeons = ["Desert", "Turtle Rock"];
        if (world.Mode == "open" || world.Mode == "inverted")
            multiDungeons.Add("Hyrule Castle");
        draws.Shuffle(multiDungeons);
        var dpTarget = multiDungeons[0];
        var trTarget = multiDungeons[1];
        string hcTarget = null;
        if (world.Mode is not ("open" or "inverted"))
            hcTarget = "Hyrule Castle";
        else
            hcTarget = multiDungeons[2];
        if (world.Mode != "inverted")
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
            if (dpTarget == "Hyrule Castle")
            {
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Desert Palace Exit (South)");
                ConnectTwoWay("Hyrule Castle Entrance (East)", "Desert Palace Exit (East)");
                ConnectTwoWay("Hyrule Castle Entrance (West)", "Desert Palace Exit (West)");
                ConnectTwoWay("Agahnims Tower", "Desert Palace Exit (North)");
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
                ConnectTwoWay("Agahnims Tower", "Turtle Rock Isolated Ledge Exit");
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
            if (dpTarget == "Hyrule Castle")
            {
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Desert Palace Exit (South)");
                ConnectTwoWay("Hyrule Castle Entrance (East)", "Desert Palace Exit (East)");
                ConnectTwoWay("Hyrule Castle Entrance (West)", "Desert Palace Exit (West)");
                ConnectTwoWay("Inverted Ganons Tower", "Desert Palace Exit (North)");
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
                ConnectTwoWay("Inverted Ganons Tower", "Turtle Rock Isolated Ledge Exit");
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
    }
}
