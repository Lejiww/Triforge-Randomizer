using Triforge.Api;
using Cost = Triforge.Api.ShopCost;

namespace Randomizer;

/// <summary>
/// The shops of a seed read from its ROM, as that ROM keeps them: any item, asked in rupees or in anything else, sold so
/// many times then replaced, the capacity fairy and the witch among them.
/// </summary>
internal sealed class Shops
{
    private readonly ModContext _ctx;
    private readonly OwnItems _items;
    private readonly Func<int> _lastDoor;
    private readonly Action<string> _give;
    private readonly Action<int, string, int> _giveAnother;
    private readonly Action _counts;
    private List<ShopRecord> _shops = new();
    private GameRules _rules = new();

    /// <param name="lastDoor">The door Link last came in by, -1: not known.</param>
    /// <param name="give">Gives Link an item of the seed.</param>
    /// <param name="giveAnother">Another player's item is bought: whose, and what.</param>
    /// <param name="counts">One more item among those collected.</param>
    public Shops(ModContext ctx, OwnItems items, Func<int> lastDoor, Action<string> give, Action<int, string, int> giveAnother, Action counts) =>
        (_ctx, _items, _lastDoor, _give, _giveAnother, _counts) = (ctx, items, lastDoor, give, giveAnother, counts);

    /// <summary>The player is in a shop, and sees what it sells.</summary>
    public Action<ShopRecord> Visited { get; set; }

    /// <summary>Goes up with each thing sold.</summary>
    public int Sales { get; private set; }

    /// <summary>The seed played keeps its shops this way.</summary>
    public bool Kept { get; private set; }

    public void Apply(SeedRecord seed)
    {
        Kept = seed is { Rules.AsTheirRoms: true, Shops.Count: > 0 };
        _shops = Kept ? seed.Shops : new();
        _rules = seed?.Rules ?? new();
        Game.Shops.HappinessPondSells = _shops.Any(s => s.Upgrades);
        Game.Shops.KeeperSilent = Kept ? (room, area) => At(room, area) != null : null;
        Game.Shops.KeeperDark = Kept ? (room, area) => At(room, area)?.DarkKeeper : null;
    }

    // ---- where ----------------------------------------------------------------------------------------------------
    // (the door tells apart the shops of one room, anywhere with the entrances shuffled)
    private ShopRecord At(RoomId room, AreaId area)
    {
        int door = _lastDoor();
        return _shops.FirstOrDefault(s => s.Room == (int)room && (s.Door < 0 || (door >= 0 ? s.Door == door : s.Area < 0 || s.Area == (int)area)));
    }

    private Dictionary<int, int> Sold => _ctx.FileData.Get("Sold", new Dictionary<int, int>());

    private void Count(ShopRecord shop, int place)
    {
        var sold = Sold;
        place += shop.First;
        if (shop.Counted && sold.GetValueOrDefault(place) == 0)
            _counts();
        sold[place] = Math.Min(sold.GetValueOrDefault(place) + 1, 255);
        Sales++;
        _ctx.FileData.Set("Sold", sold);
    }

    /// <summary>What the shops hold for the other players of the multiworld, from 0: all of it, or what was sold.</summary>
    public IEnumerable<(int Place, int Owner, string Item)> ForOthers(bool everything)
    {
        var sold = Sold;
        foreach (var shop in _shops)
            for (int i = 0; i < shop.Slots.Count; i++)
                if (shop.Slots[i].Player > 0 && (everything || sold.GetValueOrDefault(shop.First + i) > 0) && Roms.RomItems.OfArchipelago(shop.Slots[i].Item) is { } item)
                    yield return (shop.First + i, shop.Slots[i].Player - 1, item);
    }

    /// <summary>Another player took theirs from this place, by its number among all the shops': it is sold.</summary>
    public void TakeForAnother(int place)
    {
        var sold = Sold;
        if (sold.GetValueOrDefault(place) > 0 || _shops.FirstOrDefault(s => place >= s.First && place < s.First + s.Slots.Count) is not { } shop || shop.Slots[place - shop.First].Player == 0)
            return;
        sold[place] = 1;
        Sales++;
        _ctx.FileData.Set("Sold", sold);
    }

