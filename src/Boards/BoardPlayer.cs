using System.Diagnostics;
using Microsoft.Xna.Framework;
using Randomizer.Board;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer.Boards;

/// <summary>Shows the trackers as the game runs: round its picture, in a window of its own, on the pages of the streaming programs.</summary>
internal sealed class BoardPlayer
{
    private const double Tick = 0.1, Lively = 1 / 30.0;   // seconds between two drawings: usually, while something just found moves

    private readonly RandomizerMod _mod;
    private readonly ModContext _ctx;
    private readonly BoardWatch _watch;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly Around _around;
    private readonly BoardCanvas _inWindow;
    private ModWindow _window;
    private int _windowOf;
    private double _next, _toldAt;
    private BoardState _with, _without;      // the state of this frame, with the answers of the maps and without

    public BoardPlayer(RandomizerMod mod, ModContext ctx, Goals goals, RunRecord run)
    {
        (_mod, _ctx) = (mod, ctx);
        FontFile.Folder = ctx.PathOf("Fonts");
        Pictures = new();
        Shelf = new(ctx);
        _watch = new(mod, ctx, goals, run, Pictures);
        Pages = new(Shelf, Pictures);
        _around = new(this);
        _inWindow = new(Pictures);
        Control = ctx.AddControl("trackers", "Change the tracker", "The next of your trackers round the game, then none.", (ControlInput)null, null);
        if (Shelf.Shown.Pages)
            Pages.Open();
    }

    public BoardShelf Shelf { get; }
    public BoardPictures Pictures { get; }
    public BoardPages Pages { get; }
    public ModControl Control { get; }

    /// <summary>The time the trackers' movements go by, in seconds.</summary>
    public double Clock => _clock.Elapsed.TotalSeconds;

    /// <summary>What the trackers show now.</summary>
    public BoardState State(bool maps = false) => maps ? _with ??= _watch.Now(true, Clock) : _without ??= _with ?? _watch.Now(false, Clock);

    public static bool ShowsMaps(Scene scene) => Array.Exists(scene.Parts, p => p.Block is Block.Maps or Block.LightMap or Block.DarkMap);

    public void Found(string item, string where) => _watch.Found(item, where);
    public void Save(ModFileData data) => _watch.Save(data);

    /// <summary>A game file is loaded, or a state.</summary>
    public void Read()
    {
        (_with, _without) = (null, null);
        _watch.Read();
        Pictures.OtherWorld();
    }

    /// <summary>A screen with previews opens.</summary>
    public void Prepare()
    {
        Begin();
        Pictures.TakeExample();
    }

    /// <summary>A preview shows a tracker with the worlds: a little more of their pictures, if the game played has them.</summary>
    public void MoreOfTheMaps(BoardSetup board)
    {
        if (board != null && _mod.InGame && ShowsMaps(board.Scene))
            Pictures.MoreOfTheMaps();
    }

    // ---- as the game runs ---------------------------------------------------------------------------------------------
    /// <summary>A frame of the game.</summary>
    public void Played()
    {
        _watch.Frame();
        if (Control.IsPressed && Shelf.All.Count > 0)
            Shelf.Turn();
    }

    /// <summary>Each time the window is drawn, paused or not.</summary>
    public void Update()
    {
        (_with, _without) = (null, null);
        var around = Shelf.Around is { } board && (_mod.InGame || board.Values["when"] == "always") ? board : null;
        if (around != null)
        {
            Begin();
            if (Game.Ui.Stage.Scene != _around)
                Game.Ui.Stage.Show(_around);
        }
        else
            Game.Ui.Stage.Hide(_around);
        _around.Board = around;
        Window();
        if (around == null && _window == null && !Pages.IsOpen)
            return;
        bool Maps(BoardSetup b) => b != null && ShowsMaps(b.Scene);
        if (_mod.InGame && (Maps(around) || _window != null && Maps(Shelf.Window) || Pages.AnySeen(Maps)))
            Pictures.MoreOfTheMaps();
        if (Clock - _toldAt >= Tick || State().Fresh.Count > 0 && Clock - _toldAt >= Lively)
        {
            _toldAt = Clock;
            if (Pages.IsOpen)
            {
                Begin();
                Pages.Tell(State);
            }
        }
    }

    private void Begin()
    {
        try { Pictures.NeedAll(); }
        catch (Exception ex)
        {
            if (_told == null)
                _ctx.Log($"the trackers' pictures: {_told = ex}");
        }
    }

    /// <summary>A new drawing can be asked for at this moment.</summary>
    private bool Due(ref double next, BoardState state)
    {
        if (Clock < next)
            return false;
        next = Clock + (state.Fresh.Count > 0 ? Lively : Tick / 2);
        return true;
    }

