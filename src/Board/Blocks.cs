namespace Randomizer.Board;

/// <summary>What a place of a scene shows.</summary>
internal enum Block
{
    Game, Camera, Items, Dungeons, Clock, Goal, Places, Finds, LastFind, LightMap, DarkMap, Maps, Seed, Words, Name, Stats, Chat, Rival, Camera2, Picture,
}

/// <summary>A place of a scene and what it shows.</summary>
internal sealed record Part(Block Block, Box Box)
{
    /// <summary>The player's words (<see cref="Block.Words"/>), or the title instead of the block's own ("": none).</summary>
    public string Words { get; init; }
    /// <summary>Drawn without its ground and its edge.</summary>
    public bool Bare { get; init; }
    /// <summary>A camera in a circle.</summary>
    public bool Round { get; init; }
    /// <summary>The look of this one only, when it is not the design's.</summary>
    public Cell? Cell { get; init; }
    public DungeonLook? Dungeons { get; init; }
    public Edge? Edge { get; init; }
}

/// <summary>What the player chose beside the scene and the design.</summary>
internal sealed record Looks
{
    public Cell? Cell { get; init; }
    public Edge? Frame { get; init; }
    public Edge? PanelEdge { get; init; }
    public Clock? Clock { get; init; }
    public Heading? Heading { get; init; }
    public DungeonLook? Dungeons { get; init; }
    public Font? TitleFont { get; init; }
    public SlotOrder Order { get; init; } = SlotOrder.Race;
    public HashSet<string> Hidden { get; init; } = new();
    public bool Tenths { get; init; } = true;
    public Ink? Color { get; init; }
    /// <summary>How solid the blocks' ground is (1: as the design has it).</summary>
    public float Solid { get; init; } = 1;
    public string Title { get; init; } = "";
    public string Name { get; init; } = "";
    public string Words { get; init; } = "";
    /// <summary>What a camera's place is filled with, for a streaming program that takes a color out; null: dark.</summary>
    public Ink? Key { get; init; }
    /// <summary>What a case does as its item is found.</summary>
    public Motion Motion { get; init; } = Motion.Bounce;
    /// <summary>The finds show everything, the rupees and the arrows too.</summary>
    public bool EveryFind { get; init; }
}

/// <summary>Draws the blocks of a scene.</summary>
internal static class Blocks
{
    public static string Name(Block block) => block switch
    {
        Block.Game => "The game", Block.Camera => "Camera", Block.Items => "Items", Block.Dungeons => "Dungeons", Block.Clock => "Time", Block.Goal => "Goal", Block.Places => "Places opened", Block.Finds => "Finds", Block.LastFind => "Last find",
        Block.LightMap => "Light world", Block.DarkMap => "Dark world", Block.Maps => "Both maps", Block.Seed => "Seed code", Block.Words => "My words", Block.Name => "My name", Block.Stats => "Numbers", Block.Chat => "Room for the chat",
        Block.Rival => "Another player's game", Block.Camera2 => "Second camera", Block.Picture => "Empty place", _ => block.ToString(),
    };

    public static void Draw(Pen p, Part part, Design d, BoardState s, Looks looks)
    {
        var b = part.Box;
        switch (part.Block)
        {
            case Block.Game:
            {
                var (inside, _) = Edges.Draw(p, b, part.Edge ?? d.Frame, d);
                p.Game(inside);
                return;
            }
            case Block.Camera or Block.Camera2 or Block.Rival or Block.Chat:
            {
                string what = part.Block switch { Block.Camera => "Camera", Block.Camera2 => "Second camera", Block.Rival => "The other game", _ => "Chat" };
                if (part.Round)
                {
                    float r = Math.Min(b.W, b.H) / 2, t = Math.Max(6, r * 0.07f);
                    p.Hole(new(b.Cx - r + t * 0.6f, b.Cy - r + t * 0.6f, 2 * r - t * 1.2f, 2 * r - t * 1.2f), what, r);
                    if (d.Frame == Edge.Neon)
                        p.Ring(b.Cx, b.Cy, r, t * 1.6f, d.EdgeInk.Fade(0.25f));
                    p.Ring(b.Cx, b.Cy, r - t / 2, t, d.EdgeInk.A > 0 ? d.EdgeInk : d.Accent);
                    p.Ring(b.Cx, b.Cy, r - t / 2, t * 0.3f, d.EdgeInk.Light(0.6f));
                    p.Ring(b.Cx, b.Cy, r - t * 0.5f, t * 1.5f, d.Accent, 0.56f, 0.13f);
                    return;
                }
                var (inside, radius) = Edges.Draw(p, b, part.Edge ?? d.Frame, d, Math.Clamp(Math.Min(b.W, b.H) / 280, 0.45f, 1));
                p.Hole(inside, what, radius);
                return;
            }
            case Block.Name:
                Plate(p, b, d, looks.Name.Length > 0 ? looks.Name : s.Player);
                return;
        }

        var room = b;
        if (!part.Bare)
            room = Panel(p, b, d, looks.Solid);
        string title = part.Words ?? part.Block switch
        {
            Block.Items => "Items", Block.Dungeons => "Dungeons", Block.Finds => "Finds", Block.Goal => "", Block.LightMap => "Light world", Block.DarkMap => "Dark world", Block.Stats => "", Block.Seed => "", _ => "",
        };
        if (part.Block != Block.Words && title.Length > 0 && d.Heading != Heading.None && room.H > 190)
            room = Head(p, room, d, title);
        switch (part.Block)
        {
            case Block.Items: Items(p, room, d, s, looks, part.Cell ?? d.Cell); break;
            case Block.Dungeons: Dungeons(p, room, d, s, part.Dungeons ?? d.Dungeons); break;
            case Block.Clock: Clocks.Draw(p, room.In(Math.Min(10, room.W * 0.04f), room.H * 0.08f), d.Clock, d, s.Time, looks.Tenths); break;
            case Block.Goal: Goal(p, room, d, s); break;
            case Block.Places: Progress(p, room, d, s); break;
            case Block.Finds: Finds(p, room, d, s, looks); break;
            case Block.LastFind: Last(p, room, d, s, looks); break;
            case Block.LightMap: Map(p, room.Square, d, s, false); break;
            case Block.DarkMap: Map(p, room.Square, d, s, true); break;
            case Block.Maps:
            {
                bool wide = room.W > room.H;
                float gap = Math.Min(room.W, room.H) * 0.03f;
                Map(p, wide ? room.Column(0, 2, gap).Square : room.Row(0, 2, gap).Square, d, s, false);
                Map(p, wide ? room.Column(1, 2, gap).Square : room.Row(1, 2, gap).Square, d, s, true);
                break;
            }
            case Block.Seed: Seed(p, room, d, s); break;
            case Block.Words: Words(p, room, d, part.Words ?? looks.Words); break;
            case Block.Stats: Stats(p, room, d, s); break;
            case Block.Picture: p.Hole(room, "Empty place"); break;
        }
    }

