using Microsoft.Xna.Framework;
using Randomizer.Online;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// What a hint is asked about: one of the player's items (the server says where it is) or a place of this world not opened
/// yet (it says what is there). Controller: up / down choose, left / right a page, L / R items or places, A asks, B goes
/// back; on a keyboard a letter goes to the next name that begins with it.
/// </summary>
internal sealed class HintScreen : ModHdScreen
{
    private readonly RandomizerMod _mod;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly RowList _rows = new();
    private List<string> _items = new();
    private bool _places;
    private int _at, _page = 8;
    private Question _question;

    public HintScreen(RandomizerMod mod) => _mod = mod;

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;
    public override bool TakesKeyboard => true;

    private ArchipelagoRoom Room => _mod.Online.Room;
    private List<string> Names => _places ? Room?.PlacesToAsk() ?? new() : Items;

    // (the server gives the names a moment after the connection: looked for until they are there)
    private List<string> Items => _items.Count > 0 ? _items : _items = (Room?.ItemsToAsk() ?? Array.Empty<string>()).OrderBy(Order).ThenBy(n => n, StringComparer.Ordinal).ToList();

    // The items worn and used, then what opens a dungeon, then the rest of it.
    private static int Order(string name) => name.StartsWith("Big Key") ? 1 : name.StartsWith("Small Key") ? 2 : name.StartsWith("Compass") ? 3 : name.StartsWith("Map") ? 4 : 0;

    public override void Update(UiInput input)
    {
        if (_question is { } asked)
        {
            if (asked.Update(input) && _question == asked)
                _question = null;
            return;
        }
        var names = Names;
        int before = _at, last = Math.Max(0, names.Count - 1);
        if (input.Text.Length > 0 && char.IsLetter(input.Text[0]))
        {
            int next = Enumerable.Range(1, names.Count).Select(i => (_at + i) % names.Count).FirstOrDefault(i => names[i].StartsWith(input.Text[..1], StringComparison.OrdinalIgnoreCase), _at);
            _at = next;
        }
        else
        {
            if (input.Up) _at--;
            if (input.Down) _at++;
            if (input.Left) _at -= _page;
            if (input.Right) _at += _page;
            if (input.PrevTab || input.NextTab || input.Swipe != 0) Turn(!_places);
            if (input.Confirm && names.Count > 0) Ask(Math.Clamp(_at, 0, last));
            if (input.Back) Leave();
        }
        _at = Math.Clamp(_at, 0, last);
        if (_at != before)
        {
            _rows.Follow();
            Look.Moved();
        }
        _rows.Update(input);
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Turn(bool places)
    {
        if (places == _places)
            return;
        (_places, _at) = (places, 0);
        _rows.Follow();
        Look.Moved();
    }

    private bool Enough => Room is { } room && room.Points >= room.HintCost;

    private void Ask(int at)
    {
        _at = at;
        if (Room is not { State: RoomState.On } room || !Enough)
        {
            Look.Refused();
            return;
        }
        string name = Names[at], command = (_places ? "!hint_location " : "!hint ") + name;
        Look.Chosen();
        _question = new Question(_places ? $"Ask what is at {name}?" : $"Ask where {name} is?",
            (room.HintCost == 0 ? "The server tells you for free." : $"The server tells you for {room.HintCost} of your {room.Points} points. Asking again for what it has already told you costs nothing.")
                + " The answer shows in the messages, and stays with the hints.",
            ("Not now", Look.Kind.Plain, null), ("Ask", Look.Kind.Main, () =>
            {
                Room?.Say(command);
                Close();
            }));
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M;
        string points = Room is not { Known: true } room ? "Not connected" : room.HintCost == 0 ? "A hint is free here" : $"A hint costs {room.HintCost} points, you have {room.Points}";
        float y = phone ? Phone.Header(p, "Ask for a hint", points, _clicks, Leave) : Look.Header(p, "Ask for a hint", points);
        y = DrawTabs(p, M, y, W, phone);
        float bottom = phone ? p.Height - (p.Touching ? 12 : 40) * S : Look.KeysTop(p) - 16 * S, rowH = phone ? Phone.Finger * S : p.LineHeight(UiTextSize.Normal) + 16 * S;
        var area = new Rectangle((int)M, (int)y, (int)(W - 8 * S), (int)(bottom - y));
        _page = Math.Max(1, (int)(area.Height / (rowH + 4 * S)));
        var names = Names;
        if (names.Count == 0)
            p.Paragraph(Room == null ? "Not connected." : Items.Count == 0 ? "The server has not given the names yet." : "Every place of this world is opened.", M, y, W, UiTheme.Dim);
        _rows.Draw(p, area, names.Count, null, Math.Clamp(_at, 0, Math.Max(0, names.Count - 1)), rowH, (i, r) =>
        {
            bool on = i == _at && !p.Touching;
            Look.Row(p, r, on);
            Look.OneLine(p, names[i], r.X + 18 * S, r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2, r.Width - 40 * S, on ? UiTheme.Gold : UiTheme.Text);
            if (on)
                p.Ringed(r);
            int k = i;
            _clicks.Add((Rectangle.Intersect(r, area), () => Ask(k)));
        });
        Look.Keys(p, (new[] { "UpDown" }, "Choose"), (new[] { "LeftRight" }, "Page"), (new[] { "PrevTab", "NextTab" }, "Items or places"), (new[] { "Confirm" }, Room is not { State: RoomState.On } ? "Not connected" : Enough ? "Ask" : "Not enough points"), (new[] { "Back" }, "Back"));
        _question?.Draw(p);
    }

    private float DrawTabs(UiPainter p, float x, float y, float w, bool phone)
    {
        float S = p.S, h = phone ? Phone.Finger * S : p.LineHeight(UiTextSize.Normal) + 18 * S;
        foreach (var (name, places) in new[] { ("Where is an item", false), ("What is at a place", true) })
        {
            var r = new Rectangle((int)x, (int)y, (int)(p.Measure(name, UiTextSize.Normal).X + 40 * S), (int)h);
            bool on = places == _places;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            p.TextCentered(name, r.Center.X, y + (h - p.LineHeight(UiTextSize.Normal)) / 2, on ? UiTheme.CaseOnText : UiTheme.Dim);
            _clicks.Add((r, () => Turn(places)));
            x = r.Right + 4 * S;
        }
        return y + h + (phone ? 6 : 10) * S;
    }
}
