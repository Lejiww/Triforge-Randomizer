namespace Randomizer.Board;

/// <summary>The patterns of the designs' grounds: small squares repeated, made here, in one color (how strong it is at each pixel).</summary>
internal static class Patterns
{
    public static readonly string[] Names =
        ["dots", "grid", "lines", "checks", "bricks", "planks", "scales", "stars", "paper", "hexes", "triangles", "waves", "circuit", "scan", "damask", "halftone", "leaves", "snow", "carbon", "ruled", "diamonds"];

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int Side, byte[] Strength)> s_made = new();

    public static (int Side, byte[] Strength) Of(string name) => s_made.GetOrAdd(name, Make);

    private static (int, byte[]) Make(string name)
    {
        int n = name switch { "stars" or "paper" or "snow" or "leaves" or "circuit" => 128, "damask" => 96, "planks" or "bricks" or "triangles" => 64, "hexes" => 84, "halftone" => 16, "scan" => 4, "carbon" => 8, "ruled" => 36, _ => 32 };
        var to = new byte[n * n];
        var dice = new Random(name.Length * 7919 + name[0]);
        float half = n / 2f;
        switch (name)
        {
            case "dots": Each((x, y) => Soft(1.9f - Far(x, y, half, half))); break;
            case "grid": Each((x, y) => x < 1 || y < 1 ? 1 : 0); break;
            case "lines": Each((x, y) => Soft(3.4f - Math.Abs(((x + y) % n + n) % n - half) * 0.7f)); break;
            case "checks": Each((x, y) => x < half == y < half ? 1 : 0); break;
            case "diamonds": Each((x, y) => Soft(half * 0.62f - Math.Abs(x - half) - Math.Abs(y - half)) * 0.9f); break;
            case "scan": Each((x, y) => y < 2 ? 1 : 0); break;
            case "ruled": Each((x, y) => y < 2 ? 1 : 0); break;
            case "carbon": Each((x, y) => (x / 4 + y / 4) % 2 == 0 ? y % 4 / 4f : 1 - y % 4 / 4f); break;
            case "halftone": Each((x, y) => Soft(5f - Far(x, y, half, half))); break;
            case "bricks": Each((x, y) => y % 32 < 2 || (x + (y / 32) * 32) % 64 < 2 ? 1 : y % 32 < 5 ? 0.25f : 0); break;
            case "planks":
                var grain = Enumerable.Range(0, n).Select(_ => dice.NextSingle() * 0.28f).ToArray();
                Each((x, y) => y % 32 < 2 || y < 32 && x is >= 20 and < 22 || y >= 32 && x is >= 48 and < 50 ? 1 : grain[(y + (int)(2 * MathF.Sin(x * MathF.Tau / n))  + n) % n]);
                break;
            case "scales":
                Each((x, y) =>
                {
                    float r1 = Far(x, y, half, 0), r2 = Math.Min(Far(x, y, 0, half), Far(x, y, n, half)), edge = half;
                    float a = Soft(1.6f - Math.Abs(r1 - edge)), b = Soft(1.6f - Math.Abs(r2 - edge));
                    return y < half ? a : r1 < edge ? 0 : b;
                });
                break;
            case "waves": Each((x, y) => Soft(1.7f - Math.Abs(y - half - 5 * MathF.Sin(x * MathF.Tau / n)))); break;
            case "hexes":
                Each((x, y) =>
                {
                    float best = 99, next = 99;
                    for (int i = -1; i <= 3; i++)
                        for (int j = -1; j <= 3; j++)
                        {
                            float d = Far(x, y * 1.1547f, (i + (j & 1) * 0.5f) * n / 2, j * n * 1.1547f / 4 * 1f);
                            if (d < best) (best, next) = (d, best);
                            else if (d < next) next = d;
                        }
                    return Soft(1.8f - (next - best) * 0.8f);
                });
                break;
            case "triangles":
                Each((x, y) =>
                {
                    float w = (n - 8 - y) / 2f;
                    return y is > 7 && y < n - 7 && Math.Abs(x - half) < (y - 7) / 1.72f ? 1 - (y - 7f) / n * 0.5f : 0;
                });
                break;
            case "damask":
                Each((x, y) =>
                {
                    float u = Math.Abs(x - half) / half, v = Math.Abs(y - half) / half, r = MathF.Sqrt(u * u + v * v), a = MathF.Atan2(v, u);
                    float petal = 0.55f + 0.28f * MathF.Cos(a * 4), u2 = 1 - u, v2 = 1 - v, r2 = MathF.Sqrt(u2 * u2 + v2 * v2);
                    return Math.Max(Soft((petal - r) * 24) * (r < 0.16f ? 0 : 1), Soft((0.3f + 0.12f * MathF.Cos(MathF.Atan2(v2, u2) * 4) - r2) * 24));
                });
                break;
            case "paper":
                Each((_, _) => dice.NextSingle() * 0.35f);
                for (int i = 0; i < 40; i++)
                    Draw(dice.Next(n), dice.Next(n), dice.NextSingle() * MathF.Tau, 4 + dice.Next(9), 0.7f);
                break;
            case "stars" or "snow":
                for (int i = 0; i < (name == "snow" ? 26 : 34); i++)
                {
                    float cx = dice.Next(6, n - 6), cy = dice.Next(6, n - 6), r = name == "snow" ? 1 + dice.NextSingle() * 2.6f : 0.6f + dice.NextSingle() * 1.1f, light = 0.35f + dice.NextSingle() * 0.65f;
                    Spot(cx, cy, r, light);
                }
                break;
            case "leaves":
                for (int i = 0; i < 9; i++)
                {
                    float cx = 16 + i % 3 * 42 + dice.Next(-6, 6), cy = 16 + i / 3 * 42 + dice.Next(-6, 6), turn = dice.NextSingle() * MathF.Tau;
                    for (int y = -14; y <= 14; y++)
                        for (int x = -14; x <= 14; x++)
                        {
                            float u = x * MathF.Cos(turn) + y * MathF.Sin(turn), v = -x * MathF.Sin(turn) + y * MathF.Cos(turn);
                            float w = 5.5f * (1 - u * u / 169f);
                            if (Math.Abs(u) < 13 && Math.Abs(v) < w)
                                Put((int)cx + x, (int)cy + y, Math.Abs(v) < 0.8f ? 0.35f : 1);
                        }
                }
                break;
            case "circuit":
                for (int i = 0; i < 7; i++)
                {
                    int x = 8 + i * 18, y = dice.Next(n), long_ = 30 + dice.Next(60), side = dice.Next(2) * 2 - 1, turn = dice.Next(10, 24);
                    for (int k = 0; k < long_; k++) { Put(x, y + k, 1); Put(x + 1, y + k, 1); }
                    for (int k = 0; k < turn; k++) { Put(x + side * k, y + long_ + k, 1); Put(x + side * k + 1, y + long_ + k, 1); }
                    for (int q = -4; q <= 4; q++)
                        for (int w = -4; w <= 4; w++)
                            if (Far(q, w, 0, 0) is > 2f and < 4.2f)
                                Put(x + q, y - 4 + w, 1);
                }
                break;
        }
        return (n, to);

        void Each(Func<int, int, float> strength)
        {
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    to[y * n + x] = (byte)Math.Clamp(strength(x, y) * 255, 0, 255);
        }
        void Put(int x, int y, float s) => to[((y % n + n) % n) * n + (x % n + n) % n] = (byte)Math.Max(to[((y % n + n) % n) * n + (x % n + n) % n], s * 255);
        void Spot(float cx, float cy, float r, float light)
        {
            for (int y = (int)(cy - r - 2); y <= cy + r + 2; y++)
                for (int x = (int)(cx - r - 2); x <= cx + r + 2; x++)
                    Put(x, y, Soft(r - Far(x, y, cx, cy) + 0.5f) * light);
        }
        void Draw(float x, float y, float turn, int steps, float light)
        {
            for (int i = 0; i < steps; i++)
                Put((int)(x + MathF.Cos(turn) * i), (int)(y + MathF.Sin(turn) * i), light);
        }
        static float Far(float x, float y, float cx, float cy) => MathF.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
        static float Soft(float v) => Math.Clamp(v, 0, 1);
    }
}
