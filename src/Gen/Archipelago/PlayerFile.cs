// From Archipelago (Generate.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Text.RegularExpressions;
using Randomizer.Options;

namespace Randomizer.Archipelago;

/// <summary>What a player's file gives once drawn: the name (null: none said) and the value of every setting.</summary>
internal sealed record DrawnFile(string Name, OptionSet Settings);

/// <summary>
/// A player's file: values, or several with their weights; options linked together; triggers, which change some values when
/// another has been drawn. Drawn in the order Archipelago draws them.
/// </summary>
internal sealed partial class PlayerFile
{
    public const string Game = "A Link to the Past";
    private const int MostLetters = 1 << 20, MostPlayers = 255;
    private readonly YamlMap _said;

    public PlayerFile(YamlMap said) => _said = said;

    /// <summary>The players of a file, one after the other.</summary>
    /// <exception cref="YamlException">It is no YAML.</exception>
    /// <exception cref="PlayerFileException">It is not a player's file.</exception>
    public static List<PlayerFile> Read(string text)
    {
        if (text.Length > MostLetters)
            throw new PlayerFileException("too long for a player's file");
        var files = new List<PlayerFile>();
        foreach (var document in Yaml.Read(text).Where(d => d != null))
        {
            var said = document as YamlMap ?? throw new PlayerFileException("it is not a player's file");
            long times = !said.Has("quantity") ? 1 : said["quantity"] is long and > 0 and <= MostPlayers and var n ? n : throw new PlayerFileException($"\"quantity\" is a number from 1 to {MostPlayers}");
            if (files.Count + times > MostPlayers)
                throw new PlayerFileException($"more than {MostPlayers} players in the file");
            for (; times > 0; times--)
                files.Add(new(said));
        }
        return files;
    }

    /// <summary>What the file says, as it is written.</summary>
    public YamlMap Said => _said;

    /// <summary>What it says of itself, "" when it says nothing.</summary>
    public string Description => _said["description"] is string words ? words : "";

    /// <summary>What it says that this game has no setting for (not used, as Archipelago does not).</summary>
    public List<string> Unknown { get; } = [];

    /// <param name="draws">Everyone's: the players' files draw one after the other.</param>
    /// <exception cref="PlayerFileException">What it asks for is not possible: why.</exception>
    public DrawnFile Draw(PythonRandom draws)
    {
        var said = (YamlMap)Yaml.Copy(_said);
        if (said.Has("linked_options"))
            Link(said, draws);
        var known = new HashSet<object> { "triggers" };
        if (said.Has("triggers"))
            Trigger(said, said["triggers"], known, draws);
        Require(said["requires"] as YamlMap);
        foreach (string key in (ReadOnlySpan<string>)["local_items", "non_local_items", "start_inventory", "start_hints", "start_location_hints", "exclude_locations", "priority_locations", "item_links", "plando_items"])
            if (said.Has(key))
                throw new PlayerFileException($"{key} must be in the game's part of the file");

        var game = OptionRules.One(said["game"], draws);
        if (game is not Game)
            throw new PlayerFileException(game == null ? "the file does not say which game it is for"
                : OptionText.Said(game) == Roms.BetaRom.Game ? $"settings for Archipelago's beta, which makes its games itself: open the {Roms.BetaRom.Ending} or the .zip it gives"
                : $"the file is for {OptionText.Said(game)}");
        var mine = said[Game] as YamlMap ?? throw new PlayerFileException($"nothing about {Game} in the file");
        foreach (var key in mine.Keys.Concat(said.Keys))
            if (key is string word && word.StartsWith('+') || key is string other && other.StartsWith('-'))
                throw new PlayerFileException($"\"{key}\": only a trigger can add or take away");
        if (mine.Has("triggers"))
        {
            Trigger(said, mine["triggers"], known, draws);
            mine = said[Game] as YamlMap ?? throw new PlayerFileException($"nothing about {Game} in the file");
        }

        var name = OptionRules.One(said["name"], draws);
        foreach (var rule in OptionRules.Common)
            OptionRules.Draw(rule, said.Has(rule.Key) ? Chosen(rule, said[rule.Key], Standard(rule)) : rule.Default, draws);
        var settings = OptionLists.Archipelago.Default.Copy();
        foreach (var rule in OptionRules.All)
        {
            object value = !mine.Has(rule.Key) ? Standard(rule) : rule.Weighted ? Chosen(rule, mine[rule.Key], null) : mine[rule.Key];
            string drawn = OptionRules.Draw(rule, value, draws);
            if (rule.Read != OptionRead.Removed)
                settings[rule.Key] = drawn;
        }

        Unknown.Clear();
        Unknown.AddRange(mine.Keys.Where(k => !known.Contains(k) && !(k is string word && (Array.Exists(OptionRules.All, r => r.Key == word)
            || word is "sprite" or "sprite_pool" or "random_sprite_on_event"))).Select(OptionText.Said));
        return new(name == null ? null : OptionText.Said(name), settings);

        // (one with nothing to choose among is said as nothing)
        object Chosen(OptionRule rule, object of, object otherwise)
        {
            try
            {
                return OptionRules.One(of, draws, otherwise);
            }
            catch (PlayerFileException e)
            {
                throw new PlayerFileException($"{rule.Key}: {e.Message}");
            }
        }
    }

