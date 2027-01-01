namespace Randomizer.Board;

/// <summary>What a scene is for.</summary>
internal enum SceneUse { Stream, Moment, Play, Window }

/// <summary>A scene: where the game, the cameras and the blocks of the tracker go.</summary>
/// <param name="Id">Its name in the player's settings.</param>
internal sealed record Scene(string Id, string Name, string About, SceneUse Use, Part[] Parts)
{
    public float Width { get; init; } = 1920;
    public float Height { get; init; } = 1080;

    /// <summary>The game fills it, and the rest is over it.</summary>
    public bool Over { get; init; }

    /// <summary>The same seen in a mirror: what was at the left is at the right.</summary>
    public Scene Mirrored() => this with { Parts = Parts.Select(part => part with { Box = part.Box with { X = Width - part.Box.Right } }).ToArray() };

    public Box All => new(0, 0, Width, Height);

    /// <summary>The same in a place of another shape: what is beside the game keeps its size and the game takes what there is more.</summary>
    public Scene Fit(float width, float height)
    {
        float k = Math.Min(width / Width, height / Height), w = width / k, h = height / k;
        if (w - Width < 1 && h - Height < 1)
            return this;
        var game = Array.Find(Parts, part => part.Block == Block.Game)?.Box;
        return this with { Width = w, Height = h, Parts = Parts.Select(part =>
        {
            var b = part.Box;
            bool over = game is { } g && part.Block != Block.Game && b.X < g.Right && b.Right > g.X && b.Y < g.Bottom && b.Bottom > g.Y;
            var (x, wide) = Placed(b.X, b.W, game?.X ?? 0, game?.W ?? Width, w - Width, over);
            var (y, high) = Placed(b.Y, b.H, game?.Y ?? 0, game?.H ?? Height, h - Height, over);
            return part with { Box = new(x, y, wide, high) };
        }).ToArray() };
    }

    // Along one way: the game's place is so much longer, what is after it moves, what is over it keeps its size and stays at its side.
    private static (float At, float Size) Placed(float at, float size, float game, float long_, float more, bool over)
    {
        if (over && at >= game - 1 && at + size <= game + long_ + 1 && size < long_ * 0.8f)
        {
            float middle = (at + size / 2 - game) / long_;
            return (at + (middle < 0.4f ? 0 : middle > 0.6f ? more : more / 2), size);
        }
        float Moved(float v) => v <= game ? v : v >= game + long_ ? v + more : game + (v - game) * (long_ + more) / long_;
        return (Moved(at), Moved(at + size) - Moved(at));
    }

    /// <summary>The place of the game's picture itself, its frame left out, null: it is not in this scene.</summary>
    public Box? GamePlace(Design design, Looks looks)
    {
        if (Array.Find(Parts, part => part.Block == Block.Game) is not { } part)
            return null;
        var p = new Pen();
        Blocks.Draw(p, part, Scenes.Dressed(design, looks), BoardState.Nothing, looks);
        return p.Strokes.FindLast(s => s.Mark == Mark.Game)?.Box;
    }
}

/// <summary>The scenes there are.</summary>
internal static class Scenes
{
    private static Part P(Block block, float x, float y, float w, float h) => new(block, new(x, y, w, h));

