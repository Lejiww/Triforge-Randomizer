using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The dungeons' prizes of the seed played: the pendants and the crystals each in its dungeon or, in Archipelago's beta
/// (<see cref="GameRules.PrizesAnywhere"/>), places like any other, that hold any item.
/// </summary>
internal static class DungeonPrizes
{
    /// <summary>The pendant or the crystal an item is, null for the others.</summary>
    public static DungeonPrize? Of(string item) => item switch
    {
        "PendantOfCourage" => DungeonPrize.Pendant(1),
        "PendantOfPower" => DungeonPrize.Pendant(2),
        "PendantOfWisdom" => DungeonPrize.Pendant(3),
        _ when item.StartsWith("Crystal") && int.TryParse(item[7..], out int n) && n is >= 1 and <= 7 => DungeonPrize.Crystal(n),
        _ => null,
    };

    /// <summary>What falls in each dungeon, for the seed played (the game's own put back first).</summary>
    /// <param name="look">An item's picture.</param>
    public static void Apply(SeedRecord seed, Func<string, bool> taken, Func<string, ModImage> look)
    {
        Game.World.Dungeons.ResetPrizes();
        if (seed == null)
            return;
        foreach (var (dungeon, location) in Locations.kPrizes)
        {
            if (!seed.Items.TryGetValue(location, out var item))
                continue;
            var place = Game.World.Dungeons[(DungeonId)dungeon];
            if (seed.Rules.PrizesAnywhere)
                place.OwnPrize = new OwnPrize(ReceiptId.PendantOfCourage, () => taken(location)) { Picture = () => look(item) };
            else if (Of(item) is { } prize)
                place.Prize = prize;
        }
    }
}
