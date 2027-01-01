using System.Text.Json;

namespace Randomizer.Roms;

/// <summary>
/// A randomized ROM as its randomizer wrote it, only to be read: the mod plays what it says, nothing of it runs or is
/// made. It is either whole (a ROM file, a patch put on the player's own ROM) or only the bytes a patch changes
/// (alttpr.com's .json): the others are not known, and what asks for them is told so. <see cref="Keep"/> writes the part of
/// a whole one that the seed is made of: a game file keeps that, never the ROM.
/// </summary>
internal sealed class RomImage
{
    public const int Size = 0x200000;

    private readonly byte[] _bytes = new byte[Size];
    private readonly bool[] _known = new bool[Size];
    private byte[] _written;   // as it was in the file, before any deciphering

    /// <summary>Its items were ciphered (a race): they are for the game, never shown.</summary>
    public bool Ciphered { get; private set; }

    /// <summary>A ROM file's bytes, null when it is none of a randomizer's (they are 2 MB); a copier's header is skipped.</summary>
    public static RomImage Of(byte[] rom)
    {
        int start = rom.Length % 0x8000 == 0x200 ? 0x200 : 0;
        if (rom.Length - start < Size)
            return null;
        var image = new RomImage();
        Array.Copy(rom, start, image._bytes, 0, Size);
        Array.Fill(image._known, true);
        image._written = image._bytes[..];
        image.Decipher();
        return image;
    }

    /// <summary>What a patch writes: a list of { "address": [bytes] }, the last one written at a place stays. Null when
    /// the file has none.</summary>
    public static RomImage Of(JsonElement patch)
    {
        if (patch.ValueKind != JsonValueKind.Array || patch.GetArrayLength() == 0)
            return null;
        var image = new RomImage();
        foreach (var part in patch.EnumerateArray())
        {
            if (part.ValueKind != JsonValueKind.Object)
                continue;
            foreach (var write in part.EnumerateObject())
            {
                if (!int.TryParse(write.Name, out int at))
                    continue;
                if (write.Value.ValueKind == JsonValueKind.String && write.Value.TryGetBytesFromBase64(out var bytes))
                    foreach (byte b in bytes)
                        image.Write(at++, b);
                else if (write.Value.ValueKind == JsonValueKind.Array)
                    foreach (var b in write.Value.EnumerateArray())
                        image.Write(at++, b.ValueKind == JsonValueKind.Number && b.TryGetInt32(out int value) ? (byte)value : (byte)0);
            }
        }
        image.Decipher();
        return image;
    }

    private void Write(int at, byte value)
    {
        if (at is >= 0 and < Size)
            (_bytes[at], _known[at]) = (value, true);
    }

    // The tables the randomizers write in, all that a seed is made of (nothing of the game's own pictures or sounds).
    private static readonly (int At, int Count)[] s_kept =
    {
        (0x7fc0, 21), (Chests, ChestCount * 3), (0xeda1, 8),              // the title; the chests, the chest game
        (0x4d62e, 0x250), (0x4d87e, 0x80), (0x4ba1d, 0x40),               // the rooms' lists of sprites, the flying tiles
        (0x159a8, 1), (0x15592, 0x85), (0x15b8c, 0x67b), (0xdb84c, 0x13), (0xdbb73, 0x81),               // the dungeons' music, the exits, the holes, the doors
        (0x37a78, 56), (0x37993, 1), (0x329c4, 5), (0xefbd4, 3), (0xe82cc, 1),   // the prizes
        (0x348ff, 1), (0x3493b, 1), (0x2f539, 1), (0x6b173, 0x1e6), (0x3742d, 30),   // the bottles; the enemies' health, damage
        (0xf1a8a, 2),                                                     // whether the haunted grove's rabbit speaks
        (0x34fd6, 1), (0x36dd0, 1), (0x3ada7, 3), (0x45c42, 3), (0x6d253, 1), (0x6d263, 1),   // the fairies, the powder, the cape, the cane; Link's uncle
        (0x76cc0, 34), (0x11803e, 0x94), (0x118b6a, 1), (0x118c46, 3),    // the end's titles, supporters and totals
        (0x140000, 0x68), (0x178000, 0x400), (0x180000, 0x8000), (0xe0000, 0x7356),   // the randomizers' own tables, their texts
    };

    /// <summary>The seed's part of a whole ROM, as a patch that <see cref="Of(JsonElement)"/> reads back: what was
    /// ciphered stays so.</summary>
    public void Keep(Utf8JsonWriter json)
    {
        json.WriteStartArray();
        json.WriteStartObject();
        foreach (var (at, count) in s_kept.Concat(RomLocations.Alone(this).Select(at => (at, 1))).Concat(RomEnemies.Kept(this)).Concat(BetaRom.Kept(this)))
            json.WriteBase64String(at.ToString(), _written.AsSpan(at, count));
        json.WriteEndObject();
        json.WriteEndArray();
    }

