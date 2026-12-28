namespace Randomizer.Roms;

/// <summary>
/// The patches seeds are shared as, put on the player's own ROM in memory (nothing is written): .bps, and Archipelago's
/// .aplttp (a .zip holding a bsdiff; its beta's: tokens too). All start from the Japanese 1.0 ROM, as every randomizer does.
/// </summary>
internal static class RomPatches
{
    /// <summary>The Japanese 1.0 ROM (its SHA-1), the one the randomizers start from.</summary>
    public const string Japanese10 = "E7E852F0159CE612E3911164878A9B08B3CB9060";

    /// <summary>A ROM file without the 512 bytes some copiers put before it.</summary>
    public static byte[] WithoutHeader(byte[] rom) => rom.Length % 0x8000 == 0x200 ? rom[0x200..] : rom;

    // ---- .bps (byuu's beat, version 1) ----------------------------------------------------------------------------
    public static bool IsBps(ReadOnlySpan<byte> file) => file.StartsWith("BPS1"u8);

    /// <summary>The CRC-32 of the ROM a .bps starts from.</summary>
    public static uint BpsSource(byte[] patch) => BitConverter.ToUInt32(patch, patch.Length - 12);

    public static byte[] Bps(byte[] patch, byte[] source)
    {
        if (patch.Length < 19 || !IsBps(patch) || Crc(patch.AsSpan(0, patch.Length - 4)) != BitConverter.ToUInt32(patch, patch.Length - 4))
            throw new BadPatchException("the .bps file is damaged");
        if (Crc(source) != BpsSource(patch))
            throw new BadPatchException("this .bps is made for another ROM than the Japanese 1.0");
        int at = 4;
        long Number()
        {
            long value = 0, shift = 1;
            while (true)
            {
                byte b = patch[at++];
                value += (b & 0x7f) * shift;
                if ((b & 0x80) != 0)
                    return value;
                shift <<= 7;
                value += shift;
            }
        }
        try
        {
            Number();   // (the source's size)
            long size = Number();
            if (size is < 0 or > 0x1000000)
                throw new BadPatchException("the .bps file is damaged");
            long notes = Number();
            at = checked((int)(at + notes));
            var target = new byte[size];
            int written = 0;
            long sourceAt = 0, targetAt = 0;
            while (at < patch.Length - 12)
            {
                long command = Number();
                long told = (command >> 2) + 1;
                if (told < 1 || told > size - written)
                    throw new BadPatchException("the .bps file is damaged");
                int length = (int)told;
                switch (command & 3)
                {
                    case 0:
                        source.AsSpan(written, length).CopyTo(target.AsSpan(written));
                        break;
                    case 1:
                        patch.AsSpan(at, length).CopyTo(target.AsSpan(written));
                        at += length;
                        break;
                    case 2:
                        sourceAt += Signed(Number());
                        source.AsSpan((int)sourceAt, length).CopyTo(target.AsSpan(written));
                        sourceAt += length;
                        break;
                    default:   // (from what is already written: one by one, the two may overlap)
                        targetAt += Signed(Number());
                        for (int i = 0; i < length; i++)
                            target[written + i] = target[targetAt++];
                        break;
                }
                written += length;
            }
            return Crc(target) == BitConverter.ToUInt32(patch, patch.Length - 8) ? target : throw new BadPatchException("the .bps file is damaged");
        }
        catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException or OverflowException)
        {
            throw new BadPatchException("the .bps file is damaged");
        }

