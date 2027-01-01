using Randomizer.Board;

namespace Randomizer.Options;

using Looks = Randomizer.Board.Looks;

/// <summary>What the player chooses of a tracker: its scene, its design, what is in it. A value left empty is the design's own.</summary>
internal static class BoardOptions
{
    public const string MainGroup = "Main choices", SceneGroup = "Places", DesignGroup = "Details", ItemsGroup = "Items", WordsGroup = "Words", StreamGroup = "For a stream", Shown = "Items shown";

    private static Option Pick(string group, string key, string name, string help, string standard, IEnumerable<Choice> choices) =>
        new() { Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Default = standard, Choices = choices.ToArray() };

    private static Option OnOff(string group, string key, string name, string help, bool standard) =>
        Pick(group, key, name, help, standard ? "true" : "false", [new("false", "Off"), new("true", "On")]);

    private static Option Text(string key, string name, string help) => new() { Group = WordsGroup, Key = key, Name = name, Help = help, Kind = OptionKind.Text, Shown = v => v.Replace('\n', '/') };

    // (the design's own first)
    private static IEnumerable<Choice> Own<T>(Func<T, string> name) where T : struct, Enum =>
        Enum.GetValues<T>().Select(v => new Choice(v.ToString(), name(v))).Prepend(new("", "The design's"));

    /// <summary>The colors a design can be turned to.</summary>
    public static readonly (string Name, int Color)[] Colors =
    [
        ("Gold", 0xF2B030), ("Orange", 0xF07828), ("Red", 0xE04040), ("Pink", 0xF060B0), ("Purple", 0xA050E0), ("Indigo", 0x5860E8), ("Blue", 0x3C8CF0), ("Sky", 0x38C0F0), ("Teal", 0x28C0A8), ("Green", 0x50C050), ("Lime", 0xA8D830), ("Silver", 0xB8C0CC),
    ];

    private static readonly (string Name, int Color)[] s_keys = [("Green", 0x00FF00), ("Blue", 0x0000FF), ("Magenta", 0xFF00FF), ("Black", 0x000000)];

    private static string Name(Heading h) => h switch { Heading.None => "None", Heading.Plain => "Plain", Heading.Filled => "Filled", Heading.Ribbon => "Ribbon", Heading.Under => "Underlined", Heading.Tab => "Tab", Heading.Brackets => "Brackets", _ => "Diamonds" };
    public static string Name(DungeonLook d) => d switch { DungeonLook.Table => "Table", DungeonLook.Bosses => "Bosses", DungeonLook.Prizes => "Prizes", DungeonLook.Cards => "Cards", DungeonLook.Letters => "Letters", _ => "Rings" };
    private static string Name(Font f) => f switch
    {
        Font.BarlowCondensed => "Barlow, narrow", Font.AlfaSlab => "Alfa Slab", Font.Patrick => "Patrick Hand", Font.Press => "Press Start", Font.Medieval => "Medieval Sharp", Font.Pirata => "Pirata One", Font.Mono => "Share Tech Mono", _ => f.ToString(),
    };

