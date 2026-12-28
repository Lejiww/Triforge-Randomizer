// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>What a place, a dungeon or an entrance asks for.</summary>
internal delegate bool Need(Places locations, Items items);
/// <summary>Whether an item may be put there.</summary>
internal delegate bool FillRule(Item item, Places locations, Items items);
/// <summary>Whether an item may be put there whatever the other rules say.</summary>
internal delegate bool AlwaysRule(Item item, Items items);

/// <summary>What a place is.</summary>
internal enum Spot : byte
{
    Plain, Chest, BigChest, Dash, Dig, HauntedGrove, Drop, Bombos, Ether, Fountain, Medallion, Npc, BugCatchingKid, Uncle, Witch, Zora,
    Pedestal, PrizeCrystal, PrizePendant, PrizeEvent, Standing, HeraBasement, Trade,
}

/// <summary>A place an item is found at.</summary>
internal sealed class Location
{
    private readonly int?[] _addresses;
    private Need _requirement;
    private FillRule _fill;
    private AlwaysRule _always;

    public Spot Spot { get; }
    public string Name { get; }
    public Region Region { get; }
    public Item Item { get; private set; }

    /// <summary>Its items are never counted twice (<see cref="World.CollectItems"/>).</summary>
    public bool Collected;

    public Location(Spot spot, string name, Region region, params int?[] addresses)
    {
        Spot = spot;
        Name = name;
        Region = region;
        _addresses = addresses;
    }

    public bool IsPrize => Spot is Spot.PrizeCrystal or Spot.PrizePendant or Spot.PrizeEvent;

    public Location SetRequirements(Need need) { _requirement = need; return this; }
    public Location SetFillRules(FillRule rule) { _fill = rule; return this; }
    public Location SetAlwaysAllow(AlwaysRule rule) { _always = rule; return this; }

    public Location SetItem(Item item)
    {
        if (item != null && (Spot is Spot.PrizeCrystal or Spot.PrizePendant && !item.Is(Kind.Pendant) && !item.Is(Kind.Crystal)
            || Spot == Spot.PrizeEvent && !item.Is(Kind.Event) || Spot == Spot.Medallion && !item.Is(Kind.Medallion)))
            throw new Gen.FillException($"{item.Name} cannot be at {Name}");
        // (the pedestal's own sword, by its other name)
        Item = Spot == Spot.Pedestal && item?.Id == Id.MasterSword ? Region.World.Item(Id.L2Sword) : item;
        return this;
    }

    /// <summary>What it holds is not known: the world is asked what to believe (the tracker's).</summary>
    public bool Unseen;

    public bool HasItem() => Item is not null;
    public bool HasItem(Item item) => Unseen ? Region.World.Believes(this, item) : Item == item;

    public bool CanFill(Item item, Items items, bool checkAccess = true)
    {
        var old = Item;
        SetItem(item);
        bool fits = _always != null && _always(item, items)
            || Region.CanFill(item)
                && (_fill == null || _fill(item, Region.World.Locations, items))
                && (!checkAccess || CanAccess(items));
        SetItem(old);
        return fits;
    }

    public bool CanAccess(Items items, Places locations = null)
    {
        locations ??= Region.World.Locations;
        return Region.CanEnter(locations, items) && (_requirement == null || _requirement(locations, items));
    }

