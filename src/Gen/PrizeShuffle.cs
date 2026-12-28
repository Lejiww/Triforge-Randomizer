namespace Randomizer.Gen;

/// <summary>The prizes' tables of a seed (the game's sprite types: 0xD8 heart, 0xD9-0xDB rupees, ...).</summary>
internal sealed record PrizeTables(byte[] Packs, byte[] TreePulls, byte CrabFirst, byte CrabLast, byte Stun, byte Fish);

/// <summary>
/// Shuffle prizes "general" (Archipelago's Rom.py, MIT): the enemies' 7 prize packs of 8 in another order, the 7
/// prizes after them drawn from all; those 7 go to a pulled tree (3), the rupee crab (each, last), a stunned enemy
/// and the saved fish. The item functionality's replacements (Hard: no fairy...) are the game's, on top.
/// </summary>
internal static class PrizeShuffle
{
    private static readonly byte[] kPrizes =
    {
        0xD8, 0xD8, 0xD8, 0xD8, 0xD9, 0xD8, 0xD8, 0xD9, 0xDA, 0xD9, 0xDA, 0xDB, 0xDA, 0xD9, 0xDA, 0xDA, 0xE0,
        0xDF, 0xDF, 0xDA, 0xE0, 0xDF, 0xD8, 0xDF,
        0xDC, 0xDC, 0xDC, 0xDD, 0xDC, 0xDC, 0xDE, 0xDC, 0xE1, 0xD8, 0xE1, 0xE2, 0xE1, 0xD8, 0xE1, 0xE2, 0xDF,
        0xD9, 0xD8, 0xE1, 0xDF, 0xDC, 0xD9, 0xD8,
        0xD8, 0xE3, 0xE0, 0xDB, 0xDE, 0xD8, 0xDB, 0xE2, 0xD9, 0xDA, 0xDB, 0xD9, 0xDB, 0xD9, 0xDB,
    };

    public static PrizeTables Make(Rng rng)
    {
        var prizes = kPrizes.ToList();
        // the last 7 drawn from all, then the 7 main packs in another order
        var last = rng.Sample(prizes, 7);
        for (int i = 0; i < 7; i++)
            prizes[56 + i] = last[i];
        var packs = Enumerable.Range(0, 7).Select(i => prizes.GetRange(i * 8, 8)).ToList();
        rng.Shuffle(packs);
        prizes = packs.SelectMany(p => p).Concat(prizes.Skip(56)).ToList();
        byte Pop()
        {
            byte b = prizes[^1];
            prizes.RemoveAt(prizes.Count - 1);
            return b;
        }
        var tree = new[] { Pop(), Pop(), Pop() };
        byte crabFirst = Pop(), crabLast = Pop(), stun = Pop(), fish = Pop();
        return new PrizeTables(prizes.ToArray(), tree, crabFirst, crabLast, stun, fish);
    }
}
