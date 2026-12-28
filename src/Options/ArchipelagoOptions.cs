namespace Randomizer.Options;

/// <summary>
/// The settings of Archipelago's A Link to the Past (worlds/alttp/Options.py, and Options.py for those every game has):
/// all of them, with its keys, values, names and defaults, so that a player's YAML file is read and written whole.
/// </summary>
internal static class ArchipelagoOptions
{
    private static Option Pick(string group, string key, string name, string help, string standard, params Choice[] choices) =>
        new() { Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Choices = choices, Default = standard, Draws = true };

    private static Option Switch(string group, string key, string name, string help, bool standard = false) =>
        Pick(group, key, name, help, standard ? "true" : "false", new("false", "Off"), new("true", "On"));

    private static Option Number(string group, string key, string name, string help, int standard, int min, int max, string unit = "") =>
        new() { Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Range, Min = min, Max = max, Unit = unit, Default = standard.ToString(System.Globalization.CultureInfo.InvariantCulture), Draws = true };

    private static Option Many(string key, string name, string help, string empty = "[]") =>
        new() { Group = "Placement", Key = key, Name = name, Help = help, Kind = OptionKind.List, Default = empty };

    private static Option Under(Option o, string under, params string[] when) => new()
    {
        Group = o.Group, Key = o.Key, Name = o.Name, Help = o.Help, Kind = o.Kind, Choices = o.Choices, Min = o.Min, Max = o.Max, Unit = o.Unit,
        Default = o.Default, Draws = o.Draws, Aliases = o.Aliases, Under = under, When = when, Kept = o.Kept,
    };

    private static Option Also(Option o, params (string Word, string Key)[] aliases) => new()
    {
        Group = o.Group, Key = o.Key, Name = o.Name, Help = o.Help, Kind = o.Kind, Choices = o.Choices, Min = o.Min, Max = o.Max, Unit = o.Unit,
        Default = o.Default, Draws = o.Draws, Aliases = aliases.ToDictionary(a => a.Word, a => a.Key), Under = o.Under, When = o.When, Kept = o.Kept,
    };

    // the bosses can also be placed, "eastern palace-blind;ice palace-vitreous;basic": those, then a way for the others
    private static Option Bosses(Option o) => new()
    {
        Group = o.Group, Key = o.Key, Name = o.Name, Help = o.Help, Kind = o.Kind, Choices = o.Choices, Default = o.Default, Draws = o.Draws,
        Takes = Archipelago.OptionRules.Bosses, Shown = value => value.Split(';') is var parts && o.ChoiceOf(parts[^1])?.Name is { } rest
            ? parts.Length == 2 && !parts[0].Contains('-') ? $"{Title(parts[0].Replace(' ', '_'))}, {rest}" : $"{parts.Length - 1} placed, {rest}" : value,
    };

    // looks and sounds: read, kept and written with the others, the game's own options play them
    private static Option Look(string key, string name, string standard, params string[] values) => new()
    {
        Group = "Looks", Key = key, Name = name, Kind = OptionKind.Choice, Default = standard, Draws = true, Kept = true,
        Choices = values.Select(v => new Choice(v, v switch { "false" => "Off", "true" => "On", _ => Title(v) })).ToArray(),
    };

    private static string Title(string key) => string.Join(' ', key.Split('_').Select(w => char.ToUpperInvariant(w[0]) + w[1..]));

    private static readonly string[] kPalettes = { "default", "good", "blackout", "puke", "classic", "grayscale", "negative", "dizzy", "sick" };
    private static readonly string[] kHunts = { "triforce_hunt", "local_triforce_hunt", "ganon_triforce_hunt", "local_ganon_triforce_hunt" };
    private static readonly string[] kClocks = { "timed", "timed_ohko", "timed_countdown" };

