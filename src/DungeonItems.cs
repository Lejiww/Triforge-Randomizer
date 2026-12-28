using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The dungeons' items found anywhere (Maps &amp; Compasses, Small Keys, Keysanity): the game gives a key, big key,
/// map or compass to the dungeon Link is in (outdoors, a key is lost), so one of another dungeon is put right in the
/// game file at once: the key counter of its dungeon, its bit of the big keys, maps or compasses. A short HD line names
/// the dungeon; a page of the inventory shows every dungeon's items.
/// </summary>
internal sealed class DungeonItems
{
    // The spoiler's suffix -> the game's dungeon (cur_palace_index_x2 / 2) and its name.
    private static readonly Dictionary<string, (int Dungeon, string Name)> kSuffixes = new()
    {
        ["H2"] = (1, "Hyrule Castle"), ["P1"] = (2, "Eastern Palace"), ["P2"] = (3, "Desert Palace"), ["A1"] = (4, "Agahnim's Tower"),
        ["D2"] = (5, "Swamp Palace"), ["D1"] = (6, "Palace of Darkness"), ["D6"] = (7, "Misery Mire"), ["D3"] = (8, "Skull Woods"),
        ["D5"] = (9, "Ice Palace"), ["P3"] = (10, "Tower of Hera"), ["D4"] = (11, "Thieves' Town"), ["D7"] = (12, "Turtle Rock"),
        ["A2"] = (13, "Ganon's Tower"),
    };

    // The game file's places (Game.File offsets): link_num_keys, link_keys_earned_per_dungeon, the bits' words.
    private const int NumKeys = 0x36f, KeysPerDungeon = 0x37c, Compasses = 0x364, BigKeys = 0x366, Maps = 0x368;

    private (string Kind, int Dungeon, int Keys, int Word, int WordOffset) _fix = ("", -1, 0, 0, 0);

    private const string Ring = Roms.RomItems.Ring;

    /// <summary>The kind ("Key", "BigKey", "Map", "Compass", <see cref="Roms.RomItems.Ring"/>) and dungeon of a spoiler's item, null for the others.</summary>
    public static (string Kind, int Dungeon, string Name)? Of(string item)
    {
        foreach (var kind in new[] { "BigKey", Ring, "Key", "Map", "Compass" })
            if (item.StartsWith(kind) && kSuffixes.TryGetValue(item[kind.Length..], out var d))
                return (kind, d.Dungeon, d.Name);
        return null;
    }

    private static int KeyIndex(int dungeon) => dungeon == 1 ? 0 : dungeon;   // the sewers and the castle share one

    private static int WordOffset(string kind) => kind switch { "BigKey" => BigKeys, "Map" => Maps, _ => Compasses };

    private static int Word(int offset) => Game.File[offset] | Game.File[offset + 1] << 8;

    private static void SetWord(int offset, int value)
    {
        Game.File[offset] = value & 0xff;
        Game.File[offset + 1] = value >> 8 & 0xff;
    }

    /// <summary>
    /// The game is about to give this item (Give): when it belongs to another dungeon than Link's, what the game is
    /// about to change is noted and put right once it has (<see cref="AfterFrame"/>).
    /// </summary>
    public void Giving(string item)
    {
        if (Of(item) is not { } d || d.Kind == Ring)
            return;   // (a ring: AddKeys)
        int here = Game.World.CurrentDungeon is { } cd ? (int)cd.Id : -1;
        if (here == d.Dungeon || (d.Kind == "Key" && here >= 0 && KeyIndex(here) == KeyIndex(d.Dungeon)))
            return;   // in its own dungeon: the game's own way
        int offset = d.Kind == "Key" ? NumKeys : WordOffset(d.Kind);
        _fix = (d.Kind, d.Dungeon, Game.File[NumKeys], Word(offset), offset);
    }

    /// <summary>Link is in this dungeon (the castle and its sewers are one).</summary>
    public static bool IsHere(int dungeon) => Game.World.CurrentDungeon is { } now && KeyIndex((int)now.Id) == KeyIndex(dungeon);

    /// <summary>Small keys given to a dungeon, wherever Link is.</summary>
    /// <param name="universal">They open every dungeon's doors: one count for all.</param>
    public static void AddKeys(int dungeon, int count, bool universal)
    {
        int at = universal || IsHere(dungeon) ? NumKeys : KeysPerDungeon + KeyIndex(dungeon);
        // (0xff: the game's own for where there are none)
        Game.File[at] = Math.Min((Game.File[at] == 0xff ? 0 : Game.File[at]) + count, 99);
    }

    /// <summary>A small key that opens the doors of a dungeon.</summary>
    public static bool IsKeyOf(string item, int dungeon, bool universal) =>
        item == "Key" || (universal ? item.StartsWith("Key") && !item.StartsWith(Ring) : Of(item) is { Kind: "Key" } d && KeyIndex(dungeon) == KeyIndex(d.Dungeon));

