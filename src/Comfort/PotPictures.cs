using Microsoft.Xna.Framework;
using Randomizer.Alttpr.Doors;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>The pots a seed shuffles, shown on two rooms of the game: a hut of Kakariko, and a room of the Desert Palace with a key under a pot.</summary>
internal static class PotPictures
{
    private const int Wide = 26, High = 20;   // (tiles, in each room)
    private static readonly (RoomId Room, int X, int Y)[] s_rooms = [((RoomId)0x107, 35, 42), ((RoomId)0x63, 3, 7)];
    private static readonly ModImage[] s_pictures = new ModImage[2];

    /// <param name="setting">Of the seed (<see cref="Pots.Of"/>).</param>
    /// <param name="stars">The stars are shown.</param>
    /// <param name="count">How many there are is written below.</param>
    public static void Draw(UiPainter p, Rectangle whole, string setting, double time, bool stars = true, bool count = true)
    {
        int foot = count ? (int)(p.LineHeight(UiTextSize.Small) + 6 * p.S) : 0;
        var r = new Rectangle(whole.X, whole.Y, whole.Width, whole.Height - foot);
        var asked = Pots.Of(setting).ToHashSet();
        float S = p.S;
        int line = Look.Line(p), side = (r.Width - line) / 2;
        for (int i = 0; i < s_rooms.Length; i++)
        {
            var (room, left, top) = s_rooms[i];
            var at = new Rectangle(i == 0 ? r.X : r.Right - side, r.Y, side, r.Height);
            float zoom = Math.Max(at.Width / (Wide * 8f), at.Height / (High * 8f));
            float x = at.Center.X - Wide * 4 * zoom, y = at.Center.Y - High * 4 * zoom;
            p.Clip(at);
            p.Image(s_pictures[i] ??= Game.Graphics.RoomPicture(room, left, top, Wide, High), 0, new Rectangle((int)x, (int)y, (int)MathF.Ceiling(Wide * 8 * zoom), (int)MathF.Ceiling(High * 8 * zoom)));
            if (stars)
                foreach (var pot in asked.Where(pot => pot.Room == (int)room))
                {
                    int px = pot.Place % 128 / 2 - left, py = pot.Place / 128 - top, star = (int)(9 * zoom * 1.4f);
                    p.Image(SeedPots.Star, SeedPots.FrameAt((int)(time * 60) + (px + py) * 5), new Rectangle((int)(x + (px + 1) * 8 * zoom - star / 2f), (int)(y + (py + 1) * 8 * zoom - star / 2f), star, star));
                }
            p.Clip(null);
        }
        if (count)
        {
            p.Fill(new Rectangle(whole.X, r.Bottom, whole.Width, foot), Color.Black);
            p.TextCentered(asked.Count == 0 ? "No pot is shuffled" : $"{asked.Count} of 802 pots", whole.Center.X, r.Bottom + 3 * S, UiTheme.Gold, UiTextSize.Small);
        }
        p.Frame(whole, UiTheme.NoteBar * 0.6f, line);
    }
}
