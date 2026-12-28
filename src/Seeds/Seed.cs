using System.Text.Json.Serialization;

namespace Randomizer;

/// <summary>The randomizer a seed comes from.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SeedOrigin>))]
public enum SeedOrigin
{
    /// <summary>The mod's own generator.</summary>
    Triforge,
    /// <summary>alttpr.com, or its rules.</summary>
    Alttpr,
    /// <summary>Archipelago, or its rules.</summary>
    Archipelago,
}

/// <summary>
/// A seed, whichever randomizer made it: which item is at each location, the starting items, what it changes in the
/// game's rules and world. The mod places the items and applies the rest itself, no ROM is made or needed. The readers
/// (<see cref="SeedReader"/>) fill it from the seeds' files; a game file keeps what it plays (<see cref="SeedRecord"/>).
/// </summary>
internal sealed class Seed
{
    public SeedOrigin Origin { get; set; }
    /// <summary>The name shown: the file's own "name" (renamed in the seed list), else the file's name without its extension.</summary>
    public string Name { get; set; } = "";
    /// <summary>The seed's file.</summary>
    public string Path { get; set; } = "";
    /// <summary>The file's text, as read (a game file keeps a copy of it).</summary>
    public string Text { get; set; } = "";
    /// <summary>Identifies the seed: its randomizer's hash, or a digest of the placements.</summary>
    public string Hash { get; set; } = "";
    /// <summary>When the seed was made (its randomizer's date, else the file's).</summary>
    public DateTime Made { get; set; }
    /// <summary>Made by the mod: its seed code (7 values 0-31), null for the others.</summary>
    public int[] Code { get; set; }
    /// <summary>The settings of a seed of the mod's own generator, null for the others.</summary>
    public Gen.Settings Settings { get; set; }
    /// <summary>The settings it was made with, in its randomizer's words (null: not said) and whose list they are of.</summary>
    public Options.OptionSet Options { get; set; }
    public Options.OptionList OptionList { get; set; }
    /// <summary>The settings in its randomizer's own words, to show them.</summary>
    public Dictionary<string, string> Meta { get; } = new();

    /// <summary>What the seed changes in the game's rules.</summary>
    public GameRules Rules { get; set; } = new();
    /// <summary>Location -> item, as the spoiler names them (the ":1" of a single world left out).</summary>
    public Dictionary<string, string> Items { get; } = new();
    /// <summary>The prizes and medallions ("Turtle Rock Medallion" -> "Quake"...).</summary>
    public Dictionary<string, string> Special { get; } = new();
    public List<string> Equipped { get; } = new();
    /// <summary>The spoiler as the file groups it: (area, location, item), in the file's order.</summary>
    public List<(string Area, string Location, string Item)> Spoiler { get; } = new();
    /// <summary>The hints: the game's message number -> its text.</summary>
    public Dictionary<int, string> Hints { get; } = new();
    /// <summary>All the texts, when the seed comes from a ROM that has its own (<see cref="Roms.RomTexts"/>); an empty one never shows.</summary>
    public Dictionary<int, string> Texts { get; set; } = new();
    /// <summary>The five items its ROM shows on the file select, to tell it from the others; null: none.</summary>
    public List<int> ScreenCode { get; set; }
    /// <summary>What its ROM says at the end, null: the game's credits.</summary>
    public Roms.SeedCredits Credits { get; set; }
    /// <summary>The shops changed (Retro).</summary>
    public List<ShopRecord> Shops { get; } = new();
    /// <summary>Retro's take-any caves.</summary>
    public List<TakeAnyRecord> TakeAnys { get; } = new();
    /// <summary>The prizes' tables (shuffle prizes), null: the game's.</summary>
    public Gen.PrizeTables Prizes { get; set; }
    /// <summary>The enemies' health and damage, null: the game's.</summary>
    public Gen.EnemyTables Enemies { get; set; }
    /// <summary>Pot shuffle: room -> its pots (x, y, what it hides), empty: the game's.</summary>
    public Dictionary<int, List<int[]>> Pots { get; } = new();
    /// <summary>Boss shuffle: place (a dungeon, "Ganons Tower bottom"...) -> boss; empty: the game's.</summary>
    public Dictionary<string, string> Bosses { get; } = new();
    /// <summary>Enemy shuffle: the sprite graphics groups changed (4 subgroups) and the rooms changed; empty: the game's.</summary>
    public Dictionary<int, int[]> EnemyGroups { get; } = new();
    public Dictionary<int, EnemyRoomRecord> EnemyRooms { get; } = new();
    public Dictionary<int, EnemyRoomRecord> EnemyAreas { get; } = new();
    /// <summary>What the enemies' randomizer wrote in the seed's ROM, null: it did not go through it.</summary>
    public EnemyWorld EnemyWorld { get; set; }
    /// <summary>The areas whose sprites its ROM changes, its enemies left alone (as <see cref="EnemyWorld.Areas"/>): the prizes
    /// of the trees and rocks Link dashes into, mostly.</summary>
    public Dictionary<int, byte[]> AreaLists { get; set; } = new();
    /// <summary>The entrance shuffle as the game's tables get it (null: the game's doors).</summary>
    public EntranceRecord Entrances { get; set; }
    /// <summary>Inverted: the dark sanctuary's door (its place in the door table) and its exit row (13 values).</summary>
    public int[] DarkSanctuary { get; set; }
    /// <summary>
    /// A multiworld's world (null for a seed alone): the multiworld's hash, its players, this world's player (0-based),
    /// whose item each location holds when it is another player's (location -> their slot).
    /// </summary>
    public MultiworldRecord Multiworld { get; set; }
    /// <summary>A world of Archipelago: how it is played on a server; null: not one, or made here.</summary>
    public OnlineRecord Online { get; set; }

