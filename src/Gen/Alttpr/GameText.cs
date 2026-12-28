// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text;

namespace Randomizer.Alttpr;

/// <summary>A text of the game as it is before the seed changes it: written, or already in the ROM's own codes.</summary>
internal readonly record struct TextLine(string Name, string Text, bool Pause = true, byte[] Codes = null)
{
    public TextLine(string name, byte[] codes) : this(name, null, true, codes) { }
}

/// <summary>Puts the texts in the letters and commands of the ROM: lines of 19 letters, three at a time.</summary>
internal static class GameText
{
    private const int Most = 2046, Wide = 19;

    private static readonly Dictionary<string, byte[]> s_commands = new()
    {
        ["{SPEED0}"] = [0xfc, 0x00], ["{SPEED2}"] = [0xfc, 0x02], ["{SPEED6}"] = [0xfc, 0x06],
        ["{PAUSE1}"] = [0xfe, 0x78, 0x01], ["{PAUSE3}"] = [0xfe, 0x78, 0x03], ["{PAUSE5}"] = [0xfe, 0x78, 0x05],
        ["{PAUSE7}"] = [0xfe, 0x78, 0x07], ["{PAUSE9}"] = [0xfe, 0x78, 0x09],
        ["{INPUT}"] = [0xfa], ["{CHOICE}"] = [0xfe, 0x68], ["{ITEMSELECT}"] = [0xfe, 0x69], ["{CHOICE2}"] = [0xfe, 0x71], ["{CHOICE3}"] = [0xfe, 0x72],
        ["{C:GREEN}"] = [0xfe, 0x77, 0x07], ["{C:YELLOW}"] = [0xfe, 0x77, 0x02], ["{HARP}"] = [0xfe, 0x79, 0x2d],
        ["{MENU}"] = [0xfe, 0x6d, 0x00], ["{BOTTOM}"] = [0xfe, 0x6d, 0x01], ["{NOBORDER}"] = [0xfe, 0x6b, 0x02],
        ["{CHANGEPIC}"] = [0xfe, 0x67, 0xfe, 0x67], ["{CHANGEMUSIC}"] = [0xfe, 0x67],
        ["{INTRO}"] = [0xfe, 0x6e, 0x00, 0xfe, 0x77, 0x07, 0xfc, 0x03, 0xfe, 0x6b, 0x02, 0xfe, 0x67],
        ["{IBOX}"] = [0xfe, 0x6b, 0x02, 0xfe, 0x77, 0x07, 0xfc, 0x03, 0xf7],
    };

    private const string Hiragana = "あいうえおやゆよかきくけこわをんさしすせそがぎぐたちつてとげござなにぬねのじずぜはひふへほぞだぢまみむめもづでどらりるれろばびぶべぼぱぴぷぺぽゃゅょっぁぃぅぇぉ";
    // (nothing at 0x7f)
    private const string Katakana = "アイウエオヤユヨカキクケコワヲンサシスセソガギグタチツテトゲゴザナニヌネノジズゼハヒフヘホゾダ\0マミムメモヅデドラリルレロバビブベボパピプペポャュョッァィゥェォ";

    private static readonly Dictionary<char, byte[]> s_signs = Signs();

    private static Dictionary<char, byte[]> Signs()
    {
        var signs = new Dictionary<char, byte[]>
        {
            [' '] = [0xff], ['≥'] = [0x99], ['…'] = [0x9f], ['?'] = [0xc6], ['!'] = [0xc7], [','] = [0xc8], ['-'] = [0xc9], ['.'] = [0xcd],
            ['~'] = [0xce], ['～'] = [0xce], [':'] = [0xea], ['\''] = [0x9d], ['’'] = [0x9d],
            ['@'] = [0xfe, 0x6a],     // the player's name
            ['>'] = [0x9b, 0x9c],     // Link's face
            ['%'] = [0xfd, 0x10], ['^'] = [0xfd, 0x11], ['='] = [0xfd, 0x12], ['↑'] = [0xfd, 0x13], ['↓'] = [0xfd, 0x14], ['→'] = [0xfd, 0x15], ['←'] = [0xfd, 0x16],
            ['¼'] = [0xe5, 0xe7], ['½'] = [0xe6, 0xe7], ['¾'] = [0xe8, 0xe9], ['♥'] = [0xea, 0xeb],
            ['ᚋ'] = [0xfe, 0x6c, 0x00], ['ᚌ'] = [0xfe, 0x6c, 0x01], ['ᚍ'] = [0xfe, 0x6c, 0x02], ['ᚎ'] = [0xfe, 0x6c, 0x03],
        };
        for (int i = 0; i < Hiragana.Length; i++)
            signs[Hiragana[i]] = [(byte)i];
        for (int i = 0; i < Katakana.Length; i++)
            if (Katakana[i] != '\0')
                signs[Katakana[i]] = [(byte)(0x50 + i)];
        for (int i = 0; i < 10; i++)
            signs[(char)('0' + i)] = [(byte)(0xa0 + i)];
        for (int i = 0; i < 26; i++)
            (signs[(char)('A' + i)], signs[(char)('a' + i)]) = ([(byte)(0xaa + i)], [(byte)(0xd0 + i)]);
        return signs;
    }

