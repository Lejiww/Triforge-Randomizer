namespace Randomizer.Options;

/// <summary>
/// What the player sets once for all their seeds, and no seed knows of: hearts, menu, colors, sounds, character, what is on
/// the screen, what may go on the Internet. What the two randomizers have of it keeps the names of Archipelago's files.
/// </summary>
internal static class ComfortOptions
{
    public const string Hearts = "Heart and menu", Colors = "Colors", Sound = "Sound", Character = "Character", Screen = "On screen", Internet = "Internet";

    /// <summary>The value for Link as the game draws him. Any other is the name of a file of the mod's Characters folder, or "random".</summary>
    public const string OwnLook = "";

    private static Option Pick(string group, string key, string name, string help, string standard, params Choice[] choices) =>
        new() { Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Default = standard, Choices = choices };

    private static Option OnOff(string group, string key, string name, string help, bool standard, string under = null) => new()
    {
        Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Default = standard ? "true" : "false", Under = under,
        Choices = new Choice[] { new("false", "Off"), new("true", "On") },
    };

    private static Option Palette(string key, string name, string what) => new()
    {
        Group = Colors, Key = key, Name = name, Help = $"The colors of {what}, drawn again by the seed.", Kind = OptionKind.Choice, Default = "default", Draws = true,
        Choices = new Choice[]
        {
            new("default", "Default", "The game's own."),
            new("good", "Good", "Other colors, as light or as dark as they were."),
            new("classic", "Classic", "All of them turned the same way."),
            new("dizzy", "Dizzy", "They turn as they get lighter."),
            new("sick", "Sick", "Pale greens and yellows."),
            new("puke", "Puke", "Each one drawn alone."),
            new("grayscale", "Grayscale", "Grays."),
            new("negative", "Negative", "What was light is dark."),
            new("blackout", "Blackout", "Black: nothing of it is seen."),
        },
    };

    /// <summary>A player's settings for Archipelago with what they changed here, where that file has a place for it and says
    /// nothing else: whoever makes the seed of it sends back one that looks and sounds as this player likes.</summary>
    public static OptionSet Into(OptionSet settings, OptionSet mine)
    {
        var with = settings.Copy();
        foreach (var look in settings.Options.Where(o => o.Kept && settings.Same(o.Key, OptionLists.Archipelago.Default)))
            if (List.Options.FirstOrDefault(o => o.Key == look.Key) is { } own && !mine.Same(own.Key, List.Default)
                && (mine[own.Key] == Option.Random ? look.Draws : look.ChoiceOf(mine[own.Key]) != null))
                with[look.Key] = mine[own.Key];
        return with;
    }

