using System.Text.Json;
using System.Text.Json.Serialization;

namespace Randomizer;

/// <summary>A seed's prizes' tables (shuffle prizes): the game's sprite types.</summary>
public sealed class PrizeRecord
{
    /// <summary>What the Customizer of alttpr.com has besides the game's prizes: a swarm of bees, a good bee.</summary>
    public const int Bees = 0x79, GoodBee = 0xb2;

    public List<int> Packs { get; set; } = new();
    public List<int> TreePulls { get; set; } = new();
    public int Crab { get; set; }
    public int CrabLast { get; set; }
    public int Stun { get; set; }
    public int Fish { get; set; }
}

/// <summary>A room enemy shuffle changed: its sprite graphics group, its sprites changed [place in its list, type
/// (overlords 0x100 on)].</summary>
public sealed class EnemyRoomRecord
{
    public int Group { get; set; }
    public List<int[]> Sprites { get; set; } = new();
}

/// <summary>What a game file keeps of its seed (the file plays it even if the .json is gone).</summary>
public sealed class SeedRecord
{
    public string Name { get; set; } = "";
    public string Hash { get; set; } = "";
    /// <summary>The randomizer it comes from (the files started before 2.0 do not say it: Triforge).</summary>
    public SeedOrigin Origin { get; set; }
    /// <summary>What the seed changes in the game's rules (null in the files started before 2.0: <see cref="Upgrade"/>).</summary>
    public GameRules Rules { get; set; }
    public Dictionary<string, string> Items { get; set; } = new();
    public List<string> Equipped { get; set; } = new();
    /// <summary>The code of a seed made here (7 values 0-31), empty for the others; for the mod's own generator, its settings' code too.</summary>
    public List<int> Code { get; set; } = new();
    public List<int> SettingsCode { get; set; } = new();
    /// <summary>The seed's hints: the game's message number -> its text.</summary>
    public Dictionary<int, string> Hints { get; set; } = new();
    /// <summary>All the texts, the seed coming from a ROM (an empty one never shows); empty: the game's.</summary>
    public Dictionary<int, string> Texts { get; set; } = new();
    /// <summary>The five items its ROM shows on the file select; null: none.</summary>
    public List<int> ScreenCode { get; set; }
    /// <summary>What its ROM says at the end, null: the game's credits.</summary>
    public Roms.SeedCredits Credits { get; set; }
    /// <summary>A multiworld's world: the multiworld, its players, this world's slot, the locations holding the others' items.</summary>
    public MultiworldRecord Multiworld { get; set; }
    /// <summary>A world of Archipelago: how it is played on a server; null: not one, or made here.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OnlineRecord Online { get; set; }
    /// <summary>The shops the seed changed (Retro).</summary>
    public List<ShopRecord> Shops { get; set; } = new();
    /// <summary>Retro's take-any caves.</summary>
    public List<TakeAnyRecord> TakeAnys { get; set; } = new();
    /// <summary>The prizes' tables (shuffle prizes), null: the game's.</summary>
    public PrizeRecord Prizes { get; set; }
    /// <summary>The enemies' health and damage groups (-1: the game's) and the groups' damage by mail (Enemizer).</summary>
    public List<int> EnemyHealth { get; set; }
    public List<int> EnemyDamageGroup { get; set; }
    public List<int> EnemyGroupDamage { get; set; }
    /// <summary>Pot shuffle: room -> its pots, [x, y, what it hides] (the secrets table's order).</summary>
    public Dictionary<int, List<int[]>> Pots { get; set; } = new();
    /// <summary>Boss shuffle: place -> boss (BossRooms).</summary>
    public Dictionary<string, string> Bosses { get; set; } = new();
    /// <summary>Enemy shuffle: the sprite graphics groups changed and the rooms changed (EnemyRooms).</summary>
    public Dictionary<int, int[]> EnemyGroups { get; set; } = new();
    public Dictionary<int, EnemyRoomRecord> EnemyRooms { get; set; } = new();
    public Dictionary<int, EnemyRoomRecord> EnemyAreas { get; set; } = new();
    /// <summary>All of what the enemies' randomizer wrote in its ROM (<see cref="EnemyRooms"/> and <see cref="Pots"/> are then empty).</summary>
    public EnemyWorld EnemyWorld { get; set; }
    /// <summary>The areas whose sprites its ROM changes, its enemies left alone (as <see cref="EnemyWorld.Areas"/>); null: none.</summary>
    public Dictionary<int, byte[]> AreaLists { get; set; }
    public EntranceRecord Entrances { get; set; }
    public int[] DarkSanctuary { get; set; }
    /// <summary>The whole seed file as it was when the game started (settings, spoiler...): the game file needs nothing
    /// of the Seeds folder, the seed may be deleted there. Empty in the game files of the versions that did not keep it (they have the items above).</summary>
    public string File { get; set; } = "";
    /// <summary>When the seed was made (kept with the copy).</summary>
    public DateTime Made { get; set; }

