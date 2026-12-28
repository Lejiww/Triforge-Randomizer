using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Randomizer;

/// <summary>
/// A seed of alttpr.com asked by its link or its code. The site is asked what its own page of the seed asks; nothing but the
/// seed's code is sent, and only after the player has allowed it (<see cref="RandomizerMod.MayAskTheSite"/>).
/// </summary>
internal static partial class SiteSeeds
{
    private const int MostBytes = 8 << 20;   // (a seed is well under 1 MB)

    internal static readonly HttpClient s_site = new() { BaseAddress = new Uri("https://alttpr.com/"), Timeout = TimeSpan.FromSeconds(20), MaxResponseContentBufferSize = MostBytes };

    /// <summary>The seed's code in what the player typed or pasted: "https://alttpr.com/en/h/4yGqw1oqGW", or the code alone;
    /// null when there is none.</summary>
    public static string CodeIn(string typed)
    {
        typed = typed.Trim();
        return Link().Match(typed) is { Success: true } link ? link.Groups[1].Value : Code().IsMatch(typed) ? typed : null;
    }

    [GeneratedRegex(@"^(?:https?://)?(?:www\.)?alttpr\.com/(?:[A-Za-z_-]+/)?h/([A-Za-z0-9]{10,16})(?:[/?#].*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex Link();

    [GeneratedRegex("^[A-Za-z0-9]{10,16}$")]
    private static partial Regex Code();

    /// <summary>The seed's file, named as the site names it.</summary>
    /// <exception cref="IOException">It could not be had: why, for the player.</exception>
    public static async Task<(string Name, byte[] File)> Get(string code)
    {
        try
        {
            using var answer = await s_site.GetAsync("hash/" + code).ConfigureAwait(false);
            if (!answer.IsSuccessStatusCode && answer.StatusCode != HttpStatusCode.NotFound)
                throw new IOException($"alttpr.com cannot give it now (answer {(int)answer.StatusCode}). Try again later.");
            var file = await answer.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            // (of a code it does not know the site says nothing at all)
            if (answer.StatusCode == HttpStatusCode.NotFound || file.Length == 0)
                throw new IOException("alttpr.com has no seed with this code. Capital and small letters are not the same in it.");
            using var doc = JsonDocument.Parse(file);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("patch", out _))
                throw new IOException("alttpr.com did not answer with a seed. Try again later.");
            return (Name(doc.RootElement, code) + ".json", file);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new IOException("alttpr.com could not be reached. Check the Internet connection of this device.", ex);
        }
        catch (JsonException ex)
        {
            throw new IOException("alttpr.com did not answer with a seed. Try again later.", ex);
        }
    }

    // "alttpr - NoGlitches-open-ganon_4yGqw1oqGW"; a race says nothing of itself: "alttpr - 4yGqw1oqGW"
    private static string Name(JsonElement seed, string code)
    {
        var said = new StringBuilder();
        if (seed.TryGetProperty("spoiler", out var spoiler) && spoiler.ValueKind == JsonValueKind.Object && spoiler.TryGetProperty("meta", out var meta) && meta.ValueKind == JsonValueKind.Object)
            foreach (var key in new[] { "logic", "mode", "goal" })
                if (meta.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
                    said.Append(said.Length > 0 ? "-" : "").Append(value.GetString());
        return said.Length > 0 ? $"alttpr - {said}_{code}" : $"alttpr - {code}";
    }
}
