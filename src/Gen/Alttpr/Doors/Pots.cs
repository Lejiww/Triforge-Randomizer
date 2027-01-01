namespace Randomizer.Alttpr.Doors;

/// <summary>A pot of a room, or a block that is lifted: its name, its dungeon (none: a cave or a house), its room and its place there as the game stores it,
/// what the game hides in it.</summary>
internal sealed record Pot(string Name, string Dungeon, int Room, int Place, char Holds, bool IsBlock, int Rule)
{
    /// <summary>The key of its dungeon is there.</summary>
    public bool HasKey => Holds == 'k';
}

/// <summary>
/// The pots of the whole world as places of the seed: each has its own item, as a chest has. What each asks was worked out room by room
/// from the door randomizer's map of the dungeons; the keys the pots hide are to be found anywhere too, and every place of those
/// dungeons asks for the keys that are spent at worst.
/// </summary>
internal static partial class Pots
{
    public const string Off = "off";

    private static readonly Lazy<IReadOnlyList<Pot>> s_all = new(Read);

    /// <summary>Every pot of the game but those that hide a switch or a hole, which stay.</summary>
    public static IReadOnlyList<Pot> All => s_all.Value;

    private static readonly Lazy<Dictionary<(int Room, int Place), Pot>> s_at = new(() => All.ToDictionary(p => (p.Room, p.Place)));

    public static Pot At(int room, int place) => s_at.Value.GetValueOrDefault((room, place));

    /// <summary>The pots that are places with this setting: "keys" (those that hide a dungeon's key), "caves" (the caves and the houses),
    /// "dungeons", "filled" (all that hide something), "all".</summary>
    public static IEnumerable<Pot> Of(string setting) => All.Where(pot => setting switch
    {
        "keys" => pot.HasKey, "caves" => pot.Dungeon == "", "dungeons" => pot.Dungeon != "", "filled" => pot.Holds != 'n', "all" => true, _ => false,
    });

    /// <summary>The setting of a seed, by its places (a race says no other thing of it).</summary>
    public static string SettingOf(ICollection<string> places)
    {
        int count = All.Count(p => places.Contains(p.Name));
        return count == 0 ? Off : Array.Find(s_settings, s => Of(s).Count() == count) ?? "all";
    }

    private static readonly string[] s_settings = ["keys", "caves", "filled", "dungeons", "all"];

    /// <summary>The keys of the pots are to be found anywhere with this setting.</summary>
    public static bool HasKeys(string setting) => setting is "keys" or "dungeons" or "filled" or "all";

    /// <summary>The region a pot is in, by its name in a world that is not inverted (the first one, when several lead to it).</summary>
    public static string RegionOf(Pot pot) => s_rules[pot.Rule][..s_rules[pot.Rule].IndexOf(':')];

    /// <summary>What the game hides in a pot, as an item.</summary>
    public static string ItemOf(Pot pot, bool universalKeys) => pot.Holds switch
    {
        'k' => universalKeys ? "Small Key (Universal)" : KeyOf(pot.Dungeon), 'r' => "Rupee (1)", 'b' => "Rupees (5)", 'h' => "Small Heart", 'a' => "Arrows (5)", 'o' => "Single Bomb",
        'm' => "Small Magic", 'M' => "Large Magic", 'c' => "Cucco", _ => "Nothing",
    };

    /// <summary>What only a pot can hold, nobody finds it in a chest, and what a chest has instead.</summary>
    private static readonly Dictionary<string, string> s_instead = new() { ["Nothing"] = "Rupees (5)", ["Arrows (5)"] = "Arrows (10)", ["Large Magic"] = "Small Magic", ["Cucco"] = "Small Heart" };
    public static bool IsPotsOnly(string item) => s_instead.ContainsKey(item);
    public static string InChest(string item) => s_instead[item];

    public static string KeyOf(string dungeon) => $"Small Key ({(dungeon == "Hyrule Castle" ? "Escape" : dungeon)})";

    /// <summary>The small keys the pots of a dungeon hide, as items.</summary>
    public static IEnumerable<string> KeysOf(string dungeon) => dungeon.Replace("Inverted ", "") is var name ? Enumerable.Repeat(KeyOf(name), Keys.GetValueOrDefault(name)) : [];

