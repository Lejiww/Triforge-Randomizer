// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using static Randomizer.Alttpr.Doors.Lists;
using Shared = Randomizer.Alttpr.Doors.Doors;
using Cave = Randomizer.Alttpr.Doors.Cave;

namespace Randomizer.Archipelago;

internal sealed partial class Links
{
    public void LinkEntrances()
    {
        ConnectTwoWay("Links House", "Links House Exit");
        ConnectExit("Chris Houlihan Room Exit", "Links House");
        var dungeonSets = Shared.DungeonExitsBase.ToList();
        var caveSets = Shared.CaveExitsBase.ToList();
        var oldManSets = Shared.OldManHouseBase.ToList();
        var threeSets = Doors.CaveThreeExitsBase.ToList();
        UnbiasSomeEntrances(dungeonSets, caveSets, oldManSets, threeSets);
        foreach (var (exitname, regionname) in Doors.MandatoryConnections)
            ConnectSimple(exitname, regionname);
        if (Options.EntranceShuffle == "vanilla")
        {
            foreach (var (exitname, regionname) in Doors.DefaultConnections)
                ConnectSimple(exitname, regionname);
            foreach (var (exitname, regionname) in Doors.DefaultDungeonConnections)
                ConnectSimple(exitname, regionname);
        }
        else if (Options.EntranceShuffle == "dungeons_simple")
        {
            foreach (var (exitname, regionname) in Doors.DefaultConnections)
                ConnectSimple(exitname, regionname);
            SimpleShuffleDungeons();
        }
        else if (Options.EntranceShuffle == "dungeons_full")
        {
            foreach (var (exitname, regionname) in Doors.DefaultConnections)
                ConnectSimple(exitname, regionname);
            SkullWoodsShuffle();
            List<Cave> dungeonExits = [.. dungeonSets];
            List<string> lwEntrances = [.. Shared.LWDungeonEntrances];
            List<string> dwEntrances = [.. Shared.DWDungeonEntrances];
            if (Options.Mode == "standard")
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                dungeonExits.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
                lwEntrances.Add("Hyrule Castle Entrance (South)");
            }
            dwEntrances.Add("Ganons Tower");
            dungeonExits.Add("Ganons Tower Exit");
            if (Options.Mode == "standard")
            {
                List<Cave> hyruleCastleExits = [Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)")];
                ConnectMandatoryExits(lwEntrances, hyruleCastleExits, [.. Shared.LWDungeonEntrancesMustExit]);
                ConnectCaves(lwEntrances, [], hyruleCastleExits);
            }
            else
                ConnectMandatoryExits(lwEntrances, dungeonExits, [.. Shared.LWDungeonEntrancesMustExit]);
            ConnectMandatoryExits(dwEntrances, dungeonExits, [.. Shared.DWDungeonEntrancesMustExit]);
            ConnectCaves(lwEntrances, dwEntrances, dungeonExits);
        }
        else if (Options.EntranceShuffle == "dungeons_crossed")
            CrossedShuffleDungeons();
        else if (Options.EntranceShuffle == "simple")
        {
            SimpleShuffleDungeons();
            List<string> oldManEntrances = [.. Shared.OldManEntrances];
            List<Cave> caves = [.. caveSets];
            List<Cave> threeExitCaves = [.. threeSets];
            List<string> singleDoors = [.. Shared.SingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors];
            List<string> doorTargets = [.. Shared.SingleCaveTargets];
            List<(string, string)> twoDoorCaves = [.. Shared.TwoDoorCavesDirectional];
            draws.Shuffle(twoDoorCaves);
            draws.Shuffle(caves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = twoDoorCaves.Pop();
                var (exit1, exit2) = caves.Pop();
                ConnectTwoWay(entrance1, exit1);
                ConnectTwoWay(entrance2, exit2);
            }
            twoDoorCaves = [.. Shared.TwoDoorCaves];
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
        else if (Options.EntranceShuffle == "restricted")
        {
            SimpleShuffleDungeons();
            List<string> lwEntrances = [.. Shared.LWEntrances, .. Shared.LWSingleCaveDoors, .. Shared.OldManEntrances];
            List<string> dwEntrances = [.. Shared.DWEntrances, .. Doors.DWSingleCaveDoors];
            List<string> dwMustExits = [.. Shared.DWEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.OldManEntrances];
            List<Cave> caves = [.. caveSets, .. threeSets];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Shared.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.SingleCaveTargets];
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
        else if (Options.EntranceShuffle == "full")
        {
            SkullWoodsShuffle();
            List<string> lwEntrances = [.. Shared.LWEntrances, .. Shared.LWDungeonEntrances, .. Shared.LWSingleCaveDoors, .. Shared.OldManEntrances];
            List<string> dwEntrances = [.. Shared.DWEntrances, .. Shared.DWDungeonEntrances, .. Doors.DWSingleCaveDoors];
            List<string> dwMustExits = [.. Shared.DWEntrancesMustExit, .. Shared.DWDungeonEntrancesMustExit];
            List<string> lwMustExits = [.. Shared.LWDungeonEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.OldManEntrances, "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Shared.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.SingleCaveTargets];
            List<Cave> oldManHouse = [.. oldManSets];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            if (Options.Mode == "standard")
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
            if (Options.Mode == "standard")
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
        else if (Options.EntranceShuffle == "crossed")
        {
            SkullWoodsShuffle();
            List<string> entrances = [.. Shared.LWEntrances, .. Shared.LWDungeonEntrances, .. Shared.LWSingleCaveDoors, .. Shared.OldManEntrances,
                .. Shared.DWEntrances, .. Shared.DWDungeonEntrances, .. Doors.DWSingleCaveDoors];
            List<string> mustExits = [.. Shared.DWEntrancesMustExit, .. Shared.DWDungeonEntrancesMustExit, .. Shared.LWDungeonEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.OldManEntrances, "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets, .. oldManSets];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Shared.BombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.SingleCaveTargets];
            ConnectDoors(["Tavern North"], ["Tavern"]);
            if (Options.Mode == "standard")
                ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
            else
            {
                caves.Add(Cave.Of(draws.Some(["Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"], 3)));
                entrances.Add("Hyrule Castle Entrance (South)");
            }
            entrances.Add("Ganons Tower");
            caves.Add("Ganons Tower Exit");
            ConnectMandatoryExits(entrances, caves, mustExits);
            if (Options.Mode == "standard")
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
        else if (Options.EntranceShuffle == "insanity")
        {
            List<string> entrances = [.. Shared.LWEntrances, .. Shared.LWDungeonEntrances, .. Shared.DWEntrances, .. Shared.DWDungeonEntrances,
                .. Shared.OldManEntrances, "Skull Woods Second Section Door (East)", "Skull Woods First Section Door", "Kakariko Well Cave",
                "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave"];
            List<string> entrancesMustExits = [.. Shared.DWEntrancesMustExit, .. Shared.DWDungeonEntrancesMustExit, .. Shared.LWDungeonEntrancesMustExit,
                "Skull Woods Second Section Door (West)"];
            List<string> doors = [.. Shared.LWEntrances, .. Shared.LWDungeonEntrances, .. Shared.LWDungeonEntrancesMustExit, "Kakariko Well Cave",
                "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave", .. Shared.OldManEntrances,
                .. Shared.DWEntrances, .. Shared.DWDungeonEntrances, .. Shared.DWEntrancesMustExit, .. Shared.DWDungeonEntrancesMustExit,
                "Skull Woods First Section Door", "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)",
                .. Shared.LWSingleCaveDoors, .. Doors.DWSingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.BombShopSingleCaveDoors, .. Shared.BombShopMultiCaveDoors, "Desert Palace Entrance (East)",
                "Turtle Rock Isolated Ledge Entrance", "Bumper Cave (Top)", "Hookshot Cave Back Entrance"];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.BlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.SingleCaveTargets];
            draws.Shuffle(doors);
            List<string> oldManEntrances = [.. Shared.OldManEntrances, "Tower of Hera"];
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
            if (Options.Mode == "standard")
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
            if (Options.Mode == "standard")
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
                    throw new Gen.FillException("no suitable cave is left");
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
            throw new Gen.FillException($"no entrance shuffle is called {Options.EntranceShuffle}");
        if (Options.GlitchesRequired is "overworld_glitches" or "hybrid_major_glitches" or "no_logic")
        {
            OverworldGlitchConnections();
            if (Options.GlitchesRequired is "hybrid_major_glitches" or "no_logic")
                UnderworldGlitchConnections();
        }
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
        if (Options.Mode == "standard")
        {
            ConnectTwoWay("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Exit");
            ConnectEntrance("Hyrule Castle Secret Entrance Drop", "Hyrule Castle Secret Entrance");
        }
        else
        {
            holeEntrances.Add(("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Drop"));
            holeTargets.Add(("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance"));
        }
        if (Options.EntranceShuffle == "crossed")
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        draws.Shuffle(holeTargets);
        var (exit, target) = holeTargets.Pop();
        ConnectTwoWay("Pyramid Entrance", exit);
        ConnectEntrance("Pyramid Hole", target);
        if (Options.EntranceShuffle != "crossed")
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        draws.Shuffle(holeTargets);
        foreach (var (entrance, drop) in holeEntrances)
        {
            (exit, target) = holeTargets.Pop();
            ConnectTwoWay(entrance, exit);
            ConnectEntrance(drop, target);
        }
    }
}
