using System.Globalization;
using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>Where the seed list is opened from.</summary>
internal enum SeedListUse
{
    /// <summary>A new game file starts: choose its seed (or the original game), or make one.</summary>
    NewGame,
    /// <summary>The mod's options, no game being played: make seeds, rename or delete them.</summary>
    Options,
    /// <summary>The mod's options during a game: the seed played, the list to read; nothing can be chosen.</summary>
    InGame,
}

/// <summary>
/// The Randomizer's home: the seeds, whichever randomizer made them, each with its mark; the one under the cursor on the
/// right with its settings, its code and what can be done with it. Controller: up / down choose (held: faster and faster), up
/// again from the first one goes to "New seed" and what is beside it, right (or down from the last one) to what can be done;
/// L / R show one randomizer's only, A plays it (a new game) or goes to what can be done, as Y does, X makes a new seed, B
/// goes back (not in a new game: it needs a choice). During a game the seed played is shown, with what can be done with it.
/// </summary>
internal sealed class SeedScreen : ModHdScreen
{
    // A row: a seed, or the original game (a new game's first row).
    private sealed record Row(Seed Seed);

    private readonly RandomizerMod _mod;
    private readonly SeedListUse _use;
    private int _filter, _cursor;
    private readonly Stops _stops = new();   // a new seed and the filters over the list, what can be done with the seed
    private const string Top = "top", Acts = "";
    private bool _begun;                 // the cursor had its first place
    private int _run;                    // moves since the arrow is held
    private double _movedAt;
    private float _top, _visible = 8;    // the list's first row and how many it shows (whole ones, but under a finger)
    private float _rowH = 1;
    private Question _question;
    private string _message;             // what an action did
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();

    // (the sound goes on under the screen in a new game: the file select's when the file is chosen)
    public override bool KeepsSound => _use == SeedListUse.NewGame;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    /// <summary>The one open, null when none is: a file dropped on the window goes to it.</summary>
    internal static SeedScreen Shown { get; private set; }
    internal SeedListUse Use => _use;
    public override void OnClose() => Shown = Shown == this ? null : Shown;

    public SeedScreen(RandomizerMod mod, SeedListUse use, Seed select = null)
    {
        (_mod, _use) = (mod, use);
        Shown = this;
        string hash = select?.Hash ?? (use == SeedListUse.NewGame ? mod.LastHash : use == SeedListUse.InGame ? mod.Playing?.Hash : null);
        _cursor = Math.Max(0, Rows.FindIndex(r => r.Seed != null && r.Seed.Hash == hash));
        _top = Math.Max(0, _cursor - 3);
    }

    // ---- the list
    // (during a game, its seed first, even when it is no longer in the Seeds folder: the game file keeps a copy)
    private List<Seed> Listed
    {
        get
        {
            var all = _mod.SortedSeeds().ToList();
            if (_use == SeedListUse.InGame && _mod.PlayingSeed is { } played && all.All(s => s.Hash != played.Hash))
                all.Insert(0, played);
            return all;
        }
    }

    private List<(string Name, Func<Seed, bool> Of)> Filters
    {
        get
        {
            var seeds = Listed;
            var all = new List<(string, Func<Seed, bool>)> { ("All", _ => true) };
            foreach (var list in OptionLists.All.Where(l => seeds.Any(s => s.OptionList == l)))
                all.Add((list.Name, s => s.OptionList == list));
            if (seeds.Any(s => s.Multiworld != null))
                all.Add(("Online", s => s.Multiworld != null));
            return all;
        }
    }

    private List<Row> Rows
    {
        get
        {
            var filters = Filters;
            _filter = Math.Clamp(_filter, 0, filters.Count - 1);
            var rows = Listed.Where(filters[_filter].Of).Select(s => new Row(s)).ToList();
            if (_filter == 0 && _use == SeedListUse.NewGame)
                rows.Insert(0, new Row((Seed)null));
            return rows;
        }
    }

    private Row Current(List<Row> rows) => rows.Count == 0 ? null : rows[Math.Clamp(_cursor, 0, rows.Count - 1)];
    private static bool Playable(Seed s) => s == null || s.Problem.Length == 0;
    private bool IsPlayed(Seed s) => s != null && s.Hash == _mod.Playing?.Hash;

