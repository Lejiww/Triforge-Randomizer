using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>What a setting of <see cref="ComfortOptions"/> looks like, drawn beside it from the game's data: hearts, the menu coming down, a place in the seed's colors, the character.</summary>
internal sealed class ComfortPictures
{
    private readonly PlayerComfort _comfort;
    private readonly Dictionary<string, (string Of, ModImage Picture)> _drawn = new();

    public ComfortPictures(PlayerComfort comfort) => _comfort = comfort;

    /// <summary>What to draw for a setting in the rectangle given; null: nothing to show.</summary>
    public Action<Rectangle> Of(UiPainter p, string key, double time) => Drawing(p, key, time) is not { } draw ? null : key == "item_counter" ? draw : r =>
    {
        draw(r);
        // (as the setting is now, at once)
        float S = p.S, w = p.Measure("LIVE", UiTextSize.Small).X + 14 * S, h = p.LineHeight(UiTextSize.Small) + 2 * S;
        p.Fill(new Rectangle((int)(r.Right - w), r.Y, (int)w, (int)h), UiTheme.Gold);
        p.TextCentered("LIVE", r.Right - w / 2, r.Y + S, Look.DarkInk, UiTextSize.Small);
    };

    private Action<Rectangle> Drawing(UiPainter p, string key, double time) => key switch
    {
        "heartbeep" or "heartcolor" => r => Hearts(p, r, key, time),
        "menuspeed" => r => Menu(p, r, time),
        "ow_palettes" => r => Place(p, r, key, () => Game.Graphics.AreaPicture(AreaId.LinksHouse, 3, 10, 24, 12)),
        "uw_palettes" => r => Place(p, r, key, () => Game.Graphics.RoomPicture(RoomId.EasternPalace1FBigChest, 8, 20, 48, 24)),
        "hud_palettes" => r => Items(p, r, key),
        "sword_palettes" => r => Colors(p, r, key, PaletteId.Sword, 3),
        "shield_palettes" => r => Colors(p, r, key, PaletteId.Shield, 4),
        "pot_marks" => r => PotPictures.Draw(p, r, "all", time, _comfort.Of("pot_marks") != "false", false),
        "sprite" => r => Character(p, r, time),
        "item_counter" => r => { Ground(p, r); Pills.Draw(p, new Vector2(r.Right - 14 * p.S, r.Y + 14 * p.S), [Pills.Items(47, 216)]); },
        _ => null,
    };

    private void Ground(UiPainter p, Rectangle r) => Cover(p, r, Kept("ground", "", () => _comfort.WithGameColors(() => Game.Graphics.AreaPicture(AreaId.LinksHouse, 3, 10, 24, 12))));

    private ModImage Kept(string key, string of, Func<ModImage> draw)
    {
        if (!_drawn.TryGetValue(key, out var known) || known.Of != of)
            _drawn[key] = known = (of, draw());
        return known.Picture;
    }

    // the picture over the whole rectangle, its sides cut
    private static void Cover(UiPainter p, Rectangle r, ModImage picture)
    {
        float zoom = Math.Max(r.Width / (float)picture.Width, r.Height / (float)picture.Height);
        int w = (int)MathF.Ceiling(picture.Width * zoom), h = (int)MathF.Ceiling(picture.Height * zoom);
        p.Clip(r);
        p.Image(picture, 0, new Rectangle(r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h));
        p.Clip(null);
        p.Frame(r, UiTheme.NoteBar * 0.6f, Look.Line(p));
    }

    private void Hearts(UiPainter p, Rectangle r, string key, double time)
    {
        Ground(p, r);
        string color = _comfort.Settings["heartcolor"];
        if (color == Option.Random)
            color = _comfort.Plays ? _comfort.Of("heartcolor") : new[] { "red", "blue", "green", "yellow" }[(int)(time / 1.2) % 4];
        var ink = color switch { "blue" => HeartColor.Blue, "green" => HeartColor.Green, "yellow" => HeartColor.Yellow, _ => HeartColor.Red };
        // the beep's own rhythm: the heart left stands out at each
        int every = _comfort.Of("heartbeep") switch { "off" => 0, "quarter" => 128, "half" => 64, "double" => 16, _ => 32 };
        bool beats = key == "heartbeep" && every > 0 && (int)(time * 60) % every < 6;
        const int Count = 8;
        int one = 8 * Math.Max(1, (int)(r.Width / (Count + 1.5f) / 8)), y = r.Y + (r.Height - one) / 2, x = r.X + (r.Width - Count * one) / 2;
        p.Fill(new Rectangle(r.X, y - one / 2, r.Width, one * 2), Color.Black * 0.35f);
        for (int i = 0; i < Count; i++)
        {
            int more = i == 0 && beats ? one / 4 : 0;
            p.Image(Game.Items.HeartIcon(ink, key == "heartbeep" ? i == 0 : i < 5, true), 0, new Rectangle(x + i * one - more, y - more, one + 2 * more, one + 2 * more));
        }
    }

