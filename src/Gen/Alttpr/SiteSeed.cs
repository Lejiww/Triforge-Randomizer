// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text;
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr;

/// <summary>
/// A seed made from what is asked for by the site's names, as its two pages ask it ("goal", "crystals.ganon",
/// "enemizer.boss_shuffle"...): all that is written in the ROM and its spoiler. The same draws make the same seed.
/// </summary>
internal sealed class SiteSeed
{
    private readonly JsonObject _asked;
    private readonly bool _customizer;

    public World World { get; private set; }

    /// <summary>The world of a seed whose entrances are shuffled, null for the others.</summary>
    public Doors.World DoorWorld { get; private set; }
    public RomWriter Rom { get; private set; }
    public JsonObject Spoiler { get; private set; }

    private SiteSeed(JsonObject asked, bool customizer) => (_asked, _customizer) = (asked, customizer);

    private string _hash;

    /// <param name="customizer">Asked from the Customizer: "custom", "l" (what is placed), "eq", "drops" and "texts" too.</param>
    /// <param name="hash">What tells this seed from the others, written in its ROM; null: it is not signed.</param>
    /// <exception cref="Gen.FillException">These draws make no seed: others may.</exception>
    /// <exception cref="NotSupportedException">What is asked can never be made: why.</exception>
    public static SiteSeed Make(JsonObject asked, Dice dice, bool customizer = false, string hash = null)
    {
        var seed = new SiteSeed(asked, customizer) { _hash = hash };
        seed.Make(dice);
        return seed;
    }

    /// <summary>The world as it is before anything is drawn in it.</summary>
    public static World Empty(JsonObject asked, Dice dice, bool customizer = false)
    {
        var seed = new SiteSeed(asked, customizer);
        seed.Open(dice);
        return seed.World;
    }

    /// <summary>The same with shuffled entrances: its settings, in the words of the randomizer that makes them.</summary>
    public static Doors.Wishes EmptyDoors(JsonObject asked, Dice dice)
    {
        var seed = new SiteSeed(asked, false);
        seed.Open(dice);
        return seed.DoorWishes();
    }

    private JsonNode Node(string path)
    {
        JsonNode at = _asked;
        foreach (string part in path.Split('.'))
            if (at is not JsonObject inside || !inside.TryGetPropertyValue(part, out at))
                return null;
        return at;
    }

    private static object Plain(JsonNode node) => node?.GetValueKind() switch
    {
        System.Text.Json.JsonValueKind.True => true,
        System.Text.Json.JsonValueKind.False => false,
        System.Text.Json.JsonValueKind.String => node.GetValue<string>(),
        System.Text.Json.JsonValueKind.Number => node.AsValue().TryGetValue(out int whole) ? whole : node.GetValue<double>().ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => null,
    };

    private object Asked(string path, object absent) => Plain(Node(path)) ?? absent;
    private static bool Is(object value) => value switch { null => false, bool b => b, int i => i != 0, string s => s is not ("" or "0"), _ => true };

    private void Open(Dice dice)
    {
        object Crystals(string of) => Asked("crystals." + of, "7") is "random" ? dice.Between(0, 7) : Asked("crystals." + of, "7");
        object ganon = Crystals("ganon"), tower = Crystals("tower");
        string logic = Asked("glitches", "none") switch
        {
            "overworld_glitches" => "OverworldGlitches", "hybrid_major_glitches" => "HybridMajorGlitches", "major_glitches" => "MajorGlitches",
            "no_logic" => "NoLogic", _ => "NoGlitches",
        };
        object spoilers = !Is(Asked("tournament", true)) ? "on" : Asked("spoilers", "off") is "on" or "generate" or "mystery" ? Asked("spoilers", "off") : "off";
        bool chat = !_customizer && Asked("item.pool", "normal") is "crowd_control";
        var settings = new Dictionary<string, object>
        {
            ["itemPlacement"] = chat ? "advanced" : Asked("item_placement", "basic"), ["dungeonItems"] = Asked("dungeon_items", "standard"),
            ["accessibility"] = Asked("accessibility", "items"), ["goal"] = Asked("goal", "ganon"), ["crystals.ganon"] = ganon, ["crystals.tower"] = tower,
            ["entrances"] = Asked("entrances", "none"), ["mode.weapons"] = Asked("weapons", "randomized"), ["tournament"] = Asked("tournament", _customizer),
            ["spoilers"] = spoilers, ["allow_quickswap"] = Asked("allow_quickswap", true), ["pseudoboots"] = Asked("pseudoboots", false),
            ["spoil.Hints"] = Asked("hints", "on"), ["logic"] = logic, ["item.pool"] = Asked("item.pool", "normal"),
            ["item.functionality"] = Asked("item.functionality", "normal"), ["enemizer.bossShuffle"] = Asked("enemizer.boss_shuffle", "none"),
            ["enemizer.enemyShuffle"] = Asked("enemizer.enemy_shuffle", "none"), ["enemizer.enemyDamage"] = Asked("enemizer.enemy_damage", "default"),
            ["enemizer.enemyHealth"] = Asked("enemizer.enemy_health", "default"), ["enemizer.potShuffle"] = Asked("enemizer.pot_shuffle", "off"),
        };
        if (_customizer)
            Customize(settings);
        World = new World((string)Asked("mode", "standard"), settings, dice);
        if (_customizer)
            PlaceAsked();
    }

