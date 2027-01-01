using Randomizer.Archipelago;
using Randomizer.Board;
using Randomizer.Tracking;
using Triforge.Api;

namespace Randomizer.Boards;

/// <summary>An item found in a game file, as its journal keeps it.</summary>
public sealed class FindRecord
{
    public string Item { get; set; } = "";
    /// <summary>Its place, or who sent it.</summary>
    public string Where { get; set; } = "";
    /// <summary>When, in frames since the start.</summary>
    public long Time { get; set; }
}

/// <summary>
/// What the trackers show of the game played: the same the mod's tracker knows (<see cref="Sight"/>, what the player has seen and nothing else), the time and
/// what was found when. Made again when something changed.
/// </summary>
internal sealed class BoardWatch
{
    private readonly RandomizerMod _mod;
    private readonly ModContext _ctx;
    private readonly Goals _goals;
    private readonly RunRecord _run;
    private readonly BoardPictures _pictures;
    private readonly Dictionary<string, double> _foundAt = new();   // when each case last lit up, in seconds
    private List<FindRecord> _finds = new();
    private SeedRecord _keysOf;
    private Dictionary<int, (int Keys, bool BigKey)> _keys;
    private (object, object, object, object) _of;
    private BoardState _now = BoardState.Nothing;
    private bool _fresh = true;      // a game file was just loaded: nothing it has is new

    public BoardWatch(RandomizerMod mod, ModContext ctx, Goals goals, RunRecord run, BoardPictures pictures) => (_mod, _ctx, _goals, _run, _pictures) = (mod, ctx, goals, run, pictures);

    /// <summary>A game file is loaded.</summary>
    public void Read()
    {
        _alone = _ctx.FileData.Get("PlayedWithout", 0L);
        _finds = _ctx.FileData.Get("Finds", new List<FindRecord>());
        (_of, _fresh) = (default, true);
        _foundAt.Clear();
    }

    private long _alone;   // the time played in a file without a seed, in frames

    /// <summary>A frame of the game.</summary>
    public void Frame()
    {
        if (_mod.Playing == null && Game.World.IsPlaying)
            _alone++;
    }

    public void Save(ModFileData data)
    {
        if (_mod.Playing == null && _alone > 0)
            data.Set("PlayedWithout", _alone);
    }

    /// <summary>An item was found there.</summary>
    public void Found(string item, string where)
    {
        if (string.IsNullOrEmpty(item))
            return;
        _finds.Add(new() { Item = item, Where = where, Time = _run.Counts.Frames });
        _ctx.FileData.Set("Finds", _finds);
        _of = default;
    }

    /// <summary>The state of the game now.</summary>
    /// <param name="answers">The maps are shown: with where Link can go.</param>
    public BoardState Now(bool answers, double clock)
    {
        if (_mod.Playing is not { } seed)
            return _now = Alone(clock);
        var tracker = _mod.Tracker;
        tracker.Refresh();
        if (tracker.Sight is not { } sight || tracker.Squares == null)
            return _now with { Time = _run.Counts.Frames };
        var said = answers ? tracker.Ask() : null;
        int others = HashCode.Combine(_run.Counts.Deaths, Game.Link.MaxHealth, _goals.Pieces, Game.Items.Crystals.Count(c => c.Has), Game.Items.Pendants.Count(c => c.Has), _mod.Comfort.Settings.On("tracker"));
        var now = ((object)seed, (object)tracker.Version, (object)said, (object)others);
        if (!now.Equals(_of))
        {
            _of = now;
            var made = Make(seed, tracker, sight, said);
            Light(_now, made, clock);
            _now = made;
        }
        return _now = _now with { Time = _run.Counts.Frames, Fresh = Moments(clock) };
    }

    // ---- what was just found ------------------------------------------------------------------------------------------
    private void Light(BoardState before, BoardState after, double clock)
    {
        foreach (var slot in Cases.All)
            if (!_fresh && after.Level(slot) > before.Level(slot))
                _foundAt[slot.Id] = clock;
        _fresh = false;
    }

    private static readonly Dictionary<string, float> s_none = new();

