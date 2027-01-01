using Randomizer.Archipelago;
using Randomizer.Options;

namespace Randomizer.Tracking;

using Items = Archipelago.Items;
using Places = Archipelago.Places;

/// <summary>Whether one can go somewhere: no, perhaps (it depends on something not seen yet), yes.</summary>
internal enum Reach { No, Maybe, Yes }

/// <summary>Where Link can go with what he has, by the rules of the seed's randomizer.</summary>
internal abstract class Logic
{
    /// <summary>A place of the seed, by the seed's name of it.</summary>
    public abstract Reach Of(string place);

    /// <summary>A door or a hole of the overworld, by the logic's name of it: whether one can go before it and in.</summary>
    public abstract Reach OfDoor(string door);

    public static Logic Make(SeedRecord record, SeedLogic logic, Sight sight) => logic.Site == null ? new WorldLogic(record, logic, sight)
        : record.Entrances == null && logic.Pots == Alttpr.Doors.Pots.Off ? new SiteLogic(record, logic, sight) : new DoorLogic(record, logic, sight);

    /// <summary>The doors of the seed, null when all of them lead where they always did.</summary>
    public virtual Ways Ways => null;
}

/// <summary>
/// Archipelago's rules. The seed's world is made twice from what the player knows of it, all the rest taken as
/// the worst it can be, then as the best: what the worst world lets him do is sure, what only the best one does depends on
/// something he has not seen.
/// </summary>
internal sealed class WorldLogic : Logic
{
    private readonly Known _worst, _best;
    // (a seed of the beta with mixed weapons or puzzles: these rules do not know them, so nothing is sure)
    private readonly Reach _sure;

    public WorldLogic(SeedRecord record, SeedLogic logic, Sight sight)
    {
        _sure = record.Rules.WeaponsMixed || record.EnemyWorld?.Puzzles != null ? Reach.Maybe : Reach.Yes;
        _worst = new Known(record, logic, sight, Guess.Worst);
        _best = new Known(record, logic, sight, Guess.Best);
    }

    public override Reach Of(string place) => _worst.Reaches(place) ? _sure : _best.Reaches(place) ? Reach.Maybe : Reach.No;

    public override Reach OfDoor(string door) => _worst.Opens(door) ? _sure : _best.Opens(door) ? Reach.Maybe : Reach.No;

    public override Ways Ways => _worst.Ways;

    /// <summary>The world as it is surely known, for where things are.</summary>
    public Known World => _worst;
    public Known Best => _best;
}

/// <summary>A seed's world made from what is known of it, the rest taken one way or the other.</summary>
internal sealed class Known
{
    private const int Me = 1, Another = 2;
    private const string Sanctuary = "Inverted Dark Sanctuary";
    private readonly World _world;
    private readonly State _state;
    private readonly SeedRecord _record;
    private readonly Dictionary<string, Location> _places = new();
    private readonly HashSet<int> _doors;

    public Ways Ways { get; private set; }
    public World World => _world;
    public State State => _state;

    public Known(SeedRecord record, SeedLogic logic, Sight sight, Guess guess)
    {
        (_record, _doors) = (record, sight.Doors);
        var wishes = new Wishes(Settings(record, logic, guess)) { EntranceShuffle = "vanilla" };
        var all = new Multiworld(1, [new Player("Link", wishes)], guess: guess);
        _world = all.Worlds[Me];
        WorldMaker.Prepare(_world, new());
        _world.FixTrockDoors = logic.Doors != "vanilla" || wishes.Mode == "inverted";
        _world.FixPalaceOfDarknessExit = logic.Doors is not ("vanilla" or "simple" or "restricted" or "dungeons_simple");
        WorldMaker.MakeRegions(_world);
        wishes.EntranceShuffle = logic.Doors;
        _world.FixFakeWorld = wishes.GlitchesRequired is "no_glitches" or "minor_glitches"
            || logic.Doors is not ("vanilla" or "dungeons_simple" or "dungeons_full" or "simple" or "restricted" or "full");
        _world.OfTheFirst = record.Origin == SeedOrigin.Triforge;
        _world.CanTakeDamage = record.Rules.Clock is not { At0: TimeOut.OneHit };
        Ways = new Ways(record, logic, new(_world.Entrances.Select(e => (e.Name, e.ParentRegion.Name, e.ConnectedRegion?.Name)).ToList(), _world.Regions.Select(r => r.Name).ToHashSet(),
            _world.Regions.Where(r => r.Type == RegionType.Dungeon).Select(r => r.Name).ToHashSet()));
        if (record.Entrances != null)
            Mix(record, logic, sight, guess);
        Fill(record, logic, sight, guess);
        _world.Medallions = (sight.Mire, sight.TurtleRock);
        if (logic.MixedBosses)
            Bosses(sight);
        if (logic.MixedShops)
            Sell(sight, guess);
        foreach (var location in _world.Locations)
            _places.TryAdd(Gen.SpoilerWriter.LocationName(location.Name), location);
        Everything(all);
        new Rules(_world).SetAll();
        _state = Now(all, sight);
    }

