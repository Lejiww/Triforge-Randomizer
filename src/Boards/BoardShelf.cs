using Triforge.Api;

namespace Randomizer.Boards;

/// <summary>Where the trackers are shown, as the mod's settings keep it.</summary>
public sealed class ShownBoards
{
    /// <summary>The number of the one round the game, 0: none.</summary>
    public int Around { get; set; }
    /// <summary>The one in a window of its own, 0: none.</summary>
    public int Window { get; set; }
    /// <summary>Where the player left that window, in pixels of the desktop.</summary>
    public int[] WindowPlace { get; set; }
    public bool OnTop { get; set; }
    /// <summary>The pages for the streaming programs are open.</summary>
    public bool Pages { get; set; }
    public int Port { get; set; } = 8377;
}

/// <summary>The player's trackers, and where each is shown.</summary>
internal sealed class BoardShelf
{
    public const int Most = 30;

    private readonly ModContext _ctx;
    private readonly List<BoardSetup> _all;

    public BoardShelf(ModContext ctx)
    {
        _ctx = ctx;
        _all = ctx.Settings.Get("Trackers", new List<KeptBoard>()).Where(k => k != null).Take(Most).Select(k => BoardSetup.Of(k)).ToList();
        Shown = ctx.Settings.Get("TrackersShown", new ShownBoards());
        if (_all.Count == 0)
        {
            // (two to begin with: to play, and to stream)
            foreach (int ready in new[] { 0, 1 })
                _all.Add(BoardSetup.Make(ready + 1, BoardSetup.Ready[ready].Name, BoardSetup.Ready[ready].Values));
        }
    }

    public IReadOnlyList<BoardSetup> All => _all;
    public ShownBoards Shown { get; }

    public BoardSetup Of(int number) => number == 0 ? null : _all.Find(b => b.Number == number);

    public BoardSetup Around => Of(Shown.Around);
    public BoardSetup Window => Of(Shown.Window);

    // (a number never used: a page's address stays the one of its tracker)
    private int Next => Math.Max(_ctx.Settings.Get("TrackersLast", 0), _all.Count == 0 ? 0 : _all.Max(b => b.Number)) + 1;

    /// <summary>One more, null when there are enough.</summary>
    public BoardSetup Add(KeptBoard kept, string name)
    {
        if (_all.Count >= Most)
            return null;
        int number = Next;
        var made = BoardSetup.Of(kept, number);
        made.Name = Free(name);
        _all.Add(made);
        _ctx.Settings.Set("TrackersLast", number);
        Save();
        return made;
    }

    // Two never have the same name.
    private string Free(string name)
    {
        name = name.Trim() is { Length: > 0 } said ? said.Length > 32 ? said[..32] : said : "Tracker";
        string free = name;
        for (int n = 2; _all.Exists(b => b.Name == free); n++)
            free = $"{name} {n}";
        return free;
    }

    public void Rename(BoardSetup board, string name)
    {
        if (name.Trim().Length == 0 || name == board.Name)
            return;
        board.Name = Free(name);
        Save();
    }

    public void Remove(BoardSetup board)
    {
        _all.Remove(board);
        if (Shown.Around == board.Number)
            Shown.Around = 0;
        if (Shown.Window == board.Number)
            Shown.Window = 0;
        Save();
    }

    public void Move(BoardSetup board, int by)
    {
        int at = _all.IndexOf(board), to = at + by;
        if (to < 0 || to >= _all.Count)
            return;
        (_all[at], _all[to]) = (_all[to], _all[at]);
        Save();
    }

    public void Save()
    {
        _ctx.Settings.Set("Trackers", _all.ConvertAll(b => b.Keep()));
        _ctx.Settings.Set("TrackersShown", Shown);
    }

    /// <summary>The next one round the game: those of a scene with the game or a moment of a stream, then none.</summary>
    public BoardSetup Turn()
    {
        var turn = _all.Where(b => b.Values.On("quick")).ToList();
        int at = turn.FindIndex(b => b.Number == Shown.Around);
        Shown.Around = at + 1 < turn.Count ? turn[at + 1].Number : 0;
        Save();
        return Around;
    }
}
