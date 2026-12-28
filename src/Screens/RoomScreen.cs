using Microsoft.Xna.Framework;
using Randomizer.Online;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The online game this game file is played in: all that was said, the hints, the players; on the right the state of the
/// connection and what can be asked of the server. Controller: up / down choose what to do, A does it, L / R change the page,
/// Y / X go up and down it, B goes back.
/// </summary>
internal sealed class RoomScreen : ModHdScreen
{
    private static readonly string[] s_tabs = { "Messages", "Hints", "Players" };

    private readonly RandomizerMod _mod;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly RowList _rows = new();
    private int _tab, _at;
    private float _up;          // how far the page is scrolled: from its end for the messages, from its top for the others
    private float _pageH;
    private Rectangle _page;
    private Question _question;

    public RoomScreen(RandomizerMod mod) => _mod = mod;

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private OnlineGame Online => _mod.Online;
    private ArchipelagoRoom Room => _mod.Online.Room;

    // ---- what can be done -----------------------------------------------------------------------------------------------
    private static bool May(Allowed said, bool finished) => (said & Allowed.Asked) != 0 || (said & Allowed.AfterGoal) != 0 && finished;

    private List<(string Label, string About, Action Act)> Actions()
    {
        var list = new List<(string, string, Action)>();
        bool on = Room is { State: RoomState.On };
        if (on)
        {
            bool finished = _mod.IsBeaten;
            list.Add(("Say something", "Everyone in the game can read it.", Say));
            list.Add(("Ask for a hint", Room.HintCost == 0 ? "Where an item of yours is, or what is at a place. It is free here." : $"Where an item of yours is, or what is at a place. It costs {Room.HintCost} points, you have {Room.Points}.",
                () => Game.Ui.Screens.Open(new HintScreen(_mod))));
            if (May(Room.Remaining, finished))
                list.Add(("What is left for me", "The server lists your items not found yet, not where they are.", () => Ask("!remaining")));
            if (May(Room.Collect, finished))
                list.Add(("Take what is left for me", "All your items still in the others' worlds are given to you.", () => Sure("Take what is left for you?",
                    "Your items not found yet are taken from the others' worlds and given to you. The places they were in count as opened there.", "Take them", "!collect")));
            if (May(Room.Release, finished))
                list.Add(("Give what is left here", "The others get all their items still in your world.", () => Sure("Give what is left in your world?",
                    "The others get all their items you have not found. Use it when you stop playing: every place of your world then counts as opened.", "Give them", "!release")));
        }
        list.Add(("The connection", "The server, your name, the deaths shared and the messages shown.", Connection));
        list.Add(("Leave the online game", "Nothing is sent or received until you join it again.", () => _question = new Question("Leave the online game?",
            "What you find for the others is no longer sent, and what they find for you no longer given. You can join again: what was missed is then made up.",
            ("Stay", Look.Kind.Plain, null), ("Leave", Look.Kind.Bad, () =>
            {
                if (_mod.Playing is { Online: { } online } seed)
                    Online.Leave(seed.Hash, online);
                Close();
            }))));
        return list;
    }

    private void Ask(string command)
    {
        Room?.Say(command);
        SetTab(0);
    }

    private void Sure(string title, string text, string yes, string command) =>
        _question = new Question(title, text, ("Not now", Look.Kind.Plain, null), (yes, Look.Kind.Main, () => Ask(command)));

    private void Say() => Game.Ui.Screens.Open(new NameScreen("Say something to everyone", "", text => Ask(text), 200, "Say it"));

    private void Connection()
    {
        if (_mod.Playing is { Online: { } online } seed)
            Game.Ui.Screens.Open(new OnlineScreen(_mod, seed.Hash, online, seed.Multiworld, false, () => { }));
    }

