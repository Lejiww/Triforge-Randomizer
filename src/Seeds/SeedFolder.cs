using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Makers;
using Randomizer.Roms;

namespace Randomizer;

/// <summary>
/// The player's seeds: the mod's Seeds folder. A seed's own text (.json, alttpr.com's .txt) is read there as it is. Any
/// other file of the two randomizers put in it (<see cref="SeedFiles.Kinds"/>: a ROM, a patch, Archipelago's .zip) is read
/// once, when the game starts: its seed, or each player's, is written beside it as a .json, and the file goes to Seeds/Imported,
/// untouched. One that cannot be read stays where it is, said why (<see cref="Broken"/>), and is tried again at the next start.
/// </summary>
internal sealed class SeedFolder
{
    private const string ImportedFolder = "Imported";
    private static readonly JsonSerializerOptions s_written = new() { WriteIndented = true };
    private static readonly JsonDocumentOptions s_read = new() { AllowTrailingCommas = true };

    private readonly Action<string> _log;
    private readonly Func<byte[]> _japanese;

    public string Path { get; }
    public List<Seed> Seeds { get; } = new();
    /// <summary>The files no seed could be read of, and why, for the player.</summary>
    public List<(string File, string Why)> Broken { get; } = new();

    /// <param name="japanese">Gives the player's Japanese 1.0 game, null when they have none (Archipelago's files and .bps change it).</param>
    public SeedFolder(string path, Action<string> log, Func<byte[]> japanese)
    {
        (Path, _log, _japanese) = (path, log, japanese);
        Directory.CreateDirectory(path);
    }

    /// <summary>A file that cannot be read, whatever is wrong with it, keeps neither the others from being read nor the mod from starting.</summary>
    internal static bool Fails(Exception ex) => ex is not OutOfMemoryException;

    /// <summary>Why a file cannot be read, for the player.</summary>
    internal static string Why(Exception ex) => ex is IOException or UnauthorizedAccessException or Archipelago.PlayerFileException ? ex.Message : "the file is damaged";

    /// <summary>Reads the whole folder again.</summary>
    /// <param name="progress">Told each file before it is read: its name, its place, how many there are.</param>
    public void Load(Action<string, int, int> progress = null)
    {
        Seeds.Clear();
        Broken.Clear();
        // the files to import first: what they become is then read with the others
        var others = Files().Where(f => !ReadAsItIs(f)).ToList();
        for (int i = 0; i < others.Count; i++)
        {
            progress?.Invoke(System.IO.Path.GetFileName(others[i]), i, others.Count);
            if (File.Exists(others[i]))   // (a spoiler goes with its .aplttp)
                Convert(others[i]);
        }
        // (the .txt last: alttpr.com's "Save Spoiler" says less than its .json, one seed when both are there)
        var files = Files().Where(f => ReadAsItIs(f) && !IsSettings(f)).OrderBy(f => Is(f, ".txt")).ThenBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        for (int i = 0; i < files.Count; i++)
        {
            progress?.Invoke(System.IO.Path.GetFileNameWithoutExtension(files[i]), i, files.Count);
            try
            {
                var seed = Seed.Load(files[i]);
                if (!Is(files[i], ".txt") || Seeds.All(s => s.Hash != seed.Hash))
                    Seeds.Add(seed);
            }
            catch (Exception ex) when (Fails(ex))
            {
                Refuse(files[i], ex);
            }
        }
        _log($"{Seeds.Count} seeds, {Broken.Count} unreadable");
    }

    private static bool Is(string file, string kind) => file.EndsWith(kind, StringComparison.OrdinalIgnoreCase);

    // The seeds' files of the folder; any other text (a player's notes) is none.
    private IEnumerable<string> Files() => Directory.GetFiles(Path).Where(f => SeedFiles.Kinds.Any(k => Is(f, k)))
        .Where(f => !Is(f, ".txt") || SeedReader.IsSpoilerText(f) || ArchipelagoSpoiler.IsFile(f)).OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

    private static bool ReadAsItIs(string file) => Is(file, ".json") || Is(file, ".txt") && SeedReader.IsSpoilerText(file);

    // (alttpr.com's Customizer saves its settings as a .json too: the import screen shows them)
    private static bool IsSettings(string file)
    {
        if (!Is(file, ".json"))
            return false;
        try
        {
            using var stream = File.OpenRead(file);
            using var json = JsonDocument.Parse(stream, new JsonDocumentOptions { AllowTrailingCommas = true });
            return Options.AlttprFile.Is(json.RootElement);
        }
        catch (Exception ex) when (Fails(ex)) { return false; }
    }

