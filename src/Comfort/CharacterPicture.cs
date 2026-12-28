using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>A character walking, as the game puts it together: the head over the body, each four tiles of its sheet.</summary>
internal static class CharacterPicture
{
    /// <summary>A picture is that high and wide; the character stands in its middle.</summary>
    public const int Size = 32;

    // (the tiles of the head and of the body - the first of each row, the next one beside it -, where the head is, the body turned, the frames it lasts)
    private readonly record struct Pose(int HeadTop, int HeadBottom, int BodyTop, int BodyBottom, int HeadX, int HeadY, int Frames, bool Turned = false);

    private static readonly Pose[] s_down =
    {
        new(0x0040, 0x0240, 0x0500, 0x0700, 0, 0, 2, true), new(0x0040, 0x0240, 0x0540, 0x0740, 0, -1, 3), new(0x0040, 0x0240, 0x4940, 0x4B40, 0, -2, 2), new(0x0040, 0x0240, 0x4980, 0x4B80, 0, 0, 2),
        new(0x0040, 0x0240, 0x0500, 0x0700, 0, 0, 2), new(0x0040, 0x0240, 0x0540, 0x0740, 0, -1, 3, true), new(0x0040, 0x0240, 0x4940, 0x4B40, 0, -2, 2, true), new(0x0040, 0x0240, 0x4980, 0x4B80, 0, 0, 1, true),
    };
    private static readonly Pose[] s_right =
    {
        new(0x0000, 0x0200, 0x0400, 0x0600, -1, 0, 2), new(0x0000, 0x0200, 0x0440, 0x0640, -1, -1, 3), new(0x28C0, 0x2AC0, 0x0480, 0x0680, 0, -1, 2), new(0x2900, 0x2B00, 0x41C0, 0x43C0, -1, 0, 2),
        new(0x0000, 0x0200, 0x4900, 0x4B00, -1, 0, 2), new(0x0000, 0x0200, 0x4580, 0x4780, -1, -1, 3), new(0x28C0, 0x2AC0, 0x45C0, 0x47C0, 0, -1, 2), new(0x2900, 0x2B00, 0x48C0, 0x4AC0, 0, 0, 1),
    };

    /// <summary>Drawn in a square, in whole pixels: it walks down, then to the right, then to the left.</summary>
    public static void Draw(UiPainter p, LinkSprite look, Rectangle r, double time, MailColor mail = MailColor.Green)
    {
        int frame = (int)(time * 30), turn = frame / 68 % 3;   // (as the game walks, half as fast)
        var poses = turn == 0 ? s_down : s_right;
        int all = poses.Sum(q => q.Frames), at = frame % all, i = 0;
        while (at >= poses[i].Frames)
            at -= poses[i++].Frames;
        int side = Math.Max(1, Math.Min(r.Width, r.Height) / Size) * Size;
        p.Pixels(Size, Size, Of(look, poses[i], mail, turn == 2), new Rectangle(r.X + (r.Width - side) / 2, r.Y + (r.Height - side) / 2, side, side));
    }

    private static uint[] Of(LinkSprite look, Pose q, MailColor mail, bool mirror)
    {
        var px = new uint[Size * Size];
        Part(px, look, q.BodyTop, q.BodyBottom, 8, 12, q.Turned, mail);
        Part(px, look, q.HeadTop, q.HeadBottom, 8 + q.HeadX, 4 + q.HeadY, false, mail);
        if (mirror)
            for (int y = 0; y < Size; y++)
                Array.Reverse(px, y * Size, Size);
        return px;
    }

    private static void Part(uint[] px, LinkSprite look, int top, int bottom, int x, int y, bool turned, MailColor mail)
    {
        int left = turned ? 8 : 0;
        Tile(px, look, top, x + left, y, turned, mail);
        Tile(px, look, top + 32, x + 8 - left, y, turned, mail);
        Tile(px, look, bottom, x + left, y + 8, turned, mail);
        Tile(px, look, bottom + 32, x + 8 - left, y + 8, turned, mail);
    }

    private static void Tile(uint[] px, LinkSprite look, int at, int x, int y, bool turned, MailColor mail)
    {
        for (int row = 0; row < 8; row++)
            for (int column = 0; column < 8; column++)
                if (look.PixelIndex(at, turned ? 7 - column : column, row) is not 0 and var i && (uint)(x + column) < Size && (uint)(y + row) < Size)
                    px[(y + row) * Size + x + column] = look.Color(mail, i);
    }
}
