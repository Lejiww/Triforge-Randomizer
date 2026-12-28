namespace Randomizer.Looks;

/// <summary>How a seed's colors are drawn (Archipelago's names of them).</summary>
internal enum ColorMode { Default, Good, Classic, Dizzy, Sick, Puke, Grayscale, Negative, Blackout }

/// <summary>
/// The colors of the game's scenery drawn again by a seed. A color always becomes the same one within what is drawn together,
/// so that what goes together in the game still does (the grass of an area, of the next one and of the ground behind), and,
/// but for the modes that say otherwise, it stays as light or as dark as it was: paths, walls and water are read as before.
/// The drawing is this mod's own: only the names of the modes are the randomizers'.
/// </summary>
internal sealed class ColorShuffle
{
    private const int Turns = 8;   // the hues drawn around the wheel; between two of them, a hue turns by a bit of each

    private readonly ColorMode _mode;
    private readonly int _seed;
    private readonly float[] _turn = new float[Turns], _strength = new float[Turns];
    private readonly float _tint, _spin;

    /// <param name="what">What is drawn together: its own draw for each ("dungeon 3").</param>
    public ColorShuffle(ColorMode mode, string hash, string what)
    {
        _mode = mode;
        _seed = (int)new Prando(hash + " " + what).Next(0, int.MaxValue - 1);
        var random = new Random(_seed);
        float all = random.NextSingle() * 360;
        for (int i = 0; i < Turns; i++)
        {
            _turn[i] = mode == ColorMode.Classic ? all : random.NextSingle() * 360;
            _strength[i] = mode == ColorMode.Classic ? 1 : 0.8f + random.NextSingle() * 0.5f;
        }
        _tint = random.NextSingle() * 360;
        _spin = 200 + random.NextSingle() * 320;
    }

    /// <summary>A color (0xAABBGGRR) as the seed has it.</summary>
    public uint Of(uint color)
    {
        if (_mode == ColorMode.Default)
            return color;
        float r = (color & 0xff) / 255f, g = (color >> 8 & 0xff) / 255f, b = (color >> 16 & 0xff) / 255f;
        if (_mode == ColorMode.Blackout)
            return color & 0xff000000;
        if (_mode == ColorMode.Negative)
            return Made(color, 1 - r, 1 - g, 1 - b);
        float light = 0.299f * r + 0.587f * g + 0.114f * b;
        if (_mode == ColorMode.Grayscale)
            return Made(color, light, light, light);
        // its hue and how strong it is, apart from its light
        float x = r - (g + b) / 2, y = (g - b) * 0.8660254f, strength = MathF.Sqrt(x * x + y * y), hue = MathF.Atan2(y, x) * 180 / MathF.PI;
        if (hue < 0)
            hue += 360;
        switch (_mode)
        {
            case ColorMode.Sick:
                (hue, strength) = (70 + 50 * MathF.Sin(hue * MathF.PI / 180), 0.12f + strength * 0.55f);
                break;
            case ColorMode.Dizzy:
                hue += _tint + light * _spin;
                strength = 0.1f + strength;
                break;
            case ColorMode.Puke:
                var own = new Random(unchecked(_seed * 31 + (int)(color & 0xf8f8f8)));
                (hue, strength) = (own.NextSingle() * 360, 0.35f + own.NextSingle() * 0.4f);
                break;
            default:
                float at = hue / 360 * Turns, part = at - MathF.Floor(at);
                int one = (int)at % Turns, two = (one + 1) % Turns;
                float apart = _turn[two] - _turn[one];
                apart -= 360 * MathF.Round(apart / 360);
                hue += _turn[one] + apart * part;
                strength *= _strength[one] * (1 - part) + _strength[two] * part;
                break;
        }
        return Lit(color, hue, strength, light);
    }

    // The color of this hue, as light as asked: less strong when the screen has none so strong.
    private static uint Lit(uint was, float hue, float strength, float light)
    {
        float a = hue * MathF.PI / 180, x = MathF.Cos(a), y = MathF.Sin(a) / 0.8660254f;
        // r - (g+b)/2 = x, g - b = y, of light 0
        float r = x * (1 - 0.299f) - y * (0.587f - 0.114f) / 2, g = r - x + y / 2, b = r - x - y / 2;
        float most = strength;
        foreach (float c in new[] { r, g, b })
            most = MathF.Min(most, c > 0.0001f ? (1 - light) / c : c < -0.0001f ? -light / c : most);
        return Made(was, light + r * most, light + g * most, light + b * most);
    }

    private static uint Made(uint was, float r, float g, float b) => was & 0xff000000 | Byte(b) << 16 | Byte(g) << 8 | Byte(r);

    private static uint Byte(float v) => (uint)Math.Clamp((int)MathF.Round(v * 255), 0, 255);
}
