// From Archipelago (Options.py, worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Text.Json;
using Randomizer.Options;

namespace Randomizer.Archipelago;

/// <summary>A way the player linked: a door, where it leads or what comes out of it, one of them ("entrance", "exit") or "both".</summary>
internal sealed record PlannedWay(string Entrance, string Exit, string Direction);

/// <summary>A text the player wrote, and where.</summary>
internal sealed record PlannedText(string At, string[] Lines);

/// <summary>Items the player places: how many of each (none: all there are), where, in whose worlds, how many in all.</summary>
internal sealed record PlannedItems(IReadOnlyList<(string Name, int? Count)> Items, bool Counted, string[] Locations, PlannedWorld World, bool FromPool, bool? Force,
    int? Least, int? Most);

/// <summary>The worlds a planned item may go to: one's own, any other, any at all, or those named.</summary>
internal sealed record PlannedWorld(bool? Other, bool Any, int? Player, string[] Names);

/// <summary>Items shared with other players.</summary>
internal sealed record ItemLink(string Name, string[] Pool, string[] Exclude, string Replacement, string[] Local, string[] NonLocal, bool? Replaced, bool SkipIfSolo);

/// <summary>One player's settings once everything in them is drawn, in this randomizer's own words. The generator changes a few as it goes.</summary>
internal sealed class Wishes
{
    private readonly OptionSet _all;

    public Wishes(OptionSet drawn)
    {
        _all = drawn;
        foreach (var field in s_texts)
            field.Set(this, drawn[field.Key]);
        CrystalsNeededForGt = Number("crystals_needed_for_gt");
        CrystalsNeededForGanon = Number("crystals_needed_for_ganon");
        TriforcePiecesRequired = Number("triforce_pieces_required");
        TriforcePiecesAvailable = Number("triforce_pieces_available");
        TriforcePiecesExtra = Number("triforce_pieces_extra");
        TriforcePiecesPercentage = Number("triforce_pieces_percentage");
        GlitchBoots = On("glitch_boots");
        RetroBow = On("retro_bow");
        RetroCaves = On("retro_caves");
        BeemizerTotalChance = Number("beemizer_total_chance");
        BeemizerTrapChance = Number("beemizer_trap_chance");
        EntranceShuffleSeed = drawn["entrance_shuffle_seed"];
        KeyDropShuffle = On("key_drop_shuffle");
        RestrictDungeonItemOnBoss = On("restrict_dungeon_item_on_boss");
        Swordless = On("swordless");
        BomblessStart = On("bombless_start");
        EnemyShuffle = On("enemy_shuffle");
        KillableThieves = On("killable_thieves");
        BushShuffle = On("bush_shuffle");
        PotShuffle = On("pot_shuffle");
        TileShuffle = On("tile_shuffle");
        ShopItemSlots = Number("shop_item_slots");
        ShuffleShopInventories = On("shuffle_shop_inventories");
        IncludeWitchHut = On("include_witch_hut");
        RandomizeShopPrices = On("randomize_shop_prices");
        RandomizeCostTypes = On("randomize_cost_types");
        ShopPriceModifier = Number("shop_price_modifier");
        CountdownStartTime = Number("countdown_start_time");
        RedClockTime = Number("red_clock_time");
        BlueClockTime = Number("blue_clock_time");
        GreenClockTime = Number("green_clock_time");
        ProgressionBalancing = Number("progression_balancing");
        DeathLink = On("death_link");
        AllowCollect = On("allow_collect");
        StartInventory = Counts("start_inventory");
        StartInventoryFromPool = Counts("start_inventory_from_pool");
        LocalItems = Things("local_items");
        NonLocalItems = Things("non_local_items");
        StartHints = Things("start_hints");
        ExcludeLocations = Names("exclude_locations").ToHashSet();
        PriorityLocations = Names("priority_locations").ToHashSet();
        StartLocationHints = Names("start_location_hints").ToHashSet();
        ItemLinks = List("item_links", l => new ItemLink(Text(l, "name"), Texts(l, "item_pool"), Texts(l, "exclude"), Text(l, "replacement_item"), Texts(l, "local_items"),
            Texts(l, "non_local_items"), Truth(l, "link_replacement"), Truth(l, "skip_if_solo") == true));
        PlandoConnections = List("plando_connections", c => new PlannedWay(Text(c, "entrance"), Text(c, "exit"), Text(c, "direction") ?? "both"));
        PlandoTexts = List("plando_texts", t => new PlannedText(Text(t, "at"), Texts(t, "text")));
        PlandoItems = List("plando_items", Planned);
    }

