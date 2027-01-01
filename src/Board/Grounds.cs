namespace Randomizer.Board;

/// <summary>What is behind everything: the ground's color, its pattern and its scenery.</summary>
internal static class Grounds
{
    public static void Draw(Pen p, Box b, Design d)
    {
        if (d.Clear)
            return;
        p.Rect(b, d.Back);
        if (d.Light.A > 0)
            p.Glow(new(b.X - b.W * 0.15f, b.Y - b.H * 0.75f, b.W * 1.3f, b.H * 1.5f), d.Light);
        if (d.Pattern != null && d.Scenery is not (Scenery.Rays or Scenery.Horizon))
            p.Pattern(d.Pattern, b, d.PatternInk, d.PatternSize);
        p.Clip(b);
        Scene(p, b, d.Scenery, d.SceneryInk, d);
        p.Unclip();
        if (d.Pattern != null && d.Scenery is Scenery.Rays or Scenery.Horizon)
            p.Pattern(d.Pattern ?? "stars", d.Scenery == Scenery.Horizon ? b with { H = b.H * 0.6f } : b, d.PatternInk, d.PatternSize);
    }

    private static void Scene(Pen p, Box b, Scenery scenery, Ink ink, Design d)
    {
        var dice = new Random(12);
        float R(float from, float to) => from + dice.NextSingle() * (to - from);
        switch (scenery)
        {
            case Scenery.Rays:
            {
                float cx = b.Cx, cy = b.Cy, l = b.W + b.H;
                for (int k = 0; k < 18; k++)
                {
                    float a = k * MathF.Tau / 18, e = a + MathF.Tau / 36;
                    p.Poly(ink, cx, cy, cx + MathF.Cos(a) * l, cy + MathF.Sin(a) * l, cx + MathF.Cos(e) * l, cy + MathF.Sin(e) * l);
                }
                break;
            }
            case Scenery.Horizon:
            {
                float y = b.Y + b.H * 0.6f, r = b.H * 0.3f;
                p.Glow(new(b.Cx - r * 2, y - r * 2.4f, r * 4, r * 4), ink.Fade(0.5f));
                p.Clip(new(b.X, b.Y, b.W, y - b.Y));
                p.Disc(b.Cx, y - r * 0.35f, r, new(0xFFE060, 0xFF4090));
                for (int k = 0; k < 6; k++)
                    p.Rect(new(b.Cx - r, y - r * (0.08f + k * 0.17f), 2 * r, r * (0.075f - k * 0.009f)), d.Back.From.Mix(d.Back.To, 0.5f));
                p.Unclip();
                p.Rect(new(b.X, y, b.W, b.Bottom - y), new Paint(0x3C0C68, 0x0C0220));
                p.Line(b.X, y, b.Right, y, 4, ink);
                for (int k = 1; k < 9; k++)
                    p.Line(b.X, y + (b.Bottom - y) * k * k / 64f, b.Right, y + (b.Bottom - y) * k * k / 64f, 2.5f, ink.Fade(0.3f + k * 0.07f));
                for (int k = -14; k <= 14; k++)
                    p.Line(b.Cx + k * b.W * 0.028f, y, b.Cx + k * b.W * 0.15f, b.Bottom, 2.5f, ink.Fade(0.6f));
                break;
            }
            case Scenery.Forest:
                for (int deep = 0; deep < 3; deep++)
                {
                    var tone = ink.Fade(0.45f + deep * 0.3f);
                    int n = 15 - deep * 3;
                    float foot = b.Bottom + 10 - (2 - deep) * b.H * 0.05f;
                    for (int k = 0; k <= n; k++)
                    {
                        float x = b.X + (k + R(-0.3f, 0.3f)) * b.W / n, h = b.H * R(0.28f, 0.5f) * (0.75f + deep * 0.2f), w = h * 0.34f;
                        p.Rect(new(x - w * 0.07f, foot - h * 0.3f, w * 0.14f, h * 0.3f), tone);
                        for (int s = 0; s < 3; s++)
                            p.Poly(tone, x, foot - h + s * h * 0.2f, x + w * (0.24f + s * 0.13f), foot - h * 0.66f + s * h * 0.23f, x - w * (0.24f + s * 0.13f), foot - h * 0.66f + s * h * 0.23f);
                    }
                }
                for (int k = 0; k < 4; k++)
                {
                    float x = b.X + b.W * (0.1f + k * 0.24f);
                    p.Poly(new Paint(d.Light.Fade(0.35f), d.Light.Fade(0)), x, b.Y, x + b.W * 0.07f, b.Y, x + b.W * 0.17f, b.Bottom, x + b.W * 0.02f, b.Bottom);
                }
                break;
            case Scenery.Peaks or Scenery.Dunes:
                for (int deep = 0; deep < 3; deep++)
                {
                    var points = new List<float> { b.X, b.Bottom };
                    float foot = b.Bottom - b.H * (0.3f - deep * 0.11f);
                    int n = scenery == Scenery.Dunes ? 48 : 12 + deep * 3;
                    for (int k = 0; k <= n; k++)
                    {
                        points.Add(b.X + k * b.W / n);
                        points.Add(scenery == Scenery.Dunes ? foot - b.H * (0.05f * MathF.Sin(k * 0.24f + deep * 2.1f) + 0.03f * MathF.Sin(k * 0.52f + deep)) : foot - b.H * (k % 2 == 0 ? R(0.02f, 0.08f) : R(0.14f, 0.28f)));
                    }
                    points.Add(b.Right);
                    points.Add(b.Bottom);
                    p.Poly(ink.Fade(0.4f + deep * 0.25f), points.ToArray());
                }
                if (scenery == Scenery.Dunes)
                    p.Disc(b.X + b.W * 0.8f, b.Y + b.H * 0.2f, b.H * 0.09f, new Paint(0xFFFBE0, 0xFFE08C));
                break;
            case Scenery.Night:
                p.Glow(new(b.X + b.W * 0.66f, b.Y - b.H * 0.16f, b.H * 0.7f, b.H * 0.7f), new Ink(0xFF, 0xF8, 0xD8, 90));
                p.Disc(b.X + b.W * 0.66f + b.H * 0.35f, b.Y + b.H * 0.19f, b.H * 0.09f, new Paint(0xFFFCEC, 0xE8DCB0));
                foreach (var (x, y, r) in new[] { (-0.03f, -0.02f, 0.02f), (0.035f, 0.03f, 0.014f), (0.01f, -0.045f, 0.01f) })
                    p.Disc(b.X + b.W * 0.66f + b.H * (0.35f + x), b.Y + b.H * (0.19f + y), b.H * r, new Ink(0xC0, 0xB0, 0x80, 110));
                Scene(p, b with { Y = b.Y + b.H * 0.14f }, Scenery.Peaks, ink, d);
                break;
            case Scenery.Sea:
                break;
            case Scenery.Bubbles:
                for (int k = 0; k < 34; k++)
                {
                    float r = R(6, 34), x = R(b.X, b.Right), y = R(b.Y, b.Bottom);
                    p.Disc(x, y, r, ink.Fade(0.25f), ink, 2);
                    p.Disc(x - r * 0.35f, y - r * 0.35f, r * 0.2f, ink);
                }
                break;
            case Scenery.Embers:
                p.Glow(new(b.X - b.W * 0.1f, b.Bottom - b.H * 0.4f, b.W * 1.2f, b.H * 0.8f), ink.Fade(0.6f));
                for (int k = 0; k < 90; k++)
                {
                    float y = MathF.Pow(dice.NextSingle(), 0.6f), r = R(1.5f, 5.5f);
                    p.Disc(R(b.X, b.Right), b.Y + y * b.H, r, ink.Mix(0xFFE080, dice.NextSingle() * 0.6f).Fade(R(0.35f, 1)));
                }
                break;
            case Scenery.Snow:
                for (int k = 0; k < 110; k++)
                    p.Disc(R(b.X, b.Right), R(b.Y, b.Bottom), R(1.5f, 6.5f), ink.Fade(R(0.3f, 0.95f)));
                for (int k = 0; k < 9; k++)
                    p.Disc(b.X + k * b.W / 8, b.Bottom + b.H * 0.06f, b.W * R(0.08f, 0.11f), ink with { A = 235 });
                break;
            case Scenery.Castle:
            {
                float foot = b.Bottom, u = b.W / 60;
                p.Rect(new(b.X, foot - 7 * u, b.W, 7 * u), ink);
                for (int k = 0; k < 9; k++)
                {
                    float x = b.X + b.W * (0.02f + k * 0.118f), h = (10 + (k * 7 + 3) % 5 * 2.2f + (k == 4 ? 7 : 0)) * u, w = (k == 4 ? 6 : 3.4f) * u;
                    p.Rect(new(x, foot - h, w, h), ink);
                    if (k % 2 == 0)
                        p.Poly(ink, x - u * 0.6f, foot - h, x + w / 2, foot - h - w * 1.3f, x + w + u * 0.6f, foot - h);
                    else
                        for (int q = 0; q < 3; q++)
                            p.Rect(new(x + q * w * 0.38f, foot - h - u * 0.8f, w * 0.24f, u * 0.9f), ink);
                    p.Rect(new(x + w * 0.4f, foot - h + u * 1.6f, w * 0.2f, u * 1.3f), d.Accent.Fade(0.75f), u * 0.3f);
                }
                break;
            }
            case Scenery.Slashes:
                for (int k = 0; k < 7; k++)
                {
                    float x = b.X + b.W * (k * 0.17f - 0.1f), w = b.W * (k % 3 == 0 ? 0.07f : 0.02f);
                    p.Poly(ink.Fade(k % 2 == 0 ? 1 : 0.5f), x + b.H * 0.4f, b.Y, x + b.H * 0.4f + w, b.Y, x + w, b.Bottom, x, b.Bottom);
                }
                break;
            case Scenery.Curtain:
                for (int k = 0; k < 16; k++)
                {
                    float w = b.W / 16;
                    p.Rect(new(b.X + k * w, b.Y, w * 0.5f, b.H), new Paint(ink.Fade(0), ink, Way.Right));
                    p.Rect(new(b.X + (k + 0.5f) * w, b.Y, w * 0.5f, b.H), new Paint(ink, ink.Fade(0), Way.Right));
                }
                break;
            case Scenery.Torches:
                foreach (float x in new[] { 0.02f, 0.98f })
                    for (int k = 0; k < 2; k++)
                        p.Glow(new(b.X + b.W * x - b.H * 0.5f, b.Y + b.H * (0.02f + k * 0.5f) - b.H * 0.25f, b.H, b.H), ink);
                break;
        }
    }
}
