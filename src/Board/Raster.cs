using System.Collections.Concurrent;

namespace Randomizer.Board;

/// <summary>A picture's pixels (0xAABBGGRR, the alpha apart).</summary>
internal sealed record BoardPicture(int Width, int Height, uint[] Pixels);

/// <summary>A part of a picture, in pixels.</summary>
internal readonly record struct Zone(int Left, int Top, int Right, int Bottom)
{
    public int Width => Right - Left;
    public int Height => Bottom - Top;
    public bool Empty => Right <= Left || Bottom <= Top;
    public Zone And(Zone o) => new(Math.Max(Left, o.Left), Math.Max(Top, o.Top), Math.Min(Right, o.Right), Math.Min(Bottom, o.Bottom));
    public Zone With(Zone o) => Empty ? o : o.Empty ? this : new(Math.Min(Left, o.Left), Math.Min(Top, o.Top), Math.Max(Right, o.Right), Math.Max(Bottom, o.Bottom));
    public static Zone Of(Box b) => new((int)MathF.Floor(b.X), (int)MathF.Floor(b.Y), (int)MathF.Ceiling(b.Right), (int)MathF.Ceiling(b.Bottom));
}

/// <summary>
/// Makes a picture of what a <see cref="Pen"/> drew, without the graphics card: the same in the game, in a window of its own and in
/// a test. Given the next drawing, it only makes again the places that changed. Used by one thread at a time, which may not be the game's.
/// </summary>
internal sealed class Raster
{
    private readonly Func<string, BoardPicture> _image;
    private readonly Func<bool, BoardPicture> _map;
    private readonly ConcurrentDictionary<(string, Tint, Ink, int, int), BoardPicture> _sized = new();
    private static readonly ConcurrentDictionary<(Font, char, int, int, int), Glyph> s_glyphs = new();
    private Pen _last;
    private (float, float, float) _placed;
    private Ink? _hole;

    public int Width { get; }
    public int Height { get; }

    /// <summary>The picture: 0xAABBGGRR, each color times its alpha.</summary>
    public uint[] Pixels { get; }

    public Raster(int width, int height, Func<string, BoardPicture> image, Func<bool, BoardPicture> map) =>
        (Width, Height, Pixels, _image, _map) = (width, height, new uint[width * height], image, map);

    /// <summary>The world's pictures changed: they are read again.</summary>
    public void Forget()
    {
        _sized.Clear();
        _last = null;
    }

    /// <summary>Draws it, so many times as large, from a place.</summary>
    /// <param name="hole">What the cameras' places are filled with (null: nothing, what is behind shows).</param>
    /// <returns>The places that changed.</returns>
    public List<Zone> Draw(Pen pen, float scale, float left = 0, float top = 0, Ink? hole = null)
    {
        var all = new Zone(0, 0, Width, Height);
        List<Zone> changed;
        if (_last == null || _placed != (scale, left, top) || _hole != hole || _last.Parts.Count != pen.Parts.Count)
            changed = [all];
        else
            changed = Differences(_last, pen, scale, left, top).Select(z => z.And(all)).Where(z => !z.Empty).ToList();
        (_last, _placed, _hole) = (pen, (scale, left, top), hole);
        foreach (var zone in changed)
        {
            int bands = zone.Width * zone.Height < 60_000 ? 1 : Math.Clamp(Environment.ProcessorCount - 2, 1, 8);
            if (bands == 1)
                new Worker(this, zone, scale, left, top).Run(pen, hole);
            else
                Parallel.For(0, bands, i => new Worker(this, zone with { Top = zone.Top + zone.Height * i / bands, Bottom = zone.Top + zone.Height * (i + 1) / bands }, scale, left, top).Run(pen, hole));
        }
        return changed;
    }

    // ---- what changed from one drawing to the next --------------------------------------------------------------------
    private static IEnumerable<Zone> Differences(Pen was, Pen now, float scale, float left, float top)
    {
        for (int part = 0; part < now.Parts.Count; part++)
        {
            int a = was.Parts[part], aTo = part + 1 < was.Parts.Count ? was.Parts[part + 1] : was.Strokes.Count, b = now.Parts[part], bTo = part + 1 < now.Parts.Count ? now.Parts[part + 1] : now.Strokes.Count;
            var zone = default(Zone);
            if (aTo - a == bTo - b)
            {
                for (int i = 0; i < aTo - a; i++)
                    if (!Same(was.Strokes[a + i], now.Strokes[b + i]))
                        zone = zone.With(Reach(was.Strokes[a + i])).With(Reach(now.Strokes[b + i]));
            }
            else
            {
                while (a < aTo && b < bTo && Same(was.Strokes[a], now.Strokes[b])) (a, b) = (a + 1, b + 1);
                while (a < aTo && b < bTo && Same(was.Strokes[aTo - 1], now.Strokes[bTo - 1])) (aTo, bTo) = (aTo - 1, bTo - 1);
                for (; a < aTo; a++) zone = zone.With(Reach(was.Strokes[a]));
                for (; b < bTo; b++) zone = zone.With(Reach(now.Strokes[b]));
            }
            if (!zone.Empty)
                yield return zone;
        }

        Zone Reach(Stroke s) => Raster.Reach(s) is var box && box.W <= 0 && box.H <= 0 ? default : Zone.Of(new(box.X * scale + left, box.Y * scale + top, box.W * scale, box.H * scale));
    }