    private static object Standard(OptionRule rule) => rule.Read switch
    {
        OptionRead.Counts => new YamlMap(),
        OptionRead.Number => long.Parse(rule.Default, System.Globalization.CultureInfo.InvariantCulture),
        OptionRead.Items or OptionRead.Places or OptionRead.Links or OptionRead.PlannedItems or OptionRead.PlannedTexts or OptionRead.PlannedWays => new List<object>(),
        _ => rule.Default,
    };

    private static void Require(YamlMap asked)
    {
        if (asked == null)
            return;
        Newer(asked["version"], OptionRules.Version, $"the file is for Archipelago {{0}}; this one is {OptionRules.Version}", false);
        if (asked["game"] is not YamlMap games || games[Game] is not { } mine)
            return;
        var (least, most) = mine is YamlMap both ? (both["min"], both["max"]) : (mine, null);
        Newer(least, OptionRules.WorldVersion, $"the file is for a newer {Game} ({{0}}; this one is {OptionRules.WorldVersion})", false);
        Newer(most, OptionRules.WorldVersion, $"the file is for an older {Game} ({{0}}; this one is {OptionRules.WorldVersion})", true);

        static void Newer(object said, string here, string why, bool older)
        {
            if (said == null)
                return;
            string word = OptionText.Said(said);
            if (!Version.TryParse(word, out var there))
                throw new PlayerFileException($"\"{word}\" is no version");
            int by = there.CompareTo(Version.Parse(here));
            if (older ? by < 0 : by > 0)
                throw new PlayerFileException(string.Format(why, word));
        }
    }

    // ---- what changes the other values --------------------------------------------------------------------------------
    private static void Link(YamlMap said, PythonRandom draws)
    {
        foreach (var one in said["linked_options"] as List<object> ?? throw new PlayerFileException("linked_options: a list is expected"))
        {
            var link = one as YamlMap;
            string name = link != null && link.Has("name") ? OptionText.Said(link["name"]) : throw new PlayerFileException("one of the linked_options has no name");
            try
            {
                if (OptionRules.Chance(link["percentage"], draws))
                    Change(said, link["options"]);
            }
            catch (PlayerFileException e)
            {
                throw new PlayerFileException($"linked_options, \"{name}\": {e.Message}");
            }
        }
    }

    private static void Trigger(YamlMap said, object triggers, HashSet<object> known, PythonRandom draws)
    {
        // (what they change is changed for them too: they are read as they were at first)
        said["_Generator_Version"] = OptionRules.Version;
        int number = 0;
        foreach (var one in Yaml.Copy(triggers) as List<object> ?? throw new PlayerFileException("triggers: a list is expected"))
        {
            number++;
            try
            {
                var trigger = one as YamlMap ?? throw new PlayerFileException("it says nothing");
                var part = trigger["option_category"] is { } category && !(category is "") ? Part(said, category) : said;
                var key = OptionRules.One(trigger["option_name"], draws);
                var asked = OptionRules.One(trigger["option_result"], draws);
                var result = part.Has(key) ? OptionRules.One(part[key], draws) : null;
                part[key] = result;
                if (Yaml.Same(result, asked) && OptionRules.Chance(trigger.Has("percentage") ? OptionRules.One(trigger["percentage"], draws, 100L) : 100L, draws))
                    Change(said, trigger["options"]);
                known.Add(key);
            }
            catch (PlayerFileException e)
            {
                throw new PlayerFileException($"trigger {number}: {e.Message}");
            }
        }
    }

