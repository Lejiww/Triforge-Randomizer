namespace Randomizer.Gen;

/// <summary>A boss and what defeats it (Archipelago's Bosses.py, MIT).</summary>
internal sealed class Boss
{
    public readonly string Name;
    public readonly Rule CanDefeat;

    private Boss(string name, Rule rule) { Name = name; CanDefeat = rule; }

    public static Boss Of(string name) => name switch
    {
        "Armos Knights" => new(name, s => s.HasMeleeWeapon || s.CanShootArrows()
            || (s.Has("Cane of Somaria") && s.CanExtendMagic(10)) || (s.Has("Cane of Byrna") && s.CanExtendMagic(16))
            || (s.Has("Ice Rod") && s.CanExtendMagic(32)) || (s.Has("Fire Rod") && s.CanExtendMagic(32))
            || s.Has("Blue Boomerang") || s.Has("Red Boomerang")),
        "Lanmolas" => new(name, s => s.HasMeleeWeapon || s.HasAny("Fire Rod", "Ice Rod", "Cane of Somaria", "Cane of Byrna")
            || s.CanShootArrows()),
        "Moldorm" => new(name, s => s.HasMeleeWeapon),
        "Helmasaur King" => new(name, s => (s.CanUseBombs(5) || s.Has("Hammer")) && (s.HasSword || s.CanShootArrows())),
        "Arrghus" => new(name, s => s.Has("Hookshot") && (s.HasMeleeWeapon
            || (s.Has("Fire Rod") && (s.CanShootArrows() || s.CanExtendMagic(12)))
            || (s.Has("Ice Rod") && (s.CanShootArrows() || s.CanExtendMagic(16))))),
        "Mothula" => new(name, s => s.HasMeleeWeapon || (s.Has("Fire Rod") && s.CanExtendMagic(10))
            || (s.Has("Cane of Somaria") && s.CanExtendMagic(16)) || (s.Has("Cane of Byrna") && s.CanExtendMagic(16))
            || s.CanGetGoodBee),
        "Blind" => new(name, s => s.HasMeleeWeapon || s.Has("Cane of Somaria") || s.Has("Cane of Byrna")),
        "Kholdstare" => new(name, s => (s.Has("Fire Rod") || (s.Has("Bombos") && (s.HasSword || s.World.Settings.Swordless)))
            && (s.HasMeleeWeapon || (s.Has("Fire Rod") && s.CanExtendMagic(20))
                || (s.Has("Fire Rod") && s.Has("Bombos") && s.World.Settings.Swordless && s.CanExtendMagic(16)))),
        "Vitreous" => new(name, s => (s.CanShootArrows() && s.CanUseBombs(10)) || s.CanShootArrows(35) || s.Has("Silver Bow")
            || s.HasMeleeWeapon),
        "Trinexx" => new(name, s => s.Has("Fire Rod") && s.Has("Ice Rod") && (s.Has("Hammer") || s.Has("Tempered Sword")
            || s.Has("Golden Sword") || (s.Has("Master Sword") && s.CanExtendMagic(16)) || (s.HasSword && s.CanExtendMagic(32)))),
        "Agahnim" or "Agahnim2" => new(name, s => s.HasSword || s.Has("Hammer") || s.Has("Bug Catching Net")),
        _ => throw new KeyException($"unknown boss '{name}'"),
    };

    /// <summary>Ganon (GanonDefeatRule, no glitches): a beam sword, a fire source for the torches, the silver arrows.</summary>
    public static bool CanDefeatGanon(State s)
    {
        if (s.World.Settings.Swordless)
            return s.Has("Hammer") && s.HasFireSource && s.Has("Silver Bow") && s.CanShootArrows();
        return s.HasBeamSword && s.HasFireSource && s.Has("Silver Bow") && s.CanShootArrows();
    }

    public override string ToString() => Name;
}