    /// <summary>Tells a seed from another by its title and its items as the file writes them (ten letters).</summary>
    public string Digest()
    {
        using var sha = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA1);
        foreach (var (at, count) in new[] { (0x7fc0, 21), (Chests, ChestCount * 3), (0x180000, 32), (0x180140, 32), (0x140000, 0x68) }
            .Concat(BetaRom.PrizesShuffled(this) ? new[] { (BetaRom.Prize(0).At, RomLocations.Prizes.Length) } : Array.Empty<(int, int)>()))
            sha.AppendData((_written ?? _bytes).AsSpan(at, count));
        return Convert.ToHexString(sha.GetHashAndReset())[..10];
    }

    // (an address may come from a damaged file: what is out of the ROM is not said either)
    private bool Said(int at) => at is >= 0 and < Size && _known[at];

    public bool Has(int at, int count = 1)
    {
        for (int i = 0; i < count; i++)
            if (!Said(at + i))
                return false;
        return true;
    }

    /// <summary>A byte, or <paramref name="absent"/> when the patch does not say it.</summary>
    public int Byte(int at, int absent = 0) => Said(at) ? _bytes[at] : absent;
    public bool Flag(int at, bool absent = false) => Said(at) ? _bytes[at] != 0 : absent;
    /// <summary>Two bytes; of one that is alone, the other as it is when it is absent (the entrances' randomizer writes the
    /// pieces to find on one).</summary>
    public int Word(int at, int absent = 0) => !Said(at) && !Said(at + 1) ? absent : Byte(at, Math.Max(absent, 0) & 0xff) | Byte(at + 1, Math.Max(absent, 0) >> 8) << 8;
    /// <summary>Bytes in a row, null when the patch does not say them all.</summary>
    public byte[] Bytes(int at, int count) => Has(at, count) ? _bytes[at..(at + count)] : null;

    /// <summary>The 21 letters of the cartridge's title: each randomizer signs there ("VT abcdefghij", "AP068_1_...").</summary>
    public string Title => Has(0x7fc0, 21)
        ? new string(_bytes[0x7fc0..0x7fd5].TakeWhile(b => b != 0).Select(b => b is >= 0x20 and < 0x7f ? (char)b : ' ').ToArray()).Trim() : "";

    /// <summary>Archipelago's ROM (else alttpr.com's: the two bases are close, their tables are not all the same).</summary>
    public bool Archipelago => Title is ['A' or 'X', 'P', _, _, _, _, ..] title && title[2..5].All(char.IsAsciiDigit);
    /// <summary>The one of its beta ("XP607_1_..."): <see cref="BetaRom"/>.</summary>
    public bool Beta => Archipelago && Title[0] == 'X';

    // A race's items (both randomizers do the same, as their game reads it: decryption.asm, Rom.py's encrypt): the chests'
    // table is cut in two, its 168 rooms then its 168 items, and the tables of items are ciphered with a key the ROM
    // holds. They are put back here as in any other ROM: what reads them has nothing to know of it.
    private const int IsEncrypted = 0x180087, Key = 0x1800b0;
    internal const int Chests = 0xe96c, ChestPlayers = 0x186140, ChestCount = 168;

    private void Decipher()
    {
        if (Word(IsEncrypted) != 1 || Bytes(Key, 16) is not { } key)
            return;
        Ciphered = true;
        Decipher(0x180000, 32, key);
        Decipher(0x180140, 32, key);
        Join(Chests, key);
        if (Alttpr.Doors.Pots.AreIn(this))
            Decipher(Alttpr.Doors.Pots.Table, Alttpr.Doors.Pots.TableSize, key);
        if (!Archipelago)
            return;
        Decipher(0xeda1, 8, key);      // (the chest game's prizes)
        Decipher(0x186338, 56, key);   // (whose each item of the two first tables is)
        Join(ChestPlayers, key);
    }

    private void Decipher(int at, int count, byte[] key)
    {
        for (int i = 0; i + 8 <= count; i += 8)
            if (Has(at + i, 8))
                RomCipher.Decode(_bytes.AsSpan(at + i, 8), key);
    }

    // rooms (2 bytes each), then the items -> room, item, room, item...
    private void Join(int at, byte[] key)
    {
        if (!Has(at, ChestCount * 3))
            return;
        Decipher(at + ChestCount * 2, ChestCount, key);
        var split = _bytes[at..(at + ChestCount * 3)];
        for (int i = 0; i < ChestCount; i++)
            (_bytes[at + i * 3], _bytes[at + i * 3 + 1], _bytes[at + i * 3 + 2]) = (split[i * 2], split[i * 2 + 1], split[ChestCount * 2 + i]);
    }
}
