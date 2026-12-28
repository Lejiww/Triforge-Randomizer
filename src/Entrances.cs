using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The entrance shuffle in the game (Archipelago's Rom.py "patch entrance/exits/holes" and z3randomizer's fixes for
/// doors leading elsewhere): the doors, holes and exits rewritten; leaving a room for the overworld sets the world
/// from the area (the light world's caves may lead to the dark world: FakeWorldFix, the bunny, the frog and the
/// smith); the world after a death or a file loaded (DoWorldFix, SetDeathWorldChecked); the frog / smith through
/// any door; the floodgate's water kept; the potion shop's powder at once; Turtle Rock's bombable exits open.
/// A seed without it changes nothing; the seed before is undone first.
/// </summary>
internal static class Entrances
{
    // the fall hole table's first address in the ROM (kFallHole_Entrances, 0x1BB84C): a hole's address - it = its place
    private const int kHoleTable = 0xDB84C;

    private static readonly List<(int Door, int Entrance)> s_doors = new();
    private static readonly List<(int Hole, int Entrance)> s_holes = new();
    private static readonly List<Exit> s_exits = new();
    private static readonly List<(int Room, RoomDefinition Before)> s_rooms = new();
    private static EntranceRecord s_on;
    private static bool s_inverted;

    /// <param name="inverted">The inverted world: its world fixes (z3randomizer's *_Inverted) even without a shuffle.</param>
    /// <param name="rules">The rules of the seed played, null for the original game.</param>
    public static void Apply(EntranceRecord seed, bool inverted = false, GameRules rules = null)
    {
        // undone in the reverse order
        foreach (var (door, entrance) in Enumerable.Reverse(s_doors))
            Game.World.Entrances.RedirectDoor(door, (EntranceId)entrance);
        foreach (var (hole, entrance) in Enumerable.Reverse(s_holes))
            Game.World.Entrances.RedirectHole(hole, (EntranceId)entrance);
        foreach (var exit in s_exits)
            exit.Reset();
        foreach (var (room, before) in s_rooms)
            Game.World.Rooms[(RoomId)room].Set(before);
        s_doors.Clear();
        s_holes.Clear();
        s_exits.Clear();
        s_rooms.Clear();
        s_on = null;
        s_inverted = s_respawns = false;
        (s_cameFrom, s_beatenIn) = (null, null);
        Game.Story.SetRule(StoryRule.DarkWorldRespawn, null);
        HandlersOff();
        s_inverted = inverted;
        s_worlds = rules?.Worlds ?? new();
        s_asTheirRoms = rules?.AsTheirRoms == true;
        Game.Rules.World.Inverted = inverted;
        // the logic of every seed counts on Link starting again at home; the rest where doors or the seed's ROM ask it
        s_respawns = rules != null;
        if (s_respawns)
            Game.Story.SetRule(StoryRule.DarkWorldRespawn, DeathWorld);
        if (inverted || rules?.AsTheirRoms == true)
            WorldFixes();
        if (seed == null || seed.Doors.Count + seed.Holes.Count + seed.Exits.Count == 0)
            return;
        s_on = seed;

        foreach (var d in seed.Doors)
            s_doors.Add((d[0], (int)Game.World.Entrances.RedirectDoor(d[0], (EntranceId)d[1], "Entrance shuffle")));
        foreach (var h in seed.Holes)
            foreach (int address in h.Skip(1))
                if (address - kHoleTable is int i and >= 0 and < 0x40)
                    s_holes.Add((i, (int)Game.World.Entrances.RedirectHole(i, (EntranceId)h[0])));
        var exits = Game.World.Exits.All.ToList();   // (a seed names an exit by its place in the game's table, not by its room)
        foreach (var x in seed.Exits.Where(x => x[0] >= 0 && x[0] < exits.Count))
        {
            exits[x[0]].Set(x.Skip(2).ToArray());
            s_exits.Add(exits[x[0]]);
        }
        OpenTurtleRockExits();
        Hooks(seed);
    }

    // fix_trock_doors: Turtle Rock's two bombable exits pre-opened (Rom.py 0xFED31, 0xFEE41: 0x2A -> 0x0E), so that Link
    // coming in through them from outside is not shut in
    private static readonly (int Room, int Lo)[] kTurtleRockExits = { (0x23, 0x81), (0xd5, 0x61) };

    private static void OpenTurtleRockExits()
    {
        foreach (var (room, lo) in kTurtleRockExits)
        {
            var def = Game.World.Rooms[(RoomId)room].Definition;
            bool found = false;
            foreach (var doors in def.Doors)
            {
                int i = doors.FindIndex(d => d.Lo == lo && d.Type == 0x2a);
                if (i < 0)
                    continue;
                doors[i] = RoomDoor.FromStored(doors[i].Lo, 0x0e);
                found = true;
                break;
            }
            if (!found)
            {
                Log?.Invoke($"entrance shuffle: no bombable exit {lo:X2} in room {room:X2}");
                continue;
            }
            s_rooms.Add((room, Game.World.Rooms[(RoomId)room].Definition));
            Game.World.Rooms[(RoomId)room].Set(def);
        }
    }

    /// <summary>The mod's log (problems found applying a seed).</summary>
    public static Action<string> Log;

    // the world kept right where doors lead into the other one (and in the inverted world)
    private static void WorldFixes()
    {
        DoorFixes(true);
        s_leftRoom ??= Game.Events.World.CameOutdoors.Subscribe(_ => LeftRoom());
        Game.Sound.OverworldMusic = g => (MusicTrack)Song((int)g);
        Songs.Apply(s_asTheirRoms);
    }

    private static void Hooks(EntranceRecord seed)
    {
        WorldFixes();
        Game.Rules.World.FollowerAnyDoor = seed.SmithTravelsFreely;
        Game.Rules.World.FloodgateStays = seed.SwampPatch;
        Game.Rules.World.PowderAnyTime = seed.PowderPatch;
        s_roomDrawn?.Dispose();
        s_roomDrawn = seed.CastleDoorsBlocked ? Game.Events.World.RoomDrawn.Subscribe(e => CastleFence(e.Room)) : null;
    }

    // the mod's handlers of the game's events while a seed's doors are on
    private static IDisposable s_leftRoom, s_roomDrawn, s_doorTaken;

    private static void HandlersOff()
    {
        s_leftRoom?.Dispose();
        s_leftRoom = null;
        Game.Rules.World.FollowerAnyDoor = false;
        Game.Rules.World.FloodgateStays = false;
        Game.Rules.World.PowderAnyTime = false;
        s_roomDrawn?.Dispose();
        s_roomDrawn = null;
        Game.Sound.OverworldMusic = null;
        Songs.Apply(false);
        Game.Rules.World.Inverted = false;
        DoorFixes(false);
    }

    // PreOverworld_LoadProperties_ChooseMusic (z3randomizer): the area's own song (a cave may come out in the other
    // world), only going on (0xF3) when it is the one a house turned down
    private static int Song(int game)
    {
        if (game != 0xf3 && !s_asTheirRoms)
            return game;   // (the game chose the area's song itself)
        int area = (int)Game.World.OverworldArea;
        int song;
        if ((area | 0x40) is 0x43 or 0x45 or 0x47)
            song = 2;                                     // death mountain
        else if (area == 0x18)
            song = 7;                                     // the village
        else if (area == 0 && (Game.World.Areas[AreaId.MasterSwordGrove].Flags & 0x40) == 0)
            song = 5;                                     // the lost woods, the sword still there
        else
            song = Game.Story.Progress < StoryProgress.ZeldaRescued ? 3 : 2;  // the legend's music before the rain ends, else the field's
        if (DarkWorld)
            song = area is 0x40 or 0x43 or 0x45 or 0x47 ? 13 : 9;
        if (!Game.Items[Equipment.MoonPearl].Has && Game.Rules.World.IsBunnyWorld(DarkWorld))
            song = 4;                                     // bunny
        if (Game.Sound.QueuedMusic == MusicTrack.LowerVolume && (int)Game.Sound.LastMusic == song)
            song = 0xf3;
        return song;
    }

    // BlockCastleDoorsInRain (Standard): in the rain, a fence of pegs and rails before the castle's upper doors (rooms
    // 0x60 west, 0x62 east), whose ways out may now lead anywhere (z3randomizer's CastleWestEntrance / CastleEastEntrance)
    internal static void CastleFence(Room room)
    {
        if (Game.Story.Progress >= StoryProgress.ZeldaRescued || (room.Id != RoomId.HyruleCastle1FWestEntrance && room.Id != RoomId.HyruleCastle1FEastEntrance))
            return;
        int qx = room.Id == RoomId.HyruleCastle1FWestEntrance ? 32 : 0, qy = 32;   // the west room's door in its right half, both in the lower half
        void At(int x, int y, int tile) => room.SetDrawnTile(qx + x, qy + y, tile);
        foreach (var (x, y) in new[] { (11, 21), (11, 26), (20, 21), (20, 26) })
            At(x, y, 0x08e1);   // square peg
        for (int x = 12; x <= 19; x++)
            At(x, 21, 0x08e2);   // horizontal rail
        for (int y = 22; y <= 25; y++)
        {
            At(11, y, 0x08e3);   // vertical rail
            At(20, y, 0x08e3);
        }
    }

    // ---- the doors' frames (z3randomizer's doorframefixes.asm, MIT): by the door Link came in by, not its entrance --
    // EntranceDoorFrameTable, EntranceAltDoorFrameTable (tables.asm): each door's (the door table's order) doors drawn
    // opened when Link comes back out
    private static readonly int[] kDoorFrame =
    {
        0x0816, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x05CC, 0x05D4, 0x0BB6, 0x0B86, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0DE8, 0x0B98, 0x14CE, 0x0000, 0x1C50, 0xFFFF, 0x1466, 0x0000, 0x1AB6, 0x0B98, 0x1AB6,
        0x040E, 0x9C0C, 0x1530, 0x0A98, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0816, 0x0DE8,
        0x0000, 0x0000, 0x0000, 0x0000, 0x09AC, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x041A, 0x0000, 0x091E, 0x09AC, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0AA8, 0x07AA, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
    };
    private static readonly int[] kAltDoorFrame =
    {
        0x0000, 0x01AA, 0x8124, 0x87BE, 0x8158, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x82BE,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
        0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
    };

    private static int s_lastDoor;   // PreviousOverworldDoor: the door table's place + 1, 0 none

    private static void DoorFixes(bool on)
    {
        s_lastDoor = 0;
        s_doorTaken?.Dispose();
        s_doorTaken = on ? Game.Events.World.DoorTaken.Subscribe(d => s_lastDoor = d.Door + 1) : null;
        Game.World.Entrances.DoorFrame = on ? DoorFrame : null;
        // WalkDownIntoTavern: the tavern's back door (place 0x42) leads down into its room
        Game.World.Entrances.WalkDownInto = on ? () => s_lastDoor == 0x43 : null;
    }

    private static (int, int)? DoorFrame() =>
        s_lastDoor > 0 && s_lastDoor <= kDoorFrame.Length ? (kDoorFrame[s_lastDoor - 1], kAltDoorFrame[s_lastDoor - 1]) : null;

    /// <summary>The doors a door's room shows opened when Link comes back out (its place in the door table).</summary>
    public static (int Normal, int Fancy) DoorFrameOf(int door) =>
        door >= 0 && door < kDoorFrame.Length ? (kDoorFrame[door], kAltDoorFrame[door]) : (0, 0);

    /// <summary>The door Link starts behind (a starting point in a cave of one door): its place + 1.</summary>
    public static void StartBehindDoor(int doorPlus1) => s_lastDoor = doorPlus1;

    // ---- the world --------------------------------------------------------------------------------------------

    private static bool DarkWorld => Game.World.IsDarkWorld;

    private static WorldKeeping s_worlds = new();
    private static bool s_asTheirRoms;
    private static bool s_respawns;

    // ---- Agahnim: the game takes him for the first or the second by the world Link is in. The doors of the two towers may
    // be in either world (shuffled, or inverted), and the first, taken for the second, would never let Link go: here, as
    // in the randomizers (GetAgahnimType, GetAgahnimDeath...), he goes by his room.
    private static bool? s_cameFrom;      // while Link is there: the world he came from
    private static RoomId? s_beatenIn;    // beaten: nothing more until Link leaves

    private static bool AtAgahnims(out bool second)
    {
        var room = Game.World.IsIndoors ? Game.World.Room : null;
        second = room == RoomId.GanonsTower7FAgahnim;
        return second || room == RoomId.AgahnimsTower7FAgahnim;
    }

    /// <summary>Before each frame of the game.</summary>
    public static void FrameStarting()
    {
        if (!s_respawns || Game.World.Module <= GameModule.LoadingFile || !AtAgahnims(out bool second))
        {
            LeaveAgahnim();
            s_beatenIn = null;
        }
        else if (s_cameFrom == null && s_beatenIn == null)
        {
            s_cameFrom = Game.World.IsDarkWorld;
            Game.World.IsDarkWorld = second;
        }
    }

    // Back in the world he came from (the way out, a game saved and quit).
    private static void LeaveAgahnim()
    {
        if (s_cameFrom is { } dark)
            Game.World.IsDarkWorld = dark;
        s_cameFrom = null;
    }

    // Beaten in his tower, Link is in his own world, wherever its door was (then sent to the other one); beaten in Ganon's
    // Tower, in the pyramid's.
    private static void AgahnimBeaten()
    {
        if (!s_respawns || !AtAgahnims(out bool second))
            return;
        LeaveAgahnim();
        s_beatenIn = Game.World.Room;
        if (s_worlds.SetByAgahnim)
            Game.World.IsDarkWorld = second != s_inverted;
    }

    // FixAga2Bunny: out of Ganon's Tower on the pyramid, a rabbit without the pearl.
    private static void OnThePyramid()
    {
        if (!s_respawns || !s_worlds.SetByArea)
            return;
        Game.World.IsDarkWorld = !s_inverted;
        if (!Game.Items[Equipment.MoonPearl].Has && Game.Rules.World.IsBunnyWorld(!s_inverted))
        {
            Game.Link.ForceBunny();
            Game.Sound.PlayMusic(MusicTrack.Bunny);
        }
    }

    /// <summary>The mod's part in the game's events, once and for all.</summary>
    public static void Load()
    {
        Game.Events.Frame.Starting.Subscribe(_ => FrameStarting());
        Game.Events.Bosses.Defeated.Subscribe(_ => AgahnimBeaten());
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (e.Previous == GameModule.GanonEmerges && e.Current == GameModule.Overworld)
                OnThePyramid();
        });
    }

    // Link starts again in his own world, the light one; in the inverted game the dark one, where neither the frog nor the
    // smith comes with him (DoWorldFix, DoWorldFix_Inverted).
    private static void SetHome()
    {
        SetWorld(s_inverted);
        if (s_inverted && Game.Link.Follower is Follower.Frog or Follower.Smith)
            Game.Link.Follower = Follower.None;
    }

    // FixFrogSmith: the frog in the light world is the smith, the smith in the dark world the frog
    private static void SetWorld(bool dark)
    {
        Game.World.IsDarkWorld = dark;
        var f = Game.Link.Follower;
        if (!dark && f == Follower.Frog)
            Game.Link.Follower = Follower.Smith;
        else if (dark && f == Follower.Smith)
            Game.Link.Follower = Follower.Frog;
    }

    // FakeWorldFix and FixBunnyOnExitToLightWorld: out of a room, the world is the area's; a bunny who comes out in
    // his own world (or with the pearl) is Link again (the dark world without the pearl makes him one: the game's)
    private static void LeftRoom()
    {
        bool dark = ((int)Game.World.OverworldArea & 0x40) != 0;
        if (s_worlds.SetByArea)
            SetWorld(dark);
        // TurtleRockEntranceFix (inverted): coming out at Turtle Rock, its entrance is open
        if (s_inverted && Game.World.OverworldArea == AreaId.TurtleRock)
            Game.World.Areas[AreaId.TurtleRock].Flags |= 0x20;
        if (Game.Link.IsBunny && (Game.Items[Equipment.MoonPearl].Has || !Game.Rules.World.IsBunnyWorld(dark)))
            Game.Link.ForceNotBunny();
    }

    // SetDeathWorldChecked / DoWorldFix: dead or saved and quit, which world Link starts again in (true: the one he is
    // in; the game: the dark world once Agahnim is beaten)
    private static bool DeathWorld()
    {
        LeaveAgahnim();
        if (Game.World.CurrentDungeon != null)
        {
            // (Bugfix_PreAgaDWDungeonDeathToFakeDW: a death in a dungeon keeps its world, but for one the mirror just left)
            if (s_worlds.KeptInDungeons && Game.Memory.mosaic_level == 0 || Game.Story.Progress >= StoryProgress.AgahnimBeaten)
                return true;
            SetHome();
            return s_inverted;
        }
        if (Game.World.IsIndoors && Game.World.Room == 0 && (s_on?.GanonAtPyramid ?? true) && s_worlds.BackAtGanons)
        {
            SetWorld(!s_inverted);   // dead to Ganon: back on the pyramid (the inverted world: by the castle)
            return true;
        }
        if (WorldFix())
            return true;
        SetHome();
        return s_inverted;
    }

    /// <summary>DoWorldFix (a file loaded from the file select): without the mirror, with the old man, or before
    /// Agahnim, Link starts again in his own world.</summary>
    public static void FileLoaded()
    {
        if (!s_respawns)
            return;
        if (!WorldFix())
            SetHome();
        AgahnimsBack();
    }

    // A game file where an Agahnim is marked beaten but what follows never came (Link not sent to the other world, no hole down
    // to Ganon): he is there again.
    private static void AgahnimsBack()
    {
        const int beaten = 0x800, hole = 0x20;
        if (Game.Story.Progress < StoryProgress.AgahnimBeaten)
            Game.World.Rooms[RoomId.AgahnimsTower7FAgahnim].Flags &= ~beaten;
        if ((Game.World.Areas[AreaId.Pyramid].Flags & hole) == 0)
            Game.World.Rooms[RoomId.GanonsTower7FAgahnim].Flags &= ~beaten;
    }

    private static bool WorldFix()
    {
        if (s_worlds.HomeWithoutMirror && (Game.Link.Follower == Follower.OldMan || !Game.Items[ItemId.Mirror].Has))
            return false;   // (Bugfix_MirrorlessSQToLW)
        return Game.Story.Progress >= StoryProgress.AgahnimBeaten;
    }
}
