// From CPython's random module (PSF License, Copyright (c) 2001 Python Software Foundation), on the Mersenne Twister MT19937
// (BSD License, Copyright (c) 1997 - 2002 Makoto Matsumoto and Takuji Nishimura).
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Randomizer.Archipelago;

/// <summary>
/// Chance as Python's own draws it (its Mersenne twister and what its library makes of it): with the same number to start from,
/// Archipelago and this generator draw the same things.
/// </summary>
internal sealed class PythonRandom
{
    private readonly uint[] _state = new uint[624];
    private int _at = 624;

    public PythonRandom(BigInteger seed) => Seed(BigInteger.Abs(seed));

    public PythonRandom(string seed)
    {
        byte[] text = Encoding.UTF8.GetBytes(seed);
        Seed(new BigInteger([.. text, .. SHA512.HashData(text)], isUnsigned: true, isBigEndian: true));
    }

    private PythonRandom(PythonRandom other)
    {
        other._state.CopyTo(_state, 0);
        _at = other._at;
    }

    /// <summary>It draws the same from here on.</summary>
    public PythonRandom Copy() => new(this);

    private void Seed(BigInteger seed)
    {
        var key = new List<uint>();
        do
        {
            key.Add((uint)(seed & uint.MaxValue));
            seed >>= 32;
        } while (seed > 0);

        Start(19650218);
        int i = 1, j = 0;
        for (int k = Math.Max(624, key.Count); k > 0; k--)
        {
            _state[i] = (_state[i] ^ ((_state[i - 1] ^ (_state[i - 1] >> 30)) * 1664525)) + key[j] + (uint)j;
            if (++i >= 624)
                (_state[0], i) = (_state[623], 1);
            if (++j >= key.Count)
                j = 0;
        }
        for (int k = 623; k > 0; k--)
        {
            _state[i] = (_state[i] ^ ((_state[i - 1] ^ (_state[i - 1] >> 30)) * 1566083941)) - (uint)i;
            if (++i >= 624)
                (_state[0], i) = (_state[623], 1);
        }
        _state[0] = 0x80000000;
        _at = 624;
    }

    private void Start(uint number)
    {
        _state[0] = number;
        for (uint i = 1; i < 624; i++)
            _state[i] = 1812433253 * (_state[i - 1] ^ (_state[i - 1] >> 30)) + i;
    }

    private uint Next()
    {
        if (_at == 624)
        {
            for (int k = 0; k < 624; k++)
            {
                uint mixed = (_state[k] & 0x80000000) | (_state[(k + 1) % 624] & 0x7FFFFFFF);
                _state[k] = _state[(k + 397) % 624] ^ (mixed >> 1) ^ ((mixed & 1) == 0 ? 0 : 0x9908B0DF);
            }
            _at = 0;
        }
        uint y = _state[_at++];
        y ^= y >> 11;
        y ^= (y << 7) & 0x9D2C5680;
        y ^= (y << 15) & 0xEFC60000;
        return y ^ (y >> 18);
    }

    /// <summary>A number from 0 up to 1, never 1.</summary>
    public double Fraction()
    {
        uint high = Next() >> 5, low = Next() >> 6;
        return (high * 67108864.0 + low) / 9007199254740992.0;
    }

    public BigInteger Bits(int count)
    {
        if (count <= 32)
            return count == 0 ? 0 : Next() >> (32 - count);
        BigInteger bits = 0;
        for (int at = 0; at < count; at += 32)
        {
            uint word = Next();
            if (count - at < 32)
                word >>= 32 - (count - at);
            bits |= (BigInteger)word << at;
        }
        return bits;
    }

    /// <summary>From 0 to one less than the number given.</summary>
    public int Below(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "nothing to draw from");
        int bits = 32 - BitOperations.LeadingZeroCount((uint)count);
        uint drawn;
        do
            drawn = Next() >> (32 - bits);
        while (drawn >= count);
        return (int)drawn;
    }

    /// <summary>From one number to the other, both included.</summary>
    public int Between(int least, int most) => least + Below(most - least + 1);

    /// <summary>From 0 to 2^64, both included: what a seed of its own is made of.</summary>
    public BigInteger Seed64()
    {
        var most = BigInteger.One << 64;
        BigInteger drawn;
        do
            drawn = Bits(65);
        while (drawn > most);
        return drawn;
    }

    public T One<T>(IReadOnlyList<T> of) => of[Below(of.Count)];

    public void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Below(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    /// <summary>Some of a list, each once, in the order they are drawn.</summary>
    public List<T> Some<T>(IReadOnlyList<T> of, int count)
    {
        var drawn = new List<T>(count);
        int few = 21;
        if (count > 5)
            few += (int)Math.Pow(4, Math.Ceiling(Math.Log(count * 3, 4)));
        if (of.Count <= few)
        {
            var left = of.ToArray();
            for (int i = 0; i < count; i++)
            {
                int j = Below(of.Count - i);
                drawn.Add(left[j]);
                left[j] = left[of.Count - i - 1];
            }
            return drawn;
        }
        var taken = new HashSet<int>();
        for (int i = 0; i < count; i++)
        {
            int j = Below(of.Count);
            while (!taken.Add(j))
                j = Below(of.Count);
            drawn.Add(of[j]);
        }
        return drawn;
    }

    /// <summary>One of a list, the heavier ones more often.</summary>
    public T Weighted<T>(IReadOnlyList<T> of, IReadOnlyList<double> weights)
    {
        double total = weights.Sum(), at = Fraction() * total, sum = 0;
        for (int i = 0; i < of.Count - 1; i++)
        {
            sum += weights[i];
            if (at < sum)
                return of[i];
        }
        return of[^1];
    }

    /// <summary>Between two numbers, more often near a third.</summary>
    public double Triangular(double low, double high, double? near = null)
    {
        double at = Fraction();
        if (high == low)
            return low;
        double turn = near is { } n ? (n - low) / (high - low) : 0.5;
        if (at > turn)
            (at, turn, low, high) = (1 - at, 1 - turn, high, low);
        return low + (high - low) * Math.Sqrt(at * turn);
    }
}
