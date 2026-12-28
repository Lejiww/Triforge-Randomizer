using System.Text;
using System.Text.Json;
using Randomizer.Archipelago;
using Randomizer.Options;

namespace Randomizer;

/// <summary>
/// A file the player shows (chosen, dropped, or in the Seeds folder), and what it is: seeds, or settings to make some with.
/// Nothing is kept yet: the import screen says what it holds first.
/// </summary>
internal sealed class SeenFile
{
    /// <summary>The settings' files; the others are <see cref="SeedFiles.Kinds"/>.</summary>
    public static readonly string[] SettingsKinds = { ".yaml", ".yml" };
    public static readonly string[] Kinds = SeedFiles.Kinds.Concat(SettingsKinds).ToArray();

    public string Name { get; private init; }
    /// <summary>Its place in the Seeds folder, null when it comes from elsewhere.</summary>
    public string Path { get; private init; }
    public byte[] Bytes { get; private init; }

    /// <summary>The seeds it holds: one, or one a player.</summary>
    public List<Seed> Seeds { get; } = new();
    /// <summary>The settings it holds, null when it is a seed's file.</summary>
    public OptionSet Settings { get; private set; }
    public OptionList List { get; private set; }
    /// <summary>Why nothing can be done with it, "" when all is well.</summary>
    public string Problem { get; private set; } = "";
    /// <summary>It is a file of one of the randomizers, whether it can be read or not.</summary>
    public bool Ours { get; private set; } = true;
    /// <summary>What it is, in a word or two.</summary>
    public string What { get; private set; } = "Unknown";

    /// <summary>What a file is; a settings' file of several players gives one a player.</summary>
    public static List<SeenFile> Of(string name, byte[] bytes, Func<byte[]> japanese, string path = null)
    {
        var seen = new SeenFile { Name = name, Path = path, Bytes = bytes };
        string kind = System.IO.Path.GetExtension(name).ToLowerInvariant();
        try
        {
            if (SettingsKinds.Contains(kind))
                return Players(seen);
            if (kind == ".json")
            {
                using var json = JsonDocument.Parse(bytes.AsMemory(Mark(bytes)), new JsonDocumentOptions { AllowTrailingCommas = true });
                if (AlttprFile.Is(json.RootElement))
                {
                    (seen.Settings, seen.List, seen.What) = (AlttprFile.Read(Encoding.UTF8.GetString(bytes, Mark(bytes), bytes.Length - Mark(bytes))), OptionLists.Alttpr, "Settings");
                    return new() { seen };
                }
            }
            foreach (var found in SeedFiles.Open(name, bytes, japanese))
            {
                var seed = Seed.Parse(found.Text, "", DateTime.Now);
                if (seed.Items.Count == 0)
                    throw new Roms.BadPatchException("not a seed");
                if (seed.Name.Length == 0)
                    seed.Name = found.Name;
                seen.Seeds.Add(seed);
            }
            seen.List = seen.Seeds[0].OptionList;
            seen.What = seen.Seeds.Count > 1 ? $"{seen.Seeds.Count} players' seeds" : Whole(seen.Seeds[0]) ? "Seed" : "Spoiler only";
        }
        catch (Exception ex) when (SeedFolder.Fails(ex))
        {
            seen.Problem = ex is JsonException ? "the file is damaged" : ex is IOException or PlayerFileException ? ex.Message : "not a seed, or the file is damaged";
            if (kind is ".aplttp" or Roms.BetaRom.Ending)
                seen.List = OptionLists.Archipelago;
            if (ex is NeedsGameException)
                seen.What = "Needs your Japanese game";
            // (a .json, a .txt, a .zip or a .sfc may be anything)
            seen.Ours = kind is ".aplttp" or Roms.BetaRom.Ending or ".bps" or ".archipelago" or ".yaml" or ".yml" || ex is NeedsGameException;
        }
        return new() { seen };
    }

    // (some editors begin a text with a mark of theirs)
    private static int Mark(byte[] bytes) => bytes.Length > 2 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;

    private static List<SeenFile> Players(SeenFile file)
    {
        var files = PlayerFile.Read(Encoding.UTF8.GetString(file.Bytes, Mark(file.Bytes), file.Bytes.Length - Mark(file.Bytes)));
        if (files.Count == 0)
            throw new PlayerFileException("the file is empty");
        return files.Select((f, i) =>
        {
            var seen = new SeenFile { Name = files.Count == 1 ? file.Name : $"{file.Name} ({i + 1} of {files.Count})", Path = file.Path, Bytes = file.Bytes, List = OptionLists.Archipelago, What = "Settings" };
            try { seen.Settings = ArchipelagoFile.Read(f); }
            catch (Exception ex) when (SeedFolder.Fails(ex)) { seen.Problem = SeedFolder.Why(ex); }
            return seen;
        }).ToList();
    }

    // Read of its ROM, not of a spoiler alone.
    private static bool Whole(Seed seed) => seed.Texts.Count > 0 || seed.Sealed || seed.Origin == SeedOrigin.Triforge;

    /// <summary>What a seed's file says and what it does not: a name, what is known of it, whether it is in the file.</summary>
    public static List<(string Name, string About, bool There)> Holds(Seed seed)
    {
        bool whole = Whole(seed);
        string Said(params string[] keys) => seed.Sealed || seed.Options == null ? "" : keys.Where(k => seed.Options.Option(k) != null).Select(k => seed.Options.Show(k)).FirstOrDefault() ?? "";
        bool archipelago = seed.OptionList == OptionLists.Archipelago;
        return new()
        {
            ("Items", seed.Sealed ? "hidden" : $"{seed.Items.Count} places", true),
            ("Doors", Said("entrance_shuffle"), whole || seed.Entrances != null || Said("entrance_shuffle") is "" or "None" or "Vanilla"),
            (archipelago ? "Small keys" : "Keys, maps, compasses", Said("dungeon_items", "small_key_shuffle"), true),
            ("Prizes and medallions", "", whole || seed.Special.Count > 0),
            ("Hints and people's words", "", whole),
            ("Shops", "", whole || seed.Shops.Count > 0),
            ("Enemies and bosses", "", whole || seed.EnemyWorld != null),
        };
    }

    /// <summary>What these settings change from the defaults.</summary>
    public static List<(string Name, string Value)> Changes(OptionSet settings, OptionList list) =>
        list.Options.Where(o => !o.Kept && !o.Label && !settings.Same(o.Key, list.Default)).Select(o => (o.Name, settings.Show(o.Key))).ToList();
}
