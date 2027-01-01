using Randomizer.Alttpr;
using Randomizer.Alttpr.Doors;
using Randomizer.Archipelago;
using Randomizer.Makers;
using Randomizer.Options;
using Bosses = Randomizer.Alttpr.Doors.Bosses;
using Entrance = Randomizer.Alttpr.Doors.Entrance;
using Item = Randomizer.Alttpr.Doors.Item;
using ItemPlans = Randomizer.Alttpr.Doors.ItemPlans;
using Location = Randomizer.Alttpr.Doors.Location;
using Region = Randomizer.Alttpr.Doors.Region;
using RegionType = Randomizer.Alttpr.Doors.RegionType;
using Rules = Randomizer.Alttpr.Doors.Rules;
using Shop = Randomizer.Alttpr.Doors.Shop;
using ShopType = Randomizer.Alttpr.Doors.ShopType;
using State = Randomizer.Alttpr.Doors.State;
using Ware = Randomizer.Alttpr.Doors.Ware;
using World = Randomizer.Alttpr.Doors.World;

namespace Randomizer.Tracking;

/// <summary>
/// Where Link can go in a seed of alttpr.com whose doors, or whose pots, were shuffled: by the rules of the randomizer the site gives the doors to.
/// As for Archipelago's, its world is made twice from what the player knows, the rest as the worst it can be, then the best.
/// </summary>
internal sealed class DoorLogic : Logic
{
    private readonly List<KnownDoors> _worst = new(), _best = new();

    public DoorLogic(SeedRecord record, SeedLogic logic, Sight sight)
    {
        // (two settings: what asks the most, what asks the least)
        _worst.Add(new KnownDoors(record, logic, logic.Site[0], sight, Guess.Worst));
        _best.Add(new KnownDoors(record, logic, logic.Site[^1], sight, Guess.Best));
    }

    public override Ways Ways => _worst[0].Ways;
    public KnownDoors World => _worst[0];
    public KnownDoors Best => _best[0];

    public override Reach Of(string place) => World.Reaches(place) ? Reach.Yes : Best.Reaches(place) ? Reach.Maybe : Reach.No;
    public override Reach OfDoor(string door) => World.Opens(door) ? Reach.Yes : Best.Opens(door) ? Reach.Maybe : Reach.No;
}

/// <summary>Such a seed's world made from what is known of it, the rest taken one way or the other.</summary>
internal sealed class KnownDoors
{
    private readonly SeedRecord _record;
    private readonly HashSet<int> _doors;
    private readonly Dictionary<string, Location> _places = new();

    public World World { get; }
    public State State { get; }
    public Ways Ways { get; }

    public KnownDoors(SeedRecord record, SeedLogic logic, OptionSet settings, Sight sight, Guess guess)
    {
        (_record, _doors) = (record, sight.Doors);
        var rules = record.Rules;
        var wishes = SiteSeed.EmptyDoors(AlttprMaker.Asked(settings), new Dice(new Gen.Rng(1)));
        int Crystals(int count) => rules.GanonCrystalsHidden ? guess == Guess.Worst ? 7 : 0 : count;
        World = new World(wishes with { CrystalsForGanon = Crystals(rules.GanonCrystals), CrystalsForTower = Crystals(rules.TowerCrystals) }, guess);
        var draws = new Draws(new Gen.Rng(1));
        var links = new Alttpr.Doors.Links(World, draws);
        if (record.Entrances == null)
            links.LinkVanilla();
        else
            links.ConnectFixed();
        Ways = new Ways(record, logic, new(World.Regions.SelectMany(r => r.Exits).Select(e => (e.Name, e.ParentRegion.Name, e.ConnectedRegion?.Name)).ToList(),
            World.Regions.Select(r => r.Name).ToHashSet(), World.Regions.Where(r => r.Type == RegionType.Dungeon).Select(r => r.Name).ToHashSet()));
        if (record.Entrances == null)
            Leave();
        else
            Mix(logic, sight);
        World.MarkWorlds();
        var pool = new Pool(World, draws, null);
        pool.Events();
        pool.Everything();
        foreach (var place in World.GetLocations())
        {
            string name = Gen.SpoilerWriter.LocationName(place.Name);
            _places.TryAdd(name, place);
            if (place.Item == null && sight.Held.TryGetValue(name, out string held))
                place.Item = new Item(ItemPlans.All.ContainsKey(NameOf(held)) ? NameOf(held) : "Rupees (20)");
        }
        static string Sign(Thing medallion) => medallion == Thing.Nothing ? null : medallion.ToString();
        World.Medallions = (Sign(sight.Mire), Sign(sight.TurtleRock));
        if (logic.MixedBosses)
            foreach (var (dungeon, level) in Bosses.Places)
                Bosses.Put(World, dungeon, level, sight.Bosses.TryGetValue(level == null ? dungeon : dungeon + " " + level, out string boss) ? boss : Bosses.Unknown(World, dungeon, level));
        Sell(sight);
        new Rules(World).Set();
        if (sight.Zelda)
            World.Region("Sanctuary").CanReachPrivate = _ => true;
        State = Now(sight);
    }

