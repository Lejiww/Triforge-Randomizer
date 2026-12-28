// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>This randomizer's draws, in the ways it draws: what comes of them depends on their order.</summary>
internal sealed class Draws(Gen.Rng numbers)
{
    /// <summary>How many were drawn.</summary>
    public int Drawn { get; private set; }

    /// <summary>A number under <paramref name="count"/>: as many bits as it takes, again when they say more.</summary>
    private int Below(int count)
    {
        if (count <= 0)
            throw new Gen.FillException("nothing to draw from");
        int bits = 32 - System.Numerics.BitOperations.LeadingZeroCount((uint)count);
        while (true)
        {
            Drawn++;
            int drawn = (int)(numbers.Next() >> (64 - bits));
            if (drawn < count)
                return drawn;
        }
    }

    /// <summary>A number from <paramref name="low"/> to <paramref name="high"/>, both possible.</summary>
    public int Between(int low, int high) => low + Below(high - low + 1);

    public T One<T>(IReadOnlyList<T> all) => all[Below(all.Count)];

    public void Shuffle<T>(List<T> all)
    {
        for (int i = all.Count - 1; i > 0; i--)
        {
            int other = Below(i + 1);
            (all[i], all[other]) = (all[other], all[i]);
        }
    }

    /// <summary>So many different ones of them, in the order they were drawn.</summary>
    public List<T> Some<T>(IReadOnlyList<T> all, int count)
    {
        int small = 21;
        if (count > 5)
            for (int room = 1; ; room *= 4)
                if (room >= count * 3)
                {
                    small += room;
                    break;
                }
        var some = new List<T>(count);
        if (all.Count <= small)
        {
            var pool = all.ToArray();
            for (int i = 0; i < count; i++)
            {
                int at = Below(pool.Length - i);
                some.Add(pool[at]);
                pool[at] = pool[pool.Length - i - 1];
            }
            return some;
        }
        var taken = new HashSet<int>();
        for (int i = 0; i < count; i++)
        {
            int at = Below(all.Count);
            while (!taken.Add(at))
                at = Below(all.Count);
            some.Add(all[at]);
        }
        return some;
    }
}

/// <summary>What Python's lists do that C#'s do not.</summary>
internal static class Lists
{
    public static T Pop<T>(this List<T> list)
    {
        if (list.Count == 0)
            throw new Gen.FillException("nothing is left to connect");
        var last = list[^1];
        list.RemoveAt(list.Count - 1);
        return last;
    }

    /// <summary>Takes it out: it must be there.</summary>
    public static void Drop<T>(this List<T> list, T one)
    {
        if (!list.Remove(one))
            throw new Gen.FillException($"{one} was already taken");
    }
}
