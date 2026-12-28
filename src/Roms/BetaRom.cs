using System.Buffers.Binary;
using System.Text.Json;

namespace Randomizer.Roms;

/// <summary>
/// What the beta of Archipelago's game ("A Link to the Past Beta", Alchav's) has that Archipelago's own does not: the steps its
/// file puts on the player's game, the dungeons' prizes that are places like any other, the key rings, the goal of so many
/// dungeons, the weapons' and the enemies' classes of damage, the puzzles' rooms. All the rest of its ROM is as Archipelago's.
/// </summary>
internal static class BetaRom
{
    /// <summary>The game's name for Archipelago, the end of its files' names.</summary>
    public const string Game = "A Link to the Past Beta", Ending = ".aplttpbeta";

    private const int PrizesOn = 0x18018e, WallmastersOn = 0x18018f, FirstPrize = 0x180195, FirstPrizePlayer = 0x1863a0, RingKeys = 0x186390,
        Dungeons = 0x18005f, Wounds = 0x6b8f1, Classes = 0x18c800, HoldSwitch = 0xc570, Pegs = 0x267a1, Beetles = 0x3111f,
        Blocks = 0x26ebe, BlockCount = 99, RoomPointers = 0xf8000, Headers = 0x271e2, RoomCount = 296;
    // the rooms whose objects the puzzles' shuffle moves (PuzzleShuffle.py)
    private static readonly int[] s_puzzleRooms = { 0x0b, 0x4a, 0x4b, 0x59, 0x66, 0x6b, 0x7c, 0x83, 0x8c, 0x9c, 0xb6, 0x126 };

    private const int MostSteps = 16;

    // ---- its file -----------------------------------------------------------------------------------------------------
    /// <summary>The seed's ROM: what its file says to do ("procedure" of its archipelago.json), step by step, on the player's
    /// Japanese 1.0 game.</summary>
    /// <param name="part">Gives a part of the file by its name.</param>
    public static byte[] Make(JsonElement said, Func<string, byte[]> part, byte[] japanese)
    {
        if (!said.TryGetProperty("procedure", out var steps) || steps.ValueKind != JsonValueKind.Array)
            throw new BadPatchException("nothing to change in the game in this file");
        if (steps.GetArrayLength() > MostSteps)
            throw new BadPatchException("the file is damaged");
        var rom = japanese[..];
        foreach (var step in steps.EnumerateArray())
        {
            if (step.ValueKind != JsonValueKind.Array || step.GetArrayLength() != 2 || step[0].ValueKind != JsonValueKind.String || step[1].ValueKind != JsonValueKind.Array)
                throw new BadPatchException("the file is damaged");
            byte[] Of(int i) => i < step[1].GetArrayLength() && step[1][i].ValueKind == JsonValueKind.String ? part(step[1][i].GetString()) : throw new BadPatchException("the file is damaged");
            switch (step[0].GetString())
            {
                case "apply_bsdiff4":
                    rom = RomPatches.Bsdiff(Of(0), rom);
                    break;
                case "apply_tokens":
                    RomPatches.Tokens(Of(0), rom);
                    break;
                case "apply_encrypted_tokens":
                    RomPatches.Tokens(RomCipher.DecodeAll(Of(0), Of(1)), rom);
                    break;
                case "apply_boss_shuffle":
                    PutBosses(Of(0), rom);
                    break;
                case "apply_race_rom_encryption":
                    RomCipher.Hide(rom, Of(0));
                    break;
                // (pictures, colors, the cartridge's sum: the mod plays none of them)
                case "apply_ap_sprites" or "apply_z3pr_palettes" or "apply_boss_prize_crystal_sprite" or "calc_snes_crc":
                    break;
                default:
                    throw new BadPatchException("made by a newer beta of Archipelago than this version of the mod knows");
            }
        }
        return rom;
    }

    // Each boss: its room's list of sprites (WorldRom reads it back), its sprites' pictures.
    private static readonly Dictionary<string, (int List, byte Graphics)> s_bosses = new()
    {
        ["Armos"] = (0xe887, 9), ["Arrghus"] = (0xd997, 20), ["Blind"] = (0xe654, 32), ["Helmasaur"] = (0xe049, 21), ["Kholdstare"] = (0xea01, 22),
        ["Lanmola"] = (0xdccb, 11), ["Moldorm"] = (0xd9c3, 12), ["Mothula"] = (0xdc31, 26), ["Trinexx"] = (0xe5ba, 23), ["Vitreous"] = (0xe457, 22),
    };
    private static readonly Dictionary<string, int> s_lairs = new()
    {
        ["Eastern Palace"] = 200, ["Desert Palace"] = 51, ["Tower of Hera"] = 7, ["Palace of Darkness"] = 90, ["Swamp Palace"] = 6, ["Skull Woods"] = 41,
        ["Thieves Town"] = 172, ["Ice Palace"] = 222, ["Misery Mire"] = 144, ["Turtle Rock"] = 164, ["bottom"] = 28, ["middle"] = 108, ["top"] = 77,
    };

    // The bosses are said apart, by name: they are written where the other ROMs have them.
    private static void PutBosses(byte[] said, byte[] rom)
    {
        using var json = JsonDocument.Parse(said);
        foreach (string where in new[] { "dungeons", "gt_bosses" })
            if (json.RootElement.TryGetProperty(where, out var places) && places.ValueKind == JsonValueKind.Object)
                foreach (var place in places.EnumerateObject())
                {
                    if (!s_lairs.TryGetValue(place.Name, out int room) || place.Value.ValueKind != JsonValueKind.String || !s_bosses.TryGetValue(place.Value.GetString(), out var boss))
                        throw new BadPatchException("made by a newer beta of Archipelago than this version of the mod knows");
                    BinaryPrimitives.WriteUInt16LittleEndian(rom.AsSpan(0x4d62e + room * 2), (ushort)boss.List);
                    if (Header(rom, room) + 3 is var at && at >= rom.Length)
                        throw new BadPatchException("the file is damaged");
                    rom[at] = boss.Graphics;
                }
    }

