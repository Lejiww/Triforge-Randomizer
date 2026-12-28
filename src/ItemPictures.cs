using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The items' pictures (16 x 16 at most) for what the game has none for: the randomizers' own items, made from the
/// game's pictures and a few drawn here, and the swords and shields, which the game draws only in Link's hands.
/// </summary>
internal static class ItemPictures
{
    private static readonly Dictionary<(string What, ModImage From), ModImage> s_made = new();

    /// <summary>The picture of an item (as the seeds name them) lying there, sold or held up; null: the game's own (its receipt's).</summary>
    public static ModImage Of(string item) => item switch
    {
        "TriforcePiece" => TriforceArt.Piece,
        "Triforce" => TriforceArt.Whole,
        "PowerStar" => Star,
        "BombUpgrade5" => With(ReceiptId.Bomb, "+5"),
        "BombUpgrade10" => With(ReceiptId.Bomb, "+10"),
        "BombUpgrade50" => With(ReceiptId.Bomb, "50"),
        "ArrowUpgrade5" => With(ReceiptId.Arrow, "+5"),
        "ArrowUpgrade10" => With(ReceiptId.Arrow, "+10"),
        "ArrowUpgrade70" => With(ReceiptId.Arrow, "70"),
        "HalfMagic" => With(ReceiptId.SmallMagic, "1/2"),
        "QuarterMagic" => With(ReceiptId.SmallMagic, "1/4"),
        "SilverArrowUpgrade" => Made("silver", Icon(ReceiptId.Arrow), i => Wide(i.Recolor(Silver))),
        "Rupoor" => Made("rupoor", Icon(ReceiptId.OneRupee), i => i.Recolor(Dark)),
        "RedClock" => Clock(0xff2020c0),
        "BlueClock" => Clock(0xffd06030),
        "GreenClock" => Clock(0xff30a030),
        "Nothing" => Nothing,
        "Faerie" => Icon(ReceiptId.BottleWithFairy),
        "GoodBee" => Icon(ReceiptId.Bee),
        "MagicJar" => Icon(ReceiptId.SmallMagic),
        "Apple" => Icon(ReceiptId.Heart),
        _ when item.StartsWith(Roms.RomItems.Ring) => Made("ring", Icon(ReceiptId.SmallKey), Ring),
        _ => null,
    };

    /// <summary>An item given by one of the game's receipts, the sword or the shield it is when it is one.</summary>
    public static ModImage OfReceipt(int receipt) => receipt switch
    {
        0x00 or 0x49 => Game.Items[Equipment.Sword].IconAt(1, fromGameData: true),
        0x01 or 0x02 or 0x03 => Game.Items[Equipment.Sword].IconAt(receipt + 1, fromGameData: true),
        0x04 or 0x05 or 0x06 => Game.Items[Equipment.Shield].IconAt(receipt - 3, fromGameData: true),
        _ => Icon((ReceiptId)receipt),
    };

    private static bool s_onScreens;

    private static ModImage Icon(ReceiptId receipt) => Game.Items.ReceiptIcon(receipt, s_onScreens);

    private static readonly Dictionary<string, ModImage> s_screens = new();

    /// <summary>The picture of an item on the mod's screens, 16 x 16, whatever the game shows; the first level of the
    /// progressive ones. Null: it has none.</summary>
    public static ModImage OnScreens(string item)
    {
        if (s_screens.TryGetValue(item, out var made))
            return made;
        s_onScreens = true;
        try
        {
            string first = item switch
            {
                "ProgressiveSword" => "L1Sword", "ProgressiveShield" => "BlueShield", "ProgressiveArmor" => "BlueMail", "ProgressiveGlove" => "PowerGlove",
                "ProgressiveBow" => "Bow", "BottleWithRandom" => "Bottle", _ => item,
            };
            var picture = Of(first) ?? (Items.Receipt(first) is >= 0 and var receipt ? OfReceipt(receipt) : null);
            return s_screens[item] = picture == null || picture.FrameWidth == 16 ? picture
                : ModImage.Compose(16, 16, (picture, 0, 0, picture.FrameWidth, picture.FrameHeight, (16 - picture.FrameWidth) / 2, (16 - picture.FrameHeight) / 2, false, false));
        }
        finally
        {
            s_onScreens = false;
        }
    }

