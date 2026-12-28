namespace Randomizer.Looks;

// From Prando 5.1.2 (dist/Prando.es.js), MIT License, Copyright (c) 2016 Zeh Fernando.

/// <summary>The draws alttpr.com makes in the player's browser (what it does to a ROM besides its seed), number for number.</summary>
internal sealed class Prando
{
    private const double Least = -2147483648.0, Most = 2147483647.0;

    private int _value;

    /// <summary>From a seed's hash.</summary>
    public Prando(string seed)
    {
        int hash = 0;
        foreach (char c in seed ?? "")
            hash = Shifted(unchecked((hash << 5) - hash + c));
        _value = hash == 0 ? 1 : hash;
    }

    /// <summary>From a number (0 to 4294967295).</summary>
    public Prando(long seed) => _value = seed == 0 ? 1 : unchecked((int)seed);

    /// <summary>A whole number from <paramref name="min"/> to <paramref name="max"/>.</summary>
    public long Next(long min, long max)
    {
        _value = Shifted(_value);
        return (long)Math.Floor((_value - Least) / (Most - Least) * (max + 1 - min) + min);
    }

    private static int Shifted(int value)
    {
        value ^= value << 13;
        value ^= value >> 17;
        value ^= value << 5;
        return value;
    }

    /// <summary>The list in another order, as the site shuffles.</summary>
    public List<T> Shuffled<T>(IReadOnlyList<T> list)
    {
        var shuffled = list.ToList();
        for (int i = shuffled.Count - 1; i >= 0; i--)
        {
            int r = (int)Math.Min(Next(0, i), shuffled.Count - 1);
            (shuffled[i], shuffled[r]) = (shuffled[r], shuffled[i]);
        }
        return shuffled;
    }
}