    // where a dungeon's own items may be
    private static Option DungeonItem(string key, string name, string what, params Choice[] more) => Also(
        Pick("Dungeons", key, name, $"Where {what} may be.", "original_dungeon", new Choice[]
        {
            new("original_dungeon", "Original Dungeon", "In their own dungeon."),
            new("own_dungeons", "Own Dungeons", "In any dungeon of your world."),
            new("own_world", "Own World", "Anywhere in your world."),
            new("any_world", "Any World", "Anywhere, the other players' worlds too."),
            new("different_world", "Different World", "In the other players' worlds."),
        }.Concat(more).Append(new("start_with", "Start With", "Link has them from the start.")).ToArray()),
        ("true", "any_world"), ("false", "original_dungeon"));

    private static readonly Choice[] kMedallions = { new("ether", "Ether"), new("bombos", "Bombos"), new("quake", "Quake") };

    private static readonly Option[] kOptions =
    {
        Pick("Goal", "goal", "Goal", "What wins the game.", "ganon",
            new("ganon", "Ganon", "Beat Agahnim on top of Ganon's Tower, then Ganon."),
            new("crystals", "Crystals", "Beat Ganon once he can be hurt, without his tower."),
            new("bosses", "Bosses", "Beat the boss of every dungeon, both Agahnims too, then Ganon."),
            new("pedestal", "Pedestal", "Pull the Triforce from the Master Sword's pedestal."),
            new("ganon_pedestal", "Ganon Pedestal", "Pull the pedestal, then beat Ganon."),
            new("triforce_hunt", "Triforce Hunt", "Find the pieces of the Triforce in all the worlds, and see Murahdahla at the castle."),
            new("local_triforce_hunt", "Local Triforce Hunt", "As Triforce Hunt, all the pieces in your own world."),
            new("ganon_triforce_hunt", "Ganon Triforce Hunt", "Find the pieces of the Triforce in all the worlds, then beat Ganon."),
            new("local_ganon_triforce_hunt", "Local Ganon Triforce Hunt", "As Ganon Triforce Hunt, all the pieces in your own world.")),
        Number("Goal", "crystals_needed_for_gt", "Crystals for GT", "The crystals that open Ganon's Tower.", 7, 0, 7),
        Number("Goal", "crystals_needed_for_ganon", "Crystals for Ganon", "The crystals Ganon asks before he can be hurt.", 7, 0, 7),
        Also(Pick("Goal", "open_pyramid", "Open Pyramid Hole", "Whether Ganon's hole in the Pyramid is open from the start.", "goal",
            new("closed", "Closed", "Agahnim's fall opens it."),
            new("open", "Open", "It is open from the start."),
            new("goal", "Goal", "Open when the goal is Ganon without his tower."),
            new("auto", "Auto", "As Goal, but closed when the hole is elsewhere.")), ("true", "open"), ("false", "closed")),
        Under(Number("Goal", "triforce_pieces_required", "Triforce Pieces Required", "The pieces of the Triforce to find.", 20, 1, 90), "goal", kHunts),
        Under(Pick("Goal", "triforce_pieces_mode", "Triforce Pieces Mode", "How the number of pieces in the world is said.", "available",
            new("extra", "Extra", "So many more than required."),
            new("percentage", "Percentage", "A percentage of those required."),
            new("available", "Available", "The number itself.")), "goal", kHunts),
        Under(Number("Goal", "triforce_pieces_available", "Triforce Pieces Available", "The pieces in the world.", 30, 1, 90), "triforce_pieces_mode", "available"),
        Under(Number("Goal", "triforce_pieces_extra", "Triforce Pieces Extra", "The pieces in the world past those required.", 10, 0, 89), "triforce_pieces_mode", "extra"),
        Under(Number("Goal", "triforce_pieces_percentage", "Triforce Pieces Percentage", "The pieces in the world, for 100 required.", 150, 100, 1000, "%"), "triforce_pieces_mode", "percentage"),

        Pick("World", "mode", "Mode", "Where and how the game starts.", "open",
            new("standard", "Standard", "The rain, Link's uncle, Zelda to rescue: then the world opens."),
            new("open", "Open", "Zelda is safe already: start from Link's house or the sanctuary."),
            new("inverted", "Inverted", "Link lives in the Dark World, and is a bunny in the Light World without the Moon Pearl.")),
        Also(Pick("World", "glitches_required", "Glitches Required", "Which glitches the seed may ask of you.", "no_glitches",
            new("no_glitches", "No Glitches", "No glitch is ever needed."),
            new("minor_glitches", "Minor Glitches", "Fake flippers, water walk, super bunny."),
            new("overworld_glitches", "Overworld Glitches", "Those, boots clips and mirror clips."),
            new("hybrid_major_glitches", "Hybrid Major Glitches", "Those, and clips from one dungeon into another."),
            new("no_logic", "No Logic", "Anything may be anywhere: the seed may not be possible to finish.")),
            ("none", "no_glitches"), ("owg", "overworld_glitches"), ("hmg", "hybrid_major_glitches")),
        Under(Switch("World", "glitch_boots", "Glitched Starting Boots", "Link starts with the Pegasus Boots, that these glitches need.", true),
            "glitches_required", "overworld_glitches", "hybrid_major_glitches", "no_logic"),
        Pick("World", "dark_room_logic", "Dark Room Logic", "What the seed may ask in a dark room.", "lamp",
            new("lamp", "Lamp", "The lamp."),
            new("torches", "Torches", "The lamp, or a way to light the torches there."),
            new("none", "None", "Nothing: a dark room may have to be crossed in the dark.")),
        Switch("World", "retro_bow", "Retro Bow", "The bow shoots rupees, once a quiver is bought in a shop."),
        Switch("World", "retro_caves", "Retro Caves", "Some small caves let you choose one item: one holds a sword, the others a heart container or a potion."),
        Also(Pick("World", "hints", "Hints", "The telepathic tiles and a few people tell where some items and doors are.", "on",
            new("off", "Off", "They do not help."), new("on", "On", "They give hints, and a few jokes."), new("full", "Full", "Hints only.")),
            ("false", "off"), ("true", "on")),
        Also(Pick("World", "scams", "Scams", "Who sells you an item without telling which.", "off",
            new("off", "Off", "Nobody."), new("king_zora", "King Zora"), new("bottle_merchant", "Bottle Merchant"), new("all", "All", "Both of them.")), ("false", "off")),
        Number("World", "beemizer_total_chance", "Beemizer Total Chance", "The chance that rupees, bombs or arrows become a bee.", 0, 0, 100, "%"),
        Under(Number("World", "beemizer_trap_chance", "Beemizer Trap Chance", "The chance that such a bee is an angry swarm, not one for a bottle.", 60, 0, 100, "%"), "beemizer_total_chance"),

        Also(Pick("Entrances", "entrance_shuffle", "Entrance Shuffle", "Where the doors of the overworld lead.", "vanilla",
            new("vanilla", "Vanilla", "Every door leads where it always did."),
            new("dungeons_simple", "Dungeons Simple", "Whole dungeons swap among themselves."),
            new("dungeons_full", "Dungeons Full", "The dungeons' doors are mixed, each world apart."),
            new("dungeons_crossed", "Dungeons Crossed", "As Dungeons Full, and a dungeon may link the two worlds."),
            new("simple", "Simple", "Dungeons swap among themselves, caves among caves."),
            new("restricted", "Restricted", "As Simple, and all the caves are mixed together."),
            new("full", "Full", "All mixed, each world apart."),
            new("crossed", "Crossed", "As Full, and a cave may link the two worlds."),
            new("insanity", "Insanity", "As Crossed, and coming out may lead elsewhere.")),
            ("none", "vanilla"), ("dungeonssimple", "dungeons_simple"), ("dungeonsfull", "dungeons_full"), ("dungeonscrossed", "dungeons_crossed")),
        Under(new Option
        {
            Group = "Entrances", Key = "entrance_shuffle_seed", Name = "Entrance Shuffle Seed", Kind = OptionKind.Text, Default = "random",
            Help = "A number or a name: the players who write the same get the same doors.",
        }, "entrance_shuffle", "dungeons_simple", "dungeons_full", "dungeons_crossed", "simple", "restricted", "full", "crossed", "insanity"),

        DungeonItem("small_key_shuffle", "Small Key Shuffle", "the small keys", new Choice("universal", "Universal", "A key opens any dungeon, and is sold in shops.")),
        DungeonItem("big_key_shuffle", "Big Key Shuffle", "the big keys"),
        DungeonItem("map_shuffle", "Map Shuffle", "the maps"),
        DungeonItem("compass_shuffle", "Compass Shuffle", "the compasses"),
        Switch("Dungeons", "key_drop_shuffle", "Key Drop Shuffle", "The keys hidden in pots and held by enemies are locations too: another item may be there.", true),
        Switch("Dungeons", "restrict_dungeon_item_on_boss", "Prevent Dungeon Item on Boss", "A dungeon's boss never holds one of its keys, its map or its compass."),
        Also(Pick("Dungeons", "dungeon_counters", "Dungeon Counters", "How many items of the dungeon you have, on the screen.", "pickup",
            new("on", "On", "Always."), new("pickup", "Pickup", "Once you have its compass."),
            new("default", "Default", "Once you have its compass, when the compasses are mixed."), new("off", "Off", "Never.")), ("true", "on"), ("false", "off")),
        Bosses(Pick("Dungeons", "boss_shuffle", "Boss Shuffle", "Which boss waits in each dungeon.", "none",
            new("none", "None", "Each in its own dungeon."),
            new("basic", "Basic", "The same bosses in another order."),
            new("full", "Full", "As Basic, and the seed draws which three come twice."),
            new("chaos", "Chaos", "Any boss anywhere: one may come often, another never."),
            new("singularity", "Singularity", "One boss everywhere it fits, a second one in the places left."))),
        Pick("Dungeons", "misery_mire_medallion", "Misery Mire Medallion", "What opens Misery Mire.", "random", kMedallions),
        Pick("Dungeons", "turtle_rock_medallion", "Turtle Rock Medallion", "What opens Turtle Rock.", "random", kMedallions),

        Pick("Items", "item_pool", "Item Pool", "How much the world holds to help you.", "normal",
            new("easy", "Easy", "Twice the upgrades."),
            new("normal", "Normal", "As much as the original game."),
            new("hard", "Hard", "At most 14 hearts, the Blue Mail, the Tempered Sword, the Red Shield."),
            new("expert", "Expert", "At most 8 hearts, the Master Sword, the Blue Shield, no mail.")),
        Pick("Items", "item_functionality", "Item Functionality", "How much the items do.", "normal",
            new("easy", "Easy", "The hammer hurts Ganon and reads the tablets, the medallions work without a sword."),
            new("normal", "Normal", "As much as in the original game."),
            new("hard", "Hard", "Weaker potions, a cape that costs more, no fairy in the net, silver arrows for Ganon only."),
            new("expert", "Expert", "Weaker still, and nothing stuns any more.")),
        Also(Pick("Items", "progressive", "Progressive Items", "Whether swords, shields, mails, gloves and bows come in their order.", "on",
            new("off", "Off", "The best one may come first."),
            new("grouped_random", "Grouped Random", "The seed draws it for each kind."),
            new("on", "On", "Always one better than the one you have.")), ("false", "off"), ("true", "on")),
        Switch("Items", "swordless", "Swordless", "There is no sword: the hammer does what only a sword could."),
        Switch("Items", "bombless_start", "Bombless Start", "Link carries no bomb before he finds a bomb upgrade."),
        Also(Pick("Items", "shuffle_prizes", "Shuffle Prizes", "What enemies, trees and the ground give is mixed.", "general",
            new("off", "Off", "As in the original game."), new("general", "General", "Enemies, trees pulled, holes dug."),
            new("bonk", "Bonk", "Trees dashed into."), new("both", "Both")), ("false", "off")),

        Switch("Enemies", "enemy_shuffle", "Enemy Shuffle", "Every enemy is drawn again. In Standard, not in Hyrule Castle."),
        Pick("Enemies", "enemy_health", "Enemy Health", "How much the enemies resist.", "default",
            new("easy", "Easy", "Less than in the original game."), new("default", "Default", "As in the original game."),
            new("hard", "Hard", "More than in the original game."), new("expert", "Expert", "Much more than in the original game.")),
        Pick("Enemies", "enemy_damage", "Enemy Damage", "How hard the enemies hit.", "default",
            new("default", "Default", "As in the original game."),
            new("shuffled", "Shuffled", "From nothing to 4 hearts. The mails still protect."),
            new("chaos", "Chaos", "From nothing to 8 hearts. A better mail may make it worse.")),
        Switch("Enemies", "killable_thieves", "Killable Thieves", "The thieves can be killed."),
        Switch("Enemies", "bush_shuffle", "Bush Shuffle", "Which enemies hide in the bushes, and how often, is drawn again."),
        Switch("Enemies", "pot_shuffle", "Pot Shuffle", "What the pots of a room hide is mixed among them."),
        Switch("Enemies", "tile_shuffle", "Tile Shuffle", "The flying tiles follow other patterns."),

        Number("Shops", "shop_item_slots", "Available Shop Slots", "How many places of the shops sell an item of the seed, yours or another player's.", 0, 0, 30),
        Switch("Shops", "shuffle_shop_inventories", "Shuffle Shop Inventories", "What the shops sell is mixed among all the shops."),
        Pick("Shops", "randomize_shop_inventories", "Randomize Shop Inventories", "Whether the shops sell other goods than the original game's.", "default",
            new("default", "Default", "The original game's."),
            new("randomize_by_shop_type", "Randomize By Shop Type", "Other goods, the same in all the shops of a kind."),
            new("randomize_each", "Randomize Each", "Other goods in each shop.")),
        Switch("Shops", "include_witch_hut", "Include Witch's Hut", "The witch's shop is mixed like the others."),
        Switch("Shops", "randomize_shop_prices", "Randomize Shop Prices", "The prices are drawn again."),
        Switch("Shops", "randomize_cost_types", "Randomize Cost Types", "Some goods cost hearts, arrows or bombs instead of rupees."),
        Number("Shops", "shop_price_modifier", "Shop Price Modifier", "The prices drawn again are this much of what they would be.", 100, 0, 400, "%"),
        Also(Pick("Shops", "shuffle_capacity_upgrades", "Shuffle Capacity Upgrades", "Whether the upgrades to carry more bombs and arrows are among the items.", "off",
            new("off", "Off", "They are bought at the pond."), new("on", "On", "They are, one by one."),
            new("on_combined", "On Combined", "One for the bombs and one for the arrows, each up to the most.")), ("false", "off"), ("true", "on")),

        Pick("Time", "timer", "Timer", "Playing against the clock.", "none",
            new("none", "None", "No timer."),
            new("timed", "Timed", "The clocks found take time off or add some: the lowest time wins."),
            new("timed_ohko", "Timed OHKO", "The clocks found give time. At zero, one hit kills Link."),
            new("ohko", "OHKO", "One hit always kills Link."),
            new("timed_countdown", "Timed Countdown", "The clocks found give time. At zero, the game is lost."),
            new("display", "Display", "The time is shown, and changes nothing.")),
        Under(Number("Time", "countdown_start_time", "Countdown Start Time", "The time on the clock at the start.", 10, 0, 480, " min"), "timer", "timed_ohko", "timed_countdown"),
        Under(Number("Time", "red_clock_time", "Red Clock Time", "What a red clock gives, or takes.", -2, -60, 60, " min"), "timer", kClocks),
        Under(Number("Time", "blue_clock_time", "Blue Clock Time", "What a blue clock gives, or takes.", 2, -60, 60, " min"), "timer", kClocks),
        Under(Number("Time", "green_clock_time", "Green Clock Time", "What a green clock gives, or takes.", 4, -60, 60, " min"), "timer", kClocks),

        Also(Pick("Placement", "accessibility", "Accessibility", "What the seed promises you can reach.", "items",
            new("full", "Full", "Every location and every item."),
            new("items", "Items", "Every item that matters; a key may be locked behind its own door."),
            new("minimal", "Minimal", "Only what your goal needs.")), ("none", "minimal"), ("locations", "full")),
        Also(Number("Placement", "progression_balancing", "Progression Balancing", "How much the seed brings forward what you need, so that nobody waits. 0: not at all.", 50, 0, 99),
            ("disabled", "0"), ("normal", "50"), ("extreme", "99")),
        Many("start_inventory", "Start Inventory", "What Link has from the start.", "{}"),
        Many("start_inventory_from_pool", "Start Inventory from Pool", "What Link has from the start, taken out of the world.", "{}"),
        Many("local_items", "Local Items", "Items that stay in your own world."),
        Many("non_local_items", "Non-local Items", "Items that go to the other players' worlds."),
        Many("exclude_locations", "Excluded Locations", "Locations that hold nothing important."),
        Many("priority_locations", "Priority Locations", "Locations that hold something important."),
        Many("start_hints", "Start Hints", "Items whose location is told from the start."),
        Many("start_location_hints", "Start Location Hints", "Locations whose item is told from the start."),
        Many("item_links", "Item Links", "Items shared with other players: found by one, had by all."),
        Many("plando_items", "Plando Items", "Items placed by you."),
        Many("plando_connections", "Plando Connections", "Doors linked by you."),
        Many("plando_texts", "Plando Texts", "Texts of the game written by you."),
        Many("linked_options", "Linked Options", "Settings changed together, by chance."),
        Many("triggers", "Triggers", "Settings changed when another one is drawn."),

        Switch("Online", "death_link", "Death Link", "When you die, everyone who turned it on dies too, and the other way round."),
        Switch("Online", "allow_collect", "Allow Collection of checks for other players", "When a player has finished, their items in your world are sent to them and the chests open.", true),

        new Option
        {
            Group = "Seed", Key = "spoiler", Name = "Spoilers", Help = "What the list of the seed tells, when you ask for it.", Kind = OptionKind.Choice, Default = "3", Unless = "race",
            Choices = new Choice[]
            {
                new("0", "Disabled", "Nothing: only the settings are shown."), new("1", "Locations", "Where everything is."),
                new("2", "Playthrough", "And what to get, in its order, to finish it."), new("3", "Paths", "And the way to each of those places."),
            },
        },
        new Option
        {
            Group = "Seed", Key = "race", Name = "Race", Help = "A seed made to be raced: nothing in its file tells what it holds.", Kind = OptionKind.Choice, Default = "false",
            Choices = new Choice[] { new("false", "Off"), new("true", "On") },
        },
        new Option
        {
            Group = "Seed", Key = "description", Name = "Name", Kind = OptionKind.Text, Max = 100, Label = true, Help = "The seed's name, in its file and in the seeds' list.",
        },
        new Option
        {
            Group = "Seed", Key = "name", Name = "Player Name", Kind = OptionKind.Text, Max = 64, Label = true, Shown = v => v.Length == 0 ? "Player" : v,
            Help = "Who plays it, for the others. {number} is a number of its own when several have the same name.",
        },

        Look("ow_palettes", "Overworld Palette", "default", kPalettes),
        Look("uw_palettes", "Underworld Palette", "default", kPalettes),
        Look("hud_palettes", "Menu Palette", "default", kPalettes),
        Look("sword_palettes", "Sword Palette", "default", kPalettes),
        Look("shield_palettes", "Shield Palette", "default", kPalettes),
        Also(Look("heartbeep", "Heart Beep Rate", "normal", "normal", "double", "half", "quarter", "off"), ("false", "off")),
        Look("heartcolor", "Heart Color", "red", "red", "blue", "green", "yellow"),
        Look("quickswap", "L/R Quickswapping", "true", "false", "true"),
        Look("menuspeed", "Menu Speed", "normal", "normal", "instant", "double", "triple", "quadruple", "half"),
        Look("music", "Play music", "true", "false", "true"),
        Look("reduceflashing", "Reduce Screen Flashes", "true", "false", "true"),
        Look("triforcehud", "Display Method for Triforce Hunt", "normal", "normal", "hide_goal", "hide_required", "hide_both"),
    };