    /// <summary>A race (its randomizer ciphered it): it is played, and nothing of what it holds is shown, told or written.</summary>
    public bool Sealed { get; set; }

    /// <summary>Why the mod cannot play it, "" when it can.</summary>
    public string Problem { get; set; } = "";
    /// <summary>What plays differently from its randomizer's game (shown, the seed still plays).</summary>
    public List<string> Notes { get; } = new();

    /// <summary>An item of a seed file as the player reads it: "ProgressiveSword" is "Progressive Sword", "KeyD1" is "Key D1".</summary>
    public static string Pretty(string item) =>
        System.Text.RegularExpressions.Regex.Replace(item, "(?<=[a-z])(?=[A-Z0-9])|(?<=[0-9])(?=[A-Z])", " ");

    public string this[string meta] => Meta.TryGetValue(meta, out var v) ? v : "";

    public static Seed Load(string path) => Parse(File.ReadAllText(path), path, File.GetLastWriteTime(path));

    /// <summary>
    /// A seed from its file's text: <paramref name="path"/> is where the file is ("" for the copy a game file keeps,
    /// see <see cref="SeedRecord.File"/>), <paramref name="written"/> its date when the file has none of its own,
    /// <paramref name="begun"/> whether it is that copy: read whatever it holds, the game file has nothing else to go on with.
    /// </summary>
    public static Seed Parse(string text, string path, DateTime written, bool begun = false) => SeedReader.Read(text, path, written, begun);

    /// <summary>A short line of the settings for lists.</summary>
    public string Summary
    {
        get
        {
            var parts = new List<string>();
            void Add(string label) { if (label.Length != 0) parts.Add(label); }
            Add(this["mode"] switch { "open" => "Open", "standard" => "Standard", "inverted" => "Inverted", "retro" => "Retro", var m => m });
            Add(this["goal"] switch { "ganon" => "Defeat Ganon", "fast_ganon" => "Fast Ganon", "dungeons" => "All dungeons",
                                      "pedestal" => "Pedestal", "triforce-hunt" => "Triforce hunt",
                                      "ganonhunt" => "Ganonhunt", "completionist" => "Completionist", var g => g });
            if (this["entry_crystals_tower"] is { Length: > 0 } t)
                Add($"GT {t} / Ganon {this["entry_crystals_ganon"]} crystals");
            Add(this["item_placement"] switch { "advanced" => "Advanced placement", "basic" => "Basic placement", var p => p });
            return string.Join("  •  ", parts);
        }
    }
}