    public bool Reaches(string place) => _places.TryGetValue(place, out var location) ? location.CanReach(State)
        : CaveOf(place) is { } cave ? cave.CanReach(State) : World.Guess == Guess.Best;

    public bool Opens(string door) => Ways.Mixed.Contains(door) && World.Entrance(door).CanReach(State);

    private Entrance CaveOf(string place) => _record.TakeAnys.Find(t => t.Name == place) is { } cave && _doors.Contains(cave.Door - 1)
        && Ways.Doors.FirstOrDefault(d => Ways.CaveOf(d) == cave) is { } door ? World.Entrance(door) : null;

    // ---- the doors ------------------------------------------------------------------------------------------------------
    // Those gone through lead where they do. The others, at worst, lead nowhere; at best, to every place whose door was
    // not found, and out of it before every door not gone through.
    private void Mix(SeedLogic logic, Sight sight)
    {
        var nowhere = new Region("Nowhere", RegionType.Cave, "");
        World.Add(nowhere);
        var (inside, outside) = (new Dictionary<string, string>(), new Dictionary<string, string>());
        foreach (string door in Ways.Mixed.Where(d => Ways.Taken(d, sight)))
            if (Ways.Behind(door) is { } to)
            {
                inside[door] = to;
                if (!logic.OneWay && Ways.Out.Contains(to) && Ways.ComesOut(to) == door)
                    outside[to] = door;
            }
        foreach (string way in Ways.Out.Where(w => Ways.Left(w, sight)))
            if (Ways.ComesOut(way) is { } door)
            {
                outside[way] = door;
                if (!logic.OneWay && Ways.Mixed.Contains(door) && Ways.Behind(door) == way)
                    inside[door] = way;
            }

        // (before a door that no one went through, one may come out of anything; a cave of choice leads nowhere else)
        var caves = Ways.Mixed.Where(d => Ways.Taken(d, sight) && Ways.CaveOf(d) != null).ToDictionary(d => d, Ways.CaveOf);
        var lost = Ways.Inside.Where(i => !inside.ContainsValue(i)).Select(i => World.Region(Ways.RegionOf(i)))
            .Concat(Ways.Mixed.Where(d => caves.ContainsKey(d) || logic.OneWay ? logic.OneWay && !outside.ContainsValue(d) : !inside.ContainsKey(d)).Select(d => World.Entrance(d).ParentRegion))
            .Concat(_record.TakeAnys.Where(t => !caves.ContainsValue(t)).Select(t => CaveMade(t, false))).Distinct().ToList();
        var unseen = new Region(World.Unseen, RegionType.Cave, "");
        unseen.Exits.AddRange(lost.Select(r => new Entrance("Unseen: " + r.Name, unseen)));
        World.Add(unseen);
        foreach (var (way, to) in unseen.Exits.Zip(lost))
            way.Connect(to);

        foreach (string door in Ways.Mixed)
            if (inside.TryGetValue(door, out string to))
                World.Entrance(door).Connect(World.Region(Ways.RegionOf(to)), target: Alttpr.Doors.Doors.ExitIds.TryGetValue(to, out var exit) ? exit.Room : null);   // (by this side of it)
            else
                World.Entrance(door).Connect(caves.TryGetValue(door, out var cave) ? CaveMade(cave, true) : unseen);
        foreach (string way in Ways.Out)
            World.Entrance(way).Connect(outside.TryGetValue(way, out string door) ? World.Entrance(door).ParentRegion : unseen);
        foreach (var way in World.Regions.SelectMany(r => r.Exits).Where(e => e.ConnectedRegion == null))
            way.Connect(nowhere);
        World.OpenUnseen(World.Guess == Guess.Best);

        // the swamp keeps its water for a Link who has no mirror, once its door or the dam's was moved
        bool? Moved(string door, string own) => inside.TryGetValue(door, out string to) ? Ways.RegionOf(to) != own : null;
        World.SwampPatchRequired = (Moved("Dam", "Dam"), Moved("Swamp Palace", "Swamp Palace (Entrance)")) switch
        {
            (true, _) or (_, true) => true,
            (false, false) => false,
            _ => World.Guess == Guess.Best,
        };
    }

