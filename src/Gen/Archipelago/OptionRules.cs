// From Archipelago (Options.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Options;

namespace Randomizer.Archipelago;

/// <summary>What an option's value is in a player's file.</summary>
internal enum OptionRead { Choice, Switch, Number, Words, Bosses, Items, Places, Counts, Links, PlannedItems, PlannedWays, PlannedTexts, Removed }

/// <summary>How an option is read: its names with their numbers (a number's: the names some of its values have), the other words for them.</summary>
internal sealed record OptionRule(string Key, OptionRead Read, string Default)
{
    public Dictionary<string, int> Names { get; init; } = [];
    public Dictionary<string, string> Words { get; init; } = [];
    public int Least { get; init; }
    public int Most { get; init; } = int.MaxValue;

    /// <summary>A file may give several values with their weights.</summary>
    public bool Weighted => Read <= OptionRead.Bosses || Read == OptionRead.Removed;
}

/// <summary>Reads what a player's file says of an option and draws what it leaves to chance, with the draws Archipelago makes.</summary>
internal static partial class OptionRules
{
    /// <summary>What is read outside a game's own part: there, Archipelago does not know "items".</summary>
    public static OptionRule[] Common =>
    [
        All.First(r => r.Key == "progression_balancing"),
        new("accessibility", OptionRead.Choice, "full") { Names = new() { ["full"] = 0, ["minimal"] = 2 }, Words = new() { ["none"] = "minimal", ["locations"] = "full", ["items"] = "full" } },
    ];

    // what an option of an older version became
    private static readonly Dictionary<string, string> s_older = new() { ["goals"] = "goal", ["smallkey_shuffle"] = "small_key_shuffle", ["bigkey_shuffle"] = "big_key_shuffle" };

    /// <summary>The value an option has in the end, as the settings keep it.</summary>
    /// <exception cref="PlayerFileException">It is none of its values.</exception>
    public static string Draw(OptionRule rule, object said, PythonRandom draws)
    {
        try
        {
            return rule.Read switch
            {
                OptionRead.Choice => Choice(rule, said, draws),
                OptionRead.Switch => Switch(rule, said, draws),
                OptionRead.Number => Number(rule, said, draws).ToString(CultureInfo.InvariantCulture),
                OptionRead.Bosses => Bosses(rule, said, draws),
                OptionRead.Words => OptionText.Said(said),
                OptionRead.Items => Written(Names(said, s_items, Items.Groups.ToDictionary(g => g.Key, g => g.Value.Select(Items.Name).ToArray()), draws)),
                OptionRead.Places => Written(Names(said, s_places, s_placeGroups, draws)),
                OptionRead.Counts => Counts(rule, said).ToJsonString(s_json),
                OptionRead.Links => Links(said).ToJsonString(s_json),
                OptionRead.PlannedItems => PlannedItems(said, draws).ToJsonString(s_json),
                OptionRead.PlannedWays => PlannedWays(said, draws).ToJsonString(s_json),
                OptionRead.PlannedTexts => PlannedTexts(said, draws).ToJsonString(s_json),
                _ => said is "" ? "" : throw new PlayerFileException($"it is an option of an older version: use \"{s_older[rule.Key]}\""),
            };
        }
        catch (PlayerFileException e)
        {
            throw new PlayerFileException($"{rule.Key}: {e.Message}");
        }
    }

    private static readonly JsonSerializerOptions s_json = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static PlayerFileException None(object said, string known) => new($"\"{OptionText.Said(said)}\" is none of its values ({known})");
    private static string Plain(object said) => said is List<object> or YamlMap ? throw new PlayerFileException("one value is expected") : OptionText.Said(said);

    // ---- one value ----------------------------------------------------------------------------------------------------
    private static string Choice(OptionRule rule, object said, PythonRandom draws)
    {
        if (said is long number && rule.Names.FirstOrDefault(n => n.Value == number && n.Value >= 0).Key is { } numbered)
            return numbered;
        string word = Plain(said).ToLowerInvariant();
        return word == Option.Random ? draws.One(rule.Names.Keys.ToList()) : rule.Names.ContainsKey(word) ? word : rule.Words.TryGetValue(word, out var known) ? known
            : throw None(said, string.Join(", ", rule.Names.Keys));
    }

