// From Archipelago (worlds/alttp/Rom.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using Randomizer.Alttpr;

namespace Randomizer.Archipelago;

/// <summary>What is said in the game: the hints, the goal, the jokes, the credits.</summary>
internal sealed partial class SeedWriter
{
    // what the end says of an item, by the byte that writes it
    private static readonly Dictionary<int, string> s_pedestal = Said(p => p.PedestalCredit), s_sickKid = Said(p => p.SickKid), s_zora = Said(p => p.Zora),
        s_witch = Said(p => p.Witch), s_fluteBoy = Said(p => p.FluteBoy);

    private static Dictionary<int, string> Said(Func<ItemPlan, string> text)
    {
        var all = new Dictionary<int, string>();
        foreach (var plan in ItemPlans.All)
            if (plan.Code is { } code && !string.IsNullOrEmpty(text(plan)))
                all[code] = text(plan);
        return all;
    }

    /// <summary>The items the hints speak of.</summary>
    private static readonly HashSet<Thing> s_relevant = [.. Items.Progression.Except([Thing.Triforce, Thing.ActivatedFlute, .. Items.Groups["Small Keys"], .. Items.Groups["Big Keys"]]),
        .. Items.Groups["Mails"], .. Items.Groups["Shields"]];

    private string NameOf(int player) => All.Worlds[player].Name;
    private string Hint(Item item) => item == null ? "nothing" : (item.Plan.Hint ?? "None") + (item.Player != Me ? " for " + NameOf(item.Player) : "");
    private string Hint(Location place) => place.Hint + (place.Player != Me ? $" in {NameOf(place.Player)}'s world" : "");
    private string Hint(string place) => Hint(_world.Location(place).Item);
    private static string Hint(Region region) => string.IsNullOrEmpty(region.Hint) ? region.Name : region.Hint;

    // read on a tablet or a pedestal
    private string Engraved(string place) => _world.Location(place).Item is not { } item ? "Some Hot Air"
        : item.Plan.Pedestal == null ? "Unknown Item" : item.Plan.Pedestal + (item.Player != Me ? $" for {NameOf(item.Player)}!" : "");

    private void WriteTexts()
    {
        var texts = Texts.All();
        if (DoorsKept)
            foreach (string man in (string[])["kakariko_flophouse_man_no_flippers", "kakariko_flophouse_man"])
                texts[man] = "I really hate mowing my yard.\n{PAGEBREAK}\nI should move.";
        if (Inverted)
            texts["sign_village_of_outcasts"] = "attention\nferal ducks sighted\nhiding in statues\n\nflute players beware\n";
        if (Options.Scams is "off" or "bottle_merchant")
            texts["zora_tells_cost"] = $"You got 500 rupees to buy {Hint("King Zora")}\n  ≥ Duh\n    Oh carp\n{{CHOICE}}";
        if (Options.Scams is "off" or "king_zora")
            texts["bottle_vendor_choice"] = $"I gots {Hint("Bottle Merchant")}\nYous gots 100 rupees?\n  ≥ I want\n    no way!\n{{CHOICE}}";
        if (Options.Hints != "off")
            WriteHints(texts);
        SaySilvers(texts);

        texts["bomb_shop"] = $"Big Bomb?\nMy supply is blocked until you clear {Found(Thing.Crystal5, Me).Hint} and {Found(Thing.Crystal6, Me).Hint}.";
        texts["sahasrahla_bring_courage"] = "I lost my family heirloom in " + Found(Thing.GreenPendant, Me).Hint;
        texts["sign_ganons_tower"] = Options.CrystalsNeededForGt == 1 ? "You need a crystal to enter." : $"You need {Options.CrystalsNeededForGt} crystals to enter.";
        int crystals = Options.CrystalsNeededForGanon;
        texts["sign_ganon"] = Options.Goal switch
        {
            "bosses" => "You need to kill all bosses, Ganon last.",
            "ganon_pedestal" => "You need to pull the pedestal to defeat Ganon.",
            "ganon" => crystals == 1 ? "You need a crystal to beat Ganon and have beaten Agahnim atop Ganons Tower."
                : $"You need {crystals} crystals to beat Ganon and have beaten Agahnim atop Ganons Tower",
            _ => crystals == 1 ? "You need a crystal to beat Ganon." : $"You need {crystals} crystals to beat Ganon.",
        };
        texts["uncle_leaving_text"] = Random.One(Sayings.Uncle);
        texts["end_triforce"] = "{NOBORDER}\n" + Random.One(Sayings.Triforce);
        texts["bomb_shop_big_bomb"] = Random.One(Sayings.BombShop);
        texts["sahasrahla_quest_have_master_sword"] = Random.One(Sayings.Sahasrahla);
        texts["blind_by_the_light"] = Random.One(Sayings.Blind);
        SayGoal(texts);
        texts["kakariko_tavern_fisherman"] = Random.One(Sayings.Tavern);
        texts["mastersword_pedestal_translated"] = Engraved("Master Sword Pedestal");
        texts["tablet_ether_book"] = Engraved("Ether Tablet");
        texts["tablet_bombos_book"] = Engraved("Bombos Tablet");
        if (Inverted)
        {
            texts["menu_start_2"] = "{MENU}\n{SPEED0}\n≥@'s house\n Dark Chapel\n{CHOICE3}";
            texts["menu_start_3"] = "{MENU}\n{SPEED0}\n≥@'s house\n Dark Chapel\n Mountain Cave\n{CHOICE2}";
        }
        foreach (var (at, lines) in Options.PlandoTexts)
            texts[at] = string.Join('\n', lines);
        Bytes(0xe0000, texts.Bytes());
        WriteCredits();
    }

