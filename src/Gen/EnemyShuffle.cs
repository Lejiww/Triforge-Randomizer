namespace Randomizer.Gen;

/// <summary>A sprite's needs for enemy shuffle (<see cref="EnemyData.Requirements"/>).</summary>
internal sealed record EnemyReq(string Name, int Id, int Flags, int[] Groups, int[] S0, int[] S1, int[] S2, int[] S3,
                                int[] Excluded, int[] DontRandomizeRooms, int[] Spawnable)
{
    public bool Boss => (Flags & 1) != 0;
    public bool Overlord => (Flags & 2) != 0;
    public bool DoNotRandomize => (Flags & 4) != 0;
    public bool Killable => (Flags & 8) != 0;
    public bool Npc => (Flags & 16) != 0;
    public bool NeverDungeon => (Flags & 32) != 0;
    public bool NeverOverworld => (Flags & 64) != 0;
    public bool CannotHaveKey => (Flags & 128) != 0;
    public bool IsObject => (Flags & 256) != 0;
    public bool Absorbable => (Flags & 512) != 0;
    public bool Water => (Flags & 1024) != 0;
    public bool Enemy => (Flags & 2048) != 0;
    public int[] Sub(int i) => i switch { 0 => S0, 1 => S1, 2 => S2, _ => S3 };
}

/// <summary>
/// The game's data enemy shuffle starts from (the game's own rooms: the generator has no game data of its own): each
/// room's sprite graphics group (header byte 3) and sprites (game type, overlords 0x100 on), the sprite graphics table
/// (144 groups of 4 subgroups). Given by the mod, from the game itself.
/// </summary>
internal sealed class EnemyGame
{
    public int[] RoomGroup = new int[0x128];
    public int[][] RoomSprites = new int[0x128][];
    public int[,] Groups = new int[144, 4];
    /// <summary>The overworld's areas as Archipelago numbers them (<see cref="EnemyData.Areas"/>: 0-0x8F the sprite
    /// set of the day before Agahnim, 0x90 on the light world's after him): their sprite graphics set and sprites.</summary>
    public int[] AreaGroup = new int[0x100];
    public int[][] AreaSprites = new int[0x100][];
}

/// <summary>What enemy shuffle changed: the sprite graphics groups, each room's group and sprites (place in its list,
/// new type, overlords 0x100 on).</summary>
internal sealed class EnemyResult
{
    public readonly Dictionary<int, int[]> Groups = new();
    public readonly Dictionary<int, (int Group, Dictionary<int, int> Sprites)> Rooms = new();
    /// <summary>The overworld's areas changed (Archipelago's numbers): their set, their sprites changed.</summary>
    public readonly Dictionary<int, (int Group, Dictionary<int, int> Sprites)> Areas = new();
}

/// <summary>
/// Enemy shuffle (Archipelago's EnemyShuffle.py, MIT, after the Enemizer): the sprite graphics groups
/// drawn again (those the rooms and the bosses need kept), then each room gets a group its sprites can live with
/// (a shutter room an enemy that can be killed, a key an enemy that can hold it, a water room water enemies) and its
/// enemies drawn among those the group shows (a Stal now and then).
/// </summary>
internal static class EnemyShuffle
{
    private static readonly int[] kDungeonTraps = { 0x7D, 0x7E, 0x7F, 0x80, 0x8A };
    internal const int Stal = 0xD3;
    private const int Wallmaster = 0x90, WaterTektite = 0x81, FloppingFish = 0xD2;
    private static readonly int[] Sub0 = { 22, 31, 47, 14 }, Sub1 = { 44, 30, 32 },
        Sub2 = { 12, 18, 23, 24, 28, 46, 34, 35, 39, 40, 38, 41, 36, 37, 42 }, Sub3 = { 17, 16, 27, 20, 82, 83 };
    private static readonly int[] GuardSub1Groups = { 1, 2, 3, 4 };
    // each boss's sprite graphics group (dungeon group) and sprite, whose subgroups the group keeps
    private static readonly Dictionary<string, (int Group, int Sprite)> kBossGroups = new()
    {
        ["Armos Knights"] = (9, 83), ["Lanmolas"] = (11, 84), ["Moldorm"] = (12, 9), ["Arrghus"] = (20, 140),
        ["Helmasaur King"] = (21, 146), ["Kholdstare"] = (22, 162), ["Vitreous"] = (22, 189), ["Trinexx"] = (23, 203),
        ["Mothula"] = (26, 136), ["Blind"] = (32, 206),
    };

