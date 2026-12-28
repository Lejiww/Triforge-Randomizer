namespace Randomizer.Gen;

/// <summary>
/// The hints (Archipelago's Rom.py write_strings, MIT): with hints on, the telepathic
/// tiles and a few people tell where five inconvenient places' items are and where eight interesting items are, the
/// others a joke; whatever the setting, Sahasrahla names the green pendant's dungeon and the bomb shop the two
/// crystals' dungeons the big bomb waits for. The texts by the game's message number.
/// </summary>
internal static class Hints
{
    private static readonly Dictionary<string, (bool Progression, string Type, string Hint)> kItems =
        HintData.Items.ToDictionary(i => i.Name, i => (i.Progression, i.Type, i.Hint));

    // The texts written in the telepathic look (the game's own tiles start so); the people's are plain.
    private const string Telepathic = "[Window 02]";

    public static string LocationHint(Location l) =>
        HintData.Locations.TryGetValue(l.Name, out var h) ? h : "at " + l.Name.Replace("_", " ").Replace("-", " ");

    public static string ItemHint(ItemInfo item) =>
        item == null || item.Name == "Nothing" ? "nothing" : kItems.TryGetValue(item.Name, out var i) && i.Hint != null ? i.Hint : item.Name;

    public static Dictionary<int, string> Make(World world, Rng rng)
    {
        var texts = new Dictionary<int, string>();
        Location At(string name) => world.Location(name);
        string Of(string location) => ItemHint(At(location).Item);

        if (world.Settings["hints"] == 1)
        {
            texts[HintData.SignNorthOfLinksHouse] = "> Randomizer The telepathic tiles can have hints!";
            var places = HintData.Places.ToList();
            rng.Shuffle(places);
            void Put(string text)
            {
                var (key, message) = places[0];
                places.RemoveAt(0);
                text = char.ToUpperInvariant(text[0]) + text[1..];   // ("a bottle can be found...": a sentence)
                texts[message] = (key.StartsWith("telepathic_tile") ? Telepathic : "") + text;
            }

            // entrance shuffle: first some doors and where they lead, some from the inconvenient list others from all
            // reasonable entrances (none with the game's entrances)
            int shuffle = world.Settings["entrances"];
            if (shuffle != 0)
                EntranceHints(world, rng, shuffle, Put);
            // five of the inconvenient places (three with the entrances shuffled)
            var spots = HintData.Inconvenient.Concat(shuffle == 0 ? HintData.InconvenientVanilla : Array.Empty<string>()).ToList();
            rng.Shuffle(spots);
            foreach (var spot in spots.Take(shuffle == 0 ? 5 : 3))
            {
                string Pair(string a, string b) => rng.Below(2) == 1 ? $"{Of(a)} and {Of(b)}" : $"{Of(b)} and {Of(a)}";
                Put(spot switch
                {
                    "Swamp Left" => $"The westmost chests in Swamp Palace contain {Pair("Swamp Palace - West Chest", "Swamp Palace - Big Key Chest")}.",
                    "Mire Left" => $"The westmost chests in Misery Mire contain {Pair("Misery Mire - Compass Chest", "Misery Mire - Big Key Chest")}.",
                    "Tower of Hera - Big Key Chest" => $"Waiting in the Tower of Hera basement leads to {Of(spot)}.",
                    "Ganons Tower - Big Chest" => $"The big chest in Ganon's Tower contains {Of(spot)}.",
                    "Thieves' Town - Big Chest" => $"The big chest in Thieves' Town contains {Of(spot)}.",
                    "Ice Palace - Big Chest" => $"The big chest in Ice Palace contains {Of(spot)}.",
                    "Eastern Palace - Big Key Chest" => $"The antifairy guarded chest in Eastern Palace contains {Of(spot)}.",
                    "Sahasrahla" => $"Sahasrahla seeks a green pendant for {Of(spot)}.",
                    "Graveyard Cave" => $"The cave north of the graveyard contains {Of(spot)}.",
                    _ => $"{spot} contains {Of(spot)}.",
                });
            }

            // eight of the interesting items (five with the entrances shuffled; RelevantItems: progression, mails,
            // shields; the keys when they leave their dungeon); the locked places (prizes, events) last
            bool Relevant(ItemInfo i)
            {
                if (i == null || !kItems.TryGetValue(i.Name, out var d))
                    return false;
                if (d.Type == "SmallKey")
                    return world.Settings["ditems"] >= 2;
                if (d.Type == "BigKey")
                    return world.Settings["ditems"] >= 3;
                return d.Progression && i.Name is not ("Triforce" or "Activated Flute") || i.Name.Contains("Mail") || i.Name.Contains("Shield");
            }
            var found = world.Locations.Where(l => Relevant(l.Item)).ToList();
            rng.Shuffle(found);
            found = found.OrderBy(l => !(l.Locked || l.Fixed)).ToList();   // (a stable sort, as Python's)
            int count = Math.Min(shuffle == 0 ? 8 : 5, Math.Min(found.Count, places.Count));
            for (int n = 0; n < count; n++)
            {
                var l = found[^1];
                found.RemoveAt(found.Count - 1);
                Put($"{ItemHint(l.Item)} can be found {LocationHint(l)}.");
            }

            // the jokes in the rest, each once
            var junk = HintData.Junk.ToList();
            rng.Shuffle(junk);
            foreach (var j in junk)
            {
                if (places.Count == 0)
                    break;
                Put(Junk(j));
            }
        }

        // always: the prizes' dungeons as they are in this seed
        var green = world.Locations.FirstOrDefault(l => l.Item?.Name == "Green Pendant");
        if (green != null)
            texts[HintData.SahasrahlaBringCourage] = $"I lost my family heirloom in {LocationHint(green)}";
        var c5 = world.Locations.FirstOrDefault(l => l.Item?.Name == "Crystal 5");
        var c6 = world.Locations.FirstOrDefault(l => l.Item?.Name == "Crystal 6");
        if (c5 != null && c6 != null)
            texts[HintData.BombShop] = $"Big Bomb? My supply is blocked until you clear {LocationHint(c5)} and {LocationHint(c6)}.";
        return texts;
    }

