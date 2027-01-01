using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The smaller rules of the randomizers' ROMs, as their games play them (the base code both share, z3randomizer, MIT):
/// the light in the dark rooms, the castle's mantle, the escape's help, the digging and chest games, the smiths, the
/// fairies' ponds, the medallions' platforms, the fights drawn beforehand, the ground's finds.
/// </summary>
internal sealed class RomRules
{
    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken;
    private bool _wasIndoors;   // (the last frame)
    private int _wasArea = -1, _wasRoom = -1;
    private bool _loading;
    private bool _uncleHelps;   // the uncle's item just given: his help lasts until the rain ends

    public RomRules(Func<SeedRecord> seed, Func<string, bool> taken)
    {
        (_seed, _taken) = (seed, taken);
        Game.Events.World.RoomDrawn.Subscribe(e => Drawn(e.Room));
        Game.Events.World.GroundDug.Subscribe(Dug);
        Game.Events.Frame.Ended.Subscribe(_ => MantleAside());
        Game.Events.Frame.Starting.Subscribe(_ => FrameStarting());
        Game.Events.Sprites.Died.Subscribe(e => WallmasterBeaten(e.Sprite));
        Game.Events.Sprites.Spawned.Subscribe(e => BeetleReady(e.Sprite));
        Game.Events.Story.Happened.Subscribe(e => StoryKept(e.Event));
    }

    // The rules when the seed is one of the randomizers', else null.
    private GameRules Rom => _seed()?.Rules is { AsTheirRoms: true } rules ? rules : null;

    /// <summary>The seed's rules put on, or the game's own back (Game.Items.Functions.Reset first).</summary>
    public void Apply()
    {
        var (world, rules) = (Game.Rules.World, Rom);
        // the way behind the throne is open to Link in every seed: the logic counts on it
        world.MantleMoves = _seed() == null ? null
            : _ => Game.Story.Progress >= StoryProgress.ZeldaRescued || Game.Memory.follower_indicator == ZeldaFollows;
        // the castle's doors stay open once Agahnim is beaten: the logic counts on them too (Inverted: its own)
        if (_seed() is { Rules: { Start: not StoryStart.Inverted } own })
            world.AgahnimDoorLocked = () => own.TowerShutInRain && Game.Story.Progress < StoryProgress.ZeldaRescued && Inverted.AtTowerDoor;
        world.Corrected = _seed() == null ? GameFaults.None : Corrected(rules, _seed().Origin == SeedOrigin.Archipelago);
        const int bossBeaten = 0x800;
        // the pyramid's hole may be there from the start: the bird does not go by it (Archipelago's comes back each time)
        world.BirdAfterAgahnim = _seed() is not { } played ? null
            : _ => played.Origin == SeedOrigin.Archipelago || (Game.World.Rooms[RoomId.GanonsTower7FAgahnim].Flags & bossBeaten) == 0;
        world.LampLights = rules == null ? null : _ => Game.Items[ItemId.Lamp].Has || Lit(rules);
        world.MenuAfterBoss = rules?.MenuAfterBoss == true;
        world.DigsForPrize = rules?.DigsForPrize;
        world.ChestGameLastWins = rules != null;
        world.SmithsGive = rules?.SmithsGiveAtOnce == true ? () => !_taken("Blacksmith") : null;
        world.PondsTakeOnlyBottles = rules != null;
        world.UncleHasSword = rules?.UncleHasSword != false;
        world.UncleHasShield = rules?.UncleHasShield != false;
        world.SpikeFloorDamage = rules == null ? null : game => Game.World.Room == SpikeCave ? rules.SpikeCaveDamage : game;
        world.FightDraws = rules?.FightDraws is { Length: 0x400 } ? Drawn : null;
        if (_drawsOf != _seed()?.Hash)
        {
            _drawsOf = _seed()?.Hash;
            for (int who = 0; who < _draws.Length; who++)
                _draws[who] = who * 0x40;
        }
        Ponds(rules != null);
        Music(rules);
        Weapons(rules);
        _wasRoom = _wasArea = -1;
        if (rules == null)
            return;
        _uncleHelps = Game.Story.Progress == StoryProgress.UncleGaveSword;
        PowersOf(rules);
        Powers(rules);
        Game.Items.Functions.RupeeCapacity = 9999;
    }

