namespace Randomizer.Roms;

/// <summary>
/// Reads bzip2 (Julian Seward's format), which .NET does not have: Archipelago's patches hold three such streams. Only
/// what is needed to read one: the blocks' Huffman tables, the move-to-front, the sorted rotations undone, the runs.
/// </summary>
internal static class Bzip2
{
    private const long BlockMagic = 0x314159265359, EndMagic = 0x177245385090;
    private const int GroupSize = 50, MaxLength = 20;

    /// <summary>The most a stream may give (a patch's are far smaller): a file made to fill the memory is refused.</summary>
    private const int MaxSize = 0x4000000;

    public static byte[] Decode(ReadOnlyMemory<byte> file)
    {
        var bits = new Bits(file);
        var output = new MemoryStream();
        if (bits.Read(24) != 0x425a68)   // "BZh"
            throw Damaged();
        int size = bits.Read(8) - '0';
        if (size is < 1 or > 9)
            throw Damaged();
        var links = new uint[size * 100000];
        while (true)
        {
            long magic = (long)bits.Read(24) << 24 | (uint)bits.Read(24);
            uint crc = (uint)bits.Read(16) << 16 | (uint)bits.Read(16);
            if (magic == EndMagic)
                return output.ToArray();
            if (magic != BlockMagic)
                throw Damaged();
            Block(bits, links, output, crc);
        }
    }

    private static void Block(Bits bits, uint[] links, MemoryStream output, uint crc)
    {
        if (bits.Read(1) != 0)
            throw Damaged();   // (a way of shuffling the bytes no writer has used since 1998)
        int origin = bits.Read(24);

        // the bytes the block uses, 16 by 16
        int rows = bits.Read(16);
        var used = new List<byte>();
        for (int i = 0; i < 16; i++)
            if ((rows & 0x8000 >> i) != 0)
            {
                int row = bits.Read(16);
                for (int j = 0; j < 16; j++)
                    if ((row & 0x8000 >> j) != 0)
                        used.Add((byte)(i * 16 + j));
            }
        int symbols = used.Count + 2, end = used.Count + 1;
        if (used.Count == 0)
            throw Damaged();

        // which table each 50 symbols use
        int tables = bits.Read(3), selectors = bits.Read(15);
        if (tables is < 2 or > 6 || selectors == 0)
            throw Damaged();
        var order = Enumerable.Range(0, tables).ToList();
        var selector = new int[selectors];
        for (int i = 0; i < selectors; i++)
        {
            int n = 0;
            while (bits.Read(1) != 0)
                if (++n >= tables)
                    throw Damaged();
            int t = order[n];
            order.RemoveAt(n);
            order.Insert(0, t);
            selector[i] = t;
        }
        var codes = new Codes[tables];
        for (int t = 0; t < tables; t++)
        {
            var lengths = new int[symbols];
            int length = bits.Read(5);
            for (int s = 0; s < symbols; s++)
            {
                while (true)
                {
                    if (length is < 1 or > MaxLength)
                        throw Damaged();
                    if (bits.Read(1) == 0)
                        break;
                    length += bits.Read(1) == 0 ? 1 : -1;
                }
                lengths[s] = length;
            }
            codes[t] = new Codes(lengths);
        }

        // the symbols: runs of the first byte of the list, or a place in it
        var starts = new int[256];
        int count = 0, run = 0, runBit = 1, group = 0, left = 0;
        Codes code = null;
        while (true)
        {
            if (left-- == 0)
            {
                if (group >= selectors)
                    throw Damaged();
                (code, left) = (codes[selector[group++]], GroupSize - 1);
            }
            int symbol = code.Read(bits);
            if (symbol <= 1)
            {
                if (runBit > links.Length)
                    throw Damaged();
                run += runBit << symbol;
                runBit <<= 1;
                continue;
            }
            if (run > 0)
            {
                byte b = used[0];
                if (run > links.Length - count)
                    throw Damaged();
                starts[b] += run;
                for (; run > 0; run--)
                    links[count++] = b;
                runBit = 1;
            }
            if (symbol == end)
                break;
            byte next = used[symbol - 1];
            used.RemoveAt(symbol - 1);
            used.Insert(0, next);
            if (count >= links.Length)
                throw Damaged();
            starts[next]++;
            links[count++] = next;
        }
        if (origin >= count)
            throw Damaged();

        // the rotations undone: each byte (low 8 bits) linked to the one after it
        for (int i = 0, sum = 0; i < 256; i++)
            (starts[i], sum) = (sum, sum + starts[i]);
        for (int i = 0; i < count; i++)
            links[starts[(byte)links[i]]++] |= (uint)i << 8;

        // four same bytes in a row: a fifth says how many more
        uint check = uint.MaxValue, at = links[origin] >> 8;
        int same = 0, last = -1;
        for (int i = 0; i < count; i++)
        {
            uint link = links[at];
            byte b = (byte)link;
            at = link >> 8;
            if (same == 4)
            {
                for (int k = 0; k < b; k++)
                    Put((byte)last);
                (same, last) = (0, -1);
                continue;
            }
            same = b == last ? same + 1 : 1;
            last = b;
            Put(b);
        }
        if (~check != crc)
            throw Damaged();
        if (output.Length > MaxSize)
            throw Damaged();

        void Put(byte b)
        {
            output.WriteByte(b);
            check = s_crc[(byte)(check >> 24) ^ b] ^ check << 8;
        }
    }

    // CRC-32, its bits in the other order than the usual one
    private static readonly uint[] s_crc = Enumerable.Range(0, 256).Select(n =>
    {
        uint c = (uint)n << 24;
        for (int k = 0; k < 8; k++)
            c = (c & 0x80000000) != 0 ? 0x04c11db7 ^ c << 1 : c << 1;
        return c;
    }).ToArray();

    private static BadPatchException Damaged() => new("the patch is damaged");

    /// <summary>A Huffman table: the codes of a length follow each other.</summary>
    private sealed class Codes
    {
        private readonly int[] _first = new int[MaxLength + 2], _count = new int[MaxLength + 2], _at = new int[MaxLength + 2], _symbols;

        public Codes(int[] lengths)
        {
            _symbols = Enumerable.Range(0, lengths.Length).OrderBy(s => lengths[s]).ToArray();   // (OrderBy keeps the order of equals)
            foreach (int l in lengths)
                _count[l]++;
            for (int l = 1, code = 0, at = 0; l <= MaxLength; l++)
            {
                (_first[l], _at[l]) = (code, at);
                code = code + _count[l] << 1;
                at += _count[l];
            }
        }

        public int Read(Bits bits)
        {
            int code = 0;
            for (int l = 1; l <= MaxLength; l++)
            {
                code = code << 1 | bits.Read(1);
                if (code - _first[l] is >= 0 and var n && n < _count[l])
                    return _symbols[_at[l] + n];
            }
            throw Damaged();
        }
    }

    private sealed class Bits
    {
        private readonly ReadOnlyMemory<byte> _file;
        private int _at, _have;
        private ulong _bits;

        public Bits(ReadOnlyMemory<byte> file) => _file = file;

        public int Read(int count)
        {
            while (_have < count)
            {
                if (_at >= _file.Length)
                    throw Damaged();
                _bits = _bits << 8 | _file.Span[_at++];
                _have += 8;
            }
            _have -= count;
            return (int)(_bits >> _have & (1ul << count) - 1);
        }
    }
}
