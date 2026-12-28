using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Writing a name (a seed's...), on a grid of letters. Controller: the arrows move, A adds the letter, X erases the last one, Y
/// pastes what the player copied elsewhere, "OK" keeps the name, B leaves it as it was. A keyboard types straight in, and the
/// cursor then waits on "OK": Enter keeps what is written. Up to 32 letters, or what the screen that opens it says; or a
/// number, with its digits only. On a phone the letters are touched.
/// </summary>
internal sealed class NameScreen : ModHdScreen
{
    private readonly int _most;
    private readonly string _keep;   // (what "OK" does: a phone's button at the foot)
    private static readonly string[] kLetters =
    {
        "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
        "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
        "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
        "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z",
        "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "-", "'", "!",
        "?", ".", "/", ":", "_", "@", "#", "+", "=", "Space", "Paste", "Del", "OK",
    };
    private static readonly string[] kDigits = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "-", "0", "Del", "OK" };
    private readonly string[] _keys;
    private readonly int _columns;
    private readonly bool _empty;    // (nothing written is an answer too)

    private readonly Action<string> _done;
    private readonly string _was;
    private string _name;
    private int _cursor;
    private KeyboardState? _previous;   // (none yet: a key already held when the screen opens is not pressed on it)
    private double _erasesAt = double.MaxValue;
    private Question _question;
    private readonly List<(Rectangle Rect, int Key)> _clicks = new();
    private Rectangle _back;        // a phone's way back

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;
    public override bool TakesKeyboard => true;

    private readonly string _title;

    public NameScreen(string title, string name, Action<string> done, int most = 32, string keep = "Keep the name", bool empty = false, bool number = false)
    {
        (_most, _keep, _empty) = (most, keep, empty);
        (_keys, _columns) = number ? (kDigits, 3) : (kLetters, 13);
        _title = title;
        _name = _was = name ?? "";
        _done = done;
    }

    private int Rows => (_keys.Length + _columns - 1) / _columns;

    public override void Update(UiInput input)
    {
        if (_question is { } asked)
        {
            if (asked.Update(input))
                _question = null;
            _previous = input.Keyboard;
            return;
        }
        // a letter typed on the keyboard is only a letter (its key may also be the controller's A or B, Space confirms)
        if (Typing(input))
            return;
        int n = _keys.Length, before = _cursor;
        if (input.Left) _cursor = (_cursor + n - 1) % n;
        if (input.Right) _cursor = (_cursor + 1) % n;
        if (input.Up) _cursor = _cursor - _columns >= 0 ? _cursor - _columns : Math.Min(n - 1, _cursor + (Rows - 1) * _columns);
        if (input.Down) _cursor = _cursor + _columns < n ? _cursor + _columns : _cursor % _columns;
        if (_cursor != before) Look.Moved();
        if (input.Confirm) Press(_cursor);
        if (input.PageDown) Erase();
        if (input.PageUp) Paste();
        if (input.Back) Back();
        if (input.Click && _back.Contains(input.Mouse))
            Leave();
        else if (input.Click)
            foreach (var (r, k) in _clicks.ToList())
                if (r.Contains(input.Mouse))
                {
                    _cursor = Math.Min(k, _keys.Length - 1);
                    Press(k);
                    break;
                }
    }

    // The keyboard: its letters typed straight in, Backspace, Escape and Ctrl+V. True: what was done was for it alone.
    private bool Typing(UiInput input)
    {
        var (kb, before) = (input.Keyboard, _previous ?? input.Keyboard);
        _previous = kb;
        bool Pressed(Keys key) => kb.IsKeyDown(key) && !before.IsKeyDown(key);
        if ((kb.IsKeyDown(Keys.LeftControl) || kb.IsKeyDown(Keys.RightControl)) && kb.IsKeyDown(Keys.V))
        {
            if (Pressed(Keys.V))
                Paste();
            return true;
        }
        if (Pressed(Keys.Escape))
        {
            Leave();
            return true;
        }
        if (kb.IsKeyDown(Keys.Back))
        {
            // (held, it goes on erasing)
            bool first = Pressed(Keys.Back);
            if (first || Age >= _erasesAt)
            {
                if (_name.Length > 0 || first)
                    Erase();
                _erasesAt = Age + (first ? 0.4 : 0.05);
            }
            return true;
        }
        // (as the system's keyboard writes it, its key held writing it again)
        string typed = Written(input.Text);
        if (typed.Length > 0)
            Add(typed);
        return typed.Length > 0 || kb.GetPressedKeys().Any(k => k is >= Keys.A and <= Keys.Z or >= Keys.D0 and <= Keys.D9 or >= Keys.NumPad0 and <= Keys.Divide or Keys.Space or >= Keys.OemSemicolon and <= Keys.Oem8);
    }

    // What can be written here of what was typed or pasted.
    private string Written(string text) => new(text.Where(c => c is >= ' ' and <= '~' && (_keys != kDigits || c is '-' or >= '0' and <= '9')).ToArray());

    private void Press(int k)
    {
        switch (k == _keys.Length ? "OK" : _keys[k])
        {
            case "Del": Erase(); break;
            case "Paste": Paste(); break;
            case "OK":
                if (_name.Trim().Length == 0 && !_empty) { Look.Refused(); break; }
                Look.Chosen();
                _done(_name.Trim());
                Close();
                break;
            default:
                if (_name.Length >= _most) { Look.Refused(); break; }
                _name += _keys[k] == "Space" ? " " : _keys[k];
                Look.Moved();
                break;
        }
    }

    // Typed or pasted, as much as there is room for; the cursor then waits on "OK".
    private void Add(string text)
    {
        _name += text[..Math.Min(text.Length, Math.Max(0, _most - _name.Length))];
        _cursor = _keys.Length - 1;
    }

    // What the player copied: its first line, what the letters above cannot write left out.
    private void Paste()
    {
        string text = Written(new string(Game.Ui.ClipboardText.Trim().TakeWhile(c => c is not ('\r' or '\n')).ToArray()));
        if (text.Length == 0 || _name.Length >= _most)
        {
            Look.Refused();
            return;
        }
        Add(text);
        Look.Moved();
    }

    private void Erase()
    {
        if (_name.Length > 0)
            _name = _name[..^1];
        Look.Refused();
    }

    // (what is new is not lost by a button pressed by mistake: Escape and a phone's own way back leave at once)
    private void Back()
    {
        if (_name == _was || _name.Length == 0)
            Leave();
        else
            _question = new Question("Leave without keeping it?", "What you have just written will be lost.", ("Go on writing", Look.Kind.Plain, null), ("Leave", Look.Kind.Main, Close));
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        if (Phone.Is(p))
            DrawPhone(p);
        else
            DrawWide(p);
        _question?.Draw(p);
    }

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p);
        float top = Look.Header(p, _title, "Randomizer");
        var panel = new Rectangle((int)M, (int)top, (int)(p.Width - 2 * M), (int)(Look.KeysTop(p) - 16 * S - top));
        p.Panel(panel);
        float x = panel.X + 40 * S, y = panel.Y + 28 * S;
        var field = new Rectangle((int)x, (int)y, (int)(panel.Width - 80 * S), (int)(54 * S));
        p.Fill(field, new Color(0, 0, 0) * 0.5f);
        p.Frame(field, UiTheme.Gold, 1);
        bool blink = (int)(Age * 2) % 2 == 0;
        p.Text(End(p, field.Width - 32 * S) + (blink ? "|" : ""), field.X + 16 * S, field.Y + (field.Height - p.LineHeight(UiTextSize.Large)) / 2, UiTheme.Text, UiTextSize.Large);
        p.TextRight($"{_name.Length}/{_most}", field.Right - 14 * S, field.Bottom + 6 * S, UiTheme.Faint, UiTextSize.Small);
        y = field.Bottom + 40 * S;
        float gap = 8 * S, wide = Math.Max(60 * S, p.Measure("Space", UiTextSize.Small).X + 16 * S);   // (its longest key)
        float key = Math.Min(wide, (field.Width - (_columns - 1) * gap) / _columns);
        DrawKeys(p, panel.X + (panel.Width - (_columns * key + (_columns - 1) * gap)) / 2, y, key, 60 * S, gap);
        Look.Keys(p, Keyed);
    }

    // What is written, or its end when it is longer than the field.
    private string End(UiPainter p, float room)
    {
        int from = 0;
        while (from < _name.Length && p.Measure((from > 0 ? "…" : "") + _name[from..] + "|", UiTextSize.Large).X > room)
            from++;
        return (from > 0 ? "…" : "") + _name[from..];
    }

    private (string[], string)[] Keyed => new[]
    {
        (new[] { "Cross" }, _keys == kDigits ? "Digit" : "Letter"), (new[] { "Confirm" }, _keys[_cursor] switch { "OK" => _keep, "Del" => "Erase", "Paste" => "Paste", _ => "Add" }),
        (new[] { "PageDown" }, "Erase"), (new[] { "PageUp" }, "Paste"), (new[] { "Back" }, "Back"),
    };

    // A phone: the name at the top, the keys as wide as the screen lets them, the name kept by the button at the foot.
    private void DrawPhone(UiPainter p)
    {
        var act = new List<(Rectangle, Action)>();
        float S = p.S, M = Phone.Margin(p), top = Phone.Header(p, _title, "", act, Close), foot = Phone.FootTop(p);
        _back = act.Count > 0 ? act[0].Item1 : Rectangle.Empty;
        act.Clear();
        var field = new Rectangle((int)M, (int)top, (int)(p.Width - 2 * M), (int)(46 * S));
        p.Fill(field, new Color(0, 0, 0) * 0.5f);
        p.Frame(field, UiTheme.Gold, 1);
        bool blink = (int)(Age * 2) % 2 == 0;
        p.Text(End(p, field.Width - 46 * S - p.Measure("300/300", UiTextSize.Small).X) + (blink ? "|" : ""), field.X + 16 * S, field.Y + (field.Height - p.LineHeight(UiTextSize.Large)) / 2, UiTheme.Text, UiTextSize.Large);
        p.TextRight($"{_name.Length}/{_most}", field.Right - 14 * S, field.Y + (field.Height - p.LineHeight(UiTextSize.Small)) / 2, UiTheme.Faint, UiTextSize.Small);
        float gap = 6 * S, y = field.Bottom + 10 * S;
        DrawKeys(p, M, y, (field.Width - (_columns - 1) * gap) / _columns, (foot - y - (Rows - 1) * gap) / Rows, gap);
        if (p.Touching)
            Phone.Foot(p, null, UiTheme.Dim, act, null, new Press(_keep, _empty || _name.Trim().Length > 0 ? Look.Kind.Main : Look.Kind.Off, null));
        foreach (var (r, _) in act)
            _clicks.Add((r, _keys.Length));   // (as OK)
        Look.Keys(p, Keyed);
    }

    private void DrawKeys(UiPainter p, float gx, float y, float width, float height, float gap)
    {
        for (int k = 0; k < _keys.Length; k++)
        {
            int col = k % _columns, row = k / _columns;
            var r = new Rectangle((int)(gx + col * (width + gap)), (int)(y + row * (height + gap)), (int)width, (int)height);
            bool sel = k == _cursor;
            p.Fill(r, sel ? UiTheme.RowSel : UiTheme.Row);
            if (sel && !p.Touching)
                p.Ringed(r);
            string label = _keys[k];
            var size = label.Length > 1 ? UiTextSize.Small : UiTextSize.Large;
            p.TextCentered(label, r.Center.X, r.Y + (r.Height - p.LineHeight(size)) / 2, sel ? UiTheme.Gold : UiTheme.Text, size);
            _clicks.Add((r, k));
        }
    }
}