    private void Make(Dice dice)
    {
        Open(dice);
        if (!_customizer && (World.Text("entrances") != "none" || PotsAsked != Doors.Pots.Off))
        {
            MakeDoors(dice);
            return;
        }
        new WorldMaker(World).Make();
        if (_customizer && Node("texts") is JsonObject texts)
            foreach (var (name, text) in texts)
                World.TextsSaid[name] = Plain(text) as string ?? "";
        Rom = new RomWriter(World);
        Rom.WriteSeed();
        Sign();
        if (!World.Winnable())
            throw new Gen.FillException("it cannot be won");
        Tell(new JsonObject(), dice);
    }

    // The cartridge's title, and the five items the file select shows: those asked for, else its own.
    private void Sign()
    {
        if (_hash == null)
            return;
        Rom.Write(0x7fc0, Encoding.ASCII.GetBytes($"VT {_hash}".PadRight(21)[..21]).Select(b => (int)b).ToArray());
        var items = Node("override_start_screen") is JsonArray { Count: > 0 } wanted ? wanted.Select(i => i.GetValue<int>()).Concat(new int[5]).Take(5).ToArray() : ScreenItems(_hash);
        Rom.Write(0x180215, items);
    }

    // (the site draws them from the seed's number: twenty-five bits, mixed)
    private static int[] ScreenItems(string hash)
    {
        long number = 0;
        foreach (char c in hash)
            number = (number * 31 + c) % 33554431;
        number = number * 99371 % 33554431;
        long mixed = 0;
        for (int i = 0; i < 25; i++)
            mixed += (number >> i & 1) << ((i % 5 + 1) * 5 - i / 5);
        return Enumerable.Range(0, 5).Select(i => (int)(mixed >> (20 - 5 * i) & 31)).ToArray();
    }

    /// <summary>A race: its file does not tell what it holds.</summary>
    public bool IsRace => Is(Asked("tournament", false));

    private void Tell(JsonObject spoiler, Dice dice)
    {
        var meta = new List<(string, object)>();
        foreach (var (name, most) in new[] { ("name", 100), ("notes", 300) })
            if (Asked(name, null) is string { Length: > 0 } said)
                meta.Add((name, said.Length > most ? said[..most] : said));
        meta.AddRange(new (string, object)[]
        {
            ("entry_crystals_ganon", Asked("crystals.ganon", "7")), ("entry_crystals_tower", Asked("crystals.tower", "7")), ("worlds", 1),
        });
        if (_customizer)
            meta.Add(("difficulty", "custom"));
        Spoiler = Alttpr.Spoiler.Of(World, meta, spoiler);
        ShuffleFoes(dice);
        if (IsRace)
            Rom.Write(0x180213, 1, 0);
    }

