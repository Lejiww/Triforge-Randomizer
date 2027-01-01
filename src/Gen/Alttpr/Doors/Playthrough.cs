// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr.Doors;

/// <summary>What must be taken to win, in the order it can be, and the way to each.</summary>
internal sealed class Playthrough
{
    private readonly World _world;
    private readonly List<List<Location>> _spheres = new();
    private readonly State _state;

    public Playthrough(World world)
    {
        _world = Copy(world);
        if (_world.Accessibility == "none" && !_world.CanBeatGame())
            throw new Gen.FillException("it cannot be won");

        var left = _world.FilledLocations().Where(l => l.Item.Advancement).ToList();
        var before = new List<State> { null };
        var state = new State(_world);
        while (left.Count > 0)
        {
            var sphere = Sphere(state, left);
            _spheres.Add(sphere);
            before.Add(state.Copy());
            if (sphere.Count > 0)
                continue;
            if (_world.Accessibility != "none")
                throw new Gen.FillException("not all that opens the way can be reached");
            break;
        }

        // the last first: what can be taken away and the game still be won
        for (int i = _spheres.Count - 1; i >= 0; i--)
            _spheres[i].RemoveAll(location =>
            {
                var item = location.Item;
                location.Item = null;
                if (_world.CanBeatGame(before[i]))
                    return true;
                location.Item = item;
                return false;
            });

        // (what is left may ask for something of a later sphere: put in order again)
        left = _spheres.SelectMany(s => s).ToList();
        _spheres.Clear();
        _state = new State(_world) { Path = new() };
        while (left.Count > 0)
        {
            var sphere = Sphere(_state, left);
            _spheres.Add(sphere);
            if (sphere.Count == 0)
                throw new Gen.FillException("not all that is needed can be reached");
        }
    }

    private List<Location> Sphere(State state, List<Location> left)
    {
        if (!_world.Keysanity)
            state.SweepForEvents(true);
        var sphere = left.Where(l => l.CanReach(state)).ToList();
        foreach (var location in sphere)
        {
            left.Remove(location);
            state.Collect(location.Item, true, location);
        }
        return sphere;
    }

    public (JsonObject Playthrough, JsonObject Paths) Told()
    {
        var (all, paths) = (new JsonObject(), new JsonObject());
        for (int i = 0; i < _spheres.Count; i++)
        {
            var sphere = new JsonObject();
            foreach (var location in _spheres[i])
                sphere[location.Name] = location.Item.Name;
            all[$"{i + 1}"] = sphere;
        }
        bool bomb = false;
        foreach (var location in _spheres.SelectMany(s => s))
            paths[location.Name] = Way(location.ParentRegion);
        if (bomb)
        {
            var shop = _world.Region(_world.Mode == "inverted" ? "Inverted Big Bomb Shop" : "Big Bomb Shop");
            paths[shop.Name] = Way(shop);
        }
        return (all, paths);

        // from the first region to that one, the way out of each
        JsonArray Way(Region region)
        {
            var names = new List<string>();
            for (var step = _state.Path.GetValueOrDefault(region) ?? new(region.Name, null); step != null; step = step.Before)
                names.Add(step.Name);
            names.Reverse();
            var way = new JsonArray();
            for (int i = 0; i < names.Count; i += 2)
            {
                string exit = i + 1 < names.Count ? names[i + 1] : null;
                bomb |= exit == "Pyramid Fairy";
                way.Add(new JsonArray(names[i], exit));
            }
            return way;
        }
    }

    /// <summary>The same world: what it holds can be taken away from this one.</summary>
    private static World Copy(World from)
    {
        var world = new World(from.Wishes)
        {
            Medallions = from.Medallions, SwampPatchRequired = from.SwampPatchRequired, TreasureHuntCount = from.TreasureHuntCount,
            CanAccessTrockEyebridge = from.CanAccessTrockEyebridge, CanAccessTrockFront = from.CanAccessTrockFront,
            CanAccessTrockBigChest = from.CanAccessTrockBigChest, CanAccessTrockMiddle = from.CanAccessTrockMiddle,
        };
        foreach (var region in from.DynamicRegions)
        {
            var other = new Region(region.Name, region.Type, region.Hint);
            world.Add(other);
            if (region.Shop != null)
                world.Add(region.Shop.In(other));
        }
        foreach (var location in from.DynamicLocations)
            world.Add(location.In(world.Region(location.ParentRegion.Name)));
        foreach (var (dungeon, other) in from.Dungeons.Zip(world.Dungeons))
        {
            other.Boss = dungeon.Boss;
            foreach (var (level, boss) in dungeon.Bosses)
                other.Bosses[level] = boss;
        }
        foreach (var shop in from.Shops)
        {
            var other = world.Region(shop.Region.Name).Shop;
            (other.Active, other.Wares) = (shop.Active, shop.Wares.ToArray());
        }
        foreach (var region in from.Regions)
        {
            var other = world.Region(region.Name);
            (other.IsLightWorld, other.IsDarkWorld) = (region.IsLightWorld, region.IsDarkWorld);
            foreach (var entrance in region.Entrances)
                if (world.Entrance(entrance.Name) is var way && way.ConnectedRegion != other)
                    way.Connect(other, target: entrance.Target);
        }
        foreach (var location in from.GetLocations())
        {
            var other = world.Location(location.Name);
            if (location.Item != null)
                other.Item = new Item(location.Item);
            other.Event |= location.Event;
        }
        world.PrecollectedItems.AddRange(from.PrecollectedItems);
        new Rules(world).Set();
        return world;
    }
}
