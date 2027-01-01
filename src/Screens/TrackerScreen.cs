using Microsoft.Xna.Framework;
using Randomizer.Archipelago;
using Randomizer.Options;
using Randomizer.Tracking;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The tracker of the seed played: the map of what is left on the left, what Link has and what he knows of the
/// dungeons on the right, or the places of the square under the cursor. While Y is held, where he can go.
/// Controller: the directions go from square to square, L / R from one world to the other, A shows the places of the square, B
/// goes back; Select writes a mark on the square (to come back to, left aside, what one needs there) or goes to the player's trackers.
/// On a phone the two worlds are side by side.
/// </summary>
internal sealed class TrackerScreen : ModHdScreen
{
    private static readonly Color s_left = new(0xF4, 0xE8, 0xC8), s_seen = new(0xF2, 0x9A, 0x24), s_done = new(0x8C, 0x84, 0x78), s_edge = new(0x14, 0x0E, 0x08),
        s_yes = new(0x8E, 0xE0, 0x5E), s_part = new(0xF0, 0xA8, 0x48), s_partDark = new(0x5E, 0x3A, 0x10), s_no = new(0xB4, 0x3A, 0x32), s_unknown = new(0xBE, 0xB6, 0xA6), s_note = new(0xFF, 0xE0, 0x70);

    private readonly RandomizerMod _mod;
    private readonly Tracker _tracker;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly List<Mark> _marks = new();
    private readonly string _about;
    private (object, object, object, object) _laid;
    private string _at;             // the square under the cursor
    private bool _dark, _lists, _phone, _held;
    private Answers _answers;
    private Rectangle _hold;
    private int _page, _pages = 1;
    private double _refreshed = -1;
    private ValuePicker _menu;      // what to write on the square

    /// <summary>A square as it is on the screen.</summary>
    private sealed class Mark
    {
        public MapSpot Spot;
        public List<string> Left, Seen;
        public Vector2 At;
        public float Size, Wide;   // (its height, its width)
        public string Note;        // what the player wrote on it
        public bool Empty => Spot.Door == null && Left.Count == 0;
        public bool Done => Empty || Note == PlayerMarks.Aside;
        public bool Shows => Note != null && Note != PlayerMarks.Aside && !Empty;
        public Rectangle Box => new((int)MathF.Round(At.X - Wide / 2), (int)MathF.Round(At.Y - Size / 2), (int)Wide, (int)Size);
    }

    public TrackerScreen(RandomizerMod mod)
    {
        (_mod, _tracker) = (mod, mod.Tracker);
        _dark = Game.World.IsDarkWorld;
        if (!mod.Tracks)
            return;
        _tracker.Repaint();
        _tracker.Refresh();
        var (taken, all) = mod.Places();
        _about = $"{taken} of {all} places";
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private bool _opening = true;   // what opened it, not let go since

    // what opened it closes it
    private bool PressedAgain()
    {
        bool now = _tracker.Control.IsHeldNow, pressed = now && !_opening;
        _opening = now;
        return pressed;
    }

    private Sight Sight => _tracker.Sight;
    private Mark Now => _marks.Find(m => m.Spot.Key == _at && (_phone || m.Spot.Dark == _dark));

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (!_mod.Tracks)
        {
            if (input.Back || input.Confirm || input.Click)
                Leave();
            return;
        }
        if (Age - _refreshed > 0.5 || _tracker.Squares == null)
        {
            _refreshed = Age;
            _tracker.Refresh();
        }
        if (_menu != null)
        {
            var menu = _menu;
            if (menu.Update(input) && _menu == menu)
                _menu = null;
            _opening = _tracker.Control.IsHeldNow;
            return;
        }
        _held = input.HoldsPageUp || input.PressedAt is { } at && _hold.Contains(at);
        _answers = _held ? _tracker.Ask() : null;
        if (input.Up) Go(new(0, -1));
        if (input.Down) Go(new(0, 1));
        if (input.Left) Go(new(-1, 0));
        if (input.Right) Go(new(1, 0));
        if (input.PrevTab || input.NextTab) OtherWorld();
        if (input.Confirm) Toggle();
        if (input.Select)
        {
            Write();
            return;
        }
        if (input.PageDown && _pages > 1)
        {
            _page = (_page + 1) % _pages;
            Look.Moved();
        }
        if (input.Back | PressedAgain())
        {
            if (_lists && !_phone)
                Toggle();
            else
                Leave();
        }
        if (input.Click && !_hold.Contains(input.Mouse))
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            if (click != null)
                click();
            else
                Point(input.Mouse.ToVector2(), input.Touch);
        }
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    // The places of the square, or what Link has.
    private void Toggle()
    {
        _lists = !_lists;
        _page = 0;
        Look.Chosen();
    }

    // What the player may write on the square under the cursor, and the way to their trackers.
    private void Write()
    {
        var all = new List<Choice>();
        if (Now is { Empty: false } mark)
        {
            string note = mark.Note;
            if (note != PlayerMarks.Back) all.Add(new("mark:" + PlayerMarks.Back, "Come back here", "A golden frame round it, here and on your trackers."));
            if (note != PlayerMarks.Aside) all.Add(new("mark:" + PlayerMarks.Aside, "Leave it aside", "Drawn as done: you will not go there."));
            all.Add(new("needs", "I need an item here", "Its picture beside it."));
            if (note != null) all.Add(new("mark:", "Take the mark away"));
        }
        all.Add(new("boards", "My trackers", "Round the game, in a window or in your stream."));
        Pick(Now == null ? "Tracker" : Title(Now.Spot), all, null, what =>
        {
            if (what == "boards")
                Game.Ui.Screens.Open(new BoardsScreen(_mod));
            else if (what == "needs")
                Pick("I need", PlayerMarks.Needs.Select(item => new Choice("mark:" + item, Seed.Pretty(item))), "mark:" + Now.Note, what => Note(what[5..]));
            else
                Note(what[5..]);
        });
    }

    private void Pick(string name, IEnumerable<Choice> choices, string was, Action<string> done) =>
        _menu = new ValuePicker(new Option { Key = "mark", Name = name, Kind = OptionKind.Choice, Choices = choices.ToArray() }, was, done);

    private void Note(string mark)
    {
        if (Now is not { } now)
            return;
        _tracker.Mark(now.Spot, mark);
        _tracker.Refresh();
    }

    private void To(Mark mark)
    {
        (_at, _dark, _page) = (mark.Spot.Key, mark.Spot.Dark, 0);
        Look.Moved();
    }

