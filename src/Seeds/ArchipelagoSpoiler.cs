using System.Text.RegularExpressions;

namespace Randomizer;

/// <summary>
/// Archipelago's spoiler, the text beside a multiworld's seeds ("AP_..._Spoiler.txt"): its players, their settings by the
/// names Archipelago shows, their entrances, medallions, bosses, shops, and what each location holds.
/// </summary>
internal sealed class ArchipelagoSpoiler
{
    public sealed class Ware
    {
        public string Item, Replacement;
        public int Price, ReplacementPrice, Times;
        public string Cost, ReplacementCost;
    }

    public sealed class Player
    {
        public string Name = "", Game = "";
        /// <summary>"Item Pool" -> "Normal".</summary>
        public readonly Dictionary<string, string> Settings = new();
        public readonly List<(string From, string Way, string To)> Entrances = new();
        /// <summary>"Misery Mire" -> "Ether"; "Pyramid Fairy" -> "Bottle (Bee)".</summary>
        public readonly Dictionary<string, string> Medallions = new(), Bottles = new(), Bosses = new();
        public readonly List<(string Region, bool TakeAny, List<Ware> Wares)> Shops = new();
        public readonly List<string> Start = new();
        /// <summary>Location -> what it holds and the player (their place) it is for.</summary>
        public readonly Dictionary<string, (string Item, int For)> Items = new();
    }

    private const string First = "Archipelago Version ";
    // no line of what is read past the settings is near this long
    private const int LongestLine = 1000;

    public string Version { get; private set; } = "";
    public string Seed { get; private set; } = "";
    public List<Player> Players { get; } = new();

    public static bool Is(string text) => text.TrimStart('\ufeff', ' ', '\r', '\n').StartsWith(First, StringComparison.Ordinal);

