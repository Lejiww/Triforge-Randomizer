// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>A way that only a glitch opens.</summary>
internal readonly record struct GlitchWay(string Name, string From, string To);

/// <summary>The ways the glitches of the overworld open.</summary>
internal static class Glitches
{
    /// <summary>The ways in that can be come to with a glitch: they need no cave to come out of them.</summary>
    public static IEnumerable<string> FreeExits(bool inverted) =>
    [
        "Bumper Cave (Top)", "Death Mountain Return Cave (West)", "Hookshot Cave Back Entrance",
        .. inverted ? (string[])["Desert Palace Entrance (North)", "Desert Palace Entrance (West)", "Inverted Ganons Tower", "Hyrule Castle Entrance (West)",
            "Hyrule Castle Entrance (East)"] : ["Dark Death Mountain Ledge (West)", "Dark Death Mountain Ledge (East)", "Mimic Cave", "Desert Palace Entrance (East)"],
    ];

    public static IEnumerable<GlitchWay> BootsClipsLight(bool inverted)
    {
        yield return new("Bat Cave River Clip Spot", "Light World", "Bat Cave Drop Ledge");
        yield return new("Light World DMA Clip Spot", "Light World", "Death Mountain");
        yield return new("Hera Ascent", "Death Mountain", "Death Mountain (Top)");
        yield return new("Death Mountain Return Ledge Clip Spot", "Light World", "Death Mountain Return Ledge");
        yield return new("Death Mountain Entrance Clip Spot", "Light World", "Death Mountain Entrance");
        yield return new("Death Mountain Glitched Bridge", "Death Mountain", "East Death Mountain (Top)");
        yield return new("Zora Descent Clip Spot", "East Death Mountain (Top)", "Zoras River");
        yield return new("Desert Northern Cliffs", "Light World", "Desert Northern Cliffs");
        yield return new("Desert Ledge Dropdown", "Desert Northern Cliffs", "Desert Ledge");
        yield return new("Desert Palace Entrance Dropdown", "Desert Northern Cliffs", "Desert Palace Entrance (North) Spot");
        yield return new("Lake Hylia Island Clip Spot", "Light World", "Lake Hylia Island");
        yield return new("Death Mountain Descent", "Death Mountain", "Light World");
        yield return new("Kings Grave Clip Spot", "Death Mountain", "Kings Grave Area");
        if (inverted)
            yield break;
        yield return new("Graveyard Ledge Clip Spot", "Death Mountain", "Graveyard Ledge");
        yield return new("Desert Ledge (Northeast) Dropdown", "Desert Northern Cliffs", "Desert Ledge (Northeast)");
        yield return new("Spectacle Rock Clip Spot", "Death Mountain (Top)", "Spectacle Rock");
        yield return new("Bombos Tablet Clip Spot", "Light World", "Bombos Tablet Ledge");
        yield return new("Floating Island Clip Spot", "East Death Mountain (Top)", "Death Mountain Floating Island (Light World)");
        yield return new("Cave 45 Clip Spot", "Light World", "Cave 45 Ledge");
    }

    public static IEnumerable<GlitchWay> BootsClipsDark(bool inverted)
    {
        yield return new("Dark World DMA Clip Spot", "West Dark World", inverted ? "Dark Death Mountain" : "Dark Death Mountain (West Bottom)");
        yield return new("Bumper Cave Ledge Clip Spot", "West Dark World", "Bumper Cave Ledge");
        yield return new("Bumper Cave Entrance Clip Spot", "West Dark World", "Bumper Cave Entrance");
        yield return new("Catfish Descent", inverted ? "Dark Death Mountain" : "Dark Death Mountain (Top)", "Catfish");
        yield return new("Hammer Pegs River Clip Spot", "East Dark World", "Hammer Peg Area");
        yield return new("Dark Lake Hylia Ledge Clip Spot", "East Dark World", "Dark Lake Hylia Ledge");
        yield return new("Dark Desert Cliffs Clip Spot", "South Dark World", "Dark Desert");
        yield return new("DW Floating Island Clip Spot", "Dark Death Mountain (East Bottom)", "Death Mountain Floating Island (Dark World)");
        if (inverted)
        {
            yield return new("Dark Desert Teleporter Clip Spot", "Dark Desert", "Dark Desert Ledge");
            yield break;
        }
        yield return new("Dark Death Mountain Descent", "Dark Death Mountain (West Bottom)", "West Dark World");
        yield return new("Ganons Tower Ascent", "Dark Death Mountain (West Bottom)", "Dark Death Mountain (Top)");   // (to the tower's door only)
        yield return new("Dark Death Mountain Glitched Bridge", "Dark Death Mountain (West Bottom)", "Dark Death Mountain (Top)");
        yield return new("Turtle Rock (Top) Clip Spot", "Dark Death Mountain (Top)", "Turtle Rock (Top)");
        yield return new("Ice Palace Clip", "South Dark World", "Dark Lake Hylia Central Island");
    }

    public static IEnumerable<GlitchWay> SpeedDrops(bool inverted) =>
        [new("Dark Death Mountain Ledge Clip Spot", inverted ? "Dark Death Mountain" : "Dark Death Mountain (Top)", "Dark Death Mountain Ledge")];

    public static readonly GlitchWay[] MirrorClips =
    [
        new("Dark Death Mountain Bunny Descent Mirror Spot", "Dark Death Mountain (West Bottom)", "Dark Death Mountain Bunny Descent Area"),
        new("West Dark World Bunny Descent", "Dark Death Mountain Bunny Descent Area", "West Dark World"),
        new("Dark Death Mountain (East Bottom) Jump", "Dark Death Mountain Bunny Descent Area", "Dark Death Mountain (East Bottom)"),
        new("Desert East Mirror Clip", "Dark Desert", "Desert Palace Lone Stairs"),
    ];

    // the mirror's portal placed elsewhere by a broken camera
    public static readonly GlitchWay[] MirrorOffsetsDark = [new("Dark Death Mountain Offset Mirror", "Dark Death Mountain (West Bottom)", "East Dark World")];
    public static readonly GlitchWay[] MirrorOffsetsLight =
    [
        new("Death Mountain Offset Mirror", "Death Mountain", "Light World"),
        new("Death Mountain Offset Mirror (Houlihan Exit)", "Death Mountain", "Hyrule Castle Ledge"),
    ];

    /// <summary>What a superbunny (a bunny who can still act as Link) can take indoors.</summary>
    public static readonly HashSet<string> SuperbunnyLocations =
    [
        "Waterfall of Wishing - Left", "Waterfall of Wishing - Right", "King's Tomb", "Floodgate", "Floodgate Chest", "Cave 45", "Bonk Rock Cave", "Brewery",
        "C-Shaped House", "Chest Game", "Mire Shed - Left", "Mire Shed - Right", "Secret Passage", "Ice Rod Cave", "Pyramid Fairy - Left", "Pyramid Fairy - Right",
        "Superbunny Cave - Top", "Superbunny Cave - Bottom", "Blind's Hideout - Left", "Blind's Hideout - Right", "Blind's Hideout - Far Left",
        "Blind's Hideout - Far Right", "Kakariko Well - Left", "Kakariko Well - Middle", "Kakariko Well - Right", "Kakariko Well - Bottom", "Kakariko Tavern",
        "Library", "Spiral Cave", "Sahasrahla's Hut - Left", "Sahasrahla's Hut - Middle", "Sahasrahla's Hut - Right",
    ];
}
