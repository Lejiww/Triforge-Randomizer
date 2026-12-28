// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Globalization;

namespace Randomizer.Alttpr;

/// <summary>
/// The game's world as the site's rules see it: its regions and their places, its shops, its settings. Asked again and
/// again what can be reached with such items (<see cref="CollectItems"/>), it is what the items are placed by.
/// </summary>
internal sealed class World
{
    private readonly Dictionary<string, object> _settings;
    private readonly Item[] _items = Alttpr.Item.All();
    private readonly List<Region> _regions = new();
    private readonly Dictionary<string, Region> _regionsByName = new();
    private List<Location> _collectable;
    private int _collected;

    /// <summary>"standard", "open", "inverted" or "retro".</summary>
    public string State { get; }
    public bool IsInverted => State == "inverted";
    public bool IsStandard => State is not ("open" or "inverted" or "retro");
    public Dice Dice { get; }
    public Dictionary<string, Boss> Bosses { get; }
    public Places Locations { get; } = new();
    public List<Shop> Shops { get; } = new();
    public IReadOnlyList<Region> Regions => _regions;

    /// <summary>Whether a place whose item is not known holds this one (<see cref="Location.Unseen"/>).</summary>
    public Func<Location, Item, bool> Believes { get; set; }

    /// <summary>What the player starts with, in the order it was given.</summary>
    public List<Item> Equipped { get; private set; } = new();

    /// <summary>What the enemies drop, by pack then in its order (null: still to draw).</summary>
    public Dictionary<string, string[]> Drops { get; } = new[]
    {
        ("0", 8), ("1", 8), ("2", 8), ("3", 8), ("4", 8), ("5", 8), ("6", 8), ("pull", 3), ("crab", 2), ("stun", 1), ("fish", 1),
    }.ToDictionary(p => p.Item1, p => new string[p.Item2]);

    public Dictionary<string, string> TextsSaid { get; } = new();
    public Dictionary<string, string> Credits { get; } = new();

    /// <param name="settings">The settings by the site's names ("mode.weapons", "crystals.ganon"...): kept, not copied.</param>
    public World(string state, Dictionary<string, object> settings, Dice dice)
    {
        (State, _settings, Dice) = (state, settings, dice);
        settings["mode.state"] = state;
        settings.TryAdd("difficulty", "normal");
        settings.TryAdd("logic", "NoGlitches");
        settings.TryAdd("goal", "ganon");
        bool retro = state == "retro";
        if (retro)
            foreach (var asked in new[] { "rom.rupeeBow", "rom.genericKeys", "region.takeAnys", "region.wildKeys" })
                settings[asked] = true;
        Bosses = Boss.All(this);
        foreach (var (name, region) in IsInverted ? Inverted() : Upright(IsStandard))
        {
            _regions.Add(region);
            _regionsByName.Add(name, region);
        }
        foreach (var region in _regions)
        {
            if (Text("logic") != "NoLogic")
                region.Initialize();
            foreach (var place in region.Locations.List)
                Locations.Add(place);
            Shops.AddRange(region.Shops.List);
        }
        Consequences();
        if (retro && Text("difficulty") != "custom")
            RetroPool();
    }

