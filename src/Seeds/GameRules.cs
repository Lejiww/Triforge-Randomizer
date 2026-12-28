using System.Text.Json;
using System.Text.Json.Serialization;

namespace Randomizer;

/// <summary>What the item menu shows of every dungeon.</summary>
[Flags]
public enum DungeonItemKinds { None = 0, SmallKeys = 1, BigKeys = 2, Maps = 4, Compasses = 8, Items = 15, Bosses = 16 }

/// <summary>How the story starts.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<StoryStart>))]
public enum StoryStart
{
    /// <summary>The rain, Link's uncle, the escape with Zelda.</summary>
    Rain,
    /// <summary>The world open at once, the uncle still in the secret passage with his item.</summary>
    Open,
    /// <summary>Open, from the Dark World, the two worlds' rules turned around.</summary>
    Inverted,
}

/// <summary>What wins the game.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Victory>))]
public enum Victory
{
    Ganon,
    /// <summary>The Triforce is the item of the Master Sword's pedestal.</summary>
    Pedestal,
    /// <summary>Murahdahla makes the Triforce from its pieces.</summary>
    Murahdahla,
}

/// <summary>What Ganon asks before he can be hurt.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<GanonNeeds>))]
public enum GanonNeeds
{
    Crystals,
    /// <summary>Nothing: he can be hurt from the start.</summary>
    Nothing,
    /// <summary>Nothing hurts him: the goal is elsewhere.</summary>
    Never,
    /// <summary>The crystals, and Agahnim beaten in Ganon's Tower.</summary>
    CrystalsAndAgahnim,
    /// <summary>The three pendants, the seven crystals, both Agahnims.</summary>
    Dungeons,
    /// <summary>The same, Agahnim of the castle left out.</summary>
    DungeonsWithoutAgahnim,
    /// <summary>As many dungeons as <see cref="GameRules.GanonDungeons"/> says, whichever: a boss's beaten, or Agahnim in one of his towers.</summary>
    SomeDungeons,
    /// <summary>The bosses of the dungeons that hold a crystal, as many as the crystals he needs.</summary>
    Bosses,
    /// <summary>The crystals and those bosses.</summary>
    CrystalsAndBosses,
    /// <summary>The pieces of the Triforce.</summary>
    Pieces,
    /// <summary>The Master Sword's pedestal pulled.</summary>
    Pedestal,
    /// <summary>Every location.</summary>
    Items,
    /// <summary>Every dungeon and every location.</summary>
    Everything,
}

/// <summary>How much the items do.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ItemStrength>))]
public enum ItemStrength { Normal, Easy, Hard, Expert }

/// <summary>
/// How many of a progressive item count, and what one past them gives (a receipt of the game).
/// </summary>
public sealed class ItemLimit
{
    public int Count { get; set; }
    public int Past { get; set; }

    public ItemLimit() { }
    public ItemLimit(int count, int past) => (Count, Past) = (count, past);
}

/// <summary>An item that counts so many times: <see cref="Instead"/> is given for each one after.</summary>
public sealed class ItemPast
{
    public string Item { get; set; } = "";
    public int Count { get; set; }
    public string Instead { get; set; } = "";
}

/// <summary>What the items do in a seed of the randomizers, as its ROM says it (the game's own by default).</summary>
public sealed class ItemPowers
{
    /// <summary>What a potion gives back at most (eighths of a heart, points of magic).</summary>
    public int PotionHealth { get; set; } = 0xa0;
    public int PotionMagic { get; set; } = 0x80;
    /// <summary>The cape's frames a point of magic, by full, half and quarter magic; in the rooms of spikes it helps through.</summary>
    public int[] Cape { get; set; } = { 4, 8, 16 };
    public int[] CapeOnSpikes { get; set; } = { 4, 8, 16 };
    /// <summary>The magic the cane of Byrna takes each time, the same way.</summary>
    public int[] Byrna { get; set; } = { 4, 2, 1 };
    public int[] ByrnaOnSpikes { get; set; } = { 4, 2, 1 };
    public bool ByrnaProtects { get; set; } = true;
    public bool CatchFairies { get; set; } = true;
    /// <summary>What a bubble turns into under the magic powder.</summary>
    public int PowderedBubble { get; set; } = 0xe3;   // (a fairy)
    /// <summary>What stuns: 1 the boomerang, 2 the hookshot.</summary>
    public int Stuns { get; set; } = 3;
    /// <summary>The silver arrows only fly where Ganon is.</summary>
    public bool SilversOnlyAtGanon { get; set; }
    /// <summary>When the bow turns to silver by itself: 1 as the arrows are found, 2 as Link falls to Ganon.</summary>
    public int SilversEquip { get; set; } = 1;
    /// <summary>The medallions without a sword: 0 no, 1 on their platforms, 2 anywhere.</summary>
    public int MedallionsWithoutSword { get; set; }
    /// <summary>The hammer reads the tablets, hurts Ganon, breaks the tower's barrier.</summary>
    public bool HammerTablets { get; set; }
    public bool HammerGanon { get; set; }
    public bool HammerBarrier { get; set; }
}

