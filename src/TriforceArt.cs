using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The pictures held up for what the game has no item for: a piece of the Triforce (Triforce hunt) and the whole
/// Triforce (the pedestal's goal). Pixel art at the game's size (16 x 16), in the gold of the game's Triforce.
/// </summary>
internal static class TriforceArt
{
    private const uint Outline = 0xff183858, Dark = 0xff0088d8, Gold = 0xff30d8f8, Light = 0xffb8f8f8;   // 0xAABBGGRR

    private static ModImage s_piece, s_whole;

    public static ModImage Piece => s_piece ??= Draw((1, 1, 14));
    public static ModImage Whole => s_whole ??= Draw((4, 2, 8), (0, 8, 8), (8, 8, 8));

    // Triangles (left x, top y, base width), each with a dark outline, a lit left edge and a shaded right edge.
    private static ModImage Draw(params (int X, int Y, int W)[] triangles)
    {
        var px = new uint[16 * 16];
        foreach (var (x0, y0, w) in triangles)
        {
            int h = (w * 6 + 7) / 8;   // about the Triforce's own proportions (higher than half its base)
            for (int row = 0; row < h; row++)
            {
                int half = row * w / (2 * h);
                int cx = x0 + w / 2;
                int left = cx - half - 1, right = cx + half;
                for (int x = left; x <= right; x++)
                {
                    int y = y0 + row;
                    if (x < 0 || x > 15 || y < 0 || y > 15)
                        continue;
                    bool edge = x == left || x == right || row == h - 1;
                    px[y * 16 + x] = edge ? Outline : x == left + 1 ? Light : x >= right - 1 ? Dark : Gold;
                }
            }
        }
        return new ModImage(16, 16, px);
    }
}
