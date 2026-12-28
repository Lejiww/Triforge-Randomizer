using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// All the values of a setting, over the settings' screen: a named one in a list with what it does, a number between
/// its arrows (up and down ten times more). Confirm takes it, Y draws it or leaves it out, Back leaves the setting as it was.
/// </summary>
internal sealed class ValuePicker
{
    private readonly Option _option;
    private readonly Action<string> _done;
    private readonly (string Value, string Name, string Help)[] _values;   // (none: a number)
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly string _was;
    private string _number;
    private int _at;
    private float _scroll;
    private bool _follow = true, _over;

    public ValuePicker(Option option, string value, Action<string> done)
    {
        (_option, _was, _number, _done) = (option, value, value, done);
        _values = option.Choices.Select(c => (c.Key, c.Name, c.Help)).ToArray();
        if (_values.Length > 0 && option.Draws)
            _values = _values.Append((Option.Random, "Random", "The seed draws one of them.")).ToArray();
        _at = Math.Max(0, Array.FindIndex(_values, v => v.Value == value));
    }

    private bool Number => _values.Length == 0;

    /// <summary>True once it is over.</summary>
    public bool Update(UiInput input)
    {
        if (Number)
        {
            if (input.Left) Step(-1);
            if (input.Right) Step(1);
            if (input.Up) Step(10);
            if (input.Down) Step(-10);
            if (input.PageUp && Other is var (_, other)) { _number = other; Look.Moved(); }
        }
        else
        {
            int before = _at;
            if (input.Up) _at = Math.Max(0, _at - 1);
            if (input.Down) _at = Math.Min(_values.Length - 1, _at + 1);
            if (_at != before) { _follow = true; Look.Moved(); }
            if (input.Wheel != 0 || input.Drag != 0)
            {
                _scroll -= input.Wheel * 40 + input.Drag;
                _follow = false;
            }
        }
        if (input.Confirm) Take();
        if (input.Back) { Look.Refused(); _over = true; }
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
        return _over;
    }

    // What a number may also be: drawn by the seed, or none.
    private (string Label, string Value)? Other => _option.Draws ? ("Random", Option.Random) : _option.Unset != null ? (_option.Unset, "") : null;

    private void Step(int by)
    {
        _number = _option.Next(_number, by * _option.By);
        Look.Moved();
    }

    private void Take()
    {
        Look.Chosen();
        _done(Number ? _number : _values[_at].Value);
        _over = true;
    }

