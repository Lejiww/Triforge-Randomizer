using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// How the seed is won: what Ganon asks before he can be hurt, what opens his tower, the pieces of the Triforce, and
/// the ending when the goal is another (the Master Sword's pedestal, Murahdahla).
/// </summary>
internal sealed class Goals
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken;
    private readonly Murahdahla _murahdahla;
    private int _winIn = -1;   // frames before the ending, once Link has put the item down or read Murahdahla

    public Goals(ModContext ctx, Func<SeedRecord> seed, Func<string, bool> taken, Action<string> take)
    {
        (_ctx, _seed, _taken) = (ctx, seed, taken);
        _murahdahla = new Murahdahla(() => Rules?.Win == Victory.Murahdahla, () => Pieces, () => Rules?.PiecesRequired ?? 0, () => _ctx.FileData.Set("ToldPieces", true), () =>
        {
            take("Murahdahla");
            ctx.Log($"file {ctx.FileData.File}: Murahdahla gave the Triforce");
            _winIn = 30;
        });
        // Link dead before the ending came: no ending (the goal is reached again)
        Game.Events.Game.ModuleChanged.Subscribe(e => { if (e.Current == GameModule.GameOver) _winIn = -1; });
        Game.Events.Frame.Ended.Subscribe(_ => { CheckWin(); Untouched(); TriforceDoor(); });
        Game.Events.Sprites.Damaging.Subscribe(Guard);
        Game.Ui.Hud.AddFixed(DrawGanonAsks);
        Game.Ui.Hud.Add("Randomizer.Pieces", "Triforce pieces", DrawPieces);
    }

    private GameRules Rules => _seed()?.Rules;

    /// <summary>Murahdahla has said how many pieces he asks (kept with the game file).</summary>
    public bool ToldThePieces => _ctx.FileData.Get("ToldPieces", false);

    /// <summary>The game is won now.</summary>
    public void Win()
    {
        if (_winIn < 0)
            _winIn = 1;
    }

    /// <summary>The rule of Ganon's Tower for the seed played (the game: all 7 crystals).</summary>
    public void Apply() =>
        Game.Story.SetRule(StoryRule.GanonsTower, Rules == null ? null : () => Crystals >= Rules.TowerCrystals);

    /// <summary>One of Murahdahla's texts (always shown).</summary>
    public bool Says(Message message) => _murahdahla.Says(message);
    public Func<string> MurahdahlasWords { set => _murahdahla.Words = value; }

    // ---- what is done ---------------------------------------------------------------------------------------------
    private static int Crystals => Game.Items.Crystals.Count(c => c.Has);
    private static int Pendants => Game.Items.Pendants.Count(p => p.Has);
    public static bool Agahnim1 => Game.Story.Progress >= StoryProgress.AgahnimBeaten;
    public static bool Agahnim2 => (Game.World.Areas[AreaId.Pyramid].Flags & 0x20) != 0;   // his fall made the pyramid's hole
    private static bool AllPrizes => Pendants == 3 && Crystals == 7;

    /// <summary>The pieces of the Triforce found in this game file.</summary>
    public int Pieces => _ctx.FileData.Get("Pieces", 0);

    private static readonly Dictionary<DungeonId, RoomId> s_bossRooms = new()
    {
        [(DungeonId)2] = (RoomId)0xc8, [(DungeonId)3] = (RoomId)0x33, [(DungeonId)10] = (RoomId)0x07, [(DungeonId)6] = (RoomId)0x5a,
        [(DungeonId)5] = (RoomId)0x06, [(DungeonId)8] = (RoomId)0x29, [(DungeonId)11] = (RoomId)0xac, [(DungeonId)9] = (RoomId)0xde,
        [(DungeonId)7] = (RoomId)0x90, [(DungeonId)12] = (RoomId)0xa4,
    };
    private const int BossBeaten = 0x800;   // in a room's flags

    /// <summary>The bosses beaten in the dungeons that hold a crystal.</summary>
    public static int Bosses => CrystalBosses;
    private static int CrystalBosses => s_bossRooms.Count(d =>
        Game.World.Dungeons[d.Key].Prize?.Kind == PrizeKind.Crystal && (Game.World.Rooms[d.Value].Flags & BossBeaten) != 0);

    /// <summary>The dungeons beaten: a boss's, or one of Agahnim's two towers.</summary>
    public static int Dungeons => DungeonsDone;
    private static int DungeonsDone => s_bossRooms.Values.Concat(s_agahnims).Count(room => (Game.World.Rooms[room].Flags & BossBeaten) != 0);
    private static readonly RoomId[] s_agahnims = { (RoomId)0x20, RoomId.GanonsTower7FAgahnim };

    /// <summary>The seed's locations not taken yet (the pendants and crystals that end a dungeon apart).</summary>
    private int Missing => _seed().Items.Keys.Count(l => s_checks.Contains(l) && !Roms.RomLocations.IsOwnPrize(l, Rules) && !_taken(l));
    private static readonly HashSet<string> s_checks = Locations.All.ToHashSet();

    // ---- Ganon ----------------------------------------------------------------------------------------------------
    /// <summary>He asks something Link has not done.</summary>
    public bool GanonUnhurt => Rules is { } r && !(r.Ganon switch
    {
        GanonNeeds.Nothing => true,
        GanonNeeds.Never => false,
        GanonNeeds.CrystalsAndAgahnim => Crystals >= r.GanonCrystals && Agahnim2,
        GanonNeeds.Dungeons => AllPrizes && Agahnim1 && Agahnim2,
        GanonNeeds.DungeonsWithoutAgahnim => AllPrizes && Agahnim2,
        GanonNeeds.Bosses => CrystalBosses >= r.GanonCrystals,
        GanonNeeds.CrystalsAndBosses => Crystals >= r.GanonCrystals && CrystalBosses >= r.GanonCrystals,
        GanonNeeds.SomeDungeons => DungeonsDone >= r.GanonDungeons,
        GanonNeeds.Pieces => Pieces >= r.PiecesRequired,
        GanonNeeds.Pedestal => _taken("Master Sword Pedestal"),
        GanonNeeds.Items => Missing == 0,
        GanonNeeds.Everything => AllPrizes && Agahnim1 && Agahnim2 && Missing == 0,
        _ => Crystals >= r.GanonCrystals,
    });

    // The randomizers let him be fought until his last phase (the room in the dark), where nothing touches him; the
    // seeds of the mod's own generator keep him unhurt from the start.
    private const int LastPhase = 17;

    private static bool IsGanon(Sprite s) => (int)s.GameType is 0xd6 or 0xd7;
    private bool Guarded(Sprite ganon) => GanonUnhurt && (!Rules.AsTheirRoms || ganon.AiState >= LastPhase);

    private void Guard(DamageArgs a)
    {
        if (a.Sprite is { } s && IsGanon(s) && Guarded(s))
            a.Cancel = true;
    }

    private void Untouched()
    {
        if (Rules is not { AsTheirRoms: true } || !Game.World.IsIndoors || Game.World.Room != 0x00)
            return;
        foreach (var s in Game.Actors.Sprites.Where(IsGanon))
            s.Untouchable = Guarded(s);
    }

    // The door from Ganon's room to the Triforce ends the game: an ordinary door for a Link who could not have beaten him
    // (Archipelago's NoEGtoTriforce, for those who come there otherwise).
    private bool _doorKept;

    private void TriforceDoor()
    {
        bool kept = Rules is { TriforceEarned: true } r && Game.World.Module > GameModule.LoadingFile
            && (GanonUnhurt || !r.Swordless && Game.Memory.link_sword_type < 2 && !(r.Powers is { HammerGanon: true } && Game.Items[ItemId.Hammer].Has));
        if (kept == _doorKept)
            return;
        _doorKept = kept;
        Game.Story.EndingRoom = kept ? null : (RoomId)0;
    }

    private string GanonAsks()
    {
        var r = Rules;
        string crystals = r.GanonCrystalsHidden ? "more crystals" : $"{r.GanonCrystals} crystal{(r.GanonCrystals == 1 ? "" : "s")} (you have {Crystals})";
        string bosses = r.GanonCrystalsHidden ? "more bosses of the crystals' dungeons beaten"
            : $"{r.GanonCrystals} boss{(r.GanonCrystals == 1 ? "" : "es")} of the crystals' dungeons beaten ({CrystalBosses} done)";
        string dungeons = $"pendants {Pendants}/3, crystals {Crystals}/7";
        string agahnims = $"Agahnim {(Agahnim1 ? 1 : 0) + (Agahnim2 ? 1 : 0)}/2";
        string tower = Agahnim2 ? "" : ", and Agahnim beaten in Ganon's Tower";
        return "Ganon cannot be hurt" + r.Ganon switch
        {
            GanonNeeds.Never when r.Win == Victory.Pedestal => ": the goal is the Master Sword's pedestal.",
            GanonNeeds.Never when r.Win == Victory.Murahdahla => ": the goal is Murahdahla's, with the pieces of the Triforce.",
            GanonNeeds.Never => " in this seed.",
            GanonNeeds.Pieces => $": he needs {r.PiecesRequired} pieces of the Triforce (you have {Pieces}).",
            GanonNeeds.Pedestal => " before the Master Sword's pedestal is pulled.",
            GanonNeeds.CrystalsAndAgahnim when Crystals >= r.GanonCrystals => " before Agahnim is beaten in Ganon's Tower.",
            GanonNeeds.CrystalsAndAgahnim => $": he needs {crystals}{tower}.",
            GanonNeeds.Dungeons => $" before every dungeon: {dungeons}, {agahnims}.",
            GanonNeeds.DungeonsWithoutAgahnim => $" before every dungeon: {dungeons}{tower}.",
            GanonNeeds.SomeDungeons => $": he needs {r.GanonDungeons} dungeon{(r.GanonDungeons == 1 ? "" : "s")} beaten ({DungeonsDone} done).",
            GanonNeeds.Bosses => $": he needs {bosses}.",
            GanonNeeds.CrystalsAndBosses => $": he needs {crystals}, {bosses}.",
            GanonNeeds.Items => $" before every item is found: locations left {Missing}.",
            GanonNeeds.Everything => $" before everything is done: {dungeons}, {agahnims}, locations left {Missing}.",
            _ => $": he needs {crystals}.",
        };
    }

    // In Ganon's room, while he cannot be hurt: what he asks, in HD over the game.
    private void DrawGanonAsks(UiPainter p)
    {
        if (!GanonUnhurt || !Game.World.IsPlaying || !Game.World.IsIndoors || Game.World.Room != 0x00)
            return;
        string text = GanonAsks();
        var at = p.GamePoint(128, 200);
        var m = p.Measure(text, UiTextSize.Normal);
        var box = new Rectangle((int)(at.X - m.X / 2 - 14 * p.S), (int)at.Y, (int)(m.X + 28 * p.S), (int)(m.Y + 12 * p.S));
        p.Fill(box, new Color(0, 0, 0) * 0.7f);
        p.Frame(box, UiTheme.Warn, 1);
        p.TextCentered(text, at.X, at.Y + 6 * p.S, UiTheme.Warn);
    }

    // ---- the pieces, the pedestal's Triforce ------------------------------------------------------------------------
    /// <summary>An item of the seed given to Link: a piece counted, the pedestal's Triforce ends the game.</summary>
    public void Got(string item)
    {
        if (item == "Triforce" && (Rules.Win == Victory.Pedestal || Rules.AsTheirRoms))
            _winIn = 150;
        if (item is "TriforcePiece" or "PowerStar" && Rules.HasPieces)
        {
            int n = Pieces + 1;
            _ctx.FileData.Set("Pieces", n);
            if (Rules.PiecesWinAtOnce && n >= Rules.PiecesRequired)
                _winIn = 150;
            _ctx.Log($"file {_ctx.FileData.File}: Triforce piece {n} of {Rules.PiecesRequired}");   // (Murahdahla gives the Triforce, or Ganon can be hurt)
        }
    }

    private void CheckWin()
    {
        if (_winIn < 0 || !Game.World.IsPlaying || --_winIn != 0)
            return;
        _ctx.Log($"file {_ctx.FileData.File}: the goal reached ({Rules?.Win}), the ending");
        _ctx.FileData.Set("Beaten", true);
        _ctx.FileData.Save();
        _winIn = -1;
        Game.Story.EndGame();
    }

    // The pieces found and asked, in HD at the bottom left while Link plays (the mod's first seeds; the others': RomHud).
    private void DrawPieces(UiPainter p)
    {
        if (Rules is not { HasPieces: true, Counters: null } r || !Game.World.IsPlaying)
            return;
        int need = r.PiecesRequired;
        string text = $"Triforce pieces {Pieces} / {need}" + (Pieces < need ? "" : r.Ganon == GanonNeeds.Pieces ? ": Ganon can be hurt" : ": to Murahdahla, at the castle");
        var at = p.GamePoint(6, 212);
        var m = p.Measure(text, UiTextSize.Small);
        p.Fill(new Rectangle((int)at.X, (int)at.Y, (int)(m.X + 16 * p.S), (int)(m.Y + 6 * p.S)), new Color(0, 0, 0) * 0.6f);
        p.Text(text, at.X + 8 * p.S, at.Y + 3 * p.S, UiTheme.Gold, UiTextSize.Small);
    }
}