    // the item menu as it comes down over the game's picture, waits, and goes up
    private void Menu(UiPainter p, Rectangle r, double time)
    {
        Ground(p, r);
        int step = _comfort.Of("menuspeed") switch { "half" => 4, "double" => 16, "triple" => 24, "quadruple" => 32, "instant" => 232, _ => 8 };
        int moves = (232 + step - 1) / step, frame = (int)(time * 60) % (2 * moves + 100);
        int down = frame < moves ? frame + 1 : frame < moves + 50 ? moves : frame < 2 * moves + 50 ? 2 * moves + 49 - frame : 0;
        float part = Math.Min(1, down * step / 232f);
        float S = p.S;
        int h = (int)(r.Height * 0.92f), w = (int)(h * 1.15f);
        var menu = new Rectangle(r.X + (r.Width - w) / 2, r.Y + (int)(h * part) - h, w, h);
        p.Clip(r);
        p.Fill(menu, Color.Black * 0.88f);
        p.Frame(new Rectangle(menu.X + (int)(6 * S), menu.Y + (int)(6 * S), w - (int)(12 * S), h - (int)(12 * S)), UiTheme.Ok, Look.Line(p));
        int cell = w / 6, icon = 16 * Math.Max(1, cell * 3 / 4 / 16);
        for (int i = 0; i < 10; i++)
            p.Image(Game.Items[s_items[i]].IconAt(1, true), 0, new Rectangle(menu.X + cell / 2 + i % 5 * cell + (cell - icon) / 2, menu.Y + h / 2 - icon - 4 + i / 5 * (icon + 8), icon, icon));
        p.Clip(null);
    }

    private static readonly ItemId[] s_items = { ItemId.Bow, ItemId.Boomerang, ItemId.Hookshot, ItemId.Bombs, ItemId.Mushroom, ItemId.FireRod, ItemId.IceRod, ItemId.Lamp, ItemId.Hammer, ItemId.Flute };

    private string Asked(string key) => _comfort.Settings[key] + (_comfort.Plays ? " " + _comfort.Of(key) : "");

    private void Place(UiPainter p, Rectangle r, string key, Func<ModImage> draw)
    {
        var place = Kept(key + " game", "", () => _comfort.WithGameColors(draw));
        Cover(p, r, Kept(key, Asked(key), () => _comfort.ColorsOf(key) is { } colors ? place.Recolor(colors.Of) : place));
    }

    private void Items(UiPainter p, Rectangle r, string key)
    {
        Ground(p, r);
        p.Fill(new Rectangle(r.X, r.Y + r.Height / 5, r.Width, r.Height * 3 / 5), Color.Black * 0.75f);
        var row = Kept(key, Asked(key), () =>
        {
            var plain = _comfort.WithGameColors(() => ModImage.Compose(6 * 20, 16, s_items.Take(6).Select((item, i) => (Game.Items[item].IconAt(1, true), 0, 0, 16, 16, i * 20 + 2, 0, false, false)).ToArray()));
            return _comfort.ColorsOf(key) is { } colors ? plain.Recolor(c => c >> 24 == 0 ? c : colors.Of(c)) : plain;
        });
        int zoom = Math.Max(1, Math.Min(r.Width / row.Width, r.Height * 3 / 5 / row.Height));
        p.Image(row, 0, new Rectangle(r.X + (r.Width - row.Width * zoom) / 2, r.Y + (r.Height - row.Height * zoom) / 2, row.Width * zoom, row.Height * zoom));
    }

    // every sword's (or shield's) own colors, from the first to the best
    private void Colors(UiPainter p, Rectangle r, string key, PaletteId id, int each)
    {
        var colors = Game.Graphics.Palettes[id].Original;
        var shuffle = _comfort.ColorsOf(key);
        int count = colors.Length / each, gap = (int)(10 * p.S), w = (r.Width - gap * (count + 1)) / count, band = r.Height / (each + 1);
        p.Fill(r, UiTheme.Value);
        for (int i = 0; i < count; i++)
            for (int c = 0; c < each; c++)
            {
                uint ink = shuffle?.Of(colors[i * each + c]) ?? colors[i * each + c];
                p.Fill(new Rectangle(r.X + gap + i * (w + gap), r.Y + band / 2 + c * band, w, band), new Color(ink | 0xff000000u));
            }
        p.Frame(r, UiTheme.NoteBar * 0.6f, Look.Line(p));
    }

    private void Character(UiPainter p, Rectangle r, double time)
    {
        Ground(p, r);
        string file = _comfort.Settings["sprite"];
        var files = _comfort.Characters.Files;
        var look = file == Option.Random && files.Count > 0 && !_comfort.Plays ? _comfort.Characters.Of(files[(int)(time / 2) % files.Count]) : _comfort.Character;
        CharacterPicture.Draw(p, look ?? Game.Graphics.Link.Original, r, time);
    }
}
