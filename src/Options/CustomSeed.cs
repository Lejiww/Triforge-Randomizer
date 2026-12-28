// Ported from the Customizer of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Randomizer.Options;

/// <summary>
/// What alttpr.com's Customizer adds to the settings: what lies in each place, what Link starts with, how many of each item
/// and of each drop, the glitches one by one, the rules. Read and written as that page's own settings file; with the
/// settings, only what differs from its defaults.
/// </summary>
internal sealed class CustomSeed
{
    /// <summary>Left to the randomizer.</summary>
    public const string Random = "auto_fill";
    /// <summary>The items a seed has places for, and the drops.</summary>
    public const int PlaceCount = 216, DropCount = 63;
    /// <summary>The tabs of the page, but for the places.</summary>
    public const string Start = "Start with", Pool = "Item pool", Packs = "Prize packs", Glitches = "Glitches", Rules = "Rules";

    public enum Holds { Item, Prize, Medallion, Bottle }

    /// <param name="Name">As the seeds' files have it.</param>
    /// <param name="Label">In its region.</param>
    public sealed record Place(string Name, string Label, string Region, Holds Holds);

    public sealed record Thing(string Key, string Name, string Group, int Count);

    // ---- what there is
    private static readonly string[] kDungeons =
    {
        "Hyrule Castle", "Eastern Palace", "Desert Palace", "Tower of Hera", "Castle Tower", "Palace of Darkness", "Swamp Palace", "Skull Woods", "Thieves' Town",
        "Ice Palace", "Misery Mire", "Turtle Rock", "Ganon's Tower",
    };

    public static readonly Place[] Places = CustomTables.Places.SelectMany(r => r.Places.Split('|').Select(n => new Place(n, LabelOf(n), RegionOf(r.Region, n), HoldsOf(n)))).ToArray();

    private static string RegionOf(string region, string place) => region switch
    {
        "Special" => "Special", "Ganons Tower" => "Ganon's Tower", _ => place.IndexOf(" - ") is int cut and > 0 && region is not ("Light World" or "Dark World" or "Death Mountain" or "Hyrule Castle") ? place[..cut] : region,
    };

    private static string LabelOf(string place) => kDungeons.FirstOrDefault(d => place.StartsWith(d + " - ")) is { } dungeon ? place[(dungeon.Length + 3)..] : place;

    private static Holds HoldsOf(string place) =>
        place.EndsWith(" - Prize") ? Holds.Prize : place.EndsWith(" Medallion") ? Holds.Medallion : place is "Waterfall Bottle" or "Pyramid Bottle" ? Holds.Bottle : Holds.Item;

    private static IEnumerable<Thing> Read(string group, string list) => list.Split('|').Select(said =>
    {
        int name = said.IndexOf('='), count = said.IndexOf('*');
        return new Thing(said[..name], count < 0 ? said[(name + 1)..] : said[(name + 1)..count], group, count < 0 ? 0 : int.Parse(said[(count + 1)..]));
    });

    public static readonly Thing[] Items = CustomTables.Items.SelectMany(g => Read(g.Group, g.Items)).ToArray();
    public static readonly Thing[] Drops = Read("Drops", CustomTables.Drops).ToArray();
    private static readonly Thing[] kPrizes = Read("Prizes", "PendantOfCourage=Pendant of Courage|PendantOfWisdom=Pendant of Wisdom|PendantOfPower=Pendant of Power|" +
        string.Join('|', Enumerable.Range(1, 7).Select(n => $"Crystal{n}=Crystal {n}")) + "|Crystal=None").ToArray();

    /// <summary>What may be asked of a place, but for leaving it to the randomizer.</summary>
    public static IEnumerable<Thing> For(Holds holds) => holds switch
    {
        Holds.Prize => kPrizes,
        Holds.Medallion => Items.Where(i => i.Key is "Bombos" or "Ether" or "Quake"),
        Holds.Bottle => Items.Where(i => i.Group == "Bottles"),
        _ => Items,
    };

