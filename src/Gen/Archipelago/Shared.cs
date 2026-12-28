// From Archipelago (BaseClasses.py, Fill.py, Main.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What players share, and what they put in its place themselves.</summary>
internal sealed partial class Multiworld
{
    private void AddShared(List<World> worlds)
    {
        var links = new List<(string Name, SortedDictionary<int, string> Players, HashSet<string> Pool, HashSet<string> Exclude, HashSet<string> Local,
            HashSet<string> NonLocal, int Replaced, bool SkipIfSolo)>();
        static int Rank(bool? replaced) => replaced switch { false => 0, true => 1, _ => 2 };
        for (int player = 1; player <= Players; player++)
            foreach (var link in worlds[player].Options.ItemLinks)
            {
                int at = links.FindIndex(l => l.Name == link.Name);
                if (at < 0)
                {
                    if (worlds.Exists(w => w?.Name == link.Name))
                        throw new Gen.FillException($"items cannot be shared under the name of a player ({link.Name})");
                    links.Add((link.Name, new() { [player] = link.Replacement }, [.. link.Pool], [.. link.Exclude], [.. link.Local], [.. link.NonLocal],
                        Rank(link.Replaced), link.SkipIfSolo));
                    continue;
                }
                var known = links[at];
                known.Players[player] = link.Replacement;
                known.Pool.IntersectWith(link.Pool);
                known.Exclude.UnionWith(link.Exclude);
                known.Local.IntersectWith(link.Local);
                known.NonLocal.IntersectWith(link.NonLocal);
                links[at] = known with { Replaced = Math.Min(known.Replaced, Rank(link.Replaced)) };
            }

        static HashSet<Thing> Things(IEnumerable<string> names) =>
            names.SelectMany(n => Items.Groups.TryGetValue(n, out var group) ? group : [Items.Plan(n).Kind]).ToHashSet();
        foreach (var link in links.Where(l => !l.SkipIfSolo || l.Players.Count > 1))
        {
            var (pool, local, nonLocal) = (Things(link.Pool), Things(link.Local), Things(link.NonLocal));
            pool.ExceptWith(Things(link.Exclude));
            local.IntersectWith(pool);
            nonLocal.IntersectWith(pool);
            var shared = new SharedItems { Pool = pool, Local = local, NonLocal = nonLocal, Replaced = link.Replaced switch { 0 => false, 1 => true, _ => null } };
            foreach (var (player, replacement) in link.Players)
            {
                shared.Players.Add(player);
                shared.Replacements[player] = replacement == null ? null : Items.Plan(replacement).Kind;
            }
            var options = new Wishes(Options.ArchipelagoOptions.List.Default) { Accessibility = "items" };
            worlds.Add(new World(this, worlds.Count, link.Name, options) { Shared = shared });
        }
    }