    public static readonly OptionList List = new()
    {
        Id = "board", Name = "Tracker", Presets = [], Main = [],
        Options =
        [
            Pick(MainGroup, "scene", "Scene", "Where the game, your camera and the tracker go.", "side", Scenes.All.Select(s => new Choice(s.Id, s.Name, s.About))),
            Pick(MainGroup, "design", "Design", "The colors, the letters, the frames: all at once. One thing at a time: the tab Details.", "triforge", Designs.All.Select(d => new Choice(d.Id, d.Name))),
            Pick(MainGroup, "color", "Color", "The same design in another color.", "", Colors.Select(c => new Choice(c.Name, c.Name)).Prepend(new("", "The design's"))),
            Pick(MainGroup, "motion", "When an item is found", "What its case does.", "Bounce", Enum.GetValues<Motion>().Select(m => new Choice(m.ToString(), Motions.Name(m), Motions.About(m)))),

            new Option { Group = SceneGroup, Key = "blocks", Name = "Blocks", Help = "Each block where you want it, as large as you want: move them, add some, take some away.", Kind = OptionKind.Text, Shown = v => v.Length == 0 ? "As the scene has them" : "Where you put them" },
            OnOff(SceneGroup, "mirrored", "Left and right swapped", "What was at the left goes to the right.", false),
            OnOff(SceneGroup, "fills", "The game fills its place", "The game shows more or less of the world at its sides to fill the place it has. Off: the shape chosen in the game's options, with bars.", true),
            Pick(SceneGroup, "when", "Shown round the game", "When the tracker is there, once you show it round the game.", "play", [new("play", "While you play"), new("always", "Always", "On the title screen and the choice of the game file too: to begin a stream, or to end it.")]),
            OnOff(SceneGroup, "quick", "In the quick change", "The button \"Change the tracker\" (the game's options, Controls) goes from one tracker to the next, round the game.", true),

            Pick(DesignGroup, "cells", "Items' cases", "The shape of the case of each item.", "", Own<Cell>(Cells.Name)),
            Pick(DesignGroup, "frame", "Frame of the game and camera", "What is drawn round the game and the cameras.", "", Own<Edge>(Edges.Name)),
            Pick(DesignGroup, "edge", "Frame of the blocks", "What is drawn round the items, the dungeons and the others.", "", Own<Edge>(Edges.Name)),
            new Option { Group = DesignGroup, Key = "solid", Name = "Solid blocks", Help = "How much of what is behind the blocks is hidden. At 0, only what is in them is left.", Kind = OptionKind.Range, Min = 0, Max = 100, By = 10, Default = "100", Unit = "%" },
            Pick(DesignGroup, "heading", "Titles", "How the title of a block is drawn.", "", Own<Heading>(Name)),
            Pick(DesignGroup, "font", "Letters of the titles", "What the titles of the blocks are written with.", "", Own<Font>(Name)),
            Pick(DesignGroup, "clock", "Clock", "How the time is written.", "", Own<Clock>(Clocks.Name)),
            OnOff(DesignGroup, "tenths", "Tenths of a second", "The clock shows them.", true),
            Pick(DesignGroup, "dungeons", "Dungeons", "What is shown of each dungeon.", "", Own<DungeonLook>(Name)),

            Pick(ItemsGroup, "order", "Order of the items", "Which item goes where.", "Race",
                [new("Menu", "As the game's menu"), new("Race", "As most trackers"), new("Kinds", "By kind"), new("Keys", "Only what opens the way", "The items that lead to other places, and the sword.")]),
            OnOff(ItemsGroup, "everything", "Every find in the list", "The rupees, the bombs and the arrows too. Off: the items that count.", false),

            .. Cases.All.Select(s => OnOff(Shown, "show_" + s.Id, s.Name, "Its case is in the tracker.", true)),

            Text("name", "Your name", "Beside your camera. Empty: the name of your game file."),
            Text("words", "Your words", "In the scenes that have a place for them. A / begins another line."),

            Pick(StreamGroup, "key", "Color of the camera's place", "Your streaming program can take one color out of the game's window (a \"color key\" or \"chroma key\" filter) and show your camera there. You may as well put your camera over it.", "",
                s_keys.Select(k => new Choice(k.Name, k.Name)).Prepend(new("", "The design's"))),
        ],
    };

    /// <summary>What the blocks are drawn with.</summary>
    public static Looks Looks(OptionSet v)
    {
        T? Of<T>(string key) where T : struct, Enum => Enum.TryParse(v[key], out T value) ? value : null;
        Ink? Color((string Name, int Color)[] all, string key) => Array.Find(all, c => c.Name == v[key]) is { Name: not null } c ? (Ink)c.Color : null;
        return new()
        {
            Cell = Of<Cell>("cells"), Frame = Of<Edge>("frame"), PanelEdge = Of<Edge>("edge"), Clock = Of<Clock>("clock"), Heading = Of<Heading>("heading"), Dungeons = Of<DungeonLook>("dungeons"), TitleFont = Of<Font>("font"),
            Order = Of<SlotOrder>("order") ?? SlotOrder.Race, Motion = Of<Motion>("motion") ?? Motion.Bounce, Hidden = Cases.All.Where(s => !v.On("show_" + s.Id)).Select(s => s.Id).ToHashSet(), Tenths = v.On("tenths"),
            Color = Color(Colors, "color"), Key = Color(s_keys, "key"), Solid = v.Number("solid") / 100f, Name = v["name"], Words = v["words"].Replace(" / ", "\n").Replace('/', '\n'), EveryFind = v.On("everything"),
        };
    }
}