    /// <summary>All that a thing drawn may touch, its shadow and its glow too.</summary>
    public static Box Reach(Stroke s) => s.Mark switch
    {
        Mark.Rect => s.Box.Out(s.Blur * 1.6f + s.Drop + 1),
        Mark.Ring => new Box(s.Box.X, s.Box.Y, 0, 0).Out(s.Radius + s.Width),
        Mark.Line => new Box(Math.Min(s.Points[0], s.Points[2]), Math.Min(s.Points[1], s.Points[3]), Math.Abs(s.Points[2] - s.Points[0]), Math.Abs(s.Points[3] - s.Points[1])).Out(s.Width),
        Mark.Poly => s.Box.Out(s.Width + 1),
        Mark.Text => new Box(s.Box.X, s.Box.Y - s.Size * 1.1f, s.Box.W, s.Size * 1.5f).Out(s.Width + s.Blur * 1.6f + s.Drop + s.Size * 0.15f),
        // (turned: its corners go further)
        Mark.Image => s.Box.Out(s.Box.W * 0.2f + 1),
        Mark.Clip or Mark.Unclip or Mark.Turn or Mark.Unturn => default,
        _ => s.Box.Out(1),
    };

    private static bool Same(Stroke a, Stroke b) =>
        ReferenceEquals(a, b) || a.Mark == b.Mark && a.Box == b.Box && a.Key == b.Key && a.Fill == b.Fill && a.Line == b.Line && a.Shade == b.Shade && a.Radius == b.Radius && a.Width == b.Width && a.Size == b.Size && a.Spacing == b.Spacing
        && a.Angle == b.Angle && a.Sweep == b.Sweep && a.Blur == b.Blur && a.Drop == b.Drop && a.Alpha == b.Alpha && a.Tint == b.Tint && a.Align == b.Align && a.Dashed == b.Dashed
        && (a.Points == b.Points || a.Points != null && b.Points != null && a.Points.AsSpan().SequenceEqual(b.Points));

    private sealed record Glyph(int X, int Y, int Width, int Height, byte[] Cover);

    // ---- one band of the picture --------------------------------------------------------------------------------------
    private sealed class Worker(Raster to, Zone zone, float scale, float left, float top)
    {
        private Zone _clip = zone;
        private readonly Stack<Zone> _clips = new();
        private float[] _sum = new float[4096];
        private float _cos = 1, _sin, _tx, _ty;      // (turned round a point)
        private bool _turned;

        private float X(float x, float y) => (_turned ? _tx + (x - _tx) * _cos - (y - _ty) * _sin : x) * scale + left;
        private float Y(float x, float y) => (_turned ? _ty + (x - _tx) * _sin + (y - _ty) * _cos : y) * scale + top;

        public void Run(Pen pen, Ink? hole)
        {
            for (int y = zone.Top; y < zone.Bottom; y++)
                Array.Clear(to.Pixels, y * to.Width + zone.Left, zone.Width);
            foreach (var s in pen.Strokes)
                switch (s.Mark)
                {
                    case Mark.Rect: Rect(s); break;
                    case Mark.Poly: Poly(s); break;
                    case Mark.Ring: Ring(s); break;
                    case Mark.Line: Line(s); break;
                    case Mark.Image: Image(s, to._image); break;
                    case Mark.Map: Image(s, key => to._map(key == "dark")); break;
                    case Mark.Text: Text(s); break;
                    case Mark.Pattern: Pattern(s); break;
                    case Mark.Glow: Glow(s); break;
                    case Mark.Clip: _clips.Push(_clip); _clip = _clip.And(Zone.Of(Placed(s.Box))); break;
                    case Mark.Unclip: _clip = _clips.Pop(); break;
                    case Mark.Turn: (_turned, _tx, _ty) = (true, s.Box.X, s.Box.Y); (_sin, _cos) = MathF.SinCos(s.Angle * MathF.PI / 180); break;
                    case Mark.Unturn: _turned = false; break;
                    case Mark.Game: Cover(Round(s.Box, 0), default, default, true); break;
                    case Mark.Hole:
                        Cover(Round(s.Box, s.Radius), default, default, true);
                        if (hole is { } ink)
                            Cover(Round(s.Box, s.Radius), ink, s.Box);
                        break;
                }
        }

        private Box Placed(Box b) => new(b.X * scale + left, b.Y * scale + top, b.W * scale, b.H * scale);