    /// <summary>One of the game's small pictures (a heart, a jar) without the empty rows around it, as beside a price.</summary>
    public static ModImage Small(ReceiptId receipt) => Made("small", Icon(receipt), icon =>
    {
        var px = icon.GetPixels();
        bool Drawn(int y) => Enumerable.Range(0, icon.FrameWidth).Any(x => px[y * icon.Width + x] >> 24 != 0);
        var rows = Enumerable.Range(0, icon.FrameHeight).Where(Drawn).DefaultIfEmpty(0).ToList();
        int h = rows[^1] - rows[0] + 1;
        return ModImage.Compose(icon.FrameWidth, h, (icon, 0, rows[0], icon.FrameWidth, h, 0, 0, false, false));
    });

    // A picture made once from another (the game's come in the colors of the place: one for each).
    private static ModImage Made(string what, ModImage from, Func<ModImage, ModImage> make)
    {
        if (from == null)
            return null;
        if (!s_made.TryGetValue((what, from), out var made))
            s_made[(what, from)] = made = make(from);
        return made;
    }

    private static ModImage Wide(ModImage icon) =>
        ModImage.Compose(16, 16, (icon, 0, 0, icon.FrameWidth, icon.FrameHeight, (16 - icon.FrameWidth) / 2, 16 - icon.FrameHeight, false, false));

    private static ModImage With(ReceiptId receipt, string words) => Made(words, Icon(receipt), icon =>
    {
        var words1 = Words(words);
        return ModImage.Compose(16, 16, (icon, 0, 0, icon.FrameWidth, icon.FrameHeight, 0, 16 - icon.FrameHeight, false, false),
            (words1, 0, 0, words1.Width, words1.Height, 16 - words1.Width, 16 - words1.Height, false, false));
    });

    // Small keys on a ring: three of them, one before the others.
    private static ModImage Ring(ModImage key)
    {
        (ModImage, int, int, int, int, int, int, bool, bool) At(int x, int y) => (key, 0, 0, key.FrameWidth, key.FrameHeight, x, y, false, false);
        int x = (16 - key.FrameWidth) / 2, y = 16 - key.FrameHeight;
        return ModImage.Compose(16, 16, At(x - 4, y), At(x + 4, y), At(x, y));
    }

    private static uint Rgb(int r, int g, int b) => 0xff000000u | (uint)Math.Clamp(b, 0, 255) << 16 | (uint)Math.Clamp(g, 0, 255) << 8 | (uint)Math.Clamp(r, 0, 255);
    private static int Light(uint c) => (int)((c & 0xff) * 3 + (c >> 8 & 0xff) * 6 + (c >> 16 & 0xff)) / 10;
    private static uint Silver(uint c) => Light(c) is var l && l < 48 ? c : Rgb(l * 3 / 4 + 40, l * 7 / 8 + 40, l + 48);
    private static uint Dark(uint c) => Light(c) is var l && l < 40 ? c : Rgb(l * 5 / 8, l / 4, l * 3 / 4);

    // ---- small drawings: one letter a pixel ----------------------------------------------------------------------
    private static readonly Dictionary<char, string[]> s_letters = new()
    {
        ['0'] = new[] { "###", "#.#", "#.#", "#.#", "###" }, ['1'] = new[] { ".#.", "##.", ".#.", ".#.", "###" },
        ['2'] = new[] { "###", "..#", "###", "#..", "###" }, ['4'] = new[] { "#.#", "#.#", "###", "..#", "..#" },
        ['5'] = new[] { "###", "#..", "###", "..#", "###" }, ['7'] = new[] { "###", "..#", ".#.", ".#.", ".#." },
        ['D'] = new[] { "##.", "#.#", "#.#", "#.#", "##." }, ['N'] = new[] { "#..#", "##.#", "#.##", "#..#", "#..#" },
        ['F'] = new[] { "###", "#..", "##.", "#..", "#.." }, ['H'] = new[] { "#.#", "#.#", "###", "#.#", "#.#" },
        ['K'] = new[] { "#.#", "#.#", "##.", "#.#", "#.#" }, ['O'] = new[] { "###", "#.#", "#.#", "#.#", "###" },
        ['+'] = new[] { "..#..", "..#..", "#####", "..#..", "..#.." }, ['/'] = new[] { "..#", "..#", ".#.", "#..", "#.." },
    };

