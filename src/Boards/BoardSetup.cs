using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Randomizer.Board;
using Randomizer.Options;

namespace Randomizer.Boards;

using Looks = Randomizer.Board.Looks;

/// <summary>A block of a scene the player put where they want it.</summary>
public sealed class OwnPart
{
    public string Block { get; set; } = "";
    public int X { get; set; }
    public int Y { get; set; }
    public int W { get; set; }
    public int H { get; set; }
    /// <summary>Its own look, when it is not the design's.</summary>
    public string Cells { get; set; }
    public string Dungeons { get; set; }
    public string Edge { get; set; }
    public bool Bare { get; set; }
    public bool Round { get; set; }
    public string Words { get; set; }
}

/// <summary>A tracker as the mod's settings, and its code, keep it: what is not as usual.</summary>
public sealed class KeptBoard
{
    public int Number { get; set; }
    public string Name { get; set; } = "";
    public Dictionary<string, string> Values { get; set; } = new();
    public List<OwnPart> Parts { get; set; }
}

/// <summary>One of the player's trackers: a scene, a design, and what they changed in them.</summary>
internal sealed class BoardSetup
{
    /// <summary>What tells it from the others, and its page's address: never another one's after.</summary>
    public int Number { get; init; }
    public string Name { get; set; } = "";
    public OptionSet Values { get; private init; } = BoardOptions.List.Default.Copy();

    /// <summary>The blocks where the player put them, null: where the scene has them.</summary>
    public List<OwnPart> Parts { get; set; }

    /// <summary>Another number each time it changed.</summary>
    public int Version { get; private set; }

    private int _of = -1;
    private Scene _scene;
    private Looks _looks;

    public void Changed() => Version++;

    public void Set(string key, string value)
    {
        Values[key] = value;
        if (key == "scene" || key == "blocks" && value.Length == 0)
            (Parts, Values["blocks"]) = (null, "");   // (another scene has its own places)
        Changed();
    }

    public Design Design => Designs.Of(Values["design"]);
    public Looks Looks { get { Read(); return _looks; } }
    public Scene Scene { get { Read(); return _scene; } }

    private void Read()
    {
        if (_of == Version)
            return;
        (_of, _looks) = (Version, BoardOptions.Looks(Values));
        var scene = Scenes.Of(Values["scene"]);
        if (Parts != null)
            scene = scene with { Parts = Parts.Select(Part).Where(part => part != null).ToArray() };
        _scene = Values.On("mirrored") ? scene.Mirrored() : scene;
    }

    private static T? Word<T>(string said) where T : struct, Enum => Enum.TryParse(said, out T value) && Enum.IsDefined(value) ? value : null;

    private static Part Part(OwnPart own) => Word<Block>(own.Block) is not { } block ? null : new(block, new(own.X, own.Y, Math.Max(20, own.W), Math.Max(20, own.H)))
    {
        Bare = own.Bare, Round = own.Round, Words = own.Words, Cell = Word<Cell>(own.Cells), Dungeons = Word<DungeonLook>(own.Dungeons), Edge = Word<Edge>(own.Edge),
    };

    /// <summary>The scene's blocks as the player may move them, from where they are.</summary>
    public List<OwnPart> OwnParts() => Parts ??= Scenes.Of(Values["scene"]).Parts.Select(part => new OwnPart
    {
        Block = part.Block.ToString(), X = (int)part.Box.X, Y = (int)part.Box.Y, W = (int)part.Box.W, H = (int)part.Box.H, Bare = part.Bare, Round = part.Round, Words = part.Words,
        Cells = part.Cell?.ToString(), Dungeons = part.Dungeons?.ToString(), Edge = part.Edge?.ToString(),
    }).ToList();

    // ---- kept and given -----------------------------------------------------------------------------------------------
    public KeptBoard Keep() => new()
    {
        Number = Number, Name = Name, Parts = Parts, Values = Values.Options.Where(o => Values[o.Key] != o.Default).ToDictionary(o => o.Key, o => Values[o.Key]),
    };

