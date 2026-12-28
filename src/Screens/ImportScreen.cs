using System.Collections.Concurrent;
using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Seeds and settings made elsewhere: a file chosen or dropped on the window, a seed of alttpr.com by its link or its code
/// (the player is asked first whether the game may go on the Internet for it), the files put in the mod's Seeds folder. On
/// the right, before anything is kept, what the file holds and what it does not. Controller: up / down choose, A imports,
/// Y takes a seed's settings alone, B goes back.
/// </summary>
internal sealed class ImportScreen : ModHdScreen
{
    // A line on the left: a way to bring one in, or a file.
    private sealed record Row(string Group, string Name, string About = "", SeenFile File = null, Action Act = null);

    private readonly RandomizerMod _mod;
    private readonly SeedListUse _use;
    private readonly Action<Seed> _done, _made;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly Row[] _ways;
    private readonly List<SeenFile> _brought = new(), _waiting = new();
    private readonly ConcurrentQueue<List<SeenFile>> _read = new();
    private readonly RowList _rows = new();
    private readonly Stops _stops = new();   // what can be done with the line under the cursor
    private Task _reading;
    private int _at;
    private Question _question;
    private Task<(string Name, byte[] File)> _asked;    // alttpr.com is being asked
    private string _said;
    private Color _ink;

    /// <summary>The one open, null when none is: a file dropped then goes there.</summary>
    public static ImportScreen Shown { get; private set; }

    /// <param name="done">Given the seed imported (the first, of a file with several).</param>
    /// <param name="made">Given the seed made with the settings of a file; null: files of settings are of no use here.</param>
    public ImportScreen(RandomizerMod mod, SeedListUse use, Action<Seed> done, Action<Seed> made, IEnumerable<SeenFile> brought = null)
    {
        (_mod, _use, _done, _made) = (mod, use, done, made);
        _ways = new Row[]
        {
            new("Add one", "Choose a file…", Act: ChooseFile),
            new("Add one", "Paste a link or a seed's code…", Act: FromSite),
        };
        Shown = this;
        ReadFolder();
        if (brought != null)
            Bring(brought.ToList());
    }

    public override bool KeepsSound => _use == SeedListUse.NewGame;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;
    public override void OnClose() => Shown = Shown == this ? null : Shown;

