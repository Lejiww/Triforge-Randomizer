using Randomizer.Archipelago;

namespace Randomizer.Tracking;

/// <summary>
/// What the player has and has seen of the seed: the only thing the tracker may know beside its settings. What is not in
/// here was never on the screen.
/// </summary>
internal sealed class Sight
{
    /// <summary>What Link has: how many of each (the small keys, all those found, used or not).</summary>
    public Dictionary<Thing, int> Have { get; init; } = new();

    /// <summary>All of it by the names of the seeds, one after the other, the first hearts too.</summary>
    public List<string> Items { get; init; } = new();

    /// <summary>The places emptied, and what was seen without being taken: its item ("": another player's).</summary>
    public HashSet<string> Taken { get; init; } = new();
    public Dictionary<string, string> Seen { get; init; } = new();

    /// <summary>What each place held, once it is emptied or seen (an item of another player's: "").</summary>
    public Dictionary<string, string> Held { get; init; } = new();

    /// <summary>The medallion on each sign, once read.</summary>
    public Thing Mire { get; init; } = Thing.Nothing;
    public Thing TurtleRock { get; init; } = Thing.Nothing;

    /// <summary>Who was seen in the bosses' rooms ("Eastern Palace", "Ganons Tower top"...).</summary>
    public Dictionary<string, string> Bosses { get; init; } = new();

    /// <summary>The doors gone through (their place in the game's table), the holes (theirs), the ways out (their row).</summary>
    public HashSet<int> Doors { get; init; } = new();
    public HashSet<int> Holes { get; init; } = new();
    public HashSet<int> Exits { get; init; } = new();

    /// <summary>The rooms of the shops visited.</summary>
    public HashSet<string> Shops { get; init; } = new();

    /// <summary>Zelda is in the sanctuary (a seed that starts under the rain).</summary>
    public bool Zelda { get; init; }
    public bool Agahnim1 { get; init; }
    public bool Agahnim2 { get; init; }

    /// <summary>Counts items by the names the seeds give them, those that grow as far as this seed lets them.</summary>
    public static Dictionary<Thing, int> Count(IEnumerable<string> items, GameRules rules)
    {
        var have = new Dictionary<Thing, int>();
        void Add(Thing thing, int count = 1) => have[thing] = have.GetValueOrDefault(thing) + count;
        var (sword, shield, bow, glove) = (new Growing(), new Growing(), new Growing(), new Growing());
        foreach (string item in items)
            switch (item)
            {
                case "ProgressiveSword": sword.More++; break;
                case "L1Sword": sword.Least(1); break;
                case "L1SwordAndShield": sword.Least(1); shield.Least(1); break;
                case "L2Sword" or "MasterSword": sword.Least(2); break;
                case "L3Sword": sword.Least(3); break;
                case "L4Sword": sword.Least(4); break;
                case "ProgressiveShield": shield.More++; break;
                case "BlueShield": shield.Least(1); break;
                case "RedShield": shield.Least(2); break;
                case "MirrorShield": shield.Least(3); break;
                case "ProgressiveBow": bow.More++; break;
                case "Bow" or "BowAndArrows": bow.Least(1); break;
                case "BowAndSilverArrows" or "SilverArrowUpgrade": bow.Least(2); break;
                case "ProgressiveGlove": glove.More++; break;
                case "PowerGlove": glove.Least(1); break;
                case "TitansMitt": glove.Least(2); break;
                case not null when Roms.RomItems.DungeonOfRing(item) is >= 0 and var dungeon:
                    if (Archipelago.Items.TryPlan(Roms.RomItems.ToArchipelago("Key" + item[Roms.RomItems.Ring.Length..]), out var key))
                        Add(key.Kind, rules.KeysOf(dungeon));
                    break;
                default:
                    if (Archipelago.Items.TryPlan(Roms.RomItems.ToArchipelago(item), out var plan))
                        Add(plan.Kind);
                    break;
            }
        Grown(sword.Now(rules.Swords.Count), Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword);
        Grown(shield.Now(rules.Shields.Count), Thing.BlueShield, Thing.RedShield, Thing.MirrorShield);
        Grown(bow.Now(rules.Bows.Count), Thing.Bow, Thing.SilverBow);
        Grown(glove.Now(2), Thing.PowerGlove, Thing.TitansMitts);
        return have;

        void Grown(int level, params Thing[] steps)
        {
            for (int i = 0; i < level && i < steps.Length; i++)
                Add(steps[i]);
        }
    }

    private struct Growing
    {
        private int _least;
        public int More;
        public void Least(int level) => _least = Math.Max(_least, level);
        public readonly int Now(int most) => Math.Max(_least, Math.Min(_least + More, most));
    }
}
