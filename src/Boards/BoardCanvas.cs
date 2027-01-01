using Microsoft.Xna.Framework;
using Randomizer.Board;
using Triforge.Presentation.Ui;

namespace Randomizer.Boards;

using Looks = Randomizer.Board.Looks;

/// <summary>
/// A tracker drawn somewhere (round the game, in its own window, in a preview): made beside the game, a drawing at a time, and only what changed
/// is given to what shows it.
/// </summary>
internal sealed class BoardCanvas : IDisposable
{
    private readonly BoardPictures _pictures;
    private Raster _raster;
    private Task<(List<Zone> Changed, Pen Pen)> _making;
    private (object Setup, int Version, int Maps, object State, long Time) _of;
    private (int, int) _size;
    private BoardState _state;
    private HdPicture _picture;
    private bool _all;

    public BoardCanvas(BoardPictures pictures) => _pictures = pictures;

    /// <summary>What is in the scene just shown: where the game and the cameras are (<see cref="Mark.Game"/>, <see cref="Mark.Hole"/>).</summary>
    public Pen Shown { get; private set; }

    /// <summary>The picture's pixels, and its size; for the one who shows them as <see cref="Take"/> says so.</summary>
    public uint[] Pixels => _raster?.Pixels;
    public int Width => _raster?.Width ?? 0;
    public int Height => _raster?.Height ?? 0;

    /// <summary>It is transparent where nothing is drawn; else the cameras' places are filled with this color.</summary>
    public Ink? Hole { get; set; }

    /// <summary>A preview: the game and the cameras are drawn too.</summary>
    public bool Example { get; init; }

    /// <summary>What goes wrong while it is drawn is said once, and it stays as it is.</summary>
    public Exception Failed { get; private set; }

    /// <summary>Begins a drawing when there is something new and none is being made.</summary>
    public void Ask(BoardSetup setup, BoardState state, int width, int height) => Ask(setup, setup.Scene.Fit(width, height), setup.Looks, state, width, height);

    /// <param name="scene">The scene, in the shape of the place.</param>
    /// <param name="looks">How it is drawn.</param>
    public void Ask(BoardSetup setup, Scene scene, Looks looks, BoardState state, int width, int height)
    {
        if (_making != null || Failed != null || width < 8 || height < 8)
            return;
        // (the tenths of a second are all the time there is to see)
        var now = ((object)(Example ? scene : setup), setup.Version, _pictures.Maps, Steady(state), state.Time / (setup.Looks.Tenths ? 6 : 60));
        if (now.Equals(_of) && _size == (width, height) && state.Fresh.Count == 0 && _last == 0)
            return;
        (_of, _last, _state) = (now, state.Fresh.Count, state);
        bool other = _size != (width, height);
        _size = (width, height);
        var (design, hole, maps, example) = (setup.Design, Hole, _pictures.Maps, Example ? _pictures.Example : null);
        bool forget = maps != _maps;
        _maps = maps;
        _making = Task.Run(() =>
        {
            if (other || _raster == null)
            {
                _raster = new Raster(width, height, _pictures.Picture, _pictures.Map);
                _all = true;
            }
            else if (forget)
                _raster.Forget();
            var pen = Scenes.Draw(scene, design, state, looks, example);
            return (_raster.Draw(pen, width / scene.Width, hole: hole), pen);
        });
    }

    private int _last, _maps;

    // The state without what changes all the time: the same object while nothing else does.
    private object Steady(BoardState state)
    {
        if (_state != null && ReferenceEquals(_state.Have, state.Have) && ReferenceEquals(_state.Dungeons, state.Dungeons) && ReferenceEquals(_state.Map, state.Map) && ReferenceEquals(_state.Finds, state.Finds))
            return _steady;
        return _steady = new object();
    }

    private object _steady = new();

    /// <summary>A drawing is ready: the places that changed (null: none is). All of it when its size changed.</summary>
    public IReadOnlyList<Rectangle> Take()
    {
        if (_making is not { IsCompleted: true } made)
            return null;
        _making = null;
        if (made.IsFaulted)
        {
            Failed = made.Exception.InnerException;
            return null;
        }
        Shown = made.Result.Pen;
        bool all = _all;
        _all = false;
        return all ? [new Rectangle(0, 0, Width, Height)] : made.Result.Changed.ConvertAll(z => new Rectangle(z.Left, z.Top, z.Width, z.Height));
    }

    /// <summary>The same as a picture for the game's own window; null before the first one.</summary>
    public HdPicture Picture()
    {
        if (Take() is { } changed)
        {
            if (_picture == null || _picture.Width != Width || _picture.Height != Height)
            {
                _picture?.Dispose();
                _picture = new HdPicture(Width, Height);
                changed = [new Rectangle(0, 0, Width, Height)];
            }
            foreach (var part in changed)
                _picture.Write(part, Pixels, Width);
        }
        return _picture;
    }

    /// <summary>It went wrong before: it tries again (something was changed in it).</summary>
    public void Again() => (Failed, _of) = (null, default);

    public void Dispose()
    {
        _picture?.Dispose();
        _picture = null;
    }
}
