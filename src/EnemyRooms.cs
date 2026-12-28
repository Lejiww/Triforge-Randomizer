using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Enemy shuffle in the game (Gen.EnemyShuffle, after Archipelago's EnemyShuffle.py, MIT): the seed's sprite graphics
/// sets (Game.Graphics.SpriteSets) and rooms (their set, their sprites changed); the game's data the generator starts from. The
/// rooms of the seed before are put back as they were. A seed made of a ROM the enemies' randomizer went through:
/// <see cref="ApplyRom"/>.
/// </summary>
internal static partial class EnemyRooms
{
    private static readonly Dictionary<int, RoomDefinition> s_before = new();
    private static readonly Dictionary<(int, int), (List<AreaSprite> Sprites, (int Graphics, int Palette) Gfx)> s_areasBefore = new();

    /// <summary>The game's rooms and sprite graphics sets, as the generator needs them (Gen.EnemyShuffle.Game).</summary>
    public static Gen.EnemyGame GameData()
    {
        var game = new Gen.EnemyGame();
        for (int r = 0; r < 0x128; r++)
        {
            var def = Game.World.Rooms[(RoomId)r].Original;
            game.RoomGroup[r] = def.Header[3];
            game.RoomSprites[r] = def.Sprites.Select(Type).ToArray();
        }
        foreach (int a in Gen.EnemyData.Areas)
        {
            var (set, area) = AreaOf(a);
            game.AreaGroup[a] = area >= 0x80 ? 0 : Game.Story.World.SpriteGraphics(set, (AreaId)area).Graphics;
            game.AreaSprites[a] = Game.Story.World.Sprites(set, (AreaId)area).Select(s => (int)s.Type).ToArray();
        }
        for (int g = 0; g < Game.Graphics.SpriteSets.Count; g++)
        {
            var s = Game.Graphics.SpriteSets.Original(g);
            for (int i = 0; i < 4; i++)
                game.Groups[g, i] = (int)(s[i] ?? 0);   // (0: the sheet loaded before stays)
        }
        return game;
    }

    // The sprite palettes a game room shows its sprites in: those loaded with its dungeon's entrance (the game keeps
    // them from room to room): the entrance into the room, else one into the dungeon whose map has it, else its own.
    private static int EntrancePalette(int room)
    {
        var rooms = Game.Data.Assets.Get("kEntranceData_rooms");
        var palaces = Game.Data.Assets.Get("kEntranceData_palace");
        int entrances = rooms.Length / 2;
        for (int i = 0; i < entrances; i++)
            if (BitConverter.ToUInt16(rooms, i * 2) == room)
                return Game.World.Rooms[(RoomId)room].Original.Palette;
        for (int p = 0; p < 14; p++)
        {
            var map = Game.Data.Assets.DungeonFloorLayout((DungeonId)p);
            for (int i = 0; i < map.Length; i++)
                if (map[i] == room && room != 0x0f)
                    for (int e = 0; e < entrances; e++)
                        if (palaces[e] == p * 2)
                            return Game.World.Rooms[(RoomId)BitConverter.ToUInt16(rooms, e * 2)].Original.Palette;
        }
        return Game.World.Rooms[(RoomId)room].Original.Palette;
    }

    // Each sprite type's own colors for the three sprite palettes that change with the place (0, 5, 6): those of
    // the place showing it in most of the game (a room: its dungeon entrance's palettes; an area: its palettes, its
    // world), whatever palettes its code draws in.
    private static Dictionary<int, (int, int, int)> s_own;

    private static Dictionary<int, (int, int, int)> OwnPalettes()
    {
        if (s_own != null)
            return s_own;
        var votes = new Dictionary<int, Dictionary<(int, int, int), int>>();
        void Vote(int t, (int, int, int) set)
        {
            if (t >= 0xF3 || set.Item2 < 0 || set.Item3 < 0) return;
            if (!votes.TryGetValue(t, out var d)) votes[t] = d = new();
            d[set] = d.GetValueOrDefault(set) + 1;
        }
        for (int r = 0; r < 0x128; r++)
        {
            var set = Game.Graphics.SpritePalettes.OfRoomPalette(EntrancePalette(r));
            foreach (var s in Game.World.Rooms[(RoomId)r].Original.Sprites)
                if (s.B0 < 0xFD)
                    Vote(Type(s), set);
        }
        foreach (int a in Gen.EnemyData.Areas)
        {
            var (set, area) = AreaOf(a);
            if (area >= 0x80) continue;
            var pal = Game.Graphics.SpritePalettes.OfAreaPalette(Game.Story.World.SpriteGraphics(set, (AreaId)area).Palette, area >= 0x40);
            foreach (var s in Game.Story.World.Sprites(set, (AreaId)area))
                Vote((int)s.Type, pal);
        }
        return s_own = votes.ToDictionary(kv => kv.Key, kv => kv.Value.OrderByDescending(p => p.Value).First().Key);
    }

    // A place the seed changed: each enemy put there in its own colors for the three palettes that change (as in
    // its own places), whichever of them it draws in.
    private static void OwnColors(IEnumerable<int> types, Action<int, int, int[]> set)
    {
        var own = OwnPalettes();
        foreach (int t in types.Distinct())
            if (t < 0xF3 && own.TryGetValue(t == (int)SpriteId.DialogueTester ? (int)SpriteId.GreenEyegore : t, out var p))   // (a mimic: a green eyegore)
            {
                foreach (var (row, n) in new[] { (0, p.Item1), (5, p.Item2), (6, p.Item3) })
                    if (Game.Graphics.SpritePalettes.Colors(row, n) is { } c)   // (none: the place's)
                        set(t, row, c);
            }
    }

    // an area as Archipelago numbers them: 0-0x8F the day's sprite set (1) before Agahnim, 0x90 on the light world's
    // after him (2); the dark world and the special areas have the same sprites in both (SetsOf)
    private static (int Set, int Area) AreaOf(int a) => a < 0x90 ? (1, a) : (2, a - 0x90);
    private static int[] SetsOf(int a) => a >= 0x90 ? new[] { 2 } : a < 0x40 ? new[] { 1 } : new[] { 1, 2 };

    // changes an area's sprites and pictures for one sprite set, and keeps what they were
    private static void Change(int set, int area, List<AreaSprite> sprites, int graphics)
    {
        var world = Game.Story.World;
        (int Graphics, int Palette) gfx = area < 0x80 ? world.SpriteGraphics(set, (AreaId)area) : (0, 0);
        s_areasBefore.TryAdd((set, area), (world.Sprites(set, (AreaId)area).ToList(), gfx));
        world.SetSprites(set, (AreaId)area, sprites);
        if (area < 0x80 && graphics >= 0)
            world.SetSpriteGraphics(set, (AreaId)area, graphics, gfx.Palette);
    }

    // a sprite's type, overlords 0x100 on (their mark in the room's list: x's top three bits set, y's two not both)
    private static int Type(RoomSprite s) => (s.B1 & 0xE0) == 0xE0 && (s.B0 & 0x60) != 0x60 ? 0x100 | s.Type : s.Type;

    /// <summary>The seed's enemies in the rooms (null: the game's back).</summary>
    public static void Apply(SeedRecord seed)
    {
        foreach (var (room, before) in s_before)
            Game.World.Rooms[(RoomId)room].Set(before);
        s_before.Clear();
        foreach (var ((set, area), (sprites, gfx)) in s_areasBefore)
        {
            Game.Story.World.SetSprites(set, (AreaId)area, sprites);
            if (area < 0x80)
                Game.Story.World.SetSpriteGraphics(set, (AreaId)area, gfx.Graphics, gfx.Palette);
        }
        s_areasBefore.Clear();
        Game.Graphics.SpriteSets.Reset();
        Game.Graphics.SpritePalettes.Clear();
        Game.Rules.Enemies.ResetBehavior();
        if (seed == null)
            return;
        Game.Rules.Enemies.TerrorpinsWander = seed.Rules.TerrorpinsWander;
        if (seed.EnemyWorld is { } world)
        {
            ApplyRom(world);
            return;
        }
        if (seed.Rules.AsTheirRoms)
        {
            ApplyRomsOwn();
            ApplyAreas(seed.AreaLists ?? new());
        }
        foreach (var (set, subs) in seed.EnemyGroups ?? new())
            if (subs is { Length: 4 })
                Game.Graphics.SpriteSets.Set(set, (SpriteSheetId)subs[0], (SpriteSheetId)subs[1], (SpriteSheetId)subs[2], (SpriteSheetId)subs[3]);
        foreach (var (room, change) in seed.EnemyRooms ?? new())
        {
            var def = Game.World.Rooms[(RoomId)room].Definition;
            s_before[room] = Game.World.Rooms[(RoomId)room].Definition;
            def.Header[3] = (byte)change.Group;
            foreach (var p in change.Sprites)
            {
                if (p is not { Length: 2 } || p[0] < 0 || p[0] >= def.Sprites.Count)
                    continue;
                var old = def.Sprites[p[0]];
                int type = p[1];
                // a Wallmaster is put as the overlord that drops it; an enemy loses the old sprite's subtype bits
                def.Sprites[p[0]] = type == 0x90 ? RoomSprite.FromStored(old.B0, (byte)(old.B1 | 0xE0), 0x09)
                    : type >= 0x100 ? RoomSprite.FromStored(old.B0, old.B1, (byte)type)
                    : RoomSprite.FromStored((byte)(old.B0 & 0x9F), (byte)(old.B1 & 0x1F), (byte)type);
            }
            Game.World.Rooms[(RoomId)room].Set(def);
            if (!Gen.EnemyData.BossRooms.Contains(room))   // (a boss room: the boss's colors, BossRooms)
                OwnColors(change.Sprites.Where(p => p is { Length: 2 }).Select(p => p[1] == 0x90 ? 0x09 : p[1]), (t, p, c) => Game.Graphics.SpritePalettes.SetRoomColors(Game.World.Rooms[(RoomId)room], (SpriteId)t, p, c));
        }
        foreach (var (a, change) in seed.EnemyAreas ?? new())
        {
            var (set, area) = AreaOf(a);
            if (area >= 0x90)
                continue;
            var sprites = Game.Story.World.Sprites(set, (AreaId)area).ToList();
            foreach (var p in change.Sprites)
            {
                if (p is not { Length: 2 } || p[0] < 0 || p[0] >= sprites.Count)
                    continue;
                var old = sprites[p[0]];
                // the falling rocks' marker at the area's top left; a Wallmaster as the Houlihan overlord does
                sprites[p[0]] = p[1] == 0xF4 ? new AreaSprite(0, 0, (SpriteId)0xF4)
                    : new AreaSprite(old.X, old.Y, (SpriteId)(p[1] == 0x90 ? 0xFB : p[1] & 0xFF));
            }
            foreach (int s in SetsOf(a))
                Change(s, area, sprites, change.Group);
            OwnColors(change.Sprites.Where(p => p is { Length: 2 }).Select(p => p[1] == 0x90 ? 0xFB : p[1]), (t, p, c) => Game.Graphics.SpritePalettes.SetAreaColors(Game.World.Areas[(AreaId)area], (SpriteId)t, p, c));
        }
    }
}
