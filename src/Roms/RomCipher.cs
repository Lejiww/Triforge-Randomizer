using System.Buffers.Binary;

namespace Randomizer.Roms;

/// <summary>
/// The cipher of the races' items: XXTEA (Wheeler and Needham, 1998) on blocks of 8 bytes, as the randomizers' game
/// deciphers them when Link opens a chest. The key is in the ROM: this hides the items from who looks at the file, and
/// the mod keeps them hidden.
/// </summary>
internal static class RomCipher
{
    private const uint Delta = 0x9e3779b9;
    private const int Rounds = 32;   // 6 + 52 / 2 words

    public static void Decode(Span<byte> block, byte[] key)
    {
        uint a = BinaryPrimitives.ReadUInt32LittleEndian(block), b = BinaryPrimitives.ReadUInt32LittleEndian(block[4..]);
        uint sum = unchecked(Rounds * Delta);
        for (int i = 0; i < Rounds; i++, sum = unchecked(sum - Delta))
        {
            uint e = sum >> 2 & 3;
            b = unchecked(b - Mix(a, a, sum, KeyWord(key, 1 ^ e)));
            a = unchecked(a - Mix(b, b, sum, KeyWord(key, 0 ^ e)));
        }
        BinaryPrimitives.WriteUInt32LittleEndian(block, a);
        BinaryPrimitives.WriteUInt32LittleEndian(block[4..], b);
    }

    public static void Encode(Span<byte> block, byte[] key)
    {
        uint a = BinaryPrimitives.ReadUInt32LittleEndian(block), b = BinaryPrimitives.ReadUInt32LittleEndian(block[4..]);
        uint sum = 0;
        for (int i = 0; i < Rounds; i++)
        {
            sum = unchecked(sum + Delta);
            uint e = sum >> 2 & 3;
            a = unchecked(a + Mix(b, b, sum, KeyWord(key, 0 ^ e)));
            b = unchecked(b + Mix(a, a, sum, KeyWord(key, 1 ^ e)));
        }
        BinaryPrimitives.WriteUInt32LittleEndian(block, a);
        BinaryPrimitives.WriteUInt32LittleEndian(block[4..], b);
    }

    /// <summary>A whole file ciphered as one block (the tokens of a race of Archipelago's beta), its padding taken off: its last
    /// byte says how many bytes were added.</summary>
    public static byte[] DecodeAll(byte[] bytes, byte[] key)
    {
        int n = bytes.Length / 4;
        if (n < 2 || bytes.Length % 4 != 0 || key.Length != 16)
            throw new BadPatchException("the patch is damaged");
        var v = new uint[n];
        for (int i = 0; i < n; i++)
            v[i] = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(i * 4));
        uint rounds = (uint)(6 + 52 / n), sum = unchecked(rounds * Delta), y = v[0];
        for (; rounds > 0; rounds--, sum = unchecked(sum - Delta))
        {
            uint e = sum >> 2 & 3;
            for (int p = n - 1; p > 0; p--)
                y = v[p] = unchecked(v[p] - Mix(y, v[p - 1], sum, KeyWord(key, (uint)p & 3 ^ e)));
            y = v[0] = unchecked(v[0] - Mix(y, v[n - 1], sum, KeyWord(key, e)));
        }
        var plain = new byte[bytes.Length];
        for (int i = 0; i < n; i++)
            BinaryPrimitives.WriteUInt32LittleEndian(plain.AsSpan(i * 4), v[i]);
        int added = plain[^1];
        return added is > 0 and <= 8 && plain.AsSpan(plain.Length - added).IndexOfAnyExcept((byte)added) < 0 ? plain[..^added] : throw new BadPatchException("the patch is damaged");
    }

    /// <summary>Ciphers a race's items in its ROM, as Archipelago's own races come: the beta's leaves it to the last step of its
    /// file (<see cref="RomImage"/> puts them back).</summary>
    public static void Hide(byte[] rom, byte[] key)
    {
        if (key.Length != 16)
            throw new BadPatchException("the patch is damaged");
        void Cipher(int at, int count)
        {
            for (int i = 0; i < count; i += 8)
                Encode(rom.AsSpan(at + i, 8), key);
        }
        const int count = RomImage.ChestCount;
        byte[] chests = rom[RomImage.Chests..(RomImage.Chests + count * 3)], players = rom[RomImage.ChestPlayers..(RomImage.ChestPlayers + count * 3)];
        for (int i = 0; i < count; i++)
        {
            (rom[RomImage.Chests + i * 2], rom[RomImage.Chests + i * 2 + 1], rom[RomImage.Chests + count * 2 + i]) = (chests[i * 3], chests[i * 3 + 1], chests[i * 3 + 2]);
            (rom[RomImage.ChestPlayers + i * 2], rom[RomImage.ChestPlayers + i * 2 + 1], rom[RomImage.ChestPlayers + count * 2 + i]) = (0, 0, players[i * 3 + 2]);
        }
        Cipher(RomImage.Chests + count * 2, count);
        Cipher(RomImage.ChestPlayers + count * 2, count);
        foreach (var (at, size) in new[] { (0x186338, 56), (0x180000, 32), (0x180140, 32), (0xeda1, 8) })
            Cipher(at, size);
        (rom[0x180213], rom[0x180214], rom[0x180087], rom[0x180088]) = (1, 0, 1, 0);
        key.CopyTo(rom, 0x1800b0);
    }

    private static uint Mix(uint y, uint z, uint sum, uint key) =>
        unchecked(((z >> 5 ^ y << 2) + (y >> 3 ^ z << 4)) ^ ((sum ^ y) + (key ^ z)));

    private static uint KeyWord(byte[] key, uint word) => BinaryPrimitives.ReadUInt32LittleEndian(key.AsSpan((int)word * 4));
}
