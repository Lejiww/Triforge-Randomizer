namespace Randomizer.Gen;

/// <summary>
/// The enemies' numbers of a seed: each sprite type's health (-1: the game's), its damage group (-1: the game's; the
/// touch damage byte's low 4 bits; a ROM's: the whole byte), each damage group's damage by mail (null or -1: the game's;
/// 10 x 3, eighths of a heart).
/// </summary>
internal sealed record EnemyTables(int[] Health, int[] DamageGroup, int[] GroupDamage);

/// <summary>
/// Enemy health and enemy damage (Archipelago's EnemizerPatches.py, MIT, after the Enemizer): health drawn in the
/// setting's range for every sprite type the game hurts (Easy 1-3, Hard 2-24, Expert 4-49); damage: every sprite type a
/// group drawn among 0-7, the 10 groups' damage drawn (Shuffled: green 0-31 eighths, blue and red mails 3/4 and 3/8 of
/// it; Random: 0-63 for each mail). Bosses and a few special sprites keep theirs.
/// </summary>
internal static class EnemyStats
{
    public const int Types = 243;

    // the sprites the Enemizer never changes (bosses, their parts, shopkeepers, NPCs that act on hits...)
    private static readonly HashSet<int> kExcluded = new()
    {
        0x09, 0x53, 0x54, 0x70, 0x7A, 0x7B, 0x88, 0x89, 0x8C, 0x8D, 0x92,
        0xA2, 0xA3, 0xA4, 0xBD, 0xBE, 0xBF, 0xCB, 0xCC, 0xCD, 0xCE, 0xD6, 0xD7,
    };

    public static EnemyTables Make(Settings settings, Rng rng)
    {
        int health = settings["health"], damage = settings["damage"];
        if (health == 0 && damage == 0)
            return null;
        var hp = Enumerable.Repeat(-1, Types).ToArray();
        if (health != 0)
        {
            var (min, max) = health switch { 1 => (1, 4), 2 => (2, 25), _ => (4, 50) };
            for (int t = 0; t < Types; t++)
                if (!kExcluded.Contains(t))
                    hp[t] = min + rng.Below(max - min);
        }
        var group = Enumerable.Repeat(-1, Types).ToArray();
        int[] groups = null;
        if (damage != 0)
        {
            for (int t = 0; t < Types; t++)
                if (!kExcluded.Contains(t))
                    group[t] = rng.Below(8);
            bool chaos = damage == 2;
            groups = new int[30];
            for (int g = 0; g < 10; g++)
            {
                int green = rng.Below(chaos ? 64 : 32);
                groups[3 * g] = green;
                groups[3 * g + 1] = chaos ? rng.Below(64) : green * 3 / 4;
                groups[3 * g + 2] = chaos ? rng.Below(64) : green * 3 / 8;
            }
        }
        return new EnemyTables(hp, group, groups);
    }
}
