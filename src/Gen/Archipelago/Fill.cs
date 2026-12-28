// From Archipelago (BaseClasses.py, Fill.py, Main.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>Puts the items in their places: the last ones first, each where one can go with all that is left.</summary>
internal sealed partial class Multiworld
{
    private static State Swept(State from, IEnumerable<Item> with, IEnumerable<Location> places = null)
    {
        var state = from.Copy();
        foreach (var item in with)
            state.Collect(item);
        state.Sweep(places);
        return state;
    }

    /// <summary>What is left to place, by player: the last of each is placed first.</summary>
    private sealed class Left
    {
        private readonly List<(int Player, LinkedList<Item> Items)> _byPlayer = new();
        private readonly State _from;
        private readonly List<Item> _pool;

        // the state with all but the last items, kept: what they open need not be looked for again
        private State _known;
        private readonly HashSet<Item> _later = new(ReferenceEqualityComparer.Instance);

        public Left(State from, List<Item> pool)
        {
            (_from, _pool) = (from, pool);
            foreach (var item in pool)
                Of(item.Player).AddLast(item);
        }

        private LinkedList<Item> Of(int player)
        {
            int at = _byPlayer.FindIndex(p => p.Player == player);
            if (at < 0)
            {
                at = _byPlayer.Count;
                _byPlayer.Add((player, new()));
            }
            return _byPlayer[at].Items;
        }

        /// <summary>One item of each player, or of one drawn.</summary>
        public List<Item> Next(PythonRandom draws)
        {
            var some = _byPlayer.Where(p => p.Items.Count > 0).ToList();
            if (some.Count == 0)
                return [];
            if (draws != null)
                some = [draws.One(some)];
            var next = new List<Item>();
            foreach (var (_, items) in some)
            {
                next.Add(items.Last.Value);
                items.RemoveLast();
            }
            foreach (var item in next)
            {
                _pool.RemoveAt(_pool.FindLastIndex(i => ReferenceEquals(i, item)));
                if (!_later.Remove(item))
                    _known = null;
            }
            return next;
        }

        /// <summary>Everywhere one can go with what is left, and with these.</summary>
        public State Most(IEnumerable<Item> with, IEnumerable<Location> places)
        {
            if (_known == null)
            {
                const int soon = 40;
                _later.Clear();
                int each = Math.Max(5, soon / Math.Max(1, _byPlayer.Count));
                var now = new List<Item>();
                foreach (var (_, items) in _byPlayer)
                {
                    int left = items.Count;
                    foreach (var item in items)
                        if (left-- > each)
                            now.Add(item);
                        else
                            _later.Add(item);
                }
                _known = Swept(_from, now, places);
            }
            return Swept(_known, _pool.Where(_later.Contains).Concat(with), places);
        }

        /// <summary>The same once an item was taken back from its place.</summary>
        public State Without(Location place, Item with, IEnumerable<Location> places)
        {
            IEnumerable<Item> more = with == null ? [] : [with];
            return _known == null || _known.Taken.Contains(place) ? Swept(_from, _pool.Concat(more), places)
                : Swept(_known, _pool.Where(_later.Contains).Concat(more), places);
        }

        /// <summary>An item taken back from its place is placed after all the others of its player.</summary>
        public void Back(Item item)
        {
            _pool.Add(item);
            Of(item.Player).AddFirst(item);
            _known = null;
        }
    }