    // ---- grounds and titles -------------------------------------------------------------------------------------------
    private static Box Panel(Pen p, Box b, Design d, float solid)
    {
        if (d.Clear)
            return b;
        float size = d.PanelEdgeSize * Math.Clamp(Math.Min(b.W, b.H) / 130, 0.5f, 1);
        float radius = d.PanelEdge switch
        {
            Edge.Bubble => 30 * size, Edge.Neon => Math.Max(d.Radius, 10 * size), Edge.Stitch => Math.Max(d.Radius, 10 * size) + Edges.Thick(Edge.Stitch) * size, Edge.Screen => 39 * size, Edge.None or Edge.Line or Edge.Double or Edge.Vines or Edge.Stars => d.Radius, _ => 0,
        };
        if (d.PanelEdge == Edge.Cut)
        {
            float c = Math.Min(28 * size, Math.Min(b.W, b.H) * 0.25f);
            p.Poly(d.Panel.Fade(solid), b.X, b.Y, b.Right - c, b.Y, b.Right, b.Y + c, b.Right, b.Bottom, b.X + c, b.Bottom, b.X, b.Bottom - c);
        }
        else if (d.PanelEdge == Edge.Circuit)
        {
            float c = Math.Min(26 * size, Math.Min(b.W, b.H) * 0.2f), m = 6 * size;
            var q = b.In(m);
            p.Poly(d.Panel.Fade(solid), q.X + c, q.Y, q.Right - c, q.Y, q.Right, q.Y + c, q.Right, q.Bottom - c, q.Right - c, q.Bottom, q.X + c, q.Bottom, q.X, q.Bottom - c, q.X, q.Y + c);
        }
        else
            p.Rect(d.PanelEdge is Edge.Pixel ? b.In(4 * size) : b, d.Panel.Fade(solid), radius, default, 0, d.Shade, d.Shade.A > 0 ? 18 : 0, d.Shade.A > 0 ? 6 : 0);
        if (d.PanelPattern != null && solid > 0.5f)
            p.Pattern(d.PanelPattern, b.In(Edges.Thick(d.PanelEdge) * size * 0.5f), d.PanelPatternInk);
        var (inside, _) = Edges.Draw(p, b, d.PanelEdge, d, size);
        float pad = Math.Clamp(Math.Min(b.W, b.H) * 0.05f, 4, 16);
        return inside.In(pad, pad * 0.85f);
    }