    // The game writes the step of its story as the uncle gives his item (the first night begins) and as Zelda reaches the
    // sanctuary (it ends): a story further on already stays where it is, as in their ROMs. Else the rain and its guards would
    // come back.
    private StoryProgress _storyBefore;   // (as the frame started)

    private void StoryKept(StoryEvent happened)
    {
        if (_seed() != null && happened is StoryEvent.UncleGaveSword or StoryEvent.ZeldaAtSanctuary && Game.Story.Progress < _storyBefore)
            Game.Story.Progress = _storyBefore;
    }

    // The faults of the game their base ROMs put right: the first ones for every seed, the logic counts on them.
    private static GameFaults Corrected(GameRules rules, bool archipelago)
    {
        var all = GameFaults.BigBombNeedsSmiths | GameFaults.MasterSwordEndsEscape;
        if (rules == null)
            return all;
        all |= GameFaults.UncleLeavesZeldasCall | GameFaults.KikiKeepsBomb | GameFaults.WallmasterMovesCamera | GameFaults.GlovesLoseColor
            | GameFaults.MapsTakeBunnyColors | GameFaults.CeremonyFollowsSword | GameFaults.ThreeHeartsAtLeast | GameFaults.BunnyCannotRead
            | GameFaults.AgahnimLeavesFollower | GameFaults.FollowerHidesOthers | GameFaults.DarkBatsInTowers | GameFaults.SlowPondFairies
            | GameFaults.MasterSwordTelepathy | GameFaults.FollowersTalkIndoors;
        if (rules.WeaponRows == null)
            all |= GameFaults.MothulaFearsGoldenSword;   // (what each weapon does to her is said there)
        if (!archipelago)
            all |= GameFaults.RaceSharesItsFlag | GameFaults.TrapsHoldRooms | GameFaults.FirebarsReachBothFloors | GameFaults.OneHeartBeeps;
        if (!rules.Glitches.LedgeJump)
            all |= GameFaults.LedgeJumpKept;
        if (!rules.Glitches.CellMirror)
            all |= GameFaults.CellMirrorsToSanctuary;
        if (!rules.Glitches.Accidents)
            all |= GameFaults.DrownedElsewhere | GameFaults.DoorsBreakIn | GameFaults.PitAfterDeath;
        return all;
    }

    /// <summary>Link's magic does not run out (his uncle's help, until the rain ends).</summary>
    public bool EndlessMagic => Rom is { } rules && (rules.EscapeEndless & 4) != 0 && _uncleHelps && Game.Story.Progress == StoryProgress.UncleGaveSword;

    // ---- the music ------------------------------------------------------------------------------------------------
    // The dungeons' music tells their prize: the entrances' own put back when another seed is played.
    private readonly Dictionary<int, MusicTrack> _music = new();

    private void Music(GameRules rules)
    {
        foreach (var (entrance, own) in _music)
            Game.World.Entrances[(EntranceId)entrance].Music = own;
        _music.Clear();
        foreach (var (entrance, music) in rules?.Music ?? new())
        {
            var at = Game.World.Entrances[(EntranceId)entrance];
            if ((int)at.Music == music)
                continue;
            _music[entrance] = at.Music;
            at.Music = (MusicTrack)music;
        }
    }

    // ---- the weapons and the enemies (Archipelago's beta) --------------------------------------------------------
    private bool _ownWounds;   // the enemies have the seed's

