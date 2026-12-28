using Triforge.Api;

namespace Randomizer;

/// <summary>
/// What only the randomizers' items do: more bombs and arrows, the magic used by half, rupoors, the items drawn by lot,
/// what jumps out of a trap; and which item is given when only so many of one count.
/// </summary>
internal sealed class OwnItems
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Func<IEnumerable<string>> _found;
    private readonly Random _random = new();
    private int _drawnOnce = -1, _drawnAnew = -1;   // the item drawn, kept until Link has it: what he sees is what he gets
    private string _disguise = "Heart";
    private object _disguisedIn;

    /// <param name="found">The seed's items found in this game file.</param>
    public OwnItems(ModContext ctx, Func<SeedRecord> seed, Func<IEnumerable<string>> found) => (_ctx, _seed, _found) = (ctx, seed, found);

    private GameRules Rules => _seed()?.Rules;

    // ---- how many bombs and arrows --------------------------------------------------------------------------------
    /// <summary>The bombs and arrows Link can carry over those he starts with.</summary>
    public int MoreBombs { get => _ctx.FileData.Get("BombsMore", 0); private set => _ctx.FileData.Set("BombsMore", value); }
    public int MoreArrows { get => _ctx.FileData.Get("ArrowsMore", 0); private set => _ctx.FileData.Set("ArrowsMore", value); }

    // The game's own steps (the pond of happiness).
    private static readonly int[] s_bombSteps = { 10, 15, 20, 25, 30, 35, 40, 50 }, s_arrowSteps = { 30, 35, 40, 45, 50, 55, 60, 70 };
    private static int Step(int[] steps, int level) => steps[Math.Clamp(level, 0, steps.Length - 1)];

    /// <summary>A game file is loaded: one without the count of the upgrades gets it from what was found.</summary>
    public void Read()
    {
        (_drawnOnce, _drawnAnew) = (-1, -1);
        if (_seed() == null || _ctx.FileData.Get("BombsMore", -1) >= 0)
            return;
        var had = _found().ToList();
        MoreBombs = had.Sum(i => i switch { "BombUpgrade5" => 5, "BombUpgrade10" => 10, "BombUpgrade50" => 40, _ => 0 });
        MoreArrows = had.Sum(i => i switch { "ArrowUpgrade5" => 5, "ArrowUpgrade10" => 10, "ArrowUpgrade70" => 40, _ => 0 });
        // (the game's own steps, without them)
        Game.Link.BombUpgrades = Math.Clamp(Game.Link.BombUpgrades - MoreBombs, 0, 7);
        Game.Link.ArrowUpgrades = Math.Clamp(Game.Link.ArrowUpgrades - MoreArrows, 0, 7);
    }

    /// <summary>The seed's rules put on (Game.Items.Functions.Reset first).</summary>
    public void Apply()
    {
        if (Rules == null)
            return;
        Game.Items.Functions.BombCapacity = Math.Clamp(Bombs, 0, 99);
        Game.Items.Functions.ArrowCapacity = Math.Clamp(Arrows, 0, 99);
    }

    // What he can carry (the pond still gives its own steps in the seeds of the mod's own generator).
    private int Bombs => (Rules.AsTheirRoms ? Rules.Bombs : Step(s_bombSteps, Game.Link.BombUpgrades)) + MoreBombs;
    private int Arrows => (Rules.AsTheirRoms ? Rules.Arrows : Step(s_arrowSteps, Game.Link.ArrowUpgrades)) + MoreArrows;

    /// <summary>After each frame: the pond's steps, taken as they come (the seeds of the mod's own generator).</summary>
    public void Frame()
    {
        if (Rules is { AsTheirRoms: false } && (Game.Items.Functions.BombCapacity != Math.Clamp(Bombs, 0, 99) || Game.Items.Functions.ArrowCapacity != Math.Clamp(Arrows, 0, 99)))
            Apply();
    }

    /// <summary>Bombs and arrows to carry added or taken (a price), what is filled with them.</summary>
    public void AddBombs(int more, int fill)
    {
        MoreBombs += more;
        Apply();
        if (fill > 0)
            Game.Memory.link_bomb_filler = (byte)fill;
    }

    public void AddArrows(int more, int fill)
    {
        MoreArrows += more;
        Apply();
        if (fill > 0)
            Game.Memory.link_arrow_filler = (byte)fill;
    }

    // ---- which item -----------------------------------------------------------------------------------------------
    /// <summary>The item Link gets for <paramref name="item"/>, now: past its count another one, one drawn by lot.</summary>
    public string Now(string item)
    {
        if (Rules is not { AsTheirRoms: true } r)
            return item;
        item = Items.NotTooMany(item);
        var counts = _ctx.FileData.Get("Counts", new Dictionary<string, int>());
        if (r.Past.FirstOrDefault(p => p.Item == item) is { } rule && counts.GetValueOrDefault(item) >= rule.Count)
            item = rule.Instead;
        if (r.Past.Any(p => p.Item == item))
            Count(item);
        if (item is not ("singleRNG" or "multiRNG"))
            return item;
        string drawn = Drawn(item);
        if (item == "singleRNG" && _drawnOnce >= 0)
            _ctx.FileData.Set("DrawnOnce", _ctx.FileData.Get("DrawnOnce", new List<int>()).Append(_drawnOnce).ToList());
        if (item == "singleRNG")
            _drawnOnce = -1;
        else
            _drawnAnew = -1;
        return drawn;
    }

    private void Count(string item)
    {
        var counts = _ctx.FileData.Get("Counts", new Dictionary<string, int>());
        counts[item] = counts.GetValueOrDefault(item) + 1;
        _ctx.FileData.Set("Counts", counts);
    }

    // One of the seed's list: each once (nothing once they are all had), or any of them.
    private string Drawn(string item)
    {
        bool once = item == "singleRNG";
        var list = once ? Rules.DrawnOnce : Rules.DrawnAnew;
        ref int at = ref (once ? ref _drawnOnce : ref _drawnAnew);
        if (at < 0)
        {
            var had = once ? _ctx.FileData.Get("DrawnOnce", new List<int>()) : new List<int>();
            var left = Enumerable.Range(0, list.Count).Except(had).ToList();
            at = left.Count == 0 ? -1 : left[_random.Next(left.Count)];
        }
        return at < 0 ? "Nothing" : list[at];
    }

    /// <summary>A new game starts with this shield: the next one is the one after.</summary>
    public void StartWith(int shield)
    {
        for (int i = 0; i < shield; i++)
            Count("ProgressiveShield");
    }

    /// <summary>How many of the seed's shields Link was given: what the next one is, whatever became of his.</summary>
    public int Shields => _ctx.FileData.Get("Counts", new Dictionary<string, int>()).GetValueOrDefault("ProgressiveShield");

    // ---- how it looks ---------------------------------------------------------------------------------------------
    /// <summary>An item lying there, sold or held up, as Link sees it.</summary>
    public ModImage Look(string item)
    {
        item = LooksLike(item);
        return ItemPictures.Of(item) ?? (Items.Receipt(item) is var receipt and >= 0 ? ItemPictures.OfReceipt(receipt) : null);
    }

    // What a trap looks like: any item, another in each room.
    private static readonly string[] s_disguises =
    {
        "L1Sword", "L3Sword", "RedShield", "FireRod", "IceRod", "Hammer", "Hookshot", "Bow", "Boomerang", "Powder", "Bombos", "Ether", "Quake",
        "Lamp", "Shovel", "OcarinaInactive", "CaneOfSomaria", "Bottle", "PieceOfHeart", "CaneOfByrna", "Cape", "MagicMirror", "TitansMitt",
        "BookOfMudora", "Flippers", "MoonPearl", "BugCatchingNet", "BlueMail", "RedMail", "Key", "Compass", "Triforce", "Mushroom", "RedBoomerang",
        "TenBombs", "BigKey", "Map", "FiftyRupees", "OneHundredRupees", "BossHeartContainer",
    };

    /// <summary>What an item seems to be, to Link who sees it.</summary>
    public string LooksLike(string item)
    {
        if (item is "singleRNG" or "multiRNG")
            return Rules == null ? "Nothing" : Drawn(item);
        if (item == "HalfMagic" && Game.Link.MagicUse > 0)
            return "QuarterMagic";
        if (Rules is { AsTheirRoms: true })
            item = Items.NotTooMany(item);
        if (item != "BeeTrap" && !(item == "Nothing" && Rules is { NothingLooksLikeAnother: true }))
            return item;
        object here = (Game.World.IsIndoors, Game.World.Room, Game.World.Area);
        if (!here.Equals(_disguisedIn))
            (_disguisedIn, _disguise) = (here, s_disguises[_random.Next(s_disguises.Length)]);
        return _disguise;
    }

    // ---- what it does ---------------------------------------------------------------------------------------------
    /// <summary>Link has just been given one of them: what it does.</summary>
    public void Got(string item)
    {
        var refill = Rules?.UpgradeRefills ?? new[] { 50, 50, 70, 70 };
        switch (item)
        {
            case "ProgressiveShield":
                if (Rules is { AsTheirRoms: true } && Shields < Rules.Shields.Count)
                    Count(item);
                break;
            case "BombUpgrade5": AddBombs(5, refill[0]); break;
            case "BombUpgrade10": AddBombs(10, refill[1]); break;
            case "BombUpgrade50": AddBombs(50 - Bombs, 50); break;
            case "ArrowUpgrade5": AddArrows(5, refill[2]); break;
            case "ArrowUpgrade10": AddArrows(10, refill[3]); break;
            case "ArrowUpgrade70": AddArrows(70 - Arrows, 70); break;
            case "HalfMagic":
            case "QuarterMagic":
                Game.Link.MagicUse = item == "QuarterMagic" ? 2 : Math.Min(Game.Link.MagicUse + 1, 2);
                Game.Memory.link_magic_filler = 128;
                break;
            case "SilverArrowUpgrade": break;   // (the bow they turn to silver: Slots)
            case "Rupoor":
                Game.Link.Rupees = Math.Max(Game.Link.Rupees - (Rules?.Rupoor ?? 10), 0);
                break;
            case "GoodBee":
                if (Game.Items.Bottles.FirstOrDefault(b => b.Content == BottleContent.Empty) is { } bottle)
                    bottle.Content = BottleContent.GoodBee;
                break;
            case "BeeTrap": Out(SpriteId.Bee, s => s.VarE = 0); break;   // (a hive: its bees all come at once)
            case "Faerie": Out(SpriteId.Fairy, s => s.Timer5 = 0x30); break;   // (not caught before Link sees it)
            case "MagicJar": Out(SpriteId.FullMagic, null); break;
            case "Apple": Out(SpriteId.Apple, s => s.VarE = 0); break;
            default:
                if (DungeonItems.Of(item) is { Kind: Roms.RomItems.Ring } ring)
                    DungeonItems.AddKeys(ring.Dungeon, Rules.KeysOf(ring.Dungeon), Rules.UniversalKeys);
                else if (Rules is { PrizesAnywhere: true } && DungeonPrizes.Of(item) is { } prize)
                    prize.Give();
                break;
        }
    }

    private static void Out(SpriteId what, Action<Sprite> ready) => Game.Sprites[what].Spawn(Game.Link.X, Game.Link.Y, ready);
}