    private static Box Head(Pen p, Box b, Design d, string title)
    {
        float h = Math.Clamp(b.H * 0.1f, 26, 42);
        var (head, rest) = b.Top(h, h * 0.22f);
        var type = d.Title(h * 0.72f);
        float wide = Pen.Width(title, type);
        switch (d.Heading)
        {
            case Heading.Filled:
                p.Rect(head, new(d.Accent, d.Accent.Mix(d.Panel.Middle, 0.25f), Way.Right), Math.Min(d.Radius, h * 0.3f));
                p.Text(title, head.In(h * 0.35f, 0), type.In(d.Accent.Luma > 0.32f ? d.Panel.Middle.Luma > 0.4f ? Ink.Black : d.Panel.To.Dark(0.4f) : Ink.White) with { Shade = default });
                break;
            case Heading.Ribbon:
            {
                float w = Math.Min(wide + h * 2.4f, b.W), x = b.Cx - w / 2, t = h * 0.34f;
                var ink = d.EdgeInk2 == d.Accent ? d.CellOn.Middle : d.Kind == DesignKind.Show ? d.CellOn.Middle : d.CellOn.Middle;
                Ink cloth = d.Accent2.Against(d.Panel.Middle) > 2 && d.Id == "comic" ? d.Accent : ink;
                p.Poly(cloth.Dark(0.35f), x - t, head.Y + h * 0.18f, x + t, head.Y + h * 0.18f, x + t, head.Bottom + h * 0.1f, x - t, head.Bottom + h * 0.1f, x - t * 0.3f, head.Cy + h * 0.14f);
                p.Poly(cloth.Dark(0.35f), x + w + t, head.Y + h * 0.18f, x + w - t, head.Y + h * 0.18f, x + w - t, head.Bottom + h * 0.1f, x + w + t, head.Bottom + h * 0.1f, x + w + t * 0.3f, head.Cy + h * 0.14f);
                p.Rect(new(x, head.Y, w, h * 0.94f), new(cloth.Light(0.14f), cloth.Dark(0.08f)), 0, cloth.Dark(0.5f), 1.5f);
                p.Text(title, new(x, head.Y, w, h * 0.94f), type.In(cloth.Luma > 0.32f ? 0x241408 : 0xFFF8E8) with { Shade = default }, 0);
                break;
            }
            case Heading.Under:
                p.Text(title, head, type);
                p.Rect(new(head.X, head.Bottom - 2, head.W, 2), new(d.Accent, d.Accent.Fade(0.1f), Way.Right));
                break;
            case Heading.Tab:
            {
                float w = Math.Min(wide + h * 1.1f, b.W);
                p.Poly(d.Accent, head.X, head.Bottom, head.X, head.Y, head.X + w - h * 0.5f, head.Y, head.X + w, head.Bottom);
                p.Rect(new(head.X, head.Bottom - 3, head.W, 3), d.Accent);
                p.Text(title, new(head.X + h * 0.32f, head.Y, w - h * 0.6f, h - 2), type.In(d.Accent.Luma > 0.32f ? 0x101420 : Ink.White) with { Shade = default });
                break;
            }
            case Heading.Brackets:
                p.Text("[ " + title + " ]", head, type);
                break;
            case Heading.Diamonds:
            {
                p.Text(title, head, type, 0);
                float side = (b.W - wide) / 2 - h * 0.5f;
                if (side > h)
                    foreach (int k in new[] { -1, 1 })
                    {
                        float from = b.Cx + k * (wide / 2 + h * 0.4f), to = b.Cx + k * (b.W / 2 - 4);
                        p.Line(from + k * h * 0.3f, head.Cy, to, head.Cy, 1.6f, d.Accent.Fade(0.6f));
                        Edges.Diamond(p, from + k * h * 0.1f, head.Cy, h * 0.13f, d.Accent);
                    }
                break;
            }
            default:
                p.Text(title, head, type);
                break;
        }
        return rest;
    }

    private static void Plate(Pen p, Box b, Design d, string name)
    {
        if (d.Clear)
        {
            p.Text(name, b, d.Title(b.H * 0.7f) with { Edge = Ink.Black, EdgeWidth = 0.14f }, 0);
            return;
        }
        float cut = b.H * 0.32f;
        switch (d.Heading)
        {
            case Heading.Ribbon or Heading.Diamonds:
                p.Poly(d.CellOn, d.CellLine, 2, b.X, b.Y, b.Right, b.Y, b.Right - cut, b.Cy, b.Right, b.Bottom, b.X, b.Bottom, b.X + cut, b.Cy);
                break;
            case Heading.Tab or Heading.Filled:
                p.Poly(d.Accent, b.X + cut, b.Y, b.Right, b.Y, b.Right - cut, b.Bottom, b.X, b.Bottom);
                break;
            default:
                p.Rect(b, d.Panel, Math.Min(d.Radius, b.H / 2), d.EdgeInk, 2.5f);
                break;
        }
        bool filled = d.Heading is Heading.Tab or Heading.Filled;
        Ink ground = filled ? d.Accent : d.Heading is Heading.Ribbon or Heading.Diamonds ? d.CellOn.Middle : d.Panel.Middle;
        Ink on = ground.Luma > 0.32f ? (d.Text.Luma < 0.3f ? d.Text : 0x1A120A) : d.Text.Luma > 0.4f ? d.Text : Ink.White;
        p.Text(name, b.In(cut * 1.3f, 0), d.Title(b.H * 0.6f).In(on) with { Shade = default }, 0);
    }

