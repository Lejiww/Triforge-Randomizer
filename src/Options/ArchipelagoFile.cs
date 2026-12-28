using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Archipelago;

namespace Randomizer.Options;

/// <summary>
/// The settings as a player's file of Archipelago says them, and back: the same words, weights, triggers and lists, so that a
/// file of one's own is read, changed on the screen and given to Archipelago again.
/// </summary>
internal static class ArchipelagoFile
{
    private const string AnyPlayer = "Player{number}";

    /// <summary>The settings a file says.</summary>
    /// <exception cref="PlayerFileException">What it asks for is not possible: why.</exception>
    public static OptionSet Read(PlayerFile file)
    {
        // (what can not be is said here, as Archipelago would; some of it may depend on what is drawn)
        for (int i = 0; ; i++)
            try
            {
                file.Draw(new PythonRandom(i));
                break;
            }
            catch (PlayerFileException) when (i < 15)
            {
            }
        var settings = OptionLists.Archipelago.Default.Copy();
        var said = file.Said;
        var mine = said[PlayerFile.Game] as YamlMap ?? throw new PlayerFileException($"nothing about {PlayerFile.Game} in the file");
        settings["description"] = file.Description;
        settings["name"] = said["name"] is { } name and not YamlMap and not List<object> && OptionText.Said(name) is var word and not AnyPlayer ? word : "";
        var triggers = new List<object>();
        foreach (var some in new[] { said["triggers"], mine["triggers"] })
            triggers.AddRange(some as List<object> ?? []);
        settings["triggers"] = Typed(triggers).ToJsonString(s_json);
        settings["linked_options"] = Typed(said["linked_options"] ?? new List<object>()).ToJsonString(s_json);
        // (a trigger that looks at an option the file does not say makes it "nothing")
        foreach (var looked in triggers.OfType<YamlMap>().Where(t => Equals(t["option_category"], PlayerFile.Game)).Select(t => t["option_name"]).OfType<string>().Where(k => !mine.Has(k)))
            if (Array.Find(OptionRules.All, r => r.Key == looked && r.Weighted && r.Read != OptionRead.Removed) is { } none)
                settings[looked] = OptionRules.Kept(none, null);
        foreach (var rule in OptionRules.All.Where(r => r.Read != OptionRead.Removed && mine.Has(r.Key)))
        {
            object value = mine[rule.Key];
            if (rule.Weighted && value is List<object> list)
                value = Counted(list);
            if (!rule.Weighted || value is not YamlMap { Count: > 0 } weights)
                settings[rule.Key] = OptionRules.Kept(rule, rule.Weighted && value is YamlMap ? null : value);
            else
                // (the same value under two names is one, and what is never drawn may be anything)
                settings.SetWeights(rule.Key, weights.Select(w => (Said: w.Key, Weight: Weight(w.Value))).Where(w => w.Weight > 0)
                    .Select(w => (Value: OptionRules.Kept(rule, w.Said), w.Weight)).GroupBy(w => w.Value).Select(g => (g.Key, (int)Math.Min(g.Sum(w => (long)w.Weight), 1_000_000))));
        }
        return settings;
    }

    private static YamlMap Counted(List<object> list)
    {
        var counted = new YamlMap();
        foreach (var value in list)
            counted[value] = counted[value] is long n ? n + 1 : 1L;
        return counted;
    }

    private static int Weight(object said) => said switch
    {
        bool b => b ? 1 : 0, long n => (int)Math.Clamp(n, 0, 1_000_000), double d => (int)Math.Clamp(d, 0, 1_000_000),
        string s when long.TryParse(s, CultureInfo.InvariantCulture, out long n) => (int)Math.Clamp(n, 0, 1_000_000), _ => 0,
    };