    // ---- the telepathic tiles

    private void WriteHints(GameTexts texts)
    {
        bool full = Options.Hints == "full", simple = Options.EntranceShuffle is "simple" or "restricted";
        texts["sign_north_of_links_house"] = full ? "> Randomizer The telepathic tiles have hints!" : "> Randomizer The telepathic tiles can have hints!";
        var tiles = new Queue<string>(Shuffled(Sayings.Tiles));
        var doors = Shuffled(_world.Entrances);
        void Say(string hint) => texts[tiles.Dequeue()] = hint;

        // the dungeon that is the hardest to come to, where the doors are the least mixed
        var said = new Dictionary<string, string>();
        void Add(params ReadOnlySpan<(string Door, string Said)> more)
        {
            foreach (var (door, name) in more)
                said[door] = name;
        }
        void SayDoors(int count, bool forgetAll = false)
        {
            foreach (var door in doors)
                if (said.TryGetValue(door.Name, out string name))
                {
                    if (count-- <= 0)
                        break;
                    Say($"{name} leads to {Hint(door.ConnectedRegion)}.");
                    if (forgetAll)
                        said.Clear();
                    else
                        said.Remove(door.Name);
                }
        }
        Add(Sayings.HardDungeons);
        Add(Inverted ? ("Inverted Ganons Tower", "The sealed castle door") : ("Ganons Tower", "Ganon's Tower"));
        if (simple)
            SayDoors(1, forgetAll: true);
        // what is out of the way
        Add(Sayings.HardDoors);
        SayDoors(DoorsKept ? 0 : simple ? 2 : 4);
        // any other door
        if (!simple)
        {
            Add(Sayings.ConnectorDoors);
            Add(Sayings.DungeonDoors);
            Add(Inverted ? ("Inverted Agahnims Tower", "The dark mountain tower") : ("Agahnims Tower", "The sealed castle door"));
        }
        else if (Options.EntranceShuffle == "restricted")
            Add(Sayings.ConnectorDoors);
        Add(Sayings.OtherDoors);
        Add(Inverted ? [("Inverted Dark Sanctuary", "The dark sanctuary cave"), ("Inverted Big Bomb Shop", "The old hero's dark home"), ("Inverted Links House", "The old hero's light home")]
            : [("Dark Sanctuary Hint", "The dark sanctuary cave"), ("Big Bomb Shop", "The old bomb shop")]);
        if (Options.EntranceShuffle != "insanity")
        {
            Add(Sayings.InsanityDoors);
            Add(Inverted ? ("Inverted Pyramid Entrance", "The extra castle passage") : ("Pyramid Ledge", "The pyramid ledge"));
        }
        SayDoors(DoorsKept ? 0 : 4);

        // what lies in places one would rather not go to for nothing
        foreach (string place in Shuffled(DoorsKept ? [.. Sayings.HardPlaces, .. Sayings.HardPlacesDoorsKept] : Sayings.HardPlaces).Take(DoorsKept ? 5 : 3))
            Say(place switch
            {
                "Swamp Left" => Westmost("Swamp Palace", "West Chest", "Big Key Chest"),
                "Mire Left" => Westmost("Misery Mire", "Compass Chest", "Big Key Chest"),
                "Tower of Hera - Big Key Chest" => $"Waiting in the Tower of Hera basement leads to {Hint(place)}.",
                "Ganons Tower - Big Chest" => $"The big chest in Ganon's Tower contains {Hint(place)}.",
                "Thieves' Town - Big Chest" => $"The big chest in Thieves' Town contains {Hint(place)}.",
                "Ice Palace - Big Chest" => $"The big chest in Ice Palace contains {Hint(place)}.",
                "Eastern Palace - Big Key Chest" => $"The antifairy guarded chest in Eastern Palace contains {Hint(place)}.",
                "Sahasrahla" => $"Sahasrahla seeks a green pendant for {Hint(place)}.",
                "Graveyard Cave" => $"The cave north of the graveyard contains {Hint(place)}.",
                _ => $"{place} contains {Hint(place)}.",
            });

        // where what matters is
        var items = s_relevant.ToHashSet();
        if (Options.SmallKeyShuffle is not ("original_dungeon" or "universal" or "start_with"))
            items.UnionWith(Items.Groups["Small Keys"]);
        if (Options.BigKeyShuffle is not ("original_dungeon" or "start_with"))
            items.UnionWith(Items.Groups["Big Keys"]);
        int left = Math.Min(full ? tiles.Count : DoorsKept ? 8 : 5, Math.Min(items.Count, tiles.Count));
        if (left > 0)
        {
            // (a place where the item had to be tells little: the last ones)
            var places = Shuffled(PlacesOf(i => items.Contains(i.Kind))).OrderBy(l => l.Locked ? 0 : 1).ToList();
            foreach (var place in Enumerable.Reverse(places).Take(left))
                Say($"{place.Item.Plan.Hint ?? "None"} can be found {Hint(place)}.");
        }
        if (tiles.Count > 0)
            foreach (var (tile, joke) in tiles.ToList().Zip(Shuffled(Sayings.Junk)))
                texts[tile] = joke;

        string Westmost(string dungeon, string one, string other)
        {
            if (Random.Between(0, 1) == 0)
                (one, other) = (other, one);
            return $"The westmost chests in {dungeon} contain {Hint($"{dungeon} - {one}")} and {Hint($"{dungeon} - {other}")}.";
        }
    }

