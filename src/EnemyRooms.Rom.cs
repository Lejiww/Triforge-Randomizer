using Triforge.Api;

namespace Randomizer;

internal static partial class EnemyRooms
{
    private const int CastleArea = 0x1b, PedestalArea = 0x1a, MimicCave = 0x10c;
    // (the castle's sets, before and after Agahnim: the ROMs load there a sheet of their own, for Murahdahla, in their
    // fourth; the mod has him another way and leaves the game's)
    private static readonly int[] s_castleSets = { 1, 28 };
    private const byte MurahdahlasSheet = 0x3f;

    /// <summary>The game's own numbers of the enemies, as a ROM stores them (Roms.RomEnemies.GameNumbers).</summary>
    public static Gen.EnemyTables GameNumbers()
    {
        var types = Game.Sprites.OrderBy(s => s.Id).ToList();
        return new(types.Select(s => s.OriginalHealth).ToArray(), types.Select(s => s.OriginalContactDamage | (int)s.OriginalContactTraits).ToArray(),
            Enumerable.Range(0, 30).Select(i => Game.Rules.Enemies.OriginalDamage(i / 3, (MailColor)(i % 3))).ToArray());
    }

    /// <summary>The game's own lists of sprites and pots, as a ROM stores them (Roms.RomEnemies.GameList): taken before any seed
    /// changes them.</summary>
    public static Func<Roms.RomEnemies.List, int, byte[]> GameLists()
    {
        var areas = Enumerable.Range(0, Roms.SpriteLists.Areas.Length).Select(i => AreaList(i < 0x40 ? 0 : i < 0xd0 ? 1 : 2, i < 0x40 ? i : i < 0xd0 ? i - 0x40 : i - 0xd0)).ToArray();
        return (kind, i) => kind switch
        {
            Roms.RomEnemies.List.Area => areas[i],
            Roms.RomEnemies.List.Room => RoomList(Game.World.Rooms[(RoomId)i].Original).Append((byte)0xff).ToArray(),
            _ => PotList(Game.World.Rooms[(RoomId)i].Original).Concat(new byte[] { 0xff, 0xff }).ToArray(),
        };
    }

    /// <summary>What the enemies of alttpr.com's seeds are drawn from (Gen.Alttpr.GameRom): the game's own, before any
    /// seed changes it.</summary>
    public static Alttpr.GameRom SiteGame()
    {
        const int HeaderSize = 14, LongestRoom = 0x400, Rain = 0x40, AreaSets = 0xc0, FirstScenery = 64, GameRooms = 296;
        var assets = Game.Data.Assets;
        var noHeader = Enumerable.Repeat((byte)0xff, HeaderSize).ToArray();
        byte[] headers = assets.GetOriginal("kDungeonRoomHeaders"), headersAt = assets.GetOriginal("kDungeonRoomHeadersOffs"),
            rooms = assets.GetOriginal("kDungeonRoom"), roomsAt = assets.GetOriginal("kDungeonRoomOffs");
        byte[] Part(byte[] all, byte[] places, int i, int most) =>
            BitConverter.ToUInt16(places, i * 2) is var at ? all[at..Math.Min(at + most, all.Length)] : null;
        var sets = Enumerable.Range(0, Game.Graphics.SpriteSets.Count).SelectMany(i => Game.Graphics.SpriteSets.Original(i)).Select(s => (byte)(s ?? 0)).ToArray();
        return Roms.RomEnemies.SiteGame(sets, assets.GetOriginal("kOverworldSpriteGfx").Skip(Rain).Take(AreaSets).Concat(assets.GetOriginal("kSpExit_SprGfx").Skip(1).Take(2)).ToArray(),
            assets.GetOriginal("kDungeonRoomChests"),
            room => room < GameRooms ? Part(headers, headersAt, room, HeaderSize) : noHeader,   // (the ROM's have bits that nothing reads: the game's data has not kept them)
            room => Part(rooms, roomsAt, room, LongestRoom),
            sheet => Game.Graphics.BackgroundSheets[(BackgroundSheetId)(sheet - FirstScenery)].OriginalRaw);   // (the ROM's table begins that many before)
    }

