namespace Randomizer.Board;

/// <summary>The time, written in the ways the designs have.</summary>
internal static class Clocks
{
    public static string Name(Clock clock) => clock switch
    {
        Clock.Plain => "Plain", Clock.Segments => "Lit segments", Clock.Flip => "Flip clock", Clock.Dots => "Little lamps", Clock.Outlined => "Outlined", Clock.Glowing => "Glowing", Clock.Boxed => "One box a number", _ => clock.ToString(),
    };

    /// <summary>The time played as it is written: hours when there are, minutes, seconds.</summary>
    public static string Words(long frames)
    {
        long s = frames / 60;
        return s >= 3600 ? $"{s / 3600}:{s / 60 % 60:00}:{s % 60:00}" : $"{s / 60:0}:{s % 60:00}";
    }

    public static void Draw(Pen p, Box b, Clock clock, Design d, long frames, bool tenths = true, int align = 0)
    {
        string words = Words(frames), small = tenths ? $".{frames % 60 * 10 / 60}" : "";
        Ink ink = d.Accent;
        switch (clock)
        {
            case Clock.Segments or Clock.Dots:
            {
                float ratio = clock == Clock.Dots ? 0.76f : 0.62f, colon = 0.3f, units = words.Sum(c => c == ':' ? colon : ratio) + (tenths ? 0.26f : 0), h = Math.Min(b.H, b.W / units), x = align < 0 ? b.X : align > 0 ? b.Right - units * h : b.Cx - units * h / 2, y = b.Cy - h / 2;
                foreach (char c in words)
                {
                    if (c == ':')
                    {
                        float r = h * 0.05f;
                        p.Rect(new(x + h * colon / 2 - r, y + h * 0.3f - r, 2 * r, 2 * r), ink); p.Rect(new(x + h * colon / 2 - r, y + h * 0.7f - r, 2 * r, 2 * r), ink);
                        x += h * colon;
                        continue;
                    }
                    if (clock == Clock.Segments) Segments(p, new(x + h * 0.05f, y, h * 0.5f, h), c - '0', ink, h * 0.1f);
                    else Lamps(p, new(x + h * 0.05f, y, h * 0.66f, h), c - '0', ink);
                    x += h * ratio;
                }
                if (tenths)
                    Segments(p, new(x + h * 0.04f, y + h * 0.56f, h * 0.22f, h * 0.44f), (int)(frames % 60 * 10 / 60), ink.Fade(0.8f), h * 0.055f);
                return;
            }
            case Clock.Flip or Clock.Boxed:
            {
                float ratio = 0.72f, colon = 0.3f, units = words.Sum(c => c == ':' ? colon : ratio), h = Math.Min(b.H, b.W / units), x = align < 0 ? b.X : align > 0 ? b.Right - units * h : b.Cx - units * h / 2, y = b.Cy - h / 2;
                bool flip = clock == Clock.Flip;
                foreach (char c in words)
                {
                    if (c == ':')
                    {
                        p.Disc(x + h * colon / 2, y + h * 0.34f, h * 0.055f, ink); p.Disc(x + h * colon / 2, y + h * 0.66f, h * 0.055f, ink);
                        x += h * colon;
                        continue;
                    }
                    var box = new Box(x + h * 0.03f, y, h * (ratio - 0.06f), h);
                    p.Rect(box, flip ? new Paint(0x3A3A3E, 0x1A1A1D) : d.CellOn, h * 0.1f, flip ? Ink.Black : d.CellLine, Math.Max(1.5f, h * 0.025f));
                    Ink on = flip ? 0xF8F8F4 : d.CellOn.Middle.Luma > 0.3f ? 0x201408 : d.Text;
                    p.Text(c.ToString(), box, d.Number(h * 0.98f).In(on) with { Edge = default }, 0);
                    if (flip)
                        p.Rect(new(box.X, box.Cy - h * 0.015f, box.W, h * 0.03f), Ink.Black.Fade(0.75f));
                    x += h * ratio;
                }
                return;
            }
        }
        float size = b.H * 1.15f, unit = Pen.Width(words, d.Number(1)), dot = tenths ? Pen.Width(small, d.Number(0.58f)) : 0;
        size = Math.Min(size, b.W / (unit + dot));
        float all = (unit + dot) * size, left = align < 0 ? b.X : align > 0 ? b.Right - all : b.Cx - all / 2;
        var type = d.Number(size).In(ink) with
        {
            Edge = clock == Clock.Outlined ? (ink.Luma > 0.3f ? Ink.Black : Ink.White) : default, EdgeWidth = clock == Clock.Outlined ? 0.12f : 0,
            Shade = clock == Clock.Glowing ? ink.Fade(0.9f) : default, Blur = clock == Clock.Glowing ? 0.3f : 0,
        };
        // (each number as wide as the widest: the time does not tremble)
        p.Text(words, new(left, b.Cy - size / 2, unit * size + 2, size), type with { Size = d.Number(size).Size });
        if (tenths)
        {
            float cap = FontFile.Of(type.Font).Cap * d.Number(size).Size;
            p.Text(small, new(left + unit * size, b.Cy + cap / 2 - size * 0.29f - FontFile.Of(type.Font).Cap * d.Number(size * 0.58f).Size / 2, dot * size + 4, size * 0.58f), type with { Size = d.Number(size * 0.58f).Size, Fill = ink.Fade(0.75f) });
        }
    }

