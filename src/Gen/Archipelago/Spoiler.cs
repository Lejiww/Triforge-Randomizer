// From Archipelago (BaseClasses.py, worlds/alttp/__init__.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Text;
using System.Text.Json;
using Randomizer.Options;

namespace Randomizer.Archipelago;

/// <summary>How much a seed's log tells.</summary>
internal enum Telling
{
    Nothing,
    /// <summary>The settings, what was drawn and where everything is.</summary>
    Places,
    /// <summary>And what to do, step by step.</summary>
    Playthrough,
    /// <summary>And how to go there.</summary>
    Paths,
}

/// <summary>A seed's log, the text Archipelago writes beside its seeds.</summary>
internal sealed class Spoiler(Multiworld all)
{
    public const string Version = "0.6.8";

    private readonly List<(string Name, List<(string Place, string Item)> Items)> _spheres = new();
    private readonly SortedDictionary<string, List<(string Region, string Exit)>> _paths = new(StringComparer.Ordinal);
    private List<Location> _unreached = new();

    /// <summary>What must be found, in its order: everything that is not needed was left out.</summary>
    public IReadOnlyList<(string Name, List<(string Place, string Item)> Items)> Spheres => _spheres;
    public IReadOnlyDictionary<string, List<(string Region, string Exit)>> Paths => _paths;

    private string Named(string name, int player) => all.Players == 1 ? name : $"{name} ({all.Worlds[player].Name})";
    private string Named(Location place) => Named(place.Name, place.Player);
    private string Named(Item item) => Named(item.Name, item.Player);

    // ---- what to do -------------------------------------------------------------------------------------------------

    public void Play(bool paths)
    {
        var left = all.Locations().Where(l => l.Advancement).ToList();
        var before = new List<State> { null };
        var spheres = new List<List<Location>>();
        var state = new State(all);
        while (left.Count > 0)
        {
            var sphere = Taken(left, state);
            spheres.Add(sphere);
            before.Add(state.Copy());
            if (sphere.Count == 0)
            {
                if (!all.Won(state))
                    throw new Gen.FillException("this seed could not be won");
                _unreached = left;
                break;
            }
        }

        // from the last to the first, what one can do without
        var needed = spheres.SelectMany(s => s).ToHashSet();
        for (int i = spheres.Count - 1; i >= 0; i--)
            spheres[i].RemoveAll(place =>
            {
                needed.Remove(place);
                if (all.CanBeWon(before[i], needed))
                    return true;
                needed.Add(place);
                return false;
            });
        var useless = new List<Item>();
        foreach (var had in all.Precollected)
            foreach (var item in had.Where(i => i.Advancement).ToList())
            {
                had.Remove(item);
                all.State.Remove(item);
                if (all.CanBeWon(all.State, needed))
                    useless.Add(item);
                else
                    all.PushPrecollected(item);
            }

        // what is left may be done in another order
        state = new State(all);
        if (paths)
            state.Path = new();
        _spheres.Add(("0", all.Precollected.SelectMany(p => p).Where(i => i.Advancement).Select(Named).Order(StringComparer.Ordinal).Select(i => ((string)null, i)).ToList()));
        left = InOrder(needed);
        for (int number = 1; left.Count > 0; number++)
        {
            var sphere = Taken(left, state);
            if (sphere.Count == 0)
                throw new Gen.FillException("this seed could not be won");
            _spheres.Add((number.ToString(), sphere.Select(l => (Named(l), Named(l.Item))).ToList()));
        }
        if (paths)
            FindPaths(state, needed);
        foreach (var item in useless)
            all.PushPrecollected(item);
    }

    private static List<Location> InOrder(IEnumerable<Location> places) => places.OrderBy(l => l.Player).ThenBy(l => l.Name, StringComparer.Ordinal).ToList();

    // all that can be had now
    private static List<Location> Taken(List<Location> left, State state)
    {
        var sphere = left.FindAll(l => l.CanReach(state));
        foreach (var place in sphere)
            state.Collect(place.Item, place);
        left.RemoveAll(sphere.Contains);
        return sphere;
    }

    private void FindPaths(State state, IEnumerable<Location> places)
    {
        List<(string, string)> To(Region region)
        {
            var names = new List<string>();
            for (var step = state.Path.GetValueOrDefault(region) ?? new(Named(region.Name, region.Player), null); step != null; step = step.Before)
                names.Add(step.Name);
            names.Reverse();
            return names.Chunk(2).Select(c => (c[0], c.ElementAtOrDefault(1))).ToList();
        }
        foreach (var player in places.GroupBy(l => l.Player).Where(g => all.Worlds[g.Key].Shared == null).OrderBy(g => g.Key))
        {
            foreach (var place in player)
                _paths[Named(place)] = To(place.ParentRegion);
            if (!_paths.Values.Any(p => p.Any(s => s.Exit == "Pyramid Fairy")))
                continue;
            // (one comes there with the big bomb)
            var shop = all.Worlds[player.Key].Region(all.Worlds[player.Key].Options.Mode == "inverted" ? "Inverted Big Bomb Shop" : "Big Bomb Shop");
            _paths[Named(shop.Name, shop.Player)] = To(shop);
        }
    }