/// <summary>What the clock does once its time is out.</summary>
public enum TimeOut { Stops, GoesOn, OneHit, EndsGame }

/// <summary>The seed's clock: a time that goes by, or one that runs out (in frames, 60 a second), and what the clocks found add to it.</summary>
public sealed class SeedClock
{
    public bool CountsDown { get; set; }
    public TimeOut At0 { get; set; }
    /// <summary>A clock found once the time is out starts it again.</summary>
    public bool StartsAgain { get; set; }
    public int Start { get; set; }
    public int Red { get; set; }
    public int Blue { get; set; }
    public int Green { get; set; }
}

/// <summary>When a dungeon's count is shown: never, once its compass (or its map) is found, always.</summary>
public enum CountShown { Never, OnceFound, Always }

/// <summary>What the HUD counts and shows, as the seed's ROM does.</summary>
public sealed class SeedCounters
{
    /// <summary>The dungeon's locations checked, how many there are by dungeon (the game's numbers, the castle 1).</summary>
    public CountShown Places { get; set; }
    public int[] PlacesOf { get; set; } = new int[16];
    /// <summary>The dungeon's small keys found, how many there are.</summary>
    public CountShown Keys { get; set; }
    public int[] KeysOf { get; set; } = new int[16];
    /// <summary>All the locations checked, how many there are (0: not shown).</summary>
    public int All { get; set; }
    /// <summary>Whether the dungeon's prize is a crystal or a pendant, by the magic meter; only once its map is found.</summary>
    public bool Prize { get; set; }
    public bool PrizeOnMap { get; set; }
    /// <summary>The pieces counted: a star in place of the Triforce, nothing before the first one, how many are asked never
    /// said (but by Murahdahla), or none asked at all.</summary>
    public bool PiecesAreStars { get; set; }
    public bool PiecesOnceFound { get; set; }
    public bool PiecesAskedHidden { get; set; }
    public bool PiecesCounted { get; set; }
}

/// <summary>
/// What a seed changes in the game's rules, said the same way whichever randomizer made it: a reader of seeds fills it,
/// the game applies it, and neither knows the other.
/// </summary>
public sealed class GameRules
{
    public StoryStart Start { get; set; }
    /// <summary>The bow shoots rupees, once its quiver is bought.</summary>
    public bool RupeeBow { get; set; }
    /// <summary>A small key opens any dungeon's door.</summary>
    public bool UniversalKeys { get; set; }

    /// <summary>
    /// True for a seed of the two randomizers: played as their ROMs play it. False for those of the mod's own generator,
    /// a little different in places.
    /// </summary>
    public bool AsTheirRoms { get; set; }

    public Victory Win { get; set; }
    public GanonNeeds Ganon { get; set; }
    /// <summary>The crystals that open Ganon's Tower and that Ganon needs.</summary>
    public int TowerCrystals { get; set; } = 7;
    public int GanonCrystals { get; set; } = 7;
    /// <summary>The dungeons he needs (<see cref="GanonNeeds.SomeDungeons"/>), twelve at most.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int GanonDungeons { get; set; }
    /// <summary>The number Ganon needs is a secret of the seed: never shown.</summary>
    public bool GanonCrystalsHidden { get; set; }
    /// <summary>The pieces of the Triforce asked (0: the seed has none).</summary>
    public int PiecesRequired { get; set; }
    /// <summary>The pyramid's hole is open from the start.</summary>
    public bool PyramidOpen { get; set; }

    /// <summary>No sword in this seed: the hammer and the medallions work without one.</summary>
    public bool Swordless { get; set; }
    public ItemStrength Strength { get; set; }
    /// <summary>The dungeons' items may be anywhere: each one found says which dungeon it is of.</summary>
    public bool DungeonItemsAnywhere { get; set; }

    /// <summary>What a page of the item menu shows of every dungeon.</summary>
    [JsonIgnore]
    public DungeonItemKinds DungeonItemsShown => AsTheirRoms ? InTheMenu : DungeonItemsAnywhere ? DungeonItemKinds.Items : DungeonItemKinds.None;

