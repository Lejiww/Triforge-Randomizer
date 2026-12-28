using System.Globalization;
using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// alttpr.com's Customizer: what lies in each place, region by region, then in five more tabs what Link starts with, how many
/// of each item, the prizes the enemies leave, the glitches and the rules. Controller: L / R go from tab to tab, up / down
/// move, left / right change a value (among the places: another region), A opens the items or all the values, Y puts it back,
/// X makes the seed, B goes back to the settings: what was changed stays. A phone has the items on the whole screen.
/// </summary>
internal sealed class CustomizerScreen : ModHdScreen
{
    private const string PlacesTab = "Places", Everything = "Everything";
    private static readonly string[] kTabs = { PlacesTab, CustomSeed.Start, CustomSeed.Pool, CustomSeed.Packs, CustomSeed.Glitches, CustomSeed.Rules };

    // A line: a place, a setting, or the one that puts everything back.
    private sealed record Line(string Group, CustomSeed.Place Place = null, Option Option = null);

    private static readonly Dictionary<string, Line[]> s_lines = kTabs.ToDictionary(t => t, LinesOf);

    private readonly OptionSet _settings;      // (of the seed, with those of this screen among them)
    private readonly string _makeLabel;
    private readonly Action<string, bool> _done;
    private CustomSeed _custom;
    private string _tab = PlacesTab;
    private readonly Dictionary<string, int> _was = new();   // where the cursor was in each tab
    private int _at;
    private readonly RowList _rows = new();
    private readonly NumberSteps _steps = new();
    private readonly Stops _stops = new();   // what makes the seed, and what puts the line back, under the list
    private ItemGrid _grid;
    private bool _choosing;                    // the cursor is in the items
    private ValuePicker _picker;
    private Question _question;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();

    /// <param name="settings">The seed's, its Customizer's included.</param>
    /// <param name="done">Given what the Customizer is left with, and whether the seed is to be made.</param>
    public CustomizerScreen(OptionSet settings, string makeLabel, Action<string, bool> done)
    {
        (_settings, _makeLabel, _done) = (settings, makeLabel, done);
        _custom = CustomSeed.Read(settings["customizer"]);
        Went();
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private static Line[] LinesOf(string tab)
    {
        var lines = tab == PlacesTab ? CustomSeed.Places.Select(p => new Line(p.Region, p)) : CustomSeed.Options.Where(o => o.Tab == tab).Select(o => new Line(o.Group, Option: o));
        // (a group's lines together, the groups in the order they come)
        var groups = lines.GroupBy(l => l.Group).SelectMany(g => g);
        return (tab == CustomSeed.Rules ? groups.Append(new Line(Everything)) : groups).ToArray();
    }

    private Line[] Lines => s_lines[_tab];
    private Line Now => Lines[_at];
    private string[] Groups => Lines.Select(l => l.Group).Distinct().ToArray();
    private int GroupAt => Array.IndexOf(Groups, Now.Group);

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_question != null)
        {
            if (_question.Update(input))
                _question = null;
            return;
        }
        if (_picker != null)
        {
            if (_picker.Update(input))
                _picker = null;
            return;
        }
        if (_choosing)
        {
            if (input.Back) { Look.Refused(); _choosing = false; }
            else if (input.Confirm) Take(_grid.Now);
            else _grid.Update(input);
        }
        else
        {
            if (input.PrevTab || input.Swipe > 0) Tab(-1);
            if (input.NextTab || input.Swipe < 0) Tab(1);
            bool own = !_stops.Update(input, Age);
            if (own)
            {
                if (input.Up) Move(-1);
                if (input.Down) Move(1);
                if (input.Left || input.Right) Change(input.Right ? 1 : -1);
                if (input.Confirm) Enter();
            }
            if (input.PageUp) PutBack();
            if (input.PageDown) Leave(true);
            else if (input.Back && own) Leave(false);
            _rows.Update(input);
        }
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Leave(bool make)
    {
        if (make) Look.Chosen(); else Look.Refused();
        Close();
        _done(_custom.Written(), make);
    }

    private void Tab(int by) => ToTab(kTabs[(Array.IndexOf(kTabs, _tab) + by + kTabs.Length) % kTabs.Length]);

    private void ToTab(string tab)
    {
        _was[_tab] = _at;
        (_tab, _at) = (tab, _was.GetValueOrDefault(tab));
        Went();
        Look.Moved();
    }