    // What each weapon does to each enemy, when the seed's ROM says it.
    private void Weapons(GameRules rules)
    {
        const int classes = 16, stalfosBombs = (int)SpriteId.StalfosKnight * classes + 8;
        if (_ownWounds)
            foreach (var enemy in Game.Sprites)
                enemy.WeaponRows = null;
        _ownWounds = rules?.WeaponRows is { Length: 0x800 };
        if (!_ownWounds)
            return;
        foreach (var enemy in Game.Sprites)
        {
            int from = (int)enemy.Id * classes;
            if (from + classes <= rules.WeaponRows.Length * 2)
                // (the bombs only hurt a Stalfos Knight already down: the game's way)
                enemy.WeaponRows = Enumerable.Range(from, classes).Select(i => i == stalfosBombs ? -1 : (rules.WeaponRows[i / 2] >> (i % 2 == 0 ? 4 : 0)) & 7).ToArray();
        }
        if (rules.WeaponDamages is { Length: 0x80 } damages)
            Game.Items.Functions.WeaponDamages = damages.Select(d => (int)d).ToArray();
    }

    // No more of them fall in the room where Link beat one, until he comes back.
    private void WallmasterBeaten(Sprite beaten)
    {
        if (Rom is not { WallmastersStayDead: true } || beaten?.GameType != SpriteId.Wallmaster)
            return;
        foreach (var trap in Game.World.Traps.Where(t => t.Kind == TrapKind.Wallmasters).ToList())
            trap.Remove();
    }

    // The two hardhat beetles have the seed's health (the game gives it to them by where they stand).
    private void BeetleReady(Sprite beetle)
    {
        const int red = 32, blue = 6;
        if (beetle?.GameType == SpriteId.HardhatBeetle && Rom != null && _seed().EnemyWorld?.Beetles is { Length: 2 } own && beetle.Health is red or blue)
            beetle.Health = own[beetle.Health == red ? 0 : 1];
    }

    private const int ZeldaFollows = 1;
    private const RoomId SpikeCave = (RoomId)0x117;

    // ---- the light -------------------------------------------------------------------------------------------------
    private static bool Lit(GameRules rules) =>
        Game.World.IsDarkWorld && rules.LitDarkWorld is { } dark ? dark
        : Game.Memory.cur_palace_index_x2 == 0 ? rules.LitSewers : rules.LitLightWorld;

    // ---- the castle ------------------------------------------------------------------------------------------------
    // Zelda is at the sanctuary: the mantle already stands aside.
    private void MantleAside()
    {
        const int pushed = 0x90, aside = 0x312;
        if (_seed() == null || Game.World.Module <= GameModule.LoadingFile || !Game.World.IsIndoors
            || Game.World.Room != RoomId.HyruleCastle2FThroneRoom || (Game.Story.Flags & StoryFlags.ZeldaAtSanctuary) == 0)
            return;
        foreach (var mantle in Game.Actors.Sprites.Where(s => s.GameType == SpriteId.MovableMantle && s.VarG != pushed && s.State == SpriteState.Active))
            (mantle.X, mantle.VarG) = (aside, pushed);
    }

    private void Drawn(Room room)
    {
        if (Rom is not { } rules)
            return;
        if (rules.CastleDoorsBlocked)
            Entrances.CastleFence(room);
        if (rules.Powers?.MedallionsWithoutSword == 1 && !OfArchipelago && s_platforms.TryGetValue(room.Id, out var at))
            Platform(room, at.X, at.Y);
    }

    // ---- the medallions without a sword ---------------------------------------------------------------------------
    // Where they work: before the two dungeons still shut and, inside, where there is ice to melt: near a Freezor, Kholdstare or
    // his shell in Archipelago's seeds, on a platform drawn in three rooms of the Ice Palace in alttpr.com's.
    private bool MedallionsWork() =>
        !Game.World.IsIndoors ? Game.World.Area is AreaId.MiseryMire or AreaId.TurtleRock && Game.World.Area is AreaId area
            && (Game.World.Areas[area].Flags & 0x20) == 0 && Game.Rules.World.LinkOnMedallionSign(area)
        : OfArchipelago ? Game.Actors.Sprites.Any(s => s.GameType is SpriteId.Freezor or SpriteId.Kholdstare or SpriteId.KholdstareShell)
        : OnPlatform();

    private bool OfArchipelago => _seed()?.Origin == SeedOrigin.Archipelago;

