namespace Randomizer.Board;

/// <summary>What is behind everything.</summary>
internal enum Scenery { None, Rays, Horizon, Forest, Peaks, Night, Sea, Embers, Snow, Dunes, Castle, Bubbles, Slashes, Curtain, Torches }

/// <summary>How the time is written.</summary>
internal enum Clock { Plain, Segments, Flip, Dots, Outlined, Glowing, Boxed }

/// <summary>How a block's title is written.</summary>
internal enum Heading { None, Plain, Filled, Ribbon, Under, Tab, Brackets, Diamonds }

/// <summary>How the items are shown, one by one.</summary>
internal enum Cell
{
    Bare, Tile, Slot, Coin, Hexagon, Card, Gem, Shield, Silhouette, Shining, Stamp, Window, Bubble, List, Outline, Pixel, Medal, Bookmark,
}

/// <summary>How the dungeons are shown.</summary>
internal enum DungeonLook { Table, Bosses, Prizes, Cards, Letters, Rings }

/// <summary>The kinds of designs, for the player to find one.</summary>
internal enum DesignKind { Adventure, Places, Retro, Modern, Show, Paper }

/// <summary>A design: the colors, the letters, the ground, the frames and the cases everything of a scene is drawn with. Each part of it can be another one's.</summary>
internal sealed record Design(string Id, string Name, DesignKind Kind)
{
    // the ground
    public Paint Back { get; init; } = (Ink)0x17120C;
    public string Pattern { get; init; }
    public Ink PatternInk { get; init; } = Ink.White.Fade(0.05f);
    public float PatternSize { get; init; } = 1;
    public Scenery Scenery { get; init; }
    public Ink SceneryInk { get; init; } = Ink.Black.Fade(0.4f);
    public Ink Light { get; init; }

    // the blocks
    public Paint Panel { get; init; } = (Ink)0x231B11;
    public string PanelPattern { get; init; }
    public Ink PanelPatternInk { get; init; } = Ink.White.Fade(0.04f);
    public Edge PanelEdge { get; init; } = Edge.Line;
    public float PanelEdgeSize { get; init; } = 0.5f;
    public Edge Frame { get; init; } = Edge.Line;
    public Ink EdgeInk { get; init; } = 0xF2A52B;
    public Ink EdgeInk2 { get; init; } = 0xB28C57;
    public float Radius { get; init; }
    public Ink Shade { get; init; }
    public Ink[] Glass { get; init; } = [0xC8283C, 0xE8A020, 0x2C8C50, 0x2860B8, 0x7838A0];

    // the words
    public Font TitleFont { get; init; } = Font.Abril;
    public Font BodyFont { get; init; } = Font.Barlow;
    public Font NumberFont { get; init; } = Font.BarlowCondensed;
    public bool Upper { get; init; }
    public float TitleSpacing { get; init; }
    public Ink Text { get; init; } = 0xFFFBE9;
    public Ink Dim { get; init; } = 0xB7B09D;
    public Ink Accent { get; init; } = 0xF2A52B;
    public Ink Accent2 { get; init; } = 0xD8D0C2;
    public Ink Good { get; init; } = 0x8EE05E;
    public Ink Bad { get; init; } = 0xFF7A5A;
    public Heading Heading { get; init; } = Heading.Plain;
    public Clock Clock { get; init; } = Clock.Plain;
    public bool Glows { get; init; }

    // the items
    public Cell Cell { get; init; } = Cell.Tile;
    public Paint CellOn { get; init; } = (Ink)0x3B2E1F;
    public Paint CellOff { get; init; } = (Ink)0x16110B;
    public Ink CellLine { get; init; } = 0x6E5638;
    public Tint Missing { get; init; } = Tint.Dark;
    public DungeonLook Dungeons { get; init; } = DungeonLook.Table;

    /// <summary>The ground is left empty: only the tracker itself is drawn.</summary>
    public bool Clear { get; init; }

    public Type Title(float size) => new(TitleFont, size * Big(TitleFont), Accent) { Upper = Upper, Spacing = TitleSpacing, Shade = Glows ? Accent.Fade(0.8f) : default, Blur = Glows ? 0.35f : 0 };
    public Type Body(float size) => new(BodyFont, size * Big(BodyFont), Text) { Shade = Clear ? Ink.Black.Fade(0.9f) : default, Edge = Clear ? Ink.Black : default, EdgeWidth = Clear ? 0.16f : 0 };
    public Type Soft(float size) => Body(size) with { Fill = Dim };
    public Type Number(float size) => new(NumberFont, size * Big(NumberFont), Text) { Edge = Clear ? Ink.Black : default, EdgeWidth = Clear ? 0.16f : 0 };

    // (some letters are smaller or larger than others for the same size)
    private static float Big(Font font) => font switch
    {
        Font.Press => 0.62f, Font.Silkscreen => 0.82f, Font.Terminal => 1.3f, Font.Bebas => 1.1f, Font.BarlowCondensed => 1.06f, Font.Audiowide => 0.86f, Font.Monoton => 0.86f, Font.AlfaSlab => 0.86f,
        Font.Cinzel => 0.86f, Font.Pirata => 1.2f, Font.Medieval => 1.02f, Font.Cormorant => 1.16f, Font.Rajdhani => 1.1f, Font.Patrick => 1.12f, Font.Mono => 1.06f, Font.Poppins => 0.94f, Font.Typewriter => 0.96f,
        Font.Bangers => 1.1f, _ => 1,
    };

    /// <summary>The same in another color: everything that had the accent's.</summary>
    public Design InColor(Ink ink) => this with
    {
        Accent = ink.Against(Panel.Middle) >= 3 ? ink : Panel.Middle.Luma > 0.4f ? ink.Dark(0.45f) : ink.Light(0.45f), EdgeInk = EdgeInk.Hue(ink), EdgeInk2 = EdgeInk2.Hue(ink.Light(0.2f)), Accent2 = Accent2.Hue(ink),
        CellLine = CellLine.Hue(ink), Light = Light.A == 0 ? Light : Light.Hue(ink), SceneryInk = SceneryInk.Hue(ink),
        PatternInk = PatternInk.Hue(ink), PanelPatternInk = PanelPatternInk.Hue(ink),
    };
}