    // The cursor is on another line.
    private void Went()
    {
        _rows.Follow();
        _stops.Leave();
        _choosing = false;
        if (Now.Place is { } place)
            _grid = new ItemGrid(place, _custom.At(place.Name));
    }

    private void Move(int by)
    {
        if (_at + by >= 0 && _at + by < Lines.Length)
            Go(_at + by);
        else
            _stops.Enter(by < 0 ? Stops.Up : Stops.Down);
    }

    private void Go(int line)
    {
        if (line < 0 || line >= Lines.Length || line == _at)
            return;
        _at = line;
        Went();
        Look.Moved();
    }

    private void ToGroup(int group)
    {
        _at = Array.FindIndex(Lines, l => l.Group == Groups[group]);
        Went();
        _rows.ShowGroup();
        Look.Moved();
    }

    private void Change(int by)
    {
        if (Now.Option is { } option)
            Set(option, _steps.Next(option, _custom[option.Key], by, Age));
        else if (Now.Place != null)
            ToGroup((GroupAt + by + Groups.Length) % Groups.Length);
    }

    private void Set(Option option, string value)
    {
        if (_custom[option.Key] == value)
            return;
        _custom.Set(option.Key, value);
        Look.Moved();
    }

    private void Enter()
    {
        Look.Chosen();
        if (Now.Place != null)
            _choosing = true;
        else if (Now.Option is not { } option)
            _question = new Question("Put everything back?", "The places, what Link starts with, the items, the prizes, the glitches and the rules: all as before the Customizer.",
                ("Keep", Look.Kind.Plain, null), ("Put back", Look.Kind.Bad, () => _custom = new CustomSeed()));
        else if (option.Kind == OptionKind.Range && (long)option.Max - option.Min > 1000)
            Game.Ui.Screens.Open(new NameScreen(option.Name, _custom[option.Key], said =>
                Set(option, long.TryParse(said, CultureInfo.InvariantCulture, out long n) ? Math.Clamp(n, option.Min, option.Max).ToString(CultureInfo.InvariantCulture) : option.Default), 10, "Keep it", true, true));
        else
            _picker = new ValuePicker(option, _custom[option.Key], v => Set(option, v));
    }

    private void PutBack()
    {
        if (Now.Place is { } place)
            Take(CustomSeed.Random);
        else if (Now.Option is { } option)
            Set(option, option.Default);
        else
            Enter();
    }

    private void Take(string item)
    {
        if (item == CustomSeed.Random) Look.Moved(); else Look.Chosen();
        _custom.Put(Now.Place.Name, item);
        Went();
    }

    // ---- what is to be known of it all ---------------------------------------------------------------------------------
    private (string Text, Color Ink)? Said
    {
        get
        {
            if (_tab == CustomSeed.Packs)
            {
                var (put, drawn) = _custom.DropsCount;
                int left = CustomSeed.DropCount - put - drawn;
                return ($"{put + drawn} of {CustomSeed.DropCount} prizes" + (left > 0 ? $": {left} too few" : ""), left > 0 ? UiTheme.Bad : UiTheme.Ok);
            }
            var (placed, atRandom) = _custom.ItemCount;
            int empty = CustomSeed.PlaceCount - placed - atRandom, asked = _custom["settings.item.Goal.Required"] is { Length: > 0 } n ? int.Parse(n) : 0;
            if (!_custom.IsEmpty && _settings["goal"] is "triforce-hunt" or "ganonhunt")
            {
                int pieces = _custom.Values.Number("items.TriforcePiece") + CustomSeed.Places.Count(p => _custom.At(p.Name) == "TriforcePiece");
                if (asked == 0)
                    return ("This goal needs a number of Triforce pieces: choose it under Rules.", UiTheme.Bad);
                if (pieces < asked)
                    return ($"There {(pieces == 1 ? "is only 1 Triforce piece" : $"are only {pieces} Triforce pieces")}, and {asked} must be found.", UiTheme.Bad);
            }
            if (_tab != CustomSeed.Pool && empty >= 0)
                return null;
            return empty < 0 ? ($"{-empty} {(empty == -1 ? "item" : "items")} too many for the {CustomSeed.PlaceCount} places.", UiTheme.Bad)
                : ($"{CustomSeed.PlaceCount - empty} of {CustomSeed.PlaceCount} items" + (empty > 0 ? $", {empty} {(empty == 1 ? "place" : "places")} empty" : ""), empty > 0 ? UiTheme.Gold : UiTheme.Ok);
        }
    }

