using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Randomizer.Roms;

namespace Randomizer;

/// <summary>
/// The files the two randomizers give their players: alttpr.com's .json, its spoiler's .txt, its ROM; Archipelago's
/// .aplttp (.aplttpbeta for its beta), the .zip of a whole multiworld, its spoiler, its ROM; a .bps patch of either. Each is turned into one text,
/// the kind <see cref="SeedReader"/> reads and a game file keeps: a file that is a ROM, or needs the player's to be read,
/// into the seed's part of it alone (<see cref="RomImage.Keep"/>).
/// </summary>
internal static class SeedFiles
{
    /// <summary>A seed found in a file: the name to show, and its text.</summary>
    public sealed record Found(string Name, string Text);

    /// <summary>The files looked at in the Seeds folder (a .txt only when it is a spoiler).</summary>
    public static readonly string[] Kinds = { ".json", ".txt", ".aplttp", BetaRom.Ending, ".zip", ".sfc", ".smc", ".bps", ".archipelago" };

    // No seed is near these: a file that says more is not one.
    private const int MaxPatch = 16 << 20, MaxText = 32 << 20, MostPlayers = 255;
    // (a multiworld's spoiler is copied in each player's seed: their letters in all)
    private const long MostSpoilers = 128 << 20;

    /// <summary>The seeds of a file: one, or one per player of a multiworld (.zip).</summary>
    /// <param name="japanese">Gives the player's own Japanese 1.0 game (null: they have none), asked only when needed.</param>
    /// <param name="spoiler">Archipelago's spoiler that came beside a .aplttp, null when there is none.</param>
    /// <exception cref="IOException">The file is no seed, or cannot be read: why, for the player.</exception>
    public static List<Found> Open(string path, byte[] file, Func<byte[]> japanese, string spoiler = null)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        switch (Path.GetExtension(path).ToLowerInvariant())
        {
            case ".json":
                return new() { new(name, Encoding.UTF8.GetString(file)) };
            case ".txt":
                return Spoiler(name, new StreamReader(new MemoryStream(file)).ReadToEnd());
            case ".sfc" or ".smc":
                return new() { OfRom(name, file) };
            case ".bps":
                return new() { OfRom(name, RomPatches.Bps(file, Source(japanese))) };
            case ".aplttp" or BetaRom.Ending:
                return new() { OfPatch(name, file, japanese, spoiler) };
            case ".zip":
                return OfZip(name, file, japanese);
            case ".archipelago":
                throw new BadPatchException("this file is the server's: take the player's .aplttp, or the whole .zip");
        }
        throw new BadPatchException("not a seed");
    }

    // ---- Archipelago's packages ---------------------------------------------------------------------------------------
    // A multiworld: each player's .aplttp and, when it has one, the spoiler of them all.
    private static List<Found> OfZip(string name, byte[] file, Func<byte[]> japanese)
    {
        using var zip = Unzip(file);
        var spoiler = zip.Entries.FirstOrDefault(e => e.Name.EndsWith("_Spoiler.txt", StringComparison.OrdinalIgnoreCase) && e.Length <= MaxText) is { } text
            ? new StreamReader(new MemoryStream(Entry(text, MaxText))).ReadToEnd() : null;
        var worlds = zip.Entries.Where(e => Path.GetExtension(e.Name).ToLowerInvariant() is ".aplttp" or BetaRom.Ending).ToList();
        if (worlds.Count == 0)
            return spoiler != null ? Spoiler(name, spoiler) : throw new BadPatchException("no world of A Link to the Past in this .zip");
        if (worlds.Count > MostPlayers)
            throw new BadPatchException("too many players in this file");
        if (spoiler != null && worlds.Count * (long)spoiler.Length > MostSpoilers)
            spoiler = null;   // (the worlds say all that is played)
        return worlds.ConvertAll(world => OfPatch(Path.GetFileNameWithoutExtension(world.Name), Entry(world, MaxPatch), japanese, spoiler));
    }

    // A .aplttp is itself a .zip: who it is for, and what to change in the player's Japanese 1.0 game.
    private static Found OfPatch(string name, byte[] file, Func<byte[]> japanese, string spoiler)
    {
        using var zip = Unzip(file);
        var said = zip.GetEntry("archipelago.json") is { } about ? Entry(about, MaxText) : throw new BadPatchException("not a file of Archipelago");
        byte[] Part(string part) => zip.GetEntry(part) is { } entry ? Entry(entry, MaxPatch) : throw new BadPatchException("nothing to change in the game in this file");
        using var json = JsonDocument.Parse(said);
        string Said(string key) => json.RootElement.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
        byte[] made = Said("game") switch
        {
            "A Link to the Past" => RomPatches.Bsdiff(Part("delta.bsdiff4"), Source(japanese)),
            BetaRom.Game => BetaRom.Make(json.RootElement, Part, Source(japanese)),
            var game => throw new BadPatchException($"made for another game ({game})"),
        };
        int player = json.RootElement.TryGetProperty("player", out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out int n) ? n : 1;
        var rom = RomImage.Of(made) ?? throw new BadPatchException("not a randomized game");
        return new(Short(name), Write(rom, player, Said("player_name"), Said("server"), spoiler));
    }

    // "AP_33725839743967058181_P1_Anna" is "Anna 058181": the player's name, and enough of the seed to tell it from another
    private static string Short(string name) =>
        System.Text.RegularExpressions.Regex.Match(name, @"^AP_(\d{6,})_P\d+_(.+)$") is { Success: true } m ? $"{m.Groups[2].Value} {m.Groups[1].Value[^6..]}" : name;

    private static ZipArchive Unzip(byte[] file)
    {
        try
        {
            var zip = new ZipArchive(new MemoryStream(file));
            _ = zip.Entries.Count;   // (the list of what it holds is only read once asked for)
            return zip;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { throw new BadPatchException("the file is damaged"); }
    }

    private static byte[] Entry(ZipArchiveEntry entry, int most)
    {
        if (entry.Length > most)
            throw new BadPatchException("the file is not a seed's");
        try
        {
            using var stream = entry.Open();
            var bytes = new byte[entry.Length];
            stream.ReadExactly(bytes);
            return bytes;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { throw new BadPatchException("the file is damaged"); }
    }

    // ---- a ROM --------------------------------------------------------------------------------------------------------
    private static byte[] Source(Func<byte[]> japanese) => japanese() ?? throw new NeedsGameException();

    private static Found OfRom(string name, byte[] file)
    {
        var rom = RomImage.Of(file);
        if (rom == null || !(rom.Archipelago || rom.Title.StartsWith("VT ")))
            throw new BadPatchException("not a game made by alttpr.com or Archipelago");
        // (Archipelago's title: "AP068_1_..." is the first player's)
        int player = rom.Archipelago && int.TryParse(rom.Title.Split('_').ElementAtOrDefault(1), out int n) ? n : 1;
        return new(Short(name), Write(rom, player, "", "", null));
    }

    private static string Write(RomImage rom, int player, string playerName, string server, string spoiler)
    {
        using var stream = new MemoryStream();
        using (var json = new Utf8JsonWriter(stream))
        {
            json.WriteStartObject();
            json.WriteString("randomizer", rom.Archipelago ? ArchipelagoSeeds.Id : AlttprSeeds.Id);
            // alttpr.com signs its seed's code in the title: the same seed as its .json's
            json.WriteString("hash", rom.Archipelago ? rom.Digest() : rom.Title.Split(' ').ElementAtOrDefault(1) is { Length: 10 } code ? code : rom.Digest());
            if (rom.Archipelago)
            {
                json.WriteNumber("player", player);
                json.WriteString("player_name", playerName);
                json.WriteString("server", server);
                // (its spoiler says the players' names better: a ROM has them in small letters)
                if (spoiler == null || rom.Ciphered)
                {
                    json.WriteStartArray("players");
                    foreach (string named in ArchipelagoSeeds.NamesIn(rom))
                        json.WriteStringValue(named);
                    json.WriteEndArray();
                }
            }
            json.WritePropertyName("patch");
            rom.Keep(json);
            // (a race's spoiler tells what the race hides)
            if (spoiler != null && !rom.Ciphered)
                json.WriteString("spoiler_text", spoiler);
            json.WriteEndObject();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    // ---- a spoiler alone ----------------------------------------------------------------------------------------------
    // alttpr.com's is JSON, read as it is; Archipelago's holds every player of the multiworld.
    private static List<Found> Spoiler(string name, string text)
    {
        var spoiler = ArchipelagoSpoiler.Of(text);
        if (spoiler == null)
            return text.TrimStart('\ufeff', ' ', '\r', '\n').StartsWith('{') ? new() { new(name, text) } : throw new BadPatchException("not a seed's spoiler");
        int worlds = spoiler.Players.Count(p => p.Game == "A Link to the Past");
        if (worlds > MostPlayers || worlds * (long)text.Length > MostSpoilers)
            throw new BadPatchException("too many players in this file");
        var found = new List<Found>();
        for (int i = 0; i < spoiler.Players.Count; i++)
            if (spoiler.Players[i].Game == "A Link to the Past")
            {
                using var stream = new MemoryStream();
                using (var json = new Utf8JsonWriter(stream))
                {
                    json.WriteStartObject();
                    json.WriteString("randomizer", ArchipelagoSeeds.Id);
                    json.WriteNumber("player", i + 1);
                    json.WriteString("player_name", spoiler.Players[i].Name);
                    json.WriteString("spoiler_text", text);
                    json.WriteEndObject();
                }
                found.Add(new($"{spoiler.Players[i].Name} {(spoiler.Seed.Length > 6 ? spoiler.Seed[^6..] : spoiler.Seed)}", Encoding.UTF8.GetString(stream.ToArray())));
            }
        return found.Count > 0 ? found : throw new BadPatchException(spoiler.Players.Any(p => p.Game == BetaRom.Game)
            ? $"a world of Archipelago's beta cannot be made from its spoiler alone: take the player's {BetaRom.Ending}, or the whole .zip" : "no world of A Link to the Past in this spoiler");
    }
}

/// <summary>The file changes the Japanese 1.0 game, which the player has not given the launcher.</summary>
internal sealed class NeedsGameException : IOException
{
    public NeedsGameException() : base("it needs your Japanese 1.0 game, the one it was made for: add it in the launcher") { }
}