    private IReadOnlyDictionary<string, float> Moments(double clock)
    {
        if (_foundAt.Count == 0)
            return s_none;
        foreach (string id in _foundAt.Where(f => clock - f.Value >= Motions.Lasts || clock < f.Value).Select(f => f.Key).ToList())
            _foundAt.Remove(id);
        return _foundAt.Count == 0 ? s_none : _foundAt.ToDictionary(f => f.Key, f => (float)((clock - f.Value) / Motions.Lasts));
    }

    // ---- a seed -------------------------------------------------------------------------------------------------------
    private BoardState Make(SeedRecord seed, Tracker tracker, Sight sight, Answers said)
    {
        var (taken, all) = _mod.Places();
        var (goal, picture, have, need) = Goal(seed.Rules);
        var state = new BoardState
        {
            Have = Have(seed, sight), Bottles = sight.Items.Where(i => i.StartsWith("Bottle")).Select(b => BoardArt.Items.Contains(b) ? b : "Bottle").ToList(),
            Dungeons = s_dungeons.Select(d => Dungeon(seed, sight, d.Number, d.Letters, d.Name, d.Areas)).ToList(),
            Finds = _finds.AsEnumerable().Reverse().Select(f => new Found(f.Item, Randomizer.Seed.Pretty(f.Item), f.Where, f.Time)).ToList(),
            Map = tracker.Squares.Where(s => s.Door != null || s.Behind.Count > 0).Select(s => Place(s, sight, said, tracker.MarkOn(s))).ToList(),
            PlacesFound = taken, Places = all, Deaths = _run.Counts.Deaths, Hearts = Game.Link.MaxHealth / 8, Goal = goal, GoalPicture = picture, GoalHave = have, GoalNeed = need,
            Crystals = Game.Items.Crystals.Count(c => c.Has), Pendants = Game.Items.Pendants.Count(p => p.Has), SeedName = seed.Name, Code = Code(seed), Player = Who,
        };
        foreach (string name in state.Bottles.Concat(state.Dungeons.SelectMany(d => new[] { d.Prize, d.Boss, d.Medallion })).Concat(state.Finds.Take(40).Select(f => f.Picture)).Append(picture).Concat(state.Code).Concat(state.Map.Select(m => m.Mark).Where(m => m?.Length > 0)))
            _pictures.Need(name);
        return state;
    }

    private static readonly (string Id, Thing[] Steps)[] s_steps =
    [
        ("bow", [Thing.Bow, Thing.SilverBow]), ("hookshot", [Thing.Hookshot]), ("mushroom", [Thing.Mushroom]), ("powder", [Thing.MagicPowder]), ("fireRod", [Thing.FireRod]), ("iceRod", [Thing.IceRod]),
        ("bombos", [Thing.Bombos]), ("ether", [Thing.Ether]), ("quake", [Thing.Quake]), ("lamp", [Thing.Lamp]), ("hammer", [Thing.Hammer]), ("shovel", [Thing.Shovel]), ("net", [Thing.BugCatchingNet]), ("book", [Thing.BookOfMudora]),
        ("somaria", [Thing.CaneOfSomaria]), ("byrna", [Thing.CaneOfByrna]), ("cape", [Thing.Cape]), ("mirror", [Thing.MagicMirror]), ("boots", [Thing.PegasusBoots]), ("gloves", [Thing.PowerGlove, Thing.TitansMitts]),
        ("flippers", [Thing.Flippers]), ("pearl", [Thing.MoonPearl]), ("sword", [Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword]),
        ("shield", [Thing.BlueShield, Thing.RedShield, Thing.MirrorShield]), ("mail", [Thing.BlueMail, Thing.RedMail]), ("magic", [Thing.MagicUpgrade12, Thing.MagicUpgrade14]),
    ];

    private static Dictionary<string, int> Have(SeedRecord seed, Sight sight)
    {
        bool Has(Thing thing) => sight.Have.GetValueOrDefault(thing) > 0;
        var have = s_steps.ToDictionary(s => s.Id, s => Array.FindLastIndex(s.Steps, Has) + 1);
        have["boomerang"] = (Has(Thing.BlueBoomerang), Has(Thing.RedBoomerang)) switch { (true, true) => 3, (false, true) => 2, (true, false) => 1, _ => 0 };
        have["flute"] = Has(Thing.Flute) || Has(Thing.ActivatedFlute) ? 1 : 0;
        have["bombs"] = seed.Rules.Bombs != 0 || sight.Items.Exists(i => i.StartsWith("BombUpgrade")) ? 1 : 0;
        have["bottles"] = sight.Items.Count(i => i.StartsWith("Bottle"));
        return have;
    }

