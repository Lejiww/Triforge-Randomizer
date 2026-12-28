// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>Who holds the dungeons, and what beats them.</summary>
internal static class Bosses
{
    public static bool CanDefeat(string boss, State state) => boss[0] switch
    {
        '&' => Array.TrueForAll(boss[1..].Split(','), b => CanDefeat(b, state)),
        '|' => Array.Exists(boss[1..].Split(','), b => CanDefeat(b, state)),
        _ => Beats(boss, state),
    };

    /// <summary>A boss nobody has seen yet: at worst one must beat all those who can be there, at best any one of them.</summary>
    public static string Unknown(World world, string dungeon, string level) =>
        (world.Guess == Archipelago.Guess.Best ? "|" : "&") + string.Join(",", s_all.Where(b => CanPlace(world, b, dungeon, level)));

    private static bool Beats(string boss, State state) => boss switch
    {
        "Armos Knights" => state.HasBluntWeapon() || state.CanShootArrows() || state.Has("Cane of Somaria") && state.CanExtendMagic(10)
            || state.Has("Cane of Byrna") && state.CanExtendMagic(16) || state.Has("Ice Rod") && state.CanExtendMagic(32)
            || state.Has("Fire Rod") && state.CanExtendMagic(32) || state.Has("Blue Boomerang") || state.Has("Red Boomerang"),
        "Lanmolas" => state.HasBluntWeapon() || state.Has("Fire Rod") || state.Has("Ice Rod") || state.Has("Cane of Somaria") || state.Has("Cane of Byrna")
            || state.CanShootArrows(),
        "Moldorm" => state.HasBluntWeapon(),
        "Helmasaur King" => state.HasSword() || state.CanShootArrows(),
        "Arrghus" => state.Has("Hookshot") && (state.HasBluntWeapon() || state.Has("Fire Rod") && (state.CanShootArrows() || state.CanExtendMagic(12))
            || state.Has("Ice Rod") && (state.CanShootArrows() || state.CanExtendMagic(16))),
        "Mothula" => state.HasBluntWeapon() || state.Has("Fire Rod") && state.CanExtendMagic(10) || state.Has("Cane of Somaria") && state.CanExtendMagic(16)
            || state.Has("Cane of Byrna") && state.CanExtendMagic(16) || state.CanGetGoodBee(),
        "Blind" => state.HasBluntWeapon() || state.Has("Cane of Somaria") || state.Has("Cane of Byrna"),
        "Kholdstare" => (state.Has("Fire Rod") || state.Has("Bombos") && (state.HasSword() || state.Swordless))
            && (state.HasBluntWeapon() || state.Has("Fire Rod") && state.CanExtendMagic(20)
                || state.Has("Fire Rod") && state.Has("Bombos") && state.Swordless && state.CanExtendMagic(16)),
        "Vitreous" => state.CanShootArrows() || state.HasBluntWeapon(),
        "Trinexx" => state.Has("Fire Rod") && state.Has("Ice Rod") && (state.Has("Hammer") || state.Has("Tempered Sword") || state.Has("Golden Sword")
            || state.Has("Master Sword") && state.CanExtendMagic(16) || state.HasSword() && state.CanExtendMagic(32)),
        "Agahnim" or "Agahnim2" => state.HasSword() || state.Has("Hammer") || state.Has("Bug Catching Net"),
        _ => throw new Gen.FillException("no one is called " + boss),
    };

    private static readonly string[] s_all =
    [
        "Agahnim", "Agahnim2", "Armos Knights", "Arrghus", "Blind", "Helmasaur King", "Kholdstare", "Lanmolas", "Moldorm", "Mothula", "Trinexx", "Vitreous",
    ];

    /// <summary>From the place that takes the fewest to the one that takes them all.</summary>
    private static readonly (string Dungeon, string Level)[] s_places =
    [
        ("Ganons Tower", "top"), ("Tower of Hera", null), ("Skull Woods", null), ("Ganons Tower", "middle"), ("Eastern Palace", null), ("Desert Palace", null),
        ("Palace of Darkness", null), ("Swamp Palace", null), ("Thieves Town", null), ("Ice Palace", null), ("Misery Mire", null), ("Turtle Rock", null),
        ("Ganons Tower", "bottom"),
    ];

    private static bool CanPlace(World world, string boss, string dungeon, string level)
    {
        if (world.Swords == "swordless" && boss == "Kholdstare" && dungeon != "Ice Palace")
            return false;
        if (dungeon == "Tower of Hera" || dungeon == "Ganons Tower" && level == "top")
            return boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Trinexx" or "Lanmolas" or "Agahnim" or "Agahnim2");
        if (dungeon == "Ganons Tower" && level == "middle" && boss == "Blind" || dungeon == "Skull Woods" && boss == "Trinexx")
            return false;
        return boss is not ("Agahnim" or "Agahnim2");
    }

    public static void Place(World world, Draws draws)
    {
        if (world.Wishes.Bosses == "none")
            return;
        var places = s_places.ToList();
        var some = s_all.Where(b => b is not ("Agahnim" or "Agahnim2")).ToList();
        if (world.Wishes.Bosses == "chaos")
        {
            foreach (var (dungeon, level) in places)
                Put(world, dungeon, level, draws.One(some.Where(b => CanPlace(world, b, dungeon, level)).ToList()));
            return;
        }
        if (world.Swords == "swordless")   // (only there can it be beaten without a sword)
        {
            world.Dungeon("Ice Palace").Boss = "Kholdstare";
            places.Remove(("Ice Palace", null));
            some.Remove("Kholdstare");
        }
        List<string> bosses = world.Wishes.Bosses == "basic" ? [.. some, "Armos Knights", "Lanmolas", "Moldorm"] : [.. s_all, draws.One(some), draws.One(some), draws.One(some)];
        draws.Shuffle(bosses);
        foreach (var (dungeon, level) in places)
        {
            string boss = bosses.Find(b => CanPlace(world, b, dungeon, level)) ?? throw new Gen.FillException("no one can hold " + dungeon);
            bosses.Remove(boss);
            Put(world, dungeon, level, boss);
        }

    }

    public static void Put(World world, string dungeon, string level, string boss)
    {
        var where = world.Dungeon(dungeon) ?? world.Dungeon("Inverted " + dungeon);
        if (level == null)
            where.Boss = boss;
        else
            where.Bosses[level] = boss;
    }

    /// <summary>Every place where one waits.</summary>
    public static IEnumerable<(string Dungeon, string Level)> Places => s_places;
}