    // ---- the text ---------------------------------------------------------------------------------------------------

    public string Text()
    {
        var text = new StringBuilder();
        void Line(string line) => text.Append(line).Append('\n');
        int Count(IEnumerable<Location> places) => places.Count(l => !l.IsEvent);
        Line($"Archipelago Version {Version}  -  Seed: {all.Seed}\n");
        Line("Filling Algorithm:               balanced");
        Line($"Players:                         {all.Players}");
        if (all.Players > 1)
            Line($"Total Location Count:            {Count(all.Locations())}");
        Line("Plando Options:                  items, connections, texts, bosses");
        foreach (var world in all.PlayerWorlds)
        {
            if (all.Players > 1)
                Line($"\nPlayer {world.Player}: {world.Name}");
            Line("Game:                            A Link to the Past");
            Line($"Location Count:                  {Count(world.Locations)}");
            foreach (string key in ArchipelagoOptions.SpoilerOrder)
                Line($"{world.Options.All.Option(key).Name + ":",-33}{Shown(world.Options, key)}");
        }
        var doors = all.Doors.Select(d => (all.Players > 1 ? all.Worlds[d.Player].Name + ": " : "")
            + $"{d.Entrance} {d.Direction switch { "both" => "<=>", "exit" => "<=", _ => "=>" }} {d.Exit}").ToList();
        if (doors.Count > 0)
            text.Append("\n\nEntrances:\n\n").AppendJoin('\n', doors);
        foreach (var world in all.PlayerWorlds)
            Drawn(text, world);

        var first = all.Precollected.SelectMany(p => p).Select(Named).ToList();
        if (first.Count > 0)
            text.Append("\n\nStarting Items:\n\n").AppendJoin('\n', first);
        text.Append("\n\nLocations:\n\n").AppendJoin('\n', all.Locations().Select(l => $"{Named(l)}: {(l.Item is { } item ? Named(item) : "Nothing")}"));
        text.Append("\n\nPlaythrough:\n\n").AppendJoin('\n', _spheres.Select(s =>
            $"{s.Name}: {{\n{string.Join('\n', s.Items.Select(i => i.Place == null ? $"  {i.Item}" : $"  {i.Place}: {i.Item}"))}\n}}"));
        if (_unreached.Count > 0)
            text.Append("\n\nUnreachable Progression Items:\n\n").AppendJoin('\n', InOrder(_unreached).Select(l => $"{Named(l.Item)}: {Named(l)}"));
        if (_paths.Count > 0)
            text.Append("\n\nPaths:\n\n").AppendJoin('\n', _paths.Select(p =>
                $"{p.Key}\n        {string.Join("\n   =>   ", p.Value.Select(s => s.Exit == null ? s.Region : $"{s.Region} -> {s.Exit}"))}"));
        return text.ToString();
    }

    // what is this world's own: the medallions, the bottles, the bosses, the shops
    private void Drawn(StringBuilder text, World world)
    {
        text.Append($"\n\nMedallions:\n\nMisery Mire ({world.Name}): {world.Medallions.Mire}\nTurtle Rock ({world.Name}): {world.Medallions.TurtleRock}");
        text.Append($"\n\nFairy Fountain Bottle Fill:\n\nPyramid Fairy ({world.Name}): {Items.Name(world.PyramidBottle)}\nWaterfall Fairy ({world.Name}): {Items.Name(world.WaterfallBottle)}");
        if (world.Options.BossShuffle != "none")
        {
            var tower = world.Dungeons[world.Options.Mode == "inverted" ? "Inverted Ganons Tower" : "Ganons Tower"].Bosses;
            string In(string dungeon) => $"{dungeon.Replace(" of ", " Of ")}: {world.Dungeons[dungeon].Boss.Name}";
            text.Append($"\n\nBosses{(all.Players > 1 ? $" ({world.Name})" : "")}:\n    ").AppendJoin("\n    ", In("Eastern Palace"), In("Desert Palace"), In("Tower of Hera"), "Hyrule Castle: Agahnim",
                In("Palace of Darkness"), In("Swamp Palace"), In("Skull Woods"), In("Thieves Town"), In("Ice Palace"), In("Misery Mire"), In("Turtle Rock"), "Ganons Tower: Agahnim 2", "Ganon: Ganon",
                $"Ganons Tower Basement: {tower["bottom"].Name}", $"Ganons Tower Middle: {tower["middle"].Name}", $"Ganons Tower Top: {tower["top"].Name}");
        }
        var shops = world.Shops.Where(s => s.Custom).ToList();
        if (shops.Count > 0)
            text.Append("\n\nShops:\n\n");
        foreach (var shop in shops)
            text.Append($"{Named(shop.Region.Name, shop.Region.Player)} [{(shop.Type == ShopType.TakeAny ? "Take Any" : "Shop")}]\n    ")
                .AppendJoin("\n    ", shop.Wares.Where(w => w != null).Select(w => Sold(w.Item, w.Price, w.PriceType) + (w.Max == 0 ? "" : $" x {w.Max}"
                    + (w.Replacement is { } then ? ", " + Sold(then, w.ReplacementPrice, w.ReplacementPriceType) : "")))).Append('\n');
    }

