namespace Randomizer.Board;

/// <summary>Triforge's small mark, in every scene: its three triangles and its name, out of the way of what is read.</summary>
internal static class Signature
{
    private const float High = 24, Wide = 124, Room = High + 6;

    /// <summary>A scene's blocks as they are drawn, and the mark's place: under one of them, which gives it a thin line, else in a free corner.</summary>
    public static (Part[] Parts, Box Mark) Placed(Scene scene)
    {
        var all = scene.Parts;
        bool Gives(Part part) => part.Block is not (Block.Game or Block.Camera or Block.Camera2 or Block.Rival or Block.Name or Block.Picture) && !part.Bare && part.Box.W >= Wide + 8 && part.Box.H >= 90;
        float foot = all.Where(Gives).Select(part => part.Box.Bottom).DefaultIfEmpty(0).Max();
        var from = all.Where(part => Gives(part) && part.Box.Bottom > foot - 30).OrderByDescending(part => part.Box.H).ThenBy(part => part.Block == Block.Items).FirstOrDefault();
        if (from != null && !(scene.Over && Free(scene) is not null))
        {
            var b = from.Box;
            bool Too(Part part) => part == from || part.Block is (Block.LightMap or Block.DarkMap) && from.Block is (Block.LightMap or Block.DarkMap) && part.Box.Y == b.Y && part.Box.H == b.H;   // (two maps side by side stay alike)
            float middle = all.Where(Too).Average(part => part.Box.Cx);
            return (Array.ConvertAll(all, part => Too(part) ? part with { Box = part.Box with { H = b.H - Room } } : part), new(middle - Wide / 2, b.Bottom - High, Wide, High));
        }
        return (all, Free(scene) ?? new(scene.Width - Wide - 10, scene.Height - High - 8, Wide, High));
    }

    // Over the game: at its foot, where no block is.
    private static Box? Free(Scene scene)
    {
        var blocks = scene.Parts.Where(part => part.Block != Block.Game).Select(part => part.Box).ToArray();
        float y = scene.Height - High - 10;
        foreach (var at in new Box[] { new(scene.Width - Wide - 12, y, Wide, High), new(12, y, Wide, High), new(scene.Width / 2 - Wide / 2, y, Wide, High), new(scene.Width - Wide - 12, blocks.Select(b => b.Y).DefaultIfEmpty(y).Max() - High - 8, Wide, High) })
            if (!Array.Exists(blocks, b => at.X < b.Right + 6 && at.Right > b.X - 6 && at.Y < b.Bottom && at.Bottom > b.Y))
                return at;
        return null;
    }

    public static void Draw(Pen p, Box b)
    {
        p.Rect(b, Ink.Black.Fade(0.42f), b.H / 2);
        float side = b.H * 0.62f, h = side * 0.87f, x = b.X + b.H * 0.5f, y = b.Cy - h / 2, half = side / 2;
        Triangle(p, x + half / 2, y, half, 0xFFD65A, 0xE89A1C);
        Triangle(p, x, y + h / 2, half, 0x5FE3E6, 0x1E9CB4);
        Triangle(p, x + half, y + h / 2, half, 0xF7B54A, 0xB8651A);
        p.Text("TRIFORGE", new(x + side + b.H * 0.3f, b.Y, b.Right - x - side - b.H * 0.75f, b.H), new(Font.Barlow, b.H * 0.58f, Ink.White.Fade(0.78f)) { Spacing = 0.06f });
    }

    // One of the three: its left side in the light, its right side in the shade.
    private static void Triangle(Pen p, float x, float y, float side, Ink light, Ink shade)
    {
        float h = side * 0.87f;
        p.Poly(light, x + side / 2, y, x + side / 2, y + h, x, y + h);
        p.Poly(shade, x + side / 2, y, x + side, y + h, x + side / 2, y + h);
    }
}
