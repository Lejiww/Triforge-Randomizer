namespace Randomizer.Board;

/// <summary>How a place is framed: a block of the tracker, the game, a camera.</summary>
internal enum Edge
{
    None, Line, Double, Corners, Pixel, Gilded, Wood, Stone, Neon, Tape, Film, Screen, Vines, Circuit, Leads, Ice, Steel, Bar, Cut, Stitch, Comic, Bevel, Stars, Rope, Bubble,
}

/// <summary>The frames, all drawn here.</summary>
internal static class Edges
{
    public static string Name(Edge edge) => edge switch
    {
        Edge.None => "None", Edge.Line => "Thin line", Edge.Double => "Double line", Edge.Corners => "Corners", Edge.Pixel => "Pixels", Edge.Gilded => "Gilded", Edge.Wood => "Wood",
        Edge.Stone => "Stones", Edge.Neon => "Neon", Edge.Tape => "Photo and tape", Edge.Film => "Film", Edge.Screen => "Old television", Edge.Vines => "Leaves", Edge.Circuit => "Circuit",
        Edge.Leads => "Stained glass", Edge.Ice => "Ice", Edge.Steel => "Steel and bolts", Edge.Bar => "Side bar", Edge.Cut => "Cut corners", Edge.Stitch => "Stitched leather",
        Edge.Comic => "Comic", Edge.Bevel => "Old computer", Edge.Stars => "Little stars", Edge.Rope => "Rope", Edge.Bubble => "Bubble", _ => edge.ToString(),
    };

    /// <summary>How thick it is, for a frame of the size of a camera's.</summary>
    public static float Thick(Edge edge) => edge switch
    {
        Edge.None => 0, Edge.Line => 4, Edge.Double => 12, Edge.Corners => 8, Edge.Pixel => 16, Edge.Gilded => 20, Edge.Wood => 24, Edge.Stone => 26, Edge.Neon => 10, Edge.Tape => 14, Edge.Film => 12,
        Edge.Screen => 30, Edge.Vines => 12, Edge.Circuit => 12, Edge.Leads => 22, Edge.Ice => 14, Edge.Steel => 22, Edge.Bar => 10, Edge.Cut => 8, Edge.Stitch => 22, Edge.Comic => 8, Edge.Bevel => 8,
        Edge.Stars => 12, Edge.Rope => 16, _ => 14,
    };