    private static readonly Dictionary<string, string> s_names = Items.Concat(kPrizes).Concat(Drops.Where(d => d.Key != "Heart")).ToDictionary(i => i.Key, i => i.Name);
    public static string NameOf(string item) => item == Random ? "Random" : s_names.GetValueOrDefault(item, item);

    // ---- the settings of the other tabs, each by its section of the file ("items.Cape", "settings.rom.timerMode"...)
    private static readonly Choice[] kNoYes = { new("false", "No"), new("true", "Yes") };

    private static Option Yes(string tab, string group, string key, string name, string help, bool standard = false) =>
        new() { Tab = tab, Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Choice, Choices = kNoYes, Default = standard ? "true" : "false" };

    private static Option Levels(string group, string key, string name, params string[] levels) => new()
    {
        Tab = Start, Group = group, Key = "equipment." + key, Name = name, Help = "What Link has when the game starts.", Kind = OptionKind.Choice,
        Choices = levels.Select((l, i) => new Choice(i.ToString(), l)).ToArray(), Default = "0",
    };

    private static Option Has(string group, string key, string name) => Yes(Start, group, "equipment." + key, name, "What Link has when the game starts.");

    private static Option Number(string tab, string group, string key, string name, string help, int min, int max, int standard, int by = 1) =>
        new() { Tab = tab, Group = group, Key = key, Name = name, Help = help, Kind = OptionKind.Range, Min = min, Max = max, By = by, Default = standard.ToString() };

    private static Option Asked(string group, string key, string name, string help, string unset, int first, int min = 0, int max = 999999999, int by = 1) =>
        new() { Tab = Rules, Group = group, Key = "settings." + key, Name = name, Help = help, Kind = OptionKind.Range, Min = min, Max = max, By = by, Unset = unset, First = first };

    private static Option Glitch(string key, string name, string help) => Yes(Glitches, "Allowed", "glitches." + key, name, "The seed may ask it of you. " + help);

    private static Option Rule(string group, string key, string name, string help, bool standard = false) => Yes(Rules, group, "settings." + key, name, help, standard);

    private static Option[] Starts()
    {
        var bottle = new[] { "None", "Empty", "Red Potion", "Green Potion", "Blue Potion", "Bee", "Golden Bee", "Fairy" };
        return new[]
        {
            Levels("Equipment", "ProgressiveArmor", "Mail", "Green Mail", "Blue Mail", "Red Mail"),
            Levels("Equipment", "ProgressiveSword", "Sword", "None", "Fighter's Sword", "Master Sword", "Tempered Sword", "Golden Sword"),
            Levels("Equipment", "ProgressiveShield", "Shield", "None", "Fighter's Shield", "Fire Shield", "Mirror Shield"),
            Has("Equipment", "MoonPearl", "Moon Pearl"),
            Levels("Items", "ProgressiveBow", "Bow", "None", "Silver Arrows Only", "Bow", "Bow and Silver Arrows"),
            Levels("Items", "Boomerang", "Boomerang", "None", "Blue", "Magical", "Both"),
            Has("Items", "Hookshot", "Hookshot"), Has("Items", "Mushroom", "Mushroom"), Has("Items", "Powder", "Magic Powder"),
            Has("Items", "FireRod", "Fire Rod"), Has("Items", "IceRod", "Ice Rod"), Has("Items", "Bombos", "Bombos"), Has("Items", "Ether", "Ether"), Has("Items", "Quake", "Quake"),
            Has("Items", "Lamp", "Lamp"), Has("Items", "Hammer", "Hammer"), Has("Items", "Shovel", "Shovel"), Has("Items", "BugCatchingNet", "Bug Catching Net"),
            Has("Items", "BookOfMudora", "Book of Mudora"),
            Levels("Items", "Bottle1", "Bottle 1", bottle), Levels("Items", "Bottle2", "Bottle 2", bottle), Levels("Items", "Bottle3", "Bottle 3", bottle), Levels("Items", "Bottle4", "Bottle 4", bottle),
            Has("Items", "CaneOfSomaria", "Cane of Somaria"), Has("Items", "CaneOfByrna", "Cane of Byrna"), Has("Items", "Cape", "Magic Cape"), Has("Items", "MagicMirror", "Magic Mirror"),
            Has("Equipment", "PegasusBoots", "Pegasus Boots"), Levels("Equipment", "ProgressiveGlove", "Gloves", "None", "Power Glove", "Titan's Mitt"), Has("Equipment", "Flippers", "Flippers"),
            Levels("Items", "Ocarina", "Flute", "None", "Flute", "Flute (Active)"),
            Has("Prizes", "PendantOfCourage", "Pendant of Courage"), Has("Prizes", "PendantOfWisdom", "Pendant of Wisdom"), Has("Prizes", "PendantOfPower", "Pendant of Power"),
        }.Concat(Enumerable.Range(1, 7).Select(n => Has("Prizes", "Crystal" + n, "Crystal " + n))).Append(
            Number(Start, "Equipment", "equipment.BossHeartContainer", "Hearts", "How many hearts Link starts with.", 1, 20, 3)).Append(
            Number(Start, "Equipment", "equipment.Rupees", "Rupees", "How many rupees Link starts with.", 0, 9999, 0, 50)).ToArray();
    }

