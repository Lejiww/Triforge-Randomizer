namespace Randomizer.Gen;

/// <summary>
/// Boss shuffle (Archipelago's Bosses.py place_bosses, MIT): Simple, the game's ten bosses (Armos Knights, Lanmolas and
/// Moldorm twice for Ganon's Tower) shuffled; Full, all ten once and three drawn again; Random, any boss anywhere.
/// The most restricted places first (Tower of Hera and Ganon's Tower's top: no Armos Knights, Arrghus, Blind, Trinexx
/// nor Lanmolas; its middle: no Blind; Skull Woods: no Trinexx). Agahnim and Ganon stay. Not in Archipelago: no
/// Kholdstare in the Tower of Hera, Ganon's Tower's top and Skull Woods either, whose arenas' floor lies on the upper
/// layer its shell needs (as Trinexx's there: a hole round the shell, the floor gone).
/// </summary>
internal static class BossShuffle
{
    // (dungeon, level of Ganon's Tower) in Archipelago's order
    private static readonly (string Dungeon, string Level)[] kPlaces =
    {
        ("Ganons Tower", "top"), ("Tower of Hera", null), ("Skull Woods", null), ("Ganons Tower", "middle"),
        ("Eastern Palace", null), ("Desert Palace", null), ("Palace of Darkness", null), ("Swamp Palace", null),
        ("Thieves Town", null), ("Ice Palace", null), ("Misery Mire", null), ("Turtle Rock", null), ("Ganons Tower", "bottom"),
    };

    public static readonly string[] Bosses =
    {
        "Armos Knights", "Arrghus", "Blind", "Helmasaur King", "Kholdstare", "Lanmolas", "Moldorm", "Mothula", "Trinexx", "Vitreous",
    };

    /// <summary>A place of the shuffle (a dungeon, "Ganons Tower bottom"...) and a boss of it, as a seed names them.</summary>
    public static bool Knows(string place, string boss) =>
        kPlaces.Any(p => place == (p.Level == null ? p.Dungeon : p.Dungeon + " " + p.Level)) && Bosses.Contains(boss);

    public static bool CanPlace(string boss, string dungeon, string level) => dungeon switch
    {
        "Ganons Tower" when level == "top" => boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Trinexx" or "Lanmolas" or "Kholdstare"),
        "Ganons Tower" when level == "middle" => boss != "Blind",
        "Tower of Hera" => boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Trinexx" or "Lanmolas" or "Kholdstare"),
        "Skull Woods" => boss is not ("Trinexx" or "Kholdstare"),
        _ => true,
    };

    private static bool Restrictive((string Dungeon, string Level) p) => !Bosses.All(b => CanPlace(b, p.Dungeon, p.Level));

    /// <summary>Puts the bosses of the setting (1 Simple, 2 Full, 3 Random) in the world's dungeons.</summary>
    public static void Place(World world, int mode, Rng rng)
    {
        if (mode == 0)
            return;
        var places = kPlaces.ToList();
        rng.Shuffle(places);
        places = places.OrderBy(p => Restrictive(p) ? 0 : 1).ToList();   // stable: the restricted first
        if (mode == 3)
        {
            foreach (var (dungeon, level) in places)
                Set(world, dungeon, level, rng.Pick(Bosses.Where(b => CanPlace(b, dungeon, level)).ToList()));
            return;
        }
        var bosses = Bosses.ToList();
        bosses.AddRange(mode == 1 ? new[] { "Armos Knights", "Lanmolas", "Moldorm" } : rng.Sample(Bosses, 3));
        rng.Shuffle(bosses);
        foreach (var (dungeon, level) in places)
        {
            string chosen = null;
            for (int i = 0; i < bosses.Count; i++)
            {
                string boss = bosses[^1];
                bosses.RemoveAt(bosses.Count - 1);
                if (CanPlace(boss, dungeon, level))
                {
                    chosen = boss;
                    break;
                }
                bosses.Insert(0, boss);
            }
            Set(world, dungeon, level, chosen ?? throw new FillException($"no boss for {dungeon} {level}"));
        }
    }

    private static void Set(World world, string dungeon, string level, string boss)
    {
        var d = world.Dungeons[dungeon];
        var b = Boss.Of(boss);
        switch (level)
        {
            case "top": d.Top = b; break;
            case "middle": d.Middle = b; break;
            case "bottom": d.Bottom = b; break;
            default: d.Boss = b; break;
        }
    }
}