internal static class DungeonSetup
{
    // Dungeons.create_dungeons: name, boss, regions, big key, small keys, maps and compasses (those found in chests:
    // the keys the game drops itself, from enemies and pots, stay where they are, see WorldData.KeyDrops).
    private static readonly (string Name, string Boss, string[] Regions, bool BigKey, int Keys, bool MapCompass)[] kDungeons =
    {
        ("Hyrule Castle", null, new[] { "Hyrule Castle", "Sewers", "Sewer Drop", "Sewers (Dark)", "Sanctuary" }, true, 4, false),
        ("Eastern Palace", "Armos Knights", new[] { "Eastern Palace" }, true, 2, true),
        ("Desert Palace", "Lanmolas", new[] { "Desert Palace North", "Desert Palace Main (Inner)", "Desert Palace Main (Outer)",
                                              "Desert Palace East" }, true, 4, true),
        ("Tower of Hera", "Moldorm", new[] { "Tower of Hera (Bottom)", "Tower of Hera (Basement)", "Tower of Hera (Top)" }, true, 1, true),
        ("Palace of Darkness", "Helmasaur King", new[] { "Palace of Darkness (Entrance)", "Palace of Darkness (Center)",
            "Palace of Darkness (Big Key Chest)", "Palace of Darkness (Bonk Section)", "Palace of Darkness (North)",
            "Palace of Darkness (Maze)", "Palace of Darkness (Harmless Hellway)", "Palace of Darkness (Final Section)" }, true, 6, true),
        ("Thieves Town", "Blind", new[] { "Thieves Town (Entrance)", "Thieves Town (Deep)", "Blind Fight" }, true, 3, true),
        ("Skull Woods", "Mothula", new[] { "Skull Woods Final Section (Entrance)", "Skull Woods First Section",
            "Skull Woods Second Section", "Skull Woods Second Section (Drop)", "Skull Woods Final Section (Mothula)",
            "Skull Woods First Section (Right)", "Skull Woods First Section (Left)", "Skull Woods First Section (Top)" }, true, 5, true),
        ("Swamp Palace", "Arrghus", new[] { "Swamp Palace (Entrance)", "Swamp Palace (First Room)", "Swamp Palace (Starting Area)",
            "Swamp Palace (West)", "Swamp Palace (Center)", "Swamp Palace (North)" }, true, 6, true),
        ("Ice Palace", "Kholdstare", new[] { "Ice Palace (Entrance)", "Ice Palace (Second Section)", "Ice Palace (Main)",
            "Ice Palace (East)", "Ice Palace (East Top)", "Ice Palace (Kholdstare)" }, true, 6, true),
        ("Misery Mire", "Vitreous", new[] { "Misery Mire (Entrance)", "Misery Mire (Main)", "Misery Mire (West)",
            "Misery Mire (Final Area)", "Misery Mire (Vitreous)" }, true, 6, true),
        ("Turtle Rock", "Trinexx", new[] { "Turtle Rock (Entrance)", "Turtle Rock (First Section)", "Turtle Rock (Chain Chomp Room)",
            "Turtle Rock (Pokey Room)", "Turtle Rock (Second Section)", "Turtle Rock (Big Chest)", "Turtle Rock (Crystaroller Room)",
            "Turtle Rock (Dark Room)", "Turtle Rock (Eye Bridge)", "Turtle Rock (Trinexx)" }, true, 6, true),
        ("Agahnims Tower", "Agahnim", new[] { "Agahnims Tower", "Agahnim 1" }, false, 4, false),
        ("Ganons Tower", "Agahnim2", new[] { "Ganons Tower (Entrance)", "Ganons Tower (Tile Room)", "Ganons Tower (Compass Room)",
            "Ganons Tower (Hookshot Room)", "Ganons Tower (Map Room)", "Ganons Tower (Firesnake Room)", "Ganons Tower (Teleport Room)",
            "Ganons Tower (Bottom)", "Ganons Tower (Top)", "Ganons Tower (Before Moldorm)", "Ganons Tower (Moldorm)", "Agahnim 2" }, true, 8, true),
    };

    public static void Create(World world)
    {
        var drops = WorldData.KeyDrops.Select(d => d.Item).ToList();
        foreach (var (name, boss, regions, bigKey, keys, mapCompass) in kDungeons)
        {
            var d = new Dungeon(name) { Boss = boss != null ? Boss.Of(boss) : null };
            foreach (var r in regions)
            {
                // (the inverted world: Agahnim's Tower and Ganon's Tower swapped, their first regions renamed)
                var region = world.Region(world.Settings.Inverted && r is "Agahnims Tower" or "Ganons Tower (Entrance)" ? "Inverted " + r : r);
                region.Dungeon = d;
                d.Regions.Add(region);
            }
            // The keys the game drops itself are not the dungeon's to place.
            void AddUnlessDropped(string item)
            {
                if (!drops.Remove(item))
                    d.Items.Add(ItemInfo.Get(item));
            }
            if (bigKey)
                AddUnlessDropped($"Big Key ({name})");
            for (int k = 0; k < keys && !world.Settings.UniversalKeys; k++)   // universal keys: none of its own
                AddUnlessDropped($"Small Key ({name})");
            if (name == "Hyrule Castle")
                d.Items.Add(ItemInfo.Get("Map (Hyrule Castle)"));
            if (mapCompass)
            {
                d.Items.Add(ItemInfo.Get($"Map ({name})"));
                d.Items.Add(ItemInfo.Get($"Compass ({name})"));
            }
            world.Dungeons.Add(name, d);
        }
        var gt = world.Dungeons["Ganons Tower"];
        gt.Bottom = Boss.Of("Armos Knights");
        gt.Middle = Boss.Of("Lanmolas");
        gt.Top = Boss.Of("Moldorm");
    }
}
