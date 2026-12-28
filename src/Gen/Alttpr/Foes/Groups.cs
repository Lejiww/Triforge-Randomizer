// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <summary>The groups of pictures: those rooms and areas ask for, the others drawn.</summary>
internal sealed class Groups
{
    private const int At = 0x5b97, Count = 144;
    private static readonly int[] s_guards = [1, 2, 3, 4];
    private static readonly int[][] s_sheets =
        [[22, 31, 47, 14], [44, 30, 32], [12, 18, 23, 24, 28, 46, 34, 35, 39, 40, 38, 41, 36, 37, 42], [17, 16, 27, 20, 82, 83]];

    private static readonly Foe[] s_swimmers = Tables.All.Where(f => f.Is(Traits.Swims)).ToArray();
    private static readonly Foe[] s_killable = Tables.All.Where(f => f.Is(Traits.Killable) && f.Id != Kinds.Stal).ToArray();
    // the groups with a swimmer, with one that can be beaten, with one that can hold a key, with any enemy: by the group's number,
    // then by the sheet of each quarter
    private static readonly HashSet<int>[] s_water = Of(s_swimmers), s_beaten = Of(s_killable), s_keys = Of(s_killable.Where(f => !f.Is(Traits.NoKey))), s_any = Any();

    private readonly SeedBytes _rom;
    private readonly OldRandom _random;

    public Group[] All { get; }
    private IEnumerable<Group> Inside => All.Where(g => g.Inside is > 0 and < 60);
    private IEnumerable<Group> Outside => All.Where(g => g.Id is > 0 and < 0x40);

    public Groups(SeedBytes rom, OldRandom random)
    {
        (_rom, _random) = (rom, random);
        All = Enumerable.Range(0, Count).Select(i => new Group(i, Enumerable.Range(0, 4).Select(q => (int)rom[At + i * 4 + q]).ToArray())).ToArray();
    }

    /// <summary>A room's.</summary>
    public Group Of(int inside) => Array.Find(All, g => g.Inside == inside) ?? throw new Gen.FillException("no group " + inside);

    private static HashSet<int>[] Of(IEnumerable<Foe> foes)
    {
        var all = foes.ToList();
        return [all.SelectMany(f => f.Groups).ToHashSet(), .. Enumerable.Range(0, 4).Select(q => all.SelectMany(f => f.Sheets(q)).ToHashSet())];
    }

    private static HashSet<int>[] Any()
    {
        var any = Of(Tables.All.Where(f => f.Is(Traits.Enemy) && !f.Is(Traits.Boss)));
        for (int i = 0; i < 5; i++)
            any[i].ExceptWith(s_water[i]);
        any[4].ExceptWith([54, 80]);   // (the squirrels' and the chickens' sheets do not count)
        return any;
    }

    private static bool OneOf(HashSet<int>[] these, Group group) => these[0].Contains(group.Id) || Enumerable.Range(0, 4).Any(q => these[q + 1].Contains(group.Sheets[q]));
    private static bool AllOf(HashSet<int>[] these, Group group, int number) =>
        (these[0].Count == 0 || these[0].Contains(number)) && Enumerable.Range(0, 4).All(q => these[q + 1].Count == 0 || these[q + 1].Contains(group.Sheets[q]));

    /// <summary>The groups a room may have, with who stays there.</summary>
    public List<Group> For(int room, bool key, IEnumerable<Foe> staying)
    {
        bool shutters = Tables.Shutters.Contains(room), water = Tables.Waters.Contains(room);
        var stay = Of(staying);
        HashSet<int>[] asked = [[], [], [], [], []];
        foreach (var (group, sheets, rooms) in Tables.Rooms.Where(r => r.Rooms.Contains(room)))
        {
            if (group >= 0)
                asked[0].Add(group);
            for (int q = 0; q < 4; q++)
                if (sheets[q] >= 0)
                    asked[q + 1].Add(sheets[q]);
        }
        if (!key && !shutters && !water && stay.All(s => s.Count == 0) && asked.All(a => a.Count == 0))
            return Inside.Where(g => OneOf(s_any, g)).ToList();
        return Inside.Where(g => AllOf(stay, g, g.Id) && AllOf(asked, g, g.Inside) && (!shutters || OneOf(s_beaten, g)) && (!key || OneOf(s_keys, g)) && (!water || OneOf(s_water, g))).ToList();
    }

    /// <summary>The groups an area may have, with who stays there.</summary>
    public List<Group> For(IEnumerable<Foe> staying)
    {
        var stay = Of(staying);
        return Outside.Where(g => AllOf(stay, g, g.Id)).ToList();
    }

    public void AskedInside()
    {
        foreach (var (number, sheets, rooms) in Tables.Rooms.Where(r => r.Group >= 0))
            foreach (var group in Inside.Where(g => g.Inside == number))
            {
                Keep(group, sheets);
                group.Rooms.AddRange(rooms);
            }
        // what a room asks of any group: one that has it all, else one drawn among those still free
        var wanted = new Dictionary<int, int[]>();
        var order = new List<int[]>();
        foreach (var (_, sheets, rooms) in Tables.Rooms.Where(r => r.Group < 0))
            foreach (int room in rooms)
            {
                if (!wanted.TryGetValue(room, out var all))
                    order.Add(wanted[room] = all = [-1, -1, -1, -1]);
                for (int q = 0; q < 4; q++)
                    if (sheets[q] >= 0)
                        all[q] = sheets[q];
            }
        foreach (var sheets in order)
        {
            var asked = Enumerable.Range(0, 4).Where(q => sheets[q] >= 0).ToArray();
            if (Inside.Any(g => asked.All(q => g.Sheets[q] == sheets[q] && g.Kept[q])))
                continue;
            Keep(_random.One(Inside.Where(g => g.Kept.Contains(false) && asked.All(q => !g.Kept[q])).ToList(), "group"), sheets);
        }
    }

    public void AskedOutside()
    {
        foreach (var (number, sheets, _) in Tables.Areas)
            foreach (var group in Outside.Where(g => g.Id == number))
                if (sheets.All(s => s < 0))
                    Array.Fill(group.Kept, true);
                else
                    Keep(group, sheets);
    }

    private static void Keep(Group group, int[] sheets)
    {
        for (int q = 0; q < 4; q++)
            if (sheets[q] >= 0)
                (group.Sheets[q], group.Kept[q]) = (sheets[q], true);
    }

    public void DrawInside()
    {
        foreach (var group in Inside)
        {
            if (!group.Kept[1] && s_guards.Contains(group.Inside))
                (group.Sheets[1], group.Kept[1]) = (_random.Next(2) == 0 ? 73 : 13, true);
            Draw(group);
        }
    }

    public void DrawOutside()
    {
        foreach (var group in Outside)
            Draw(group);
    }

    private void Draw(Group group)
    {
        for (int q = 0; q < 4; q++)
            if (!group.Kept[q])
                group.Sheets[q] = s_sheets[q][_random.Next(s_sheets[q].Length)];
    }

    public void Write()
    {
        foreach (var group in All)
            for (int q = 0; q < 4; q++)
                _rom[At + group.Id * 4 + q] = (byte)group.Sheets[q];
    }
}