    // ---- as their ROMs only ---------------------------------------------------------------------------------------
    /// <summary>The save a new game starts with: what is not 0 in it, by its place there (0x340: the bow...). Null when
    /// the seed's file does not hold it: the story's start, its items given one after the other.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<int, int> FirstSave { get; set; }
    /// <summary>The faults of the game its ROM leaves there, for the glitches a seed asks (<see cref="GlitchesLeft"/>).</summary>
    public GlitchesLeft Glitches { get; set; } = new();
    /// <summary>The way to the Triforce's room opens only to a Link who could have beaten Ganon (reached otherwise, it goes on as another).</summary>
    public bool TriforceEarned { get; set; }
    /// <summary>Hurt while he swims without the flippers, away from the area he fell in the water in, Link dies: he could not get out.</summary>
    public bool DeepWaterKills { get; set; }
    /// <summary>Which world Link is taken to be in.</summary>
    public WorldKeeping Worlds { get; set; } = new();
    /// <summary>The terrorpins walk at random (the game's always turn to Link).</summary>
    public bool TerrorpinsWander { get; set; }
    /// <summary>What the menu shows of every dungeon.</summary>
    public DungeonItemKinds InTheMenu { get; set; }
    /// <summary>What a text says once found, with its dungeon.</summary>
    public DungeonItemKinds Announced { get; set; }
    /// <summary>Its texts are in capitals only.</summary>
    public bool InCapitals { get; set; }
    /// <summary>How many small keys a ring of each dungeon holds, by the game's number of it (the castle 0); null: no ring in this seed's game.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int[] KeyRings { get; set; }
    /// <summary>The small keys a dungeon's ring holds.</summary>
    public int KeysOf(int dungeon) => KeyRings is { } rings && dungeon >= 0 && dungeon < rings.Length ? rings[dungeon] : 1;
    /// <summary>What each class of weapons does to the eight kinds of enemies (16 classes, 8 numbers each), null: the game's.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public byte[] WeaponDamages { get; set; }
    /// <summary>Which kind each enemy is of for each class, two in a byte, the first one high; null: the game's.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public byte[] WeaponRows { get; set; }
    /// <summary>The two were mixed for this seed: what beats whom is not what it is elsewhere.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool WeaponsMixed { get; set; }
    /// <summary>The dungeons' prizes are places like any other: any item falls there, the pendants and the crystals are found anywhere.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool PrizesAnywhere { get; set; }
    /// <summary>A room where Link beat a wallmaster has no more of them, until he comes back.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool WallmastersStayDead { get; set; }
    /// <summary>The location of the second progressive bow (Ganon says where the first or the second was).</summary>
    public string SecondBow { get; set; } = "";
    /// <summary>The dungeons' maps show who their boss is.</summary>
    public bool BossesOnMaps { get; set; }
    /// <summary>What the items do, null: by <see cref="Strength"/> (the mod's own generator).</summary>
    public ItemPowers Powers { get; set; }
    /// <summary>A cone of light without the lamp: in the castle's sewers, in the Light World's other dark rooms, in the
    /// Dark World's (null: the world makes no difference).</summary>
    public bool LitSewers { get; set; }
    public bool LitLightWorld { get; set; }
    public bool? LitDarkWorld { get; set; }
    /// <summary>The menu opens as soon as a boss's heart is taken.</summary>
    public bool MenuAfterBoss { get; set; }
    /// <summary>The dig that finds the digging game's prize (null: a draw, as in the game).</summary>
    public int? DigsForPrize { get; set; }
    /// <summary>The smiths give their item at once.</summary>
    public bool SmithsGiveAtOnce { get; set; }
    /// <summary>What the shovel finds outside, 64 sprites one of which comes once in four digs.</summary>
    public List<int> GroundFinds { get; set; } = new();
    /// <summary>The castle's upper doors are shut while it rains.</summary>
    public bool CastleDoorsBlocked { get; set; }
    /// <summary>The door of Agahnim's tower is shut until Zelda is safe.</summary>
    public bool TowerShutInRain { get; set; }
    /// <summary>What Link's uncle is drawn with.</summary>
    public bool UncleHasSword { get; set; } = true;
    public bool UncleHasShield { get; set; } = true;
    /// <summary>What fills as the uncle gives his item (1 arrows, 2 bombs, 4 magic), the rupees in place of the arrows,
    /// what then never runs out until Zelda is safe (the same numbers), and the least magic, bombs and arrows Link
    /// starts again with (from his uncle, from Zelda's cell, from the throne).</summary>
    public int UncleRefills { get; set; }
    public int UncleRupees { get; set; } = 300;
    public int EscapeEndless { get; set; }
    public List<int> EscapeRefills { get; set; } = new();
    /// <summary>What the spikes of the cave of the Cane of Byrna take (eighths of a heart).</summary>
    public int SpikeCaveDamage { get; set; } = 8;
    /// <summary>The Swamp Palace's inner water is let out when Link leaves without the keys it covers; its outer one too.</summary>
    public bool SwampDrains { get; set; }
    public bool SwampDrainsOuter { get; set; }
    /// <summary>The numbers the bosses' fights draw, 64 to begin with for each; Agahnim's drawn for a lesson of tennis.</summary>
    public byte[] FightDraws { get; set; }
    public bool AgahnimTeaches { get; set; }

