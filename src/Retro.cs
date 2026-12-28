using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Retro in the game: the rupee bow (10 rupees an arrow, 50 a silver one, once the rupee quiver is bought; arrows
/// found are rupees), the shops' wares (the quiver, the universal keys, what replaces them), the universal keys.
/// </summary>
internal sealed class Retro
{
    private readonly ModContext _ctx;
    private readonly Action<string> _take, _give;
    private readonly Action _counts;
    private readonly Shops _seedShops;
    private List<ShopRecord> _shops = new();
    private GameRules _rules = new();
    // the take-any caves made: their room (a shop's copied), the entrance into it, the door now leading there
    private readonly Dictionary<int, int> _entrances = new();             // room -> entrance (made once)
    private readonly List<(int Door, int Entrance)> _redirected = new();   // door -> the entrance it led to before
    private readonly Dictionary<int, TakeAnyRecord> _takeAnys = new();     // room -> cave
    private Person _oldMan;                                                    // in the take-any cave Link is in

    /// <param name="take">The seed's location taken (the old man's sword, a cave of choice).</param>
    /// <param name="give">Gives Link an item of the seed.</param>
    /// <param name="giveAnother">Another player's item is bought: whose, and what.</param>
    /// <param name="counts">One more item among those collected.</param>
    public Retro(ModContext ctx, OwnItems items, Action<string> take, Action<string> give, Action<int, string, int> giveAnother, Action counts)
    {
        (_ctx, _take, _give, _counts) = (ctx, take, give, counts);
        _seedShops = new Shops(ctx, items, () => LastDoor, give, giveAnother, counts);
        Game.Events.World.DoorTaken.Subscribe(d => LastDoor = d.Door);
        // the take-any caves' old man (Aginah) where the shopkeeper of the room copied stood, centered on the
        // middle place (the shopkeeper stands 8 pixels to its left)
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (!Game.World.IsPlaying || !Game.World.IsIndoors || Game.World.Room is not RoomId here || !_takeAnys.ContainsKey((int)here) || _oldMan is { Exists: true })
                return;
            foreach (var keeper in Game.Actors.Sprites.Where(s => (int)s.GameType == 0xbb && s.Subtype2 == 0).Take(1))
                _oldMan = Game.Actors.Spawn(PersonId.Aginah, keeper.X + 8, keeper.Y);
        });
    }

    /// <summary>The player is in a shop of the seed, and sees what it sells.</summary>
    public Action<ShopRecord> Visited { get => _seedShops.Visited; set => _seedShops.Visited = value; }

    /// <summary>Goes up with each thing the seed's shops sell.</summary>
    public int Sales => _seedShops.Sales;

    // The door Link last came in by (kept with the file, for a state saved in a shop); -1: none yet.
    private int LastDoor
    {
        get => _ctx.FileData.Get("Door", -1);
        set { if (_shops.Count > 0) _ctx.FileData.Set("Door", value); }
    }

    /// <summary>The rupee quiver is had in this game file.</summary>
    private bool Quiver
    {
        get => _ctx.FileData.Get("Quiver", false);
        set { _ctx.FileData.Set("Quiver", value); Game.Items.Functions.RupeeQuiver = value; }
    }

    /// <summary>A player of the online game took theirs from a place of the shops, by its number among them all.</summary>
    public void TakeForAnother(int place) => _seedShops.TakeForAnother(place);
    public IEnumerable<(int Place, int Owner, string Item)> ForOthers(bool everything) => _seedShops.ForOthers(everything);

    // The game's items by the shopkeeper's subtype: their name and price as the seed names them.
    private static readonly Dictionary<int, (string Item, int Price)> kGameItems = new()
    {
        [7] = ("Red Potion", 150), [8] = ("Blue Shield", 50), [9] = ("Red Shield", 500), [10] = ("Small Heart", 10),
        [11] = ("Arrows (10)", 30), [12] = ("Bombs (10)", 50), [13] = ("Bee", 10),
    };

    /// <summary>The seed played: its shops, its take-any caves, the universal keys, the rupee bow (Game.Items.Functions.Reset
    /// first, by the items' strength).</summary>
    public void Apply(SeedRecord seed)
    {
        _shops = seed?.Shops ?? new();
        var caves = seed?.TakeAnys ?? new();
        _rules = seed?.Rules ?? new();
        _seedShops.Apply(seed);
        Game.Shops.Wares = _shops.Count + caves.Count > 0 ? Ware : null;
        Game.Shops.KeeperHidden = caves.Count > 0 ? (room, _) => _takeAnys.ContainsKey((int)room) : null;
        Game.World.Dungeons.UseUniversalKeys = seed?.Rules.UniversalKeys == true;   // one count of keys for every dungeon (a key found or bought outside adds to it)
        MakeTakeAnys(caves);
        if (seed?.Rules.RupeeBow != true)
            return;
        Game.Items.Functions.ArrowRupees = 10;
        Game.Items.Functions.SilverArrowRupees = 50;
        Game.Items.Functions.RupeeQuiver = Quiver;
        if (seed.Rules.AsTheirRoms)
            return;   // (its packs say it already, the rest is RomRules')
        // the arrows enemies drop and bushes hide: rupees (5 arrows -> blue, 10 -> red)
        var before = Game.Items.Functions.Prizes;
        Game.Items.Functions.Prizes = p => (before?.Invoke(p) ?? p) switch { 0xe1 => 0xda, 0xe2 => 0xdb, var q => q };
    }

    // The take-any caves: each one's door to a copy of a shop's room (the shopkeeper's three places its wares), the
    // doors of the seed before put back.
    private void MakeTakeAnys(List<TakeAnyRecord> caves)
    {
        foreach (var (door, entrance) in _redirected)
            Game.World.Entrances.RedirectDoor(door, (EntranceId)entrance);
        _redirected.Clear();
        _takeAnys.Clear();
        for (int n = 0; n < caves.Count; n++)
        {
            var cave = caves[n];
            // a room of its own whose low byte is the shop's (the shopkeeper puts out its items by it)
            int room = 0x7000 + (n + 1) * 0x100 + (cave.Room & 0xff);
            if (!_entrances.TryGetValue(room, out int entrance))
            {
                Game.World.Rooms[(RoomId)room].Set(Game.World.Rooms[(RoomId)cave.Room].Original);
                entrance = (int)Game.World.Entrances.AddLike((EntranceId)cave.Target, (RoomId)room);
                _entrances[room] = entrance;
            }
            // the seed's door: its place in the game's door table + 1 (that door only: the fairies' caves share an entrance)
            string label = cave.Name == "Old Man Sword Cave" ? "The old man's cave" : "A cave of choice";
            _redirected.Add((cave.Door - 1, (int)Game.World.Entrances.RedirectDoor(cave.Door - 1, (EntranceId)entrance, label)));
            _takeAnys[room] = cave;
        }
    }

    // A take-any cave's places: the old man's sword (or 300 rupees), or a blue potion and a heart container (one of
    // them: the other gone once one is taken), free.
    private ShopWare TakeAnyWare(TakeAnyRecord cave, int place)
    {
        if (place >= cave.Items.Count)
            return ShopWare.Nothing;
        string key = "TakeAny." + cave.Name;
        Func<bool> gone = () => _ctx.FileData.Get(key, false);
        string item = cave.Items[place];
        int receipt = item switch
        {
            "Progressive Sword" => Items.Receipt("ProgressiveSword"),
            "Rupees (300)" => 0x46,
            "Blue Potion" => 0x30,
            _ => 0x3e,   // the heart container
        };
        int level = Math.Clamp(Game.Items[Equipment.Sword] is { IsAtSmiths: true } ? 1 : Game.Items[Equipment.Sword].OwnedLevel + 1, 1, 4);
        return new ShopWare
        {
            Picture = item == "Progressive Sword" ? Game.Items[Equipment.Sword].IconAt(level) : Game.Items.ReceiptIcon((ReceiptId)receipt),
            Price = 0,
            CanBuy = item == "Blue Potion" ? () => EmptyBottle : null,
            Refusal = item == "Blue Potion" && _rules.AsTheirRoms ? MessageId.ShopNoEmptyBottle : null,
            Gone = gone,
            Bought = () =>
            {
                _ctx.FileData.Set(key, true);
                _take(cave.Name);
                if (cave.Counted)
                    _counts();
                if (_rules.AsTheirRoms && Roms.RomItems.OfArchipelago(item) is { } named)
                    _give(named);   // (counted among the seed's items)
                else
                    HandOver((ReceiptId)receipt);
            },
        };
    }

    private ShopWare Ware(ShopPlace place)
    {
        if (_takeAnys.TryGetValue((int)place.Room, out var cave))
            return TakeAnyWare(cave, place.Place);
        if (_seedShops.Kept)
            return _seedShops.Ware(place);
        // (the door tells apart the shops of one room, the four dark ones, the two caves: anywhere with the entrances shuffled)
        int door = LastDoor;
        var shop = _shops.FirstOrDefault(s => s.Room == (int)place.Room && (s.Room is not (0x10f or 0x112)
            || (s.Door >= 0 && door >= 0 ? s.Door == door : s.Area < 0 || s.Area == (int)place.Area)));
        if (shop == null || place.Place >= shop.Slots.Count)
            return null;
        Visited?.Invoke(shop);
        var slot = shop.Slots[place.Place];
        var (item, price) = (slot.Item, slot.Price);
        if (slot.Max > 0 && item == "Single Arrow" && Quiver)
        {
            if (slot.Replacement == null)
                return null;
            (item, price) = (slot.Replacement, slot.ReplacementPrice);
        }
        if (kGameItems.TryGetValue((int)place.Ware, out var game) && game == (item, price))
            return null;   // the game's own there
        return Make(item, price);
    }

    // What is bought or chosen, held up at once as in the game's own shops: with the Pegasus Boots, the A pressed for it
    // has just started a dash, and Link would not be free to receive it.
    private static void HandOver(ReceiptId receipt)
    {
        Game.Memory.link_player_handler_state = 0;
        Game.Link.Receive(receipt);
    }

    private static bool EmptyBottle => Game.Items.Bottles.Any(b => b.Content == BottleContent.Empty);

    private ShopWare Make(string item, int price)
    {
        int receipt = item switch
        {
            "Red Potion" => 0x2e, "Green Potion" => 0x2f, "Blue Potion" => 0x30, "Small Heart" => 0x42, "Bombs (10)" => 0x31,
            "Blue Shield" => 0x04, "Red Shield" => 0x05, "Bee" => 0x0e, "Arrows (10)" => 0x44, "Single Arrow" => 0x43,
            "Small Key (Universal)" => 0x24, _ => -1,
        };
        if (receipt < 0)
        {
            _ctx.LogWarning($"shop item '{item}': unknown, left as the game's");
            return null;
        }
        Func<bool> canBuy = item switch
        {
            "Red Potion" or "Green Potion" or "Blue Potion" or "Bee" => () => EmptyBottle,
            "Blue Shield" => () => Game.Items[Equipment.Shield].OwnedLevel == 0,
            "Red Shield" => () => Game.Items[Equipment.Shield].OwnedLevel < 2,
            "Single Arrow" => () => !Quiver,
            _ => null,
        };
        return new ShopWare
        {
            Picture = Game.Items.ReceiptIcon((ReceiptId)receipt),
            Price = price,
            CanBuy = canBuy,
            Bought = () =>
            {
                if (item == "Single Arrow")
                    Quiver = true;
                HandOver((ReceiptId)receipt);
            },
        };
    }
}
