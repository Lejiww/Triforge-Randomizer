// From Archipelago (worlds/alttp/EnemyShuffle.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using Randomizer.Alttpr;
using Randomizer.Alttpr.Foes;

namespace Randomizer.Archipelago;

/// <summary>The enemies mixed: the groups of pictures first, then who is in each room and each area. The kinds, what each asks for and what the rooms ask for are Enemizer's.</summary>
internal sealed partial class Foes
{
    private const int Pictures = 0x5b97, PictureGroups = 144, Rooms = 296, HeadersBank = 0x1b0374, Headers = 0x271e2, RoomLists = 0x4d62e,
        AreaLists = 0x4c901, AreaGroups = 0x7a81, OwnAreaGroups = 0x16576, Bushes = 0x1b0120, Tektite = 0x81;

    private static readonly int[] s_guards = [1, 2, 3, 4], s_guardSheets = [73, 13];
    private static readonly int[][] s_sheets =
        [[22, 31, 47, 14], [44, 30, 32], [12, 18, 23, 24, 28, 46, 34, 35, 39, 40, 38, 41, 36, 37, 42], [17, 16, 27, 20, 82, 83]];

    /// <summary>These are left where they are, in these rooms.</summary>
    private static readonly Dictionary<int, int[]> s_staying = new() { [0x23] = [127], [0x24] = [127], [0x7e] = [181, 150], [0x7f] = [181, 150], [0x81] = [40], [0x9a] = [40] };

    private static readonly Foe[] s_all = Tables.All, s_inside = s_all.Where(f => f.Usable && !f.Is(Traits.NeverInside)).ToArray(), s_outside = s_all.Where(f => f.Usable && !f.Is(Traits.NeverOutside)).ToArray();
    private static readonly HashSet<int> s_known = s_all.Select(f => f.Id).ToHashSet(), s_kept = s_all.Where(f => f.Is(Traits.Stays)).Select(f => f.Id).ToHashSet();

    // the groups and sheets of pictures an enemy inside may have when the room asks for nothing (water's, squirrels and chickens do not count for the last sheet)
    private static readonly HashSet<int>[] s_any = Any();

    private static HashSet<int>[] Any()
    {
        var any = Asked(s_inside);
        any[4].ExceptWith(s_inside.Where(f => f.Is(Traits.Swims)).SelectMany(f => f.Sheet3));
        any[4].ExceptWith([54, 80]);
        return any;
    }

    private static HashSet<int>[] Asked(IReadOnlyList<Foe> foes) =>
        [foes.SelectMany(f => f.Groups).ToHashSet(), .. Enumerable.Range(0, 4).Select(q => foes.SelectMany(f => f.Sheets(q)).ToHashSet())];

    private static bool Killable(Foe foe) => (foe.Is(Traits.Killable) || foe.Id == Tektite) && foe.Id != Kinds.Stal;
    private static bool HoldsKey(Foe foe) => Killable(foe) && !foe.Is(Traits.NoKey) && foe.Id != 0x12;
    private static bool Swims(Foe foe) => foe.Is(Traits.Swims);
    private static bool CanBeIn(Foe foe, int room) => !foe.NotIn.Contains(room) && (foe.OnlyIn.Length == 0 || foe.OnlyIn.Contains(room)) && (foe.Id != Kinds.Wallmaster || room < 0x100);
    private static bool Stays(int kind, int room) => s_kept.Contains(kind) || s_staying.TryGetValue(kind, out var rooms) && rooms.Contains(room);
    private static bool Drawn(Foe foe, Group group, int number) =>
        (foe.Groups.Length == 0 || foe.Groups.Contains(number)) && Enumerable.Range(0, 4).All(q => foe.Sheets(q).Length == 0 || foe.Sheets(q).Contains(group.Sheets[q]));

    /// <summary>One of a room or of an area: where it is written, what it was, what it became.</summary>
    internal sealed class Sprite
    {
        public int At { get; init; }
        public byte Y { get; init; }
        public byte X { get; init; }
        public bool Key { get; init; }
        public int Was { get; init; }
        public int Kind { get; set; }
    }

    /// <summary>A room or an area: its group of pictures, where that is written, who is there (what the bushes hide).</summary>
    internal sealed class Place
    {
        public int Id { get; init; }
        public int GroupAt { get; init; }
        public int Group { get; set; }
        public byte Bush { get; set; }
        public List<Sprite> Sprites { get; } = new();
    }

    private readonly World _world;
    private readonly PythonRandom _random;
    private readonly SeedBytes _rom;
    private readonly Group[] _groups;

    public List<Place> InRooms { get; } = new();
    public List<Place> InAreas { get; } = new();

    /// <exception cref="Gen.FillException">These draws leave a room that cannot be: others may do.</exception>
    public static Foes Draw(World world) => new(world);

