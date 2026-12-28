using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>What the mod says in the top right corner over the game: small boxes one under the other, each a word or two after a dot or a picture.</summary>
internal static class Pills
{
    /// <summary>One of them: its words, their ink, and before them a picture or, without one, a dot of that ink. One that a finger opens is
    /// bigger and ends with an arrow.</summary>
    public sealed record Pill(string Text, Color Ink, ModImage Picture = null, bool Opens = false);

    private static readonly Color s_box = new(0x1C, 0x14, 0x0C);

    /// <summary>The places opened, of all those of the seed.</summary>
    public static Pill Items(int taken, int all) => new($"{taken} / {all}", UiTheme.Text, Game.Items[Equipment.Sword].IconAt(1, true));

    // (one for a finger is as high as it needs, its words with it)
    private static float Zoom(UiPainter p, Pill pill) => pill.Opens ? Math.Clamp(p.FingerHeight * 0.45f / p.LineHeight(UiTextSize.Small), 1, 2.4f) : 1;
    private static float Height(UiPainter p, Pill pill) => Math.Max(pill.Opens ? p.FingerHeight : 0, p.LineHeight(UiTextSize.Small) + 12 * p.S);
    private static float Mark(UiPainter p, Pill pill) => pill.Picture != null ? 16 * Math.Max(1, (int)((p.LineHeight(UiTextSize.Small) * Zoom(p, pill) + 8 * p.S) / 16)) : 10 * p.S * Zoom(p, pill);
    private static float Arrow(UiPainter p, Pill pill) => pill.Opens ? 20 * p.S * Zoom(p, pill) : 0;

    public static float Width(UiPainter p, Pill pill) => p.Measure(pill.Text, UiTextSize.Small).X * Zoom(p, pill) + Mark(p, pill) + 28 * p.S + Arrow(p, pill);

    public static float Tall(UiPainter p, IEnumerable<Pill> pills) => pills.Sum(pill => Height(p, pill) + 5 * p.S);

    /// <summary>Drawn from the corner down.</summary>
    /// <param name="open">Told where the one a finger opens is.</param>
    public static void Draw(UiPainter p, Vector2 corner, Pill[] pills, Action<Rectangle> open = null)
    {
        float S = p.S, y = corner.Y;
        foreach (var pill in pills)
        {
            float zoom = Zoom(p, pill), h = Height(p, pill), mark = Mark(p, pill), w = Width(p, pill), arrow = Arrow(p, pill);
            var r = new Rectangle((int)(corner.X - w), (int)y, (int)w, (int)h);
            p.Fill(r, s_box * 0.82f);
            if (pill.Picture != null)
                p.Image(pill.Picture, 0, new Rectangle((int)(r.X + 9 * S), (int)(r.Y + (h - mark) / 2), (int)mark, (int)mark));
            else
                p.Disc(new Vector2(r.X + 9 * S + mark / 2, r.Y + h / 2), mark / 2, pill.Ink);
            p.Text(pill.Text, r.Right - 9 * S - arrow - p.Measure(pill.Text, UiTextSize.Small).X * zoom, r.Y + (h - p.LineHeight(UiTextSize.Small) * zoom) / 2, pill.Ink, UiTextSize.Small, zoom);
            if (pill.Opens)
            {
                p.Triangle(new Vector2(r.Right - arrow * 0.7f, r.Y + h / 2), 1, arrow / 2, UiTheme.Gold);
                open?.Invoke(r);
            }
            y += h + 5 * S;
        }
    }
}
