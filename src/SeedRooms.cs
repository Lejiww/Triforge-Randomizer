using Triforge.Api;

namespace Randomizer;

/// <summary>
/// What the randomizers' ROMs change in the rooms for the items lying there, apart from their pots, enemies and bosses
/// (<see cref="EnemyRooms"/>, <see cref="BossRooms"/>).
/// </summary>
internal static class SeedRooms
{
    private const RoomId Cage = RoomId.TowerOfHera1FBigKey;
    private static readonly Dictionary<RoomId, RoomDefinition> s_before = new();

    /// <summary>The rooms of the seed (null: the game's again). Over the other changes: put on last, taken off first.</summary>
    /// <param name="keepsItsKey">The key of Hera's cage is one of its own dungeon, for this player.</param>
    public static void Apply(SeedRecord seed, bool keepsItsKey = true)
    {
        foreach (var (room, before) in s_before)
            Game.World.Rooms[room].Set(before);
        s_before.Clear();
        (Game.Rules.World.TurtleRockPegs, Game.Rules.World.StarTilesHoldDoors) = (null, true);
        if (seed == null)
            return;
        // from the pipes' side of Turtle Rock's big key door, no door to open: the game took a small key there
        Change(RoomId.TurtleRockB1BigKey, room =>
        {
            foreach (var doors in room.Doors)
                for (int i = 0; i < doors.Count; i++)
                    if (doors[i] is { Side: Facing.Down, Position: 8, Type: 0x1c } door)
                        doors[i] = RoomDoor.FromStored(door.Lo, 0x1e);
        });
        if (!seed.Rules.AsTheirRoms)
            return;
        if (seed.EnemyWorld?.Puzzles is { } puzzles)
            Puzzles(puzzles);
        // any other item there lies as a piece of heart does: taken by hand, where the boomerang and the hookshot bring a key
        if (!keepsItsKey)
            Change(Cage, room =>
            {
                for (int i = 0; i < room.Sprites.Count; i++)
                    if (room.Sprites[i] is var s && s.Type == (byte)SpriteId.SmallKey)
                        room.Sprites[i] = RoomSprite.FromStored(s.B0, s.B1, (byte)SpriteId.HeartPiece);
            });
    }

    // ---- the puzzles (Archipelago's beta) ------------------------------------------------------------------------
    // What each room asks and does then, the objects moved for it, the blocks to push, the pegs before Turtle Rock. (The pots
    // and the enemies come with the enemies' own changes: EnemyRooms.)
    private static void Puzzles(PuzzleRecord puzzles)
    {
        for (int i = 0; i * 2 + 1 < puzzles.Tags.Length; i++)
        {
            int number = i;
            var (first, second) = ((RoomTag)puzzles.Tags[i * 2], (RoomTag)puzzles.Tags[i * 2 + 1]);
            var own = Game.World.Rooms[(RoomId)number].Original;
            var moved = puzzles.Rooms.GetValueOrDefault(number);
            var blocks = puzzles.Blocks.GetValueOrDefault(number, []).Select(b => RoomBlock.FromStored((ushort)b)).ToList();
            bool other = !blocks.ToHashSet().SetEquals(own.Blocks);
            if (own.Tag1 == first && own.Tag2 == second && moved == null && !other)
                continue;
            Change((RoomId)number, room =>
            {
                (room.Tag1, room.Tag2) = (first, second);
                if (moved != null)
                    MadeOf(room, moved);
                if (other)
                {
                    room.Blocks.Clear();
                    room.Blocks.AddRange(blocks);
                }
            });
        }
        // (a room of switches to hold may have stars too: they do not hold its doors)
        Game.Rules.World.StarTilesHoldDoors = false;
        if (puzzles.Pegs is { Length: 3 } pegs && pegs.ToHashSet().SetEquals(s_pegs))
            Game.Rules.World.TurtleRockPegs = pegs.Select(p => Array.IndexOf(s_pegs, p)).ToArray();
    }

    // the pegs, by where they stand: on the right, above, on the left
    private static readonly int[] s_pegs = { 0x826, 0x5a0, 0x81a };

    // The objects and the doors a ROM stores for a room.
    private static void MadeOf(RoomDefinition room, byte[] stored)
    {
        var said = RoomDefinition.Decode(stored, 0, new byte[14], 0, s_noList, 0, s_noList, 1);
        (room.Floor1, room.Floor2, room.Layout, room.StartQuadrant) = (said.Floor1, said.Floor2, said.Layout, said.StartQuadrant);
        for (int layer = 0; layer < 3; layer++)
        {
            room.Objects[layer].Clear();
            room.Objects[layer].AddRange(said.Objects[layer]);
            room.Doors[layer].Clear();
            room.Doors[layer].AddRange(said.Doors[layer]);
        }
    }
    private static readonly byte[] s_noList = { 0, 0xff, 0xff, 0xff };

    private static void Change(RoomId id, Action<RoomDefinition> change)
    {
        var room = Game.World.Rooms[id];
        s_before.TryAdd(id, room.Definition);   // (a room may be changed twice)
        var changed = room.Definition;
        change(changed);
        room.Set(changed);
    }
}