    private Foes(World world)
    {
        (_world, _random) = (world, world.Random);
        var game = GameRom.Player;
        _rom = new SeedBytes(game, BaseWrites.Archipelago(game));
        _groups = Enumerable.Range(0, PictureGroups).Select(i => new Group(i, Enumerable.Range(0, 4).Select(q => (int)_rom[Pictures + i * 4 + q]).ToArray())).ToArray();
        AskInside();
        AskBosses();
        foreach (var group in Inside)
        {
            if (!group.Kept[1] && s_guards.Contains(group.Inside))
                (group.Kept[1], group.Sheets[1]) = (true, _random.One(s_guardSheets));
            DrawSheets(group);
        }
        DrawRooms();
        AskOutside();
        foreach (var group in Outside)
            DrawSheets(group);
        DrawAreas();
    }

    private IEnumerable<Group> Inside => _groups.Where(g => g.Inside is > 0 and < 60);
    private IEnumerable<Group> Outside => _groups.Where(g => g.Id is > 0 and < 0x40);

    private void DrawSheets(Group group)
    {
        for (int q = 0; q < 4; q++)
            if (!group.Kept[q])
                group.Sheets[q] = _random.One(s_sheets[q]);
    }

    private static void Keep(Group group, IReadOnlyList<int> sheets)
    {
        for (int q = 0; q < 4; q++)
            if (sheets[q] >= 0)
                (group.Sheets[q], group.Kept[q]) = (sheets[q], true);
    }

    // ---- what is asked of the groups ----

    /// <summary>All that is asked for a room: its group (the last said), the sheets each quarter may be.</summary>
    private static (int Group, List<int>[] Sheets) Asks(int room)
    {
        int group = -1;
        List<int>[] sheets = [[], [], [], []];
        foreach (var (number, asked, rooms) in Tables.Rooms)
            if (rooms.Contains(room))
            {
                if (number >= 0)
                    group = number;
                for (int q = 0; q < 4; q++)
                    if (asked[q] >= 0)
                        sheets[q].Add(asked[q]);
            }
        return (group, sheets);
    }

    private void AskInside()
    {
        foreach (var (number, sheets, _) in Tables.Rooms.Where(r => r.Group >= 0))
            Keep(_groups[number + 0x40], sheets);
        foreach (int room in Tables.Rooms.SelectMany(r => r.Rooms).Distinct().ToList())
        {
            var (number, all) = Asks(room);
            if (number >= 0)
                continue;
            var sheets = all.Select(s => s.Count > 0 ? s[0] : -1).ToArray();
            var asked = Enumerable.Range(0, 4).Where(q => sheets[q] >= 0).ToArray();
            if (Inside.Any(g => asked.All(q => g.Sheets[q] == sheets[q] && g.Kept[q])))
                continue;
            var free = Inside.Where(g => g.Kept.Contains(false) && asked.All(q => !g.Kept[q])).ToList();
            if (free.Count > 0)
                Keep(_random.One(free), sheets);
        }
    }

    private void AskBosses()
    {
        foreach (string boss in _world.Bosses.Everyone())
            if (Tables.Bosses.TryGetValue(boss, out var lair))
            {
                var foe = Array.Find(s_all, f => f.Id == lair.Kind);
                Keep(_groups[lair.Group + 0x40], Enumerable.Range(0, 4).Select(q => foe.Sheets(q) is [var sheet, ..] ? sheet : -1).ToArray());
            }
    }

    private void AskOutside()
    {
        foreach (var (number, sheets, _) in Tables.Areas)
            if (sheets.All(s => s < 0))
                Array.Fill(_groups[number].Kept, true);
            else
                Keep(_groups[number], sheets);
    }

    // ---- the rooms ----

    private int Pointer(int at, int bank) => SeedBytes.At(bank << 16 | _rom[at + 1] << 8 | _rom[at]);

    private Place Room(int room)
    {
        int list = Pointer(RoomLists + room * 2, 9), header = Pointer(Headers + room * 2, _rom[HeadersBank]) + 3;
        var place = new Place { Id = room, GroupAt = header, Group = _rom[header] };
        int count = 0;
        while (_rom[list + 1 + count * 3] != 0xff)
            count++;
        foreach (int which in s_changing.TryGetValue(room, out var some) ? some : Enumerable.Range(0, count))
        {
            int at = list + 1 + which * 3;
            var (y, x, kind) = (_rom[at], _rom[at + 1], (int)_rom[at + 2]);
            bool overlord = (x & 0xe0) == 0xe0 && (y & 0x60) != 0x60;
            if (!overlord && kind is not (Kinds.Key or Kinds.Wallmaster))
                (y, x) = ((byte)(y & 0x9f), (byte)(x & 0x1f));
            kind += overlord ? 0x100 : 0;
            place.Sprites.Add(new() { At = at, Y = y, X = x, Kind = kind, Was = kind, Key = s_keys.Contains((room, which)) });
        }
        return place;
    }

