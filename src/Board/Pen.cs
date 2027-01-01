namespace Randomizer.Board;

/// <summary>What a command of the pen draws.</summary>
internal enum Mark { Rect, Poly, Ring, Line, Image, Text, Pattern, Glow, Clip, Unclip, Turn, Unturn, Hole, Game, Map }

/// <summary>How a picture is shown.</summary>
internal enum Tint { Full, Gray, Dark, Flat, Ghost }

/// <summary>One thing drawn. What each number is depends on what is drawn (<see cref="Pen"/>).</summary>
internal sealed class Stroke
{
    public Mark Mark;
    public Box Box;
    public float Radius, Width, Size, Spacing, Angle, Sweep, Blur, Drop, Alpha = 1;
    public Paint Fill;
    public Ink Line, Shade;
    public string Key;
    public float[] Points;
    public Tint Tint;
    public int Align;
    public bool Dashed;
}

/// <summary>
/// Draws a scene as a list of simple things (shapes, pictures, words), which the game, a window of its own and a page for a
/// streaming program all show the same way. Nothing here knows where it is shown.
/// </summary>
internal sealed class Pen
{
    public List<Stroke> Strokes { get; } = new();

    /// <summary>Where each part of the scene begins among them (its ground, then its blocks): what changed is drawn again part by part.</summary>
    public List<int> Parts { get; } = new();

    /// <summary>What follows is another part.</summary>
    public void Next() => Parts.Add(Strokes.Count);

    private void Add(Stroke stroke) => Strokes.Add(stroke);

    /// <summary>A rectangle, its corners round or not, with its line inside and its shadow.</summary>
    public void Rect(Box b, Paint fill, float radius = 0, Ink line = default, float width = 0, Ink shade = default, float blur = 0, float drop = 0) =>
        Add(new() { Mark = Mark.Rect, Box = b, Fill = fill, Radius = Math.Min(radius, Math.Min(b.W, b.H) / 2), Line = line, Width = width, Shade = shade, Blur = blur, Drop = drop });

    public void Frame(Box b, Ink line, float width, float radius = 0) => Rect(b, Ink.None, radius, line, width);

    public void Disc(float cx, float cy, float r, Paint fill, Ink line = default, float width = 0) => Rect(new(cx - r, cy - r, 2 * r, 2 * r), fill, r, line, width);

    public void Poly(Paint fill, Ink line, float width, params float[] points) => Add(new() { Mark = Mark.Poly, Box = Around(points), Fill = fill, Line = line, Width = width, Points = points });
    public void Poly(Paint fill, params float[] points) => Poly(fill, default, 0, points);

    private static Box Around(float[] p)
    {
        float l = float.MaxValue, t = l, r = float.MinValue, b = r;
        for (int i = 0; i < p.Length; i += 2)
            (l, r, t, b) = (Math.Min(l, p[i]), Math.Max(r, p[i]), Math.Min(t, p[i + 1]), Math.Max(b, p[i + 1]));
        return new(l, t, r - l, b - t);
    }

    /// <summary>A part of a circle's line, from an angle (0: the top), as far round as said (1: all of it).</summary>
    public void Ring(float cx, float cy, float r, float width, Ink ink, float from = 0, float sweep = 1) =>
        Add(new() { Mark = Mark.Ring, Box = new(cx, cy, 0, 0), Radius = r, Width = width, Line = ink, Angle = from, Sweep = sweep });

    public void Line(float x1, float y1, float x2, float y2, float width, Ink ink, bool dashed = false) =>
        Add(new() { Mark = Mark.Line, Points = [x1, y1, x2, y2], Width = width, Line = ink, Dashed = dashed });

    /// <summary>A picture of the game or the mod (<see cref="BoardArt"/>), its pixels kept whole.</summary>
    public void Image(string key, Box b, Tint tint = Tint.Full, Ink ink = default, float alpha = 1)
    {
        if (key != null)
            Add(new() { Mark = Mark.Image, Key = key, Box = b, Tint = tint, Line = ink, Alpha = alpha });
    }