        // ---- shapes: how much of each pixel is inside lines ------------------------------------------------------------
        private List<float[]> Round(Box b, float r)
        {
            if (r <= 0.3f)
                return [Path(b.X, b.Y, b.Right, b.Y, b.Right, b.Bottom, b.X, b.Bottom)];
            r = Math.Min(r, Math.Min(b.W, b.H) / 2);
            int n = Math.Clamp((int)(MathF.Sqrt(r * scale) * 1.6f), 3, 40);
            var p = new float[(n + 1) * 8];
            int at = 0;
            foreach (var (cx, cy, from) in new[] { (b.Right - r, b.Y + r, -0.25f), (b.Right - r, b.Bottom - r, 0f), (b.X + r, b.Bottom - r, 0.25f), (b.X + r, b.Y + r, 0.5f) })
                for (int k = 0; k <= n; k++)
                {
                    var (sin, cos) = MathF.SinCos((from + 0.25f * k / n) * MathF.Tau);
                    p[at++] = cx + cos * r;
                    p[at++] = cy + sin * r;
                }
            return [Path(p)];
        }

        // (the scene's places as the picture's)
        private float[] Path(params float[] p)
        {
            var q = new float[p.Length];
            for (int i = 0; i < p.Length; i += 2)
                (q[i], q[i + 1]) = (X(p[i], p[i + 1]), Y(p[i], p[i + 1]));
            return q;
        }

        private static float[] Back(float[] p)
        {
            var q = new float[p.Length];
            for (int i = 0; i < p.Length; i += 2)
                (q[i], q[i + 1]) = (p[p.Length - 2 - i], p[p.Length - 1 - i]);
            return q;
        }

        private Zone Around(List<float[]> paths)
        {
            float l = 1e9f, t = 1e9f, r = -1e9f, b = -1e9f;
            foreach (var p in paths)
                for (int i = 0; i < p.Length; i += 2)
                    (l, r, t, b) = (Math.Min(l, p[i]), Math.Max(r, p[i]), Math.Min(t, p[i + 1]), Math.Max(b, p[i + 1]));
            return l > r ? default : new Zone((int)MathF.Floor(Math.Max(l, -1e6f)), (int)MathF.Floor(Math.Max(t, -1e6f)), (int)MathF.Ceiling(Math.Min(r, 1e6f)), (int)MathF.Ceiling(Math.Min(b, 1e6f))).And(_clip);
        }

        private void Sums(List<float[]> paths, Zone at)
        {
            int stride = at.Width + 2, size = stride * at.Height;
            if (_sum.Length < size)
                _sum = new float[size * 3 / 2];
            Array.Clear(_sum, 0, size);
            foreach (var p in paths)
                for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                    Side(_sum, stride, at.Width, at.Height, p[j] - at.Left, p[j + 1] - at.Top, p[i] - at.Left, p[i + 1] - at.Top);
        }

        private void Cover(List<float[]> paths, Paint paint, Box box, bool clear = false)
        {
            var at = Around(paths);
            if (at.Empty)
                return;
            Sums(paths, at);
            int stride = at.Width + 2;
            var color = new Color(paint, Placed(box));
            for (int y = 0; y < at.Height; y++)
            {
                float sum = 0;
                int row = (at.Top + y) * to.Width + at.Left;
                color.Row(at.Top + y);
                for (int x = 0; x < at.Width; x++)
                {
                    sum += _sum[y * stride + x];
                    float cover = Math.Min(Math.Abs(sum), 1);
                    if (cover < 0.004f)
                        continue;
                    ref uint pixel = ref to.Pixels[row + x];
                    if (clear) pixel = cover > 0.996f ? 0 : Times(pixel, 256 - (int)(cover * 256));
                    else Put(ref pixel, color.At(at.Left + x), cover);
                }
            }
        }

        private void Rect(Stroke s)
        {
            var b = s.Box;
            if (b.W <= 0 || b.H <= 0)
                return;
            bool filled = s.Fill.From.A > 0 || s.Fill.To.A > 0;
            if (filled && s.Shade.A > 0)
                Shadow(s);
            if (filled)
            {
                if (s.Radius <= 0.3f && !_turned) Flat(b, s.Fill);
                else Cover(Round(b, s.Radius), s.Fill, b);
            }
            if (s.Line.A > 0 && s.Width > 0)
            {
                float w = Math.Min(s.Width, Math.Min(b.W, b.H) / 2);
                var paths = Round(b, s.Radius);
                paths.Add(Back(Round(b.In(w), Math.Max(0, s.Radius - w))[0]));
                Cover(paths, s.Line, b);
            }
        }

        // A rectangle as most are, straight: no need of its sides.
        private void Flat(Box b, Paint fill)
        {
            var q = Placed(b);
            var at = Zone.Of(q).And(_clip);
            if (at.Empty)
                return;
            var color = new Color(fill, q);
            for (int y = at.Top; y < at.Bottom; y++)
            {
                float high = Math.Min(y + 1, q.Bottom) - Math.Max(y, q.Y);
                int row = y * to.Width;
                color.Row(y);
                for (int x = at.Left; x < at.Right; x++)
                {
                    float cover = high * (x < q.X || x + 1 > q.Right ? Math.Min(x + 1, q.Right) - Math.Max(x, q.X) : 1);
                    Put(ref to.Pixels[row + x], color.At(x), cover);
                }
            }
        }

