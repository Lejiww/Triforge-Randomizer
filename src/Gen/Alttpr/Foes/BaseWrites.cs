// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <summary>
/// What Enemizer writes in every ROM before anything is drawn: its own code, the rooms' headers moved where there is room
/// and the pictures of two bosses' shells, read from the player's own ROM but for a few tiles that are Enemizer's own.
/// </summary>
internal sealed partial class BaseWrites
{
    private const int HeaderPointers = 0x271e2, Moved = 0x1b0375, Rooms = 320, HeaderSize = 14;

    private readonly GameRom _game;
    public List<(int At, byte[] Bytes)> Log { get; } = new();

    public BaseWrites(GameRom game) : this(game, false) { }

    private BaseWrites(GameRom game, bool archipelagos)
    {
        _game = game;
        if (archipelagos)
            WriteArchipelagos();
        else
            Write();
    }

    /// <summary>What Archipelago writes in the place of Enemizer's own.</summary>
    public static List<(int At, byte[] Bytes)> Archipelago(GameRom game) => new BaseWrites(game, true).Log;

    private void Own(int at, string bytes) => Log.Add((at, Convert.FromBase64String(bytes)));

    private void Headers()
    {
        var pointers = new byte[Rooms * 2];
        for (int room = 0; room < Rooms; room++)
            BitConverter.TryWriteBytes(pointers.AsSpan(room * 2), (ushort)((Moved & 0x7fff | 0x8000) + room * HeaderSize));
        Log.Add((HeaderPointers, pointers));
    }

    private void HeadersMoved()
    {
        var headers = new byte[Rooms * HeaderSize];
        for (int room = 0; room < Rooms; room++)
            _game.Header(room).CopyTo(headers, room * HeaderSize);
        Log.Add((Moved, headers));
    }

    private void Pictures(int at, params byte[][] parts) => Log.Add((at, parts.SelectMany(p => p).ToArray()));

    // some tiles of one of the game's sheets, from three planes to four (the fourth is empty)
    private byte[] Game(int sheet, int from, int count)
    {
        var (tiles, own) = (new byte[count * 32], _game.Sheet(sheet));
        for (int tile = 0; tile < count; tile++)
        {
            own.AsSpan((from + tile) * 24, 16).CopyTo(tiles.AsSpan(tile * 32));
            for (int line = 0; line < 8; line++)
                tiles[tile * 32 + 16 + line * 2] = own[(from + tile) * 24 + 16 + line];
        }
        return tiles;
    }
}
