using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Randomizer.Online;

/// <summary>What a game's items and locations are called, by their numbers.</summary>
internal sealed record GameNames(string Checksum, Dictionary<long, string> Items, Dictionary<long, string> Locations);

/// <summary>
/// The names of the games met on Archipelago's servers, kept on disk by the checksum the servers give them: each is asked
/// once. Used beside the game (what the server says is read there).
/// </summary>
/// <param name="folder">Where they are kept, null: nowhere.</param>
internal sealed class NamesKept(string folder)
{
    private readonly ConcurrentDictionary<string, GameNames> _games = new();
    private readonly ConcurrentDictionary<string, bool> _asked = new();

    public GameNames Of(string game) => game != null && _games.TryGetValue(game, out var names) ? names : null;

    /// <summary>These names are known already (read from the disk if they are there).</summary>
    public bool Has(string game, string checksum)
    {
        if (checksum.Length > 0 && Of(game)?.Checksum == checksum)
            return true;
        if (folder == null || checksum.Length == 0 || !File.Exists(PathOf(game, checksum)))
            return false;
        try
        {
            using var said = JsonDocument.Parse(File.ReadAllBytes(PathOf(game, checksum)));
            Read(game, said.RootElement);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException)
        {
            return false;
        }
    }

    /// <summary>The names of these games are being asked for: only those are taken.</summary>
    public void Expect(IEnumerable<string> games)
    {
        foreach (string game in games)
            _asked[game] = true;
    }

    /// <summary>A server's "DataPackage": the games asked.</summary>
    public void Take(JsonElement packet)
    {
        if (!packet.TryGetProperty("data", out var data) || !data.TryGetProperty("games", out var games))
            return;
        foreach (var game in games.EnumerateObject().Where(g => _asked.TryRemove(g.Name, out _)))
        {
            Read(game.Name, game.Value);
            Keep(game.Name, _games[game.Name]);
        }
    }

    private void Read(string game, JsonElement said) =>
        _games[game] = new(said.TryGetProperty("checksum", out var sum) ? sum.GetString() ?? "" : "", Numbered(said, "item_name_to_id"), Numbered(said, "location_name_to_id"));

    private static Dictionary<long, string> Numbered(JsonElement said, string key)
    {
        var names = new Dictionary<long, string>();
        if (said.TryGetProperty(key, out var all))
            foreach (var one in all.EnumerateObject())
                names[one.Value.GetInt64()] = one.Name;
        return names;
    }

    // (the names of games and their checksums come from the servers: neither is ever a file's name)
    private static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..20];
    private string PathOf(string game, string checksum) => Path.Combine(folder, $"{Hash(game)}-{Hash(checksum)}.json");

    private void Keep(string game, GameNames names)
    {
        if (folder == null || names.Checksum.Length == 0)
            return;
        try
        {
            Directory.CreateDirectory(folder);
            foreach (var older in Directory.EnumerateFiles(folder, Hash(game) + "-*.json").ToList())
                File.Delete(older);
            using var file = File.Create(PathOf(game, names.Checksum));
            using var json = new Utf8JsonWriter(file);
            json.WriteStartObject();
            json.WriteString("checksum", names.Checksum);
            foreach (var (key, all) in new[] { ("item_name_to_id", names.Items), ("location_name_to_id", names.Locations) })
            {
                json.WriteStartObject(key);
                foreach (var (number, name) in all)
                    json.WriteNumber(name, number);
                json.WriteEndObject();
            }
            json.WriteEndObject();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // (asked again the next time)
        }
    }
}