        private void Shadow(Stroke s)
        {
            var q = Placed(s.Box).Move(0, s.Drop * scale);
            float sigma = Math.Max(0.5f, s.Blur * scale / 2), r = s.Radius * scale;
            var at = Zone.Of(q.Out(sigma * 3)).And(_clip);
            for (int y = at.Top; y < at.Bottom; y++)
                for (int x = at.Left; x < at.Right; x++)
                {
                    // how far from the edge, inside less than 0
                    float dx = Math.Abs(x + 0.5f - q.Cx) - q.W / 2 + r, dy = Math.Abs(y + 0.5f - q.Cy) - q.H / 2 + r;
                    float far = MathF.Sqrt(Math.Max(dx, 0) * Math.Max(dx, 0) + Math.Max(dy, 0) * Math.Max(dy, 0)) + Math.Min(Math.Max(dx, dy), 0) - r, t = Math.Clamp(0.5f - far / (sigma * 3.2f), 0, 1);
                    Put(ref to.Pixels[y * to.Width + x], Premultiplied(s.Shade), t * t * (3 - 2 * t));
                }
        }

        private void Poly(Stroke s)
        {
            if (s.Fill.From.A > 0 || s.Fill.To.A > 0)
                Cover([Path(s.Points)], s.Fill, s.Box);
            if (s.Line.A > 0 && s.Width > 0)
                Border(Path(s.Points), s.Width * scale / 2, s.Line);
        }

        // A line along a shape, its corners round: each side's own, the strongest kept where two meet.
        private void Border(float[] p, float half, Ink ink)
        {
            float l = 1e9f, t = 1e9f, r = -1e9f, b = -1e9f;
            for (int i = 0; i < p.Length; i += 2)
                (l, r, t, b) = (Math.Min(l, p[i]), Math.Max(r, p[i]), Math.Min(t, p[i + 1]), Math.Max(b, p[i + 1]));
            var at = new Zone((int)MathF.Floor(l - half), (int)MathF.Floor(t - half), (int)MathF.Ceiling(r + half), (int)MathF.Ceiling(b + half)).And(_clip);
            if (at.Empty)
                return;
            var cover = new float[at.Width * at.Height];
            Borders(cover, at, p, half);
            uint color = Premultiplied(ink);
            for (int y = 0; y < at.Height; y++)
                for (int x = 0; x < at.Width; x++)
                    if (cover[y * at.Width + x] > 0.004f)
                        Put(ref to.Pixels[(at.Top + y) * to.Width + at.Left + x], color, cover[y * at.Width + x]);
        }

        private void Ring(Stroke s)
        {
            float outer = s.Radius + s.Width / 2, inner = Math.Max(0, s.Radius - s.Width / 2), cx = s.Box.X, cy = s.Box.Y;
            bool whole = s.Sweep >= 0.999f;
            int n = Math.Clamp((int)(MathF.Sqrt(outer * scale) * 6 * Math.Min(1, s.Sweep + 0.1f)), 4, 160);
            float[] Arc(float r)
            {
                var p = new float[(n + 1) * 2];
                for (int k = 0; k <= n; k++)
                {
                    var (sin, cos) = MathF.SinCos((s.Angle - 0.25f + Math.Min(s.Sweep, 1) * k / n) * MathF.Tau);
                    (p[k * 2], p[k * 2 + 1]) = (cx + cos * r, cy + sin * r);
                }
                return p;
            }
            float[] a = Path(Arc(outer)), b = Back(Path(Arc(inner)));
            Cover(whole ? [a, b] : [[.. a, .. b]], s.Line, default);
        }

        private void Line(Stroke s)
        {
            float x1 = s.Points[0], y1 = s.Points[1], x2 = s.Points[2], y2 = s.Points[3], dx = x2 - x1, dy = y2 - y1, long_ = MathF.Sqrt(dx * dx + dy * dy), half = s.Width / 2;
            if (long_ < 0.01f)
                return;
            (dx, dy) = (dx / long_, dy / long_);
            if (!s.Dashed)
            {
                Border(Path(x1, y1, x2, y2), half * scale, s.Line);
                return;
            }
            var paths = new List<float[]>();
            for (float at = 0; at < long_; at += s.Width * 7)
            {
                float e = Math.Min(at + s.Width * 4, long_);
                paths.Add(Path(x1 + dx * at - dy * half, y1 + dy * at + dx * half, x1 + dx * e - dy * half, y1 + dy * e + dx * half, x1 + dx * e + dy * half, y1 + dy * e - dx * half, x1 + dx * at + dy * half, y1 + dy * at - dx * half));
            }
            Cover(paths, s.Line, default);
        }