    public static readonly Scene[] All =
    [
        // ---- to stream
        new("column", "Column", "Your camera, the time, the items and the dungeons at the left; the game large.", SceneUse.Stream,
            [P(Block.Game, 488, 12, 1420, 1056), P(Block.Camera, 12, 12, 464, 268), P(Block.Name, 12, 288, 464, 48), P(Block.Clock, 12, 344, 464, 96), P(Block.Items, 12, 448, 464, 296), P(Block.Dungeons, 12, 752, 464, 316)]),
        new("stage", "Stage", "A large frame round the game, all the rest in the margin.", SceneUse.Stream,
            [P(Block.Game, 540, 92, 1352, 964), P(Block.Words, 540, 20, 1000, 60) with { Bare = true }, P(Block.Seed, 1560, 20, 332, 60) with { Bare = true }, P(Block.Camera, 28, 28, 484, 304), P(Block.Name, 60, 318, 420, 50), P(Block.Clock, 28, 384, 484, 100),
                P(Block.Items, 28, 496, 484, 330), P(Block.Dungeons, 28, 838, 484, 218) with { Dungeons = DungeonLook.Letters }]),
        new("marathon", "Marathon", "As the charity marathons do: a title, the camera, the time, and a bar at the foot.", SceneUse.Stream,
            [P(Block.Game, 484, 12, 1424, 970), P(Block.Words, 12, 12, 460, 84), P(Block.Camera, 12, 104, 460, 330), P(Block.Name, 12, 442, 460, 50), P(Block.Clock, 12, 500, 460, 90), P(Block.Items, 12, 598, 460, 384), P(Block.LastFind, 12, 992, 460, 76),
                P(Block.Goal, 484, 992, 470, 76), P(Block.Places, 966, 992, 470, 76), P(Block.Stats, 1448, 992, 460, 76)]),
        new("wings", "Two wings", "The game in the middle, in the shape of the console's; a wing at each side.", SceneUse.Stream,
            [P(Block.Game, 364, 0, 1192, 1080), P(Block.Camera, 10, 10, 344, 264), P(Block.Name, 10, 282, 344, 46), P(Block.Dungeons, 10, 336, 344, 560), P(Block.Goal, 10, 904, 344, 166), P(Block.Clock, 1566, 10, 344, 92), P(Block.Items, 1566, 110, 344, 560),
                P(Block.Finds, 1566, 678, 344, 392)]),
        new("theatre", "Theatre", "For a wide game: a tray under it, a column beside it.", SceneUse.Stream,
            [P(Block.Game, 12, 12, 1570, 884), P(Block.Items, 12, 906, 1570, 162) with { Words = "" }, P(Block.Camera, 1594, 12, 314, 240), P(Block.Name, 1594, 260, 314, 44), P(Block.Clock, 1594, 312, 314, 80), P(Block.Dungeons, 1594, 400, 314, 496),
                P(Block.Goal, 1594, 906, 314, 162)]),
        new("corner", "Camera in the corner", "The game everywhere, the camera and the tracker over its corners.", SceneUse.Stream,
            [P(Block.Game, 0, 0, 1920, 1080) with { Edge = Board.Edge.None }, P(Block.Camera, 24, 812, 416, 244), P(Block.Name, 452, 1008, 300, 48), P(Block.Clock, 1560, 22, 336, 74), P(Block.Items, 1180, 896, 716, 160)]) { Over = true },
        new("round", "Round camera", "The camera in a circle, the items in a thin column.", SceneUse.Stream,
            [P(Block.Game, 0, 0, 1920, 1080) with { Edge = Board.Edge.None }, P(Block.Camera, 28, 772, 280, 280) with { Round = true }, P(Block.Name, 300, 936, 300, 50), P(Block.Clock, 300, 994, 300, 58), P(Block.Items, 1708, 120, 188, 836) with { Words = "" }]) { Over = true },
        new("maps", "Map room", "Both worlds always there, with the places you can reach.", SceneUse.Stream,
            [P(Block.Game, 584, 12, 1324, 1056), P(Block.Camera, 12, 12, 560, 280), P(Block.Clock, 12, 300, 560, 84), P(Block.Maps, 12, 392, 560, 290), P(Block.Items, 12, 690, 560, 206) with { Words = "" }, P(Block.Dungeons, 12, 904, 560, 164) with { Dungeons = DungeonLook.Letters }]),
        new("race", "Race for two", "Your game and another player's, side by side, as the tournaments show them.", SceneUse.Stream,
            [P(Block.Game, 24, 84, 900, 760), P(Block.Rival, 996, 84, 900, 760), P(Block.Name, 264, 20, 420, 56), P(Block.Clock, 24, 20, 232, 56), P(Block.Words, 1236, 20, 420, 56), P(Block.Items, 24, 860, 560, 200) with { Words = "" }, P(Block.Camera, 600, 860, 324, 200),
                P(Block.Camera2, 996, 860, 324, 200), P(Block.Chat, 1336, 860, 560, 200), P(Block.Goal, 692, 20, 232, 56)]),
        new("duo", "Two at the table", "Two cameras, for a guest or a commentator.", SceneUse.Stream,
            [P(Block.Game, 560, 12, 1348, 1056), P(Block.Camera, 12, 12, 536, 300), P(Block.Camera2, 12, 322, 536, 300), P(Block.Clock, 12, 632, 536, 84), P(Block.Items, 12, 724, 536, 212) with { Words = "" }, P(Block.Dungeons, 12, 944, 536, 124) with { Dungeons = DungeonLook.Letters }]),
        new("chat", "With the chat", "Room for the chat under your camera, the tracker at the other side.", SceneUse.Stream,
            [P(Block.Game, 384, 12, 1152, 1056), P(Block.Camera, 12, 12, 360, 270), P(Block.Name, 12, 290, 360, 46), P(Block.Chat, 12, 344, 360, 724), P(Block.Clock, 1548, 12, 360, 90), P(Block.Items, 1548, 110, 360, 420), P(Block.Dungeons, 1548, 538, 360, 530)]),
        new("big", "Big camera", "Half for you, half for the game.", SceneUse.Stream,
            [P(Block.Game, 812, 12, 1096, 820), P(Block.Camera, 12, 12, 788, 640), P(Block.Name, 166, 636, 480, 58), P(Block.Clock, 12, 706, 788, 126), P(Block.Items, 12, 842, 1184, 226) with { Words = "" }, P(Block.Dungeons, 1208, 842, 700, 226) with { Dungeons = DungeonLook.Letters }]),
        new("ultrawide", "Very wide", "For a 21:9 screen.", SceneUse.Stream,
            [P(Block.Game, 484, 12, 1592, 1056), P(Block.Camera, 12, 12, 460, 270), P(Block.Name, 12, 290, 460, 48), P(Block.Clock, 12, 346, 460, 96), P(Block.Items, 12, 450, 460, 380), P(Block.LastFind, 12, 838, 460, 100), P(Block.Goal, 12, 946, 460, 122),
                P(Block.Dungeons, 2088, 12, 460, 560), P(Block.Maps, 2088, 580, 460, 250), P(Block.Finds, 2088, 838, 460, 230) with { Words = "" }]) { Width = 2560 },
        new("tall", "Upright", "For the short upright videos.", SceneUse.Stream,
            [P(Block.Game, 16, 620, 1048, 790), P(Block.Camera, 16, 16, 1048, 520), P(Block.Name, 290, 510, 500, 76), P(Block.Clock, 16, 1424, 516, 116), P(Block.Goal, 548, 1424, 516, 116), P(Block.Items, 16, 1552, 1048, 352)]) { Width = 1080, Height = 1920 },

        // ---- the moments of a stream
        new("soon", "Starting soon", "Before you play: the seed, its settings, your words.", SceneUse.Moment,
            [P(Block.Words, 260, 190, 1400, 250) with { Bare = true }, P(Block.Seed, 560, 480, 800, 250), P(Block.Chat, 1380, 480, 480, 560), P(Block.Camera, 60, 480, 480, 320), P(Block.Name, 100, 786, 400, 56), P(Block.Goal, 560, 748, 800, 130), P(Block.Places, 560, 896, 800, 120)]),
        new("talk", "Talking", "You first, the game small.", SceneUse.Moment,
            [P(Block.Camera, 24, 24, 1320, 800), P(Block.Name, 404, 796, 560, 64), P(Block.Game, 1368, 24, 528, 420), P(Block.Clock, 1368, 456, 528, 96), P(Block.Finds, 1368, 564, 528, 492), P(Block.Items, 24, 880, 1320, 176) with { Words = "" }]),
        new("pause", "Back in a moment", "While you are away: how far you are.", SceneUse.Moment,
            [P(Block.Words, 260, 40, 1400, 150) with { Bare = true }, P(Block.Maps, 60, 220, 1060, 560), P(Block.Finds, 1150, 220, 710, 560), P(Block.Items, 60, 804, 1060, 236) with { Words = "" }, P(Block.Clock, 1150, 804, 710, 110), P(Block.Places, 1150, 930, 710, 110)]),
        new("finish", "The end", "The time, what was found and when.", SceneUse.Moment,
            [P(Block.Words, 260, 30, 1400, 130) with { Bare = true }, P(Block.Clock, 460, 170, 1000, 190), P(Block.Items, 60, 390, 900, 400), P(Block.Dungeons, 60, 812, 900, 228) with { Dungeons = DungeonLook.Bosses, Words = "" }, P(Block.Finds, 990, 390, 490, 650), P(Block.Camera, 1510, 390, 350, 270),
                P(Block.Name, 1510, 668, 350, 52), P(Block.Stats, 1510, 732, 350, 308)]),

        // ---- to play, without a camera
        new("side", "Beside the game", "The tracker in a column, the game keeps the rest.", SceneUse.Play,
            [P(Block.Game, 420, 0, 1500, 1080), P(Block.Clock, 10, 10, 400, 90), P(Block.Items, 10, 108, 400, 440), P(Block.Dungeons, 10, 556, 400, 514)]),
        new("both", "Both sides", "The items at the left, the dungeons at the right.", SceneUse.Play,
            [P(Block.Game, 350, 0, 1220, 1080), P(Block.Items, 10, 10, 330, 700), P(Block.Goal, 10, 720, 330, 170), P(Block.Places, 10, 900, 330, 170), P(Block.Clock, 1580, 10, 330, 88), P(Block.Dungeons, 1580, 106, 330, 964)]),
        new("tray", "Tray", "Everything in one line under the game.", SceneUse.Play,
            [P(Block.Game, 0, 0, 1920, 900), P(Block.Items, 8, 908, 1040, 164) with { Words = "" }, P(Block.Dungeons, 1056, 908, 600, 164) with { Dungeons = DungeonLook.Letters }, P(Block.Clock, 1664, 908, 248, 78), P(Block.Places, 1664, 994, 248, 78)]),
        new("atlas", "Atlas", "Both worlds beside the game, the items under them.", SceneUse.Play,
            [P(Block.Game, 440, 0, 1480, 1080), P(Block.LightMap, 10, 10, 420, 386) with { Words = "" }, P(Block.DarkMap, 10, 404, 420, 386) with { Words = "" }, P(Block.Items, 10, 798, 420, 272) with { Words = "" }]),
        new("cockpit", "Cockpit", "All there is, round the game.", SceneUse.Play,
            [P(Block.Game, 340, 0, 1240, 880), P(Block.Items, 8, 8, 324, 560), P(Block.Goal, 8, 576, 324, 140), P(Block.LastFind, 8, 724, 324, 150), P(Block.Clock, 1588, 8, 324, 84), P(Block.Dungeons, 1588, 100, 324, 480), P(Block.Finds, 1588, 588, 324, 484) with { Words = "" },
                P(Block.Maps, 340, 888, 380, 184), P(Block.Seed, 728, 888, 420, 88), P(Block.Places, 728, 984, 420, 88), P(Block.Stats, 1156, 888, 424, 88), P(Block.Name, 1156, 984, 424, 88), P(Block.Words, 8, 882, 324, 190)]),
        new("over", "Over the game", "A few small blocks over the corners of the picture.", SceneUse.Play,
            [P(Block.Game, 0, 0, 1920, 1080) with { Edge = Board.Edge.None }, P(Block.Items, 1400, 850, 500, 212) with { Words = "" }, P(Block.Clock, 1640, 20, 260, 62)]) { Over = true },
        new("ribbon", "Ribbon", "A thin line at the foot of the picture, and nothing else.", SceneUse.Play,
            [P(Block.Game, 0, 0, 1920, 1080) with { Edge = Board.Edge.None }, P(Block.Items, 0, 1006, 1560, 74) with { Words = "" }, P(Block.Clock, 1560, 1006, 360, 74)]) { Over = true },
        new("quiet", "Quiet", "The time and the goal, in a corner.", SceneUse.Play,
            [P(Block.Game, 0, 0, 1920, 1080) with { Edge = Board.Edge.None }, P(Block.Clock, 1630, 980, 270, 80), P(Block.Goal, 1380, 980, 240, 80)]) { Over = true },

        // ---- a window of its own, or a page for the streaming program
        new("board", "Full board", "Items, dungeons, time and goal in one window.", SceneUse.Window,
            [P(Block.Items, 12, 12, 760, 480), P(Block.Dungeons, 784, 12, 484, 696), P(Block.Clock, 12, 504, 374, 96), P(Block.Goal, 398, 504, 374, 96), P(Block.LastFind, 12, 612, 374, 96), P(Block.Places, 398, 612, 374, 96)]) { Width = 1280, Height = 720 },
        new("square", "Items alone", "Just the items, in a square.", SceneUse.Window, [P(Block.Items, 10, 10, 700, 700) with { Words = "" }]) { Width = 720, Height = 720 },
        new("upright", "Upright board", "A thin window, all of it from top to bottom.", SceneUse.Window,
            [P(Block.Clock, 10, 10, 460, 96), P(Block.Items, 10, 114, 460, 400), P(Block.Dungeons, 10, 522, 460, 430), P(Block.Goal, 10, 960, 460, 110)]) { Width = 480 },
        new("strip", "Strip", "One or two lines, for the foot of a scene.", SceneUse.Window,
            [P(Block.Items, 8, 8, 1240, 184) with { Words = "" }, P(Block.Dungeons, 1256, 8, 656, 184) with { Dungeons = DungeonLook.Letters }]) { Height = 200 },
        new("worlds", "Two worlds", "Both maps, large.", SceneUse.Window, [P(Block.LightMap, 10, 10, 625, 660), P(Block.DarkMap, 645, 10, 625, 660), P(Block.Places, 10, 680, 1260, 70)]) { Width = 1280, Height = 760 },
        new("dungeons", "Dungeons alone", "What is left in each.", SceneUse.Window, [P(Block.Dungeons, 10, 10, 880, 580)]) { Width = 900, Height = 600 },
        new("time", "Time alone", "The clock of your game.", SceneUse.Window, [P(Block.Clock, 8, 8, 624, 144)]) { Width = 640, Height = 160 },
        new("journal", "Journal", "What you found, the newest first.", SceneUse.Window, [P(Block.Finds, 10, 10, 460, 620)]) { Width = 480, Height = 640 },
    ];