    // By the game's own numbers, in the order one goes to them; the beginnings of their places' names.
    private static readonly (int Number, string Letters, string Name, string[] Areas)[] s_dungeons =
    [
        (1, "HC", "Castle", ["Hyrule Castle", "Sewers"]), (2, "EP", "Eastern", ["Eastern Palace"]), (3, "DP", "Desert", ["Desert Palace"]), (10, "TH", "Hera", ["Tower of Hera"]), (4, "AT", "Castle tower", ["Castle Tower", "Agahnims Tower"]),
        (6, "PD", "Darkness", ["Palace of Darkness"]), (5, "SP", "Swamp", ["Swamp Palace"]), (8, "SW", "Skull", ["Skull Woods"]), (11, "TT", "Thieves", ["Thieves' Town", "Thieves Town"]), (9, "IP", "Ice", ["Ice Palace"]),
        (7, "MM", "Mire", ["Misery Mire"]), (12, "TR", "Turtle", ["Turtle Rock"]), (13, "GT", "Ganon's tower", ["Ganon's Tower", "Ganons Tower"]),
    ];

    private DungeonState Dungeon(SeedRecord seed, Sight sight, int number, string letters, string name, string[] areas)
    {
        var places = areas.SelectMany(_mod.PlacesOf).ToList();
        string prizeAt = Locations.kPrizes.GetValueOrDefault(number), held = prizeAt == null ? "" : sight.Held.GetValueOrDefault(prizeAt);
        var items = sight.Items.Select(DungeonItems.Of).Where(i => i?.Dungeon == number || number == 1 && i?.Dungeon == 0).Select(i => i.Value.Kind).ToList();
        var (keys, bigKey) = KeysOf(seed, number);
        int left = places.Count(p => !sight.Taken.Contains(p));
        return new(letters, name, BossOf(seed, sight, number))
        {
            Beaten = number switch { 1 => places.Count > 0 && left == 0, 4 => sight.Agahnim1, 13 => sight.Agahnim2, _ => sight.Taken.Contains(prizeAt) },
            Prize = prizeAt == null ? "" : held switch { null => null, "" => "?", "Crystal2" or "Crystal3" or "Crystal4" or "Crystal7" => "Crystal1", _ => held },
            Left = left, Places = places.Count, Keys = items.Contains(Roms.RomItems.Ring) ? keys : items.Count(k => k == "Key"), AllKeys = keys, BigKey = items.Contains("BigKey"), HasBigKey = bigKey,
            Map = items.Contains("Map"), Compass = items.Contains("Compass"), Medallion = number switch { 7 => Sign(sight.Mire), 12 => Sign(sight.TurtleRock), _ => null },
        };
    }

    private static string Sign(Thing medallion) => medallion == Thing.Nothing ? "?" : medallion.ToString();

    // Who waits at the end: the game's own, or the one seen there when the seed moves them.
    private static string BossOf(SeedRecord seed, Sight sight, int number)
    {
        if (number is 4 or 13)
            return "Agahnim";
        if (BossPictures.PlaceOf(number) is not { } place)
            return null;
        string his = BossPictures.NameOf(number);
        return seed.Bosses.Count == 0 ? his : sight.Bosses.GetValueOrDefault(place) is { } seen && BossPictures.Heads.ContainsKey(seen) ? seen : "?";
    }

    // How many small keys a seed has for a dungeon: what it puts in the world, not where.
    private (int Keys, bool BigKey) KeysOf(SeedRecord seed, int number)
    {
        if (_keysOf != seed)
        {
            _keysOf = seed;
            _keys = new();
            foreach (var key in seed.Items.Values.Select(DungeonItems.Of).Where(k => k is { Kind: "Key" or "BigKey" or Roms.RomItems.Ring }))
            {
                int of = key.Value.Dungeon == 0 ? 1 : key.Value.Dungeon;
                var (count, big) = _keys.GetValueOrDefault(of);
                _keys[of] = key.Value.Kind switch { "BigKey" => (count, true), "Key" => (count + 1, big), _ => (Math.Max(count, seed.Rules.KeysOf(key.Value.Dungeon)), big) };
            }
        }
        return _keys.GetValueOrDefault(number);
    }