    private void DrawRooms()
    {
        for (int room = 0; room < Rooms; room++)
            InRooms.Add(Room(room));
        // (who can be in each group, once and for all: the groups do not change any more)
        var drawn = _groups.Select(g => g.Inside is > 0 and < 60 ? s_inside.Where(f => Drawn(f, g, g.Inside)).ToArray() : null).ToArray();
        foreach (var room in InRooms)
        {
            bool skipped = Tables.RoomsKept.Contains(room.Id) || _world.Options.Mode == "standard" && s_escape.Contains(room.Id);
            if (!skipped)
            {
                var groups = GroupsFor(room, drawn);
                if (groups.Count > 0)
                    room.Group = _random.One(groups).Inside;
            }
            var group = _groups[room.Group + 0x40];
            var possible = (drawn[group.Id] ?? s_inside.Where(f => Drawn(f, group, group.Inside))).Where(f => CanBeIn(f, room.Id)).ToList();
            if (!skipped && possible.Count > 0)
                Fill(room, possible);
            Check(room, possible, skipped);
        }
    }

    private List<Group> GroupsFor(Place room, Foe[][] drawn)
    {
        bool shutters = s_shutters.Contains(room.Id), water = Tables.Waters.Contains(room.Id), key = room.Sprites.Exists(s => s.Key);
        var staying = s_all.Where(f => Stays(f.Id, room.Id) && CanBeIn(f, room.Id) && room.Sprites.Exists(s => s.Was == f.Id)).ToList();
        var usable = Inside.Select(g => (Group: g, Foes: drawn[g.Id].Where(f => CanBeIn(f, room.Id)).ToList())).Where(g => g.Foes.Count > 0);
        var (number, sheets) = Asks(room.Id);
        if (!key && !shutters && !water && staying.Count == 0 && number < 0 && sheets.All(s => s.Count == 0))
            return usable.Select(g => g.Group).Where(g => s_any[0].Contains(g.Id) || Enumerable.Range(0, 4).Any(q => s_any[q + 1].Contains(g.Sheets[q]))).ToList();
        var stay = Asked(staying);
        return usable.Where(g => Allows(stay, g.Group)
            && (number < 0 || number == g.Group.Inside) && Enumerable.Range(0, 4).All(q => sheets[q].Count == 0 || sheets[q].Contains(g.Group.Sheets[q]))
            && (!shutters || g.Foes.Exists(f => Swims(f) == water && Killable(f))) && (!key || g.Foes.Exists(f => Swims(f) == water && HoldsKey(f)))
            && (!water || g.Foes.Exists(Swims))).Select(g => g.Group).ToList();
    }

    private static bool Allows(HashSet<int>[] asked, Group group) =>
        (asked[0].Count == 0 || asked[0].Contains(group.Id)) && Enumerable.Range(0, 4).All(q => asked[q + 1].Count == 0 || asked[q + 1].Contains(group.Sheets[q]));

    private void Fill(Place room, List<Foe> possible)
    {
        bool shutters = s_shutters.Contains(room.Id), water = Tables.Waters.Contains(room.Id);
        var changed = room.Sprites.Where(s => s_known.Contains(s.Was) && !Stays(s.Was, room.Id)).ToList();
        var those = possible.Where(f => Swims(f) == water).ToList();
        if (those.Count == 0)
            return;
        List<int> all = those.Select(f => f.Id).ToList(), killable = those.Where(Killable).Select(f => f.Id).ToList(), holders = those.Where(HoldsKey).Select(f => f.Id).ToList();
        if (water)
        {
            foreach (var sprite in changed)
                sprite.Kind = _random.One(shutters && killable.Count > 0 ? killable : all);
            return;
        }
        int stals = 0;
        foreach (var sprite in changed)
        {
            // (a Stal now and then)
            sprite.Kind = sprite.Key && holders.Count > 0 ? _random.One(holders) : shutters && killable.Count > 0 ? _random.One(killable)
                : !shutters && _random.Below(100) < 5 ? Kinds.Stal : _random.One(all);
            if (sprite.Kind == Kinds.Stal && ++stals > 2)
                all.RemoveAll(id => id == Kinds.Stal);
        }
    }

