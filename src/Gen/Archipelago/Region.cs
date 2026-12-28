// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal enum RegionType { LightWorld = 1, DarkWorld, Cave, Dungeon }

/// <summary>A region to make: what it holds, the ways out of it.</summary>
internal sealed record Plan(RegionType Type, string Name, string Hint, string[] Locations = null, string[] Exits = null);

/// <summary>How the hints say a place, where its item is written (a prize: its bytes; nothing: something that is only done),
/// and where the player it is for is.</summary>
internal sealed record Place(string Hint, int[] At = null, int[] Owner = null);

/// <summary>What hides a key: where the player its item is for is written, where the item is, how the hints say it, the key it hides.</summary>
internal sealed record KeyPlace(int Owner, int At, string Hint, Thing Key);

internal sealed class Region(string name, RegionType type, string hint, World world)
{
    public string Name => name;
    public RegionType Type => type;
    public string Hint => hint;
    public World World => world;
    public int Player => world.Player;

    /// <summary>Its number among its world's.</summary>
    public int Index { get; set; }
    public List<Entrance> Entrances { get; } = new();
    public List<Entrance> Exits { get; } = new();
    public List<Location> Locations { get; } = new();
    public Dungeon Dungeon { get; set; }
    public Shop Shop { get; set; }
    public bool IsLightWorld { get; set; }
    public bool IsDarkWorld { get; set; }

    public bool CanReach(State state) => state.HasReached(this);

    public override string ToString() => Name;
}

internal sealed class Entrance(string name, Region parent)
{
    public string Name => name;
    public Region ParentRegion => parent;
    public Region ConnectedRegion { get; private set; }

    /// <summary>What is written, and where: a door or a hole that leads there, or a way out and how one comes out of it.</summary>
    public int? Target { get; set; }
    public Alttpr.Doors.Door Door { get; private set; }
    public int[] Out { get; private set; }

    /// <summary>Not said in the paths of the seed's log.</summary>
    public bool HidePath { get; set; }

    /// <summary>None: always.</summary>
    public Func<State, bool> AccessRule { get; set; }

    public bool CanReach(State state)
    {
        if (!parent.CanReach(state) || AccessRule != null && !AccessRule(state))
            return false;
        if (state.Path != null && !HidePath && !state.Path.ContainsKey(this))
            state.Path[this] = new(name, state.Path.GetValueOrDefault(parent) ?? new(parent.Name, null));
        return true;
    }

    public void Connect(Region region, Alttpr.Doors.Door door = null, int[] comesOut = null, int? target = null)
    {
        (ConnectedRegion, Door, Out, Target) = (region, door, comesOut, target);
        region.Entrances.Add(this);
    }

    /// <summary>The region it leads to forgets this way in; it is connected again right after.</summary>
    public void Disconnect() => ConnectedRegion?.Entrances.Remove(this);

    public override string ToString() => name;
}

internal enum Progress { Default = 1, Priority, Excluded }

internal sealed class Location(string name, Place place, Region parent)
{
    public string Name => name;
    public Region ParentRegion => parent;
    public World World => parent.World;
    public int Player => parent.Player;

    /// <summary>Where the item is written; none for what is only done.</summary>
    public int[] At { get; set; } = place.At;
    public int[] Owner { get; set; } = place.Owner;
    public bool IsEvent => At == null;

    /// <summary>A crystal's or a pendant's place.</summary>
    public bool IsPrize => place.At is { Length: > 1 };
    public string Hint => string.IsNullOrEmpty(place.Hint) ? "at " + name.Replace('_', ' ').Replace('-', ' ') : place.Hint;

    public Item Item { get; set; }
    public bool Locked { get; set; }
    public Progress Progress { get; set; } = Progress.Default;
    public bool Advancement => Item is { Advancement: true };

    // sold in a shop
    public Shop Shop { get; set; }
    public int? ShopSlot { get; set; }
    public int ShopPrice { get; set; }
    public PriceType ShopPriceType { get; set; }

    /// <summary>None: never.</summary>
    public Func<State, Item, bool> AlwaysAllow { get; set; }

    /// <summary>None: always.</summary>
    public Func<State, bool> AccessRule { get; set; }
    public Func<Item, bool> ItemRule { get; set; }

    /// <summary>The item's own rules, reached or not.</summary>
    public bool Accepts(Item item) => ItemRule == null || ItemRule(item);

    public bool CanFill(State state, Item item, bool reached = true) =>
        AlwaysAllow != null && AlwaysAllow(state, item) && !World.Of(item.Player).Options.NonLocalItems.Contains(item.Kind)
        || (Progress != Progress.Excluded || item.Excludable) && Accepts(item) && (!reached || CanReach(state));

    public bool CanReach(State state) => parent.CanReach(state) && (AccessRule == null || AccessRule(state));

    public void PlaceLocked(Item item)
    {
        if (Item != null)
            throw new Gen.FillException($"{name} already holds {Item}");
        (Item, item.Location, Locked) = (item, this, true);
    }

    public override string ToString() => $"{name} (Player {Player})";
}

/// <summary>How one came there: the name, and what was before it.</summary>
internal sealed record Step(string Name, Step Before);
