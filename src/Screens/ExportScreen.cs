using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// What goes out of the mod: a seed for another player of Triforge, its settings as their randomizer's own file, its
/// spoiler as text; to a file where the player wants it, or to the clipboard. Never a game. Controller: up / down choose
/// what, A keeps it as a file, Y copies it, B goes back.
/// </summary>
internal sealed class ExportScreen : ModHdScreen
{
    private sealed record Thing(string Name, string About, SeedExport.Paper Paper, (string Name, string Text)[] Facts, string Note = null);

    private readonly string _name;
    private readonly OptionList _list;
    private readonly bool _keepsSound;
    private readonly Thing[] _things;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly Stops _stops = new();   // what can be done with it
    private int _at;
    private string _said;

    /// <param name="spoiler">The spoiler may go out (not while the seed is being played, before Ganon).</param>
    /// <param name="comfort">What the player likes: a file for Archipelago has a place for it.</param>
    public ExportScreen(Seed seed, bool spoiler, bool keepsSound, OptionSet comfort)
    {
        (_name, _list, _keepsSound) = (seed.Name, seed.OptionList, keepsSound);
        _things = new[]
        {
            new Thing("The seed", "For another Triforge player: the same places, the same items", SeedExport.OfSeed(seed), new[]
            {
                ("Opens with", "Triforge, on any device"),
                ("Holds", seed.Online != null && seed.Multiworld is { Players: > 1 } ? "this player's world of the online game" : "the items, the doors, the settings and the seed code"),
                ("Does not hold", "the game itself: the other player uses their own copy"),
            }, seed.Sealed ? "A race seed goes out sealed: it can be played, its contents stay hidden." : null),
            Settings(seed.Options != null && seed.OptionList == OptionLists.Archipelago ? SeedExport.OfSettings(seed.OptionList, ComfortOptions.Into(seed.Options, comfort), seed.Name) : SeedExport.OfSettings(seed),
                seed.OptionList, seed.Options, "Its settings"),
            new Thing("The spoiler", "Where everything is, as text",
                spoiler ? SeedExport.OfSpoiler(seed) : new SeedExport.Paper("", null, "This game is not finished yet. To save its spoiler, show it first in the list of seeds."), new[]
            {
                ("Opens with", "any text reader, and Triforge"),
                ("Holds", "where every item is"),
            }),
        };
    }

    /// <summary>Settings alone, not of a seed.</summary>
    public ExportScreen(OptionList list, OptionSet settings, bool keepsSound, OptionSet comfort)
    {
        string name = settings.Option("name") != null && settings["name"] is { Length: > 0 } own && own != Option.Random ? own : list.Name;
        (_name, _list, _keepsSound) = ("Settings", list, keepsSound);
        _things = new[] { Settings(SeedExport.OfSettings(list, list == OptionLists.Archipelago ? ComfortOptions.Into(settings, comfort) : settings, name), list, settings, "These settings") };
    }

    private static Thing Settings(SeedExport.Paper paper, OptionList list, OptionSet settings, string name)
    {
        bool site = list == OptionLists.Alttpr;
        var left = settings == null || paper.Text == null ? new() : site ? AlttprFile.Left(settings) : ArchipelagoFile.Left(settings);
        return new(name, "To make other seeds with them", paper, new[]
        {
            ("Opens with", site ? "the Customizer of alttpr.com, and Triforge" : "Archipelago, and Triforge"),
            ("Holds", site ? "every setting of the Customizer's page" : "every setting, as a player's YAML file, and your comfort: hearts, menu, colors"),
        }, left.Count == 0 ? null
            : site ? $"That page has no place for {string.Join(", ", left)}: Triforge alone reads {(left.Count == 1 ? "it" : "them")} back."
            : $"Not in the file: {string.Join(", ", left)}. Whoever makes the game chooses {(left.Count == 1 ? "it" : "them")}.");
    }

    public override bool KeepsSound => _keepsSound;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    // ---- what is done -------------------------------------------------------------------------------------------------------
    private Thing Now => _things[_at];

    private void Keep()
    {
        if (Now.Paper.Text == null)
        {
            Look.Refused();
            return;
        }
        Look.Chosen();
        Game.Ui.Files.Keep(Now.Paper.Name, Now.Paper.Bytes, name => _said = $"Saved: {name}");
    }

    private void Copy()
    {
        if (Now.Paper.Text == null)
        {
            Look.Refused();
            return;
        }
        Look.Chosen();
        Game.Ui.ClipboardText = Now.Paper.Text;
        _said = "Copied. You can paste it into another program.";
    }

