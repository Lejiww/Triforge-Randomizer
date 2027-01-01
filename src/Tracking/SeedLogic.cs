using Randomizer.Options;

namespace Randomizer.Tracking;

/// <summary>
/// What everyone knows of a seed before the first step: how its world was mixed and what its places ask, never where
/// anything is.
/// </summary>
internal sealed record SeedLogic
{
    /// <summary>The glitches its places may ask ("no_glitches", "overworld_glitches"...).</summary>
    public string Glitches { get; init; } = "no_glitches";
    /// <summary>What lights a dark room: "lamp", "torches" (or the fire rod, where there are some), "none".</summary>
    public string DarkRooms { get; init; } = "lamp";
    /// <summary>How the doors were mixed: "vanilla", "dungeons_simple", "crossed"...</summary>
    public string Doors { get; init; } = "vanilla";
    public bool MixedBosses { get; init; }
    public bool MixedFoes { get; init; }
    public bool MixedPots { get; init; }
    public bool MixedShops { get; init; }
    /// <summary>What lets Link carry more bombs and arrows is found, not bought from the fairy.</summary>
    public bool MixedUpgrades { get; init; }
    /// <summary>How strong the enemies are: "easy", "default", "hard", "expert".</summary>
    public string FoesHealth { get; init; } = "default";
    /// <summary>How many hearts its rules count: those of "easy", "normal", "hard", "expert".</summary>
    public string Pool { get; init; } = "normal";
    /// <summary>The keys of the pots and of the enemies are items of the seed.</summary>
    public bool KeyDrops { get; init; }

    /// <summary>The pots that are places of the seed (<see cref="Alttpr.Doors.Pots.Of"/>).</summary>
    public string Pots { get; init; } = Alttpr.Doors.Pots.Off;

    /// <summary>A seed of alttpr.com: its settings. Two of them when it does not tell all: what
    /// asks the most, what asks the least.</summary>
    public List<OptionSet> Site { get; init; }

    /// <summary>Only the dungeons' doors were mixed.</summary>
    public bool OnlyDungeons => Doors.StartsWith("dungeons");
    /// <summary>A way out does not lead back to the door that was taken.</summary>
    public bool OneWay => Doors.Contains("insanity");

    /// <param name="seed">The file it was played from, null when it is gone.</param>
    public static SeedLogic Of(SeedRecord record, Seed seed)
    {
        bool first = record.Origin == SeedOrigin.Triforge;   // (its rules: the same whatever the enemies)
        string Option(string key, string without)
        {
            if (seed?.Options is not { } options || options.Option(key) is not { } option)
                return without;
            // (what was left to chance, or changed by a trigger: as the spoiler says it was drawn)
            if (record.Origin == SeedOrigin.Archipelago && ArchipelagoSeeds.Drawn(seed, option) is { } drawn)
                return drawn;
            return !options.IsDrawn(key) && options[key] is { Length: > 0 } said ? said : without;
        }
        return new()
        {
            Glitches = Option("glitches_required", null) is { } asked ? GlitchesOf(asked) : GlitchesOf(seed?["logic"] ?? ""),
            DarkRooms = Option("dark_room_logic", first && seed?["item_placement"] == "advanced" ? "torches" : "lamp"),
            // (one that does not tell: a way in may not be the way out)
            Doors = record.Entrances == null ? "vanilla" : (seed?["shuffle"] is { Length: > 0 } way ? way : first && seed?.Settings is { } made ? Entrances[made["entrances"]] : Option("entrance_shuffle", "insanity")) switch
            {
                "none" or "vanilla" => "insanity", "dungeonssimple" => "dungeons_simple", "dungeonsfull" => "dungeons_full", "dungeonscrossed" => "dungeons_crossed", var said => said,
            },
            MixedBosses = record.Bosses.Count > 0,
            MixedFoes = !first && (record.EnemyWorld != null && Option("enemy_shuffle", "true") is not ("false" or "none") || record.EnemyRooms.Count > 0),
            MixedPots = record.Pots.Count > 0 || Option("pot_shuffle", "false") is "true" or "on",
            MixedShops = record.Shops.Count > 0,
            MixedUpgrades = Option("shuffle_capacity_upgrades", "off") != "off" || record.Shops.Exists(s => s.Upgrades && s.Counted),
            FoesHealth = Option("enemy_health", "default"),
            Pool = record.Origin == SeedOrigin.Archipelago && Option("item_pool", "normal") is ("easy" or "hard" or "expert") and var pool ? pool : "normal",
            Site = record.Origin == SeedOrigin.Alttpr ? SiteOf(record, seed) : null,
            Pots = PotsOf(record),
            KeyDrops = record.Items.ContainsKey("Eastern Palace - Dark Square Pot Key"),
        };
    }