    /// <summary>What a race's ROM keeps for itself whatever the player prefers: the menu's speed, the whole fanfares, and L
    /// and R that never change the item in hand.</summary>
    public bool MenuSpeedKept { get; set; }
    public bool FanfaresKept { get; set; }
    public bool QuickSwapForbidden { get; set; }

    /// <summary>The seed's clock, null without one; what the HUD counts (null: the mod's own line of text).</summary>
    public SeedClock Clock { get; set; }
    public SeedCounters Counters { get; set; }
    /// <summary>The music of the dungeons, by entrance, as its prize is a pendant or a crystal.</summary>
    public Dictionary<int, int> Music { get; set; } = new();

    /// <summary>The bombs and arrows Link can carry before any upgrade.</summary>
    public int Bombs { get; set; } = 10;
    public int Arrows { get; set; } = 30;
    /// <summary>What an upgrade fills: the bombs of one of 5, of 10, the arrows of one of 5, of 10.</summary>
    public int[] UpgradeRefills { get; set; } = { 0, 0, 0, 0 };
    /// <summary>Link dashes from the start; what needs the real boots still needs them ("pseudo boots").</summary>
    public bool DashWithoutBoots { get; set; }
    /// <summary>The last piece asked ends the game where it is found.</summary>
    public bool PiecesWinAtOnce { get; set; }
    /// <summary>A place with nothing in it looks like another item.</summary>
    public bool NothingLooksLikeAnother { get; set; }
    /// <summary>What a rupoor takes.</summary>
    public int Rupoor { get; set; } = 10;
    /// <summary>The items that count so many times, then give another.</summary>
    public List<ItemPast> Past { get; set; } = new();
    /// <summary>The items drawn by lot: each of them once, or any of them each time.</summary>
    public List<string> DrawnOnce { get; set; } = new();
    public List<string> DrawnAnew { get; set; } = new();

    public ItemLimit Swords { get; set; } = new(4, 0x03);
    public ItemLimit Shields { get; set; } = new(3, 0x06);
    public ItemLimit Mails { get; set; } = new(2, 0x23);
    public ItemLimit Bows { get; set; } = new(2, 0x3b);
    public int Bottles { get; set; } = 4;
    /// <summary>What a bottle past them gives.</summary>
    public string BottlePast { get; set; } = "TwentyRupees";

    // ---- the words alttpr.com's spoiler and the generator's files have in common ("meta") -------------------------
    /// <summary>The rules by a spoiler's own words: "mode", "goal", "weapons", "item_functionality", "dungeon_items".</summary>
    public static GameRules Of(string mode, string goal, string weapons, string functionality, string dungeonItems) => new()
    {
        Start = mode switch { "open" or "retro" => StoryStart.Open, "inverted" => StoryStart.Inverted, _ => StoryStart.Rain },
        RupeeBow = mode == "retro",
        UniversalKeys = mode == "retro",
        Win = goal switch { "pedestal" => Victory.Pedestal, "triforce-hunt" => Victory.Murahdahla, _ => Victory.Ganon },
        Ganon = goal switch
        {
            "pedestal" or "triforce-hunt" => GanonNeeds.Never,
            "ganonhunt" => GanonNeeds.Pieces,
            "dungeons" => GanonNeeds.Dungeons,
            "completionist" => GanonNeeds.Everything,
            _ => GanonNeeds.Crystals,
        },
        PyramidOpen = goal is "fast_ganon" or "ganonhunt",
        Swordless = weapons == "swordless",
        Strength = functionality switch { "easy" => ItemStrength.Easy, "hard" => ItemStrength.Hard, "expert" => ItemStrength.Expert, _ => ItemStrength.Normal },
        DungeonItemsAnywhere = dungeonItems is { Length: > 0 } and not "standard",
    };

    /// <summary>Whether <see cref="PiecesRequired"/> pieces are looked for.</summary>
    [JsonIgnore]
    public bool HasPieces => Win == Victory.Murahdahla || Ganon == GanonNeeds.Pieces;

