// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using static Randomizer.Alttpr.Doors.Lists;
using Shared = Randomizer.Alttpr.Doors.Doors;
using Cave = Randomizer.Alttpr.Doors.Cave;

namespace Randomizer.Archipelago;

internal sealed partial class Links
{
    public void LinkInvertedEntrances()
    {
        var dungeonSets = Shared.InvertedDungeonExitsBase.ToList();
        var caveSets = Shared.CaveExitsBase.ToList();
        var oldManSets = Shared.OldManHouseBase.ToList();
        var threeSets = Doors.CaveThreeExitsBase.ToList();
        UnbiasSomeEntrances(dungeonSets, caveSets, oldManSets, threeSets);
        foreach (var (exitname, regionname) in Doors.InvertedMandatoryConnections)
            ConnectSimple(exitname, regionname);
        if (Options.EntranceShuffle == "vanilla")
        {
            foreach (var (exitname, regionname) in Doors.InvertedDefaultConnections)
                ConnectSimple(exitname, regionname);
            foreach (var (exitname, regionname) in Doors.InvertedDefaultDungeonConnections)
                ConnectSimple(exitname, regionname);
        }
        else if (Options.EntranceShuffle == "dungeons_simple")
        {
            foreach (var (exitname, regionname) in Doors.InvertedDefaultConnections)
                ConnectSimple(exitname, regionname);
            SimpleShuffleDungeons();
        }
        else if (Options.EntranceShuffle == "dungeons_full")
        {
            foreach (var (exitname, regionname) in Doors.InvertedDefaultConnections)
                ConnectSimple(exitname, regionname);
            SkullWoodsShuffle();
            List<Cave> dungeonExits = [.. dungeonSets];
            List<string> lwEntrances = [.. Shared.InvertedLWDungeonEntrances];
            List<string> lwDungeonEntrancesMustExit = [.. Shared.InvertedLWDungeonEntrancesMustExit];
            List<string> dwEntrances = [.. Shared.InvertedDWDungeonEntrances];
            if (draws.Between(0, 1) == 1)
            {
                lwDungeonEntrancesMustExit.Add("Desert Palace Entrance (North)");
                lwEntrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                lwDungeonEntrancesMustExit.Add("Desert Palace Entrance (West)");
                lwEntrances.Add("Desert Palace Entrance (North)");
            }
            dungeonExits.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
            lwEntrances.Add("Hyrule Castle Entrance (South)");
            lwEntrances.Add("Inverted Ganons Tower");
            dungeonExits.Add("Inverted Ganons Tower Exit");
            List<string> hcLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower"];
            List<string> allEntrancesAga = [.. lwEntrances, .. dwEntrances];
            var agaDoors = allEntrancesAga.ToList();
            draws.Shuffle(agaDoors);
            var agaDoor = agaDoors.Pop();
            if (hcLedgeEntrances.Contains(agaDoor))
            {
                lwEntrances.Drop(agaDoor);
                hcLedgeEntrances.Drop(agaDoor);
                draws.Shuffle(hcLedgeEntrances);
                var hcLedgeMustExit = hcLedgeEntrances.Pop();
                lwEntrances.Drop(hcLedgeMustExit);
                lwDungeonEntrancesMustExit.Add(hcLedgeMustExit);
            }
            else if (lwEntrances.Contains(agaDoor))
                lwEntrances.Drop(agaDoor);
            else
                dwEntrances.Drop(agaDoor);
            ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
            dungeonExits.Drop("Inverted Agahnims Tower Exit");
            ConnectMandatoryExits(lwEntrances, dungeonExits, lwDungeonEntrancesMustExit);
            ConnectCaves(lwEntrances, dwEntrances, dungeonExits);
        }
        else if (Options.EntranceShuffle == "dungeons_crossed")
            InvertedCrossedShuffleDungeons();
        else if (Options.EntranceShuffle == "simple")
        {
            SimpleShuffleDungeons();
            List<string> oldManEntrances = [.. Shared.InvertedOldManEntrances];
            List<Cave> caves = [.. caveSets];
            List<Cave> threeExitCaves = [.. threeSets];
            List<string> singleDoors = [.. Shared.SingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.InvertedBombShopSingleCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors];
            List<string> doorTargets = [.. Shared.InvertedSingleCaveTargets];
            List<(string, string)> twoDoorCaves = [.. Shared.InvertedTwoDoorCavesDirectional];
            draws.Shuffle(twoDoorCaves);
            draws.Shuffle(caves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = twoDoorCaves.Pop();
                var (exit1, exit2) = caves.Pop();
                ConnectTwoWay(entrance1, exit1);
                ConnectTwoWay(entrance2, exit2);
            }
            twoDoorCaves = [.. Shared.InvertedTwoDoorCaves];
            draws.Shuffle(twoDoorCaves);
            while (twoDoorCaves.Count > 0)
            {
                var (entrance1, entrance2) = twoDoorCaves.Pop();
                var (exit1, exit2) = caves.Pop();
                ConnectTwoWay(entrance1, exit1);
                ConnectTwoWay(entrance2, exit2);
            }
            var linksHouseDoors = new List<string>([.. bombShopDoors,
                .. blacksmithDoors]).Where(i => !new List<string>([.. Shared.InvertedDarkSanctuaryDoors,
                .. Shared.IsolatedLHDoors]).Contains(i)).ToList();
            var linksHouse = draws.One([.. linksHouseDoors]);
            ConnectTwoWay(linksHouse, "Inverted Links House Exit");
            if (bombShopDoors.Contains(linksHouse))
                bombShopDoors.Drop(linksHouse);
            if (blacksmithDoors.Contains(linksHouse))
                blacksmithDoors.Drop(linksHouse);
            if (oldManEntrances.Contains(linksHouse))
                oldManEntrances.Drop(linksHouse);
            var sancDoors = Shared.InvertedDarkSanctuaryDoors.Where(door => bombShopDoors.Contains(door)).ToList();
            var sancDoor = draws.One(sancDoors);
            bombShopDoors.Drop(sancDoor);
            ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
            world.Entrance("Inverted Dark Sanctuary Exit").Connect(world.Entrance(sancDoor).ParentRegion);
            List<string> lwDmEntrances = ["Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Paradox Cave (Top)", "Old Man House (Bottom)",
                "Fairy Ascension Cave (Bottom)", "Fairy Ascension Cave (Top)", "Spiral Cave (Bottom)", "Old Man Cave (East)",
                "Death Mountain Return Cave (East)", "Spiral Cave", "Old Man House (Top)", "Spectacle Rock Cave", "Spectacle Rock Cave Peak",
                "Spectacle Rock Cave (Bottom)"];
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay("Bumper Cave (Bottom)", "Old Man Cave Exit (West)");
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            if (oldManExit == "Spike Cave")
            {
                bombShopDoors.Drop("Spike Cave");
                bombShopDoors.AddRange(oldManEntrances);
            }
            caves.AddRange([.. oldManSets]);
            caves.AddRange([.. threeExitCaves]);
            ConnectCaves(lwDmEntrances, [], caves);
            ScrambleInvertedHoles();
            draws.Shuffle(blacksmithDoors);
            var blacksmithHut = blacksmithDoors.Pop();
            ConnectEntrance(blacksmithHut, "Blacksmiths Hut");
            bombShopDoors.AddRange(blacksmithDoors);
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            singleDoors.AddRange(bombShopDoors);
            ConnectDoors(["Tavern North"], ["Tavern"]);
            ConnectDoors(singleDoors, doorTargets);
        }
        else if (Options.EntranceShuffle == "restricted")
        {
            SimpleShuffleDungeons();
            List<string> lwEntrances = [.. Shared.InvertedLWEntrances, .. Shared.InvertedLWSingleCaveDoors];
            List<string> dwEntrances = [.. Shared.InvertedDWEntrances, .. Doors.InvertedDWSingleCaveDoors, .. Shared.InvertedOldManEntrances];
            List<string> lwMustExits = [.. Shared.InvertedLWEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.InvertedOldManEntrances];
            List<Cave> caves = [.. caveSets, .. threeSets, .. oldManSets];
            List<string> singleDoors = [.. Shared.SingleCaveDoors];
            List<string> bombShopDoors = [.. Doors.InvertedBombShopSingleCaveDoors, .. Shared.InvertedBombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.InvertedBlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.InvertedSingleCaveTargets];
            var linksHouseDoors = new List<string>([.. lwEntrances, .. dwEntrances,
                .. lwMustExits]).Where(i => !new List<string>([.. Shared.InvertedDarkSanctuaryDoors, .. Shared.IsolatedLHDoors]).Contains(i)).ToList();
            var linksHouse = draws.One([.. linksHouseDoors]);
            ConnectTwoWay(linksHouse, "Inverted Links House Exit");
            if (lwEntrances.Contains(linksHouse))
                lwEntrances.Drop(linksHouse);
            else if (dwEntrances.Contains(linksHouse))
                dwEntrances.Drop(linksHouse);
            else if (lwMustExits.Contains(linksHouse))
                lwMustExits.Drop(linksHouse);
            var sancDoors = Shared.InvertedDarkSanctuaryDoors.Where(door => dwEntrances.Contains(door)).ToList();
            var sancDoor = draws.One(sancDoors);
            dwEntrances.Drop(sancDoor);
            ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
            world.Entrance("Inverted Dark Sanctuary Exit").Connect(world.Entrance(sancDoor).ParentRegion);
            ConnectDoors(["Tavern North"], ["Tavern"]);
            ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
            oldManEntrances = oldManEntrances.Where(door => dwEntrances.Contains(door)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            dwEntrances.Drop(oldManExit);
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
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            if (lwEntrances.Contains(bombShop))
                lwEntrances.Drop(bombShop);
            if (dwEntrances.Contains(bombShop))
                dwEntrances.Drop(bombShop);
            draws.Shuffle(dwEntrances);
            var oldManEntrance = dwEntrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectCaves(lwEntrances, dwEntrances, caves);
            ScrambleInvertedHoles();
            List<string> doors = [.. lwEntrances, .. dwEntrances];
            ConnectDoors(doors, doorTargets);
        }
        else if (Options.EntranceShuffle == "full")
        {
            SkullWoodsShuffle();
            List<string> lwEntrances = [.. Shared.InvertedLWEntrances, .. Shared.InvertedLWDungeonEntrances, .. Shared.InvertedLWSingleCaveDoors];
            List<string> dwEntrances = [.. Shared.InvertedDWEntrances, .. Shared.InvertedDWDungeonEntrances, .. Doors.InvertedDWSingleCaveDoors,
                .. Shared.InvertedOldManEntrances];
            List<string> lwMustExits = [.. Shared.InvertedLWDungeonEntrancesMustExit, .. Shared.InvertedLWEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.InvertedOldManEntrances, .. Shared.OldManEntrances, "Inverted Agahnims Tower", "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets];
            List<string> bombShopDoors = [.. Doors.InvertedBombShopSingleCaveDoors, .. Shared.InvertedBombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.InvertedBlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.InvertedSingleCaveTargets];
            List<Cave> oldManHouse = [.. oldManSets];
            if (draws.Between(0, 1) == 0)
            {
                lwMustExits.Add("Desert Palace Entrance (North)");
                lwEntrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                lwMustExits.Add("Desert Palace Entrance (West)");
                lwEntrances.Add("Desert Palace Entrance (North)");
            }
            ConnectDoors(["Tavern North"], ["Tavern"]);
            lwEntrances.Add("Hyrule Castle Entrance (South)");
            lwEntrances.Add("Inverted Ganons Tower");
            caves.Add("Inverted Ganons Tower Exit");
            List<string> hcLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower"];
            List<string> allEntrancesAga = [.. lwEntrances, .. dwEntrances];
            var agaDoors = allEntrancesAga.ToList();
            draws.Shuffle(agaDoors);
            var agaDoor = agaDoors.Pop();
            if (hcLedgeEntrances.Contains(agaDoor))
            {
                lwEntrances.Drop(agaDoor);
                hcLedgeEntrances.Drop(agaDoor);
                draws.Shuffle(hcLedgeEntrances);
                var hcLedgeMustExit = hcLedgeEntrances.Pop();
                lwEntrances.Drop(hcLedgeMustExit);
                lwMustExits.Add(hcLedgeMustExit);
            }
            else if (lwEntrances.Contains(agaDoor))
                lwEntrances.Drop(agaDoor);
            else
                dwEntrances.Drop(agaDoor);
            ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
            caves.Drop("Inverted Agahnims Tower Exit");
            var linksHouseDoors = new List<string>([.. lwEntrances, .. dwEntrances,
                .. lwMustExits]).Where(i => !new List<string>([.. Shared.InvertedDarkSanctuaryDoors, .. Shared.IsolatedLHDoors]).Contains(i)).ToList();
            var linksHouse = draws.One([.. linksHouseDoors]);
            ConnectTwoWay(linksHouse, "Inverted Links House Exit");
            if (lwEntrances.Contains(linksHouse))
                lwEntrances.Drop(linksHouse);
            if (dwEntrances.Contains(linksHouse))
                dwEntrances.Drop(linksHouse);
            if (lwMustExits.Contains(linksHouse))
                lwMustExits.Drop(linksHouse);
            var sancDoors = Shared.InvertedDarkSanctuaryDoors.Where(door => dwEntrances.Contains(door)).ToList();
            var sancDoor = draws.One(sancDoors);
            dwEntrances.Drop(sancDoor);
            ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
            world.Entrance("Inverted Dark Sanctuary Exit").Connect(world.Entrance(sancDoor).ParentRegion);
            if (draws.Between(0, 1) == 0)
            {
                caves.AddRange(oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
                if (caves.Remove(oldManHouse[0]))
                    ConnectCaves(lwEntrances, [], oldManHouse);
            }
            else
            {
                ConnectCaves(dwEntrances, [], oldManHouse);
                ConnectMandatoryExits(lwEntrances, caves, lwMustExits);
            }
            ConnectCaves(lwEntrances, [], [Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)", "Hyrule Castle Exit (South)")]);
            oldManEntrances = oldManEntrances.Where(door => new List<string>([.. dwEntrances, .. lwEntrances]).Contains(door)).ToList();
            draws.Shuffle(oldManEntrances);
            var oldManExit = oldManEntrances.Pop();
            ConnectTwoWay(oldManExit, "Old Man Cave Exit (East)");
            string oldManWorld = null;
            if (dwEntrances.Contains(oldManExit))
            {
                dwEntrances.Drop(oldManExit);
                oldManWorld = "dark";
            }
            else if (lwEntrances.Contains(oldManExit))
            {
                lwEntrances.Drop(oldManExit);
                oldManWorld = "light";
            }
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
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            if (lwEntrances.Contains(bombShop))
                lwEntrances.Drop(bombShop);
            if (dwEntrances.Contains(bombShop))
                dwEntrances.Drop(bombShop);
            if (oldManWorld == "light")
            {
                draws.Shuffle(lwEntrances);
                var oldManEntrance = lwEntrances.Pop();
                ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            }
            else if (oldManWorld == "dark")
            {
                draws.Shuffle(dwEntrances);
                var oldManEntrance = dwEntrances.Pop();
                ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            }
            ConnectCaves(lwEntrances, dwEntrances, caves);
            ScrambleInvertedHoles();
            List<string> doors = [.. lwEntrances, .. dwEntrances];
            ConnectDoors(doors, doorTargets);
        }
        else if (Options.EntranceShuffle == "crossed")
        {
            SkullWoodsShuffle();
            List<string> entrances = [.. Shared.InvertedLWEntrances, .. Shared.InvertedLWDungeonEntrances, .. Shared.InvertedLWSingleCaveDoors,
                .. Shared.InvertedOldManEntrances, .. Shared.InvertedDWEntrances, .. Shared.InvertedDWDungeonEntrances,
                .. Doors.InvertedDWSingleCaveDoors];
            List<string> mustExits = [.. Shared.InvertedLWEntrancesMustExit, .. Shared.InvertedLWDungeonEntrancesMustExit];
            List<string> oldManEntrances = [.. Shared.InvertedOldManEntrances, .. Shared.OldManEntrances, "Inverted Agahnims Tower", "Tower of Hera"];
            List<Cave> caves = [.. caveSets, .. dungeonSets, .. threeSets, .. oldManSets];
            List<string> bombShopDoors = [.. Doors.InvertedBombShopSingleCaveDoors, .. Shared.InvertedBombShopMultiCaveDoors];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.InvertedBlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.InvertedSingleCaveTargets];
            if (draws.Between(0, 1) == 0)
            {
                mustExits.Add("Desert Palace Entrance (North)");
                entrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                mustExits.Add("Desert Palace Entrance (West)");
                entrances.Add("Desert Palace Entrance (North)");
            }
            caves.Add(Cave.Of(draws.Some(["Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"], 3)));
            entrances.Add("Hyrule Castle Entrance (South)");
            entrances.Add("Inverted Ganons Tower");
            caves.Add("Inverted Ganons Tower Exit");
            List<string> hcLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower"];
            var agaDoor = draws.One([.. entrances]);
            if (hcLedgeEntrances.Contains(agaDoor))
            {
                hcLedgeEntrances.Drop(agaDoor);
                draws.Shuffle(hcLedgeEntrances);
                var hcLedgeMustExit = hcLedgeEntrances.Pop();
                entrances.Drop(hcLedgeMustExit);
                mustExits.Add(hcLedgeMustExit);
            }
            entrances.Drop(agaDoor);
            ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
            caves.Drop("Inverted Agahnims Tower Exit");
            var linksHouseDoors = new List<string>([.. entrances, .. mustExits]).Where(i => !new List<string>([.. Shared.InvertedDarkSanctuaryDoors,
                .. Shared.IsolatedLHDoors]).Contains(i)).ToList();
            var linksHouse = draws.One([.. linksHouseDoors]);
            ConnectTwoWay(linksHouse, "Inverted Links House Exit");
            if (entrances.Contains(linksHouse))
                entrances.Drop(linksHouse);
            else if (mustExits.Contains(linksHouse))
                mustExits.Drop(linksHouse);
            var sancDoors = Shared.InvertedDarkSanctuaryDoors.Where(door => entrances.Contains(door)).ToList();
            var sancDoor = draws.One(sancDoors);
            entrances.Drop(sancDoor);
            ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
            world.Entrance("Inverted Dark Sanctuary Exit").Connect(world.Entrance(sancDoor).ParentRegion);
            ConnectDoors(["Tavern North"], ["Tavern"]);
            ConnectMandatoryExits(entrances, caves, mustExits);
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
            bombShopDoors = bombShopDoors.Where(door => entrances.Contains(door)).ToList();
            draws.Shuffle(bombShopDoors);
            var bombShop = bombShopDoors.Pop();
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
            entrances.Drop(bombShop);
            draws.Shuffle(entrances);
            var oldManEntrance = entrances.Pop();
            ConnectTwoWay(oldManEntrance, "Old Man Cave Exit (West)");
            ConnectCaves(entrances, [], caves);
            ScrambleInvertedHoles();
            ConnectDoors(entrances, doorTargets);
        }
        else if (Options.EntranceShuffle == "insanity")
        {
            List<string> entrances = [.. Shared.InvertedLWEntrances, .. Shared.InvertedLWDungeonEntrances, .. Shared.InvertedDWEntrances,
                .. Shared.InvertedDWDungeonEntrances, .. Shared.InvertedOldManEntrances, .. Shared.OldManEntrances,
                "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)", "Skull Woods First Section Door",
                "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave", "Sanctuary", "Lost Woods Hideout Stump", "Lumberjack Tree Cave",
                "Hyrule Castle Entrance (South)"];
            List<string> entrancesMustExits = [.. Shared.InvertedLWEntrancesMustExit, .. Shared.InvertedLWDungeonEntrancesMustExit];
            List<string> doors = [.. Shared.InvertedLWEntrances, .. Shared.InvertedLWDungeonEntrances, .. Shared.InvertedLWEntrancesMustExit,
                .. Shared.InvertedLWDungeonEntrancesMustExit, "Kakariko Well Cave", "Bat Cave Cave", "North Fairy Cave", "Sanctuary",
                "Lost Woods Hideout Stump", "Lumberjack Tree Cave", "Hyrule Castle Secret Entrance Stairs", .. Shared.InvertedOldManEntrances,
                .. Shared.InvertedDWEntrances, .. Shared.InvertedDWDungeonEntrances, "Skull Woods First Section Door",
                "Skull Woods Second Section Door (East)", "Skull Woods Second Section Door (West)", .. Shared.InvertedLWSingleCaveDoors,
                .. Doors.InvertedDWSingleCaveDoors, "Desert Palace Entrance (West)", "Desert Palace Entrance (North)"];
            if (draws.Between(0, 1) == 0)
            {
                entrancesMustExits.Add("Desert Palace Entrance (North)");
                entrances.Add("Desert Palace Entrance (West)");
            }
            else
            {
                entrancesMustExits.Add("Desert Palace Entrance (West)");
                entrances.Add("Desert Palace Entrance (North)");
            }
            List<string> bombShopDoors = [.. Doors.InvertedBombShopSingleCaveDoors, .. Shared.InvertedBombShopMultiCaveDoors,
                "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance"];
            List<string> blacksmithDoors = [.. Shared.BlacksmithSingleCaveDoors, .. Shared.InvertedBlacksmithMultiCaveDoors];
            List<string> doorTargets = [.. Shared.InvertedSingleCaveTargets];
            draws.Shuffle(doors);
            List<string> oldManEntrances = [.. Shared.InvertedOldManEntrances, .. Shared.OldManEntrances, "Tower of Hera", "Inverted Agahnims Tower"];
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
            holeEntrances.Add("Hyrule Castle Secret Entrance Drop");
            holeTargets.Add("Hyrule Castle Secret Entrance");
            entrances.Add("Hyrule Castle Secret Entrance Stairs");
            caves.Add("Hyrule Castle Secret Entrance Exit");
            entrances.Add("Inverted Ganons Tower");
            caves.AddRange(["Inverted Ganons Tower Exit", "Pyramid Exit"]);
            holeEntrances.Add("Inverted Pyramid Hole");
            holeTargets.Add("Pyramid");
            doors.AddRange(["Inverted Ganons Tower", "Inverted Pyramid Entrance"]);
            draws.Shuffle(holeEntrances);
            draws.Shuffle(holeTargets);
            draws.Shuffle(entrances);
            foreach (string hole in holeEntrances)
                ConnectEntrance(hole, holeTargets.Pop());
            doors.Add("Hyrule Castle Entrance (South)");
            caves.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
            var linksHouseDoors = new List<string>([.. entrances,
                .. entrancesMustExits]).Where(i => !new List<string>([.. Shared.InvertedDarkSanctuaryDoors,
                .. Shared.IsolatedLHDoors]).Contains(i)).ToList();
            var linksHouse = draws.One([.. linksHouseDoors]);
            ConnectTwoWay(linksHouse, "Inverted Links House Exit");
            if (entrances.Contains(linksHouse))
                entrances.Drop(linksHouse);
            else if (entrancesMustExits.Contains(linksHouse))
                entrancesMustExits.Drop(linksHouse);
            doors.Drop(linksHouse);
            var sancDoors = Shared.InvertedDarkSanctuaryDoors.Where(door => entrances.Contains(door)).ToList();
            var sancDoor = draws.One(sancDoors);
            entrances.Drop(sancDoor);
            doors.Drop(sancDoor);
            ConnectEntrance(sancDoor, "Inverted Dark Sanctuary");
            world.Entrance("Inverted Dark Sanctuary Exit").Connect(world.Entrance(sancDoor).ParentRegion);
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
            ConnectEntrance(bombShop, "Inverted Big Bomb Shop");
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
        if (world.Entrance("Inverted Pyramid Hole").ConnectedRegion.Name != "Pyramid")
            world.GanonAtPyramid = false;
        if (world.Entrance("Inverted Ganons Tower").ConnectedRegion.Name != "Ganons Tower (Entrance)")
            world.GanonsTowerVanilla = false;
    }

    private void ScrambleInvertedHoles()
    {
        List<(string, string)> holeEntrances = [("Kakariko Well Cave", "Kakariko Well Drop"), ("Bat Cave Cave", "Bat Cave Drop"),
            ("North Fairy Cave", "North Fairy Cave Drop"), ("Lost Woods Hideout Stump", "Lost Woods Hideout Drop"),
            ("Lumberjack Tree Cave", "Lumberjack Tree Tree"), ("Sanctuary", "Sanctuary Grave")];
        List<(string, string)> holeTargets = [("Kakariko Well Exit", "Kakariko Well (top)"), ("Bat Cave Exit", "Bat Cave (right)"),
            ("North Fairy Cave Exit", "North Fairy Cave"), ("Lost Woods Hideout Exit", "Lost Woods Hideout (top)"),
            ("Lumberjack Tree Exit", "Lumberjack Tree (top)")];
        holeTargets.Add(("Pyramid Exit", "Pyramid"));
        holeEntrances.Add(("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance Drop"));
        holeTargets.Add(("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance"));
        if (Options.EntranceShuffle == "crossed")
            holeTargets.Add(("Sanctuary Exit", "Sewer Drop"));
        draws.Shuffle(holeTargets);
        var (exit, target) = holeTargets.Pop();
        ConnectTwoWay("Inverted Pyramid Entrance", exit);
        ConnectEntrance("Inverted Pyramid Hole", target);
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
