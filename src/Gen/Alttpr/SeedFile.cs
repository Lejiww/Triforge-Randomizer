// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr;

/// <summary>A seed's file as the site gives it: its settings, what it changes in the game and what may be told of it.</summary>
internal static class SeedFile
{
    /// <summary>What a mystery seed's file says of itself.</summary>
    private static readonly string[] s_mystery = { "name", "notes", "logic", "build", "tournament", "spoilers", "size", "special", "allow_quickswap" };

    /// <param name="keys">What a race is ciphered with.</param>
    /// <param name="whole">With all its spoiler and nothing ciphered, whatever is asked of it: what "only on generate" shows once.</param>
    public static JsonObject Of(SiteSeed seed, string hash, DateTime made, Gen.Rng keys, bool whole = false)
    {
        var spoiler = (JsonObject)seed.Spoiler.DeepClone();
        var meta = (JsonObject)spoiler["meta"];
        meta.Remove("crystals_ganon");
        meta.Remove("crystals_tower");
        string told = (string)meta["spoilers"];
        if (seed.IsRace && !whole)
        {
            if (told == "on")
                spoiler.Remove("playthrough");
            else
            {
                if (told == "mystery")
                    foreach (string name in meta.Select(m => m.Key).Except(s_mystery).ToList())
                        meta.Remove(name);
                spoiler = new JsonObject { ["meta"] = meta.DeepClone() };
            }
        }
        var patch = new JsonArray();
        foreach (var (at, bytes) in Merged(seed.IsRace && !whole ? seed.Rom.Log.Concat(Race.Hidden(seed.Rom.Log, keys)) : seed.Rom.Log))
            patch.Add(new JsonObject { [at.ToString()] = new JsonArray(bytes.Select(b => (JsonNode)(int)b).ToArray()) });
        return new JsonObject
        {
            ["logic"] = (string)seed.World.Setting("logic"), ["patch"] = patch, ["spoiler"] = spoiler, ["hash"] = hash,
            ["generated"] = made.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", System.Globalization.CultureInfo.InvariantCulture), ["size"] = 2,
        };
    }

    /// <summary>What is written in the end, by address: each part that has no hole.</summary>
    public static IEnumerable<(int At, byte[] Bytes)> Merged(IEnumerable<(int At, byte[] Bytes)> log)
    {
        var bytes = new SortedDictionary<int, byte>();
        foreach (var (at, written) in log)
            for (int i = 0; i < written.Length; i++)
                bytes[at + i] = written[i];
        var part = new List<byte>();
        int from = 0;
        foreach (var (at, b) in bytes)
        {
            if (part.Count > 0 && at != from + part.Count)
            {
                yield return (from, part.ToArray());
                part.Clear();
            }
            if (part.Count == 0)
                from = at;
            part.Add(b);
        }
        if (part.Count > 0)
            yield return (from, part.ToArray());
    }
}
