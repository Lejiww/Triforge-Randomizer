// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <summary>The enemies outside: each area's group of pictures, then who is there and in its bushes (the areas: the light world's before Agahnim, the dark world's, two of their own, the light world's after him from 0x90).</summary>
internal sealed class Areas
{
    private const int Lists = 0x4c901, GroupsAt = 0x7a81, OwnGroups = 0x16576, Hidden = 0x1b0120;

    private sealed class Area
    {
        public int Id, GroupAt, Group;
        public readonly List<(int At, int Kind)> Sprites = new();
    }

    private readonly SeedBytes _rom;
    private readonly OldRandom _random;
    private readonly Groups _groups;
    private readonly List<Area> _areas = new();
    private static readonly HashSet<int> s_changed = Tables.All.Where(f => !f.Is(Traits.Stays)).Select(f => f.Id).ToHashSet();

    public Areas(SeedBytes rom, OldRandom random, Groups groups)
    {
        (_rom, _random, _groups) = (rom, random, groups);
        foreach (int id in Enumerable.Range(0, 0x82).Concat(Enumerable.Range(0x90, 0x40)))
        {
            int at = id is 0x80 or 0x81 ? OwnGroups + id - 0x80 : GroupsAt + id + (id is >= 0x40 and < 0x80 ? 0x40 : id >= 0x90 ? -0x50 : 0);
            var area = new Area { Id = id, GroupAt = at, Group = rom[at] };
            _areas.Add(area);
            for (int s = SeedBytes.At(0x090000 | rom[Lists + id * 2 + 1] << 8 | rom[Lists + id * 2]); rom[s] != 0xff; s += 3)
                area.Sprites.Add((s, rom[s + 2]));
        }
        _rom[0x4cf4f] = 0x10;   // the Lost Woods' bird leaves its stump
    }

    public void Draw()
    {
        var changed = _areas.Where(a => !Tables.AreasKept.Contains(a.Id)).ToList();
        foreach (var area in changed)
        {
            var groups = _groups.For(Tables.All.Where(f => f.Is(Traits.Stays) && area.Sprites.Any(s => s.Kind == f.Id)));
            if (groups.Count > 0)
                area.Group = groups[_random.Next(groups.Count)].Id;
        }
        foreach (var (group, _, areas) in Tables.Areas)
            foreach (var area in _areas.Where(a => areas.Contains(a.Id)))
                area.Group = group;
        foreach (var area in changed)
        {
            var drawn = _groups.All[area.Group];
            var possible = Tables.All.Where(f => f.Usable && !f.Is(Traits.NeverOutside) && f.DrawnWith(drawn)).Select(f => f.Id).ToList();
            if (possible.Count == 0)
                continue;
            var others = possible.Where(id => id != Kinds.FloppingFish).ToList();
            var places = Enumerable.Range(0, area.Sprites.Count).Where(i => s_changed.Contains(area.Sprites[i].Kind)).ToList();
            foreach (int i in places)
                area.Sprites[i] = (area.Sprites[i].At, possible[_random.Next(possible.Count)]);
            // (one flopping fish at most)
            if (others.Count > 0)
                foreach (int i in places.Where(i => area.Sprites[i].Kind == Kinds.FloppingFish).Skip(1).ToList())
                    area.Sprites[i] = (area.Sprites[i].At, others[_random.Next(others.Count)]);
            _rom[Hidden + area.Id] = (byte)possible[_random.Next(possible.Count)];
        }
    }

    public void Write()
    {
        foreach (var area in _areas)
        {
            _rom[area.GroupAt] = (byte)area.Group;
            foreach (var (at, kind) in area.Sprites)
            {
                if (kind == Kinds.FallingRocks)
                    (_rom[at], _rom[at + 1]) = (0, 0);
                _rom[at + 2] = (byte)(kind == Kinds.Wallmaster ? Kinds.WallmasterOutside : kind);
            }
        }
    }
}
