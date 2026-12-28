// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>A boss, and what beats it.</summary>
internal sealed record Boss(string Name, string EnemizerName, Func<State, bool> CanDefeat);

/// <summary>What beats each boss, and where each waits.</summary>
internal sealed class Bosses(World world) : Knowing(world)
{
    public static readonly string[] All = ["Armos Knights", "Arrghus", "Blind", "Helmasaur King", "Kholdstare", "Lanmolas", "Moldorm", "Mothula", "Trinexx", "Vitreous"];

    public Boss Of(string name) => name switch
    {
        "Armos Knights" => new(name, "Armos", ArmosKnights),
        "Lanmolas" => new(name, "Lanmola", Lanmolas),
        "Moldorm" => new(name, "Moldorm", HasMeleeWeapon),
        "Helmasaur King" => new(name, "Helmasaur", HelmasaurKing),
        "Arrghus" => new(name, "Arrghus", Arrghus),
        "Mothula" => new(name, "Mothula", Mothula),
        "Blind" => new(name, "Blind", s => HasMeleeWeapon(s) || s.Has(player, Thing.CaneOfSomaria) || s.Has(player, Thing.CaneOfByrna)),
        "Kholdstare" => new(name, "Kholdstare", Kholdstare),
        "Vitreous" => new(name, "Vitreous", Vitreous),
        "Trinexx" => new(name, "Trinexx", Trinexx),
        "Agahnim" or "Agahnim2" => new(name, name, s => HasSword(s) || s.Has(player, Thing.Hammer) || s.Has(player, Thing.BugCatchingNet)),
        _ => throw new Gen.FillException("no boss is called " + name),
    };

    private bool ArmosKnights(State state) => HasMeleeWeapon(state) || CanShootArrows(state)
        || state.Has(player, Thing.CaneOfSomaria) && CanExtendMagic(state, 10) || state.Has(player, Thing.CaneOfByrna) && CanExtendMagic(state, 16)
        || state.Has(player, Thing.IceRod) && CanExtendMagic(state, 32) || state.Has(player, Thing.FireRod) && CanExtendMagic(state, 32)
        || state.Has(player, Thing.BlueBoomerang) || state.Has(player, Thing.RedBoomerang);

    private bool Lanmolas(State state) => HasMeleeWeapon(state)
        || state.HasAny(player, Thing.FireRod, Thing.IceRod, Thing.CaneOfSomaria, Thing.CaneOfByrna) || CanShootArrows(state);

    private bool HelmasaurKing(State state) =>
        (CanUseBombs(state, 5) || state.Has(player, Thing.Hammer)) && (HasSword(state) || CanShootArrows(state));

    private bool Arrghus(State state) => state.Has(player, Thing.Hookshot) && (HasMeleeWeapon(state)
        || state.Has(player, Thing.FireRod) && (CanShootArrows(state) || CanExtendMagic(state, 12))
        || state.Has(player, Thing.IceRod) && (CanShootArrows(state) || CanExtendMagic(state, 16)));

    private bool Mothula(State state) => HasMeleeWeapon(state) || state.Has(player, Thing.FireRod) && CanExtendMagic(state, 10)
        || state.Has(player, Thing.CaneOfSomaria) && CanExtendMagic(state, 16) || state.Has(player, Thing.CaneOfByrna) && CanExtendMagic(state, 16) || CanGetGoodBee(state);

    private bool Kholdstare(State state) => CanMeltThings(state) && (HasMeleeWeapon(state) || state.Has(player, Thing.FireRod) && CanExtendMagic(state, 20)
        || state.Has(player, Thing.FireRod) && state.Has(player, Thing.Bombos) && Options.Swordless && CanExtendMagic(state, 16));

    private bool Vitreous(State state) => CanShootArrows(state) && CanUseBombs(state, 10) || CanShootArrows(state, 35) || state.Has(player, Thing.SilverBow)
        || HasMeleeWeapon(state);

    private bool Trinexx(State state) => state.Has(player, Thing.FireRod) && state.Has(player, Thing.IceRod)
        && (state.HasAny(player, Thing.Hammer, Thing.TemperedSword, Thing.GoldenSword) || state.Has(player, Thing.MasterSword) && CanExtendMagic(state, 16)
            || HasSword(state) && CanExtendMagic(state, 32));

    /// <summary>One that is not known, who waits in a place of the shuffle: any that can be there.</summary>
    public Boss Unknown(string dungeon, string floor)
    {
        var some = All.Where(b => CanBe(b, (dungeon, floor))).Select(Of).ToArray();
        // (in Thieves' Town, Blind is the one who asks the most)
        return new("?", dungeon == "Thieves Town" && world.Guess == Guess.Worst ? "Blind" : "?",
            world.Guess == Guess.Worst ? s => Array.TrueForAll(some, b => b.CanDefeat(s)) : s => Array.Exists(some, b => b.CanDefeat(s)));
    }

    /// <summary>Ganon needs a silver arrow, or, where glitches may be asked, enough to light his torches again and again.</summary>
    public bool Ganon(State state)
    {
        if (Options.Swordless)
            return state.Has(player, Thing.Hammer) && HasFireSource(state) && state.Has(player, Thing.SilverBow) && CanShootArrows(state);
        if (!HasBeamSword(state) || !HasFireSource(state))
            return false;
        bool silver = state.Has(player, Thing.SilverBow) && CanShootArrows(state);
        return silver || Options.GlitchesRequired != "no_glitches"
            && (state.HasAny(player, Thing.TemperedSword, Thing.GoldenSword, Thing.Lamp) || CanExtendMagic(state, 12));
    }

