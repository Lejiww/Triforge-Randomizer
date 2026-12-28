// From Archipelago (worlds/alttp/Text.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Text;
using Randomizer.Alttpr;

namespace Randomizer.Archipelago;

/// <summary>Puts the texts in the letters and commands of the ROM: lines of 14 letters, three at a time.</summary>
internal static partial class Texts
{
    private const int Wide = 14, Most = 0x800, Name = 0x6a, Kanji = 1;

    private static readonly Dictionary<string, byte[]> s_commands = new()
    {
        ["{SPEED0}"] = [0x7a, 0x00], ["{SPEED1}"] = [0x7a, 0x01], ["{SPEED2}"] = [0x7a, 0x02], ["{SPEED6}"] = [0x7a, 0x06],
        ["{PAUSE1}"] = [0x78, 0x01], ["{PAUSE3}"] = [0x78, 0x03], ["{PAUSE5}"] = [0x78, 0x05], ["{PAUSE7}"] = [0x78, 0x07], ["{PAUSE9}"] = [0x78, 0x09],
        ["{INPUT}"] = [0x7e], ["{CHOICE}"] = [0x68], ["{ITEMSELECT}"] = [0x69], ["{CHOICE2}"] = [0x71], ["{CHOICE3}"] = [0x72], ["{HARP}"] = [0x79, 0x2d],
        ["{MENU}"] = [0x6d, 0x00], ["{BOTTOM}"] = [0x6d, 0x00], ["{NOBORDER}"] = [0x6b, 0x02], ["{CHANGEPIC}"] = [0x67, 0x67], ["{CHANGEMUSIC}"] = [0x67],
        ["{PAGEBREAK}"] = [0x7d], ["{INTRO}"] = [0x6e, 0x00, 0x77, 0x07, 0x7a, 0x03, 0x6b, 0x02, 0x67], ["{NOTEXT}"] = [0x6e, 0x00, 0x6b, 0x04],
        ["{IBOX}"] = [0x6b, 0x02, 0x77, 0x07, 0x7a, 0x03], ["{C:GREEN}"] = [0x77, 0x07], ["{C:YELLOW}"] = [0x77, 0x02],
    };

    // the commands that another number follows, and those the ROM has a code of its own for
    private static readonly byte[] s_followed = [0x6b, 0x6c, 0x6d, 0x6e, 0x77, 0x78, 0x79, 0x7a];
    private static readonly Dictionary<byte, byte> s_short = new() { [0x73] = 0xf6, [0x74] = 0xf7, [0x75] = 0xf8, [0x76] = 0xf9, [0x7e] = 0xfa, [0x7a] = 0xfc };

    private static readonly byte[] s_blank = [0, 0xff];
    private static readonly Dictionary<Rune, byte[]> s_letters = Letters();

    private static Dictionary<Rune, byte[]> Letters()
    {
        var letters = new Dictionary<Rune, byte[]>();
        void Add(byte before, (byte First, string Signs)[] table)
        {
            foreach (var (first, signs) in table)
                foreach (var (at, sign) in signs.EnumerateRunes().Index())
                    letters[sign] = [before, (byte)(first + at)];
        }
        Add(0, Signs.One);
        for (char c = 'a'; c <= 'z'; c++)
            letters[(Rune)c] = [0, (byte)(c + Signs.Letter)];
        for (char c = '0'; c <= '9'; c++)
            letters[(Rune)c] = [0, (byte)(c + Signs.Digit)];
        foreach (var (sign, codes) in Signs.Long)
            letters[Rune.GetRuneAt(sign, 0)] = codes;
        Add(Kanji, Signs.Kanji);
        return letters;
    }

    /// <summary>The names of the texts that can be changed.</summary>
    public static IEnumerable<string> AllNames => s_lines.Select(l => l.Name).Where(n => n is not ("end_pad_data" or "terminator"));
    public static bool Known(string name) => AllNames.Contains(name);

    /// <summary>All the game's texts as they are before the seed changes them.</summary>
    public static GameTexts All() => new(s_lines, s_unread, Codes);

