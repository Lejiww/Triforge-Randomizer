// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>What a shop is: one of the game's, a cave that sells once ("take any"), the pond that sells upgrades.</summary>
internal enum ShopKind : byte { Plain, TakeAny, Upgrade }

/// <summary>What a shop sells at a slot, and what takes its place once sold so many times.</summary>
internal sealed record Ware(int Slot, Item Item, int Price, int Max, Item Replacement, int ReplacementPrice);

internal sealed class Shop
{
    /// <summary>Who keeps the caves that sell once.</summary>
    public const int OldMan = 0xe2;

    private readonly int _config, _room, _door;
    private readonly (int At, int[] Bytes)[] _writes;
    private Need _requirement;

    public ShopKind Kind { get; }
    public int Room => _room;
    public int Door => _door;
    public string Name { get; }
    public Region Region { get; }
    public int Keeper;
    public bool Active;
    public List<Ware> Wares { get; private set; } = new();

    public Shop(ShopKind kind, string name, int config, int keeper, int room, int door, Region region, params (int At, int[] Bytes)[] writes)
    {
        Kind = kind;
        Name = name;
        Keeper = keeper;
        Region = region;
        (_config, _room, _door, _writes) = (config, room, door, writes);
    }

    public Shop ClearInventory() { Wares.Clear(); return this; }
    public Shop SetRequirements(Need need) { _requirement = need; return this; }

    public Shop AddInventory(int slot, Item item, int price, int max = 0, Item replacement = null, int replacementPrice = 0)
    {
        var ware = new Ware(slot, item, price, max, replacement, replacementPrice);
        int at = Wares.FindIndex(w => w.Slot == slot);
        if (at < 0)
            Wares.Add(ware);
        else
            Wares[at] = ware;
        return this;
    }

    public bool CanAccess(Items items) => Region.CanEnter(Region.World.Locations, items) && (_requirement == null || _requirement(Region.World.Locations, items));

    /// <summary>What it sells, as places to go to.</summary>
    public IEnumerable<Location> Places()
    {
        foreach (var ware in Wares)
        {
            yield return Selling(ware.Slot.ToString(), ware.Item);
            if (ware.Replacement is not null)
                yield return Selling(ware.Slot + ".2", ware.Replacement);
        }
    }

    private Location Selling(string slot, Item item)
    {
        var place = new Location(Spot.Plain, $"{Name} - {slot}", Region).SetItem(item);
        return _requirement == null ? place : place.SetRequirements(_requirement);
    }

    /// <summary>The same shop for a copy of the world (<see cref="World.Copy"/>); it starts closed.</summary>
    public Shop Copy() => new(Kind, Name, _config, Keeper, _room, _door, Region, _writes) { Wares = Wares.ToList(), _requirement = _requirement };

    public void Write(RomWriter rom, int id, int sold, List<int> shops, List<int> wares)
    {
        foreach (var (at, bytes) in _writes)
            rom.Write(at, bytes);
        shops.AddRange([id, _room & 0xff, _room >> 8, _door, 0, (_config & 0xfc) + Wares.Count, Keeper, sold]);
        foreach (var ware in Wares)
            wares.AddRange([id, ware.Item.Number, ware.Price & 0xff, ware.Price >> 8, ware.Max, ware.Replacement?.Number ?? 0xff,
                ware.ReplacementPrice & 0xff, ware.ReplacementPrice >> 8]);
    }
}

/// <summary>Shops, in their order, by their names.</summary>
internal sealed class Shops : System.Collections.IEnumerable
{
    public List<Shop> List { get; } = new();
    public Shop this[string name] => List.Find(s => s.Name == name) ?? throw new KeyNotFoundException(name);
    public void Add(Shop shop) => List.Add(shop);
    public System.Collections.IEnumerator GetEnumerator() => List.GetEnumerator();
}