    /// <summary>The key can be won, the doors that wait for all to be beaten can open.</summary>
    private static void Check(Place room, List<Foe> possible, bool skipped)
    {
        bool shutters = s_shutters.Contains(room.Id), water = Tables.Waters.Contains(room.Id);
        var changed = room.Sprites.Where(s => !Stays(s.Was, room.Id)).ToList();
        bool Good(Sprite sprite)
        {
            var foe = possible.Find(f => f.Id == sprite.Kind);
            if (water)
                return foe != null && Swims(foe);
            if (foe != null && Swims(foe))
                return false;
            if (sprite.Key)
                return foe != null && HoldsKey(foe);
            return (!shutters || foe != null && Killable(foe)) && (foe != null || sprite.Kind == Kinds.Stal);
        }
        if (!skipped && !changed.TrueForAll(Good))
            throw new Gen.FillException($"nobody can take the place of the enemies of room {room.Id}");
        if (shutters && changed.Exists(s => s_known.Contains(s.Was)) && !room.Sprites.Exists(s => Array.Find(s_all, f => f.Id == s.Kind) is { } foe && Swims(foe) == water && Killable(foe)))
            throw new Gen.FillException($"nobody can be beaten in room {room.Id}");
    }

    // ---- the areas ----

    private Place Area(int area)
    {
        int at = area is 0x80 or 0x81 ? OwnAreaGroups + area - 0x80 : AreaGroups + area + (area is >= 0x40 and < 0x80 ? 0x40 : area >= 0x90 ? -0x50 : 0);
        var place = new Place { Id = area, GroupAt = at, Group = _rom[at] };
        for (int s = Pointer(AreaLists + area * 2, 9); _rom[s] != 0xff; s += 3)
            place.Sprites.Add(new() { At = s, Y = _rom[s], X = _rom[s + 1], Was = _rom[s + 2], Kind = _rom[s + 2] });
        return place;
    }

    private void DrawAreas()
    {
        InAreas.AddRange(Enumerable.Range(0, 0x82).Concat(Enumerable.Range(0x90, 0x40)).Select(Area));
        var usable = Outside.Select(g => (Group: g, Foes: s_outside.Where(f => Drawn(f, g, g.Id)).ToList())).Where(g => g.Foes.Count > 0).ToList();
        foreach (var area in InAreas)
        {
            bool skipped = Tables.AreasKept.Contains(area.Id);
            if (!skipped)
            {
                var stay = Asked(s_all.Where(f => f.Is(Traits.Stays) && area.Sprites.Exists(s => s.Was == f.Id)).ToList());
                var groups = usable.Where(g => Allows(stay, g.Group)).ToList();
                if (groups.Count > 0)
                    area.Group = _random.One(groups).Group.Id;
            }
            if (Array.Find(Tables.Areas, a => a.Areas.Contains(area.Id)) is { Areas: not null } forced)
                area.Group = forced.Group;
            if (skipped)
                continue;
            var group = _groups[area.Group];
            var all = s_outside.Where(f => Drawn(f, group, group.Id)).Select(f => f.Id).ToList();
            var changed = area.Sprites.Where(s => s_known.Contains(s.Was) && !s_kept.Contains(s.Was)).ToList();
            if (all.Count > 0)
            {
                foreach (var sprite in changed)
                    sprite.Kind = _random.One(all);
                // (one flopping fish at most)
                var others = all.Where(id => id != Kinds.FloppingFish).ToList();
                if (others.Count > 0)
                    foreach (var fish in changed.Where(s => s.Kind == Kinds.FloppingFish).Skip(1).ToList())
                        fish.Kind = _random.One(others);
                area.Bush = (byte)_random.One(all);
            }
            if (changed.Exists(s => !all.Contains(s.Kind)))
                throw new Gen.FillException($"nobody can take the place of the enemies of area {area.Id:x2}");
        }
    }

    // ---- what is written ----

    public void Write(Action<int, byte> put)
    {
        foreach (var group in _groups)
            for (int q = 0; q < 4; q++)
                put(Pictures + group.Id * 4 + q, (byte)group.Sheets[q]);
        foreach (var room in InRooms)
        {
            put(room.GroupAt, (byte)room.Group);
            foreach (var sprite in room.Sprites)
            {
                bool wallmaster = sprite.Kind == Kinds.Wallmaster;   // (an overlord, never seen, makes it come)
                put(sprite.At, sprite.Y);
                put(sprite.At + 1, (byte)(sprite.X | (wallmaster ? 0xe0 : 0)));
                put(sprite.At + 2, (byte)(wallmaster ? 9 : sprite.Kind));
            }
        }
        put(0x4cf4f, 0x10);   // the Lost Woods' bird leaves its stump
        foreach (var area in InAreas)
        {
            put(area.GroupAt, (byte)area.Group);
            foreach (var sprite in area.Sprites)
            {
                if (sprite.Kind == Kinds.FallingRocks)
                {
                    put(sprite.At, 0);
                    put(sprite.At + 1, 0);
                }
                put(sprite.At + 2, (byte)(sprite.Kind == Kinds.Wallmaster ? Kinds.WallmasterOutside : sprite.Kind));
            }
        }
        foreach (var area in InAreas)
            put(Bushes + area.Id, area.Bush);
    }
}