    /// <summary>
    /// Places what opens ways: each where one can go with all that is not placed yet. When nothing is left for an item, it takes the place of
    /// another, placed again later. The places and the items that are left stay in their lists.
    /// </summary>
    public void Fill(State from, List<Location> places, List<Item> pool, bool alone = false, bool locks = false, bool swaps = true,
        Action<Location> placed = null, bool partial = false, bool allowExcluded = false, bool oneEach = true)
    {
        var unplaced = new List<Item>();
        var placements = new List<Location>();
        var swapped = new Dictionary<(int, Thing, bool), int>();
        bool cleanup = false;
        int who = pool.Count > 0 ? pool[^1].Player : 0;
        List<Location> Known() => alone ? Worlds[who].Locations.Where(l => l.Item != null).ToList() : null;

        var left = new Left(from, pool);
        while (places.Count > 0)
        {
            var now = left.Next(oneEach ? null : Random);
            if (now.Count == 0)
                break;
            var most = left.Most(unplaced, Known());
            bool won = Won(most);
            while (now.Count > 0)
            {
                if (places.Count == 0)
                {
                    unplaced.AddRange(now);
                    break;
                }
                var item = now[0];
                now.RemoveAt(0);

                // those who only want to win need not reach everything once they can
                bool reached = Worlds[item.Player].Options.Accessibility != "minimal" || (alone ? !Won(most, item.Player) : !won);
                Location spot = null;
                int at = places.FindIndex(l => (!alone || l.Player == item.Player) && l.CanFill(most, item, reached));
                if (at >= 0)
                {
                    spot = places[at];
                    places.RemoveAt(at);
                }
                else if (swaps)
                {
                    spot = Swap(item, placements, swapped, left, alone, reached, Known);
                    cleanup |= spot != null;
                }
                if (spot == null)
                {
                    unplaced.Add(item);
                    continue;
                }
                PushItem(spot, item, false);
                spot.Locked = locks;
                placements.Add(spot);
                placed?.Invoke(spot);
            }
        }

        if (cleanup)
        {
            var state = Swept(from, [], Known());
            foreach (var place in placements)
                if (Worlds[place.Item.Player].Options.Accessibility != "minimal" && !place.CanReach(state))
                {
                    place.Item.Location = null;
                    unplaced.Add(place.Item);
                    place.Item = null;
                    places.Add(place);
                }
        }
        if (allowExcluded)
        {
            var excluded = places.FindAll(l => l.Progress == Progress.Excluded && l.Item == null);
            if (excluded.Count > 0)
            {
                foreach (var place in excluded)
                    place.Progress = Progress.Default;
                Fill(from, excluded, unplaced, alone, locks, swaps, placed, partial);
                foreach (var place in excluded.Where(l => l.Item == null))
                    place.Progress = Progress.Excluded;
            }
        }
        if (!partial && unplaced.Count > 0 && places.Count > 0 && !CanBeWon())
            throw new Gen.FillException($"no place is left for {string.Join(", ", unplaced.Take(5))}{(unplaced.Count > 5 ? "…" : "")}");
        pool.AddRange(unplaced);
    }

    private Location Swap(Item item, List<Location> placements, Dictionary<(int, Thing, bool), int> swapped, Left left, bool alone, bool reached, Func<List<Location>> known)
    {
        State safe = null;
        foreach (bool unsafely in (bool[])[false, true])
            for (int i = 0; i < placements.Count; i++)
            {
                var place = placements[i];
                var was = place.Item;
                if (was.Is(item))
                    continue;
                var key = (was.Player, was.Kind, unsafely);
                int times = swapped.GetValueOrDefault(key);
                if (times > 1)
                    continue;
                (place.Item, was.Location) = (null, null);

                // (a state that never went there is still good for the next)
                State state;
                if (safe != null && !safe.Taken.Contains(place))
                    state = Swept(safe, unsafely ? [was] : [], known());
                else
                {
                    state = left.Without(place, unsafely ? was : null, known());
                    if (!unsafely)
                        safe = state;
                }
                if ((!alone || place.Player == item.Player) && place.CanFill(state, item, reached))
                {
                    placements.RemoveAt(i);
                    swapped[key] = times + 1;
                    left.Back(was);
                    return place;
                }
                (place.Item, was.Location) = (was, place);
            }
        return null;
    }