    private static List<Pot> Read()
    {
        var (all, last) = (new List<Pot>(), new Dictionary<string, int>());
        foreach (var (dungeon, room, part, rule, pots) in s_pots)
            foreach (string said in pots.Split(' '))
            {
                bool block = said.Contains('!'), key = said[^1] == 'k';
                string name = key ? s_keys[room] : $"{part} Pot {last[part] = last.GetValueOrDefault(part) + 1}";
                all.Add(new(name, dungeon, room, Convert.ToInt32(said[..^(block ? 2 : 1)], 16), said[^1], block, rule));
            }
        return all;
    }

    // ---- in the seed's file: after all that the randomizers write, an item for each pot of the list, in its order

    private static readonly byte[] s_sign = System.Text.Encoding.ASCII.GetBytes("TFPOTS1 ");
    /// <summary>Where the pots' items are, and how many bytes of them.</summary>
    public const int Table = 0x1FE000, TableSize = 808;
    private const int SignAt = Table - 8, NotAPlace = 0xFF;
    private static readonly (string Item, string Name, int Code)[] s_ofPots = [("Nothing", "Nothing", 0xF0), ("Arrows (5)", "FiveArrows", 0xF1), ("Large Magic", "FullMagic", 0xF2), ("Cucco", "Cucco", 0xF3)];

    public static IEnumerable<(int At, byte[] Bytes)> Written(World world)
    {
        if (world.Wishes.Pots == Off)
            yield break;
        var asked = Of(world.Wishes.Pots).ToHashSet();
        var items = Enumerable.Repeat((byte)NotAPlace, TableSize).ToArray();
        for (int i = 0; i < All.Count; i++)
            if (asked.Contains(All[i]))
                items[i] = (byte)(world.Location(All[i].Name).Item is { } item ? Array.Find(s_ofPots, p => p.Item == item.Name) is { Code: > 0 } own ? own.Code : item.Code : s_ofPots[0].Code);
        yield return (SignAt, s_sign);
        yield return (Table, items);
    }

    /// <summary>The ROM says what its pots hold.</summary>
    public static bool AreIn(Roms.RomImage rom) => rom.Bytes(SignAt, s_sign.Length) is { } sign && sign.AsSpan().SequenceEqual(s_sign);

    /// <summary>The pots that are places of the seed, and what each holds as the seed's other items are named (null: unknown).</summary>
    public static IEnumerable<(string Name, string Item)> Read(Roms.RomImage rom)
    {
        if (!AreIn(rom) || rom.Bytes(Table, TableSize) is not { } items)
            yield break;
        for (int i = 0; i < All.Count; i++)
            if (items[i] != NotAPlace)
                yield return (All[i].Name, Array.Find(s_ofPots, p => p.Code == items[i]).Name ?? Roms.RomItems.Name(items[i]));
    }

    // ---- in a world

    /// <summary>Adds them to a world being made.</summary>
    public static void Add(World world)
    {
        foreach (var pot in Of(world.Wishes.Pots))
        {
            var ways = WaysOf(pot.Rule, pot.Dungeon, world);
            var asks = RuleOf(ways, world);
            bool armed = world.Mode == "standard" && pot.Dungeon == "Hyrule Castle";   // (the escape: as the castle's chests)
            var region = ways is [var only] ? world.Region(only.Region) : Crossroads(world, pot.Dungeon, ways.Select(w => w.Region));
            world.Add(new Location(pot.Name, new Place("under a pot in " + (pot.Dungeon == "" ? region.Hint : HintOf(pot.Dungeon))), region)
            {
                AccessRule = armed ? state => state.CanKillMostThings() && asks(state) : asks, IsPot = true,
            });
        }
    }

    private static string HintOf(string dungeon) => dungeon switch { "Agahnims Tower" => "Castle Tower", "Ganons Tower" => "Ganon's Tower", "Thieves Town" => "Thieves' Town", _ => dungeon };

    /// <summary>What the other places of the dungeons ask, whatever the order one opens the doors in.</summary>
    public static void AskKeys(World world)
    {
        if (world.Wishes.Pots == "off")
            return;
        foreach (var (found, own, places) in s_others)
            foreach (string name in places)
            {
                int rule = world.KeysOfPots ? found : own;
                var place = world.Location(name);
                var (asks, old) = (RuleOf(WaysOf(rule, DungeonOf(rule), world), world), place.AccessRule);
                place.AccessRule = state => old(state) && asks(state);
                place.AlwaysAllow = (_, _) => false;
            }
    }