    // Every door where the game has it, but those of the caves of choice: nobody knows which they are before going in.
    private void Leave()
    {
        var unseen = new Region(World.Unseen, RegionType.Cave, "");
        World.Add(unseen);
        foreach (var cave in _record.TakeAnys)
        {
            bool found = _doors.Contains(cave.Door - 1);
            var region = CaveMade(cave, found);
            if (found && Ways.Doors.FirstOrDefault(d => Ways.CaveOf(d) == cave) is { } door)
            {
                World.Entrance(door).Disconnect();
                World.Entrance(door).Connect(region);
            }
            else
            {
                unseen.Exits.Add(new Entrance("Unseen: " + cave.Name, unseen));
                unseen.Exits[^1].Connect(region);
            }
        }
        World.OpenUnseen(World.Guess == Guess.Best);
        World.SwampPatchRequired = false;
    }

    // ---- the shops ------------------------------------------------------------------------------------------------------
    // A cave of choice sells its potion for nothing, as far as the rules go; everyone knows that all of them but one have it.
    private Region CaveMade(TakeAnyRecord cave, bool found)
    {
        if (World.HasRegion(cave.Name))
            return World.Region(cave.Name);
        var region = new Region(cave.Name, RegionType.Cave, "");
        World.Add(region);
        var shop = World.Add(new Shop(region, cave.Room, ShopType.TakeAny, 0, true));
        if (!found)
            shop.Wares[0] = new("Blue Potion", 0);
        else
            for (int i = 0; i < cave.Items.Count && i < shop.Wares.Length; i++)
                shop.Wares[i] = new(NameOf(cave.Items[i]), 0);
        return region;
    }

    // Everyone knows what the game's shops sell; in Retro, five of them have keys and arrows instead.
    private void Sell(Sight sight)
    {
        if (!World.Retro)
            return;
        World.Region("Red Shield Shop").Shop.Wares[2] = new("Single Arrow", 80);
        foreach (var shop in World.Shops.Where(s => s.Type == ShopType.Shop && s.Replaceable))
            if (!sight.Shops.Contains(shop.Region.Name))
            {
                if (World.Guess == Guess.Best)
                    shop.Wares = [new("Single Arrow", 80), new("Small Key (Universal)", 100), new("Bombs (10)", 50)];
            }
            else if (_record.Shops.Find(s => Ways.NameOf(s, _record) == shop.Region.Name) is { } said)
                shop.Wares = [.. said.Slots.Take(3).Select(s => new Ware(s.Item, s.Price, s.Max, s.Replacement, s.ReplacementPrice)), .. new Ware[3 - Math.Min(3, said.Slots.Count)]];
    }

    // ---- what is had ----------------------------------------------------------------------------------------------------
    // The names this randomizer gives to what Archipelago calls otherwise.
    private static readonly Dictionary<string, string> s_names = new()
    {
        ["Flute"] = "Ocarina", ["Silver Bow"] = "Silver Arrows",
    };

    private static string NameOf(string item) => Said(Roms.RomItems.ToArchipelago(item));
    private static string Said(string name) => s_names.GetValueOrDefault(name, name).Replace("(Hyrule Castle)", "(Escape)");

    private State Now(Sight sight)
    {
        var state = new State(World);
        foreach (var (thing, count) in sight.Have)
            if (Archipelago.Items.Plan(thing) is { } plan && ItemPlans.All.ContainsKey(Said(plan.Name)))
                for (int i = 0; i < count; i++)
                    state.Collect(new Item(Said(plan.Name)), true);
        if (sight.Agahnim1)
            state.Collect(new Item("Beat Agahnim 1"), true);
        if (sight.Agahnim2)
            state.Collect(new Item("Beat Agahnim 2"), true);
        // (what is only an errand is as good as done; Agahnim has to be fought)
        var errands = World.GetLocations().Where(l => l.Event && l.Name is not ("Agahnim 1" or "Agahnim 2" or "Ganon" or "Murahdahla")).ToList();
        while (errands.FindAll(l => l.CanReach(state)) is { Count: > 0 } done)
            foreach (var place in done)
            {
                state.Collect(place.Item, true, place);
                errands.Remove(place);
            }
        return state;
    }
}