    /// <summary>The game's data, set before a seed with enemy shuffle is made.</summary>
    public static EnemyGame Game;

    internal sealed class Group
    {
        public int Id;
        public int Dungeon => Id - 0x40;
        public int[] S = new int[4];
        public bool[] Keep = new bool[4];
    }

    internal sealed class Room
    {
        public int Id, Gfx;
        public int[] Places;   // the places in the room's sprite list that enemy shuffle looks at
        public int[] Sprites;  // the room's whole list (types, overlords 0x100 on)
        public bool[] Key;
        public int? ReqGroup;
        public List<int>[] ReqSub = { new(), new(), new(), new() };
        public bool Shutter, WaterRoom;
        public IEnumerable<int> Ids => Places.Select(p => Sprites[p]);
    }

    public static EnemyResult Make(World world, bool standard, Rng rng)
    {
        var game = Game ?? throw new InvalidOperationException("enemy shuffle needs the game's rooms");
        var groups = new Group[144];
        for (int g = 0; g < 144; g++)
        {
            groups[g] = new Group { Id = g };
            for (int s = 0; s < 4; s++)
                groups[g].S[s] = game.Groups[g, s];
        }
        var before = groups.Select(g => (int[])g.S.Clone()).ToArray();
        var reqs = EnemyData.Requirements;
        var byId = new Dictionary<int, EnemyReq>();
        foreach (var r in reqs)
            byId.TryAdd(r.Id, r);

        SetupRequiredGroups(groups, rng);
        foreach (var boss in SelectedBosses(world))
            if (kBossGroups.TryGetValue(boss, out var bg) && byId.TryGetValue(bg.Sprite, out var req))
            {
                var g = groups[bg.Group + 0x40];
                for (int s = 0; s < 4; s++)
                    if (req.Sub(s).Length > 0) { g.S[s] = req.Sub(s)[0]; g.Keep[s] = true; }
            }
        foreach (var g in groups)
        {
            if (!(g.Dungeon > 0 && g.Dungeon < 60)) continue;
            if (!g.Keep[1] && GuardSub1Groups.Contains(g.Dungeon)) { g.Keep[1] = true; g.S[1] = rng.Pick(new[] { 73, 13 }); }
            if (!g.Keep[0]) g.S[0] = rng.Pick(Sub0);
            if (!g.Keep[1]) g.S[1] = rng.Pick(Sub1);
            if (!g.Keep[2]) g.S[2] = rng.Pick(Sub2);
            if (!g.Keep[3]) g.S[3] = rng.Pick(Sub3);
        }

        var result = new EnemyResult();
        var dungeonReqs = reqs.Where(r => !r.Npc && r.Enemy && !r.Boss && !r.Overlord && !r.IsObject && !r.Absorbable && !r.NeverDungeon).ToArray();
        var keyed = EnemyData.Keyed.ToHashSet();
        for (int id = 0; id < 0x128; id++)
        {
            var room = MakeRoom(game, id, keyed);
            bool skip = EnemyData.DontRandomizeRooms.Contains(id) || standard && EnemyData.NoSpecialStandardRooms.Contains(id);
            var selected = groups[room.Gfx + 0x40];
            if (!skip)
            {
                var possible = PossibleGroups(room, groups, reqs, dungeonReqs);
                if (possible.Count > 0)
                    selected = rng.Pick(possible);
            }
            var sprites = skip ? new Dictionary<int, int>() : RandomizeSprites(room, selected, reqs, dungeonReqs, rng);
            if (selected.Dungeon != room.Gfx || sprites.Count > 0)
                result.Rooms[id] = (selected.Dungeon, sprites);
        }
        Overworld(game, groups, reqs, result, rng);
        for (int g = 0; g < 144; g++)
            if (!groups[g].S.SequenceEqual(before[g]))
                result.Groups[g] = groups[g].S;
        return result;
    }