    // ---- what is sold ---------------------------------------------------------------------------------------------
    /// <summary>What the seed sells there, null: nothing of it, the game's.</summary>
    public ShopWare Ware(ShopPlace place)
    {
        if (At(place.Room, place.Area) is not { } shop)
            return null;
        Visited?.Invoke(shop);
        if (place.Place >= shop.Slots.Count)
            return ShopWare.Nothing;
        var slot = shop.Slots[place.Place];
        int counted = shop.First + place.Place;
        bool over = slot.Max > 0 && Sold.GetValueOrDefault(counted) >= slot.Max;
        if (over && slot.Replacement == null)
            return ShopWare.Nothing;
        var (name, price, cost) = over ? (slot.Replacement, slot.ReplacementPrice, slot.ReplacementCost) : (slot.Item, slot.Price, slot.Cost);
        if (Roms.RomItems.OfArchipelago(name) is not { } item)
        {
            _ctx.LogWarning($"shop item '{name}': unknown, its place left empty");
            return ShopWare.Nothing;
        }
        int another = over ? 0 : slot.Player;   // (whose it is, when it is another player's of the multiworld)
        bool drunk = another == 0 && item is "RedPotion" or "GreenPotion" or "BluePotion" or "Bee" or "GoodBee";
        return new ShopWare
        {
            Shown = () => _items.Look(item),
            Price = cost == ShopCost.Rupees ? price : 0,
            Cost = Asked(cost, price),
            CanBuy = drunk ? () => Game.Items.Bottles.Any(b => b.Content == BottleContent.Empty) : null,
            Refusal = drunk ? MessageId.ShopNoEmptyBottle : null,
            Stays = drunk,
            // the single arrows of all the shops are one and the same
            Gone = !over && OneArrow(slot) ? () => Sold.GetValueOrDefault(counted) > 0 : null,
            Bought = () =>
            {
                Count(shop, place.Place);
                if (!over && OneArrow(slot))
                    foreach (var other in _shops)
                        for (int i = 0; i < other.Slots.Count; i++)
                            if (OneArrow(other.Slots[i]) && Sold.GetValueOrDefault(other.First + i) == 0)
                                Count(other, i);
                if (another > 0)
                {
                    _giveAnother(another - 1, item, counted);
                    return;
                }
                _ctx.FileData.Set("Bought", _ctx.FileData.Get("Bought", new List<string>()).Append(item).ToList());
                _give(item);
            },
        };
    }

    private bool OneArrow(ShopSlotRecord slot) => _rules.RupeeBow && slot.Max > 0 && slot.Item == "Single Arrow";

    // ---- what is asked --------------------------------------------------------------------------------------------
    private Cost Asked(ShopCost cost, int price)
    {
        var link = Game.Link;
        var items = Game.Items;
        return cost switch
        {
            // (hearts and magic: 8 for each one shown; Link never gives his last heart)
            ShopCost.Hearts => new(() => ItemPictures.Small(ReceiptId.Heart), price / 8, () => link.Health > price, () => link.Health -= price),
            ShopCost.Magic => new(() => ItemPictures.Small(ReceiptId.SmallMagic), price / 8, () => link.Magic >= price, () => link.Magic -= price),
            ShopCost.Bombs => new(() => items.BombIcon, price, () => link.Bombs >= price, () => link.Bombs -= price),
            ShopCost.Arrows => new(() => items.ArrowIcon, price, () => link.Arrows >= price, () => link.Arrows -= price),
            ShopCost.HeartContainer => new(() => items.ReceiptIcon(ReceiptId.HeartContainer), price / 8, () => link.MaxHealth >= price, () =>
            {
                link.MaxHealth -= price;
                link.Health = Math.Min(link.Health, link.MaxHealth);
            }),
            ShopCost.BombUpgrade => new(() => _items.Look("BombUpgrade5"), price, () => _items.MoreBombs >= price, () => _items.AddBombs(-price, 0)),
            ShopCost.ArrowUpgrade => new(() => _items.Look("ArrowUpgrade5"), price, () => _items.MoreArrows >= price, () => _items.AddArrows(-price, 0)),
            ShopCost.Keys => new(() => items.KeyIcon, price, () => Keys >= price, () => Keys -= price),
            ShopCost.Potion => new(() => items.ReceiptIcon(s_potions[Math.Clamp(price, 0, 5)]), 0, () => InHand(price),
                () => items.Bottles[Game.Memory.link_item_bottle_index - 1].Content = BottleContent.Empty),
            ShopCost.Item => new(null, 0, () => Game.Memory.current_item_y != price, () => { }),   // (any item in hand but this one: so has Archipelago's ROM)
            _ => null,
        };
    }

    private static int Keys { get => Game.World.Dungeons.UniversalKeyCount; set => Game.World.Dungeons.UniversalKeyCount = value; }

    // The bottle on the Y button holds what is asked (red, green, blue, a fairy, a bee, a good bee).
    private static bool InHand(int what) => Game.Memory.link_item_bottle_index is > 0 and <= 4 and var at
        && Game.Items.Bottles[at - 1].Content == BottleContent.RedPotion + what;

    private static readonly ReceiptId[] s_potions =
    {
        ReceiptId.RedPotion, ReceiptId.GreenPotion, ReceiptId.BluePotion, ReceiptId.BottleWithFairy, ReceiptId.BottleWithBee, ReceiptId.BottleWithGoodBee,
    };
}