    // ---- in its own window --------------------------------------------------------------------------------------------
    private double _windowNext;

    private void Window()
    {
        var board = Shelf.Window;
        if (_window != null && (board == null || board.Number != _windowOf))
        {
            var closing = _window;
            _window = null;
            closing.Close();
        }
        if (board == null)
            return;
        if (_window == null)
        {
            var scene = board.Scene;
            var kept = Shelf.Shown.WindowPlace is { Length: 4 } k ? new Rectangle(k[0], k[1], k[2], k[3]) : (Rectangle?)null;
            bool same = _windowOf == 0 || _windowOf == board.Number;
            float fit = Math.Min(1, Math.Min(1280 / scene.Width, 800 / scene.Height));
            int w = same && kept is { } a ? a.Width : (int)(scene.Width * fit), h = same && kept is { } b ? b.Height : (int)(scene.Height * fit);
            _window = Game.Ui.Windows.Open("Triforge tracker", w, h, kept?.Location, Shelf.Shown.OnTop);
            _windowOf = board.Number;
            if (_window == null)
            {
                Shelf.Shown.Window = 0;
                return;
            }
            var mine = _window;
            _window.Closed += () =>
            {
                if (_window != mine)
                    return;
                // (closed by the player: it stays closed the next time)
                _window = null;
                Shelf.Shown.Window = 0;
                Shelf.Save();
            };
            _inWindow.Again();
        }
        Begin();
        var place = _window.Place;
        if (Shelf.Shown.WindowPlace is not { Length: 4 } was || was[0] != place.X || was[1] != place.Y || was[2] != place.Width || was[3] != place.Height)
        {
            Shelf.Shown.WindowPlace = [place.X, place.Y, place.Width, place.Height];
            _keepPlace = Clock + 1;
        }
        if (_keepPlace > 0 && Clock > _keepPlace)
        {
            _keepPlace = 0;
            Shelf.Save();
        }
        if (_inWindow.Take() is { } changed && _inWindow.Width > 0)
            foreach (var part in changed)
                _window?.Show(_inWindow.Pixels, _inWindow.Width, _inWindow.Height, part);
        _inWindow.Hole = board.Looks.Key ?? board.Design.Back.Middle.Dark(0.5f);
        var state = State(ShowsMaps(board.Scene));
        if (_window != null && Due(ref _windowNext, state))
            _inWindow.Ask(board, state, place.Width, place.Height);
        Told(_inWindow);
    }

    private double _keepPlace;

    private void Told(BoardCanvas canvas)
    {
        if (canvas.Failed is not { } wrong || ReferenceEquals(wrong, _told))
            return;
        _told = wrong;
        _ctx.Log($"a tracker could not be drawn: {wrong}");
    }

    private Exception _told;

    /// <summary>The window is opened again (another size, or over the others).</summary>
    public void OpenWindow(BoardSetup board)
    {
        if (_window != null)
        {
            var closing = _window;
            _window = null;
            closing.Close();
        }
        Shelf.Shown.Window = board?.Number ?? 0;
        Shelf.Save();
    }

    // ---- round the game -----------------------------------------------------------------------------------------------
    private sealed class Around : PictureScene
    {
        private readonly BoardPlayer _player;
        private readonly BoardCanvas _canvas;
        private (object, int, int, int) _of;
        private Rectangle _place;
        private double _next;

        public Around(BoardPlayer player) => (_player, _canvas) = (player, new BoardCanvas(player.Pictures));

        public BoardSetup Board { get; set; }

        public override bool TakesShape => Board?.Values.On("fills") != false;

        public override Rectangle GamePlace(int width, int height)
        {
            if (Board == null)
                return Rectangle.Empty;
            var of = ((object)Board, Board.Version, width, height);
            if (!of.Equals(_of))
            {
                _of = of;
                var scene = Board.Scene.Fit(width, height);
                float k = width / scene.Width;
                _place = scene.GamePlace(Board.Design, Board.Looks) is { } g ? new Rectangle((int)MathF.Floor(g.X * k), (int)MathF.Floor(g.Y * k), (int)MathF.Ceiling(g.W * k), (int)MathF.Ceiling(g.H * k)) : Rectangle.Empty;
            }
            return _place;
        }

        public override void Draw(UiPainter p)
        {
            if (Board == null)
                return;
            if (_canvas.Picture() is { } picture)
                p.Picture(picture, new Rectangle(0, 0, p.Width, p.Height));
            _canvas.Hole = Board.Looks.Key ?? Board.Design.Back.Middle.Dark(0.5f);
            var state = _player.State(ShowsMaps(Board.Scene));
            if (_player.Due(ref _next, state))
                _canvas.Ask(Board, state, p.Width, p.Height);
            _player.Told(_canvas);
        }
    }
}
