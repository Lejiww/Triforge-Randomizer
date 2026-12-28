// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using static Randomizer.Alttpr.Doors.Lists;
using Shared = Randomizer.Alttpr.Doors.Doors;
using Cave = Randomizer.Alttpr.Doors.Cave;

namespace Randomizer.Archipelago;

internal sealed partial class Links
{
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
        if (Options.Mode != "inverted")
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
        if (Options.Mode == "open" || Options.Mode == "inverted")
            multiDungeons.Add("Hyrule Castle");
        draws.Shuffle(multiDungeons);
        var dpTarget = multiDungeons[0];
        var trTarget = multiDungeons[1];
        string hcTarget = null;
        if (Options.Mode is not ("open" or "inverted"))
            hcTarget = "Hyrule Castle";
        else
            hcTarget = multiDungeons[2];
        if (Options.Mode != "inverted")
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

    private void CrossedShuffleDungeons()
    {
        var lwEntrances = Shared.LWDungeonEntrances.ToList();
        var dwEntrances = Shared.DWDungeonEntrances.ToList();
        foreach (var (exitname, regionname) in Doors.DefaultConnections)
            ConnectSimple(exitname, regionname);
        SkullWoodsShuffle();
        var dungeonExits = Shared.DungeonExitsBase.ToList();
        List<string> dungeonEntrances = [.. lwEntrances, .. dwEntrances];
        dungeonEntrances.Add("Ganons Tower");
        dungeonExits.Add("Ganons Tower Exit");
        if (Options.Mode == "standard")
            ConnectTwoWay("Hyrule Castle Entrance (South)", "Hyrule Castle Exit (South)");
        else
        {
            dungeonExits.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
            dungeonEntrances.Add("Hyrule Castle Entrance (South)");
        }
        ConnectMandatoryExits(dungeonEntrances, dungeonExits, [.. Shared.LWDungeonEntrancesMustExit, .. Shared.DWDungeonEntrancesMustExit]);
        if (Options.Mode == "standard")
            ConnectCaves(dungeonEntrances, [], [Cave.Of("Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)")]);
        ConnectCaves(dungeonEntrances, [], dungeonExits);
    }

    private void InvertedCrossedShuffleDungeons()
    {
        var lwEntrances = Shared.InvertedLWDungeonEntrances.ToList();
        var dwEntrances = Shared.InvertedDWDungeonEntrances.ToList();
        List<string> lwDungeonEntrancesMustExit = [.. Shared.InvertedLWDungeonEntrancesMustExit];
        foreach (var (exitname, regionname) in Doors.InvertedDefaultConnections)
            ConnectSimple(exitname, regionname);
        SkullWoodsShuffle();
        var dungeonExits = Shared.InvertedDungeonExitsBase.ToList();
        List<string> dungeonEntrances = [.. lwEntrances, .. dwEntrances];
        if (draws.Between(0, 1) == 1)
        {
            lwDungeonEntrancesMustExit.Add("Desert Palace Entrance (North)");
            dungeonEntrances.Add("Desert Palace Entrance (West)");
        }
        else
        {
            lwDungeonEntrancesMustExit.Add("Desert Palace Entrance (West)");
            dungeonEntrances.Add("Desert Palace Entrance (North)");
        }
        dungeonExits.Add(Cave.Of("Hyrule Castle Exit (South)", "Hyrule Castle Exit (West)", "Hyrule Castle Exit (East)"));
        dungeonEntrances.Add("Hyrule Castle Entrance (South)");
        dungeonEntrances.Add("Inverted Ganons Tower");
        dungeonExits.Add("Inverted Ganons Tower Exit");
        List<string> hcLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower"];
        draws.Shuffle(dungeonEntrances);
        var agaDoor = dungeonEntrances.Pop();
        if (hcLedgeEntrances.Contains(agaDoor))
        {
            hcLedgeEntrances.Drop(agaDoor);
            draws.Shuffle(hcLedgeEntrances);
            var hcLedgeMustExit = hcLedgeEntrances.Pop();
            dungeonEntrances.Drop(hcLedgeMustExit);
            lwDungeonEntrancesMustExit.Add(hcLedgeMustExit);
        }
        ConnectTwoWay(agaDoor, "Inverted Agahnims Tower Exit");
        dungeonExits.Drop("Inverted Agahnims Tower Exit");
        ConnectMandatoryExits(dungeonEntrances, dungeonExits, lwDungeonEntrancesMustExit);
        ConnectCaves(dungeonEntrances, [], dungeonExits);
    }
}