    // The platforms, in 8-pixel tiles.
    private static readonly Dictionary<RoomId, (int X, int Y)> s_platforms = new()
    {
        [(RoomId)0x0e] = (32 + 14, 32 + 18), [(RoomId)0x7e] = (14, 32 + 18), [(RoomId)0xde] = (32 + 14, 18),
    };

    private static void Platform(Room room, int x, int y)
    {
        const int border = 0x08d0, icon = 0x0cca;   // (Bombos' picture and its border, as z3randomizer draws them)
        for (int i = 0; i < 16; i++)
        {
            int dx = i % 4, dy = i / 4;
            bool inside = dx is 1 or 2 && dy is 1 or 2;
            room.SetDrawnTile(x + dx, y + dy, inside ? icon + (dy - 1) * 0x10 + dx - 1 : border);
        }
    }

    private static bool OnPlatform()
    {
        var link = Game.Link;
        return Game.World.Room is { } room && s_platforms.TryGetValue(room, out var at)
            && (link.X & 0x1ff) - (at.X * 8 - 8) is >= 0 and < 32 && (link.Y & 0x1ff) - (at.Y * 8 - 22) is >= 0 and < 32;
    }

    // ---- the ponds ------------------------------------------------------------------------------------------------
    // The two wishing ponds: two chests where the fairy's statues were, the waterfall's room made as deep as the pyramid's.
    private readonly Dictionary<RoomId, RoomDefinition> _ponds = new();

    private void Ponds(bool chests)
    {
        foreach (var (id, before) in _ponds)
            Game.World.Rooms[id].Set(before);
        _ponds.Clear();
        if (!chests)
            return;
        foreach (var (id, x) in new[] { (RoomId.WaterfallOfWishingAndStorytellerCave3, 0), (RoomId.PyramidFairy, 32) })
        {
            var room = Game.World.Rooms[id].Definition;
            _ponds[id] = Game.World.Rooms[id].Definition;
            var objects = room.Objects[0];
            objects.RemoveAll(o => (int?)o.StretchableId == 0x3d && o.X - x is 10 or 20 && o.Y == 46);
            if (x == 0)
                for (int i = 0; i < objects.Count; i++)
                    objects[i] = Deeper(objects[i]);
            objects.Add(RoomObject.Chest(x + 12, 49));
            objects.Add(RoomObject.Chest(x + 18, 49));
            for (int i = 0; i < 2; i++)
                room.Chests.Add(new RoomChest(ReceiptId.OneRupee));   // (what they hold is the seed's)
            Game.World.Rooms[id].Set(room);
        }
    }

    // The south wall two tiles further.
    private static RoomObject Deeper(RoomObject o) => (o.StretchableId, o.SingleId, o.Y) switch
    {
        ({ } side, _, 44) when (int)side is 0x61 or 0x62 => new(side, o.X, 44, o.SizeX, 1),
        ({ } wall, _, 52) when (int)wall == 0x02 => new(wall, o.X, 54, o.SizeX, o.SizeY),
        (_, { } corner, 52) => new(corner, o.X, 54),
        ({ } black, _, 56) when (int)black == 0xc0 => new(black, o.X, 58, o.SizeX, 0),
        _ => o,
    };

    /// <summary>The bottle the pond's fairy gives back, by the seed.</summary>
    public string PondBottle(ItemSource from) => Rom == null || from.Kind != ItemSourceKind.Sprite || from.Pot != null || from.Room is not { } room ? null
        : room.Id == RoomId.PyramidFairy ? _seed().Items.GetValueOrDefault("Pyramid Bottle", "BottleWithGreenPotion")
        : room.Id == RoomId.WaterfallOfWishingAndStorytellerCave3 ? _seed().Items.GetValueOrDefault("Waterfall Bottle", "BottleWithGreenPotion") : null;