    /// <param name="pause">A key is waited for every three lines.</param>
    /// <exception cref="NotSupportedException">It cannot be written: why.</exception>
    public static byte[] Codes(string text, bool pause = true)
    {
        var plain = Plain(text, pause);
        if (plain.Count + 7 * plain.Count(b => b == Name) + 2 > Most)
            throw new NotSupportedException("a text is too long: " + text[..40] + "...");
        var codes = new List<byte> { 0xfb };
        for (int i = 0; i < plain.Count; i++)
            switch (plain[i])
            {
                case 0xff: codes.Add(0xff); break;
                case 0: codes.Add(plain[++i]); break;
                case Kanji: codes.AddRange([0xfd, plain[++i]]); break;
                case var command:
                    if (s_short.TryGetValue(command, out byte own))
                        codes.Add(own);
                    else
                        codes.AddRange([0xfe, command]);
                    if (s_followed.Contains(command))
                        codes.Add(plain[++i]);
                    break;
            }
        return codes.ToArray();
    }

    // Cut in lines; a word longer than a line is cut where the line ends. (As in the original, after a word that fills a line exactly
    // the next one, if not longer than a line, is written right after it without a space.)
    private static List<byte> Plain(string text, bool pause)
    {
        text = text.ToUpperInvariant();
        var lines = new LinkedList<string>(text.Split('\n'));
        var codes = new List<byte>();
        int row = 0;
        bool filled = text.Contains("{INTRO}"), first = true;
        while (lines.First is { Value: var line })
        {
            lines.RemoveFirst();
            if (line.StartsWith('{'))
            {
                if (line == "{PAGEBREAK}")
                {
                    if (row % 3 != 0)
                        codes.Add(0x7e);   // (a key is waited for, unless one just was)
                    row = 0;
                }
                codes.AddRange(s_commands.TryGetValue(line, out var command) ? command : throw new NotSupportedException("no text command is called " + line));
                continue;
            }
            int room = Wide;
            var words = new LinkedList<string>(line.Split(' '));
            if (!first)
                codes.Add((byte)(row == 0 ? 0x74 : row == 1 ? 0x75 : 0x76));
            first = false;
            bool space = false;
            while (words.First is { Value: var word })
            {
                words.RemoveFirst();
                int length = Length(word);
                if (length > Wide)
                {
                    int cut = Cut(word, room);
                    words.AddFirst(word[cut..]);
                    lines.AddFirst(string.Join(' ', words));
                    Write(word[..cut]);
                    break;
                }
                if (length > room)
                {
                    words.AddFirst(word);
                    lines.AddFirst(string.Join(' ', words));
                    break;
                }
                if (space)
                    codes.AddRange(s_blank);
                space |= length < room;
                if (space)
                    room -= length + 1;
                Write(word);
            }
            if (filled && row < 3)
                for (int i = 0; i < room; i++)
                    codes.Add(0xff);
            bool more = lines.Count > 1 || lines.First is { Value: var next } && !next.StartsWith('{');
            row++;
            if (pause && row % 3 == 0 && more)
                codes.Add(0x7e);
            if (row >= 3 && more && lines.First.Value != "{PAGEBREAK}")
                codes.Add(0x73);
        }
        return codes;

        void Write(string word)
        {
            foreach (var sign in word.ToLowerInvariant().EnumerateRunes())
                codes.AddRange(s_letters.GetValueOrDefault(sign, s_blank));
        }
    }

    // some signs are wider, the player's name most
    private static int Width(Rune sign) => sign.Value switch { '@' => 4, '>' or '¼' or '½' or '♥' or 'ᚋ' or 'ᚌ' or 'ᚍ' or 'ᚎ' => 2, _ => 1 };
    private static int Length(string word) => word.EnumerateRunes().Sum(Width);

    private static int Cut(string word, int room)
    {
        int at = 0;
        foreach (var sign in word.EnumerateRunes())
        {
            room -= Width(sign);
            if (room < 0)
                break;
            at += sign.Utf16SequenceLength;
        }
        return at;
    }
}
