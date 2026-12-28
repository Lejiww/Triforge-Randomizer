// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal sealed partial class Rules
{
    private static readonly string[] s_bunnyImpassableCaves = ["Bumper Cave", "Two Brothers House", "Hookshot Cave",
        "Skull Woods First Section (Right)", "Skull Woods First Section (Left)", "Skull Woods First Section (Top)", "Turtle Rock (Entrance)",
        "Turtle Rock (Second Section)", "Turtle Rock (Big Chest)", "Skull Woods Second Section (Drop)", "Turtle Rock (Eye Bridge)", "Sewers",
        "Pyramid", "Spiral Cave (Top)", "Desert Palace Main (Inner)", "Fairy Ascension Cave (Drop)"];

    private static readonly string[] s_bunnyAccessibleLocations = ["Link's Uncle", "Sahasrahla", "Sick Kid", "Lost Woods Hideout", "Lumberjack Tree",
        "Checkerboard Cave", "Potion Shop", "Spectacle Rock Cave", "Pyramid", "Hype Cave - Generous Guy", "Peg Cave", "Bumper Cave Ledge",
        "Dark Blacksmith Ruins", "Spectacle Rock", "Bombos Tablet", "Ether Tablet", "Purple Chest", "Blacksmith", "Missing Smith",
        "Master Sword Pedestal", "Bottle Merchant", "Sunken Treasure", "Desert Ledge"];

    private static readonly string[] s_swordRequiredSuperbunnyMirrorRegions = ["Spiral Cave (Top)"];

    private static readonly string[] s_bootsRequiredSuperbunnyMirrorRegions = ["Two Brothers House"];

    private static readonly string[] s_bootsRequiredSuperbunnyMirrorLocations = ["Sahasrahla's Hut - Left", "Sahasrahla's Hut - Middle",
        "Sahasrahla's Hut - Right"];

    private static readonly string[] s_invalidMirrorBunnyEntrances = ["Skull Woods Final Section", "Hype Cave", "Bonk Fairy (Dark)", "Thieves Town",
        "Dark World Hammer Peg Cave", "Brewery", "Hookshot Cave", "Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Bonk Rock Cave",
        "Bonk Fairy (Light)", "50 Rupee Cave", "20 Rupee Cave", "Checkerboard Cave", "Light Hype Fairy", "Waterfall of Wishing",
        "Light World Bomb Hut", "Mini Moldorm Cave", "Ice Rod Cave", "Sanctuary Grave", "Kings Grave"];

    private static readonly string[] s_invalidBunnyRevivalDungeons = ["Tower of Hera (Bottom)", "Swamp Palace (Entrance)", "Turtle Rock (Entrance)",
        "Sanctuary"];
}
