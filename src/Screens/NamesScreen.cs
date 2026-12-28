using Microsoft.Xna.Framework;
using Randomizer.Options;
using Randomizer.Roms;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// One of Archipelago's settings that is a list, chosen name by name: the items or the locations by group, each on or off, or
/// how many of it. Controller: up / down move, L / R go from group to group, left / right change, A turns on or off, Y puts
/// back, X empties the list once the player has said yes, B goes back to the settings, where the list is kept as it was left.
/// </summary>
internal sealed class NamesScreen : ModHdScreen
{
    private readonly Option _list;
    private readonly string _was;
    private readonly Action<string> _done;
    private readonly OptionSet _names;
    private readonly IReadOnlyList<Option> _lines;
    private readonly string[] _groups;
    private readonly RowList _rows = new();
    private readonly NumberSteps _steps = new();
    private readonly Stops _stops = new();   // what empties the list and puts a name back, under it
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private ValuePicker _picker;
    private Question _question;
    private int _at;
    private bool _changed;

    /// <param name="done">Given the list as it is left.</param>
    public NamesScreen(Option list, string value, Action<string> done)
    {
        (_list, _was, _done) = (list, value, done);
        _names = NameLists.Read(list.Key, value);
        _lines = _names.Options;
        _groups = _lines.Select(l => l.Group).Distinct().ToArray();
        // (what is chosen first, when something is)
        _at = Math.Max(0, _lines.TakeWhile(l => _names[l.Key] == l.Default).Count() is var first && first < _lines.Count ? first : 0);
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private Option Now => _lines[_at];
    private int GroupAt => Array.IndexOf(_groups, Now.Group);
    private bool Chosen(Option line) => _names[line.Key] != line.Default;
    private int Count => _lines.Count(Chosen);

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
        if (input.PrevTab || input.Swipe > 0) ToGroup((GroupAt + _groups.Length - 1) % _groups.Length);
        if (input.NextTab || input.Swipe < 0) ToGroup((GroupAt + 1) % _groups.Length);
        if (!_stops.Update(input, Age))
        {
            if (input.Up) Go(_at - 1);
            if (input.Down) Go(_at + 1);
            if (input.Left || input.Right) Change(input.Right ? 1 : -1);
            if (input.Confirm) Enter();
            if (input.Back) Leave();
        }
        if (input.PageUp) Set(Now, Now.Default);
        if (input.PageDown) Empty();
        _rows.Update(input);
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Leave()
    {
        Look.Refused();
        Close();
        _done(_changed ? NameLists.Written(_list.Key, _names) : _was);
    }

    private void Go(int line)
    {
        if (line < 0 || line >= _lines.Count)
            _stops.Enter(line < 0 ? Stops.Up : Stops.Down);
        else
            _stops.Leave();
        if (line < 0 || line >= _lines.Count || line == _at)
            return;
        _at = line;
        _rows.Follow();
        Look.Moved();
    }

    private void ToGroup(int group)
    {
        _at = _lines.TakeWhile(l => l.Group != _groups[group]).Count();
        _rows.ShowGroup();
        Look.Moved();
    }

    private void Change(int by) => Set(Now, _steps.Next(Now, _names[Now.Key], by, Age));

    private void Set(Option line, string value)
    {
        if (_names[line.Key] == value)
            return;
        _names[line.Key] = value;
        _changed = true;
        Look.Moved();
    }

    private void Enter()
    {
        if (Now.Kind == OptionKind.Choice)
        {
            Set(Now, _names.On(Now.Key) ? "false" : "true");
            return;
        }
        Look.Chosen();
        var line = Now;
        _picker = new ValuePicker(line, _names[line.Key], v => Set(line, v));
    }

    private void Empty()
    {
        if (Count == 0)
        {
            Look.Refused();
            return;
        }
        Look.Chosen();
        _question = new Question("Empty the list?", $"{_list.Name}: {Chosen()}.", ("Keep", Look.Kind.Plain, null), ("Empty it", Look.Kind.Bad, () =>
        {
            foreach (var line in _lines.Where(Chosen).ToList())
                _names[line.Key] = line.Default;
            _changed = true;
        }));
    }

    // ---- drawing: every place measured from the window ---------------------------------------------------------------
    private string Chosen() => Count switch { 0 => "None", 1 => "1 chosen", var n => n + " chosen" };

    private (string, string)[] Words => _groups.Select(g => (g, _lines.Count(l => l.Group == g && Chosen(l)) is > 0 and var n ? n.ToString() : null)).ToArray();

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = (phone ? 10 : 14) * S;
        float y = phone ? Phone.Header(p, _list.Name, Chosen(), _clicks, Leave) : Look.Header(p, _list.Name, Chosen());
        float bottom = phone ? Phone.FootTop(p) : Look.BarTop(p) - 10 * S, groupsW = OptionRows.GroupsWidth(p, _groups), helpW = phone ? -gap : W * 0.31f;
        var groups = new Rectangle((int)M, (int)y, (int)groupsW, (int)(bottom - y));
        var rows = new Rectangle((int)(groups.Right + gap), (int)y, (int)(M + W - helpW - gap - groups.Right - gap), (int)(bottom - y));
        if (phone)
            OptionRows.PhoneGroups(p, groups, Words, GroupAt, _clicks, ToGroup);
        else
            OptionRows.Groups(p, groups, Words, GroupAt, _clicks, ToGroup);
        _rows.Draw(p, rows, _lines.Count, i => _lines[i].Group, _at, phone ? 58 * S : Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), (i, r) =>
            OptionRows.Row(p, r, rows, _lines[i], _names, i == _at, _stops, Chosen(_lines[i]), phone, _clicks, () => Go(i), Change, Enter, Picture(_lines[i])));
        var with = NameLists.With(_list.Key, Now.Key, _names).Where(g => g != Now.Key).ToArray();
        string already = with.Length == 0 ? null : $"Already chosen with {string.Join(", ", with)}.";
        _stops.OwnAt(rows);
        var buttons = new Press[]
        {
            new("Put back", Chosen(Now) ? Look.Kind.Plain : Look.Kind.Off, () => Set(Now, Now.Default), "PageUp"),
            new("Empty the list", Count > 0 ? Look.Kind.Plain : Look.Kind.Off, Empty, "PageDown"),
        };
        if (phone)
            Phone.Foot(p, already ?? _list.Help, Look.Soft, _clicks, _stops, buttons);
        else
        {
            var notes = new List<string>();
            if (already != null) notes.Add(already);
            if (_was.StartsWith('"') && !_changed) notes.Add("The seed draws this list. Choosing a name makes it yours.");
            OptionRows.Help(p, new Rectangle((int)(M + W - helpW), (int)y, (int)helpW, (int)(bottom - y)), Now.Key, Now.Help.Length > 0 ? Now.Help : _list.Help, new(), notes);
            float barY = Look.BarTop(p), barH = Look.BarHeight(p), left = Look.Buttons(p, M + W, barY, barH, W * 0.6f, _clicks, _stops, buttons, true) - 10 * S;
            var bar = new Rectangle((int)M, (int)barY, (int)(left - M), (int)barH);
            p.Panel(bar);
            string all = NameLists.Said(_list.Key, NameLists.Written(_list.Key, _names));
            Look.OneLine(p, all.Length == 0 ? "None chosen." : all, bar.X + 16 * S, bar.Y + (barH - p.LineHeight(UiTextSize.Normal)) / 2, bar.Width - 32 * S, all.Length == 0 ? UiTheme.Dim : UiTheme.Text);
        }
        Look.Keys(p, _stops.On ? _stops.Keys : new[] { (new[] { "UpDown" }, "Name"), (new[] { "LeftRight" }, "Value"), (new[] { "Confirm" }, Now.Kind == OptionKind.Choice ? "On / off" : "How many"), (new[] { "PrevTab", "NextTab" }, "Group"),
                  (new[] { "Back" }, "Back") });
        _picker?.Draw(p);
        _question?.Draw(p);
    }

    private static ModImage Picture(Option line) => RomItems.OfArchipelago(line.Key) is { } item ? ItemPictures.OnScreens(item) : null;
}