    /// <summary>One as it was kept: what this version does not know is left at its usual value.</summary>
    public static BoardSetup Of(KeptBoard kept, int? number = null)
    {
        var made = new BoardSetup { Number = number ?? kept.Number, Name = kept.Name ?? "", Parts = kept.Parts is { Count: > 0 and <= MostParts } parts ? parts : null };
        foreach (var (key, value) in kept.Values ?? new())
            if (made.Values.Option(key)?.Read(value) is { Length: <= 400 } read)
                made.Values[key] = read;
        return made;
    }

    public const int MostParts = 40;
    private const string Mark = "TRACKER-";

    /// <summary>A line of text that gives the same tracker to someone else.</summary>
    public string Code()
    {
        var kept = Keep();
        kept.Number = 0;
        using var to = new MemoryStream();
        using (var deflate = new DeflateStream(to, CompressionLevel.SmallestSize, true))
            JsonSerializer.Serialize(deflate, kept, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault });
        return Mark + Convert.ToBase64String(to.ToArray()).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    /// <summary>The tracker of a code, null when it is none.</summary>
    public static KeptBoard Read(string code)
    {
        code = string.Concat((code ?? "").Where(c => !char.IsWhiteSpace(c)));
        int at = code.IndexOf(Mark, StringComparison.Ordinal);
        if (at < 0 || code.Length > 20_000)
            return null;
        try
        {
            string body = code[(at + Mark.Length)..].Replace('-', '+').Replace('_', '/');
            using var inflate = new DeflateStream(new MemoryStream(Convert.FromBase64String(body.PadRight((body.Length + 3) / 4 * 4, '='))), CompressionMode.Decompress);
            var all = new byte[100_000];
            int n = inflate.ReadAtLeast(all, all.Length, false);
            return n == all.Length ? null : JsonSerializer.Deserialize<KeptBoard>(all.AsSpan(0, n));
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException or JsonException or IOException) { return null; }
    }

    // ---- ready made ---------------------------------------------------------------------------------------------------
    /// <summary>Trackers ready to be taken: a name, a scene, a design, and what is changed in them.</summary>
    public static readonly (string Name, string About, (string, string)[] Values)[] Ready =
    [
        ("Beside the game", "To play: the items and the dungeons in a column.", [("scene", "side")]),
        ("My stream", "Your camera, the time and the tracker beside the game.", [("scene", "column")]),
        ("Parchment", "An old map for a calm stream.", [("scene", "stage"), ("design", "parchment")]),
        ("Marathon", "A title, a camera and a bar at the foot, as the charity marathons.", [("scene", "marathon"), ("design", "marathon")]),
        ("Race night", "Two games side by side.", [("scene", "race"), ("design", "league")]),
        ("Neon", "Lights and a horizon.", [("scene", "wings"), ("design", "synthwave")]),
        ("Clear glass", "The game everywhere, the rest over it.", [("scene", "corner"), ("design", "glass"), ("solid", "60")]),
        ("Map room", "Both worlds always there.", [("scene", "maps"), ("design", "blueprint")]),
        ("With the chat", "Room for the chat.", [("scene", "chat"), ("design", "night")]),
        ("Old console", "Four greens.", [("scene", "both"), ("design", "pocket")]),
        ("Thin line", "Almost nothing, at the foot of the picture.", [("scene", "ribbon"), ("design", "plain")]),
        ("Starting soon", "Before you play.", [("scene", "soon"), ("words", "The stream starts soon/Get comfortable")]),
        ("Back in a moment", "While you are away.", [("scene", "pause"), ("words", "Back in a moment")]),
        ("The end", "The time, and what was found.", [("scene", "finish"), ("words", "Thank you for watching")]),
        ("In a window", "For a second screen, or a streaming program.", [("scene", "board")]),
        ("Items alone", "On a transparent ground, for a streaming program.", [("scene", "square"), ("design", "clear")]),
    ];

    public static BoardSetup Make(int number, string name, (string Key, string Value)[] values)
    {
        var made = new BoardSetup { Number = number, Name = name };
        foreach (var (key, value) in values)
            made.Values[key] = value;
        return made;
    }
}