    /// <summary>Draws it just inside a place.</summary>
    /// <param name="size">Its thickness beside its own (a small block's is thinner).</param>
    /// <returns>What is left inside, and how round its corners are.</returns>
    public static (Box Inside, float Radius) Draw(Pen p, Box b, Edge edge, Design d, float size = 1)
    {
        float t = Thick(edge) * size, r = 0;
        Ink a = d.EdgeInk, a2 = d.EdgeInk2;
        var i = b.In(t);
        if (edge == Edge.Film)
            i = b.In(t, 34 * size);
        switch (edge)
        {
            case Edge.Line:
                r = d.Radius * size;
                p.Frame(b, a, t, r);
                break;
            case Edge.Double:
                p.Frame(b, a, t * 0.34f, d.Radius);
                p.Frame(b.In(t * 0.7f), a.Fade(0.75f), t * 0.2f, Math.Max(0, d.Radius - t * 0.7f));
                r = Math.Max(0, d.Radius - t);
                break;
            case Edge.Corners:
            {
                float l = Math.Min(46 * size, Math.Min(b.W, b.H) * 0.3f);
                p.Frame(b.In(t * 0.35f), a.Fade(0.35f), Math.Max(1, t * 0.2f));
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    p.Rect(Of(x, y, l * sx, t * 0.75f * sy), a);
                    p.Rect(Of(x, y, t * 0.75f * sx, l * sy), a);
                }
                break;
            }
            case Edge.Pixel:
            {
                float u = t / 4;
                Ink dark = a.Dark(0.75f);
                Ring(0, dark, 2); Ring(1, a, 1); Ring(2, a.Light(0.75f), 2); Ring(3, dark, 3);
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    p.Rect(Of(x + u * sx, y + u * sy, u * sx, u * sy), dark);
                    p.Rect(Of(x + 2 * u * sx, y + 2 * u * sy, u * sx, u * sy), a);
                }
                void Ring(int k, Ink ink, int cut)
                {
                    float o = k * u, c = cut * u;
                    p.Rect(new(b.X + c, b.Y + o, b.W - 2 * c, u), ink); p.Rect(new(b.X + c, b.Bottom - o - u, b.W - 2 * c, u), ink);
                    p.Rect(new(b.X + o, b.Y + c, u, b.H - 2 * c), ink); p.Rect(new(b.Right - o - u, b.Y + c, u, b.H - 2 * c), ink);
                }
                break;
            }
            case Edge.Gilded:
                Sides(p, b, t, new(a.Light(0.55f), a), new(a, a.Dark(0.5f)), new(a.Light(0.35f), a.Dark(0.1f), Way.Right), new(a.Dark(0.05f), a.Dark(0.5f), Way.Right));
                p.Frame(b.In(t * 0.36f), a.Dark(0.62f).Fade(0.8f), Math.Max(1, t * 0.12f));
                p.Frame(b.In(t * 0.5f), a.Light(0.7f).Fade(0.8f), Math.Max(1, t * 0.08f));
                p.Frame(b, a.Dark(0.7f), Math.Max(1, t * 0.1f));
                p.Frame(b.In(t * 0.9f), a.Dark(0.7f), Math.Max(1, t * 0.1f));
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    float cx = x + t * 0.5f * sx, cy = y + t * 0.5f * sy, q = t * 0.86f;
                    Diamond(p, cx, cy, q, new(a.Light(0.6f), a.Dark(0.35f)), a.Dark(0.7f), Math.Max(1, t * 0.09f));
                    Diamond(p, cx, cy, q * 0.55f, new(a2.Light(0.5f), a2.Dark(0.25f)), a2.Dark(0.6f), Math.Max(1, t * 0.06f));
                }
                break;
            case Edge.Wood:
            {
                Sides(p, b, t, new(a.Light(0.18f), a.Dark(0.18f)), new(a.Light(0.1f), a.Dark(0.3f)), new(a.Light(0.14f), a.Dark(0.22f), Way.Right), new(a.Light(0.06f), a.Dark(0.3f), Way.Right));
                for (int k = 1; k < 4; k++)
                {
                    float o = t * k / 4;
                    Ink g = a.Dark(0.5f).Fade(0.35f);
                    p.Line(b.X + t + k * 13, b.Y + o, b.Right - t - k * 31, b.Y + o, 1.4f, g); p.Line(b.X + t + k * 27, b.Bottom - o, b.Right - t - k * 9, b.Bottom - o, 1.4f, g);
                    p.Line(b.X + o, b.Y + t + k * 19, b.X + o, b.Bottom - t - k * 7, 1.4f, g); p.Line(b.Right - o, b.Y + t + k * 5, b.Right - o, b.Bottom - t - k * 23, 1.4f, g);
                }
                p.Frame(b, a.Dark(0.72f), Math.Max(1, t * 0.1f));
                p.Frame(b.In(t * 0.9f), a.Dark(0.72f), Math.Max(1, t * 0.1f));
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    p.Rect(Of(x, y, t * 1.35f * sx, t * 1.35f * sy), new Paint(a2.Light(0.25f), a2.Dark(0.3f)), t * 0.14f, a2.Dark(0.7f), Math.Max(1, t * 0.08f));
                    p.Disc(x + t * 0.67f * sx, y + t * 0.67f * sy, t * 0.24f, new(a2.Light(0.7f), a2.Dark(0.2f)), a2.Dark(0.75f), Math.Max(1, t * 0.07f));
                }
                i = b.In(t * 1.0f);
                break;
            }
            case Edge.Stone:
            {
                p.Rect(new(b.X, b.Y, b.W, t), a.Dark(0.6f)); p.Rect(new(b.X, b.Bottom - t, b.W, t), a.Dark(0.6f));
                p.Rect(new(b.X, b.Y, t, b.H), a.Dark(0.6f)); p.Rect(new(b.Right - t, b.Y, t, b.H), a.Dark(0.6f));
                int n = 0;
                void Course(float from, float to, Func<float, float, Box> at)
                {
                    int count = Math.Max(1, (int)((to - from) / (t * 1.9f)));
                    float l = (to - from) / count;
                    for (int k = 0; k < count; k++, n++)
                    {
                        var s = at(from + k * l, l).In(Math.Max(1, t * 0.05f));
                        Ink ink = a.Mix(n * 7 % 5 < 2 ? a.Light(0.16f) : a.Dark(0.16f), n * 3 % 4 / 4f);
                        p.Rect(s, new(ink.Light(0.14f), ink.Dark(0.2f)), t * 0.14f, ink.Light(0.35f).Fade(0.4f), Math.Max(1, t * 0.05f));
                    }
                }
                Course(b.X, b.Right, (x, l) => new(x, b.Y, l, t));
                Course(b.X, b.Right, (x, l) => new(x, b.Bottom - t, l, t));
                Course(b.Y + t, b.Bottom - t, (y, l) => new(b.X, y, t, l));
                Course(b.Y + t, b.Bottom - t, (y, l) => new(b.Right - t, y, t, l));
                p.Frame(b.In(t - 1), a.Dark(0.8f), Math.Max(1.5f, t * 0.09f));
                break;
            }
            case Edge.Neon:
                r = Math.Max(d.Radius, 10 * size);
                p.Frame(b.Out(4 * size), a.Fade(0.12f), t * 1.7f, r + 4 * size);
                p.Frame(b, a.Fade(0.28f), t, r);
                p.Frame(b.In(t * 0.3f), a, t * 0.42f, r - t * 0.3f);
                p.Frame(b.In(t * 0.42f), a.Light(0.75f), Math.Max(1, t * 0.16f), r - t * 0.42f);
                r = Math.Max(0, r - t * 0.7f);
                break;
            case Edge.Tape:
            {
                Band(p, b, t, a);
                p.Frame(b, a.Dark(0.35f).Fade(0.5f), 1);
                p.Frame(i, a.Dark(0.5f).Fade(0.5f), 1);
                float w = Math.Min(96 * size, b.W * 0.34f), h = 30 * size;
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    if (sy < 0 && b.H < 160 * size)
                        continue;
                    float cx = x + sx * w * 0.2f, cy = y + sy * h * 0.35f;
                    p.Turn(sx * sy * -34, cx, cy);
                    p.Rect(new(cx - w / 2, cy - h / 2, w, h), a2.Fade(0.72f));
                    p.Rect(new(cx - w / 2, cy - h / 2, w, h * 0.3f), Ink.White.Fade(0.16f));
                    p.Unturn();
                }
                break;
            }
            case Edge.Film:
            {
                float h = 34 * size;
                p.Rect(new(b.X, b.Y, b.W, h), a); p.Rect(new(b.X, b.Bottom - h, b.W, h), a);
                p.Rect(new(b.X, b.Y + h, t, b.H - 2 * h), a); p.Rect(new(b.Right - t, b.Y + h, t, b.H - 2 * h), a);
                int n = Math.Max(2, (int)(b.W / (34 * size)));
                for (int k = 0; k < n; k++)
                {
                    float x = b.X + (k + 0.5f) * b.W / n;
                    p.Rect(new(x - 8 * size, b.Y + 9 * size, 16 * size, 16 * size), a2, 4 * size);
                    p.Rect(new(x - 8 * size, b.Bottom - 25 * size, 16 * size, 16 * size), a2, 4 * size);
                }
                break;
            }
            case Edge.Screen:
            {
                // (drawn as bands, so that nothing is over what it frames)
                r = t * 0.8f;
                Ink body = a;
                for (int k = 0; k < 6; k++)
                    p.Frame(b.In(t * k / 6), body.Mix(k < 3 ? body.Light(0.22f) : body.Dark(0.45f), Math.Abs(k - 2.5f) / 3), t / 6 + 1, t * 1.3f - t * k / 6);
                p.Frame(b.In(t * 0.94f), Ink.Black.Fade(0.85f), t * 0.14f, r);
                p.Disc(b.Right - t * 1.6f, b.Bottom - t * 0.5f, t * 0.16f, a2.Light(0.3f), a2.Dark(0.5f), 1);
                p.Glow(new(b.Right - t * 2.2f, b.Bottom - t * 1.1f, t * 1.2f, t * 1.2f), a2.Fade(0.6f));
                for (int k = 0; k < 5; k++)
                    p.Rect(new(b.X + t * 1.4f + k * t * 0.3f, b.Bottom - t * 0.68f, t * 0.12f, t * 0.36f), body.Dark(0.6f), t * 0.06f);
                break;
            }
            case Edge.Vines:
            {
                r = d.Radius;
                p.Frame(b.In(t * 0.35f), a.Dark(0.35f), t * 0.45f, r);
                p.Frame(b.In(t * 0.4f), a.Light(0.1f), t * 0.16f, r);
                int n = 0;
                void Along(float x1, float y1, float x2, float y2, float nx, float ny)
                {
                    float l = MathF.Abs(x2 - x1) + MathF.Abs(y2 - y1);
                    int count = Math.Max(2, (int)(l / (34 * size)));
                    for (int k = 1; k < count; k++, n++)
                    {
                        float f = (k + (n * 5 % 7 - 3) * 0.05f) / count, side = n % 2 == 0 ? 1 : -0.55f, big = (15 + n * 11 % 7) * size * (side > 0 ? 1 : 0.7f);
                        Leaf(p, x1 + (x2 - x1) * f, y1 + (y2 - y1) * f, nx * side + (x2 - x1) / l * 0.8f, ny * side + (y2 - y1) / l * 0.8f, big, n % 3 == 0 ? a.Light(0.22f) : a);
                    }
                }
                float m = t * 0.5f;
                Along(b.X, b.Y + m, b.Right, b.Y + m, 0, -1); Along(b.Right - m, b.Y, b.Right - m, b.Bottom, 1, 0);
                Along(b.Right, b.Bottom - m, b.X, b.Bottom - m, 0, 1); Along(b.X + m, b.Bottom, b.X + m, b.Y, -1, 0);
                foreach (var (x, y, sx, sy) in Four(b))
                    Flower(p, x + sx * m, y + sy * m, 11 * size, a2);
                break;
            }
            case Edge.Circuit:
            {
                float c = Math.Min(26 * size, Math.Min(b.W, b.H) * 0.2f), m = t * 0.5f, x1 = b.X + m, y1 = b.Y + m, x2 = b.Right - m, y2 = b.Bottom - m;
                p.Poly(Ink.None, a, t * 0.25f, x1 + c, y1, x2 - c, y1, x2, y1 + c, x2, y2 - c, x2 - c, y2, x1 + c, y2, x1, y2 - c, x1, y1 + c);
                for (int k = 0; k < 3; k++)
                {
                    float q = b.W * (0.2f + k * 0.11f);
                    p.Disc(x1 + q, y1, t * 0.34f, d.Back.Middle, a, t * 0.18f); p.Disc(x2 - q, y2, t * 0.34f, d.Back.Middle, a, t * 0.18f);
                }
                p.Rect(new(x2 - b.W * 0.3f, y1 - t * 0.28f, b.W * 0.14f, t * 0.56f), a2, t * 0.28f); p.Rect(new(x1 + b.W * 0.16f, y2 - t * 0.28f, b.W * 0.14f, t * 0.56f), a2, t * 0.28f);
                break;
            }
            case Edge.Leads:
            {
                int n = 0;
                Ink[] glass = d.Glass;
                void Panes(float from, float to, Func<float, float, Box> at, Way way)
                {
                    int count = Math.Max(2, (int)((to - from) / (t * 2.2f)));
                    float l = (to - from) / count;
                    for (int k = 0; k < count; k++, n++)
                    {
                        var ink = glass[n * 3 % glass.Length];
                        p.Rect(at(from + k * l, l), new(ink.Light(0.3f), ink.Dark(0.3f), way), 0, Ink.Black, Math.Max(1.5f, t * 0.12f));
                    }
                }
                Panes(b.X, b.Right, (x, l) => new(x, b.Y, l, t), Way.Across); Panes(b.X, b.Right, (x, l) => new(x, b.Bottom - t, l, t), Way.Across);
                Panes(b.Y + t, b.Bottom - t, (y, l) => new(b.X, y, t, l), Way.Across); Panes(b.Y + t, b.Bottom - t, (y, l) => new(b.Right - t, y, t, l), Way.Across);
                p.Frame(b, Ink.Black, t * 0.14f); p.Frame(b.In(t * 0.86f), Ink.Black, t * 0.16f);
                break;
            }
            case Edge.Ice:
                Sides(p, b, t, new(Ink.White, a), new(a.Light(0.4f), a.Dark(0.2f)), new(a.Light(0.7f), a, Way.Right), new(a.Light(0.5f), a.Dark(0.1f), Way.Right));
                p.Frame(b, a.Dark(0.45f), Math.Max(1, t * 0.12f)); p.Frame(b.In(t * 0.88f), a.Dark(0.35f), Math.Max(1, t * 0.12f));
                foreach (var (x, y, sx, sy) in Four(b))
                    for (int k = 0; k < 4; k++)
                    {
                        float l = (44 - k * 6) * size, w = 15 * size, an = (k * 30 + 2) * MathF.PI / 180, ux = MathF.Cos(an) * sx, uy = MathF.Sin(an) * sy, vx = -uy, vy = ux, ox = x - sx * 5 * size, oy = y - sy * 5 * size;
                        l *= k is 1 or 2 ? 0.62f : 1.1f;
                        p.Poly(new Paint(Ink.White.Fade(0.95f), a.Fade(0.9f)), a.Dark(0.5f), 1.4f * size, ox - vx * w / 2, oy - vy * w / 2, ox + ux * l * 0.7f - vx * w / 2, oy + uy * l * 0.7f - vy * w / 2, ox + ux * l, oy + uy * l,
                            ox + ux * l * 0.7f + vx * w / 2, oy + uy * l * 0.7f + vy * w / 2, ox + vx * w / 2, oy + vy * w / 2);
                    }
                break;
            case Edge.Steel:
            {
                Sides(p, b, t, new(a.Light(0.5f), a.Dark(0.15f)), new(a.Light(0.15f), a.Dark(0.45f)), new(a.Light(0.4f), a.Dark(0.2f), Way.Right), new(a.Light(0.2f), a.Dark(0.4f), Way.Right));
                p.Frame(b, a.Dark(0.75f), Math.Max(1, t * 0.1f)); p.Frame(b.In(t * 0.9f), a.Dark(0.75f), Math.Max(1, t * 0.1f));
                int nx = Math.Max(1, (int)(b.W / (150 * size))), ny = Math.Max(1, (int)(b.H / (150 * size)));
                for (int k = 0; k <= nx; k++) { Bolt(b.X + t / 2 + (b.W - t) * k / nx, b.Y + t / 2); Bolt(b.X + t / 2 + (b.W - t) * k / nx, b.Bottom - t / 2); }
                for (int k = 1; k < ny; k++) { Bolt(b.X + t / 2, b.Y + t / 2 + (b.H - t) * k / ny); Bolt(b.Right - t / 2, b.Y + t / 2 + (b.H - t) * k / ny); }
                void Bolt(float x, float y)
                {
                    p.Disc(x, y, t * 0.28f, new(a.Light(0.75f), a.Dark(0.4f)), a.Dark(0.75f), Math.Max(1, t * 0.07f));
                    p.Line(x - t * 0.13f, y - t * 0.1f, x + t * 0.13f, y + t * 0.1f, t * 0.08f, a.Dark(0.7f));
                }
                break;
            }
            case Edge.Bar:
                p.Rect(new(b.X, b.Y, t, b.H), new(a, a2));
                i = new(b.X + t, b.Y, b.W - t, b.H);
                break;
            case Edge.Cut:
            {
                float c = Math.Min(28 * size, Math.Min(b.W, b.H) * 0.25f), w = t * 0.5f, m = w / 2;
                p.Poly(Ink.None, a, w, b.X + m, b.Y + m, b.Right - c, b.Y + m, b.Right - m, b.Y + c, b.Right - m, b.Bottom - m, b.X + c, b.Bottom - m, b.X + m, b.Bottom - c);
                p.Rect(new(b.X, b.Y, Math.Min(90 * size, b.W * 0.3f), t), a2); p.Rect(new(b.Right - Math.Min(90 * size, b.W * 0.3f), b.Bottom - t, Math.Min(90 * size, b.W * 0.3f), t), a2);
                for (int k = 0; k < 3; k++)
                {
                    float x = b.Right - c - (k + 1) * 15 * size, y = b.Y - 3 * size;
                    p.Poly(k == 0 ? a2 : a, x, y + t * 1.5f, x + 6 * size, y, x + 12 * size, y, x + 6 * size, y + t * 1.5f);
                }
                break;
            }
            case Edge.Stitch:
                r = Math.Max(d.Radius, 10 * size);
                for (int k = 0; k < 4; k++)
                    p.Frame(b.In(t * k / 4), a.Mix(k is 1 or 2 ? a.Light(0.12f) : a.Dark(0.28f), 0.9f), t / 4 + 1, r + t - t * k / 4);
                foreach (var (x1, y1, x2, y2) in new[] { (b.X + r + t, b.Y + t / 2, b.Right - r - t, b.Y + t / 2), (b.Right - t / 2, b.Y + r + t, b.Right - t / 2, b.Bottom - r - t),
                    (b.Right - r - t, b.Bottom - t / 2, b.X + r + t, b.Bottom - t / 2), (b.X + t / 2, b.Bottom - r - t, b.X + t / 2, b.Y + r + t) })
                    p.Line(x1, y1, x2, y2, Math.Max(1.5f, t * 0.13f), a2, true);
                break;
            case Edge.Comic:
                p.Rect(new(b.X + 12 * size, b.Bottom, b.W, 12 * size), a); p.Rect(new(b.Right, b.Y + 12 * size, 12 * size, b.H), a);
                p.Frame(b, a, t);
                break;
            case Edge.Bevel:
            {
                float u = t / 4;
                Band(p, b, t, a);
                p.Rect(new(b.X, b.Y, b.W, u), a.Light(0.9f)); p.Rect(new(b.X, b.Y, u, b.H), a.Light(0.9f));
                p.Rect(new(b.X, b.Bottom - u, b.W, u), a.Dark(0.75f)); p.Rect(new(b.Right - u, b.Y, u, b.H), a.Dark(0.75f));
                p.Rect(new(i.X - u, i.Y - u, i.W + 2 * u, u), a.Dark(0.5f)); p.Rect(new(i.X - u, i.Y - u, u, i.H + 2 * u), a.Dark(0.5f));
                p.Rect(new(i.X - u, i.Bottom, i.W + 2 * u, u), a.Light(0.9f)); p.Rect(new(i.Right, i.Y - u, u, i.H + 2 * u), a.Light(0.9f));
                break;
            }
            case Edge.Stars:
            {
                p.Frame(b.In(t * 0.45f), a.Fade(0.65f), Math.Max(1, t * 0.13f), d.Radius);
                r = d.Radius;
                int nx = Math.Max(2, (int)(b.W / (120 * size))), ny = Math.Max(2, (int)(b.H / (120 * size)));
                for (int k = 0; k <= nx; k++) { Star(p, b.X + t / 2 + (b.W - t) * k / nx, b.Y + t / 2, k % 2 == 0 ? t : t * 0.55f, a2); Star(p, b.X + t / 2 + (b.W - t) * k / nx, b.Bottom - t / 2, k % 2 == 0 ? t : t * 0.55f, a2); }
                for (int k = 1; k < ny; k++) { Star(p, b.X + t / 2, b.Y + t / 2 + (b.H - t) * k / ny, t * 0.55f, a2); Star(p, b.Right - t / 2, b.Y + t / 2 + (b.H - t) * k / ny, t * 0.55f, a2); }
                break;
            }
            case Edge.Rope:
            {
                Band(p, b, t, a.Dark(0.5f));
                void Twist(float from, float to, Func<float, float, (float, float)> at, float lean)
                {
                    int count = Math.Max(1, (int)((to - from) / (t * 0.85f)));
                    float l = (to - from) / count;
                    for (int k = 0; k < count; k++)
                    {
                        float o = from + k * l;
                        var (x1, y1) = at(o, 0.08f); var (x2, y2) = at(o + l * 0.86f, 0.08f); var (x3, y3) = at(o + l * (0.86f + lean), 0.92f); var (x4, y4) = at(o + l * lean, 0.92f);
                        p.Poly(new Paint(a.Light(0.3f), a.Dark(0.12f)), x1, y1, x2, y2, x3, y3, x4, y4);
                    }
                }
                Twist(b.X, b.Right - t * 0.5f, (o, s) => (o, b.Y + s * t), 0.5f); Twist(b.X, b.Right - t * 0.5f, (o, s) => (o, b.Bottom - t + s * t), 0.5f);
                Twist(b.Y, b.Bottom - t * 0.5f, (o, s) => (b.X + s * t, o), 0.5f); Twist(b.Y, b.Bottom - t * 0.5f, (o, s) => (b.Right - t + s * t, o), 0.5f);
                foreach (var (x, y, sx, sy) in Four(b))
                {
                    p.Disc(x + sx * t / 2, y + sy * t / 2, t * 0.82f, new(a.Light(0.35f), a.Dark(0.25f)), a.Dark(0.6f), Math.Max(1, t * 0.1f));
                    p.Ring(x + sx * t / 2, y + sy * t / 2, t * 0.45f, t * 0.1f, a.Dark(0.45f));
                }
                break;
            }
            case Edge.Bubble:
                r = 30 * size;
                p.Frame(b, a, t, r);
                p.Frame(b.In(t * 0.2f), a.Light(0.5f), t * 0.22f, r - t * 0.2f);
                r -= t;
                break;
        }
        return (i, Math.Max(0, r));
    }

    private static Box Of(float x, float y, float w, float h) => new(Math.Min(x, x + w), Math.Min(y, y + h), Math.Abs(w), Math.Abs(h));

    private static IEnumerable<(float X, float Y, int Sx, int Sy)> Four(Box b) => [(b.X, b.Y, 1, 1), (b.Right, b.Y, -1, 1), (b.Right, b.Bottom, -1, -1), (b.X, b.Bottom, 1, -1)];

    private static void Band(Pen p, Box b, float t, Ink ink)
    {
        p.Rect(new(b.X, b.Y, b.W, t), ink); p.Rect(new(b.X, b.Bottom - t, b.W, t), ink);
        p.Rect(new(b.X, b.Y + t, t, b.H - 2 * t), ink); p.Rect(new(b.Right - t, b.Y + t, t, b.H - 2 * t), ink);
    }

    // The four sides, cut slantwise at the corners.
    private static void Sides(Pen p, Box b, float t, Paint top, Paint bottom, Paint left, Paint right)
    {
        p.Poly(top, b.X, b.Y, b.Right, b.Y, b.Right - t, b.Y + t, b.X + t, b.Y + t);
        p.Poly(bottom, b.X + t, b.Bottom - t, b.Right - t, b.Bottom - t, b.Right, b.Bottom, b.X, b.Bottom);
        p.Poly(left, b.X, b.Y, b.X + t, b.Y + t, b.X + t, b.Bottom - t, b.X, b.Bottom);
        p.Poly(right, b.Right, b.Y, b.Right, b.Bottom, b.Right - t, b.Bottom - t, b.Right - t, b.Y + t);
    }

    public static void Diamond(Pen p, float cx, float cy, float r, Paint fill, Ink line = default, float width = 0) => p.Poly(fill, line, width, cx, cy - r, cx + r, cy, cx, cy + r, cx - r, cy);

    public static void Star(Pen p, float cx, float cy, float r, Paint fill)
    {
        float q = r * 0.26f;
        p.Poly(fill, cx, cy - r, cx + q, cy - q, cx + r, cy, cx + q, cy + q, cx, cy + r, cx - q, cy + q, cx - r, cy, cx - q, cy - q);
    }

    private static void Leaf(Pen p, float x, float y, float dx, float dy, float l, Ink ink)
    {
        float n = MathF.Sqrt(dx * dx + dy * dy);
        (dx, dy) = (dx / n, dy / n);
        float w = l * 0.34f, nx = -dy, ny = dx;
        p.Poly(new Paint(ink.Light(0.16f), ink.Dark(0.2f)), ink.Dark(0.55f), Math.Max(1, l * 0.07f), x, y, x + dx * l * 0.35f + nx * w, y + dy * l * 0.35f + ny * w, x + dx * l * 0.7f + nx * w * 0.75f, y + dy * l * 0.7f + ny * w * 0.75f,
            x + dx * l, y + dy * l, x + dx * l * 0.7f - nx * w * 0.75f, y + dy * l * 0.7f - ny * w * 0.75f, x + dx * l * 0.35f - nx * w, y + dy * l * 0.35f - ny * w);
        p.Line(x, y, x + dx * l * 0.8f, y + dy * l * 0.8f, Math.Max(1, l * 0.06f), ink.Dark(0.5f));
    }

    private static void Flower(Pen p, float x, float y, float r, Ink ink)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = k * MathF.Tau / 5 - MathF.PI / 2;
            p.Disc(x + MathF.Cos(a) * r * 0.62f, y + MathF.Sin(a) * r * 0.62f, r * 0.52f, new(ink.Light(0.3f), ink), ink.Dark(0.5f), Math.Max(1, r * 0.1f));
        }
        p.Disc(x, y, r * 0.36f, 0xF8D048, ink.Dark(0.5f), Math.Max(1, r * 0.1f));
    }
}
