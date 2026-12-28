using Microsoft.Xna.Framework;
using Randomizer.Looks;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Who is played instead of Link: the player's own files, and once they have allowed it the characters of alttpr.com, each
/// walking beside the list. Controller: up / down move, L / R go from the player's to the site's, A takes the one under the cursor, X
/// adds a file, Y deletes one of the player's once they have said yes, B goes back.
/// </summary>
internal sealed class CharactersScreen : ModHdScreen
{
    private static readonly string[] s_tabs = { "Yours", "alttpr.com" };

    // a line: Link himself, one drawn by the seed, a file of the player's, a character of the site
    private sealed record Line(string Name, string Author, string File = null, SiteCharacter There = null);

    private readonly RandomizerMod _mod;
    private readonly PlayerComfort _comfort;
    private readonly RowList _rows = new();
    private readonly Stops _stops = new();   // a file to add, one to delete, under the list
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly Dictionary<SiteCharacter, Task<byte[]>> _asked = new();
    private readonly Dictionary<SiteCharacter, LinkSprite> _seen = new();
    private readonly Dictionary<SiteCharacter, string> _problems = new();   // why one of the site's cannot be played
    private Task<IReadOnlyList<SiteCharacter>> _list;
    private List<Line> _lines = new();
    private Question _question;
    private int _tab, _at;
    private double _stillSince;
    private string _said;
    private bool _bad;

