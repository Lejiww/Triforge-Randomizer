using System.Buffers.Binary;

namespace Randomizer.Board;

/// <summary>The letters the designs are written with (the files of the mod's Fonts folder: FONTS.txt has their authors and licenses).</summary>
internal enum Font
{
    Barlow, BarlowCondensed, Poppins, Rajdhani, Chakra, Bebas, Audiowide, Righteous, AlfaSlab, Abril, Playfair, Cormorant, Cinzel, Medieval, Pirata, Patrick, Bangers, Typewriter, Mono,
    Terminal, Press, Silkscreen, Monoton,
}

/// <summary>A font's file, read for what the words need: how wide each letter is, how tall the capitals are, their outlines.</summary>
internal sealed class FontFile
{
    public static readonly string[] Files =
    [
        "Barlow-SemiBold", "BarlowCondensed-Bold", "Poppins-SemiBold", "Rajdhani-Bold", "ChakraPetch-Bold", "BebasNeue-Regular", "Audiowide-Regular", "Righteous-Regular", "AlfaSlabOne-Regular",
        "AbrilFatface-Regular", "PlayfairDisplaySC-Bold", "CormorantSC-Bold", "CinzelDecorative-Bold", "MedievalSharp", "PirataOne-Regular", "PatrickHand-Regular", "Bangers-Regular",
        "SpecialElite-Regular", "ShareTechMono-Regular", "VT323-Regular", "PressStart2P-Regular", "Silkscreen-Bold", "Monoton-Regular",
    ];

    /// <summary>The folder they are in.</summary>
    public static string Folder { get; set; }

    private static readonly FontFile[] s_read = new FontFile[Files.Length];

    public static FontFile Of(Font font) => s_read[(int)font] ??= new(File.ReadAllBytes(Path.Combine(Folder, Files[(int)font] + ".ttf")));

    private readonly byte[] _file;
    private readonly Dictionary<string, int> _tables = new();
    private readonly Dictionary<int, int> _glyphs = new();
    private readonly int _em, _wides, _count;
    private readonly bool _long;

    /// <summary>How tall a capital is, for a size of 1.</summary>
    public float Cap { get; }

    private FontFile(byte[] file)
    {
        _file = file;
        for (int i = 0, n = U16(4); i < n; i++)
            _tables[System.Text.Encoding.ASCII.GetString(file, 12 + i * 16, 4)] = (int)U32(12 + i * 16 + 8);
        int head = _tables["head"];
        (_em, _long, _wides, _count) = (U16(head + 18), S16(head + 50) != 0, U16(_tables["hhea"] + 34), U16(_tables["maxp"] + 4));
        ReadMap();
        Cap = Outline('H') is { Count: > 0 } h ? h.SelectMany(c => c).Max(p => p.Y) : 0.7f;
    }

    private int U16(int at) => BinaryPrimitives.ReadUInt16BigEndian(_file.AsSpan(at));
    private int S16(int at) => BinaryPrimitives.ReadInt16BigEndian(_file.AsSpan(at));
    private uint U32(int at) => BinaryPrimitives.ReadUInt32BigEndian(_file.AsSpan(at));

    // (the map of the letters every font of ours has: segments of the first 65,536)
    private void ReadMap()
    {
        int cmap = _tables["cmap"];
        for (int i = 0, n = U16(cmap + 2); i < n; i++)
        {
            int at = cmap + (int)U32(cmap + 4 + i * 8 + 4);
            if (U16(at) != 4)
                continue;
            int segments = U16(at + 6) / 2, ends = at + 14, starts = ends + segments * 2 + 2, deltas = starts + segments * 2, offsets = deltas + segments * 2;
            for (int s = 0; s < segments; s++)
                for (int c = U16(starts + s * 2), end = U16(ends + s * 2), o = U16(offsets + s * 2); c <= end && c != 0xffff; c++)
                {
                    int glyph = o == 0 ? c : U16(offsets + s * 2 + o + (c - U16(starts + s * 2)) * 2);
                    if (glyph != 0)
                        _glyphs[c] = glyph + S16(deltas + s * 2) & 0xffff;
                }
            return;
        }
    }

    public bool Has(char c) => _glyphs.ContainsKey(c);

    private float WidthOf(int glyph) => U16(_tables["hmtx"] + Math.Min(glyph, _wides - 1) * 4) / (float)_em;

    /// <summary>How wide a letter is, for a size of 1.</summary>
    public float Width(char c) => WidthOf(_glyphs.GetValueOrDefault(c));

    public float Width(string text)
    {
        float wide = 0;
        foreach (char c in text)
            wide += Width(c);
        return wide;
    }

