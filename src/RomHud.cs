using Triforge.Api;

namespace Randomizer;

/// <summary>
/// What the randomizers' ROMs add to the game's HUD, at their places: the clock, the pieces of the goal, a dungeon's
/// locations and keys, its prize, the bombs, arrows and magic that do not run out. Small pictures of 8 pixels in the HUD's
/// own look, over its digits.
/// </summary>
internal sealed class RomHud
{
    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken;
    private readonly Goals _goals;
    private readonly RunClock _clock;
    private readonly PlayerComfort _comfort;
    private SeedRecord _of;
    private Dictionary<int, List<string>> _places;   // the locations of each dungeon
    private List<string> _all;
    private bool _withPots;

    public RomHud(Func<SeedRecord> seed, Func<string, bool> taken, Goals goals, RunClock clock, PlayerComfort comfort) =>
        (_seed, _taken, _goals, _clock, _comfort) = (seed, taken, goals, clock, comfort);

    private const int Castle = 1;

    // the clock, a dungeon's locations and keys: under the counters, or where the player puts them
    private readonly ModHudPart _counters = Game.Ui.Hud.AddPart("Randomizer.Counters", "Seed's counters", ClockX, Row2, 11 * 8, 8);

    /// <summary>After each frame.</summary>
    public void Frame()
    {
        var rules = _seed()?.Rules;
        bool shown = rules is { AsTheirRoms: true, Counters: not null } && Game.World.Module > GameModule.LoadingFile && Game.Graphics.IsHudShown;
        var hud = Game.Ui.Hud;
        bool bombs = shown && Game.Items.Functions.EndlessBombs, arrows = shown && Game.Items.Functions.EndlessArrows && !rules.RupeeBow;
        bool magic = shown && _endlessMagic();
        hud.HideNumber(HudPart.Bombs, bombs);
        hud.HideNumber(HudPart.Arrows, arrows || shown && rules.RupeeBow);
        hud.ArrowsPicture = !shown || Game.Items[ItemId.Bow].Has && !rules.RupeeBow ? HudArrows.ByBow
            : rules.RupeeBow && Game.Memory.link_num_arrows == 0 ? HudArrows.None
            : Game.Items[ItemId.Bow].Has ? HudArrows.ByBow : _silvers() ? HudArrows.Silver : HudArrows.Wooden;
        hud.MagicColor = magic ? s_magicColors[(Game.Memory.frame_counter >> 2) & 3] : MagicMeterColor.Green;
        bool goal = shown && (Pieces(rules) || rules.Counters.All > 0);
        hud.HideNumber(HudPart.Life, goal);
        _counters.Shown = shown && (_clock.Runs || Game.World.IsIndoors);
        if (!shown)
            return;
        if (bombs)
            Endless(hud.NumberAt(HudPart.Bombs));
        if (arrows)
            Endless(hud.NumberAt(HudPart.Arrows));
        if (goal)
            DrawGoal(rules);
        if (_clock.Runs)
            DrawClock(rules.Clock);
        DrawDungeon(rules.Counters);
    }

    private Func<bool> _endlessMagic = () => false;
    /// <summary>Whether Link's magic does not run out now.</summary>
    public Func<bool> EndlessMagic { set => _endlessMagic = value; }

    private Func<bool> _silvers = () => false;
    /// <summary>Whether Link has the silver arrows, with or without a bow.</summary>
    public Func<bool> HasSilvers { set => _silvers = value; }

    private static readonly MagicMeterColor[] s_magicColors = { MagicMeterColor.Green, MagicMeterColor.Blue, MagicMeterColor.Red, MagicMeterColor.Yellow };

    // ---- the goal, or every location ------------------------------------------------------------------------------
    private bool Pieces(GameRules rules) => rules.Counters.PiecesCounted && (_goals.Pieces > 0 || !(rules.Counters.PiecesOnceFound || Hidden("hide_goal")) || _goals.ToldThePieces);

    // (the player may ask for less than the seed shows, never for more)
    private bool Hidden(string what) => _comfort.Settings["triforcehud"] is var hidden && (hidden == what || hidden == "hide_both");