    /// <summary>Places what is left, wherever it may go.</summary>
    private void FillRest(List<Location> places, List<Item> pool)
    {
        var unplaced = new List<Item>();
        var placements = new List<Location>();
        var swapped = new Dictionary<(int, Thing), int>();
        while (places.Count > 0 && pool.Count > 0)
        {
            var item = pool[^1];
            pool.RemoveAt(pool.Count - 1);
            Location spot = null;
            int at = places.FindIndex(l => l.Accepts(item));
            if (at >= 0)
            {
                spot = places[at];
                places.RemoveAt(at);
            }
            else
                for (int i = 0; i < placements.Count; i++)
                {
                    var (place, was) = (placements[i], placements[i].Item);
                    var key = (was.Player, was.Kind);
                    if (swapped.GetValueOrDefault(key) > 1)
                        continue;
                    (place.Item, was.Location) = (null, null);
                    if (place.Accepts(item))
                    {
                        placements.RemoveAt(i);
                        swapped[key] = swapped.GetValueOrDefault(key) + 1;
                        pool.Add(was);
                        spot = place;
                        break;
                    }
                    (place.Item, was.Location) = (was, place);
                }
            if (spot == null)
            {
                unplaced.Add(item);
                continue;
            }
            PushItem(spot, item, false);
            placements.Add(spot);
        }
        if (unplaced.Count > 0 && places.Count > 0)
            throw new Gen.FillException($"no place is left for {string.Join(", ", unplaced.Take(5))}{(unplaced.Count > 5 ? "…" : "")}");
        pool.AddRange(unplaced);
    }

    /// <summary>What a player who wants everything within reach needs is taken back from the places of a "minimal" player that may never be reached.</summary>
    private void CorrectAccess(State state, List<Location> places, List<Item> pool)
    {
        var minimal = PlayerWorlds.Where(w => w.Options.Accessibility == "minimal").Select(w => w.Player).ToHashSet();
        if (minimal.Count > 0)
        {
            var most = Swept(state, pool);
            foreach (var place in Locations().Where(l => minimal.Contains(l.Player) && !l.CanReach(most)).ToList())
                if (place is { Item: { Advancement: true } item, IsEvent: false, Locked: false } && !minimal.Contains(item.Player))
                {
                    pool.Add(item);
                    place.Item = null;
                    places.Add(place);
                }
        }
        if (pool.Count == 0 || places.Count == 0)
            return;
        var sorted = places.OrderBy(l => l.Progress != Progress.Priority).ToList();
        places.Clear();
        places.AddRange(sorted);
        Fill(state, places, pool);
    }

    /// <summary>Nothing that matters goes where one can never go.</summary>
    private void CloseUnreached(State state, List<Location> places)
    {
        var most = Swept(state, []);
        foreach (var place in places.Where(l => !l.CanReach(most)).ToList())
            Rules.AddItemRule(place, item => !((item.Class & (Class.Progression | Class.Useful)) != 0 && Worlds[item.Player].Options.Accessibility != "minimal"));
    }