    private static readonly int[] s_lit = [0x3f, 0x06, 0x5b, 0x4f, 0x66, 0x6d, 0x7d, 0x07, 0x7f, 0x6f];

    private static void Segments(Pen p, Box b, int digit, Ink ink, float t)
    {
        float lean = b.H * 0.07f, g = t * 0.12f, h = t / 2, mid = b.Cy;
        void Bar(int bit, float x1, float y1, float x2, float y2)
        {
            bool on = (s_lit[digit] >> bit & 1) != 0;
            float X(float x, float y) => x + lean * (1 - (y - b.Y) / b.H) - lean / 2;
            if (y1 == y2)
                p.Poly(on ? ink : ink.Fade(0.09f), X(x1 + g, y1), y1, X(x1 + h + g, y1 - h), y1 - h, X(x2 - h - g, y1 - h), y1 - h, X(x2 - g, y1), y1, X(x2 - h - g, y1 + h), y1 + h, X(x1 + h + g, y1 + h), y1 + h);
            else
                p.Poly(on ? ink : ink.Fade(0.09f), X(x1, y1 + g), y1 + g, X(x1 + h, y1 + h + g), y1 + h + g, X(x1 + h, y2 - h - g), y2 - h - g, X(x1, y2 - g), y2 - g, X(x1 - h, y2 - h - g), y2 - h - g, X(x1 - h, y1 + h + g), y1 + h + g);
        }
        float l = b.X + h, r = b.Right - h, top = b.Y + h, foot = b.Bottom - h;
        Bar(0, l, top, r, top); Bar(1, r, top, r, mid); Bar(2, r, mid, r, foot); Bar(3, l, foot, r, foot); Bar(4, l, mid, l, foot); Bar(5, l, top, l, mid); Bar(6, l, mid, r, mid);
    }

    private static readonly string[] s_lamps =
    [
        "01110100011001110101110011000101110", "00100011000010000100001000010001110", "01110100010000100010001000100011111", "11111000100010000010000011000101110", "00010001100101010010111110001000010",
        "11111100001111000001000011000101110", "00110010001000011110100011000101110", "11111000010001000100010000100001000", "01110100011000101110100011000101110", "01110100011000101111000010001001100",
    ];

    private static void Lamps(Pen p, Box b, int digit, Ink ink)
    {
        float step = Math.Min(b.W / 5, b.H / 7), r = step * 0.42f, x = b.Cx - step * 2, y = b.Cy - step * 3;
        for (int k = 0; k < 35; k++)
            p.Disc(x + k % 5 * step, y + k / 5 * step, r, s_lamps[digit][k] == '1' ? ink : ink.Fade(0.1f));
    }
}