    private static YamlMap Part(YamlMap said, object category) =>
        said[category] as YamlMap ?? throw new PlayerFileException($"nothing about {OptionText.Said(category)} in the file");

    private static void Change(YamlMap said, object changes)
    {
        foreach (var (category, options) in changes as YamlMap ?? throw new PlayerFileException("it does not say what it changes (options)"))
            Merge(category is null or "" ? said : Part(said, category), options as YamlMap ?? throw new PlayerFileException("what it changes is not said as options and their values"));
    }

    // "key: value" takes the place of what was there, "+key" adds to it, "-key" takes away from it.
    private static void Merge(YamlMap to, YamlMap changes)
    {
        var changed = new YamlMap();
        foreach (var (key, value) in changes)
        {
            string word = key as string ?? OptionText.Said(key), name = word.TrimStart('+', '-');
            if (!(word.StartsWith('+') || word.StartsWith('-')) || !to.Has(name))
            {
                changed[key is string ? name : key] = Yaml.Copy(value);
                continue;
            }
            bool more = word[0] == '+';
            switch (value)
            {
                case List<object> list when to[name] is List<object> there:
                    if (more)
                        there.AddRange(list.ToList());
                    else
                        foreach (var gone in list)
                            there.RemoveAt(there.FindIndex(t => Yaml.Same(t, gone)) is var at and >= 0 ? at : throw new PlayerFileException($"\"{OptionText.Said(gone)}\" is not in {name}"));
                    changed[name] = there;
                    break;
                case YamlMap map when to[name] is YamlMap or List<object> or null:
                    var counted = new YamlMap();
                    foreach (var (k, v) in to[name] is YamlMap had ? had.Select(p => (p.Key, Value: p.Value)) : (to[name] as List<object> ?? []).GroupBy(o => o).Select(g => (g.Key, Value: (object)(long)g.Count())))
                        counted[k] = v;
                    foreach (var (k, v) in map)
                        counted[k] = Sum(counted[k] ?? 0L, v, more ? 1 : -1);
                    changed[name] = counted;
                    break;
                default:
                    throw new PlayerFileException($"nothing can be added to or taken from {name}");
            }
        }
        foreach (var (key, value) in changed)
            to[key] = value;

        static object Sum(object a, object b, int sign) => (Number(a), Number(b)) switch
        {
            (long x, long y) => x + sign * y,
            var (x, y) => Convert.ToDouble(x) + sign * Convert.ToDouble(y),
        };
        static object Number(object o) => o switch { bool b => b ? 1L : 0L, long or double => o, _ => throw new PlayerFileException($"\"{OptionText.Said(o)}\" is no number") };
    }

    // ---- the players' names -------------------------------------------------------------------------------------------
    /// <summary>The name of a player: "Player{number}" is numbered, no name has more than 16 letters.</summary>
    /// <param name="count">How many have been called so before.</param>
    public static string NameOf(string said, int player, Dictionary<string, int> count)
    {
        string key = said.ToLowerInvariant();
        int number = count[key] = count.GetValueOrDefault(key) + 1;
        string name = string.Join('%', said.Split("%%").Select(p => p.Replace("%number%", "{number}").Replace("%player%", "{player}")));
        name = Braces().Replace(name, m => m.Value switch
        {
            "{{" => "{", "}}" => "}",
            "{number}" => number.ToString(), "{player}" => player.ToString(),
            "{NUMBER}" => number > 1 ? number.ToString() : "", "{PLAYER}" => player > 1 ? player.ToString() : "",
            _ => m.Value,
        }).Trim();
        int length = Math.Min(name.Length, 16);
        name = name[..(length > 0 && char.IsHighSurrogate(name[length - 1]) ? length - 1 : length)].Trim();   // (no sign is cut in two)
        return name != "Archipelago" ? name : throw new PlayerFileException("a player cannot be called Archipelago");
    }

    [GeneratedRegex(@"\{\{|\}\}|\{\w*\}")]
    private static partial Regex Braces();
}