    private static MapPlace Place(MapSpot s, Sight sight, Answers said, string mark)
    {
        var left = s.Behind.Where(place => !sight.Taken.Contains(place)).ToList();
        static MapAnswer Of(Reach reach) => reach switch { Reach.Yes => MapAnswer.Yes, Reach.No => MapAnswer.No, _ => MapAnswer.Unknown };
        MapAnswer answer = s.Door == null && left.Count == 0 ? MapAnswer.Done : said == null ? MapAnswer.Unknown : s.Door != null ? Of(said.OfDoor(s.Door))
            : left.ConvertAll(said.Of) is var all && all.TrueForAll(r => r == Reach.Yes) ? MapAnswer.Yes : all.Contains(Reach.Yes) ? MapAnswer.Part : all.Contains(Reach.Maybe) ? MapAnswer.Unknown : MapAnswer.No;
        bool aside = mark == PlayerMarks.Aside;
        return new(s.Dark, s.X / (float)WorldPicture.Side, s.Y / (float)WorldPicture.Side, left.Count, aside ? MapAnswer.Done : answer,
            aside || answer == MapAnswer.Done ? null : mark == PlayerMarks.Back ? "" : mark);
    }

    // What the seed asks for, in a few words.
    private (string Words, string Picture, int Have, int Need) Goal(GameRules r)
    {
        int crystals = Game.Items.Crystals.Count(c => c.Has), pendants = Game.Items.Pendants.Count(p => p.Has);
        bool hidden = r.Counters is { PiecesAskedHidden: true } && !_goals.ToldThePieces;
        string tower = r.TowerCrystals < 7 ? $", tower: {r.TowerCrystals}" : "";
        if (r.HasPieces)
            return ("Triforce pieces", "TriforcePiece", _goals.Pieces, hidden || r.PiecesRequired is 0 or >= 1000 ? -1 : r.PiecesRequired);
        if (r.Win == Victory.Pedestal)
            return ("The pedestal's sword", "PendantOfCourage", pendants, 3);
        return r.Ganon switch
        {
            GanonNeeds.Nothing => ("Defeat Ganon", "Crystal1", 0, 0),
            GanonNeeds.Dungeons or GanonNeeds.DungeonsWithoutAgahnim or GanonNeeds.Everything => ("Every dungeon, then Ganon", "Crystal1", crystals + pendants, 10),
            GanonNeeds.SomeDungeons => ("Dungeons, then Ganon", "Skull", Goals.Dungeons, r.GanonDungeons),
            GanonNeeds.Bosses => ("Bosses, then Ganon", "Skull", Goals.Bosses, r.GanonCrystalsHidden ? -1 : r.GanonCrystals),
            GanonNeeds.Items => ("Every place, then Ganon", "Crystal1", _mod.Places().Taken, _mod.Places().All),
            GanonNeeds.Pedestal => ("The pedestal, then Ganon", "PendantOfCourage", pendants, 3),
            _ => ("Ganon" + tower, "Crystal1", crystals, r.GanonCrystalsHidden ? -1 : r.GanonCrystals),
        };
    }

    // Who plays: the name of the game file.
    private static string Who => Game.Ui.FileSelect.FileName(Game.File.Number) ?? "";

    private static string[] Code(SeedRecord seed) =>
        seed.ScreenCode is { } rom ? rom.Select(n => "rom" + n).ToArray() : seed.Code is { Count: Gen.SeedCode.Length } code ? code.Select(n => "code" + n).ToArray() : [];

