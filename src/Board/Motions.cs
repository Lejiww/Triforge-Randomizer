namespace Randomizer.Board;

/// <summary>What the case of an item does as it is found.</summary>
internal enum Motion { None, Bounce, Flash, Halo, Sparks, Shine }

/// <summary>Draws the moment an item is found: a second and a half, from 0 to 1.</summary>
internal static class Motions
{
    /// <summary>How long it lasts, in seconds.</summary>
    public const float Lasts = 1.5f;

    public static string Name(Motion motion) => motion switch
    {
        Motion.None => "None", Motion.Bounce => "Bounce", Motion.Flash => "Flash", Motion.Halo => "Halo", Motion.Sparks => "Sparks", _ => "Shine",
    };

    public static string About(Motion motion) => motion switch
    {
        Motion.None => "The case lights up, and that is all.", Motion.Bounce => "It grows and comes back.", Motion.Flash => "It blinks white.", Motion.Halo => "A circle of light spreads round it.",
        Motion.Sparks => "Sparks fly out of it.", _ => "A light goes across it.",
    };

    /// <summary>Under the case; returns the place of the case just then.</summary>
    public static Box Before(Pen p, Box b, Motion motion, Design d, float t)
    {
        float left = 1 - t;
        switch (motion)
        {
            case Motion.Bounce:
                float big = MathF.Exp(-3.2f * t) * MathF.Cos(t * 15);
                p.Glow(b.Out(b.H * 0.7f), d.Accent.Fade(0.7f * left));
                return b.Out(b.H * 0.26f * big);
            case Motion.Halo:
                p.Glow(b.Out(b.H * 0.9f), d.Accent.Fade(0.8f * left));
                break;
        }
        return b;
    }

    /// <summary>Over it.</summary>
    public static void After(Pen p, Box b, Motion motion, Design d, float t)
    {
        float left = 1 - t, r = b.H / 2;
        switch (motion)
        {
            case Motion.Flash:
                p.Rect(b, Ink.White.Fade(0.85f * left * (0.5f + 0.5f * MathF.Cos(t * 31))), Math.Min(d.Radius, r));
                break;
            case Motion.Halo:
                for (int i = 0; i < 2; i++)
                    if (t * 1.5f - i * 0.35f is > 0 and < 1 and var at)
                        p.Ring(b.Cx, b.Cy, r * (0.8f + 1.1f * at), Math.Max(1, r * 0.16f * (1 - at)), d.Accent.Light(0.3f).Fade(1 - at));
                break;
            case Motion.Sparks:
                for (int i = 0; i < 12; i++)
                {
                    float turn = (i + (i % 3) * 0.2f) / 12 * MathF.Tau, far = r * (0.6f + (1.5f + i % 3 * 0.35f) * (1 - left * left)), size = r * 0.2f * left * (i % 2 == 0 ? 1 : 0.7f);
                    if (size > 0.5f)
                        Edges.Star(p, b.Cx + MathF.Cos(turn) * far, b.Cy + MathF.Sin(turn) * far, size, i % 2 == 0 ? d.Accent.Light(0.4f) : Ink.White);
                }
                break;
            case Motion.Shine when t < 0.6f:
                float x = b.X - b.W * 0.5f + b.W * 2 * t / 0.6f, w = b.W * 0.3f;
                p.Clip(b, Math.Min(d.Radius, r));
                p.Poly(Ink.White.Fade(0.6f), x, b.Bottom, x + w * 0.9f, b.Y, x + w * 1.9f, b.Y, x + w, b.Bottom);
                p.Unclip();
                break;
        }
    }
}