    // where one waits: a dungeon, of the tower a floor
    private static readonly (string Dungeon, string Floor)[] s_places =
    [
        ("Ganons Tower", "top"), ("Tower of Hera", null), ("Skull Woods", null), ("Ganons Tower", "middle"), ("Eastern Palace", null), ("Desert Palace", null),
        ("Palace of Darkness", null), ("Swamp Palace", null), ("Thieves Town", null), ("Ice Palace", null), ("Misery Mire", null), ("Turtle Rock", null),
        ("Ganons Tower", "bottom"),
    ];

    private static bool CanBe(string boss, (string Dungeon, string Floor) at) => at switch
    {
        ("Ganons Tower", "top") or ("Tower of Hera", _) => boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Trinexx" or "Lanmolas"),
        ("Ganons Tower", "middle") => boss != "Blind",
        ("Skull Woods", _) => boss != "Trinexx",
        _ => true,
    };

    /// <summary>Who waits in each dungeon, then in Ganon's Tower from the bottom to the top.</summary>
    public IEnumerable<string> Everyone()
    {
        foreach (string dungeon in s_lairs)
            yield return world.Dungeons[dungeon].Boss.EnemizerName;
        var tower = world.Dungeons[Options.Mode == "inverted" ? "Inverted Ganons Tower" : "Ganons Tower"];
        foreach (string floor in (string[])["bottom", "middle", "top"])
            yield return tower.Bosses[floor].EnemizerName;
    }

    private static readonly string[] s_lairs =
        ["Eastern Palace", "Desert Palace", "Tower of Hera", "Palace of Darkness", "Swamp Palace", "Skull Woods", "Thieves Town", "Ice Palace", "Misery Mire", "Turtle Rock"];

    /// <summary>The places drawn in an order, those that take fewer bosses first.</summary>
    private static List<(string, string)> Drawn(PythonRandom random, List<(string, string)> places)
    {
        random.Shuffle(places);
        return places.OrderByDescending(p => All.All(b => CanBe(b, p)) ? 0 : 1).ToList();
    }

    private void Put(string boss, (string Dungeon, string Floor) at) => Put(Of(boss), at);

    /// <summary>Who waits in a dungeon, or on a floor of the tower.</summary>
    public void Put(Boss boss, (string Dungeon, string Floor) at)
    {
        var dungeon = world.Dungeons[at.Dungeon == "Ganons Tower" && Options.Mode == "inverted" ? "Inverted Ganons Tower" : at.Dungeon];
        if (at.Floor == null)
            dungeon.Boss = boss;
        else
            dungeon.Bosses[at.Floor] = boss;
    }

    private List<(string, string)> PutWherePossible(string boss, List<(string, string)> places, List<string> placed = null)
    {
        var left = new List<(string, string)>();
        foreach (var at in places)
            if (CanBe(boss, at))
            {
                Put(boss, at);
                placed?.Add(boss);
            }
            else
                left.Add(at);
        return left;
    }

    /// <summary>A name as the lists write it.</summary>
    private static string Title(string name) => string.Join(' ', name.Split(' ').Select(w => w.Length == 0 ? w : char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));

    /// <summary>Decides where each waits: those the player placed ("dungeon-boss;boss;basic"), then the others.</summary>
    public void Place()
    {
        var random = world.All.Random;
        var asked = Options.BossShuffle.Split(';');
        string shuffle = asked[^1];
        var placed = new List<string>();
        List<(string Dungeon, string Floor)> places = [];
        if (asked.Length > 1)
        {
            places = Drawn(random, [.. s_places]);
            foreach (string said in asked[..^1])
                if (said.Split('-') is [var where, var who])
                {
                    string floor = where.Split(' ')[^1] is "top" or "middle" or "bottom" ? where.Split(' ')[^1] : null;
                    var at = (Title(floor == null ? where : where[..^(floor.Length + 1)]).Replace("Of", "of"), floor);
                    Put(Title(who), at);
                    placed.Add(Title(who));
                    places.Remove(at);
                }
                else
                {
                    var those = new List<string>();
                    places = PutWherePossible(Title(said), places, those);
                    placed = those;
                }
        }
        if (shuffle == "none")
            return;
        if (places.Count == 0 && placed.Count == 0)
            places = [.. s_places];
        places = Drawn(random, places);
        switch (shuffle)
        {
            case "basic" or "full":
                List<string> bosses = [.. All, .. shuffle == "basic" ? ["Armos Knights", "Lanmolas", "Moldorm"] : random.Some(All, 3)];
                for (int i = placed.Count - 1; i >= 0; i--)
                    bosses.Remove(placed[i]);
                random.Shuffle(bosses);
                foreach (var at in places)
                {
                    int tries = bosses.Count;
                    string boss = null;
                    for (; tries > 0; tries--)
                    {
                        boss = bosses[^1];
                        bosses.RemoveAt(bosses.Count - 1);
                        if (CanBe(boss, at))
                            break;
                        bosses.Insert(0, boss);
                    }
                    if (tries == 0)
                        throw new Gen.FillException("no boss is left for " + at.Dungeon);
                    Put(boss, at);
                }
                break;
            case "chaos":
                foreach (var at in places)
                    Put(random.One(All.Where(b => CanBe(b, at)).ToList()), at);
                break;
            case "singularity":
                var left = PutWherePossible(random.One(All), places);
                if (left.Count > 0)
                    PutWherePossible(random.One(All.Where(b => left.TrueForAll(at => CanBe(b, at))).ToList()), left);
                break;
            default:
                throw new Gen.FillException("no way to shuffle the bosses is called " + shuffle);
        }
    }
}
