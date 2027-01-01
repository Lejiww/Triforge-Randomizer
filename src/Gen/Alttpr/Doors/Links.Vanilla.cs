// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Links
{
    /// <summary>Every door where the game has it: nothing is written but the doors the inverted world moves.</summary>
    public void LinkVanilla()
    {
        ConnectFixed();
        foreach (var (way, region) in s_everywhere.Concat(world.Mode == "inverted" ? s_inverted : s_normal))
            ConnectSimple(way, region);
        if (world.Mode != "inverted")
            return;
        foreach (var (door, exit) in s_moved)
            ConnectTwoWay(door, exit);
        ConnectEntrance("Inverted Big Bomb Shop", "Inverted Big Bomb Shop");
        ConnectEntrance("Bumper Cave (Top)", "Dark Death Mountain Healer Fairy");
        Log.Clear();
    }

    private static readonly (string Way, string Region)[] s_everywhere =
    [
        ("Blinds Hideout", "Blinds Hideout"), ("Hyrule Castle Secret Entrance Drop", "Hyrule Castle Secret Entrance"), ("Dam", "Dam"),
        ("Tavern North", "Tavern"), ("Chicken House", "Chicken House"), ("Aginahs Cave", "Aginahs Cave"), ("Sahasrahlas Hut", "Sahasrahlas Hut"),
        ("Kakariko Well Drop", "Kakariko Well (top)"), ("Kakariko Well Cave", "Kakariko Well (bottom)"), ("Blacksmiths Hut", "Blacksmiths Hut"),
        ("Bat Cave Cave", "Bat Cave (left)"), ("Sick Kids House", "Sick Kids House"), ("Lost Woods Hideout Drop", "Lost Woods Hideout (top)"),
        ("Lost Woods Hideout Stump", "Lost Woods Hideout (bottom)"), ("Lumberjack Tree Tree", "Lumberjack Tree (top)"),
        ("Lumberjack Tree Cave", "Lumberjack Tree (bottom)"), ("Mini Moldorm Cave", "Mini Moldorm Cave"), ("Ice Rod Cave", "Ice Rod Cave"),
        ("Bonk Rock Cave", "Bonk Rock Cave"), ("Library", "Library"), ("Potion Shop", "Potion Shop"), ("Two Brothers House (East)", "Two Brothers House"),
        ("Eastern Palace", "Eastern Palace"), ("Sanctuary", "Sanctuary"), ("Sanctuary Grave", "Sewer Drop"), ("Elder House (East)", "Elder House"),
        ("Elder House (West)", "Elder House"), ("North Fairy Cave", "North Fairy Cave"), ("North Fairy Cave Drop", "North Fairy Cave"),
        ("Lost Woods Gamble", "Lost Woods Gamble"), ("Snitch Lady (East)", "Snitch Lady (East)"), ("Snitch Lady (West)", "Snitch Lady (West)"),
        ("Tavern (Front)", "Tavern (Front)"), ("Bush Covered House", "Bush Covered House"), ("Light World Bomb Hut", "Light World Bomb Hut"),
        ("Kakariko Shop", "Kakariko Shop"), ("Long Fairy Cave", "Long Fairy Cave"), ("Good Bee Cave", "Good Bee Cave"), ("20 Rupee Cave", "20 Rupee Cave"),
        ("Cave Shop (Lake Hylia)", "Cave Shop (Lake Hylia)"), ("Waterfall of Wishing", "Waterfall of Wishing"), ("Bonk Fairy (Light)", "Bonk Fairy (Light)"),
        ("50 Rupee Cave", "50 Rupee Cave"), ("Fortune Teller (Light)", "Fortune Teller (Light)"), ("Lake Hylia Fairy", "Lake Hylia Healer Fairy"),
        ("Light Hype Fairy", "Swamp Healer Fairy"), ("Desert Fairy", "Desert Healer Fairy"), ("Lumberjack House", "Lumberjack House"),
        ("Lake Hylia Fortune Teller", "Lake Hylia Fortune Teller"), ("Kakariko Gamble Game", "Kakariko Gamble Game"), ("Capacity Upgrade", "Capacity Upgrade"),
        ("Kings Grave", "Kings Grave"), ("North Fairy Cave Exit", "Light World"), ("Elder House Exit (East)", "Light World"),
        ("Elder House Exit (West)", "Light World"), ("Kakariko Well Exit", "Light World"), ("Bat Cave Drop", "Bat Cave (right)"),
        ("Bat Cave Exit", "Light World"), ("Lost Woods Hideout Exit", "Light World"), ("Lumberjack Tree Exit", "Light World"), ("Cave 45", "Cave 45"),
        ("Graveyard Cave", "Graveyard Cave"), ("Two Brothers House Exit (East)", "Light World"), ("Two Brothers House Exit (West)", "Maze Race Ledge"),
        ("Two Brothers House (West)", "Two Brothers House"), ("Desert Palace Entrance (West)", "Desert Palace Main (Outer)"),
        ("Checkerboard Cave", "Checkerboard Cave"), ("Desert Palace Entrance (South)", "Desert Palace Main (Inner)"),
        ("Desert Palace Entrance (East)", "Desert Palace Main (Outer)"), ("Desert Palace Entrance (North)", "Desert Palace North"),
        ("Desert Palace Exit (West)", "Desert Ledge"), ("Desert Palace Exit (East)", "Desert Palace Lone Stairs"),
        ("Desert Palace Exit (South)", "Desert Palace Stairs"), ("Desert Palace Exit (North)", "Desert Palace Entrance (North) Spot"),
        ("Eastern Palace Exit", "Light World"), ("Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Secret Entrance"),
        ("Hyrule Castle Entrance (South)", "Hyrule Castle"), ("Hyrule Castle Entrance (East)", "Hyrule Castle"),
        ("Hyrule Castle Entrance (West)", "Hyrule Castle"), ("Hyrule Castle Exit (East)", "Hyrule Castle Ledge"),
        ("Hyrule Castle Exit (West)", "Hyrule Castle Ledge"), ("Sanctuary Exit", "Light World"), ("Old Man House Exit (Bottom)", "Death Mountain"),
        ("Old Man House Exit (Top)", "Death Mountain"), ("Old Man House (Bottom)", "Old Man House"), ("Old Man House (Top)", "Old Man House Back"),
        ("Death Mountain Return Cave (East)", "Death Mountain Return Cave"), ("Spectacle Rock Cave", "Spectacle Rock Cave (Top)"),
        ("Spectacle Rock Cave Peak", "Spectacle Rock Cave (Peak)"), ("Spectacle Rock Cave (Bottom)", "Spectacle Rock Cave (Bottom)"),
        ("Death Mountain Return Cave Exit (East)", "Death Mountain"), ("Spectacle Rock Cave Exit (Top)", "Death Mountain"),
        ("Spectacle Rock Cave Exit", "Death Mountain"), ("Spectacle Rock Cave Exit (Peak)", "Death Mountain"), ("Paradox Cave (Bottom)", "Paradox Cave Front"),
        ("Paradox Cave (Middle)", "Paradox Cave"), ("Hookshot Fairy", "Hookshot Fairy"), ("Spiral Cave (Bottom)", "Spiral Cave (Bottom)"),
        ("Paradox Cave Exit (Bottom)", "East Death Mountain (Bottom)"), ("Paradox Cave Exit (Middle)", "East Death Mountain (Bottom)"),
        ("Paradox Cave Exit (Top)", "East Death Mountain (Top)"), ("Paradox Cave (Top)", "Paradox Cave"), ("Spiral Cave", "Spiral Cave (Top)"),
        ("Spiral Cave Exit (Top)", "Spiral Cave Ledge"), ("Spiral Cave Exit", "East Death Mountain (Bottom)"),
        ("Fairy Ascension Cave (Bottom)", "Fairy Ascension Cave (Bottom)"), ("Fairy Ascension Cave Exit (Bottom)", "Fairy Ascension Plateau"),
        ("Fairy Ascension Cave Exit (Top)", "Fairy Ascension Ledge"), ("Fairy Ascension Cave (Top)", "Fairy Ascension Cave (Top)"),
        ("Tower of Hera", "Tower of Hera (Bottom)"), ("Tower of Hera Exit", "Death Mountain (Top)"), ("Pyramid Fairy", "Pyramid Fairy"),
        ("Palace of Darkness", "Palace of Darkness (Entrance)"), ("Dark Lake Hylia Fairy", "Dark Lake Hylia Healer Fairy"),
        ("Palace of Darkness Hint", "Palace of Darkness Hint"), ("East Dark World Hint", "East Dark World Hint"),
        ("Dark World Potion Shop", "Dark World Potion Shop"), ("Hype Cave", "Hype Cave"), ("Swamp Palace", "Swamp Palace (Entrance)"),
        ("Archery Game", "Archery Game"), ("Bonk Fairy (Dark)", "Bonk Fairy (Dark)"), ("Dark Lake Hylia Shop", "Dark Lake Hylia Shop"),
        ("Ice Palace", "Ice Palace (Entrance)"), ("Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Healer Fairy"),
        ("Dark Lake Hylia Ledge Hint", "Dark Lake Hylia Ledge Hint"), ("Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Spike Cave"),
        ("Brewery", "Brewery"), ("C-Shaped House", "C-Shaped House"), ("Chest Game", "Chest Game"), ("Thieves Town", "Thieves Town (Entrance)"),
        ("Red Shield Shop", "Red Shield Shop"), ("Fortune Teller (Dark)", "Fortune Teller (Dark)"),
        ("Dark World Lumberjack Shop", "Dark World Lumberjack Shop"), ("Dark World Shop", "Village of Outcasts Shop"),
        ("Dark World Hammer Peg Cave", "Dark World Hammer Peg Cave"), ("Skull Woods First Section Hole (East)", "Skull Woods First Section (Right)"),
        ("Skull Woods First Section Hole (West)", "Skull Woods First Section (Left)"),
        ("Skull Woods First Section Hole (North)", "Skull Woods First Section (Top)"), ("Skull Woods First Section Door", "Skull Woods First Section"),
        ("Skull Woods Second Section Door (East)", "Skull Woods Second Section"), ("Skull Woods Second Section Hole", "Skull Woods Second Section (Drop)"),
        ("Skull Woods Second Section Door (West)", "Skull Woods Second Section"), ("Skull Woods Final Section", "Skull Woods Final Section (Entrance)"),
        ("Misery Mire", "Misery Mire (Entrance)"), ("Mire Shed", "Mire Shed"), ("Dark Desert Hint", "Dark Desert Hint"),
        ("Dark Desert Fairy", "Dark Desert Healer Fairy"), ("Spike Cave", "Spike Cave"), ("Superbunny Cave (Top)", "Superbunny Cave"),
        ("Hookshot Cave", "Hookshot Cave"), ("Turtle Rock", "Turtle Rock (Entrance)"), ("Dark Death Mountain Ledge (East)", "Turtle Rock (Big Chest)"),
        ("Dark Death Mountain Ledge (West)", "Turtle Rock (Second Section)"), ("Turtle Rock Isolated Ledge Entrance", "Turtle Rock (Eye Bridge)"),
        ("Superbunny Cave (Bottom)", "Superbunny Cave"), ("Cave Shop (Dark Death Mountain)", "Cave Shop (Dark Death Mountain)"),
        ("Superbunny Cave Exit (Bottom)", "Dark Death Mountain (East Bottom)"), ("Hookshot Cave Exit (North)", "Death Mountain Floating Island (Dark World)"),
        ("Hookshot Cave Back Entrance", "Hookshot Cave"), ("Mimic Cave", "Mimic Cave"), ("Swamp Palace Exit", "South Dark World"),
        ("Thieves Town Exit", "West Dark World"), ("Skull Woods First Section Exit", "Skull Woods Forest"),
        ("Skull Woods Second Section Exit (East)", "Skull Woods Forest"), ("Skull Woods Second Section Exit (West)", "Skull Woods Forest (West)"),
        ("Skull Woods Final Section Exit", "Skull Woods Forest (West)"), ("Misery Mire Exit", "Dark Desert"),
        ("Turtle Rock Ledge Exit (West)", "Dark Death Mountain Ledge"), ("Turtle Rock Ledge Exit (East)", "Dark Death Mountain Ledge"),
        ("Turtle Rock Isolated Ledge Exit", "Dark Death Mountain Isolated Ledge"), ("Palace of Darkness Exit", "East Dark World"),
    ];

    private static readonly (string Way, string Region)[] s_normal =
    [
        ("Links House", "Links House"), ("Old Man Cave (West)", "Old Man Cave"), ("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Courtyard"),
        ("Links House Exit", "Light World"), ("Chris Houlihan Room Exit", "Light World"), ("Agahnims Tower", "Agahnims Tower"),
        ("Hyrule Castle Exit (South)", "Hyrule Castle Courtyard"), ("Agahnims Tower Exit", "Hyrule Castle Ledge"),
        ("Old Man Cave Exit (East)", "Death Mountain"), ("Old Man Cave Exit (West)", "Light World"), ("Old Man Cave (East)", "Old Man Cave"),
        ("Death Mountain Return Cave Exit (West)", "Death Mountain Return Ledge"), ("Death Mountain Return Cave (West)", "Death Mountain Return Cave"),
        ("Pyramid Hole", "Pyramid"), ("Big Bomb Shop", "Big Bomb Shop"), ("Dark Sanctuary Hint", "Dark Sanctuary Hint"),
        ("Bumper Cave (Bottom)", "Bumper Cave"), ("Bumper Cave Exit (Bottom)", "Bumper Cave Entrance"), ("Bumper Cave Exit (Top)", "Bumper Cave Ledge"),
        ("Bumper Cave (Top)", "Bumper Cave"), ("Dark Death Mountain Fairy", "Dark Death Mountain Healer Fairy"), ("Ganons Tower", "Ganons Tower (Entrance)"),
        ("Superbunny Cave Exit (Top)", "Dark Death Mountain (Top)"), ("Hookshot Cave Exit (South)", "Dark Death Mountain (Top)"),
        ("Ice Palace Exit", "Dark Lake Hylia Central Island"), ("Turtle Rock Exit (Front)", "Dark Death Mountain (Top)"),
        ("Ganons Tower Exit", "Dark Death Mountain (Top)"), ("Pyramid Exit", "Pyramid Ledge"), ("Pyramid Entrance", "Bottom of Pyramid"),
    ];

    private static readonly (string Way, string Region)[] s_inverted =
    [
        ("Inverted Pyramid Entrance", "Bottom of Pyramid"), ("Hyrule Castle Secret Entrance Exit", "Hyrule Castle Secret Entrance Area"),
        ("Inverted Pyramid Hole", "Pyramid"), ("Hyrule Castle Exit (South)", "Light World"), ("Inverted Dark Sanctuary", "Inverted Dark Sanctuary"),
        ("Superbunny Cave Exit (Top)", "Dark Death Mountain"), ("Hookshot Cave Exit (South)", "Dark Death Mountain"), ("Ice Palace Exit", "Dark Lake Hylia"),
        ("Turtle Rock Exit (Front)", "Dark Death Mountain"), ("Pyramid Exit", "Light World"),
    ];

    /// <summary>The doors of the inverted world that lead where others did.</summary>
    private static readonly (string Door, string Exit)[] s_moved =
    [
        ("Inverted Links House", "Inverted Links House Exit"), ("Inverted Ganons Tower", "Inverted Ganons Tower Exit"),
        ("Inverted Agahnims Tower", "Inverted Agahnims Tower Exit"), ("Old Man Cave (West)", "Bumper Cave Exit (Bottom)"),
        ("Old Man Cave (East)", "Death Mountain Return Cave Exit (West)"), ("Bumper Cave (Bottom)", "Old Man Cave Exit (West)"),
        ("Death Mountain Return Cave (West)", "Bumper Cave Exit (Top)"), ("Dark Death Mountain Fairy", "Old Man Cave Exit (East)"),
    ];
}