    private string Note => Now.Place?.Holds switch
    {
        CustomSeed.Holds.Item => "Places left on Random are filled by the randomizer. If the game cannot be won, no seed is made and the screen says why.",
        CustomSeed.Holds.Prize => "There is one of each: a prize put here leaves the dungeon it was in. With None, the dungeon keeps the prize of the original game.",
        CustomSeed.Holds.Medallion => "The medallion that opens the dungeon.",
        CustomSeed.Holds.Bottle => "What the fairy puts in an empty bottle thrown to her.",
        _ => "",
    };

    // ---- drawing: every place measured from the window ---------------------------------------------------------------
    private Press[] Buttons => new Press[]
    {
        new(_makeLabel, Look.Kind.Main, () => Leave(true), "PageDown"),
        new(Now.Place != null ? "Back to random" : "Put back", Now.Place == null && Now.Option == null || Changed(Now) ? Look.Kind.Plain : Look.Kind.Off, PutBack, "PageUp"),
    };

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        if (Phone.Is(p))
            DrawPhone(p);
        else
            DrawWide(p);
        _picker?.Draw(p);
        _question?.Draw(p);
    }

    private (string[], string)[] Keys
    {
        get
        {
            if (_choosing)
                return new[] { (new[] { "Cross" }, "Item"), (new[] { "Confirm" }, "Put it there"), (new[] { "PrevTab", "NextTab" }, "Kind"), (new[] { "Back" }, "Back") };
            if (_stops.On)
                return _stops.Keys;
            var keys = new List<(string[], string)> { (new[] { "UpDown" }, Now.Place != null ? "Place" : "Setting") };
            if (Now.Place != null || Now.Option != null) keys.Add((new[] { "LeftRight" }, Now.Place != null ? "Region" : "Value"));
            keys.Add((new[] { "Confirm" }, Now.Place != null ? "Choose the item" : Now.Option == null ? "Put back" : "All values"));
            keys.Add((new[] { "PrevTab", "NextTab" }, "Page"));
            keys.Add((new[] { "Back" }, "Back"));
            return keys.ToArray();
        }
    }

    private bool Changed(Line line) => line.Place != null ? _custom.At(line.Place.Name) != CustomSeed.Random : line.Option != null && _custom[line.Option.Key] != line.Option.Default;

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p), W = p.Width - 2 * M, y = Look.Header(p, "Customizer", "ALttPR"), gap = 14 * S;
        y = DrawTabs(p, M, y, W) + 12 * S;
        float barY = Look.BarTop(p), barH = Look.BarHeight(p), bottom = barY - 10 * S, groupsW = OptionRows.GroupsWidth(p, Groups), helpW = W * 0.31f;
        var groups = new Rectangle((int)M, (int)y, (int)groupsW, (int)(bottom - y));
        var help = new Rectangle((int)(M + W - helpW), (int)y, (int)helpW, (int)(bottom - y));
        var rows = new Rectangle((int)(groups.Right + gap), (int)y, (int)(help.X - gap - groups.Right - gap), (int)(bottom - y));
        OptionRows.Groups(p, groups, Groups.Select(g => (g, Lines.Count(l => l.Group == g && Changed(l)) is > 0 and var n ? n.ToString() : null)).ToArray(), GroupAt, _clicks, ToGroup);
        _stops.OwnAt(rows);
        float left = Look.Buttons(p, M + W, barY, barH, W * 0.6f, _clicks, _stops, Buttons, true) - 10 * S;
        var bar = new Rectangle((int)M, (int)barY, (int)(left - M), (int)barH);
        p.Panel(bar);
        var (text, ink) = Said ?? (_custom.Changes switch { 0 => "Nothing changed.", 1 => "1 change.", var n => n + " changes." }, UiTheme.Dim);
        Look.OneLine(p, text, bar.X + 16 * S, bar.Y + (barH - p.LineHeight(UiTextSize.Normal)) / 2, bar.Width - 32 * S, ink);
        _rows.Draw(p, rows, Lines.Length, i => Lines[i].Group, _at, Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), (i, r) => DrawRow(p, r, rows, i, false));

        if (Now.Place != null)
        {
            p.Panel(help);
            float hy = OptionRows.Title(p, help, Now.Place.Label);
            p.Text(Now.Place.Holds == CustomSeed.Holds.Bottle ? "Choose what fills the bottle." : Now.Place.Holds == CustomSeed.Holds.Medallion ? "Choose the medallion." : "Choose what lies there.",
                   help.X + 20 * S, hy, UiTheme.HelpText, UiTextSize.Small);
            hy += p.LineHeight(UiTextSize.Small) + 10 * S;
            float noteH = p.Wrap(Note, help.Width - 54 * S, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small) + 20 * S;
            var grid = new Rectangle((int)(help.X + 20 * S), (int)hy, (int)(help.Width - 40 * S), (int)(help.Bottom - noteH - hy - 8 * S));
            float under = _grid.Draw(p, grid, _choosing, 6, _custom, _clicks, Take);
            OptionRows.Notes(p, help, under + 12 * S, new[] { Note });
        }
        else if (Now.Option is { } option)
        {
            var (values, notes) = OptionRows.About(option, _custom.Values, option.Default);
            OptionRows.Help(p, help, option.Name, option.Help, values, notes);
        }
        else
            OptionRows.Help(p, help, Everything, "Puts back all that the Customizer changes, on every page.", new(), new() { _custom.Changes is 1 ? "1 change so far." : _custom.Changes + " changes so far." });
        Look.Keys(p, Keys);
    }

    // The tabs between the two shoulders of the controller.
    private float DrawTabs(UiPainter p, float x, float y, float room)
    {
        float S = p.S, h = Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), gap = 4 * S;
        string placed = _custom.Placed == 0 ? "" : _custom.Placed + " set";
        float glyph = p.Touching ? 0 : p.Glyph("PrevTab", 0, 0, false) + 14 * S, all = 2 * glyph + (kTabs.Length - 1) * gap + kTabs.Sum(Width);
        float Width(string tab) => p.Measure(tab, UiTextSize.Normal).X + 36 * S + (tab == PlacesTab && placed.Length > 0 ? p.Measure(placed, UiTextSize.Small).X + 10 * S : 0);
        float tight = Math.Min(1, (room - 2 * glyph - (kTabs.Length - 1) * gap) / kTabs.Sum(Width));
        if (glyph > 0)
            p.Glyph("PrevTab", x, y + (h - p.LineHeight(UiTextSize.Normal)) / 2);
        x += glyph;
        foreach (var tab in kTabs)
        {
            var r = new Rectangle((int)x, (int)y, (int)(Width(tab) * tight), (int)h);
            bool on = tab == _tab;
            p.Fill(r, on ? UiTheme.CaseOn : UiTheme.Row);
            if (on)
                p.Fill(new Rectangle(r.X, r.Bottom - (int)(4 * S), r.Width, (int)(4 * S)), UiTheme.Gold);
            var size = tight < 1 ? UiTextSize.Small : UiTextSize.Normal;
            float count = tab == PlacesTab && placed.Length > 0 ? p.Measure(placed, UiTextSize.Small).X + 10 * S : 0;
            float tx = r.X + (r.Width - p.Measure(tab, size).X - count) / 2;
            p.Text(tab, tx, r.Y + (h - p.LineHeight(size)) / 2, on ? UiTheme.CaseOnText : Look.Soft, size);
            if (count > 0)
                p.TextRight(placed, tx + p.Measure(tab, size).X + count, r.Y + (h - p.LineHeight(UiTextSize.Small)) / 2, on ? UiTheme.CaseOnText : UiTheme.Dim, UiTextSize.Small);
            _clicks.Add((r, () => { if (tab != _tab) ToTab(tab); }));
            x = r.Right + gap;
        }
        if (glyph > 0)
            p.Glyph("NextTab", x + 10 * S, y + (h - p.LineHeight(UiTextSize.Normal)) / 2);
        return y + h;
    }

    // A phone: the tabs, the groups of the tab under them, the rows; the items over the whole screen.
    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M;
        if (_choosing)
        {
            float gy = Phone.Header(p, Now.Place.Label, CustomSeed.NameOf(_custom.At(Now.Place.Name)), _clicks, () => { Look.Refused(); _choosing = false; });
            _grid.Draw(p, new Rectangle((int)M, (int)gy, (int)W, (int)(p.Height - (p.Touching ? 12 : 44) * S - gy)), true, 12, _custom, _clicks, Take);
            Look.Keys(p, Keys);
            return;
        }
        float y = Phone.Header(p, "Customizer", _custom.Changes is 0 ? "" : _custom.Changes is 1 ? "1 change" : _custom.Changes + " changes", _clicks, () => Leave(false));
        y = OptionRows.PhoneTabs(p, y, kTabs, Array.IndexOf(kTabs, _tab), _clicks, g => ToTab(kTabs[g]));
        float groupsW = OptionRows.GroupsWidth(p, Groups);
        var rows = new Rectangle((int)(M + groupsW + 10 * S), (int)y, (int)(W - groupsW - 10 * S), (int)(Phone.FootTop(p) - y));
        OptionRows.PhoneGroups(p, new Rectangle((int)M, (int)y, (int)groupsW, rows.Height),
                               Groups.Select(g => (g, Lines.Count(l => l.Group == g && Changed(l)) is > 0 and var n ? n.ToString() : null)).ToArray(), GroupAt, _clicks, ToGroup);
        _rows.Draw(p, rows, Lines.Length, i => Lines[i].Group, _at, 58 * S, (i, r) => DrawRow(p, r, rows, i, true));
        var said = Said;
        string text = said is { } s && s.Ink != UiTheme.Ok ? s.Text : Now.Place != null ? "" : Now.Option?.Help ?? "";
        _stops.OwnAt(rows);
        Phone.Foot(p, text, said is { } t && t.Ink != UiTheme.Ok ? t.Ink : Look.Soft, _clicks, _stops, Buttons);
        Look.Keys(p, Keys);
    }

    private void DrawRow(UiPainter p, Rectangle r, Rectangle area, int at, bool phone)
    {
        var line = Lines[at];
        bool on = at == _at;
        float S = p.S;
        if (line.Option is { } option)
        {
            OptionRows.Row(p, r, area, option, _custom.Values, on, _stops, Changed(line), phone, _clicks, () => Go(at), Change, Enter,
                           option.Key.StartsWith("items.") ? ItemPictures.OnScreens(option.Key["items.".Length..]) : null);
            return;
        }
        Look.Row(p, r, on);
        void Click(Rectangle where, Action act) => _clicks.Add((Rectangle.Intersect(where, area), act));
        if (line.Place is not { } place)
        {
            OptionRows.Name(p, r, "Put everything back…", r.X + 22 * S, r.Right - 22 * S, UiTheme.Text, false);
            if (on && !p.Touching && !_stops.On)
                p.Ringed(r);
            Click(r, () => { Go(at); Enter(); });
            return;
        }
        float valueX = OptionRows.ValueX(r);
        OptionRows.Name(p, r, place.Label, r.X + 22 * S, valueX - 8 * S, UiTheme.Text, Changed(line));
        string item = _custom.At(place.Name), name = CustomSeed.NameOf(item);
        int edge = Look.Line(p);
        var cell = new Rectangle((int)valueX, r.Y + edge, r.Right - edge - (int)valueX, r.Height - 2 * edge);
        p.Fill(cell, on ? UiTheme.Gold : UiTheme.Value);
        float side = r.Height - 14 * S, x = cell.X + 12 * S;
        ItemGrid.Cell(p, new Rectangle((int)x, (int)(r.Y + (r.Height - side) / 2), (int)side, (int)side), item, on ? Color.Black : UiTheme.Value);
        x += side + 12 * S;
        var size = p.Measure(name, UiTextSize.Normal).X <= cell.Right - 10 * S - x ? UiTextSize.Normal : UiTextSize.Small;
        Look.OneLine(p, name, x, r.Y + (r.Height - p.LineHeight(size)) / 2, cell.Right - 10 * S - x, on ? Look.DarkInk : UiTheme.Text, size);
        if (on && !_choosing && !p.Touching && !_stops.On)
            p.Ringed(cell);
        Click(cell, () => { Go(at); Enter(); });
        Click(r, () => { Go(at); if (phone) Enter(); });
    }
}