    private static byte[] AreaList(int set, int area) =>
        Game.Story.World.Sprites(set, (AreaId)area).SelectMany(s => new[] { (byte)s.Y, (byte)s.X, (byte)s.Type }).Append((byte)0xff).ToArray();
    private static byte[] RoomList(RoomDefinition room) =>
        room.Sprites.SelectMany(s => new[] { s.B0, s.B1, s.Type }).Prepend((byte)(room.SortsSpritesByFloor ? 1 : 0)).ToArray();
    private static byte[] PotList(RoomDefinition room) =>
        room.Secrets.SelectMany(s => new[] { (byte)s.Position, (byte)(s.Position >> 8), s.Data }).ToArray();

    // What both ROMs change in every seed: one more guard on the way to the castle under the rain, one heart fewer by the
    // pedestal's woods.
    private static void ApplyRomsOwn()
    {
        var rain = Roms.RomEnemies.Guards(AreaList(0, CastleArea));
        Change(0, CastleArea, Sprites(rain, 0), -1);
        for (int set = 1; set <= 2; set++)
            Change(set, PedestalArea, Game.Story.World.Sprites(set, (AreaId)PedestalArea).Where(s => s is not { X: 0x0a, Y: 0x18, Type: SpriteId.Heart }).ToList(), -1);
    }

    private static List<AreaSprite> Sprites(byte[] list, int from)
    {
        var sprites = new List<AreaSprite>();
        for (int i = from; i + 2 < list.Length; i += 3)
            sprites.Add(new AreaSprite(list[i + 1], list[i], (SpriteId)list[i + 2]));
        return sprites;
    }

    /// <summary>What the enemies' randomizer wrote in the seed's ROM, over the game's (what it left alone is not touched).</summary>
    private static void ApplyRom(EnemyWorld w)
    {
        if (w.Sets is { Length: 576 } sets)
            for (int set = 0; set < 144; set++)
            {
                var own = Game.Graphics.SpriteSets.Original(set).Select(s => (byte)(s ?? 0)).ToArray();
                var new4 = sets[(set * 4)..(set * 4 + 4)];
                if (s_castleSets.Contains(set) && new4[3] == MurahdahlasSheet)
                    new4[3] = own[3];
                if (!new4.SequenceEqual(own))
                    Game.Graphics.SpriteSets.Set(set, Sheet(new4[0]), Sheet(new4[1]), Sheet(new4[2]), Sheet(new4[3]));
            }
        foreach (var (room, list) in w.Rooms)
            ApplyRoom(room, list, w);
        ApplyAreas(w.Areas);
        ApplyBehavior(w);
    }

    private static void ApplyAreas(Dictionary<int, byte[]> areas)
    {
        foreach (var (id, list) in areas)
        {
            int area = id >= 0x100 ? id - 0x100 : id >= 0x90 ? id - 0x90 : id;
            // (Murahdahla is the first of the castle's list: the mod's own stands there)
            int from = area == CastleArea && list.Length > 3 && list[1] == 0x12 && list[2] == 0x19 && list[3] == 0x16 ? 4 : 1;
            var sprites = Sprites(list, from);
            foreach (int set in id >= 0x100 ? new[] { 0 } : SetsOf(id))
            {
                var before = Game.Story.World.Sprites(set, (AreaId)area);
                if (before.Count == 0)
                    continue;   // (a corner of a large area: never read)
                int graphics = list[0] == 0xff || area >= 0x80 ? -1 : list[0];
                if (before.SequenceEqual(sprites) && (graphics < 0 || graphics == Game.Story.World.SpriteGraphics(set, (AreaId)area).Graphics))
                    continue;
                var there = before.Select(s => s.Type).ToHashSet();
                Change(set, area, sprites, graphics);
                OwnColors(sprites.Where(s => !there.Contains(s.Type)).Select(s => (int)s.Type),
                    (t, p, c) => Game.Graphics.SpritePalettes.SetAreaColors(Game.World.Areas[(AreaId)area], (SpriteId)t, p, c));
            }
        }
    }