    /// <summary>What several have in their pools becomes one item for all of them; something else takes the places this leaves.</summary>
    private void LinkItems()
    {
        foreach (var world in Worlds.Skip(Players + 1))
        {
            var shared = world.Shared;
            var counts = shared.Players.ToDictionary(p => p, _ => new Dictionary<Thing, int>());
            var classes = new Dictionary<Thing, Class>();
            foreach (var item in ItemPool)
                if (counts.TryGetValue(item.Player, out var theirs) && shared.Pool.Contains(item.Kind))
                {
                    theirs[item.Kind] = theirs.GetValueOrDefault(item.Kind) + 1;
                    classes[item.Kind] = classes.GetValueOrDefault(item.Kind) | item.Class;
                }
            foreach (int player in counts.Where(c => c.Value.Count == 0).Select(c => c.Key).ToList())
            {
                shared.Players.Remove(player);
                counts.Remove(player);
            }
            if (counts.Count == 0)
                continue;
            var common = shared.Pool.Order().Select(t => (Thing: t, Count: counts.Values.Min(c => c.GetValueOrDefault(t)))).Where(c => c.Count > 0).ToList();
            foreach (int player in counts.Keys)
                counts[player] = common.ToDictionary(c => c.Thing, c => c.Count);

            var pool = new List<Item>();
            foreach (var (thing, count) in common)
                for (int i = 0; i < count; i++)
                {
                    var item = world.Item(thing);
                    item.Class |= classes[thing];
                    pool.Add(item);
                }
            var region = world.Add(new Region("Menu", RegionType.LightWorld, "ItemLink", world));
            foreach (var item in ItemPool.OrderBy(i => i.Advancement))
            {
                int count = counts.TryGetValue(item.Player, out var theirs) ? theirs.GetValueOrDefault(item.Kind) : 0;
                if (count == 0)
                {
                    pool.Add(item);
                    continue;
                }
                var (thing, group) = (item.Kind, world.Player);
                var place = world.Add(new Location($"Item Link: {item.Name} -> {Worlds[item.Player].Name} {count}", new Place(null), region)
                {
                    AccessRule = state => state.Has(group, thing, count),
                });
                place.PlaceLocked(item);
                theirs[thing] = count - 1;
            }

            int all = ItemPool.Count;
            ItemPool = pool;
            while (all > ItemPool.Count)
            {
                var more = new List<Item>();
                foreach (int player in shared.Players)
                {
                    var to = shared.Replaced == true ? world : Worlds[player];
                    more.Add(shared.Replacements[player] is { } thing ? to.Item(thing) : Archipelago.ItemPool.Filler(to));
                }
                Random.Shuffle(more);
                ItemPool.AddRange(more.Take(all - ItemPool.Count));
            }
        }
    }

    // ---- what stays in one's own world, or never is in it ----

    private void KeepLocal()
    {
        var forbidden = Worlds.Select(_ => Worlds.Select(_ => new HashSet<Thing>()).ToArray()).ToArray();   // [whose place][for whom]
        foreach (var world in PlayerWorlds)
        {
            for (int other = 1; other <= Players; other++)
                if (other != world.Player)
                    forbidden[other][world.Player].UnionWith(world.Options.LocalItems);
            forbidden[world.Player][world.Player].UnionWith(world.Options.NonLocalItems);
        }
        foreach (var world in Worlds.Skip(Players + 1))
            if (world.Shared.Players.Count < Players)
                for (int player = 1; player <= Players; player++)
                    forbidden[player][world.Player].UnionWith(world.Shared.Players.Contains(player) ? world.Shared.NonLocal : world.Shared.Local);
        foreach (var place in Locations())
        {
            var here = forbidden[place.Player];
            if (Array.Exists(here, f => f.Count > 0))
                Rules.AddItemRule(place, item => !here[item.Player].Contains(item.Kind));
        }
    }

    // ---- what the players place themselves ----

    private sealed record Block(int Player, PlannedItems Plan, List<int> Players, List<string> Items, List<Location> Places)
    {
        public int Least { get; set; }
        public int Most { get; set; }
        public int Count { get; set; }
    }

    private static void Failed(string what, bool? force)
    {
        if (force == true)
            throw new Gen.FillException(what);
    }

