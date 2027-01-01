namespace Randomizer.Board;

/// <summary>A color.</summary>
internal readonly record struct Ink(byte R, byte G, byte B, byte A = 255)
{
    public static readonly Ink Black = new(0, 0, 0), White = new(255, 255, 255), None = new(0, 0, 0, 0);

    public static implicit operator Ink(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    public Ink Fade(float a) => this with { A = (byte)Math.Clamp(A * a, 0, 255) };

    public Ink Mix(Ink to, float t) => new(One(R, to.R, t), One(G, to.G, t), One(B, to.B, t), One(A, to.A, t));
    public Ink Light(float t) => Mix(White with { A = A }, t);
    public Ink Dark(float t) => Mix(Black with { A = A }, t);

    private static byte One(byte a, byte b, float t) => (byte)Math.Clamp(a + (b - a) * t, 0, 255);

    /// <summary>How light it looks, 0 to 1.</summary>
    public float Luma => Part(R) * 0.2126f + Part(G) * 0.7152f + Part(B) * 0.0722f;

    private static float Part(byte v) => MathF.Pow(v / 255f, 2.2f);

    /// <summary>How well one is read on the other (1 to 21).</summary>
    public float Against(Ink other) => (Math.Max(Luma, other.Luma) + 0.05f) / (Math.Min(Luma, other.Luma) + 0.05f);

    /// <summary>The same turned round the wheel of colors, as strong and as light as another asks.</summary>
    public Ink Hue(Ink like)
    {
        var (_, s, l) = Parts;
        var (h, s2, _) = like.Parts;
        return From(h, s < 0.06f ? s : Math.Max(s, s2 * 0.5f), l) with { A = A };
    }

    public (float H, float S, float L) Parts
    {
        get
        {
            float r = R / 255f, g = G / 255f, b = B / 255f, max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min, l = (max + min) / 2;
            if (d < 0.001f)
                return (0, 0, l);
            float h = max == r ? (g - b) / d + (g < b ? 6 : 0) : max == g ? (b - r) / d + 2 : (r - g) / d + 4;
            return (h / 6, l > 0.5f ? d / (2 - max - min) : d / (max + min), l);
        }
    }

    public static Ink From(float h, float s, float l)
    {
        float q = l < 0.5f ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
        return new(To(h + 1 / 3f), To(h), To(h - 1 / 3f));
        byte To(float t)
        {
            t -= MathF.Floor(t);
            return (byte)Math.Clamp(255 * (t < 1 / 6f ? p + (q - p) * 6 * t : t < 0.5f ? q : t < 2 / 3f ? p + (q - p) * (2 / 3f - t) * 6 : p), 0, 255);
        }
    }

    public override string ToString() => A == 255 ? $"#{R:x2}{G:x2}{B:x2}" : $"#{R:x2}{G:x2}{B:x2}{A:x2}";
}

/// <summary>What a shape is filled with: a color, or two from one side to the other.</summary>
internal readonly record struct Paint(Ink From, Ink To, Way Way = Way.Down)
{
    public static implicit operator Paint(Ink ink) => new(ink, ink);
    public static implicit operator Paint(int rgb) => (Ink)rgb;
    public bool Flat => From == To;
    public Paint Fade(float a) => this with { From = From.Fade(a), To = To.Fade(a) };
    public Paint Each(Func<Ink, Ink> change) => this with { From = change(From), To = change(To) };
    public Ink Middle => From.Mix(To, 0.5f);
}

internal enum Way { Down, Right, Across }

/// <summary>A place in a scene.</summary>
internal readonly record struct Box(float X, float Y, float W, float H)
{
    public float Right => X + W;
    public float Bottom => Y + H;
    public float Cx => X + W / 2;
    public float Cy => Y + H / 2;
    public Box In(float by) => In(by, by);
    public Box In(float x, float y) => new(X + x, Y + y, Math.Max(0, W - 2 * x), Math.Max(0, H - 2 * y));
    public Box Out(float by) => In(-by, -by);
    public Box Move(float x, float y) => this with { X = X + x, Y = Y + y };
    public (Box, Box) Top(float h, float gap = 0) => (this with { H = h }, new(X, Y + h + gap, W, Math.Max(0, H - h - gap)));
    public (Box, Box) Left(float w, float gap = 0) => (this with { W = w }, new(X + w + gap, Y, Math.Max(0, W - w - gap), H));
    public Box Row(int i, int of, float gap = 0) => new(X, Y + i * ((H - gap * (of - 1)) / of + gap), W, (H - gap * (of - 1)) / of);
    public Box Column(int i, int of, float gap = 0) => new(X + i * ((W - gap * (of - 1)) / of + gap), Y, (W - gap * (of - 1)) / of, H);

    /// <summary>The largest of a shape (its width for 1 of height) in the middle of it.</summary>
    public Box Fit(float shape)
    {
        float w = Math.Min(W, H * shape), h = w / shape;
        return new(Cx - w / 2, Cy - h / 2, w, h);
    }

    /// <summary>The square in its middle.</summary>
    public Box Square => Fit(1);
    public Box Round => new(MathF.Round(X), MathF.Round(Y), MathF.Round(W), MathF.Round(H));
}