    /// <summary>A few letters or digits, white with a black outline (7 pixels high).</summary>
    public static ModImage Words(string words)
    {
        int w = words.Sum(c => s_letters[c][0].Length + 1) + 1, h = 7;
        var px = new uint[w * h];
        for (int pass = 0; pass < 2; pass++)
            for (int n = 0, left = 1; n < words.Length; left += s_letters[words[n++]][0].Length + 1)
                for (int y = 0; y < 5; y++)
                    for (int x = 0; x < s_letters[words[n]][y].Length; x++)
                    {
                        if (s_letters[words[n]][y][x] != '#')
                            continue;
                        int at = (y + 1) * w + left + x;
                        if (pass == 1)
                            px[at] = 0xfff8f8f8;
                        else
                            foreach (int d in new[] { -w - 1, -w, -w + 1, -1, 1, w - 1, w, w + 1 })
                                px[at + d] = 0xff101010;
                    }
        return new ModImage(w, h, px);
    }

    private static ModImage Drawn(string[] rows, Func<char, uint> color)
    {
        var px = new uint[16 * 16];
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                px[y * 16 + x] = color(rows[y][x]);
        return new ModImage(16, 16, px);
    }

    private static readonly Dictionary<uint, ModImage> s_clocks = new();

    private static ModImage Clock(uint color) => s_clocks.TryGetValue(color, out var made) ? made : s_clocks[color] = Drawn(new[]
    {
        "......oooo......", ".....occcco.....", "......oooo......", "....oooccooo....", "...occcccccco...", "..occwwwwwwcco..",
        ".occwwwhwwwwcco.", ".ocwwwwhwwwwwco.", ".ocwwwwhwwwwwco.", ".ocwwwwhhhhwwco.", ".ocwwwwwwwwwwco.", ".occwwwwwwwwcco.",
        "..occwwwwwwcco..", "...occcccccco...", "....oooooooo....", "................",
    }, c => c switch { 'o' => 0xff181818, 'c' => color, 'w' => 0xfff0f8f8, 'h' => 0xff303030, _ => 0 });

    private static ModImage s_star, s_nothing;

    private static ModImage Star => s_star ??= Drawn(new[]
    {
        ".......oo.......", "......oyyo......", "......oyyo......", ".....oylyyo.....", ".....oylyyo.....", "ooooooylyyoooooo",
        "oyyyyllyyyyyyydo", ".oyyllyyyyyyydo.", "..oyylyyyyyydo..", "...oyyyyyyydo...", "...oyyyyyyydo...", "..oyyyyyyyyydo..",
        "..oyyyydoyyydo..", ".oyyydo..oyyydo.", ".oydoo....ooydo.", ".ooo........ooo.",
    }, c => c switch { 'o' => 0xff103050, 'y' => 0xff30d0f8, 'l' => 0xffb0f8f8, 'd' => 0xff0890d8, _ => 0 });

    private static ModImage Nothing => s_nothing ??= Drawn(new[]
    {
        "................", "..oo........oo..", ".oggo......oggo.", ".ogggo....ogggo.", "..ogggo..ogggo..", "...ogggoogggo...",
        "....oggggggo....", ".....oggggo.....", ".....oggggo.....", "....oggggggo....", "...ogggoogggo...", "..ogggo..ogggo..",
        ".ogggo....ogggo.", ".oggo......oggo.", "..oo........oo..", "................",
    }, c => c switch { 'o' => 0xff181818, 'g' => 0xffa0a0a0, _ => 0 });
}