    /// <summary>The order in which a seed's log says them.</summary>
    public static readonly string[] SpoilerOrder =
    [
        "progression_balancing", "accessibility", "local_items", "non_local_items", "start_inventory", "start_hints", "start_location_hints", "exclude_locations",
        "priority_locations", "item_links", "plando_items", "plando_connections", "plando_texts", "start_inventory_from_pool", "goal", "mode", "glitches_required",
        "dark_room_logic", "open_pyramid", "crystals_needed_for_gt", "crystals_needed_for_ganon", "triforce_pieces_mode", "triforce_pieces_percentage",
        "triforce_pieces_required", "triforce_pieces_available", "triforce_pieces_extra", "entrance_shuffle", "entrance_shuffle_seed", "big_key_shuffle",
        "small_key_shuffle", "key_drop_shuffle", "compass_shuffle", "map_shuffle", "restrict_dungeon_item_on_boss", "item_pool", "item_functionality", "enemy_health",
        "enemy_damage", "progressive", "swordless", "dungeon_counters", "retro_bow", "retro_caves", "hints", "scams", "boss_shuffle", "pot_shuffle", "enemy_shuffle",
        "killable_thieves", "bush_shuffle", "shop_item_slots", "randomize_shop_inventories", "shuffle_shop_inventories", "include_witch_hut", "randomize_shop_prices",
        "randomize_cost_types", "shop_price_modifier", "shuffle_capacity_upgrades", "bombless_start", "shuffle_prizes", "tile_shuffle", "misery_mire_medallion",
        "turtle_rock_medallion", "glitch_boots", "beemizer_total_chance", "beemizer_trap_chance", "timer", "countdown_start_time", "red_clock_time", "blue_clock_time",
        "green_clock_time", "death_link", "allow_collect", "ow_palettes", "uw_palettes", "hud_palettes", "sword_palettes", "shield_palettes", "heartbeep", "heartcolor",
        "quickswap", "menuspeed", "music", "reduceflashing", "triforcehud",
    ];

    public static readonly OptionList List = new()
    {
        Id = "archipelago", Name = "Archipelago", Rules = "Archipelago 0.6.8", CodeId = 2, Options = kOptions,
        Main = new[] { "mode", "goal", "crystals_needed_for_gt", "crystals_needed_for_ganon", "small_key_shuffle", "big_key_shuffle", "swordless", "item_pool", "item_functionality", "entrance_shuffle", "boss_shuffle", "enemy_shuffle" },
        Short = new()
        {
            ["crystals_needed_for_gt"] = "Tower", ["crystals_needed_for_ganon"] = "Ganon", ["small_key_shuffle"] = "Small keys", ["big_key_shuffle"] = "Big keys",
            ["item_pool"] = "Items", ["item_functionality"] = "Effects", ["entrance_shuffle"] = "Entrances", ["boss_shuffle"] = "Bosses", ["enemy_shuffle"] = "Enemies",
        },
        Presets = new[] { ("default", "Default", new OptionSet(kOptions)) },
    };
}