    private static void ApplyBehavior(EnemyWorld w)
    {
        var rules = Game.Rules.Enemies;
        rules.KodongosGiveUp = true;
        rules.CopyingEyegores = w.Mimics;
        if (w.Mimics)
            Game.Sprites[SpriteId.DialogueTester].HurtLike = SpriteId.GreenEyegore;
        if (w.Thieves)
            Game.Sprites[SpriteId.Thief].HurtLike = SpriteId.GreenEyegore;
        if (w.FlyingTiles is { } tiles)
            rules.FlyingTiles = Enumerable.Range(0, tiles.Length / 2).Select(i => ((int)tiles[i], (int)tiles[tiles.Length / 2 + i])).ToList();
        var items = Game.Items.Functions;
        items.BushSecrets = w.BushSecrets?.Select(s => (RoomSecretKind)s).ToArray();
        items.SecretGives = w.Bushes is not { } bushes ? null : kind => kind switch
        {
            RoomSecretKind.Random => s_random,
            RoomSecretKind.GreenSoldier or RoomSecretKind.Stal or RoomSecretKind.BlueSoldier => new[] { InBushes(bushes) },
            _ => null,
        };
    }

    private static readonly SpriteId?[] s_random = { null, SpriteId.Heart, SpriteId.Fairy, SpriteId.Heart };

    // the enemy in the bushes of the last area Link was in (a pot may hide it too)
    private static SpriteId? InBushes(byte[] bushes)
    {
        int area = (byte)Game.Memory.overworld_area_index;
        if (area < 0x40 && Game.Story.Progress >= StoryProgress.AgahnimBeaten)
            area += 0x90;
        return area < bushes.Length && bushes[area] != 0 ? (SpriteId)bushes[area] : null;
    }

    private static SpriteSheetId? Sheet(byte number) => number == 0 ? null : (SpriteSheetId)number;

    private static void ApplyRoom(int number, byte[] list, EnemyWorld w)
    {
        var room = Game.World.Rooms[(RoomId)number];
        var own = room.Original;
        bool set = list[0] != own.Header[3], sprites = list.Length > 1 && !list.AsSpan(1).SequenceEqual(RoomList(own)),
            pots = w.Pots.TryGetValue(number, out var secrets) && !secrets.AsSpan().SequenceEqual(PotList(own)), open = number == MimicCave && w.Mimics;
        if (!set && !sprites && !pots && !open)
            return;
        s_before[number] = room.Definition;
        var def = room.Definition;
        def.Header[3] = list[0];
        if (sprites)
        {
            def.SortsSpritesByFloor = list[1] != 0;
            def.Sprites.Clear();
            for (int i = 2; i + 2 < list.Length; i += 3)
                def.Sprites.Add(RoomSprite.FromStored(list[i], list[i + 1], list[i + 2]));
        }
        if (pots)
        {
            def.Secrets.Clear();
            for (int i = 0; i + 2 < secrets.Length; i += 3)
                def.Secrets.Add(RoomSecret.FromStored((ushort)(secrets[i] | secrets[i + 1] << 8), secrets[i + 2]));
        }
        if (open)
            foreach (var (from, to) in s_mimicWay)
                if (def.Objects[0].IndexOf(from) is >= 0 and var at)
                    def.Objects[0][at] = to;
        room.Set(def);
        if (sprites && !Gen.EnemyData.BossRooms.Contains(number))
        {
            var there = own.Sprites.Select(Type).ToHashSet();
            OwnColors(def.Sprites.Select(Type).Where(t => !there.Contains(t)), (t, p, c) => Game.Graphics.SpritePalettes.SetRoomColors(room, (SpriteId)t, p, c));
        }
    }

    // the barrier of the mimics' cave taken away: Link's copies are elsewhere
    private static readonly (RoomObject From, RoomObject To)[] s_mimicWay =
    {
        (RoomObject.FromStored(0x57, 0x9e, 0x69), RoomObject.FromStored(0x54, 0x9c, 0x69)),
        (RoomObject.FromStored(0x58, 0xb4, 0x89), RoomObject.FromStored(0x58, 0xb0, 0x89)),
        (RoomObject.FromStored(0x58, 0xcc, 0x89), RoomObject.FromStored(0x58, 0xd0, 0x89)),
    };
}