    /// <summary>A pattern repeated over a place, in one color (<see cref="Patterns"/>).</summary>
    public void Pattern(string name, Box b, Ink ink, float size = 1) => Add(new() { Mark = Mark.Pattern, Key = name, Box = b, Line = ink, Size = size });

    /// <summary>A light, the strongest in its middle, none at its edge.</summary>
    public void Glow(Box b, Ink ink) => Add(new() { Mark = Mark.Glow, Box = b, Line = ink });

    public void Clip(Box b, float radius = 0) => Add(new() { Mark = Mark.Clip, Box = b, Radius = radius });
    public void Unclip() => Add(new() { Mark = Mark.Unclip });

    /// <summary>What follows is turned round a point, in degrees.</summary>
    public void Turn(float degrees, float cx, float cy) => Add(new() { Mark = Mark.Turn, Box = new(cx, cy, 0, 0), Angle = degrees });
    public void Unturn() => Add(new() { Mark = Mark.Unturn });

    /// <summary>A place left empty for what another program shows there: a camera, a chat, another player's game.</summary>
    public void Hole(Box b, string what, float radius = 0)
    {
        radius = Math.Min(radius, Math.Min(b.W, b.H) / 2);
        if (Example is { } example)
        {
            Clip(b, radius);
            example.Invoke(this, b, what);
            Unclip();
        }
        else
            Add(new() { Mark = Mark.Hole, Box = b, Key = what, Radius = radius });
    }

    /// <summary>What is drawn where the game, a camera or the chat will be, for an example; null: these places are left empty.</summary>
    public Action<Pen, Box, string> Example { get; init; }

    /// <summary>Where the game's picture goes.</summary>
    public void Game(Box b)
    {
        if (Example != null)
            Hole(b, "");
        else
            Add(new() { Mark = Mark.Game, Box = b });
    }

    /// <summary>One of the two worlds, seen from above.</summary>
    public void Map(Box b, bool dark) => Add(new() { Mark = Mark.Map, Box = b, Key = dark ? "dark" : "light" });

    // ---- words --------------------------------------------------------------------------------------------------------
    /// <summary>Words on one line in a place: at its left (-1), middle (0) or right (1), in the middle of its height; smaller when they are too long for it.</summary>
    /// <returns>Their width.</returns>
    public float Text(string text, Box b, Type type, int align = -1, float alpha = 1)
    {
        if (string.IsNullOrEmpty(text) || b.W <= 0)
            return 0;
        if (type.Upper)
            text = text.ToUpperInvariant();
        float size = Math.Min(type.Size, b.H / 0.72f), wide = Width(text, type with { Size = size });
        if (wide > b.W + 0.5f)
        {
            size *= Math.Max(b.W / wide, 0.5f);
            wide = Width(text, type with { Size = size });
            while (wide > b.W + 0.5f && text.Length > 2)
                wide = Width(text = text.TrimEnd('…')[..^1].TrimEnd() + "…", type with { Size = size });
        }
        float x = align < 0 ? b.X : align > 0 ? b.Right - wide : b.Cx - wide / 2, y = b.Cy + FontFile.Of(type.Font).Cap * size / 2;
        Add(new() { Mark = Mark.Text, Key = text, Box = new(x, y, wide, size), Size = size, Spacing = type.Spacing * size, Fill = type.Fill, Line = type.Edge, Width = type.EdgeWidth * size, Shade = type.Shade,
            Drop = type.Drop * size, Blur = type.Blur * size, Align = (int)type.Font, Alpha = alpha });
        return wide;
    }

    public static float Width(string text, Type type) => FontFile.Of(type.Font).Width(type.Upper ? text.ToUpperInvariant() : text) * type.Size + Math.Max(0, text.Length - 1) * type.Spacing * type.Size;
}

/// <summary>How words are written. The sizes beside the letters' own are parts of it.</summary>
internal readonly record struct Type(Font Font, float Size, Paint Fill)
{
    public float Spacing { get; init; }
    public bool Upper { get; init; }
    public Ink Edge { get; init; }
    public float EdgeWidth { get; init; }
    public Ink Shade { get; init; }
    public float Drop { get; init; }
    public float Blur { get; init; }
    public Type At(float size) => this with { Size = size };
    public Type In(Paint fill) => this with { Fill = fill };
}