    private List<T> Shuffled<T>(IEnumerable<T> of)
    {
        var list = of.ToList();
        Random.Shuffle(list);
        return list;
    }

    /// <summary>Where this player's items are, those they share with others too: never in what they share.</summary>
    private IEnumerable<Location> PlacesOf(Func<Item, bool> which)
    {
        bool Mine(int player) => All.Worlds[player].Shared is { } shared && shared.Players.Contains(Me);
        return All.Locations().Where(l => l.Item != null && !Mine(l.Player) && (l.Item.Player == Me || Mine(l.Item.Player)) && which(l.Item));
    }

    // ---- what Ganon knows, the goal

    private void SaySilvers(GameTexts texts)
    {
        const string Found = "Did you find the silver arrows";
        string Said(Location place) => $"{Found} {Hint(place).Replace("Ganon's", "my")}?";
        var silvers = Shuffled(PlacesOf(i => i.Kind == Thing.SilverBow));
        texts["ganon_phase_3_no_silvers"] = texts["ganon_phase_3_no_silvers_alt"] = silvers.Count > 0 ? Said(silvers[0]) : Found + "?\nI think not!";
        if (!_world.HasProgressiveBows || _world.Difficulty.Bows < 2 && !Options.Swordless && Options.GlitchesRequired != "no_glitches")
            return;
        var bows = new Stack<Location>(Shuffled(PlacesOf(i => i.Kind == Thing.ProgressiveBow)));
        bool first = false, second = false;
        while (!(first && second) && bows.TryPop(out var bow))
        {
            bool other = bow.Item.Code == 0x65 || first && bows.Count == 0;
            (first, second) = (first || !other, second || other);
            texts[other ? "ganon_phase_3_no_silvers" : "ganon_phase_3_no_silvers_alt"] = Said(bow);
        }
    }