    private IEnumerable<(string, Region)> Upright(bool standard) =>
    [
        ("North East Light World", new Standard.LightWorldNorthEast(this)),
        ("North West Light World", new Standard.LightWorldNorthWest(this)),
        ("South Light World", new Standard.LightWorldSouth(this)),
        ("Escape", standard ? new Standard.HyruleCastleEscape(this) : new Open.HyruleCastleEscape(this)),
        ("Eastern Palace", new Standard.EasternPalace(this)),
        ("Desert Palace", new Standard.DesertPalace(this)),
        ("West Death Mountain", new Standard.LightWorldDeathMountainWest(this)),
        ("East Death Mountain", new Standard.LightWorldDeathMountainEast(this)),
        ("Tower of Hera", new Standard.TowerOfHera(this)),
        ("Hyrule Castle Tower", new Standard.HyruleCastleTower(this)),
        ("East Dark World Death Mountain", new Standard.DarkWorldDeathMountainEast(this)),
        ("West Dark World Death Mountain", new Standard.DarkWorldDeathMountainWest(this)),
        ("North East Dark World", new Standard.DarkWorldNorthEast(this)),
        ("North West Dark World", new Standard.DarkWorldNorthWest(this)),
        ("South Dark World", new Standard.DarkWorldSouth(this)),
        ("Mire", new Standard.DarkWorldMire(this)),
        ("Palace of Darkness", new Standard.PalaceOfDarkness(this)),
        ("Swamp Palace", new Standard.SwampPalace(this)),
        ("Skull Woods", new Standard.SkullWoods(this)),
        ("Thieves Town", new Standard.ThievesTown(this)),
        ("Ice Palace", new Standard.IcePalace(this)),
        ("Misery Mire", new Standard.MiseryMire(this)),
        ("Turtle Rock", new Standard.TurtleRock(this)),
        ("Ganons Tower", new Standard.GanonsTower(this)),
        ("Medallions", new Standard.Medallions(this)),
        ("Fountains", new Standard.Fountains(this)),
    ];

    private IEnumerable<(string, Region)> Inverted() =>
    [
        ("North East Light World", new Inverted.LightWorldNorthEast(this)),
        ("North West Light World", new Inverted.LightWorldNorthWest(this)),
        ("South Light World", new Inverted.LightWorldSouth(this)),
        ("Escape", new Inverted.HyruleCastleEscape(this)),
        ("Eastern Palace", new Inverted.EasternPalace(this)),
        ("Desert Palace", new Inverted.DesertPalace(this)),
        ("West Death Mountain", new Inverted.LightWorldDeathMountainWest(this)),
        ("East Death Mountain", new Inverted.LightWorldDeathMountainEast(this)),
        ("Tower of Hera", new Inverted.TowerOfHera(this)),
        ("Hyrule Castle Tower", new Inverted.HyruleCastleTower(this)),
        ("East Dark World Death Mountain", new Inverted.DarkWorldDeathMountainEast(this)),
        ("West Dark World Death Mountain", new Inverted.DarkWorldDeathMountainWest(this)),
        ("North East Dark World", new Inverted.DarkWorldNorthEast(this)),
        ("North West Dark World", new Inverted.DarkWorldNorthWest(this)),
        ("South Dark World", new Inverted.DarkWorldSouth(this)),
        ("Mire", new Inverted.DarkWorldMire(this)),
        ("Palace of Darkness", new Inverted.PalaceOfDarkness(this)),
        ("Swamp Palace", new Inverted.SwampPalace(this)),
        ("Skull Woods", new Inverted.SkullWoods(this)),
        ("Thieves Town", new Inverted.ThievesTown(this)),
        ("Ice Palace", new Inverted.IcePalace(this)),
        ("Misery Mire", new Inverted.MiseryMire(this)),
        ("Turtle Rock", new Inverted.TurtleRock(this)),
        ("Ganons Tower", new Inverted.GanonsTower(this)),
        ("Medallions", new Standard.Medallions(this)),
        ("Fountains", new Standard.Fountains(this)),
    ];

    // ---- the settings

    // What a goal or a logic says by itself.
    private object Own(string key)
    {
        var goal = (_settings["goal"] as string) switch { "triforce-hunt" => (30, 20), "ganonhunt" => (50, 40), _ => (0, 0) };
        if (goal.Item1 > 0)
            switch (key)
            {
                case "item.count.TriforcePiece": return goal.Item1;
                case "item.Goal.Required": return goal.Item2;
                case "item.Goal.Icon": return "triforce";
            }
        if (!key.StartsWith("can", StringComparison.Ordinal))
            return null;
        bool overworld = key is "canSuperBunny" or "canFakeFlipper" or "canSuperSpeed" or "canBootsClip" or "canMirrorClip" or "canWaterWalk" or "canDungeonRevive";
        bool given = (_settings["logic"] as string) switch
        {
            "OverworldGlitches" => overworld,
            "HybridMajorGlitches" => overworld || key == "canOneFrameClipUW",
            "MajorGlitches" => overworld || key is "canMirrorWrap" or "canOWYBA" or "canOneFrameClipOW" or "canOneFrameClipUW" or "canTransitionWrapped",
            _ => false,
        };
        return given ? true : null;
    }