    // the take-any caves' regions (set_up_take_anys)
    private static string RegionHint(Region r) =>
        HintData.Regions.TryGetValue(r.Name, out var h) ? h
        : r.Name == "Old Man Sword Cave" ? "the sword cave" : r.Name.StartsWith("Take-Any") ? "a cave of choice" : r.Name;

    // Rom.py's entrance hints: the doors to hint, in the order of all the entrances shuffled
    private static void EntranceHints(World world, Rng rng, int shuffle, Action<string> put)
    {
        const int Simple = 1, Restricted = 2, Insanity = 5;
        bool inverted = world.Settings.Inverted;
        var allEntrances = world.Exits.ToList();
        rng.Shuffle(allEntrances);
        var toHint = new Dictionary<string, string>();
        void Update(IEnumerable<(string Entrance, string Door)> d)
        {
            foreach (var (e, door) in d)
                toHint[e] = door;
        }
        string Hint(Exit e) => toHint[e.Name] + " leads to " + RegionHint(e.Target) + ".";

        // First we take care of the one inconvenient dungeon in the appropriately simple shuffles.
        Update(HintData.InconvenientDungeonEntrances);
        Update(inverted ? new[] { ("Inverted Ganons Tower", "The sealed castle door") } : new[] { ("Ganons Tower", "Ganon's Tower") });   // (shuffle_ganon)
        if (shuffle is Simple or Restricted)
            foreach (var e in allEntrances)
                if (toHint.ContainsKey(e.Name))
                {
                    put(Hint(e));
                    toHint.Clear();
                    break;
                }
        // Now we write inconvenient locations for most shuffles and finish taking care of the less chaotic ones.
        Update(HintData.InconvenientOtherEntrances);
        void HintSome(int count)
        {
            foreach (var e in allEntrances)
                if (toHint.ContainsKey(e.Name))
                {
                    if (count == 0)
                        break;
                    put(Hint(e));
                    toHint.Remove(e.Name);
                    count--;
                }
        }
        HintSome(shuffle is Simple or Restricted ? 2 : 4);

        // Next we handle hints for randomly selected other entrances, curating the selection intelligently based on shuffle.
        if (shuffle is not (Simple or Restricted))
        {
            Update(HintData.ConnectorEntrances);
            Update(HintData.DungeonEntrances);
            Update(inverted ? new[] { ("Inverted Agahnims Tower", "The dark mountain tower") } : new[] { ("Agahnims Tower", "The sealed castle door") });
        }
        else if (shuffle == Restricted)
            Update(HintData.ConnectorEntrances);
        Update(HintData.OtherEntrances);
        if (inverted)
            Update(new[] { ("Inverted Dark Sanctuary", "The dark sanctuary cave"), ("Inverted Big Bomb Shop", "The old hero's dark home"),
                           ("Inverted Links House", "The old hero's light home") });
        else
            Update(new[] { ("Dark Sanctuary Hint", "The dark sanctuary cave"), ("Big Bomb Shop", "The old bomb shop") });
        if (shuffle != Insanity)
        {
            Update(HintData.InsanityEntrances);
            Update(inverted ? new[] { ("Inverted Pyramid Entrance", "The extra castle passage") } : new[] { ("Pyramid Ledge", "The pyramid ledge") });
        }
        HintSome(4);
    }

    // A joke of the text table ({C:GREEN}, lines cut by '|', '>' marks, '@' the player's name) as plain text the game lays out.
    private static string Junk(string text)
    {
        text = text.Replace("{C:GREEN}", "").Replace('|', ' ').Replace("@", "[Name]").Trim().TrimStart('>').TrimStart();
        if (text.EndsWith(">"))
            text = text[..^1].TrimEnd();
        return string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
