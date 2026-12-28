using Microsoft.Xna.Framework;
using Randomizer.Gen;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Entering a code of items: the items of the settings, then the seven of the seed; or the seven alone, for the settings
/// already chosen. What is entered is read as it comes, and said (whose settings they are, how many items are left).
/// Controller: the arrows move on the 32 items, A puts one, B takes the last one away (with none, it leaves), X uses the
/// code, as its button under the items does. On a phone the items are touched, and Back leaves everything as it was.
/// </summary>
internal sealed class CodeScreen : ModHdScreen
{
    private const int Columns = 8, Slots = 18, Most = 126;

    private readonly OptionList _for;           // the settings already chosen are of this list (null: none is)
    private readonly Action<OptionList, OptionSet, int[]> _done;
    private readonly List<int> _code = new();
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly Stops _stops = new();      // the buttons under the items
    private int _cursor;
    private bool _refused;                      // the code asked for is none: said in red until it changes

    /// <param name="done">Given what the code holds: the settings with their list (null: the code is of a seed alone), and
    /// the seed's own code (null: the code is of settings alone).</param>
    public CodeScreen(OptionList chosen, Action<OptionList, OptionSet, int[]> done) => (_for, _done) = (chosen, done);

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    // ---- what the code is so far
    private (OptionList List, OptionSet Settings, int[] Seed)? Read()
    {
        int n = _code.Count;
        if (n > SeedCode.Length && SettingsCode.Read(_code.Take(n - SeedCode.Length).ToArray()) is var (list, settings))
            return (list, settings, _code.Skip(n - SeedCode.Length).ToArray());
        if (n == SeedCode.Length && _for != null)
            return (null, null, _code.ToArray());
        return SettingsCode.Read(_code) is var (l, s) ? (l, s, null) : null;
    }

    // Whose settings the code starts with, as its first item says, and how many items it has in all (null: it depends).
    private (OptionList List, int? Length) Started => _code.Count == 0 || Array.Find(OptionLists.All, l => l.CodeId == _code[0]) is not { } list ? (null, null)
        : (list, SettingsCode.Length(list) + SeedCode.Length);

    private string Said
    {
        get
        {
            int n = _code.Count;
            var (list, length) = Started;
            if (_refused)
                return n < SeedCode.Length ? $"A code has at least {SeedCode.Length} items."
                    : n == SeedCode.Length && _for == null ? "These seven items are only the seed's: choose the randomizer and the settings first."
                    : "This is not a code: one of its items is wrong or missing.";
            if (n == 0)
                return _for == null ? "The items of the settings first, then the seven of the seed." : "The items of the settings, then the seven of the seed. Or these seven alone.";
            if (Read() is var (whose, _, seed))
                return seed == null ? $"{whose.Name}'s settings. The seven items of the seed can follow."
                    : whose == null ? "A seed's code: the settings stay as they are." : $"{whose.Name}'s settings and the seed: the code is complete.";
            return list == null ? _for == null ? "No randomizer's settings start with this item." : $"A seed's code: {Left(SeedCode.Length - n)}"
                : length is int all ? n <= all ? $"{list.Name}'s settings and the seed: {Left(all - n)}" : "Too many items."
                : $"{list.Name}'s settings: keep going.";
        }
    }

    private static string Left(int n) => n < 0 ? "too many items." : n == 1 ? "1 item left." : $"{n} items left.";

