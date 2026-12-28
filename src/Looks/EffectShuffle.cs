namespace Randomizer.Looks;

// From alttpr.com's site (resources/js/sfx.js, utils.js), MIT License, Copyright (c) 2016 sporchia.

/// <summary>
/// The game's sound effects in another order, the one alttpr.com gives a seed: which effect is heard for each, and the ones
/// that play along with it. An effect is its channel's number * 256 + its own (as Triforge.Api's SoundEffect).
/// </summary>
internal static class EffectShuffle
{
    private const int Count = 63;

    // The effects that play others after them (channel 1, channel 2), and those only heard so.
    private static readonly Dictionary<int, int[]>[] s_chains =
    {
        new() { [0x0d] = [0x3f], [0x13] = [0x3e], [0x24] = [0x3d], [0x29] = [0x3b], [0x2c] = [0x3a], [0x2e] = [0x39], [0x2f] = [0x38], [0x34] = [0x33], [0x35] = [0x36] },
        new()
        {
            [0x0f] = [0x3c, 0x3d, 0x3e, 0x3f], [0x10] = [0x3b], [0x1a] = [0x38], [0x1b] = [0x3a], [0x23] = [0x39], [0x2d] = [0x37], [0x2e] = [0x35, 0x34], [0x2f] = [0x33],
        },
    };
    private static readonly int[][] s_with =
    {
        [0x33, 0x36, 0x38, 0x39, 0x3a, 0x3b, 0x3d, 0x3e, 0x3f],
        [0x33, 0x34, 0x35, 0x37, 0x38, 0x39, 0x3a, 0x3b, 0x3c, 0x3d, 0x3e, 0x3f],
    };

    private readonly record struct Place(int Channel, int Id)
    {
        public int Number => (Channel + 1) << 8 | Id;
    }

    /// <summary>For each effect: the one heard in its place, and the one of its own channel that plays with it (0: none).</summary>
    /// <param name="hash">The seed's.</param>
    public static Dictionary<int, (int Plays, int With)> Of(string hash)
    {
        var random = new Prando(new Prando(hash).Next(0, 4294967295));
        var effects = (from channel in Enumerable.Range(0, 2) from id in Enumerable.Range(1, Count) select new Place(channel, id)).ToList();
        var free = s_with.Select(w => w.ToList()).ToArray();
        var places = random.Shuffled(effects.Where(e => !s_with[e.Channel].Contains(e.Id)).ToList());
        int[] Chain(Place e) => s_chains[e.Channel].GetValueOrDefault(e.Id, []);

        // the longest chains first, each where there is room for all of it
        var order = new Dictionary<int, (int, int)>();
        var chained = random.Shuffled(effects.Where(e => Chain(e).Length > 0).ToList()).OrderByDescending(e => Chain(e).Length).ToList();
        foreach (var effect in chained)
        {
            var at = places.First(p => free[p.Channel].Count >= Chain(effect).Length);
            places.Remove(at);
            // (only the first of those that follow is heard: the site ends the chain at each, for it writes them after)
            order[at.Number] = (effect.Number, new Place(at.Channel, free[at.Channel][^1]).Number);
            foreach (int next in Chain(effect))
            {
                order[new Place(at.Channel, free[at.Channel][^1]).Number] = ((effect with { Id = next }).Number, 0);
                free[at.Channel].RemoveAt(free[at.Channel].Count - 1);
            }
        }
        foreach (var effect in effects.Where(e => Chain(e).Length == 0 && !s_with[e.Channel].Contains(e.Id)))
        {
            order[places[^1].Number] = (effect.Number, 0);
            places.RemoveAt(places.Count - 1);
        }
        return order;
    }
}
