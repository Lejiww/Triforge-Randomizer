// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal enum RegionType { LightWorld, DarkWorld, Cave, Dungeon }

/// <summary>A region to make: what it holds, the ways out of it.</summary>
internal sealed record Plan(RegionType Type, string Name, string Hint, string[] Locations = null, string[] Exits = null);

/// <summary>Where an item is written (a prize: its six bytes), and how the hints say the place.</summary>
internal sealed record Place(string Hint, int? At = null, int[] Prize = null)
{
    public Place(string hint, int[] prize) : this(hint, null, prize) { }
}

/// <summary>A way in: its door (a hole: the bytes that say where one falls), and how one comes out of it - room, area, place of
/// the picture, its two scrolls, Link, the view, two numbers of the camera's, the two doors drawn open.</summary>
internal sealed record Door(int Id, int[] Hole, int[] Out)
{
    public Door(int id, int[] comesOut = null) : this(id, null, comesOut) { }
    public Door(int[] hole) : this(0, hole, null) { }
}

internal sealed class Region(string name, RegionType type, string hint)
{
    public string Name => name;
    public RegionType Type => type;
    public string Hint => hint;
    public List<Entrance> Entrances { get; } = new();
    public List<Entrance> Exits { get; } = new();
    public List<Location> Locations { get; } = new();
    public Dungeon Dungeon { get; set; }
    public Shop Shop { get; set; }
    public World World { get; set; }
    public bool IsLightWorld { get; set; }
    public bool IsDarkWorld { get; set; }

    /// <summary>The rule that says it can be reached, what the state already knows aside; one of its ways in unless it is replaced.</summary>
    public Func<State, bool> CanReachPrivate { get => _reached ??= FromAnEntrance; set => _reached = value; }
    private Func<State, bool> _reached;

    public bool CanReach(State state) => state.HasReached(this);

    private bool FromAnEntrance(State state)
    {
        foreach (var entrance in Entrances)
            if (entrance.CanReach(state))
            {
                state.Path?.TryAdd(this, new(Name, state.Path.GetValueOrDefault(entrance)));
                return true;
            }
        return false;
    }

    public bool CanFill(Item item)
    {
        bool withZelda = World.Mode == "standard" && item.Name == "Small Key (Escape)";
        if (withZelda || (item.IsKey || item.IsMap || item.IsCompass) && !World.IsWild(item))
            return Dungeon != null && Dungeon.Owns(item);
        return true;
    }

    public override string ToString() => Name;
}

internal sealed class Entrance(string name, Region parent)
{
    public string Name => name;
    public Region ParentRegion => parent;
    public Region ConnectedRegion { get; private set; }

    /// <summary>What is written, and where: a door or a hole that leads there, or a way out and how one comes out of it.</summary>
    public int? Target { get; set; }
    public Door Door { get; private set; }
    public int[] Out { get; private set; }

    public Func<State, bool> AccessRule { get; set; } = _ => true;

    /// <summary>Said instead of the rule.</summary>
    public Func<State, bool> Reached { get; set; }

    public bool CanReach(State state)
    {
        if (Reached != null)
            return Reached(state);
        if (!parent.CanReach(state) || !AccessRule(state))
            return false;
        state.Path?.TryAdd(this, new(name, state.Path.GetValueOrDefault(parent) ?? new(parent.Name, null)));
        return true;
    }

    public void Connect(Region region, Door door = null, int[] comesOut = null, int? target = null)
    {
        (ConnectedRegion, Door, Out, Target) = (region, door, comesOut, target);
        region.Entrances.Add(this);
    }

    /// <summary>Forgets where it led.</summary>
    public void Disconnect() => ConnectedRegion?.Entrances.Remove(this);

    public override string ToString() => name;
}

internal sealed class Location(string name, Place place, Region parent)
{
    public string Name => name;
    public Region ParentRegion => parent;
    public int? Address => place.At;
    public int[] Prize => place.Prize;
    public string Hint => place.Hint ?? "Hyrule";
    public Item Item { get; set; }

    /// <summary>A pot, not a place the game itself gives something at.</summary>
    public bool IsPot { get; init; }

    /// <summary>What it gives opens the way, whatever it is: taken as soon as it can be.</summary>
    public bool Event { get; set; }

    public Func<State, Item, bool> AlwaysAllow { get; set; } = (_, _) => false;
    public Func<State, bool> AccessRule { get; set; } = _ => true;
    public Func<Item, bool> ItemRule { get; set; } = _ => true;

    public bool CanFill(State state, Item item, bool reached = true) =>
        AlwaysAllow(state, item) || (parent.CanFill(item) && ItemRule(item) && (!reached || CanReach(state)));

    public bool CanReach(State state) => parent.CanReach(state) && AccessRule(state);

    /// <summary>The same place in another world.</summary>
    public Location In(Region region) => new(name, place, region) { AccessRule = AccessRule, AlwaysAllow = AlwaysAllow, ItemRule = ItemRule, IsPot = IsPot };

    public override string ToString() => name;
}

/// <summary>How one came there: the name, and what was before it.</summary>
internal sealed record Step(string Name, Step Before);