    // ---- input ----------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_question is { } asked)
        {
            if (asked.Update(input) && _question == asked)
                _question = null;
            return;
        }
        var actions = Actions();
        _at = Math.Clamp(_at, 0, actions.Count - 1);
        int before = _at;
        if (input.Up) _at = (_at + actions.Count - 1) % actions.Count;
        if (input.Down) _at = (_at + 1) % actions.Count;
        if (_at != before)
        {
            _rows.Follow();
            Look.Moved();
        }
        if (input.PrevTab || input.Swipe > 0) SetTab((_tab + s_tabs.Length - 1) % s_tabs.Length);
        if (input.NextTab || input.Swipe < 0) SetTab((_tab + 1) % s_tabs.Length);
        float up = (input.PageUp ? 1 : 0) - (input.PageDown ? 1 : 0);
        bool over = _page.Contains(input.Mouse);
        float by = up * _pageH * 0.8f + (over ? input.Wheel * 60 + input.Drag : 0);
        _up += _tab == 0 ? by : -by;   // (kept within the page when it is drawn)
        if (!over)
            _rows.Update(input);
        if (input.Confirm)
            Do(actions[_at].Act);
        if (input.Back)
            Leave();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Do(Action act)
    {
        Look.Chosen();
        act();
    }

    private void SetTab(int tab)
    {
        if (tab == _tab)
            return;
        (_tab, _up) = (tab, 0);
        Look.Moved();
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    // ---- the screen -------------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, between = 14 * S;
        string server = "Archipelago" + (Online.Account is { } account ? " · " + account.Server : "");
        float y = phone ? Phone.Header(p, "Online game", server, _clicks, Leave) : Look.Header(p, "Online game", server);
        float bottom = phone ? p.Height - (p.Touching ? 12 : 40) * S : Look.KeysTop(p) - 16 * S, side = Math.Clamp(W * 0.34f, 340 * S, 500 * S);
        var left = new Rectangle((int)M, (int)y, (int)(W - side - between), (int)(bottom - y));
        float tabs = DrawTabs(p, left.X, left.Y, left.Width, phone);
        _page = new Rectangle(left.X, (int)tabs, left.Width, (int)(bottom - tabs));
        p.Panel(_page);
        var inside = new Rectangle((int)(_page.X + 18 * S), (int)(_page.Y + 12 * S), (int)(_page.Width - 36 * S), (int)(_page.Height - 24 * S));
        _pageH = inside.Height;
        DrawPage(p, inside, _tab switch { 0 => Messages(), 1 => Hints(), _ => Players() });
        DrawSide(p, new Rectangle((int)(M + W - side), (int)y, (int)side, (int)(bottom - y)), phone);
        Look.Keys(p, (new[] { "UpDown" }, "Choose"), (new[] { "Confirm" }, "Select"), (new[] { "PrevTab", "NextTab" }, "Page"), (new[] { "PageUp", "PageDown" }, "Scroll"), (new[] { "Back" }, "Back"));
        _question?.Draw(p);
    }

    private float DrawTabs(UiPainter p, float x, float y, float w, bool phone)
    {
        float S = p.S, h = phone ? Phone.Finger * S : p.LineHeight(UiTextSize.Normal) + 18 * S, gap = 4 * S;
        var names = s_tabs.Select((t, i) => i == 1 && Room is { Hints.Count: > 0 and var n } ? $"{t}  {n}" : t).ToArray();
        for (int i = 0; i < names.Length; i++)
        {
            var r = new Rectangle((int)x, (int)y, (int)(p.Measure(names[i], UiTextSize.Normal).X + 40 * S), (int)h);
            bool on = i == _tab;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            p.TextCentered(names[i], r.Center.X, y + (h - p.LineHeight(UiTextSize.Normal)) / 2, on ? UiTheme.CaseOnText : UiTheme.Dim);
            int k = i;
            _clicks.Add((r, () => SetTab(k)));
            x = r.Right + gap;
        }
        return y + h + (phone ? 6 : 10) * S;
    }

    // ---- the pages: blocks of lines, each with its color bar and a word on its right
    private sealed record Block(IReadOnlyList<MessagePart> Parts, Color Bar, string Word, Color WordInk);

    // The lines of a message, cut between the words, each word in the ink of what it names.
    private readonly Dictionary<(object, int), List<List<(string Text, float X, Color Ink)>>> _wrapped = new();

