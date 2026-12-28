using System.Text.Json;
using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The five items a game file shows of its seed, chosen among the 32 of the ROMs: the arrows and A put one, B takes the last one
/// away (and leaves the screen once there is none), X keeps the five, as the button under the items does. None: those of the seed itself.
/// </summary>
internal sealed class StartItemsScreen : ModHdScreen
{
    private const int Count = 5, Columns = 8;

    private readonly Action<string> _done;
    private readonly List<int> _items = new();
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly Stops _stops = new();   // the buttons under the items
    private int _cursor;

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    public StartItemsScreen(string items, Action<string> done)
    {
        _done = done;
        if (items.Length > 0)
            _items.AddRange(JsonSerializer.Deserialize<int[]>(items).Take(Count).Select(i => Math.Clamp(i, 0, 31)));
    }

    public override void Update(UiInput input)
    {
        int was = _cursor;
        if (!_stops.Update(input, Age))
        {
            if (input.Left) _cursor = (_cursor + 31) % 32;
            if (input.Right) _cursor = (_cursor + 1) % 32;
            if (input.Up) _cursor = (_cursor + 32 - Columns) % 32;
            if (input.Down && _cursor + Columns >= 32) _stops.Enter(Stops.Down);
            else if (input.Down) _cursor += Columns;
            if (was != _cursor) Look.Moved();
            if (input.Confirm) Put(_cursor);
            if (input.Back && _items.Count > 0) Remove();
            else if (input.Back) Leave();
        }
        if (input.PageDown) Keep();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Put(int item)
    {
        _cursor = item;
        if (_items.Count == Count)
        {
            Look.Refused();
            return;
        }
        _items.Add(item);
        Look.Moved();
    }

    private void Remove()
    {
        if (_items.Count > 0)
            _items.RemoveAt(_items.Count - 1);
        Look.Refused();
    }

    private void Leave()
    {
        Look.Refused();
        Close();
        if (_items.Count == 0)
            _done("");
    }

    private void Keep()
    {
        if (_items.Count is not (0 or Count))
        {
            Look.Refused();
            return;
        }
        Look.Chosen();
        Close();
        _done(_items.Count == 0 ? "" : JsonSerializer.Serialize(_items));
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        bool phone = Phone.Is(p), ready = _items.Count is 0 or Count;
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M, gap = (phone ? 6 : 8) * S;
        float y = phone ? Phone.Header(p, "File Select Items", "", _clicks, Leave) : Look.Header(p, "File Select Items", "ALttPR");
        string said = _items.Count == 0 ? "None chosen: the seed's own." : ready ? "Five items: the game file shows them." : $"Choose {Count - _items.Count} more.";
        float slot = (phone ? 46 : 72) * S, x = M + (W - Count * slot - (Count - 1) * gap) / 2;
        for (int i = 0; i < Count; i++)
        {
            var r = new Rectangle((int)(x + i * (slot + gap)), (int)y, (int)slot, (int)slot);
            p.Fill(r, i == _items.Count ? UiTheme.RowSel : Color.Black);
            p.Frame(r, i == _items.Count ? UiTheme.Gold : UiTheme.PanelLine, Look.Line(p));
            if (i < _items.Count)
                Pictures.Item(p, r, CodeIcons.OfRom(_items[i]));
        }
        y += slot + 10 * S;
        if (!phone)
        {
            p.TextCentered(said, p.Width / 2f, y, ready ? UiTheme.Ok : Look.Soft);
            y += p.LineHeight(UiTextSize.Normal) + 14 * S;
        }
        float foot = phone ? Phone.FootTop(p) - 4 * S : Look.KeysTop(p) - 30 * S - Look.ButtonHeight(p);
        int rows = 32 / Columns;
        float cellH = (foot - y - (rows - 1) * gap) / rows, cellW = Math.Min((W - (Columns - 1) * gap) / Columns, cellH * 1.6f);
        x = M + (W - Columns * cellW - (Columns - 1) * gap) / 2;
        for (int i = 0; i < 32; i++)
        {
            var r = new Rectangle((int)(x + i % Columns * (cellW + gap)), (int)(y + i / Columns * (cellH + gap)), (int)cellW, (int)cellH);
            bool on = i == _cursor && !p.Touching;
            p.Fill(r, on ? UiTheme.RowSel : Color.Black);
            Pictures.Item(p, r, CodeIcons.OfRom(i));
            if (on && !_stops.On)
                p.Ringed(r);
            int k = i;
            _clicks.Add((r, () => Put(k)));
        }
        _stops.OwnAt(new Rectangle((int)x, (int)y, (int)(Columns * (cellW + gap) - gap), (int)(rows * (cellH + gap) - gap)));
        var buttons = new Press[]
        {
            new("Keep them", ready ? Look.Kind.Main : Look.Kind.Off, Keep, "PageDown"), new("Remove the last", _items.Count > 0 ? Look.Kind.Plain : Look.Kind.Off, Remove),
        };
        if (phone)
            Phone.Foot(p, said, ready ? UiTheme.Ok : Look.Soft, _clicks, _stops, buttons);
        else
            Look.Buttons(p, M, foot + 12 * S, Look.ButtonHeight(p), W, _clicks, _stops, buttons);
        Look.Keys(p, _stops.On ? _stops.Keys : new[] { (new[] { "Cross" }, "Item"), (new[] { "Confirm" }, "Add"), (new[] { "Back" }, _items.Count == 0 ? "Back" : "Remove"), (new[] { "PageDown" }, "Keep them") });
    }
}

/// <summary>The game's pictures on the mod's screens: whole pixels, as big as their place lets them be.</summary>
internal static class Pictures
{
    public static void Item(UiPainter p, Rectangle r, ModImage picture, float part = 0.8f)
    {
        if (picture == null)
            return;
        float room = Math.Min(r.Width, r.Height) * part;
        int side = room >= 16 ? 16 * (int)(room / 16) : (int)room;
        p.Image(picture, 0, new Rectangle(r.X + (r.Width - side) / 2, r.Y + (r.Height - side) / 2, side, side));
    }
}