    private const int GoalX = 21 * 8, Row0 = 2 * 8, Row1 = 3 * 8, Row2 = 4 * 8;

    private void DrawGoal(GameRules rules)
    {
        var counters = rules.Counters;
        if (Pieces(rules))
        {
            Draw(counters.PiecesAreStars ? '*' : '^', GoalX, Row0);
            Number(_goals.Pieces, 3, GoalX + 8, Row0);
            if ((counters.PiecesAskedHidden || Hidden("hide_required")) && !_goals.ToldThePieces || rules.PiecesRequired is 0 or >= 1000)
                return;
            Draw('/', GoalX + 32, Row0);
            Number(rules.PiecesRequired, 3, GoalX + 40, Row0);
            return;
        }
        int digits = counters.All >= 1000 ? 4 : 3, x = GoalX + (digits == 4 ? 0 : 8);
        Read();
        Number(_all.Count(_taken), digits, x, Row0);
        Draw('/', GoalX + 32, Row0);
        Number(counters.All, digits, GoalX + 40, Row0);
    }

    // ---- the clock -------------------------------------------------------------------------------------------------
    private const int ClockX = 9 * 8;

    private void DrawClock(SeedClock clock)
    {
        Draw('@', ClockX, Row2);
        if (_clock.State == ClockState.Over)
        {
            string says = clock.At0 == TimeOut.OneHit ? "OHKO" : "DNF";
            Game.Graphics.DrawHud(says == "OHKO" ? s_oneHit : s_notFinished, 0, ClockX + 8, Row2);
            return;
        }
        long seconds = _clock.Shown / 60;
        Draw(_clock.State == ClockState.Below ? '-' : '+', ClockX + 8, Row2);
        Number((int)(seconds / 3600), 2, ClockX + 16, Row2);
        Draw(':', ClockX + 32, Row2);
        Number((int)(seconds / 60 % 60), 2, ClockX + 40, Row2);
        Draw(':', ClockX + 56, Row2);
        Number((int)(seconds % 60), 2, ClockX + 64, Row2);
    }

    // ---- the dungeon Link is in ------------------------------------------------------------------------------------
    private void DrawDungeon(SeedCounters counters)
    {
        if (!Game.World.IsIndoors || Game.World.CurrentDungeon is not { } here || (int)here.Id is var id && id is < 0 or > 13)
            return;
        int counted = Math.Max(id, Castle);   // (the sewers are the castle's)
        if (counters.Prize && !_seed().Rules.PrizesAnywhere && id is >= 2 and <= 12 and not 4 && (!counters.PrizeOnMap || here.HasMap) && here.Prize is { } prize
            && Game.World.Module != GameModule.GameOver)
            Draw(prize.Kind == PrizeKind.Crystal ? 'C' : 'P', 8, Row1);
        Read();
        var places = _comfort.Of("dungeon_counters") switch { "always" => CountShown.Always, "compass" => CountShown.OnceFound, "never" => CountShown.Never, _ => counters.Places };
        if (!_clock.Runs && (places == CountShown.Always || places == CountShown.OnceFound && here.HasCompass))
        {
            // (the seed's own numbers know nothing of its pots; a dungeon may have more than 99 places with them)
            int taken = _places.GetValueOrDefault(counted)?.Count(_taken) ?? 0, there = _places.GetValueOrDefault(counted)?.Count ?? 0;
            int all = counters.PlacesOf[counted] is > 0 and var said && !_withPots ? said : there, digits = all > 99 ? 3 : 2;
            Number(taken, digits, (12 - digits) * 8, Row2);
            Draw('/', 12 * 8, Row2);
            Number(all, digits, 13 * 8, Row2);
        }
        if (counters.Keys == CountShown.Always || counters.Keys == CountShown.OnceFound && here.HasMap)
        {
            Number(KeysFound(counted) % 10, 1, 17 * 8, Row2);
            Draw('/', 18 * 8, Row2);
            Number(counters.KeysOf[counted] % 10, 1, 19 * 8, Row2);
        }
    }