    public void Draw(UiPainter p)
    {
        _clicks.Clear();
        float S = p.S, bw = Math.Min(660 * S, p.Width - 60 * S), pad = 24 * S, w = bw - 2 * pad;
        p.Fill(new Rectangle(0, 0, p.Width, p.Height), new Color(0x15, 0x10, 0x0A) * 0.72f);
        float head = p.LineHeight(UiTextSize.Title) + 6 * S + p.Wrap(_option.Help, w, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small) + 14 * S;
        float gap = 4 * S, keysH = p.Touching ? 0 : p.LineHeight(UiTextSize.Small) + 18 * S, room = p.Height - 40 * S - head - keysH - 2 * pad;
        float lh = p.LineHeight(UiTextSize.Small), least = p.Touching ? Phone.Finger * S : 0;
        float Height(int i) => Math.Max(least, p.LineHeight(UiTextSize.Normal) + 16 * S + p.Wrap(_values[i].Help, w - 40 * S, UiTextSize.Small).Count(l => l.Length > 0) * lh);
        float all = Number ? Look.ButtonHeight(p) + 14 * S + Look.ButtonHeight(p) : Enumerable.Range(0, _values.Length).Sum(i => Height(i) + gap) - gap;
        float body = Math.Min(all, room);
        var box = new Rectangle((int)((p.Width - bw) / 2), (int)((p.Height - body - head - keysH - 2 * pad) / 2), (int)bw, (int)(body + head + keysH + 2 * pad));
        p.Fill(box, UiTheme.Panel);
        p.Frame(box, UiTheme.NoteBar, Look.Line(p));
        float x = box.X + pad, y = box.Y + pad;
        Look.OneLine(p, _option.Name, x, y, w, UiTheme.Section, UiTextSize.Title);
        p.Paragraph(_option.Help, x, y + p.LineHeight(UiTextSize.Title) + 6 * S, w, Look.Soft, UiTextSize.Small);
        y += head;
        if (Number)
            DrawNumber(p, x, y, w);
        else
        {
            var area = new Rectangle((int)x, (int)y, (int)w, (int)body);
            float at = Enumerable.Range(0, _at).Sum(i => Height(i) + gap);
            if (_follow)
                _scroll = Math.Clamp(_scroll, at + Height(_at) - body, at);
            _scroll = Math.Clamp(_scroll, 0, Math.Max(0, all - body));
            p.Clip(new Rectangle(area.X - (int)(4 * S), area.Y - (int)(4 * S), area.Width + (int)(8 * S), area.Height + (int)(8 * S)));
            float ry = y - _scroll;
            for (int i = 0; i < _values.Length; i++)
            {
                float h = Height(i);
                var r = new Rectangle((int)x, (int)ry, (int)w, (int)h);
                ry += h + gap;
                if (r.Bottom < area.Y || r.Y > area.Bottom)
                    continue;
                bool on = i == _at;
                Look.Row(p, r, on);
                float textH = p.LineHeight(UiTextSize.Normal) + (h - 16 * S > p.LineHeight(UiTextSize.Normal) * 1.5f && _values[i].Help.Length > 0 ? p.Wrap(_values[i].Help, w - 40 * S, UiTextSize.Small).Count * lh : 0);
                float ty = r.Y + (h - textH) / 2;
                p.Text(_values[i].Name, x + 20 * S, ty, on ? UiTheme.Section : UiTheme.Text);
                if (_values[i].Value == _was)
                    p.TextRight("now", r.Right - 16 * S, ty, UiTheme.Dim, UiTextSize.Small);
                p.Paragraph(_values[i].Help, x + 20 * S, ty + p.LineHeight(UiTextSize.Normal), w - 40 * S, Look.Soft, UiTextSize.Small);
                if (on && !p.Touching)
                    p.Ringed(r);
                int k = i;
                _clicks.Add((Rectangle.Intersect(r, area), () => { _at = k; Take(); }));
            }
            p.Clip(null);
            Look.Scrollbar(p, area with { Width = area.Width + (int)(8 * S) }, _scroll, all - body);
        }
        var keys = Number ? new List<(string[], string)> { (new[] { "LeftRight" }, _option.By.ToString()), (new[] { "UpDown" }, (10 * _option.By).ToString()) } : new() { (new[] { "UpDown" }, "Choose"), (new[] { "Confirm" }, "Use it") };
        keys.Add((new[] { "Back" }, "Back"));
        Look.KeysAt(p, x, box.Bottom - pad - p.LineHeight(UiTextSize.Small), w, keys.ToArray());
        _clicks.Add((box, () => { }));
        _clicks.Add((new Rectangle(0, 0, p.Width, p.Height), () => _over = true));   // (beside it: as it was)
    }

    // the number in the middle, a button on each side for one and for ten; under them, drawn by the seed or kept
    private void DrawNumber(UiPainter p, float x, float y, float w)
    {
        float S = p.S, h = Look.ButtonHeight(p), side = 74 * S, gap = 6 * S;
        // (each is a key of the controller too: the arrows change the number, the two under it have their sign)
        void Press(string label, float bx, float bw, Look.Kind kind, Action act, float by, string key = null)
        {
            var r = new Rectangle((int)bx, (int)by, (int)bw, (int)h);
            Look.Button(p, r, label, kind, false, key);
            _clicks.Add((r, act));
        }
        Press((-10 * _option.By).ToString(), x, side, Look.Kind.Plain, () => Step(-10), y);
        Press((-_option.By).ToString(), x + side + gap, side, Look.Kind.Plain, () => Step(-1), y);
        Press("+" + _option.By, x + w - 2 * side - gap, side, Look.Kind.Plain, () => Step(1), y);
        Press("+" + 10 * _option.By, x + w - side, side, Look.Kind.Plain, () => Step(10), y);
        var value = new Rectangle((int)(x + 2 * (side + gap)), (int)y, (int)(w - 4 * (side + gap)), (int)h);
        p.Fill(value, UiTheme.Value);
        p.TextCentered(_option.Show(_number), value.Center.X, y + (h - p.LineHeight(UiTextSize.Title)) / 2, UiTheme.Gold, UiTextSize.Title);
        y += h + 14 * S;
        if (Other is var (name, other))
            Press(name, x, 170 * S, _number == other ? Look.Kind.Main : Look.Kind.Plain, () => { _number = other; Look.Moved(); }, y, "PageUp");
        Press("Keep", x + w - 170 * S, 170 * S, Look.Kind.Main, Take, y, "Confirm");
        p.TextCentered($"{_option.Min} to {_option.Max}{_option.Unit}", x + w / 2, y + (h - p.LineHeight(UiTextSize.Small)) / 2, UiTheme.Dim, UiTextSize.Small);
    }
}