    // (the values of Triforge's setting "entrances", in the order of Gen.Settings)
    private static readonly string[] Entrances = ["none", "simple", "restricted", "full", "crossed", "insanity"];

    /// <summary>The pots that are places of a seed (Archipelago's have the keys of theirs under a rule of its own).</summary>
    public static string PotsOf(SeedRecord record) => record.Origin == SeedOrigin.Alttpr ? Alttpr.Doors.Pots.SettingOf(record.Items.Keys) : Alttpr.Doors.Pots.Off;

    private static List<OptionSet> SiteOf(SeedRecord record, Seed seed)
    {
        if (seed?.Options is { } said)
        {
            // (a file in the site's own words has none for them)
            if (PotsOf(record) is var pots && said["pots"] != pots)
                (said = said.Copy())["pots"] = pots;
            // (customized, its file not telling how: its glitches one by one, what lights the dark...)
            if (seed["difficulty"] != "custom" || said["customizer"].Length > 0)
                return [said];
            var careful = said.Copy();
            (careful["item_placement"], careful["enemy_health"], careful["glitches_required"]) = ("basic", "hard", "none");
            return [careful, said];
        }
        // (a race: what its rules show, and a start with the boots is one with glitches)
        var rules = record.Rules;
        var strict = OptionLists.Alttpr.Default.Copy();
        strict["world_state"] = rules.UniversalKeys ? "retro" : rules.Start switch { StoryStart.Rain => "standard", StoryStart.Inverted => "inverted", _ => "open" };
        strict["weapons"] = rules.Swordless ? "swordless" : "randomized";
        strict["item_pool"] = rules.Swords.Count switch { <= 2 => "expert", 3 => "hard", _ => "normal" };
        strict["item_functionality"] = rules.Strength switch { ItemStrength.Hard => "hard", ItemStrength.Expert => "expert", _ => "normal" };
        strict["dungeon_items"] = rules.InTheMenu.HasFlag(DungeonItemKinds.BigKeys) ? "full" : rules.InTheMenu.HasFlag(DungeonItemKinds.SmallKeys) ? "mcs"
            : rules.InTheMenu.HasFlag(DungeonItemKinds.Compasses) ? "mc" : "standard";
        if (record.Entrances != null)
            strict["entrance_shuffle"] = "insanity";
        var free = strict.Copy();
        (strict["item_placement"], strict["enemy_health"]) = ("basic", "hard");
        free["item_placement"] = "advanced";
        strict["pots"] = free["pots"] = PotsOf(record);
        if (rules.FirstSave?.GetValueOrDefault(0x355) > 0 && free["pots"] == Alttpr.Doors.Pots.Off)
            free["glitches_required"] = "major_glitches";
        return [strict, free];
    }

    private static string GlitchesOf(string word) => word.ToLowerInvariant().Replace("_", "") switch
    {
        "overworldglitches" => "overworld_glitches",
        "hybridmajorglitches" or "majorglitches" => "hybrid_major_glitches",
        "minorglitches" => "minor_glitches",
        "nologic" => "no_logic",
        _ => "no_glitches",
    };
}