/// <summary>The designs there are.</summary>
internal static class Designs
{
    private static readonly Ink Clear = Ink.None;

    public static readonly Design[] All =
    [
        // ---- adventure
        new("triforge", "Triforge", DesignKind.Adventure)
        {
            Back = new(0x2A2014, 0x120D08), Pattern = "triangles", PatternInk = new(0xF2, 0xA5, 0x2B, 10), Panel = (Ink)0x231B11, PanelEdge = Edge.Line, PanelEdgeSize = 0.5f, Frame = Edge.Double,
            EdgeInk = 0xB28C57, EdgeInk2 = 0xF2A52B, Heading = Heading.Under, Clock = Clock.Plain,
        },
        new("menu", "Item menu", DesignKind.Adventure)
        {
            Back = new(0x101048, 0x040414), Pattern = "diamonds", PatternInk = new(0x60, 0x70, 0xFF, 14), Panel = new(0x0A0A2C, 0x04040F), PanelEdge = Edge.Pixel, PanelEdgeSize = 0.75f, Frame = Edge.Pixel,
            EdgeInk = 0x3868D8, EdgeInk2 = 0xF8C030, TitleFont = Font.Silkscreen, BodyFont = Font.Silkscreen, NumberFont = Font.Silkscreen, Upper = true, Accent = 0xF8D040, Accent2 = 0x58C0F8, Text = Ink.White, Dim = 0xA0A8D8,
            Cell = Cell.Slot, CellOn = (Ink)0x181850, CellOff = (Ink)0x05050F, CellLine = 0x3868D8, Heading = Heading.Plain, Clock = Clock.Plain,
        },
        new("royal", "Royal castle", DesignKind.Adventure)
        {
            Back = new(0x5A0F1C, 0x2A0610), Pattern = "damask", PatternInk = new(0xFF, 0xC8, 0x60, 20), Panel = new(0x3C0A14, 0x22060C), PanelEdge = Edge.Gilded, PanelEdgeSize = 0.62f, Frame = Edge.Gilded, EdgeInk = 0xD8A03C, EdgeInk2 = 0xB81C30,
            TitleFont = Font.Cinzel, BodyFont = Font.Cormorant, NumberFont = Font.Cormorant, Accent = 0xF4CC6C, Accent2 = 0xE8D8B0, Text = 0xFFF2DC, Dim = 0xD0A898, Cell = Cell.Medal, CellOn = new(0x8C1828, 0x4C0C16),
            CellOff = (Ink)0x1A0508, CellLine = 0xC89038, Heading = Heading.Diamonds, Dungeons = DungeonLook.Prizes, Scenery = Scenery.Curtain, SceneryInk = new(0x20, 0x02, 0x08, 120),
        },
        new("treasure", "Treasure room", DesignKind.Adventure)
        {
            Back = new(0x3A2412, 0x1A0F07), Pattern = "planks", PatternInk = new(0, 0, 0, 90), Panel = new(0x5A3A1E, 0x40270F), PanelPattern = "planks", PanelPatternInk = new(0, 0, 0, 46), PanelEdge = Edge.Wood, PanelEdgeSize = 0.6f, Frame = Edge.Wood,
            EdgeInk = 0x8A5A2C, EdgeInk2 = 0xD8A63C, TitleFont = Font.Medieval, BodyFont = Font.Barlow, Accent = 0xFFD060, Accent2 = 0xF0E0B8, Text = 0xFFF4DC, Dim = 0xD8BC90, Cell = Cell.Coin, CellOn = new(0xF0C048, 0xA87018),
            CellOff = new(0x38220E, 0x241406), CellLine = 0xFFE08C, Heading = Heading.Ribbon, Clock = Clock.Boxed, Light = new(0xFF, 0xB0, 0x40, 50),
        },
        new("fate", "Cards of fate", DesignKind.Adventure)
        {
            Back = new(0x1C1638, 0x0A0818), Scenery = Scenery.Rays, SceneryInk = new(0xE8, 0xC8, 0x78, 16), Pattern = "stars", PatternInk = new(0xF0, 0xD8, 0x98, 90), Panel = new(0x1A1434, 0x100C24), PanelEdge = Edge.Stars, PanelEdgeSize = 0.8f,
            Frame = Edge.Stars, EdgeInk = 0xE0C070, EdgeInk2 = 0xFFE8A8, TitleFont = Font.Cinzel, BodyFont = Font.Cormorant, NumberFont = Font.Cormorant, Accent = 0xF0D488, Accent2 = 0xB8A8F0, Text = 0xF8F0E0, Dim = 0xA8A0C8,
            Cell = Cell.Card, CellOn = new(0xF6EBD0, 0xDCC8A0), CellOff = new(0x241C48, 0x181234), CellLine = 0xD8B868, Heading = Heading.Diamonds, Dungeons = DungeonLook.Cards, Radius = 6,
        },
        new("glass", "Stained glass", DesignKind.Adventure)
        {
            Back = new(0x0C0A14, 0x1A1222), Scenery = Scenery.Rays, SceneryInk = new(0x80, 0x60, 0xD0, 30), Panel = new(0x181226, 0x0E0A18), PanelEdge = Edge.Leads, PanelEdgeSize = 0.55f, Frame = Edge.Leads, EdgeInk = 0x302840, EdgeInk2 = 0xE8A020,
            TitleFont = Font.Cormorant, BodyFont = Font.Cormorant, NumberFont = Font.Cormorant, Accent = 0xFFC850, Accent2 = 0x78C8F0, Text = 0xFFF8EC, Dim = 0xB8ACD0, Cell = Cell.Window, CellOn = (Ink)0x3070C8, CellOff = (Ink)0x1C1628,
            CellLine = 0x000000, Heading = Heading.Diamonds, Dungeons = DungeonLook.Rings,
        },
        new("bard", "Tavern song", DesignKind.Adventure)
        {
            Back = new(0x2C1A12, 0x140B08), Scenery = Scenery.Torches, SceneryInk = new(0xFF, 0x98, 0x30, 70), Pattern = "bricks", PatternInk = new(0, 0, 0, 80), Panel = new(0x7A4A28, 0x5A3218), PanelEdge = Edge.Rope, PanelEdgeSize = 0.7f, Frame = Edge.Rope,
            EdgeInk = 0xC89858, EdgeInk2 = 0xF0D8A0, TitleFont = Font.Pirata, BodyFont = Font.Barlow, Accent = 0xFFD478, Accent2 = 0xF8E8C0, Text = 0xFFF2DC, Dim = 0xE0BE94, Cell = Cell.Shield, CellOn = new(0xC03A2C, 0x7C1C14), CellOff = new(0x3E2412, 0x2C180A),
            CellLine = 0xF0C878, Heading = Heading.Ribbon,
        },

        // ---- places
        new("dark", "Dark world", DesignKind.Places)
        {
            Back = new(0x2C1848, 0x0E0620), Scenery = Scenery.Peaks, SceneryInk = new(0x14, 0x06, 0x28, 200), Pattern = "stars", PatternInk = new(0xD0, 0x90, 0xFF, 60), Panel = new(0x24123E, 0x160A2A), PanelEdge = Edge.Vines, PanelEdgeSize = 0.7f, Frame = Edge.Vines,
            EdgeInk = 0x6C3CA8, EdgeInk2 = 0xF05890, TitleFont = Font.Pirata, BodyFont = Font.Barlow, Accent = 0xE090FF, Accent2 = 0x58E0C0, Text = 0xF6ECFF, Dim = 0xB49CD0, Cell = Cell.Gem, CellOn = new(0x7838C0, 0x3C1470), CellOff = (Ink)0x150A26,
            CellLine = 0xB070F0, Heading = Heading.Diamonds, Dungeons = DungeonLook.Bosses, Light = new(0xA0, 0x40, 0xFF, 60),
        },
        new("grove", "Lost grove", DesignKind.Places)
        {
            Back = new(0x3E7A4C, 0x0E2A1C), Scenery = Scenery.Forest, SceneryInk = new(0x0A, 0x24, 0x18, 170), Light = new(0xE8, 0xFF, 0xB8, 90), Panel = new(0x1C3E28, 0x10281A), PanelPattern = "leaves", PanelPatternInk = new(0x90, 0xE0, 0x90, 12),
            PanelEdge = Edge.Vines, PanelEdgeSize = 0.7f, Frame = Edge.Vines, EdgeInk = 0x4E9C3C, EdgeInk2 = 0xF0F4FF, TitleFont = Font.Medieval, BodyFont = Font.Barlow, Accent = 0xC8F078, Accent2 = 0xF0E8B0, Text = 0xF4FFEC, Dim = 0xA8CCA0,
            Cell = Cell.Shield, CellOn = new(0x3C8848, 0x1C5030), CellOff = new(0x122C1C, 0x0C2014), CellLine = 0xA8D868, Heading = Heading.Under, Radius = 8,
        },
        new("desert", "Desert sun", DesignKind.Places)
        {
            Back = new(0xF0A850, 0xB8582C), Scenery = Scenery.Dunes, SceneryInk = new(0x78, 0x30, 0x18, 120), Light = new(0xFF, 0xF0, 0xB0, 150), Panel = new(0xF6E0B4, 0xE8C888), PanelEdge = Edge.Stone, PanelEdgeSize = 0.55f, Frame = Edge.Stone,
            EdgeInk = 0xD0A060, EdgeInk2 = 0x18A0A0, TitleFont = Font.AlfaSlab, BodyFont = Font.Barlow, Accent = 0xA83C14, Accent2 = 0x0C7478, Text = 0x3C2010, Dim = 0x80583A, Good = 0x2C7C28, Bad = 0xB02418, Cell = Cell.Tile,
            CellOn = new(0xFFF4D8, 0xF0D8A0), CellOff = new(0xCFA468, 0xBE9050), CellLine = 0x9C6430, Missing = Tint.Flat, Heading = Heading.Filled, Clock = Clock.Plain,
        },
        new("ice", "Ice palace", DesignKind.Places)
        {
            Back = new(0xBFE4F8, 0x5C98D0), Scenery = Scenery.Snow, SceneryInk = new(0xFF, 0xFF, 0xFF, 170), Panel = new(0xF2FBFF, 0xD0EAF8), PanelEdge = Edge.Ice, PanelEdgeSize = 0.7f, Frame = Edge.Ice, EdgeInk = 0x78B8E8, EdgeInk2 = 0x2C78C0,
            TitleFont = Font.Righteous, BodyFont = Font.Poppins, NumberFont = Font.Righteous, Accent = 0x1C62AC, Accent2 = 0x148CB0, Text = 0x0E2E54, Dim = 0x48709C, Good = 0x0C7C50, Bad = 0xC02848, Cell = Cell.Hexagon, CellOn = new(0xFFFFFF, 0xC8E8FC),
            CellOff = new(0xA8CCE4, 0x98BEDA), CellLine = 0x4C98D4, Missing = Tint.Flat, Heading = Heading.Plain, Radius = 6,
        },
        new("volcano", "Death Mountain", DesignKind.Places)
        {
            Back = new(0x38100A, 0x120404), Scenery = Scenery.Embers, SceneryInk = new(0xFF, 0x70, 0x20, 200), Pattern = "bricks", PatternInk = new(0, 0, 0, 70), Panel = new(0x2C1410, 0x1A0A08), PanelEdge = Edge.Stone, PanelEdgeSize = 0.55f, Frame = Edge.Stone,
            EdgeInk = 0x6A4038, EdgeInk2 = 0xFF6820, TitleFont = Font.AlfaSlab, BodyFont = Font.BarlowCondensed, Upper = true, Accent = 0xFF8838, Accent2 = 0xFFC860, Text = 0xFFF0E4, Dim = 0xC89888, Cell = Cell.Tile, CellOn = new(0xB83C10, 0x6A1806),
            CellOff = (Ink)0x160806, CellLine = 0xFF8038, Heading = Heading.Filled, Light = new(0xFF, 0x50, 0x10, 90),
        },
        new("lake", "Deep lake", DesignKind.Places)
        {
            Back = new(0x1898B8, 0x06284C), Scenery = Scenery.Bubbles, SceneryInk = new(0xC0, 0xF8, 0xFF, 60), Pattern = "waves", PatternInk = new(0xFF, 0xFF, 0xFF, 16), Panel = new(0x0C5078, 0x083858), PanelEdge = Edge.Bubble, PanelEdgeSize = 0.5f, Frame = Edge.Bubble,
            EdgeInk = 0x50C8E0, EdgeInk2 = 0xF8E078, TitleFont = Font.Righteous, BodyFont = Font.Poppins, NumberFont = Font.Righteous, Accent = 0x90F4F8, Accent2 = 0xFFE48C, Text = 0xF0FDFF, Dim = 0x9CD0E0, Cell = Cell.Bubble, CellOn = new(0x40B8D8, 0x1470A0),
            CellOff = new(0x0A3C5C, 0x082E48), CellLine = 0xB0F4FF, Heading = Heading.Plain, Radius = 18, Dungeons = DungeonLook.Rings,
        },
        new("stones", "Old dungeon", DesignKind.Places)
        {
            Back = new(0x2E3A3C, 0x12181A), Scenery = Scenery.Torches, SceneryInk = new(0xFF, 0xA0, 0x40, 90), Pattern = "bricks", PatternInk = new(0, 0, 0, 90), Panel = new(0x28302F, 0x1A2020), PanelEdge = Edge.Stone, PanelEdgeSize = 0.55f, Frame = Edge.Stone,
            EdgeInk = 0x6C7C78, EdgeInk2 = 0xFFB048, TitleFont = Font.Medieval, BodyFont = Font.Barlow, Accent = 0xFFC468, Accent2 = 0xA8D0C0, Text = 0xF0F4EC, Dim = 0xA0B0A8, Cell = Cell.Slot, CellOn = (Ink)0x3E4C48, CellOff = (Ink)0x111616, CellLine = 0x7C908A,
            Heading = Heading.Plain,
        },
        new("night", "Moonlit night", DesignKind.Places)
        {
            Back = new(0x0A1640, 0x1E3C70), Scenery = Scenery.Night, SceneryInk = new(0x06, 0x10, 0x2C, 220), Pattern = "stars", PatternInk = new(0xFF, 0xFF, 0xE8, 150), Panel = new(new(0x0C, 0x18, 0x40, 235), new(0x08, 0x12, 0x30, 235)), PanelEdge = Edge.Line,
            PanelEdgeSize = 0.4f, Frame = Edge.Stars, EdgeInk = 0x90B0F0, EdgeInk2 = 0xFFF4C0, TitleFont = Font.Cormorant, BodyFont = Font.Barlow, Accent = 0xFFF0B8, Accent2 = 0x9CC0FF, Text = 0xF4F8FF, Dim = 0x98ACD8, Cell = Cell.Shining, CellOn = (Ink)0x1C3068,
            CellOff = (Ink)0x0A1230, CellLine = 0x5878C0, Heading = Heading.Under, Radius = 10, Light = new(0xC0, 0xD8, 0xFF, 40),
        },

        // ---- retro
        new("pocket", "Pocket green", DesignKind.Retro)
        {
            Back = (Ink)0x9BBC0F, Pattern = "checks", PatternInk = new(0x8B, 0xAC, 0x0F, 70), PatternSize = 0.25f, Panel = (Ink)0x8BAC0F, PanelEdge = Edge.Pixel, PanelEdgeSize = 0.6f, Frame = Edge.Pixel, EdgeInk = 0x306230, EdgeInk2 = 0x0F380F, TitleFont = Font.Press,
            BodyFont = Font.Press, NumberFont = Font.Press, Accent = 0x0F380F, Accent2 = 0x306230, Text = 0x0F380F, Dim = 0x28582A, Good = 0x0F380F, Bad = 0x0F380F, Cell = Cell.Pixel, CellOn = (Ink)0x9BBC0F, CellOff = (Ink)0x7C9C0E, CellLine = 0x0F380F,
            Missing = Tint.Flat, Heading = Heading.Filled,
        },
        new("terminal", "Terminal", DesignKind.Retro)
        {
            Back = new(0x03140A, 0x010603), Pattern = "scan", PatternInk = new(0, 0, 0, 90), Panel = (Ink)0x031009, PanelPattern = "scan", PanelPatternInk = new(0, 0, 0, 90), PanelEdge = Edge.Line, PanelEdgeSize = 0.5f, Frame = Edge.Screen, EdgeInk = 0x2CE070,
            EdgeInk2 = 0x80FFB0, TitleFont = Font.Terminal, BodyFont = Font.Terminal, NumberFont = Font.Terminal, Upper = true, Accent = 0x58FF98, Accent2 = 0xB0FFD0, Text = 0xA8FFC8, Dim = 0x3CA868, Good = 0x58FF98, Bad = 0xFFB040, Glows = true, Cell = Cell.List,
            CellOn = (Ink)0x0A2C18, CellOff = (Ink)0x031009, CellLine = 0x1C7C40, Heading = Heading.Brackets, Clock = Clock.Glowing, Dungeons = DungeonLook.Table,
        },
        new("amber", "Amber screen", DesignKind.Retro)
        {
            Back = new(0x241404, 0x0C0602), Pattern = "scan", PatternInk = new(0, 0, 0, 80), Panel = new(0x1E1004, 0x140A02), PanelPattern = "scan", PanelPatternInk = new(0, 0, 0, 70), PanelEdge = Edge.Screen, PanelEdgeSize = 0.55f, Frame = Edge.Screen, EdgeInk = 0x8C8070,
            EdgeInk2 = 0xFF9820, TitleFont = Font.Mono, BodyFont = Font.Mono, NumberFont = Font.Mono, Accent = 0xFFB838, Accent2 = 0xFFD888, Text = 0xFFD898, Dim = 0xB87C30, Glows = true, Cell = Cell.Silhouette, CellOn = (Ink)0x301A04, CellOff = (Ink)0x180C02,
            CellLine = 0xB87010, Heading = Heading.Plain, Clock = Clock.Segments,
        },
        new("synthwave", "Synthwave", DesignKind.Retro)
        {
            Back = new(0x2A0A58, 0xE0407C), Scenery = Scenery.Horizon, SceneryInk = new(0xFF, 0x50, 0xC8, 255), Pattern = "stars", PatternInk = new(0xFF, 0xFF, 0xFF, 90), Panel = new(new(0x1C, 0x06, 0x40, 225), new(0x10, 0x04, 0x2C, 225)), PanelEdge = Edge.Neon,
            PanelEdgeSize = 0.6f, Frame = Edge.Neon, EdgeInk = 0xFF48C0, EdgeInk2 = 0x40E8FF, TitleFont = Font.Monoton, BodyFont = Font.Audiowide, NumberFont = Font.Audiowide, Accent = 0xFF88DC, Accent2 = 0x58F0FF, Text = 0xFFF0FF, Dim = 0xC898E8, Glows = true,
            Cell = Cell.Shining, CellOn = new(0x5C1890, 0x2C0C60), CellOff = (Ink)0x14062C, CellLine = 0x40E8FF, Heading = Heading.Plain, Clock = Clock.Glowing, Radius = 8,
        },
        new("arcade", "Arcade", DesignKind.Retro)
        {
            Back = (Ink)0x08060E, Pattern = "grid", PatternInk = new(0x40, 0x60, 0xFF, 40), Panel = (Ink)0x0E0A18, PanelEdge = Edge.Neon, PanelEdgeSize = 0.6f, Frame = Edge.Neon, EdgeInk = 0x28D8F8, EdgeInk2 = 0xFF3878, TitleFont = Font.Press, BodyFont = Font.Silkscreen,
            NumberFont = Font.Press, Upper = true, Accent = 0xFFE838, Accent2 = 0xFF4888, Text = Ink.White, Dim = 0x90A0D0, Cell = Cell.Pixel, CellOn = (Ink)0x1C1840, CellOff = (Ink)0x08060E, CellLine = 0x28D8F8, Heading = Heading.Plain, Clock = Clock.Dots,
        },
        new("cartridge", "Gray console", DesignKind.Retro)
        {
            Back = new(0xC8C4D0, 0xA8A4B4), Pattern = "lines", PatternInk = new(0, 0, 0, 10), Panel = new(0xDCD8E4, 0xC4C0CE), PanelEdge = Edge.Bevel, PanelEdgeSize = 0.75f, Frame = Edge.Bevel, EdgeInk = 0xB4B0C0, EdgeInk2 = 0x5848A0, TitleFont = Font.Righteous,
            BodyFont = Font.Poppins, NumberFont = Font.Righteous, Accent = 0x4C3C98, Accent2 = 0x7868B8, Text = 0x242030, Dim = 0x605C70, Good = 0x1C7C3C, Bad = 0xB02038, Cell = Cell.Coin, CellOn = new(0x8878D0, 0x5848A0), CellOff = new(0xAAA6B6, 0x98949F), CellLine = 0x3C3078,
            Missing = Tint.Flat, Heading = Heading.Plain, Radius = 4,
        },
        new("desktop", "Old computer", DesignKind.Retro)
        {
            Back = (Ink)0x0C8080, Panel = (Ink)0xC6C6C6, PanelEdge = Edge.Bevel, PanelEdgeSize = 0.8f, Frame = Edge.Bevel, EdgeInk = 0xC6C6C6, EdgeInk2 = 0x000080, TitleFont = Font.Silkscreen, BodyFont = Font.Silkscreen, NumberFont = Font.Silkscreen, Accent = 0x000090,
            Accent2 = 0x000090, Text = 0x101010, Dim = 0x505050, Good = 0x006000, Bad = 0xA00000, Cell = Cell.Slot, CellOn = (Ink)0xFFFFFF, CellOff = (Ink)0xA8A8A8, CellLine = 0x606060, Missing = Tint.Flat, Heading = Heading.Filled, Clock = Clock.Segments,
        },
        new("film", "Silent film", DesignKind.Retro)
        {
            Back = new(0x2A2A28, 0x0C0C0C), Pattern = "paper", PatternInk = new(0xFF, 0xFF, 0xFF, 16), Panel = new(0x1A1A18, 0x101010), PanelEdge = Edge.Double, PanelEdgeSize = 0.6f, Frame = Edge.Film, EdgeInk = 0x141414, EdgeInk2 = 0xE8E4D8, TitleFont = Font.Playfair,
            BodyFont = Font.Typewriter, NumberFont = Font.Playfair, Accent = 0xF4F0E4, Accent2 = 0xD0CCC0, Text = 0xF4F0E4, Dim = 0xA8A498, Good = 0xFFFFFF, Bad = 0xB0A090, Cell = Cell.Medal, CellOn = new(0x605C54, 0x343230), CellOff = (Ink)0x141412, CellLine = 0xD8D4C8,
            Heading = Heading.Diamonds,
        },

        // ---- modern
        new("plain", "Plain dark", DesignKind.Modern)
        {
            Back = (Ink)0x101216, Panel = (Ink)0x191C22, PanelEdge = Edge.None, Frame = Edge.Line, EdgeInk = 0x2C313A, EdgeInk2 = 0x58A6FF, TitleFont = Font.Barlow, BodyFont = Font.Barlow, Accent = 0x78B8FF, Accent2 = 0xC8D4E4, Text = 0xF2F5F9, Dim = 0x9AA4B2,
            Cell = Cell.Bare, CellOn = (Ink)0x232833, CellOff = (Ink)0x14161B, CellLine = 0x343B47, Heading = Heading.Plain, Radius = 8,
        },
        new("light", "Plain light", DesignKind.Modern)
        {
            Back = (Ink)0xECEEF2, Panel = (Ink)0xFFFFFF, PanelEdge = Edge.None, Frame = Edge.Line, EdgeInk = 0xD0D5DE, EdgeInk2 = 0xE2574C, TitleFont = Font.Poppins, BodyFont = Font.Poppins, NumberFont = Font.Poppins, Accent = 0xC43A30, Accent2 = 0x2C4C74, Text = 0x1C222C,
            Dim = 0x5C6678, Good = 0x1C7C44, Bad = 0xC43A30, Cell = Cell.Tile, CellOn = (Ink)0xF4F6FA, CellOff = (Ink)0xDDE1E8, CellLine = 0xC4CAD6, Missing = Tint.Flat, Heading = Heading.Plain, Radius = 12, Shade = new(0x20, 0x30, 0x50, 40),
        },
        new("frost", "Frosted glass", DesignKind.Modern)
        {
            Back = new(0x4C3A98, 0x1C7CA8, Way.Across), Light = new(0xFF, 0x90, 0xD0, 120), Panel = new(new(0xFF, 0xFF, 0xFF, 44), new(0xFF, 0xFF, 0xFF, 22)), PanelEdge = Edge.Line, PanelEdgeSize = 0.35f, Frame = Edge.Line, EdgeInk = new(0xFF, 0xFF, 0xFF, 130),
            EdgeInk2 = 0xFFFFFF, TitleFont = Font.Poppins, BodyFont = Font.Poppins, NumberFont = Font.Poppins, Accent = 0xFFFFFF, Accent2 = 0xFFE0A0, Text = 0xFFFFFF, Dim = 0xDCE4F4, Cell = Cell.Bubble, CellOn = new(new(0xFF, 0xFF, 0xFF, 90), new(0xFF, 0xFF, 0xFF, 40)),
            CellOff = new Ink(0x10, 0x10, 0x30, 70), CellLine = new(0xFF, 0xFF, 0xFF, 160), Heading = Heading.Plain, Radius = 22,
        },
        new("carbon", "Carbon", DesignKind.Modern)
        {
            Back = (Ink)0x141414, Pattern = "carbon", PatternInk = new(0xFF, 0xFF, 0xFF, 14), Panel = new(0x242424, 0x161616), PanelEdge = Edge.Steel, PanelEdgeSize = 0.55f, Frame = Edge.Steel, EdgeInk = 0x8C949C, EdgeInk2 = 0xE83838, TitleFont = Font.Bebas, BodyFont = Font.BarlowCondensed,
            NumberFont = Font.Bebas, TitleSpacing = 0.06f, Accent = 0xFF5858, Accent2 = 0xD0D8E0, Text = 0xF4F6F8, Dim = 0xA0A8B0, Cell = Cell.Tile, CellOn = new(0x484E56, 0x2C3036), CellOff = (Ink)0x121212, CellLine = 0x6C747C, Heading = Heading.Filled, Clock = Clock.Segments,
        },
        new("board", "Circuit board", DesignKind.Modern)
        {
            Back = new(0x06402C, 0x022018), Pattern = "circuit", PatternInk = new(0x58, 0xE0, 0xA0, 44), Panel = new(0x04301F, 0x022216), PanelEdge = Edge.Circuit, PanelEdgeSize = 0.8f, Frame = Edge.Circuit, EdgeInk = 0x38C880, EdgeInk2 = 0xE8C050, TitleFont = Font.Chakra,
            BodyFont = Font.Chakra, NumberFont = Font.Mono, Accent = 0xF0CC58, Accent2 = 0x80FFC0, Text = 0xE8FFF2, Dim = 0x80C0A0, Cell = Cell.Hexagon, CellOn = new(0x0C6844, 0x064830), CellOff = (Ink)0x021A10, CellLine = 0x38C880, Heading = Heading.Brackets, Clock = Clock.Segments,
        },
        new("contrast", "Easy to read", DesignKind.Modern)
        {
            Back = (Ink)0x000000, Panel = (Ink)0x000000, PanelEdge = Edge.Line, PanelEdgeSize = 0.8f, Frame = Edge.Line, EdgeInk = 0xFFFFFF, EdgeInk2 = 0xFFE000, TitleFont = Font.Barlow, BodyFont = Font.Barlow, NumberFont = Font.Barlow, Accent = 0xFFE000, Accent2 = 0x40D8FF,
            Text = 0xFFFFFF, Dim = 0xE0E0E0, Good = 0x40D8FF, Bad = 0xFF9838, Cell = Cell.Stamp, CellOn = (Ink)0x3A3400, CellOff = (Ink)0x000000, CellLine = 0xFFE000, Missing = Tint.Gray, Heading = Heading.Filled,
        },
        new("clear", "No ground", DesignKind.Modern)
        {
            Clear = true, Back = Clear, Panel = Clear, PanelEdge = Edge.None, Frame = Edge.Line, EdgeInk = new(0xFF, 0xFF, 0xFF, 200), EdgeInk2 = 0xFFFFFF, Accent = 0xFFFFFF, Accent2 = 0xFFE080, Text = 0xFFFFFF, Dim = 0xE0E4EC, TitleFont = Font.Barlow, BodyFont = Font.Barlow,
            NumberFont = Font.BarlowCondensed, Cell = Cell.Outline, CellOn = Clear, CellOff = Clear, CellLine = 0x000000, Missing = Tint.Ghost, Heading = Heading.None, Clock = Clock.Outlined, Dungeons = DungeonLook.Letters,
        },

        // ---- show
        new("marathon", "Marathon", DesignKind.Show)
        {
            Back = new(0x0A1428, 0x060C18), Pattern = "hexes", PatternInk = new(0x40, 0xB8, 0xF0, 20), Panel = new(0x0C1A30, 0x081222), PanelEdge = Edge.Corners, PanelEdgeSize = 0.7f, Frame = Edge.Corners, EdgeInk = 0x38C0F0, EdgeInk2 = 0xC040C0, TitleFont = Font.Rajdhani,
            BodyFont = Font.Rajdhani, NumberFont = Font.Rajdhani, Upper = true, TitleSpacing = 0.04f, Accent = 0x58D0FF, Accent2 = 0xE868D8, Text = 0xF0F8FF, Dim = 0x8CACC8, Cell = Cell.Tile, CellOn = new(0x143C5C, 0x0C2840), CellOff = (Ink)0x070E1C, CellLine = 0x206890,
            Heading = Heading.Filled, Clock = Clock.Segments,
        },
        new("league", "League", DesignKind.Show)
        {
            Back = new(0x141C30, 0x0A0E1A), Scenery = Scenery.Slashes, SceneryInk = new(0xE8, 0x30, 0x48, 50), Panel = new(0x1C2540, 0x121A2E), PanelEdge = Edge.Cut, PanelEdgeSize = 0.8f, Frame = Edge.Cut, EdgeInk = 0x4C5C88, EdgeInk2 = 0xFF3850, TitleFont = Font.Chakra,
            BodyFont = Font.Chakra, NumberFont = Font.Chakra, Upper = true, Accent = 0xFF5C70, Accent2 = 0xC8D4F8, Text = 0xF4F7FF, Dim = 0x98A6CC, Cell = Cell.Hexagon, CellOn = new(0x34446C, 0x222E4C), CellOff = (Ink)0x0C1220, CellLine = 0x5C70A8, Heading = Heading.Tab,
            Dungeons = DungeonLook.Cards,
        },
        new("duel", "Green and red", DesignKind.Show)
        {
            Back = new(0x12382C, 0x081A16), Scenery = Scenery.Castle, SceneryInk = new(0x04, 0x14, 0x10, 170), Panel = (Ink)0x0A0A0A, PanelEdge = Edge.Double, PanelEdgeSize = 0.7f, Frame = Edge.Double, EdgeInk = 0x58C878, EdgeInk2 = 0xE83840, Radius = 10,
            TitleFont = Font.Righteous, BodyFont = Font.Righteous, NumberFont = Font.Righteous, Accent = 0x88F0A0, Accent2 = 0xFF6870, Text = Ink.White, Dim = 0xB0C8BC, Cell = Cell.Bare, CellOn = Clear, CellOff = Clear, CellLine = 0x58C878, Heading = Heading.Plain, Clock = Clock.Segments,
            Dungeons = DungeonLook.Letters,
        },
        new("comic", "Comic", DesignKind.Show)
        {
            Back = new(0xFFD028, 0xFF8A1C), Scenery = Scenery.Rays, SceneryInk = new(0xFF, 0xF4, 0x90, 110), Pattern = "halftone", PatternInk = new(0xE0, 0x38, 0x18, 70), Panel = (Ink)0xFFFFFF, PanelEdge = Edge.Comic, PanelEdgeSize = 0.7f, Frame = Edge.Comic, EdgeInk = 0x101010,
            EdgeInk2 = 0xE82828, TitleFont = Font.Bangers, BodyFont = Font.Bangers, NumberFont = Font.Bangers, TitleSpacing = 0.03f, Accent = 0xD81C20, Accent2 = 0x1858C8, Text = 0x141414, Dim = 0x505050, Good = 0x107830, Bad = 0xD81C20, Cell = Cell.Stamp, CellOn = (Ink)0x58C8F8,
            CellOff = (Ink)0xE4E4E4, CellLine = 0x101010, Missing = Tint.Flat, Heading = Heading.Ribbon,
        },
        new("candy", "Candy", DesignKind.Show)
        {
            Back = new(0xFFC4DC, 0xB8E4F8), Pattern = "dots", PatternInk = new(0xFF, 0xFF, 0xFF, 170), PatternSize = 1.5f, Panel = new(0xFFFFFF, 0xFFF0F6), PanelEdge = Edge.Bubble, PanelEdgeSize = 0.5f, Frame = Edge.Bubble, EdgeInk = 0xFF8CB8, EdgeInk2 = 0x78D0C8, TitleFont = Font.Righteous,
            BodyFont = Font.Poppins, NumberFont = Font.Righteous, Accent = 0xC83474, Accent2 = 0x1C7C88, Text = 0x50284C, Dim = 0x8C6488, Good = 0x1C7C58, Bad = 0xC83050, Cell = Cell.Bubble, CellOn = new(0xFFE0EE, 0xFFB8D4), CellOff = new(0xEDE4F0, 0xDCD0E2), CellLine = 0xFF8CB8,
            Missing = Tint.Flat, Heading = Heading.Plain, Radius = 24, Dungeons = DungeonLook.Rings,
        },
        new("winter", "Winter party", DesignKind.Show)
        {
            Back = new(0x8C1420, 0x4C0810), Scenery = Scenery.Snow, SceneryInk = new(0xFF, 0xFF, 0xFF, 200), Panel = new(0x14502C, 0x0C381E), PanelEdge = Edge.Stitch, PanelEdgeSize = 0.55f, Frame = Edge.Stitch, EdgeInk = 0xC8202C, EdgeInk2 = 0xFFFFFF, TitleFont = Font.Medieval,
            BodyFont = Font.Barlow, Accent = 0xFFE090, Accent2 = 0xFFFFFF, Text = 0xFFFFFF, Dim = 0xB8D8C0, Cell = Cell.Coin, CellOn = new(0xE83840, 0xA01420), CellOff = new(0x0A2C18, 0x082414), CellLine = 0xFFE090, Heading = Heading.Ribbon, Radius = 10,
        },
        new("spooky", "Haunted", DesignKind.Show)
        {
            Back = new(0x3A1450, 0xE06818), Scenery = Scenery.Castle, SceneryInk = new(0x10, 0x04, 0x18, 235), Pattern = "stars", PatternInk = new(0xFF, 0xE0, 0xA0, 70), Panel = new(0x22102E, 0x140820), PanelEdge = Edge.Corners, PanelEdgeSize = 0.7f, Frame = Edge.Gilded, EdgeInk = 0xFF8820,
            EdgeInk2 = 0x78E038, TitleFont = Font.Pirata, BodyFont = Font.Barlow, Accent = 0xFF9C38, Accent2 = 0x90F050, Text = 0xFFF4E8, Dim = 0xC0A0CC, Cell = Cell.Gem, CellOn = new(0xE87818, 0x8C3408), CellOff = (Ink)0x140820, CellLine = 0xFFB060, Heading = Heading.Diamonds,
            Dungeons = DungeonLook.Bosses,
        },

        // ---- paper
        new("parchment", "Parchment", DesignKind.Paper)
        {
            Back = new(0xC89C60, 0x9C6C38), Pattern = "paper", PatternInk = new(0x40, 0x20, 0x08, 60), Panel = new(0xF4E2B8, 0xE4C88C), PanelPattern = "paper", PanelPatternInk = new(0x60, 0x38, 0x10, 46), PanelEdge = Edge.Double, PanelEdgeSize = 0.7f, Frame = Edge.Double, EdgeInk = 0x6C4420,
            EdgeInk2 = 0xA83820, TitleFont = Font.Medieval, BodyFont = Font.Cormorant, NumberFont = Font.Cormorant, Accent = 0x8C2C14, Accent2 = 0x5C3C1C, Text = 0x38200C, Dim = 0x745030, Good = 0x2C6C28, Bad = 0xA82818, Cell = Cell.Stamp, CellOn = new(0xFFF2D0, 0xF0D8A0),
            CellOff = new(new(0xB0, 0x88, 0x50, 70), new(0xB0, 0x88, 0x50, 70)), CellLine = 0x7C5028, Missing = Tint.Flat, Heading = Heading.Diamonds,
        },
        new("notebook", "Notebook", DesignKind.Paper)
        {
            Back = new(0x8C6844, 0x6C4C2E), Pattern = "planks", PatternInk = new(0, 0, 0, 50), Panel = (Ink)0xFDFBF2, PanelPattern = "ruled", PanelPatternInk = new(0x50, 0x90, 0xD0, 90), PanelEdge = Edge.None, Frame = Edge.Tape, EdgeInk = 0xFCFAF4, EdgeInk2 = 0xF0DC88, TitleFont = Font.Patrick,
            BodyFont = Font.Patrick, NumberFont = Font.Patrick, Accent = 0xC02838, Accent2 = 0x2858A8, Text = 0x24304C, Dim = 0x5C6884, Good = 0x1C7C3C, Bad = 0xC02838, Cell = Cell.Stamp, CellOn = (Ink)0xFFF4B0, CellOff = Clear, CellLine = 0x3C5484, Missing = Tint.Flat, Heading = Heading.Under,
            Shade = new(0, 0, 0, 90),
        },
        new("blueprint", "Blueprint", DesignKind.Paper)
        {
            Back = new(0x1C5088, 0x143C6C), Pattern = "grid", PatternInk = new(0xFF, 0xFF, 0xFF, 34), Panel = new(new(0x10, 0x38, 0x68, 190), new(0x10, 0x38, 0x68, 190)), PanelEdge = Edge.Corners, PanelEdgeSize = 0.6f, Frame = Edge.Corners, EdgeInk = 0xE8F4FF, EdgeInk2 = 0xFFE070,
            TitleFont = Font.Mono, BodyFont = Font.Mono, NumberFont = Font.Mono, Upper = true, Accent = 0xFFFFFF, Accent2 = 0xFFE070, Text = 0xF0F8FF, Dim = 0xA8CCF0, Cell = Cell.Outline, CellOn = new Ink(0xFF, 0xFF, 0xFF, 34), CellOff = Clear, CellLine = 0xC8E0FF, Missing = Tint.Ghost,
            Heading = Heading.Brackets, Clock = Clock.Outlined,
        },
        new("poster", "Wanted poster", DesignKind.Paper)
        {
            Back = new(0x4C2E18, 0x2C180C), Pattern = "planks", PatternInk = new(0, 0, 0, 100), Panel = new(0xEAD4A4, 0xD4B47C), PanelPattern = "paper", PanelPatternInk = new(0x60, 0x30, 0x10, 60), PanelEdge = Edge.None, Frame = Edge.Tape, EdgeInk = 0xE8D4A8, EdgeInk2 = 0xB88848,
            TitleFont = Font.AlfaSlab, BodyFont = Font.Typewriter, NumberFont = Font.AlfaSlab, Upper = true, TitleSpacing = 0.05f, Accent = 0x5C2410, Accent2 = 0x8C3818, Text = 0x341C0C, Dim = 0x6C4828, Good = 0x2C6424, Bad = 0xA02414, Cell = Cell.Card, CellOn = new(0xF8E8C4, 0xECD4A0),
            CellOff = new(0xC4A26C, 0xB8945C), CellLine = 0x6C4420, Missing = Tint.Flat, Heading = Heading.Under, Shade = new(0, 0, 0, 110),
        },
        new("gallery", "Art gallery", DesignKind.Paper)
        {
            Back = new(0xE8E2D8, 0xC8C0B4), Light = new(0xFF, 0xFF, 0xF0, 130), Panel = (Ink)0xFAF8F4, PanelEdge = Edge.Gilded, PanelEdgeSize = 0.5f, Frame = Edge.Gilded, EdgeInk = 0xC09040, EdgeInk2 = 0x883828, TitleFont = Font.Playfair, BodyFont = Font.Poppins, NumberFont = Font.Playfair,
            Accent = 0x7C4A14, Accent2 = 0x883828, Text = 0x28221C, Dim = 0x6C6458, Good = 0x2C6C38, Bad = 0xA82C20, Cell = Cell.Medal, CellOn = new(0xFFFFFF, 0xEDE4D4), CellOff = new(0xDCD6CA, 0xCCC4B6), CellLine = 0xC09040, Missing = Tint.Flat, Heading = Heading.Diamonds,
        },
        new("cafe", "Cozy corner", DesignKind.Paper)
        {
            Back = new(0xD8B898, 0xA87C58), Pattern = "checks", PatternInk = new(0xFF, 0xFF, 0xFF, 22), PatternSize = 1.5f, Panel = new(0xFFF6E8, 0xF4E4CC), PanelEdge = Edge.Stitch, PanelEdgeSize = 0.5f, Frame = Edge.Stitch, EdgeInk = 0x9C5C38, EdgeInk2 = 0xFFF0D8, TitleFont = Font.Righteous,
            BodyFont = Font.Poppins, NumberFont = Font.Righteous, Accent = 0x984A20, Accent2 = 0x4C6C44, Text = 0x44281A, Dim = 0x7C5C48, Good = 0x3C7038, Bad = 0xB03C28, Cell = Cell.Bookmark, CellOn = new(0xE8A878, 0xD08858), CellOff = new(0xE6D4BC, 0xDAC4A8), CellLine = 0x9C5C38,
            Missing = Tint.Flat, Heading = Heading.Tab, Radius = 14,
        },
    ];

    public static Design Of(string id) => Array.Find(All, d => d.Id == id) ?? All[0];

    public static string Name(DesignKind kind) => kind switch { DesignKind.Adventure => "Adventure", DesignKind.Places => "Places", DesignKind.Retro => "Retro", DesignKind.Modern => "Modern", DesignKind.Show => "Show", _ => "Paper" };
}