    private static int Header(byte[] rom, int room) =>
        (rom[RomEnemies.HeaderBank] & 0x7f) << 15 | BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(Headers + room * 2)) & 0x7fff;

    // ---- its places ---------------------------------------------------------------------------------------------------
    /// <summary>The dungeons' prizes are places like any other, that hold any item.</summary>
    public static bool PrizesShuffled(RomImage rom) => rom.Beta && rom.Flag(PrizesOn);

    /// <summary>The address of the item of a dungeon's prize, by its rank among <see cref="RomLocations.Prizes"/>, and of whose it is.</summary>
    public static (int At, int Player) Prize(int rank) => (FirstPrize + rank, FirstPrizePlayer + rank);

    // ---- its rules ----------------------------------------------------------------------------------------------------
    public static void ReadRules(RomImage rom, GameRules rules)
    {
        if (rules.Ganon == GanonNeeds.Dungeons)
            (rules.Ganon, rules.GanonDungeons, rules.GanonCrystals) = (GanonNeeds.SomeDungeons, rom.Byte(Dungeons, 12), 0);
        rules.PrizesAnywhere = PrizesShuffled(rom);
        rules.KeyRings = rom.Bytes(RingKeys, 16)?.Select(b => (int)b).ToArray();
        rules.WallmastersStayDead = rom.Flag(WallmastersOn);
        // (its base has the game's a little changed already, whatever the seed asks)
        rules.WeaponDamages = rom.Bytes(Wounds, 0x80);
        rules.WeaponRows = rom.Bytes(Classes, 0x800);
        rules.WeaponsMixed = Sum(rules.WeaponDamages) != OwnWounds || Sum(rules.WeaponRows) is not (OwnClasses or OwnClassesWithFoes);
    }

    // what its two tables of weapons add up to when a seed does not mix them (with the enemies shuffled, the thief's changes)
    private const uint OwnWounds = 0xe24ad5a7, OwnClasses = 0x81757e0f, OwnClassesWithFoes = 0x848a3bb1;
    private static uint Sum(byte[] table) => (table ?? Array.Empty<byte>()).Aggregate(2166136261, (sum, b) => (sum ^ b) * 16777619);

    /// <summary>What its enemies' randomizer writes that the others' do not (<see cref="RomEnemies.Read"/>).</summary>
    public static void ReadWorld(RomImage rom, EnemyWorld world)
    {
        world.Beetles = rom.Bytes(Beetles, 2);
        if (rom.Bytes(HoldSwitch, 3) is not [0x20, 0x39, 0xcd])   // (its own detector: the puzzles are shuffled)
            return;
        var puzzles = world.Puzzles = new PuzzleRecord { Pegs = Enumerable.Range(0, 3).Select(i => rom.Word(Pegs + i * 2)).ToArray(), Tags = new byte[RoomCount * 2] };
        for (int room = 0; room < RoomCount; room++)
        {
            int header = (rom.Byte(RomEnemies.HeaderBank) & 0x7f) << 15 | rom.Word(Headers + room * 2) & 0x7fff;
            (puzzles.Tags[room * 2], puzzles.Tags[room * 2 + 1]) = ((byte)rom.Byte(header + 5), (byte)rom.Byte(header + 6));
        }
        foreach (int room in s_puzzleRooms)
        {
            int at = Room(rom, room);
            puzzles.Rooms[room] = rom.Bytes(at, Length(rom, at));
        }
        for (int i = 0; i < BlockCount; i++)
            if (rom.Word(Blocks + i * 4) is < RoomCount and var room)
                (puzzles.Blocks.TryGetValue(room, out var blocks) ? blocks : puzzles.Blocks[room] = new()).Add(rom.Word(Blocks + i * 4 + 2));
    }

    /// <summary>What a seed made of such a ROM keeps of it, besides Archipelago's.</summary>
    public static IEnumerable<(int At, int Count)> Kept(RomImage rom)
    {
        if (!rom.Beta)
            return Array.Empty<(int, int)>();
        var weapons = new[] { (Wounds, 0x80), (Classes, 0x800) };
        if (!RomEnemies.In(rom))
            return weapons;
        return weapons.Concat(new[] { (Beetles, 2), (HoldSwitch, 3), (Pegs, 6), (Blocks, BlockCount * 4) })
            .Concat(s_puzzleRooms.Select(room => (RoomPointers + room * 3, 3))).Concat(s_puzzleRooms.Select(room => Room(rom, room)).Select(at => (at, Length(rom, at))));
    }

    // what a room is made of: its floors and layout, then its three layers
    private static int Room(RomImage rom, int room) => (rom.Byte(RoomPointers + room * 3 + 2) & 0x7f) << 15 | rom.Word(RoomPointers + room * 3) & 0x7fff;

    private static int Length(RomImage rom, int from)
    {
        int at = from + 2;
        for (int layer = 0; layer < 3; layer++, at += 2)
            for (bool doors = false; rom.Word(at, 0xffff) != 0xffff;)
                if (rom.Word(at) == 0xfff0)
                    (doors, at) = (true, at + 2);
                else
                    at += doors ? 2 : 3;
        return at - from;
    }
}
