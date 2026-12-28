namespace Randomizer.Alttpr;

/// <summary>
/// The parts of the site's own ROM (the game with the randomizer's changes) that the enemies' shuffle starts from, and what
/// a race hides: this generator has nothing of the game. Given by the mod, from the player's game.
/// </summary>
/// <param name="tables">Tables and lists, each byte where the ROM has it.</param>
/// <param name="header">A room's header (14 bytes, 320 rooms).</param>
/// <param name="sheet">A sheet of the scenery's pictures, uncompressed (three planes: 24 bytes a tile).</param>
internal sealed class GameRom(IEnumerable<(int At, byte[] Bytes)> tables, Func<int, byte[]> header, Func<int, byte[]> sheet)
{
    /// <summary>The player's: asked for when a seed needs it.</summary>
    public static Func<GameRom> Of { get; set; }
    public static GameRom Player => Of?.Invoke() ?? throw new InvalidOperationException("the game's own data are not given");

    public IReadOnlyList<(int At, byte[] Bytes)> Tables { get; } = tables.ToList();
    public byte[] Header(int number) => header(number);
    public byte[] Sheet(int number) => sheet(number);
}

/// <summary>The bytes of a seed's ROM that are known (the game's, then what the seed writes), and what is changed in them.</summary>
internal sealed class SeedBytes
{
    private readonly byte[] _bytes = new byte[0x200000];
    private readonly bool[] _known = new bool[0x200000];
    private readonly SortedSet<int> _changed = new();

    public SeedBytes(GameRom game, IEnumerable<(int At, byte[] Bytes)> seed)
    {
        foreach (var (at, bytes) in game.Tables.Concat(seed))
            Put(at, bytes);
    }

    /// <summary>What is written before anything is drawn.</summary>
    public void Put(int at, byte[] bytes)
    {
        bytes.CopyTo(_bytes, at);
        Array.Fill(_known, true, at, bytes.Length);
    }

    public byte this[int at]
    {
        get => _known[at] ? _bytes[at] : throw new InvalidOperationException($"the game's {at:x6} is not known");
        set => (_bytes[at], _known[at], _) = (value, true, _changed.Add(at));
    }

    public void Write(int at, params ReadOnlySpan<byte> bytes)
    {
        for (int i = 0; i < bytes.Length; i++)
            this[at + i] = bytes[i];
    }

    /// <summary>Where the console's address is in the file.</summary>
    public static int At(int address) => (address & 0x7f0000) >> 1 | address & 0x7fff;

    /// <summary>What was changed, each part that has no hole.</summary>
    public IEnumerable<(int At, byte[] Bytes)> Changes()
    {
        int from = -1, to = -1;
        foreach (int at in _changed)
        {
            if (at != to)
            {
                if (from >= 0)
                    yield return (from, _bytes[from..to]);
                from = at;
            }
            to = at + 1;
        }
        if (from >= 0)
            yield return (from, _bytes[from..to]);
    }
}