    public bool Reaches(string place) => _places.TryGetValue(place, out var location) ? location.CanReach(_state)
        : CaveOf(place) is { } cave ? cave.CanReach(_state) : _world.Guess == Guess.Best;

    public bool Opens(string door) => _world.Entrances.FirstOrDefault(e => e.Name == door)?.CanReach(_state) == true;

    /// <summary>The region a place is in, null for one this world does not have.</summary>
    public Region RegionOf(string place) => _places.TryGetValue(place, out var location) ? location.ParentRegion
        : CaveOf(place)?.ParentRegion;

    // The door of a cave of choice, once it was found (the Links House of the inverted world is where the bomb shop was).
    private Entrance CaveOf(string place) => _record.TakeAnys.Find(t => t.Name == place) is not { } cave || !_doors.Contains(cave.Door - 1) ? null
        : _world.Entrances.FirstOrDefault(e => Links.IsDoor(e.Name) && Links.DoorOf(e.Name) is { Hole: null } door && door.Id == cave.Door - 1) ?? _world.Entrances.FirstOrDefault(e => e.Name == cave.Cave);

    // ---- the settings -------------------------------------------------------------------------------------------------
    private static OptionSet Settings(SeedRecord record, SeedLogic logic, Guess guess)
    {
        var rules = record.Rules;
        var set = OptionLists.Archipelago.Default.Copy();
        void On(string key, bool value) => set[key] = value ? "true" : "false";
        set["mode"] = rules.Start switch { StoryStart.Rain => "standard", StoryStart.Inverted => "inverted", _ => "open" };
        // (a seed that promises nothing: sure without a glitch, perhaps with all of them)
        set["glitches_required"] = logic.Glitches != "no_logic" ? logic.Glitches : guess == Guess.Worst ? "no_glitches" : "hybrid_major_glitches";
        set["dark_room_logic"] = logic.DarkRooms;
        set["small_key_shuffle"] = rules.UniversalKeys ? "universal" : "original_dungeon";
        set["item_functionality"] = rules.Strength switch { ItemStrength.Easy => "easy", ItemStrength.Hard => "hard", ItemStrength.Expert => "expert", _ => "normal" };
        set["enemy_health"] = logic.FoesHealth;
        set["item_pool"] = logic.Pool;
        set["crystals_needed_for_gt"] = (rules.GanonCrystalsHidden && record.Origin != SeedOrigin.Triforge ? guess == Guess.Worst ? 7 : 0
            : rules.TowerCrystals).ToString();
        set["open_pyramid"] = rules.PyramidOpen ? "open" : "closed";
        On("retro_bow", rules.RupeeBow);
        On("swordless", rules.Swordless);
        On("bombless_start", rules.Bombs == 0);
        On("key_drop_shuffle", logic.KeyDrops);
        On("enemy_shuffle", logic.MixedFoes);
        On("pot_shuffle", logic.MixedPots);
        set["shuffle_capacity_upgrades"] = logic.MixedUpgrades ? "on" : "off";
        return set;
    }