    private List<Block> PlannedBlocks()
    {
        var blocks = new List<Block>();
        foreach (var world in PlayerWorlds)
            foreach (var plan in world.Options.PlandoItems)
            {
                var to = plan.World;
                int Named(string name) => Array.FindIndex(Worlds, w => w != null && w.Player <= Players && w.Name == name);
                List<int> players;
                if (Players == 1 || to is { Other: false })
                    players = [world.Player];
                else if (to.Other == true)
                    players = Enumerable.Range(1, Players).Where(p => p != world.Player).ToList();
                else if (to.Any)
                    players = Enumerable.Range(1, Players).ToList();
                else if (to.Player is { } number)
                {
                    if (number < 1 || number > Players)
                    {
                        Failed($"no player is number {number}", plan.Force);
                        continue;
                    }
                    players = [number];
                }
                else
                {
                    players = to.Names.Select(Named).Where(p => p > 0).Distinct().Order().ToList();
                    if (to.Names.Any(n => Named(n) < 0))
                        Failed($"no player is called {to.Names.First(n => Named(n) < 0)}", plan.Force);
                    if (players.Count == 0)
                        continue;
                }

                var items = plan.Items.SelectMany(i => Enumerable.Repeat(i.Name, i.Count ?? ItemPool.Count(p => p.Player == world.Player && p.Name == i.Name))).ToList();
                var names = plan.Locations.SelectMany(l => l == "Everywhere" ? PlaceGroups.Everywhere
                    : PlaceGroups.All.TryGetValue(l, out var group) ? group : (IEnumerable<string>)[l]).ToHashSet();
                var places = InOrder(players.SelectMany(p => Worlds[p].Locations).Where(l => l.Item == null && names.Contains(l.Name)));
                int all = places.Count > 0 ? Math.Min(items.Count, places.Count) : items.Count;
                bool free = (plan.Least, plan.Most) is (null, null);
                int most = plan.Most ?? all;
                blocks.Add(new(world.Player, plan, players, items, places) { Least = free ? all : Math.Min(plan.Least ?? 0, most), Most = most });
            }
        return blocks;
    }

    private void PlacePlanned(List<Block> blocks)
    {
        if (blocks.Count > 0)
        {
            var state = State.Copy();
            state.Sweep();
            var free = UnfilledLocations().Select(l => (Place: l, Early: l.CanReach(state))).ToList();
            foreach (var block in blocks)
            {
                foreach (var (name, early) in ((string, bool)[])[("early_locations", true), ("non_early_locations", false)])
                    if (block.Plan.Locations.Contains(name))
                        foreach (int player in block.Players)
                            block.Places.AddRange(free.Where(f => f.Early == early && f.Place.Player == player).Select(f => f.Place));
                if (block.Most > block.Items.Count)
                {
                    Failed($"{block.Most} items to place, but only {block.Items.Count} given", block.Plan.Force);
                    (block.Least, block.Most) = (Math.Min(block.Least, block.Items.Count), block.Items.Count);
                }
                if (block.Places.Count > 0 && block.Most > block.Places.Count)
                {
                    Failed($"{block.Most} items to place, but only {block.Places.Count} places given", block.Plan.Force);
                    (block.Least, block.Most) = (Math.Min(block.Least, block.Places.Count), block.Places.Count);
                }
                block.Count = Random.Between(block.Least, block.Most);
            }
            blocks = blocks.FindAll(b => b.Count > 0);
        }

        Random.Shuffle(blocks);
        foreach (var block in blocks.OrderBy(b => (b.Places.Count > 0 ? b.Places.Count : Worlds[b.Player].Locations.Count(l => l.Item == null)) - b.Count).ToList())
        {
            var (world, plan) = (Worlds[block.Player], block.Plan);
            var items = new List<Item>();
            var instances = ItemPool.FindAll(i => i.Player == block.Player && block.Items.Contains(i.Name));
            foreach (string name in Random.Some(block.Items, block.Count))
            {
                var item = plan.FromPool ? instances.Find(i => i.Name == name) : null;
                if (item != null)
                {
                    ItemPool.RemoveAt(ItemPool.FindIndex(item.Is));
                    instances.RemoveAt(instances.FindIndex(item.Is));
                }
                items.Add(item ?? world.Item(Items.Plan(name).Kind));
            }
            bool real = items[0].Code != null;
            if (items.Exists(i => i.Code != null != real))
            {
                Failed("items and things that are only done cannot be placed together", plan.Force);
                continue;
            }
            var places = block.Places.FindAll(l => l.Item == null && !l.IsEvent == real);
            Random.Shuffle(places);
            int margin = items.Count - block.Least;
            Fill(AllState(), places, items, locks: true, partial: true);
            if (items.Count > margin)
                Failed($"{string.Join(", ", items)} could not be placed", plan.Force);
            if (plan.FromPool)
                ItemPool.AddRange(items.Where(i => i.Code != null));
        }
    }
}