    // ---- the files --------------------------------------------------------------------------------------------------------
    // (one after the other beside the game: a ROM or a patch takes a moment)
    private void ReadFolder()
    {
        _waiting.Clear();
        var files = _mod.Folder.Waiting();
        _reading = files.Count == 0 ? null : Task.Run(() =>
        {
            foreach (string file in files)
                try { _read.Enqueue(SeenFile.Of(Path.GetFileName(file), File.ReadAllBytes(file), RandomizerMod.JapaneseGame, file)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _mod.Warn($"{Path.GetFileName(file)} could not be opened: {ex.Message}"); }
        });
    }

    private bool Useful(SeenFile f) => _made != null || f.Settings == null;

    private List<Row> Rows
    {
        get
        {
            Row Of(string group, SeenFile f) => new(group, f.Name, f.Problem.Length > 0 && f.What == "Unknown" ? "Cannot be read" : f.What, f);
            return _ways.Concat(_brought.Select(f => Of("Added", f))).Concat(_waiting.Where(Useful).Select(f => Of("Waiting in the Seeds folder", f))).ToList();
        }
    }

    private Row Now { get { var rows = Rows; return rows[Math.Clamp(_at, 0, rows.Count - 1)]; } }

    /// <summary>Files chosen, or dropped on the window: shown first, what they hold on the right.</summary>
    public void Bring(List<SeenFile> files)
    {
        _brought.InsertRange(0, files);
        (_at, _said) = (_ways.Length, null);
        _rows.Follow();
    }

    private void ChooseFile() => Game.Ui.Files.Choose("Choose a seed or settings", _made != null ? SeenFile.Kinds : SeedFiles.Kinds, (name, bytes) => Bring(SeenFile.Of(name, bytes, RandomizerMod.JapaneseGame)));

    private bool Known(SeenFile f) => f.Seeds.Count > 0 && f.Seeds.All(s => _mod.Seeds.Any(k => k.Hash == s.Hash));

    // What A does with a file, null when nothing can be done.
    private (string Label, Action Act)? Main(SeenFile f) =>
        f == null || f.Problem.Length > 0 ? null
        : f.Settings != null ? _use == SeedListUse.InGame ? null : ("Use these settings", () => Settings(f.List, f.Settings))
        : Known(f) ? ("Show it", () => Imported(_mod.Seeds.First(k => k.Hash == f.Seeds[0].Hash)))
        : ("Import", () => Import(f));

    private Action Alone(SeenFile f) => f is { Problem.Length: 0, Seeds: [{ Options: { } settings } seed, ..] } && _made != null && _use != SeedListUse.InGame && _mod.Makers.Any(m => m.List == seed.OptionList)
        ? () => Settings(seed.OptionList, settings) : null;

    private void Import(SeenFile f)
    {
        Look.Chosen();
        try
        {
            Imported((f.Path != null ? _mod.Folder.Take(f.Path) : _mod.Folder.Import(f.Name, f.Bytes))[0]);
        }
        catch (IOException ex)
        {
            Look.Refused();
            Say(Sentence(ex.Message), UiTheme.Bad);
        }
    }

    // (the code is the seed's own: a new one)
    private void Settings(OptionList list, OptionSet settings)
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new SettingsScreen(_mod, list, settings, Gen.SeedCode.Random(new Random()), _use == SeedListUse.NewGame, seed =>
        {
            Close();
            _made(seed);
        }));
    }

    // ---- a seed of the site -------------------------------------------------------------------------------------------------
    private void FromSite()
    {
        if (_asked != null)
            return;
        if (_mod.MayAskTheSite)
        {
            AskCode();
            return;
        }
        _question = new Question("Go on the Internet?", "To get a seed, the game asks alttpr.com for it, as your browser does when you open its page. Only the seed's code is sent: "
            + "nothing about you, your saves or your games. The Randomizer asks no site by itself. You can change this in Comfort, under Internet.",
            ("Not now", Look.Kind.Plain, null), ("Allow", Look.Kind.Main, () =>
            {
                _mod.MayAskTheSite = true;
                AskCode();
            }));
    }

    private void AskCode() => Game.Ui.Screens.Open(new NameScreen("Link or code of the seed", "", typed =>
    {
        if (SiteSeeds.CodeIn(typed) is not { } code)
        {
            Say("This is neither a link of alttpr.com nor a seed's code. A code is ten letters and digits: 4yGqw1oqGW.", UiTheme.Bad);
            return;
        }
        if (_mod.Seeds.FirstOrDefault(s => s.Hash == code) is { } known)
        {
            Imported(known);
            return;
        }
        Say("Asking alttpr.com for the seed…", UiTheme.Text);
        _asked = SiteSeeds.Get(code);
    }, 80, "Import"));

    private void Answered()
    {
        var asked = _asked;
        _asked = null;
        try
        {
            var (name, file) = asked.GetAwaiter().GetResult();
            Imported(_mod.Folder.Import(name, file)[0]);
        }
        catch (IOException ex)
        {
            Look.Refused();
            Say(Sentence(ex.Message), UiTheme.Bad);
        }
    }

    private void Imported(Seed seed)
    {
        Look.Chosen();
        Close();
        _done(seed);
    }

    private void Say(string text, Color ink) => (_said, _ink) = (text, ink);

    private static string Sentence(string text) => text.Length == 0 ? "" : char.ToUpperInvariant(text[0]) + text[1..] + (text[^1] is '.' or '!' or '?' or ')' ? "" : ".");

    // ---- input ----------------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        while (_read.TryDequeue(out var seen))
            _waiting.AddRange(seen);
        if (_asked is { IsCompleted: true })
            Answered();
        if (_question is { } asked)
        {
            if (asked.Update(input) && _question == asked)
                _question = null;
            return;
        }
        int count = Rows.Count, by = (input.Down ? 1 : 0) - (input.Up ? 1 : 0);
        bool own = !_stops.Update(input, Age);
        if (own && (input.Right || by > 0 && _at == count - 1) && _stops.Enter(input.Right ? Stops.Right : Stops.Down))
            own = false;
        else if (own && by != 0)
            Go((_at + by + count) % count);
        _at = Math.Clamp(_at, 0, count - 1);
        _rows.Update(input);
        if (own && input.Confirm) Do(Now);
        else if (input.PageUp && Alone(Now.File) is { } alone) alone();
        else if (own && input.Back) Leave();
        else if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Go(int at)
    {
        (_at, _said) = (at, null);
        _stops.Leave();
        _rows.Follow();
        Look.Moved();
    }

    private void Do(Row row)
    {
        if (row.Act != null)
        {
            Look.Chosen();
            row.Act();
        }
        else if (Main(row.File) is { } main)
            main.Act();
        else
            Look.Refused();
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    // ---- the screen -----------------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = (phone ? 8 : 14) * S;
        float y = phone ? Phone.Header(p, "Import", "Randomizer", _clicks, Leave) : Look.Header(p, "Import", "Randomizer");
        float bottom = phone ? Phone.FootTop(p) : Look.KeysTop(p) - 14 * S;
        var list = new Rectangle((int)M, (int)y, (int)(W * 0.45f), (int)(bottom - y));
        var view = new Rectangle((int)(list.Right + gap), (int)y, (int)(M + W - list.Right - gap), (int)(bottom - y));
        _stops.OwnAt(list);
        p.Panel(list);
        p.Panel(view);
        var rows = Rows;
        _at = Math.Clamp(_at, 0, rows.Count - 1);
        var now = rows[_at];
        float pad = 10 * S;
        DrawList(p, new Rectangle((int)(list.X + pad), (int)(list.Y + pad), (int)(list.Width - 2 * pad - 6 * S), (int)(list.Height - 2 * pad)), rows);

        var acts = new List<Press>();
        if (now.Act != null)
            acts.Add(new(now.Name.TrimEnd('…'), Look.Kind.Main, () => Do(now)));
        else if (Main(now.File) is { } main)
        {
            acts.Add(new(main.Label, Look.Kind.Main, main.Act));
            if (Alone(now.File) is { } alone)
                acts.Add(new("Import its settings only", Look.Kind.Plain, alone, "PageUp"));
        }
        DrawFile(p, view, now, acts, phone);
        if (phone)
            Phone.Foot(p, _said ?? "", _ink, _clicks, _stops, acts.ToArray());

        var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Choose") };
        if (acts.Count > 0) keys.Add((new[] { "Confirm" }, acts[0].Label));
        if (acts.Count > 1) keys.Add((new[] { "PageUp" }, acts[1].Label));
        keys.Add((new[] { "Back" }, "Back"));
        Look.Keys(p, _stops.On ? _stops.Keys : keys.ToArray());
        _question?.Draw(p);
    }

    private void DrawList(UiPainter p, Rectangle area, List<Row> rows)
    {
        float S = p.S, normal = p.LineHeight(UiTextSize.Normal), small = p.LineHeight(UiTextSize.Small), badge = Look.BadgeWidth(p);
        _rows.Draw(p, area, rows.Count, i => rows[i].Group, _at, normal + small + 16 * S, (i, r) =>
        {
            var row = rows[i];
            bool on = i == _at;
            Look.Row(p, r, on);
            float x = r.X + 16 * S, ty = r.Y + (r.Height - normal - small) / 2;
            if (row.File == null)
                Look.OneLine(p, row.Name, x, r.Y + (r.Height - normal) / 2, r.Width - 32 * S, UiTheme.Gold);
            else
            {
                if (row.File.List != null)
                    Look.Badge(p, row.File.List, x, r.Y + (r.Height - Look.BadgeHeight(p)) / 2);
                x += badge + 12 * S;
                Look.OneLine(p, row.Name, x, ty, r.Right - 14 * S - x, row.File.Problem.Length > 0 ? UiTheme.Dim : UiTheme.Text);
                string mark = Known(row.File) ? "in the list" : "";
                p.TextRight(mark, r.Right - 14 * S, ty + normal, UiTheme.Ok, UiTextSize.Small);
                p.Text(row.About, x, ty + normal, row.File.Problem.Length > 0 ? UiTheme.Bad : on ? Look.Soft : UiTheme.Dim, UiTextSize.Small);
            }
            if (on && !p.Touching && !_stops.On)
                p.Ringed(r);
            int k = i;
            // (a way to bring one in is taken at once, a file is looked at first)
            _clicks.Add((Rectangle.Intersect(r, area), () => { Go(k); if (row.Act != null) Do(row); }));
        });
    }

    // What the line under the cursor is, and what can be done with it.
    private void DrawFile(UiPainter p, Rectangle view, Row now, List<Press> acts, bool phone)
    {
        float S = p.S, padX = (phone ? 16 : 26) * S, x = view.X + padX, y = view.Y + (phone ? 8 : 18) * S, w = view.Width - 2 * padX, small = p.LineHeight(UiTextSize.Small), bottom = view.Bottom - (phone ? 8 : 20) * S;
        if (!phone)   // (a phone's are at the screen's foot)
        {
            float h = Look.ButtonHeight(p);
            Look.Buttons(p, x, bottom - h, h, w, _clicks, _stops, acts);
            bottom -= (acts.Count > 0 ? h : 0) + 14 * S;
            if (_said != null)
            {
                bottom -= p.Wrap(_said, w, UiTextSize.Small).Count * small;
                p.Paragraph(_said, x, bottom, w, _ink, UiTextSize.Small);
                bottom -= 10 * S;
            }
        }
        var size = phone ? UiTextSize.Large : UiTextSize.Title;
        if (now.File is not { } file)
        {
            y += p.Paragraph(now.Name.TrimEnd('…'), x, y, w, UiTheme.Section, size, 2) + 8 * S;
            var (text, more) = now == _ways[0]
                ? ("alttpr.com's .json, .txt, .sfc and .bps. Archipelago's .aplttp, .zip, spoiler and .sfc, and its beta's .aplttpbeta." + (_made != null ? " For settings, the Customizer's .json or a player's .yaml." : ""),
                   OperatingSystem.IsAndroid() ? "From another app, choose “Open with Triforge”." : "You can also drop the file on the game's window, or put it in " + _mod.Folder.Path + ".")
                : ("A seed of alttpr.com, by its link or the code at the end of its link: ten letters and digits.", _mod.MayAskTheSite ? "The game asks alttpr.com for it." : "The game asks you first whether it may go on the Internet.");
            y += p.Paragraph(text, x, y, w, UiTheme.Text, UiTextSize.Normal) + 12 * S;
            y += p.Paragraph(more, x, y, w, UiTheme.Dim, UiTextSize.Small) + 12 * S;
            if (_reading is { IsCompleted: false })
                p.Text("Reading the Seeds folder…", x, y, UiTheme.Dim, UiTextSize.Small);
            return;
        }
        Look.OneLine(p, Path.GetFileNameWithoutExtension(file.Name), x, y, w, UiTheme.Section, size);
        y += p.LineHeight(size) + 4 * S;
        float ax = x + (file.List != null ? Look.Badge(p, file.List, x, y) + 12 * S : 0);
        Look.OneLine(p, Told(file), ax, y + S, x + w - ax, UiTheme.Dim, UiTextSize.Small);
        y += Look.BadgeHeight(p) + (phone ? 6 : 16) * S;
        if (file.Problem.Length > 0)
        {
            p.Paragraph(Sentence(file.Problem), x, y, w, UiTheme.Bad, UiTextSize.Normal);
            return;
        }

        // what is said under the lines, measured first: they take the room left
        var notes = new List<(string Text, Color Ink)>();
        if (file.Seeds.Count > 0)
        {
            if (file.Seeds[0].Problem.Length > 0) notes.Add((file.Seeds[0].Problem, UiTheme.Bad));
            notes.AddRange(file.Seeds[0].Notes.Select(n => (n, UiTheme.Warn)));
        }
        else if (_use == SeedListUse.InGame)
            notes.Add(("Seeds can only be made when no game is being played.", UiTheme.Dim));
        float under = notes.Sum(n => p.Wrap(n.Text, w, UiTextSize.Small).Count * small + 6 * S);
        var lines = file.Settings != null ? SeenFile.Changes(file.Settings, file.List).Select(c => (c.Name, About: c.Value, There: true)).ToList() : SeenFile.Holds(file.Seeds[0]);
        if (file.Settings != null && lines.Count == 0)
            notes.Insert(0, ("Every setting at its default.", UiTheme.Text));
        float lh = small + (phone ? 4 : 18) * S;
        int fit = Math.Max(1, (int)((bottom - under - y) / lh)), more2 = lines.Count > fit ? lines.Count - fit + 1 : 0;
        if (more2 > 0)
            lines = lines.Take(fit - 1).ToList();
        foreach (var (name, about, there) in lines)
        {
            float ty = y + (lh - small) / 2;
            if (file.Settings == null)
                Tick(p, x, ty, small, there);
            float nx = x + (file.Settings == null ? small + 6 * S : 0), nw = p.Text(name, nx, ty, there ? file.Settings == null ? UiTheme.Ok : UiTheme.Dim : UiTheme.Warn, UiTextSize.Small);
            Look.OneLineRight(p, there ? about : "not in this file", x + w, ty, x + w - nx - nw - 16 * S, there ? UiTheme.Text : UiTheme.Warn, UiTextSize.Small);
            y += lh;
            p.Fill(new Rectangle((int)x, (int)y - 1, (int)w, 1), UiTheme.SectionLine);
        }
        if (more2 > 0)
        {
            p.Text($"and {more2} more", x, y + (lh - small) / 2, UiTheme.Dim, UiTextSize.Small);
            y += lh;
        }
        y += 8 * S;
        foreach (var (text, ink) in notes)
            y += p.Paragraph(text, x, y, w, ink, UiTextSize.Small) + 6 * S;
    }

    private static string Told(SeenFile f)
    {
        if (f.Problem.Length > 0)
            return f.What == "Unknown" ? "Cannot be read" : f.What;
        if (f.Settings != null)
            return f.List == OptionLists.Alttpr ? "Settings of the Customizer" : "Settings of a player" + (f.Settings["name"] is { Length: > 0 } player ? ", " + player : "");
        var seed = f.Seeds[0];
        string from = seed.Origin == SeedOrigin.Triforge || seed.Code != null ? "made with Triforge" : seed.OptionList == OptionLists.Alttpr ? "from alttpr.com" : "from Archipelago";
        return f.Seeds.Count > 1 ? $"{f.Seeds.Count} players: {string.Join(", ", f.Seeds.Select(s => s.Online?.Player ?? s.Name))}"
            : f.What == "Spoiler only" ? $"only the spoiler of a seed {from}" : $"a complete seed {from}";
    }

    // There, or not: a tick or a bar, never the color alone.
    private static void Tick(UiPainter p, float x, float y, float size, bool there)
    {
        float S = p.S;
        if (there)
        {
            p.Line(new Vector2(x + 2 * S, y + size * 0.55f), new Vector2(x + size * 0.38f, y + size * 0.8f), 2.4f * S, UiTheme.Ok);
            p.Line(new Vector2(x + size * 0.38f, y + size * 0.8f), new Vector2(x + size * 0.85f, y + size * 0.22f), 2.4f * S, UiTheme.Ok);
        }
        else
            p.Fill(new Rectangle((int)(x + 2 * S), (int)(y + size * 0.5f), (int)(size * 0.6f), Math.Max(2, (int)(2.4f * S))), UiTheme.Warn);
    }
}
