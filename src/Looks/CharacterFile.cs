using System.Text;
using System.Text.RegularExpressions;
using Randomizer.Roms;

namespace Randomizer.Looks;

/// <summary>
/// A character to play instead of Link, as the randomizers' files hold one: .zspr and .spr (alttpr.com's), .apsprite
/// (Archipelago's: what changes from the game's Link), or a ROM with the character in it.
/// </summary>
internal sealed record CharacterFile(string Name, string Author, byte[] Sheet, byte[] Palette, byte[] Gloves)
{
    /// <summary>The files a character is read from.</summary>
    public static readonly string[] Kinds = { ".zspr", ".spr", ".apsprite" };

    private const int SheetSize = 0x7000, PaletteSize = 0x78, GlovesSize = 4;

    /// <summary>What a file holds, never more than a ROM.</summary>
    public const int MostBytes = 0x400200;

    /// <param name="link">The game's own Link: his sheet, his palettes, his gloves, one after the other.</param>
    /// <exception cref="InvalidDataException">It is none: why, for the player.</exception>
    public static CharacterFile Read(string file, byte[] bytes, byte[] link)
    {
        string name = Path.GetFileNameWithoutExtension(file);
        if (bytes.AsSpan().StartsWith("ZSPR"u8))
            return Zspr(name, bytes, link);
        if (file.EndsWith(".apsprite", StringComparison.OrdinalIgnoreCase))
            return Archipelago(name, bytes, link);
        byte[] palette = link[SheetSize..(SheetSize + PaletteSize)], gloves = link[(SheetSize + PaletteSize)..];
        switch (bytes.Length)
        {
            case SheetSize:
                return new(name, "", bytes, palette, gloves);
            case SheetSize + PaletteSize:
                // (the gloves' colors have the place of the bunny's and the red mail's last ones, which nothing shows)
                return new(name, "", bytes[..SheetSize], bytes[SheetSize..], [.. bytes[(SheetSize + 0x36)..(SheetSize + 0x38)], .. bytes[(SheetSize + 0x54)..(SheetSize + 0x56)]]);
            case SheetSize + PaletteSize + GlovesSize:
                return new(name, "", bytes[..SheetSize], bytes[SheetSize..(SheetSize + PaletteSize)], bytes[(SheetSize + PaletteSize)..]);
        }
        var rom = RomPatches.WithoutHeader(bytes);
        if (rom.Length is 0x100000 or 0x200000 or 0x400000)
            return new(name, "", rom[0x80000..0x87000], rom[0xdd308..0xdd380], rom[0xdedf5..0xdedf9]);
        throw new InvalidDataException("it holds no character");
    }

    private static CharacterFile Zspr(string name, byte[] file, byte[] link)
    {
        if (file.Length < 29 || file[4] != 1)
            throw new InvalidDataException("it is a newer kind of .zspr");
        long Word(int at) => BitConverter.ToUInt32(file, at);
        long sheet = Word(9), sheetSize = BitConverter.ToUInt16(file, 13), palette = Word(15), paletteSize = BitConverter.ToUInt16(file, 19);
        if (BitConverter.ToUInt16(file, 21) != 1 || sheetSize != SheetSize || sheet + sheetSize > file.Length || palette + paletteSize > file.Length)
            throw new InvalidDataException("it is not the picture of Link");
        if (paletteSize is not (0 or PaletteSize or PaletteSize + GlovesSize))
            throw new InvalidDataException("its colors are not Link's");
        int at = 29;
        string Said()
        {
            int from = at;
            if (from >= file.Length)
                return "";
            while (at + 1 < file.Length && (file[at] | file[at + 1]) != 0)
                at += 2;
            string said = Encoding.Unicode.GetString(file, from, at - from).Trim();
            at += 2;
            return said;
        }
        string own = Said(), author = Said();
        byte[] Cut(long from, int size) => file.AsSpan((int)from, size).ToArray();
        return new(own.Length > 0 ? own : name, author, Cut(sheet, SheetSize), paletteSize == 0 ? link[SheetSize..(SheetSize + PaletteSize)] : Cut(palette, PaletteSize),
            paletteSize == PaletteSize + GlovesSize ? Cut(palette + PaletteSize, GlovesSize) : link[(SheetSize + PaletteSize)..]);
    }

    // A few lines of YAML: its name, its author, its data (a bsdiff from the game's Link, in base 64), or none for Link himself.
    private static CharacterFile Archipelago(string name, byte[] file, byte[] link)
    {
        string text = Encoding.UTF8.GetString(file).TrimStart('\ufeff');
        string Said(string key) => Regex.Match(text, $@"^{key}:[ \t]*(.*(?:\n[ \t]+.*)*)", RegexOptions.Multiline) is { Success: true } m ? Plain(m.Groups[1].Value) : "";
        if (Said("min_format_version") != "1")
            throw new InvalidDataException("it is a newer kind of .apsprite");
        var data = Regex.Match(text, @"^data:[ \t]*!!binary[ \t]*(?:\||""|')?[-+]?\s*((?:[A-Za-z0-9+/=]+\s*)+)", RegexOptions.Multiline);
        var all = link;
        if (data.Success)
        {
            // (the last line may run into the next key, which has a colon)
            string code = string.Concat(data.Groups[1].Value.Split('\n').TakeWhile((l, i) => i == 0 || l.StartsWith(' ')).Select(l => l.Trim()));
            try { all = RomPatches.Bsdiff(Convert.FromBase64String(code), link); }
            catch (Exception ex) when (ex is FormatException or BadPatchException) { throw new InvalidDataException("it is damaged", ex); }
        }
        else if (Said("data") != "null")
            throw new InvalidDataException("it holds no character");
        if (all.Length != SheetSize + PaletteSize + GlovesSize)
            throw new InvalidDataException("it is damaged");
        return new(Said("name") is { Length: > 0 } own ? own : name, Said("author"), all[..SheetSize], all[SheetSize..(SheetSize + PaletteSize)], all[(SheetSize + PaletteSize)..]);
    }

    // A YAML text on one line: quoted or not, cut into several lines or not.
    private static string Plain(string value)
    {
        value = Regex.Replace(value.Trim(), @"\\\r?\n[ \t]*", "");
        value = Regex.Replace(value, @"[ \t]*\r?\n[ \t]*", " ");
        if (value.Length >= 2 && value[0] == '\'' && value[^1] == '\'')
            return value[1..^1].Replace("''", "'");
        if (value.Length < 2 || value[0] != '"' || value[^1] != '"')
            return value;
        return Regex.Replace(value[1..^1], @"\\(?:x([0-9A-Fa-f]{2})|u([0-9A-Fa-f]{4})|U([0-9A-Fa-f]{8})|(.))", m =>
        {
            string code = m.Groups[1].Value + m.Groups[2].Value + m.Groups[3].Value;
            if (code.Length > 0)
                return Convert.ToInt32(code, 16) is var c and (< 0xd800 or > 0xdfff) and < 0x110000 and >= 0 ? char.ConvertFromUtf32(c) : "";
            return m.Groups[4].Value switch { "n" or "t" or "r" => " ", "0" => "", var said => said };
        });
    }
}