    private static string Switch(OptionRule rule, object said, PythonRandom draws) => said switch
    {
        Option.Random => draws.One(rule.Names.Keys.ToList()),
        string s when s.ToLowerInvariant() is "off" or "0" or "false" or "none" or "null" or "no" or "disabled" => "false",
        string s when s.ToLowerInvariant() is "on" or "1" or "true" or "yes" or "enabled" => "true",
        bool b => b ? "true" : "false",
        long n => n != 0 ? "true" : "false",
        double d => Math.Truncate(d) != 0 ? "true" : "false",
        _ => throw None(said, "true, false"),
    };

    private static int Number(OptionRule rule, object said, PythonRandom draws)
    {
        long value;
        string word = said is long ? "" : Plain(said).ToLowerInvariant();
        if (said is long n)
            value = n;
        else if (rule.Names.TryGetValue(word, out int named))
            value = named;
        else if (word.StartsWith(Option.Random))
            value = Between(word, rule.Least, rule.Most, draws);
        else if (word == "default")
            value = int.Parse(rule.Default, CultureInfo.InvariantCulture);
        else if (word is "high" or "low")
            value = word == "high" ? rule.Most : rule.Least;
        else if (word is "true" or "false" && rule.Least == 0 && rule.Default != "0")
            value = word == "true" ? int.Parse(rule.Default, CultureInfo.InvariantCulture) : 0;
        else if (!long.TryParse(word.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
            throw None(said, $"{rule.Least} to {rule.Most}, or random, random-low, random-middle, random-high, random-range-{rule.Least}-{rule.Most}");
        return value >= rule.Least && value <= rule.Most ? (int)value : throw None(said, $"{rule.Least} to {rule.Most}");
    }

    // "random", "random-low", "random-range-10-40", "random-range-high-10-40"...
    private static int Between(string word, int least, int most, PythonRandom draws)
    {
        if (word.StartsWith("random-range-"))
        {
            var parts = word.Split('-');
            if (!int.TryParse(parts[^2], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int from) || !int.TryParse(parts[^1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int to))
                throw new PlayerFileException($"\"{word}\" does not say between which numbers");
            if (from > to)
                (from, to) = (to, from);
            if (from < least || to > most)
                throw new PlayerFileException($"\"{word}\" goes past {least} to {most}");
            (word, least, most) = (parts[2] is "low" or "middle" or "high" ? "random-" + parts[2] : Option.Random, from, to);
        }
        return word switch
        {
            Option.Random => draws.Between(least, most),
            "random-low" => Near(0),
            "random-middle" => Near(0.5),
            "random-high" => Near(1),
            _ => throw new PlayerFileException($"\"{word}\" is not known (random, random-low, random-middle, random-high, random-range-{least}-{most})"),
        };

        int Near(double at) => (int)Math.Min(most, Math.Floor(draws.Triangular(0, 1, at) * (most - least + 1) + least));
    }

    // A way to mix them, or the bosses the player places and then a way: "eastern palace-blind;ice palace-vitreous;basic".
    private static string Bosses(OptionRule rule, object said, PythonRandom draws)
    {
        if (said is long number && rule.Names.FirstOrDefault(n => n.Value == number).Key is { } numbered)
            return numbered;
        string word = Plain(said).ToLowerInvariant();
        var ways = rule.Names.Keys.ToList();
        if (word == Option.Random)
            return draws.One(ways);
        if (rule.Names.ContainsKey(word))
            return word;
        var parts = word.Split(';').ToList();
        var used = new HashSet<string>();
        foreach (string part in parts)
            if (part == Option.Random || ways.Contains(part))
            {
                if (part != parts[^1])
                    throw new PlayerFileException($"\"{part}\" must be the last");
            }
            else if (part.Split('-') is [var place, var boss])
            {
                if (!used.Add(place))
                    throw new PlayerFileException($"two bosses for {place}");
                if (!s_bosses.Contains(boss))
                    throw new PlayerFileException($"no boss is called {boss}");
                if (!s_lairs.Contains(place))
                    throw new PlayerFileException($"no boss waits in {place}");
                if (!Fits(boss, place))
                    throw new PlayerFileException($"{boss} cannot be in {place}");
            }
            else if (!s_bosses.Contains(part))
                throw new PlayerFileException($"no boss is called {part}");
        if (parts.Remove(Option.Random))
            return $"{string.Join(';', parts)};{draws.One(ways)}";
        return parts.Any(ways.Contains) ? word : word + (parts.Count == 1 && s_bosses.Contains(parts[0]) ? ";singularity" : ";" + rule.Default);
    }

    private static bool Fits(string boss, string place) => place switch
    {
        "ganons tower top" or "tower of hera" => boss is not ("armos knights" or "arrghus" or "blind" or "trinexx" or "lanmolas"),
        "ganons tower middle" => boss != "blind",
        "skull woods" => boss != "trinexx",
        _ => true,
    };

    /// <summary>What a file says of an option as the settings keep it: what is left to chance still is, a list stays as it is written.</summary>
    /// <exception cref="PlayerFileException">It is none of its values.</exception>
    public static string Kept(OptionRule rule, object said)
    {
        var tried = Draw(rule, said, new PythonRandom(0));
        if (rule.Read >= OptionRead.Items)
            return Json(said is string words && !words.StartsWith(Option.Random, StringComparison.OrdinalIgnoreCase) ? Many(words) : said)?.ToJsonString(s_json) ?? "[]";
        if (said is not string word || rule.Read == OptionRead.Words || !(word = word.ToLowerInvariant()).StartsWith(Option.Random) && !word.EndsWith(";" + Option.Random))
            return tried;
        if (!word.StartsWith("random-range-"))
            return word;
        // (the numbers in their order, and without what is not read)
        var parts = word.Split('-');
        var ends = new[] { int.Parse(parts[^2], CultureInfo.InvariantCulture), int.Parse(parts[^1], CultureInfo.InvariantCulture) };
        return $"random-range-{(parts[2] is "low" or "middle" or "high" ? parts[2] + "-" : "")}{ends.Min()}-{ends.Max()}";
    }

    /// <summary>The bosses the player places and the way to mix the others, null when they cannot be so.</summary>
    public static string Bosses(string said)
    {
        try
        {
            Bosses(Array.Find(All, r => r.Key == "boss_shuffle"), said, new PythonRandom(0));
            return said.ToLowerInvariant();
        }
        catch (PlayerFileException)
        {
            return null;
        }
    }

    // ---- lists of names -----------------------------------------------------------------------------------------------
    private static readonly string[] s_items = ItemPlans.All.Where(i => i.Code != null).Select(i => i.Name).Order(StringComparer.Ordinal).ToArray();
    private static readonly string[] s_places = PlaceGroups.Everywhere.Order(StringComparer.Ordinal).ToArray();
    private static readonly Dictionary<string, string[]> s_placeGroups = PlaceGroups.All.Append(new("Everywhere", s_places)).ToDictionary();

    private static string Written(IEnumerable<string> names) => new JsonArray([.. names.Order(StringComparer.Ordinal).Select(n => (JsonNode)n)]).ToJsonString(s_json);

    private static List<object> Many(object said) => said switch
    {
        List<object> list => list,
        YamlMap map => map.Keys.ToList(),
        string words => words.Split(',').Select(w => (object)w.Trim()).ToList(),
        _ => throw new PlayerFileException("a list is expected"),
    };

    private static HashSet<string> Names(object said, string[] known, Dictionary<string, string[]> groups, PythonRandom draws)
    {
        if (said is string word && !word.Contains(',') && word.ToLowerInvariant() is var random && random.StartsWith(Option.Random))
            return draws.Some(known, Between(random, 0, known.Length, draws)).ToHashSet();
        var names = new HashSet<string>();
        foreach (var name in Many(said))
            names.UnionWith(name is string n ? groups.TryGetValue(n, out var group) ? group : [n] : throw new PlayerFileException($"\"{OptionText.Said(name)}\" is no name"));
        foreach (string name in names)   // (the crystals are of a group, and of no list)
            Known(name, known);
        return names;
    }

    private static string Known(string name, IEnumerable<string> known) => known.Contains(name) ? name : throw Unknown(name, known);

    // The name that looks most like it is said too.
    private static PlayerFileException Unknown(string name, IEnumerable<string> known)
    {
        string near = known.MinBy(k => Far(k.ToLowerInvariant(), name.ToLowerInvariant()));
        return new($"nothing is called \"{name}\" (\"{near}\"?)");

        static int Far(string a, string b)
        {
            var row = Enumerable.Range(0, b.Length + 1).ToArray();
            for (int i = 1; i <= a.Length; i++)
            {
                int before = row[0];
                row[0] = i;
                for (int j = 1; j <= b.Length; j++)
                    (before, row[j]) = (row[j], Math.Min(Math.Min(row[j], row[j - 1]) + 1, before + (a[i - 1] == b[j - 1] ? 0 : 1)));
            }
            return row[^1];
        }
    }

    private static JsonObject Counts(OptionRule rule, object said)
    {
        var counts = new JsonObject();
        foreach (var (key, value) in said as YamlMap ?? throw new PlayerFileException("items and how many of each are expected"))
        {
            long count = value switch { bool b => b ? 1 : 0, long n => n, double d when d == Math.Floor(d) && Math.Abs(d) < 1e9 => (long)d, _ => throw new PlayerFileException($"how many \"{OptionText.Said(key)}\"?") };
            if (count == 0)
                continue;
            string name = Known(OptionText.Said(key), s_items);
            counts[name] = count <= rule.Most ? count : throw new PlayerFileException($"at most {rule.Most} of an item");
        }
        return counts;
    }

    // ---- items shared with others -------------------------------------------------------------------------------------
    private static JsonArray Links(object said)
    {
        var links = new JsonArray();
        var names = new HashSet<string>();
        foreach (var one in Many(said))
        {
            var link = one as YamlMap ?? throw new PlayerFileException("each link has a name and its items");
            string name = link["name"] is string { Length: > 0 } given ? given.Trim() : throw new PlayerFileException("a link has no name");
            name = name[..Math.Min(name.Length, 16)].Trim();
            if (!names.Add(name))
                throw new PlayerFileException($"two links are called \"{name}\"");
            foreach (var key in link.Keys)
                if (key is not ("name" or "item_pool" or "exclude" or "replacement_item" or "local_items" or "non_local_items" or "link_replacement" or "skip_if_solo"))
                    throw new PlayerFileException($"\"{OptionText.Said(key)}\" is nothing of a link");
            if (!link.Has("item_pool") || !link.Has("replacement_item"))
                throw new PlayerFileException($"\"{name}\" needs an item_pool and a replacement_item");
            var written = new JsonObject { ["name"] = name };
            var pool = Pool("item_pool");
            pool.ExceptWith(Pool("exclude"));
            written["item_pool"] = Array(pool);
            if (link.Has("exclude"))
                written["exclude"] = Array(Pool("exclude"));
            written["replacement_item"] = link["replacement_item"] switch { null => null, string item => Known(item, s_items), _ => throw new PlayerFileException($"\"{name}\": replacement_item is one item") };
            var (local, others) = (Pool("local_items"), Pool("non_local_items"));
            if (local.Intersect(others).Intersect(pool).FirstOrDefault() is { } both)
                throw new PlayerFileException($"\"{name}\": {both} is in local_items and in non_local_items");
            foreach (var (key, items) in (ReadOnlySpan<(string, HashSet<string>)>)[("local_items", local), ("non_local_items", others)])
                if (link.Has(key))
                    written[key] = Array(items);
            foreach (string key in (ReadOnlySpan<string>)["link_replacement", "skip_if_solo"])
                written[key] = link[key] switch { null => null, bool b => b, _ => throw new PlayerFileException($"\"{name}\": {key} is true or false") };
            links.Add(written);

            HashSet<string> Pool(string key) => !link.Has(key) ? []
                : (link[key] as List<object> ?? throw new PlayerFileException($"\"{name}\": {key} is a list"))
                    .SelectMany(i => i is string item ? Items.Groups.TryGetValue(item, out var group) ? group.Select(Items.Name) : [Known(item, s_items)] : throw new PlayerFileException($"\"{name}\": {key} holds items")).ToHashSet();
        }
        return links;

        static JsonArray Array(IEnumerable<string> names) => [.. names.Order(StringComparer.Ordinal).Select(n => (JsonNode)n)];
    }

    // ---- what the player places ---------------------------------------------------------------------------------------
    /// <summary>Whether something with so many chances in a hundred is.</summary>
    public static bool Chance(object percent, PythonRandom draws) =>
        draws.Fraction() < percent switch
        {
            bool b => b ? 1 : 0, long n => n, double d => d,
            string s when double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) => d,
            _ => throw new PlayerFileException($"\"{OptionText.Said(percent)}\" is no percentage"),
        } / 100.0;

    /// <summary>One of the values given, by their weights when they have some.</summary>
    /// <exception cref="PlayerFileException">Nothing can be drawn.</exception>
    public static object One(object said, PythonRandom draws, object absent = null)
    {
        switch (said)
        {
            case List<object> list:
                return list.Count > 0 ? Weighted(list, Enumerable.Repeat(1.0, list.Count).ToList(), draws) : throw new PlayerFileException("nothing in the list");
            case YamlMap map when map.Count == 0:
                return absent;
            case YamlMap map:
                var weights = map.Values.Select(v => v switch
                {
                    bool b => b ? 1 : 0, long n => n, double d => Math.Truncate(d),
                    string s when long.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long n) => n,
                    _ => throw new PlayerFileException($"\"{OptionText.Said(v)}\" is no weight"),
                }).ToList();
                return weights.Sum() > 0 ? Weighted(map.Keys.ToList(), weights, draws) : throw new PlayerFileException("all the values have a weight of zero");
            default:
                return said;
        }
    }

    private static object Weighted(List<object> of, List<double> weights, PythonRandom draws) => draws.Weighted(of, weights);

    private static IEnumerable<YamlMap> Planned(object said, PythonRandom draws)
    {
        foreach (var one in said as List<object> ?? throw new PlayerFileException("a list is expected"))
        {
            var plan = one as YamlMap ?? throw new PlayerFileException($"\"{OptionText.Said(one is List<object> ? "a list" : one)}\" is not enough: say what goes where");
            if (Chance(plan.Has("percentage") ? plan["percentage"] : 100L, draws))
                yield return plan;
        }
    }

    private static JsonArray PlannedTexts(object said, PythonRandom draws)
    {
        var texts = new JsonArray();
        foreach (var plan in Planned(said, draws))
        {
            string at = plan["at"] switch
            {
                YamlMap { Count: > 0 } several => OptionText.Said(One(several, draws)),
                string one => one,
                _ => throw new PlayerFileException("\"at\" says which text to change"),
            };
            var text = plan["text"] is YamlMap written ? One(written, draws) : plan["text"];
            var lines = text is List<object> list ? list : text == null ? [] : [text];
            texts.Add(new JsonObject { ["at"] = Texts.Known(at) ? at : throw Unknown(at, Texts.AllNames), ["text"] = new JsonArray([.. lines.Select(l => (JsonNode)OptionText.Said(l))]) });
        }
        return texts;
    }

    private static JsonArray PlannedWays(object said, PythonRandom draws)
    {
        var ways = new JsonArray();
        var (entrances, exits) = (new HashSet<string>(), new HashSet<string>());
        foreach (var plan in Planned(said, draws))
        {
            string Door(string key) => plan[key] switch
            {
                string { Length: > 0 } one => one,
                List<object> { Count: > 0 } several => draws.One(several.Select(OptionText.Said).Order(StringComparer.Ordinal).ToList()),
                _ => throw new PlayerFileException("a link needs an entrance and an exit"),
            };
            string entrance = Door("entrance"), exit = Door("exit"), direction = plan.Has("direction") ? OptionText.Said(plan["direction"]) : "both";
            if (direction is not ("entrance" or "exit" or "both"))
                throw new PlayerFileException($"\"{direction}\" is no direction (entrance, exit, both)");
            if (!entrances.Add(entrance) || !exits.Add(exit))
                throw new PlayerFileException($"\"{(exits.Contains(exit) && ways.Any(w => (string)w["exit"] == exit) ? exit : entrance)}\" is linked twice");
            foreach (string door in (ReadOnlySpan<string>)[entrance, exit])
                if (!Doors.Contains(door.ToLowerInvariant()))
                    throw new PlayerFileException($"no door is called \"{door}\"");
            ways.Add(new JsonObject { ["entrance"] = entrance, ["exit"] = exit, ["direction"] = direction });
        }
        return ways;
    }

    // no world holds that many items: more is a mistake, or meant to keep every player's device busy
    private const long MostOfAnItem = 10_000;

    private static JsonArray PlannedItems(object said, PythonRandom draws)
    {
        var plans = new List<(object Items, List<object> Places, YamlMap Plan, object Count)>();
        foreach (var plan in Planned(said, draws))
        {
            object count = plan.Has("count") ? plan["count"] : false, items = plan["items"], places = plan["locations"];
            if (Empty(items))
                (items, count) = (Empty(plan["item"]) ? throw new PlayerFileException("say which item to place") : plan["item"], 1L);
            if (Empty(places))
                (places, count) = Empty(plan["location"]) ? ((object)"Everywhere", count) : (plan["location"], 1L);
            var whole = items is YamlMap or List<object> ? Yaml.Copy(items) : new List<object> { items };
            foreach (string key in (ReadOnlySpan<string>)["from_pool", "force"])
                if (plan.Has(key) && plan[key] is not bool && !(key == "force" && plan[key] is "silent"))
                    throw new PlayerFileException($"{key} is true or false{(key == "force" ? " or silent" : "")}");
            if (count is YamlMap limits && limits["min"] is long min && limits["max"] is long max && min > max)
                throw new PlayerFileException("count: min is more than max");
            plans.Add((whole, places as List<object> ?? [places], plan, count));
        }

        // (a group of items: all of them, or as many as said drawn among them)
        var written = new JsonArray();
        foreach (var (items, places, plan, count) in plans)
        {
            if (items is YamlMap counted)
                foreach (var (key, value) in counted.ToList())
                {
                    if (key is not string name || !Items.Groups.TryGetValue(name, out var group))
                        continue;
                    counted.Remove(key);
                    var others = group.Select(Items.Name).Where(i => !counted.Has(i)).Order(StringComparer.Ordinal).ToList();
                    if (others.Count == 0)
                        throw new PlayerFileException($"\"{name}\" and every item of it are there");
                    if (value is true)
                        others.ForEach(i => counted[i] = true);
                    else
                        for (long i = Whole(value); i > 0; i--)
                        {
                            string drawn = others[(int)(draws.Fraction() * others.Count)];
                            counted[drawn] = counted[drawn] is long n ? n + 1 : 1L;
                        }
                }
            else
                foreach (var item in ((List<object>)items).ToList())
                    if (item is string name && Items.Groups.TryGetValue(name, out var group))
                    {
                        ((List<object>)items).Remove(item);
                        ((List<object>)items).AddRange(group.Select(Items.Name).Order(StringComparer.Ordinal));
                    }
            foreach (var item in items is YamlMap map ? map.Keys : (List<object>)items)
                if (item is not string name || !Items.TryPlan(name, out _))
                    throw Unknown(OptionText.Said(item), s_items);
            foreach (var place in places)
                if (place is not string name || !(name is "early_locations" or "non_early_locations" || s_placeGroups.ContainsKey(name) || Archipelago.Places.All.ContainsKey(name) || s_places.Contains(name)))
                    throw Unknown(OptionText.Said(place), s_places);
            written.Add(new JsonObject
            {
                ["items"] = items is YamlMap all ? new JsonObject(all.Select(i => KeyValuePair.Create((string)i.Key, i.Value is true ? (JsonNode)true : Whole(i.Value)))) : Json(items),
                ["locations"] = Json(places), ["world"] = plan.Has("world") ? Json(plan["world"]) : false, ["from_pool"] = !plan.Has("from_pool") || plan["from_pool"] is true,
                ["force"] = plan.Has("force") ? Json(plan["force"]) : "silent",
                ["count"] = count switch { false or null => false, true => 1, long n => Limit(n), YamlMap both => Limits(both), _ => throw new PlayerFileException("count is a number, or min and max") },
            });
        }
        return written;

        static bool Empty(object o) => o is null or "" or false or 0L or List<object> { Count: 0 } or YamlMap { Count: 0 };
        static long Whole(object o) => o switch
        {
            false => 0, true => 1, long and > MostOfAnItem => throw new PlayerFileException($"at most {MostOfAnItem} of an item"), long n => Math.Max(n, 0),
            _ => throw new PlayerFileException($"\"{OptionText.Said(o)}\" is no number of items"),
        };
        // (more than there are is as many as there are: it only has to stay a number one can count with)
        static long Limit(long n) => Math.Clamp(n, -1, 100 * MostOfAnItem);
        static JsonObject Limits(YamlMap both) => new(((string[])["min", "max"]).Where(both.Has).Select(k => KeyValuePair.Create(k,
            (JsonNode)Limit(both[k] is long n ? n : throw new PlayerFileException("count is a number, or min and max")))));
    }

    /// <summary>A value of a file as the settings keep it.</summary>
    public static JsonNode Json(object o) => o switch
    {
        null => null, bool b => b, long n => n, double d => d,
        List<object> list => new JsonArray([.. list.Select(Json)]),
        YamlMap map => new JsonObject(map.Select(p => KeyValuePair.Create(OptionText.Said(p.Key), Json(p.Value)))),
        _ => OptionText.Said(o),
    };
}
