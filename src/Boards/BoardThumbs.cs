using Microsoft.Xna.Framework;
using Randomizer.Board;
using Triforge.Presentation.Ui;

namespace Randomizer.Boards;

using Looks = Randomizer.Board.Looks;

/// <summary>Small pictures of trackers, made beside the game, a few at a time.</summary>
internal sealed class BoardThumbs : IDisposable
{
    private const int AtOnce = 2;

    private readonly BoardPictures _pictures;
    private readonly Dictionary<string, HdPicture> _made = new();
    private readonly Dictionary<string, Task<(int W, int H, uint[] Pixels)>> _making = new();

    public BoardThumbs(BoardPictures pictures) => _pictures = pictures;

    /// <summary>That picture, null while it is being made (asked again at each drawing: what is not on the screen is not made).</summary>
    public HdPicture Of(string key, int width, int height, Func<(Scene Scene, Design Design, Looks Looks, BoardState State)> what)
    {
        key = $"{key} {width} {height} {_pictures.Maps}";
        if (_made.TryGetValue(key, out var there))
            return there;
        if (_making.TryGetValue(key, out var making))
        {
            if (!making.IsCompleted)
                return null;
            _making.Remove(key);
            if (making.IsFaulted)
                return _made[key] = null;
            var (w, h, pixels) = making.Result;
            var picture = new HdPicture(w, h);
            picture.Write(new Rectangle(0, 0, w, h), pixels, w);
            return _made[key] = picture;
        }
        if (_making.Count(m => !m.Value.IsCompleted) >= AtOnce || width < 8 || height < 8)
            return null;
        var (scene, design, looks, state) = what();
        var example = _pictures.Example;
        _making[key] = Task.Run(() =>
        {
            // (the whole scene in the place given)
            float k = Math.Min(width / scene.Width, height / scene.Height);
            int w = Math.Max(1, (int)(scene.Width * k)), h = Math.Max(1, (int)(scene.Height * k));
            var raster = new Raster(w, h, _pictures.Picture, _pictures.Map);
            raster.Draw(Scenes.Draw(scene, design, state, looks, example), k);
            return (w, h, raster.Pixels);
        });
        return null;
    }

    public void Dispose()
    {
        foreach (var picture in _made.Values)
            picture?.Dispose();
        _made.Clear();
        _making.Clear();
    }
}
