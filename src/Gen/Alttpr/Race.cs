using Randomizer.Roms;

namespace Randomizer.Alttpr;

/// <summary>
/// What a race writes over the seed, as the site's own races have it: the items are ciphered, with a key the game has,
/// and the chests' table is cut in two (its 168 rooms, then its 168 items).
/// </summary>
internal static class Race
{
    private const int Alone = 0x180000, Others = 0x180140, TableSize = 32, IsCiphered = 0x180087, Key = 0x1800b0;

    public static IEnumerable<(int At, byte[] Bytes)> Hidden(IEnumerable<(int At, byte[] Bytes)> log, Gen.Rng keys)
    {
        var rom = new SeedBytes(GameRom.Player, log);
        var key = Enumerable.Range(0, 16).Select(_ => (byte)keys.Below(256)).ToArray();
        byte[] Ciphered(IEnumerable<int> places)
        {
            var bytes = places.Select(at => rom[at]).ToArray();
            for (int i = 0; i < bytes.Length; i += 8)
                RomCipher.Encode(bytes.AsSpan(i, 8), key);
            return bytes;
        }
        var chests = Enumerable.Range(0, RomImage.ChestCount).Select(i => RomImage.Chests + i * 3).ToList();
        yield return (RomImage.Chests, chests.SelectMany(at => new[] { rom[at], rom[at + 1] }).Concat(Ciphered(chests.Select(at => at + 2))).ToArray());
        foreach (int table in new[] { Alone, Others })
            yield return (table, Ciphered(Enumerable.Range(table, TableSize)));
        if (log.Any(written => written.At == Doors.Pots.Table))
            yield return (Doors.Pots.Table, Ciphered(Enumerable.Range(Doors.Pots.Table, Doors.Pots.TableSize)));
        yield return (IsCiphered, new byte[] { 1, 0 });
        yield return (Key, key);
    }
}
