using Microsoft.Xna.Framework;
using Randomizer.Makers;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// A new seed: with whose rules it is made, a card for each randomizer, and under them the other ways to get one. The
/// cursor starts on the randomizer used last.
/// </summary>
internal sealed class ChoiceScreen : ModHdScreen
{
    private sealed record Card(OptionList List, string Lead, int[] Items, string[] Points);

    // (the items' places in the seed codes' list)
    private static readonly Card[] kCards =
    {
        new(OptionLists.Alttpr, "The randomizer of alttpr.com: the same settings, presets and rules.", new[] { 28, 0, 2, 11 },
            new[] { "Presets, from Beginner to Nightmare", "Seeds for races", "Glitches, for those who know them" }),
        new(OptionLists.Archipelago, "Archipelago's A Link to the Past: more settings, alone or with others.", new[] { 12, 25, 14, 23 },
            new[] { "Shuffled shops, keys hidden in pots", "Timers, bees and traps", "Any setting can be left to chance" }),
    };

    private readonly RandomizerMod _mod;
    private readonly bool _playsIt;
    private readonly Action<Seed> _made, _imported, _joined;
    private readonly Card[] _cards;
    private readonly (string Label, Action Act)[] _others;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly SeedMaking _making;
    private int _at;            // the cards, then the others
    private int _card;          // the card last under the cursor

    public ChoiceScreen(RandomizerMod mod, IEnumerable<SeedMaker> makers, bool playsIt, Action<Seed> made, Action<Seed> imported, Action<Seed> joined)
    {
        (_mod, _playsIt, _made, _imported, _joined) = (mod, playsIt, made, imported, joined);
        _cards = makers.Select(m => Array.Find(kCards, c => c.List == m.List)).Where(c => c != null).ToArray();
        _making = new SeedMaking(mod);
        _others = new (string, Action)[] { ("Seed of the day", Daily), ("Import a seed", Import), ("Enter a code", EnterCode), ("Join an online game", Join) };
        _at = _card = Math.Max(0, Array.FindIndex(_cards, c => c.List.Id == mod.LastRandomizer));
    }

    public override bool KeepsSound => _playsIt;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    public override void Update(UiInput input)
    {
        if (_making.Update(input))
            return;
        int before = _at, cards = _cards.Length;
        if (input.Left) _at = _at == cards ? _at : Math.Max(0, _at - 1);
        if (input.Right) _at = _at == cards - 1 ? _at : Math.Min(cards + _others.Length - 1, _at + 1);
        if (input.Down && _at < cards) _at = cards + Math.Min(_others.Length - 1, _at * _others.Length / cards);
        if (input.Up && _at >= cards) _at = _card;
        if (_at < cards) _card = _at;
        if (_at != before) Look.Moved();
        if (input.Confirm) Select(_at);
        if (input.Back) Leave();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    private void Select(int at)
    {
        _at = at;
        Look.Chosen();
        if (at < _cards.Length)
            Settings(_cards[at].List, null, null);
        else
            _others[at - _cards.Length].Act();
    }

    private void Settings(OptionList list, OptionSet settings, int[] code) =>
        Game.Ui.Screens.Open(new SettingsScreen(_mod, list, settings, code, _playsIt, seed =>
        {
            Close();
            _made(seed);
        }));

    private void Daily() => _making.Start(() => DailySeed.Make(DailySeed.Today), seed =>
    {
        Close();
        _made(seed);
    });

    private void Import() => Game.Ui.Screens.Open(new ImportScreen(_mod, _playsIt ? SeedListUse.NewGame : SeedListUse.Options, seed =>
    {
        Close();
        _imported(seed);
    }, seed =>
    {
        Close();
        _made(seed);
    }));

    private void Join() => Game.Ui.Screens.Open(new WorldsScreen(_mod, _playsIt, seed =>
    {
        Close();
        _joined(seed);
    }));

    private void EnterCode() => Game.Ui.Screens.Open(new CodeScreen(null, Settings));

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = (phone ? 12 : 20) * S;
        float y = phone ? Phone.Header(p, "New seed", "Randomizer", _clicks, Leave) : Look.Header(p, "New seed", "Randomizer");
        float otherH = phone ? Phone.Finger * S : Math.Max(56 * S, p.LineHeight(UiTextSize.Normal) + 24 * S);
        float foot = phone ? p.Height - (p.Touching ? 14 * S : 44 * S) : Look.KeysTop(p) - 22 * S;
        float cardH = Math.Min(foot - otherH - gap - y, 440 * S), cardW = (W - gap * (_cards.Length - 1)) / _cards.Length;
        for (int i = 0; i < _cards.Length; i++)
        {
            var r = new Rectangle((int)(M + i * (cardW + gap)), (int)y, (int)cardW, (int)cardH);
            DrawCard(p, r, _cards[i], i == _at && !p.Touching, phone);
            int k = i;
            _clicks.Add((r, () => Select(k)));
        }
        y += cardH + gap;
        float each = (W - gap * (_others.Length - 1)) / _others.Length;
        for (int i = 0; i < _others.Length; i++)
        {
            var r = new Rectangle((int)(M + i * (each + gap)), (int)y, (int)each, (int)otherH);
            Look.Button(p, r, _others[i].Label, Look.Kind.Plain, _at == _cards.Length + i && !p.Touching);
            int k = _cards.Length + i;
            _clicks.Add((r, () => Select(k)));
        }
        string said = _making.Error ?? (_at == _cards.Length && !p.Touching ? $"Drawn from the date, as alttpr.com draws its own: the same for everyone on {DailySeed.Today.ToString("MMMM d", System.Globalization.CultureInfo.InvariantCulture)}." : "");
        if (said.Length > 0 && y + otherH + 6 * S + p.LineHeight(UiTextSize.Small) <= Look.KeysTop(p))
            Look.OneLine(p, said, M, y + otherH + 6 * S, W, _making.Error != null ? UiTheme.Bad : Look.Soft, UiTextSize.Small);
        Look.Keys(p, (new[] { "Cross" }, "Choose"), (new[] { "Confirm" }, "Select"), (new[] { "Back" }, "Back"));
        _making.Draw(p, Age);
    }

