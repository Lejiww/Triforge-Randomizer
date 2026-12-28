// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
using System.Text.RegularExpressions;

namespace Randomizer.Alttpr.Doors;

/// <summary>Puts the texts in the letters and commands of the ROM as this randomizer does: its own way of cutting the lines.</summary>
internal static partial class Speech
{
    private const int Wide = 19;

    private static readonly Dictionary<string, byte[]> s_commands = new()
    {
        ["{SPEED0}"] = [0xfc, 0x00], ["{SPEED1}"] = [0xfc, 0x01], ["{SPEED2}"] = [0xfc, 0x02], ["{SPEED6}"] = [0xfc, 0x06],
        ["{PAUSE1}"] = [0xfe, 0x78, 0x01], ["{PAUSE3}"] = [0xfe, 0x78, 0x03], ["{PAUSE5}"] = [0xfe, 0x78, 0x05], ["{PAUSE7}"] = [0xfe, 0x78, 0x07],
        ["{PAUSE9}"] = [0xfe, 0x78, 0x09], ["{INPUT}"] = [0xfa], ["{CHOICE}"] = [0xfe, 0x68], ["{ITEMSELECT}"] = [0xfe, 0x69], ["{CHOICE2}"] = [0xfe, 0x71],
        ["{CHOICE3}"] = [0xfe, 0x72], ["{HARP}"] = [0xfe, 0x79, 0x2d], ["{MENU}"] = [0xfe, 0x6d, 0x00], ["{BOTTOM}"] = [0xfe, 0x6d, 0x00],
        ["{NOBORDER}"] = [0xfe, 0x6b, 0x02], ["{CHANGEPIC}"] = [0xfe, 0x67, 0xfe, 0x67], ["{CHANGEMUSIC}"] = [0xfe, 0x67], ["{PAGEBREAK}"] = [0xfe, 0x7d],
        ["{INTRO}"] = [0xfe, 0x6e, 0x00, 0xfe, 0x77, 0x07, 0xfc, 0x03, 0xfe, 0x6b, 0x02, 0xfe, 0x67], ["{NOTEXT}"] = [0xfe, 0x6e, 0x00, 0xfe, 0x6b, 0x04],
        ["{IBOX}"] = [0xfe, 0x6b, 0x02, 0xfe, 0x77, 0x07, 0xfc, 0x03], ["{C:GREEN}"] = [0xfe, 0x77, 0x07], ["{C:YELLOW}"] = [0xfe, 0x77, 0x02],
        ["{C:WHITE}"] = [0xfe, 0x77, 0x06], ["{C:INV_WHITE}"] = [0xfe, 0x77, 0x16], ["{C:INV_YELLOW}"] = [0xfe, 0x77, 0x12],
        ["{C:INV_GREEN}"] = [0xfe, 0x77, 0x17], ["{C:RED}"] = [0xfe, 0x77, 0x01], ["{C:INV_RED}"] = [0xfe, 0x77, 0x11],
    };

    [GeneratedRegex(@"^\{[A-Z0-9_:]+\}$")] private static partial Regex Alone();
    [GeneratedRegex(@"^\{[A-Z0-9_:]+\}")] private static partial Regex AtStart();
    [GeneratedRegex(@"(\{[A-Z0-9_:]+\})\.?$")] private static partial Regex AtEnd();

    /// <param name="pause">A key is waited for every three lines.</param>
    public static byte[] Codes(string text, bool pause = true)
    {
        var codes = new List<byte> { 0xfb };
        var lines = text.Split('\n').ToList();
        bool first = true, wide = text.Contains("{INTRO}");
        int row = 0;
        while (lines.Count > 0)
        {
            string line = Next(lines);
            if (Alone().IsMatch(line))
            {
                if (line == "{PAGEBREAK}")
                {
                    if (row % 3 != 0)
                        codes.Add(0xfa);
                    row = 0;
                }
                codes.AddRange(s_commands[line]);
                continue;
            }
            if (!first)
                codes.Add((byte)(row == 0 ? 0xf7 : row == 1 ? 0xf8 : 0xf9));
            first = false;
            int left = Wide;
            bool spaced = false;
            for (var words = line.Split(' ').ToList(); words.Count > 0;)
            {
                string word = Next(words), after = null;
                bool period = false;
                if (AtStart().Match(word) is { Success: true } start)
                {
                    codes.AddRange(s_commands[start.Value]);
                    word = word.Replace(start.Value, "");
                }
                if (AtEnd().Match(word) is { Success: true } end)
                {
                    after = end.Groups[1].Value;
                    word = word.Replace(after, "");
                    period = word.EndsWith('.');
                }
                string Whole(string rest) => after == null ? rest : period ? rest[..^1] + after + "." : rest + after;
                int length = Length(word);
                if (length > left || length > Wide)   // the rest goes to the next line: a word longer than one is cut
                {
                    int cut = length > Wide ? Fitting(word, left) : 0;
                    codes.AddRange(Letters(word[..cut]));
                    lines.Insert(0, string.Join(' ', words.Prepend(Whole(word[cut..]))));
                    break;
                }
                if (spaced)
                    codes.Add(0xff);
                spaced |= length < left;
                if (spaced)
                    left -= length + 1;
                codes.AddRange(Letters(period ? word[..^1] : word));
                if (after != null)
                    codes.AddRange(s_commands[after]);
                if (period)
                    codes.AddRange(Letters("."));
            }
            for (; wide && row < 3 && left > 0; left--)
                codes.Add(0xff);
            bool more = lines.Count > 1 || lines.Count > 0 && !lines[0].StartsWith('{');
            row++;
            if (pause && row % 3 == 0 && more)
                codes.Add(0xfa);
            if (row >= 3 && more && lines[0] != "{PAGEBREAK}")
                codes.Add(0xf6);
        }
        return codes.ToArray();
    }

    private static string Next(List<string> all)
    {
        string first = all[0];
        all.RemoveAt(0);
        return first;
    }

    private static IEnumerable<byte> Letters(string text) => text.SelectMany(GameText.Sign);

    // (the player's name takes four letters, Link's face and the hearts two)
    private static int Length(char c) => c switch { '@' => 4, '>' or '¼' or '½' or '♥' or 'ᚋ' or 'ᚌ' or 'ᚍ' or 'ᚎ' => 2, _ => 1 };
    private static int Length(string word) => word.Sum(Length);

    private static int Fitting(string word, int left)
    {
        int at = 0;
        while ((left -= Length(word[at])) >= 0)
            at++;
        return at;
    }
}