    // ---- the other way ------------------------------------------------------------------------------------------------
    /// <summary>The settings as a file says them, every one: a trigger looks at those that are said.</summary>
    public static YamlMap Of(OptionSet settings)
    {
        var said = new YamlMap
        {
            ["name"] = settings["name"] is { Length: > 0 } name ? name : AnyPlayer,
            ["description"] = settings["description"] is { Length: > 0 } words ? words : null,
            ["game"] = PlayerFile.Game,
            ["requires"] = new YamlMap { ["version"] = OptionRules.Version },
        };
        if (said["description"] == null)
            said.Remove("description");
        if (Read(settings["linked_options"], true) is List<object> { Count: > 0 } linked)
            said["linked_options"] = linked;
        var mine = new YamlMap();
        var triggers = Read(settings["triggers"], true) as List<object>;
        bool changed = said.Has("linked_options") || triggers.Count > 0;
        foreach (var option in settings.Options)
            if (Array.Find(OptionRules.All, r => r.Key == option.Key) is { } rule
                && !(changed && settings[option.Key] is ("[]" or "{}")))   // (taking from a list that is not said is not the same as from an empty one)
                mine[option.Key] = Said(settings, rule);
        // (an option of an older version may still be looked at: it is said, and empty)
        foreach (var looked in triggers.OfType<YamlMap>().Select(t => t["option_name"]).OfType<string>())
            if (Array.Exists(OptionRules.All, r => r.Key == looked && r.Read == OptionRead.Removed))
                mine[looked] = "";
        if (triggers.Count > 0)
            mine["triggers"] = triggers;
        said[PlayerFile.Game] = mine;
        return said;
    }

    /// <summary>One of them: its value, or those it is drawn among.</summary>
    public static object Said(OptionSet settings, OptionRule rule)
    {
        if (settings.Weights(rule.Key) is not { } weights)
            return Value(rule, settings[rule.Key]);
        var map = new YamlMap();
        foreach (var (value, weight) in weights)
            map[Value(rule, value)] = (map[Value(rule, value)] is long there ? there : 0) + weight;
        return map;
    }

    /// <summary>A value the settings keep, as a file says it.</summary>
    public static object Value(OptionRule rule, string value) => rule.Read switch
    {
        OptionRead.Switch when value is "true" or "false" => value == "true",
        OptionRead.Number when long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long n) => n,
        >= OptionRead.Items => Read(value),
        _ => value,
    };

    private static readonly JsonSerializerOptions s_json = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    // the triggers' own keys may be numbers, true or nothing: they are kept as YAML writes them ('2' is the word, 2 the number)
    private static JsonNode Typed(object o) => o switch
    {
        YamlMap map => new JsonObject(map.Select(p => KeyValuePair.Create(YamlText.Word(p.Key), Typed(p.Value)))),
        List<object> list => new JsonArray([.. list.Select(Typed)]),
        _ => OptionRules.Json(o),
    };

    // what the settings keep of a list, as a file has it
    private static object Read(string json, bool typed = false) => string.IsNullOrWhiteSpace(json) ? new List<object>() : Plain(JsonDocument.Parse(json).RootElement, typed);

    private static object Plain(JsonElement e, bool typed)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.Array:
                return e.EnumerateArray().Select(i => Plain(i, typed)).ToList();
            case JsonValueKind.Object:
                var map = new YamlMap();
                foreach (var p in e.EnumerateObject())
                    map[typed ? Yaml.Read(p.Name).FirstOrDefault() : p.Name] = Plain(p.Value, typed);
                return map;
            case JsonValueKind.Number:
                return e.TryGetInt64(out long n) ? (object)n : e.GetDouble();
            case JsonValueKind.String:
                return e.GetString();
            default:
                return e.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => null };
        }
    }

    /// <summary>What is changed there and no player's file holds, by its name: whoever makes the game chooses it.</summary>
    public static List<string> Left(OptionSet settings) => settings.Options.Where(o => o.Key is "race" or "spoiler" && !settings.Same(o.Key, OptionLists.Archipelago.Default)).Select(o => o.Name).ToList();

    /// <summary>The settings as the text of a player's file: every one of them, under the names of their groups.</summary>
    public static string Write(OptionSet settings)
    {
        var said = Of(settings);
        var mine = (YamlMap)said[PlayerFile.Game];
        said.Remove(PlayerFile.Game);
        var text = new StringBuilder("# A player's file for Archipelago: the higher the number after a value, the more often it is drawn.\n");
        YamlText.Write(text, said, 0);
        text.Append('\n').Append(YamlText.Word(PlayerFile.Game)).Append(":\n");
        foreach (var group in settings.Options.Where(o => mine.Has(o.Key)).GroupBy(o => o.Group))
        {
            text.Append("\n  # ").Append(group.Key).Append('\n');
            foreach (var option in group)
                YamlText.Write(text, new YamlMap { [option.Key] = mine[option.Key] }, 2);
        }
        foreach (var (key, value) in mine.Where(o => settings.Option((string)o.Key) == null))
            YamlText.Write(text, new YamlMap { [key] = value }, 2);
        return text.ToString();
    }
}
