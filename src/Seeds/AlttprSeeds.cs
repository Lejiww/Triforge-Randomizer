using System.Text.Json;
using Randomizer.Options;
using Randomizer.Roms;

namespace Randomizer;

/// <summary>
/// alttpr.com's seeds: the .json the site gives (its spoiler inside the full seed, with "patch", "hash"...), a ROM it made
/// (<see cref="SeedFiles"/>), or its spoiler alone (the site's "Save Spoiler", a .txt). What the seed changes in the ROM is
/// what is played, read there as its game does; from the spoiler alone, all it says is. Those made here
/// (<see cref="Makers.AlttprMaker"/>) are such files too, with their settings and their code.
/// </summary>
internal sealed class AlttprSeeds : SeedReader
{
    public const string Id = "alttpr";

    protected override bool Knows(JsonElement root) => true;   // (the last one asked)

    protected override void Read(JsonElement root, JsonElement spoiler, RomImage rom, Seed seed, List<string> problems)
    {
        seed.Origin = SeedOrigin.Alttpr;
        if (DateTime.TryParse(Text(root, "generated"), System.Globalization.CultureInfo.InvariantCulture, out var made))
            seed.Made = made;
        // (a mystery seed's spoiler says none of them)
        (seed.OptionList, seed.Options) = (OptionLists.Alttpr, seed["mode"].Length + seed["goal"].Length > 0 ? SettingsOf(seed) : null);

        if (Child(root, "triforge") is { } here && Child(here, "settings") is { } settings && Numbers(here, "code") is { Length: Gen.SeedCode.Length } code)
            (seed.Code, seed.Options) = (code, OptionSet.FromJson(OptionLists.Alttpr, settings));

        if (rom != null)
        {
            SeedRom.ReadItems(rom, seed, problems);
            WorldRom.Read(rom, seed);
            seed.Rules = SeedRom.Rules(rom, seed.Items);
            seed.ScreenCode = rom.Bytes(0x180215, 5)?.Select(b => b & 31).ToList();
            seed.Texts = RomTexts.Read(rom);
            seed.Credits = RomCredits.Read(rom, archipelago: false);
        }
        else
            ReadWorld(spoiler, seed, problems);
        // (as the site's page does with a race: its entrance randomizer, its mystery seeds and those that say so allow the quick swap)
        if (seed["tournament"] == "true" || rom?.Byte(0x180213) == 1)
        {
            (seed.Rules.MenuSpeedKept, seed.Rules.FanfaresKept) = (true, true);
            seed.Rules.QuickSwapForbidden = seed["allow_quickswap"] != "true" && seed["spoilers"] != "mystery" && seed["shuffle"].Length == 0
                && rom?.Flag(0x18004b) != true;   // (chosen as its ROM was made)
        }

        if (seed["worlds"] is not ("" or "1"))
            problems.Add("multiworld");
        if (seed.EnemyWorld == null && seed.Meta.Any(kv => kv.Key.StartsWith("enemizer.") && kv.Key != "enemizer.boss_shuffle" && kv.Value is not ("none" or "default" or "off" or "")))
            seed.Notes.Add("Enemies and pots as in the original game (the spoiler alone does not say where they are" + (seed.Bosses.Count > 0 ? ", but for the bosses)." : ")."));
        if (seed["logic"] is { Length: > 0 } logic && logic != "NoGlitches")
            seed.Notes.Add("Made for players who use the original game's glitches: without them, it may not be possible to finish it.");
    }

