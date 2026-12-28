// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <summary>The bosses put in their rooms: who is there, the pictures, and for the two that have a shell the room itself (it is part of the room).</summary>
internal static class Lairs
{
    private const int Headers = 0x1b0375, HeaderSize = 14, ObjectPointers = 0xf8000, ObjectsMoved = 0x1b377f, ArchipelagosMoved = 0x1b379a;
    private const int IceShell = 0xf95, RockShell = 0xff2, KholdstareRoom = 222, TrinexxRoom = 164;

    /// <summary>Where the ROM keeps what each of these rooms is made of.</summary>
    public static readonly (int Room, int At)[] Places =
        [(200, 0x51585), (51, 0xf878a), (7, 0xfcaee), (90, 0xfa7cb), (6, 0xfa15a), (41, 0xfc186),
            (172, 0xfd9af), (222, 0xfcae1), (144, 0xfba9e), (164, 0xfe700), (28, 0xff749), (108, 0xffa56), (77, 0xffd41)];

    /// <param name="bosses">Who is in each room, in the order of <see cref="Tables.Lairs"/>.</param>
    public static void Write(SeedBytes rom, Groups groups, IReadOnlyList<string> bosses)
    {
        foreach (string name in bosses)
        {
            var (_, group, kind, _) = Tables.Bosses[name];
            var (pictures, foe) = (groups.Of(group), Array.Find(Tables.All, f => f.Id == kind));
            for (int q = 0; q < 4; q++)
                pictures.Kept[q] = foe.Sheets(q).Length > 0;
        }
        Put(rom, bosses, ObjectsMoved, spaced: true);
        rom.Write(0xea081, Enumerable.Repeat((byte)0xea, 15).ToArray());   // (the game's code that makes Blind come out of the maiden is skipped)
        rom[0x4de81] = 0;                                                  // (and the maiden is not in her cell)
    }

    /// <summary>The same as Archipelago does it.</summary>
    public static void WriteArchipelagos(SeedBytes rom, IReadOnlyList<string> bosses)
    {
        Put(rom, bosses, ArchipelagosMoved, spaced: false);
        // (Blind at home comes from the maiden, as ever; else his door closes)
        bool home = bosses[Array.FindIndex(Tables.Lairs, l => l.Dungeon == "ThievesTown")] == "Blind";
        rom[0x1b0101] = (byte)(home ? 0 : 1);
        rom[0x4de81] = (byte)(home ? 6 : 0);
    }

    /// <param name="spaced">Leave between two rebuilt rooms the gap Enemizer leaves.</param>
    private static void Put(SeedBytes rom, IReadOnlyList<string> bosses, int to, bool spaced)
    {
        var changed = new SortedDictionary<int, RoomObjects>();
        foreach (var (lair, name) in Tables.Lairs.Zip(bosses))
        {
            var (list, group, _, all) = Tables.Bosses[name];
            int header = Headers + lair.Room * HeaderSize;
            RoomObjects Objects() => changed.TryGetValue(lair.Room, out var o) ? o : changed[lair.Room] = new(rom, lair.Room);

            rom.Write(lair.Said, (byte)list, (byte)(list >> 8));
            rom[header + 3] = (byte)group;
            if (name == "Trinexx" && lair.Room != TrinexxRoom)
            {
                Objects().AddShell(lair.X, lair.Y - 2, lair.Clear, RockShell);
                (rom[header], rom[header + 4]) = (0x60, 4);
            }
            if (name == "Kholdstare" && lair.Room != KholdstareRoom)
            {
                Objects().AddShell(lair.X, lair.Y, lair.Clear, IceShell);
                (rom[header], rom[header + 4]) = (0xe0, 1);
            }
            if (name != "Trinexx" && lair.Room == TrinexxRoom)
                Objects().RemoveShell(RockShell);
            if (name != "Kholdstare" && lair.Room == KholdstareRoom)
                Objects().RemoveShell(IceShell);

            // two of the tower's rooms hold more than their boss: a list of their own
            if (lair.Dungeon is "GanonsTower1" or "GanonsTower2")
            {
                int at = lair.Dungeon == "GanonsTower1" ? 0x4d87e : 0x4d8b6;
                rom.Write(lair.Said, (byte)at, (byte)(at >> 8));
                rom.Write(at, [0, .. all, .. lair.Dungeon == "GanonsTower1" && name == "Arrghus" ? lair.More[..6] : lair.More, 0xff]);
            }
        }

        foreach (var (room, objects) in changed)
        {
            int address = (to >> 15) << 16 | to & 0x7fff | 0x8000;
            rom.Write(ObjectPointers + room * 3, (byte)address, (byte)(address >> 8), (byte)(address >> 16));
            to = objects.Write(rom, to, spaced);
        }
    }

    /// <summary>What a room is made of: three layers of objects, each with its doors.</summary>
    private sealed class RoomObjects
    {
        private byte _first, _second;
        private readonly List<byte[]>[] _objects = [new(), new(), new()], _doors = [new(), new(), new()];

        public RoomObjects(SeedBytes rom, int room)
        {
            int at = Array.Find(Places, p => p.Room == room).At + 2;
            (_first, _second) = (rom[at - 2], rom[at - 1]);
            bool doors = false;
            for (int layer = 0; layer < 3;)
            {
                if (rom[at] == 0xf0 && rom[at + 1] == 0xff)
                    (doors, at) = (true, at + 2);
                if (rom[at] == 0xff && rom[at + 1] == 0xff)
                    (doors, at, layer) = (false, at + 2, layer + 1);
                else if (doors)
                    (_, at) = (Add(_doors[layer], rom[at], rom[at + 1]), at + 2);
                else
                    (_, at) = (Add(_objects[layer], rom[at], rom[at + 1], rom[at + 2]), at + 3);
            }
        }

        private static bool Add(List<byte[]> to, params byte[] bytes)
        {
            to.Add(bytes);
            return true;
        }

        public void AddShell(int x, int y, bool clear, int shell)
        {
            _first = 0xf0;
            if (clear)
                _objects[1].Clear();
            _objects[1].Add([(byte)(x << 2 & 0xfc | shell & 3), (byte)(y << 2 & 0xfc | shell >> 2 & 3), (byte)(0xf0 | shell >> 4 & 0xf)]);
        }

        public void RemoveShell(int shell) => _objects[1].RemoveAll(o => o[0] < 0xfc && o[2] >= 0xf8 && (o[2] << 4 | 0x80 | (o[1] & 3) << 2 | o[0] & 3) == shell);

        /// <returns>Where the next room goes (a door of the first two layers counts for three bytes, as Enemizer has it).</returns>
        public int Write(SeedBytes rom, int at, bool spaced)
        {
            var all = new List<byte> { _first, _second };
            for (int layer = 0; layer < 3; layer++)
            {
                all.AddRange(_objects[layer].SelectMany(o => o));
                if (layer == 2 || _doors[layer].Count > 0)
                    all.AddRange([0xf0, 0xff]);
                all.AddRange(_doors[layer].SelectMany(d => d));
                all.AddRange([0xff, 0xff]);
            }
            if (!spaced)
            {
                rom.Write(at, all.ToArray());
                return at + all.Count;
            }
            rom.Write(at, [.. all, 0xff, 0xff]);   // (its end twice: the next room is over the second)
            return at + all.Count + _doors[0].Count + _doors[1].Count;
        }
    }
}
