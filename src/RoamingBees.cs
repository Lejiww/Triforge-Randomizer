using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The bees enemies may leave (alttpr.com's Customizer has them among its prizes). The game can only make one of its own prizes
/// of a beaten enemy: it is asked for a rupee, whose place the bees take before it is seen.
/// </summary>
internal sealed class RoamingBees
{
    // what the prizes' tables say in the bees' place: numbers the game gives no prize
    private const byte Swarm = 1, GoodBee = 2;
    // a prize an enemy has just left: how long it cannot be taken yet, and that it does not stay
    private const int JustLeft = 20, Leaves = 255, Living = 9;

    private readonly List<(int Slot, SpriteId Bees)> _asked = new();

    public RoamingBees() => Game.Events.Frame.Ended.Subscribe(_ => Come());

    /// <summary>A prize of an enemy, as the game's tables are to say it.</summary>
    public static byte Told(int prize) => prize switch { PrizeRecord.Bees => Swarm, PrizeRecord.GoodBee => GoodBee, _ => (byte)prize };

    /// <summary>Over all that changes the prizes: to be put on last.</summary>
    public void Apply(PrizeRecord prizes)
    {
        _asked.Clear();
        if (prizes == null || !prizes.Packs.Append(prizes.Stun).Any(p => p is PrizeRecord.Bees or PrizeRecord.GoodBee))
            return;
        var before = Game.Items.Functions.Prizes;
        Game.Items.Functions.Prizes = prize =>
        {
            if (prize is not (Swarm or GoodBee))
                return before?.Invoke(prize) ?? prize;
            _asked.Add((Game.Memory.cur_object_index, prize == Swarm ? SpriteId.Bee : SpriteId.GoodBee));
            return (byte)SpriteId.GreenRupee;
        };
    }

    // The rupees become what was asked for: the game does the rest at its next turn, as with bees shaken from a tree.
    private void Come()
    {
        foreach (var (slot, bees) in _asked)
        {
            // (most often the enemy itself; else one that another has just left)
            int at = IsNew(slot) ? slot : Enumerable.Range(0, 16).FirstOrDefault(IsNew, -1);
            if (at >= 0)
                Game.Memory.sprite_type[at] = (byte)bees;
        }
        _asked.Clear();
    }

    private static bool IsNew(int slot)
    {
        var m = Game.Memory;
        return slot < 16 && m.sprite_type[slot] == (byte)SpriteId.GreenRupee && m.sprite_state[slot] == Living && m.sprite_delay_aux4[slot] >= JustLeft && m.sprite_stunned[slot] >= Leaves - 1;
    }
}