    private List<List<(string Text, float X, Color Ink)>> Wrap(UiPainter p, IReadOnlyList<MessagePart> parts, float w)
    {
        if (_wrapped.TryGetValue((parts, (int)w), out var known))
            return known;
        if (_wrapped.Count > 2000)
            _wrapped.Clear();
        var lines = new List<List<(string, float, Color)>> { new() };
        float x = 0, space = p.Measure("a b", UiTextSize.Small).X - p.Measure("ab", UiTextSize.Small).X;
        bool spaced = false;
        foreach (var part in parts)
        {
            var ink = OnlineHud.Ink(part.Ink);
            int at = 0;
            while (at < part.Text.Length)
            {
                if (part.Text[at] == ' ')
                {
                    spaced = true;
                    at++;
                    continue;
                }
                int end = part.Text.IndexOf(' ', at);
                string word = part.Text[at..(end < 0 ? part.Text.Length : end)];
                at += word.Length;
                float wide = p.Measure(word, UiTextSize.Small).X;
                if (wide > w)
                    (word, wide) = (p.Ellipsis(word, w, UiTextSize.Small), w);
                if (x > 0 && spaced) x += space;
                if (x > 0 && x + wide > w)
                {
                    lines.Add(new());
                    x = 0;
                }
                lines[^1].Add((word, x, ink));
                x += wide;
                spaced = false;
            }
        }
        return _wrapped[(parts, (int)w)] = lines;
    }

    private IEnumerable<Block> Messages() => Online.Said.Select(m => new Block(m.Parts, m.Kind switch
    {
        MessageKind.Hint => UiTheme.Section, MessageKind.Item when m.Mine => UiTheme.Gold, MessageKind.Talk => UiTheme.Text, MessageKind.News => UiTheme.Ok, _ => UiTheme.SectionLine,
    }, "", UiTheme.Dim));

    private IEnumerable<Block> Hints()
    {
        if (Room is not { } room)
            return Array.Empty<Block>();
        // (those that still count first, the player's own before the others')
        return room.Hints.OrderBy(h => h.Found).ThenBy(h => !room.IsMe(h.For)).Select(h =>
            new Block(room.Told(h), h.Found ? UiTheme.SectionLine : room.IsMe(h.For) ? UiTheme.Gold : UiTheme.Section, h.Found ? "found" : room.IsMe(h.In) ? "yours to find" : "", h.Found ? UiTheme.Dim : UiTheme.Gold));
    }

    // (their lines kept: one is cut once, not each time it is drawn)
    private readonly Dictionary<(RoomPlayer, bool Me), MessagePart[]> _players = new();

    private MessagePart[] Told(RoomPlayer r, bool me) => _players.TryGetValue((r, me), out var told) ? told
        : _players[(r, me)] = new MessagePart[] { new(r.Name, me ? PartInk.Item : PartInk.Player), new(" · " + r.Game + (me ? " · you" : "")) };

    private IEnumerable<Block> Players()
    {
        if (Room is not { Known: true } room)
            return Array.Empty<Block>();
        return room.Players.Values.Where(r => r.Slot > 0 && r.Group.Length == 0).OrderBy(r => r.Slot).Select(r =>
        {
            var (state, me) = (room.StateOf(r.Slot), r.Slot == room.Me);
            return new Block(Told(r, me), me ? UiTheme.Gold : UiTheme.SectionLine,
                state switch { PlayerState.Finished => "finished", PlayerState.Away => "away", PlayerState.Unknown => "", _ => "playing" }, state == PlayerState.Finished ? UiTheme.Ok : UiTheme.Dim);
        });
    }