    // ---- items --------------------------------------------------------------------------------------------------------
    private static void Items(Pen p, Box b, Design d, BoardState s, Looks looks, Cell cell)
    {
        var slots = Cases.In(looks.Order).Where(slot => !looks.Hidden.Contains(slot.Id)).ToArray();
        float shape = Cells.Shape(cell);
        var (columns, rows, w, h, gapX, gapY) = Grid(b, slots.Length, shape, cell is Cell.Bare or Cell.Outline or Cell.Silhouette ? 0.06f : 0.1f);
        float x0 = b.Cx - (columns * w + (columns - 1) * gapX) / 2, y0 = b.Cy - (rows * h + (rows - 1) * gapY) / 2;
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            int level = s.Level(slot), row = i / columns, inRow = Math.Min(columns, slots.Length - row * columns);
            float off = (columns - inRow) * (w + gapX) / 2;
            if (cell == Cell.List)
                off = 0;
            string picture = slot.Counts ? (s.Bottles.Count > 0 ? s.Bottles[^1] : slot.Pictures[0]) : slot.Pictures[Math.Clamp(level - 1, 0, slot.Pictures.Length - 1)];
            string number = slot.Counts ? level > 0 ? level.ToString() : null : slot.Pictures.Length > 1 && level > 0 && !slot.Plain ? level.ToString() : null;
            var box = new Box(x0 + off + i % columns * (w + gapX), y0 + row * (h + gapY), w, h);
            bool fresh = s.Fresh.TryGetValue(slot.Id, out float moment) && looks.Motion != Motion.None;
            if (fresh)
                box = Motions.Before(p, box, looks.Motion, d, moment);
            Cells.Draw(p, box, cell, d, picture, slot.Name, level > 0, number, i);
            if (fresh)
                Motions.After(p, box, looks.Motion, d, moment);
        }
    }

    /// <summary>The columns and rows that make the cases of a shape the largest in a place.</summary>
    public static (int Columns, int Rows, float W, float H, float GapX, float GapY) Grid(Box b, int count, float shape, float gap)
    {
        (int, int, float, float, float, float) best = (1, count, 0, 0, 0, 0);
        float most = 0;
        for (int columns = 1; columns <= count; columns++)
        {
            int rows = (count + columns - 1) / columns;
            float h = Math.Min(b.H / (rows + gap * (rows - 1)), b.W / (columns * shape + gap * (columns - 1))), full = count / (float)(columns * rows);
            float worth = h * (0.9f + 0.1f * full);
            if (worth > most)
                (most, best) = (worth, (columns, rows, h * shape, h, h * gap, h * gap));
        }
        // (what is left is shared between them, a little)
        var (c, r, w2, h2, gx, gy) = best;
        gx = Math.Min(gx * 2.2f, c > 1 ? (b.W - c * w2) / (c - 1) : 0);
        gy = Math.Min(gy * 2.2f, r > 1 ? (b.H - r * h2) / (r - 1) : 0);
        return (c, r, w2, h2, gx, gy);
    }

    // ---- dungeons -----------------------------------------------------------------------------------------------------
    private static void Dungeons(Pen p, Box b, Design d, BoardState s, DungeonLook look)
    {
        var all = s.Dungeons;
        switch (look)
        {
            case DungeonLook.Table:
            {
                int columns = b.W / b.H > 1.7f ? 2 : 1;
                if (b.W / b.H > 3.6f)
                    columns = 3;
                int rows = (all.Count + columns - 1) / columns;
                for (int i = 0; i < all.Count; i++)
                    Line(p, b.Column(i / rows, columns, b.H * 0.05f).Row(i % rows, rows), d, all[i], i % rows % 2 == 1);
                break;
            }
            case DungeonLook.Bosses:
                Each(all.Where(x => x.Boss != null).ToList(), 0.82f, (x, q, n) =>
                {
                    float side = Math.Min(q.W, q.H * 0.8f);
                    var box = new Box(q.Cx - side / 2, q.Y, side, side);
                    Cells.Draw(p, box, d.Cell is Cell.Card or Cell.List or Cell.Bookmark ? Cell.Tile : d.Cell, d, x.Boss, x.Name, x.Beaten, null, n);
                    Prize(p, new(box.Right - side * 0.42f, box.Y - side * 0.06f, side * 0.46f, side * 0.46f), d, x, true);
                    p.Text(x.Letters, new(q.X, q.Y + side * 1.02f, q.W, q.H - side * 1.02f), d.Number(q.H * 0.2f).In(x.Beaten ? d.Dim : d.Text), 0);
                });
                break;
            case DungeonLook.Prizes:
                Each(all.Where(x => x.Prize != "").ToList(), 0.82f, (x, q, n) =>
                {
                    float side = Math.Min(q.W, q.H * 0.8f);
                    var box = new Box(q.Cx - side / 2, q.Y, side, side);
                    Cells.Draw(p, box, d.Cell is Cell.Card or Cell.List or Cell.Bookmark ? Cell.Coin : d.Cell, d, x.Prize, x.Name, x.Beaten, null, n);
                    if (x.Prize == null)
                        p.Text("?", box, d.Number(side * 0.6f).In(d.Dim), 0);
                    else if (!x.Beaten)
                        p.Image(x.Prize, Cells.Whole(box.In(side * 0.2f)), Tint.Full, default, 0.5f);
                    p.Text(x.Letters, new(q.X, q.Y + side * 1.02f, q.W, q.H - side * 1.02f), d.Number(q.H * 0.2f).In(x.Beaten ? d.Dim : d.Text), 0);
                });
                break;
            case DungeonLook.Letters:
                Each(all, 0.9f, (x, q, _) =>
                {
                    var (top, foot) = q.Top(q.H * 0.5f);
                    p.Text(x.Letters, top, d.Number(top.H * 0.9f).In(x.Beaten ? d.Accent : d.Text), 0);
                    if (x.Prize == "") Count(p, foot, x, d.Number(foot.H * 0.7f).In(x.Left == 0 ? d.Dim : d.Good), d);
                    else Prize(p, foot.Square, d, x, false);
                });
                break;
            case DungeonLook.Cards:
                Each(all, 1.5f, (x, q, _) =>
                {
                    float pad = q.H * 0.08f, r = Math.Min(d.Radius, q.H * 0.12f);
                    p.Rect(q, x.Beaten ? d.CellOn : d.CellOff, r, x.Beaten ? d.CellLine : d.CellLine.Fade(0.45f), Math.Max(1.5f, q.H * 0.02f));
                    Ink on = Read(d, x.Beaten ? d.CellOn : d.CellOff);
                    p.Text(x.Letters, new(q.X + pad * 1.4f, q.Y + pad, q.W * 0.5f, q.H * 0.42f), d.Title(q.H * 0.42f).In(on) with { Shade = default });
                    Prize(p, new(q.Right - q.H * 0.5f - pad, q.Y + pad * 0.6f, q.H * 0.5f, q.H * 0.5f), d, x, false);
                    Marks(p, new(q.X + pad * 1.4f, q.Y + q.H * 0.58f, q.W - pad * 2.4f, q.H * 0.32f), d, x, on);
                });
                break;
            default:
                Each(all, 0.84f, (x, q, _) =>
                {
                    float side = Math.Min(q.W, q.H * 0.82f), r = side * 0.44f, cy = q.Y + side / 2, done = x.Places == 0 ? x.Beaten ? 1 : 0 : 1 - x.Left / (float)x.Places;
                    p.Disc(q.Cx, cy, r * 0.84f, x.Beaten ? d.CellOn : d.CellOff);
                    p.Ring(q.Cx, cy, r, r * 0.2f, d.CellLine.Fade(0.25f));
                    if (done > 0)
                        p.Ring(q.Cx, cy, r, r * 0.2f, x.Left == 0 ? d.Good : d.Accent, 0, done);
                    if (x.Prize == "") Count(p, new(q.Cx - r, cy - r, 2 * r, 2 * r), x, d.Number(r * 0.9f).In(Read(d, x.Beaten ? d.CellOn : d.CellOff)), d);
                    else Prize(p, new(q.Cx - r * 0.58f, cy - r * 0.58f, r * 1.16f, r * 1.16f), d, x, false);
                    p.Text(x.Letters, new(q.X, q.Y + side * 0.99f, q.W, q.H - side * 0.99f), d.Number(q.H * 0.19f).In(d.Text), 0);
                });
                break;
        }

        void Each(List<DungeonState> list, float shape, Action<DungeonState, Box, int> draw)
        {
            var (columns, rows, w, h, gx, gy) = Grid(b, list.Count, shape, 0.09f);
            float x0 = b.Cx - (columns * w + (columns - 1) * gx) / 2, y0 = b.Cy - (rows * h + (rows - 1) * gy) / 2;
            for (int i = 0; i < list.Count; i++)
            {
                int row = i / columns, inRow = Math.Min(columns, list.Count - row * columns);
                draw(list[i], new(x0 + (columns - inRow) * (w + gx) / 2 + i % columns * (w + gx), y0 + row * (h + gy), w, h), i);
            }
        }
    }

    private static Ink Read(Design d, Paint ground) => ground.Middle.A < 90 ? d.Text : ground.Middle.Luma > 0.32f ? d.Text.Luma < 0.3f ? d.Text : 0x20140A : d.Text.Luma > 0.4f ? d.Text : 0xFFF8EC;

    private static void Prize(Pen p, Box b, Design d, DungeonState x, bool small)
    {
        if (x.Prize == "")
            return;
        if (x.Prize == null)
        {
            if (!small)
                p.Text("?", b, d.Number(b.H * 0.8f).In(d.Dim), 0);
            return;
        }
        // (bare on a boss's case: its edge tells it from what is under it)
        var at = Cells.Whole(b);
        if (small)
            foreach (var (dx, dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
                p.Image(x.Prize, at.Move(dx * at.W / 16, dy * at.W / 16), Tint.Flat, Ink.Black.Fade(0.8f));
        p.Image(x.Prize, at, Tint.Full, default, x.Beaten || small ? 1 : 0.95f);
        if (x.Beaten && !small)
            Tick(p, b.Right - b.W * 0.1f, b.Bottom - b.H * 0.16f, b.H * 0.19f, d);
    }

    // A dungeon without a prize: the places left there, or that it is beaten when they are not counted (the original game).
    private static void Count(Pen p, Box b, DungeonState x, Type number, Design d)
    {
        if (x.Places > 0)
            p.Text(x.Left.ToString(), b, number, 0);
        else if (x.Beaten)
            Tick(p, b.Cx, b.Cy, Math.Min(b.W, b.H) * 0.3f, d);
    }

    private static void Tick(Pen p, float x, float y, float r, Design d)
    {
        p.Disc(x, y, r, d.Good, Ink.Black.Fade(0.6f), Math.Max(1, r * 0.12f));
        Ink on = d.Good.Luma > 0.3f ? 0x0C1408 : Ink.White;
        p.Line(x - r * 0.48f, y + r * 0.02f, x - r * 0.1f, y + r * 0.42f, r * 0.26f, on);
        p.Line(x - r * 0.1f, y + r * 0.42f, x + r * 0.5f, y - r * 0.38f, r * 0.26f, on);
    }

    // The places left, the keys, what it has: small pictures with their numbers.
    private static void Marks(Pen p, Box b, Design d, DungeonState x, Ink on)
    {
        float at = b.X, h = b.H;
        if (x.Places > 0)
        {
            Chest(p, new(at, b.Y, h, h), x.Left == 0, d);
            at += h * 1.15f;
            at += p.Text(x.Left.ToString(), new(at, b.Y, h * 1.3f, h), d.Number(h * 0.95f).In(x.Left == 0 ? on.Fade(0.55f) : on)) + h * 0.35f;
        }
        if (x.AllKeys > 0 && at + h * 1.6f < b.Right)
        {
            p.Image("KeyP1", Cells.Whole(new(at, b.Y, h, h)), x.Keys > 0 ? Tint.Full : d.Missing, on.Fade(0.35f));
            at += h * 1.02f;
            at += p.Text(x.Keys.ToString(), new(at, b.Y, h * 1.3f, h), d.Number(h * 0.95f).In(x.Keys > 0 ? on : on.Fade(0.55f))) + h * 0.35f;
        }
        if (x.HasBigKey && at + h < b.Right + h * 0.2f)
        {
            p.Image("BigKeyP1", Cells.Whole(new(at, b.Y, h, h)), x.BigKey ? Tint.Full : d.Missing, on.Fade(0.35f));
            at += h * 1.2f;
        }
        if (x.Medallion != null && at + h < b.Right + h * 0.2f)
        {
            if (x.Medallion == "?") p.Text("?", new(at, b.Y, h, h), d.Number(h * 0.95f).In(on), 0);
            else p.Image(x.Medallion, Cells.Whole(new(at, b.Y, h, h)));
        }
    }

    /// <summary>A little chest, closed or open.</summary>
    public static void Chest(Pen p, Box b, bool open, Design d)
    {
        float w = b.W * 0.84f, h = b.H * 0.7f, x = b.Cx - w / 2, y = b.Cy - h / 2, line = Math.Max(1.2f, b.H * 0.06f);
        Ink wood = open ? 0x6C5A48 : 0xB06830, dark = open ? 0x2C241C : 0x3C1C08, gold = open ? 0x9C8C6C : 0xFFD048;
        p.Rect(new(x, y + h * 0.36f, w, h * 0.64f), new(wood, wood.Dark(0.3f)), line, dark, line);
        if (open)
            p.Poly(dark, dark, line, x + w * 0.06f, y + h * 0.36f, x + w * 0.02f, y, x + w * 0.98f, y, x + w * 0.94f, y + h * 0.36f);
        else
        {
            p.Rect(new(x, y, w, h * 0.46f), new(wood.Light(0.2f), wood), h * 0.2f, dark, line);
            p.Rect(new(x + w * 0.4f, y + h * 0.3f, w * 0.2f, h * 0.3f), gold, 1, dark, line * 0.7f);
        }
    }

    private static void Line(Pen p, Box r, Design d, DungeonState x, bool odd)
    {
        if (odd)
            p.Rect(r, d.Text.Fade(0.06f), Math.Min(d.Radius, r.H * 0.3f));
        float h = r.H * 0.84f, y = r.Cy - h / 2, at = r.X + r.H * 0.2f;
        Ink on = x.Beaten ? d.Accent : d.Text;
        bool named = r.W > r.H * 11;
        float wide = named ? Math.Max(r.W * 0.34f, r.H * 4) : r.H * 1.45f;
        p.Text(named ? x.Name : x.Letters, new(at, r.Y, wide - r.H * 0.2f, r.H), (named ? d.Body(r.H * 0.6f) : d.Number(r.H * 0.74f)).In(on));
        at += wide;
        Prize(p, new(at, y, h, h), d, x, false);
        at += r.H * 1.15f;
        if (x.Boss != null && r.Right - at > r.H * 5.4f)
        {
            p.Image(x.Boss, Cells.Whole(new(at, y, h, h)), x.Beaten ? Tint.Full : d.Missing, d.Dim.Fade(0.45f));
            at += r.H * 1.15f;
        }
        Marks(p, new(at, r.Cy - h * 0.44f, r.Right - at, h * 0.88f), d, x, d.Text);
    }

    // ---- the rest -----------------------------------------------------------------------------------------------------
    private static void Goal(Pen p, Box b, Design d, BoardState s)
    {
        if (b.H < 64)
        {
            // one line: the picture, the numbers, the words
            float h = b.H;
            p.Image(s.GoalPicture, Cells.Whole(new(b.X, b.Y, h, h)));
            float at = b.X + h * 1.1f;
            if (s.GoalNeed != 0)
                at += p.Text($"{s.GoalHave}/{(s.GoalNeed < 0 ? "?" : s.GoalNeed)}", new(at, b.Y, b.W * 0.4f, h), d.Number(h * 0.8f).In(d.Accent)) + h * 0.35f;
            p.Text(s.Goal, new(at, b.Y, b.Right - at, h), d.Body(h * 0.56f));
            return;
        }
        var (words, rest) = b.Top(Math.Min(b.H * 0.36f, 40), b.H * 0.06f);
        float count = s.GoalNeed == 0 ? 0 : p.Text($"{s.GoalHave} / {(s.GoalNeed < 0 ? "?" : s.GoalNeed)}", words, d.Number(words.H * 0.86f), 1) + words.H * 0.4f;
        p.Text(s.Goal, words with { W = b.W - count }, d.Title(words.H * 0.72f));
        int n = Math.Min(s.GoalNeed, 12);
        if (s.GoalNeed is > 0 and <= 12)
        {
            float side = Math.Min(rest.H, rest.W / (n + 0.12f * (n - 1))), gap = n > 1 ? Math.Min(side * 0.5f, (rest.W - n * side) / (n - 1)) : 0, x = rest.Cx - (n * side + (n - 1) * gap) / 2;
            for (int i = 0; i < n; i++)
                p.Image(s.GoalPicture, Cells.Whole(new(x + i * (side + gap), rest.Cy - side / 2, side, side)), i < s.GoalHave ? Tint.Full : d.Missing, d.Dim.Fade(0.4f));
        }
        else if (s.GoalNeed > 0)
            Bar(p, new(rest.X, rest.Cy - Math.Min(rest.H * 0.3f, 14), rest.W, Math.Min(rest.H * 0.6f, 28)), d, s.GoalHave / (float)s.GoalNeed);
        else
            p.Image(s.GoalPicture, Cells.Whole(new(rest.Cx - rest.H / 2, rest.Y, rest.H, rest.H)));
    }

    private static void Bar(Pen p, Box b, Design d, float part)
    {
        float r = Math.Min(d.Radius > 0 ? b.H / 2 : 0, b.H / 2);
        p.Rect(b, d.CellOff.Middle.A < 40 ? Ink.Black.Fade(0.4f) : d.CellOff, r, d.CellLine, Math.Max(1.5f, b.H * 0.08f));
        var inside = b.In(Math.Max(2, b.H * 0.16f));
        if (part > 0)
            p.Rect(inside with { W = Math.Max(inside.H, inside.W * Math.Min(1, part)) }, new(d.Accent, d.Accent.Mix(d.Accent2, 0.35f), Way.Right), Math.Min(r, inside.H / 2));
    }

    private static void Progress(Pen p, Box b, Design d, BoardState s)
    {
        float part = s.Places == 0 ? 0 : s.PlacesFound / (float)s.Places;
        if (b.H < 54)
        {
            float h = b.H;
            Chest(p, new(b.X, b.Y, h, h), false, d);
            float w = p.Text($"{s.PlacesFound}/{s.Places}", new(b.X + h * 1.15f, b.Y, b.W * 0.5f, h), d.Number(h * 0.78f));
            Bar(p, new(b.X + h * 1.5f + w, b.Cy - h * 0.2f, Math.Max(0, b.W - h * 1.5f - w), h * 0.4f), d, part);
            return;
        }
        if (b.H > 96)
            b = new(b.X, b.Cy - 48, b.W, 96);
        var (top, rest) = b.Top(b.H * 0.56f, b.H * 0.08f);
        p.Text("Places", top with { W = b.W * 0.5f }, d.Body(top.H * 0.6f).In(d.Dim));
        p.Text($"{s.PlacesFound}/{s.Places}", top, d.Number(top.H * 0.9f), 1);
        Bar(p, rest with { H = Math.Min(rest.H, 26) }, d, part);
    }

    private static readonly string[] s_small = ["Rupee", "Arrow", "Bombs", "Heart", "Magic", "Bee", "Clock", "Nothing", "Potion"];

    // The finds worth being told: not the rupees, the arrows, the bombs of a chest, unless the player wants them all.
    private static List<Found> Told(BoardState s, Looks looks) => looks.EveryFind ? s.Finds.ToList()
        : s.Finds.Where(f => f.Picture is "HeartContainer" or "BossHeartContainer" or "HalfMagic" or "QuarterMagic" or "SilverArrowUpgrade" || f.Picture.StartsWith("Bottle") || !Array.Exists(s_small, f.Picture.Contains)).ToList();

    private static void Finds(Pen p, Box b, Design d, BoardState s, Looks looks)
    {
        var finds = Told(s, looks);
        float h = Math.Clamp(b.H / 7, 34, 58);
        int n = Math.Min((int)(b.H / h), finds.Count);
        for (int i = 0; i < n; i++)
        {
            var (find, r) = (finds[i], new Box(b.X, b.Y + i * h, b.W, h));
            if (i % 2 == 0)
                p.Rect(r.In(0, 1), d.Text.Fade(i == 0 ? 0.12f : 0.06f), Math.Min(d.Radius, h * 0.25f));
            p.Image(find.Picture, Cells.Whole(new(r.X + h * 0.1f, r.Y + h * 0.1f, h * 0.8f, h * 0.8f)));
            float clock = p.Text(Clocks.Words(find.Time), r.In(h * 0.16f, 0), d.Number(h * 0.5f).In(i == 0 ? d.Accent : d.Dim), 1);
            float x = r.X + h * 1.06f, w = r.Right - clock - h * 0.4f - x;
            if (h > 46)
            {
                p.Text(find.Name, new(x, r.Y + h * 0.06f, w, h * 0.5f), d.Body(h * 0.4f));
                p.Text(find.Where, new(x, r.Y + h * 0.52f, w, h * 0.38f), d.Soft(h * 0.31f));
            }
            else
                p.Text(find.Name, new(x, r.Y, w, h), d.Body(h * 0.46f));
        }
    }

    private static void Last(Pen p, Box b, Design d, BoardState s, Looks looks)
    {
        if (Told(s, looks) is not [var find, ..])
        {
            p.Text("Your last find", b, d.Soft(Math.Min(b.H * 0.4f, 30)), 0);
            return;
        }
        float side = Math.Min(b.H, b.W * 0.3f);
        Cells.Draw(p, new(b.X, b.Cy - side / 2, side, side), d.Cell is Cell.List or Cell.Card or Cell.Bookmark ? Cell.Tile : d.Cell, d, find.Picture, find.Name, true);
        var text = new Box(b.X + side * 1.16f, b.Cy - side / 2, b.W - side * 1.2f, side);
        p.Text(find.Name, new(text.X, text.Y + side * 0.06f, text.W, side * 0.5f), d.Title(side * 0.4f));
        p.Text($"{find.Where}, {Clocks.Words(find.Time)}", new(text.X, text.Y + side * 0.55f, text.W, side * 0.4f), d.Soft(side * 0.3f));
    }

    private static void Map(Pen p, Box b, Design d, BoardState s, bool dark)
    {
        b = b.Round;
        p.Rect(b, dark ? 0x4A4030 : 0x3C5A34);   // (the worlds' pictures are not made yet)
        p.Map(b, dark);
        p.Frame(b, d.CellLine.A > 100 ? d.CellLine : d.Accent, Math.Max(1.5f, b.W * 0.006f));
        foreach (var m in s.Map.Where(m => m.Dark == dark).OrderBy(m => m.Answer != MapAnswer.Done).ThenBy(m => m.Mark != null))
        {
            float side = b.W * (m.Answer == MapAnswer.Done ? 0.022f : m.Left > 4 ? 0.052f : 0.036f), x = b.X + m.X * b.W, y = b.Y + m.Y * b.H, line = Math.Max(1, side * 0.16f);
            var box = new Box(x - side / 2, y - side / 2, side, side);
            if (m.Answer == MapAnswer.Done)
            {
                p.Rect(box, new Ink(0x58, 0x58, 0x58, 200));
                continue;
            }
            Ink ink = m.Answer switch { MapAnswer.Yes => 0x50E850, MapAnswer.No => 0xE03838, MapAnswer.Part => 0xFFB030, _ => 0xD0CCC4 };
            p.Rect(box, ink, 0, Ink.Black, line);
            if (m.Answer == MapAnswer.Part)
                p.Poly(Ink.Black.Fade(0.45f), box.X + line, box.Bottom - line, box.Right - line, box.Y + line, box.Right - line, box.Bottom - line);
            if (m.Left > 4 && side > 15)
                p.Text(m.Left.ToString(), box.In(line), d.Number(side * 0.74f).In(Ink.Black) with { Edge = default, Shade = default }, 0);
            if (m.Mark == null)
                continue;
            p.Frame(new Box(box.X - line * 1.5f, box.Y - line * 1.5f, side + line * 3, side + line * 3), 0xFFE070, Math.Max(1.5f, line));
            float size = Math.Max(side * 1.15f, 12);
            if (m.Mark.Length > 0 && b.W >= 260)
                p.Image(m.Mark, new(box.Right - size * 0.35f, box.Y - size * 0.65f, size, size));
        }
    }

    private static void Seed(Pen p, Box b, Design d, BoardState s)
    {
        if (s.Code.Length == 0)
        {
            p.Text(s.SeedName, b, d.Title(Math.Min(40, b.H * 0.6f)), 0);
            return;
        }
        float side = Math.Min(b.H, b.W / (s.Code.Length * 1.1f));
        bool named = b.H > side * 1.5f;
        float y = named ? b.Bottom - side : b.Cy - side / 2, x = b.Cx - s.Code.Length * side * 1.1f / 2;
        if (named)
            p.Text(s.SeedName, new(b.X, b.Y, b.W, b.H - side * 1.06f), d.Title(Math.Min(40, (b.H - side) * 0.7f)), 0);
        for (int i = 0; i < s.Code.Length; i++)
            p.Image(s.Code[i], Cells.Whole(new(x + i * side * 1.1f, y, side, side)));
    }

    private static void Words(Pen p, Box b, Design d, string words)
    {
        var lines = (words ?? "").Split('\n');
        for (int i = 0; i < lines.Length; i++)
            p.Text(lines[i], b.Row(i, lines.Length), i == 0 ? d.Title(b.H / lines.Length * 0.74f) : d.Body(b.H / lines.Length * 0.56f), 0);
    }

    private static void Stats(Pen p, Box b, Design d, BoardState s)
    {
        (string Picture, string Value)[] all = [("HeartContainer", s.Hearts.ToString()), ("Crystal1", $"{s.Crystals}"), ("PendantOfCourage", $"{s.Pendants}"), ("Skull", s.Deaths.ToString())];
        bool wide = b.W > b.H * 1.6f;
        for (int i = 0; i < all.Length; i++)
        {
            var q = wide ? b.Column(i, all.Length) : b.Row(i, all.Length);
            float h = Math.Min(q.H, q.W * 0.5f);
            p.Image(all[i].Picture, Cells.Whole(new(q.Cx - h, q.Cy - h / 2, h, h)));
            p.Text(all[i].Value, new(q.Cx + h * 0.1f, q.Cy - h / 2, q.W / 2 - h * 0.1f, h), d.Number(h * 0.8f));
        }
    }
}