    // the choices, each by its key
    private static readonly (string Key, Action<Wishes, string> Set)[] s_texts =
    [
        ("goal", (w, v) => w.Goal = v), ("mode", (w, v) => w.Mode = v), ("open_pyramid", (w, v) => w.OpenPyramid = v),
        ("triforce_pieces_mode", (w, v) => w.TriforcePiecesMode = v), ("glitches_required", (w, v) => w.GlitchesRequired = v),
        ("dark_room_logic", (w, v) => w.DarkRoomLogic = v), ("hints", (w, v) => w.Hints = v), ("scams", (w, v) => w.Scams = v),
        ("entrance_shuffle", (w, v) => w.EntranceShuffle = v), ("small_key_shuffle", (w, v) => w.SmallKeyShuffle = v),
        ("big_key_shuffle", (w, v) => w.BigKeyShuffle = v), ("map_shuffle", (w, v) => w.MapShuffle = v), ("compass_shuffle", (w, v) => w.CompassShuffle = v),
        ("dungeon_counters", (w, v) => w.DungeonCounters = v), ("boss_shuffle", (w, v) => w.BossShuffle = v),
        ("misery_mire_medallion", (w, v) => w.MiseryMireMedallion = v), ("turtle_rock_medallion", (w, v) => w.TurtleRockMedallion = v),
        ("item_pool", (w, v) => w.ItemPool = v), ("item_functionality", (w, v) => w.ItemFunctionality = v), ("progressive", (w, v) => w.Progressive = v),
        ("shuffle_prizes", (w, v) => w.ShufflePrizes = v), ("enemy_health", (w, v) => w.EnemyHealth = v), ("enemy_damage", (w, v) => w.EnemyDamage = v),
        ("randomize_shop_inventories", (w, v) => w.RandomizeShopInventories = v), ("shuffle_capacity_upgrades", (w, v) => w.ShuffleCapacityUpgrades = v),
        ("timer", (w, v) => w.Timer = v), ("accessibility", (w, v) => w.Accessibility = v),
    ];

    /// <summary>The settings these were read from.</summary>
    public OptionSet All => _all;

    public string Goal { get; private set; }
    public string Mode { get; private set; }
    public string OpenPyramid { get; private set; }
    public string TriforcePiecesMode { get; private set; }
    public string GlitchesRequired { get; private set; }
    public string DarkRoomLogic { get; private set; }
    public string Hints { get; private set; }
    public string Scams { get; private set; }
    public string EntranceShuffle { get; set; }
    public string SmallKeyShuffle { get; private set; }
    public string BigKeyShuffle { get; private set; }
    public string MapShuffle { get; private set; }
    public string CompassShuffle { get; private set; }
    public string DungeonCounters { get; private set; }
    public string BossShuffle { get; private set; }
    public string MiseryMireMedallion { get; private set; }
    public string TurtleRockMedallion { get; private set; }
    public string ItemPool { get; private set; }
    public string ItemFunctionality { get; private set; }
    public string Progressive { get; private set; }
    public string ShufflePrizes { get; private set; }
    public string EnemyHealth { get; private set; }
    public string EnemyDamage { get; private set; }
    public string RandomizeShopInventories { get; private set; }
    public string ShuffleCapacityUpgrades { get; private set; }
    public string Timer { get; private set; }
    public string Accessibility { get; set; }
    public string EntranceShuffleSeed { get; }
    public int CrystalsNeededForGt { get; }
    public int CrystalsNeededForGanon { get; }
    public int TriforcePiecesRequired { get; }
    public int TriforcePiecesAvailable { get; }
    public int TriforcePiecesExtra { get; }
    public int TriforcePiecesPercentage { get; }
    public bool GlitchBoots { get; }
    public bool RetroBow { get; }
    public bool RetroCaves { get; }
    public int BeemizerTotalChance { get; }
    public int BeemizerTrapChance { get; }
    public bool KeyDropShuffle { get; }
    public bool RestrictDungeonItemOnBoss { get; }
    public bool Swordless { get; }
    public bool BomblessStart { get; }
    public bool EnemyShuffle { get; }
    public bool KillableThieves { get; }
    public bool BushShuffle { get; }
    public bool PotShuffle { get; }
    public bool TileShuffle { get; }
    public int ShopItemSlots { get; }
    public bool ShuffleShopInventories { get; }
    public bool IncludeWitchHut { get; }
    public bool RandomizeShopPrices { get; }
    public bool RandomizeCostTypes { get; }
    public int ShopPriceModifier { get; }
    public int CountdownStartTime { get; }
    public int RedClockTime { get; }
    public int BlueClockTime { get; }
    public int GreenClockTime { get; }
    public int ProgressionBalancing { get; set; }
    public bool DeathLink { get; }
    public bool AllowCollect { get; }
    public IReadOnlyList<(Thing Thing, int Count)> StartInventory { get; }
    public IReadOnlyList<(Thing Thing, int Count)> StartInventoryFromPool { get; }
    public HashSet<Thing> LocalItems { get; }
    public HashSet<Thing> NonLocalItems { get; }
    public HashSet<Thing> StartHints { get; }
    public HashSet<string> ExcludeLocations { get; }
    public HashSet<string> PriorityLocations { get; }
    public HashSet<string> StartLocationHints { get; }
    public IReadOnlyList<ItemLink> ItemLinks { get; }
    public IReadOnlyList<PlannedWay> PlandoConnections { get; }
    public IReadOnlyList<PlannedText> PlandoTexts { get; }
    public IReadOnlyList<PlannedItems> PlandoItems { get; }