    /// <summary>A race: only its file is kept, ciphered as it came; what it holds is read again each time the game file is played.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Sealed { get; set; }

    /// <summary>What an older version kept and this one names otherwise.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Old { get; set; }

    /// <summary>A record read from a game file, as this version keeps it (the files started before 2.0: their rules made of
    /// the settings they kept). The game file itself is not written.</summary>
    internal SeedRecord Upgrade()
    {
        if (Sealed)
            return Whole(Seed.Parse(File, "", Made, begun: true), File, Name);
        Rules ??= GameRules.OfOldRecord(Old ?? new());
        Old = null;
        // (a game file may say no to L and R where its seed says yes: the seed is asked again)
        if (Rules.QuickSwapForbidden && File is { Length: > 0 })
            Rules.QuickSwapForbidden = Seed.Parse(File, "", Made, begun: true).Rules.QuickSwapForbidden;
        return this;
    }

    /// <summary>What a game file writes of the seed it is started with.</summary>
    internal static SeedRecord Of(Seed s)
    {
        string file = s.Path.Length != 0 && System.IO.File.Exists(s.Path) ? System.IO.File.ReadAllText(s.Path) : s.Text;
        return s.Sealed ? new() { Sealed = true, File = file, Name = s.Name, Hash = s.Hash, Made = s.Made, ScreenCode = s.ScreenCode } : Whole(s, file, s.Name);
    }

    internal static SeedRecord Whole(Seed s, string file, string name) => new()
    {
        File = file, Sealed = s.Sealed,
        Name = name, Hash = s.Hash, Made = s.Made, Rules = s.Rules, Multiworld = s.Multiworld, Online = s.Online,
        Code = s.Code?.ToList() ?? new(), SettingsCode = s.Settings?.Code.ToList() ?? new(),
        Items = s.Items.Concat(s.Special).GroupBy(kv => kv.Key).ToDictionary(g => g.Key, g => g.First().Value), Equipped = s.Equipped.ToList(),
        Origin = s.Origin, Hints = new(s.Hints), Texts = s.Texts, Credits = s.Credits, ScreenCode = s.ScreenCode, Shops = s.Shops, TakeAnys = s.TakeAnys,
        Prizes = s.Prizes is { } pz ? new PrizeRecord
        {
            Packs = pz.Packs.Select(b => (int)b).ToList(), TreePulls = pz.TreePulls.Select(b => (int)b).ToList(),
            Crab = pz.CrabFirst, CrabLast = pz.CrabLast, Stun = pz.Stun, Fish = pz.Fish,
        } : null,
        EnemyHealth = s.Enemies?.Health.ToList(), EnemyDamageGroup = s.Enemies?.DamageGroup.ToList(), EnemyGroupDamage = s.Enemies?.GroupDamage?.ToList(),
        Pots = s.Pots, Bosses = s.Bosses, EnemyGroups = s.EnemyGroups, EnemyRooms = s.EnemyRooms, EnemyAreas = s.EnemyAreas, EnemyWorld = s.EnemyWorld, AreaLists = s.AreaLists.Count > 0 ? s.AreaLists : null,
        Entrances = s.Entrances, DarkSanctuary = s.DarkSanctuary,
    };
}

/// <summary>A shop of the seed changed (Retro): its room, the area of its door in the game (-1: any), the door leading to it
/// (its place in the game's door table, -1: not known) and three places.</summary>
public sealed class ShopRecord
{
    public string Region { get; set; } = "";
    public int Room { get; set; }
    public int Area { get; set; } = -1;
    public int Door { get; set; } = -1;
    /// <summary>Its first place among all the shops' (what is sold is counted by place), -1: a seed that does not count.</summary>
    public int First { get; set; } = -1;
    /// <summary>The first thing bought at each place is one of the seed's locations.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Counted { get; set; }
    /// <summary>Its keeper is the Dark World's.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool DarkKeeper { get; set; }
    /// <summary>The fairy who gives more bombs and arrows, not a shopkeeper.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Upgrades { get; set; }
    public List<ShopSlotRecord> Slots { get; set; } = new();
}

/// <summary>What a shop asks for a ware (Archipelago's: any of them, the others rupees alone).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ShopCost>))]
public enum ShopCost { Rupees, Hearts, Magic, Bombs, Arrows, HeartContainer, BombUpgrade, ArrowUpgrade, Keys, Potion, Item }

