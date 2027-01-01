using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The bosses' heads on a dungeon's map, beside the floor where the seed's boss waits (once Link has the compass), as
/// alttpr.com's ROM shows them. Drawn for the mod, 16 pixels wide.
/// </summary>
internal static class BossPictures
{
    /// <summary>The boss of each dungeon in the game.</summary>
    private static readonly Dictionary<int, (string Place, string Boss)> s_dungeons = new()
    {
        [2] = ("Eastern Palace", "Armos Knights"), [3] = ("Desert Palace", "Lanmolas"), [10] = ("Tower of Hera", "Moldorm"),
        [6] = ("Palace of Darkness", "Helmasaur King"), [5] = ("Swamp Palace", "Arrghus"), [8] = ("Skull Woods", "Mothula"),
        [11] = ("Thieves Town", "Blind"), [9] = ("Ice Palace", "Kholdstare"), [7] = ("Misery Mire", "Vitreous"),
        [12] = ("Turtle Rock", "Trinexx"), [13] = ("", "Agahnim"),
    };

    /// <summary>Where that boss waits, by the seeds' name of the place; null: nowhere it may be another's.</summary>
    public static string PlaceOf(int dungeon) => s_dungeons.TryGetValue(dungeon, out var d) && d.Place.Length > 0 ? d.Place : null;

    /// <summary>The boss of a dungeon in the game.</summary>
    public static string NameOf(int dungeon) => s_dungeons.TryGetValue(dungeon, out var d) ? d.Boss : null;

    /// <summary>The picture of the boss of a dungeon, by the seed's bosses (null: the game's).</summary>
    public static ModImage Of(int dungeon, IReadOnlyDictionary<string, string> bosses) =>
        s_dungeons.TryGetValue(dungeon, out var d) && s_heads.TryGetValue(bosses?.GetValueOrDefault(d.Place) ?? d.Boss, out var head) ? head : null;

    // k outline, w white, s grey, S dark grey, y yellow, o orange, r red, R dark red, g green, G dark green,
    // b blue, B dark blue, c light blue, p purple, P pink, t tan, n brown
    private static uint Color(char c) => c switch
    {
        'k' => 0xff101018, 'w' => 0xfff8f8f8, 's' => 0xffb0a8a8, 'S' => 0xff686060, 'y' => 0xff50d8f8, 'o' => 0xff2888f0, 'r' => 0xff3038e0, 'R' => 0xff202090,
        'g' => 0xff58c048, 'G' => 0xff387828, 'b' => 0xffe07848, 'B' => 0xff984028, 'c' => 0xfff8d8a0, 'p' => 0xffb85898, 'P' => 0xffc8a0f8, 't' => 0xff98d0f0, 'n' => 0xff305890,
        _ => 0u,
    };

    private static ModImage Drawn(params string[] rows) => new(16, 16, rows.SelectMany(r => r).Select(Color).ToArray());

    // (half a head, the other half its mirror)
    private static ModImage Mirrored(params string[] rows) => Drawn(rows.Select(r => r + new string(r.Reverse().ToArray())).ToArray());

    /// <summary>A skull: a boss beaten.</summary>
    public static readonly ModImage Skull = Mirrored(
        "........", ".....kkk", "...kkwww", "..kwwwww", ".kwwwwww", ".kwwwwww", ".kwkkkww", ".kwkkkkw",
        ".kwkkkww", ".kswwwwk", "..ksswkk", "...kksss", "...kwkwk", "...kwkwk", "....kkkk", "........");

    /// <summary>All the heads, by the bosses' names.</summary>
    public static IReadOnlyDictionary<string, ModImage> Heads => s_heads;