    /// <summary>A .txt that is one of these (its first letters are enough), not a note of the player's.</summary>
    public static bool IsFile(string path)
    {
        try
        {
            using var file = new StreamReader(path);
            var start = new char[First.Length + 8];
            return Is(new string(start, 0, file.ReadBlock(start, 0, start.Length)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>The spoiler's text read, null when it is none.</summary>
    public static ArchipelagoSpoiler Of(string text)
    {
        if (!Is(text))
            return null;
        var lines = text.TrimStart('\ufeff', ' ', '\r', '\n').Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
        var spoiler = new ArchipelagoSpoiler();
        if (Regex.Match(lines[0], @"^Archipelago Version (\S+)\s+-\s+Seed: (\S+)") is { Success: true } first)
            (spoiler.Version, spoiler.Seed) = (first.Groups[1].Value, first.Groups[2].Value);
        spoiler.Read(lines);
        return spoiler;
    }

    private static readonly Dictionary<string, string> s_sections = new()
    {
        ["Entrances:"] = "entrances", ["Medallions:"] = "medallions", ["Fairy Fountain Bottle Fill:"] = "bottles", ["Shops:"] = "shops",
        ["Starting Items:"] = "start", ["Locations:"] = "locations", ["Playthrough:"] = "", ["Unreachable Progression Items:"] = "", ["Paths:"] = "",
    };

    private void Read(string[] lines)
    {
        // the settings: the only player's right after the first lines, else each player's under "Player 2: Name"
        int i = 1;
        int count = 1;
        for (; i < lines.Length && !s_sections.ContainsKey(lines[i]) && !lines[i].StartsWith("Bosses"); i++)
        {
            var line = lines[i];
            if (line.StartsWith("Players: ") && int.TryParse(line["Players: ".Length..], out int players))
                count = players;
            if (count > 1 && Regex.Match(line, @"^Player (\d+): (.*)$") is { Success: true } named)
                Players.Add(new Player { Name = named.Groups[2].Value });
            else if (count <= 1 && Players.Count == 0 && line.StartsWith("Game: "))
                Players.Add(new Player());
            if (Players.Count > 0 && line.IndexOf(':') is int at and > 0 && !line.StartsWith("Player "))
            {
                // (a name may hold a colon, never the value's side: names end at the 33rd letter or at their own colon)
                var (key, value) = line.Length > 33 && line[..33].TrimEnd().EndsWith(':') ? (line[..33].TrimEnd()[..^1], line[33..]) : (line[..at], line[(at + 1)..]);
                if (key == "Game")
                    Players[^1].Game = value.Trim();
                else
                    Players[^1].Settings[key] = value.Trim();
            }
        }

        string section = "";
        List<Ware> shop = null;
        Player boss = null;
        for (; i < lines.Length; i++)
        {
            var line = lines[i];
            if (s_sections.TryGetValue(line, out var next))
            {
                (section, shop) = (next, null);
                continue;
            }
            if (Regex.Match(line, @"^Bosses(?: \((.*)\))?:$") is { Success: true } bosses)
            {
                (section, boss) = ("bosses", bosses.Groups[1].Success ? Players.Find(p => p.Name == bosses.Groups[1].Value) : Players.FirstOrDefault());
                continue;
            }
            if (line.Length is 0 or > LongestLine || section.Length == 0 || Players.Count == 0)
                continue;
            switch (section)
            {
                case "entrances":
                    if (Regex.Match(line, @"^(.*?) (<=>|=>|<=) (.*)$") is { Success: true } link)
                    {
                        var (whose, from) = Prefixed(link.Groups[1].Value);
                        whose.Entrances.Add((from, link.Groups[2].Value, link.Groups[3].Value));
                    }
                    break;
                case "medallions" or "bottles":
                    if (Regex.Match(line, @"^(.*?) \((.*)\): (.*)$") is { Success: true } said)
                        (section == "medallions" ? Named(said.Groups[2].Value).Medallions : Named(said.Groups[2].Value).Bottles)[said.Groups[1].Value] = said.Groups[3].Value;
                    break;
                case "bosses":
                    if (boss != null && line.Trim().Split(": ", 2) is [var place, var who])
                        boss.Bosses[place] = who;
                    break;
                case "shops":
                    if (Regex.Match(line, @"^(\S.*) \[(Shop|Take Any)\]$") is { Success: true } named)
                    {
                        var (region, whose) = Whose(named.Groups[1].Value);
                        Players[whose].Shops.Add((region, named.Groups[2].Value == "Take Any", shop = new List<Ware>()));
                    }
                    else if (shop != null && ReadWare(line.Trim()) is { } ware)
                        shop.Add(ware);
                    break;
                case "start":
                    var (start, owner) = Whose(line);
                    Players[owner].Start.Add(start);
                    break;
                case "locations":
                    // "Location (Player): Item (Player)", a location's name may hold ": " in other games
                    int cut = Players.Count > 1 ? Cut(line) : line.IndexOf(": ", StringComparison.Ordinal);
                    if (cut > 0)
                    {
                        var (location, at) = Whose(line[..cut]);
                        var (item, to) = Whose(line[(cut + 2)..]);
                        Players[at].Items[location] = (item, to);
                    }
                    break;
            }
        }
    }

    // "Rupees (50) - 1 Hearts x 1, Green Potion - 31 Bombs"
    private static Ware ReadWare(string line)
    {
        var m = Regex.Match(line, @"^(.+?) - ([0-9]{1,6}) (\w+(?: \w+)*?)(?: x ([0-9]{1,6})(?:, (.+) - ([0-9]{1,6}) (\w+(?: \w+)*))?)?$");
        return !m.Success ? null : new Ware
        {
            Item = m.Groups[1].Value, Price = int.Parse(m.Groups[2].Value), Cost = m.Groups[3].Value,
            Times = m.Groups[4].Success ? int.Parse(m.Groups[4].Value) : 0,
            Replacement = m.Groups[5].Success ? m.Groups[5].Value : null,
            ReplacementPrice = m.Groups[6].Success ? int.Parse(m.Groups[6].Value) : 0, ReplacementCost = m.Groups[7].Success ? m.Groups[7].Value : null,
        };
    }

    private Player Named(string name) => Players.Find(p => p.Name == name) ?? Players[0];   // (alone: the header does not say the name)

    // "Mushroom (Anna)": what is said, and the player's place
    private (string What, int Player) Whose(string said)
    {
        if (Players.Count > 1)
            for (int p = 0; p < Players.Count; p++)
                if (said.EndsWith($" ({Players[p].Name})", StringComparison.Ordinal))
                    return (said[..^(Players[p].Name.Length + 3)], p);
        return (said, 0);
    }

    private (Player Player, string What) Prefixed(string said) =>
        Players.Count > 1 && Players.Find(p => said.StartsWith(p.Name + ": ", StringComparison.Ordinal)) is { } player
            ? (player, said[(player.Name.Length + 2)..]) : (Players[0], said);

    private int Cut(string line)
    {
        foreach (var p in Players)
            if (line.IndexOf($" ({p.Name}): ", StringComparison.Ordinal) is int at and > 0)
                return at + p.Name.Length + 3;
        return -1;
    }
}