    /// <summary>What must be found early goes where one can go from the start.</summary>
    private void PlaceEarly(ref List<Location> places, ref List<Item> pool)
    {
        var counts = new Dictionary<(Thing, int), int>();
        for (int player = 1; player <= Players; player++)
            foreach (var (thing, count) in LocalEarly[player])
                counts[(thing, player)] = count;
        if (counts.Count == 0)
            return;
        var state = State.Copy();
        state.Sweep(Locations().Where(l => l.Item != null && l.IsEvent).ToList());
        var (early, earlyPriority, others) = (new List<Location>(), new List<Location>(), new List<Location>());
        foreach (var place in places)
            (!place.CanReach(state) ? others : place.Progress == Progress.Priority ? earlyPriority : early).Add(place);
        places = others;

        var (opens, rest) = (new List<Item>(), new List<Item>());
        var (ownOpens, ownRest) = (Worlds.Select(_ => new List<Item>()).ToArray(), Worlds.Select(_ => new List<Item>()).ToArray());
        var kept = new List<Item>();
        foreach (var item in pool)
        {
            var key = (item.Kind, item.Player);
            if (!counts.TryGetValue(key, out var count))
            {
                kept.Add(item);
                continue;
            }
            (item.Advancement ? ownOpens : ownRest)[item.Player].Add(item);
            if (count == 1)
                counts.Remove(key);
            else
                counts[key] = count - 1;
        }
        pool = kept;

        void Own(List<Item>[] own, List<Item> then)
        {
            for (int player = 1; player <= Players; player++)
            {
                Fill(state, early.FindAll(l => l.Player == player), own[player], locks: true, partial: true);
                then.AddRange(own[player]);
            }
            early = early.FindAll(l => l.Item == null);
            Fill(state, early, then, locks: true, partial: true);
        }
        Own(ownRest, rest);
        early.AddRange(earlyPriority);
        Own(ownOpens, opens);
        pool.AddRange(rest);
        pool.AddRange(opens);
        places.AddRange(early);
        Random.Shuffle(places);
    }

    /// <summary>Everything that is left goes in all the places that are.</summary>
    public void Distribute()
    {
        var places = UnfilledLocations().OrderBy(l => l.Player).ThenBy(l => l.Name, StringComparer.Ordinal).ToList();
        Random.Shuffle(places);
        var pool = ItemPool.OrderByDescending(i => i.Player).ThenBy(i => i.Name, StringComparer.Ordinal).ToList();
        Random.Shuffle(pool);
        PlaceEarly(ref places, ref pool);

        var opens = pool.FindAll(i => i.Advancement);
        var useful = pool.FindAll(i => !i.Advancement && i.Useful);
        var filler = pool.FindAll(i => !i.Advancement && !i.Useful);
        WorldMaker.FillTower(this, filler, places);

        var priority = places.FindAll(l => l.Progress == Progress.Priority);
        var common = places.FindAll(l => l.Progress == Progress.Default);
        var excluded = places.FindAll(l => l.Progress == Progress.Excluded);
        var lockLater = new List<Location>();
        bool alone = Worlds.Length == 2;

        if (priority.Count > 0)
        {
            var (first, last) = (opens.FindAll(i => !i.Deprioritized), opens.FindAll(i => i.Deprioritized));
            Fill(Swept(State, last), priority, first, alone, swaps: false, placed: lockLater.Add, partial: true);
            if (priority.Count > 0 && first.Count > 0)
                Fill(Swept(State, last), priority, first, alone, swaps: false, placed: lockLater.Add, oneEach: false, partial: last.Count > 0);
            if (priority.Count > 0 && last.Count > 0)
                Fill(Swept(State, first), priority, last, alone, swaps: false, placed: lockLater.Add, partial: true);
            if (priority.Count > 0 && last.Count > 0)
                Fill(Swept(State, first), priority, last, alone, swaps: false, placed: lockLater.Add, oneEach: false);
            opens.RemoveAll(i => i.Location != null);
            CorrectAccess(State, priority, opens);
            common = [.. priority, .. common];
        }
        if (opens.Count > 0)
        {
            Fill(Swept(State, []), common, opens, alone);
            if (opens.Count > 0)
                throw new Gen.FillException($"there are {opens.Count} more items that open ways than places for them");
            CorrectAccess(State, common, []);
        }
        foreach (var place in lockLater.Where(l => l.Item != null))
            place.Locked = true;

        CloseUnreached(State, common);
        FillRest(excluded, filler);
        if (excluded.Count > 0)
            throw new Gen.FillException($"there are {excluded.Count} more places that must hold nothing useful than items for them");
        filler.AddRange(useful);
        FillRest(common, filler);
        if (common.Count > 0)
            throw new Gen.FillException($"nothing is left for {common.Count} places");
    }
}
