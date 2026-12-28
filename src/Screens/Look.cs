using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// What the mod's screens are made of: the title, the sections, the randomizers' marks, the buttons, the codes, the line of
/// keys. Sizes are the design's (1280 x 720) times <see cref="UiPainter.S"/>; what holds text grows with it. A phone's own
/// header and foot are <see cref="Phone"/>'s.
/// </summary>
internal static class Look
{
    public static readonly Color DarkInk = new(0x1A, 0x13, 0x13);
    private static readonly Color kBad = new(0xF0, 0xA0, 0x8A), kSoft = new(0xD2, 0xCA, 0xBE);

    public static Color Soft => kSoft;
    public static int Line(UiPainter p) => Math.Max(1, (int)MathF.Round(2 * p.S));
    public static float Margin(UiPainter p) => 32 * p.S;

    /// <summary>The background, the screen's name on the left and what it is about on the right; returns where the screen
    /// goes on, from the top.</summary>
    public static float Header(UiPainter p, string title, string about)
    {
        float S = p.S, M = Margin(p), y = 16 * S;
        p.Background();
        float w = p.Text(title, M, y, UiTheme.Text, UiTextSize.Title), h = p.LineHeight(UiTextSize.Title);
        OneLineRight(p, about, p.Width - M, y + (h - p.LineHeight(UiTextSize.Normal)) / 2, p.Width - 2 * M - w - 24 * S, UiTheme.Dim);
        return y + h + 10 * S;
    }

    /// <summary>A line of keys at the screen's foot, each as the device in hand shows it ("Confirm", "Back", "UpDown"...).</summary>
    public static void Keys(UiPainter p, params (string[] Keys, string What)[] keys)
    {
        float x = Phone.Is(p) ? Phone.Margin(p) : Margin(p);
        KeysAt(p, x, KeysTop(p), p.Width - 2 * x, keys);
    }

    /// <summary>The same line anywhere (over a screen: what a list or a question over it is used with).</summary>
    public static void KeysAt(UiPainter p, float x, float y, float room, params (string[] Keys, string What)[] keys)
    {
        if (p.Touching)
            return;
        float S = p.S;
        // (closer to each other when they are many)
        float Width(float gap) => keys.Sum(k => k.Keys.Sum(g => p.Glyph(g, 0, 0, false) + 5 * S) + 3 * S + p.Measure(k.What, UiTextSize.Small).X + gap) - gap;
        float between = Width(26 * S) <= room ? 26 * S : 12 * S, words = keys.Sum(k => p.Measure(k.What, UiTextSize.Small).X);
        // (and their words smaller when that is not enough: large texts)
        float zoom = Math.Clamp(1 - (Width(between) - room) / Math.Max(1, words), 0.6f, 1);
        foreach (var (glyphs, what) in keys)
        {
            float from = x;
            foreach (var g in glyphs)
                x += p.Glyph(g, x, y) + 5 * S;
            x += 3 * S;
            bool on = glyphs.Length == 1 && p.HintArea(glyphs[0], from, y, x - from + p.Measure(what, UiTextSize.Small).X * zoom);
            x += p.Text(what, x, y + p.LineHeight(UiTextSize.Small) * (1 - zoom) / 2, on ? UiTheme.Text : UiTheme.Dim, UiTextSize.Small, zoom) + between;
        }
    }

    public static float KeysTop(UiPainter p) => p.Height - p.LineHeight(UiTextSize.Small) - 14 * p.S;

    /// <summary>A section's name and its line; returns its height.</summary>
    public static float Section(UiPainter p, string name, float x, float y, float w)
    {
        float S = p.S, h = SectionHeight(p), tw = p.Text(name, x, y + (h - 6 * S - p.LineHeight(UiTextSize.Large)) / 2, UiTheme.Section, UiTextSize.Large);
        p.Fill(new Rectangle((int)(x + tw + 12 * S), (int)(y + (h - 6 * S) / 2), (int)Math.Max(0, w - tw - 12 * S), Line(p)), UiTheme.SectionLine);
        return h;
    }

    public static float SectionHeight(UiPainter p) => p.LineHeight(UiTextSize.Large) + 10 * p.S;

    /// <summary>A list's row; under the cursor: brighter, with its bar on the left.</summary>
    public static void Row(UiPainter p, Rectangle r, bool on)
    {
        p.Fill(r, on ? UiTheme.RowSel : UiTheme.Row);
        if (on)
            p.Fill(new Rectangle(r.X, r.Y, Math.Max(2, (int)(4 * p.S)), r.Height), UiTheme.Gold);
    }