    public static readonly OptionList List = new()
    {
        Id = "comfort", Name = "Comfort", Presets = Array.Empty<(string, string, OptionSet)>(), Main = Array.Empty<string>(),
        Options = new[]
        {
            Pick(Hearts, "heartbeep", "Heart beep rate", "The sound that says Link's hearts are low.", "normal",
                new("off", "Off", "Never heard."), new("quarter", "Quarter", "Four times less often."), new("half", "Half", "Half as often."),
                new("normal", "Normal", "As the game's own options have it."), new("double", "Double", "Twice as often.")),
            new Option
            {
                Group = Hearts, Key = "heartcolor", Name = "Heart color", Help = "The color of Link's hearts at the top of the screen.", Kind = OptionKind.Choice,
                Default = "red", Draws = true, Choices = new Choice[] { new("red", "Red"), new("blue", "Blue"), new("green", "Green"), new("yellow", "Yellow") },
            },
            Pick(Hearts, "menuspeed", "Menu speed", "How fast the item menu comes down and goes up.", "normal",
                new("half", "Half"), new("normal", "Normal"), new("double", "Double"), new("triple", "Triple"), new("quadruple", "Quadruple"), new("instant", "Instant")),
            Pick(Hearts, "quickswap", "L/R quick swap", "L and R change the item in hand. Both at once: the other item of its place (the two boomerangs, the shovel and the flute...).", "default",
                new("default", "Default", "As the game's own options have it."), new("true", "On", "Always."), new("false", "Off", "Never.")),
            OnOff(Hearts, "reduceflashing", "Reduce screen flashes", "No lightning, no white screen, no blinking palace: Link's medallions, the storm, Agahnim, the pedestal. Everything else is the same.", false),
            OnOff(Hearts, "fastfanfare", "Short fanfares", "A crystal or a pendant does not wait for the end of its music.", false),

            Palette("ow_palettes", "Overworld", "the overworld"), Palette("uw_palettes", "Dungeons", "the dungeons and the caves"),
            Palette("hud_palettes", "Items and hearts", "the top of the screen and the item menu"), Palette("sword_palettes", "Sword", "Link's sword"),
            Palette("shield_palettes", "Shield", "Link's shield"),

            OnOff(Sound, "music", "Music", "The game's music. Its sounds stay either way.", true),
            OnOff(Sound, "shufflesfx", "Shuffled sound effects", "Every sound of the game in the place of another, drawn by the seed.", false),
            new Option { Group = Sound, Key = "oof", Name = "Link's cry", Help = "What is heard when Link is hurt: your own sound (.wav, .ogg, .mp3, or a .brr made for the randomizers).", Kind = OptionKind.Text,
                Shown = value => value.Length == 0 ? "The game's" : value },

            new Option { Group = Character, Key = "sprite", Name = "Character", Help = "Who is played instead of Link, only in what is seen: files of alttpr.com (.zspr, .spr) or of Archipelago (.apsprite).", Kind = OptionKind.Text,
                Shown = value => value.Length == 0 ? "Link" : value == Option.Random ? "One drawn by the seed" : Path.GetFileNameWithoutExtension(value) },
            OnOff(Character, "random_sprite_on_event", "Changes on the way", "The character changes for another of yours, drawn each time, when what is On below happens.", false),
            OnOff(Character, "on_hit", "When Link is hurt", "", true, "random_sprite_on_event"),
            OnOff(Character, "on_enter", "Going inside", "", false, "random_sprite_on_event"),
            OnOff(Character, "on_exit", "Going outside", "", false, "random_sprite_on_event"),
            OnOff(Character, "on_slash", "Swinging the sword", "", false, "random_sprite_on_event"),
            OnOff(Character, "on_item", "Getting an item", "", false, "random_sprite_on_event"),
            OnOff(Character, "on_bonk", "Dashing into a wall", "", false, "random_sprite_on_event"),

            OnOff(Screen, "item_counter", "Item counter", "At the top right, the places opened and how many the seed has.", true),
            Pick(Screen, "triforcehud", "Triforce counter", "The pieces of the Triforce found, in the seeds that ask for some.", "normal",
                new("normal", "Normal", "Those found and those asked."), new("hide_goal", "Hide the goal", "Nothing before the first one."),
                new("hide_required", "Hide the number asked", "Those found, never how many are asked."), new("hide_both", "Hide both", "Neither.")),
            Pick(Screen, "dungeon_counters", "Dungeon counters", "The places opened in the dungeon Link is in, and how many it has.", "seed",
                new("seed", "As the seed says", "Always, once the compass is found, or never: the seed's own setting."), new("compass", "With the compass", "Once its compass is found."),
                new("always", "Always"), new("never", "Never")),
            Pick(Screen, "messages", "Messages of other players", "In a game played with others, at the bottom left.", "Mine",
                new("Mine", "Mine only", "What you find for the others, what they find for you, what is said, and hints."),
                new("All", "All of them", "Also what the others find for each other, and who comes and goes."), new("None", "None", "Only the items given to you.")),
            OnOff(Screen, "pot_marks", "Stars on the pots", "In a seed that shuffles the pots, a star turns on each pot not opened yet.", true),
            OnOff(Screen, "no_dialogues", "Skip the texts", "People, signs, items found: their texts are skipped. Those that ask something still show, and a seed of ALttPR or of Archipelago shows its own.", true),
            OnOff(Screen, "tracker", "Automatic tracker", "The map of what is left, kept by the game: the places opened, the items glimpsed, the prizes seen. It never reads the seed: \"?\" is what you have not seen yet. The left trigger or the Tab key opens it (Change buttons, in Triforge's options, gives it another).", true),

            OnOff(Internet, "ask_alttpr", "Ask alttpr.com for seeds", "To import a seed by its link, the game asks alttpr.com for it. Only the seed's code is sent, and only when you import one.", false),
            OnOff(Internet, "ask_characters", "Get characters from alttpr.com", "To choose among the characters of alttpr.com, the game asks it for their list, and the site that keeps their files for the ones you look at. Nothing about you or your seeds is sent.", false),
            OnOff(Internet, "play_online", "Connect to online games", "A seed of Archipelago joined with others connects to its server while you play it. The server receives your player name, the password, the places you open, "
                + "the hints you read, when you finish, your deaths if you share them, what you write to the others, and a random number that tells your devices apart. Off: nothing is connected.", false),
        },
    };
}