    private void DrawPage(UiPainter p, Rectangle area, IEnumerable<Block> blocks)
    {
        float S = p.S, lh = p.LineHeight(UiTextSize.Small), pad = 14 * S, gap = (p.Touching ? 10 : 8) * S;
        var list = blocks.Select(b =>
        {
            float word = b.Word.Length == 0 ? 0 : p.Measure(b.Word, UiTextSize.Small).X + 14 * S;
            return (Block: b, Lines: Wrap(p, b.Parts, area.Width - pad - word - 8 * S));
        }).ToList();
        if (list.Count == 0)
        {
            string none = _tab switch { 0 => "Nothing has been said yet.", 1 => "No hints yet. The items they name will show here, with where they are.", _ => "The players show here once the server has said who they are." };
            p.Paragraph(none, area.X, area.Y, area.Width, UiTheme.Dim, UiTextSize.Small);
            return;
        }
        float all = list.Sum(b => b.Lines.Count * lh + gap) - gap, most = Math.Max(0, all - area.Height);
        _up = Math.Clamp(_up, 0, most);
        // (the messages stand on their end, the last one at the foot)
        float y = area.Y - (_tab == 0 ? most - _up : _up);
        p.Clip(area);
        foreach (var (block, lines) in list)
        {
            float h = lines.Count * lh;
            if (y + h >= area.Y && y <= area.Bottom)
            {
                p.Fill(new Rectangle(area.X, (int)y, Look.Line(p), (int)h), block.Bar);
                for (int i = 0; i < lines.Count; i++)
                    foreach (var (text, x, ink) in lines[i])
                        p.Text(text, area.X + pad + x, y + i * lh, ink, UiTextSize.Small);
                p.TextRight(block.Word, area.Right - 8 * S, y, block.WordInk, UiTextSize.Small);
            }
            y += h + gap;
        }
        p.Clip(null);
        Look.Scrollbar(p, area with { Width = area.Width + (int)(8 * S) }, _tab == 0 ? most - _up : _up, most);
    }

    // The connection in a few words, then what can be done, with what the one under the cursor does.
    private void DrawSide(UiPainter p, Rectangle panel, bool phone)
    {
        float S = p.S, x = panel.X + 18 * S, w = panel.Width - 36 * S, small = p.LineHeight(UiTextSize.Small), normal = p.LineHeight(UiTextSize.Normal);
        p.Panel(panel);
        float y = panel.Y + (phone ? 10 : 16) * S;
        var (state, ink) = Room is { } room ? OnlineHud.State(room) : ("not connected", UiTheme.Bad);
        p.Disc(new Vector2(x + 6 * S, y + normal / 2), 6 * S, ink);
        p.Text(char.ToUpperInvariant(state[0]) + state[1..], x + 22 * S, y, ink);
        if (Room is { Known: true } known)
            p.TextRight($"{known.Opened.Count} / {known.Places} places", x + w, y + (normal - small) / 2, UiTheme.Dim, UiTextSize.Small);
        y += normal + 4 * S;
        string why = Room == null ? "" : Room.State is RoomState.Lost or RoomState.Refused ? Room.Why : phone ? "" : Room.Encrypted || !Room.Known ? "" : "The connection to this server is not encrypted.";
        if (why.Length > 0)
            y += p.Paragraph(why, x, y, w, Room.State == RoomState.On ? UiTheme.Dim : UiTheme.Bad, UiTextSize.Small, 4);
        y += (phone ? 4 : 12) * S;
        var actions = Actions();
        _at = Math.Clamp(_at, 0, actions.Count - 1);
        string about = p.Touching ? "" : actions[_at].About;
        float aboutH = about.Length == 0 ? 0 : 3 * small + 14 * S;
        float rowH = p.Touching ? Phone.Finger * S : normal + 20 * S;
        var area = new Rectangle((int)x, (int)y, (int)w, (int)(panel.Bottom - 12 * S - aboutH - y));
        _rows.Draw(p, area, actions.Count, null, _at, rowH, (i, r) =>
        {
            bool on = i == _at && !p.Touching;
            Look.Row(p, r, on);
            Look.OneLine(p, actions[i].Label, r.X + 16 * S, r.Y + (r.Height - normal) / 2, r.Width - 30 * S, on ? UiTheme.Gold : i == actions.Count - 1 ? UiTheme.Bad : UiTheme.Text);
            if (on)
                p.Ringed(r);
            int k = i;
            _clicks.Add((Rectangle.Intersect(r, area), () => { _at = k; Do(actions[k].Act); }));
        });
        if (about.Length > 0)
            p.Paragraph(about, x, panel.Bottom - aboutH + 2 * S, w, UiTheme.HelpText, UiTextSize.Small, 3);
    }
}
