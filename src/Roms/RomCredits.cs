using System.Text;

namespace Randomizer.Roms;

/// <summary>What a seed's ROM says of its own at the end: each scene's title and name, the totals its statistics are out of.</summary>
public sealed class SeedCredits
{
    /// <summary>Archipelago's staff roll, else the site's.</summary>
    public bool Archipelago { get; set; }
    /// <summary>The 16 scenes' titles (a second line after a line feed), the names under them.</summary>
    public List<string> Titles { get; set; } = new();
    public List<string> Names { get; set; } = new();
    /// <summary>The site's supporters it drew.</summary>
    public List<string> Supporters { get; set; } = new();
    /// <summary>The items in all, and those of Ganon's Tower.</summary>
    public int Items { get; set; } = 216;
    public int TowerItems { get; set; } = 22;
}

/// <summary>Reads them.</summary>
internal static class RomCredits
{
    private const int Scenes = 16, ScenePlaces = 0x76cc0, SceneTexts = 0x181500;
    private const int TitleRow = 19, SecondRow = 21, NameRow = 23;

    /// <summary>Null: a ROM without its own.</summary>
    public static SeedCredits Read(RomImage rom, bool archipelago)
    {
        if (!rom.Has(SceneTexts) || !rom.Has(ScenePlaces))
            return null;
        var credits = new SeedCredits { Archipelago = archipelago };
        for (int scene = 0; scene < Scenes; scene++)
        {
            string title = "", second = "", name = "";
            for (int at = SceneTexts + rom.Word(ScenePlaces + scene * 2), end = SceneTexts + rom.Word(ScenePlaces + scene * 2 + 2); at + 4 < end;)
            {
                int row = (rom.Byte(at) << 8 | rom.Byte(at + 1)) >> 5 & 31, letters = (rom.Byte(at + 2) << 8 | rom.Byte(at + 3)) / 2 + 1;
                string text = Text(rom, at + 4, letters, archipelago);
                if (row == TitleRow) title = text;
                else if (row == SecondRow) second = text;
                else if (row == NameRow) name = text;
                at += 4 + letters;   // (the other rows: the lower halves, an apostrophe's or a comma's other tile)
            }
            credits.Titles.Add(second.Length > 0 ? $"{title}\n{second}" : title);
            credits.Names.Add(name);
        }
        if (archipelago)
        {
            int total = Enumerable.Range(0, 3).Aggregate(0, (sum, i) => sum * 10 + Digit(rom.Byte(0x118c46 + i)));
            (credits.Items, credits.TowerItems) = (total, 20 + Digit(rom.Byte(0x118b6a)));
        }
        else
            for (int i = 0; i < 3; i++)
                credits.Supporters.Add(rom.Has(0x11803e + i * 0x3c) ? Text(rom, 0x11803e + i * 0x3c, 28, archipelago) : "");
        return credits;
    }

    private static int Digit(int letter) => letter - 0x53 is >= 0 and <= 9 and var d ? d : 0;

    // The small letters, the big ones, then each randomizer's own signs (the site's letters of a small size: big here).
    private const string SiteSigns = "'\"/.:_^&#@>?!~,-", ArchipelagoSigns = ".#/:  _";

    private static string Text(RomImage rom, int at, int letters, bool archipelago)
    {
        var text = new StringBuilder();
        for (int i = 0; i < letters; i++)
            text.Append(rom.Byte(at + i) switch
            {
                >= 0x1a and <= 0x33 and var c => (char)('A' + c - 0x1a), 0x34 => ',', 0x35 => '\'', 0x36 => '-', 0x37 or 0x52 => '.',
                >= 0x38 and <= 0x51 and var c => (char)('A' + c - 0x38), >= 0x53 and <= 0x5c and var c => (char)('0' + c - 0x53),
                >= 0x5d and <= 0x76 and var c => (char)('A' + c - 0x5d), 0x77 => '\'', 0x78 => '!',
                >= 0xa0 and <= 0xa6 and var c when archipelago => ArchipelagoSigns[c - 0xa0],
                >= 0xa0 and <= 0xb9 and var c when !archipelago => (char)('A' + c - 0xa0),
                >= 0xd9 and <= 0xe8 and var c when !archipelago => SiteSigns[c - 0xd9], _ => ' ',
            });
        return text.ToString().Trim();
    }
}