    /// <summary>A setting as it was given, null when nothing says it.</summary>
    public object Setting(string key)
    {
        if (!_settings.TryGetValue(key, out var value))
            _settings[key] = value = Own(key);
        return value;
    }

    public bool On(string key, bool absent = false) => Setting(key) switch
    {
        null => absent, bool b => b, int i => i != 0, string s => s is not ("" or "0"), _ => true,
    };

    public string Text(string key, string absent = null) => Setting(key) switch { null => absent, string s => s, var other => Convert.ToString(other, CultureInfo.InvariantCulture) };

    /// <summary>A setting that is a number: null when it is not said, or left empty.</summary>
    public int? Number(string key) => Setting(key) switch
    {
        null => null, int i => i, bool b => b ? 1 : 0, string s => int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : null, _ => null,
    };

    public int Number(string key, int absent) => Number(key) ?? absent;

    public void Set(string key, object value) => _settings[key] = value;

    // What some settings change of the others.
    private void Consequences()
    {
        int freeText = Number("rom.freeItemText", 0), freeMenu = Number("rom.freeItemMenu", 0);
        string dungeons = Text("dungeonItems");
        if (dungeons == "full")
        {
            Set("region.wildBigKeys", true);
            freeText |= 0x18;
            freeMenu |= 0x02;
        }
        if (dungeons is "full" or "mcs")
        {
            Set("region.wildKeys", true);
            freeText |= 0x11;
            freeMenu |= 0x01;
        }
        if (dungeons is "full" or "mcs" or "mc")
        {
            Set("region.wildMaps", true);
            Set("rom.mapOnPickup", true);
            Set("region.wildCompasses", true);
            Set("rom.dungeonCount", "pickup");
            freeText |= 0x16;
            freeMenu |= 0x0c;
        }
        bool glitched = Text("logic") is "HybridMajorGlitches" or "MajorGlitches" or "NoLogic" || On("canOneFrameClipUW");
        if (glitched)
            freeMenu |= 0x10;
        Set("rom.freeItemText", freeText);
        Set("rom.freeItemMenu", freeMenu);
        foreach (string what in new[] { "Keys", "BigKeys", "Compasses", "Maps" })
            if (Setting("rom.vanilla" + what) == null)
                Set("rom.vanilla" + what, !On("region.wild" + what) && glitched);

        // (left empty in the Customizer: as if it was not said)
        foreach (string what in new[] { "Sword", "Armor", "Shield", "Bow", "BossHeartContainer", "PieceOfHeart" })
            if (Setting("item.overflow.count." + what) is "")
                _settings.Remove("item.overflow.count." + what);
        void Limits(int sword, int armor, int shield, int bow, int hearts, int pieces)
        {
            Set("item.overflow.count.Sword", sword);
            Set("item.overflow.count.Armor", armor);
            Set("item.overflow.count.Shield", shield);
            Set("item.overflow.count.Bow", bow);
            Set("item.overflow.count.BossHeartContainer", hearts);
            Set("item.overflow.count.PieceOfHeart", pieces);
        }
        switch (Text("item.pool"))
        {
            case "superexpert": Limits(2, 0, 0, 1, 0, 0); Set("shops.HardMode", true); break;
            case "expert": Limits(2, 0, 1, 1, 2, 8); Set("shops.HardMode", true); break;
            case "hard": Limits(3, 0, 2, 1, 6, 16); Set("shops.HardMode", true); break;
            case "crowd_control":
                Limits(4, 1, 0, 1, 1, 20);
                Set("item.count.BugCatchingNet", 0);
                Set("item.count.HalfMagic", 0);
                Set("item.count.CaneOfByrna", 0);
                Set("item.count.Cape", 0);
                Set("item.count.TwentyRupees2", 4);
                break;
        }
        void Works(int cape, int capeHalf, int capeQuarter, int powder, int health, int magic, int stun)
        {
            Set("rom.CapeMagicUsage.Normal", cape);
            Set("rom.CapeMagicUsage.Half", capeHalf);
            Set("rom.CapeMagicUsage.Quarter", capeQuarter);
            Set("rom.CaneOfByrnaInvulnerability", false);
            Set("rom.PowderedSpriteFairyPrize", powder);
            Set("rom.BottleFill.Health", health);
            Set("rom.BottleFill.Magic", magic);
            Set("rom.CatchableFairies", false);
            Set("rom.CatchableBees", true);
            Set("rom.StunItems", stun);
            Set("rom.SilversOnlyAtGanon", true);
            Set("rom.NoFarieDrops", true);
        }
        switch (Text("item.functionality"))
        {
            case "superexpert": Works(1, 2, 2, 0x79, 0, 0, 0); break;      // (bees; bottles fill nothing)
            case "expert": Works(2, 4, 8, 0xd8, 0x20, 0x20, 0); break;     // (a heart; 4 hearts, a quarter of the magic)
            case "hard": Works(2, 4, 8, 0xd8, 0x38, 0x40, 2); break;       // (a heart; 7 hearts, half of the magic)
        }

        bool basic = Text("itemPlacement") == "basic", swordless = Text("mode.weapons") == "swordless";
        Set("region.requireBetterBow", basic || swordless);
        Set("region.requireBetterSword", basic);
        if (swordless)
            Set("item.overflow.count.Bow", 2);
        if (basic)
            Set("region.forceSkullWoodsKey", true);
    }