    // The nearest square that way.
    private void Go(Vector2 way)
    {
        if (Now is not { } from)
            return;
        Mark best = null;
        float least = float.MaxValue;
        foreach (var mark in _marks)
        {
            var d = mark.At - from.At;
            float along = Vector2.Dot(d, way), aside = Math.Abs(d.X * way.Y - d.Y * way.X), cost = along + 2.2f * aside + (aside > along * 1.5f ? 5000 : 0);
            if (mark != from && along > 1 && cost < least)
                (best, least) = (mark, cost);
        }
        if (best != null)
            To(best);
    }

    private void OtherWorld()
    {
        var from = Now;
        _dark = !_dark;
        Look.Moved();
        if (_phone)
        {
            if (_marks.Where(m => m.Spot.Dark == _dark).MinBy(m => from == null ? 0 : Apart(m.Spot, from.Spot)) is { } same)
                To(same);
        }
        else
            _at = _tracker.Squares?.Where(s => s.Dark == _dark).MinBy(s => from == null ? 0 : Apart(s, from.Spot))?.Key;
    }

    private static float Apart(MapSpot a, MapSpot b) => Vector2.Distance(new(a.X, a.Y), new(b.X, b.Y));

    // A click or a finger on the map: the square there, or the nearest under a finger.
    private void Point(Vector2 at, bool finger)
    {
        float Off(Mark m) => Vector2.Distance(new(Math.Clamp(at.X, m.At.X - (m.Wide - m.Size) / 2, m.At.X + (m.Wide - m.Size) / 2), m.At.Y), at);
        if (_marks.MinBy(Off) is not { } mark || Off(mark) > mark.Size * (finger ? 2.2f : 0.8f))
            return;
        To(mark);
        _lists = !_phone;   // (a phone has them beside its maps)
    }

    // ---- where the squares are ------------------------------------------------------------------------------------------
    // The squares of a world on its picture, moved apart from each other where they would hide one another.
    private void Lay(UiPainter p, params (bool Dark, Rectangle Map)[] maps)
    {
        var laid = (_tracker.Version, (object)maps[0], maps[^1], p.TextZoom);
        if (laid.Equals(_laid) || _tracker.Squares == null)
            return;
        _laid = laid;
        _marks.Clear();
        float size = MathF.Round((_phone ? 25 : 24) * p.S * (1 + (p.TextZoom - 1) / 2));
        foreach (var (dark, map) in maps)
        {
            var here = _tracker.Squares.Where(s => s.Dark == dark).Select(s =>
            {
                var left = s.Behind.Where(place => !Sight.Taken.Contains(place)).ToList();
                return new Mark
                {
                    Spot = s, Note = _tracker.MarkOn(s), Left = left, Seen = left.Where(Sight.Seen.ContainsKey).ToList(),
                    At = new(map.X + s.X * map.Width / (float)WorldPicture.Side, map.Y + s.Y * map.Height / (float)WorldPicture.Side),
                };
            }).ToList();
            foreach (var mark in here)
            {
                bool letters = mark.Spot.Letters != null, small = mark.Spot.Door != null || mark.Spot.Way != null || mark.Done;
                mark.Size = !small ? size : MathF.Round(size * (letters ? 0.76f : 0.6f));
                mark.Wide = !letters ? mark.Size : MathF.Round(size * (small ? 1.12f : 2));
            }
            for (int turn = 0; turn < 80 && Apart(here); turn++)
                foreach (var mark in here)
                    mark.At = new(Math.Clamp(mark.At.X, map.X + mark.Wide / 2 + 1, map.Right - mark.Wide / 2 - 1), Math.Clamp(mark.At.Y, map.Y + mark.Size / 2 + 1, map.Bottom - mark.Size / 2 - 1));
            _marks.AddRange(here);
        }
        if (Now == null)
            _at = Nearest()?.Spot.Key;
    }

    private static bool Apart(List<Mark> marks)
    {
        bool moved = false;
        for (int i = 0; i < marks.Count; i++)
            for (int j = i + 1; j < marks.Count; j++)
            {
                var (a, b) = (marks[i], marks[j]);
                float need = (a.Size + b.Size) / 2 + 1, wide = (a.Wide + b.Wide) / 2 + 1, dx = b.At.X - a.At.X, dy = b.At.Y - a.At.Y;
                if (Math.Abs(dx) >= wide || Math.Abs(dy) >= need)
                    continue;
                moved = true;
                if (wide - Math.Abs(dx) <= need - Math.Abs(dy))
                {
                    float by = (wide - Math.Abs(dx)) / 2 * (dx < 0 ? -1 : 1);
                    (a.At.X, b.At.X) = (a.At.X - by, b.At.X + by);
                }
                else
                {
                    float by = (need - Math.Abs(dy)) / 2 * (dy < 0 ? -1 : 1);
                    (a.At.Y, b.At.Y) = (a.At.Y - by, b.At.Y + by);
                }
            }
        return moved;
    }

    // The first square under the cursor: beside Link when he is under the sky, among those with something left.
    private Mark Nearest()
    {
        var here = _marks.Where(m => m.Spot.Dark == _dark).ToList();
        var left = here.Where(m => !m.Done).ToList();
        var link = Game.World.IsIndoors ? new Vector2(WorldPicture.Side / 2f) : new Vector2(Game.Link.X, Game.Link.Y);
        return (left.Count > 0 ? left : here).MinBy(m => Vector2.Distance(new(m.Spot.X, m.Spot.Y), link));
    }