        private void Glow(Stroke s)
        {
            var q = Placed(s.Box);
            var at = Zone.Of(q).And(_clip);
            if (at.Empty || q.W <= 0 || q.H <= 0)
                return;
            uint color = Premultiplied(s.Line);
            for (int y = at.Top; y < at.Bottom; y++)
            {
                float v = (y + 0.5f - q.Cy) * 2 / q.H;
                for (int x = at.Left; x < at.Right; x++)
                {
                    float u = (x + 0.5f - q.Cx) * 2 / q.W, far = u * u + v * v;
                    if (far < 1)
                        Put(ref to.Pixels[y * to.Width + x], color, (1 - MathF.Sqrt(far)) * (1 - MathF.Sqrt(far)));
                }
            }
        }

        private void Pattern(Stroke s)
        {
            var q = Placed(s.Box);
            var at = Zone.Of(q).And(_clip);
            if (at.Empty || s.Line.A == 0)
                return;
            var (side, strength) = Patterns.Of(s.Key);
            uint color = Premultiplied(s.Line);
            float step = 1 / (scale * s.Size);
            bool exact = Math.Abs(step - 1) < 0.001f;
            for (int y = at.Top; y < at.Bottom; y++)
            {
                float v = (y + 0.5f - q.Y) * step - (exact ? 0 : 0.5f);
                int v0 = (int)MathF.Floor(v), va = (v0 % side + side) % side * side, vb = ((v0 + 1) % side + side) % side * side;
                float fv = v - v0;
                int row = y * to.Width;
                for (int x = at.Left; x < at.Right; x++)
                {
                    float u = (x + 0.5f - q.X) * step - (exact ? 0 : 0.5f);
                    int u0 = (int)MathF.Floor(u), ua = (u0 % side + side) % side;
                    float a;
                    if (exact)
                        a = strength[va + ua];
                    else
                    {
                        int ub = ua + 1 == side ? 0 : ua + 1;
                        float fu = u - u0;
                        a = (strength[va + ua] * (1 - fu) + strength[va + ub] * fu) * (1 - fv) + (strength[vb + ua] * (1 - fu) + strength[vb + ub] * fu) * fv;
                    }
                    if (a > 0.5f)
                        Put(ref to.Pixels[row + x], color, a / 255);
                }
            }
        }

        // ---- pictures --------------------------------------------------------------------------------------------------
        private void Image(Stroke s, Func<string, BoardPicture> find)
        {
            int w = Math.Max(1, (int)MathF.Round(s.Box.W * scale)), h = Math.Max(1, (int)MathF.Round(s.Box.H * scale));
            var at = new Zone((int)MathF.Round(s.Box.X * scale + left), (int)MathF.Round(s.Box.Y * scale + top), 0, 0);
            at = at with { Right = at.Left + w, Bottom = at.Top + h };
            var reach = _turned ? new Zone(at.Left - w / 4, at.Top - h / 4, at.Right + w / 4, at.Bottom + h / 4) : at;
            var shown = reach.And(_clip);
            if (shown.Empty)
                return;
            var ink = s.Tint == Tint.Flat ? s.Line : default;
            string key = s.Mark == Mark.Map ? "map:" + s.Key : s.Key;
            if (!to._sized.TryGetValue((key, s.Tint, ink, w, h), out var picture))
            {
                if (find(s.Key) is not { } whole)
                    return;
                if (to._sized.Count > 900)
                    to._sized.Clear();
                to._sized[(key, s.Tint, ink, w, h)] = picture = Sized(whole, w, h, s.Tint, ink);
            }
            float cx = at.Left + w / 2f, cy = at.Top + h / 2f;
            for (int y = shown.Top; y < shown.Bottom; y++)
                for (int x = shown.Left; x < shown.Right; x++)
                {
                    uint c;
                    if (!_turned)
                        c = picture.Pixels[(y - at.Top) * w + x - at.Left];
                    else
                    {
                        // (four places of each pixel: its edges stay soft)
                        uint rb = 0, ga = 0;
                        for (int k = 0; k < 4; k++)
                        {
                            float dx = x + 0.25f + (k & 1) * 0.5f - cx, dy = y + 0.25f + (k >> 1) * 0.5f - cy;
                            int u = (int)MathF.Floor(dx * _cos + dy * _sin + w / 2f), v = (int)MathF.Floor(-dx * _sin + dy * _cos + h / 2f);
                            if (u < 0 || v < 0 || u >= w || v >= h)
                                continue;
                            uint p = picture.Pixels[v * w + u];
                            rb += p & 0xff00ff;
                            ga += p >> 8 & 0xff00ff;
                        }
                        c = rb >> 2 & 0xff00ff | (ga >> 2 & 0xff00ff) << 8;
                    }
                    if (c != 0)
                        Put(ref to.Pixels[y * to.Width + x], c, s.Alpha);
                }
        }

