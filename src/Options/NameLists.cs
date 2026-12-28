using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Archipelago;
using Randomizer.Roms;

namespace Randomizer.Options;

/// <summary>
/// The lists of Archipelago's settings that name items or locations (what Link starts with, what stays in his world, what is
/// told from the start): every name there is, by kind or by part of the world, each one a setting of its own for the screen.
/// </summary>
internal static class NameLists
{
    private const string Groups = "Groups", Others = "Others", Most = "99";

    private static readonly Choice[] kOffOn = { new("false", "Off"), new("true", "On") };

    private static readonly string[] kItems = { "local_items", "non_local_items", "start_hints" }, kPlaces = { "exclude_locations", "priority_locations", "start_location_hints" },
        kCounts = { "start_inventory", "start_inventory_from_pool" };

    // the places out of the dungeons that are not of the Light World
    private static readonly string[] kDark =
    {
        "Pyramid", "Catfish", "Stumpy", "Digging Game", "Hype Cave", "Peg Cave", "Brewery", "C-Shaped House", "Chest Game", "Bumper Cave Ledge", "Mire Shed", "Superbunny Cave", "Spike Cave", "Hookshot Cave",
    };

    private static readonly string[] kWorlds = { "Light World", "Dark World", "Shops", "Take-any Caves" }, kDungeons =
    {
        "Hyrule Castle", "Eastern Palace", "Desert Palace", "Tower of Hera", "Castle Tower", "Palace of Darkness", "Swamp Palace", "Skull Woods", "Thieves' Town",
        "Ice Palace", "Misery Mire", "Turtle Rock", "Ganons Tower",
    };

    // (read by the screens and by the seeds made beside them)
    private static readonly ConcurrentDictionary<string, Option[]> s_options = new();

    /// <summary>The setting is one of these lists.</summary>
    public static bool Has(string option) => kItems.Contains(option) || kPlaces.Contains(option) || kCounts.Contains(option);

    /// <summary>The names of a list, each on or off, or how many of it.</summary>
    public static Option[] Of(string option) => s_options.GetOrAdd(option, o => Make(o).ToArray());

    private static IEnumerable<Option> Make(string option)
    {
        bool counts = kCounts.Contains(option), items = counts || kItems.Contains(option);
        // (a group's name stands for all of its own, one added in a later version too)
        var groups = counts ? Enumerable.Empty<string>() : items ? Archipelago.Items.Groups.Keys : PlaceGroups.All.Keys.Append("Everywhere");
        var names = items ? ItemPlans.All.Where(i => i.Code != null).Select(i => (i.Name, Group: KindOf(i.Name))) : PlaceGroups.Everywhere.Select(p => (Name: p, Group: PartOf(p)));
        var order = (items ? CustomSeed.Items.Select(i => i.Group).Distinct().Append(Others) : kWorlds.Concat(kDungeons)).ToList();
        foreach (string group in groups)
            yield return new() { Group = Groups, Key = group, Name = group, Help = "All of them at once.", Kind = OptionKind.Choice, Choices = kOffOn, Default = "false" };
        foreach (var (name, group) in names.OrderBy(n => order.IndexOf(n.Group)).ThenBy(n => items ? OrderOf(n.Name) : 0))
        {
            string label = group.Length < name.Length && name.StartsWith(group + " - ") ? name[(group.Length + 3)..] : name;
            yield return counts ? new() { Group = group, Key = name, Name = label, Kind = OptionKind.Range, Max = int.Parse(Most), Default = "0" }
                : new() { Group = group, Key = name, Name = label, Kind = OptionKind.Choice, Choices = kOffOn, Default = "false" };
        }
    }

    // ---- where a name goes ---------------------------------------------------------------------------------------------------
    private static CustomSeed.Thing Known(string item) => RomItems.OfArchipelago(item) is { } mine ? Array.Find(CustomSeed.Items, i => i.Key == mine) : null;
    private static string KindOf(string item) => Known(item)?.Group ?? Others;
    private static int OrderOf(string item) => Known(item) is { } known ? Array.IndexOf(CustomSeed.Items, known) : int.MaxValue;

    private static string PartOf(string place) => place == "Sanctuary" || place.StartsWith("Sewers") ? "Hyrule Castle" : kDungeons.FirstOrDefault(d => place.StartsWith(d + " - ")) is { } dungeon ? dungeon
        : place.StartsWith("Take-Any") || place.StartsWith("Old Man Sword") ? "Take-any Caves" : Archipelago.Shops.Numbers.ContainsKey(place) ? "Shops" : kDark.Any(place.StartsWith) ? "Dark World" : "Light World";

    /// <summary>The groups a name is of, among those that are on.</summary>
    public static IEnumerable<string> With(string option, string name, OptionSet names) => names.Options.Where(o => o.Group == Groups && names.On(o.Key)).Select(o => o.Key)
        .Where(g => kItems.Contains(option) ? Archipelago.Items.Groups[g].Any(i => Archipelago.Items.Name(i) == name) : g == "Everywhere" || PlaceGroups.All[g].Contains(name));

    // ---- as the settings keep them ---------------------------------------------------------------------------------------------
    /// <summary>The names of a list as they are kept; none of them for a list left to chance.</summary>
    public static OptionSet Read(string option, string kept)
    {
        var names = new OptionSet(Of(option));
        using var json = JsonDocument.Parse(kept);
        if (json.RootElement.ValueKind == JsonValueKind.Object)
            foreach (var one in json.RootElement.EnumerateObject())
                Set(one.Name, one.Value.ValueKind == JsonValueKind.Number ? one.Value.GetRawText() : one.Value.ValueKind == JsonValueKind.True ? "1" : "0");
        else if (json.RootElement.ValueKind == JsonValueKind.Array)
            foreach (var one in json.RootElement.EnumerateArray())
                Set(one.GetString(), "true");
        return names;

        void Set(string name, string value)
        {
            if (names.Option(name)?.Read(value) is { } read)
                names[name] = read;
        }
    }

    /// <summary>The names of a list, the first of them when they are many.</summary>
    public static string Said(string option, string kept, int most = 8)
    {
        var names = Read(option, kept);
        var on = names.Options.Where(o => names[o.Key] != o.Default).Select(o => o.Kind == OptionKind.Range && names[o.Key] != "1" ? $"{names[o.Key]} x {o.Key}" : o.Key).ToList();
        return string.Join(", ", on.Take(most)) + (on.Count > most ? $" and {on.Count - most} more" : "");
    }

    public static string Written(string option, OptionSet names)
    {
        var on = names.Options.Where(o => names[o.Key] != o.Default);
        JsonNode written = kCounts.Contains(option) ? new JsonObject(on.Select(o => KeyValuePair.Create(o.Key, (JsonNode)names.Number(o.Key)))) : new JsonArray(on.Select(o => (JsonNode)o.Key).ToArray());
        return written.ToJsonString(new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }
}
