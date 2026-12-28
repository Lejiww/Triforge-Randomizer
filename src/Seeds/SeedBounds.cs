namespace Randomizer;

/// <summary>
/// What a seed's file names must exist in the game: a door, a room, a creature or a picture it does not have would stop the game
/// where Link meets it. A file that names one is damaged: neither randomizer writes any.
/// </summary>
internal static class SeedBounds
{
    // how many of each the game has
    private const int Rooms = 0x128, Doors = 129, Entrances = 133, Holes = 19, Creatures = 0xf3, Sets = 144, Sheets = 108, Tags = 64, Secrets = 22, InOneRoom = 16;
    // a room's set is counted from there; its list says a trap by where it is, and that the creature before holds a key by how high
    private const int RoomSets = 64, Trap = 0xe0, Key = 0xe4, KeyHeld = 0xfd;
    // a trap in the lists of the mod's own generator, an area that keeps its set, the holes' table in a ROM
    private const int Overlord = 0x100, OwnSet = 0xff, HoleTable = 0xdb84c, HoleBytes = 0x40;

    /// <summary>All that the seed names is there.</summary>
    public static bool Fit(Seed seed) =>
        (seed.Prizes is not { } prizes || prizes.Packs.Concat(prizes.TreePulls).Append(prizes.CrabFirst).Append(prizes.CrabLast).Append(prizes.Stun).Append(prizes.Fish).All(IsPrize))
        && (seed.EnemyWorld is not { } world || Fit(world))
        && seed.EnemyGroups.All(set => Below(set.Key, Sets) && set.Value.All(sheet => Below(sheet, Sheets)))
        && seed.EnemyRooms.All(room => Below(room.Key, Rooms) && IsRoomSet(room.Value.Group) && room.Value.Sprites.All(s => Below(s[1], Creatures) || s[1] >= Overlord))
        && seed.EnemyAreas.Values.All(area => Below(area.Group, Sets) && area.Sprites.All(s => s[1] >= 0))
        && seed.Pots.All(room => Below(room.Key, Rooms) && room.Value.All(pot => IsSecret(pot[2])))
        && seed.TakeAnys.All(cave => Below(cave.Door - 1, Doors) && Below(cave.Target, Entrances) && Below(cave.Room, Rooms))
        && (seed.Entrances is not { } ways || Fit(ways))
        && (seed.DarkSanctuary is not { } sanctuary || Below(sanctuary[0], Doors));

    // hearts, rupees, bombs, magic, arrows, a fairy, keys, a shield; the Customizer of alttpr.com has bees too
    private static bool IsPrize(byte sprite) => sprite is >= 0xd8 and <= 0xe6 or PrizeRecord.Bees or PrizeRecord.GoodBee;

    // nothing, something under it, or a part of the room (a switch, a hole...)
    private static bool IsSecret(int kind) => kind is >= 0 and <= Secrets or >= 0x80 and <= 0xff;

    private static bool IsRoomSet(int set) => set is >= 0 and <= 0xff && (byte)(set + RoomSets) < Sets;

    private static bool Below(int n, int count) => n >= 0 && n < count;

    private static bool Fit(EntranceRecord ways) =>
        ways.Doors.All(d => Below(d[0], Doors) && Below(d[1], Entrances))
        && ways.Holes.All(h => Below(h[0], Entrances) && h.Skip(1).Select(at => at - HoleTable).All(at => at is < 0 or >= HoleBytes or < Holes));

    private static bool Fit(EnemyWorld world) =>
        world.Sets?.All(sheet => sheet < Sheets) != false
        && world.Rooms.Values.All(FitsRoom)
        && world.Areas.All(area => area.Value[0] is < Sets or OwnSet || IsSpecial(area.Key))
        && world.Pots.Values.All(pots => pots.Where((_, i) => i % 3 == 2).All(kind => IsSecret(kind)))
        && world.Bushes?.All(creature => creature < Creatures) != false && world.BushSecrets?.All(kind => kind <= Secrets) != false
        && world.Puzzles?.Tags.All(tag => tag < Tags) != false;

    // the areas past the two worlds (numbered as in EnemyWorld.Areas) keep their set, whatever is said
    private static bool IsSpecial(int area) => (area >= 0x100 ? area - 0x100 : area >= 0x90 ? area - 0x90 : area) >= 0x80;

    // its set, how its sprites are sorted, then three bytes each: y, x, which
    private static bool FitsRoom(byte[] room)
    {
        int count = 0;
        for (int i = 2; i + 2 < room.Length; i += 3)
            if (room[i + 1] < Trap && !(room[i + 2] == Key && room[i] >= KeyHeld) && (++count > InOneRoom || room[i + 2] >= Creatures))
                return false;
        return IsRoomSet(room[0]);
    }
}