    // Keys are bought: there are fewer to find.
    private void RetroPool()
    {
        string pool = Text("item.pool");
        if (pool is not ("hard" or "expert" or "crowd_control" or "normal"))
            return;
        Set("item.count.KeyD1", 0);
        Set("item.count.KeyA2", 0);
        bool harder = pool is "hard" or "expert";
        if (harder)
        {
            Set("item.count.KeyD7", 0);
            Set("item.count.KeyD2", 0);
        }
        Set("item.count.TwentyRupees2", (harder ? 15 : 10) + Number("item.count.TwentyRupees2", 0));
    }

    // ---- what it is made of

    public Item Item(Id id) => _items[(int)id];

    public Item Item(string name) => Enum.TryParse<Id>(name, out var id) && Enum.IsDefined(id) ? Item(id) : throw new Gen.FillException("unknown item: " + name);

    public Region GetRegion(string name) => _regionsByName[name];
    public Shop GetShop(string name) => Shops.Find(s => s.Name == name) ?? throw new KeyNotFoundException(name);

    public List<Location> EmptyLocations() => Locations.List.FindAll(l => !l.HasItem());
    public List<Location> LocationsWith(Item item) => Locations.List.FindAll(l => l.HasItem(item));

    /// <summary>The same world with the same items, to be emptied without harm (<see cref="Playthrough"/>).</summary>
    public World Copy()
    {
        var copy = new World(State, new(_settings), Dice);
        for (int i = 0; i < Locations.Count; i++)
            copy.Locations.List[i].SetItem(Locations.List[i].Item);
        for (int i = 0; i < Shops.Count; i++)
            copy.Shops[i] = Shops[i].Copy();
        foreach (var (name, level) in Fights)
            copy.GetRegion(name).SetBoss(GetRegion(name).BossAt(level), level);
        copy.Equipped = Equipped.ToList();
        return copy;
    }

    /// <summary>Where a boss is fought, besides Agahnim's two.</summary>
    public static readonly (string Region, string Level)[] Fights =
    [
        ("Eastern Palace", ""), ("Desert Palace", ""), ("Tower of Hera", ""), ("Palace of Darkness", ""), ("Swamp Palace", ""), ("Skull Woods", ""),
        ("Thieves Town", ""), ("Ice Palace", ""), ("Misery Mire", ""), ("Turtle Rock", ""), ("Ganons Tower", "bottom"), ("Ganons Tower", "middle"),
        ("Ganons Tower", "top"),
    ];