/// <summary>What may lie in a place, by kind, one picture beside the other; the name of the one under the cursor above them.</summary>
internal sealed class ItemGrid
{
    private sealed record Kind(string Name, string[] Items);

    private readonly Kind[] _kinds;
    private readonly string _there;     // what lies there now
    private int _kind, _item, _columns = 6;
    private float _scroll;
    private bool _follow = true;

    public ItemGrid(CustomSeed.Place place, string there)
    {
        _there = there;
        var kinds = CustomSeed.For(place.Holds).GroupBy(i => i.Group).Select(g => new Kind(g.Key, g.Select(i => i.Key).ToArray())).ToArray();
        kinds[0] = kinds[0] with { Items = kinds[0].Items.Prepend(CustomSeed.Random).ToArray() };
        _kinds = kinds;
        _kind = Math.Max(0, Array.FindIndex(_kinds, k => k.Items.Contains(there)));
        _item = Math.Max(0, Array.IndexOf(_kinds[_kind].Items, there));
    }

    public string Now => _kinds[_kind].Items[_item];

    public void Update(UiInput input)
    {
        var was = (_kind, _item);
        int count = _kinds[_kind].Items.Length;
        if (input.Left && _item > 0) _item--;
        else if (input.Left && _kind > 0) _item = _kinds[--_kind].Items.Length - 1;
        if (input.Right && _item < count - 1) _item++;
        else if (input.Right && _kind < _kinds.Length - 1) (_kind, _item) = (_kind + 1, 0);
        if (input.Down) Row(1);
        if (input.Up) Row(-1);
        if (input.NextTab) (_kind, _item) = ((_kind + 1) % _kinds.Length, 0);
        if (input.PrevTab) (_kind, _item) = ((_kind + _kinds.Length - 1) % _kinds.Length, 0);
        if (was != (_kind, _item))
        {
            _follow = true;
            Look.Moved();
        }
        if (input.Wheel != 0 || input.Drag != 0)
        {
            _scroll -= input.Wheel * 40 + input.Drag;
            _follow = false;
        }
    }