        // ---- words -----------------------------------------------------------------------------------------------------
        private void Text(Stroke s)
        {
            float size = s.Size * scale, pen = X(s.Box.X, s.Box.Y), y = Y(s.Box.X, s.Box.Y), edge = s.Line.A > 0 ? s.Width * scale : 0;
            if (y - size * 1.2f > _clip.Bottom || y + size * 0.5f + edge < _clip.Top || pen > _clip.Right || pen + (s.Box.W + s.Size) * scale < _clip.Left)
                return;
            var font = FontFile.Of((Font)s.Align);
            int whole = (int)MathF.Round(y);
            if (s.Shade.A > 0)
                Halo(s, font, size, pen, whole);
            var color = new Color(s.Fill, new Box(0, y - size * 0.75f, 1, size * 0.8f));
            for (int pass = edge > 0 ? 0 : 1; pass < 2; pass++)
            {
                float at = pen;
                foreach (char c in s.Key)
                {
                    var g = GlyphOf((Font)s.Align, c, size, at, pass == 0 ? edge : 0, out int x);
                    if (g != null)
                        Stamp(g, x + g.X, whole + g.Y, pass == 0 ? new Color(s.Line, default) : color, s.Alpha);
                    at += (font.Width(c) * s.Size + s.Spacing) * scale;
                }
            }
        }

        private void Stamp(Glyph g, int x0, int y0, Color color, float alpha)
        {
            var at = new Zone(x0, y0, x0 + g.Width, y0 + g.Height).And(_clip);
            for (int y = at.Top; y < at.Bottom; y++)
            {
                color.Row(y);
                for (int x = at.Left; x < at.Right; x++)
                    if (g.Cover[(y - y0) * g.Width + x - x0] is not 0 and var cover)
                        Put(ref to.Pixels[y * to.Width + x], color.At(x), cover / 255f * alpha);
            }
        }

        // The light or the shadow of words: their shape, soft.
        private void Halo(Stroke s, FontFile font, float size, float pen, int y)
        {
            int soft = Math.Max(1, (int)MathF.Round(s.Blur * scale * 0.5f)), around = soft * 3;
            int w = (int)((s.Box.W + s.Size * 0.3f) * scale) + 2 * around + 4, h = (int)(size * 1.5f) + 2 * around, x0 = (int)pen - around, y0 = y - (int)(size * 1.1f) - around;
            if (w * (long)h > 4_000_000)
                return;
            var cover = new float[w * h];
            float at = pen;
            foreach (char c in s.Key)
            {
                if (GlyphOf((Font)s.Align, c, size, at, s.Line.A > 0 ? s.Width * scale : 0, out int gx) is { } g)
                    for (int j = 0; j < g.Height; j++)
                        for (int i = 0; i < g.Width; i++)
                            if (gx + g.X + i - x0 is var px && y + g.Y + j - y0 is var py && px >= 0 && py >= 0 && px < w && py < h)
                                cover[py * w + px] = Math.Max(cover[py * w + px], g.Cover[j * g.Width + i] / 255f);
                at += (font.Width(c) * s.Size + s.Spacing) * scale;
            }
            for (int k = 0; k < 3; k++)
                Soften(ref cover, w, h, soft);
            uint color = Premultiplied(s.Shade);
            int drop = (int)MathF.Round(s.Drop * scale);
            var shown = new Zone(x0, y0 + drop, x0 + w, y0 + h + drop).And(_clip);
            for (int j = shown.Top; j < shown.Bottom; j++)
                for (int i = shown.Left; i < shown.Right; i++)
                    if (cover[(j - y0 - drop) * w + i - x0] is > 0.004f and var c)
                        Put(ref to.Pixels[j * to.Width + i], color, Math.Min(c, 1) * s.Alpha);
        }
    }

    private static void Soften(ref float[] from, int w, int h, int r)
    {
        var across = new float[from.Length];
        float part = 1f / (2 * r + 1);
        for (int y = 0; y < h; y++)
        {
            float sum = 0;
            for (int x = -r; x < w; x++)
            {
                if (x + r < w) sum += from[y * w + x + r];
                if (x - r - 1 >= 0) sum -= from[y * w + x - r - 1];
                if (x >= 0) across[y * w + x] = sum * part;
            }
        }
        for (int x = 0; x < w; x++)
        {
            float sum = 0;
            for (int y = -r; y < h; y++)
            {
                if (y + r < h) sum += across[(y + r) * w + x];
                if (y - r - 1 >= 0) sum -= across[(y - r - 1) * w + x];
                if (y >= 0) from[y * w + x] = sum * part;
            }
        }
    }

    // ---- shapes -------------------------------------------------------------------------------------------------------
    // One side of a shape: what it adds to the pixels at its right, row by row.
    private static void Side(float[] sum, int stride, int w, int h, float ax, float ay, float bx, float by)
    {
        if (ay == by)
            return;
        float way = 1;
        if (ay > by)
            (way, ax, ay, bx, by) = (-1, bx, by, ax, ay);
        if (by <= 0 || ay >= h)
            return;
        float lean = (bx - ax) / (by - ay), x = ax;
        if (ay < 0)
            (x, ay) = (ax - ay * lean, 0);
        by = Math.Min(by, h);
        for (int y = (int)ay; y < h && y < by; y++)
        {
            float high = Math.Min(y + 1, by) - Math.Max(y, ay), next = x + lean * high;
            Part(sum, y * stride, w, Math.Min(x, next), Math.Max(x, next), high * way);
            x = next;
        }
    }

