using Microsoft.Xna.Framework;
using Randomizer.Boards;
using Randomizer.Board;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The player's trackers: the list at the left, the one under the cursor drawn at the right, and where it is shown. Controller: up / down choose,
/// A or right goes to what can be done with it, Y shows it round the game or takes it away, B goes back.
/// </summary>
internal sealed class BoardsScreen : ModHdScreen
{
    private const string Under = "Randomizer · round the game, in a window, in your stream";
    private const string ToGame = "Show round the game", FromGame = "Take away from the game", ToWindow = "In a window", FromWindow = "Close its window", ToStream = "In my stream", ToChange = "Change it", ToMore = "More";

    private readonly RandomizerMod _mod;
    private readonly BoardPlayer _boards;
    private readonly BoardCanvas _preview;
    private readonly BoardState _sample = BoardState.Sample();
    private readonly RowList _rows = new();
    private readonly Stops _stops = new();
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private ValuePicker _menu;
    private Question _question;
    private int _at;
    private string _said;

    public BoardsScreen(RandomizerMod mod)
    {
        (_mod, _boards) = (mod, mod.Boards);
        _preview = new(_boards.Pictures) { Example = true };
        _boards.Prepare();
        _at = Math.Max(0, Shelf.All.ToList().FindIndex(b => b == Shelf.Around));
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private BoardShelf Shelf => _boards.Shelf;
    private int Count => Shelf.All.Count + 2;
    private BoardSetup Now => _at < Shelf.All.Count ? Shelf.All[_at] : null;

    /// <summary>What the previews are of: the game played, or an example.</summary>
    public static BoardState StateOf(RandomizerMod mod, BoardState sample, Scene scene) => mod.Playing != null && mod.InGame ? mod.Boards.State(BoardPlayer.ShowsMaps(scene)) : sample;

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_question != null)
        {
            if (_question.Update(input))
                _question = null;
            return;
        }
        if (_menu != null)
        {
            if (_menu.Update(input))
                _menu = null;
            return;
        }
        if (!_stops.Update(input, Age))
        {
            if (input.Up && _at > 0) Go(_at - 1);
            if (input.Down && _at < Count - 1) Go(_at + 1);
            if (Now == null ? input.Confirm : input.Confirm || input.Right) Enter();
            else if (input.Back) Leave();
        }
        if (input.PageUp && Now != null)
            Around();
        _rows.Update(input);
        if (input.Click)
            _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse)).Click?.Invoke();
    }

    private void Leave()
    {
        Look.Refused();
        _preview.Dispose();
        Close();
    }

    private void Go(int line)
    {
        (_at, _said) = (line, null);
        _stops.Leave();
        _rows.Follow();
        Look.Moved();
    }

    private void Enter()
    {
        if (Now != null)
            _stops.Enter(Stops.Right);
        else if (_at == Shelf.All.Count)
            New();
        else
            FromCode();
    }

    // ---- one more -----------------------------------------------------------------------------------------------------
    private bool Full()
    {
        if (Shelf.All.Count < BoardShelf.Most)
            return false;
        Look.Refused();
        _said = $"{BoardShelf.Most} trackers at most: delete one first.";
        return true;
    }

    private void New()
    {
        if (Full())
            return;
        Look.Chosen();
        var cards = BoardSetup.Ready.Select(r =>
        {
            var made = BoardSetup.Make(0, r.Name, r.Values);
            return new BoardCard(r.Name, r.Name, r.About, null, () => (made.Scene, made.Design, made.Looks));
        }).ToArray();
        Game.Ui.Screens.Open(new BoardPicker("A new tracker", "Everything in it can be changed after", cards, null, _boards.Pictures, () => _sample, name =>
        {
            var ready = Array.Find(BoardSetup.Ready, r => r.Name == name);
            Added(Shelf.Add(BoardSetup.Make(0, ready.Name, ready.Values).Keep(), ready.Name));
        }));
    }

    private void Added(BoardSetup made)
    {
        if (made != null)
            Go(Shelf.All.ToList().IndexOf(made));
    }

    private void FromCode()
    {
        if (Full())
            return;
        if (BoardSetup.Read(Game.Ui.ClipboardText) is { } kept)
        {
            Look.Chosen();
            Added(Shelf.Add(kept, string.IsNullOrWhiteSpace(kept.Name) ? "Tracker" : kept.Name));
            return;
        }
        Look.Refused();
        _question = new("From a code", "Copy the code of a tracker first (it begins with TRACKER-), then come back here: it is read from the clipboard. A tracker's own code is under \"More\".", ("Back", Look.Kind.Plain, null));
    }

    // ---- where it is shown --------------------------------------------------------------------------------------------
    private void Around()
    {
        Look.Chosen();
        Shelf.Shown.Around = Shelf.Around == Now ? 0 : Now.Number;
        Shelf.Save();
        _said = Shelf.Shown.Around == 0 || Now.Values["when"] == "always" || _mod.InGame ? null : "It shows as soon as you play.";
    }

    private void Window()
    {
        if (!Game.Ui.Windows.AreSupported)
        {
            Look.Refused();
            _said = "No other window can be opened on this device.";
            return;
        }
        Look.Chosen();
        _boards.OpenWindow(Shelf.Window == Now ? null : Now);
    }

    private void Page()
    {
        if (!_boards.Pages.Open())
        {
            Look.Refused();
            _question = new("For a streaming program", "Another program of this computer uses the addresses the trackers need. Close it, or start the computer again.", ("Back", Look.Kind.Plain, null));
            return;
        }
        if (!Shelf.Shown.Pages)
        {
            Shelf.Shown.Pages = true;
            Shelf.Save();
        }
        Look.Chosen();
        string address = _boards.Pages.AddressOf(Now);
        _question = new("For a streaming program",
            $"Add a browser source in your streaming program, {(int)Now.Scene.Width} wide and {(int)Now.Scene.Height} high, with this address: {address} (on this computer only). The places of the game and the camera are transparent: put yours under it. The page follows what you change here.",
            ("Back", Look.Kind.Plain, null), ("Copy the address", Look.Kind.Main, () => { Game.Ui.ClipboardText = address; _said = "The address is copied."; }),
            ("Close the pages", Look.Kind.Plain, () => { _boards.Pages.Close(); Shelf.Shown.Pages = false; Shelf.Save(); }));
    }

    // ---- the rest -----------------------------------------------------------------------------------------------------
    private void Change()
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new BoardScreen(_mod, Now));
    }

    private void More()
    {
        Look.Chosen();
        var its = new Option
        {
            Key = "more", Name = Now.Name, Kind = OptionKind.Choice,
            Choices = [new("rename", "Another name"), new("code", "Share it", "Its code goes to the clipboard: whoever takes it gets the same tracker."), new("copy", "Make a copy"), new("up", "Move up"), new("down", "Move down"),
                .. Game.Ui.Windows.AreSupported ? new[] { new Choice("top", Shelf.Shown.OnTop ? "Its window may go under the others" : "Keep its window over the others") } : [], new("delete", "Delete")],
        };
        _menu = new ValuePicker(its, null, Do);
    }

    private void Do(string what)
    {
        var board = Now;
        switch (what)
        {
            case "rename": Game.Ui.Screens.Open(new NameScreen("The tracker's name", board.Name, name => Shelf.Rename(board, name))); break;
            case "code": Game.Ui.ClipboardText = board.Code(); _said = "Its code is copied: paste it where you want."; break;
            case "top":
                Shelf.Shown.OnTop = !Shelf.Shown.OnTop;
                Shelf.Save();
                if (Shelf.Window is { } open)
                    _boards.OpenWindow(open);
                _said = Shelf.Shown.OnTop ? "The trackers' window stays over the others." : "The trackers' window goes under the others.";
                break;
            case "copy": if (!Full()) Added(Shelf.Add(board.Keep(), board.Name)); break;
            case "up" or "down":
                Shelf.Move(board, what == "up" ? -1 : 1);
                Go(Shelf.All.ToList().IndexOf(board));
                break;
            case "delete":
                _question = new($"Delete {board.Name}?", "It cannot be taken back.", ("Keep it", Look.Kind.Plain, null), ("Delete", Look.Kind.Bad, () => { Shelf.Remove(board); Go(Math.Min(_at, Count - 1)); }));
                break;
        }
    }

    // ---- drawing ----------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        _boards.MoreOfTheMaps(Now);
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, y = phone ? Phone.Header(p, "Trackers", "", _clicks, Leave) : Look.Header(p, "Trackers", Under);
        float bottom = p.Touching ? p.Height - 14 * S : Look.KeysTop(p) - 14 * S, gap = 18 * S, lw = W * (phone ? 0.36f : 0.31f);
        var list = new Rectangle((int)M, (int)y, (int)lw, (int)(bottom - y));
        _rows.Draw(p, list, Count, null, _at, phone ? 54 * S : Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + p.LineHeight(UiTextSize.Small) + 12 * S), (i, r) => Row(p, r, list, i));
        _stops.OwnAt(list);
        float x = list.Right + gap, w = M + W - x;
        if (Now == null)
            Nothing(p, x, y, w);
        else
            One(p, x, y, w, bottom);
        Look.Keys(p, _stops.On ? _stops.Keys : Now == null ? [(["UpDown"], "Tracker"), (["Confirm"], "Choose"), (["Back"], "Back")]
            : [(["UpDown"], "Tracker"), (["Confirm"], "What to do"), (["PageUp"], Shelf.Around == Now ? FromGame : ToGame), (["Back"], "Back")]);
        _menu?.Draw(p);
        _question?.Draw(p);
    }

    private void Row(UiPainter p, Rectangle r, Rectangle area, int i)
    {
        float S = p.S, x = r.X + 18 * S, room = r.Width - 30 * S;
        bool on = i == _at;
        Look.Row(p, r, on);
        if (i < Shelf.All.Count)
        {
            var board = Shelf.All[i];
            var places = new List<string>();
            if (Shelf.Around == board) places.Add("round the game");
            if (Shelf.Window == board) places.Add("in its window");
            if (_boards.Pages.IsSeen(board)) places.Add("in your stream");
            float high = p.LineHeight(UiTextSize.Normal), small = p.LineHeight(UiTextSize.Small), top = r.Y + (r.Height - high - small) / 2;
            Look.OneLine(p, board.Name, x, top, room, on ? UiTheme.Section : UiTheme.Text);
            Look.OneLine(p, places.Count > 0 ? "Shown " + string.Join(", ", places) : $"{board.Scene.Name}, {board.Design.Name}", x, top + high, room, places.Count > 0 ? UiTheme.Ok : UiTheme.Dim, UiTextSize.Small);
        }
        else
            Look.Fit(p, i == Shelf.All.Count ? "New tracker" : "From a code", x, r.Y + r.Height / 2f, room, on ? UiTheme.Section : Look.Soft);
        if (on && !p.Touching && !_stops.On)
            p.Ringed(r);
        int k = i;
        _clicks.Add((Rectangle.Intersect(r, area), () => { bool again = _at == k; Go(k); if (again || k >= Shelf.All.Count) Enter(); }));
    }

    private void Nothing(UiPainter p, float x, float y, float w)
    {
        float S = p.S;
        string title = _at == Shelf.All.Count ? "A new tracker" : "From a code",
            text = _at == Shelf.All.Count ? $"Begin with one of {BoardSetup.Ready.Length} ready made, then change all you want: {Scenes.All.Length} scenes, {Designs.All.Length} designs, each block where you put it."
                : "Somebody gave you the code of their tracker? Copy it, and take it here.";
        p.Text(title, x, y, UiTheme.Section, UiTextSize.Large);
        y += p.LineHeight(UiTextSize.Large) + 8 * S;
        y += p.Paragraph(text, x, y, w, UiTheme.HelpText) + 16 * S;
        if (_said != null)
            p.Paragraph(_said, x, y, w, UiTheme.Bad);
    }

    // What the button under the cursor does.
    private static string About(string button) => button switch
    {
        ToGame => "You see it while you play, with the game in the middle.",
        FromGame => "The game has the whole screen again.",
        ToWindow => "In a window of its own, beside the game or on your second screen.",
        FromWindow => "Its window is closed.",
        ToStream => "An address for OBS, or another streaming program.",
        ToChange => "Its scene, its design, its items: you see each change at once.",
        ToMore => "Another name, a code to share it, a copy, its place in the list, delete it.",
        _ => null,
    };

    private void One(UiPainter p, float x, float y, float w, float bottom)
    {
        float S = p.S, bh = Look.ButtonHeight(p), gap = 8 * S, words = p.LineHeight(UiTextSize.Normal) + 10 * S, buttons = 2 * bh + gap;
        var board = Now;
        var scene = board.Scene;
        float room = bottom - buttons - words - 10 * S - y, k = Math.Min(w / scene.Width, room / scene.Height);
        var place = new Rectangle((int)(x + (w - scene.Width * k) / 2), (int)(y + (room - scene.Height * k) / 2), (int)(scene.Width * k), (int)(scene.Height * k));
        p.Fill(new Rectangle((int)x, (int)y, (int)w, (int)room), UiTheme.Value);
        _preview.Ask(board, scene, board.Looks, StateOf(_mod, _sample, scene), place.Width, place.Height);
        if (_preview.Picture() is { } picture)
            p.Picture(picture, place);
        float line = y + room + 10 * S;
        y = bottom - buttons;
        Look.Buttons(p, x, y, bh, w, _clicks, _stops,
            [new(Shelf.Around == board ? FromGame : ToGame, Shelf.Around == board ? Look.Kind.Plain : Look.Kind.Main, Around),
            new(Shelf.Window == board ? FromWindow : ToWindow, Game.Ui.Windows.AreSupported ? Look.Kind.Plain : Look.Kind.Off, Window), new(ToStream, Look.Kind.Plain, Page)]);
        Look.Buttons(p, x, y + bh + gap, bh, w, _clicks, _stops, [new(ToChange, Look.Kind.Plain, Change), new(ToMore, Look.Kind.Plain, More)]);
        Look.OneLine(p, _said ?? (_stops.On ? About(_stops.Label) : null) ?? scene.About, x, line, w, _said != null ? UiTheme.Ok : Look.Soft);   // (once the buttons are there)
    }
}
