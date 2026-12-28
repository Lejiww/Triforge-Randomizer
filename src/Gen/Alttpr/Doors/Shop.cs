// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal enum ShopType { Shop, TakeAny, UpgradeShop }

/// <summary>What a shop sells in one of its three places, and what comes after it once it was bought so many times.</summary>
internal sealed record Ware(string Item, int Price, int Max = 0, string Replacement = null, int ReplacementPrice = 0, bool Given = false);

internal sealed class Shop(Region region, int room, ShopType type, int keeper, bool replaceable)
{
    public Region Region => region;
    public ShopType Type => type;
    public bool Replaceable => replaceable;
    public bool Active { get; set; }
    public Ware[] Wares { get; set; } = new Ware[3];

    public int Count => Wares[2] != null ? 3 : Wares[1] != null ? 2 : Wares[0] != null ? 1 : 0;

    /// <summary>The same shop in another world.</summary>
    public Shop In(Region other) => new(other, room, type, keeper, replaceable);

    public bool HasUnlimited(string item)
    {
        foreach (var ware in Wares)
            if (ware != null && (ware.Max != 0 && ware.Replacement == item || ware.Item == item))
                return true;
        return false;
    }

    /// <summary>Its number, its room, its door, its kind, who keeps it, where the save counts what it sold.</summary>
    public int[] Bytes(int number, int saved)
    {
        var ways = region.Entrances;
        int config = Count, door = 0;
        if (ways.Count == 1 && Doors.DoorAddresses.TryGetValue(ways[0].Name, out var way))
            door = way.Id + 1;
        else
            config |= 0x40;   // (whatever the door is)
        config |= type switch { ShopType.TakeAny => 0x80, ShopType.UpgradeShop => 0x10, _ => 0 };
        return [number, room & 0xFF, room >> 8, door, 0x00, config, keeper, saved];
    }
}