    // ---- the pools

    private List<Item> Pool((Id Item, int Count)[] pool)
    {
        var items = new List<Item>();
        foreach (var (id, count) in pool)
            for (int i = Math.Min(Number("item.count." + (id == Pools.AnyBottle ? "BottleWithRandom" : id.ToString()), count), 216); i > 0; i--)
                items.Add(id == Pools.AnyBottle ? Bottle() : Item(id));
        return items;
    }

    public List<Item> AdvancementPool() => Pool(Pools.Advancement);
    public List<Item> NicePool() => Pool(Pools.Nice);
    public List<Item> JunkPool() => Pool(Pools.Junk);
    public List<Item> DungeonPool() => Pool(Pools.Dungeon);

    public List<string> DropPool()
    {
        var drops = new List<string>();
        foreach (var (drop, count) in Pools.Drops)
            for (int i = Math.Min(Number("drop.count." + drop, count), 63); i > 0; i--)
                drops.Add(drop);
        return Dice.Shuffle(drops);
    }

    private static readonly Id[] s_bottles =
    [
        Id.Bottle, Id.BottleWithRedPotion, Id.BottleWithGreenPotion, Id.BottleWithBluePotion, Id.BottleWithBee, Id.BottleWithGoldBee, Id.BottleWithFairy,
    ];

    /// <summary>A bottle and what it holds (<paramref name="filled"/>: something, for sure).</summary>
    public Item Bottle(bool filled = false) => Item(s_bottles[Dice.Between(filled ? 1 : 0, s_bottles.Length - (On("rom.CatchableFairies", true) ? 1 : 2))]);

    // ---- what can be reached

    /// <summary>Every place an item is taken from, the shops' too.</summary>
    public List<Location> Collectable => _collectable ??=
    [
        .. Locations.List.Where(l => l.Spot is not (Spot.Medallion or Spot.Fountain) && !l.Collected),
        .. Shops.SelectMany(s => s.Places()),
    ];

    public void ResetCollected()
    {
        foreach (var place in Collectable)
            place.Collected = false;
        _collected = 0;
    }

    /// <summary>All that can be had from these items on, those the player starts with included: each place gives its item
    /// once, until <see cref="ResetCollected"/>.</summary>
    public Items CollectItems(Items from = null)
    {
        var items = from == null ? new Items(Equipped) : from.Merge(Equipped);
        Collect(items, null);
        return items;
    }

    /// <summary>What these items give access to, alone.</summary>
    public Items CollectOthers(Items from)
    {
        var found = new Items();
        Collect(from.Copy(), found);
        return found;
    }

    private void Collect(Items items, Items found)
    {
        var left = Collectable.FindAll(l => l.HasItem() && !l.Collected);
        var reached = new List<Location>();
        do
        {
            reached.Clear();
            left.RemoveAll(place =>
            {
                bool can = place.CanAccess(items);
                if (can)
                    reached.Add(place);
                return can;
            });
            foreach (var place in reached)
            {
                place.Collected = true;
                _collected++;
                items.Add(place.Item);
                found?.Add(place.Item);
            }
        } while (reached.Count > 0);
    }

    public bool Wins(Items items) => items.Has(Id.Triforce)
        || GetRegion("North East Light World").CanEnter(Locations, items) && Text("goal") == "triforce-hunt" && items.Has(Id.TriforcePiece, Number("item.Goal.Required"));

    /// <summary>Whether the goal is reached with these items and all they lead to.</summary>
    public bool WinsFrom(Items items) => Wins(CollectItems(items));

    /// <summary>Whether the seed can be finished.</summary>
    public bool Winnable()
    {
        ResetCollected();
        var items = new Items(Equipped);
        return Wins(items.Merge(CollectOthers(items)));
    }
}