    // The world by the spoiler alone: its settings say the rules, what it leaves out cannot be played.
    private static void ReadWorld(JsonElement spoiler, Seed seed, List<string> problems)
    {
        var rules = seed.Rules = GameRules.Of(seed["mode"], seed["goal"], seed["weapons"], seed["item_functionality"], seed["dungeon_items"]);
        rules.TowerCrystals = Crystals(seed["entry_crystals_tower"], null);
        rules.GanonCrystals = Crystals(seed["entry_crystals_ganon"], null);
        if (rules.HasPieces)
            rules.PiecesRequired = int.TryParse(seed["triforce_goal_pieces"], out int n) && n > 0 ? n : rules.Win == Victory.Ganon ? 40 : 20;
        rules.SetLimits(seed["item_pool"] switch
        {
            "hard" => new[] { 3, 2, 0, 4, rules.Swordless ? 2 : 1 },
            "expert" or "crowd_control" => new[] { 2, 1, 0, 4, rules.Swordless ? 2 : 1 },
            _ => new[] { 4, 3, 2, 4, 2 },
        });
        // (its entrance randomizer's Ganon wants Agahnim beaten in his tower too)
        if (seed["shuffle"] is { Length: > 0 } && rules.Ganon == GanonNeeds.Crystals && !rules.PyramidOpen && seed["goal"] == "ganon")
            rules.Ganon = GanonNeeds.CrystalsAndAgahnim;
        const string Whole = " from the spoiler alone (use the seed's .json)";
        if (rules.Start == StoryStart.Inverted)
            seed.DarkSanctuary = WorldRom.OwnSanctuary;
        if (seed["mode"] == "retro" || seed["item_functionality"] == "retro")
            problems.Add("retro's shops" + Whole);
        if (seed["shuffle"] is not ("none" or "vanilla" or "") || seed["entrances"] is not ("none" or ""))
            problems.Add("the entrances" + Whole);
        if (seed["entry_crystals_tower"] == "random" || seed["entry_crystals_ganon"] == "random")
            problems.Add("a random number of crystals" + Whole);
        if (seed["enemizer.boss_shuffle"] is not ("none" or "") && Child(spoiler, "Bosses") is { } bosses)
            foreach (var b in bosses.EnumerateObject())
                if (BossPlace(b.Name) is var place && b.Value.ValueKind == JsonValueKind.String && Gen.BossShuffle.Knows(place, b.Value.GetString()))
                    seed.Bosses[place] = b.Value.GetString();
    }

    // The settings the spoiler tells, by the site's names of them; what it does not tell stays at its default.
    private static OptionSet SettingsOf(Seed seed)
    {
        var settings = OptionLists.Alttpr.Default.Copy();
        void Set(string key, string said)
        {
            if (said.Length != 0 && settings.Option(key).Read(said) is { } value)
                settings[key] = value;
        }
        foreach (var key in new[] { "item_placement", "dungeon_items", "accessibility", "goal", "hints", "weapons", "item_pool", "item_functionality", "spoilers", "tournament", "allow_quickswap", "pseudoboots" })
            Set(key, seed[key]);
        foreach (var key in new[] { "boss_shuffle", "enemy_shuffle", "enemy_damage", "enemy_health", "pot_shuffle" })
            Set(key, seed["enemizer." + key]);
        Set("tower_open", seed["entry_crystals_tower"]);
        Set("ganon_open", seed["entry_crystals_ganon"]);
        Set("world_state", seed["mode"]);
        Set("entrance_shuffle", seed["shuffle"].Length != 0 ? seed["shuffle"] : seed["entrances"]);
        Set("glitches_required", seed["logic"] switch
        {
            "OverworldGlitches" => "overworld_glitches", "HybridMajorGlitches" => "hybrid_major_glitches", "MajorGlitches" => "major_glitches",
            "NoLogic" => "no_logic", _ => "none",
        });
        return settings;
    }

    // Its spoiler's names of the bosses' places (the others as ours).
    private static readonly Dictionary<string, string> kBossPlaces = new()
    {
        ["Tower Of Hera"] = "Tower of Hera", ["Palace Of Darkness"] = "Palace of Darkness",
        ["Ganons Tower Basement"] = "Ganons Tower bottom", ["Ganons Tower Middle"] = "Ganons Tower middle", ["Ganons Tower Top"] = "Ganons Tower top",
    };

    public static string BossPlace(string said) => kBossPlaces.GetValueOrDefault(said, said);
}