    /// <summary>A letter's outline for a size of 1 (up is positive): closed lines, its curves cut in short ones.</summary>
    public List<List<(float X, float Y)>> Outline(char c)
    {
        var lines = new List<List<(float X, float Y)>>();
        Read(_glyphs.GetValueOrDefault(c), lines, 1, 0, 0, 1, 0, 0, 0);
        return lines;
    }

    private void Read(int glyph, List<List<(float X, float Y)>> lines, float a, float b, float c, float d, float dx, float dy, int deep)
    {
        int loca = _tables["loca"], glyf = _tables["glyf"];
        int at = glyf + (_long ? (int)U32(loca + glyph * 4) : U16(loca + glyph * 2) * 2), next = glyf + (_long ? (int)U32(loca + glyph * 4 + 4) : U16(loca + glyph * 2 + 2) * 2);
        if (glyph >= _count || at == next || deep > 5)
            return;
        int contours = S16(at), p = at + 10;
        if (contours < 0)
        {
            for (bool more = true; more;)
            {
                int flags = U16(p), other = U16(p + 2);
                p += 4;
                float x, y, m = 1, n = 0, o = 0, q = 1;
                if ((flags & 1) != 0) { (x, y) = (S16(p), S16(p + 2)); p += 4; }
                else { (x, y) = ((sbyte)_file[p], (sbyte)_file[p + 1]); p += 2; }
                if ((flags & 8) != 0) { m = q = S16(p) / 16384f; p += 2; }
                else if ((flags & 0x40) != 0) { (m, q) = (S16(p) / 16384f, S16(p + 2) / 16384f); p += 4; }
                else if ((flags & 0x80) != 0) { (m, n, o, q) = (S16(p) / 16384f, S16(p + 2) / 16384f, S16(p + 4) / 16384f, S16(p + 6) / 16384f); p += 8; }
                (x, y) = ((flags & 2) != 0 ? x / _em : 0, (flags & 2) != 0 ? y / _em : 0);
                Read(other, lines, a * m + c * n, b * m + d * n, a * o + c * q, b * o + d * q, a * x + c * y + dx, b * x + d * y + dy, deep + 1);
                more = (flags & 0x20) != 0;
            }
            return;
        }
        var ends = new int[contours];
        for (int i = 0; i < contours; i++, p += 2)
            ends[i] = U16(p);
        p += 2 + U16(p);
        int count = contours == 0 ? 0 : ends[^1] + 1;
        var flag = new byte[count];
        for (int i = 0; i < count; i++)
        {
            flag[i] = _file[p++];
            if ((flag[i] & 8) != 0)
                for (int times = _file[p++]; times > 0; times--, i++)
                    flag[i + 1] = flag[i];
        }
        var xs = Along(0x02, 0x10);
        var ys = Along(0x04, 0x20);
        for (int i = 0, from = 0; i < contours; from = ends[i++] + 1)
            lines.Add(Curve(Enumerable.Range(from, ends[i] - from + 1).Select(k => (a * xs[k] / _em + c * ys[k] / _em + dx, b * xs[k] / _em + d * ys[k] / _em + dy, (flag[k] & 1) != 0)).ToList()));

        int[] Along(int small, int same)
        {
            var to = new int[count];
            for (int i = 0, v = 0; i < count; i++)
            {
                if ((flag[i] & small) != 0) v += (flag[i] & same) != 0 ? _file[p++] : -_file[p++];
                else if ((flag[i] & same) == 0) { v += S16(p); p += 2; }
                to[i] = v;
            }
            return to;
        }
    }

    private static List<(float X, float Y)> Curve(List<(float X, float Y, bool On)> points)
    {
        var line = new List<(float X, float Y)>();
        int n = points.Count, first = points.FindIndex(p => p.On);
        if (n < 2)
            return line;
        var at = first >= 0 ? (points[first].X, points[first].Y) : ((points[0].X + points[^1].X) / 2, (points[0].Y + points[^1].Y) / 2);
        line.Add(at);
        for (int i = 1; i <= n; i++)
        {
            var p = points[(Math.Max(first, -1) + i + n) % n];
            if (p.On)
            {
                line.Add(at = (p.X, p.Y));
                continue;
            }
            var q = points[(Math.Max(first, -1) + i + 1 + n) % n];
            var to = q.On ? (q.X, q.Y) : ((p.X + q.X) / 2, (p.Y + q.Y) / 2);
            for (int k = 1; k <= 5; k++)
            {
                float t = k / 5f, u = 1 - t;
                line.Add((u * u * at.Item1 + 2 * u * t * p.X + t * t * to.Item1, u * u * at.Item2 + 2 * u * t * p.Y + t * t * to.Item2));
            }
            at = to;
            if (q.On)
                i++;
        }
        return line;
    }
}