    // ---- no seed ------------------------------------------------------------------------------------------------------
    // The original game: what Link has, as the game itself knows it.
    private BoardState Alone(double clock)
    {
        if (!_mod.InGame)
            return BoardState.Nothing;
        int Level(ItemId item) => Game.Items[item].Level;
        int Worn(Equipment worn) => Game.Items[worn].Level;
        int Has(ItemId item) => Level(item) > 0 ? 1 : 0;
        int powder = Level(ItemId.Mushroom), flute = Level(ItemId.Flute);
        var have = new Dictionary<string, int>
        {
            ["bow"] = Level(ItemId.Bow) switch { 0 => 0, < 3 => 1, _ => 2 }, ["boomerang"] = Level(ItemId.Boomerang), ["hookshot"] = Has(ItemId.Hookshot), ["bombs"] = Game.Link.Bombs > 0 ? 1 : 0, ["mushroom"] = powder == 1 ? 1 : 0,
            ["powder"] = powder == 2 ? 1 : 0, ["fireRod"] = Has(ItemId.FireRod), ["iceRod"] = Has(ItemId.IceRod), ["bombos"] = Has(ItemId.Bombos), ["ether"] = Has(ItemId.Ether), ["quake"] = Has(ItemId.Quake), ["lamp"] = Has(ItemId.Lamp),
            ["hammer"] = Has(ItemId.Hammer), ["shovel"] = flute == 1 ? 1 : 0, ["flute"] = flute > 1 ? 1 : 0, ["net"] = Has(ItemId.BugNet), ["book"] = Has(ItemId.Book), ["somaria"] = Has(ItemId.CaneOfSomaria), ["byrna"] = Has(ItemId.CaneOfByrna),
            ["cape"] = Has(ItemId.Cape), ["mirror"] = Has(ItemId.Mirror), ["boots"] = Worn(Equipment.Boots), ["gloves"] = Worn(Equipment.Gloves), ["flippers"] = Worn(Equipment.Flippers), ["pearl"] = Worn(Equipment.MoonPearl),
            ["sword"] = Worn(Equipment.Sword), ["shield"] = Worn(Equipment.Shield), ["mail"] = Worn(Equipment.Armor), ["bottles"] = Game.Items.Bottles.Count(b => b.Content != BottleContent.None),
        };
        int all = HashCode.Combine(string.Join(',', have.Values), Game.Link.MaxHealth, Game.Items.Crystals.Count(c => c.Has), Game.Items.Pendants.Count(c => c.Has),
            string.Concat(s_dungeons.Select(d => Game.World.Dungeons[(DungeonId)d.Number]).Select(d => $"{d.HasBigKey}{d.HasMap}{d.HasCompass}")), Goals.Agahnim1, Goals.Agahnim2);
        var now = ((object)"alone", (object)all, (object)null, (object)null);
        if (!now.Equals(_of))
        {
            _of = now;
            int crystals = Game.Items.Crystals.Count(c => c.Has);
            var made = new BoardState
            {
                Have = have, Dungeons = s_dungeons.Select(d => Own(d.Number, d.Letters, d.Name)).ToList(), Hearts = Game.Link.MaxHealth / 8, Crystals = crystals, Pendants = Game.Items.Pendants.Count(c => c.Has), Player = Who, Goal = "Defeat Ganon", GoalPicture = "Crystal1", GoalHave = crystals, GoalNeed = 7,
            };
            foreach (string name in made.Dungeons.SelectMany(d => new[] { d.Prize, d.Boss, d.Medallion }).Append("Crystal1").Where(n => n?.Length > 0))
                _pictures.Need(name);
            Light(_now, made, clock);
            _now = made;
        }
        return _now with { Time = _alone, Fresh = Moments(clock) };
    }

    // A dungeon of the original game: its prize is the same for everyone.
    private static DungeonState Own(int number, string letters, string name)
    {
        var dungeon = Game.World.Dungeons[(DungeonId)number];
        var prize = dungeon.Prize;
        return new(letters, name, number is 4 or 13 ? "Agahnim" : BossPictures.NameOf(number))
        {
            Beaten = number switch { 1 => Game.Story.Progress >= StoryProgress.ZeldaRescued, 4 => Goals.Agahnim1, 13 => Goals.Agahnim2, _ => prize?.Has == true },
            Prize = prize is not { } p ? "" : p.Kind == PrizeKind.Crystal ? p.Number is 5 or 6 ? "Crystal5" : "Crystal1" : p.Number switch { 1 => "PendantOfCourage", 2 => "PendantOfPower", _ => "PendantOfWisdom" },
            BigKey = dungeon.HasBigKey, HasBigKey = number is not (1 or 4), Map = dungeon.HasMap, Compass = dungeon.HasCompass, Medallion = number switch { 7 => "Ether", 12 => "Quake", _ => null },
        };
    }
}