    /// <summary>The number Archipelago writes for a choice: its place among the choices.</summary>
    public static int Rank(string value, params ReadOnlySpan<string> choices) => choices.IndexOf(value);

    private int Number(string key) => _all.Number(key);
    private bool On(string key) => _all.On(key);

    // the lists, kept as they are written in a file
    private JsonElement Read(string key) => JsonDocument.Parse(string.IsNullOrWhiteSpace(_all[key]) ? "[]" : _all[key]).RootElement;

    private List<T> List<T>(string key, Func<JsonElement, T> read) => Read(key) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray().Select(read).ToList() : [];

    private string[] Names(string key) => Read(key) is { ValueKind: JsonValueKind.Array } list ? list.EnumerateArray().Select(n => n.GetString()).ToArray() : [];

    private HashSet<Thing> Things(string key) =>
        Names(key).SelectMany(n => Items.Groups.TryGetValue(n, out var group) ? group : [Items.Plan(n).Kind]).ToHashSet();

    private List<(Thing, int)> Counts(string key) => Read(key) is { ValueKind: JsonValueKind.Object } counts
        ? counts.EnumerateObject().Select(c => (Items.Plan(c.Name).Kind, c.Value.GetInt32())).Where(c => c.Item2 > 0).ToList() : [];

    private static string Text(JsonElement o, string key) => o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool? Truth(JsonElement o, string key) =>
        o.TryGetProperty(key, out var v) ? v.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => null } : null;

    private static string[] Texts(JsonElement o, string key) => !o.TryGetProperty(key, out var v) ? []
        : v.ValueKind == JsonValueKind.Array ? v.EnumerateArray().Select(t => t.GetString()).ToArray() : v.ValueKind == JsonValueKind.String ? [v.GetString()] : [];

    private static PlannedItems Planned(JsonElement p)
    {
        var items = p.GetProperty("items");
        bool counted = items.ValueKind == JsonValueKind.Object;
        List<(string, int?)> which = counted
            ? items.EnumerateObject().Select(i => (i.Name, i.Value.ValueKind == JsonValueKind.Number ? i.Value.GetInt32() : (int?)null)).ToList()
            : items.EnumerateArray().Select(i => (i.GetString(), (int?)1)).ToList();
        var world = !p.TryGetProperty("world", out var w) ? new PlannedWorld(false, false, null, null) : w.ValueKind switch
        {
            JsonValueKind.True => new(true, false, null, null),
            JsonValueKind.Null => new(null, true, null, null),
            JsonValueKind.Number => new(null, false, w.GetInt32(), null),
            JsonValueKind.String => new(null, false, null, [w.GetString()]),
            JsonValueKind.Array => new(null, false, null, w.EnumerateArray().Select(n => n.GetString()).ToArray()),
            _ => new(false, false, null, null),
        };
        int? least = null, most = null;
        if (p.TryGetProperty("count", out var count))
        {
            if (count.ValueKind == JsonValueKind.Number)
                least = most = count.GetInt32() is not 0 and var n ? n : null;   // (0: as many as there are; limits of 0: none)
            else if (count.ValueKind == JsonValueKind.Object)
                (least, most) = (count.TryGetProperty("min", out var min) ? min.GetInt32() : null, count.TryGetProperty("max", out var max) ? max.GetInt32() : null);
        }
        return new(which, counted, Texts(p, "locations"), world, Truth(p, "from_pool") != false,
            p.TryGetProperty("force", out var force) && force.ValueKind is JsonValueKind.True or JsonValueKind.False ? force.GetBoolean() : null, least, most);
    }
}
