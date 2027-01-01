using Triforge.Api;
using Pots = Randomizer.Alttpr.Doors.Pots;

namespace Randomizer;

/// <summary>
/// The pots of a seed that shuffles them, in the game: what comes out of each in place of what the game hides there. What the game has
/// of its own for a pot (rupees, hearts, magic, bombs, arrows, a cucco, nothing) comes out as it always does; anything else lies there
/// until Link takes it. A pot already opened has what the game hides in it again, but for a key, which is in its seed's place.
/// </summary>
internal sealed class SeedPots
{
    private static readonly Lazy<Dictionary<RoomPot, Alttpr.Doors.Pot>> s_pots = new(() => Pots.All.ToDictionary(p => RoomPot.Of(p.Room, p.Place)));
    private static readonly Lazy<Dictionary<string, Alttpr.Doors.Pot>> s_named = new(() => Pots.All.ToDictionary(p => p.Name));

    /// <summary>The place of a seed a pot is.</summary>
    public static string NameOf(RoomPot pot) => s_pots.Value.GetValueOrDefault(pot)?.Name;
    /// <summary>The pot a place of a seed is, null: it is none.</summary>
    public static Alttpr.Doors.Pot Named(string location) => s_named.Value.GetValueOrDefault(location);
    public static IEnumerable<string> Names => s_named.Value.Keys;

    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken, _isAnothers;
    private readonly Func<bool> _marks;
    private readonly Action<string, string> _found;
    private int _time;

    /// <param name="found">An item of the seed is found without Link stopping: the item, its place.</param>
    public SeedPots(Func<SeedRecord> seed, Func<string, bool> taken, Func<string, bool> isAnothers, Func<bool> marks, Action<string, string> found)
    {
        (_seed, _taken, _isAnothers, _marks, _found) = (seed, taken, isAnothers, marks, found);
        Game.Events.World.PotOpening.Subscribe(Opening);
        Game.Events.Frame.Ended.Subscribe(_ => Mark());
    }

    private void Opening(PotOpeningArgs e)
    {
        if (_seed() is not { } seed || s_pots.Value.GetValueOrDefault(e.Pot) is not { } pot || !seed.Items.TryGetValue(pot.Name, out var item))
            return;
        if (_taken(pot.Name))
        {
            if (pot.HasKey)
                e.Secret = RoomSecretKind.Nothing;
            return;
        }
        if (_isAnothers(pot.Name) || !ComesOut(e, item))
            e.IsFind = true;
        else
            _found(item, pot.Name);
    }

    // What the game can have come out of a pot by itself.
    private static bool ComesOut(PotOpeningArgs e, string item)
    {
        if (item == "TwentyRupees" || item == "TenArrows")
        {
            e.Sprite = item == "TwentyRupees" ? SpriteId.RedRupee : SpriteId.Arrows10;
            return true;
        }
        e.Secret = item switch
        {
            "Nothing" => RoomSecretKind.Nothing, "OneRupee" => RoomSecretKind.GreenRupee, "FiveRupees" => RoomSecretKind.BlueRupee, "Heart" => RoomSecretKind.Heart,
            "SmallMagic" => RoomSecretKind.SmallMagic, "FullMagic" => RoomSecretKind.FullMagic, "Bomb" => RoomSecretKind.Bomb, "FiveArrows" => RoomSecretKind.Arrows,
            "Cucco" => RoomSecretKind.Cucco, _ => null,
        };
        return e.Secret != null;
    }

    /// <summary>A few bombs or arrows, which Link takes without stopping. False: it is something else.</summary>
    public static bool Fills(string item)
    {
        var ram = Game.Memory;
        switch (item)
        {
            case "ThreeBombs": ram.link_bomb_filler += 3; return true;
            case "TenBombs": ram.link_bomb_filler += 10; return true;
            case "Arrow": ram.link_arrow_filler += 1; return true;
            default: return false;
        }
    }

    // ---- a star on each pot that still holds something of the seed

    private void Mark()
    {
        _time++;
        if (!Game.World.IsPlaying || !Game.World.IsIndoors || _seed() is not { } seed || !_marks() || Game.World.Room is not { } here)
            return;
        foreach (var at in Game.World.Rooms[here].Pots)
            if (NameOf(at) is { } name && seed.Items.ContainsKey(name) && !_taken(name))
            {
                int x = ((int)at.Room % 16 * 64 + at.X) * 8, y = ((int)at.Room / 16 * 64 + at.Y % 64) * 8;
                Game.Graphics.DrawWorldInFront(Star, FrameAt(_time + (at.X + at.Y) * 5), x + 4, y, 2);
            }
    }

    /// <summary>The star's frame at this time of the game's (60 of them a second): it grows, then fades, one pot after the other.</summary>
    public static int FrameAt(int time) => (time % 96 / 8) switch { 0 or 4 => 0, 1 or 3 => 1, 2 => 2, _ => 3 };

    private static ModImage s_star;
    /// <summary>The star on a pot, 9 pixels by 9: small, larger, whole, then a mere dot.</summary>
    public static ModImage Star => s_star ??= Drawn();

    private static ModImage Drawn()
    {
        const int Side = 9, Mid = 4;
        const uint White = 0xffffffff, Gold = 0xff40d8f8, Edge = 0xff103050;
        var px = new uint[Side * 4 * Side];
        int[] arms = { 2, 3, 4, 1 };
        for (int f = 0; f < 4; f++)
        {
            void Put(int x, int y, uint c)
            {
                if (x is >= 0 and < Side && y is >= 0 and < Side && (c != Edge || px[y * Side * 4 + f * Side + x] == 0))
                    px[y * Side * 4 + f * Side + x] = c;
            }
            for (int i = -arms[f]; i <= arms[f]; i++)
                foreach (var (x, y) in new[] { (Mid + i, Mid), (Mid, Mid + i) })
                    Put(x, y, Math.Abs(i) <= arms[f] / 2 ? White : Gold);
            if (arms[f] > 2)
                foreach (var (x, y) in new[] { (Mid - 1, Mid - 1), (Mid + 1, Mid - 1), (Mid - 1, Mid + 1), (Mid + 1, Mid + 1) })
                    Put(x, y, Gold);
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                    if (px[y * Side * 4 + f * Side + x] is White or Gold)
                        foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                            Put(x + dx, y + dy, Edge);
        }
        return new ModImage(Side * 4, Side, px, Side, Side);
    }
}
