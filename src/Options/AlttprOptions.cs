namespace Randomizer.Options;

/// <summary>
/// alttpr.com's settings: its Randomizer page's, with its keys, values, names and presets (config/alttp.php and
/// lang/en/randomizer.php of sporchia/alttp_vt_randomizer), then the three of its Customizer that are no list.
/// </summary>
internal static class AlttprOptions
{
    /// <summary>The settings shown with the Customizer, not with the others.</summary>
    public const string Customizer = "Customizer";

    private static Option O(string group, string key, string name, string help, string standard, params Choice[] choices) =>
        new() { Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Choices = choices, Default = standard };

    private static Option Not(this Option o, string unless) => new()
    {
        Group = o.Group, Key = o.Key, Name = o.Name, Help = o.Help, Kind = o.Kind, Choices = o.Choices, Default = o.Default, Unless = unless,
    };

    private static Choice[] Crystals() => Enumerable.Range(0, 8).Select(n => new Choice(n.ToString(), n == 1 ? "1 Crystal" : n + " Crystals"))
        .Append(new Choice("random", "Random", "From 0 to 7, drawn by the seed. A sign on the spot tells how many.")).ToArray();

    private static readonly Option[] kOptions =
    {
        O("Placement", "glitches_required", "Glitches Required", "Which glitches the seed may ask of you.", "none",
            new("none", "None", "No glitch is ever needed."),
            new("overworld_glitches", "Overworld Glitches", "Boots clips, mirror clips, bunny revival, super bunny, surfing bunny, water walk."),
            new("hybrid_major_glitches", "Hybrid Major Glitches", "Those, and clips from one dungeon into another."),
            new("major_glitches", "Major Glitches", "Those, and fake flutes, screen wraps and bootless clips."),
            new("no_logic", "No Logic", "Anything may be anywhere: the seed may not be possible to finish.")),
        O("Placement", "item_placement", "Item Placement", "How far the seed goes in what it asks.", "advanced",
            new("basic", "Basic", "For a first seed: nothing in a place only experts reach, no hard fight without the right gear."),
            new("advanced", "Advanced", "Everything possible without a glitch. Torches in dark rooms may be lit with the Fire Rod.")),
        O("Placement", "dungeon_items", "Dungeon Item Shuffle", "Which of the dungeons' own items may be anywhere in the world.", "standard",
            new("standard", "Standard", "All of them stay in their dungeon."),
            new("mc", "Maps/Compasses", "The maps and the compasses are anywhere."),
            new("mcs", "Maps/Compasses/Small Keys", "The small keys too."),
            new("full", "Keysanity", "The big keys too.")),
        new()
        {
            Group = "Placement", Key = "pots", Name = "Pots", Kind = OptionKind.Choice, Default = "off", Unless = "customizer", Later = true,
            Help = "Each of these pots holds something of the seed, as a chest does, and what it held is somewhere else. A star turns on those left. Without glitches only.",
            Choices =
            [
                new("off", "Off", "The pots keep what the game put in them."),
                new("keys", "Keys", "The 19 pots that hide a dungeon's small key."),
                new("caves", "Caves and Houses", "The 144 pots of the caves and the houses, over the whole world."),
                new("dungeons", "Dungeons", "The 658 pots of the dungeons, those with a key too."),
                new("filled", "All But Empty", "The 612 pots of the whole world that hide something."),
                new("all", "All", "The 802 pots of the whole world, the empty ones too: some then hold nothing."),
            ],
        },
        O("Placement", "accessibility", "Accessibility", "What the seed promises you can reach.", "items",
            new("items", "100% Inventory", "Every item for Link; a key may be locked behind its own door."),
            new("locations", "100% Locations", "All 216 locations, however you use your keys."),
            new("none", "Beatable Only", "Only that the game can be finished.")),

        O("Goal", "goal", "Goal", "What wins the game.", "ganon",
            new("ganon", "Defeat Ganon", "Beat Agahnim on top of Ganon's Tower, then Ganon."),
            new("fast_ganon", "Fast Ganon", "Beat Ganon: his hole in the Pyramid is already open."),
            new("dungeons", "All Dungeons", "Finish every dungeon, both towers too, then beat Ganon."),
            new("pedestal", "Master Sword Pedestal", "Bring the three pendants to the pedestal: the Triforce is there."),
            new("triforce-hunt", "Triforce Pieces", "Find 20 of the 30 pieces of the Triforce, and see Murahdahla at the castle."),
            new("ganonhunt", "Ganonhunt", "Find 40 of the 50 pieces of the Triforce: Ganon can then be hurt."),
            new("completionist", "Completionist", "Find every item and finish every dungeon, then beat Ganon.")),
        O("Goal", "tower_open", "Open Tower", "The crystals that open Ganon's Tower.", "7", Crystals()),
        O("Goal", "ganon_open", "Ganon Vulnerable", "The crystals Ganon asks before he can be hurt.", "7", Crystals()),

        O("Gameplay", "world_state", "World State", "Where and how the game starts.", "open",
            new("standard", "Standard", "The rain, Link's uncle, Zelda to rescue: then the world opens."),
            new("open", "Open", "Zelda is safe already: start from Link's house or the sanctuary."),
            new("inverted", "Inverted", "Link lives in the Dark World, and is a bunny in the Light World without the Moon Pearl."),
            new("retro", "Retro", "Open, with a bow that shoots rupees, keys that open any dungeon and are sold in shops, and caves that let you choose one item.")),
        O("Gameplay", "entrance_shuffle", "Entrance Shuffle", "Where the doors of the overworld lead.", "none",
            new("none", "None", "Every door leads where it always did."),
            new("simple", "Simple", "Dungeons swap among themselves, caves among caves."),
            new("restricted", "Restricted", "As Simple, and the caves with several doors are mixed too."),
            new("full", "Full", "All mixed, each world apart."),
            new("crossed", "Crossed", "As Full, and a door may lead to the other world."),
            new("insanity", "Insanity", "As Crossed, and coming out may lead elsewhere.")).Not("customizer"),
        O("Gameplay", "boss_shuffle", "Boss Shuffle", "Which boss waits in each dungeon.", "none",
            new("none", "None", "Each in its own dungeon."),
            new("simple", "Simple", "The same bosses in another order, the three of Ganon's Tower too."),
            new("full", "Full", "As Simple, and the seed draws which three come twice."),
            new("random", "Random", "Any boss anywhere: one may come often, another never.")),
        O("Gameplay", "enemy_shuffle", "Enemy Shuffle", "Which enemies live where.", "none",
            new("none", "None", "Each in its own place."),
            new("shuffled", "Shuffled", "All drawn again. Thieves can be killed."),
            new("random", "Random", "As Shuffled, and the bushes hide other enemies, the flying tiles follow other patterns.")),
        O("Gameplay", "hints", "Hints", "The telepathic tiles tell where some items are.", "on",
            new("on", "On", "They give hints."),
            new("off", "Off", "They do not help.")),

        O("Difficulty", "weapons", "Swords", "Where the swords are.", "randomized",
            new("randomized", "Randomized", "Anywhere. In Standard, your uncle always has something to fight with."),
            new("assured", "Assured", "Link starts with one, the others are anywhere."),
            new("vanilla", "Vanilla", "Where the original game has them."),
            new("swordless", "Swordless", "There is none: the hammer does what only a sword could.")),
        O("Difficulty", "item_pool", "Item Pool", "How much the world holds to help you.", "normal",
            new("normal", "Normal", "As much as the original game."),
            new("hard", "Hard", "Fewer hearts and upgrades."),
            new("expert", "Expert", "Very few hearts and upgrades."),
            new("crowd_control", "Crowd Control", "Made for the streams where the audience takes part.")),
        O("Difficulty", "item_functionality", "Item Functionality", "How much the items do.", "normal",
            new("normal", "Normal", "As much as in the original game."),
            new("hard", "Hard", "Weaker potions, a cape that costs more, no fairy in the net, silver arrows for Ganon only."),
            new("expert", "Expert", "Weaker still, and nothing stuns any more.")),
        O("Difficulty", "enemy_damage", "Enemy Damage", "How hard the enemies hit.", "default",
            new("default", "Default", "As in the original game."),
            new("shuffled", "Shuffled", "Mixed among the enemies. The mails still protect."),
            new("random", "Random", "Drawn for each mail too: a better one may make it worse.")),
        O("Difficulty", "enemy_health", "Enemy Health", "How much the enemies resist.", "default",
            new("default", "Default", "As in the original game."),
            new("easy", "Easy", "1 or 2 hits of the first sword."),
            new("hard", "Hard", "1 to 8 hits of the first sword."),
            new("expert", "Expert", "1 to 15 hits of the first sword.")),

        O("Seed", "spoilers", "Spoilers", "Whether the list of where everything is can be read.", "on",
            new("on", "Enabled", "From the seeds' list, when you ask for it."),
            new("off", "Disabled", "Never: only the settings are shown."),
            new("generate", "Only on Generate", "Once, right after the seed is made."),
            new("mystery", "Mystery", "Never, and the settings are hidden too.")),
        O("Seed", "tournament", "Race", "A seed made to be raced: nothing in its file tells what it holds.", "false",
            new("false", "Off"), new("true", "On")),
        new()
        {
            Group = "Seed", Key = "name", Name = "Name", Kind = OptionKind.Text, Max = 100, Label = true,
            Help = "The seed's name, in its file and in the seeds' list.",
        },
        new()
        {
            Group = "Seed", Key = "notes", Name = "Notes", Kind = OptionKind.Text, Max = 300, Label = true,
            Help = "What you want to tell those who play it. Everyone who has the file can read it.",
        },
        new()
        {
            Group = "Seed", Key = "override_start_screen", Name = "File Select Items", Kind = OptionKind.List, Shown = v => Option.Count(v) == 0 ? "Its own" : "Chosen",
            Help = "The five items a game file shows, to tell one seed from another. Those of the seed, or five that you choose.",
        },

        new()
        {
            Group = Customizer, Key = "customizer", Name = "Customizer", Kind = OptionKind.List, Shown = v => v.Length == 0 ? "Off" : CustomSeed.Read(v).Changes is 1 ? "1 change" : CustomSeed.Read(v).Changes + " changes",
            Help = "Choose what lies in each place, what Link starts with, how many of each item there are, the glitches one by one, and more. The entrances are not shuffled with it.",
        },
        O(Customizer, "pot_shuffle", "Pot Shuffle", "In each room, what its pots hide is mixed among them. To find anything in the pots: Pots, under Placement.", "off",
            new("off", "Off"), new("on", "On")),
        O(Customizer, "pseudoboots", "Pseudo Boots", "Link dashes from the start. What needs the real boots still needs them.", "false",
            new("false", "Off"), new("true", "On")),
        O(Customizer, "allow_quickswap", "Allow Quick Swap", "L and R change the item in hand, for who turned it on.", "true",
            new("false", "Off"), new("true", "On")),
    };

