// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What everyone has at one moment, and where they can go with it.</summary>
internal sealed class State
{
    private readonly Multiworld _all;
    private readonly int[][] _has;        // by player, by thing
    private readonly bool[][] _reached;   // by player, by region
    private readonly List<Entrance>[] _blocked;
    private readonly bool[] _stale;

    public State(Multiworld all)
    {
        _all = all;
        int players = all.Worlds.Length;
        (_has, _reached, _blocked, _stale) = (new int[players][], new bool[players][], new List<Entrance>[players], new bool[players]);
        for (int i = 1; i < players; i++)
            (_has[i], _reached[i], _blocked[i], _stale[i]) = (new int[Items.Count], [], new(), true);
        foreach (var items in all.Precollected)
            foreach (var item in items)
                Collect(item);
    }

    private State(State other)
    {
        _all = other._all;
        _has = Array.ConvertAll(other._has, h => (int[])h?.Clone());
        _reached = Array.ConvertAll(other._reached, r => (bool[])r?.Clone());
        _blocked = Array.ConvertAll(other._blocked, b => b == null ? null : new List<Entrance>(b));
        _stale = Enumerable.Repeat(true, other._stale.Length).ToArray();   // (what is tried with a copy may open more)
        Taken = [.. other.Taken];
        Checked = [.. other.Checked];
        Path = other.Path == null ? null : new(other.Path);
    }

    public State Copy() => new(this);

    /// <summary>The places whose item was taken when one could go there.</summary>
    public HashSet<Location> Taken { get; } = new();

    /// <summary>The places whose item was taken, one way or the other.</summary>
    public HashSet<Location> Checked { get; } = new();

    /// <summary>For the seed's log only: how one came to each region.</summary>
    public Dictionary<object, Step> Path { get; set; }

    public bool Has(int player, Thing thing) => _has[player][(int)thing] > 0;
    public bool Has(int player, Thing thing, int count) => _has[player][(int)thing] >= count;
    public int Count(int player, Thing thing) => _has[player][(int)thing];

    public int Count(int player, Thing[] group)
    {
        int count = 0;
        foreach (var thing in group)
            count += _has[player][(int)thing];
        return count;
    }

    public bool HasAny(int player, params ReadOnlySpan<Thing> things)
    {
        foreach (var thing in things)
            if (_has[player][(int)thing] > 0)
                return true;
        return false;
    }

    /// <summary>Given or taken away past every rule.</summary>
    public void Add(int player, Thing thing, int count = 1) => _has[player][(int)thing] += count;

    /// <summary>An item is had; what never opens a way is not counted. It says whether something changed.</summary>
    public bool Collect(Item item, Location location = null)
    {
        if (location != null)
            Checked.Add(location);
        bool changed = CollectOnly(item);
        _stale[item.Player] = true;
        return changed;
    }

    /// <summary>The same, without looking again at where one can go.</summary>
    public bool CollectOnly(Item item)
    {
        if (Counted(item, false) is not { } thing)
            return false;
        _has[item.Player][(int)thing]++;
        return true;
    }

    public void Remove(Item item)
    {
        if (Counted(item, true) is not { } thing)
            return;
        if (_has[item.Player][(int)thing] > 0)
            _has[item.Player][(int)thing]--;
        Array.Clear(_reached[item.Player]);
        _blocked[item.Player].Clear();
        _stale[item.Player] = true;
    }

    /// <summary>What an item counts as: a progressive one, the next of its kind.</summary>
    private Thing? Counted(Item item, bool removed)
    {
        int who = item.Player;
        if (_all.Worlds[who].Shared != null || item.Kind is not (Thing.ProgressiveSword or Thing.ProgressiveGlove or Thing.ProgressiveShield or Thing.ProgressiveBow or Thing.ProgressiveBowAlt
            or Thing.ProgressiveMail))
            return item.Advancement ? item.Kind : null;
        ReadOnlySpan<Thing> steps = item.Kind switch
        {
            Thing.ProgressiveSword => [Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword],
            Thing.ProgressiveGlove => [Thing.PowerGlove, Thing.TitansMitts],
            Thing.ProgressiveShield => [Thing.BlueShield, Thing.RedShield, Thing.MirrorShield],
            Thing.ProgressiveMail => [],
            _ => [Thing.Bow, Thing.SilverBow],
        };
        int best = steps.Length - 1;
        while (best >= 0 && !Has(who, steps[best]))
            best--;
        if (removed)
            return best < 0 ? null : steps[best];
        if (best + 1 >= steps.Length)
            return null;

        // past this pool's limit, one already had is counted again
        var world = _all.Worlds[who];
        int most = item.Kind switch
        {
            Thing.ProgressiveSword => world.Difficulty.Swords,
            Thing.ProgressiveShield => world.Difficulty.Shields,
            Thing.ProgressiveGlove => 2,
            _ => world.Options.GlitchesRequired == "no_glitches" || world.Options.Swordless ? 2 : world.Difficulty.Bows,
        };
        while (best >= 0 && best + 2 > most)
            best = Below(who, steps, best);
        return most >= 1 ? steps[best + 1] : null;
    }