    // ---- input
    public override void Update(UiInput input)
    {
        int column = _cursor % Columns;
        if (!_stops.Update(input, Age))
        {
            if (input.Left) Move(column == 0 ? Columns - 1 : -1);
            if (input.Right) Move(column == Columns - 1 ? 1 - Columns : 1);
            if (input.Up) Move(-Columns);
            if (input.Down && _cursor + Columns >= 32) _stops.Enter(Stops.Down);
            else if (input.Down) Move(Columns);
            if (input.Confirm) Put(_cursor);
            if (input.Back)
            {
                if (_code.Count == 0) Leave(); else Remove();
            }
        }
        if (input.PageDown) Use();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Move(int by)
    {
        _cursor = (_cursor + by + 32) % 32;
        Look.Moved();
    }

    private void Put(int item)
    {
        _cursor = item;
        if (_code.Count >= Most)
        {
            Look.Refused();
            return;
        }
        _code.Add(item);
        _refused = false;
        Look.Chosen();
    }

    private void Remove()
    {
        if (_code.Count > 0)
            _code.RemoveAt(_code.Count - 1);
        _refused = false;
        Look.Refused();
    }

    private void Use()
    {
        if (Read() is not var (list, settings, seed))
        {
            _refused = true;
            Look.Refused();
            return;
        }
        Look.Chosen();
        Close();
        _done(list, settings, seed);
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    // ---- drawing
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M;
        float y = phone ? Phone.Header(p, "Enter a code", "", _clicks, Leave) : Look.Header(p, "Enter a code", SeedCode.Items[_cursor]);
        bool ready = Read() != null;

        // the code: a line of 18 places, more once they are full
        int places = Math.Max(_code.Count + 1, Started.Length ?? (_for != null && _code.Count <= SeedCode.Length && Started.List == null ? SeedCode.Length : 0));
        int lines = Math.Max(1, (places + Slots - 1) / Slots);
        float gap = (phone ? 5 : 7) * S, slot = Math.Min((W - (Slots - 1) * gap) / Slots, (lines == 1 ? 56 : lines == 2 ? 46 : 120f / lines) * S);
        for (int i = 0; i < places; i++)
        {
            var r = new Rectangle((int)(M + i % Slots * (slot + gap)), (int)(y + i / Slots * (slot + gap)), (int)slot, (int)slot);
            bool next = i == _code.Count;
            p.Fill(r, next ? UiTheme.RowSel : Color.Black);
            p.Frame(r, next ? UiTheme.Gold : UiTheme.PanelLine, Look.Line(p));
            if (i < _code.Count)
            {
                int inside = (int)(slot * 0.8f);
                p.Image(CodeIcons.Of(_code[i]), 0, new Rectangle(r.X + (r.Width - inside) / 2, r.Y + (r.Height - inside) / 2, inside, inside));
            }
        }
        y += lines * (slot + gap) + 4 * S;
        if (!phone)
            y += p.Paragraph(Said, M, y, W, _refused ? UiTheme.Bad : ready ? UiTheme.Ok : Look.Soft) + 12 * S;

        // the 32 items
        float foot = phone ? Phone.FootTop(p) - 4 * S : Look.KeysTop(p) - 16 * S - Look.ButtonHeight(p) - 14 * S;
        int rows = 32 / Columns;
        float cellH = (foot - y - (rows - 1) * gap) / rows, cellW = phone ? (W - (Columns - 1) * gap) / Columns : Math.Min((W - (Columns - 1) * gap) / Columns, cellH * 1.8f);
        float gx = M + (W - Columns * cellW - (Columns - 1) * gap) / 2, side = 16 * Math.Max(1, MathF.Floor(Math.Min(cellW, cellH) * 0.8f / 16));
        for (int v = 0; v < 32; v++)
        {
            var r = new Rectangle((int)(gx + v % Columns * (cellW + gap)), (int)(y + v / Columns * (cellH + gap)), (int)cellW, (int)cellH);
            bool on = v == _cursor && !p.Touching;
            p.Fill(r, on ? UiTheme.RowSel : Color.Black);
            p.Image(CodeIcons.Of(v), 0, new Rectangle((int)(r.X + (r.Width - side) / 2), (int)(r.Y + (r.Height - side) / 2), (int)side, (int)side));
            if (on && !_stops.On)
                p.Ringed(r);
            int k = v;
            _clicks.Add((r, () => Put(k)));
        }

        // what can be done with it
        _stops.OwnAt(new Rectangle((int)gx, (int)y, (int)(Columns * (cellW + gap) - gap), (int)(rows * (cellH + gap) - gap)));
        var buttons = new Press[]
        {
            new("Use the code", ready ? Look.Kind.Main : Look.Kind.Off, Use, "PageDown"), new("Remove the last", _code.Count > 0 ? Look.Kind.Plain : Look.Kind.Off, Remove),
        };
        if (phone)
            Phone.Foot(p, Said, _refused ? UiTheme.Bad : ready ? UiTheme.Ok : Look.Soft, _clicks, _stops, buttons);
        else
            Look.Buttons(p, M, foot + 14 * S, Look.ButtonHeight(p), W, _clicks, _stops, buttons);
        Look.Keys(p, _stops.On ? _stops.Keys : new[] { (new[] { "Cross" }, "Item"), (new[] { "Confirm" }, "Add"), (new[] { "Back" }, _code.Count == 0 ? "Back" : "Remove"), (new[] { "PageDown" }, "Use the code") });
    }
}