    private static void Part(float[] sum, int row, int w, float a, float b, float d)
    {
        // (what is at the left of the place counts whole, what is at its right not at all)
        if (b <= 0) { sum[row] += d; return; }
        if (a >= w) return;
        if (a < 0) { float part = -a / (b - a); sum[row] += d * part; d *= 1 - part; a = 0; }
        if (b > w) { d *= (w - a) / (b - a); b = w; }
        int from = (int)a, to = (int)MathF.Ceiling(b);
        if (to <= from + 1)
        {
            float middle = (a + b) / 2 - from;
            sum[row + from] += d - d * middle;
            sum[row + from + 1] += d * middle;
            return;
        }
        float s = 1 / (b - a), fa = a - from, first = 0.5f * s * (1 - fa) * (1 - fa), fb = b - to + 1, last = 0.5f * s * fb * fb;
        sum[row + from] += d * first;
        if (to == from + 2)
            sum[row + from + 1] += d * (1 - first - last);
        else
        {
            float second = s * (1.5f - fa);
            sum[row + from + 1] += d * (second - first);
            for (int x = from + 2; x < to - 1; x++)
                sum[row + x] += d * s;
            sum[row + to - 1] += d * (1 - (second + (to - from - 3) * s) - last);
        }
        sum[row + to] += d * last;
    }

    // How much of each pixel a line along a shape covers: how far the pixel is from each of its sides.
    private static void Borders(float[] cover, Zone at, float[] p, float half)
    {
        for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
        {
            float ax = p[j], ay = p[j + 1], bx = p[i], by = p[i + 1], dx = bx - ax, dy = by - ay, size = dx * dx + dy * dy, reach = half + 1;
            if (size < 1e-6f && p.Length > 2)
                continue;
            int l = Math.Max(at.Left, (int)(Math.Min(ax, bx) - reach)), r = Math.Min(at.Right, (int)(Math.Max(ax, bx) + reach) + 1), t = Math.Max(at.Top, (int)(Math.Min(ay, by) - reach)), b = Math.Min(at.Bottom, (int)(Math.Max(ay, by) + reach) + 1);
            for (int y = t; y < b; y++)
                for (int x = l; x < r; x++)
                {
                    float px = x + 0.5f - ax, py = y + 0.5f - ay, k = Math.Clamp((px * dx + py * dy) / size, 0, 1), ex = px - k * dx, ey = py - k * dy, far = MathF.Sqrt(ex * ex + ey * ey);
                    float c = Math.Min(Math.Clamp(half + 0.5f - far, 0, 1), 2 * half);
                    ref float was = ref cover[(y - at.Top) * at.Width + x - at.Left];
                    if (c > was)
                        was = c;
                }
        }
    }

    // ---- letters ------------------------------------------------------------------------------------------------------
    private static Glyph GlyphOf(Font font, char c, float size, float at, float edge, out int x)
    {
        // (a quarter of a pixel is enough to place a letter)
        x = (int)MathF.Floor(at);
        int part = (int)((at - x) * 4), q = (int)MathF.Round(size * 4), e = (int)MathF.Round(edge * 4);
        var key = (font, c, q, part, e);
        if (s_glyphs.TryGetValue(key, out var made))
            return made;
        if (s_glyphs.Count > 5000)
            s_glyphs.Clear();
        return s_glyphs[key] = Make(FontFile.Of(font), c, q / 4f, part / 4f, e / 4f);
    }

    private static Glyph Make(FontFile font, char c, float size, float part, float edge)
    {
        var lines = font.Outline(c);
        float l = 1e9f, t = 1e9f, r = -1e9f, b = -1e9f;
        var paths = new List<float[]>();
        foreach (var line in lines)
        {
            var p = new float[line.Count * 2];
            for (int i = 0; i < line.Count; i++)
            {
                float px = line[i].X * size + part, py = -line[i].Y * size;
                (p[i * 2], p[i * 2 + 1]) = (px, py);
                (l, r, t, b) = (Math.Min(l, px), Math.Max(r, px), Math.Min(t, py), Math.Max(b, py));
            }
            if (p.Length >= 6)
                paths.Add(p);
        }
        if (paths.Count == 0)
            return null;
        var at = new Zone((int)MathF.Floor(l - edge) - 1, (int)MathF.Floor(t - edge) - 1, (int)MathF.Ceiling(r + edge) + 1, (int)MathF.Ceiling(b + edge) + 1);
        int stride = at.Width + 2;
        var sum = new float[stride * at.Height];
        foreach (var p in paths)
            for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
                Side(sum, stride, at.Width, at.Height, p[j] - at.Left, p[j + 1] - at.Top, p[i] - at.Left, p[i + 1] - at.Top);
        var cover = new float[at.Width * at.Height];
        for (int y = 0; y < at.Height; y++)
        {
            float all = 0;
            for (int x = 0; x < at.Width; x++)
                cover[y * at.Width + x] = Math.Min(1, Math.Abs(all += sum[y * stride + x]));
        }
        if (edge > 0)
            foreach (var p in paths)
                Borders(cover, at, p, edge);
        return new(at.Left, at.Top, at.Width, at.Height, Array.ConvertAll(cover, v => (byte)(v * 255 + 0.5f)));
    }

