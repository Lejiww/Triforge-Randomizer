using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Joining an online game begins with the player's own world: the seeds of Archipelago already here, those a game file plays
/// first, then the newest, or the file the maker of the game gave. Then comes the connection (<see cref="OnlineScreen"/>). Controller: up / down choose, A
/// goes on, B goes back.
/// </summary>
internal sealed class WorldsScreen : ModHdScreen
{
    private readonly RandomizerMod _mod;
    private readonly bool _newGame;
    private readonly Action<Seed> _joined;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly RowList _rows = new();
    private int _at;

    /// <param name="joined">Given the seed once its game is joined.</param>
    public WorldsScreen(RandomizerMod mod, bool newGame, Action<Seed> joined) => (_mod, _newGame, _joined) = (mod, newGame, joined);

    public override bool KeepsSound => _newGame;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private List<Seed> Worlds => _mod.SortedSeeds().Where(s => s.Online != null && s.Problem.Length == 0).ToList();

    public override void Update(UiInput input)
    {
        var worlds = Worlds;
        int before = _at;
        if (input.Up) _at--;
        if (input.Down) _at++;
        _at = Math.Clamp(_at, 0, worlds.Count);
        if (_at != before)
        {
            _rows.Follow();
            Look.Moved();
        }
        _rows.Update(input);
        if (input.Confirm) Choose(_at);
        if (input.Back) Leave();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    // (the last row: a file to import, whose world is then joined)
    private void Choose(int at)
    {
        (_at, _said) = (at, null);
        Look.Chosen();
        var worlds = Worlds;
        if (at < worlds.Count)
            Join(worlds[at]);
        else
            Game.Ui.Screens.Open(new ImportScreen(_mod, _newGame ? SeedListUse.NewGame : SeedListUse.Options, seed =>
            {
                _at = Math.Max(0, Worlds.IndexOf(seed));
                if (seed.Online != null && seed.Problem.Length == 0)
                    Join(seed);
                else
                    _said = seed.Problem.Length > 0 ? seed.Problem : $"\"{seed.Name}\" is in the list of seeds, but it is not a world of an online Archipelago game.";
            }, null));
    }

    private string _said;

    private void Join(Seed seed) => Game.Ui.Screens.Open(new OnlineScreen(_mod, seed.Hash, seed.Online, seed.Multiworld, _newGame, () =>
    {
        Close();
        _joined(seed);
    }));

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, normal = p.LineHeight(UiTextSize.Normal), small = p.LineHeight(UiTextSize.Small);
        float y = phone ? Phone.Header(p, "Join an online game", "Archipelago", _clicks, Leave) : Look.Header(p, "Join an online game", "Archipelago");
        y += p.Paragraph("In an online game each player has their own world, in a file given by whoever made the game (.zip, .aplttp or .aplttpbeta). Which one is yours?", M, y, W, Look.Soft) + 14 * S;
        if (_said != null)
            y += p.Paragraph(_said, M, y, W, UiTheme.Bad, UiTextSize.Small) + 10 * S;
        var worlds = Worlds;
        float bottom = phone ? p.Height - (p.Touching ? 12 : 40) * S : Look.KeysTop(p) - 16 * S, rowH = Math.Max(phone ? Phone.Finger * S : 0, normal + small + 18 * S);
        var area = new Rectangle((int)M, (int)y, (int)(W - 8 * S), (int)(bottom - y));
        _rows.Draw(p, area, worlds.Count + 1, null, _at, rowH, (i, r) =>
        {
            bool on = i == _at && !p.Touching;
            Look.Row(p, r, on);
            float ty = r.Y + (r.Height - normal - small) / 2, x = r.X + 18 * S, w = r.Width - 36 * S;
            var (name, about) = i == worlds.Count ? ("My world's file", "Import it, then join its game.") : (worlds[i].Name, About(worlds[i]));
            string mark = i < worlds.Count && _mod.Online.IsJoined(worlds[i].Hash) ? "joined" : "";
            p.TextRight(mark, r.Right - 18 * S, ty, UiTheme.Ok, UiTextSize.Small);
            Look.OneLine(p, name, x, ty, w - 90 * S, on ? UiTheme.Gold : UiTheme.Text);
            Look.OneLine(p, about, x, ty + normal, w, Look.Soft, UiTextSize.Small);
            if (on)
                p.Ringed(r);
            int k = i;
            _clicks.Add((Rectangle.Intersect(r, area), () => Choose(k)));
        });
        Look.Keys(p, (new[] { "UpDown" }, "Choose"), (new[] { "Confirm" }, "Select"), (new[] { "Back" }, "Back"));
    }

    private static string About(Seed seed) => seed.Online.Player + (seed.Multiworld is { Players: > 1 } worlds ? $" · {worlds.Players} players" : " · alone");
}