    /// <summary>A notification: what was found and the dungeon it belongs to.</summary>
    public static void Tell(string item)
    {
        if (Of(item) is not { } d)
            return;
        var receipt = d.Kind switch { "BigKey" => ReceiptId.BigKey, "Key" => ReceiptId.SmallKey, "Compass" => ReceiptId.Compass, _ => ReceiptId.Map };
        Game.Ui.Notifications.Show(d.Kind == Ring ? ItemPictures.Of(item) : Game.Items.ReceiptIcon(receipt), 0,
            d.Kind switch { "BigKey" => "Big key", "Key" => "Small key", Ring => "Key ring", var k => k }, d.Name);
    }

    /// <summary>Once the game has given the item: the game file put right (the frame the item was given).</summary>
    public void AfterFrame()
    {
        if (_fix.Dungeon < 0)
            return;
        var (kind, dungeon, keys, word, offset) = _fix;
        _fix = ("", -1, 0, 0, 0);
        if (kind == "Key")
        {
            Game.File[NumKeys] = keys;   // the dungeon Link is in (or none) keeps its count
            int at = KeysPerDungeon + KeyIndex(dungeon);
            Game.File[at] = Math.Min(Game.File[at] + 1, 99);
        }
        else
            SetWord(offset, word | 0x8000 >> dungeon);
    }

    // The page's two columns: the Light World's dungeons, then the Dark World's, in the order of a game.
    private static readonly (string World, (int Dungeon, string Name)[] Dungeons)[] kWorlds =
    {
        ("Light World", new[] { (1, "Hyrule Castle"), (2, "Eastern Palace"), (3, "Desert Palace"), (10, "Tower of Hera"), (4, "Agahnim's Tower") }),
        ("Dark World", new[] { (6, "Palace of Darkness"), (5, "Swamp Palace"), (8, "Skull Woods"), (11, "Thieves' Town"), (9, "Ice Palace"),
                               (7, "Misery Mire"), (12, "Turtle Rock"), (13, "Ganon's Tower") }),
    };

    /// <summary>
    /// The inventory's page of every dungeon's items: a card per dungeon, the Light World's
    /// on the left, the Dark World's on the right; on each, its small keys (the game's key and how many Link has
    /// there), then its big key, map and compass as Link holds them up, the shadow of one not found yet. The
    /// dungeon Link is in framed in gold, a dungeon with nothing found yet dimmed.
    /// </summary>
    public sealed class Page : InventoryPage
    {
        private readonly Func<DungeonItemKinds> _shown;

        public Page(Func<DungeonItemKinds> shown) => _shown = shown;

        public override string Title => "Dungeon items";
        public override bool IsShown => _shown() != DungeonItemKinds.None;

        public override void Draw(Triforge.Presentation.Ui.UiPainter p, Microsoft.Xna.Framework.Rectangle area)
        {
            float S = p.S, gap = 10 * S;
            int rows = kWorlds.Max(w => w.Dungeons.Length);
            float headH = p.LineHeight(Triforge.Presentation.Ui.UiTextSize.Small) + 4 * S;
            float colW = (area.Width - gap) / 2f, cardH = (area.Height - headH) / rows;
            int k = Math.Max(1, (int)(cardH * 0.6f / 16)), icon = 16 * k;   // whole pixels
            var shown = _shown();
            var kinds = new[] { DungeonItemKinds.BigKeys, DungeonItemKinds.Maps, DungeonItemKinds.Compasses, DungeonItemKinds.Bosses }.Where(k => shown.HasFlag(k)).ToArray();
            var items = kinds.Select(kind => kind switch
            {
                DungeonItemKinds.BigKeys => Game.Items.ReceiptIcon(ReceiptId.BigKey), DungeonItemKinds.Maps => Game.Items.ReceiptIcon(ReceiptId.Map),
                DungeonItemKinds.Compasses => Game.Items.ReceiptIcon(ReceiptId.Compass), _ => BossPictures.Skull,
            }).ToArray();
            var key = shown.HasFlag(DungeonItemKinds.SmallKeys) ? Game.Items.ReceiptIcon(ReceiptId.SmallKey) : null;
            for (int c = 0; c < kWorlds.Length; c++)
            {
                var (world, dungeons) = kWorlds[c];
                float x = area.X + c * (colW + gap), y = area.Y;
                p.Text(world.ToUpperInvariant(), x + 4 * S, y, Triforge.Presentation.Ui.UiTheme.Gold, Triforge.Presentation.Ui.UiTextSize.Small);
                y += headH;
                foreach (var (d, name) in dungeons)
                {
                    bool here = IsHere(d);
                    var dungeon = Game.World.Dungeons[(DungeonId)d];
                    int keys = key == null ? 0 : here ? Game.Link.Keys : Game.World.Dungeons[(DungeonId)KeyIndex(d)].Keys;
                    var has = kinds.Select(kind => kind switch
                    {
                        DungeonItemKinds.BigKeys => dungeon.HasBigKey, DungeonItemKinds.Maps => dungeon.HasMap, DungeonItemKinds.Compasses => dungeon.HasCompass,
                        _ => (Game.World.Rooms[s_bossRooms[d]].Flags & BossBeaten) != 0,
                    }).ToArray();
                    bool any = keys > 0 || has.Any(h => h);
                    DrawCard(p, new Microsoft.Xna.Framework.Rectangle((int)x, (int)(y + 2 * S), (int)colW, (int)(cardH - 4 * S)),
                             name, here, any, keys, has, key, items, icon);
                    y += cardH;
                }
            }
        }

