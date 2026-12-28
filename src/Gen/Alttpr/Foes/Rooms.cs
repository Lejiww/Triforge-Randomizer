// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <summary>The enemies inside: each room's group of pictures, then who is in it.</summary>
internal sealed class Rooms
{
    private const int Count = 296, Headers = 0x271e2, HeadersBank = 0x1b0374, Lists = 0x4d62e, Hidden = 0x1b0248;

    private sealed class Sprite
    {
        public int At, Id;
        public byte Y, X;
        public bool Overlord, Key;
        public int Kind => Id + (Overlord ? 0x100 : 0);
        public void Become(int id) => (Id, Overlord, Y, X) = (id, false, (byte)(Y & 0x9f), (byte)(X & 0x1f));
    }

    private sealed class Room
    {
        public int Id, Header, Group;
        public byte Tag1, Tag2;
        public readonly List<Sprite> Sprites = new();
    }

    private readonly SeedBytes _rom;
    private readonly OldRandom _random;
    private readonly Groups _groups;
    private readonly List<Room> _rooms = new();
    private static readonly HashSet<int> s_changed = Tables.All.Where(f => !f.Is(Traits.Stays)).Select(f => f.Id).ToHashSet();

    public Rooms(SeedBytes rom, OldRandom random, Groups groups)
    {
        (_rom, _random, _groups) = (rom, random, groups);
        for (int i = 0; i < Count; i++)
        {
            int header = SeedBytes.At(rom[HeadersBank] << 16 | rom[Headers + i * 2 + 1] << 8 | rom[Headers + i * 2]);
            var room = new Room { Id = i, Header = header, Group = rom[header + 3], Tag1 = rom[header + 5], Tag2 = rom[header + 6] };
            _rooms.Add(room);
            for (int at = SeedBytes.At(0x090000 | rom[Lists + i * 2 + 1] << 8 | rom[Lists + i * 2]) + 1; rom[at] != 0xff; at += 3)
            {
                var sprite = new Sprite { At = at, Y = rom[at], X = rom[at + 1], Id = rom[at + 2] };
                sprite.Overlord = (sprite.X & 0xe0) == 0xe0 && (sprite.Y & 0x60) != 0x60;
                if (!sprite.Overlord && sprite.Id is not (Kinds.Key or Kinds.Wallmaster))
                    sprite.Become(sprite.Id);
                sprite.Key = rom[at + 3] != 0xff && rom[at + 5] is Kinds.Key or Kinds.BigKey;
                room.Sprites.Add(sprite);
            }
        }
    }

    public void Draw()
    {
        var changed = _rooms.Where(r => !Tables.RoomsKept.Contains(r.Id)).ToList();
        foreach (var room in changed)
        {
            var staying = Tables.All.Where(f => f.Is(Traits.Stays) && f.CanBeIn(room.Id) && room.Sprites.Any(s => s.Kind == f.Id));
            var groups = _groups.For(room.Id, room.Sprites.Any(s => s.Key), staying);
            if (groups.Count > 0)
                room.Group = groups[_random.Next(groups.Count)].Inside;
        }
        foreach (var group in _groups.All)
            foreach (var room in _rooms.Where(r => group.Rooms.Contains(r.Id)))
                room.Group = group.Inside;
        foreach (var room in changed)
        {
            Fill(room);
            var hidden = Possible(room);
            if (hidden.Count > 0)
                _rom[Hidden + room.Id] = (byte)hidden[_random.Next(hidden.Count)].Id;
        }
    }

    private List<Foe> Possible(Room room)
    {
        var group = _groups.Of(room.Group);
        return Tables.All.Where(f => f.Usable && !f.Is(Traits.NeverInside) && f.DrawnWith(group) && f.CanBeIn(room.Id)).ToList();
    }

    private void Fill(Room room)
    {
        var possible = Possible(room);
        if (possible.Count == 0)
            return;
        bool shutters = Tables.Shutters.Contains(room.Id), water = Tables.Waters.Contains(room.Id);
        var changed = room.Sprites.Where(s => s_changed.Contains(s.Kind)).ToList();
        var killable = possible.Where(f => f.Is(Traits.Killable)).ToList();
        var keys = killable.Where(f => !f.Is(Traits.NoKey)).ToList();
        var swimmers = possible.Where(f => f.Is(Traits.Swims)).ToList();
        if (changed.Any(s => s.Key) && keys.Count == 0)
            throw new Gen.FillException($"nobody can hold the key of room {room.Id}");
        if (shutters && changed.Any(s => !s.Key) && killable.Count == 0)
            throw new Gen.FillException($"nobody can be beaten in room {room.Id}");
        if (water)
        {
            foreach (var sprite in changed)
                sprite.Become(_random.One(swimmers, "swimmer").Id);
            if (swimmers.Count == 0)
                throw new Gen.FillException($"nobody swims in room {room.Id}");
            return;
        }
        var walkers = possible.Except(swimmers).Select(f => f.Id).ToList();
        foreach (var sprite in changed.Where(s => !s.Key))
        {
            // (a Stal now and then: six draws in a hundred)
            int id = !shutters && _random.Next(0, 100) <= 5 ? Kinds.Stal : _random.One(walkers, "enemy");
            sprite.Become(id);
        }
        foreach (var sprite in changed.Where(s => s.Key))
            sprite.Become(keys[_random.Next(keys.Count)].Id);
        foreach (var sprite in changed.Where(s => shutters && !s.Key))
            sprite.Become(killable[_random.Next(killable.Count)].Id);
    }

    public void Write()
    {
        foreach (var room in _rooms)
        {
            (_rom[room.Header + 3], _rom[room.Header + 5], _rom[room.Header + 6]) = ((byte)room.Group, room.Tag1, room.Tag2);
            foreach (var sprite in room.Sprites)
            {
                if (sprite.Id == Kinds.Empty && !sprite.Overlord)
                    throw new Gen.FillException($"room {room.Id} would stop the game");
                if (sprite.Id == Kinds.Wallmaster)   // (what stands in the room is the unseen thing that sends it)
                    (sprite.Id, sprite.X, sprite.Overlord) = (9, (byte)(sprite.X | 0xe0), false);
                if (!sprite.Overlord)
                    (_rom[sprite.At], _rom[sprite.At + 1]) = (sprite.Y, sprite.X);
                _rom[sprite.At + 2] = (byte)sprite.Id;
            }
        }
    }
}
