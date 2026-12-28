using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The rows of a settings' screen: scrolled by the pixel, their groups' names between them where all the groups follow each
/// other, the one under the cursor kept in sight (not while a finger scrolls).
/// </summary>
internal sealed class RowList
{
    private float _scroll;
    private bool _follow = true, _groupOnTop;

    /// <summary>The cursor moved: its row is shown.</summary>
    public void Follow() => (_follow, _groupOnTop) = (true, false);

    /// <summary>The cursor went to a group: its name is the first line.</summary>
    public void ShowGroup() => (_scroll, _groupOnTop) = (0, true);

    public void Update(UiInput input)
    {
        if (input.Wheel == 0 && input.Drag == 0)
            return;
        _scroll -= input.Wheel * 40 + input.Drag;
        _follow = _groupOnTop = false;
    }

    /// <param name="groups">The group of each row; null: no names between them.</param>
    public void Draw(UiPainter p, Rectangle area, int count, Func<int, string> groups, int at, float rowH, Action<int, Rectangle> row)
    {
        if (count == 0)
            return;
        float S = p.S, gap = 4 * S, head = groups != null ? Look.SectionHeight(p) : 0, y = 0;
        bool First(int i) => groups != null && (i == 0 || groups(i) != groups(i - 1));
        var tops = new float[count];
        for (int i = 0; i < count; i++)
        {
            if (First(i))
                y += head + (i > 0 ? 8 * S : 0);
            tops[i] = y;
            y += rowH + gap;
        }
        float most = Math.Max(0, y - gap - area.Height);
        if (_groupOnTop && at >= 0)
            _scroll = tops[at] - head;
        else if (_follow && at >= 0)
            _scroll = Math.Clamp(_scroll, tops[at] + rowH - area.Height, tops[at] - (First(at) ? head : 0));
        _scroll = Math.Clamp(_scroll, 0, most);

        int around = (int)(4 * S);
        int over = groups == null ? around : 0;   // (the first row's own frame)
        p.Clip(new Rectangle(area.X - around, area.Y - over, area.Width + 2 * around, area.Height + over + around));
        for (int i = 0; i < count; i++)
        {
            float ry = area.Y + tops[i] - _scroll;
            if (First(i) && ry > area.Y && ry - head < area.Bottom)
                Look.Section(p, groups(i), area.X, ry - head, area.Width);
            if (ry + rowH >= area.Y && ry <= area.Bottom)
                row(i, new Rectangle(area.X, (int)ry, area.Width, (int)rowH));
        }
        p.Clip(null);
        Look.Scrollbar(p, new Rectangle(area.X, area.Y, area.Width + around, area.Height), _scroll, most);
    }
}

/// <summary>The arrows held on a number that goes far: faster, by round steps.</summary>
internal sealed class NumberSteps
{
    private int _held;
    private double _heldAt;

    public string Next(Option option, string value, int by, double now)
    {
        if (option.Kind != OptionKind.Range || (long)option.Max - option.Min <= 40 * option.By)
            return option.Next(value, by * option.By);
        _held = now - _heldAt < 0.2 ? _held + 1 : 0;
        _heldAt = now;
        int step = (_held > 24 ? 10 : _held > 8 ? 5 : 1) * option.By;
        if (step > 1 && int.TryParse(value, out int n))
            by = (int)(((by > 0 ? Math.Floor(n / (double)step) + 1 : Math.Ceiling(n / (double)step) - 1) * step) - n);
        return option.Next(value, by);
    }
}

/// <summary>What the settings' screens draw the same: the groups, a setting's row, what it does.</summary>
internal static class OptionRows
{
    /// <summary>The width the groups' names ask for.</summary>
    public static float GroupsWidth(UiPainter p, IEnumerable<string> names) => Math.Max(200 * p.S, names.Max(g => p.Measure(g, UiTextSize.Normal).X) + 62 * p.S);