    public CharactersScreen(RandomizerMod mod)
    {
        (_mod, _comfort) = (mod, mod.Comfort);
        _comfort.Characters.Refresh();
        Fill();
        _at = Math.Max(0, _lines.FindIndex(l => l.File == _comfort.Settings["sprite"]));
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private Characters Mine => _comfort.Characters;
    private Line Now => _at < _lines.Count ? _lines[_at] : null;
    private bool OfTheSite => _tab == 1;

    private void Fill()
    {
        _lines = new List<Line>();
        if (!OfTheSite)
        {
            _lines.Add(new Line("Link", "Nintendo", ComfortOptions.OwnLook));
            _lines.Add(new Line("Random", "One of yours, picked by the seed", Option.Random));
            _lines.AddRange(Mine.Files.Select(f => Mine.Of(f) is { } look ? new Line(look.Name.Length > 0 ? look.Name : Path.GetFileNameWithoutExtension(f), look.Author, f) : new Line(Path.GetFileNameWithoutExtension(f), Mine.ProblemOf(f), f)));
        }
        else if (_list is { IsCompletedSuccessfully: true })
            _lines.AddRange(_list.Result.Select(c => new Line(c.Name, c.Author, There: c)));
        _at = Math.Clamp(_at, 0, Math.Max(0, _lines.Count - 1));
    }

    private void Say(string text, bool bad = false) => (_said, _bad) = (text, bad);

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        Answers();
        if (_question != null)
        {
            if (_question.Update(input))
                _question = null;
            return;
        }
        if (input.PrevTab || input.NextTab || input.Swipe != 0) ToTab(1 - _tab);
        int page = 8;
        if (!_stops.Update(input, Age))
        {
            if (input.Up) Go(_at - 1);
            if (input.Down) Go(_at + 1);
            if (input.Left) Go(Math.Max(0, _at - page));
            if (input.Right) Go(Math.Max(0, Math.Min(_lines.Count - 1, _at + page)));
            if (input.Confirm) Take();
            if (input.Back) { Look.Refused(); Close(); }
        }
        if (input.PageDown) Add();
        if (input.PageUp) Remove();
        _rows.Update(input);
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Go(int line)
    {
        if (line < 0 || line >= _lines.Count)
            _stops.Enter(line < 0 ? Stops.Up : Stops.Down);
        else
            _stops.Leave();
        if (line < 0 || line >= _lines.Count || line == _at)
            return;
        _at = line;
        _stillSince = Age;
        Say(null);
        // (a file that could not be fetched is asked again the next time the cursor rests on its line)
        foreach (var (who, _) in _asked.Where(a => a.Value.IsFaulted).ToArray())
        {
            _asked.Remove(who);
            _seen.Remove(who);
            _problems.Remove(who);
        }
        _rows.Follow();
        Look.Moved();
    }

    private void ToTab(int tab)
    {
        if (tab == 1 && !_comfort.Settings.On("ask_characters"))
        {
            Look.Chosen();
            _question = new Question("Go on the Internet?", "To show the characters of alttpr.com, the game asks it for their list, as your browser does when you open its page, and the site that keeps their files "
                + "for the ones you look at. Nothing about you, your saves or your seeds is sent. You can change this in Comfort, under Internet.",
                ("Not now", Look.Kind.Plain, null), ("Allow", Look.Kind.Main, () =>
                {
                    _comfort.Set("ask_characters", "true");
                    ToTab(1);
                }));
            return;
        }
        (_tab, _at, _stillSince) = (tab, 0, Age);
        _stops.Leave();
        Say(null);
        if (OfTheSite && _list is null or { IsFaulted: true })
            _list = SiteCharacters.All();
        Fill();
        _rows.ShowGroup();
        Look.Moved();
    }

    // what was asked of the site, once it is there
    private void Answers()
    {
        if (OfTheSite && _list is { IsCompleted: true } && _lines.Count == 0 && _said == null)
        {
            if (_list.IsFaulted)
                Say(_list.Exception.InnerException?.Message ?? "alttpr.com did not answer.", true);
            else
                Fill();
        }
        // (one is fetched once the cursor rests on it, not all those it passes over)
        if (OfTheSite && Now?.There is { } there && !_asked.ContainsKey(there) && Age - _stillSince > 0.35)
            _asked[there] = SiteCharacters.File(there);
        foreach (var (who, task) in _asked.Where(a => a.Value.IsCompleted && !_seen.ContainsKey(a.Key)).ToArray())
        {
            string problem = "";
            _seen[who] = task.IsCompletedSuccessfully ? Characters.Look(who.FileName, task.Result, out problem) : null;
            if (_seen[who] != null)
                continue;
            _problems[who] = task.IsCompletedSuccessfully ? $"{who.Name}: {problem}." : task.Exception?.InnerException?.Message ?? "It could not be fetched.";
            if (Now?.There == who)
                Say(_problems[who], true);
        }
    }

    private void Take()
    {
        if (Now is not { } line)
            return;
        if (line.There is { } there)
        {
            if (!_seen.TryGetValue(there, out var look) || look == null)
            {
                Look.Refused();
                Say(_problems.GetValueOrDefault(there) ?? "Its file is on its way.", _problems.ContainsKey(there));
                return;
            }
            if (Kept(there.FileName, _asked[there].Result) is { } kept)
                Wear(kept, line.Name);
            return;
        }
        if (line.File is not (ComfortOptions.OwnLook or Option.Random) && Mine.Of(line.File) == null)
        {
            Look.Refused();
            Say($"{line.Name}: {Mine.ProblemOf(line.File)}.", true);
            return;
        }
        if (line.File == Option.Random && Mine.Files.Count == 0)
        {
            Look.Refused();
            Say("You have no character yet: add a file, or take some from alttpr.com.", true);
            return;
        }
        Wear(line.File, line.Name);
    }

    private void Wear(string file, string name)
    {
        Look.Chosen();
        _comfort.Set("sprite", file);
        Say(file == Option.Random ? "Each seed picks one of yours." : _comfort.Plays ? $"You play {name}." : $"You play {name} in your seeds.");
    }

    private void Add() => Game.Ui.Files.Choose("Choose a character", CharacterFile.Kinds, (name, bytes) =>
    {
        if (Characters.Look(name, bytes, out string problem) is not { } look)
        {
            Look.Refused();
            Say($"{name}: {problem}.", true);
            return;
        }
        if (Kept(name, bytes) is not { } file)
            return;
        _tab = 0;
        Fill();
        _at = Math.Max(0, _lines.FindIndex(l => l.File == file));
        _rows.Follow();
        Wear(file, look.Name.Length > 0 ? look.Name : Path.GetFileNameWithoutExtension(file));
    });

    // A character's file put with the player's own: its name there; null, and why said, when it cannot be written.
    private string Kept(string name, byte[] bytes)
    {
        try { return Mine.Add(name, bytes); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Look.Refused();
            Say($"{name} could not be kept: {ex.Message}", true);
            return null;
        }
    }

    private bool CanRemove => !OfTheSite && Now is { File: not (ComfortOptions.OwnLook or Option.Random) };

    private void Remove()
    {
        if (!CanRemove)
            return;
        var line = Now;
        Look.Chosen();
        _question = new Question("Delete this character?", $"{line.Name} ({line.File}) will be deleted from your characters.", ("Keep it", Look.Kind.Plain, null), ("Delete it", Look.Kind.Bad, () =>
        {
            try { Mine.Remove(line.File); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Say($"{line.File} could not be deleted: {ex.Message}", true);
                return;
            }
            if (_comfort.Settings["sprite"] == line.File)
                _comfort.Set("sprite", ComfortOptions.OwnLook);
            Fill();
            Say($"{line.Name} is deleted.");
        }));
    }

    // ---- drawing ----------------------------------------------------------------------------------------------------
    private LinkSprite Shown => Now is not { } line ? null
        : line.There is { } there ? _seen.GetValueOrDefault(there)
        : line.File == ComfortOptions.OwnLook ? Game.Graphics.Link.Original
        : line.File == Option.Random ? Mine.Files.Count == 0 ? null : Mine.Of(Mine.Files[(int)(Age / 2) % Mine.Files.Count])
        : Mine.Of(line.File);

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        if (Phone.Is(p))
            DrawPhone(p);
        else
            DrawWide(p);
        _question?.Draw(p);
    }