    private void Refuse(string file, Exception ex)
    {
        string name = System.IO.Path.GetFileName(file), why = Why(ex);
        Broken.Add((name, why));
        _log($"{name} skipped: {why}" + (why == ex.Message ? "" : $" ({ex.GetType().Name}: {ex.Message})"));
    }

    // ---- the other files ----------------------------------------------------------------------------------------------
    private void Convert(string file)
    {
        try
        {
            // (taken out of their .zip, Archipelago's .aplttp and their spoiler lie side by side: they are read together)
            string game = GameOf(file), spoiler = game == null ? null : System.IO.Path.Combine(Path, game + "_Spoiler.txt");
            if (!Is(file, ".aplttp") && !Is(file, Roms.BetaRom.Ending) || !File.Exists(spoiler))
                spoiler = null;
            if (Is(file, "_Spoiler.txt") && game != null && Patches(game).Any())
                return;
            var seeds = SeedFiles.Open(file, File.ReadAllBytes(file), _japanese, spoiler == null ? null : File.ReadAllText(spoiler));
            var made = File.GetLastWriteTime(file);
            Keep(file);   // (first: a file that could not be moved would give its seeds again at each start)
            foreach (var found in seeds)
                Write(found, made);
            // (it stays until the last player's file is read)
            if (spoiler != null && !Patches(game).Any())
                Keep(spoiler);
        }
        catch (Exception ex) when (Fails(ex))
        {
            Refuse(file, ex);
        }
    }