    private static IEnumerable<Option> PackSlots()
    {
        var drops = Drops.Select(d => new Choice(d.Key, d.Name)).Prepend(new Choice(Random, "Random")).ToArray();
        string[] trees = { "Few bombs", "Many bombs", "Last" };
        foreach (var (pack, slots) in CustomTables.Packs)
            for (int i = 0; i < slots; i++)
            {
                var (group, name) = pack switch
                {
                    "pull" => ("Pulled Trees", trees[i]), "crab" => ("Crabs", i == 0 ? "Most of them" : "The last one"), "stun" => ("Other Prizes", "A stunned enemy"),
                    "fish" => ("Other Prizes", "A fish saved"), _ => ($"Pack {int.Parse(pack) + 1}", "Prize " + (i + 1)),
                };
                yield return new Option
                {
                    Tab = Packs, Group = group, Key = $"prizepacks.{pack}.{i}", Name = name, Kind = OptionKind.Choice, Choices = drops, Default = Random,
                    Help = pack.Length > 1 ? "What it leaves." : "The enemies of this pack leave its eight prizes one after the other.",
                };
            }
    }

    private const string kFixes = "Which fixes the game gets for the glitches. The placement of the items does not change with it.";

    /// <summary>Everything that is set, but for the places.</summary>
    public static readonly Option[] Options = Starts()
        .Concat(Items.Select(i => Number(Pool, i.Group, "items." + i.Key, i.Name, "How many the seed places at random.", 0, PlaceCount, i.Count)))
        .Concat(PackSlots())
        .Concat(Drops.Select(d => Number(Packs, "Drops at Random", "drops." + d.Key, d.Name, "How many are drawn for the prizes left on Random.", 0, DropCount, d.Count)))
        .Concat(new[]
        {
            Glitch("canBootsClip", "Boots Clip", "With the boots, going through walls outside."),
            Glitch("canBunnyRevive", "Bunny Revive", "Going somewhere as a bunny, and becoming Link again with a fairy."),
            Glitch("canBunnySurf", "Bunny Surf", "Walking on water as a bunny."),
            Glitch("canDungeonRevive", "Dungeon Revive", "Bunny Revive in a dungeon, to take its items as Link."),
            Glitch("canFakeFlipper", "Fake Flippers", "Swimming without the flippers."),
            Glitch("canMirrorClip", "Mirror Clip", "Going out of bounds with the mirror's portal."),
            Glitch("canMirrorWrap", "Mirror Wrap", "Scrolling to another place with the mirror."),
            Glitch("canTransitionWrapped", "Screenwrap Transition", "Leaving a screen from outside of it."),
            Glitch("canOneFrameClipOW", "One Frame Clip, Outside", "Going through walls outside, to the exact frame. Very hard."),
            Glitch("canOneFrameClipUW", "One Frame Clip, Inside", "One Frame Clip from one room to another of the dungeons. Very hard."),
            Glitch("canOWYBA", "YBA, Outside", "Teleporting outside with a bottle."),
            Glitch("canSuperBunny", "Super Bunny", "A bunny that can open and take."),
            Glitch("canSuperSpeed", "Super Speed Clip", "Going through edges at full speed outside."),
            Glitch("canWaterWalk", "Water Walk", "Walking on water with the boots."),
            new()
            {
                Tab = Glitches, Group = "Fixes", Key = "settings.rom.logicMode", Name = "The game's fixes", Help = kFixes, Kind = OptionKind.Choice, Default = "NoGlitches",
                Choices = new Choice[] { new("NoGlitches", "None"), new("OverworldGlitches", "Overworld Glitches"), new("MajorGlitches", "Major Glitches"), new("NoLogic", "No Logic") },
            },

            Rule("Pendants and Crystals", "prize.crossWorld", "Across the worlds", "Pendants may be in the Dark World's dungeons, crystals in the Light World's.", true),
            Rule("Pendants and Crystals", "prize.shufflePendants", "Shuffle the pendants", "Otherwise each is where the original game has it.", true),
            Rule("Pendants and Crystals", "prize.shuffleCrystals", "Shuffle the crystals", "Otherwise each is where the original game has it.", true),
            Rule("Dungeon Items", "region.wildMaps", "Maps anywhere", "Those placed at random may be out of their dungeon."),
            Rule("Dungeon Items", "region.wildCompasses", "Compasses anywhere", "Those placed at random may be out of their dungeon."),
            Rule("Dungeon Items", "region.wildKeys", "Small keys anywhere", "Those placed at random may be out of their dungeon."),
            Rule("Dungeon Items", "region.wildBigKeys", "Big keys anywhere", "Those placed at random may be out of their dungeon."),
            Rule("Dungeon Items", "region.bossNormalLocation", "Bosses may hold them", "Otherwise a boss never leaves a map, a compass or a key.", true),
            Rule("Dungeon Items", "rom.mapOnPickup", "Maps tell the prizes", "The world map shows a pendant or a crystal only once its dungeon's map is found."),
            Rule("Dungeon Items", "rom.freeItemText", "Say whose they are", "A text says the dungeon of what is found out of it."),
            Rule("Dungeon Items", "rom.freeItemMenu", "Count them in the menu", "The item menu shows the keys, the maps and the compasses of every dungeon."),
            new()
            {
                Tab = Rules, Group = "Dungeon Items", Key = "settings.rom.dungeonCount", Name = "Count a dungeon's items", Kind = OptionKind.Choice, Default = "off",
                Help = "How many items were taken of the dungeon Link is in. A timer takes its place.",
                Choices = new Choice[] { new("off", "Off"), new("on", "Always On"), new("pickup", "With the Compass") },
            },
            Rule("Items", "rom.genericKeys", "Keys for any dungeon", "Every small key opens any dungeon's doors."),
            Rule("Items", "rom.rupeeBow", "Rupee bow", "The bow shoots rupees; blue rupees take the place of the arrows found."),
            Rule("Items", "item.require.Lamp", "Dark rooms without a light", "The seed may ask you to cross them without the lamp."),
            Rule("Items", "spoil.BootsLocation", "Your uncle knows the boots", "In Standard, he says where they are."),
            Asked("Goal", "item.Goal.Required", "Triforce pieces to find", "With the goals that ask for them. Put as many or more in the item pool.", "None", 20, 0, PlaceCount),
            new()
            {
                Tab = Rules, Group = "Timer", Key = "settings.rom.timerMode", Name = "Timer", Kind = OptionKind.Choice, Default = "off", Help = "What the clock on the screen does.",
                Choices = new Choice[]
                {
                    new("off", "Off"), new("stopwatch", "Stopwatch", "It counts the time that passes."), new("countdown-ohko", "Countdown OHKO", "At 0, any hit kills Link."),
                    new("countdown-continue", "Countdown Continue", "At 0, it goes on below."), new("countdown-stop", "Countdown Stop", "At 0, it stops."),
                },
            },
            Asked("Timer", "rom.timerStart", "It starts at", "In seconds.", "0", 3600, 0, 999999999, 60),
            Asked("Timer", "item.value.GreenClock", "A green clock", "The seconds it adds to the timer (below 0: it takes them).", "0", 240, -99999999, 999999999, 60),
            Asked("Timer", "item.value.BlueClock", "A blue clock", "The seconds it adds to the timer (below 0: it takes them).", "0", 120, -99999999, 999999999, 60),
            Asked("Timer", "item.value.RedClock", "A red clock", "The seconds it adds to the timer (below 0: it takes them).", "0", -120, -99999999, 999999999, 60),
            Asked("Limits", "item.value.Rupoor", "A rupoor takes", "The rupees it takes from Link.", "0", 10, 0, 999999999, 5),
            Asked("Limits", "item.overflow.count.PieceOfHeart", "Pieces of heart", "How many Link can have. The next ones are rupees.", "As usual", 24, 0, PlaceCount),
            Asked("Limits", "item.overflow.count.BossHeartContainer", "Heart containers", "How many Link can have. The next ones are rupees.", "As usual", 10, 0, PlaceCount),
            Asked("Limits", "item.overflow.count.Sword", "Swords", "How many Link can have. The next ones are rupees.", "As usual", 4, 0, PlaceCount),
            Asked("Limits", "item.overflow.count.Armor", "Mails", "How many Link can have. The next ones are rupees.", "As usual", 2, 0, PlaceCount),
            Asked("Limits", "item.overflow.count.Shield", "Shields", "How many Link can have. The next ones are rupees.", "As usual", 3, 0, PlaceCount),
            Asked("Limits", "item.overflow.count.Bow", "Bows", "How many Link can have. The next ones are rupees.", "As usual", 2, 0, PlaceCount),
        }).ToArray();

