using Microsoft.Xna.Framework;
using Randomizer.Board;
using Randomizer.Boards;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

using BoardLooks = Randomizer.Board.Looks;

/// <summary>One of the things to choose: its picture is a tracker drawn with it.</summary>
internal sealed record BoardCard(string Key, string Name, string About, string Tab, Func<(Scene, Design, BoardLooks)> Sample);

/// <summary>
/// Choosing with the eyes: a wall of small trackers, one for each scene, each design, each shape of clock... Controller: the cross goes from one to the
/// other, L / R from one kind to the next, A takes it, B leaves everything as it was.
/// </summary>
internal sealed class BoardPicker : ModHdScreen
{
    private readonly string _title, _about, _was;
    private readonly IReadOnlyList<BoardCard> _cards;
    private readonly string[] _tabs;
    private readonly BoardThumbs _thumbs;
    private readonly Func<BoardState> _state;
    private readonly Action<string> _done;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private List<BoardCard> _shown;
    private int _tab, _at, _columns = 4;
    private float _scroll;
    private bool _follow = true;

    public BoardPicker(string title, string about, IReadOnlyList<BoardCard> cards, string was, BoardPictures pictures, Func<BoardState> state, Action<string> done)
    {
        (_title, _about, _cards, _was, _state, _done) = (title, about, cards, was, state, done);
        _thumbs = new(pictures);
        _tabs = cards.Select(c => c.Tab).Where(t => t != null).Distinct().ToArray();
        int now = Math.Max(0, cards.ToList().FindIndex(c => c.Key == was));
        ToTab(_tabs.Length == 0 ? 0 : Math.Max(0, Array.IndexOf(_tabs, cards[now].Tab)), cards[now]);
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private void ToTab(int tab, BoardCard on = null)
    {
        _tab = tab;
        _shown = _tabs.Length == 0 ? _cards.ToList() : _cards.Where(c => c.Tab == _tabs[tab]).ToList();
        _at = Math.Max(0, on == null ? _shown.FindIndex(c => c.Key == _was) : _shown.IndexOf(on));
        (_scroll, _follow) = (0, true);
    }

    public override void Update(UiInput input)
    {
        int to = _at;
        if (input.Left) to--;
        if (input.Right) to++;
        if (input.Up) to -= _columns;
        if (input.Down) to = _at / _columns == (_shown.Count - 1) / _columns ? _at : Math.Min(_shown.Count - 1, _at + _columns);
        if (to != _at && to >= 0 && to < _shown.Count)
        {
            (_at, _follow) = (to, true);
            Look.Moved();
        }
        if (_tabs.Length > 1 && (input.PrevTab || input.Swipe > 0)) { ToTab((_tab + _tabs.Length - 1) % _tabs.Length); Look.Moved(); }
        if (_tabs.Length > 1 && (input.NextTab || input.Swipe < 0)) { ToTab((_tab + 1) % _tabs.Length); Look.Moved(); }
        if (input.Wheel != 0 || input.Drag != 0)
        {
            _scroll -= input.Wheel * 60 + input.Drag;
            _follow = false;
        }
        if (input.Confirm) Take();
        else if (input.Back) Leave();
        else if (input.Click)
            _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse)).Click?.Invoke();
    }

    private void Leave()
    {
        Look.Refused();
        End();
    }

    private void Take()
    {
        Look.Chosen();
        string key = _shown[_at].Key;
        End();
        _done(key);
    }

    private void End()
    {
        _thumbs.Dispose();
        Close();
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, y = phone ? Phone.Header(p, _title, "", _clicks, Leave) : Look.Header(p, _title, _about);
        if (_tabs.Length > 1)
            y = OptionRows.PhoneTabs(p, y, _tabs, _tab, _clicks, t => ToTab(t));
        var now = _shown[_at];
        float help = now.About.Length > 0 || phone ? p.LineHeight(UiTextSize.Normal) + 8 * S : 0, bottom = (p.Touching ? p.Height - 12 * S : Look.KeysTop(p) - 10 * S) - help, gap = 12 * S;
        _columns = Math.Clamp((int)(W / (_shown.Count <= 6 ? 380 * S : 280 * S)), 2, 5);
        float cw = (W - gap * (_columns - 1)) / _columns, ih = cw * 9 / 16, ch = ih + p.LineHeight(UiTextSize.Normal) + 12 * S;
        int rows = (_shown.Count + _columns - 1) / _columns;
        float all = rows * (ch + gap) - gap, room = bottom - y, top = _at / _columns * (ch + gap);
        if (_follow)
            _scroll = Math.Clamp(_scroll, top + ch - room, top);
        _scroll = Math.Clamp(_scroll, 0, Math.Max(0, all - room));
        var area = new Rectangle((int)M, (int)y, (int)W, (int)room);
        int around = (int)(4 * S);
        p.Clip(new Rectangle(area.X - around, area.Y - around, area.Width + 2 * around, area.Height + 2 * around));
        for (int i = 0; i < _shown.Count; i++)
        {
            var r = new Rectangle((int)(M + i % _columns * (cw + gap)), (int)(y + i / _columns * (ch + gap) - _scroll), (int)cw, (int)ch);
            if (r.Bottom < area.Y || r.Y > area.Bottom)
                continue;
            var card = _shown[i];
            bool on = i == _at;
            p.Fill(r, on ? UiTheme.RowSel : UiTheme.Row);
            var place = new Rectangle(r.X + Look.Line(p), r.Y + Look.Line(p), r.Width - 2 * Look.Line(p), (int)ih);
            p.Fill(place, UiTheme.Value);
            var picture = _thumbs.Of($"{_title} {card.Key}", place.Width, place.Height, () =>
            {
                var (scene, design, looks) = card.Sample();
                return (scene, design, looks, _state());
            });
            if (picture != null)
                p.Picture(picture, new Rectangle(place.X + (place.Width - picture.Width) / 2, place.Y + (place.Height - picture.Height) / 2, picture.Width, picture.Height));
            float middle = (place.Bottom + r.Bottom) / 2f;
            Look.Centered(p, card.Name, r.Center.X, middle, r.Width - 16 * S - (card.Key == _was ? 70 * S : 0), on ? UiTheme.Section : UiTheme.Text);
            if (card.Key == _was)
                p.TextRight("now", r.Right - 10 * S, middle - p.LineHeight(UiTextSize.Small) / 2, UiTheme.Dim, UiTextSize.Small);
            if (on && !p.Touching)
                p.Ringed(r);
            int k = i;
            _clicks.Add((Rectangle.Intersect(r, area), () => { _at = k; Take(); }));
        }
        p.Clip(null);
        Look.Scrollbar(p, area with { Width = area.Width + around * 2 }, _scroll, all - room);
        if (help > 0)
            Look.OneLine(p, now.About, M, bottom + 6 * S, W, Look.Soft);
        var keys = new List<(string[], string)> { (new[] { "Cross" }, "Choose") };
        if (_tabs.Length > 1) keys.Add((new[] { "PrevTab", "NextTab" }, "Kind"));
        keys.Add((new[] { "Confirm" }, "Take it"));
        keys.Add((new[] { "Back" }, "Back"));
        Look.Keys(p, keys.ToArray());
    }
}
