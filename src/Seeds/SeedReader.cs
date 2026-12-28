using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Randomizer.Roms;

namespace Randomizer;

/// <summary>
/// Reads the seeds' files: one reader per randomizer (<see cref="All"/>), which knows its own files and says in the
/// mod's words what they change in the game (<see cref="Seed"/>). What they share is here: the spoiler, the hash, the name.
/// </summary>
internal abstract class SeedReader
{
    private static readonly SeedReader[] All = { new TriforgeSeeds(), new ArchipelagoSeeds(), new AlttprSeeds() };

    /// <summary>Whether this file is one of the randomizer's.</summary>
    protected abstract bool Knows(JsonElement root);

    /// <summary>What only this randomizer's files say: the rules, the world's changes, the date; what the mod cannot play
    /// of the seed goes in <paramref name="problems"/> (none: it plays).</summary>
    /// <param name="rom">What the seed changes in the game (its "patch"), null when the file has none.</param>
    protected abstract void Read(JsonElement root, JsonElement spoiler, RomImage rom, Seed seed, List<string> problems);

    /// <param name="begun">The copy a game file keeps of its seed: read whatever it holds.</param>
    /// <exception cref="BadPatchException">It names what the game does not have.</exception>
    public static Seed Read(string text, string path, DateTime written, bool begun)
    {
        using var doc = JsonDocument.Parse(text, new JsonDocumentOptions { AllowTrailingCommas = true });
        var root = doc.RootElement;
        var reader = All.First(r => r.Knows(root));
        var seed = new Seed { Text = text, Path = path, Made = written };
        var rom = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("patch", out var patch) ? RomImage.Of(patch) : null;
        // (a race: nothing the file says of its items is kept but for the game)
        seed.Sealed = rom?.Ciphered == true;
        var spoiler = Child(root, "spoiler") ?? (Text(root, "randomizer").Length == 0 ? root : default);
        ReadSpoiler(spoiler, seed);
        seed.Hash = Text(root, "hash") is { Length: > 0 } own ? own
            : HashOf(path) is { Length: > 0 } named ? named
            : Digest(seed.Items);
        seed.Name = Text(root, "name").Trim() is { Length: > 0 } name ? name
            : seed["name"].Trim() is { Length: > 0 } given ? given   // (its maker's)
            : HashOf(path) is { Length: > 0 } code ? code   // (the site's long name: its settings are said beside)
            : path.Length != 0 ? Path.GetFileNameWithoutExtension(path) : seed.Hash;
        var problems = new List<string>();
        reader.Read(root, spoiler, rom, seed, problems);
        if (!begun && !SeedBounds.Fit(seed))
            throw new BadPatchException("the file is damaged");
        seed.Rules.AsTheirRoms = seed.Origin != SeedOrigin.Triforge;
        if (seed.Items.Count < 100)
            problems = new() { rom == null ? "the file says neither its items nor what it changes in the game: take the seed's own file" : "the items are not all in the file" };
        problems.AddRange(NotPlayed.Of(seed));
        // (what a race holds is not even hinted at)
        seed.Problem = problems.Count == 0 ? "" : "Not supported yet: " + (seed.Sealed ? "something this race asks for" : string.Join(", ", problems.Distinct())) + ".";
        if (seed.Sealed)
        {
            seed.Spoiler.Clear();
            seed.Notes.Clear();
            seed.Notes.Add("A race: what it holds stays hidden, even in this game's files.");
            return seed;
        }
        var started = seed.Equipped.Where(e => e != "BossHeartContainer").GroupBy(e => e)
            .Select(e => Seed.Pretty(e.Key) + (e.Count() > 1 ? " x" + e.Count() : "")).ToList();
        if (started.Count > 0)
            seed.Notes.Add("Starting items: " + string.Join(", ", started) + ".");
        return seed;
    }

