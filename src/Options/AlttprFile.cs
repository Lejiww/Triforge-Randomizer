// From the Customizer's page of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text.Json;

namespace Randomizer.Options;

/// <summary>
/// The settings as the file alttpr.com's Customizer saves and restores ("customizer-settings.json"), and back. What that page
/// has no place for (the entrances, the pots, the race...) is said apart, for Triforge alone: the page leaves it out.
/// </summary>
internal static class AlttprFile
{
    private const string Page = "randomizer.", Custom = "vt.custom.", Ours = "triforge";

    // The settings the page keeps in that file, in its order.
    private static readonly string[] kKept =
    {
        "glitches_required", "item_placement", "dungeon_items", "accessibility", "goal", "tower_open", "ganon_open", "world_state", "hints", "boss_shuffle", "enemy_shuffle",
        "weapons", "item_pool", "item_functionality", "enemy_damage", "enemy_health",
    };

    /// <summary>Whether a file's text is one of these.</summary>
    public static bool Is(JsonElement root) => root.ValueKind == JsonValueKind.Object && root.EnumerateObject().Any(o => o.Name.StartsWith(Page) || o.Name.StartsWith(Custom));

    /// <summary>The settings of a file; what is not known is left at its default.</summary>
    /// <exception cref="JsonException">It is no such file.</exception>
    public static OptionSet Read(string text)
    {
        using var file = JsonDocument.Parse(text);
        var root = file.RootElement;
        var settings = OptionLists.Alttpr.Default.Copy();
        if (root.TryGetProperty(Ours, out var ours) && ours.ValueKind == JsonValueKind.Object)
            settings = OptionSet.FromJson(OptionLists.Alttpr, ours);
        // (the page may have changed them since: its own words are the last)
        foreach (string key in kKept)
            if (root.TryGetProperty(Page + key, out var said) && Plain(said) is { } value && settings.Option(key).ChoiceOf(value) != null)
                settings[key] = value;
        foreach (string key in (ReadOnlySpan<string>)["name", "notes"])
            if (root.TryGetProperty(Custom + key, out var said) && Plain(said) is { } words)
                settings[key] = words;
        settings["customizer"] = CustomSeed.Read(text).Written();
        return settings;
    }

    // (the page has kept some as { "value": ..., "name": ... })
    private static string Plain(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => e.GetString(),
        JsonValueKind.Number => e.GetRawText(),
        JsonValueKind.Object when e.TryGetProperty("value", out var value) => Plain(value),
        _ => null,
    };

    /// <summary>The settings as that file's text.</summary>
    public static string Write(OptionSet settings)
    {
        var file = CustomSeed.Read(settings["customizer"]).ToJson(true);
        (file[Custom + "name"], file[Custom + "notes"]) = (settings["name"], settings["notes"]);
        foreach (string key in kKept)
            file[Page + key] = settings[key];
        if (Left(settings).Count > 0)
            file[Ours] = settings.ToJson();
        return file.ToJsonString();
    }

    /// <summary>What is changed there and the page has no place for, by its name.</summary>
    public static List<string> Left(OptionSet settings) => settings.Options.Where(o => !o.Label && o.Key != "customizer" && !kKept.Contains(o.Key)
        && !settings.Same(o.Key, OptionLists.Alttpr.Default)).Select(o => o.Name).ToList();
}