    private static string DungeonOf(int rule)
    {
        string region = s_rules[rule][..s_rules[rule].IndexOf(':')];
        return DungeonPlans.Normal.First(d => d.Regions.Contains(region)).Name;
    }

    /// <summary>One of the ways to a place: the region one comes from, the things needed there, all of one of the lists.</summary>
    private sealed record Way(string Region, (Func<State, bool>[] Needs, int Keys)[] Asks);

    private static Way[] WaysOf(int rule, string dungeon, World world) =>
        [.. s_rules[rule].Split(';').Select(said => said.Split(':')).Select(said => new Way(Here(said[0], world), [.. said[1].Split(',').Select(asked =>
        {
            int keys = asked.IndexOf('*') is >= 0 and var at ? asked[at + 1] - '0' : 0;
            string needs = keys > 0 ? asked[..asked.IndexOf('*')] : asked;
            return (needs is "" or "-" ? [] : needs.Split('.').Select(n => Need(n, dungeon, world)).ToArray(), keys);
        })]))];

    // (the inverted world has names of its own for the two towers)
    private static string Here(string region, World world) => world.HasRegion(region) ? region : "Inverted " + region;

    private static Func<State, bool> RuleOf(Way[] ways, World world)
    {
        string key = null;
        return state => Array.Exists(ways, way =>
        {
            var region = world.Region(way.Region);
            key ??= region.Dungeon is { } dungeon ? KeyOf(dungeon.Name.Replace("Inverted ", "")) : "";
            return state.CanReach(region) && (ways.Length == 1 || state.CanLift(region)) && Array.Exists(way.Asks, asked => Array.TrueForAll(asked.Needs, need => need(state))
                && (asked.Keys == 0 || state.HasKey(key, asked.Keys)));
        });
    }

    private static Func<State, bool> Need(string word, string dungeon, World world) => word switch
    {
        "Blunt" => s => s.HasBluntWeapon(), "Sword" => s => s.HasSword() || world.Swords == "swordless", "Hammer" => s => s.Has("Hammer"), "Bow" => s => s.CanShootArrows(),
        "Hookshot" => s => s.Has("Hookshot"), "FireRod" => s => s.Has("Fire Rod"), "Lamp" => s => s.Has("Lamp"), "Somaria" => s => s.Has("Cane of Somaria"),
        "Boots" => s => s.HasBoots(), "Glove" => s => s.CanLiftRocks(), "Boomerang" => s => s.Has("Blue Boomerang") || s.Has("Red Boomerang"),
        "Melt" => s => s.CanMeltThings(), "Fire" => s => s.HasFireSource(),
        "Ranged" => s => s.CanShootArrows() || s.Has("Cane of Somaria") || s.Has("Fire Rod") || s.Has("Ice Rod"),
        "BigKey" => s => s.Has($"Big Key ({dungeon})"),
        "Moat" => s => s.ReachesEntrance("Swamp Palace Moat"),
        "Spike" => s => s.ReachesLocation("Spike Cave"),
        // (from the top of this one, one never comes down)
        "Bottom" => s => s.EntersBy("Superbunny Cave", "Superbunny Cave Exit (Bottom)", "Superbunny Cave (Bottom)"),
        // (from its top, one comes down with the cape or the hookshot)
        "Bumper" => s => s.Has("Cape") || s.Has("Hookshot") || s.EntersBy("Bumper Cave", "Bumper Cave Exit (Bottom)", "Bumper Cave (Bottom)", "Old Man Cave (West)"),
        _ => throw new Gen.FillException("no need is called " + word),
    };

    // A place one comes to from several regions of its dungeon stands at their crossroads.
    private static Region Crossroads(World world, string dungeon, IEnumerable<string> from)
    {
        var regions = from.Select(world.Region).ToList();
        string name = $"{regions[0].Dungeon.Name} (pots, from {string.Join(", ", regions.Select(r => r.Name.Contains('(') ? r.Name[(r.Name.IndexOf('(') + 1)..^1] : r.Name))})";
        if (world.HasRegion(name))
            return world.Region(name);
        var region = new Region(name, RegionType.Dungeon, regions[0].Hint) { Dungeon = regions[0].Dungeon };
        world.Add(region);
        foreach (var each in regions)
        {
            var way = new Entrance($"{each.Name} to {name}", each);
            each.Exits.Add(way);
            world.Add(way);
            way.Connect(region);
        }
        return region;
    }
}
