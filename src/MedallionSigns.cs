using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The signs before Misery Mire and Turtle Rock, which show the medallion that opens them: the seed's drawn in the
/// place of the game's (Ether, Quake), as the randomizers' ROMs show them (z3randomizer, MIT License: see LICENSES.txt).
/// </summary>
internal sealed class MedallionSigns
{
    // Two tiles of a sheet side by side (16 x 8), the disc's upper half: the pixels drawn over the game's, '.' for one left as it is.
    private sealed record Sign(BackgroundSheetId Sheet, int Left, int Right, Medallion Medallion, string[] Rows);

    private static readonly Sign[] s_signs =
    {
        new(BackgroundSheetId.MiseryMireAndIcePalaceArea2, 0x2c, 0x3c, Medallion.Bombos, new[]
        {
            "................", "................", "..............4.", ".............442",
            ".............4.2", ".4444........422", "4..444........2.", "..22.4.......2..",
        }),
        new(BackgroundSheetId.MiseryMireAndIcePalaceArea2, 0x2c, 0x3c, Medallion.Quake, new[]
        {
            "................", "................", "...............2", "...............2",
            "..............22", "..............22", "...4...........2", "22..4.......4...",
        }),
        new(BackgroundSheetId.TurtleRockArea, 0x1e, 0x1f, Medallion.Bombos, new[]
        {
            "................", "................", "......55........", ".....55.........",
            ".....55.........", ".....5...5555...", "......255...55..", "....22..552225..",
        }),
        new(BackgroundSheetId.TurtleRockArea, 0x1e, 0x1f, Medallion.Ether, new[]
        {
            "................", "................", ".......5........", ".......5........",
            "......55........", "......55........", ".......5...2....", "....2...55..2...",
        }),
    };

    // (what each drawn pixel was, to put it back)
    private readonly List<(BackgroundSheetId Sheet, int At, byte Was)> _drawn = new();

    /// <summary>The signs of the seed drawn (null: the game's).</summary>
    public void Apply(Medallion? mire, Medallion? turtle)
    {
        Undo();
        foreach (var sign in s_signs)
            if (sign.Medallion == (sign.Sheet == BackgroundSheetId.TurtleRockArea ? turtle : mire))
                Draw(sign);
    }

    private void Draw(Sign sign)
    {
        var sheet = Game.Graphics.BackgroundSheets[sign.Sheet];
        var pixels = sheet.Indexes;
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
            {
                if (sign.Rows[y][x] == '.')
                    continue;
                int tile = x < 8 ? sign.Left : sign.Right, at = (tile / 16 * 8 + y) * 128 + tile % 16 * 8 + x % 8;
                _drawn.Add((sign.Sheet, at, pixels[at]));
                pixels[at] = (byte)(sign.Rows[y][x] - '0');
            }
        sheet.Replace(pixels);
    }

    private void Undo()
    {
        foreach (var of in _drawn.GroupBy(d => d.Sheet))
        {
            var sheet = Game.Graphics.BackgroundSheets[of.Key];
            var pixels = sheet.Indexes;
            foreach (var (_, at, was) in of)
                pixels[at] = was;
            if (pixels.AsSpan().SequenceEqual(sheet.OriginalIndexes))
                sheet.Reset();
            else
                sheet.Replace(pixels);   // (another mod's picture kept)
        }
        _drawn.Clear();
    }
}