        // where each dungeon's boss waits (the castle's: the guard of Zelda's cell), and his mark in the room's flags
        private static readonly Dictionary<int, RoomId> s_bossRooms = new()
        {
            [1] = (RoomId)0x80, [2] = (RoomId)0xc8, [3] = (RoomId)0x33, [10] = (RoomId)0x07, [4] = (RoomId)0x20, [6] = (RoomId)0x5a, [5] = (RoomId)0x06,
            [8] = (RoomId)0x29, [11] = (RoomId)0xac, [9] = (RoomId)0xde, [7] = (RoomId)0x90, [12] = (RoomId)0xa4, [13] = (RoomId)0x0d,
        };
        private const int BossBeaten = 0x800;

        // (where a card has no room for the whole name)
        private static readonly Dictionary<string, string> s_short = new()
        {
            ["Palace of Darkness"] = "Dark Palace", ["Agahnim's Tower"] = "Castle Tower", ["Hyrule Castle"] = "Castle", ["Eastern Palace"] = "Eastern",
            ["Desert Palace"] = "Desert", ["Tower of Hera"] = "Hera", ["Swamp Palace"] = "Swamp", ["Thieves' Town"] = "Thieves", ["Ganon's Tower"] = "Ganon's",
        };

        // A dungeon's card: its name on the left, its items on the right (keys, big key, map, compass).
        private static void DrawCard(Triforge.Presentation.Ui.UiPainter p, Microsoft.Xna.Framework.Rectangle r, string name, bool here, bool any,
                                     int keys, bool[] has, ModImage key, ModImage[] items, int icon)
        {
            float S = p.S;
            p.Fill(r, any ? new Microsoft.Xna.Framework.Color(34, 32, 52) : new Microsoft.Xna.Framework.Color(18, 18, 28));
            if (here)
                p.Frame(r, Triforge.Presentation.Ui.UiTheme.Gold, Math.Max(2, (int)(2 * S)));
            float midY = r.Y + r.Height / 2f;

            // from the right: compass, map, big key, then the keys and their count
            float slot = icon + 6 * S, right = r.Right - 6 * S;
            for (int i = items.Length - 1; i >= 0; i--)
            {
                var place = new Microsoft.Xna.Framework.Rectangle((int)(right - icon), (int)(midY - icon / 2f), icon, icon);
                float a = p.Alpha;
                p.Alpha = a * (has[i] ? 1 : 0.14f);   // not found yet: its shadow, to see what is missing
                p.Image(items[i], 0, place);
                p.Alpha = a;
                right -= slot;
            }
            if (key != null)
            {
                string count = keys.ToString();
                var size = Triforge.Presentation.Ui.UiTextSize.Normal;
                float countW = p.Measure("00", size).X;
                var keyColor = keys > 0 ? Microsoft.Xna.Framework.Color.White : new Microsoft.Xna.Framework.Color(90, 88, 110);
                p.TextRight(count, right, midY - p.LineHeight(size) / 2, keyColor, size);
                right -= countW + 4 * S;
                float saved = p.Alpha;
                p.Alpha = saved * (keys > 0 ? 1 : 0.3f);
                p.Image(key, 0, new Microsoft.Xna.Framework.Rectangle((int)(right - icon / 2f), (int)(midY - icon / 2f), icon / 2, icon));
                p.Alpha = saved;
                right -= icon / 2f + 10 * S;
            }

            // the name, all the cards' in one size (the largest every name fits in)
            float room = right - (r.X + 10 * S);
            var nameSize = kWorlds.SelectMany(w => w.Dungeons).All(n => p.Measure(n.Name, Triforge.Presentation.Ui.UiTextSize.Normal).X <= room)
                ? Triforge.Presentation.Ui.UiTextSize.Normal : Triforge.Presentation.Ui.UiTextSize.Small;
            if (p.Measure(name, nameSize).X > room && s_short.TryGetValue(name, out var brief))
                name = brief;
            var ink = here ? Triforge.Presentation.Ui.UiTheme.Gold : any ? Microsoft.Xna.Framework.Color.White : new Microsoft.Xna.Framework.Color(150, 148, 170);
            Look.OneLine(p, name, r.X + 10 * S, midY - p.LineHeight(nameSize) / 2, room, ink, nameSize);
        }
    }
}