    // The spoiler: an object per area, location -> item, and a few others ("meta", "Equipped", "Special"...).
    private static void ReadSpoiler(JsonElement spoiler, Seed seed)
    {
        if (spoiler.ValueKind != JsonValueKind.Object)
            return;
        foreach (var region in spoiler.EnumerateObject())
        {
            if (region.Value.ValueKind != JsonValueKind.Object)
                continue;
            switch (region.Name)
            {
                case "meta":
                    foreach (var m in region.Value.EnumerateObject())
                        seed.Meta[m.Name] = m.Value.ValueKind switch
                        {
                            JsonValueKind.String => m.Value.GetString(),
                            // (as the file writes them: the element's own words begin with a capital)
                            JsonValueKind.True => "true", JsonValueKind.False => "false",
                            _ => m.Value.ToString(),
                        };
                    break;
                case "playthrough": case "Bosses": case "Shops": case "paths": case "Entrances":
                    break;
                case "Equipped":
                    foreach (var m in region.Value.EnumerateObject())
                        if (m.Value.ValueKind == JsonValueKind.String)
                            seed.Equipped.Add(Strip(m.Value.GetString()));
                    break;
                default:
                    foreach (var m in region.Value.EnumerateObject())
                        if (m.Value.ValueKind == JsonValueKind.String)
                        {
                            (region.Name == "Special" ? seed.Special : seed.Items)[Strip(m.Name)] = Strip(m.Value.GetString());
                            seed.Spoiler.Add((region.Name, Strip(m.Name), Strip(m.Value.GetString())));
                        }
                    break;
            }
        }
        // The prizes are with the items in the spoiler ("Eastern Palace - Prize").
        foreach (var kv in seed.Items.Where(kv => kv.Key.EndsWith(" - Prize")))
            seed.Special[kv.Key] = kv.Value;
    }

    private static string Strip(string s) => s.EndsWith(":1") ? s[..^2] : s;

    // The seed's hash in the name alttpr.com gives its files ("alttpr - NoGlitches-open-ganon_4yGqw1oqGW.txt"), "" if none.
    private static string HashOf(string path)
    {
        var m = System.Text.RegularExpressions.Regex.Match(Path.GetFileNameWithoutExtension(path), "^alttpr (?:.*_|- )([A-Za-z0-9]{10})(_|$| )");
        return m.Success ? m.Groups[1].Value : "";
    }

    private static string Digest(Dictionary<string, string> items)
    {
        var placements = string.Join("|", items.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => kv.Key + "=" + kv.Value));
        return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(placements)))[..10];
    }

    /// <summary>A .txt that is alttpr.com's spoiler ("Save Spoiler": the .json's spoiler, alone), not a note of the player's.</summary>
    public static bool IsSpoilerText(string path)
    {
        try
        {
            using var file = new StreamReader(path);
            var start = new char[64];
            int n = file.Read(start, 0, start.Length);
            return new string(start, 0, n).TrimStart().StartsWith('{');
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // ---- reading a file someone may have changed by hand: what is missing or of another kind is as if it was not there
    protected static JsonElement? Child(JsonElement o, string key) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Object ? v : null;

    protected static IEnumerable<JsonElement> List(JsonElement o, string key) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Array ? v.EnumerateArray() : Enumerable.Empty<JsonElement>();

    protected static string Text(JsonElement o, string key, string absent = "") =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : absent;

    protected static int Number(JsonElement o, string key, int absent = 0) =>
        o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : absent;

    /// <summary>[1, 2, 3] or "1,2,3" (-1 for what is no number), null when there is none.</summary>
    protected static int[] Numbers(JsonElement o, string key) =>
        !o.TryGetProperty(key, out var v) ? null
        : v.ValueKind == JsonValueKind.String ? v.GetString().Split(',').Select(x => int.TryParse(x, out int i) ? i : -1).ToArray()
        : v.ValueKind == JsonValueKind.Array ? v.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Number && x.TryGetInt32(out int i) ? i : -1).ToArray()
        : null;

    /// <summary>A number of crystals the settings say, 0 to 7; anything else ("random", nothing) is <paramref name="absent"/>.</summary>
    protected static int Crystals(string said, int? absent) =>
        int.TryParse(said, out int n) && n is >= 0 and <= 7 ? n : absent is int a and >= 0 and <= 7 ? a : 7;
}