    /// <summary>The enemies, the bosses' rooms and the pots, shuffled as another program (Enemizer) does, after all the rest.</summary>
    private void ShuffleFoes(Dice dice)
    {
        string enemies = World.Text("enemizer.enemyShuffle"), damage = World.Text("enemizer.enemyDamage"), health = World.Text("enemizer.enemyHealth"),
            bosses = World.Text("enemizer.bossShuffle"), pots = World.Text("enemizer.potShuffle");
        if (enemies == "none" && damage == "default" && health == "default" && bosses == "none" && pots == "off")
            return;
        int seed = dice.Between(1, 999999999);
        bool thief = enemies == "random" ? dice.Between(0, 1) == 1 : enemies != "none";
        var lairs = Foes.Tables.Lairs.Select(l => l.Dungeon switch
        {
            "EasternPalace" => ("Eastern Palace", ""), "DesertPalace" => ("Desert Palace", ""), "TowerOfHera" => ("Tower of Hera", ""),
            "PalaceOfDarkness" => ("Palace of Darkness", ""), "SwampPalace" => ("Swamp Palace", ""), "SkullWoods" => ("Skull Woods", ""),
            "ThievesTown" => ("Thieves Town", ""), "IcePalace" => ("Ice Palace", ""), "MiseryMire" => ("Misery Mire", ""), "TurtleRock" => ("Turtle Rock", ""),
            "GanonsTower1" => ("Ganons Tower", "bottom"), "GanonsTower2" => ("Ganons Tower", "middle"), _ => ("Ganons Tower", "top"),
        }).Select(l => World.GetRegion(l.Item1).BossAt(l.Item2).EnemizerName).ToList();
        Rom.Log.AddRange(new Foes.Enemizer(GameRom.Player, Rom.Log, seed, new(enemies, damage, health, pots == "on", bosses, lairs, thief)).Log);
    }

    /// <summary>The pots of the world that are places of the seed (<see cref="Doors.Pots.Of"/>); the site has no such thing.</summary>
    private string PotsAsked => Asked("pots", Doors.Pots.Off) as string ?? Doors.Pots.Off;

    private Doors.Wishes DoorWishes()
    {
        static string Known(string word, params (string Ours, string Its)[] words) =>
            Array.Find(words, w => w.Ours == word).Its ?? throw new NotSupportedException($"the entrances cannot be shuffled with \"{word}\"");
        static int Crystals(object asked) => asked is int i ? i : int.TryParse(asked as string, out int n) ? n : throw new NotSupportedException("a number of crystals is wanted");
        string As(string setting, params string[] known) => Known(World.Text(setting), known.Select(k => (k, k)).ToArray());
        string mode = (string)Asked("mode", "standard"), bosses = World.Text("enemizer.bossShuffle");
        return new(mode is "open" or "inverted" ? mode : mode == "retro" ? "open" : "standard",
            World.Text("entrances") == "none" ? Doors.World.Vanilla : As("entrances", "simple", "restricted", "full", "crossed", "insanity"), As("accessibility", "items", "locations", "none"),
            Known(World.Text("mode.weapons"), ("randomized", "random"), ("assured", "assured"), ("vanilla", "vanilla"), ("swordless", "swordless")),
            Known(World.Text("goal"), ("ganon", "ganon"), ("fast_ganon", "crystals"), ("dungeons", "dungeons"), ("pedestal", "pedestal"),
                ("triforce-hunt", "triforcehunt"), ("ganonhunt", "ganonhunt"), ("completionist", "completionist")),
            As("item.pool", "normal", "hard", "expert"), As("item.functionality", "normal", "hard", "expert"),
            Crystals(World.Setting("crystals.ganon")), Crystals(World.Setting("crystals.tower")), mode == "retro", World.Text("dungeonItems") == "full",
            bosses == "none" ? bosses : Known(bosses, ("simple", "basic"), ("full", "normal"), ("random", "chaos")), World.Text("spoil.Hints") == "on",
            World.Setting("rom.hudItemCounter") is true, World.Setting("fastrom") is not false, PotsAsked,
            PotsAsked != Doors.Pots.Off && World.Text("dungeonItems") is "mc" or "mcs", PotsAsked != Doors.Pots.Off && World.Text("dungeonItems") == "mcs");
    }

    /// <summary>With its entrances shuffled: another randomizer makes it, asked in its own words.</summary>
    private void MakeDoors(Dice dice)
    {
        var wishes = DoorWishes();
        var draws = new Doors.Draws(dice.Numbers);
        Doors.DoorSeed doors;
        try
        {
            doors = new(wishes, draws);
        }
        finally
        {
            dice.Skip(draws.Drawn);
        }

        DoorWorld = doors.World;
        Rom = new RomWriter(World);
        Rom.Log.AddRange(doors.Log);
        if (World.Text("mode.state") == "inverted")   // (the ways between the worlds that could be dug)
            foreach (int at in (int[])[0xdc428, 0xdc43a, 0xdc590, 0xdc5a1, 0xdc5b1, 0xdc5c7])
                Rom.Write(at, 0);
        Rom.Write(0x18008e, World.On("pseudoboots", false) ? 1 : 0);
        Sign();
        var spoiler = doors.Spoiler;
        (spoiler["meta"]["build"], spoiler["meta"]["logic"]) = (Alttpr.Spoiler.Build, "er-no-glitches-31.1");
        if (wishes.Shuffle == Doors.World.Vanilla)
            (spoiler["meta"]["shuffle"], spoiler["meta"]["logic"]) = ("none", "NoGlitches");
        if (spoiler["Bosses"] is JsonObject held)
            WorldMaker.SetBosses(World, held);
        Tell(spoiler, dice);
    }