    private (string[], string)[] Keys
    {
        get
        {
            if (_stops.On)
                return _stops.Keys;
            var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Character"), (new[] { "LeftRight" }, "Page") };
            if (Now != null) keys.Add((new[] { "Confirm" }, "Play it"));
            keys.Add((new[] { "PrevTab", "NextTab" }, s_tabs[1 - _tab]));
            keys.Add((new[] { "Back" }, "Back"));
            return keys.ToArray();
        }
    }

    private string Status => OfTheSite && _list is { IsCompleted: false } ? "Asking alttpr.com for its characters…" : OfTheSite && _lines.Count > 0 ? $"{_at + 1} of {_lines.Count}" : OfTheSite ? "" : $"{Mine.Files.Count} of yours";

    private Press[] Files => CanRemove ? new Press[] { new("Add a file", Look.Kind.Plain, Add, "PageDown"), new("Delete", Look.Kind.Plain, Remove, "PageUp") }
        : new Press[] { new("Add a file", Look.Kind.Plain, Add, "PageDown") };

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p), W = p.Width - 2 * M, y = Look.Header(p, "Character", Status), gap = 14 * S, bottom = Look.KeysTop(p) - 14 * S;
        float tabH = Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 14 * S), sideW = W * 0.4f, listW = W - sideW - gap;
        for (int t = 0; t < s_tabs.Length; t++)
        {
            var r = new Rectangle((int)(M + t * (listW + 4 * S) / 2), (int)y, (int)((listW - 4 * S) / 2), (int)tabH);
            p.Fill(r, t == _tab ? UiTheme.CaseOn : UiTheme.Row);
            if (t == _tab)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            p.TextCentered(s_tabs[t], r.Center.X, r.Y + (tabH - p.LineHeight(UiTextSize.Normal)) / 2, t == _tab ? UiTheme.CaseOnText : Look.Soft);
            int k = t;
            _clicks.Add((r, () => { if (k != _tab) ToTab(k); }));
        }
        float barH = Look.BarHeight(p), barY = bottom - barH;
        var rows = new Rectangle((int)M, (int)(y + tabH + 8 * S), (int)listW, (int)(barY - 10 * S - y - tabH - 8 * S));
        _stops.OwnAt(rows);
        Look.Buttons(p, M, barY, barH, listW, _clicks, _stops, Files);
        _rows.Draw(p, rows, _lines.Count, null, _at, Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), (i, r) => DrawRow(p, r, rows, i));
        DrawChosen(p, new Rectangle((int)(M + W - sideW), (int)y, (int)sideW, (int)(bottom - y)), 0.5f);
        Look.Keys(p, Keys);
    }

    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, y = Phone.Header(p, "Character", Status, _clicks, () => { Look.Refused(); Close(); });
        y = OptionRows.PhoneTabs(p, y, s_tabs, _tab, _clicks, t => { if (t != _tab) ToTab(t); });
        float sideW = W * 0.36f;
        var rows = new Rectangle((int)M, (int)y, (int)(W - sideW - 12 * S), (int)(Phone.FootTop(p) - y));
        _rows.Draw(p, rows, _lines.Count, null, _at, 54 * S, (i, r) => DrawRow(p, r, rows, i));
        DrawChosen(p, new Rectangle((int)(M + W - sideW), (int)y, (int)sideW, rows.Height), 0.62f);
        _stops.OwnAt(rows);
        Phone.Foot(p, _said, _bad ? UiTheme.Bad : Look.Soft, _clicks, _stops, Files.Prepend(new Press("Play it", Now != null ? Look.Kind.Main : Look.Kind.Off, Take)).ToArray());
        Look.Keys(p, Keys);
    }

    private void DrawRow(UiPainter p, Rectangle r, Rectangle area, int at)
    {
        float S = p.S;
        var line = _lines[at];
        bool on = at == _at, worn = line.File != null && line.File == _comfort.Settings["sprite"] || line.There != null && line.There.FileName == _comfort.Settings["sprite"];
        Look.Row(p, r, on);
        float ty = r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2, sy = r.Y + (r.Height - p.LineHeight(UiTextSize.Small)) / 2, right = r.Right - 18 * S;
        if (worn)
        {
            p.TextRight("in use", right, sy, UiTheme.Ok, UiTextSize.Small);
            right -= p.Measure("in use", UiTextSize.Small).X + 14 * S;
        }
        float nameX = r.X + 22 * S, w = Look.OneLine(p, line.Name, nameX, ty, (right - nameX) * (line.Author.Length > 0 ? 0.6f : 1), UiTheme.Text);
        Look.OneLineRight(p, line.Author, right, sy, right - nameX - w - 16 * S, UiTheme.Dim, UiTextSize.Small);
        if (on && !p.Touching && !_stops.On)
            p.Ringed(r);
        _clicks.Add((Rectangle.Intersect(r, area), () => { if (at == _at && !p.Touching) Take(); else Go(at); }));
    }

    // The one under the cursor, walking; at its right its three mails and the bunny.
    private void DrawChosen(UiPainter p, Rectangle panel, float part)
    {
        float S = p.S, pad = 18 * S;
        p.Panel(panel);
        var box = new Rectangle((int)(panel.X + pad), (int)(panel.Y + pad), (int)(panel.Width - 2 * pad), (int)(panel.Height * part));
        p.Fill(box, new Color(0x3E, 0x6B, 0x3A));
        p.Frame(box, UiTheme.NoteBar * 0.6f, Look.Line(p));
        var look = Shown;
        if (look != null)
        {
            int main = (int)(box.Width * 0.62f), each = (box.Width - main) / 2;
            CharacterPicture.Draw(p, look, new Rectangle(box.X, box.Y, main, box.Height), Age);
            for (int m = 0; m < 4; m++)
                CharacterPicture.Draw(p, look, new Rectangle(box.X + main + m % 2 * each, box.Y + m / 2 * box.Height / 2, each, box.Height / 2), Age, (MailColor)m);
        }
        float x = box.X, y = box.Bottom + 12 * S, w = box.Width;
        if (Now is { } line)
        {
            Look.OneLine(p, line.Name, x, y, w, UiTheme.Section, UiTextSize.Large);
            y += p.LineHeight(UiTextSize.Large) + 2 * S;
            if (line.Author.Length > 0)
                y += p.Paragraph(line.File == Option.Random ? line.Author : line.There == null && look == null ? $"This file cannot be used: {line.Author}." : "By " + line.Author, x, y, w, Look.Soft, UiTextSize.Small, 2) + 8 * S;
            if (line.There is { Tags.Count: > 0 } there && !Phone.Is(p))
                y += p.Paragraph(string.Join(", ", there.Tags), x, y, w, UiTheme.Dim, UiTextSize.Small, 2) + 8 * S;
        }
        if (Phone.Is(p))
            return;
        string said = _said ?? (OfTheSite && _list is { IsCompleted: false } ? "Asking alttpr.com…" : OfTheSite && Now?.There is { } one && look == null ? _problems.GetValueOrDefault(one) ?? "On its way…" : OfTheSite ? "When you choose one, its file is kept with yours." : "Files of alttpr.com (.zspr, .spr) or of Archipelago (.apsprite), kept with yours.");
        OptionRows.Notes(p, panel, Math.Max(y, panel.Bottom - pad - p.Wrap(said, w - 14 * S, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small) - 8 * S), new[] { said });
    }
}