    // The overworld (Archipelago's _setup_required_overworld_groups, _randomize_overworld_groups,
    // _randomize_overworld_areas; not the bushes' enemies, an addition of the Enemizer's): the areas' groups kept as
    // they need them, the others drawn again, then each area a group showing some enemy and its enemies drawn
    // among those (a flopping fish once at most; no dungeon trap).
    private static void Overworld(EnemyGame game, Group[] groups, EnemyReq[] reqs, EnemyResult result, Rng rng)
    {
        foreach (var f in EnemyData.ForcedAreaGroups)
        {
            if (f.Group < 0) continue;
            var g = groups[f.Group];
            int[] s = { f.S0, f.S1, f.S2, f.S3 };
            if (s.All(v => v < 0)) { Array.Fill(g.Keep, true); continue; }
            for (int i = 0; i < 4; i++)
                if (s[i] >= 0) { g.S[i] = s[i]; g.Keep[i] = true; }
        }
        foreach (var g in groups)
        {
            if (!(g.Id > 0 && g.Id < 0x40)) continue;
            if (!g.Keep[0]) g.S[0] = rng.Pick(Sub0);
            if (!g.Keep[1]) g.S[1] = rng.Pick(Sub1);
            if (!g.Keep[2]) g.S[2] = rng.Pick(Sub2);
            if (!g.Keep[3]) g.S[3] = rng.Pick(Sub3);
        }
        // (not in Archipelago: the dungeons' traps, that nothing kills, stay in the dungeons: the big and small spike
        // traps, the turning fire bars, the fire snake)
        var owReqs = reqs.Where(r => !r.Npc && r.Enemy && !r.Boss && !r.Overlord && !r.IsObject && !r.Absorbable && !r.NeverOverworld
                                     && !kDungeonTraps.Contains(r.Id)).ToArray();
        var stayIds = reqs.Where(r => r.DoNotRandomize).Select(r => r.Id).ToHashSet();
        var randomizable = reqs.Where(r => !r.DoNotRandomize).Select(r => r.Id).ToHashSet();
        List<EnemyReq> ForGroup(Group g) => owReqs.Where(r => (r.Groups.Length == 0 || r.Groups.Contains(g.Id))
            && Enumerable.Range(0, 4).All(i => r.Sub(i).Length == 0 || r.Sub(i).Contains(g.S[i]))).ToList();
        var usable = groups.Where(g => g.Id > 0 && g.Id < 0x40 && ForGroup(g).Count > 0).ToList();
        foreach (int area in EnemyData.Areas.OrderBy(a => a))
        {
            var sprites = game.AreaSprites[area] ?? Array.Empty<int>();
            bool skip = EnemyData.DontRandomizeAreas.Contains(area);
            var selected = groups[game.AreaGroup[area]];
            if (!skip)
            {
                var stay = reqs.Where(r => r.DoNotRandomize && sprites.Contains(r.Id)).ToList();
                var possible = stay.Count == 0 ? usable : usable.Where(g => MatchesAll(stay, g)).ToList();
                if (possible.Count > 0)
                    selected = rng.Pick(possible);
            }
            var forced = EnemyData.ForcedAreaGroups.FirstOrDefault(f => f.Areas.Contains(area) && f.Group >= 0);
            if (forced.Areas != null)
                selected = groups[forced.Group];
            var changed = new Dictionary<int, int>();
            if (!skip)
            {
                var ids = ForGroup(selected).Select(r => r.Id).ToList();
                var places = Enumerable.Range(0, sprites.Length).Where(i => randomizable.Contains(sprites[i])).ToList();
                if (ids.Count > 0)
                {
                    foreach (int p in places)
                        changed[p] = rng.Pick(ids);
                    var fish = places.Where(p => changed[p] == FloppingFish).ToList();
                    var others = ids.Where(i => i != FloppingFish).ToList();
                    if (fish.Count > 1)
                        foreach (int p in fish.Skip(1))
                            if (others.Count > 0)
                                changed[p] = rng.Pick(others);
                }
            }
            if (selected.Id != game.AreaGroup[area] || changed.Count > 0)
                result.Areas[area] = (selected.Id, changed);
        }
    }

    // the rooms' and the areas' groups kept as they need them (Archipelago's _setup_required_dungeon_groups)
    private static void SetupRequiredGroups(Group[] groups, Rng rng)
    {
        foreach (var r in EnemyData.RoomGroups)
        {
            if (r.Group < 0) continue;
            var g = groups[r.Group + 0x40];
            int[] s = { r.S0, r.S1, r.S2, r.S3 };
            for (int i = 0; i < 4; i++)
                if (s[i] >= 0) { g.S[i] = s[i]; g.Keep[i] = true; }
        }
        var order = new List<int>();
        foreach (var r in EnemyData.RoomGroups)
            foreach (int room in r.Rooms)
                if (!order.Contains(room)) order.Add(room);
        foreach (int room in order)
        {
            var (group, subs) = Merged(room);
            if (group != null) continue;
            if (groups.Any(g => g.Dungeon > 0 && g.Dungeon < 60 && Enumerable.Range(0, 4).All(i =>
                    subs[i].Count == 0 || g.S[i] == subs[i][0] && g.Keep[i])))
                continue;
            var possible = groups.Where(g => g.Dungeon > 0 && g.Dungeon < 60 && g.Keep.Any(k => !k)
                                             && Enumerable.Range(0, 4).All(i => subs[i].Count == 0 || !g.Keep[i])).ToList();
            if (possible.Count == 0) continue;
            var chosen = rng.Pick(possible);
            for (int i = 0; i < 4; i++)
                if (subs[i].Count > 0) { chosen.S[i] = subs[i][0]; chosen.Keep[i] = true; }
        }
    }