        static long Signed(long n) => (n & 1) != 0 ? -(n >> 1) : n >> 1;
    }

    private static readonly uint[] s_crc = Enumerable.Range(0, 256).Select(n =>
    {
        uint c = (uint)n;
        for (int k = 0; k < 8; k++)
            c = (c & 1) != 0 ? 0xedb88320 ^ c >> 1 : c >> 1;
        return c;
    }).ToArray();

    internal static uint Crc(ReadOnlySpan<byte> bytes)
    {
        uint c = uint.MaxValue;
        foreach (byte b in bytes)
            c = s_crc[(byte)c ^ b] ^ c >> 8;
        return ~c;
    }

    // ---- Archipelago's tokens (worlds/Files.py): how many writes, then for each its kind, its place, its size and its bytes ---
    // (a seed copies a few KB)
    private const int MostCopied = 64 << 20;

    public static void Tokens(byte[] tokens, byte[] rom)
    {
        try
        {
            int count = checked((int)BitConverter.ToUInt32(tokens, 0)), at = 4;
            long copied = 0;
            for (int i = 0; i < count; i++)
            {
                int kind = tokens[at], to = checked((int)BitConverter.ToUInt32(tokens, at + 1)), size = checked((int)BitConverter.ToUInt32(tokens, at + 5));
                var said = tokens.AsSpan(at + 9, size);
                at = checked(at + 9 + size);
                switch (kind)
                {
                    case 0:
                        said.CopyTo(rom.AsSpan(to));
                        break;
                    case 1 or 2:   // (from elsewhere in the ROM; the same byte again and again)
                        int length = checked((int)BitConverter.ToUInt32(said)), what = checked((int)BitConverter.ToUInt32(said[4..]));
                        if ((copied += length) > MostCopied)
                            throw new BadPatchException("the patch is damaged");
                        if (kind == 1)
                            rom.AsSpan(what, length).CopyTo(rom.AsSpan(to));
                        else
                            rom.AsSpan(to, length).Fill(checked((byte)what));
                        break;
                    case 3:
                        rom[to] &= said[0];
                        break;
                    case 4:
                        rom[to] |= said[0];
                        break;
                    case 5:
                        rom[to] ^= said[0];
                        break;
                    default:
                        throw new BadPatchException("the patch is damaged");
                }
            }
        }
        catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException or OverflowException)
        {
            throw new BadPatchException("the patch is damaged");
        }
    }

    // ---- bsdiff 4 (Colin Percival), three bzip2 streams: what to do, differences, new bytes -------------------------
    public static byte[] Bsdiff(byte[] patch, byte[] source)
    {
        if (patch.Length < 32 || !patch.AsSpan(0, 8).SequenceEqual("BSDIFF40"u8))
            throw new BadPatchException("the patch is damaged");
        try
        {
            int controls = checked((int)Offset(patch, 8)), differences = checked((int)Offset(patch, 16)), size = checked((int)Offset(patch, 24));
            if (size is < 0 or > 0x1000000)
                throw new BadPatchException("the patch is damaged");
            var control = Bzip2.Decode(patch.AsMemory(32, controls));
            var difference = Bzip2.Decode(patch.AsMemory(32 + controls, differences));
            var extra = Bzip2.Decode(patch.AsMemory(32 + controls + differences));
            var target = new byte[size];
            long written = 0, from = 0, d = 0, x = 0;
            for (int c = 0; written < size; c += 24)
            {
                long add = Offset(control, c), copy = Offset(control, c + 8), seek = Offset(control, c + 16);
                for (long i = 0; i < add; i++, written++, from++, d++)
                    target[written] = (byte)(difference[d] + (from >= 0 && from < source.Length ? source[from] : 0));
                extra.AsSpan((int)x, (int)copy).CopyTo(target.AsSpan((int)written));
                (written, x, from) = (written + copy, x + copy, from + seek);
            }
            return target;
        }
        catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException or OverflowException)
        {
            throw new BadPatchException("the patch is damaged");
        }

        // (a sign and 63 bits)
        static long Offset(byte[] b, int at)
        {
            long v = BitConverter.ToInt64(b, at);
            return v < 0 ? -(v & long.MaxValue) : v;
        }
    }
}

/// <summary>A file that is not what it should be, or is damaged: the message is for the player.</summary>
internal sealed class BadPatchException : IOException
{
    public BadPatchException(string message) : base(message) { }
}
