// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>What each place and each way asks.</summary>
internal sealed partial class Rules(World world)
{
    public void Set()
    {
        if (world.Mode != "inverted")
            GlobalRules();
        if (world.Mode == "standard")
            StandardRules();
        else
            OpenRules();
        if (world.Mode == "inverted")
            InvertedRules();
        NoGlitchesRules();
        if (world.Goal == "dungeons")
            AddRule(world.Location("Ganon"), state => state.ReachesLocation("Master Sword Pedestal") && state.Has("Beat Agahnim 1") && state.Has("Beat Agahnim 2")
                && state.HasCrystals(7));
        else if (world.Goal == "ganon")
            AddRule(world.Location("Ganon"), state => state.Has("Beat Agahnim 2"));
        if (world.Mode != "inverted")
            SetBigBombRules();
        else
            SetInvertedBigBombRules();
        // (the swamp's palace and its dam where they were: the water rises through the mirror)
        if (!world.SwampPatchRequired)
            AddRule(world.Entrance("Swamp Palace Moat"), state => state.HasMirror());
        if (world.Mode != "inverted")
            SetBunnyRules(s_bunnyImpassableCaves, s_bunnyAccessibleLocations, r => r.IsLightWorld, r => r.IsDarkWorld);
        else
            SetBunnyRules(s_invertedBunnyImpassableCaves, s_invertedBunnyAccessibleLocations, r => r.IsDarkWorld, r => r.IsLightWorld);
        Pots.AskKeys(world);
    }

    private static void SetRule(Location spot, Func<State, bool> rule) => spot.AccessRule = rule;
    private static void SetRule(Entrance spot, Func<State, bool> rule) => spot.AccessRule = rule;
    private static void SetAlwaysAllow(Location spot, Func<State, Item, bool> rule) => spot.AlwaysAllow = rule;

    /// <summary>Who holds the dungeon must be beaten: whoever it is by then.</summary>
    private static void SetDefeatDungeonBossRule(Location spot) => spot.AccessRule = state => Bosses.CanDefeat(spot.ParentRegion.Dungeon.Boss, state);

    private static void AddRule(Location spot, Func<State, bool> rule, string combine = "and") => spot.AccessRule = Both(spot.AccessRule, rule, combine);
    private static void AddRule(Entrance spot, Func<State, bool> rule, string combine = "and") => spot.AccessRule = Both(spot.AccessRule, rule, combine);

    private static Func<State, bool> Both(Func<State, bool> old, Func<State, bool> rule, string combine) =>
        combine == "or" ? state => rule(state) || old(state) : state => rule(state) && old(state);

    private static void AddLampRequirement(Location spot) => AddRule(spot, state => state.Has("Lamp"));
    private static void AddLampRequirement(Entrance spot) => AddRule(spot, state => state.Has("Lamp"));

    private static void ForbidItem(Location spot, string name) => AddItemRule(spot, item => item.Name != name);

    private static void AddItemRule(Location spot, Func<Item, bool> rule)
    {
        var old = spot.ItemRule;
        spot.ItemRule = item => rule(item) && old(item);
    }

    private bool ItemInLocations(State state, string item, IEnumerable<string> locations) => locations.Any(l => Holds(l, item));

    // (what no one has seen there may be it, at best)
    private bool Holds(string location, params string[] items) => world.Location(location).Item is { } item ? items.Contains(item.Name) : world.Guess == Archipelago.Guess.Best;

    /// <summary>In the world where one is a rabbit: the pearl, or a way there from the other world alone.</summary>
    private void SetBunnyRules(string[] impassable, string[] allowed, Func<Region, bool> safe, Func<Region, bool> changing)
    {
        if (world.Guess != Archipelago.Guess.None)
            _before = world.Regions.SelectMany(r => r.Exits).ToDictionary(e => e, e => e.AccessRule);
        foreach (var region in impassable.Select(world.Region))
            if (changing(region))
            {
                var rule = RuleToAdd(region);
                foreach (var exit in region.Exits)
                    AddRule(exit, rule);
            }
        var shop = world.Region("Light World Death Mountain Shop");
        if (changing(shop))
            AddRule(shop.Entrances[0], RuleToAdd(shop));
        foreach (var location in world.GetLocations())
            if (changing(location.ParentRegion) && !allowed.Contains(location.Name))
                AddRule(location, RuleToAdd(location.ParentRegion));

        Func<State, bool> RuleToAdd(Region region)
        {
            if (!safe(region))
                return state => state.HasPearl();
            if (world.Guess != Archipelago.Guess.None)
                return EveryWay(region, safe, changing);
            // (in both worlds: every way there from the safe one alone will do too)
            var ways = new List<(Entrance From, Func<State, bool>[] Path)>();
            var seen = new HashSet<Region> { region };
            var queue = new Queue<(Region Region, Func<State, bool>[] Path)>();
            queue.Enqueue((region, []));
            while (queue.TryDequeue(out var current))
                foreach (var entrance in current.Region.Entrances)
                {
                    var before = entrance.ParentRegion;
                    if (!seen.Add(before) || !safe(before))
                        continue;
                    Func<State, bool>[] path = [.. current.Path, entrance.AccessRule];
                    if (changing(before))
                        queue.Enqueue((before, path));
                    else
                        ways.Add((entrance, path));
                }
            return state => state.HasPearl() || ways.Exists(w => w.From.CanReach(state) && Array.TrueForAll(w.Path, rule => rule(state)));
        }
    }
}
