// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>The generator's draws, in the ways the site draws: what comes of them depends on their order.</summary>
internal sealed class Dice(Gen.Rng numbers)
{
    /// <summary>How many were drawn.</summary>
    public int Drawn { get; private set; }

    /// <summary>What it draws from: who takes some from there says how many to <see cref="Skip"/>.</summary>
    public Gen.Rng Numbers => numbers;
    public void Skip(int drawn) => Drawn += drawn;

    /// <summary>A number from <paramref name="low"/> to <paramref name="high"/>, both possible.</summary>
    public int Between(int low, int high)
    {
        if (high < low)
            throw new Gen.FillException($"nothing to draw from {low} to {high}");
        Drawn++;
        return low + (int)((numbers.Next() >> 1) % (ulong)(high - low + 1L));
    }

    public List<T> Shuffle<T>(IEnumerable<T> all)
    {
        var list = all.ToList();
        for (int i = list.Count - 1; i >= 0; i--)
        {
            int other = Between(0, i);
            (list[i], list[other]) = (list[other], list[i]);
        }
        return list;
    }

    /// <summary>The first once shuffled.</summary>
    public T First<T>(IEnumerable<T> all) => Shuffle(all)[0];

    public T One<T>(IReadOnlyList<T> all) => all[Between(0, all.Count - 1)];

    /// <summary>So many of them, drawn one after the other (all of them when there are not so many).</summary>
    public List<T> Some<T>(IEnumerable<T> all, int count)
    {
        var (left, drawn) = (all.ToList(), new List<T>());
        while (count-- > 0 && left.Count > 0)
        {
            int at = Between(0, left.Count - 1);
            drawn.Add(left[at]);
            left.RemoveAt(at);
        }
        return drawn;
    }

    /// <summary>One of the ways to say it: nothing is drawn when there is only one.</summary>
    public string Said(Dictionary<string, string[]> words, string name, string absent) =>
        !words.TryGetValue(name, out var ways) ? absent + name : ways.Length == 1 ? ways[0] : First(ways);
}