    /// <summary>The groups, all of them in sight, each with a word at its right (null: none).</summary>
    public static void Groups(UiPainter p, Rectangle area, IReadOnlyList<(string Name, string Word)> groups, int now, List<(Rectangle, Action)> clicks, Action<int> go)
    {
        float S = p.S, gh = Math.Min(Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 14 * S), (area.Height + 4 * S) / groups.Count - 4 * S);
        for (int g = 0; g < groups.Count; g++)
        {
            var r = new Rectangle(area.X, (int)(area.Y + g * (gh + 4 * S)), area.Width, (int)gh);
            bool on = g == now;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Y, (int)(4 * S), r.Height), UiTheme.Gold);
            var size = p.LineHeight(UiTextSize.Normal) <= gh ? UiTextSize.Normal : UiTextSize.Small;
            p.Text(groups[g].Name, r.X + (on ? 18 : 14) * S, r.Y + (gh - p.LineHeight(size)) / 2, on ? UiTheme.CaseOnText : Look.Soft, size);
            if (groups[g].Word != null)
                p.TextRight(groups[g].Word, r.Right - 14 * S, r.Y + (gh - p.LineHeight(UiTextSize.Small)) / 2, UiTheme.Dim, UiTextSize.Small);
            int k = g;
            clicks.Add((r, () => go(k)));
        }
    }

    /// <summary>The groups under a finger, more of them than the screen shows: moved so that the one chosen shows.</summary>
    public static void PhoneGroups(UiPainter p, Rectangle area, IReadOnlyList<(string Name, string Word)> groups, int now, List<(Rectangle, Action)> clicks, Action<int> go)
    {
        float each = (Phone.Finger + 4) * p.S, all = groups.Count * each, from = Math.Clamp(now * each + each / 2 - area.Height / 2f, 0, Math.Max(0, all - area.Height));
        var touched = new List<(Rectangle Rect, Action Click)>();
        p.Clip(area);
        Groups(p, new Rectangle(area.X, (int)(area.Y - from), area.Width, (int)all), groups, now, touched, go);
        p.Clip(null);
        clicks.AddRange(touched.Select(c => (Rectangle.Intersect(c.Rect, area), c.Click)));
    }

    /// <summary>The groups in tabs as wide as the screen, on a phone; returns where the screen goes on, from the top.</summary>
    public static float PhoneTabs(UiPainter p, float y, IReadOnlyList<string> names, int now, List<(Rectangle, Action)> clicks, Action<int> go)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, h = Phone.Finger * S, gap = 5 * S;
        var size = names.Sum(g => p.Measure(g, UiTextSize.Normal).X + 26 * S) <= W ? UiTextSize.Normal : UiTextSize.Small;
        // (many of them in large texts: their letters smaller)
        float zoom = Math.Clamp((W - names.Count * (gap + 8 * S)) / names.Sum(g => p.Measure(g, size).X), 0.6f, 1);
        float text = names.Sum(g => p.Measure(g, size).X * zoom), spare = Math.Max(0, (W - text - gap * (names.Count - 1)) / names.Count), x = M;
        for (int g = 0; g < names.Count; g++)
        {
            int right = g == names.Count - 1 ? (int)(M + W) : (int)(x + p.Measure(names[g], size).X * zoom + spare), k = g;
            var r = new Rectangle((int)x, (int)y, right - (int)x, (int)h);
            bool on = g == now;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            p.TextCentered(names[g], r.X + r.Width / 2f, r.Y + (h - p.LineHeight(size) * zoom) / 2, on ? UiTheme.CaseOnText : Look.Soft, size, zoom);
            clicks.Add((r, () => go(k)));
            x = r.Right + gap;
        }
        return y + h + 8 * S;
    }

    /// <summary>Where the values begin in a row.</summary>
    public static float ValueX(Rectangle r) => r.X + r.Width * 0.53f;

    /// <summary>A row's name on its left; a long one a little smaller, a longer one on two lines.</summary>
    public static void Name(UiPainter p, Rectangle r, string name, float x, float right, Color ink, bool marked)
    {
        float S = p.S, room = right - x;
        if (marked)
        {
            int m = (int)(8 * S);
            p.Fill(new Rectangle((int)(x - 6 * S) - m, r.Y + (r.Height - m) / 2, m, m), UiTheme.Gold);
        }
        if (p.Measure(name, UiTextSize.Normal).X * 0.75f <= room)
        {
            Look.Fit(p, name, x, r.Y + r.Height / 2f, room, ink);
            return;
        }
        float small = p.LineHeight(UiTextSize.Small), zoom = p.Measure(name, UiTextSize.Small).X <= room ? 1 : Math.Min(1, (r.Height - 4 * S) / (2 * small));
        var lines = p.Wrap(name, room / zoom, UiTextSize.Small, 2);
        for (int i = 0; i < lines.Count; i++)
            p.Text(lines[i], x, r.Y + r.Height / 2f + (i - lines.Count / 2f) * small * zoom, ink, UiTextSize.Small, zoom);
    }

    /// <summary>A setting: its name, its value between its arrows (on a phone: at the right, the whole row is touched).</summary>
    /// <param name="kept">The value kept whatever the player asked (a race's); null: theirs.</param>
    /// <param name="stops">The buttons beside the list: while the cursor is on one, the row keeps its color without its ring.</param>
    public static void Row(UiPainter p, Rectangle r, Rectangle area, Option option, OptionSet settings, bool on, Stops stops, bool marked, bool phone, List<(Rectangle, Action)> clicks,
        Action go, Action<int> change, Action enter, ModImage picture = null, string kept = null)
    {
        float S = p.S, valueX = ValueX(r);
        var ink = kept == null && settings.Counts(option.Key) ? UiTheme.Text : UiTheme.Dim;
        Look.Row(p, r, on);
        float nameX = r.X + (option.Under != null ? 44 : 22) * S;
        if (picture != null)
        {
            int image = Math.Min((int)(32 * S) / 16 * 16, r.Height - 8);
            Pictures.Item(p, new Rectangle((int)nameX, r.Y + (r.Height - image) / 2, image, image), picture, 1);
            nameX += image + 12 * S;
            if (marked)
                Name(p, r, "", r.X + 18 * S, valueX, ink, true);
        }
        string value = kept != null ? option.Show(kept) : settings.Show(option.Key);
        // (on a phone a short value leaves the name its room)
        float nameEnd = phone ? Math.Max(valueX - 8 * S, r.Right - 56 * S - p.Measure(value, UiTextSize.Normal).X) : valueX - 8 * S;
        Name(p, r, option.Name, nameX, nameEnd, ink, marked && picture == null);
        bool arrows = kept == null && (option.Kind is OptionKind.Choice or OptionKind.Range);
        float middle = r.Y + r.Height / 2f;
        void Click(Rectangle at, Action act) => clicks.Add((Rectangle.Intersect(at, area), act));
        if (phone)
        {
            if (kept == null)
                p.Triangle(new Vector2(r.Right - 22 * S, r.Y + r.Height / 2f), 1, 11 * S, on ? UiTheme.Gold : UiTheme.ArrowInk);
            Look.OneLineRight(p, value, r.Right - 40 * S, middle - p.LineHeight(UiTextSize.Normal) / 2, r.Right - 40 * S - valueX, on && kept == null ? UiTheme.Gold : ink);
            if (on && !p.Touching && stops is not { On: true })
                p.Ringed(r);
            Click(r, () => { go(); enter(); });
            return;
        }
        int edge = Look.Line(p);
        var cell = new Rectangle((int)valueX, r.Y + edge, r.Right - edge - (int)valueX, r.Height - 2 * edge);
        bool lit = on && kept == null;
        p.Fill(cell, lit ? UiTheme.Gold : UiTheme.Value);
        float side = 34 * S;
        if (arrows)
            foreach (int dir in new[] { -1, 1 })
            {
                bool there = option.Kind == OptionKind.Choice || option.Next(settings[option.Key], dir) != settings[option.Key];
                if (there)
                    p.Triangle(new Vector2(dir < 0 ? cell.X + side / 2 : cell.Right - side / 2, cell.Y + cell.Height / 2f), dir, 11 * S, lit ? Look.DarkInk : UiTheme.ArrowInk);
            }
        Look.Centered(p, value, cell.Center.X, middle, cell.Width - 2 * (arrows ? side : 8 * S), lit ? Look.DarkInk : ink);
        if (on && stops is not { On: true })
            p.Ringed(cell);
        if (arrows)
        {
            Click(new Rectangle(cell.X, cell.Y, (int)side, cell.Height), () => { go(); change(-1); });
            Click(new Rectangle(cell.Right - (int)side, cell.Y, (int)side, cell.Height), () => { go(); change(1); });
        }
        Click(cell, () => { go(); enter(); });
        Click(r, go);
    }

    /// <summary>What a setting's values do, and what else is to be known of it.</summary>
    public static (List<(string Name, string Help, bool On)> Values, List<string> Notes) About(Option o, OptionSet settings, string standard)
    {
        var values = new List<(string, string, bool)>();
        var notes = new List<string>();
        string now = settings[o.Key];
        if (o.Choices.Any(c => c.Help.Length > 0))
            values.AddRange(o.Choices.Select(c => (c.Name, c.Help, c.Key == now && !settings.IsDrawn(o.Key))));
        if (!settings.Counts(o.Key))
        {
            if (o.Unless != null && settings[o.Unless] != settings.Option(o.Unless).Default)
                notes.Add($"Not with the {settings.Option(o.Unless).Name}.");
            else
            {
                var under = settings.Option(o.Under);
                notes.Add(o.When.Length == 0 ? $"Has an effect only when {under.Name} is changed." : $"Has an effect only with {under.Name}: {string.Join(", ", o.When.Select(under.Show))}.");
            }
        }
        if (settings.Weights(o.Key) is { } weights)
            notes.Add("The seed draws it: " + string.Join(", ", weights.Select(w => $"{o.Show(w.Value)} {w.Weight}")) + ".");
        else if (settings.IsDrawn(o.Key) && o.Draws)
            notes.Add("Random: this seed draws the value itself.");
        if (o.Kind == OptionKind.Range && o.Max < 99999)
            notes.Add($"From {o.Min} to {o.Max}{o.Unit}.");
        if (o.Kind == OptionKind.List && o.Shown == null && !NameLists.Has(o.Key))
            notes.Add("Can only be changed in a settings file.");
        if (o.Kind == OptionKind.List && o.Shown == null && NameLists.Has(o.Key) && NameLists.Said(o.Key, now) is { Length: > 0 } names)
            notes.Add(names + ".");
        else if (o.Kind == OptionKind.Text && now.Length > 0)
            notes.Add(now);
        else if ((now != standard || settings.Weights(o.Key) != null) && o.Show(standard) != "Default")
            notes.Add($"Default: {o.Show(standard)}.");
        return (values, notes);
    }

    /// <summary>The panel of help: a title, a word on it, the values one under the other, the notes at the foot.</summary>
    /// <param name="picture">Draws a picture under the title in the place given, null: none.</param>
    public static void Help(UiPainter p, Rectangle panel, string title, string intro, List<(string Name, string Help, bool On)> values, List<string> notes, Action<Rectangle> picture = null)
    {
        float S = p.S, pad = 20 * S, x = panel.X + pad, w = panel.Width - 2 * pad, small = p.LineHeight(UiTextSize.Small), normal = p.LineHeight(UiTextSize.Normal);
        p.Panel(panel);
        float y = Title(p, panel, title);
        if (picture != null)
        {
            var at = new Rectangle((int)x, (int)y, (int)w, (int)Math.Min(150 * S, panel.Height * 0.3f));
            picture(at);
            y = at.Bottom + 12 * S;
        }
        y += p.Paragraph(intro, x, y, w, UiTheme.HelpText, UiTextSize.Small) + 10 * S;

        // the notes keep the bottom; the values have what is left, moved so that the one chosen shows
        float notesH = notes.Sum(n => p.Wrap(n, w - 14 * S, UiTextSize.Small).Count * small + 8 * S);
        float vw = w - 26 * S, all = 0, onY = 0, onH = 0;
        var heights = values.Select(v => normal + p.Wrap(v.Help, vw, UiTextSize.Small).Count(l => l.Length > 0) * small + 12 * S).ToArray();
        for (int i = 0; i < values.Count; i++)
        {
            if (values[i].On) (onY, onH) = (all, heights[i]);
            all += heights[i];
        }
        float room = panel.Bottom - 12 * S - notesH - y, shown = Math.Min(all, room), from = Math.Clamp(onY + onH / 2 - room / 2, 0, Math.Max(0, all - room));
        var area = new Rectangle(panel.X, (int)y, panel.Width, (int)Math.Max(0, shown));
        p.Clip(Rectangle.Intersect(area, panel));
        float vy = y - from;
        for (int i = 0; i < values.Count; i++)
        {
            var (name, help, on) = values[i];
            if (on)
            {
                p.Fill(new Rectangle((int)x, (int)vy, (int)w, (int)heights[i]), UiTheme.Row);
                p.Fill(new Rectangle((int)x, (int)vy, Math.Max(2, (int)(4 * S)), (int)heights[i]), UiTheme.Gold);
            }
            p.Text(name, x + 14 * S, vy + 5 * S, on ? UiTheme.Section : UiTheme.Text);
            p.Paragraph(help, x + 14 * S, vy + 5 * S + normal, vw, UiTheme.NoteBar, UiTextSize.Small);
            vy += heights[i];
        }
        p.Clip(null);
        if (all > room + 1)
            Look.Scrollbar(p, new Rectangle(area.X, area.Y, area.Width - (int)(8 * S), area.Height), from, all - room);
        Notes(p, panel, y + shown + 8 * S, notes);
    }

    /// <summary>A panel's title; returns where what follows begins.</summary>
    public static float Title(UiPainter p, Rectangle panel, string title)
    {
        float S = p.S, y = panel.Y + 14 * S;
        foreach (var line in p.Wrap(title, panel.Width - 40 * S, UiTextSize.Large, 2))
        {
            p.Text(line, panel.X + 20 * S, y, UiTheme.HelpTitle, UiTextSize.Large);
            y += p.LineHeight(UiTextSize.Large);
        }
        return y + 6 * S;
    }

    /// <summary>Notes, each with its bar.</summary>
    public static void Notes(UiPainter p, Rectangle panel, float y, IEnumerable<string> notes)
    {
        float S = p.S, x = panel.X + 20 * S, w = panel.Width - 40 * S;
        foreach (var note in notes)
        {
            float h = p.Wrap(note, w - 14 * S, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small);
            p.Fill(new Rectangle((int)x, (int)y, Look.Line(p), (int)h), UiTheme.NoteBar);
            p.Paragraph(note, x + 12 * S, y, w - 14 * S, UiTheme.HelpText, UiTextSize.Small);
            y += h + 8 * S;
        }
    }
}