    private static string Sold(Thing item, int price, PriceType type) => $"{Items.Name(item)} - {(type is PriceType.Hearts or PriceType.Magic ? price / 8 : price)} {type}";

    // ---- a setting, as Archipelago shows it

    private static string Shown(Wishes wishes, string key)
    {
        string said = key switch
        {
            "accessibility" => wishes.Accessibility, "progression_balancing" => wishes.ProgressionBalancing.ToString(), _ => wishes.All[key],
        };
        IEnumerable<string> Sorted(IEnumerable<string> names) => names.Distinct().Order(StringComparer.Ordinal);
        var option = wishes.All.Option(key);
        switch (key)
        {
            case "local_items": return string.Join(", ", Sorted(wishes.LocalItems.Select(Items.Name)));
            case "non_local_items": return string.Join(", ", Sorted(wishes.NonLocalItems.Select(Items.Name)));
            case "start_hints": return string.Join(", ", Sorted(wishes.StartHints.Select(Items.Name)));
            case "exclude_locations": return string.Join(", ", Sorted(wishes.ExcludeLocations));
            case "priority_locations": return string.Join(", ", Sorted(wishes.PriorityLocations));
            case "start_location_hints": return string.Join(", ", Sorted(wishes.StartLocationHints));
            case "plando_connections":
                return string.Join(", ", wishes.PlandoConnections.Select(c => $"{c.Entrance} {c.Direction switch { "both" => "<=>", "exit" => "<=", _ => "=>" }} {c.Exit}"));
            case "plando_texts": return Python(wishes.PlandoTexts.ToDictionary(t => t.At, t => string.Join(' ', t.Lines)));
        }
        if (option.Kind == OptionKind.List)
        {
            using var json = JsonDocument.Parse(said.Length == 0 ? "[]" : said);
            var root = json.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
                return string.Join(", ", root.EnumerateObject().Select(o => $"{o.Name}: {Python(o.Value)}"));
            if (key == "plando_items")
                return string.Join(", ", root.EnumerateArray().Select(i => $"({Python(i.GetProperty("items"))}: {(i.TryGetProperty("locations", out var at) ? Python(at) : "[]")})"));
            return string.Join(", ", root.EnumerateArray().Select(x => Python(x)));
        }
        if (option.Kind != OptionKind.Choice || option.ChoiceOf(said) == null)
            return said;
        return said switch { "true" => "Yes", "false" => "No", _ => Title(said) };
    }

    private static string Title(string key) => string.Join(' ', key.Split('_').Where(w => w.Length > 0).Select(w => char.ToUpperInvariant(w[0]) + w[1..]));

    // (Archipelago writes some of them as its own language does)
    private static string Python(object value) => value switch
    {
        JsonElement { ValueKind: JsonValueKind.String } s => Python(s.GetString()),
        JsonElement { ValueKind: JsonValueKind.Array } a => $"[{string.Join(", ", a.EnumerateArray().Select(x => Python(x)))}]",
        JsonElement { ValueKind: JsonValueKind.Object } o => $"{{{string.Join(", ", o.EnumerateObject().Select(x => $"{Python(x.Name)}: {Python(x.Value)}"))}}}",
        JsonElement { ValueKind: JsonValueKind.True } => "True", JsonElement { ValueKind: JsonValueKind.False } => "False", JsonElement { ValueKind: JsonValueKind.Null } or null => "None",
        Dictionary<string, string> d => $"{{{string.Join(", ", d.Select(x => $"{Python(x.Key)}: {Python(x.Value)}"))}}}",
        string text => text.Contains('\'') && !text.Contains('"') ? $"\"{Escaped(text)}\"" : $"'{Escaped(text).Replace("'", "\\'")}'",
        _ => value.ToString(),
    };

    private static string Escaped(string text) => text.Replace("\\", "\\\\").Replace("\n", "\\n");
}
