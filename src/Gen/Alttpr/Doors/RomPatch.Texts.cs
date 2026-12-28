// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class RomPatch
{
    private readonly GameTexts _texts = new(TextList.Lines, TextList.Unread, Speech.Codes);

    private Item ItemAt(string location) => world.Location(location).Item;

    private void WriteTexts()
    {
        if (world.Wishes.Hints)
            WriteHints();
        WriteSilverBow();

        string Hint(string item) => world.FindItems(item)[0].Hint;
        int ganon = world.CrystalsNeededForGanon, tower = world.CrystalsNeededForGt;
        _texts["bomb_shop"] = $"Big Bomb?\nMy supply is blocked until you clear {Hint("Crystal 5")} and {Hint("Crystal 6")}.";
        _texts["sahasrahla_bring_courage"] = "I lost my family heirloom in " + Hint("Green Pendant");
        _texts["sign_ganons_tower"] = $"You need {tower} crystal{(tower == 1 ? "" : "s")} to enter.";
        string crystals = $"To beat Ganon you must collect {ganon} crystal{(ganon == 1 ? "" : "s")}";
        if (world.Goal == "ganon")
            _texts["sign_ganon"] = crystals + " and defeat his minion at the top of his tower.";
        else if (world.Goal == "crystals")
            _texts["sign_ganon"] = crystals + ".";
        else if (world.Goal == "dungeons")
            _texts["sign_ganon"] = "You need to complete all the dungeons.";
        else if (world.Goal == "completionist")
            _texts["sign_ganon"] = "You need to complete all the dungeons and collect all items.";

        _texts["uncle_leaving_text"] = draws.One(Said.Uncle);
        _texts["end_triforce"] = "{NOBORDER}\n" + draws.One(Said.Triforce);
        _texts["bomb_shop_big_bomb"] = draws.One(Said.BombShop2);
        _texts["sahasrahla_quest_have_master_sword"] = draws.One(Said.Sahasrahla2);
        _texts["blind_by_the_light"] = draws.One(Said.Blind);

        bool immortal = world.Goal is "triforcehunt" or "ganonhunt" or "pedestal";
        if (world.Goal is not ("triforcehunt" or "pedestal"))
            _texts["ganon_fall_in"] = draws.One(Said.Ganon1);
        _texts["ganon_fall_in_alt"] = !immortal ? "You cannot defeat me until you finish your goal!"
            : "Why are you even here?\n You can't even hurt me! " + (world.Goal == "pedestal" ? "Your goal is at the pedestal." : "Get the Triforce Pieces.");
        _texts["ganon_phase_3_alt"] = immortal ? "Seriously? Go Away, I will not Die." : "Got wax in\nyour ears?\nI can not die!";
        switch (world.Goal)
        {
            case "triforcehunt":
                _texts["sign_ganon"] = "Go find the Triforce pieces... Ganon is invincible!";
                _texts["murahdahla"] = "Hello @. I\nam Murahdahla, brother of\nSahasrahla and Aginah. Behold the power of\ninvisibility.\n\n\n\n… … …\n\nWait! you can see me?"
                    + " I knew I should have\nhidden in  a hollow tree. If you bring\n" + world.TreasureHuntCount + " triforce pieces, I can reassemble it.";
                break;
            case "ganonhunt": _texts["sign_ganon"] = $"You need {world.TreasureHuntCount} triforce pieces to beat Ganon."; break;
            case "pedestal": _texts["sign_ganon"] = "You need to get to the pedestal... Ganon is invincible!"; break;
        }
        _texts["kakariko_tavern_fisherman"] = draws.One(Said.TavernMan);

        static string Told(Item item) => item == null ? "Some Hot Air" : item.Said.Pedestal ?? "Unknown Item";
        _texts["mastersword_pedestal_translated"] = Told(ItemAt("Master Sword Pedestal"));
        _texts["tablet_ether_book"] = Told(ItemAt("Ether Tablet"));
        _texts["tablet_bombos_book"] = Told(ItemAt("Bombos Tablet"));
        if (world.Mode == "inverted")
        {
            _texts["menu_start_2"] = "{MENU}\n{SPEED0}\n≥@'s House\n Dark Chapel\n{CHOICE3}";
            _texts["menu_start_3"] = "{MENU}\n{SPEED0}\n≥@'s House\n Dark Chapel\n Mountain Cave\n{CHOICE2}";
            _texts.Set("intro_main", "{INTRO}\n Episode  III\n{PAUSE3}\n A Link to\n   the Past\n{PAUSE3}\nInverted\n  Randomizer\n{PAUSE3}\n"
                + "After mostly disregarding what happened in the first two games.\n{PAUSE3}\nLink has been transported to the Dark World\n{PAUSE3}\n"
                + "While he was slumbering\n{PAUSE3}\nWhatever will happen?\n{PAUSE3}\n{CHANGEPIC}\nGanon has moved around all the items in Hyrule.\n{PAUSE7}\n"
                + "You will have to find all the items necessary to beat Ganon.\n{PAUSE7}\nThis is your chance to be a hero.\n{PAUSE3}\n{CHANGEPIC}\n"
                + "You must get the 7 crystals to beat Ganon.\n{PAUSE9}\n{CHANGEPIC}", false);
        }
        Bytes(0xE0000, _texts.Bytes().Select(b => (int)b).ToArray());
        WriteCredits();
    }

    private void WriteCredits()
    {
        var credits = new CreditsRoll();
        string kid = ItemAt("Sick Kid")?.Said.SickKid ?? draws.One(Said.SickKid);
        string zora = ItemAt("King Zora")?.Said.Zora ?? draws.One(Said.Zora);
        string witch = ItemAt("Potion Shop")?.Said.Witch ?? draws.One(Said.MagicShop);
        string flute = ItemAt("Flute Spot")?.Said.FluteBoy ?? draws.One(Said.FluteBoy);
        credits["castle"] = draws.One(Said.KingsReturn);
        credits["sanctuary"] = draws.One(Said.Sanctuary);
        string town = draws.One(Said.Kakariko);
        credits["kakariko"] = town.Replace("{}", draws.One(Said.Sahasrahla));
        credits["desert"] = draws.One(Said.DesertPalace);
        credits["hera"] = draws.One(Said.MountainTower);
        credits["house"] = draws.One(Said.LinksHouse);
        credits["zora"] = zora;
        credits["witch"] = witch;
        credits["lumberjacks"] = draws.One(Said.Lumberjacks);
        credits["grove"] = flute;
        credits["well"] = draws.One(Said.WishingWell);
        credits["smithy"] = draws.One(Said.Blacksmiths);
        credits["kakariko2"] = kid;
        credits["bridge"] = draws.One(Said.DeathMountain);
        credits["woods"] = draws.One(Said.LostWoods);
        var pedestal = ItemAt("Master Sword Pedestal");
        credits["pedestal"] = pedestal == null ? "and the Hot Air" : pedestal.Said.PedestalCredit ?? "and the Unknown Item";
        var (pointers, data) = credits.Bytes();
        Bytes(0x181500, data.ToArray());
        Words(0x76CC0, pointers);
    }

    /// <summary>Ganon says where the silver arrows are, or that they are nowhere.</summary>
    private void WriteSilverBow()
    {
        const string Nowhere = "?\nI think not!";
        bool silver = world.Difficulty.Bows >= 2 || Swordless;
        string Where(Location bow) => $" {bow.Hint.Replace("Ganon's", "my")}?";
        _texts["ganon_phase_3_no_silvers"] = "Did you find the silver arrows" + (_silverBow != null && silver ? Where(_silverBow) : Nowhere);
        var others = world.FindItems("Progressive Bow").Where(b => b != _silverBow).ToList();
        _texts["ganon_phase_3_no_silvers_alt"] = "Did you find the silver arrows" + (others.Count > 0 && silver ? Where(draws.One(others)) : Nowhere);
    }

    // ---- the hints of the telepathic tiles

    private void WriteHints()
    {
        _texts["sign_north_of_links_house"] = "> The telepathic tiles can have hints!";
        var tiles = Said.HintLocations.ToList();
        draws.Shuffle(tiles);
        void Say(string text)
        {
            _texts[tiles[0]] = text;
            tiles.RemoveAt(0);
        }

        // four doors one would rather know, four others
        var ways = world.Regions.SelectMany(r => r.Entrances).ToList();
        draws.Shuffle(ways);
        var said = new Dictionary<string, string>(Said.InconvenientEntrances) { ["Ganons Tower"] = "Ganon's Tower" };
        SayWays();
        foreach (var (name, text) in Said.OtherEntrances)
            said[name] = text;
        if (world.Shuffle == "insanity")
        {
            foreach (var (name, text) in Said.InsanityEntrances)
                said[name] = text;
            said["Pyramid Ledge"] = "The pyramid ledge";
        }
        SayWays();
        void SayWays()
        {
            int left = 4;
            foreach (var way in ways)
                if (left > 0 && said.Remove(way.Name, out string name))
                {
                    Say($"{name} leads to {way.ConnectedRegion.Hint}.");
                    left--;
                }
        }

        // three places one would rather not go to for nothing
        var places = Said.InconvenientLocations.ToList();
        draws.Shuffle(places);
        foreach (string place in places.Take(3))
            Say(place switch
            {
                "Swamp Left" => Both("Swamp Palace"),
                "Mire Left" => Both("Misery Mire"),
                "Tower of Hera - Big Key Chest" => $"Waiting in the Tower of Hera basement leads to {ItemAt(place).Said.Hint}.",
                "Ganons Tower - Big Chest" => $"The big chest in Ganon's Tower contains {ItemAt(place).Said.Hint}.",
                "Thieves' Town - Big Chest" => $"The big chest in Thieves' Town contains {ItemAt(place).Said.Hint}.",
                "Ice Palace - Big Chest" => $"The big chest in Ice Palace contains {ItemAt(place).Said.Hint}.",
                "Eastern Palace - Big Key Chest" => $"The antifairy guarded chest in Eastern Palace contains {ItemAt(place).Said.Hint}.",
                _ => $"{place} leads to {ItemAt(place).Said.Hint}.",
            });
        string Both(string dungeon)
        {
            var (first, second) = (ItemAt(dungeon + (dungeon == "Swamp Palace" ? " - West Chest" : " - Compass Chest")).Said.Hint, ItemAt(dungeon + " - Big Key Chest").Said.Hint);
            if (draws.Between(0, 1) != 0)
                (first, second) = (second, first);
            return $"The westmost chests in {dungeon} contain {first} and {second}.";
        }

        // where five items of worth are, then what is worth nothing
        var items = Said.RelevantItems.Concat(world.Keysanity ? Said.KeysanityItems : []).ToList();
        draws.Shuffle(items);
        for (int left = 5; left > 0;)
        {
            if (items.Count == 0)
                throw new Gen.FillException("no item is left for the hints");
            var where = world.FindItems(items[0]);
            items.RemoveAt(0);
            draws.Shuffle(where);
            if (where.Count == 0)
                continue;
            Say($"{where[0].Item.Said.Hint} can be found {where[0].Hint}.");
            left--;
        }
        var junk = Said.Junk.ToList();
        draws.Shuffle(junk);
        while (tiles.Count > 0)
        {
            Say(junk[0]);
            junk.RemoveAt(0);
        }
    }
}