    /// <summary>Puts the cursor on a seed (after one is made or renamed).</summary>
    internal void Select(Seed seed)
    {
        if (_mod.Seeds.Contains(seed) && !Filters[Math.Clamp(_filter, 0, Filters.Count - 1)].Of(seed))
            _filter = 0;
        var rows = Rows;
        int i = rows.FindIndex(r => r.Seed == seed);
        if (i < 0)
            return;
        _cursor = i;
        _top = Math.Clamp(_cursor - 3, 0, Math.Max(0, rows.Count - _visible));
    }

    // ---- what can be done
    private List<(string Label, Look.Kind Kind, Action Act)> Actions(Row row)
    {
        var list = new List<(string, Look.Kind, Action)>();
        if (row == null)
            return list;
        var seed = row.Seed;
        if (_use == SeedListUse.InGame)
        {
            if (IsPlayed(seed) && _mod.Playing.Online != null)
                list.Add(("Online game", Look.Kind.Plain, () => { Look.Chosen(); _mod.OpenOnlinePage(); }));
            if (IsPlayed(seed) && _mod.IsBeaten)
                list.Add(("Results", Look.Kind.Plain, () => { Look.Chosen(); Game.Ui.Screens.Open(new FinishedScreen(_mod)); }));
            if (IsPlayed(seed) && !_mod.Playing.Sealed)
                list.Add(("Spoiler", Look.Kind.Plain, Spoiler));
            list.Add(("Export", Look.Kind.Plain, () => Export(seed)));
            return list;
        }
        // (a world of a game with others: joined first; once it is, playing it connects by itself)
        bool online = seed?.Online != null && Playable(seed), first = online && seed.Multiworld != null && !_mod.Online.IsJoined(seed.Hash);
        if (first)
            list.Add(("Join online", _use == SeedListUse.NewGame ? Look.Kind.Main : Look.Kind.Plain, () => Join(seed)));
        if (_use == SeedListUse.NewGame && Playable(seed))
            list.Add((first ? "Play offline" : "Play", first ? Look.Kind.Plain : Look.Kind.Main, () => Play(seed)));
        if (seed == null)
            return list;
        if (online && !first)
            list.Add((_mod.Online.IsJoined(seed.Hash) ? "Connection" : "Join online", Look.Kind.Plain, () => Join(seed)));
        list.Add(("Rename", Look.Kind.Plain, () => Rename(seed)));
        list.Add(("Export", Look.Kind.Plain, () => Export(seed)));
        if (seed.Options != null && _mod.Makers.Any(m => m.List == seed.OptionList))
            list.Add(("New seed like this", Look.Kind.Plain, () => New(seed)));
        list.Add(("Delete", Look.Kind.Bad, () => Delete(seed)));
        return list;
    }

    private void Play(Seed seed)
    {
        Look.Chosen();
        _mod.Choose(seed);
        Close();
    }

