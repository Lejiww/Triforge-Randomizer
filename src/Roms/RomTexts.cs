using System.Text;

namespace Randomizer.Roms;

/// <summary>
/// The texts of a randomized ROM, one after the other in the order of the Japanese game's messages, then the randomizers'
/// own. Read as the texts of the mods are written ([2] the second line, [Waitkey]...), by the messages' numbers here.
/// </summary>
internal static class RomTexts
{
    private const int At = 0xe0000, Room = 0x7355;
    private const int End = 0xfb, Kanji = 0xfd, Command = 0xfe;
    private const int Last = 0x196;   // (Murahdahla's)
    private const int RabbitSays = 0xf1a8a, Rabbits = 0x197;   // (LDA #its message's number, in the code of the haunted grove's rabbit)

    /// <summary>The number of the randomizers' first own message.</summary>
    public const int FirstAdded = 0x18e;

    /// <summary>What the rabbit of the haunted grove says in the seeds of alttpr.com, the last.</summary>
    public const int OfTheRabbit = Rabbits + 2;

    /// <summary>Two messages of the start menu are not in the Japanese game: from there on, its numbers are two less.</summary>
    private static int Number(int message) => message <= 0x0a ? message : message + 2;

    /// <summary>The ROM's number of a message.</summary>
    public static int NumberThere(int message) => message <= 0x0a ? message : message - 2;

    // The cursors' own messages, the game's (as wide as its letters).
    private static bool IsCursor(int message) => message is <= 0x0a and not 4;

    /// <summary>
    /// Every text the ROM has (none: the file does not say them): an empty one is never shown, the conversation goes on
    /// without it; one written in Japanese is left out (a word of it in another: "...").
    /// </summary>
    public static Dictionary<int, string> Read(RomImage rom)
    {
        var texts = new Dictionary<int, string>();
        if (!rom.Has(At, 2) || rom.Byte(At) != End)
            return texts;
        int message = 0, at = At;
        var text = new StringBuilder();
        bool letters = false, known = true, lineStarts = true;
        void Done()
        {
            if (message > 0 && !IsCursor(message) && (letters || known && text.Length > 0))
                texts[Number(message)] = text.ToString() == Silent ? "" : text.ToString();
            text.Clear();
            (letters, known, lineStarts) = (false, true, true);
        }
        int last = rom.Word(RabbitSays) == (0xa9 | (Rabbits & 0xff) << 8) ? Rabbits : Last;
        while (message <= last && at < At + Room && rom.Has(at))
        {
            int code = rom.Byte(at++);
            if (code == End)
            {
                Done();
                message++;
                continue;
            }
            string written = code switch
            {
                0xf6 => "[Scroll]", 0xf7 => "[1]", 0xf8 => "[2]", 0xf9 => "[3]", 0xfa => "[Waitkey]", 0xfc => $"[Speed {rom.Byte(at++):d2}]",
                Kanji => Special(rom.Byte(at++)),
                Command => CommandOf(rom.Byte(at++), ref at),
                0xff => lineStarts ? "  " : " ",   // (as wide as the cursor: two of the game's)
                _ => Letter(code, rom.Archipelago),
            };
            if (code < 0xf6)
                lineStarts = false;
            else if (code is >= 0xf6 and <= 0xf9)
                lineStarts = true;
            letters |= written is { Length: 1 } && char.IsLetterOrDigit(written[0]);
            known &= written != null;
            if (written == null && !text.ToString().EndsWith(Unknown))
                written = Unknown;
            text.Append(written);
        }
        return texts;

        string CommandOf(int command, ref int next)
        {
            string name = command is >= 0x67 and <= 0x7e ? s_commands[command - 0x67] : null;
            if (command is not (0x6b or 0x6c or 0x6d or 0x6e or 0x77 or 0x78 or 0x79 or 0x7a))
                return name == null ? null : $"[{name}]";
            return $"[{name} {rom.Byte(next++):d2}]";
        }
    }

    private const string Unknown = "[...]", Silent = "[ScrollSpd 00][Window 04]";

    private static readonly string[] s_commands =
    {
        "NextPic", "Choose", "Item", "Name", "Window", "Number", "Position", "ScrollSpd", "Selchg", null, "Choose3", "Choose2",
        "Scroll", "1", "2", "3", "Color", "Wait", "Sound", "Speed", null, null, "Clear", "Waitkey",
    };

    // Archipelago's letters are the Japanese game's, all capitals; the site's have small ones, over signs of the game.
    private static string Letter(int code, bool archipelago) => code switch
    {
        >= 0xa0 and <= 0xa9 => ((char)('0' + code - 0xa0)).ToString(),
        >= 0xaa and <= 0xc3 => ((char)('A' + code - 0xaa)).ToString(),
        0xc4 or 0xc5 => "\"", 0xc6 => "?", 0xc7 => "!", 0xc8 => ",", 0xc9 => "-", 0xca => "[Left]", 0xcb => "[Right]", 0xcc => "[...]", 0xcd => ".", 0xce => "-",
        >= 0xd0 and <= 0xe9 when !archipelago => ((char)('a' + code - 0xd0)).ToString(),
        _ => (archipelago ? s_archipelagos : s_sites).GetValueOrDefault(code),
    };

    private static string Special(int code) => code switch
    {
        0x10 => "[Snake]", 0x11 => "[Ankh]", 0x12 => "[Waves]", 0x13 => "[Up]", 0x14 => "[Down]", 0x15 => "[Right]", 0x16 => "[Left]", _ => null,
    };

    private static readonly Dictionary<int, string> s_sites = new()
    {
        [0x99] = ">", [0x9b] = "[LinkL]", [0x9c] = "[LinkR]", [0x9d] = "'", [0x9f] = "[...]", [0xea] = ":",
    };

    private static readonly Dictionary<int, string> s_archipelagos = new()
    {
        [0xd2] = "[LinkL]", [0xd3] = "[LinkR]", [0xd8] = "'", [0xdd] = "[Snake]", [0xde] = "[Ankh]", [0xdf] = "[Waves]", [0xe0] = "[Up]", [0xe1] = "[Down]",
        [0xe2] = "[Right]", [0xe3] = "[Left]", [0xe4] = ">", [0xe5] = "[1HeartL]", [0xe6] = "[2HeartL]", [0xe7] = "[1HeartR]", [0xe8] = "[3HeartL]", [0xe9] = "[3HeartR]",
        [0xea] = "[4HeartL]", [0xeb] = "[4HeartR]",
    };
}