    // ---- one seed's
    private readonly OptionSet _values = new(Options);
    private readonly Dictionary<string, string> _places = new();
    private readonly Dictionary<string, int> _short = new();   // how many more were placed than there were

    public string this[string key] => _values[key];
    public OptionSet Values => _values;
    /// <summary>What lies there, <see cref="Random"/> when it is left to the randomizer.</summary>
    public string At(string place) => _places.GetValueOrDefault(place, Random);
    public int Placed => _places.Count;

    /// <summary>The items asked for: placed one by one, then at random (as many as <see cref="PlaceCount"/> at most).</summary>
    public (int Placed, int AtRandom) ItemCount =>
        (Places.Count(p => p.Holds == Holds.Item && _places.ContainsKey(p.Name)), Items.Sum(i => _values.Number("items." + i.Key)));

    /// <summary>The same of the enemies' prizes (<see cref="DropCount"/>).</summary>
    public (int Placed, int AtRandom) DropsCount =>
        (Options.Count(o => o.Key.StartsWith("prizepacks.") && _values[o.Key] != Random), Drops.Sum(d => _values.Number("drops." + d.Key)));

    /// <summary>Puts an item there (or leaves it to the randomizer): the items placed at random have one less.</summary>
    public void Put(string place, string item)
    {
        if (Array.Find(Places, p => p.Name == place) is not { } where || item != Random && !For(where.Holds).Any(i => i.Key == item))
            return;
        string was = At(place);
        if (item == Random)
            _places.Remove(place);
        else
            _places[place] = item;
        if (where.Holds == Holds.Prize && item != Random)   // (there is one of each)
            foreach (var other in Places.Where(p => p.Holds == Holds.Prize && p != where && item != "Crystal" && At(p.Name) == item))
                _places.Remove(other.Name);
        if (where.Holds == Holds.Item)
            Moved("items.", Of(was), Of(item));
    }

