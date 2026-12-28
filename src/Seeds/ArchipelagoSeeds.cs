using System.Globalization;
using System.Text.Json;
using Randomizer.Options;
using Randomizer.Roms;

namespace Randomizer;

/// <summary>
/// Archipelago's seeds, one player's world of a multiworld (a multiworld of one: a seed alone): what its .aplttp changes in
/// the ROM, and the spoiler when there is one (<see cref="SeedFiles"/> puts them in one text). The ROM is what is played;
/// from the spoiler alone, all it says is.
/// </summary>
internal sealed class ArchipelagoSeeds : SeedReader
{
    public const string Id = "archipelago";

    protected override bool Knows(JsonElement root) => Text(root, "randomizer") == Id;

    protected override void Read(JsonElement root, JsonElement _, RomImage rom, Seed seed, List<string> problems)
    {
        (seed.Origin, seed.OptionList) = (SeedOrigin.Archipelago, OptionLists.Archipelago);
        var spoiler = ArchipelagoSpoiler.Of(Text(root, "spoiler_text"));
        int me = Number(root, "player", 1) is >= 1 and <= MostPlayers and var slot ? slot : 1;
        var said = spoiler?.Players.ElementAtOrDefault(me - 1);
        var players = List(root, "players").Select(p => p.ValueKind == JsonValueKind.String ? p.GetString() : "").ToList();
        if (players.Count == 0 && spoiler != null)
            players = spoiler.Players.Select(p => p.Name).ToList();
        seed.Meta["version"] = rom?.Beta == true ? "beta " + string.Join('.', rom.Title[2..5].ToCharArray()) : spoiler?.Version is { Length: > 0 } version ? version : rom != null ? string.Join('.', rom.Title[2..5].ToCharArray()) : "";

        if (DateTime.TryParse(Text(root, "generated"), CultureInfo.InvariantCulture, out var made))
            seed.Made = made;

        if (said != null)
            ReadSpoiler(said, seed, me - 1);
        // (made here: as it was asked for, what is left to chance too)
        if (Child(root, "triforge") is { } here && Child(here, "settings") is { } settings && Numbers(here, "code") is { Length: Gen.SeedCode.Length } code)
            (seed.Code, seed.Options) = (code, OptionSet.FromJson(OptionLists.Archipelago, settings));
        if (rom == null && said == null)
        {
            problems.Add("neither the game's changes nor a spoiler in the file");
            return;
        }
        if (rom != null)
        {
            SeedRom.ReadItems(rom, seed, problems);
            WorldRom.Read(rom, seed);
            seed.Rules = SeedRom.Rules(rom, seed.Items);
            seed.Rules.FanfaresKept = rom.Byte(0x180213) == 1;   // (a race)
            seed.ScreenCode = rom.Bytes(0x180215, 5)?.Select(b => b & 31).ToList();
            seed.Texts = RomTexts.Read(rom);
            seed.Credits = RomCredits.Read(rom, archipelago: true);
        }
        else
        {
            ReadWorld(said, seed);
            seed.Rules = RulesOf(seed);
        }

        // whose the items are (0: this player's own)
        var owners = new Dictionary<string, int>();
        if (rom != null)
            foreach (var location in RomLocations.Of(rom))
                if (rom.Byte(RomLocations.Player(location)) is > 0 and var player && player != me)
                    owners[location] = player - 1;
        if (rom == null)
            foreach (var (location, (_, to)) in said.Items)
                if (to != me - 1)
                    owners[Gen.SpoilerWriter.LocationName(location)] = to;
        if (rom != null && players.Count == 0)
            players = NamesIn(rom);
        if (Child(root, "triforge") == null && rom != null)
            seed.Online = new OnlineRecord
            {
                Server = Text(root, "server"), Player = Text(root, "player_name") is { Length: > 0 } named ? named : players.ElementAtOrDefault(me - 1) ?? "",
                Game = rom.Beta ? BetaRom.Game : null, Seal = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(rom.Title.PadRight(21, '\0'))), Deaths = (rom.Byte(Together) & 1) != 0, Collects = (rom.Byte(Together) & 4) != 0,
            };
        if (owners.Count > 0 || players.Count > 1)
            seed.Multiworld = new MultiworldRecord { Hash = Text(root, "multiworld") is { Length: > 0 } shared ? shared : seed.Hash, Players = Math.Max(players.Count, owners.Values.Append(me - 1).Max() + 1), Slot = me - 1, Owners = owners, Names = players };
        if (seed.Multiworld != null && seed.Online == null && rom != null)
            (seed.Multiworld.Deaths, seed.Multiworld.Collects) = ((rom.Byte(Together) & 1) != 0, (rom.Byte(Together) & 4) != 0);
    }

    // (a ROM names the first 255 players, whatever their number)
    private const int Together = 0x18008d, FirstName = 0x195ffc, MostNames = 255, MostPlayers = 9999;

    // The players' names as their ROM writes them on the screen: small letters and figures, sixteen at most.
    internal static List<string> NamesIn(RomImage rom)
    {
        var names = new List<string>();
        for (int player = 0; player < MostNames && rom.Bytes(FirstName + player * 32, 32) is { } said; player++)
        {
            string name = string.Concat(Enumerable.Range(0, 16).Select(i => said[i * 2] switch
            {
                >= 0x5d and <= 0x76 and var letter => (char)('a' + letter - 0x5d), >= 0x77 and <= 0x7f and var figure when said[i * 2 + 1] == 0x29 => (char)('0' + figure - 0x77),
                0x4b => '9', 0x2a => '?', _ => ' ',
            })).Trim();
            if (name.Length == 0)
                break;
            names.Add(name);
        }
        return names;
    }

    // ---- the spoiler ------------------------------------------------------------------------------------------------
    // Its settings and its list of items, as the player reads them (the ROM, when there is one, is what is played).
    private static void ReadSpoiler(ArchipelagoSpoiler.Player said, Seed seed, int me)
    {
        seed.Options = OptionLists.Archipelago.Default.Copy();
        // (the medallions drawn are said as if they had been chosen: they would tell what the player is to find out)
        foreach (var option in OptionLists.Archipelago.Options.Where(o => !o.Key.EndsWith("_medallion")))
            if (Read(option, said.Settings.GetValueOrDefault(option.Name)) is { } read)
                seed.Options[option.Key] = read;
        foreach (var (name, value) in said.Settings)
            seed.Meta[name] = value;
        foreach (var (location, (item, to)) in said.Items)
            seed.Spoiler.Add((AreaOf(location), Gen.SpoilerWriter.LocationName(location), to == me ? RomItems.OfArchipelago(item) ?? item : item));
        foreach (var item in said.Start)
            seed.Equipped.Add(RomItems.OfArchipelago(item) ?? item);
    }

    private static string Read(Option option, string said) => said is not { Length: > 0 } || option.Kind is not (OptionKind.Choice or OptionKind.Range) ? null
        : option.Read(said switch { "Yes" => "true", "No" => "false", _ => said.Replace(' ', '_') });

    /// <summary>A setting as the seed was made with, null when its spoiler does not say it.</summary>
    public static string Drawn(Seed seed, Option option) => Read(option, seed.Meta.GetValueOrDefault(option.Name));

    private static string AreaOf(string location) => location.IndexOf(" - ", StringComparison.Ordinal) is int at and > 0 ? location[..at] : "Overworld";

    // The world by the spoiler alone.
    private static void ReadWorld(ArchipelagoSpoiler.Player said, Seed seed)
    {
        foreach (var (location, (item, _)) in said.Items)
            if (RomItems.OfArchipelago(item) is { } mine)
                seed.Items[Gen.SpoilerWriter.LocationName(location)] = mine;
        foreach (var (location, prize) in seed.Items.Where(kv => kv.Key.EndsWith(" - Prize")))
            seed.Special[location] = prize;
        foreach (var (dungeon, medallion) in said.Medallions)
            seed.Special[dungeon + " Medallion"] = medallion;
        foreach (var (fairy, bottle) in said.Bottles)
            seed.Special[fairy.Split(' ')[0] + " Bottle"] = RomItems.OfArchipelago(bottle) ?? "Bottle";
        foreach (var (place, boss) in said.Bosses)
            if (Gen.BossShuffle.Knows(AlttprSeeds.BossPlace(place), boss))
                seed.Bosses[AlttprSeeds.BossPlace(place)] = boss;
    }

    /// <summary>The rules of a world by its settings (Rom.py's patch_rom, ItemPool.py's difficulties).</summary>
    public static GameRules RulesOf(Seed seed)
    {
        string Said(string key) => (seed.Options ?? OptionLists.Archipelago.Default)[key];
        bool On(string key) => Said(key) == "true";
        string goal = Said("goal"), pool = Said("item_pool");
        bool swordless = On("swordless");
        const int Rupees = 0x36;
        var rules = new GameRules
        {
            Start = Said("mode") switch { "standard" => StoryStart.Rain, "inverted" => StoryStart.Inverted, _ => StoryStart.Open },
            RupeeBow = On("retro_bow"),
            UniversalKeys = Said("small_key_shuffle") == "universal",
            Win = goal switch { "pedestal" => Victory.Pedestal, "triforce_hunt" or "local_triforce_hunt" => Victory.Murahdahla, _ => Victory.Ganon },
            Ganon = goal switch
            {
                "pedestal" or "triforce_hunt" or "local_triforce_hunt" => GanonNeeds.Never,
                "ganon_triforce_hunt" or "local_ganon_triforce_hunt" => GanonNeeds.Pieces,
                "ganon_pedestal" => GanonNeeds.Pedestal,
                "bosses" => GanonNeeds.Dungeons,
                "crystals" => GanonNeeds.Crystals,
                _ => GanonNeeds.CrystalsAndAgahnim,
            },
            TowerCrystals = Crystals(Said("crystals_needed_for_gt"), 7),
            GanonCrystals = Crystals(Said("crystals_needed_for_ganon"), 7),
            Swordless = swordless,
            Strength = Said("item_functionality") switch { "easy" => ItemStrength.Easy, "hard" => ItemStrength.Hard, "expert" => ItemStrength.Expert, _ => ItemStrength.Normal },
            DungeonItemsAnywhere = Said("small_key_shuffle") is not ("original_dungeon" or "universal")
                || new[] { "big_key_shuffle", "map_shuffle", "compass_shuffle" }.Any(k => Said(k) != "original_dungeon"),
            Swords = pool switch { "easy" => new(8, 0x49), "hard" => new(3, 0x02), "expert" => new(2, 0x01), _ => new(4, 0x03) },
            Shields = pool switch { "easy" => new(6, 0x06), "hard" => new(2, 0x05), "expert" => new(1, 0x04), _ => new(3, 0x06) },
            Mails = pool switch { "easy" => new(4, 0x23), "hard" => new(1, 0x22), "expert" => new(0, Rupees), _ => new(2, 0x23) },
            Bows = pool switch { "easy" => new(4, 0x3b), "hard" or "expert" => new(1, 0x3a), _ => new(2, 0x3b) },
            Bottles = pool == "easy" ? 8 : 4,
        };
        if (swordless)
            rules.Swords.Count = 0;
        if (rules.Bows.Count < 2 && (swordless || Said("glitches_required") == "no_glitches"))
            rules.Bows = new(2, 0x3b);   // (without glitches the silver bow is always there)
        bool outside = goal is "crystals" or "ganon_triforce_hunt" or "local_ganon_triforce_hunt" or "ganon_pedestal";
        rules.PyramidOpen = Said("open_pyramid") switch
        {
            "open" => true, "closed" => false, "goal" => outside,
            _ => outside && Said("entrance_shuffle") is "vanilla" or "dungeons_simple" or "dungeons_full" or "dungeons_crossed",
        };
        if (rules.HasPieces)
            rules.PiecesRequired = int.TryParse(Said("triforce_pieces_required"), out int n) ? n : 20;
        return rules;
    }
}