    public static Scene Of(string id) => Array.Find(All, s => s.Id == id) ?? All[0];

    public static string Name(SceneUse use) => use switch { SceneUse.Stream => "To stream", SceneUse.Moment => "Moments of a stream", SceneUse.Play => "To play", _ => "Window of its own" };

    /// <summary>Draws a scene.</summary>
    /// <param name="example">What is drawn in place of the game and the cameras, null: nothing.</param>
    public static Pen Draw(Scene scene, Design design, BoardState state, Looks looks, Action<Pen, Box, string> example = null)
    {
        var p = new Pen { Example = example };
        var d = Dressed(design, looks);
        bool over = scene.Over;
        p.Next();
        if (!over)
            Grounds.Draw(p, scene.All, d);
        var (parts, mark) = Signature.Placed(scene);
        foreach (var part in parts.OrderBy(part => part.Block switch { Block.Game => 0, Block.Name => 2, _ => 1 }))
        {
            p.Next();
            Blocks.Draw(p, part, d, state, looks);
        }
        p.Next();
        Signature.Draw(p, mark);
        return p;
    }

    /// <summary>A design with what the player changed in it.</summary>
    public static Design Dressed(Design d, Looks looks)
    {
        if (looks.Color is { } color)
            d = d.InColor(color);
        return d with
        {
            Cell = looks.Cell ?? d.Cell, Frame = looks.Frame ?? d.Frame, PanelEdge = looks.PanelEdge ?? d.PanelEdge, Clock = looks.Clock ?? d.Clock, Heading = looks.Heading ?? d.Heading, Dungeons = looks.Dungeons ?? d.Dungeons,
            TitleFont = looks.TitleFont ?? d.TitleFont,
        };
    }
}