    public override void Update(UiInput input)
    {
        int by = (input.Down ? 1 : 0) - (input.Up ? 1 : 0);
        bool own = !_stops.Update(input, Age);
        if (own && (input.Right || by > 0 && _at == _things.Length - 1) && _stops.Enter(input.Right ? Stops.Right : Stops.Down))
            own = false;
        else if (own && by != 0 && _things.Length > 1)
            Go((_at + by + _things.Length) % _things.Length);
        if (own && input.Confirm) Keep();
        else if (input.PageUp) Copy();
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
        Look.Moved();
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    // ---- the screen ---------------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = (phone ? 8 : 14) * S;
        float y = phone ? Phone.Header(p, "Export", _name, _clicks, Leave) : Look.Header(p, "Export", _name);
        float bottom = phone ? Phone.FootTop(p) : Look.KeysTop(p) - 14 * S;
        var list = new Rectangle((int)M, (int)y, (int)(W * 0.45f), (int)(bottom - y));
        var view = new Rectangle((int)(list.Right + gap), (int)y, (int)(M + W - list.Right - gap), (int)(bottom - y));
        _stops.OwnAt(list);
        p.Panel(list);
        p.Panel(view);

        float pad = 12 * S, x = list.X + pad, w = list.Width - 2 * pad, normal = p.LineHeight(UiTextSize.Normal), small = p.LineHeight(UiTextSize.Small), ly = list.Y + pad;
        if (!phone)
            ly += Look.Section(p, "What", x, ly, w);
        for (int i = 0; i < _things.Length; i++)
        {
            int lines = Math.Min(2, p.Wrap(_things[i].About, w - 34 * S, UiTextSize.Small, 2).Count), k = i;
            var r = new Rectangle((int)x, (int)ly, (int)w, (int)(normal + lines * small + (phone ? 14 : 20) * S));
            bool on = i == _at;
            Look.Row(p, r, on);
            float ty = r.Y + (r.Height - normal - lines * small) / 2;
            p.Text(_things[i].Name, x + 18 * S, ty, _things[i].Paper.Text == null ? UiTheme.Dim : UiTheme.Text);
            p.Paragraph(_things[i].About, x + 18 * S, ty + normal, w - 34 * S, on ? Look.Soft : UiTheme.Dim, UiTextSize.Small, 2);
            if (on && !p.Touching && !_stops.On)
                p.Ringed(r);
            _clicks.Add((r, () => Go(k)));
            ly = r.Bottom + 4 * S;
        }

        var acts = Now.Paper.Text == null ? Array.Empty<Press>() : new Press[] { new("Save as a file…", Look.Kind.Main, Keep), new("Copy", Look.Kind.Plain, Copy, "PageUp") };
        DrawThing(p, view, acts, phone);
        if (phone)
            Phone.Foot(p, _said ?? "", UiTheme.Ok, _clicks, _stops, acts);
        var keys = new List<(string[], string)>();
        if (_things.Length > 1) keys.Add((new[] { "UpDown" }, "Choose"));
        if (acts.Length > 0) keys.AddRange(new (string[], string)[] { (new[] { "Confirm" }, "Save as a file"), (new[] { "PageUp" }, "Copy") });
        keys.Add((new[] { "Back" }, "Back"));
        Look.Keys(p, _stops.On ? _stops.Keys : keys.ToArray());
    }

    private void DrawThing(UiPainter p, Rectangle view, Press[] acts, bool phone)
    {
        float S = p.S, padX = (phone ? 16 : 26) * S, x = view.X + padX, y = view.Y + (phone ? 8 : 18) * S, w = view.Width - 2 * padX, small = p.LineHeight(UiTextSize.Small);
        if (!phone)   // (a phone's are at the screen's foot)
        {
            float h = Look.ButtonHeight(p), by = view.Bottom - 20 * S - h;
            Look.Buttons(p, x, by, h, w, _clicks, _stops, acts);
            if (_said != null)
                p.Paragraph(_said, x, by - 12 * S - p.Wrap(_said, w, UiTextSize.Small).Count * small, w, UiTheme.Ok, UiTextSize.Small);
        }
        var size = phone ? UiTextSize.Large : UiTextSize.Title;
        Look.OneLine(p, Now.Name, x, y, w, UiTheme.Section, size);
        y += p.LineHeight(size) + 4 * S;
        float ax = x + (_list != null ? Look.Badge(p, _list, x, y) + 12 * S : 0);
        Look.OneLine(p, Now.Paper.Name, ax, y + S, x + w - ax, UiTheme.Dim, UiTextSize.Small);
        y += Look.BadgeHeight(p) + (phone ? 8 : 20) * S;
        if (Now.Paper.Text == null)
        {
            p.Paragraph(Now.Paper.Why, x, y, w, UiTheme.Warn, UiTextSize.Normal);
            return;
        }
        float names = Now.Facts.Max(f => p.Measure(f.Name, UiTextSize.Small).X) + 16 * S;
        foreach (var (name, text) in Now.Facts)
        {
            p.Text(name, x, y, UiTheme.Dim, UiTextSize.Small);
            y += p.Paragraph(text, x + names, y, w - names, UiTheme.Text, UiTextSize.Small) + (phone ? 4 : 14) * S;
        }
        if (Now.Note == null)
            return;
        float nh = p.Wrap(Now.Note, w - 16 * S, UiTextSize.Small).Count * small;
        p.Fill(new Rectangle((int)x, (int)(y + 4 * S), Math.Max(2, (int)(3 * S)), (int)nh), UiTheme.NoteBar);
        p.Paragraph(Now.Note, x + 16 * S, y + 4 * S, w - 16 * S, Look.Soft, UiTextSize.Small);
    }
}
