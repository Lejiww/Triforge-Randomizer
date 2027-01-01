using Links = Randomizer.Archipelago.Links;
using Shared = Randomizer.Alttpr.Doors.Doors;

namespace Randomizer.Tracking;

/// <summary>A world whose doors lead where they always did, as far as the doors go: its ways (from a region to another, null
/// when it leads nowhere yet), its regions, those of the dungeons.</summary>
internal sealed record Plan(IReadOnlyList<(string Name, string From, string To)> Ways, HashSet<string> Regions, HashSet<string> Dungeons);

/// <summary>The doors, the holes and the ways out of a seed, by the names its logic gives them.</summary>
internal sealed class Ways
{
    private const int FirstHole = 0xdb84c, InvertedHole = 0x180340, InvertedHolePlace = 0x40;

    private readonly EntranceRecord _record;
    private readonly SeedRecord _seed;
    private readonly Plan _plan;
    private readonly bool _oneWay;
    private readonly Dictionary<string, (string Name, string From, string To)> _ways;

    public Ways(SeedRecord seed, SeedLogic logic, Plan plan)
    {
        var record = seed.Entrances;
        (_seed, _record, _plan, _ways, _oneWay) = (seed, record, plan, plan.Ways.ToDictionary(w => w.Name), logic.OneWay);
        Mixed = record == null ? [] : plan.Ways.Where(w => Links.IsDoor(w.Name) && (!logic.OnlyDungeons || IsDungeons(w.To))).Select(w => w.Name).ToHashSet();
        Inside = record == null ? [] : Shared.ExitIds.Where(e => e.Value.Room != null && RegionOf(e.Key) is { } region && (!logic.OnlyDungeons || IsDungeons(region))).Select(e => e.Key).ToList();
        Out = record == null ? [] : Shared.ExitIds.Where(e => e.Value.Way != null && _ways.ContainsKey(e.Key) && Inside.Contains(e.Key)).Select(e => e.Key).ToList();
    }

    private bool IsDungeons(string region) => region is not ("Sanctuary" or "Sewer Drop") && _plan.Dungeons.Contains(region);

    /// <summary>The doors and the holes that may lead anywhere.</summary>
    public HashSet<string> Mixed { get; }
    /// <summary>What may be behind them: a way out, or a place without one.</summary>
    public List<string> Inside { get; }
    /// <summary>The ways out that may come out anywhere.</summary>
    public List<string> Out { get; }

    /// <summary>The region a name of the inside is in, null when this world has none.</summary>
    public string RegionOf(string inside) => _plan.Regions.Contains(inside) ? inside : _ways.TryGetValue(inside, out var way) ? way.From : null;

    /// <summary>What a shop of the seed is called, wherever its door is.</summary>
    public static string NameOf(ShopRecord shop, SeedRecord seed) =>
        seed.Origin == SeedOrigin.Archipelago && Archipelago.Shops.Numbers.FirstOrDefault(n => n.Value == Archipelago.Shops.First + shop.First).Key is { } place ? place[..place.LastIndexOf(' ')]
        // (the site says the door it is behind, in the order of its shops)
        : seed.Origin == SeedOrigin.Alttpr && (seed.Entrances != null || SeedLogic.PotsOf(seed) != Alttpr.Doors.Pots.Off) && seed.Shops.Count == Alttpr.Doors.World.ShopNames.Length ? Alttpr.Doors.World.ShopNames[seed.Shops.IndexOf(shop)]
        : shop.Region == "Dark World Shop" ? "Village of Outcasts Shop" : shop.Region;

    /// <summary>The cave of choice behind a door.</summary>
    public TakeAnyRecord CaveOf(string door) => Links.DoorOf(door) is { Hole: null } at ? _seed.TakeAnys.Find(t => t.Door == at.Id + 1) : null;

    /// <summary>What is behind a door or a hole; null: a cave of choice, or nothing this logic knows.</summary>
    public string Behind(string door)
    {
        var at = Links.DoorOf(door);
        // (the same rooms are behind several doors: the seed says which shop is behind which)
        if (CaveOf(door) != null)
            return null;
        if (at.Hole == null && _seed.Shops.Find(s => s.Door == at.Id) is { } shop && Inside.Contains(NameOf(shop, _seed)))
            return NameOf(shop, _seed);
        int id = at.Hole == null ? _record.Doors.Find(d => d[0] == at.Id) is { } row ? row[1] : -1
            : _record.Holes.Find(h => h.Skip(1).Any(at.Hole.Contains)) is { } hole ? hole[0] : -1;
        if (id < 0)
            return Own(door);
        var some = Inside.Where(i => Shared.ExitIds[i].Room == id && !_seed.Shops.Exists(s => s.Door >= 0 && s.Door != at.Id && NameOf(s, _seed) == i)).ToList();
        // (a fairy's or a merchant's room is behind several doors: its own, when it is one of them)
        return some.Count > 1 && some.Find(i => RegionOf(i) == _ways[door].To) is { } own ? own : some.FirstOrDefault();
    }

    // What is behind a door in the game itself: where those the seed says nothing of lead.
    private string Own(string door)
    {
        var there = Inside.Where(i => RegionOf(i) == _ways[door].To).ToList();
        return there.Find(i => i.Replace(" Exit", "") == door.Replace(" Entrance", "")) ?? there.FirstOrDefault();
    }

    /// <summary>Every door and hole, by the logic's names.</summary>
    public IEnumerable<string> Doors => _ways.Keys.Where(Links.IsDoor);

    /// <summary>The door one comes out at by a way out.</summary>
    public string ComesOut(string way)
    {
        int id = Shared.ExitIds[way].Way.Value;
        if (_record.Exits.Find(e => e[0] == id) is not { } row)
            return Doors.FirstOrDefault(d => Links.DoorOf(d) is { Hole: null } at && !_record.Doors.Exists(r => r[0] == at.Id) && Own(d) == way);
        // (before four dungeons one is put a little apart from the door)
        var doors = _ways.Keys.Where(w => Links.IsDoor(w) && Links.DoorOf(w).Out is { } at && at[1] == row[2] && at[2] == row[3] && at[6] == row[7]).ToList();
        return doors.Find(d => Links.DoorOf(d).Out[5] == row[6]) ?? doors.FirstOrDefault();
    }

    /// <summary>Whether the player went through a door or fell in a hole.</summary>
    public static bool Taken(string door, Sight sight) => Links.DoorOf(door) is { Hole: { } hole }
        ? hole.Any(a => sight.Holes.Contains(HolePlace(a))) : sight.Doors.Contains(Links.DoorOf(door).Id);

    /// <summary>A hole's place in the game's table, by what the seeds call it (its address in the ROM).</summary>
    public static int HolePlace(int address) => address == InvertedHole ? InvertedHolePlace : address - FirstHole;

    /// <summary>Whether they know what is behind it: they went in, or came out there by the way that leads back.</summary>
    public bool Known(string door, Sight sight) => Taken(door, sight) || !_oneWay && Out.Exists(way => Left(way, sight) && ComesOut(way) == door && Behind(door) == way);

    /// <summary>Whether they came out by one.</summary>
    public static bool Left(string way, Sight sight) => sight.Exits.Contains(Shared.ExitIds[way].Way.Value);
}