    /// <summary>Writes its item in the ROM, and what is said of it.</summary>
    public void Write(RomWriter rom)
    {
        var world = Region.World;
        var item = Item ?? throw new InvalidOperationException("nothing at " + Name);
        bool own = Region.IsRegionItem(item), escape = Name is "Secret Passage" or "Link's Uncle";
        if (world.On("rom.vanillaKeys") && item.Is(Kind.Key) && own && (!escape || item != world.Item(Id.KeyH2)))
            item = world.Item(Id.Key);
        if (world.On("rom.vanillaBigKeys") && item.Is(Kind.BigKey) && own)
            item = world.Item(Id.BigKey);
        if (world.On("rom.vanillaMaps") && item.Is(Kind.Map) && own && (!escape || item != world.Item(Id.MapH2)))
            item = world.Item(Id.Map);
        if (world.On("rom.vanillaCompasses") && item.Is(Kind.Compass) && own)
            item = world.Item(Id.Compass);
        if (world.On("rom.genericKeys") && item.Is(Kind.Key))
            item = world.Item(Id.KeyGK);
        for (int i = 0; i < _addresses.Length; i++)
            if (_addresses[i] is { } at && item.Byte(i) is >= 0 and var value)
                rom.Write(at, value);

        var got = Item.Target;
        switch (Spot)
        {
            case Spot.Pedestal:
                rom.SetCredit("pedestal", ItemWords.PedestalCredits(got));
                rom.SetText("mastersword_pedestal_translated", ItemWords.Pedestal(Said));
                break;
            case Spot.HauntedGrove: rom.SetCredit("grove", ItemWords.GroveCredits(got)); break;
            case Spot.Bombos: rom.SetText("tablet_bombos_book", ItemWords.BombosTablet(Said)); break;
            case Spot.Ether: rom.SetText("tablet_ether_book", ItemWords.EtherTablet(Said)); break;
            case Spot.BugCatchingKid: rom.SetCredit("kakariko2", ItemWords.KidCredits(got)); break;
            case Spot.Uncle: rom.SetCredit("house", ItemWords.UncleCredits(got)); break;
            case Spot.Witch: rom.SetCredit("witch", ItemWords.WitchCredits(got)); break;
            case Spot.Zora: rom.SetCredit("zora", ItemWords.ZoraCredits(got)); break;
            case Spot.HeraBasement: rom.Write(0x4e3bb, HasItem(world.Item(Id.Key)) || HasItem(world.Item(Id.KeyP3)) ? 0xe4 : 0xeb); break;
            case Spot.PrizeCrystal or Spot.PrizePendant or Spot.PrizeEvent when Region.MusicAddresses.Length > 0:
                int music = world.On("rom.mapOnPickup") ? world.Dice.First([0x11, 0x16]) : Item.Is(Kind.Pendant) ? 0x11 : 0x16;
                foreach (int at in Region.MusicAddresses)
                    rom.Write(at, music);
                break;
        }
    }

    // What a sign or a hint names: any key is one for every dungeon, where they are.
    private Item Said => (Region.World.On("rom.genericKeys") && Item.Is(Kind.Key) ? Region.World.Item(Id.KeyGK) : Item).Target;

    /// <summary>What a hint says of it, null when it holds nothing.</summary>
    public string Hint()
    {
        if (Item is null)
            return null;
        string item = Region.World.Dice.Said(Words.Items, Said.Name, "hint.item."), place = Region.World.Dice.Said(Words.Places, Name, "hint.location.");
        string said = item + " " + place;
        return char.ToUpperInvariant(said[0]) + said[1..];
    }

    public override string ToString() => Name;
}

/// <summary>Places, in their order, by their names.</summary>
internal sealed class Places : System.Collections.IEnumerable
{
    private Dictionary<string, Location> _byName;

    public List<Location> List { get; } = new();

    public Location this[string name] => (_byName ??= List.ToDictionary(l => l.Name))[name];
    public Location Find(string name) => (_byName ??= List.ToDictionary(l => l.Name)).GetValueOrDefault(name);
    public int Count => List.Count;

    public void Add(Location place) { List.Add(place); _byName = null; }
    public Places AddItem(Location place) { Add(place); return this; }
    public Places RemoveItem(string name) { List.RemoveAll(l => l.Name == name); _byName = null; return this; }

    /// <summary>Whether so many of these places hold the item.</summary>
    public bool ItemInLocations(Item item, string[] places, int count = 1)
    {
        foreach (var place in places)
            if (this[place].HasItem(item))
                count--;
        return count < 1;
    }

    public System.Collections.IEnumerator GetEnumerator() => List.GetEnumerator();
}