    // ---- the limits of the item pools -----------------------------------------------------------------------------
    /// <summary>alttpr.com's: swords, shields, mails, bottles, bows, and 20 rupees past them.</summary>
    public void SetLimits(int[] limits)
    {
        const int kRupees = 0x47;
        Swords = new(limits[0], kRupees);
        Shields = new(limits[1], kRupees);
        Mails = new(limits[2], kRupees);
        Bottles = limits[3];
        Bows = new(limits[4], kRupees);
    }

    /// <summary>The generator's: its pool's, the last of the kind again past them.</summary>
    internal void SetLimits(Gen.Pool pool)
    {
        Swords = new(pool.SwordLimit, kReceipts[pool.SwordOverflow]);
        Shields = new(pool.ShieldLimit, kReceipts[pool.ShieldOverflow]);
        Mails = new(pool.ArmorLimit, kReceipts[pool.ArmorOverflow]);
        Bottles = pool.BottleLimit;
        Bows = new(Math.Max(pool.BowLimit, 2), kReceipts[pool.BowOverflow]);   // (no glitches: the silver bow always there)
    }

    private static readonly Dictionary<string, int> kReceipts = new()
    {
        ["Golden Sword"] = 0x03, ["Tempered Sword"] = 0x02, ["Master Sword"] = 0x01, ["Fighter Sword"] = 0x49,
        ["Mirror Shield"] = 0x06, ["Red Shield"] = 0x05, ["Blue Shield"] = 0x04, ["Red Mail"] = 0x23, ["Blue Mail"] = 0x22,
        ["Silver Bow"] = 0x3b, ["Bow"] = 0x3a, ["Rupees (20)"] = 0x36,
    };

    // ---- the game files started before 2.0 -------------------------------------------------------------------------
    /// <summary>
    /// The rules of a game file started before they were kept as such: the record had the spoiler's words and a few
    /// numbers, each absent from the files older than it.
    /// </summary>
    internal static GameRules OfOldRecord(Dictionary<string, JsonElement> old)
    {
        string Word(string key) => old.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
        int Number(string key, int absent) => old.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : absent;
        bool Flag(string key) => old.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.True;
        var rules = Of(Word("Mode"), Word("Goal"), Flag("Swordless") ? "swordless" : "", Word("ItemFunctionality"), Word("DungeonItems"));
        rules.TowerCrystals = Number("TowerCrystals", 7);
        rules.GanonCrystals = Number("GanonCrystals", 7);
        rules.GanonCrystalsHidden = Flag("GanonCrystalsHidden");
        if (rules.HasPieces)
            rules.PiecesRequired = Number("PiecesRequired", 20);
        if (old.TryGetValue("Limits", out var l) && l.ValueKind == JsonValueKind.Array && l.GetArrayLength() == 5 && l.EnumerateArray().All(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out _)))
            rules.SetLimits(l.EnumerateArray().Select(v => v.GetInt32()).ToArray());
        else
            rules.SetLimits(Gen.Pool.Named(Word("ItemPool")));
        return rules;
    }
}

/// <summary>The glitches the ROMs put right, but for the seeds that ask for them.</summary>
public sealed class GlitchesLeft
{
    /// <summary>A jump off a ledge broken off by a way out, still there in the next dungeon.</summary>
    public bool LedgeJump { get; set; }
    /// <summary>Doors breaking in, a pit after death, a shore elsewhere (alttpr.com's only: Archipelago's leaves them always).</summary>
    public bool Accidents { get; set; }
    /// <summary>The mirror takes Link from Zelda's cell to the Sanctuary.</summary>
    public bool CellMirror { get; set; }
}

/// <summary>
/// Which world Link is taken to be in, after a death, a game saved and quit, a room left, Agahnim beaten. A seed made
/// for glitches leaves some of it as the game does, for the glitches need it.
/// </summary>
public sealed class WorldKeeping
{
    /// <summary>Without the mirror, or with the old man, Link starts again in his own world.</summary>
    public bool HomeWithoutMirror { get; set; } = true;
    /// <summary>Dead in a dungeon, he is still in the same world.</summary>
    public bool KeptInDungeons { get; set; } = true;
    /// <summary>Agahnim beaten, he goes to the other world, whichever one the way in was in.</summary>
    public bool SetByAgahnim { get; set; } = true;
    /// <summary>Dead to Ganon, he starts again on the pyramid.</summary>
    public bool BackAtGanons { get; set; } = true;
    /// <summary>Outside again, he is in the world of the area.</summary>
    public bool SetByArea { get; set; } = true;
}