    // ---- the Customizer

    // Its settings, by the names the rules have: they come after the others.
    private void Customize(Dictionary<string, object> settings)
    {
        var custom = new Dictionary<string, object>();
        void Flat(JsonObject from, string before)
        {
            foreach (var (name, value) in from)
                if (value is JsonObject { Count: > 0 } inside)
                    Flat(inside, before + name + ".");
                else
                    custom[before + name] = Plain(value);
        }
        if (Node("custom") is JsonObject asked)
            Flat(asked, "");
        int Count(string name) => custom.GetValueOrDefault(name) switch
        {
            int i => i, bool b => b ? 1 : 0, string s when int.TryParse(s, out int n) => n, _ => 0,
        };
        var placed = Node("l") as JsonObject;
        if (Asked("goal", "ganon") is "triforce-hunt" or "ganonhunt"
            && Count("item.Goal.Required") > Count("item.count.TriforcePiece") + (placed?.Count(p => Plain(p.Value) is "TriforcePiece:1") ?? 0))
            throw new NotSupportedException("there are not enough pieces of the Triforce for the hunt");

        settings["difficulty"] = "custom";
        settings["ignoreCanKillEscapeThings"] = placed?.ContainsKey(Convert.ToBase64String(Encoding.UTF8.GetBytes("Link's Uncle:1"))) ?? false;
        settings["customPrizePacks"] = true;
        custom["spoil.Hints"] = Asked("hints", "on");
        custom["item.require.Lamp"] = Is(custom.GetValueOrDefault("item.require.Lamp")) ? 0 : 1;
        int Wild(string what, int bit) => Count("region.wild" + what) << bit;
        if (Is(custom.GetValueOrDefault("rom.freeItemMenu")))
            custom["rom.freeItemMenu"] = Wild("Compasses", 3) | Wild("Maps", 2) | Wild("BigKeys", 1) | Wild("Keys", 0);
        if (Is(custom.GetValueOrDefault("rom.freeItemText")))
            custom["rom.freeItemText"] = 0x10 | Wild("BigKeys", 3) | Wild("Maps", 2) | Wild("Compasses", 1) | Wild("Keys", 0);
        foreach (var (name, value) in custom)
            settings[name] = value;
    }

    private void PlaceAsked()
    {
        Item Allowed(Item item) => World.Text("mode.weapons") == "swordless" && item.Is(Kind.Sword) ? World.Item(Id.TwentyRupees2) : item;
        if (Node("l") is JsonObject placed)
            foreach (var (where, what) in placed)
            {
                string place = Encoding.UTF8.GetString(Convert.FromBase64String(where)), item = Plain(what) as string ?? "";
                place = place.EndsWith(":1", StringComparison.Ordinal) ? place[..^2] : "";
                if (World.Locations.Find(place) is not { } location)
                    continue;
                int world = item.LastIndexOf(':');
                location.SetItem(Allowed(item == "BottleWithRandom" ? World.Bottle() : World.Item(world < 0 ? item : item[..world])));
            }
        World.Equipped.AddRange(new[] { Id.BombUpgrade10, Id.ArrowUpgrade10, Id.ArrowUpgrade10, Id.ArrowUpgrade10 }.Select(World.Item));
        if (Node("eq") is JsonArray equipped)
            foreach (var item in equipped)
                if (Enum.TryParse<Id>(Plain(item) as string, out var id))
                    World.Equipped.Add(Allowed(World.Item(id)));
        if (Node("drops") is JsonObject drops)
            foreach (var (pack, all) in drops)
            {
                var each = all is JsonArray list ? list.Select((d, i) => (i, d)) : all is JsonObject some ? some.Select(d => (int.Parse(d.Key), d.Value)) : [];
                foreach (var (i, drop) in each)
                    if (Plain(drop) is string name && RomWriter.IsDrop(name) && World.Drops.TryGetValue(pack, out var of) && i < of.Length)
                        of[i] = name;
            }
    }
}
