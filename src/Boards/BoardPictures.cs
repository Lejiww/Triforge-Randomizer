using System.Collections.Concurrent;
using Randomizer.Board;
using Triforge.Api;

namespace Randomizer.Boards;

using Box = Randomizer.Board.Box;

/// <summary>
/// The pictures the trackers are drawn with, from the player's own game: the items, the bosses' heads, the two worlds. They are made by the game's
/// thread and read by any.
/// </summary>
internal sealed class BoardPictures
{
    private const int MapSide = 640;
    private readonly ConcurrentDictionary<string, BoardPicture> _pictures = new();
    private readonly Dictionary<string, byte[]> _files = new();
    private readonly BoardPicture[] _maps = new BoardPicture[2];
    private readonly WorldPicture[] _worlds = new WorldPicture[2];
    private int _step;

    /// <summary>A new picture is there: its name, its PNG (a page shows them too).</summary>
    public event Action<string, byte[]> Made;

    /// <summary>Another number each time the worlds' pictures changed (0: not made yet).</summary>
    public int Maps { get; private set; }

    public BoardPicture Picture(string name) => _pictures.GetValueOrDefault(name);
    public BoardPicture Map(bool dark) => _maps[dark ? 1 : 0];

    /// <summary>What the previews show in place of the game and the cameras.</summary>
    public Action<Pen, Box, string> Example { get; private set; } = BoardExample.Of(4 / 3f);

    /// <summary>A screen with previews opens: the game's picture is taken as it is now.</summary>
    public void TakeExample()
    {
        var game = BoardExample.OfTheGame();
        _pictures[BoardExample.Game] = game;
        Example = BoardExample.Of(game.Width / (float)game.Height);
    }

    /// <summary>All of them so far, as PNG.</summary>
    public IEnumerable<KeyValuePair<string, byte[]>> Files => _files;

    /// <summary>That one will be drawn: made now if it is not there.</summary>
    public void Need(string name)
    {
        if (string.IsNullOrEmpty(name) || _pictures.ContainsKey(name))
            return;
        var picture = name switch
        {
            "Skull" => BossPictures.Skull,
            "?" => Unknown,
            _ when name.StartsWith("code") && int.TryParse(name[4..], out int n) => CodeIcons.Of(n),
            _ when name.StartsWith("rom") && int.TryParse(name[3..], out int n) => CodeIcons.OfRom(n),
            _ => BossPictures.Heads.GetValueOrDefault(name) ?? ItemPictures.OnScreens(name) ?? Unknown,
        };
        Add(name, picture);
    }

    private void Add(string name, ModImage picture)
    {
        _pictures[name] = new(picture.Width, picture.Height, picture.GetPixels());
        using var file = new MemoryStream();
        picture.SavePng(file);
        _files[name] = file.ToArray();
        Made?.Invoke(name, _files[name]);
    }

    private static readonly ModImage Unknown = new(16, 16, string.Concat(
        "................", ".....kkkkk......", "....kwwwwwk.....", "...kwwwwwwwk....", "...kwwkkkwwk....", "...kwwk.kwwk....", "....kk..kwwk....", ".......kwwwk....",
        "......kwwwk.....", ".....kwwwk......", ".....kwwk.......", "......kk........", ".....kkkk.......", ".....kwwk.......", ".....kwwk.......", ".....kkkk.......").Select(c => c switch { 'k' => 0xff101018u, 'w' => 0xffe8e8e8u, _ => 0u }).ToArray());

    /// <summary>The cases' pictures and the others always drawn, the first time a tracker is shown.</summary>
    public void NeedAll()
    {
        if (_step++ != 0)
            return;
        foreach (string name in BoardArt.Items)
            Need(name);
        foreach (string boss in BossPictures.Heads.Keys)
            Need(boss);
        Need("Skull");
        Need("?");
    }

    /// <summary>A seed begins: its worlds have their own look.</summary>
    public void OtherWorld() => (_worlds[0], _worlds[1]) = (null, null);

    /// <summary>A little more of the worlds' pictures: a screen at a time, a few frames apart, so that the game never waits for it.</summary>
    public void MoreOfTheMaps()
    {
        int i = _worlds[0]?.Ready == true ? 1 : 0;
        if (i == 1 && _worlds[1]?.Ready == true)
            return;
        var world = _worlds[i] ??= new(i == 1);
        world.More(MapSide);
        if (!world.Ready)
            return;
        var image = world.Whole();
        _maps[i] = new(image.Width, image.Height, image.GetPixels());
        Add(i == 1 ? "map-dark" : "map-light", image);
        Maps++;
    }
}