    // (any bottle is one of the bottles, any sword one of the swords)
    private static string Of(string item) => item.Contains("Bottle") ? "BottleWithRandom" : item.Contains("Shield") ? "ProgressiveShield"
        : item.Contains("Sword") ? "ProgressiveSword" : item.Contains("Mail") ? "ProgressiveArmor" : item;

    private static string Written(long n) => n.ToString(CultureInfo.InvariantCulture);
    private static int Number(string said) => int.Parse(said, CultureInfo.InvariantCulture);

    private void Moved(string section, string back, string taken)
    {
        if (back != Random && _short.GetValueOrDefault(section + back) > 0)
            _short[section + back]--;
        else if (back != Random)
            _values[section + back] = Written(Math.Min(_values.Number(section + back) + 1, _values.Option(section + back).Max));
        if (taken != Random && _values.Number(section + taken) > 0)
            _values[section + taken] = Written(_values.Number(section + taken) - 1);
        else if (taken != Random)
            _short[section + taken] = _short.GetValueOrDefault(section + taken) + 1;
    }

    /// <summary>Changes what is set; a drop put in a pack is one less to draw.</summary>
    public void Set(string key, string value)
    {
        string was = _values[key];
        _values[key] = value;
        if (key.StartsWith("prizepacks."))
            Moved("drops.", was, _values[key]);
    }