    // a room's needs from every line of EnemyData.RoomGroups that names it (the last group, every subgroup)
    private static (int? Group, List<int>[] Subs) Merged(int room)
    {
        int? group = null;
        var subs = new[] { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
        foreach (var r in EnemyData.RoomGroups)
        {
            if (!r.Rooms.Contains(room)) continue;
            if (r.Group >= 0) group = r.Group;
            int[] s = { r.S0, r.S1, r.S2, r.S3 };
            for (int i = 0; i < 4; i++)
                if (s[i] >= 0) subs[i].Add(s[i]);
        }
        return (group, subs);
    }

    private static IEnumerable<string> SelectedBosses(World world)
    {
        foreach (var name in new[] { "Eastern Palace", "Desert Palace", "Tower of Hera", "Palace of Darkness", "Swamp Palace",
                                     "Skull Woods", "Thieves Town", "Ice Palace", "Misery Mire", "Turtle Rock" })
            if (world.Dungeons.TryGetValue(name, out var d) && d.Boss != null)
                yield return d.Boss.Name;
        if (world.Dungeons.TryGetValue("Ganons Tower", out var gt))
            foreach (var b in new[] { gt.Bottom, gt.Middle, gt.Top })
                if (b != null)
                    yield return b.Name;
    }

    internal static Room MakeRoom(EnemyGame game, int id, HashSet<(int, int)> keyed)
    {
        var all = game.RoomSprites[id] ?? Array.Empty<int>();
        var places = EnemyData.Editable.TryGetValue(id, out var p) ? p.Where(i => i < all.Length).ToArray()
                                                                     : Enumerable.Range(0, all.Length).ToArray();
        var (group, subs) = Merged(id);
        return new Room
        {
            Id = id, Gfx = game.RoomGroup[id], Places = places, Sprites = all, ReqGroup = group, ReqSub = subs,
            Key = Enumerable.Range(0, all.Length).Select(i => keyed.Contains((id, i))).ToArray(),
            Shutter = EnemyData.ShutterRooms.Contains(id), WaterRoom = EnemyData.WaterRooms.Contains(id),
        };
    }

    private static bool CanSpawn(EnemyReq r, Room room) =>
        !r.Excluded.Contains(room.Id) && (r.Spawnable.Length == 0 || r.Spawnable.Contains(room.Id))
        && (r.Id != Wallmaster || room.Id < 0x100);

    internal static bool Killable(EnemyReq r) => (r.Killable || r.Id == WaterTektite) && r.Id != Stal;

    private static bool Fits(EnemyReq r, Group g) =>
        (r.Groups.Length == 0 || r.Groups.Contains(g.Dungeon)) && Enumerable.Range(0, 4).All(i => r.Sub(i).Length == 0 || r.Sub(i).Contains(g.S[i]));

    internal static List<EnemyReq> ForGroup(Room room, Group g, EnemyReq[] dungeonReqs) =>
        dungeonReqs.Where(r => CanSpawn(r, room) && Fits(r, g)).ToList();

    private static List<EnemyReq> ForWater(Room room, List<EnemyReq> list) => list.Where(r => r.Water == room.WaterRoom).ToList();

    // the groups a room may take (Archipelago's get_possible_dungeon_sprite_groups)
    internal static List<Group> PossibleGroups(Room room, Group[] groups, EnemyReq[] reqs, EnemyReq[] dungeonReqs)
    {
        var ids = room.Ids.ToHashSet();
        var stay = reqs.Where(r => (r.DoNotRandomize || r.DontRandomizeRooms.Contains(room.Id)) && ids.Contains(r.Id) && CanSpawn(r, room)).ToList();
        var usable = groups.Where(g => g.Dungeon > 0 && g.Dungeon < 60 && ForGroup(room, g, dungeonReqs).Count > 0).ToList();
        bool needsKey = room.Places.Any(p => room.Key[p]);
        if (!needsKey && !room.Shutter && !room.WaterRoom && stay.Count == 0 && room.ReqGroup == null && room.ReqSub.All(s => s.Count == 0))
        {
            // unconstrained: any group showing some dungeon enemy (not the water ones' subgroup 3, nor 54 / 80)
            var water3 = dungeonReqs.Where(r => r.Water).SelectMany(r => r.S3).ToHashSet();
            var gIds = dungeonReqs.SelectMany(r => r.Groups).ToHashSet();
            var inc = Enumerable.Range(0, 4).Select(i => dungeonReqs.SelectMany(r => r.Sub(i)).ToHashSet()).ToArray();
            inc[3].RemoveWhere(s => water3.Contains(s) || s == 54 || s == 80);
            return usable.Where(g => gIds.Contains(g.Id) || Enumerable.Range(0, 4).Any(i => inc[i].Contains(g.S[i]))).ToList();
        }
        return usable.Where(g =>
        {
            if (stay.Count > 0 && !MatchesAll(stay, g)) return false;
            if (room.ReqGroup != null && room.ReqGroup != g.Dungeon) return false;
            for (int i = 0; i < 4; i++)
                if (room.ReqSub[i].Count > 0 && !room.ReqSub[i].Contains(g.S[i])) return false;
            var possible = ForWater(room, ForGroup(room, g, dungeonReqs));
            return (!room.Shutter || possible.Any(Killable))
                   && (!needsKey || possible.Any(r => Killable(r) && !r.CannotHaveKey))
                   && (!room.WaterRoom || possible.Any(r => r.Water));
        }).ToList();
    }

    // a group showing what the sprites that stay need (Archipelago's _build_requirement_group_matcher: each field
    // among the values any of them allows)
    private static bool MatchesAll(List<EnemyReq> stay, Group g)
    {
        var gIds = stay.SelectMany(r => r.Groups).ToHashSet();
        if (gIds.Count > 0 && !gIds.Contains(g.Id)) return false;
        for (int i = 0; i < 4; i++)
        {
            var allowed = stay.SelectMany(r => r.Sub(i)).ToHashSet();
            if (allowed.Count > 0 && !allowed.Contains(g.S[i])) return false;
        }
        return true;
    }

    // the room's new sprites (Archipelago's _randomize_room_sprites): place -> type
    private static Dictionary<int, int> RandomizeSprites(Room room, Group group, EnemyReq[] reqs, EnemyReq[] dungeonReqs, Rng rng)
    {
        var changed = new Dictionary<int, int>();
        var possible = ForGroup(room, group, dungeonReqs);
        if (possible.Count == 0)
            return changed;
        var randomizable = reqs.Where(r => !r.DoNotRandomize && !r.DontRandomizeRooms.Contains(room.Id)).Select(r => r.Id).ToHashSet();
        var places = room.Places.Where(p => randomizable.Contains(room.Sprites[p])).ToList();
        if (room.WaterRoom)
        {
            var water = possible.Where(r => r.Water).Select(r => r.Id).ToList();
            if (water.Count > 0)
            {
                if (room.Shutter)
                {
                    var killable = possible.Where(r => r.Water && Killable(r)).Select(r => r.Id).ToList();
                    if (killable.Count > 0) water = killable;
                }
                foreach (int p in places)
                    changed[p] = rng.Pick(water);
            }
            return changed;
        }
        var dry = ForWater(room, possible);
        var ids = dry.Select(r => r.Id).ToList();
        if (ids.Count == 0)
            return changed;
        var killableIds = dry.Where(Killable).Select(r => r.Id).ToList();
        var keyIds = dry.Where(r => Killable(r) && !r.CannotHaveKey).Select(r => r.Id).ToList();
        int stals = 0;
        foreach (int p in places)
        {
            int id;
            if (room.Key[p] && keyIds.Count > 0) id = rng.Pick(keyIds);
            else if (room.Shutter && killableIds.Count > 0) id = rng.Pick(killableIds);
            else if (!room.Shutter && rng.Below(100) < 5) id = Stal;
            else id = rng.Pick(ids);
            changed[p] = id;
            if (id == Stal && ++stals > 2)
                ids.RemoveAll(x => x == Stal);
        }
        return changed;
    }
}