    private void Join(Seed seed)
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new OnlineScreen(_mod, seed.Hash, seed.Online, seed.Multiworld, _use == SeedListUse.NewGame, () => Joined(seed)));
    }

    // Its game is joined: a new game file plays it at once.
    private void Joined(Seed seed)
    {
        if (_use == SeedListUse.NewGame)
        {
            _mod.Choose(seed);
            Close();
            return;
        }
        _stops.Leave();
        Select(seed);
        _message = "The connection works. A game file that plays this seed joins the others by itself.";
    }

    private void Rename(Seed seed)
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new NameScreen("Name of the seed", seed.Name, name =>
        {
            _message = _mod.Folder.Rename(seed, name) is { } renamed ? $"Renamed to \"{renamed.Name}\"." : "The seed could not be renamed.";
            Select(_mod.Seeds.FirstOrDefault(s => s.Path == seed.Path));
        }));
    }

    private void Export(Seed seed)
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new ExportScreen(seed, !IsPlayed(seed) || _mod.SpoilerAllowed, KeepsSound, _mod.Comfort.Settings));
    }

    // A game file playing the seed goes on: its save keeps the whole seed.
    private void Delete(Seed seed)
    {
        Look.Chosen();
        var files = _mod.FilesPlaying(seed);
        string text = $"\"{seed.Name}\" and its file will be deleted for good. " + (files.Count == 0 ? "No game file plays it."
            : $"Game file {string.Join(", ", files)} goes on playing it: its save keeps the whole seed.");
        _question = new Question("Delete this seed?", text, ("Keep", Look.Kind.Plain, null), ("Delete", Look.Kind.Bad, () =>
        {
            _message = _mod.Folder.Delete(seed) ? $"\"{seed.Name}\" deleted." : $"\"{seed.Name}\" could not be deleted.";
            _stops.Leave();
            _cursor = Math.Clamp(_cursor, 0, Math.Max(0, Rows.Count - 1));
        }));
    }

    private void Spoiler()
    {
        Look.Chosen();
        void Open()
        {
            var seed = _mod.PlayingSeed;
            var spoiler = seed != null ? seed.Spoiler : _mod.Playing.Items.Select(kv => ("Seed", kv.Key, kv.Value)).ToList();
            Game.Ui.Screens.Open(new SpoilerScreen(seed?.Name ?? _mod.Playing.Name, spoiler));
        }
        if (_mod.SpoilerAllowed)
            Open();
        else
            _question = new Question("Show the spoiler?", "It shows where every item of this game is, and Ganon is not beaten yet. This cannot be undone for this game file.",
                ("Not now", Look.Kind.Plain, null), ("Show", Look.Kind.Bad, () => { _mod.RevealSpoiler(); Open(); }));
    }

    // A new seed: its randomizer chosen first when there are several; like another one: its settings.
    internal void New(Seed like = null)
    {
        if (_use == SeedListUse.InGame)
            return;
        Look.Chosen();
        _message = null;
        bool plays = _use == SeedListUse.NewGame;
        var makers = _mod.Makers;
        Game.Ui.Screens.Open(like != null ? new SettingsScreen(_mod, like.OptionList, like.Options, null, plays, Made)
            : new ChoiceScreen(_mod, makers, plays, Made, Imported, Joined));
    }

    // (not played at once: its page says what it is, and whether it can be played)
    internal void Imported(Seed seed)
    {
        _stops.Leave();
        Select(seed);
        _message = Playable(seed) ? "Imported." : "Imported, but it cannot be played yet.";
    }

    internal void Made(Seed seed)
    {
        if (_use == SeedListUse.NewGame)
        {
            _mod.Choose(seed);
            Close();
            return;
        }
        _stops.Leave();
        Select(seed);
        _message = "Made. Start a new game file to play it.";
    }

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_question != null)
        {
            var asked = _question;
            if (asked.Update(input) && _question == asked)
                _question = null;
            return;
        }
        var rows = Rows;
        var actions = Actions(Current(rows));
        // (no seed yet: the first thing to do is to make one)
        if (!_stops.On && (rows.Count == 0 || !_begun && rows.All(r => r.Seed == null)))
            _stops.Enter(Stops.Up, Top);
        _begun |= _stops.Any;
        if (!_stops.Update(input, Age))
        {
            int by = (input.Down ? 1 : 0) - (input.Up ? 1 : 0), to = Math.Clamp(_cursor + by * Step(by), 0, Math.Max(0, rows.Count - 1));
            if (by != 0 && to == _cursor)
                _stops.Enter(by < 0 ? Stops.Up : Stops.Down, by < 0 ? Top : Acts);
            else if (by != 0)
                To(to);
            if (input.Right)
                _stops.Enter(Stops.Right, Acts);
            if (input.Confirm && _use != SeedListUse.Options)
            {
                if (actions.Count > 0) actions[0].Act(); else Look.Refused();
            }
            else if (input.Confirm || input.PageUp)
            {
                if (!_stops.Enter(Stops.Right, Acts))
                    Look.Refused();
            }
            if (input.Back && _use != SeedListUse.NewGame)
                Leave();
        }
        else if (input.PageUp && _stops.Group == Acts)
        {
            _stops.Leave();
            Look.Moved();
        }
        if (input.PrevTab || input.Swipe > 0) Filter(-1);
        if (input.NextTab || input.Swipe < 0) Filter(1);
        if (input.PageDown) New();
        if (input.Wheel != 0 || input.Drag != 0)
            _top = Math.Clamp(_top - input.Wheel * 3 - input.Drag / _rowH, 0, Math.Max(0, rows.Count - _visible));
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void To(int row)
    {
        (_cursor, _message) = (row, null);
        Look.Moved();
        if (_cursor < _top) _top = _cursor;
        if (_cursor >= _top + _visible) _top = _cursor - _visible + 1;
    }

    // One row at a time; an arrow held in a long list goes further each time.
    private int Step(int by)
    {
        if (by == 0)
            return 0;
        _run = Age - _movedAt < 0.2 ? _run + 1 : 0;
        _movedAt = Age;
        return _run > 24 ? 5 : _run > 10 ? 2 : 1;
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    private void Filter(int by) => SetFilter((_filter + by + Filters.Count) % Filters.Count);

    private void SetFilter(int filter)
    {
        if (filter == _filter)
            return;
        var seed = Current(Rows)?.Seed;
        _filter = filter;
        (_message, _cursor, _top) = (null, 0, 0);
        if (_stops.Group != Top)
            _stops.Leave();
        if (Rows.FindIndex(r => r.Seed == seed) is var i and > 0)
            (_cursor, _top) = (i, Math.Max(0, i - 3));
        Look.Moved();
    }

    // ---- drawing: every place measured from the window ---------------------------------------------------------------
    private string About => _use switch
    {
        SeedListUse.NewGame => "Choose this new game's seed",
        SeedListUse.Options => "Seeds",
        _ => "Seeds (a game is being played)",
    };

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        var rows = Rows;
        var current = Current(rows);
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M;
        float y = phone ? Phone.Header(p, "Randomizer", About, _clicks, _use == SeedListUse.NewGame ? null : Leave) : Look.Header(p, "Randomizer", About);
        y = DrawFilters(p, M, y, W, phone) + (phone ? 8 : 12) * S;
        float bottom = phone ? Phone.FootTop(p) : Look.KeysTop(p) - 14 * S, gap = (phone ? 8 : 14) * S;
        var list = new Rectangle((int)M, (int)y, (int)(W * 0.44f), (int)(bottom - y));
        var view = new Rectangle((int)(list.Right + gap), (int)y, (int)(M + W - list.Right - gap), (int)(bottom - y));
        if (rows.Count > 0)
            _stops.OwnAt(list);
        p.Panel(list);
        p.Panel(view);
        DrawList(p, list, rows);
        DrawSeed(p, view, current, phone);
        if (phone)
            Phone.Foot(p, _message ?? Advice(current), _message != null ? UiTheme.Ok : Look.Soft, _clicks, _stops, Actions(current).Select(a => new Press(a.Label, a.Kind, a.Act)).ToArray());
        Look.Keys(p, Keys(current));
        _question?.Draw(p);
    }

    private (string[], string)[] Keys(Row current)
    {
        var actions = Actions(current);
        if (_stops.On)
            return _stops.Keys;
        var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Choose") };
        if (actions.Count > 0)
            keys.Add((new[] { "Confirm" }, _use == SeedListUse.Options ? "Actions" : actions[0].Label));
        if (_use == SeedListUse.NewGame && actions.Count > 1)
            keys.Add((new[] { "PageUp" }, "More"));
        if (Filters.Count > 1)
            keys.Add((new[] { "PrevTab", "NextTab" }, "Filter"));
        if (_use != SeedListUse.InGame)
            keys.Add((new[] { "PageDown" }, "New seed"));
        if (_use != SeedListUse.NewGame)
            keys.Add((new[] { "Back" }, "Back"));
        return keys.ToArray();
    }

    // What to know of the row under the cursor, "" when all is said.
    private string Advice(Row row)
    {
        if (_use == SeedListUse.InGame)
        {
            string plays = _mod.Playing is { } now ? $"\"{_mod.Seeds.FirstOrDefault(s => s.Hash == now.Hash)?.Name ?? now.Name}\"" : "the original game";
            return IsPlayed(row?.Seed) ? "This game file keeps this seed." : $"This game file plays {plays}. To play another seed, start a new game file.";
        }
        if (_mod.Folder.Broken.Count is > 0 and var broken)
            return $"{(broken == 1 ? "A file" : $"{broken} files")} in the Seeds folder could not be read. To see why: New seed, then Import a seed.";
        if (row == null)
            return "No seed yet. Make one, then start a new game file to play it.";
        return _use == SeedListUse.NewGame ? "This game file keeps its choice for good; the others keep theirs." : "";
    }

    // The filters, each with how many seeds it shows, and on the right what makes a new one; returns what is under them.
    private float DrawFilters(UiPainter p, float x, float y, float w, bool phone)
    {
        float S = p.S, h = phone ? Phone.Finger * S : p.LineHeight(UiTextSize.Normal) + 18 * S, right = x + w;
        var seeds = Listed;
        if (_use != SeedListUse.InGame)
        {
            const string label = "New seed", key = "PageDown";
            float bw = Look.ButtonWidth(p, label, key);
            var r = new Rectangle((int)(right - bw), (int)y, (int)bw, (int)h);
            Look.Button(p, r, label, seeds.Count == 0 ? Look.Kind.Main : Look.Kind.Plain, _stops.Add(r, label, () => New(), Top) && !p.Touching, key);
            _clicks.Add((r, () => New()));
        }
        var filters = Filters;
        float gy = y + (h - p.LineHeight(UiTextSize.Small)) / 2;
        if (filters.Count > 1)
            x += p.Glyph("PrevTab", x, gy) is > 0 and var g ? g + 8 * S : 0;
        for (int i = 0; i < filters.Count; i++)
        {
            string name = filters[i].Name, count = seeds.Count(filters[i].Of).ToString();
            float nw = p.Measure(name, UiTextSize.Normal).X, cw = p.Measure(count, UiTextSize.Small).X;
            var r = new Rectangle((int)x, (int)y, (int)(nw + cw + 42 * S), (int)h);
            bool on = i == _filter;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            p.Text(name, x + 17 * S, y + (h - p.LineHeight(UiTextSize.Normal)) / 2, on ? UiTheme.CaseOnText : UiTheme.Dim);
            p.Text(count, x + 25 * S + nw, gy, on ? UiTheme.CaseOnText : UiTheme.Dim, UiTextSize.Small);
            int k = i;
            if (filters.Count > 1 && _stops.Add(r, "Show these", () => SetFilter(k), Top) && !p.Touching)
                p.Ringed(r);
            _clicks.Add((r, () => SetFilter(k)));
            x = r.Right + 4 * S;
        }
        if (filters.Count > 1)
            p.Glyph("NextTab", x + 4 * S, gy);
        return y + h;
    }

    private void DrawList(UiPainter p, Rectangle list, List<Row> rows)
    {
        float S = p.S, pad = 10 * S, gap = 4 * S, normal = p.LineHeight(UiTextSize.Normal), small = p.LineHeight(UiTextSize.Small);
        float rowH = _rowH = normal + small + 14 * S + gap, more = p.Touching ? 0 : small + 2 * S;
        var area = new Rectangle((int)(list.X + pad), (int)(list.Y + pad), (int)(list.Width - 2 * pad), (int)(list.Height - 2 * pad));
        if (rows.Count == 0)
        {
            p.TextCentered("No seed yet", list.Center.X, list.Center.Y - normal, UiTheme.Dim);
            return;
        }
        // (whole rows, and under them how many more there are; under a finger the rows go to the edge)
        _visible = Math.Max(1, p.Touching ? area.Height / rowH : rows.Count * rowH - gap <= area.Height ? rows.Count : (int)((area.Height - more) / rowH));
        _top = Math.Clamp(p.Touching ? _top : MathF.Ceiling(_top), 0, Math.Max(0, rows.Count - _visible));
        int around = (int)(4 * S);
        p.Clip(new Rectangle(area.X - around, area.Y - around, area.Width + 2 * around, area.Height + 2 * around));
        float badge = Look.BadgeWidth(p);
        for (int n = (int)_top; n < _top + _visible && n < rows.Count; n++)
        {
            var seed = rows[n].Seed;
            var r = new Rectangle(area.X, (int)(area.Y + (n - _top) * rowH), area.Width, (int)(rowH - gap));
            bool on = n == _cursor;
            Look.Row(p, r, on);
            float x = r.X + 16 * S, ty = r.Y + (r.Height - normal - small) / 2;
            string mark = "", name = "Original game", about = "A Link to the Past as it is";
            var ink = UiTheme.Section;
            if (seed != null)
            {
                if (seed.OptionList != null)
                    Look.Badge(p, seed.OptionList, x, r.Y + (r.Height - Look.BadgeHeight(p)) / 2);
                x += badge + 12 * S;
                (name, about) = (seed.Name, Told(seed));
                if (_use == SeedListUse.InGame && IsPlayed(seed)) (mark, ink) = ("this game", UiTheme.Ok);
                else if (!Playable(seed)) (mark, ink) = ("cannot be played", UiTheme.Bad);
                else if (_mod.FilesPlaying(seed) is { Count: > 0 } files) mark = "in file " + string.Join(", ", files);
                else if (seed.Multiworld != null) mark = "online";
            }
            float markW = mark.Length == 0 ? 0 : p.Measure(mark, UiTextSize.Small).X + 12 * S;
            // (the mark beside the name, or under it when the name needs the whole row)
            float wide = r.Right - 14 * S - x;
            bool under = p.Measure(name, UiTextSize.Normal).X > wide - markW;
            p.TextRight(mark, r.Right - 14 * S, under ? ty + normal : ty + (normal - small) / 2, ink, UiTextSize.Small);
            Look.OneLine(p, name, x, ty, under ? wide : wide - markW, Playable(seed) ? UiTheme.Text : UiTheme.Dim);
            Look.OneLine(p, about, x, ty + normal, under ? wide - markW : wide, on ? Look.Soft : UiTheme.Dim, UiTextSize.Small);
            if (on && !p.Touching && !_stops.On)
                p.Ringed(r);
            int k = n;
            _clicks.Add((Rectangle.Intersect(r, area), () =>
            {
                if (_cursor == k)
                    return;
                (_cursor, _message) = (k, null);
                Look.Moved();
            }));
        }
        p.Clip(null);
        int below = rows.Count - (int)(_top + _visible);
        if (!p.Touching && rows.Count > _visible)
        {
            string text = below > 0 ? $"{below} more" : $"{rows.Count} in all";
            float cx = area.Center.X, ty = area.Bottom - small, tw = p.Measure(text, UiTextSize.Small).X;
            p.TextCentered(text, cx, ty, UiTheme.Dim, UiTextSize.Small);
            if (below > 0)
                Look.Down(p, cx + tw / 2 + 14 * S, ty + small / 2, UiTheme.Dim);
        }
    }

    // A seed in a few words: where it starts, and the preset it is of or its goal.
    private static string Told(Seed seed)
    {
        if (seed.Options is not { } settings || seed.OptionList is not { } list)
            return seed.Sealed ? "Its settings are hidden" : "Its settings are not in its file";
        var near = list.Nearest(settings);
        string start = settings.Show(list.Main[0]), goal = settings.Show(list.Main[1]);
        return start + " · " + (near.Changes == 0 && near.Key != "default" && near.Name != start ? near.Name : goal)
            + (seed.Multiworld is { } multi ? $" · {multi.Players} players" : "");
    }

    // ---- the seed under the cursor
    private void DrawSeed(UiPainter p, Rectangle view, Row row, bool phone)
    {
        float S = p.S, padX = (phone ? 16 : 24) * S, x = view.X + padX, y = view.Y + (phone ? 8 : 16) * S, w = view.Width - 2 * padX, small = p.LineHeight(UiTextSize.Small);
        float bottom = view.Bottom - (phone ? 6 : 18) * S;
        if (!phone)   // (a phone's are at the screen's foot)
            bottom = DrawActions(p, x, bottom, w, Actions(row)) - 12 * S;
        string advice = phone ? "" : _message ?? Advice(row);
        if (advice.Length > 0)
        {
            bottom -= p.Wrap(advice, w, UiTextSize.Small).Count * small;
            p.Paragraph(advice, x, bottom, w, _message != null ? UiTheme.Ok : UiTheme.Dim, UiTextSize.Small);
            bottom -= 8 * S;
        }
        if (row == null)
            return;
        var size = phone ? UiTextSize.Large : UiTextSize.Title;
        Look.OneLine(p, row.Seed?.Name ?? "Original game", x, y, w, UiTheme.Section, size);
        y += p.LineHeight(size) + 4 * S;
        if (row.Seed is not { } seed)
        {
            p.Paragraph("No randomizer: this game file plays A Link to the Past as it is.", x, y, w, UiTheme.Text, UiTextSize.Small);
            return;
        }
        // whose seed it is, its code of letters or its date
        float bx = x;
        if (seed.OptionList != null)
            bx += Look.Badge(p, seed.OptionList, x, y) + 12 * S;
        string info = seed.Code != null ? "Made " + seed.Made.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) : seed.Hash;
        if (_mod.FilesPlaying(seed) is { Count: > 0 } files)
            info += $" · in file {string.Join(", ", files)}";
        Look.OneLine(p, info, bx, y + S, x + w - bx, UiTheme.Dim, UiTextSize.Small);
        y += Look.BadgeHeight(p) + (phone ? 6 : 14) * S;

        // from the bottom up: its code of items, then what to know of it
        // (not of a world made with others: its code alone does not make it)
        if (seed.Code != null && seed.Multiworld == null && seed.Options != null && SettingsCode.Of(seed.OptionList, seed.Options) is { } own)
        {
            var whole = own.Concat(seed.Code).ToArray();
            float label = p.Measure("Code", UiTextSize.Small).X + 12 * S, box = Math.Min((phone ? 22 : 28) * S, (w - label) / (whole.Length * 1.12f + 0.4f));
            if (box >= 14 * S)
            {
                bottom -= box;
                p.Text("Code", x, bottom + (box - small) / 2, UiTheme.Dim, UiTextSize.Small);
                Look.Code(p, whole, x + label, bottom, box, own.Length);
                bottom -= (phone ? 6 : 12) * S;
            }
        }
        // (the items its ROM shows on the file select, as the site and the other players see them)
        else if (seed.ScreenCode is { } shown)
        {
            float label = p.Measure("Code", UiTextSize.Small).X + 12 * S, box = (phone ? 22 : 28) * S;
            bottom -= box;
            p.Text("Code", x, bottom + (box - small) / 2, UiTheme.Dim, UiTextSize.Small);
            Look.Code(p, shown, x + label, bottom, box, rom: true);
            bottom -= (phone ? 6 : 12) * S;
        }
        var said = new List<(string Text, Color Ink)>();
        if (seed.Problem.Length > 0)
            said.Add((seed.Problem, UiTheme.Bad));
        said.AddRange(seed.Notes.Select(n => (n, UiTheme.Warn)));
        if (said.Count == 0)
            said.Add(("Everything in this seed can be played.", UiTheme.Ok));
        if (seed["notes"] is { Length: > 0 } notes)
            said.Add((notes, UiTheme.Text));
        float saidH = said.Sum(t => p.Wrap(t.Text, w, UiTextSize.Small).Count * small + 4 * S);

        // its settings in two columns, as many as there is room for: those that tell it best, then the others it changes
        if (seed.Options is { } settings)
        {
            var keys = seed.OptionList.Main.Concat(seed.OptionList.Options.Where(o => !o.Kept && !o.Label && !settings.Same(o.Key, seed.OptionList.Default)).Select(o => o.Key)).Distinct()
                .Where(k => settings.Counts(k)).ToList();
            float lh = small + (phone ? 1 : 7) * S;
            int fit = Math.Max(1, (int)((bottom - saidH - 6 * S - y) / lh)) * 2;
            bool cut = keys.Count > fit;
            y += Table(p, keys.Take(cut ? fit - 1 : fit).Select(k => (settings.Option(k).Name, seed.OptionList.Short.GetValueOrDefault(k, settings.Option(k).Name), settings.Show(k)))
                .Concat(cut ? new[] { ("and", "and", $"{keys.Count - fit + 1} more") } : Array.Empty<(string, string, string)>()).ToList(), x, y, w, lh) + (phone ? 2 : 8) * S;
        }
        else
            y += p.Paragraph(seed.Sealed ? "Its settings are hidden: they are found by playing." : "Its settings are not in its file (they are in its spoiler).", x, y, w, UiTheme.Text, UiTextSize.Small) + 8 * S;
        foreach (var (text, ink) in said)
            y += p.Paragraph(text, x, y, w, ink, UiTextSize.Small) + 4 * S;
    }

    /// <summary>Names and values in two columns, the values lined up, each part as wide as it needs (the longest names
    /// give way to their short ones when there is no room for all); returns its height.</summary>
    private static float Table(UiPainter p, IReadOnlyList<(string Name, string Short, string Value)> pairs, float x, float y, float w, float lh)
    {
        int each = (pairs.Count + 1) / 2;
        float S = p.S, inside = 10 * S, between = 16 * S;
        var columns = pairs.Chunk(Math.Max(1, each)).ToArray();
        float Wide(IEnumerable<string> texts) => texts.Max(t => p.Measure(t, UiTextSize.Small).X) + 1;
        var values = columns.Select(c => Math.Min(Wide(c.Select(l => l.Value)), w * 0.3f)).ToArray();
        float left = w - values.Sum() - columns.Length * inside - (columns.Length - 1) * between;
        var said = columns.Select(c => c.Select(l => l.Name).ToArray()).ToArray();
        float[] Names() => said.Select(Wide).ToArray();
        while (Names().Sum() > left)
        {
            // (the longest name still whole that has a shorter one)
            var (c, i) = columns.SelectMany((lines, c) => lines.Select((_, i) => (c, i))).Where(at => said[at.c][at.i] != columns[at.c][at.i].Short)
                .OrderByDescending(at => said[at.c][at.i].Length).FirstOrDefault((-1, 0));
            if (c < 0)
                break;
            said[c][i] = columns[c][i].Short;
        }
        var names = Names();
        float spare = left - names.Sum(), zoom = 1;
        if (spare < 0)
        {
            // (large texts: smaller letters, then cut)
            values = columns.Select(c => Wide(c.Select(l => l.Value))).ToArray();
            float all = names.Sum() + values.Sum(), room = w - columns.Length * inside - (columns.Length - 1) * between, part = room / all;
            zoom = Math.Clamp(part, 0.72f, 1);
            part = Math.Min(part, 1);
            (names, values) = (names.Select(n => n * part).ToArray(), values.Select(v => v * part).ToArray());
        }
        else
            between += Math.Min(spare, 30 * S);
        for (int c = 0; c < columns.Length; c++)
        {
            for (int i = 0; i < columns[c].Length; i++)
            {
                float ty = y + i * lh + (1 - zoom) * lh / 2;
                p.Text(p.Ellipsis(said[c][i], names[c] / zoom, UiTextSize.Small), x, ty, UiTheme.Dim, UiTextSize.Small, zoom);
                p.Text(p.Ellipsis(columns[c][i].Value, values[c] / zoom, UiTextSize.Small), x + names[c] + inside, ty, UiTheme.Text, UiTextSize.Small, zoom);
            }
            x += names[c] + inside + values[c] + between;
        }
        return each * lh;
    }

    // What can be done with it, along the bottom (on two lines if they do not fit); returns their top.
    private float DrawActions(UiPainter p, float x, float bottom, float w, List<(string Label, Look.Kind Kind, Action Act)> actions)
    {
        if (actions.Count == 0)
            return bottom;
        float S = p.S, h = Look.ButtonHeight(p), gap = 8 * S;
        var lines = new List<List<int>> { new() };
        float used = 0;
        for (int i = 0; i < actions.Count; i++)
        {
            float bw = Look.ButtonWidth(p, actions[i].Label);
            if (used + bw > w && lines[^1].Count > 0)
            {
                lines.Add(new());
                used = 0;
            }
            lines[^1].Add(i);
            used += bw + gap;
        }
        float top = bottom - lines.Count * h - (lines.Count - 1) * gap;
        for (int l = 0; l < lines.Count; l++)
        {
            float bx = x;
            foreach (int i in lines[l])
            {
                var (label, kind, act) = actions[i];
                var r = new Rectangle((int)bx, (int)(top + l * (h + gap)), (int)Look.ButtonWidth(p, label), (int)h);
                Look.Button(p, r, label, kind, _stops.Add(r, label, act, Acts) && !p.Touching);
                _clicks.Add((r, act));
                bx = r.Right + gap;
            }
        }
        return top;
    }
}