    // A row up or down, into the next kind past the last one.
    private void Row(int by)
    {
        int column = _item % _columns, row = _item / _columns + by, rows = (_kinds[_kind].Items.Length + _columns - 1) / _columns;
        if (row < 0 || row >= rows)
        {
            if (_kind + by < 0 || _kind + by >= _kinds.Length)
                return;
            _kind += by;
            row = by > 0 ? 0 : (_kinds[_kind].Items.Length - 1) / _columns;
        }
        _item = Math.Min(row * _columns + column, _kinds[_kind].Items.Length - 1);
    }

    /// <summary>An item's picture in its square; "?" for one the seed draws. A dungeon's own says which.</summary>
    public static void Cell(UiPainter p, Rectangle r, string item, Color back)
    {
        p.Fill(r, item == CustomSeed.Random ? UiTheme.RowSel : back);
        if (item == CustomSeed.Random)
        {
            var size = r.Height > p.LineHeight(UiTextSize.Large) * 1.4f ? UiTextSize.Large : UiTextSize.Normal;
            p.TextCentered("?", r.Center.X, r.Y + (r.Height - p.LineHeight(size)) / 2, Look.Soft, size);
            return;
        }
        if (PictureOf(item) is { } picture)
            Pictures.Item(p, r, picture);
        else
            p.TextCentered("-", r.Center.X, r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2, UiTheme.Dim);
        if (Mark(item) is { } mark && r.Height >= p.LineHeight(UiTextSize.Small) * 1.7f)
        {
            float w = p.Measure(mark, UiTextSize.Small).X + 6 * p.S, h = p.LineHeight(UiTextSize.Small);
            p.Fill(new Rectangle((int)(r.Right - w), (int)(r.Bottom - h), (int)w, (int)h), new Color(0, 0, 0) * 0.75f);
            p.Text(mark, r.Right - w + 3 * p.S, r.Bottom - h, UiTheme.Text, UiTextSize.Small);
        }
    }

