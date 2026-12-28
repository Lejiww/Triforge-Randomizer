namespace Randomizer.Gen;

/// <summary>
/// The generator's random numbers: xoshiro256** seeded through splitmix64, written here so that the same seed code
/// and settings give the same numbers on every PC and every .NET version (System.Random promises neither).
/// </summary>
internal sealed class Rng
{
    private ulong _a, _b, _c, _d;

    public Rng(ulong seed)
    {
        ulong x = seed;
        _a = SplitMix(ref x); _b = SplitMix(ref x); _c = SplitMix(ref x); _d = SplitMix(ref x);
    }

    private static ulong SplitMix(ref ulong x)
    {
        ulong z = x += 0x9E3779B97F4A7C15UL;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    private static ulong Rotl(ulong x, int k) => (x << k) | (x >> (64 - k));

    public ulong Next()
    {
        ulong result = Rotl(_b * 5, 7) * 9;
        ulong t = _b << 17;
        _c ^= _a; _d ^= _b; _b ^= _c; _a ^= _d; _c ^= t; _d = Rotl(_d, 45);
        return result;
    }

    /// <summary>A number in [0, n), without bias.</summary>
    public int Below(int n)
    {
        if (n <= 0)
            throw new ArgumentOutOfRangeException(nameof(n));
        ulong limit = ulong.MaxValue - ulong.MaxValue % (ulong)n;
        ulong v;
        do v = Next(); while (v >= limit);
        return (int)(v % (ulong)n);
    }

    public T Pick<T>(IReadOnlyList<T> list) => list[Below(list.Count)];

    public void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Below(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public List<T> Sample<T>(IReadOnlyList<T> list, int count)
    {
        var copy = list.ToList();
        Shuffle(copy);
        return copy.Take(count).ToList();
    }

    /// <summary>A new generator for one part of the work, so that a change in one part does not move the others.</summary>
    public Rng Fork(string part)
    {
        ulong h = 1469598103934665603UL;
        foreach (char ch in part)
            h = (h ^ ch) * 1099511628211UL;
        return new Rng(Next() ^ h);
    }
}