    // ---- the ground ------------------------------------------------------------------------------------------------
    // The shovel finds something once in four, but in the flute's grove and where the digging game is.
    private void Dug(DigArgs dug)
    {
        if (Rom?.GroundFinds is not { Count: 64 } finds || Game.World.IsIndoors || Game.World.Area is AreaId.HauntedGrove or AreaId.DiggingGame
            || Random.Shared.Next(4) != 0)
            return;
        bool left = Game.Link.Facing == Facing.Left;
        int x = Game.Link.X + (left ? 0 : 0x13) & ~15, y = Game.Link.Y + 0x16 & ~15;
        Game.Sprites[(SpriteId)finds[Random.Shared.Next(64)]].Spawn(x, y, s =>
        {
            (s.VelocityX, s.VelocityY, s.VelocityZ) = (left ? -16 : 16, 0, 24);
            (s.StunTimer, s.Timer5) = (255, 0x30);
            Game.Memory.sound_effect_2 = 0x30;
        });
    }

    // ---- the escape -----------------------------------------------------------------------------------------------
    /// <summary>Link's uncle has just given his item: what fills, what does not run out until the rain ends.</summary>
    public void UncleGave()
    {
        if (Rom is not { } rules)
            return;
        _uncleHelps = true;
        var ram = Game.Memory;
        if ((rules.UncleRefills & 4) != 0)
            ram.link_magic_filler = 0x80;
        if ((rules.UncleRefills & 2) != 0)
            ram.link_bomb_filler = 50;
        if ((rules.UncleRefills & 1) == 0)
            return;
        ram.link_arrow_filler = 70;
        if (rules.RupeeBow)
            Game.Link.Rupees += rules.UncleRupees;
    }

    // A game file played again before Zelda is safe: no less than so much, by where he starts (magic, bombs, arrows).
    private static void Refills(GameRules rules)
    {
        if (Game.Story.Progress != StoryProgress.UncleGaveSword || rules.EscapeRefills is not { Count: 9 } all)
            return;
        int from = Game.Memory.which_starting_point switch { 3 => 0, 2 => 3, 4 => 6, _ => -1 };
        if (from < 0)
            return;
        var ram = Game.Memory;
        if (all[from] >= ram.link_magic_power) ram.link_magic_filler = (byte)all[from];
        if (all[from + 1] >= ram.link_item_bombs) ram.link_bomb_filler = (byte)all[from + 1];
        if (all[from + 2] >= ram.link_num_arrows) ram.link_arrow_filler = (byte)all[from + 2];
    }

    // ---- the fights -----------------------------------------------------------------------------------------------
    // Each fight reads its own part of the seed's numbers, from where the last one stopped.
    private readonly int[] _draws = new int[16];
    private string _drawsOf;

    private int? Drawn(FightDraw who)
    {
        if (Rom is not { FightDraws: { } numbers } rules)
            return null;
        int at = _draws[(int)who] = _draws[(int)who] + 1 & 0x3ff;
        return rules.AgahnimTeaches && who is FightDraw.CastleAgahnim or FightDraw.TowerAgahnim ? numbers[at] | 1
            : rules.AgahnimTeaches && who == FightDraw.GanonWarps ? numbers[at] & 0xfe : numbers[at];
    }

    // ---- frame by frame ------------------------------------------------------------------------------------------
    private void FrameStarting()
    {
        // a file played again, from the title or after Link fell
        bool loading = Game.World.Module == GameModule.LoadingFile, loaded = _loading && !loading;
        _loading = loading;
        _storyBefore = Game.Story.Progress;
        if (Rom is not { } rules || Game.World.Module <= GameModule.LoadingFile)
            return;
        if (loaded)
        {
            Refills(rules);
            _uncleHelps = Game.Story.Progress == StoryProgress.UncleGaveSword;
        }
        // GetMapMode: whoever asks how far the map's marks are is told the pendants' in the Light World, the crystals' in the other
        if (rules.FirstSave != null)
            Game.Story.MapMarker = Game.World.IsDarkWorld ? MapMarker.Crystals : MapMarker.Pendants;
        if (Game.World.IsPlaying)
        {
            bool raining = Game.Story.Progress == StoryProgress.UncleGaveSword && _uncleHelps;
            Game.Items.Functions.EndlessArrows = raining && (rules.EscapeEndless & 1) != 0;
            Game.Items.Functions.EndlessBombs = raining && (rules.EscapeEndless & 2) != 0;
            if (raining && (rules.EscapeEndless & 4) != 0)
                Game.Memory.link_magic_power = 0x80;
            if (rules.RupeeBow)
                Game.Items.Functions.RupeeQuiver = Game.Memory.link_num_arrows > 0;   // (an arrow had, whatever gave it, is the quiver)
            if (rules.Powers?.MedallionsWithoutSword == 1)
                Game.Rules.NoSword.MedallionsWork = MedallionsWork();
        }
        int room = Game.World.IsIndoors ? (int)(Game.World.Room ?? 0) : -1, area = Game.World.IsIndoors ? -1 : (int)(Game.World.Area ?? 0);
        if (area >= 0 && (_wasIndoors || area != _wasArea) && rules.SwampDrains)
            Drain(rules);
        if (room != _wasRoom)
            Powers(rules, room);
        (_wasIndoors, _wasArea, _wasRoom) = (room >= 0, area, room);
    }

