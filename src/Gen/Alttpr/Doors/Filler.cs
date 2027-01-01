// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>Puts each item somewhere it can be found.</summary>
internal sealed class Filler(World world, Draws draws)
{
    private static readonly string[] s_prizes =
        ["Red Pendant", "Blue Pendant", "Green Pendant", "Crystal 1", "Crystal 2", "Crystal 3", "Crystal 4", "Crystal 7", "Crystal 5", "Crystal 6"];

    private static readonly string[] s_prized =
        ["Turtle Rock", "Eastern Palace", "Desert Palace", "Tower of Hera", "Palace of Darkness", "Thieves' Town", "Skull Woods", "Swamp Palace", "Ice Palace", "Misery Mire"];

    public void FillPrizes()
    {
        var state = world.GetAllState(true);
        var (prizes, places) = (Item.Of(s_prizes), s_prized.Select(d => world.Location(d + " - Prize")).ToList());
        for (int attempt = 0; attempt < 15; attempt++)
        {
            var (pool, left) = (prizes.ToList(), places.ToList());
            draws.Shuffle(pool);
            draws.Shuffle(left);
            try
            {
                FillRestrictive(state, left, pool);
                return;
            }
            catch (Gen.FillException)
            {
                foreach (var place in places)
                    place.Item = null;
            }
        }
        throw new Gen.FillException("the prizes cannot be placed");
    }

    public void FillDungeons()
    {
        var places = world.UnfilledLocations();
        draws.Shuffle(places);
        var state = world.GetAllState();
        world.PushEvent("Skull Woods - Pinball Room", world.Retro ? "Small Key (Universal)" : "Small Key (Skull Woods)");
        places.Remove(world.Location("Skull Woods - Pinball Room"));
        if (world.Keysanity)
        {
            foreach (var item in world.Items)
                if (item.IsKey)
                    item.Advancement = true;
                else if (item.IsMap || item.IsCompass)
                    item.Priority = true;
            return;
        }
        foreach (var item in world.Items.Where(world.IsWild))
            (item.Advancement, item.Priority) = (item.IsKey, !item.IsKey);
        FillRestrictive(state, places, world.Dungeons.SelectMany(d => d.Items).Where(i => !world.IsWild(i)).OrderBy(i => i.Type switch { "BigKey" => 3, "SmallKey" => 2, _ => 1 }).ToList());
    }

    /// <summary>The last of the pool first, at the first place one can reach with all that is left.</summary>
    private void FillRestrictive(State from, List<Location> places, List<Item> pool)
    {
        for (int left = pool.Count - 1; left >= 0 && places.Count > 0; left--)
        {
            var item = pool[left];
            var state = from.Copy();
            foreach (var other in pool.Take(left))
                state.Collect(other, true);
            state.SweepForEvents();
            bool reached = world.Accessibility != "none" || !state.Has("Triforce");
            var place = places.Find(l => l.CanFill(state, item, reached));
            if (place == null)
            {
                if (world.CanBeatGame())
                    continue;
                throw new Gen.FillException("no place is left for " + item);
            }
            world.PushItem(place, item);
            places.Remove(place);
            place.Event = true;
        }
    }

    public void Distribute()
    {
        // (so much of what is worth little goes to Ganon's tower first)
        int little = world.Goal == "triforcehunt" ? draws.Between(15, 50) : draws.Between(0, 15);
        var places = world.UnfilledLocations();
        draws.Shuffle(places);
        draws.Shuffle(world.ItemPool);
        var ways = world.ItemPool.Where(i => i.Advancement).ToList();
        var wanted = world.ItemPool.Where(i => !i.Advancement && i.Priority).ToList();
        var rest = world.ItemPool.Where(i => !i.Advancement && !i.Priority).ToList();
        if (world.GanonsTowerVanilla)
        {
            var tower = places.Where(l => l.Name.Contains("Ganons Tower")).ToList();
            draws.Shuffle(tower);
            for (int i = 0; i < little && tower.Count > 0 && rest.Count > 0; i++)
            {
                if (rest.FindLastIndex(r => !Pots.IsPotsOnly(r.Name)) is not (>= 0 and var at))
                    break;
                var place = tower.Pop();
                world.PushItem(place, rest[at]);
                rest.RemoveAt(at);
                places.Remove(place);
            }
        }
        draws.Shuffle(places);
        places.Reverse();
        // (the key of the way out first, before there is no place left for it)
        if (world.Keysanity && world.Mode == "standard")
            ways = ways.OrderBy(i => i.Name == "Small Key (Escape)").ToList();
        FillRestrictive(world.State, places, ways);
        draws.Shuffle(places);
        // (the pots come last for what is worth little: every chest gives something)
        if (world.Wishes.Pots != Pots.Off)
        {
            var ofPots = rest.Where(i => Pots.IsPotsOnly(i.Name)).ToList();
            rest.RemoveAll(ofPots.Contains);
            while (wanted.Count > 0 && places.Count > 0)
                world.PushItem(places.Pop(), wanted.Pop());
            places = [.. places.Where(p => p.IsPot), .. places.Where(p => !p.IsPot)];
            int free = places.Count(p => p.IsPot);
            rest = [.. ofPots.Skip(free).Select(i => new Item(Pots.InChest(i.Name))), .. ofPots.Take(free), .. rest];
        }
        foreach (var pool in (List<Item>[])[wanted, rest])
            while (pool.Count > 0 && places.Count > 0)
                world.PushItem(places.Pop(), pool.Pop());
        foreach (var pot in places.Where(p => p.IsPot))
            pot.Item = new Item("Nothing");
    }
}
