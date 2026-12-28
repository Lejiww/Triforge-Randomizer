namespace Randomizer.Looks;

/// <summary>A sound of the console (.brr), as the randomizers' files of Link's cry are: made a .wav, at the pitch their ROMs play it.</summary>
internal static class BrrSound
{
    // Their effect plays the note 0xb6 of an instrument as fast as it was recorded: 1515 steps of 4096 at 32000 a second.
    private const int Rate = 32000 * 1515 / 4096;

    /// <summary>Null when the bytes are no such sound.</summary>
    public static byte[] ToWav(ReadOnlySpan<byte> brr)
    {
        if (brr.Length % 9 == 2)
            brr = brr[2..];   // (some files begin with where the sound loops)
        if (brr.Length == 0 || brr.Length % 9 != 0)
            return null;
        var samples = new List<short>();
        int one = 0, two = 0;
        for (int block = 0; block < brr.Length; block += 9)
        {
            int header = brr[block], shift = header >> 4, filter = header >> 2 & 3;
            for (int i = 0; i < 16; i++)
            {
                int nibble = brr[block + 1 + i / 2] >> (i % 2 == 0 ? 4 : 0) & 15, s = nibble >= 8 ? nibble - 16 : nibble;
                s = shift <= 12 ? s << shift >> 1 : s < 0 ? -2048 : 0;
                s += filter switch
                {
                    1 => one + (-one >> 4),
                    2 => (one << 1) + (-((one << 1) + one) >> 5) - two + (two >> 4),
                    3 => (one << 1) + (-(one + (one << 2) + (one << 3)) >> 6) - two + ((two << 1) + two >> 4),
                    _ => 0,
                };
                s = (short)(Math.Clamp(s, short.MinValue, short.MaxValue) << 1);
                samples.Add((short)s);
                (two, one) = (one, s >> 1);
            }
            if ((header & 1) != 0)
                break;
        }
        var wav = new MemoryStream();
        var w = new BinaryWriter(wav);
        w.Write("RIFF"u8); w.Write(36 + samples.Count * 2); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(Rate); w.Write(Rate * 2); w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(samples.Count * 2);
        foreach (short s in samples)
            w.Write(s);
        return wav.ToArray();
    }
}
