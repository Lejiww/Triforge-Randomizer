namespace Randomizer.Board;

/// <summary>The cases of the items, one by one.</summary>
internal static class Cells
{
    public static string Name(Cell cell) => cell switch
    {
        Cell.Bare => "Pictures alone", Cell.Tile => "Tiles", Cell.Slot => "Slots", Cell.Coin => "Coins", Cell.Hexagon => "Hexagons", Cell.Card => "Cards", Cell.Gem => "Gems", Cell.Shield => "Shields", Cell.Silhouette => "Shadows",
        Cell.Shining => "Shining", Cell.Stamp => "Stamps", Cell.Window => "Windows", Cell.Bubble => "Bubbles", Cell.List => "List with names", Cell.Outline => "Outlines", Cell.Pixel => "Pixels", Cell.Medal => "Medals", Cell.Bookmark => "Bookmarks", _ => cell.ToString(),
    };

    /// <summary>How wide a case is for 1 of height.</summary>
    public static float Shape(Cell cell) => cell switch { Cell.Card => 0.74f, Cell.List => 3.8f, Cell.Bookmark => 0.84f, _ => 1 };

    /// <summary>Draws one: its picture, lit when Link has it, its number when it has one.</summary>
    /// <param name="n">Its place among the others (a pattern that changes from one to the next).</param>
    public static void Draw(Pen p, Box b, Cell cell, Design d, string picture, string name, bool on, string number = null, int n = 0)
    {
        float s = Math.Min(b.W, b.H), line = Math.Max(1.5f, s * 0.04f), cx = b.Cx, cy = b.Cy;
        Paint fill = on ? d.CellOn : d.CellOff;
        Ink edge = on ? d.CellLine : d.CellLine.Fade(0.42f);
        var at = b.Square.In(s * 0.12f);
        switch (cell)
        {
            case Cell.Bare:
                at = b.In(s * 0.02f);
                break;
            case Cell.Tile:
                p.Rect(b, fill, Math.Min(d.Radius, s * 0.2f), edge, line);
                if (on)
                    p.Rect(new(b.X + line, b.Bottom - s * 0.1f - line, b.W - 2 * line, s * 0.1f), d.Accent.Fade(0.8f));
                at = b.In(s * 0.12f).Move(0, on ? -s * 0.03f : 0);
                break;
            case Cell.Slot:
                p.Rect(b, fill, 0, edge, line);
                p.Rect(new(b.X + line, b.Y + line, b.W - 2 * line, line), Ink.Black.Fade(0.45f)); p.Rect(new(b.X + line, b.Y + line, line, b.H - 2 * line), Ink.Black.Fade(0.45f));
                p.Rect(new(b.X + line, b.Bottom - 2 * line, b.W - 2 * line, line), Ink.White.Fade(0.14f)); p.Rect(new(b.Right - 2 * line, b.Y + line, line, b.H - 2 * line), Ink.White.Fade(0.14f));
                break;
            case Cell.Coin:
                p.Disc(cx, cy + s * 0.03f, s * 0.48f, Ink.Black.Fade(0.35f));
                p.Disc(cx, cy, s * 0.48f, fill, edge, line * 1.4f);
                p.Ring(cx, cy, s * 0.39f, line * 0.7f, on ? Ink.Black.Fade(0.28f) : edge.Fade(0.5f));
                if (on)
                    p.Ring(cx, cy, s * 0.43f, line * 0.8f, Ink.White.Fade(0.6f), 0.78f, 0.2f);
                at = new Box(cx - s * 0.335f, cy - s * 0.335f, s * 0.67f, s * 0.67f);
                break;
            case Cell.Hexagon:
            {
                float r = s * 0.5f, h = r * 0.866f;
                p.Poly(fill, edge, line * 1.3f, cx - r * 0.5f, cy - h, cx + r * 0.5f, cy - h, cx + r, cy, cx + r * 0.5f, cy + h, cx - r * 0.5f, cy + h, cx - r, cy);
                if (on)
                    p.Poly(new Paint(Ink.White.Fade(0.16f), Ink.White.Fade(0)), cx - r * 0.44f, cy - h * 0.86f, cx + r * 0.44f, cy - h * 0.86f, cx + r * 0.84f, cy, cx - r * 0.84f, cy);
                at = new Box(cx - s * 0.335f, cy - s * 0.335f, s * 0.67f, s * 0.67f);
                break;
            }
            case Cell.Card:
            {
                float r = s * 0.1f;
                p.Rect(b.Move(0, s * 0.04f), Ink.Black.Fade(0.3f), r);
                p.Rect(b, fill, r, edge, line);
                p.Frame(b.In(s * 0.08f), edge.Fade(0.55f), line * 0.55f, r * 0.5f);
                at = new Box(cx - s * 0.33f, b.Y + b.H * 0.14f, s * 0.66f, s * 0.66f);
                float foot = b.Bottom - b.H * 0.27f;
                if (on)
                    p.Text(name, new(b.X + s * 0.11f, foot, b.W - s * 0.22f, b.H * 0.17f), d.Body(b.H * 0.13f).In(d.CellOn.Middle.Luma > 0.35f ? 0x2C1C10 : d.Text) with { Edge = default, Shade = default }, 0);
                else
                    Edges.Diamond(p, cx, foot + b.H * 0.085f, b.H * 0.035f, edge);
                break;
            }
            case Cell.Gem:
            {
                float r = s * 0.5f, q = r * 0.42f;
                p.Poly(fill, edge, line * 1.2f, cx - q, cy - r, cx + q, cy - r, cx + r, cy - q, cx + r, cy + q, cx + q, cy + r, cx - q, cy + r, cx - r, cy + q, cx - r, cy - q);
                if (on)
                {
                    p.Poly(Ink.White.Fade(0.2f), cx - q, cy - r * 0.94f, cx + q, cy - r * 0.94f, cx + q * 0.7f, cy - r * 0.7f, cx - q * 0.7f, cy - r * 0.7f);
                    p.Poly(Ink.Black.Fade(0.2f), cx - q * 0.7f, cy + r * 0.7f, cx + q * 0.7f, cy + r * 0.7f, cx + q, cy + r * 0.94f, cx - q, cy + r * 0.94f);
                }
                at = new Box(cx - s * 0.36f, cy - s * 0.36f, s * 0.72f, s * 0.72f);
                break;
            }
            case Cell.Shield:
            {
                float r = s * 0.47f;
                p.Poly(fill, edge, line * 1.4f, cx - r, cy - r, cx, cy - r * 0.86f, cx + r, cy - r, cx + r, cy + r * 0.1f, cx + r * 0.72f, cy + r * 0.6f, cx, cy + r * 1.05f, cx - r * 0.72f, cy + r * 0.6f, cx - r, cy + r * 0.1f);
                at = new Box(cx - s * 0.31f, cy - s * 0.36f, s * 0.62f, s * 0.62f);
                break;
            }
            case Cell.Silhouette:
                if (on)
                    p.Glow(b.Out(s * 0.1f), d.Accent.Fade(0.45f));
                Picture(p, picture, Whole(b.In(s * 0.06f)), on ? Tint.Full : Tint.Flat, d.Accent.Fade(0.24f));
                Count(p, b, d, number, on);
                return;
            case Cell.Shining:
                p.Rect(b, fill, Math.Max(d.Radius * 0.7f, s * 0.12f), edge, line);
                if (on)
                {
                    p.Glow(b.Out(s * 0.16f), d.CellLine.Fade(0.6f));
                    p.Frame(b, d.CellLine.Light(0.5f), line * 0.6f, Math.Max(d.Radius * 0.7f, s * 0.12f));
                }
                break;
            case Cell.Stamp:
                if (on)
                {
                    float lean = (n * 37 % 9 - 4) * 1.5f;
                    p.Turn(lean, cx, cy);
                    p.Rect(b.In(s * 0.05f), fill, s * 0.1f, edge, line * 1.4f);
                    Picture(p, picture, Whole(b.In(s * 0.14f)));
                    p.Unturn();
                    Count(p, b, d, number, true);
                    return;
                }
                p.Rect(b.In(s * 0.05f), fill, s * 0.1f);
                foreach (var (x1, y1, x2, y2) in new[] { (b.X, b.Y, b.Right, b.Y), (b.Right, b.Y, b.Right, b.Bottom), (b.Right, b.Bottom, b.X, b.Bottom), (b.X, b.Bottom, b.X, b.Y) })
                    p.Line(cx + (x1 - cx) * 0.88f, cy + (y1 - cy) * 0.88f, cx + (x2 - cx) * 0.88f, cy + (y2 - cy) * 0.88f, line * 0.8f, d.CellLine.Fade(0.6f), true);
                at = b.In(s * 0.18f);
                break;
            case Cell.Window:
            {
                Ink glass = on ? d.Glass[n * 3 % d.Glass.Length] : d.CellOff.From;
                float r = s * 0.48f;
                p.Rect(b.In(s * 0.02f), glass.Dark(0.35f), 0, Ink.Black, line * 1.6f);
                foreach (var (x, y) in new[] { (b.X, b.Y), (b.Right, b.Y), (b.Right, b.Bottom), (b.X, b.Bottom) })
                    p.Line(cx, cy, cx + (x - cx) * 0.94f, cy + (y - cy) * 0.94f, line * 1.1f, Ink.Black);
                p.Disc(cx, cy, r * 0.84f, on ? new Paint(glass.Light(0.45f), glass.Dark(0.05f)) : glass.Light(0.05f), Ink.Black, line * 1.5f);
                at = new Box(cx - s * 0.33f, cy - s * 0.33f, s * 0.66f, s * 0.66f);
                break;
            }
            case Cell.Bubble:
                p.Disc(cx, cy, s * 0.48f, fill, edge, line);
                p.Rect(new(cx - s * 0.24f, cy - s * 0.42f, s * 0.48f, s * 0.2f), new Paint(Ink.White.Fade(on ? 0.6f : 0.18f), Ink.White.Fade(0)), s * 0.1f);
                at = new Box(cx - s * 0.32f, cy - s * 0.3f, s * 0.64f, s * 0.64f);
                break;
            case Cell.List:
            {
                p.Rect(b, fill, Math.Min(d.Radius, s * 0.2f));
                var box = new Box(b.X + s * 0.1f, b.Y + s * 0.07f, s * 0.86f, s * 0.86f);
                Picture(p, picture, Whole(box), on ? Tint.Full : d.Missing, d.Dim.Fade(0.45f));
                p.Text(name, new(b.X + s * 1.1f, b.Y, b.W - s * 1.2f, b.H), d.Body(s * 0.58f).In(on ? d.Text : d.Dim.Fade(0.62f)));
                Count(p, box, d, number, on);
                return;
            }
            case Cell.Outline:
                at = b.In(s * 0.06f);
                if (on && d.CellOn.From.A > 0)
                    p.Rect(b, d.CellOn, d.Radius, edge, line * 0.7f);
                break;
            case Cell.Pixel:
            {
                float u = Math.Max(2, MathF.Round(s / 18));
                p.Rect(b.In(u), fill);
                p.Rect(new(b.X + u, b.Y, b.W - 2 * u, u), edge); p.Rect(new(b.X + u, b.Bottom - u, b.W - 2 * u, u), edge); p.Rect(new(b.X, b.Y + u, u, b.H - 2 * u), edge); p.Rect(new(b.Right - u, b.Y + u, u, b.H - 2 * u), edge);
                break;
            }
            case Cell.Medal:
                p.Disc(cx, cy, s * 0.48f, new(edge.Light(0.4f), edge.Dark(0.35f)));
                p.Disc(cx, cy, s * 0.42f, fill, edge.Dark(0.5f), line * 0.7f);
                if (on)
                    for (int k = 0; k < 12; k++)
                    {
                        float a = k * MathF.Tau / 12;
                        p.Disc(cx + MathF.Cos(a) * s * 0.45f, cy + MathF.Sin(a) * s * 0.45f, s * 0.018f, edge.Light(0.75f));
                    }
                at = new Box(cx - s * 0.33f, cy - s * 0.33f, s * 0.66f, s * 0.66f);
                break;
            case Cell.Bookmark:
                p.Poly(fill, edge, line, b.X, b.Y, b.Right, b.Y, b.Right, b.Bottom, cx, b.Bottom - b.H * 0.16f, b.X, b.Bottom);
                p.Line(b.X + b.W * 0.1f, b.Y + b.H * 0.07f, b.Right - b.W * 0.1f, b.Y + b.H * 0.07f, line * 0.7f, (on ? Ink.White : d.CellLine).Fade(0.5f), true);
                at = new Box(cx - s * 0.37f, b.Y + b.H * 0.12f, s * 0.74f, s * 0.74f);
                break;
        }
        var whole = Whole(at);
        if (cell == Cell.Outline && on)
            foreach (var (x, y) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
                Picture(p, picture, whole.Move(x * whole.W / 16, y * whole.W / 16), Tint.Flat, Ink.Black.Fade(0.85f));
        Picture(p, picture, whole, on ? Tint.Full : d.Missing, d.CellLine.Fade(0.5f));
        Count(p, cell == Cell.Card ? b with { H = b.H * 0.7f } : b, d, number, on);
    }

    // (two in one case: "Boomerang+RedBoomerang")
    private static void Picture(Pen p, string picture, Box b, Tint tint = Tint.Full, Ink ink = default)
    {
        int two = picture?.IndexOf('+') ?? -1;
        if (two < 0)
        {
            p.Image(picture, b, tint, ink);
            return;
        }
        p.Image(picture[..two], b.Move(-b.W * 0.16f, -b.H * 0.1f), tint, ink);
        p.Image(picture[(two + 1)..], b.Move(b.W * 0.16f, b.H * 0.1f), tint, ink);
    }

    // (a whole number of pixels of the screen for each of the picture's: they stay sharp)
    public static Box Whole(Box at)
    {
        float side = Math.Min(at.W, at.H), step = side < 16 ? side : MathF.Floor(side * 1.07f / 16) * 16;
        if (side >= 16 && side / step > 1.2f)
            step = MathF.Floor(side * 1.07f / 8) * 8;
        return new(MathF.Round(at.Cx - step / 2), MathF.Round(at.Cy - step / 2), step, step);
    }

    private static void Count(Pen p, Box b, Design d, string number, bool on)
    {
        if (number == null || !on)
            return;
        float s = Math.Min(b.W, b.H), h = s * 0.36f, w = Math.Max(h, Pen.Width(number, d.Number(h * 0.92f)) + h * 0.45f);
        var tag = new Box(b.Right - w, b.Bottom - h, w, h);
        Ink ground = d.Accent.Luma > 0.3f ? 0x101010 : 0xFFFFFF;
        p.Rect(tag, ground, h * 0.3f, d.Accent, Math.Max(1, s * 0.022f));
        p.Text(number, tag, d.Number(h * 0.92f).In(d.Accent) with { Edge = default }, 0);
    }
}
