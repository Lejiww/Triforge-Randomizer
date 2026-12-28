using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The seed's goal reached: how long the game took, what was found of all there was, when the first sword, the boots, the
/// flute and the mirror came, the bosses each sword beat, the rest of what the randomizers count. It opens by itself after
/// the credits, then from the seed's page. Controller: left / right choose, A does it, B closes.
/// </summary>
internal sealed class FinishedScreen : ModHdScreen
{
    private const int Bosses = 13, TowerPlaces = 22;

    private readonly RandomizerMod _mod;
    private readonly RunCounts _run;
    private readonly SeedRecord _record;
    private readonly Seed _seed;
    private readonly List<string> _began;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly List<(string Label, Look.Kind Kind, Action Act)> _buttons = new();
    private int _at;
    private readonly bool _ending;
    private string _said;

    /// <param name="mod">Its game file's seed.</param>
    /// <param name="ending">Opened after the credits (their music goes on).</param>
    public FinishedScreen(RandomizerMod mod, bool ending = false)
    {
        (_mod, _run, _record, _seed) = (mod, mod.Run, mod.Playing, mod.PlayingSeed);
        _ending = ending;
        _began = Tracking.StartItems.Of(_record.Rules);
        _buttons.Add(("Close", Look.Kind.Main, Leave));
        if (!_record.Sealed)
            _buttons.Add(("Show the spoiler", Look.Kind.Plain, Spoiler));
        if (_seed?.Options != null && _mod.Makers.Any(m => m.List == _seed.OptionList))
            _buttons.Add(("New seed like this", Look.Kind.Plain, Another));
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;
    public override bool KeepsSound => _ending;

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (Age < 0.25)   // (not the press that opened it)
            return;
        if (input.Left && _at > 0) Go(_at - 1);
        if (input.Right && _at < _buttons.Count - 1) Go(_at + 1);
        if (input.Confirm) _buttons[_at].Act();
        else if (input.Back) Leave();
        else if (input.Click)
            _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse)).Click?.Invoke();
    }

    private void Go(int to)
    {
        _at = to;
        Look.Moved();
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    private void Spoiler()
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new SpoilerScreen(Name, _seed != null ? _seed.Spoiler : _record.Items.Select(kv => ("Seed", kv.Key, kv.Value))));
    }

    private void Another()
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new SettingsScreen(_mod, _seed.OptionList, _seed.Options, null, false, made => _said = $"\"{made.Name}\" is made. Start a new game file to play it."));
    }

    // ---- what it tells ----------------------------------------------------------------------------------------------
    private string Name => _seed?.Name is { Length: > 0 } name ? name : _record.Name;

    private static string Time(long frames) => $"{frames / 216000}:{frames / 3600 % 60:00}:{frames / 60 % 60:00}";

    // (never found, or Link's from the start)
    private string When(long frames, string item) => frames > 0 ? Time(frames) : _began.Exists(i => i.Contains(item)) ? "from the start" : "-";

    private (string Name, (ModImage Picture, string Name, string Value)[] Rows)[] Columns()
    {
        (ModImage, string, string) Found(string name, string picture, long at, string item) => (ItemPictures.OnScreens(picture), name, When(at, item));
        (ModImage, string, string) Kills(string name, int sword) => (null, name, $"{_run.Bosses[sword]} / {Bosses}");
        (ModImage, string, string) Count(string name, object value) => (null, name, value.ToString());
        var credits = _record.Credits;
        // (each randomizer's own, as its credits have them)
        (ModImage, string, string)[] own = credits is { Archipelago: false }
            ? [Count("Damage taken", _run.Damage), Count("Magic used", _run.Magic)]
            : [Count("Ganon's Tower big key", $"{_run.TowerItems} / {credits?.TowerItems ?? TowerPlaces}")];
        return
        [
            ("Time found", [Found("First sword", "L1Sword", _run.Sword, "Sword"), Found("Pegasus Boots", "PegasusBoots", _run.Boots, "PegasusBoots"),
                Found("Flute", "OcarinaInactive", _run.Flute, "Ocarina"), Found("Mirror", "MagicMirror", _run.Mirror, "MagicMirror")]),
            ("Boss kills", [Kills("Swordless", 0), Kills("Fighter's Sword", 1), Kills("Master Sword", 2), Kills("Tempered Sword", 3), Kills("Golden Sword", 4)]),
            ("Game stats", [.. own, Count("Bonks", _run.Bonks), Count("Save and quits", _run.SavesAndQuits), Count("Deaths", _run.Deaths),
                Count("Fairy revivals", _run.Revivals), Count("Total menu time", Time(_run.InMenu))]),
        ];
    }

    // ---- drawing ----------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = 12 * S;
        float y = phone ? Phone.Header(p, "Seed finished", Name, _clicks, Leave) : Look.Header(p, "Seed finished", Name);
        float foot = phone ? Phone.FootTop(p) : Look.KeysTop(p) - 14 * S - Look.ButtonHeight(p);

        // the two that count most
        float big = p.LineHeight(UiTextSize.Title) + (phone ? 6 : 26) * S, half = (W - gap) / 2;
        int items = _record.Credits?.Items ?? _mod.Places().All;
        (string Name, string Value)[] tiles = [("Total time", Time(_run.Frames)), ("Collection rate", $"{_run.Items} / {items}")];
        for (int i = 0; i < 2; i++)
        {
            var r = new Rectangle((int)(M + i * (half + gap)), (int)y, (int)half, (int)big);
            p.Fill(r, UiTheme.Row);
            p.Text(tiles[i].Name, r.X + 20 * S, r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2, Look.Soft);
            p.TextRight(tiles[i].Value, r.Right - 20 * S, r.Y + (r.Height - p.LineHeight(UiTextSize.Title)) / 2, UiTheme.Gold, UiTextSize.Title);
        }
        y += big + (phone ? 4 : 14) * S;

        // the columns: their rows as high as the room lets them be
        var columns = Columns();
        float head = Look.SectionHeight(p), wide = (W - 2 * gap) / 3, between = Math.Max(1, MathF.Round((phone ? 2 : 4) * S));
        float row = MathF.Floor(Math.Clamp((foot - 8 * S - y - head) / columns.Max(c => c.Rows.Length) - between, p.LineHeight(UiTextSize.Small), p.LineHeight(UiTextSize.Normal) + 18 * S));
        var size = row >= p.LineHeight(UiTextSize.Normal) + 2 * S ? UiTextSize.Normal : UiTextSize.Small;
        for (int c = 0; c < columns.Length; c++)
        {
            float x = M + c * (wide + gap), at = y + Look.Section(p, columns[c].Name, x, y, wide);
            foreach (var (picture, name, value) in columns[c].Rows)
            {
                var r = new Rectangle((int)x, (int)at, (int)wide, (int)row);
                p.Fill(r, UiTheme.Row);
                float tx = r.X + 14 * S, vw = p.Measure(value, size).X;
                if (picture != null)
                {
                    int icon = 16 * Math.Max(1, (int)(row / 18));
                    p.Image(picture, 0, new Rectangle((int)tx, r.Y + (r.Height - icon) / 2, icon, icon));
                    tx += icon + 10 * S;
                }
                Look.Fit(p, name, tx, r.Y + r.Height / 2f, r.Right - 14 * S - vw - 10 * S - tx, UiTheme.Text, size);
                p.TextRight(value, r.Right - 14 * S, r.Y + (r.Height - p.LineHeight(size)) / 2, value == "-" ? UiTheme.Faint : UiTheme.Text, size);
                at += row + between;
            }
        }

        // what can be done
        if (phone && p.Touching)
        {
            Phone.Foot(p, _said, UiTheme.Gold, _clicks, null, _buttons.Skip(1).Select(b => new Press(b.Label, b.Kind, b.Act)).ToArray());
            return;
        }
        float bx = M, by = phone ? foot + 2 * S : foot, high = phone ? Look.KeysTop(p) - 8 * S - by : Look.ButtonHeight(p);
        for (int i = 0; i < _buttons.Count; i++)
        {
            var (label, kind, act) = _buttons[i];
            var r = new Rectangle((int)bx, (int)by, (int)Look.ButtonWidth(p, label), (int)high);
            Look.Button(p, r, label, kind, i == _at);
            _clicks.Add((r, act));
            bx = r.Right + 8 * S;
        }
        if (_said != null)
            Look.OneLine(p, _said, bx + 12 * S, by + (high - p.LineHeight(UiTextSize.Small)) / 2, p.Width - M - bx - 12 * S, UiTheme.Gold, UiTextSize.Small);
        Look.Keys(p, (["LeftRight"], "Choose"), (["Confirm"], "Select"), (["Back"], "Close"));
    }
}
