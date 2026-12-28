// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>One of the site's items: its sort and what is written in the ROM for it.</summary>
internal sealed partial class Item
{
    private readonly int[] _bytes;
    private Item _target;

    public Id Id { get; }
    public Kind Kind { get; }

    public Item(Id id, Kind kind, params int[] bytes) { Id = id; Kind = kind; _bytes = bytes; }

    /// <summary>Another name of an item: the rules tell it apart ("UncleSword"), the game does not.</summary>
    public Item(Id id, Item target) : this(id, Kind.Alias) { _target = target; }

    /// <summary>The item the player gets.</summary>
    public Item Target => _target ?? this;

    /// <summary>The same name for another item.</summary>
    public Item To(Item target)
    {
        if (Kind != Kind.Alias)
            return new Item(Id, target);
        _target = target;
        return this;
    }

    public string Name => Id.ToString();
    public bool Is(Kind kind) => Kind == kind;

    /// <summary>What is written at the place's n-th address, -1 for nothing.</summary>
    public int Byte(int n) => _target != null ? _target.Byte(n) : n < _bytes.Length ? _bytes[n] : -1;

    /// <summary>Its number in the ROM.</summary>
    public int Number => Byte(0);

    public static bool operator ==(Item a, Item b) => ReferenceEquals(a, b)
        || a is not null && b is not null && a.Id == b.Id && a.Kind == b.Kind && a._bytes.AsSpan().SequenceEqual(b._bytes) && a._target == b._target;
    public static bool operator !=(Item a, Item b) => !(a == b);
    public override bool Equals(object other) => other is Item item && this == item;
    public override int GetHashCode() => (int)Id;

    /// <summary>All the items, by their names; each world has its own (the uncle's sword changes).</summary>
    public static Item[] All()
    {
        var all = new Item[Enum.GetValues<Id>().Length];
        foreach (var item in List())
            all[(int)item.Id] = item;
        all[(int)Id.UncleSword] = new Item(Id.UncleSword, all[(int)Id.ProgressiveSword]);
        all[(int)Id.ShopKey] = new Item(Id.ShopKey, all[(int)Id.KeyGK]);
        all[(int)Id.ShopArrow] = new Item(Id.ShopArrow, all[(int)Id.Arrow]);
        return all;
    }
}