    // ---- the doors ----------------------------------------------------------------------------------------------------
    // Those gone through lead where they do. The others, at worst, lead nowhere; at best, to every place whose door was
    // not found, and out of it before every door not gone through.
    private void Mix(SeedRecord record, SeedLogic logic, Sight sight, Guess guess)
    {
        var unseen = _world.Add(new Region(World.Unseen, RegionType.Cave, "", _world));
        if (guess == Guess.Worst)
            _world.AddExit(_world.Start, World.Unseen).Connect(unseen);
        var nowhere = _world.Add(new Region("Nowhere", RegionType.Cave, "", _world));
        var beyond = guess == Guess.Best ? unseen : nowhere;

        // what the doors gone through and the ways out taken tell, both ways when each leads back to the other
        var (inside, outside) = (new Dictionary<string, string>(), new Dictionary<string, string>());
        foreach (string door in Ways.Mixed.Where(d => Tracking.Ways.Taken(d, sight)))
            if (Ways.Behind(door) is { } to)
            {
                inside[door] = to;
                if (!logic.OneWay && Ways.Out.Contains(to) && Ways.ComesOut(to) == door)
                    outside[to] = door;
            }
        foreach (string way in Ways.Out.Where(w => Tracking.Ways.Left(w, sight)))
            if (Ways.ComesOut(way) is { } door)
            {
                outside[way] = door;
                if (!logic.OneWay && Ways.Mixed.Contains(door) && Ways.Behind(door) == way)
                    inside[door] = way;
            }

        // (where a name of the inside is, before anything moves)
        var region = Ways.Inside.ToDictionary(i => i, i => _world.Region(Ways.RegionOf(i)));
        foreach (string way in Ways.Out)
        {
            var from = _world.Entrance(way);
            from.Disconnect();
            from.Connect(outside.TryGetValue(way, out string door) ? _world.Entrance(door).ParentRegion : beyond);
        }
        // (the dark sanctuary's way out is told by its door alone)
        if (Ways.Inside.Contains(Sanctuary))
        {
            var from = _world.Entrance(Sanctuary + " Exit");
            from.Disconnect();
            from.Connect(inside.FirstOrDefault(i => i.Value == Sanctuary).Key is { } door ? _world.Entrance(door).ParentRegion : beyond);
        }
        var before = new HashSet<Region>();
        foreach (string door in Ways.Mixed)
        {
            var way = _world.Entrance(door);
            way.Disconnect();
            // (a cave of choice leads nowhere else)
            bool cave = Tracking.Ways.Taken(door, sight) && Ways.CaveOf(door) != null;
            way.Connect(inside.TryGetValue(door, out string to) ? region[to] : cave ? nowhere : beyond);
            if (cave ? logic.OneWay && !outside.ContainsValue(door) : logic.OneWay ? !outside.ContainsValue(door) : to == null)
                before.Add(way.ParentRegion);
        }
        foreach (var to in Ways.Inside.Where(i => !inside.ContainsValue(i)).Select(i => region[i]).Concat(before).Distinct().ToList())
            _world.AddExit(unseen, "Unseen: " + to.Name).Connect(to);
        _world.OpenUnseen(guess == Guess.Best);
        Links.MoveClips(_world);
        foreach (var r in _world.Regions)
            r.IsLightWorld = r.IsDarkWorld = false;
        _world.MarkWorlds();

        // the swamp keeps its water for a Link who has no mirror, once its door or the dam's was moved
        bool inverted = record.Rules.Start == StoryStart.Inverted;
        bool? Moved(string door, string own) => !Ways.Mixed.Contains(door) ? false : inside.TryGetValue(door, out string to) ? to != own : null;
        bool? water = Moved("Dam", "Dam") == true || Moved("Swamp Palace", "Swamp Palace Exit") == true ? true
            : Moved("Dam", "Dam") == false && Moved("Swamp Palace", "Swamp Palace Exit") == false ? false : null;
        _world.SwampPatchRequired = water ?? guess == Guess.Best;
        _world.GanonsTowerVanilla = Moved(inverted ? "Inverted Ganons Tower" : "Ganons Tower", inverted ? "Inverted Ganons Tower Exit" : "Ganons Tower Exit") == false;
    }

    // ---- what is there ------------------------------------------------------------------------------------------------
    private void Fill(SeedRecord record, SeedLogic logic, Sight sight, Guess guess)
    {
        foreach (var (place, what) in ItemPool.Events)
            _world.Location(place).PlaceLocked(_world.Item(what));
        if (!logic.KeyDrops)
            foreach (var (place, key) in Places.Keys)
                _world.Location(place).PlaceLocked(_world.Item(key.Key));
        foreach (var location in _world.Locations.Where(l => l.Item == null).ToList())
            if (sight.Held.TryGetValue(Gen.SpoilerWriter.LocationName(location.Name), out string item))
                location.Item = item.Length > 0 && Items.TryPlan(Roms.RomItems.ToArchipelago(item), out var plan) ? new Item(plan, Me) : new Item(Thing.Nothing, Another);
    }

