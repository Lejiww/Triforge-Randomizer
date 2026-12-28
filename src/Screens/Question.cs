using Microsoft.Xna.Framework;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// A question asked over a screen, with its answers side by side. The first answer is the one that changes nothing: the
/// cursor starts on it, and Back gives it. The screen that asks draws it last and gives it the player's input first.
/// </summary>
internal sealed class Question
{
    private readonly string _title, _text;
    private readonly (string Label, Look.Kind Kind, Action Act)[] _answers;
    private readonly List<(Rectangle Rect, int Answer)> _clicks = new();
    private int _at;

    public Question(string title, string text, params (string Label, Look.Kind Kind, Action Act)[] answers)
    {
        (_title, _text, _answers) = (title, text, answers);
    }

    /// <summary>True once an answer is given (and done).</summary>
    public bool Update(UiInput input)
    {
        int before = _at, given = -1;
        if (input.Left || input.Up) _at = Math.Max(0, _at - 1);
        if (input.Right || input.Down) _at = Math.Min(_answers.Length - 1, _at + 1);
        if (_at != before)
            Look.Moved();
        if (input.Confirm) given = _at;
        if (input.Back) given = 0;
        if (input.Click)
            foreach (var (r, a) in _clicks)
                if (r.Contains(input.Mouse))
                    given = a;
        if (given < 0)
            return false;
        if (given == 0) Look.Refused(); else Look.Chosen();
        _answers[given].Act?.Invoke();
        return true;
    }

    public void Draw(UiPainter p)
    {
        _clicks.Clear();
        float S = p.S, bw = Math.Min(680 * S, p.Width - 80 * S), w = bw - 64 * S, gap = 10 * S;
        p.Fill(new Rectangle(0, 0, p.Width, p.Height), new Color(0x15, 0x10, 0x0A) * 0.72f);
        float textH = p.Wrap(_text, w, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small), bh = Look.ButtonHeight(p);
        float h = 26 * S + p.LineHeight(UiTextSize.Title) + 8 * S + textH + 22 * S + bh + 28 * S;
        var box = new Rectangle((int)((p.Width - bw) / 2), (int)((p.Height - h) / 2), (int)bw, (int)h);
        p.Fill(box, UiTheme.Panel);
        p.Frame(box, UiTheme.NoteBar, Look.Line(p));
        float x = box.X + 32 * S, y = box.Y + 26 * S;
        p.Text(_title, x, y, UiTheme.Section, UiTextSize.Title);
        y += p.LineHeight(UiTextSize.Title) + 8 * S;
        p.Paragraph(_text, x, y, w, Look.Soft, UiTextSize.Small);
        y += textH + 22 * S;
        for (int i = 0; i < _answers.Length; i++)
        {
            float each = _answers.Sum(a => Look.ButtonWidth(p, a.Label)) + gap * (_answers.Length - 1) <= w ? Look.ButtonWidth(p, _answers[i].Label) : (w - gap * (_answers.Length - 1)) / _answers.Length;
            var r = new Rectangle((int)x, (int)y, (int)each, (int)bh);
            Look.Button(p, r, _answers[i].Label, _answers[i].Kind, i == _at && !p.Touching);
            _clicks.Add((r, i));
            x = r.Right + gap;
        }
    }
}