    // ---- the randomizers' marks
    private static Color ColorOf(OptionList list) => list == OptionLists.Alttpr ? new(0xF2, 0xC3, 0x68) : list == OptionLists.Archipelago ? new(0x8F, 0xC7, 0xB8) : new(0xC9, 0xC2, 0xB0);

    /// <summary>All the marks have the same width.</summary>
    public static float BadgeWidth(UiPainter p) => OptionLists.All.Max(l => p.Measure(l.Name, UiTextSize.Small).X) + 14 * p.S;
    public static float BadgeHeight(UiPainter p) => p.LineHeight(UiTextSize.Small) + 2 * p.S;

    /// <summary>The mark of the randomizer a seed is of; returns its width.</summary>
    public static float Badge(UiPainter p, OptionList list, float x, float y)
    {
        var r = new Rectangle((int)x, (int)y, (int)BadgeWidth(p), (int)BadgeHeight(p));
        p.Fill(r, ColorOf(list));
        p.TextCentered(list.Name, r.X + r.Width / 2f, r.Y + p.S, DarkInk, UiTextSize.Small);
        return r.Width;
    }

    // ---- lines that must fit: their letters a little smaller, then cut
    private const float Least = 0.72f;

    private static (string Text, float Zoom) Fitted(UiPainter p, string text, float room, UiTextSize size)
    {
        float zoom = Math.Clamp(room / Math.Max(1, p.Measure(text, size).X), Least, 1);
        return (p.Ellipsis(text, room / zoom, size), zoom);
    }

    /// <summary>Text from x, on the height <paramref name="middle"/>; returns its width.</summary>
    public static float Fit(UiPainter p, string text, float x, float middle, float room, Color ink, UiTextSize size = UiTextSize.Normal)
    {
        var (said, zoom) = Fitted(p, text, room, size);
        return p.Text(said, x, middle - p.LineHeight(size) * zoom / 2, ink, size, zoom);
    }

    /// <summary>The same, its line's top at y.</summary>
    public static float OneLine(UiPainter p, string text, float x, float y, float room, Color ink, UiTextSize size = UiTextSize.Normal) =>
        Fit(p, text, x, y + p.LineHeight(size) / 2, room, ink, size);

    /// <summary>The same, ending at x.</summary>
    public static void OneLineRight(UiPainter p, string text, float x, float y, float room, Color ink, UiTextSize size = UiTextSize.Normal)
    {
        var (said, zoom) = Fitted(p, text, room, size);
        float w = p.Measure(said, size).X * zoom;
        p.Text(said, x - w, y + p.LineHeight(size) * (1 - zoom) / 2, ink, size, zoom);
    }

    /// <summary>The same, centered on x.</summary>
    public static void Centered(UiPainter p, string text, float x, float middle, float room, Color ink, UiTextSize size = UiTextSize.Normal)
    {
        var (said, zoom) = Fitted(p, text, room, size);
        p.TextCentered(said, x, middle - p.LineHeight(size) * zoom / 2, ink, size, zoom);
    }

    // ---- buttons
    public enum Kind { Main, Plain, Bad, Off }

    /// <param name="key">The key that presses it from anywhere on the screen ("PageDown"...), its sign drawn before the label.</param>
    public static float ButtonWidth(UiPainter p, string label, string key = null) => p.Measure(label, UiTextSize.Normal).X + 34 * p.S + Sign(p, key);

    // the room of a key's sign and what is after it, 0 without one
    private static float Sign(UiPainter p, string key) => key != null && p.Glyph(key, 0, 0, false) is > 0 and var w ? w + 9 * p.S : 0;
    public static float ButtonHeight(UiPainter p) => p.Touching ? Phone.Finger * p.S : p.LineHeight(UiTextSize.Normal) + 20 * p.S;

    public static void Button(UiPainter p, Rectangle r, string label, Kind kind, bool focused, string key = null)
    {
        bool gold = kind == Kind.Main;
        p.Fill(r, gold ? UiTheme.Gold : focused ? UiTheme.RowSel : UiTheme.Row);
        var ink = gold ? DarkInk : kind == Kind.Bad ? kBad : kind == Kind.Off ? UiTheme.Faint : UiTheme.Text;
        float sign = Sign(p, key), room = r.Width - 12 * p.S - sign, wide = Math.Min(room, p.Measure(label, UiTextSize.Normal).X);
        if (sign > 0)
            p.Glyph(key, r.X + (r.Width - wide - sign) / 2, r.Y + (r.Height - p.LineHeight(UiTextSize.Small)) / 2);
        Centered(p, label, r.X + (r.Width + sign) / 2, r.Y + r.Height / 2f, room, ink);
        if (focused)
            p.Ringed(r);
    }