    private void Bosses(Sight sight)
    {
        foreach (string place in s_lairs)
        {
            string floor = place.StartsWith("Ganons Tower ") ? place[13..] : null, dungeon = floor == null ? place : "Ganons Tower";
            _world.Bosses.Put(sight.Bosses.TryGetValue(place, out string boss) ? _world.Bosses.Of(boss) : _world.Bosses.Unknown(dungeon, floor), (dungeon, floor));
        }
    }

    /// <summary>Where a boss waits, by the seeds' names.</summary>
    private static readonly string[] s_lairs = ["Eastern Palace", "Desert Palace", "Tower of Hera", "Palace of Darkness", "Swamp Palace", "Skull Woods", "Thieves Town",
        "Ice Palace", "Misery Mire", "Turtle Rock", "Ganons Tower bottom", "Ganons Tower middle", "Ganons Tower top"];

    // ---- the shops ----------------------------------------------------------------------------------------------------
    private ShopRecord ShopOf(Shop shop) => _record.Shops.Find(s => Ways.NameOf(s, _record) == shop.Region.Name || s.Door < 0 && s.Room == shop.Room);

    // Those visited sell what was seen there; the others, at worst, nothing that helps, at best, all that does. Their places
    // that hold an item of the seed are places as the others are.
    private void Sell(Sight sight, Guess guess)
    {
        bool others = _record.Shops.Exists(s => s.Slots.Exists(w => w.Cost != ShopCost.Rupees));
        foreach (var shop in _world.Shops)
        {
            var said = ShopOf(shop);
            bool seen = sight.Shops.Contains(shop.Region.Name);
            if (said != null)
                for (int i = 0; i < (shop.Type == ShopType.UpgradeShop ? 2 : 3); i++)
                {
                    var ware = seen && i < said.Slots.Count ? said.Slots[i] : null;
                    string name = shop.Region.Name + Shop.SlotName(shop.Type, i);
                    if (!_world.TryLocation(name, out var place) && !said.Counted)
                        continue;
                    place ??= _world.Add(new Location(name, new Place("for sale", []), shop.Region));
                    place.AccessRule = !others ? null : ware == null ? _ => guess == Guess.Best : state => CanPay(state, ware);
                }
            if (shop.Type != ShopType.Shop || shop.Region.Name == "Potion Shop" && said == null)
                continue;
            if (!seen)
                shop.Wares = guess == Guess.Worst ? new Ware[3] : [new(Thing.GreenPotion, 0), new(Thing.SingleArrow, 0), new(Thing.SmallKeyUniversal, 0)];
            else if (said != null)
                for (int i = 0; i < 3; i++)
                    shop.Wares[i] = i < said.Slots.Count ? Ware(said.Slots[i]) : null;
        }
    }

    private bool CanPay(State state, ShopSlotRecord ware) => ware.Cost switch
    {
        ShopCost.Hearts => _world.Bosses.HasHearts(state, ware.Price / 8 + 1),
        ShopCost.Bombs => _world.Bosses.CanUseBombs(state, ware.Price),
        ShopCost.Arrows => _world.Bosses.CanHoldArrows(state, ware.Price),
        _ => true,
    };

    private static Ware Ware(ShopSlotRecord slot)
    {
        static Thing Of(string item) => item != null && Items.TryPlan(item, out var plan) ? plan.Kind : Thing.Nothing;
        return new(Of(slot.Item), slot.Price, slot.Max, slot.Replacement == null ? null : Of(slot.Replacement));
    }

    // For the rules that ask what could be reached with everything.
    private static void Everything(Multiworld all)
    {
        var world = all.Worlds[Me];
        all.ItemPool.AddRange(Items.Progression.Select(world.Item));
        all.ItemPool.AddRange(Enumerable.Repeat(Thing.BossHeartContainer, 10).Select(world.Item));
    }

    // ---- what is had --------------------------------------------------------------------------------------------------
    private State Now(Multiworld all, Sight sight)
    {
        var state = new State(all);
        foreach (var (thing, count) in sight.Have)
            state.Add(Me, thing, count);
        if (sight.Agahnim1)
            state.Add(Me, Thing.BeatAgahnim1);
        if (sight.Agahnim2)
            state.Add(Me, Thing.BeatAgahnim2);
        // (what is only an errand is as good as done; Agahnim has to be fought)
        state.Sweep(_world.Locations.Where(l => l.Locked && l.Name is not ("Agahnim 1" or "Agahnim 2")).ToList());
        return state;
    }
}
