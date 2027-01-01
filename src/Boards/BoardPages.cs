using System.Reflection;
using System.Text;
using System.Text.Json;
using Randomizer.Board;
using Triforge.Api;

namespace Randomizer.Boards;

/// <summary>
/// The pages a streaming program (or any browser of this computer) shows the trackers with: one for each, by its number. A page draws by itself, with its
/// own letters and pictures, sharp at any size; the game tells it only what changed.
/// </summary>
internal sealed class BoardPages
{
    private readonly BoardShelf _shelf;
    private readonly BoardPictures _pictures;
    private readonly Dictionary<int, One> _ones = new();
    private LocalPage _page;
    private string _names;

    // What a page was told.
    private sealed class One
    {
        public (object Setup, int Version, int Maps) Of;
        public string[] Base;
        public int Number;
        public Task Making;
        public object State;
        public long Time;
        public bool Moved;
    }

    public BoardPages(BoardShelf shelf, BoardPictures pictures)
    {
        (_shelf, _pictures) = (shelf, pictures);
        pictures.Made += (name, png) => _page?.Put($"/art/{name}.png", "image/png", png);
    }

    public bool IsOpen => _page is { IsOpen: true };
    public int Port => _page?.Port ?? 0;

    /// <summary>The address of a tracker's page.</summary>
    public string AddressOf(BoardSetup board) => _page == null ? "" : $"{_page.Address}/{board.Number}";

    /// <summary>A program shows that one now.</summary>
    public bool IsSeen(BoardSetup board) => IsOpen && _page.IsHeard(board.Number.ToString());

    /// <summary>Opens them; false: every address tried is taken by another program.</summary>
    public bool Open()
    {
        if (IsOpen)
            return true;
        _page = Game.Ui.LocalPages.Open(_shelf.Shown.Port);
        if (_page == null)
            return false;
        _names = null;
        _ones.Clear();
        _page.Put("/", "text/html", Resource("index.html"));
        _page.Put("/pen.js", "text/javascript", Resource("pen.js"));
        for (int i = 0; i < FontFile.Files.Length; i++)
            _page.Put($"/font/{i}.ttf", "font/ttf", File.ReadAllBytes(Path.Combine(FontFile.Folder, FontFile.Files[i] + ".ttf")));
        foreach (var (name, png) in _pictures.Files)
            _page.Put($"/art/{name}.png", "image/png", png);
        var page = _page;
        Task.Run(() =>
        {
            foreach (string name in Patterns.Names)
                page.Put("/pattern/" + name, "application/octet-stream", Patterns.Of(name).Strength);
        });
        return true;
    }

    public void Close()
    {
        _page?.Close();
        _page = null;
    }

    private static string Resource(string name)
    {
        var from = Assembly.GetExecutingAssembly();
        using var read = new StreamReader(from.GetManifestResourceStream("Board." + name) ?? throw new FileNotFoundException(name), Encoding.UTF8);
        return read.ReadToEnd();
    }

    /// <summary>A page waits for that kind of thing: the maps are worth being made.</summary>
    public bool AnySeen(Func<BoardSetup, bool> what) => IsOpen && _shelf.All.Any(b => what(b) && IsSeen(b));

    /// <summary>A tenth of a second more: what changed is told to those who look.</summary>
    public void Tell(Func<bool, BoardState> state)
    {
        if (!IsOpen)
            return;
        string names = string.Join('\n', _shelf.All.Select(b => $"{b.Number} {b.Name} {b.Values["scene"]}"));
        if (names != _names)
        {
            _names = names;
            string board = Resource("board.html");
            foreach (var b in _shelf.All)
                _page.Put($"/{b.Number}", "text/html", board);
            _page.Put("/all", "application/json", JsonSerializer.Serialize(_shelf.All.Select(b => new { number = b.Number, name = b.Name, w = (int)b.Scene.Width, h = (int)b.Scene.Height })));
        }
        foreach (var b in _shelf.All)
            if (IsSeen(b))
                Tell(b, state(BoardPlayer.ShowsMaps(b.Scene)));
    }

    private void Tell(BoardSetup board, BoardState state)
    {
        if (!_ones.TryGetValue(board.Number, out var one))
            _ones[board.Number] = one = new();
        if (one.Making is { IsCompleted: false })
            return;
        var of = ((object)board, board.Version, _pictures.Maps);
        long time = state.Time / (board.Looks.Tenths ? 6 : 60);
        bool moves = state.Fresh.Count > 0;
        if (of.Equals(one.Of) && time == one.Time && ReferenceEquals(state.Have, one.State) && !moves && !one.Moved)
            return;
        bool other = !of.Equals(one.Of) || one.Base == null;
        (one.Of, one.Time, one.State, one.Moved) = (of, time, state.Have, moves);
        var (scene, design, looks, page, maps) = (board.Scene, board.Design, board.Looks, _page, _pictures.Maps);
        one.Making = Task.Run(() =>
        {
            var pen = Scenes.Draw(scene, design, state, looks);
            string[] parts = PenText.Parts(pen);
            var changed = other ? null : Enumerable.Range(0, parts.Length).Where(i => i >= one.Base.Length || parts[i] != one.Base[i]).ToArray();
            if (changed == null || parts.Length != one.Base.Length || !moves && changed.Length > 3)
            {
                (one.Base, changed) = (parts, []);
                one.Number++;
                string boxes = string.Join(',', PenText.Boxes(pen));
                page.Say(board.Number.ToString(), $$"""{"version":{{one.Number}},"w":{{(int)scene.Width}},"h":{{(int)scene.Height}},"maps":{{maps}},"boxes":[{{boxes}}],"parts":[{{string.Join(',', parts)}}]}""");
            }
            page.Say(board.Number + ".more", $"{{\"of\":{one.Number},\"parts\":{{{string.Join(',', changed.Select(i => $"\"{i}\":{parts[i]}"))}}}}}");
        });
    }
}
