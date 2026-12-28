// From .NET's System.Random (dotnet/runtime), MIT License, Copyright (c) .NET Foundation and Contributors.
namespace Randomizer.Alttpr.Foes;

/// <summary>
/// The numbers .NET's own System.Random draws from a seed (Knuth's subtractive generator), written here: Enemizer draws from
/// it, and .NET does not promise that its own will stay the same.
/// </summary>
internal sealed class OldRandom
{
    private readonly int[] _seeds = new int[56];
    private int _next, _other = 21;

    public OldRandom(int seed)
    {
        int subtraction = seed == int.MinValue ? int.MaxValue : Math.Abs(seed);
        int mj = 161803398 - subtraction, mk = 1, at = 0;
        _seeds[55] = mj;
        for (int i = 1; i < 55; i++)
        {
            if ((at += 21) >= 55)
                at -= 55;
            _seeds[at] = mk;
            mk = mj - mk;
            if (mk < 0)
                mk += int.MaxValue;
            mj = _seeds[at];
        }
        for (int k = 1; k < 5; k++)
            for (int i = 1; i < 56; i++)
            {
                int n = i + 30;
                if (n >= 55)
                    n -= 55;
                _seeds[i] = unchecked(_seeds[i] - _seeds[1 + n]);
                if (_seeds[i] < 0)
                    _seeds[i] += int.MaxValue;
            }
    }

    private double Sample()
    {
        if (++_next >= 56)
            _next = 1;
        if (++_other >= 56)
            _other = 1;
        int value = _seeds[_next] - _seeds[_other];
        if (value == int.MaxValue)
            value--;
        if (value < 0)
            value += int.MaxValue;
        _seeds[_next] = value;
        return value * (1.0 / int.MaxValue);
    }

    /// <summary>A number from 0, under <paramref name="most"/> (0 when it is 0).</summary>
    public int Next(int most) => (int)(Sample() * most);

    /// <summary>A number from <paramref name="least"/>, under <paramref name="most"/>.</summary>
    public int Next(int least, int most) => (int)(Sample() * (most - least)) + least;

    /// <summary>One of them.</summary>
    /// <exception cref="Gen.FillException">There is none.</exception>
    public T One<T>(IReadOnlyList<T> all, string what)
    {
        int at = Next(all.Count);
        return all.Count > 0 ? all[at] : throw new Gen.FillException("no " + what + " can be there");
    }
}