    private int KeysFound(int dungeon) => _seed().Items.Count(i => _taken(i.Key) && DungeonItems.Of(i.Value) is { Kind: "Key" } key && key.Dungeon == dungeon);

    // The seed's locations, those of each dungeon (its pendant or crystal apart).
    private void Read()
    {
        if (ReferenceEquals(_of, _seed()))
            return;
        _of = _seed();
        _withPots = Tracking.SeedLogic.PotsOf(_of) != Alttpr.Doors.Pots.Off;
        _all = _of.Items.Keys.Where(l => Locations.All.Contains(l) && !Roms.RomLocations.IsOwnPrize(l, _of.Rules)).ToList();
        _places = _all.Where(l => l is not ("Link's Uncle" or "Secret Passage")).Select(l => (Place: l, Of: DungeonItems.Of("Key" + Roms.RomLocations.Dungeon(l))))
            .Where(l => l.Of != null).GroupBy(l => l.Of.Value.Dungeon).ToDictionary(g => g.Key, g => g.Select(l => l.Place).ToList());
    }

    // ---- the pictures ----------------------------------------------------------------------------------------------
    private static void Endless((int X, int Y) at) => Game.Graphics.DrawHud(s_endless, 0, at.X, at.Y);

    private static void Number(int value, int digits, int x, int y)
    {
        for (int i = digits - 1; i >= 0; i--, value /= 10)
            Game.Graphics.DrawHud(Game.Items.DigitIcon(value % 10), 0, x + i * 8, y);
    }

    private static void Draw(char what, int x, int y) => Game.Graphics.DrawHud(s_small[what], 0, x, y);

    // white, gold, their black outline
    private static ModImage Drawn(params string[] rows) => new(rows[0].Length, rows.Length,
        rows.SelectMany(row => row).Select(c => c switch { '#' => 0xfff8f8f8u, 'g' => 0xff00a8e0u, 'o' => 0xff000000u, _ => 0u }).ToArray());

    private static readonly Dictionary<char, ModImage> s_small = new()
    {
        ['@'] = Drawn("..oooo..", ".o#o##o.", "o##o###o", "o##o###o", "o##ooo#o", "o######o", ".o####o.", "..oooo.."),
        ['+'] = Drawn("........", "..ooo...", "..o#o...", "ooo#ooo.", "o#####o.", "ooo#ooo.", "..o#o...", "..ooo..."),
        ['-'] = Drawn("........", "........", "........", "ooooooo.", "o#####o.", "ooooooo.", "........", "........"),
        [':'] = Drawn("........", "..oooo..", "..o##o..", "..oooo..", "..oooo..", "..o##o..", "..oooo..", "........"),
        ['/'] = Drawn(".....ooo", "....oo#o", "....o##o", "...o##o.", "..o##o..", ".o##o...", ".o#oo...", ".ooo...."),
        ['*'] = Drawn("...oo...", "..oggo..", "oooggooo", "oggggggo", ".oggggo.", ".oggggo.", "oggooggo", "ooo..ooo"),
        ['^'] = Drawn("...oo...", "..oggo..", "..oggo..", ".oggggo.", ".oggggo.", "oggggggo", "oggggggo", "oooooooo"),
        ['C'] = Drawn(".ooooo..", "o#####o.", "o##oo##o", "o##o.oo.", "o##o.oo.", "o##oo##o", "o#####o.", ".ooooo.."),
        ['P'] = Drawn("oooooo..", "o#####o.", "o##oo##o", "o##oo##o", "o#####o.", "o##ooo..", "o##o....", "oooo...."),
    };

    private static readonly ModImage s_endless = Drawn(
        "..oooo....oooo..", ".o####o..o####o.", "o##oo##oo##oo##o", "o#o..o####o..o#o", "o#o..o####o..o#o", "o##oo##oo##oo##o", ".o####o..o####o.", "..oooo....oooo..");
    private static readonly ModImage s_oneHit = ItemPictures.Words("OHKO"), s_notFinished = ItemPictures.Words("DNF");
}