    private static readonly byte[] s_unknown = [0xff];

    /// <summary>What a letter is written with.</summary>
    public static byte[] Sign(char letter) => s_signs.GetValueOrDefault(letter, s_unknown);

    /// <param name="pause">A key is waited for every three lines.</param>
    public static byte[] Codes(string text, bool pause = true)
    {
        var codes = new List<byte> { 0xfb };
        var lines = text.Split('\n').SelectMany(l => Wrapped(l).Split('\n')).ToList();
        int row = 0, rows = lines[^1].StartsWith('{') ? lines.Count - 1 : lines.Count;
        bool wide = false;   // (the introduction's first box is filled with spaces: its colors come out wrong otherwise)
        foreach (var line in lines)
        {
            if (line.StartsWith('{'))
            {
                string command = line.Trim(s_blanks);
                if (command == "{NOTEXT}")
                    return [0xfb, 0xfe, 0x6e, 0x00, 0xfe, 0x6b, 0x04];
                if (s_commands.TryGetValue(command, out var bytes))
                    codes.AddRange(bytes);
                wide |= command == "{INTRO}";
                rows--;
                if (codes.Count > Most)
                    throw new Gen.FillException("a text is too long");
                continue;
            }
            if (row > 0)
                codes.Add((byte)(row == 1 ? 0xf8 : row >= 3 && row < lines.Count ? 0xf6 : 0xf9));   // (the 2nd line, the 3rd, the box scrolls)
            int written = 0;
            foreach (var rune in line.EnumerateRunes().Take(Wide))
            {
                codes.AddRange(rune.IsBmp && s_signs.TryGetValue((char)rune.Value, out var sign) ? sign : s_unknown);
                written++;
            }
            for (; wide && row < 3 && written < Wide; written++)
                codes.Add(0xff);
            row++;
            if (pause && row % 3 == 0 && rows > row)
                codes.Add(0xfa);
        }
        return codes.Take(Most).ToArray();
    }

    private static readonly char[] s_blanks = [' ', '\t', '\n', '\r', '\0', '\v'];
    private static int Length(string text) => text.EnumerateRunes().Count();

    // Cut between words, a word longer than a line left whole. (The site wraps plain letters and the others in two ways: how
    // the spaces at a line's end count is not the same.)
    private static string Wrapped(string line)
    {
        if (!line.All(char.IsAscii))
            return WrappedByWords(line);
        var text = new StringBuilder(line);
        for (int at = 0, start = 0, space = 0; at < line.Length; at++)
            if (line[at] == ' ')
            {
                if (at - start >= Wide)
                {
                    text[at] = '\n';
                    start = at + 1;
                }
                space = at;
            }
            else if (at - start >= Wide && start != space)
            {
                text[space] = '\n';
                start = space + 1;
            }
        return text.ToString();
    }

    private static string WrappedByWords(string line)
    {
        line = line.TrimEnd(s_blanks);
        if (Length(line) <= Wide)
            return line;
        string all = "", current = "";
        foreach (string word in line.Split(' '))
            if (Length(current + word) <= Wide)
                current += word + " ";
            else
            {
                if (current.Length > 0)
                    all += current.TrimEnd(s_blanks) + "\n";
                current = word + " ";
            }
        return all + current.Trim(s_blanks);
    }
}

/// <summary>All the game's texts, in the ROM's order.</summary>
internal sealed class GameTexts
{
    private const int Room = 0x7355;
    private readonly Dictionary<string, int> _places = new();
    private readonly Func<string, bool, byte[]> _written;
    private readonly byte[][] _codes;

    public GameTexts() : this(TextList.Lines, TextList.Unread, GameText.Codes) { }

    /// <param name="unread">The texts that are not shown.</param>
    /// <param name="written">A text in the ROM's codes, a key waited for every three lines or not.</param>
    public GameTexts(TextLine[] lines, string[] unread, Func<string, bool, byte[]> written)
    {
        (_written, _codes) = (written, new byte[lines.Length][]);
        for (int i = 0; i < _codes.Length; i++)
        {
            _places.Add(lines[i].Name, i);
            _codes[i] = lines[i].Codes ?? written(lines[i].Text, lines[i].Pause);
        }
        foreach (string name in unread)
            this[name] = "{NOTEXT}";
    }

    public string this[string name] { set => Set(name, value); }

    public void Set(string name, string text, bool pause = true) =>
        _codes[_places.TryGetValue(name, out int at) ? at : throw new Gen.FillException("no text is called " + name)] = _written(text, pause);

    public byte[] Bytes()
    {
        var all = _codes.SelectMany(c => c).ToArray();
        return all.Length <= Room ? all : throw new Gen.FillException("the texts are too long");
    }
}
