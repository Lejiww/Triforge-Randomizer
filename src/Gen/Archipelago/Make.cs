// From Archipelago (BaseClasses.py, Fill.py, Main.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Numerics;

namespace Randomizer.Archipelago;

/// <summary>A seed from beginning to end, in the order Archipelago makes it.</summary>
internal sealed partial class Multiworld
{
    /// <summary>What was not done as asked, in words for the player.</summary>
    public List<string> Warnings { get; } = new();

    /// <param name="progress">Told after each step: which one, and how much of the whole is done.</param>
    public void Make(Action<string, double> progress = null)
    {
        var worlds = PlayerWorlds.ToList();
        var doors = new Dictionary<string, BigInteger>();
        foreach (var world in worlds)
            WorldMaker.Prepare(world, doors);
        foreach (var world in worlds)
        {
            var options = world.Options;
            foreach (var (thing, count) in options.StartInventory.Concat(options.StartInventoryFromPool))
                for (int i = 0; i < count; i++)
                    PushPrecollected(world.Item(thing));
            // (what is asked both ways stays at home)
            options.NonLocalItems.ExceptWith(options.LocalItems);
            options.NonLocalItems.ExceptWith(LocalEarly[world.Player].Keys);
        }
        if (Players == 1)
        {
            worlds[0].Options.NonLocalItems.Clear();
            worlds[0].Options.LocalItems.Clear();
        }
        progress?.Invoke("settings", 0.05);
        foreach (var world in worlds)
            WorldMaker.MakeRegions(world);
        progress?.Invoke("regions", 0.08);
        foreach (var world in worlds)
            new ItemPool(world).Make();
        progress?.Invoke("items", 0.1);
        foreach (var world in worlds)
            new Rules(world).SetAll();
        progress?.Invoke("rules", 0.15);

        foreach (var world in worlds)
        {
            foreach (string name in world.Options.ExcludeLocations)
                if (world.TryLocation(name, out var place))
                {
                    if (place.Advancement)
                        Warnings.Add($"{name} cannot be left out: something needed is there");
                    else
                        place.Progress = Progress.Excluded;
                }
            world.Options.PriorityLocations.ExceptWith(world.Options.ExcludeLocations);
            foreach (string name in world.Options.PriorityLocations.ToList())
                if (!world.TryLocation(name, out var place))
                    continue;
                else if (place.Progress != Progress.Excluded)
                    place.Progress = Progress.Priority;
                else
                {
                    Warnings.Add($"{name} cannot be made to hold something needed: this world leaves it out");
                    world.Options.PriorityLocations.Remove(name);
                }
        }
        if (Players > 1)
            KeepLocal();
        var blocks = PlannedBlocks();
        TakeStartItemsOut();
        LinkItems();
        PlacePlanned(blocks);
        foreach (var world in worlds)
            WorldMaker.PlacePrizes(world);
        WorldMaker.PlaceDungeonItems(this);
        progress?.Invoke("dungeons", 0.35);
        Distribute();
        progress?.Invoke("places", 0.7);
        if (Players > 1)
            Balance();
        progress?.Invoke("balance", 0.85);
        KeepPromises();
        Shops.Push(this);
        progress?.Invoke("shops", 0.9);
    }

    /// <summary>Everyone can win, and go everywhere their settings say one can.</summary>
    private void KeepPromises()
    {
        string Asked(int player) => Worlds[player].Shared == null ? Worlds[player].Options.Accessibility : "items";
        bool Needed(Location place) => Asked(place.Player) == "full" || place.Item != null && Asked(place.Item.Player) != "minimal";
        var left = Locations().Where(l => l.Advancement || Asked(l.Player) == "full").ToList();
        var state = new State(this);
        bool won = false;
        while (left.Count > 0)
        {
            var sphere = left.FindAll(l => l.CanReach(state));
            if (sphere.Count == 0)
                throw new Gen.FillException(won || Won(state) ? $"{left[0].Name} could not be reached" : "this seed could not be won");
            left.RemoveAll(sphere.Contains);
            foreach (var place in sphere.Where(l => l.Item != null))
                state.Collect(place.Item, place);
            won |= Won(state);
            if (won && !left.Exists(Needed))
                return;
        }
        if (!CanBeWon())
            throw new Gen.FillException("this seed could not be won");
    }

    /// <summary>What one starts with was in the pool: something else takes its place.</summary>
    private void TakeStartItemsOut()
    {
        var taken = PlayerWorlds.ToDictionary(w => w.Player, w => w.Options.StartInventoryFromPool.GroupBy(i => i.Thing).ToDictionary(g => g.Key, g => g.Sum(i => i.Count)));
        if (taken.Values.All(t => t.Count == 0))
            return;
        var pool = new List<Item>();
        var gone = new int[Worlds.Length];
        foreach (var item in ItemPool)
            if (taken.TryGetValue(item.Player, out var theirs) && theirs.GetValueOrDefault(item.Kind) > 0)
            {
                theirs[item.Kind]--;
                gone[item.Player]++;
            }
            else
                pool.Add(item);
        foreach (var world in PlayerWorlds)
            for (int i = 0; i < gone[world.Player]; i++)
                pool.Add(Archipelago.ItemPool.Filler(world));
        ItemPool = pool;
    }
}