    // ---- drawing ----------------------------------------------------------------------------------------------------
    private string About => _held ? "Where can I go?" : _tracker.Hidden > 0 ? $"{_about} · {_tracker.Hidden} not found yet" : _about;

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _hold = default;
        _phone = Phone.Low(p);
        if (!_mod.Tracks)
            Nothing(p);
        else if (_phone)
            DrawPhone(p);
        else
            DrawWide(p);
        _menu?.Draw(p);
    }

    private void Nothing(UiPainter p)
    {
        bool phone = Phone.Is(p);
        float y = phone ? Phone.Header(p, "Tracker", "", _clicks, Leave) : Look.Header(p, "Tracker", ""), M = phone ? Phone.Margin(p) : Look.Margin(p);
        p.Paragraph(_mod.Comfort.Settings.On("tracker") ? "The tracker follows the seed being played. There is none now." : "The automatic tracker is off. Turn it on in Comfort.", M, y + 12 * p.S,
            p.Width - 2 * M, UiTheme.Text);
        Look.Keys(p, (["Back"], "Back"));
    }

    private void DrawWide(UiPainter p)
    {
        bool finger = p.Touching;
        float S = p.S, M = finger ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, bottom = finger ? Phone.FootTop(p) - 4 * S : Look.KeysTop(p) - 14 * S;
        float y = finger ? Phone.Header(p, "Tracker", About, _clicks, Leave) : Look.Header(p, "Tracker", About);
        float legend = p.LineHeight(UiTextSize.Small) + 14 * S;
        int side = (int)Math.Min(bottom - y - legend, W * 0.54f);
        var map = WorldPicture.In(new Rectangle((int)M, (int)y, side, side));
        map.X = (int)M;
        DrawMap(p, _dark, map);
        Lay(p, (_dark, map));
        var strip = new Rectangle(map.X, map.Bottom, map.Width, (int)legend);
        Legend(p, strip);
        p.Frame(new Rectangle(map.X, map.Y, map.Width, map.Height + strip.Height), UiTheme.NoteBar * 0.6f, Look.Line(p));
        Marks(p, map);
        var right = new Rectangle((int)(map.Right + 14 * S), (int)y, (int)(M + W - map.Right - 14 * S), strip.Bottom - (int)y);
        if (_lists)
            Places(p, right);
        else
        {
            float grid = Items(p, new Rectangle(right.X, right.Y, right.Width, (int)(right.Height * 0.3f)), 11);
            Dungeons(p, new Rectangle(right.X, (int)(right.Y + grid + 12 * S), right.Width, (int)(right.Height - grid - 12 * S)));
        }
        if (finger)
        {
            string other = _dark ? "Light World" : "Dark World";
            var hold = new Press("Hold: where can I go?", Look.Kind.Plain, () => { });
            Press[] able = _lists ? [new("What you have", Look.Kind.Main, Toggle), new("Mark it", Look.Kind.Plain, Write), new(other, Look.Kind.Plain, OtherWorld), hold]
                : [new(other, Look.Kind.Main, OtherWorld), new("My trackers", Look.Kind.Plain, () => Game.Ui.Screens.Open(new BoardsScreen(_mod))), hold];
            Phone.Foot(p, _held ? "" : "Tap a square to see its places.", Look.Soft, _clicks, null, able);
            _hold = _clicks[^1].Rect;
            return;
        }
        var keys = new List<(string[], string)> { (new[] { "UpDown", "LeftRight" }, "Move on the map"), (new[] { "Confirm" }, _lists ? "What you have" : "Places here") };
        if (_lists && _pages > 1)
            keys.Add((new[] { "PageDown" }, "More"));
        keys.Add((new[] { "PrevTab", "NextTab" }, "Light / Dark World"));
        keys.Add((new[] { "PageUp" }, "Where can I go? (hold)"));
        keys.Add((new[] { "Select" }, "Mark it, trackers"));
        keys.Add((new[] { "Back" }, "Back"));
        Look.Keys(p, keys.ToArray());
    }

    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, y = Phone.Header(p, "Tracker", About, _clicks, Leave), bottom = Phone.FootTop(p);
        if (_lists)
        {
            _marks.Clear();
            _laid = default;
        }
        float gap = 8 * S, legend = p.LineHeight(UiTextSize.Small) + 6 * S;
        if (!_lists)
        {
            int side = (int)Math.Min(bottom - y - legend, (W * 0.74f - gap) / 2);
            var light = WorldPicture.In(new Rectangle((int)M, (int)y, side, side));
            (light.X, light.Y) = ((int)M, (int)y);
            var dark = light with { X = (int)(light.Right + gap) };
            Lay(p, (false, light), (true, dark));
            foreach (var (isDark, map) in new[] { (false, light), (true, dark) })
            {
                DrawMap(p, isDark, map);
                p.Frame(map, isDark == _dark ? UiTheme.Gold : UiTheme.NoteBar * 0.6f, Look.Line(p));
            }
            Marks(p, new Rectangle(light.X, light.Y, dark.Right - light.X, light.Height));
            Legend(p, new Rectangle(light.X, light.Bottom, dark.Right - light.X, (int)legend));
            Places(p, new Rectangle((int)(dark.Right + gap), light.Y, (int)(M + W - dark.Right - gap), (int)(bottom - y - 4 * S)));
        }
        else
        {
            var left = new Rectangle((int)M, (int)y, (int)(W * 0.42f), (int)(bottom - y - 4 * S));
            Items(p, left, 7);
            Dungeons(p, new Rectangle((int)(left.Right + 12 * S), left.Y, (int)(W - left.Width - 12 * S), left.Height));
        }
        string help = _lists || _held ? "" : p.Touching ? "Tap a square to see its places." : "";
        if (_lists)
            Phone.Foot(p, help, Look.Soft, _clicks, null, new Press("Map", Look.Kind.Main, Toggle, "Confirm"));
        else
        {
            Phone.Foot(p, help, Look.Soft, _clicks, null, new("What you have", Look.Kind.Main, Toggle, "Confirm"), new("Mark it", Look.Kind.Plain, Write, "Select"), new("Hold: where can I go?", Look.Kind.Plain, () => { }, "PageUp"));
            _hold = _clicks[^1].Rect;
        }
        Look.Keys(p, _lists ? [(["Confirm"], "Map"), (["Back"], "Back")]
            : [(["UpDown", "LeftRight"], "Move"), (["Confirm"], "What you have"), (["PrevTab", "NextTab"], "World"), (["PageUp"], "Where can I go? (hold)"), (["Select"], "Mark it, trackers"), (["Back"], "Back")]);
    }

    private void DrawMap(UiPainter p, bool dark, Rectangle map)
    {
        (dark ? _tracker.Dark : _tracker.Light).Draw(p, map);
        // (the squares stand out from it)
        p.Fill(map, Color.Black * 0.18f);
        float S = p.S;
        // (at the foot or the top, where it hides the fewest squares, at a corner if it can)
        int Hidden(Rectangle way) => _marks.Where(m => m.Spot.Dark == dark).Sum(m => Rectangle.Intersect(m.Box, way) is { IsEmpty: false } r ? r.Width * r.Height : 0);
        Rectangle Best(string said)
        {
            var (w, h) = ((int)(p.Measure(said, UiTextSize.Small).X + 16 * S), (int)(p.LineHeight(UiTextSize.Small) + 4 * S));
            var ways = new List<Rectangle> { new(map.X, map.Bottom - h, w, h), new(map.Right - w, map.Bottom - h, w, h) };
            foreach (int top in new[] { map.Bottom - h, map.Y })
                for (int i = 1; i < 20; i++)
                    ways.Add(new(map.X + (map.Width - w) * i / 20, top, w, h));
            return ways.MinBy(Hidden);
        }
        string name = dark ? "Dark World" : "Light World";
        var tag = Best(name);
        if (Hidden(tag) > 0)
        {
            name = dark ? "Dark" : "Light";
            tag = Best(name);
        }
        p.Fill(tag, UiTheme.Row * 0.92f);
        p.Text(name, tag.X + 8 * S, tag.Y + 2 * S, Look.Soft, UiTextSize.Small);
    }

    // ---- the squares ------------------------------------------------------------------------------------------------
    private enum State { Left, Seen, Done, Door, Way, Yes, Part, No, Unknown }

    private State StateOf(Mark mark)
    {
        if (mark.Spot.Way is { } way && (_answers != null || !mark.Done))
            return _answers != null ? Of(_answers.OfDoor(way)) : State.Way;
        if (mark.Done)
            return State.Done;
        if (_answers == null)
            return mark.Spot.Door != null ? State.Door : mark.Seen.Count > 0 ? State.Seen : State.Left;
        if (mark.Spot.Door is { } door)
            return Of(_answers.OfDoor(door));
        var all = mark.Left.ConvertAll(_answers.Of);
        return all.TrueForAll(r => r == Reach.Yes) ? State.Yes : all.Contains(Reach.Yes) ? State.Part : all.Contains(Reach.Maybe) ? State.Unknown : State.No;
    }

    private static State Of(Reach reach) => reach switch { Reach.Yes => State.Yes, Reach.No => State.No, _ => State.Unknown };

    private void Marks(UiPainter p, Rectangle within)
    {
        var now = Now;
        // (the other ways to the same place stand out with the one under the cursor)
        bool Same(Mark m) => m != now && now?.Spot.Ways.All > 0 && m.Spot.Door == null && m.Spot.Name == now.Spot.Name;
        foreach (var mark in _marks.OrderBy(m => m == now ? 1 : 0).ThenBy(m => m.Size))
        {
            var state = StateOf(mark);
            var box = mark.Box;
            // (seen and alone, it is its picture)
            var item = state == State.Seen && mark.Seen.Count == mark.Left.Count ? Picture(Sight.Seen[mark.Seen[0]]) : null;
            string number = mark.Spot.Door != null ? "" : mark.Left.Count.ToString();
            if (mark.Spot.Letters is not { } letters)
                Square(p, box, state, number, item, mark.Spot.Way != null);
            else if (mark.Spot.Way != null || mark.Done)
                Letters(p, box, state, letters);
            else
            {
                int side = box.Height, edge = Math.Max(2, side / 10);
                Letters(p, new Rectangle(box.X, box.Y, box.Width - side + edge, side), State.Way, letters);
                Square(p, new Rectangle(box.Right - side, box.Y, side, side), state, number, item);
            }
            if (mark.Shows)
                p.Frame(new Rectangle(box.X - 2, box.Y - 2, box.Width + 4, box.Height + 4), s_note, Math.Max(2, (int)(2 * p.S)));
            if (mark == now)
                p.Ringed(box);
            else if (Same(mark))
                p.Frame(new Rectangle(box.X - 2, box.Y - 2, box.Width + 4, box.Height + 4), UiTheme.Gold, Math.Max(2, (int)(2 * p.S)));
        }
        // (over every square: what one needs somewhere)
        foreach (var mark in _marks)
            if (mark.Shows && mark.Note != PlayerMarks.Back && Picture(mark.Note) is { } needed)
            {
                int icon = 16 * Math.Max(1, (int)MathF.Round(20 * p.S / 16));
                var at = new Rectangle(Math.Min(mark.Box.Right - icon / 3, within.Right - icon), Math.Max(mark.Box.Y - icon * 2 / 3, within.Y), icon, icon);
                p.Fill(new Rectangle(at.X - 1, at.Y - 1, icon + 2, icon + 2), s_edge * 0.8f);
                p.Image(needed, 0, at);
            }
        if (now != null)
            Name(p, now, within);
    }

    // The name of the square under the cursor, beside it where it hides the fewest others.
    private void Name(UiPainter p, Mark mark, Rectangle within)
    {
        float S = p.S, w = p.Measure(Title(mark.Spot), UiTextSize.Small).X + 16 * S, h = p.LineHeight(UiTextSize.Small) + 6 * S, off = mark.Size / 2 + 6 * S, beside = mark.Wide / 2 + 6 * S;
        Rectangle At(float x, float y) => new((int)Math.Clamp(x, within.X + 2, Math.Max(within.X + 2, within.Right - w - 2)), (int)Math.Clamp(y, within.Y + 2, within.Bottom - h - 2), (int)w, (int)h);
        var (c, left, right, up, down) = (mark.At, mark.At.X - beside - w, mark.At.X + beside, mark.At.Y - off - h, mark.At.Y + off);
        Rectangle[] ways = [At(c.X - w / 2, up), At(c.X - w / 2, down), At(right, c.Y - h / 2), At(left, c.Y - h / 2), At(right, up), At(left, up), At(right, down), At(left, down)];
        var r = ways.MinBy(way => _marks.Where(m => m.Box.Intersects(way)).Sum(m => m == mark ? 100 : m.Done ? 1 : m.Spot.Name == mark.Spot.Name && m.Spot.Door == null ? 9 : 3));
        p.Fill(r, s_edge * 0.94f);
        p.Frame(r, UiTheme.NoteBar, Math.Max(1, (int)S));
        p.Text(Title(mark.Spot), r.X + 8 * S, r.Y + 3 * S, UiTheme.Text, UiTextSize.Small);
    }

    // A dungeon's letters in their box: dark at a way in, in the color of the answer while it is asked, grey once all is done.
    private static void Letters(UiPainter p, Rectangle r, State state, string letters)
    {
        int edge = Math.Max(2, (int)MathF.Round(r.Height / 10f));
        var inside = new Rectangle(r.X + edge, r.Y + edge, r.Width - 2 * edge, r.Height - 2 * edge);
        p.Fill(r, s_edge);
        if (state == State.Way)
            p.Frame(inside, s_left, Math.Max(1, edge / 2));
        else
            p.Fill(inside, state switch { State.Done => s_done, State.Yes => s_yes, State.No => s_no, _ => s_unknown });
        float zoom = Math.Min(1, Math.Min(inside.Height * 1.15f / p.LineHeight(UiTextSize.Small), (inside.Width - 2 * edge) * 0.96f / Math.Max(1, p.Measure(letters, UiTextSize.Small).X)));
        p.TextCentered(letters, inside.X + inside.Width / 2f, inside.Y + (inside.Height - p.LineHeight(UiTextSize.Small) * zoom) / 2,
            state is State.Way or State.No ? Color.White : s_edge, UiTextSize.Small, zoom);
    }

    // way: another door of a cave (a point in it).
    private static void Square(UiPainter p, Rectangle r, State state, string number, ModImage item = null, bool way = false)
    {
        if (way && state is State.Way or State.Done)
        {
            int e = Math.Max(2, (int)MathF.Round(r.Width / 10f)), dot = Math.Max(3, (int)MathF.Round(r.Width * 0.3f));
            var ink = state == State.Way ? s_left : s_done;
            p.Fill(r, s_edge);
            p.Frame(new Rectangle(r.X + e, r.Y + e, r.Width - 2 * e, r.Height - 2 * e), ink, Math.Max(1, e / 2 + 1));
            p.Fill(new Rectangle(r.X + (r.Width - dot) / 2, r.Y + (r.Height - dot) / 2, dot, dot), ink);
            return;
        }
        if (way)
            number = "";
        int edge = Math.Max(2, (int)MathF.Round(r.Width / 10f));
        var inside = new Rectangle(r.X + edge, r.Y + edge, r.Width - 2 * edge, r.Height - 2 * edge);
        p.Fill(r, s_edge);
        switch (state)
        {
            case State.Seen:
                p.Fill(r, s_seen);
                p.Fill(inside, item != null ? Color.Black : s_left);
                break;
            case State.Door:
                p.Frame(inside, s_left, Math.Max(1, edge / 2 + 1));
                break;
            case State.Part:
                p.Fill(inside, s_part);
                for (int i = 0; i < inside.Height; i++)
                {
                    int w = inside.Width * (i + 1) / inside.Height;
                    p.Fill(new Rectangle(inside.Right - w, inside.Y + i, w, 1), s_partDark);
                }
                break;
            default:
                p.Fill(inside, state switch { State.Left => s_left, State.Done => s_done, State.Yes => s_yes, State.No => s_no, _ => s_unknown });
                break;
        }
        if (item != null)
        {
            p.Image(item, 0, inside);
            return;
        }
        if (state == State.No)
        {
            float a = inside.Width * 0.27f, thick = Math.Max(2, inside.Width * 0.14f);
            var c = inside.Center.ToVector2();
            p.Line(c + new Vector2(-a, -a), c + new Vector2(a, a), thick, Color.White);
            p.Line(c + new Vector2(-a, a), c + new Vector2(a, -a), thick, Color.White);
            return;
        }
        string text = state == State.Unknown ? "?" : state is State.Done or State.Door ? "" : number;
        if (text.Length == 0)
            return;
        // (in its square whatever the text's size)
        float zoom = Math.Min(1, Math.Min(inside.Height * 1.15f / p.LineHeight(UiTextSize.Small), inside.Width * 0.94f / Math.Max(1, p.Measure(text, UiTextSize.Small).X)));
        float ty = inside.Y + (inside.Height - p.LineHeight(UiTextSize.Small) * zoom) / 2;
        if (state == State.Part)
            p.TextCentered(text, inside.Center.X + Math.Max(1, p.S), ty + Math.Max(1, p.S), s_edge, UiTextSize.Small, zoom);
        p.TextCentered(text, inside.X + inside.Width / 2f, ty, state == State.Part ? Color.White : s_edge, UiTextSize.Small, zoom);
    }

    // What the squares mean, in shorter words where there is no room.
    private void Legend(UiPainter p, Rectangle strip)
    {
        float S = p.S, box = MathF.Round(strip.Height * 0.62f);
        p.Fill(strip, UiTheme.Row);
        bool doors = _marks.Exists(m => m.Spot.Door != null), ways = _marks.Exists(m => m.Spot.Way != null);
        (State State, string Words, string Short)[] all = _held
            ? [(State.Yes, "yes", "yes"), (State.Part, "in part", "in part"), (State.No, "not yet", "not yet"), (State.Unknown, "depends on something unseen", "can't tell yet")]
            : [(State.Left, "places left", "left"), (State.Seen, "item seen, not taken", "seen"), (State.Done, "done", "done"), .. doors ? [(State.Door, "door not tried", "door to try")] : Array.Empty<(State, string, string)>(),
                .. ways ? [(State.Way, "another way in", "way in")] : Array.Empty<(State, string, string)>()];
        float Width(bool brief) => all.Sum(a => box + 7 * S + p.Measure(brief ? a.Short : a.Words, UiTextSize.Small).X) + (all.Length - 1) * 18 * S + 20 * S;
        bool brief = Width(false) > strip.Width;
        float x = strip.X + 10 * S;
        foreach (var (state, words, few) in all)
        {
            float size = state is State.Done or State.Door or State.Way ? MathF.Round(box * 0.7f) : box;
            Square(p, new Rectangle((int)(x + (box - size) / 2), (int)(strip.Y + (strip.Height - size) / 2), (int)size, (int)size), state, state == State.Seen ? "" : "2", null, state == State.Way);
            x += box + 7 * S;
            x += p.Text(brief ? few : words, x, strip.Y + (strip.Height - p.LineHeight(UiTextSize.Small)) / 2, Look.Soft, UiTextSize.Small) + 18 * S;
        }
    }

    // ---- the places of a square -------------------------------------------------------------------------------------
    private void Places(UiPainter p, Rectangle r)
    {
        float S = p.S, x = r.X + 14 * S, w = r.Width - 28 * S, y = r.Y + 10 * S, lh = p.LineHeight(UiTextSize.Small);
        p.Fill(r, UiTheme.Row);
        p.Frame(r, UiTheme.NoteBar * 0.6f, Look.Line(p));
        _pages = 1;
        if (Now is not { } mark)
            return;
        Look.Fit(p, Title(mark.Spot), x, y + p.LineHeight(UiTextSize.Large) / 2, w, UiTheme.Text, UiTextSize.Large);
        y += p.LineHeight(UiTextSize.Large) + 2 * S;
        if (mark.Spot.Door != null)
        {
            string say = _answers?.OfDoor(mark.Spot.Door) switch
            {
                Reach.Yes => "You can go in.", Reach.No => "You cannot go in yet.", Reach.Maybe => "Whether you can go in depends on something you have not seen.",
                _ => "No one knows where it leads: go in to find out.",
            };
            p.Paragraph(say, x, y + 4 * S, w, Look.Soft, UiTextSize.Normal);
            return;
        }
        string wrote = mark.Note switch { null => null, PlayerMarks.Back => "You wrote: come back here", PlayerMarks.Aside => "You left it aside", _ => $"You wrote: needs {Seed.Pretty(mark.Note)}" };
        if (wrote != null)
        {
            Look.Fit(p, wrote, x, y + lh / 2, w, s_note, UiTextSize.Small);
            y += lh + 2 * S;
        }
        int done = mark.Spot.Behind.Count - mark.Left.Count;
        string count1 = mark.Spot.Behind.Count == 0 ? "Nothing to find here, but it goes through" : mark.Left.Count == 0 ? "All done" : done == 0 ? $"{mark.Left.Count} left" : $"{mark.Left.Count} left, {done} done";
        Look.Fit(p, count1, x, y + lh / 2, w, UiTheme.Dim, UiTextSize.Small);
        y += lh + 2 * S;
        if (mark.Spot.Ways is { All: > 0 } ends)
        {
            // (a computer shows one world at a time)
            int there = _tracker.Squares.Count(s => s.Door == null && s.Name == mark.Spot.Name && s.Dark != mark.Spot.Dark);
            string say = $"{ends.Found} of its {ends.All} ways in found" + (there == 0 ? "" : $", {there} in the {(mark.Spot.Dark ? "Light" : "Dark")} World");
            Look.Fit(p, say, x, y + lh / 2, w, UiTheme.Dim, UiTextSize.Small);
            y += lh + 2 * S;
        }
        if (_answers != null && mark.Spot.Way is { } way)
        {
            string say = _answers.OfDoor(way) switch { Reach.Yes => "You can go in here.", Reach.No => "You cannot go in here yet.", _ => "Whether you can go in here depends on something you have not seen." };
            y += p.Paragraph(say, x, y, w, Look.Soft, UiTextSize.Small) + 2 * S;
        }
        y += 6 * S;
        float row = Math.Max(lh + 12 * S, 30 * S), box = MathF.Round(20 * S);
        var places = RowsOf(mark);
        int fit = Math.Max(1, (int)((r.Bottom - 8 * S - y) / row));
        if (places.Count > fit)
        {
            fit = Math.Max(1, (int)((r.Bottom - 8 * S - lh - 6 * S - y) / row));
            _pages = (places.Count + fit - 1) / fit;
            _page = Math.Min(_page, _pages - 1);
            string count = $"{_page + 1} / {_pages}";
            p.TextRight(count, r.Right - 14 * S, r.Bottom - lh - 6 * S, UiTheme.Dim, UiTextSize.Small);
            if (p.Touching)
                _clicks.Add((r, () => { _page = (_page + 1) % _pages; Look.Moved(); }));
        }
        else
            _page = 0;
        foreach (var (place, pots) in places.Skip(_page * fit).Take(fit))
        {
            var behind = pots?.FindAll(mark.Left.Contains);
            bool left = behind?.Count > 0 || mark.Left.Contains(place);
            string item = pots != null ? null : left ? Sight.Seen.GetValueOrDefault(place) : Sight.Held.GetValueOrDefault(place);
            var open = _answers == null ? null : behind?.FindAll(pot => _answers.Of(pot) == Reach.Yes);
            var state = !left ? State.Done : _answers == null ? item != null ? State.Seen : State.Left : behind == null ? Of(_answers.Of(place))
                : open.Count > 0 ? State.Yes : behind.Exists(pot => _answers.Of(pot) == Reach.Maybe) ? State.Unknown : State.No;
            float size = state == State.Done ? MathF.Round(box * 0.7f) : box, cy = y + row / 2;
            Square(p, new Rectangle((int)(x + (box - size) / 2), (int)(cy - size / 2), (int)size, (int)size), state, behind == null ? "" : $"{(open ?? behind).Count}");
            float tx = x + box + 9 * S, room = r.Right - 14 * S - tx;
            if (pots != null)
            {
                string many = left && behind.Count < pots.Count ? $"{behind.Count} of {pots.Count} pots" : pots.Count == 1 ? "1 pot" : $"{pots.Count} pots";
                float wide = p.Measure(many, UiTextSize.Small).X;
                if (place.Length == 0)
                    Look.Fit(p, many, tx, cy, room, left ? UiTheme.Text : UiTheme.Faint, UiTextSize.Small);
                else
                {
                    p.Text(many, r.Right - 14 * S - wide, cy - lh / 2, UiTheme.Dim, UiTextSize.Small);
                    Look.Fit(p, place, tx, cy, room - wide - 8 * S, left ? UiTheme.Text : UiTheme.Faint, UiTextSize.Small);
                }
                y += row;
                continue;
            }
            if (item != null && Picture(item) is { } picture)
            {
                int icon = 16 * Math.Max(1, (int)(row * 0.86f / 16));
                float a = p.Alpha;
                p.Alpha = a * (left ? 1 : 0.55f);
                p.Image(picture, 0, new Rectangle((int)(r.Right - 14 * S - icon), (int)(cy - icon / 2f), icon, icon));
                p.Alpha = a;
                room -= icon + 8 * S;
            }
            Look.Fit(p, LabelOf(place, mark.Spot), tx, cy, room, left ? UiTheme.Text : UiTheme.Faint, UiTextSize.Small);
            y += row;
        }
    }

    // What the panel lists: the places, then the pots, those of a room (or of a part of it) together; what is done at the end.
    private static List<(string Place, List<string> Pots)> RowsOf(Mark mark)
    {
        var rows = new List<(string Place, List<string> Pots)>();
        var pots = new List<(string Part, int Room, string Name)>();
        foreach (string place in mark.Left.Concat(mark.Spot.Behind.Except(mark.Left)))
            if (SeedPots.Named(place) is { } pot)
                pots.Add((pot.HasKey || place.LastIndexOf(" Pot ") is < 0 ? null : place[..place.LastIndexOf(" Pot ")], pot.Room, place));
            else
                rows.Add((place, null));
        // (one that hides a key has a name of its own: with the others of its room)
        string PartOf((string Part, int Room, string Name) pot) =>
            pot.Part ?? pots.Find(other => other.Part != null && other.Room == pot.Room).Part ?? pot.Name.Replace(" Pot Key", "").Replace(" Key Drop", "");
        var parts = pots.GroupBy(PartOf).OrderBy(g => g.Key.Replace(" -", ""), StringComparer.Ordinal).Select(g => (Place: PartName(g.Key, mark.Spot), Pots: g.Select(pot => pot.Name).ToList())).ToList();
        bool IsLeft((string Place, List<string> Pots) row) => row.Pots?.Exists(mark.Left.Contains) ?? mark.Left.Contains(row.Place);
        return [.. rows.Concat(parts).OrderBy(row => IsLeft(row) ? 0 : 1)];
    }

    private static string PartName(string part, MapSpot spot)
    {
        string name = part.EndsWith(" -") ? part[..^2] : LabelOf(part, spot);
        return name == Named(spot) ? "" : name;
    }

    // (in the randomizers' files the names have no apostrophe, and a hole has a name of its own)
    private static readonly (string From, string To)[] s_said =
    [
        ("Hyrule Castle Secret Entrance Stairs", "Secret Passage"), ("Hyrule Castle Secret Entrance Drop", "Secret Passage (hole)"), ("Bat Cave Cave", "Bat Cave"),
        ("Kakariko Well Cave", "Kakariko Well"), ("Lost Woods Hideout Stump", "Lost Woods Hideout"), ("Lumberjack Tree Cave", "Lumberjack Tree"), ("Lumberjack Tree Tree", "Lumberjack Tree (hole)"),
        ("North Fairy Cave Drop", "North Fairy Cave (hole)"), ("Kakariko Well Drop", "Kakariko Well (hole)"), ("Bat Cave Drop", "Bat Cave (hole)"), ("Lost Woods Hideout Drop", "Lost Woods Hideout (hole)"),
        ("Tavern North", "Tavern (Back)"), ("Dark World Hammer Peg Cave", "Hammer Peg Cave"), ("Castle Tower", "Agahnim's Tower"), ("Agahnims", "Agahnim's"), ("Aginahs", "Aginah's"), ("Blacksmiths", "Blacksmiths'"), ("Blinds", "Blind's"), ("Ganons", "Ganon's"), ("Kings Grave", "King's Grave"), ("Links House", "Link's House"),
        ("Sahasrahlas", "Sahasrahla's"), ("Sick Kids", "Sick Kid's"), ("Thieves Town", "Thieves' Town"), ("Two Brothers House", "Two Brothers' House"), ("Inverted ", ""),
    ];

    /// <summary>What a square is called: its place when it has one, what its places have in common, or its door.</summary>
    private static string Title(MapSpot spot) => spot.Side == null ? Named(spot) : $"{Named(spot)} ({spot.Side})";

    private static string Named(MapSpot spot)
    {
        var places = spot.Behind;
        if (spot.Door == null && places.Count == 1 && !places[0].EndsWith(" 1"))
            return places[0];
        string name = spot.Name;
        if (spot.Door == null && places.Count > 0 && places[0].IndexOf(" - ") is > 0 and var cut && places.TrueForAll(place => place.StartsWith(places[0][..cut])))
            name = places[0][..cut];
        else if (spot.Door == null && name.IndexOf(" (") is > 0 and var aside)
            name = name[..aside];
        foreach (var (from, to) in s_said)
            name = name.Replace(from, to);
        return name;
    }

    private static string LabelOf(string place, MapSpot spot)
    {
        int cut = place.IndexOf(" - ");
        return cut > 0 && spot.Behind.Count > 1 && spot.Behind.TrueForAll(other => other.StartsWith(place[..cut])) ? place[(cut + 3)..] : place;
    }

    private static ModImage Picture(string item) => item.Length == 0 ? null : ItemPictures.OnScreens(item);

    // ---- what Link has ------------------------------------------------------------------------------------------------
    // Each case: the items that light it, the best first, and the one its shadow shows.
    private static readonly (Thing Thing, string Item)[][] s_cases =
    [
        [(Thing.SilverBow, "BowAndSilverArrows"), (Thing.Bow, "Bow")], [(Thing.RedBoomerang, "RedBoomerang"), (Thing.BlueBoomerang, "Boomerang")], [(Thing.Hookshot, "Hookshot")],
        [(Thing.SingleBomb, "Bomb")], [(Thing.Mushroom, "Mushroom")], [(Thing.MagicPowder, "Powder")], [(Thing.FireRod, "FireRod")], [(Thing.IceRod, "IceRod")],
        [(Thing.Bombos, "Bombos")], [(Thing.Ether, "Ether")], [(Thing.Quake, "Quake")],
        [(Thing.Lamp, "Lamp")], [(Thing.Hammer, "Hammer")], [(Thing.Shovel, "Shovel")], [(Thing.Flute, "OcarinaInactive")], [(Thing.BugCatchingNet, "BugCatchingNet")],
        [(Thing.BookOfMudora, "BookOfMudora")], [(Thing.Bottle, "Bottle")], [(Thing.Bottle, "Bottle")], [(Thing.Bottle, "Bottle")], [(Thing.Bottle, "Bottle")], [(Thing.CaneOfSomaria, "CaneOfSomaria")],
        [(Thing.CaneOfByrna, "CaneOfByrna")], [(Thing.Cape, "Cape")], [(Thing.MagicMirror, "MagicMirror")], [(Thing.TitansMitts, "TitansMitt"), (Thing.PowerGlove, "PowerGlove")],
        [(Thing.PegasusBoots, "PegasusBoots")], [(Thing.Flippers, "Flippers")], [(Thing.MoonPearl, "MoonPearl")],
        [(Thing.GoldenSword, "L4Sword"), (Thing.TemperedSword, "L3Sword"), (Thing.MasterSword, "L2Sword"), (Thing.FighterSword, "L1Sword")],
        [(Thing.MirrorShield, "MirrorShield"), (Thing.RedShield, "RedShield"), (Thing.BlueShield, "BlueShield")], [(Thing.RedMail, "RedMail"), (Thing.BlueMail, "BlueMail")],
        [(Thing.MagicUpgrade14, "QuarterMagic"), (Thing.MagicUpgrade12, "HalfMagic")],
    ];

    private static readonly Dictionary<ModImage, ModImage> s_shadows = new();

    private static ModImage Shadow(ModImage picture)
    {
        if (!s_shadows.TryGetValue(picture, out var made))
            s_shadows[picture] = made = picture.Recolor(c =>
            {
                if (c >> 24 == 0)
                    return c;
                // (nearly grey: what is left of the colors tells the fire rod from the ice rod)
                uint light = ((c & 0xff) * 3 + (c >> 8 & 0xff) * 6 + (c >> 16 & 0xff)) / 10;
                uint Dim(uint one) => (light * 3 + one) / 4 * 5 / 16 + 0x10;
                return 0xff000000u | Dim(c >> 16 & 0xff) << 16 | Dim(c >> 8 & 0xff) << 8 | Dim(c & 0xff);
            });
        return made;
    }

    // The items, a number of cases a row; returns the height used.
    private float Items(UiPainter p, Rectangle r, int columns)
    {
        if (Sight == null)
            return 0;
        int rows = (s_cases.Length + columns - 1) / columns;
        float gap = MathF.Round(4 * p.S), side = MathF.Floor(Math.Min((r.Width - gap * (columns - 1)) / columns, (r.Height - gap * (rows - 1)) / rows));
        float step = (r.Width - side) / (columns - 1);
        if (step > side + 2 * gap)
            step = side + 2 * gap;
        int icon = 16 * Math.Max(1, (int)(side * 0.92f / 16)), bottles = 0;
        for (int i = 0; i < s_cases.Length; i++)
        {
            var box = new Rectangle((int)(r.X + i % columns * step), (int)(r.Y + i / columns * (side + gap)), (int)side, (int)side);
            p.Fill(box, Color.Black);
            string item = s_cases[i].FirstOrDefault(c => c.Thing switch
            {
                Thing.Bottle => Bottles > bottles,
                Thing.SingleBomb => _tracker.Seed.Rules.Bombs != 0 || Sight.Items.Exists(i => i.StartsWith("BombUpgrade")),
                Thing.Flute => Has(Thing.Flute) || Has(Thing.ActivatedFlute),
                _ => Has(c.Thing),
            }).Item;
            if (s_cases[i][0].Thing == Thing.Bottle)
                bottles++;
            if (Picture(item ?? s_cases[i][^1].Item) is { } picture)
                p.Image(item != null ? picture : Shadow(picture), 0, new Rectangle(box.X + (box.Width - icon) / 2, box.Y + (box.Height - icon) / 2, icon, icon));
        }
        return rows * side + (rows - 1) * gap;
    }

    private bool Has(Thing thing) => Sight.Have.GetValueOrDefault(thing) > 0;
    private int Bottles => Sight.Items.Count(i => i.StartsWith("Bottle"));

    // ---- the dungeons -------------------------------------------------------------------------------------------------
    // By the game's own numbers, in the order one goes to them.
    private static readonly (int Number, string Name)[] s_dungeons =
        [(2, "Eastern"), (3, "Desert"), (10, "Hera"), (6, "Darkness"), (5, "Swamp"), (8, "Skull"), (11, "Thieves"), (9, "Ice"), (7, "Mire"), (12, "Turtle")];

    private void Dungeons(UiPainter p, Rectangle r)
    {
        p.Fill(r, UiTheme.Row);
        p.Frame(r, UiTheme.NoteBar * 0.6f, Look.Line(p));
        if (Sight == null)
            return;
        float S = p.S, row = r.Height / (s_dungeons.Length + 1f);
        var size = row >= p.LineHeight(UiTextSize.Normal) + 3 * S ? UiTextSize.Normal : UiTextSize.Small;
        string[] heads = ["Dungeon", "Prize", "Left", "Big key", "Medallion"], longest = ["Darkness", "Green Pendant", "14", "", ""];
        // (each as wide as its longest, what is left shared between them; smaller letters when even that is too wide)
        float[] Wide(UiTextSize of) => heads.Select((h, i) => Math.Max(p.Measure(h, UiTextSize.Small).X, p.Measure(longest[i], of).X + (i == 1 ? 24 * S : 0))).ToArray();
        float inner = r.Width - 28 * S;
        if (size == UiTextSize.Normal && Wide(size).Sum() + 4 * 18 * S > inner)
            size = UiTextSize.Small;
        var wide = Wide(size);
        float zoom = Math.Clamp((inner - 4 * 14 * S) / wide.Sum(), 0.7f, 1), between = Math.Max(0, (inner - wide.Sum() * zoom) / 4);
        float X(int column) => r.X + 14 * S + wide.Take(column).Sum() * zoom + column * between;
        float Y(int line, UiTextSize of) => r.Y + line * row + (row - p.LineHeight(of) * zoom) / 2;
        for (int i = 0; i < heads.Length; i++)
            p.Text(heads[i], X(i), Y(0, UiTextSize.Small), UiTheme.Dim, UiTextSize.Small, zoom);
        for (int i = 0; i < s_dungeons.Length; i++)
        {
            var (number, name) = s_dungeons[i];
            int line = i + 1;
            p.Fill(new Rectangle(r.X, (int)(r.Y + line * row), r.Width, Math.Max(1, (int)S)), UiTheme.NoteBar * 0.25f);
            string place = Locations.kPrizes[number], area = place[..place.IndexOf(" - ")];
            bool won = Sight.Taken.Contains(place);
            int left = _mod.PlacesOf(area).Count(l => !Sight.Taken.Contains(l));
            p.Text(name, X(0), Y(line, size), UiTheme.Text, size, zoom);
            float px = X(1);
            // (any item at all in a seed that puts the prizes anywhere, the other players' too)
            string prize = PrizeOf(Sight.Held.GetValueOrDefault(place));
            px += p.Text(prize, px, Y(line, size), won ? UiTheme.Gold : UiTheme.Text, size, zoom * Math.Min(1, (wide[1] - 24 * S) / Math.Max(1, p.Measure(prize, size).X)));
            float cy = r.Y + (line + 0.5f) * row;
            if (won)
                Tick(p, new Vector2(px + 14 * S, cy), 7 * S, UiTheme.Gold);
            p.Text(left.ToString(), X(2), Y(line, size), left == 0 ? UiTheme.Faint : UiTheme.Text, size, zoom);
            if (Sight.Items.Exists(item => DungeonItems.Of(item) is { Kind: "BigKey" } key && key.Dungeon == number))
                Tick(p, new Vector2(X(3) + 9 * S, cy), 8 * S, UiTheme.Text);
            else
                p.Text("-", X(3), Y(line, size), UiTheme.Faint, size, zoom);
            if (area is not ("Misery Mire" or "Turtle Rock"))
                continue;
            var medallion = area == "Misery Mire" ? Sight.Mire : Sight.TurtleRock;
            if (medallion != Thing.Nothing && Picture(medallion.ToString()) is { } picture)
            {
                int icon = 16 * Math.Max(1, (int)(row / 16));
                p.Image(picture, 0, new Rectangle((int)X(4), (int)(cy - icon / 2f), icon, icon));
            }
            else
                p.Text("?", X(4), Y(line, size), UiTheme.Text, size, zoom);
        }
    }

    private static void Tick(UiPainter p, Vector2 c, float r, Color ink)
    {
        float thick = Math.Max(2, r * 0.36f);
        p.Line(c + new Vector2(-r * 0.75f, 0), c + new Vector2(-r * 0.15f, r * 0.6f), thick, ink);
        p.Line(c + new Vector2(-r * 0.15f, r * 0.6f), c + new Vector2(r * 0.8f, -r * 0.6f), thick, ink);
    }

    // As the game's map tells them apart: the green pendant, the two red crystals.
    private static string PrizeOf(string prize) => prize switch
    {
        null => "?",
        "" => "Other player",
        "PendantOfCourage" => "Green Pendant",
        "Crystal5" => "Crystal 5",
        "Crystal6" => "Crystal 6",
        _ when prize.StartsWith("Pendant") => "Pendant",
        _ when prize.StartsWith("Crystal") => "Crystal",
        _ => Seed.Pretty(prize),
    };
}