    private static (string, string, OptionSet) P(string key, string name, params string[] values) =>
        (key, name, new OptionSet(kOptions, values.Select(v => (v.Split('=')[0], v.Split('=')[1])).ToArray()));

    public static readonly OptionList List = new()
    {
        Id = "alttpr", Name = "ALttPR", Rules = "alttpr.com, 2023-09-22", CodeId = 1, EveryValue = true, Options = kOptions,
        Main = new[] { "world_state", "goal", "tower_open", "ganon_open", "dungeon_items", "glitches_required", "weapons", "item_pool", "item_functionality", "entrance_shuffle", "boss_shuffle", "hints" },
        Short = new()
        {
            ["world_state"] = "World", ["tower_open"] = "Tower", ["ganon_open"] = "Ganon", ["dungeon_items"] = "Dungeons", ["glitches_required"] = "Glitches",
            ["item_pool"] = "Items", ["item_functionality"] = "Effects", ["entrance_shuffle"] = "Entrances", ["boss_shuffle"] = "Bosses",
        },
        // (what each one says besides the defaults)
        Presets = new[]
        {
            P("default", "Default"),
            P("beginner", "Beginner", "item_placement=basic", "accessibility=locations", "world_state=standard", "hints=off", "weapons=assured"),
            P("veetorp", "OWG (Veetorp's Favorite)", "glitches_required=overworld_glitches", "item_placement=basic", "accessibility=locations", "goal=fast_ganon"),
            P("crosskeys", "Crosskeys", "dungeon_items=full", "goal=fast_ganon", "entrance_shuffle=crossed"),
            P("quick", "Super Quick", "item_placement=basic", "accessibility=none", "goal=fast_ganon", "tower_open=0", "ganon_open=0", "hints=off", "weapons=assured"),
            P("nightmare", "Nightmare", "dungeon_items=full", "accessibility=none", "world_state=inverted", "entrance_shuffle=insanity", "boss_shuffle=random",
                "enemy_shuffle=random", "hints=off", "weapons=swordless", "item_pool=expert", "item_functionality=expert", "enemy_damage=random", "enemy_health=expert"),
        },
    };
}