    private static void DrawCard(UiPainter p, Rectangle r, Card card, bool on, bool phone)
    {
        float S = p.S, pad = (phone ? 22 : 34) * S, x = r.X + pad, y = r.Y + (phone ? 12 : 24) * S, w = r.Width - 2 * pad, lh = p.LineHeight(UiTextSize.Small);
        p.Fill(r, on ? UiTheme.RowSel : UiTheme.Row);
        // (the name a little bigger than any title)
        float nameW = p.Measure(card.List.Name, UiTextSize.Title).X * 1.3f;
        y += p.TextCentered(card.List.Name, x + nameW / 2, y, on ? UiTheme.Gold : UiTheme.Text, UiTextSize.Title, 1.3f) + 4 * S;
        y += p.Paragraph(card.Lead, x, y, w, Look.Soft, UiTextSize.Normal, 3) + (phone ? 8 : 16) * S;
        float points = card.Points.Length * (lh + 8 * S), left = r.Bottom - (phone ? 10 : 22) * S - points - y;
        float side = 16 * Math.Max(1, MathF.Floor(Math.Min(64 * S, left - 24 * S) / 16)), art = side + (phone ? 16 : 36) * S;
        if (left > 30 * S)
        {
            var band = new Rectangle((int)x, (int)y, (int)w, (int)Math.Min(art, left));
            p.Fill(band, UiTheme.Value);
            float between = 26 * S, all = card.Items.Length * side + (card.Items.Length - 1) * between, ix = band.Center.X - all / 2;
            foreach (int item in card.Items)
            {
                p.Image(CodeIcons.Of(item), 0, new Rectangle((int)ix, (int)(band.Y + (band.Height - side) / 2), (int)side, (int)side));
                ix += side + between;
            }
            y = band.Bottom + (phone ? 8 : 16) * S;
        }
        foreach (var point in card.Points)
        {
            int dot = (int)(8 * S);
            p.Fill(new Rectangle((int)x, (int)(y + (lh - dot) / 2), dot, dot), UiTheme.NoteBar);
            Look.OneLine(p, point, x + 22 * S, y, w - 22 * S, Look.Soft, UiTextSize.Small);
            y += lh + 8 * S;
        }
        if (on)
            p.Ringed(r);
    }
}
