// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
using System.Collections;

namespace Randomizer.Alttpr.Doors;

/// <summary>The ways out that go together (or one alone), still to be put behind doors.</summary>
internal sealed class Cave : IEquatable<Cave>, IEnumerable<string>
{
    private readonly string[] _exits;

    private Cave(IEnumerable<string> exits, bool alone, bool loose) => (_exits, Alone, IsLoose) = (exits.ToArray(), alone, loose);

    /// <summary>A cave whose ways out are put in a drawn order first.</summary>
    public static Cave Loose(params string[] exits) => new(exits, false, true);
    public static Cave Of(params string[] exits) => new(exits, false, false);
    public static Cave Of(IEnumerable<string> exits) => new(exits, false, false);
    public static implicit operator Cave(string exit) => new([exit], true, false);

    /// <summary>One way out, never part of a cave of several.</summary>
    public bool Alone { get; }
    public bool IsLoose { get; }
    public int Count => _exits.Length;
    public string this[int at] => _exits[at];
    public string this[Index at] => _exits[at];
    public Cave ButLast() => Of(_exits[..^1]);

    public void Deconstruct(out string first, out string second)
    {
        if (Count != 2)
            throw new Gen.FillException("a cave of two ways out was wanted");
        (first, second) = (_exits[0], _exits[1]);
    }

    public bool Equals(Cave other) => other != null && Alone == other.Alone && _exits.AsSpan().SequenceEqual(other._exits);
    public override bool Equals(object other) => Equals(other as Cave);
    public override int GetHashCode() => _exits.Aggregate(Count, HashCode.Combine);
    public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)_exits).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public override string ToString() => string.Join(", ", _exits);
}
