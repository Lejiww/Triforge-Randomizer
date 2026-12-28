// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>
/// Puts the items in the places so that the seed can be finished: each in turn, where it can be reached with all those
/// not placed yet; what nothing depends on goes last, anywhere.
/// </summary>
internal sealed class Filler(World world)
{
    private Dice Dice => world.Dice;

    public void Fill(List<Item> dungeon, List<Item> required, List<Item> nice, List<Item> extra)
    {
        var places = Dice.Some(world.EmptyLocations(), int.MaxValue);
        Place(dungeon, places, new Items(required.Concat(nice)));

        // (Ganon's Tower opens late: the more crystals it asks, the more junk it takes)
        var (least, most) = JunkInTower();
        var tower = Dice.Some(world.GetRegion("Ganons Tower").Locations.List.Where(l => !l.HasItem()), Dice.Between(least, most));
        extra = Dice.Shuffle(extra);
        int junk = Math.Min(tower.Count, extra.Count);
        Drop(extra.GetRange(0, junk), tower);
        extra.RemoveRange(0, junk);

        places = Empty(places);
        places.Reverse();
        Place(Dice.Shuffle(required), places, new Items());
        places = Dice.Some(Empty(places), int.MaxValue);
        Drop(Dice.Shuffle(nice), places);
        Drop(Dice.Shuffle(extra), Empty(places));
    }

    private static List<Location> Empty(List<Location> places) => places.FindAll(l => !l.HasItem());

    private (int, int) JunkInTower()
    {
        string logic = world.Text("logic"), goal = world.Text("goal");
        if (logic == "NoLogic" || !world.IsInverted && logic is "OverworldGlitches" or "HybridMajorGlitches" or "MajorGlitches")
            return (0, 0);
        int crystals = world.Number("crystals.tower", 0);
        return (goal is "triforce-hunt" or "pedestal" ? 15 * crystals / 7 : 0, (goal is "triforce-hunt" or "pedestal" ? 25 : 15) * crystals / 7);
    }

    private void Place(List<Item> items, List<Location> places, Items alsoHeld)
    {
        int free = places.Count(l => !l.HasItem());
        if (items.Count > free)
            throw new Gen.FillException($"{items.Count} items for {free} places");
        var left = new Items(items);
        foreach (var item in items)
        {
            var held = left.Remove(item.Id).Merge(alsoHeld);
            world.ResetCollected();
            var assumed = held.Merge(world.Equipped);
            assumed = assumed.Merge(world.CollectOthers(assumed));
            bool anywhere = world.Text("accessibility") == "none"
                && (!item.Is(Kind.Key) || world.On("region.wildKeys"))
                && (!item.Is(Kind.BigKey) || world.On("region.wildBigKeys"))
                && (!item.Is(Kind.Map) || world.On("region.wildMaps"))
                && (!item.Is(Kind.Compass) || world.On("region.wildCompasses"))
                && world.Wins(assumed);
            bool Fits(Location place) => !place.HasItem() && place.CanFill(item, assumed, !anywhere);
            Location chosen;
            if (item.Is(Kind.Compass) || item.Is(Kind.Map))
                chosen = places.FindAll(Fits) is { Count: > 0 } fitting ? Dice.One(fitting) : null;
            else
                chosen = places.Find(Fits);
            if (chosen == null)
                throw new Gen.FillException("no place left for " + item.Name);
            chosen.SetItem(item);
        }
    }

    private static void Drop(List<Item> items, List<Location> places)
    {
        foreach (var place in places)
        {
            if (place.HasItem())
                continue;
            if (items.Count == 0)
                break;
            place.SetItem(items[^1]);
            items.RemoveAt(items.Count - 1);
        }
    }
}