    // "AP_33725839743967058181" of "AP_33725839743967058181_P1_Anna.aplttp" and of "AP_33725839743967058181_Spoiler.txt"
    private static string GameOf(string file) =>
        System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetFileName(file), @"^(AP_\d+)_") is { Success: true } m ? m.Groups[1].Value : null;

    private IEnumerable<string> Patches(string game) => 
        Directory.EnumerateFiles(Path, game + "_P*.aplttp").Concat(Directory.EnumerateFiles(Path, game + "_P*" + Roms.BetaRom.Ending)).Distinct();

    private void Keep(string file)
    {
        string folder = System.IO.Path.Combine(Path, ImportedFolder);
        Directory.CreateDirectory(folder);
        File.Move(file, Free(folder, System.IO.Path.GetFileNameWithoutExtension(file), System.IO.Path.GetExtension(file)));
    }

    // Written with its date: that of the file it comes from, the list's order.
    private string Write(SeedFiles.Found found, DateTime made)
    {
        string path = Free(Path, found.Name, ".json");
        File.WriteAllText(path, found.Text);
        File.SetLastWriteTime(path, made);
        _log($"{System.IO.Path.GetFileName(path)}: imported");
        return path;
    }

    // A name no file has yet, without what a file's name cannot hold.
    private static string Free(string folder, string name, string kind)
    {
        name = new string(name.Select(c => c < ' ' || "\\/:*?\"<>|".Contains(c) ? '_' : c).ToArray()).Trim().TrimEnd('.');
        if (name.Length > 100)
            name = name[..100];
        string path = System.IO.Path.Combine(folder, name + kind);
        for (int i = 2; File.Exists(path); i++)
            path = System.IO.Path.Combine(folder, $"{name} ({i}){kind}");
        return path;
    }

    /// <summary>Imports a file's bytes (chosen, dropped or downloaded): its seeds, those already there as they are.</summary>
    /// <exception cref="IOException">It holds none, or cannot be read: why, for the player.</exception>
    public List<Seed> Import(string name, byte[] file)
    {
        var seeds = new List<Seed>();
        try
        {
            foreach (var found in SeedFiles.Open(name, file, _japanese))
            {
                var seed = Seed.Parse(found.Text, "", DateTime.Now);
                if (seed.Items.Count == 0)
                    throw new BadPatchException("not a seed");
                if (Seeds.FirstOrDefault(s => s.Hash == seed.Hash) is not { } known)
                    Seeds.Add(known = Seed.Load(Write(found, DateTime.Now)));
                seeds.Add(known);
            }
        }
        catch (UnauthorizedAccessException ex) { throw new IOException(ex.Message, ex); }
        catch (Exception ex) when (ex is not IOException && Fails(ex)) { throw new BadPatchException("not a seed, or the file is damaged"); }
        return seeds;
    }

    // ---- what waits in the folder -----------------------------------------------------------------------------------------
    /// <summary>The files of the folder that are in no list yet: put there since the game started, not readable, or settings.</summary>
    public List<string> Waiting()
    {
        try
        {
            var known = Seeds.Select(s => System.IO.Path.GetFullPath(s.Path)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return Files().Concat(Directory.GetFiles(Path).Where(f => SeenFile.SettingsKinds.Any(k => Is(f, k))))
                .Where(f => !known.Contains(System.IO.Path.GetFullPath(f)) && !(Is(f, "_Spoiler.txt") && GameOf(f) is { } game && Patches(game).Any()))
                .OrderByDescending(File.GetLastWriteTime).ToList();
        }
        catch (Exception ex) when (Fails(ex)) { return new(); }
    }

    /// <summary>Imports a file that waits in the folder: its seeds, those already there as they are.</summary>
    /// <exception cref="IOException">It cannot be: why, for the player.</exception>
    public List<Seed> Take(string file)
    {
        var before = Files().Where(ReadAsItIs).ToHashSet();
        Broken.Clear();
        bool own = ReadAsItIs(file);
        if (!own)
            Convert(file);
        var seeds = new List<Seed>();
        foreach (string path in own ? new[] { file } : Files().Where(f => ReadAsItIs(f) && !before.Contains(f)).ToArray())
            try
            {
                var seed = Seed.Load(path);
                if (Seeds.FirstOrDefault(s => s.Hash == seed.Hash) is not { } known)
                    Seeds.Add(known = seed);
                seeds.Add(known);
            }
            catch (Exception ex) when (Fails(ex)) { Refuse(path, ex); }
        return seeds.Count > 0 ? seeds : throw new BadPatchException(Broken.Count > 0 ? Broken[0].Why : "not a seed");
    }

    // ---- the seeds' files -----------------------------------------------------------------------------------------------
    /// <summary>
    /// A seed just made: written in the folder, read back as the list reads every seed, and added (the same code and
    /// settings again: the seed already there). Null if it cannot be written.
    /// </summary>
    public Seed Add(MadeSeed made)
    {
        var known = Seeds.FirstOrDefault(s => s.Hash == made.Hash);
        if (known != null && !made.Named)
            return known;
        try
        {
            // (made again with another name or other notes: they are what changes in its file)
            string path = known?.Path ?? System.IO.Path.Combine(Path, $"{FileName(made.Name)} {made.Hash}.json");
            File.WriteAllText(path, made.Text);
            var seed = Seed.Load(path);
            if (known != null)
                Seeds.Remove(known);
            Seeds.Add(seed);
            _log($"seed made: {seed.Name} ({seed.Hash}), code {(seed.Code != null ? Gen.SeedCode.Text(seed.Code) : "none")}");
            return seed;
        }
        catch (Exception ex) when (Fails(ex))
        {
            _log($"the seed could not be written: {ex.Message}");
            return null;
        }
    }

    // What a file may be called of a name.
    private static string FileName(string name)
    {
        string kept = string.Concat(name.Select(c => c < ' ' || "<>:\"/\\|?*".Contains(c) ? '-' : c)).Trim(' ', '.');
        return kept.Length > 60 ? kept[..60].TrimEnd() : kept;
    }

    /// <summary>Deletes a seed and its file. The game files that play it go on: their saves keep the whole seed.</summary>
    public bool Delete(Seed seed)
    {
        try
        {
            File.Delete(seed.Path);
        }
        catch (Exception ex) when (Fails(ex))
        {
            _log($"{seed.Path} could not be deleted: {ex.Message}");
            return false;
        }
        Seeds.Remove(seed);
        _log($"seed deleted: {seed.Name} ({seed.Hash})");
        return true;
    }

    /// <summary>Renames a seed (its file keeps a "name"); the seed read again is returned, null if it failed.</summary>
    public Seed Rename(Seed seed, string name)
    {
        try
        {
            var node = JsonNode.Parse(File.ReadAllText(seed.Path), documentOptions: s_read);
            node["name"] = name;
            // (a date the file does not say stays the file's)
            var made = File.GetLastWriteTime(seed.Path);
            File.WriteAllText(seed.Path, node.ToJsonString(s_written));
            File.SetLastWriteTime(seed.Path, made);
            var renamed = Seed.Load(seed.Path);
            Seeds[Seeds.IndexOf(seed)] = renamed;
            _log($"seed renamed: {renamed.Name} ({renamed.Hash})");
            return renamed;
        }
        catch (Exception ex) when (Fails(ex))
        {
            _log($"{seed.Path} could not be renamed: {ex.Message}");
            return null;
        }
    }
}
