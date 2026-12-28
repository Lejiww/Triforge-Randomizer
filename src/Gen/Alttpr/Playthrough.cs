// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr;

/// <summary>The spoiler's playthrough: the items the seed is finished with, round by round.</summary>
internal static class Playthrough
{
    private static readonly Id[] s_junk =
    [
        Id.BlueShield, Id.Boomerang, Id.MirrorShield, Id.RedBoomerang, Id.RedShield, Id.BombUpgrade5, Id.BombUpgrade10, Id.BombUpgrade50,
        Id.ArrowUpgrade5, Id.ArrowUpgrade10, Id.ArrowUpgrade70, Id.RedPotion, Id.Bee, Id.TenArrows, Id.Bomb, Id.ThreeBombs, Id.OneRupee,
        Id.FiveRupees, Id.TwentyRupees, Id.FiftyRupees, Id.OneHundredRupees, Id.ThreeHundredRupees, Id.Heart, Id.Rupoor,
    ];

    public static JsonObject Of(World world)
    {
        var shadow = world.Copy();
        foreach (var place in shadow.Locations.List)
            if (place.HasItem() && s_junk.Contains(place.Item.Id))
                place.SetItem(null);
        var spheres = Spheres(shadow);
        var collectable = spheres.SelectMany(s => s).ToList();
        var theirs = new Dictionary<string, Item>();
        foreach (var place in world.Collectable)
            theirs[place.Name] = place.Item;
        Items Held() => new(collectable.Where(l => l.HasItem()).Select(l => l.Item));
        void PutBack(Location place) => place.SetItem(theirs[place.Name]);

        // From the last round to the first, each item is taken out: it stays when the game cannot be finished without it,
        // or when a needed one of a later round cannot be reached.
        var needed = new List<Location>();
        var bySphere = new List<(int Sphere, List<Location> Places)>();
        void Keep(Location place, int sphere)
        {
            PutBack(place);
            needed.Add(place);
            int at = bySphere.FindIndex(s => s.Sphere == sphere);
            if (at < 0)
                bySphere.Add((sphere, [place]));
            else
                bySphere[at].Places.Add(place);
        }
        for (int sphere = spheres.Count - 1; sphere > 0; sphere--)
            foreach (var place in spheres[sphere])
            {
                var pulled = place.Item;
                if (pulled is null)
                    continue;
                place.SetItem(null);
                if (!world.On("region.wildMaps") && pulled.Is(Kind.Map) || !world.On("region.wildCompasses") && pulled.Is(Kind.Compass) || s_junk.Contains(pulled.Id))
                    continue;
                if (!shadow.Wins(Held()))
                {
                    Keep(place, sphere);
                    continue;
                }
                foreach (int check in bySphere.Select(s => s.Sphere).Reverse().ToList())
                {
                    if (check == sphere || needed.Contains(place))
                        continue;
                    foreach (var (_, places) in bySphere.Where(s => s.Sphere >= check))
                        foreach (var later in places)
                            later.SetItem(null);
                    var held = Held();
                    foreach (var later in bySphere.Find(s => s.Sphere == check).Places)
                        if (!later.CanAccess(held, world.Locations))
                        {
                            Keep(place, sphere);
                            break;
                        }
                    foreach (var later in needed)
                        PutBack(later);
                }
            }

        // The rounds, with what is left.
        var items = new Items(shadow.Equipped);
        var taken = new HashSet<Location>();
        var rounds = new List<List<Location>>();
        for (bool found = true; found;)
        {
            if (rounds.Count == 0 || rounds[^1].Count > 0)
                rounds.Add(new());
            var reached = shadow.Collectable.FindAll(l => l.HasItem() && !taken.Contains(l) && l.CanAccess(items, world.Locations));
            found = reached.Count > 0;
            foreach (var place in reached)
            {
                taken.Add(place);
                var item = place.Item;
                items.Add(item);
                if (!((world.On("rom.genericKeys") || !world.On("region.wildKeys")) && item.Is(Kind.Key) || item.Is(Kind.Map) || item.Is(Kind.Compass) || item.Id == Id.RescueZelda))
                    rounds[^1].Add(place);
            }
        }

        var result = new JsonObject { ["longest_item_chain"] = rounds.Count };
        int chain = rounds.Count, visited = 0;
        var equipped = new JsonObject();
        foreach (var item in shadow.Equipped)
            if (item.Kind is not (Kind.ArrowUpgrade or Kind.BombUpgrade or Kind.Health or Kind.Event))
                equipped[$"Equipment Slot {equipped.Count + 1}"] = Spoiler.Name(item);
        if (equipped.Count > 0)
        {
            result["0"] = new JsonObject { ["Equipped"] = equipped };
            visited++;
        }
        for (int i = 0; i < rounds.Count; i++)
        {
            var round = rounds[i].FindAll(l => l.Spot != Spot.Trade);
            if (round.Count == 0)
            {
                chain--;
                continue;
            }
            var regions = new JsonObject();
            foreach (var place in round)
            {
                if (regions[place.Region.Name] is not JsonObject region)
                    regions[place.Region.Name] = region = new JsonObject();
                region[Spoiler.Name(place)] = Spoiler.Name(place.Item);
            }
            result[(i + 1).ToString()] = regions;
            visited += regions.Count;
        }
        result["longest_item_chain"] = chain;
        result["regions_visited"] = visited;
        return result;
    }

    // What can be reached with what the round before gave; the first: what the player starts with.
    private static List<List<Location>> Spheres(World world)
    {
        var items = new Items(world.Equipped);
        var nowhere = new Region(world);
        var spheres = new List<List<Location>> { world.Equipped.Select((item, i) => new Location(Spot.Plain, $"Equipment Slot {i + 1}", nowhere).SetItem(item)).ToList() };
        var found = new HashSet<Location>();
        List<Location> reached;
        do
        {
            reached = world.Collectable.FindAll(l => l.HasItem() && !found.Contains(l) && l.CanAccess(items));
            spheres.Add(reached);
            foreach (var place in reached)
            {
                found.Add(place);
                items.Add(place.Item);
            }
        } while (reached.Count > 0);
        return spheres;
    }
}
