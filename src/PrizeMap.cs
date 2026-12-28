using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The world map as the randomizers' ROMs show it: at each dungeon, the prize it holds until Link has it, whatever the
/// story says; where the dungeons' maps are found anywhere, only once Link has the dungeon's map, or once Sahasrahla (the
/// green pendant's) or the bomb shop (the red crystals') has told where it is.
/// </summary>
internal sealed class PrizeMap
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken;
    private readonly Discoveries _seen;

    // The dungeons of the game's own marks, in its order.
    private static readonly int[] s_light = { 2, 10, 3 }, s_dark = { 6, 8, 12, 11, 7, 9, 5 };
    private const int PendantsStep = 3, CrystalsStep = 7;
    private const RoomId SahasrahlasHut = (RoomId)0x105, BombShop = (RoomId)0x11c;

    public PrizeMap(ModContext ctx, Func<SeedRecord> seed, Func<string, bool> taken, Discoveries seen)
    {
        (_ctx, _seed, _taken, _seen) = (ctx, seed, taken, seen);
        Game.Events.Text.Showing.Subscribe(Told);
    }

    private GameRules Rules => _seed()?.Rules is { AsTheirRoms: true, Counters: not null } rules ? rules : null;

    /// <summary>The marks of the seed played, or the game's own back.</summary>
    public void Apply()
    {
        Game.World.Map.MarksNow = Rules == null ? null : Marks;
        Game.World.Map.BossPicture = Rules?.BossesOnMaps != true ? null : dungeon =>
        {
            if (BossPictures.PlaceOf((int)dungeon) is { } place)
                _seen.Boss(place);
            return BossPictures.Of((int)dungeon, _seed().Bosses);
        };
    }

    private IEnumerable<MapMark> Marks(bool dark)
    {
        if (Rules.PrizesAnywhere)
            yield break;   // (any item: the map tells none of them)
        var (step, dungeons) = dark ? (CrystalsStep, s_dark) : (PendantsStep, s_light);
        var places = Game.World.Map.OriginalMarks(step);
        for (int i = 0; i < dungeons.Length; i++)
            if (Shown(dungeons[i]) && Locations.kPrizes.TryGetValue(dungeons[i], out var location) && !_taken(location)
                && _seed().Items.TryGetValue(location, out var prize) && Icon(prize) is { } icon)
            {
                _seen.Prize(location);
                yield return new(places[i].X, places[i].Y, icon) { Number = prize.StartsWith("Crystal") ? prize[^1] - '0' : 0 };
            }
    }

    private static MapIcon? Icon(string prize) => prize switch
    {
        "PendantOfCourage" => MapIcon.GreenPendant, "PendantOfPower" => MapIcon.BluePendant, "PendantOfWisdom" => MapIcon.RedPendant,
        "Crystal5" or "Crystal6" => MapIcon.RedCrystal, _ => prize.StartsWith("Crystal") ? MapIcon.Crystal : null,
    };

    private bool Shown(int dungeon) =>
        !Rules.Counters.PrizeOnMap || Game.World.Dungeons[(DungeonId)dungeon].HasMap || (Revealed & 1 << dungeon) != 0;

    // ---- what Link was told ---------------------------------------------------------------------------------------
    private int Revealed => _ctx.FileData.Get("Revealed", 0);   // (a bit a dungeon)

    private void Told(MessageShowingArgs e)
    {
        if (Rules is not { } rules || !Game.World.IsIndoors)
            return;
        var prizes = Game.World.Room == SahasrahlasHut ? new[] { "PendantOfCourage" }
            : Game.World.Room == BombShop && e.Message.Id is MessageId.BombShopOffer or MessageId.BombShopSuperBombOffer ? new[] { "Crystal5", "Crystal6" } : null;
        if (prizes == null)
            return;
        int now = Revealed;
        foreach (var (dungeon, location) in Locations.kPrizes)
            if (_seed().Items.TryGetValue(location, out var prize) && prizes.Contains(prize))
            {
                now |= 1 << dungeon;
                _seen.Prize(location);
            }
        if (rules.Counters.PrizeOnMap)
            _ctx.FileData.Set("Revealed", now);
    }
}
