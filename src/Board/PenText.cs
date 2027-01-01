using System.Globalization;
using System.Text;

namespace Randomizer.Board;

/// <summary>A scene written for a page: one short line of numbers and words for each thing drawn (Board/Page/pen.js reads it).</summary>
internal static class PenText
{
    public static string Json(Pen pen) => Json(pen.Strokes);

    /// <summary>The same, each part of the scene apart.</summary>
    public static string[] Parts(Pen pen) => pen.Parts.Select((from, i) => Json(pen.Strokes.GetRange(from, (i + 1 < pen.Parts.Count ? pen.Parts[i + 1] : pen.Strokes.Count) - from))).ToArray();

    /// <summary>The place of each part, all it may touch.</summary>
    public static IEnumerable<string> Boxes(Pen pen) => pen.Parts.Select((from, i) =>
    {
        float left = float.MaxValue, top = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
        for (int s = from, to = i + 1 < pen.Parts.Count ? pen.Parts[i + 1] : pen.Strokes.Count; s < to; s++)
            if (Raster.Reach(pen.Strokes[s]) is { } b && (b.W > 0 || b.H > 0))
                (left, top, right, bottom) = (Math.Min(left, b.X), Math.Min(top, b.Y), Math.Max(right, b.Right), Math.Max(bottom, b.Bottom));
        return left > right ? "null" : $"[{MathF.Floor(left)},{MathF.Floor(top)},{MathF.Ceiling(right) - MathF.Floor(left)},{MathF.Ceiling(bottom) - MathF.Floor(top)}]";
    });

    private static string Json(List<Stroke> strokes)
    {
        var to = new StringBuilder("[");
        foreach (var s in strokes)
        {
            if (to.Length > 1)
                to.Append(',');
            to.Append('[').Append((int)s.Mark);
            switch (s.Mark)
            {
                case Mark.Rect: B(s.Box); N(s.Radius); P(s.Fill); C(s.Line); N(s.Width); C(s.Shade); N(s.Blur); N(s.Drop); break;
                case Mark.Poly: P(s.Fill); C(s.Line); N(s.Width); A(s.Points); break;
                case Mark.Ring: N(s.Box.X); N(s.Box.Y); N(s.Radius); N(s.Width); C(s.Line); N(s.Angle, 3); N(s.Sweep, 3); break;
                case Mark.Line: A(s.Points); N(s.Width); C(s.Line); N(s.Dashed ? 1 : 0); break;
                case Mark.Image: W(s.Key); B(s.Box); N((int)s.Tint); C(s.Line); N(s.Alpha, 2); break;
                case Mark.Text: W(s.Key); N(s.Box.X); N(s.Box.Y); N(s.Size); N(s.Align); P(s.Fill); N(s.Spacing, 2); C(s.Line); N(s.Width); C(s.Shade); N(s.Blur); N(s.Drop); N(s.Alpha, 2); break;
                case Mark.Pattern: W(s.Key); B(s.Box); C(s.Line); N(s.Size, 2); break;
                case Mark.Glow: B(s.Box); C(s.Line); break;
                case Mark.Clip: B(s.Box); N(s.Radius); break;
                case Mark.Turn: N(s.Box.X); N(s.Box.Y); N(s.Angle); break;
                case Mark.Hole: B(s.Box); W(s.Key); N(s.Radius); break;
                case Mark.Game: B(s.Box); break;
                case Mark.Map: B(s.Box); W(s.Key); break;
            }
            to.Append(']');
        }
        return to.Append(']').ToString();

        void N(float v, int after = 1) => to.Append(',').Append(MathF.Round(v, after).ToString(CultureInfo.InvariantCulture));
        void B(Box b) { N(b.X); N(b.Y); N(b.W); N(b.H); }
        void C(Ink c) => to.Append(c.A == 0 ? ",0" : $",\"{c.ToString()[1..]}\"");
        void P(Paint p) { if (p.Flat) C(p.From); else to.Append($",[\"{p.From.ToString()[1..]}\",\"{p.To.ToString()[1..]}\",{(int)p.Way}]"); }
        void A(float[] v) => to.Append(",[").Append(string.Join(',', v.Select(x => MathF.Round(x, 1).ToString(CultureInfo.InvariantCulture)))).Append(']');
        void W(string word) => to.Append(',').Append(System.Text.Json.JsonSerializer.Serialize(word ?? ""));
    }
}