    private int Below(int who, ReadOnlySpan<Thing> steps, int best)
    {
        do
            best--;
        while (best >= 0 && !Has(who, steps[best]));
        return best;
    }

    public bool HasReached(Region region)
    {
        if (_stale[region.Player])
            Explore(region.Player);
        var reached = _reached[region.Player];
        return region.Index < reached.Length && reached[region.Index];
    }

    /// <summary>Forgets where a player could go (doors were closed since).</summary>
    public void ForgetReached(int player)
    {
        Array.Clear(_reached[player]);
        _stale[player] = true;
    }

    /// <summary>The regions a player can be in, as they were last seen.</summary>
    public bool[] Reached(int player) => (bool[])_reached[player].Clone();

    /// <summary>Goes on from the ways that were closed.</summary>
    public void Explore(int player)
    {
        _stale[player] = false;
        var world = _all.Worlds[player];
        if (_reached[player].Length < world.Regions.Count)
            Array.Resize(ref _reached[player], world.Regions.Count);
        var (reached, blocked) = (_reached[player], _blocked[player]);
        if (world.Start is not { } start)
            return;
        if (!reached[start.Index])
        {
            reached[start.Index] = true;
            blocked.AddRange(start.Exits);
        }
        for (bool found = true; found;)
        {
            found = false;
            for (int i = 0; i < blocked.Count; i++)
            {
                if (blocked[i] is not { ConnectedRegion: { } to } way)
                    continue;
                if (reached[to.Index])
                    blocked[i] = null;
                else if (way.CanReach(this))
                {
                    reached[to.Index] = true;
                    blocked[i] = null;
                    blocked.AddRange(to.Exits);
                    if (Path != null)
                        Path[to] = new(to.Name, Path.GetValueOrDefault(way));
                    found = true;
                }
            }
        }
        blocked.RemoveAll(b => b == null);
    }

    /// <summary>Takes what opens a way wherever one can go, until there is nothing new. Each round, what was taken is told; a round that
    /// says true is the last.</summary>
    public void Sweep(IEnumerable<Location> locations = null, HashSet<Location> known = null, Func<bool> enough = null)
    {
        known ??= Taken;
        var left = new List<(int Player, List<Location> Locations)>();
        foreach (var location in locations ?? _all.Locations())
            if (location.Advancement && !known.Contains(location))
            {
                int at = left.FindIndex(l => l.Player == location.Player);
                if (at < 0)
                    left.Add((location.Player, [location]));
                else
                    left[at].Locations.Add(location);
            }
        var everyone = left.Select(l => l.Player).ToHashSet();
        var now = everyone;
        bool last = false;
        while (now.Count > 0)
        {
            var next = new HashSet<int>();
            for (int i = 0; i < left.Count; i++)
            {
                var (player, theirs) = left[i];
                if (!now.Contains(player))
                    continue;
                var open = theirs.FindAll(l => l.CanReach(this));
                if (open.Count > 0)
                    theirs.RemoveAll(open.Contains);
                next.Remove(player);
                foreach (var location in open)
                {
                    Taken.Add(location);
                    if (Collect(location.Item, location))
                        next.Add(location.Item.Player);
                }
            }
            left.RemoveAll(l => l.Locations.Count == 0);
            if (next.Count > 0)
                last = false;
            else if (!last)
                (last, next) = (true, everyone);
            now = next;
            if (enough != null && enough())
                return;
        }
    }
}