    /// <summary>Buttons one after the other from x (<paramref name="right"/>: from there to the left, the first one in the corner), each
    /// with the sign of its key, narrower when there is no room for all; returns where the last one ends.</summary>
    public static float Buttons(UiPainter p, float x, float y, float h, float room, List<(Rectangle, Action)> clicks, Stops stops, IReadOnlyList<Press> buttons, bool right = false)
    {
        float gap = 8 * p.S, wide = buttons.Sum(b => ButtonWidth(p, b.Label, b.Key)), part = Math.Min(1, (room - gap * (buttons.Count - 1)) / Math.Max(1, wide));
        foreach (var b in buttons)
        {
            float w = ButtonWidth(p, b.Label, b.Key) * part;
            var r = new Rectangle((int)(right ? x - w : x), (int)y, (int)w, (int)h);
            Button(p, r, b.Label, b.Kind, stops != null && stops.Add(r, b.Label, b.Act) && !p.Touching, b.Key);
            clicks.Add((r, b.Act));
            x = right ? r.X - gap : r.Right + gap;
        }
        return right ? x + gap : x - gap;
    }

    /// <summary>The bar over the line of keys, for a screen's buttons and a word beside them: as high as a row.</summary>
    public static float BarHeight(UiPainter p) => Math.Max(46 * p.S, p.LineHeight(UiTextSize.Normal) + 16 * p.S);
    public static float BarTop(UiPainter p) => KeysTop(p) - 12 * p.S - BarHeight(p);

    // ---- codes of items
    /// <summary>A code, each item in its black box, <paramref name="cut"/> items then a space (0: none); returns its width.</summary>
    public static float Code(UiPainter p, IReadOnlyList<int> code, float x, float y, float size, int cut = 0, bool rom = false)
    {
        float S = p.S, gap = Math.Max(1, MathF.Round(size * 0.12f)), at = x;
        for (int i = 0; i < code.Count; i++)
        {
            if (i == cut && i > 0)
                at += size * 0.4f;
            var r = new Rectangle((int)at, (int)y, (int)size, (int)size);
            p.Fill(r, Color.Black);
            int inside = (int)(size * 0.86f);
            p.Image(rom ? CodeIcons.OfRom(code[i]) : CodeIcons.Of(code[i]), 0, new Rectangle(r.X + (r.Width - inside) / 2, r.Y + (r.Height - inside) / 2, inside, inside));
            at += size + gap;
        }
        return at - gap - x;
    }

    /// <summary>How wide a code is drawn.</summary>
    public static float CodeWidth(int count, float size, int cut = 0) => count * size + (count - 1) * Math.Max(1, MathF.Round(size * 0.12f)) + (cut > 0 && cut < count ? size * 0.4f : 0);

    /// <summary>A bar on the right of what scrolls; nothing when all of it shows.</summary>
    public static void Scrollbar(UiPainter p, Rectangle area, float at, float most)
    {
        if (most <= 0)
            return;
        int w = Math.Max(3, (int)(4 * p.S)), h = Math.Max((int)(24 * p.S), (int)(area.Height * area.Height / (area.Height + most)));
        p.Fill(new Rectangle(area.Right, area.Y, w, area.Height), UiTheme.ScrollTrack);
        p.Fill(new Rectangle(area.Right, area.Y + (int)((area.Height - h) * Math.Clamp(at / most, 0, 1)), w, h), UiTheme.Scroll);
    }

    /// <summary>A small triangle pointing down (more under this).</summary>
    public static void Down(UiPainter p, float cx, float cy, Color c)
    {
        int n = Math.Max(3, (int)(6 * p.S));
        for (int i = 0; i < n; i++)
            p.Fill(new Rectangle((int)(cx - (n - i)), (int)(cy - n / 2f) + i, 2 * (n - i), 1), c);
    }

    public static void Moved() => Game.Sound.PlayEffect(SoundEffect.MenuCursor);
    public static void Chosen() => Game.Sound.PlayEffect(SoundEffect.SwordShine);
    public static void Refused() => Game.Sound.PlayEffect(SoundEffect.Error);
}
