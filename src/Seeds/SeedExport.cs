using System.Text;
using System.Text.Json;
using Randomizer.Options;

namespace Randomizer;

/// <summary>What goes out of the mod, as the files the two randomizers know: a seed, its settings, its spoiler. Never a game.</summary>
internal static class SeedExport
{
    /// <summary>A file to give: its name and its text; or why there is none.</summary>
    public sealed record Paper(string Name, string Text, string Why = "")
    {
        public byte[] Bytes => Encoding.UTF8.GetBytes(Text);
    }

    private static Paper None(string why) => new("", null, why);

    private static string FileName(string name)
    {
        string kept = string.Concat(name.Select(c => c < ' ' || "<>:\"/\\|?*".Contains(c) ? '-' : c)).Trim(' ', '.');
        return kept.Length == 0 ? "seed" : kept.Length > 60 ? kept[..60].TrimEnd() : kept;
    }

    /// <summary>The seed's own file, a race's as closed as it came.</summary>
    public static Paper OfSeed(Seed seed)
    {
        try
        {
            string text = File.Exists(seed.Path) ? File.ReadAllText(seed.Path) : seed.Text;
            return text.Length == 0 ? None("Its file is no longer there.") : new(FileName(seed.Name) + (text.TrimStart().StartsWith('{') ? ".json" : ".txt"), text);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return None("Its file could not be read."); }
    }

    public static Paper OfSettings(Seed seed) => seed.Options == null ? None(seed.Sealed ? "Its settings are hidden: they are found by playing." : "Its file does not say them.")
        : OfSettings(seed.OptionList, seed.Options, seed.Name);

    /// <summary>Settings as their randomizer's own file: the Customizer's, or a player's YAML.</summary>
    public static Paper OfSettings(OptionList list, OptionSet settings, string name) =>
        list == OptionLists.Alttpr ? new(FileName(name) + "-settings.json", AlttprFile.Write(settings))
        : list == OptionLists.Archipelago ? new(FileName(name) + ".yaml", ArchipelagoFile.Write(settings))
        : None("Seeds made before the two randomizers were in the game have no such file.");

    /// <summary>Where everything is, as the seed's randomizer writes it; else as the game reads it.</summary>
    public static Paper OfSpoiler(Seed seed)
    {
        if (seed.Sealed)
            return None("A race: its contents stay hidden.");
        if (OfSeed(seed) is { Text: { } text })
            try
            {
                using var json = JsonDocument.Parse(text, new JsonDocumentOptions { AllowTrailingCommas = true });
                if (json.RootElement.TryGetProperty("spoiler_text", out var words) && words.ValueKind == JsonValueKind.String)
                    return new(FileName(seed.Name) + "_Spoiler.txt", words.GetString());
                if (seed.Origin == SeedOrigin.Alttpr && json.RootElement.TryGetProperty("spoiler", out var spoiler) && spoiler.ValueKind == JsonValueKind.Object && spoiler.EnumerateObject().Count() > 1)
                    return new(FileName(seed.Name) + " spoiler.txt", JsonSerializer.Serialize(spoiler, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
            }
            catch (JsonException) { }
        if (seed.Spoiler.Count == 0)
            return None("Its file does not tell where things are.");
        var said = new StringBuilder(seed.Name).Append(" (").Append(seed.Hash).Append(")\n");
        foreach (var area in seed.Spoiler.GroupBy(s => s.Area))
        {
            said.Append('\n').Append(area.Key).Append('\n');
            foreach (var (_, place, item) in area)
                said.Append("  ").Append(place).Append(": ").Append(Seed.Pretty(item)).Append('\n');
        }
        return new(FileName(seed.Name) + " spoiler.txt", said.ToString());
    }
}