    // ---- colors -------------------------------------------------------------------------------------------------------
    private static uint Premultiplied(Ink c)
    {
        uint a = c.A;
        return (c.R * a + 127) / 255 | (c.G * a + 127) / 255 << 8 | (c.B * a + 127) / 255 << 16 | a << 24;
    }

    // (part: of 256)
    private static uint Times(uint c, int part) => (uint)(((c & 0xff00ff) * part >> 8) & 0xff00ff | ((c >> 8 & 0xff00ff) * part) & 0xff00ff00);

    private static void Put(ref uint under, uint over, float cover)
    {
        int part = (int)(cover * 256 + 0.5f);
        if (part <= 0)
            return;
        if (part < 256)
            over = Times(over, part);
        uint a = over >> 24;
        under = a == 255 || under == 0 ? over : over + Times(under, 256 - (int)(a + (a >> 7)));
    }

    // What a shape is filled with, pixel by pixel.
    private struct Color(Paint paint, Box box)
    {
        private uint _now = Premultiplied(paint.From);
        private readonly bool _flat = paint.Flat;
        private int _y;

        public void Row(int y)
        {
            _y = y;
            if (!_flat && paint.Way == Way.Down)
                _now = Premultiplied(paint.From.Mix(paint.To, Math.Clamp((y + 0.5f - box.Y) / box.H, 0, 1)));
        }

        public readonly uint At(int x) => _flat || paint.Way == Way.Down ? _now : Premultiplied(paint.From.Mix(paint.To, Math.Clamp(paint.Way == Way.Right ? (x + 0.5f - box.X) / box.W
            : ((x + 0.5f - box.X) * box.W + (_y + 0.5f - box.Y) * box.H) / (box.W * box.W + box.H * box.H), 0, 1)));
    }

    // A picture at another size (each of its pixels stays sharp, only what is between two is shared), in its tint.
    private static BoardPicture Sized(BoardPicture from, int w, int h, Tint tint, Ink ink)
    {
        var tinted = new uint[from.Pixels.Length];
        for (int i = 0; i < tinted.Length; i++)
        {
            uint c = from.Pixels[i], a = c >> 24;
            if (a == 0)
                continue;
            float r = c & 255, g = c >> 8 & 255, b = c >> 16 & 255, l = r * 0.3f + g * 0.59f + b * 0.11f;
            tinted[i] = Premultiplied(tint switch
            {
                Tint.Gray => new((byte)(l * 0.62f), (byte)(l * 0.62f), (byte)(l * 0.62f), (byte)a),
                Tint.Dark => new(Dim(r), Dim(g), Dim(b), (byte)a),
                Tint.Flat => ink with { A = (byte)(a * ink.A / 255) },
                Tint.Ghost => new((byte)(l * 0.8f), (byte)(l * 0.8f), (byte)(l * 0.8f), (byte)(a * 0.38f)),
                _ => new((byte)r, (byte)g, (byte)b, (byte)a),
            });
            byte Dim(float v) => (byte)((l * 0.7f + v * 0.3f) * 0.36f);
        }
        var to = new uint[w * h];
        float sx = from.Width / (float)w, sy = from.Height / (float)h;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float x0 = x * sx, x1 = Math.Min(x0 + sx, from.Width), y0 = y * sy, y1 = Math.Min(y0 + sy, from.Height), r = 0, g = 0, b = 0, a = 0, all = 0;
                for (int v = (int)y0; v < y1 && v < from.Height; v++)
                    for (int u = (int)x0; u < x1 && u < from.Width; u++)
                    {
                        float part = (Math.Min(u + 1, x1) - Math.Max(u, x0)) * (Math.Min(v + 1, y1) - Math.Max(v, y0));
                        uint c = tinted[v * from.Width + u];
                        (r, g, b, a, all) = (r + part * (c & 255), g + part * (c >> 8 & 255), b + part * (c >> 16 & 255), a + part * (c >> 24), all + part);
                    }
                if (all > 0)
                    to[y * w + x] = (uint)(r / all + 0.5f) | (uint)(g / all + 0.5f) << 8 | (uint)(b / all + 0.5f) << 16 | (uint)(a / all + 0.5f) << 24;
            }
        return new(w, h, to);
    }
}
