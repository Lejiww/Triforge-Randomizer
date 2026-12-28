// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Rules
{
    private static readonly string[] s_bunnyImpassableCaves = ["Bumper Cave", "Two Brothers House", "Hookshot Cave",
        "Skull Woods First Section (Right)", "Skull Woods First Section (Left)", "Skull Woods First Section (Top)", "Turtle Rock (Entrance)",
        "Turtle Rock (Second Section)", "Turtle Rock (Big Chest)", "Skull Woods Second Section (Drop)", "Turtle Rock (Eye Bridge)", "Sewers",
        "Pyramid", "Spiral Cave (Top)", "Desert Palace Main (Inner)", "Fairy Ascension Cave (Drop)"];

    private static readonly string[] s_bunnyAccessibleLocations = ["Link's Uncle", "Sahasrahla", "Sick Kid", "Lost Woods Hideout", "Lumberjack Tree",
        "Checkerboard Cave", "Potion Shop", "Spectacle Rock Cave", "Pyramid", "Hype Cave - Generous Guy", "Peg Cave", "Bumper Cave Ledge",
        "Dark Blacksmith Ruins", "Bombos Tablet"];

    private static readonly string[] s_invertedBunnyImpassableCaves = ["Bumper Cave", "Two Brothers House", "Hookshot Cave",
        "Skull Woods First Section (Right)", "Skull Woods First Section (Left)", "Skull Woods First Section (Top)", "Turtle Rock (Entrance)",
        "Turtle Rock (Second Section)", "Turtle Rock (Big Chest)", "Skull Woods Second Section (Drop)", "Turtle Rock (Eye Bridge)", "Sewers",
        "Pyramid", "Spiral Cave (Top)", "Desert Palace Main (Inner)", "Fairy Ascension Cave (Drop)", "The Sky"];

    private static readonly string[] s_invertedBunnyAccessibleLocations = ["Link's Uncle", "Sahasrahla", "Sick Kid", "Lost Woods Hideout",
        "Lumberjack Tree", "Checkerboard Cave", "Potion Shop", "Spectacle Rock Cave", "Pyramid", "Hype Cave - Generous Guy", "Peg Cave",
        "Bumper Cave Ledge", "Dark Blacksmith Ruins", "Bombos Tablet", "Ether Tablet", "Purple Chest"];
}