    private static ModImage PictureOf(string item) => item switch
    {
        "PendantOfCourage" => Game.Items.MenuIcon(MenuPicture.GreenPendant), "PendantOfPower" => Game.Items.MenuIcon(MenuPicture.BluePendant),
        "PendantOfWisdom" => Game.Items.MenuIcon(MenuPicture.RedPendant), "Crystal" => null, _ => ItemPictures.OnScreens(item),
    };

    private static readonly Dictionary<string, string> kDungeons = new()
    {
        ["H2"] = "HC", ["P1"] = "EP", ["P2"] = "DP", ["P3"] = "TH", ["A1"] = "AT", ["D1"] = "PD", ["D2"] = "SP", ["D3"] = "SW", ["D4"] = "TT", ["D5"] = "IP", ["D6"] = "MM", ["D7"] = "TR", ["A2"] = "GT",
    };

    // The dungeon of a key, a map or a compass; the number of a crystal.
    private static string Mark(string item) => item.StartsWith("Crystal") && item.Length == 8 ? item[7..]
        : item.Length > 2 && item[..^2] is "Key" or "BigKey" or "Map" or "Compass" ? kDungeons.GetValueOrDefault(item[^2..]) : null;

    /// <returns>Where it ends.</returns>
    public float Draw(UiPainter p, Rectangle area, bool choosing, int columns, CustomSeed custom, List<(Rectangle, Action)> clicks, Action<string> take)
    {
        float S = p.S, gap = 6 * S, small = p.LineHeight(UiTextSize.Small), head = small + 10 * S;
        _columns = columns;
        // the one under the cursor
        string now = Now, name = CustomSeed.NameOf(now);
        var ink = choosing ? UiTheme.Gold : UiTheme.Text;
        string left = custom.Values.Option("items." + now) != null ? $"{custom.Values.Number("items." + now)} in the pool" : "";
        float leftW = left.Length > 0 ? p.Measure(left, UiTextSize.Small).X + 10 * S : 0;
        var size = p.Measure(name, UiTextSize.Normal).X <= area.Width - leftW ? UiTextSize.Normal : UiTextSize.Small;
        Look.OneLine(p, name, area.X, area.Y + (p.LineHeight(UiTextSize.Normal) - p.LineHeight(size)) / 2, area.Width - leftW, ink, size);
        p.TextRight(left, area.Right, area.Y + (p.LineHeight(UiTextSize.Normal) - small) / 2, UiTheme.Dim, UiTextSize.Small);
        int taken = (int)(p.LineHeight(UiTextSize.Normal) + 10 * S);
        area = new Rectangle(area.X, area.Y + taken, area.Width - (int)(10 * S), Math.Max(1, area.Height - taken));

        float cell = Math.Min((area.Width - (columns - 1) * gap) / columns, Math.Max(p.Touching ? Phone.Finger * S : 0, 56 * S)), y = 0;
        float step = (area.Width - cell) / (columns - 1);
        bool names = _kinds.Length > 1;
        var tops = new float[_kinds.Length];
        for (int k = 0; k < _kinds.Length; k++)
        {
            y += names ? head : 0;
            tops[k] = y;
            y += (_kinds[k].Items.Length + columns - 1) / columns * (cell + gap) + (names ? 6 * S : 0);
        }
        float all = y - gap, most = Math.Max(0, all - area.Height), at = tops[_kind] + _item / columns * (cell + gap);
        if (_follow)
            _scroll = Math.Clamp(_scroll, at + cell - area.Height + 4 * S, at - (_item < columns && names ? head : 4 * S));
        _scroll = Math.Clamp(_scroll, 0, most);
        int around = (int)(4 * S);
        p.Clip(new Rectangle(area.X - around, area.Y - around, area.Width + 2 * around, area.Height + 2 * around));
        for (int k = 0; k < _kinds.Length; k++)
        {
            float ky = area.Y + tops[k] - _scroll;
            if (names && ky > area.Y - head && ky - head < area.Bottom)
                Look.Fit(p, _kinds[k].Name.ToUpperInvariant(), area.X, ky - small / 2 - 4 * S, area.Width, UiTheme.GoldDark, UiTextSize.Small);
            for (int i = 0; i < _kinds[k].Items.Length; i++)
            {
                var r = new Rectangle((int)(area.X + i % columns * step), (int)(ky + i / columns * (cell + gap)), (int)cell, (int)cell);
                if (r.Bottom < area.Y || r.Y > area.Bottom)
                    continue;
                string item = _kinds[k].Items[i];
                Cell(p, r, item, Color.Black);
                if (item == _there)
                    p.Frame(r, UiTheme.Gold, Look.Line(p));
                if (choosing && !p.Touching && k == _kind && i == _item)
                    p.Ringed(r);
                clicks.Add((Rectangle.Intersect(r, area), () => take(item)));
            }
        }
        p.Clip(null);
        Look.Scrollbar(p, area with { Width = area.Width + (int)(10 * S) }, _scroll, most);
        return area.Y + Math.Min(all, area.Height);
    }
}
