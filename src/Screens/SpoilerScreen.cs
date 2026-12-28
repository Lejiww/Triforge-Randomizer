using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The spoiler of the seed a game file plays: where every item is, area by area, in two columns. Up / down scroll a
/// line, Y / X (page up / down) a page, B back. Opened from the seed list during a game, once Ganon is beaten or after
/// the player said so (for good: the file remembers it); and once for a seed made to show it only then.
/// </summary>
internal sealed class SpoilerScreen : ModHdScreen
{
    private readonly string _name;
    private readonly Action _then;
    private readonly List<(string Text, bool Header, string Item)> _lines = new();
    private int _top, _visible = 20;
    private float _lineH = 1, _dragged;

    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    public SpoilerScreen(string name, IEnumerable<(string Area, string Location, string Item)> spoiler, string note = null, Action then = null)
    {
        (_name, _then) = (note == null ? name : name + " - " + note, then);
        string area = null;
        foreach (var (a, location, item) in spoiler)
        {
            if (a != area)
            {
                area = a;
                _lines.Add((a, true, null));
            }
            _lines.Add((location, false, Seed.Pretty(item)));
        }
    }

    public override void Update(UiInput input)
    {
        int max = Math.Max(0, _lines.Count - _visible * 2);
        if (input.Up) _top = Math.Max(0, _top - 1);
        if (input.Down) _top = Math.Min(max, _top + 1);
        if (input.PageUp) _top = Math.Max(0, _top - _visible);
        if (input.PageDown) _top = Math.Min(max, _top + _visible);
        if (input.Drag != 0)   // the finger: a line at a time (the two columns follow each other)
        {
            _dragged += input.Drag;
            int lines = (int)(_dragged / _lineH);
            _dragged -= lines * _lineH;
            _top = Math.Clamp(_top - lines, 0, max);
        }
        if (input.Wheel != 0) _top = Math.Clamp(_top - input.Wheel * 3, 0, max);
        if (input.Back || input.Click && _clicks.Any(c => c.Rect.Contains(input.Mouse))) Leave();
    }

    private void Leave()
    {
        if (_then == null) Look.Refused(); else Look.Chosen();
        Close();
        _then?.Invoke();
    }

    public override void Draw(UiPainter p)
    {
        bool phone = Phone.Is(p);
        _clicks.Clear();
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p);
        float top = phone ? Phone.Header(p, "Spoiler", _name, _clicks, Leave) : Look.Header(p, "Spoiler", _name);
        var panel = new Rectangle((int)M, (int)top, (int)(p.Width - 2 * M), (int)((p.Touching ? p.Height - 12 * S : Look.KeysTop(p) - 14 * S) - top));
        p.Panel(panel);
        float lineH = p.LineHeight(UiTextSize.Small) + 2 * S, colW = (panel.Width - 60 * S) / 2;
        _lineH = lineH;
        _visible = Math.Max(1, (int)((panel.Height - 36 * S) / lineH));
        for (int col = 0; col < 2; col++)
            for (int i = 0; i < _visible; i++)
            {
                int n = _top + col * _visible + i;
                if (n >= _lines.Count)
                    break;
                var (text, header, item) = _lines[n];
                float x = panel.X + 24 * S + col * (colW + 12 * S), y = panel.Y + 18 * S + i * lineH;
                if (header)
                {
                    p.Text(text.ToUpperInvariant(), x, y, UiTheme.GoldDark, UiTextSize.Small);
                    continue;
                }
                float itemW = p.Measure(item, UiTextSize.Small).X;
                Look.OneLine(p, text, x + 12 * S, y, colW - itemW - 24 * S, UiTheme.Dim, UiTextSize.Small);
                p.TextRight(item, x + colW - 8 * S, y, UiTheme.Text, UiTextSize.Small);
            }
        Look.Keys(p, (new[] { "UpDown" }, "Scroll"), (new[] { "PageUp", "PageDown" }, "Page"), (new[] { "Back" }, _then == null ? "Back" : "Go on"));
    }
}
