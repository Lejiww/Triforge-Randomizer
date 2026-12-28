using Microsoft.Xna.Framework;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// What the mod's screens share on a phone, where everything is drawn bigger (UiPainter.S) and the window is low for it,
/// and under a finger on any screen (a tablet): the header with the way back on the left, and a foot with a word of help on
/// the left and what can be done on the right, under the thumb. With a controller the foot is a line higher: its buttons'
/// help is under it.
/// </summary>
internal static class Phone
{
    /// <summary>What is touched is that high at least (times UiPainter.S).</summary>
    public const float Finger = 50;

    public static bool Is(UiPainter p) => Low(p) || p.Touching;

    /// <summary>The window itself is low: what needs height goes on two pages.</summary>
    public static bool Low(UiPainter p) => p.Height < 620 * p.S;

    public static float Margin(UiPainter p) => 28 * p.S;

    /// <summary>Where the foot begins, from the top.</summary>
    public static float FootTop(UiPainter p) => p.Height - (p.Touching ? 64 : 96) * p.S;

    /// <summary>The background, the way back, the screen's name in the middle, what it is about on the right; returns where
    /// the screen goes on, from the top.</summary>
    public static float Header(UiPainter p, string title, string about, List<(Rectangle, Action)> clicks, Action back)
    {
        float S = p.S, M = Margin(p), h = Finger * S, y = 10 * S, left = M;
        p.Background();
        if (back != null && p.Touching)
        {
            float w = p.Measure("Back", UiTextSize.Normal).X;
            var r = new Rectangle((int)M, (int)y, (int)(w + 56 * S), (int)h);
            p.Fill(r, UiTheme.Row);
            p.Triangle(new Vector2(r.X + 20 * S, r.Y + h / 2), -1, 12 * S, UiTheme.Text);
            p.Text("Back", r.X + 34 * S, r.Y + (h - p.LineHeight(UiTextSize.Normal)) / 2, UiTheme.Text);
            clicks.Add((r, back));
            left = r.Right + 16 * S;
        }
        float tw = p.Measure(title, UiTextSize.Title).X, aw = Math.Min(p.Measure(about, UiTextSize.Normal).X, (p.Width - 2 * M) * 0.4f);
        float tx = Math.Clamp((p.Width - tw) / 2, left, Math.Max(left, p.Width - M - aw - 16 * S - tw));
        p.Text(title, tx, y + (h - p.LineHeight(UiTextSize.Title)) / 2, UiTheme.Text, UiTextSize.Title);
        float free = p.Width - M - tx - tw - 16 * S;
        Look.Fit(p, about, p.Width - M - Math.Min(free, p.Measure(about, UiTextSize.Normal).X), y + h / 2, free, UiTheme.Dim);
        return y + h + 8 * S;
    }

    /// <summary>The foot: the buttons from the right (the first one, the main one, at the corner), then the help beside
    /// them, two lines at most.</summary>
    /// <param name="stops">The arrows go to the buttons too (null: another key presses them, or the screen's cursor has them).</param>
    public static void Foot(UiPainter p, string help, Color color, List<(Rectangle, Action)> clicks, Stops stops, params Press[] buttons)
    {
        float S = p.S, M = Margin(p), y = FootTop(p) + 5 * S, right = p.Width - M;
        if (buttons.Length > 0)
            right = Look.Buttons(p, right, y, Finger * S, right - M, clicks, stops, buttons, true) - 8 * S;
        float room = right - 12 * S - M;
        if (string.IsNullOrEmpty(help) || room < 80 * S)
            return;
        int lines = p.Wrap(help, room, UiTextSize.Small, 2).Count;
        p.Paragraph(help, M, y + Finger * S / 2 - lines * p.LineHeight(UiTextSize.Small) / 2, room, color, UiTextSize.Small, 2);
    }
}