    /// <summary>Nothing is asked for: the seed is made as without the Customizer.</summary>
    public bool IsEmpty => Written().Length == 0;

    /// <summary>How many things differ from the page's defaults.</summary>
    public int Changes => ToJson(false).Sum(section => section.Value is JsonObject o ? o.Count : 0);

    // ---- its file
    private const string Prefix = "vt.custom.";

    private static string Hash(string place) => Convert.ToBase64String(Encoding.UTF8.GetBytes(place + ":1"));
    private static string Worded(string item) => item is Random or "BottleWithRandom" ? item : item + ":1";

    /// <summary>As the settings keep it: only what is changed, "" when nothing is.</summary>
    public string Written() => ToJson(false) is { Count: > 0 } o ? o.ToJsonString() : "";

    /// <summary>The sections of the page's own file.</summary>
    /// <param name="whole">With all that is at its default too, as the page writes them.</param>
    public JsonObject ToJson(bool whole)
    {
        // (the items left are told when they are not those the places alone would leave)
        var bare = new CustomSeed();
        foreach (var place in Places.Where(p => _places.ContainsKey(p.Name)))
            bare.Put(place.Name, _places[place.Name]);
        foreach (var o in Options.Where(o => o.Key.StartsWith("prizepacks.")))
            bare.Set(o.Key, _values[o.Key]);
        var file = new JsonObject();
        JsonObject In(string section) => file[Prefix + section] as JsonObject ?? (JsonObject)(file[Prefix + section] = new JsonObject());
        if (whole)
            foreach (string section in new[] { "drops", "equipment", "items", "locations", "prizepacks", "settings", "glitches" })
                In(section);
        foreach (var place in Places.Where(p => _places.ContainsKey(p.Name)))
            In("locations")[Hash(place.Name)] = Worded(_places[place.Name]);
        foreach (var o in Options)
        {
            string value = _values[o.Key];
            int cut = o.Key.IndexOf('.');
            var (section, name) = (o.Key[..cut], o.Key[(cut + 1)..]);
            if (section == "prizepacks" ? !whole && value == Random : !whole && value == bare._values[o.Key])
                continue;
            if (value.Length == 0 && name.StartsWith("item.overflow."))
                continue;   // (never set: the page has none)
            JsonNode said = value is "true" or "false" ? value == "true" : o.Kind == OptionKind.Range && section != "settings" || section == "equipment" ? Number(value) : value;
            if (section == "prizepacks")
            {
                var (pack, slot) = (name[..name.IndexOf('.')], int.Parse(name[(name.IndexOf('.') + 1)..]));
                if (In(section)[pack] is not JsonArray slots)
                    In(section)[pack] = slots = new JsonArray(Enumerable.Range(0, CustomTables.Packs.First(p => p.Pack == pack).Slots).Select(_ => (JsonNode)Random).ToArray());
                slots[slot] = said;
            }
            else
                In(section)[name] = said;
        }
        return file;
    }

