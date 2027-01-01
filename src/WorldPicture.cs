using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The whole of one of the two worlds as the player's game draws it now (an inverted world's own ground, a mod's changes, the
/// seed's colors), seen from above in a square of the screen. It is made for the size it is shown at, a few of its
/// screens each frame, and shown as it comes.
/// </summary>
internal sealed class WorldPicture
{
    /// <summary>A side of the world, in the game's pixels.</summary>
    public const int Side = 4096;

    private const int Screens = 8, ScreenTiles = 32, ScreenPixels = ScreenTiles * 16;

    private const uint Backdrop = 0xff000000;

    private readonly bool _dark;
    private readonly ModImage[] _rows = new ModImage[Screens];
    private int _at, _done;   // a screen's side in the picture, the screens made
    private uint[] _row;

    public WorldPicture(bool dark) => _dark = dark;

    /// <summary>The square of the picture in the room given: as big as fits, a whole number of pixels for every screen.</summary>
    public static Rectangle In(Rectangle room)
    {
        int side = Math.Clamp(Math.Min(room.Width, room.Height) / Screens, 1, ScreenPixels) * Screens;
        return new Rectangle(room.X + (room.Width - side) / 2, room.Y + (room.Height - side) / 2, side, side);
    }

    /// <summary>Drawn in a square <see cref="In"/> gave.</summary>
    public void Draw(UiPainter p, Rectangle square)
    {
        if (square.Width / Screens != _at)
            (_at, _done) = (square.Width / Screens, 0);
        p.Fill(square, Color.Black);
        // (the time of half a frame for it, one screen at least)
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (_done < Screens * Screens && clock.ElapsedMilliseconds < 8)
            Make(_done++);
        for (int row = 0; row < _done / Screens; row++)
            p.Image(_rows[row], 0, new Rectangle(square.X, square.Y + row * _at, square.Width, _at));
    }

    /// <summary>One more of its screens, in a picture with that side (a multiple of 8).</summary>
    public void More(int side)
    {
        if (side / Screens != _at)
            (_at, _done) = (side / Screens, 0);
        if (!Ready)
            Make(_done++);
    }

    /// <summary>All its screens are made.</summary>
    public bool Ready => _done >= Screens * Screens;

    /// <summary>All of it as one picture, once it is ready.</summary>
    public ModImage Whole() => ModImage.Compose(Screens * _at, Screens * _at, _rows.Select((row, i) => (row, 0, 0, Screens * _at, _at, 0, i * _at, false, false)).ToArray());

    // One screen, from the area it is a part of.
    private void Make(int screen)
    {
        var (sx, sy) = (screen % Screens, screen / Screens);
        if (sx == 0)
            _row = new uint[Screens * _at * _at];
        var (area, x, y) = Of(sx, sy);
        var from = Game.Graphics.AreaPicture((AreaId)(area | (_dark ? 0x40 : 0)), x * ScreenTiles, y * ScreenTiles, ScreenTiles, ScreenTiles).GetPixels();
        // (behind the mountains the game shows the sky, which is no part of their ground)
        uint sky = _dark ? 0xff402838 : 0xffa88868;
        bool mountain = sy < 2 && sx >= 3;
        // (each pixel of the picture: the middle color of those it covers)
        for (int py = 0; py < _at; py++)
        {
            int top = py * ScreenPixels / _at, bottom = (py + 1) * ScreenPixels / _at;
            for (int px = 0; px < _at; px++)
            {
                int left = px * ScreenPixels / _at, right = (px + 1) * ScreenPixels / _at;
                int r = 0, g = 0, b = 0, count = (bottom - top) * (right - left);
                for (int i = top; i < bottom; i++)
                    for (int j = left; j < right; j++)
                    {
                        uint c = from[i * ScreenPixels + j];
                        if (mountain && c == Backdrop)
                            c = sky;
                        r += (int)(c & 0xff);
                        g += (int)(c >> 8 & 0xff);
                        b += (int)(c >> 16 & 0xff);
                    }
                _row[py * Screens * _at + sx * _at + px] = 0xff000000u | (uint)(b / count) << 16 | (uint)(g / count) << 8 | (uint)(r / count);
            }
        }
        if (sx == Screens - 1)
            _rows[sy] = new ModImage(Screens * _at, _at, _row);
    }

    // The area a screen is of, and which of its screens (a large area has four, known by the first).
    private (int Area, int X, int Y) Of(int sx, int sy)
    {
        for (int y = Math.Max(0, sy - 1); y <= sy; y++)
            for (int x = Math.Max(0, sx - 1); x <= sx; x++)
                if ((x != sx || y != sy) && IsHead(x, y))
                    return (y * Screens + x, sx - x, sy - y);
        return (sy * Screens + sx, 0, 0);
    }

    private bool IsHead(int x, int y)
    {
        if (x >= Screens - 1 || y >= Screens - 1 || !Game.World.Areas[(AreaId)(y * Screens + x | (_dark ? 0x40 : 0))].IsLarge)
            return false;
        // (the other three screens of a large area say large too: the first is the one no other covers)
        for (int by = Math.Max(0, y - 1); by <= y; by++)
            for (int bx = Math.Max(0, x - 1); bx <= x; bx++)
                if ((bx != x || by != y) && IsHead(bx, by))
                    return false;
        return true;
    }
}