/// <summary>A shop's place: the item (Archipelago's name), its price, how many times it is sold (0: always), what is there
/// after.</summary>
public sealed class ShopSlotRecord
{
    public string Item { get; set; } = "";
    public int Price { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ShopCost Cost { get; set; }
    public int Max { get; set; }
    public string Replacement { get; set; }
    public int ReplacementPrice { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ShopCost ReplacementCost { get; set; }
    /// <summary>The player it is for (Archipelago), 0: this one.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Player { get; set; }
}

/// <summary>A take-any cave of the seed (Retro): its name (the seed's location), the cave whose door leads to it, that
/// door (its place in the game's door table + 1), the entrance and room it is made like, its wares.</summary>
public sealed class TakeAnyRecord
{
    public string Name { get; set; } = "";
    public string Cave { get; set; } = "";
    public int Door { get; set; }
    public int Target { get; set; }
    public int Room { get; set; }
    /// <summary>What is chosen there is one of the seed's items.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Counted { get; set; }
    public List<string> Items { get; set; } = new();
}

/// <summary>
/// The entrance shuffle of a seed as the game's tables get it (the generator's triforge.entrance_shuffle): doors
/// [slot in the overworld's door table, entrance id], holes [entrance id, hole table addresses...], exits [exit table
/// row, the door's 13 values: room (not written), area, vram, scroll y x, Link y x, camera y x, unknown 1 2, door 1
/// 2], and what the links ask of the game.
/// </summary>
public sealed class EntranceRecord
{
    public List<int[]> Doors { get; set; } = new();
    public List<int[]> Holes { get; set; } = new();
    public List<int[]> Exits { get; set; } = new();
    public bool SwampPatch { get; set; }
    public bool PowderPatch { get; set; }
    public bool GanonAtPyramid { get; set; } = true;
    public bool SmithTravelsFreely { get; set; }
    public bool CastleDoorsBlocked { get; set; }

    public static EntranceRecord Read(JsonElement e)
    {
        List<int[]> Rows(string key) => e.TryGetProperty(key, out var a) && a.ValueKind == JsonValueKind.Array
            ? a.EnumerateArray().Where(r => r.ValueKind == JsonValueKind.Array)
                .Select(r => r.EnumerateArray().Where(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out _)).Select(v => v.GetInt32()).ToArray()).ToList()
            : new();
        bool Flag(string key, bool def) => e.TryGetProperty(key, out var v) ? v.ValueKind == JsonValueKind.True : def;
        return new EntranceRecord
        {
            Doors = Rows("doors").Where(r => r.Length == 2).ToList(),
            Holes = Rows("holes").Where(r => r.Length >= 2).ToList(),
            Exits = Rows("exits").Where(r => r.Length == 14).ToList(),
            SwampPatch = Flag("swamp_patch", false),
            PowderPatch = Flag("powder_patch", false),
            GanonAtPyramid = Flag("ganon_at_pyramid", true),
            SmithTravelsFreely = Flag("smith_travels_freely", false),
            CastleDoorsBlocked = Flag("block_castle_doors_in_rain", false),
        };
    }
}

/// <summary>A multiworld's world, as its seed file says (<see cref="Seed.Multiworld"/>).</summary>
public sealed class MultiworldRecord
{
    public string Hash { get; init; } = "";
    public int Players { get; init; }
    public int Slot { get; init; }
    public Dictionary<string, int> Owners { get; set; } = new();
    /// <summary>The players' names (Archipelago), empty when the file does not say them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string> Names { get; set; }
    /// <summary>Made here, to be played on Triforge's server: a death of one is a death of all those who chose so.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Deaths { get; set; }
    /// <summary>The same: what the others need no more, their game beaten, is taken from this world.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Collects { get; set; }
}

/// <summary>What a seed made by Archipelago says of the server it can be played on (a world alone too).</summary>
public sealed class OnlineRecord
{
    /// <summary>The server, when the file says it (the site's do).</summary>
    public string Server { get; init; } = "";
    /// <summary>The player it was made for, "" when the file does not say who.</summary>
    public string Player { get; init; } = "";
    /// <summary>The game as the network names it, null: Archipelago's own "A Link to the Past".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Game { get; init; }
    /// <summary>The name of its ROM as the network says it: the server that holds this game knows it.</summary>
    public string Seal { get; init; } = "";
    /// <summary>A death of one is a death of all, unless the player chooses otherwise.</summary>
    public bool Deaths { get; init; }
    /// <summary>What the others take of theirs in this world is then taken there.</summary>
    public bool Collects { get; init; }
}