    /// <summary>From the settings, or from the page's own file; what is not known is left out.</summary>
    /// <exception cref="JsonException">It is no such file.</exception>
    public static CustomSeed Read(string written)
    {
        var seed = new CustomSeed();
        if (string.IsNullOrWhiteSpace(written))
            return seed;
        using var file = JsonDocument.Parse(written);
        static string Plain(JsonElement e) => e.ValueKind switch
        {
            JsonValueKind.String => e.GetString(), JsonValueKind.True => "true", JsonValueKind.False => "false", JsonValueKind.Number => e.GetRawText(), _ => null,
        };
        IEnumerable<JsonProperty> In(string section) =>
            file.RootElement.ValueKind == JsonValueKind.Object && file.RootElement.TryGetProperty(Prefix + section, out var o) && o.ValueKind == JsonValueKind.Object ? o.EnumerateObject() : [];
        var places = Places.ToDictionary(p => Hash(p.Name), p => p.Name);
        foreach (var said in In("locations"))
            if (places.TryGetValue(said.Name, out var place) && Plain(said.Value) is { } item)
                seed.Put(place, item.EndsWith(":1") ? item[..^2] : item);
        foreach (var pack in In("prizepacks").Where(p => p.Value.ValueKind == JsonValueKind.Array))
            foreach (var (drop, slot) in pack.Value.EnumerateArray().Select((d, i) => (Plain(d), i)))
                if (seed._values.Option($"prizepacks.{pack.Name}.{slot}") is { } o && o.ChoiceOf(drop) != null)
                    seed.Set(o.Key, drop);
        foreach (string section in new[] { "equipment", "items", "drops", "settings", "glitches" })
            foreach (var said in In(section))
                if (seed._values.Option(section + "." + said.Name) is { } o && Plain(said.Value) is { } value)
                {
                    if (o.Kind == OptionKind.Range && long.TryParse(value, CultureInfo.InvariantCulture, out long n))
                        value = Written(Math.Clamp(n, o.Min, o.Max));
                    if (o.Read(value) != null)
                        seed._values[o.Key] = value;
                }
        return seed;
    }

    // ---- what the page asks for
    /// <summary>Adds to what the settings ask for what this does.</summary>
    public void AskWith(JsonObject request)
    {
        var whole = ToJson(true);
        JsonObject In(string section) => (JsonObject)whole[Prefix + section];
        var custom = new JsonObject();
        foreach (var (name, value) in In("settings").Concat(In("glitches")))
            custom[name] = value.DeepClone();
        custom["item"] = new JsonObject { ["count"] = In("items").DeepClone() };
        custom["drop"] = new JsonObject { ["count"] = In("drops").DeepClone() };
        (request["l"], request["eq"], request["drops"], request["custom"]) =
            (In("locations").DeepClone(), new JsonArray(Equipped().Select(e => (JsonNode)e).ToArray()), In("prizepacks").DeepClone(), custom);
    }

    private IEnumerable<string> Equipped()
    {
        string[] bows = { "", "SilverArrowUpgrade", "Bow", "BowAndSilverArrows" }, flutes = { "", "OcarinaInactive", "OcarinaActive" };
        string[] bottles = { "", "Bottle", "BottleWithRedPotion", "BottleWithGreenPotion", "BottleWithBluePotion", "BottleWithBee", "BottleWithGoldBee", "BottleWithFairy" };
        foreach (var o in Options.Where(o => o.Tab == Start))
        {
            string name = o.Key["equipment.".Length..];
            int n = _values[o.Key] switch { "true" => 1, "false" => 0, var said => Number(said) };
            if (n == 0)
                continue;
            if (name == "Rupees")
                foreach (var (item, worth) in new[] { ("ThreeHundredRupees", 300), ("OneHundredRupees", 100), ("FiftyRupees", 50), ("TwentyRupees", 20), ("FiveRupees", 5), ("OneRupee", 1) })
                    for (; n >= worth; n -= worth)
                        yield return item;
            else if (name == "Boomerang")
            {
                if (n >= 2) yield return "RedBoomerang";
                if (n != 2) yield return "Boomerang";
            }
            else if (name == "ProgressiveBow")
                yield return bows[n];
            else if (name == "Ocarina")
                yield return flutes[n];
            else if (name.StartsWith("Bottle"))
                yield return bottles[n];
            else
                for (int i = 0; i < n; i++)
                    yield return name;
        }
    }
}