    private void SayGoal(GameTexts texts)
    {
        int left = PiecesLeft, all = _world.TreasureHuntTotal;
        bool several = All.Players > 1;
        string pieces = left > 1 ? "pieces" : "piece";
        switch (Options.Goal)
        {
            case "triforce_hunt" or "local_triforce_hunt":
                texts["ganon_fall_in_alt"] = "Why are you even here?\n You can't even hurt me! Get the Triforce Pieces.";
                texts["ganon_phase_3_alt"] = "Seriously? Go Away, I will not Die.";
                texts["sign_ganon"] = Options.Goal == "triforce_hunt" && several ? "Go find the Triforce pieces with your friends... Ganon is invincible!"
                    : "Go find the Triforce pieces... Ganon is invincible!";
                texts["murahdahla"] = "Hello @. I\nam Murahdahla, brother of\nSahasrahla and Aginah. Behold the power of\ninvisibility.\n\n\n\n… … …\n\n"
                    + $"Wait! you can see me? I knew I should have\nhidden in  a hollow tree. If you bring\n{left} Triforce {pieces} out of {all}, I can reassemble it.";
                break;
            case "pedestal":
                texts["ganon_fall_in_alt"] = "Why are you even here?\n You can't even hurt me! Your goal is at the pedestal.";
                texts["ganon_phase_3_alt"] = "Seriously? Go Away, I will not Die.";
                texts["sign_ganon"] = "You need to get to the pedestal... Ganon is invincible!";
                break;
            default:
                texts["ganon_fall_in"] = Random.One(Sayings.Ganon);
                texts["ganon_fall_in_alt"] = "You cannot defeat me until you finish your goal!";
                texts["ganon_phase_3_alt"] = "Got wax in\nyour ears?\nI can not die!";
                if (Options.Goal is "ganon_triforce_hunt" or "local_ganon_triforce_hunt")
                    texts["sign_ganon"] = $"You need to find {left} Triforce {pieces} out of {all}{(Options.Goal == "ganon_triforce_hunt" && several ? " with your friends" : "")} to defeat Ganon.";
                break;
        }
    }

    // ---- the end

    private void WriteCredits()
    {
        var credits = new CreditsRoll(archipelagos: true);
        string Of(string place, Dictionary<int, string> said, string[] any) =>
            _world.Location(place).Item?.Code is { } code && said.TryGetValue(code, out string text) ? text : Random.One(any);
        string kid = Of("Sick Kid", s_sickKid, Sayings.SickKid), zora = Of("King Zora", s_zora, Sayings.Zora),
            witch = Of("Potion Shop", s_witch, Sayings.Witch), flute = Of("Flute Spot", s_fluteBoy, Sayings.FluteBoy);
        credits["castle"] = Random.One(Sayings.King);
        credits["sanctuary"] = Random.One(Sayings.Sanctuary);
        string town = Random.One(Sayings.Kakariko);
        credits["kakariko"] = town.Replace("{}", Random.One(Sayings.SahasrahlaNames));
        credits["desert"] = Random.One(Sayings.Desert);
        credits["hera"] = Random.One(Sayings.Tower);
        credits["house"] = Random.One(Sayings.LinksHouse);
        credits["zora"] = zora;
        credits["witch"] = witch;
        credits["lumberjacks"] = Random.One(Sayings.Lumberjacks);
        credits["grove"] = flute;
        credits["well"] = Random.One(Sayings.Well);
        credits["smithy"] = Random.One(Sayings.Smiths);
        credits["kakariko2"] = kid;
        credits["bridge"] = Random.One(Sayings.DeathMountain);
        credits["woods"] = Random.One(Sayings.LostWoods);
        credits["pedestal"] = _world.Location("Master Sword Pedestal").Item is not { } sword ? "and the Hot Air"
            : sword.Code is { } code ? s_pedestal.GetValueOrDefault(code, "and the Unknown Item") : "and the Unknown Item";
        var (pointers, data) = credits.Bytes();
        Write(0x181500, data.ToArray());
        Words(0x76cc0, pointers);
    }
}