    // The Swamp Palace's two rooms left full of water could shut Link out of their keys: dry again once he is outside.
    private static void Drain(GameRules rules)
    {
        const int outer = 0x37, inner = 0x35, water = 0x80, key = 0x400, seen = 4;
        var ram = Game.Memory;
        int outside = ram.Get_save_dung_info(outer), inside = ram.Get_save_dung_info(inner);
        if (rules.SwampDrainsOuter && !((outside & seen) != 0 && Game.Items[Equipment.Flippers].Has))
            ram.Set_save_dung_info(outer, (ushort)(outside & ~water));
        if ((inside & key) == 0)
            ram.Set_save_dung_info(inner, (ushort)(inside & ~water));
    }

    // ---- what the items do ---------------------------------------------------------------------------------------
    private static readonly int[] s_spikesByCape = { 95, 179, 213, 279 }, s_spikesByByrna = { 95, 172, 179, 213, 279 };

    // (some rooms of spikes count the cape's and Byrna's magic their own way; her cane always protects Link in the cape's rooms, as
    // in z3randomizer)
    private static void Powers(GameRules rules, int room = -1)
    {
        if (rules.Powers is not { } p)
            return;
        var does = Game.Items.Functions;
        does.CapeDepletion = Bytes(s_spikesByCape.Contains(room) ? p.CapeOnSpikes : p.Cape);
        does.ByrnaDepletion = Bytes(s_spikesByByrna.Contains(room) ? p.ByrnaOnSpikes : p.Byrna);
        does.ByrnaProtects = p.ByrnaProtects || s_spikesByCape.Contains(room);
        does.PotionHealth = room == (int)SpikeCave ? 0xa0 : p.PotionHealth;
        does.PotionMagic = room == (int)SpikeCave ? 0x80 : p.PotionMagic;
    }

    // The items' strength the ROM says.
    private static void PowersOf(GameRules rules)
    {
        if (rules.Powers is not { } p)
            return;
        var (does, bare) = (Game.Items.Functions, Game.Rules.NoSword);
        bare.MedallionsWork = p.MedallionsWithoutSword == 2;
        bare.TabletsWithHammer = p.HammerTablets;
        bare.HammerHurtsGanon = p.HammerGanon;
        bare.HammerBreaksBarrier = rules.Swordless || p.HammerBarrier;
        does.CatchFairies = p.CatchFairies;
        does.PowderedBubble = (SpriteId)p.PowderedBubble;
        does.BoomerangStuns = (p.Stuns & 1) != 0;
        does.HookshotStuns = (p.Stuns & 2) != 0;
        does.BonksNeedBoots = rules.AsTheirRoms;
        does.DashWithoutBoots = rules.DashWithoutBoots;
        if (rules.RupeeBow)
            does.HiddenPrizes = found => found switch { 0xe1 => 0xda, 0xe2 => 0xdb, _ => found };   // (arrows: rupees)
    }

    private static byte[] Bytes(int[] values) => values.Select(v => (byte)v).ToArray();
}