    private static readonly Dictionary<string, ModImage> s_heads = new()
    {
        ["Armos Knights"] = Mirrored(
            "......kk", ".....kyy", "....kyoy", "..kkkoyy", ".kbbbkoo", "kbccbbkk", "kbcbbbbb", "kbbkkkbb",
            "kbkwwkkb", "kbkwrwkb", "kbbkkkbb", ".kBbbbbk", ".kBBbbkB", "..kBBbBk", "...kkBBB", ".....kkk"),
        ["Lanmolas"] = Mirrored(
            "..kk....", ".ktnk...", ".ktnk.kk", "..ktnktt", "..kntttt", ".knttnnt", ".kttnkkn", ".ktnkwrk",
            ".ktnkrrk", ".knttkkt", "..knttnn", "...knttn", "..kwknnn", "..kwwkkk", "...kwk..", "....k..."),
        ["Moldorm"] = Mirrored(
            "........", ".....kkk", "...kkooo", "..kyoooo", ".kyoooRR", ".kookkkR", "kookwwwk", "kookwkwk",
            "kookwwwk", "koRokkko", "koRRoooo", ".koRRRoo", ".kkoRRRR", "..kkkooo", "....kkkk", "........"),
        ["Agahnim"] = Mirrored(
            "......kk", "....kkgg", "...kgggy", "..kgggyr", ".kggGGky", ".kgGkkkk", "kggkttkt", "kgGkkkkt",
            "kgGkwrkt", "kgGktttt", ".kGGkttk", ".kgGGktt", "..kgGGkk", ".kggggGG", "kggGgggg", "kkkkkkkk"),
        ["Helmasaur King"] = Mirrored(
            "...k....", "..kck...", "..kbck..", "..kbbkkk", ".kGgbbgg", ".kGgggbr", "kGggkkgb", "kGgkyrkg",
            "kGgkkkgg", ".kGggggG", ".kkGgGkk", "..kwkGkG", "..kwkkGG", "...k.kwk", "......kw", ".......k"),
        ["Arrghus"] = Mirrored(
            "........", "....kkkk", "..kkbccc", ".kbbckkk", ".kbckwww", "kbbkwwrr", "kbbkwrkk", "kbbkwrkk",
            "kbBkwwrr", "kBbbkwww", ".kBbbkkk", ".kpBBbbb", "kpPkBBBB", "kpk.kkkk", ".k..kPk.", ".....k.."),
        ["Mothula"] = Mirrored(
            ".kk...k.", "kyokk.ko", "kyoookkk", "koyyoook", "kowwyork", "kowkwyok", "kowwyyok", "kooyyook",
            ".kRoookR", "..kkkkRr", ".kooRkkr", "kowkoRkR", "koyyoRkr", ".kooRk.R", "..kkk..k", "........"),
        ["Blind"] = Mirrored(
            ".....kkk", "...kkttt", "..kttttt", ".kttnttt", ".ktnkknt", "ktnkrrkt", "ktnkkkkt", "kttnnntt",
            "ktttttnk", ".knttttt", ".knkwwww", "..knkkkk", "..kknwww", ".kRkknnn", "kRrrRkkk", "kkkkkkkk"),
        ["Kholdstare"] = Mirrored(
            "....kk..", "...kcck.", ".kkcwwck", "kccwwccc", "kcwccbbb", ".kccbkkk", "kccbkwww", "kcbkwwrk",
            "kcbkwwrk", "kccbkwww", ".kccbkkk", "kbcccbbb", "kbbccccc", ".kkbbccb", "...kbbkk", "....kk.."),
        ["Vitreous"] = Mirrored(
            "........", "...kk.kk", "..kGgkGg", ".kGgggkk", ".kGgkkww", "kGgkwwwr", "kGgkwwrk", "kGkwwwrk",
            "kGgkwwwr", ".kGgkwww", "kGkgkkkk", "kgGkgggg", "kGggkGgg", ".kGGGgGG", "..kkkkkk", "........"),
        ["Trinexx"] = Drawn(
            "..kk........kk..", ".krrk......kcck.", "krwkrk....kbwkck", "krrrrk....kbcccb", ".kRRkk.kk.kkbbbk", "..kRrkkGGkkbbkk.", "...kRkGggGkbbk..", "...kkGgyygGkk...",
            "..kGGgkggkgGGk..", ".kGgGkwkkwkGgGk.", ".kggGgkggkgGggk.", "kGGgggGkkGgggGGk", "kGGGggkwwkggGGGk", ".kkGGGgkkgGGGkk.", "...kkGGGGGGkk...", ".....kkkkkk....."),
    };
}
