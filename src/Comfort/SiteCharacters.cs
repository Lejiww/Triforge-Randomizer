using System.Text.Json;

namespace Randomizer;

/// <summary>A character of alttpr.com: who drew it, and where its file is.</summary>
internal sealed record SiteCharacter(string Name, string Author, string File, IReadOnlyList<string> Tags)
{
    /// <summary>Its file's name.</summary>
    public string FileName => Path.GetFileName(new Uri(File).AbsolutePath);
}

/// <summary>
/// The characters of alttpr.com, asked as its own page asks them: their list from the site, a file from where the site keeps
/// them. Nothing is sent but these two requests, and only once the player has allowed it.
/// </summary>
internal static class SiteCharacters
{
    // where the site's list says its files are; nowhere else is asked
    private const string Files = "https://alttpr-assets.s3.us-east-2.amazonaws.com/";

    private static readonly HttpClient s_files = new() { Timeout = TimeSpan.FromSeconds(20), MaxResponseContentBufferSize = Looks.CharacterFile.MostBytes };
    private static IReadOnlyList<SiteCharacter> s_known;

    /// <summary>Their list, by name, the game's own Link left out; kept for this run.</summary>
    /// <exception cref="IOException">It could not be had: why, for the player.</exception>
    public static async Task<IReadOnlyList<SiteCharacter>> All()
    {
        if (s_known != null)
            return s_known;
        try
        {
            return s_known = Read(await SiteSeeds.s_site.GetByteArrayAsync("sprites").ConfigureAwait(false));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new IOException("alttpr.com could not be reached. Check the Internet connection of this device.", ex);
        }
        catch (JsonException ex)
        {
            throw new IOException("alttpr.com did not answer with its characters. Try again later.", ex);
        }
    }

    internal static IReadOnlyList<SiteCharacter> Read(byte[] answer)
    {
        using var doc = JsonDocument.Parse(answer);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new JsonException("no list");
        static string Said(JsonElement e, string key) => e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
        return doc.RootElement.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object)
            .Select(e => new SiteCharacter(Said(e, "name"), Said(e, "author"), Said(e, "file"),
                e.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array ? tags.EnumerateArray().Where(t => t.ValueKind == JsonValueKind.String).Select(t => t.GetString()).ToArray() : Array.Empty<string>()))
            .Where(c => c.Name.Length > 0 && c.Author != "Nintendo" && c.File.StartsWith(Files, StringComparison.Ordinal) && Uri.TryCreate(c.File, UriKind.Absolute, out _)
                        && Looks.CharacterFile.Kinds.Contains(Path.GetExtension(c.File).ToLowerInvariant()))
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    /// <summary>A character's file.</summary>
    /// <exception cref="IOException">It could not be had: why, for the player.</exception>
    public static async Task<byte[]> File(SiteCharacter character)
    {
        try { return await s_files.GetByteArrayAsync(character.File).ConfigureAwait(false); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new IOException($"{character.Name} could not be fetched. Check the Internet connection of this device.", ex);
        }
    }
}
