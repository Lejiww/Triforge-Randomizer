namespace Randomizer.Gen;

/// <summary>
/// The access rules of the world, ported line for line from Archipelago's A Link to the Past world (worlds/alttp/
/// Rules.py, MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux) for every
/// setting this generator has (no glitches). Where this game differs from Archipelago's patched ROM the rule follows this game.
/// </summary>
internal sealed class Rules
{
    private readonly World W;
    private readonly Settings S;

    private Rules(World world) { W = world; S = world.Settings; }

    // ---- helpers (worlds.generic.Rules) ---------------------------------------------------------------------------
    private void SetL(string location, Rule rule) => W.Location(location).Rule = rule;
    private void AddL(string location, Rule rule)
    {
        var l = W.Location(location);
        var old = l.Rule;
        l.Rule = s => old(s) && rule(s);
    }
    private void SetE(string exit, Rule rule) => W.Exit(exit).Rule = rule;
    private void AddE(string exit, Rule rule)
    {
        var e = W.Exit(exit);
        var old = e.Rule;
        e.Rule = s => old(s) && rule(s);
    }
    private void AddRule(Location l, Rule rule)
    {
        var old = l.Rule;
        l.Rule = s => old(s) && rule(s);
    }
    private void AddRule(Exit e, Rule rule)
    {
        var old = e.Rule;
        e.Rule = s => old(s) && rule(s);
    }
    private void Forbid(string location, string item)
    {
        var l = W.Location(location);
        var old = l.ItemRule;
        l.ItemRule = i => old(i) && i.Name != item;
    }
    private void AlwaysAllow(string location, Func<State, ItemInfo, bool> rule) => W.Location(location).AlwaysAllow = rule;
    private void AllowSelfLocking(string location, string item) => W.Location(location).AlwaysAllow = (_, i) => i.Name == item;

    // (universal keys: any door, as long as a shop Link can reach sells them; _lttp_has_key)
    private static bool Key(State s, string dungeon, int count = 1) =>
        s.World.Settings.UniversalKeys ? s.CanBuyUnlimited("Small Key (Universal)") : s.Has($"Small Key ({dungeon})", count);
    private string ItemAt(string location) => W.ItemAt(location);
    private bool ItemIn(string item, IEnumerable<string> locations) => locations.Any(l => W.ItemAt(l) == item);

    /// <summary>Accessibility "100% Locations" is Archipelago's "full".</summary>
    private bool Full => S["access"] == 1;
    private bool Beatable => S["access"] == 2;

    private void LampRequirement(Location l, bool accessibleTorch) =>
        AddRule(l, accessibleTorch && S.TorchLogic ? s => s.Has("Lamp") || s.Has("Fire Rod") : s => s.Has("Lamp"));
    private void LampRequirement(Exit e, bool accessibleTorch) =>
        AddRule(e, accessibleTorch && S.TorchLogic ? s => s.Has("Lamp") || s.Has("Fire Rod") : s => s.Has("Lamp"));

    /// <summary>
    /// The rule of Zora's ledge, which the inverted world's rules below lack: one swims there, and not as a bunny. A seed is only
    /// checked against it once it is made: every code keeps its seed, but for those that could not be finished.
    /// </summary>
    public static void AddForgotten(World world)
    {
        if (world.Settings.Inverted)
            world.Location("Zora's Ledge").Rule = s => s.Has("Flippers") && s.Has("Moon Pearl");
    }

    private Boss BossOf(string location) => W.Location(location).Region.Dungeon.Boss;

    // ---- set_rules --------------------------------------------------------------------------------------------------
    public static void Apply(World world)
    {
        var r = new Rules(world);
        bool inverted = world.Settings.Inverted;
        r.DungeonBossRules();
        r.GlobalRules();
        if (!inverted)
            r.DefaultRules();
        if (world.Settings.Standard)
            r.StandardRules();
        else
            r.OpenRules();
        if (inverted)
            r.InvertedRules();
        r.NoGlitchesRules();
        r.ForbidBombJumpRequirements();
        if (world.Settings.Swordless)
            r.SwordlessRules();
        // the goals: "ganon", Agahnim 2 first; "dungeons" (Archipelago's "bosses"), the pendants (the pedestal reached),
        // both Agahnims and the seven crystals; fast Ganon, the pyramid's hole open from the start
        int goal = world.Settings["goal"];
        if (goal == 0)
            r.AddL("Ganon", s => s.Has("Beat Agahnim 2"));
        else if (goal == 2)
            r.AddL("Ganon", s => s.CanReachLocation("Master Sword Pedestal") && s.Has("Beat Agahnim 1") && s.Has("Beat Agahnim 2")
                                 && s.HasCrystals(7));
        if (goal == 1 && !inverted)
            r.SetE("Pyramid Hole", _ => true);
        if (inverted)
            r.SetInvertedBigBombRules();
        else
            r.SetBigBombRules();
        // if swamp and dam have not been moved we require mirror for swamp palace
        if (!world.SwampPatchRequired)
            r.AddE("Swamp Palace Moat", s => s.Has("Magic Mirror"));
        int gt = world.TowerCrystals;
        r.SetE(inverted ? "Inverted Ganons Tower" : "Ganons Tower", s => s.HasCrystals(gt));
        r.SetTrockKeyRules();
        r.SetBunnyRules();
    }

    private void DungeonBossRules()
    {
        foreach (var name in new[] { "Agahnim 1", "Tower of Hera - Boss", "Tower of Hera - Prize", "Swamp Palace - Boss",
                     "Swamp Palace - Prize", "Thieves' Town - Boss", "Thieves' Town - Prize", "Skull Woods - Boss", "Skull Woods - Prize",
                     "Ice Palace - Boss", "Ice Palace - Prize", "Misery Mire - Boss", "Misery Mire - Prize", "Turtle Rock - Boss",
                     "Turtle Rock - Prize", "Palace of Darkness - Boss", "Palace of Darkness - Prize" })
        {
            var boss = BossOf(name);
            AddL(name, s => boss.CanDefeat(s));
        }
    }

    private void GlobalRules()
    {
        // Ganon only carries the Triforce, the prizes only crystals and pendants
        W.Location("Ganon").ItemRule = i => i.Name is "Triforce" or "Nothing";
        foreach (var p in WorldData.Prizes)
            W.Location(p).ItemRule = i => i.Kind == ItemKind.Prize;
        var oldMan = W.Location("Old Man");
        SetE("Old Man S&Q", s => oldMan.CanReach(s));

        SetL("Sunken Treasure", s => s.Has("Open Floodgate"));
        SetL("Dark Blacksmith Ruins", s => s.Has("Return Smith"));
        SetL("Purple Chest", s => s.Has("Pick Up Purple Chest"));
        SetL("Ether Tablet", s => s.CanRetrieveTablet);
        SetL("Master Sword Pedestal", s => s.Has("Red Pendant") && s.Has("Blue Pendant") && s.Has("Green Pendant"));
        SetL("Missing Smith", s => s.Has("Get Frog") && s.CanReach("Blacksmiths Hut"));
        SetL("Blacksmith", s => s.Has("Return Smith"));
        SetL("Magic Bat", s => s.Has("Magic Powder"));
        SetL("Sick Kid", s => s.Bottles > 0);
        SetL("Library", s => s.Has("Pegasus Boots"));
        SetL("Mimic Cave", s => s.Has("Hammer") && (s.CanUseBombs(4) || s.CanShootArrows() || s.Has("Cane of Somaria") || s.HasBeamSword));
        SetL("Sahasrahla", s => s.Has("Green Pendant"));

        foreach (var l in new[] { "Aginah's Cave", "Blind's Hideout - Top", "Chicken House", "Kakariko Well - Top", "Graveyard Cave",
                                  "Paradox Cave Upper - Left", "Paradox Cave Upper - Right", "Hype Cave - Bottom", "Hype Cave - Middle Left",
                                  "Hype Cave - Middle Right", "Hype Cave - Top" })
            SetL(l, s => s.CanUseBombs());
        foreach (var l in new[] { "Sahasrahla's Hut - Left", "Sahasrahla's Hut - Middle", "Sahasrahla's Hut - Right" })
            SetL(l, s => s.CanBombOrBonk);
        foreach (var l in new[] { "Left", "Right", "Far Right", "Middle", "Far Left" })
            SetL("Paradox Cave Lower - " + l, s => s.CanUseBombs() || s.HasBeamSword || s.CanShootArrows() || s.HasAny("Fire Rod", "Cane of Somaria"));
        foreach (var l in new[] { "Far Left", "Left", "Far Right", "Right", "Generous Guy" })
            SetL("Mini Moldorm Cave - " + l, s => s.CanKillMostThings(4));
        SetE("Light World Death Mountain Shop", s => s.CanUseBombs());
        SetE("Two Brothers House Exit (West)", s => s.CanBombOrBonk);
        SetE("Two Brothers House Exit (East)", s => s.CanBombOrBonk);

        SetL("Spike Cave", s => s.Has("Hammer") && s.CanLiftRocks
            && ((s.Has("Cape") && s.CanExtendMagic(16, true))
                || (s.Has("Cane of Byrna") && (s.CanExtendMagic(12, true) || s.Has("Pegasus Boots") || s.HasHearts(4)))));

        SetE("Hookshot Cave Bomb Wall (North)", s => s.CanUseBombs());
        SetE("Hookshot Cave Bomb Wall (South)", s => s.CanUseBombs());
        SetL("Hookshot Cave - Top Right", s => s.Has("Hookshot"));
        SetL("Hookshot Cave - Top Left", s => s.Has("Hookshot"));
        SetL("Hookshot Cave - Bottom Right", s => s.Has("Hookshot") || s.Has("Pegasus Boots"));
        SetL("Hookshot Cave - Bottom Left", s => s.Has("Hookshot"));

        SetL("Hyrule Castle - Map Guard Key Drop", s => s.CanKillMostThings(1));
        // (standard and universal keys: no shop before the escape)
        SetE("Sewers Door", s => Key(s, "Hyrule Castle", 4) || (S.UniversalKeys && S.Standard));
        SetE("Sewers Back Door", s => Key(s, "Hyrule Castle", 4));
        SetE("Sewers Secret Room", s => s.CanBombOrBonk);

        SetE("Agahnim 1", s => s.HasSword && Key(s, "Agahnims Tower", 4));
        SetL("Castle Tower - Room 03", s => s.CanKillMostThings(4));
        SetL("Castle Tower - Dark Maze", s => s.CanKillMostThings(4) && Key(s, "Agahnims Tower"));
        SetL("Castle Tower - Dark Archer Key Drop", s => s.CanKillMostThings(4) && Key(s, "Agahnims Tower", 2));
        SetL("Castle Tower - Circle of Pots Key Drop", s => s.CanKillMostThings(4) && Key(s, "Agahnims Tower", 3));

        AlwaysAllow("Eastern Palace - Big Key Chest", (_, i) => i.Name == "Big Key (Eastern Palace)");
        SetL("Eastern Palace - Big Key Chest", s => s.CanKillMostThings(5) && (Key(s, "Eastern Palace", 2)
            || (ItemAt("Eastern Palace - Big Key Chest") == "Big Key (Eastern Palace)" && Key(s, "Eastern Palace"))));
        SetL("Eastern Palace - Dark Eyegore Key Drop", s => s.Has("Big Key (Eastern Palace)") && s.CanKillMostThings(1));
        SetL("Eastern Palace - Big Chest", s => s.Has("Big Key (Eastern Palace)"));
        var ep = W.Dungeons["Eastern Palace"].Boss;
        foreach (var l in new[] { "Eastern Palace - Boss", "Eastern Palace - Prize" })
        {
            AddL(l, s => s.Has("Big Key (Eastern Palace)") && Key(s, "Eastern Palace", 2) && ep.CanDefeat(s));
            AddL(l, s => s.CanShootArrows());
        }

        SetL("Desert Palace - Big Chest", s => s.Has("Big Key (Desert Palace)"));
        SetL("Desert Palace - Torch", s => s.Has("Pegasus Boots"));
        SetE("Desert Palace East Wing", s => Key(s, "Desert Palace", 4));
        SetL("Desert Palace - Big Key Chest", s => s.CanKillMostThings(3));
        SetL("Desert Palace - Beamos Hall Pot Key", s => Key(s, "Desert Palace", 2) && s.CanKillMostThings(4));
        SetL("Desert Palace - Desert Tiles 2 Pot Key", s => Key(s, "Desert Palace", 3) && s.CanKillMostThings(4));
        var dp = W.Dungeons["Desert Palace"].Boss;
        foreach (var l in new[] { "Desert Palace - Prize", "Desert Palace - Boss" })
            AddL(l, s => Key(s, "Desert Palace", 4) && s.Has("Big Key (Desert Palace)") && s.HasFireSource && dp.CanDefeat(s));
        // logic patch: no crystal in Desert that is needed to reach its keys (unless both kinds of keys leave it)
        if (S["ditems"] < 3)
            AddL("Desert Palace - Prize", s => s.CanReach("Desert Palace Main (Outer)"));

        SetL("Tower of Hera - Basement Cage", s => s.CanActivateCrystalSwitch);
        SetL("Tower of Hera - Map Chest", s => s.CanActivateCrystalSwitch);
        SetE("Tower of Hera Small Key Door", s => s.CanActivateCrystalSwitch
            && (Key(s, "Tower of Hera") || ItemAt("Tower of Hera - Big Key Chest") == "Small Key (Tower of Hera)"));
        SetE("Tower of Hera Big Key Door", s => s.CanActivateCrystalSwitch && s.Has("Big Key (Tower of Hera)"));
        AddE("Tower of Hera Big Key Door", s => s.HasMeleeWeapon || (s.Has("Silver Bow") && s.CanShootArrows())
            || s.Has("Cane of Byrna") || s.Has("Cane of Somaria"));
        SetL("Tower of Hera - Big Chest", s => s.Has("Big Key (Tower of Hera)"));
        SetL("Tower of Hera - Big Key Chest", s => s.HasFireSource);
        if (!Full)
            AlwaysAllow("Tower of Hera - Big Key Chest", (_, i) => i.Name == "Small Key (Tower of Hera)");

        SetE("Swamp Palace Moat", s => s.Has("Flippers") && s.Has("Open Floodgate"));
        SetE("Swamp Palace Small Key Door", s => Key(s, "Swamp Palace"));
        SetL("Swamp Palace - Map Chest", s => s.CanUseBombs());
        SetL("Swamp Palace - Trench 1 Pot Key", s => Key(s, "Swamp Palace", 2));
        SetE("Swamp Palace (Center)", s => s.Has("Hammer") && Key(s, "Swamp Palace", 3));
        SetL("Swamp Palace - Hookshot Pot Key", s => s.Has("Hookshot"));
        SetE("Swamp Palace (West)", s => Key(s, "Swamp Palace", 6));
        SetL("Swamp Palace - Big Chest", s => s.Has("Big Key (Swamp Palace)"));
        if (Beatable)   // a big key locked in its own chest is lost: 100% Inventory never allows it
            AllowSelfLocking("Swamp Palace - Big Chest", "Big Key (Swamp Palace)");
        SetE("Swamp Palace (North)", s => s.Has("Hookshot") && Key(s, "Swamp Palace", 5));
        if (S["ditems"] < 2)   // small keys in their dungeon only
            Forbid("Swamp Palace - Entrance", "Big Key (Swamp Palace)");
        AddL("Swamp Palace - Prize", s => Key(s, "Swamp Palace", 6));
        AddL("Swamp Palace - Boss", s => Key(s, "Swamp Palace", 6));

        SetE("Thieves Town Big Key Door", s => s.Has("Big Key (Thieves Town)"));
        SetE("Blind Fight", s => Key(s, "Thieves Town", 3) && s.CanUseBombs());
        SetL("Thieves' Town - Big Chest", s => (Key(s, "Thieves Town", 3)
            || (ItemAt("Thieves' Town - Big Chest") == "Small Key (Thieves Town)" && Key(s, "Thieves Town", 2))) && s.Has("Hammer"));
        SetL("Thieves' Town - Blind's Cell", s => Key(s, "Thieves Town"));
        if (!Full)
            AlwaysAllow("Thieves' Town - Big Chest", (_, i) => i.Name == "Small Key (Thieves Town)");
        SetL("Thieves' Town - Attic", s => Key(s, "Thieves Town", 3));
        SetL("Thieves' Town - Spike Switch Pot Key", s => Key(s, "Thieves Town"));

        foreach (var e in new[] { "Skull Woods First Section South Door", "Skull Woods First Section (Right) North Door",
                                  "Skull Woods First Section West Door", "Skull Woods First Section (Left) Door to Exit" })
            SetE(e, s => Key(s, "Skull Woods", 5));
        SetL("Skull Woods - Big Chest", s => s.Has("Big Key (Skull Woods)") && s.CanUseBombs());
        if (Beatable)   // a big key locked in its own chest is lost: 100% Inventory never allows it
            AllowSelfLocking("Skull Woods - Big Chest", "Big Key (Skull Woods)");
        SetE("Skull Woods Torch Room", s => Key(s, "Skull Woods", 4) && s.Has("Fire Rod") && s.HasSword);   // sword for the curtain
        AddL("Skull Woods - Prize", s => Key(s, "Skull Woods", 5));
        AddL("Skull Woods - Boss", s => Key(s, "Skull Woods", 5));

        SetL("Ice Palace - Jelly Key Drop", s => s.CanMeltThings);
        SetL("Ice Palace - Compass Chest", s => s.CanMeltThings && Key(s, "Ice Palace"));
        SetE("Ice Palace (Second Section)", s => s.CanMeltThings && Key(s, "Ice Palace") && s.CanUseBombs());
        SetE("Ice Palace (Main)", s => Key(s, "Ice Palace", 2));
        SetL("Ice Palace - Big Chest", s => s.Has("Big Key (Ice Palace)"));
        SetE("Ice Palace (Kholdstare)", s => s.CanLiftRocks && s.Has("Hammer") && s.Has("Big Key (Ice Palace)")
            && (Key(s, "Ice Palace", 6) || (s.Has("Cane of Somaria") && Key(s, "Ice Palace", 5))));
        string[] ipBigKey = { "Ice Palace - Spike Room", "Ice Palace - Hammer Block Key Drop", "Ice Palace - Big Key Chest", "Ice Palace - Map Chest" };
        SetE("Ice Palace (East)", s => (s.Has("Hookshot")
            || (ItemIn("Big Key (Ice Palace)", ipBigKey) ? Key(s, "Ice Palace", 4) : Key(s, "Ice Palace", 6))));
        SetE("Ice Palace (East Top)", s => s.CanLiftRocks && s.Has("Hammer"));

        SetE("Misery Mire Entrance Gap", s => (s.Has("Pegasus Boots") || s.Has("Hookshot")) && (s.HasSword || s.Has("Fire Rod")
            || s.Has("Ice Rod") || s.Has("Hammer") || s.Has("Cane of Somaria") || s.CanShootArrows()));
        SetL("Misery Mire - Fishbone Pot Key", s => s.Has("Big Key (Misery Mire)") || Key(s, "Misery Mire", 4));
        SetL("Misery Mire - Big Chest", s => s.Has("Big Key (Misery Mire)"));
        SetL("Misery Mire - Spike Chest", s => s.HasHearts(4) || s.Has("Cane of Byrna") || s.Has("Cape"));
        SetE("Misery Mire Big Key Door", s => s.Has("Big Key (Misery Mire)"));
        SetL("Misery Mire - Map Chest", s => (Key(s, "Misery Mire", 2) && s.CanActivateCrystalSwitch) || Key(s, "Misery Mire", 4));
        SetL("Misery Mire - Main Lobby", s => (Key(s, "Misery Mire", 3) && s.CanActivateCrystalSwitch) || Key(s, "Misery Mire", 5));
        SetL("Misery Mire - Conveyor Crystal Key Drop", s =>
            ItemAt("Misery Mire - Compass Chest") == "Big Key (Misery Mire)" || ItemAt("Misery Mire - Big Key Chest") == "Big Key (Misery Mire)"
            || ItemAt("Misery Mire - Conveyor Crystal Key Drop") == "Big Key (Misery Mire)"
                ? Key(s, "Misery Mire", 4) : Key(s, "Misery Mire", 5));
        SetE("Misery Mire (West)", s =>
            ItemAt("Misery Mire - Compass Chest") == "Big Key (Misery Mire)" || ItemAt("Misery Mire - Big Key Chest") == "Big Key (Misery Mire)"
                ? Key(s, "Misery Mire", 5) : Key(s, "Misery Mire", 6));
        SetL("Misery Mire - Compass Chest", s => s.HasFireSource);
        SetL("Misery Mire - Big Key Chest", s => s.HasFireSource);
        SetE("Misery Mire (Vitreous)", s => s.Has("Cane of Somaria") && s.CanUseBombs());

        SetE("Turtle Rock Entrance Gap", s => s.Has("Cane of Somaria"));
        SetE("Turtle Rock Entrance Gap Reverse", s => s.Has("Cane of Somaria"));
        SetL("Turtle Rock - Pokey 1 Key Drop", s => s.CanKillMostThings(5));
        SetL("Turtle Rock - Pokey 2 Key Drop", s => s.CanKillMostThings(5));
        SetL("Turtle Rock - Compass Chest", s => s.Has("Cane of Somaria"));
        SetL("Turtle Rock - Roller Room - Left", s => s.Has("Cane of Somaria") && s.Has("Fire Rod"));
        SetL("Turtle Rock - Roller Room - Right", s => s.Has("Cane of Somaria") && s.Has("Fire Rod"));
        SetL("Turtle Rock - Big Chest", s => s.Has("Big Key (Turtle Rock)") && (s.Has("Cane of Somaria") || s.Has("Hookshot")));
        SetE("Turtle Rock (Big Chest) (North)", s => s.Has("Cane of Somaria") || s.Has("Hookshot"));
        SetE("Turtle Rock Big Key Door", s => s.Has("Big Key (Turtle Rock)") && s.CanKillMostThings(10) && s.CanBombOrBonk);
        SetL("Turtle Rock - Chain Chomps", s => s.CanUseBombs() || s.CanShootArrows() || s.HasBeamSword
            || s.HasAny("Blue Boomerang", "Red Boomerang", "Hookshot", "Cane of Somaria", "Fire Rod", "Ice Rod"));
        SetE("Turtle Rock (Dark Room) (North)", s => s.Has("Cane of Somaria"));
        SetE("Turtle Rock (Dark Room) (South)", s => s.Has("Cane of Somaria"));
        foreach (var l in new[] { "Bottom Left", "Bottom Right", "Top Left", "Top Right" })
            SetL("Turtle Rock - Eye Bridge - " + l, s => s.Has("Cane of Byrna") || s.Has("Cape") || s.Has("Mirror Shield"));
        SetE("Turtle Rock (Trinexx)", s => Key(s, "Turtle Rock", 6) && s.Has("Big Key (Turtle Rock)") && s.Has("Cane of Somaria"));
        SetE("Turtle Rock Second Section Bomb Wall", s => s.CanKillMostThings(10));
        // bombs are always asked for Turtle Rock's bomb walls, though mixed doors open them beforehand (Entrances): a seed asks
        // more than it needs, never less
        AddE("Turtle Rock Second Section Bomb Wall", s => s.CanUseBombs());
        SetE("Turtle Rock Second Section from Bomb Wall", s => s.CanUseBombs());
        SetE("Turtle Rock Eye Bridge from Bomb Wall", s => s.CanUseBombs());
        SetE("Turtle Rock Eye Bridge Bomb Wall", s => s.CanUseBombs());

        SetE("Palace of Darkness Bonk Wall", s => s.CanBombOrBonk && s.CanShootArrows());
        SetE("Palace of Darkness Hammer Peg Drop", s => s.Has("Hammer"));
        SetE("Palace of Darkness Bridge Room", s => Key(s, "Palace of Darkness", 1));
        SetE("Palace of Darkness Big Key Door", s => Key(s, "Palace of Darkness", 6) && s.Has("Big Key (Palace of Darkness)")
            && s.CanShootArrows() && s.Has("Hammer"));
        SetE("Palace of Darkness (North)", s => Key(s, "Palace of Darkness", 4));
        SetL("Palace of Darkness - Big Chest", s => s.CanUseBombs() && s.Has("Big Key (Palace of Darkness)"));
        SetL("Palace of Darkness - The Arena - Ledge", s => s.CanUseBombs());
        SetE("Palace of Darkness Big Key Chest Staircase", s => s.CanUseBombs() && (Key(s, "Palace of Darkness", 6)
            || (ItemAt("Palace of Darkness - Big Key Chest") == "Small Key (Palace of Darkness)" && Key(s, "Palace of Darkness", 3))));
        if (!Full)
            AlwaysAllow("Palace of Darkness - Big Key Chest", (s, i) => i.Name == "Small Key (Palace of Darkness)" && Key(s, "Palace of Darkness", 5));
        SetE("Palace of Darkness Spike Statue Room Door", s => Key(s, "Palace of Darkness", 6)
            || (ItemAt("Palace of Darkness - Harmless Hellway") == "Small Key (Palace of Darkness)" && Key(s, "Palace of Darkness", 4)));
        if (!Full)
            AlwaysAllow("Palace of Darkness - Harmless Hellway", (s, i) => i.Name == "Small Key (Palace of Darkness)" && Key(s, "Palace of Darkness", 5));
        SetE("Palace of Darkness Maze Door", s => Key(s, "Palace of Darkness", 6));

        // Ganon's Tower: these key rules are conservative
        string[] randomizerRoom = { "Ganons Tower - Randomizer Room - Top Left", "Ganons Tower - Randomizer Room - Top Right",
                                    "Ganons Tower - Randomizer Room - Bottom Left", "Ganons Tower - Randomizer Room - Bottom Right" };
        string[] compassRoom = { "Ganons Tower - Compass Room - Top Left", "Ganons Tower - Compass Room - Top Right",
                                 "Ganons Tower - Compass Room - Bottom Left", "Ganons Tower - Compass Room - Bottom Right",
                                 "Ganons Tower - Conveyor Star Pits Pot Key" };
        string[] back = { "Ganons Tower - Bob's Chest", "Ganons Tower - Big Chest", "Ganons Tower - Big Key Room - Left",
                          "Ganons Tower - Big Key Room - Right", "Ganons Tower - Big Key Chest" };
        const string gtk = "Ganons Tower", gtbk = "Big Key (Ganons Tower)";
        SetL("Ganons Tower - Bob's Torch", s => s.Has("Pegasus Boots"));
        SetE("Ganons Tower (Tile Room)", s => s.Has("Cane of Somaria"));
        SetE("Ganons Tower (Hookshot Room)", s => s.Has("Hammer") && (s.Has("Hookshot") || s.Has("Pegasus Boots")));
        SetL("Ganons Tower - Double Switch Pot Key", s => s.Has("Cane of Somaria") || s.CanUseBombs());
        SetE("Ganons Tower (Map Room)", s => Key(s, gtk, 8) || (ItemAt("Ganons Tower - Map Chest") == gtbk && Key(s, gtk, 6)));
        SetE("Ganons Tower (Double Switch Room)", s => Key(s, gtk, 6));
        SetE("Ganons Tower (Firesnake Room)", s => Key(s, gtk, 7) || (ItemIn(gtbk, randomizerRoom.Concat(back)) && Key(s, gtk, 5)));
        SetL("Ganons Tower - Firesnake Room", s => Key(s, gtk, 7)
            || ((ItemIn(gtbk, randomizerRoom) || ItemAt("Ganons Tower - Firesnake Room") == "Small Key (Ganons Tower)") && Key(s, gtk, 5)));
        foreach (var l in randomizerRoom)
            SetL(l, s => s.CanUseBombs() && (Key(s, gtk, 8) || (ItemIn(gtbk, randomizerRoom) && Key(s, gtk, 6))));
        SetE("Ganons Tower (Tile Room) Key Door", s => s.Has("Fire Rod") && (Key(s, gtk, 7) || (ItemIn(gtbk, compassRoom) && Key(s, gtk, 5))));
        SetE("Ganons Tower (Bottom) (East)", s => Key(s, gtk, 7) || (ItemIn(gtbk, back) && Key(s, gtk, 5)));
        foreach (var l in compassRoom)
            SetL(l, s => (s.CanUseBombs() || s.Has("Cane of Somaria")) && s.Has("Fire Rod")
                         && (Key(s, gtk, 7) || (ItemIn(gtbk, compassRoom) && Key(s, gtk, 5))));
        SetL("Ganons Tower - Big Chest", s => s.Has(gtbk));
        var gt = W.Dungeons["Ganons Tower"];
        foreach (var l in new[] { "Ganons Tower - Big Key Room - Left", "Ganons Tower - Big Key Chest", "Ganons Tower - Big Key Room - Right" })
            SetL(l, s => s.CanUseBombs() && gt.Bottom.CanDefeat(s));
        SetE("Ganons Tower Big Key Door", s => s.Has(gtbk) && s.CanShootArrows());
        SetE("Ganons Tower Torch Rooms", s => s.CanKillMostThings(8) && s.HasFireSource && gt.Middle.CanDefeat(s));
        SetL("Ganons Tower - Mini Helmasaur Key Drop", s => s.CanKillMostThings(1));
        SetL("Ganons Tower - Pre-Moldorm Chest", s => Key(s, gtk, 7) && s.CanUseBombs());
        SetE("Ganons Tower Moldorm Door", s => Key(s, gtk, 8) && s.CanUseBombs());
        SetE("Ganons Tower Moldorm Gap", s => s.Has("Hookshot") && gt.Top.CanDefeat(s));
        var aga2 = gt.Boss;
        AddL("Agahnim 2", s => aga2.CanDefeat(s));
        int ganonCrystals = W.GanonCrystals;
        SetL("Ganon", s => Boss.CanDefeatGanon(s));
        AddL("Ganon", s => s.HasCrystals(ganonCrystals));
        SetE("Ganon Drop", s => s.HasBeamSword);   // Ganon must be hurt for the floor to fall
        SetL("Flute Activation Spot", s => s.Has("Flute"));
    }

    // default_rules: the world when it is not inverted.
    private void DefaultRules()
    {
        SetE("Light World Bomb Hut", s => s.CanUseBombs());
        SetE("Light Hype Fairy", s => s.CanUseBombs());
        SetE("Mini Moldorm Cave", s => s.CanUseBombs());
        SetE("Ice Rod Cave", s => s.CanUseBombs());

        SetE("Kings Grave", s => s.Has("Pegasus Boots"));
        SetE("Kings Grave Outer Rocks", s => s.CanLiftHeavyRocks);
        SetE("Kings Grave Inner Rocks", s => s.CanLiftHeavyRocks);
        SetE("Kings Grave Mirror Spot", s => s.Has("Moon Pearl") && s.Has("Magic Mirror"));
        SetE("Bonk Fairy (Light)", s => s.Has("Pegasus Boots"));
        SetE("Lumberjack Tree Tree", s => s.Has("Pegasus Boots") && s.Has("Beat Agahnim 1"));
        SetE("Bonk Rock Cave", s => s.Has("Pegasus Boots"));
        SetE("Desert Palace Stairs", s => s.Has("Book of Mudora"));
        SetE("Sanctuary Grave", s => s.CanLiftRocks);
        SetE("20 Rupee Cave", s => s.CanLiftRocks);
        SetE("50 Rupee Cave", s => s.CanLiftRocks);
        SetE("Death Mountain Entrance Rock", s => s.CanLiftRocks);
        SetE("Bumper Cave Entrance Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Flute Spot 1", s => s.Has("Activated Flute"));
        SetE("Lake Hylia Central Island Teleporter", s => s.CanLiftHeavyRocks);
        SetE("Dark Desert Teleporter", s => s.Has("Activated Flute") && s.CanLiftHeavyRocks);
        SetE("East Hyrule Teleporter", s => s.Has("Hammer") && s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("South Hyrule Teleporter", s => s.Has("Hammer") && s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Kakariko Teleporter", s => ((s.Has("Hammer") && s.CanLiftRocks) || s.CanLiftHeavyRocks) && s.Has("Moon Pearl"));
        SetL("Flute Spot", s => s.Has("Shovel"));
        SetE("Bat Cave Drop Ledge", s => s.Has("Hammer"));

        SetL("Zora's Ledge", s => s.Has("Flippers"));
        SetE("Waterfall of Wishing", s => s.Has("Flippers"));
        SetL("Frog", s => s.CanLiftHeavyRocks);
        SetL("Potion Shop", s => s.Has("Mushroom"));
        SetE("Desert Palace Entrance (North) Rocks", s => s.CanLiftRocks);
        SetE("Desert Ledge Return Rocks", s => s.CanLiftRocks);
        SetE("Checkerboard Cave", s => s.CanLiftRocks);
        SetE("Agahnims Tower", s => s.Has("Cape") || s.HasBeamSword || s.Has("Beat Agahnim 1"));
        SetE("Top of Pyramid", s => s.Has("Beat Agahnim 1"));
        SetE("Old Man Cave Exit (West)", _ => false);   // the drop cannot be climbed up
        SetE("Broken Bridge (West)", s => s.Has("Hookshot"));
        SetE("Broken Bridge (East)", s => s.Has("Hookshot"));
        SetE("East Death Mountain Teleporter", s => s.CanLiftHeavyRocks);
        SetE("Fairy Ascension Rocks", s => s.CanLiftHeavyRocks);
        SetE("Paradox Cave Push Block Reverse", _ => false);   // Archipelago asks for "Mirror", an item that does not exist
        SetE("Death Mountain (Top)", s => s.Has("Hammer"));
        SetE("Turtle Rock Teleporter", s => s.CanLiftHeavyRocks && s.Has("Hammer"));
        SetE("East Death Mountain (Top)", s => s.Has("Hammer"));

        SetE("Catfish Exit Rock", s => s.CanLiftRocks);
        SetE("Catfish Entrance Rock", s => s.CanLiftRocks);
        SetE("Northeast Dark World Broken Bridge Pass", s => s.Has("Moon Pearl") && (s.CanLiftRocks || s.Has("Hammer") || s.Has("Flippers")));
        SetE("East Dark World Broken Bridge Pass", s => s.Has("Moon Pearl") && (s.CanLiftRocks || s.Has("Hammer")));
        SetE("South Dark World Bridge", s => s.Has("Hammer") && s.Has("Moon Pearl"));
        SetE("Bonk Fairy (Dark)", s => s.Has("Moon Pearl") && s.Has("Pegasus Boots"));
        SetE("West Dark World Gap", s => s.Has("Moon Pearl") && s.Has("Hookshot"));
        SetE("Palace of Darkness", s => s.Has("Moon Pearl"));   // Kiki needs the pearl
        SetE("Hyrule Castle Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Hyrule Castle Main Gate", s => s.Has("Magic Mirror"));
        SetE("Dark Lake Hylia Drop (East)", s => (s.Has("Moon Pearl") && s.Has("Flippers")) || s.Has("Magic Mirror"));
        SetL("Bombos Tablet", s => s.CanRetrieveTablet);
        SetE("Dark Lake Hylia Drop (South)", s => s.Has("Moon Pearl") && s.Has("Flippers"));
        SetE("Dark Lake Hylia Ledge Fairy", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Dark Lake Hylia Ledge Spike Cave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Dark Lake Hylia Teleporter", s => s.Has("Moon Pearl"));
        SetE("Village of Outcasts Heavy Rock", s => s.Has("Moon Pearl") && s.CanLiftHeavyRocks);
        SetE("Hype Cave", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Brewery", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Thieves Town", s => s.Has("Moon Pearl"));
        SetE("Skull Woods First Section Hole (North)", s => s.Has("Moon Pearl"));
        SetE("Skull Woods Second Section Hole", s => s.Has("Moon Pearl"));
        SetE("Maze Race Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Cave 45 Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Bombos Tablet Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("East Dark World Bridge", s => s.Has("Moon Pearl") && s.Has("Hammer"));
        SetE("Lake Hylia Island Mirror Spot", s => s.Has("Moon Pearl") && s.Has("Magic Mirror") && s.Has("Flippers"));
        SetE("Lake Hylia Central Island Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("East Dark World River Pier", s => s.Has("Moon Pearl") && s.Has("Flippers"));
        SetE("Graveyard Ledge Mirror Spot", s => s.Has("Moon Pearl") && s.Has("Magic Mirror"));
        SetE("Bumper Cave Entrance Rock", s => s.Has("Moon Pearl") && s.CanLiftRocks);
        SetE("Bumper Cave Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Bat Cave Drop Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Dark World Hammer Peg Cave", s => s.Has("Moon Pearl") && s.Has("Hammer"));
        SetE("Village of Outcasts Eastern Rocks", s => s.Has("Moon Pearl") && s.CanLiftHeavyRocks);
        SetE("Peg Area Rocks", s => s.Has("Moon Pearl") && s.CanLiftHeavyRocks);
        SetE("Village of Outcasts Pegs", s => s.Has("Moon Pearl") && s.Has("Hammer"));
        SetE("Grassy Lawn Pegs", s => s.Has("Moon Pearl") && s.Has("Hammer"));
        SetE("Bumper Cave Exit (Top)", s => s.Has("Cape"));
        SetE("Bumper Cave Exit (Bottom)", s => s.Has("Cape") || s.Has("Hookshot"));

        SetE("Skull Woods Final Section", s => s.Has("Fire Rod") && s.Has("Moon Pearl"));
        SetE("Misery Mire", s => s.Has("Moon Pearl") && s.HasSword && s.HasMireMedallion);   // a sword casts the medallion
        SetE("Desert Ledge (Northeast) Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Desert Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Desert Palace Stairs Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Desert Palace Entrance (North) Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Spectacle Rock Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Hookshot Cave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("East Death Mountain (Top) Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Mimic Cave Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Spiral Cave Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Fairy Ascension Mirror Spot", s => s.Has("Magic Mirror") && s.Has("Moon Pearl"));   // the flowers must be lifted
        SetE("Isolated Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Superbunny Cave Exit (Bottom)", _ => false);
        SetE("Floating Island Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Turtle Rock", s => s.Has("Moon Pearl") && s.HasSword && s.HasTurtleMedallion && s.CanReach("Turtle Rock (Top)"));
        SetE("Pyramid Hole", s => s.Has("Beat Agahnim 2"));
    }

    private void OpenRules()
    {
        bool BasementKey(State s) => ItemAt("Sewers - Key Rat Key Drop") == "Small Key (Hyrule Castle)"
            ? Key(s, "Hyrule Castle", 2) : Key(s, "Hyrule Castle", 3);
        SetL("Hyrule Castle - Boomerang Guard Key Drop", s => BasementKey(s) && s.CanKillMostThings(2));
        SetL("Hyrule Castle - Boomerang Chest", s => BasementKey(s) && s.CanKillMostThings(1));
        SetL("Sewers - Key Rat Key Drop", s => Key(s, "Hyrule Castle", 3) && s.CanKillMostThings(1));
        SetL("Hyrule Castle - Big Key Drop", s => Key(s, "Hyrule Castle", 4) && s.CanKillMostThings(1));
        SetL("Hyrule Castle - Zelda's Chest", s => Key(s, "Hyrule Castle", 4) && s.Has("Big Key (Hyrule Castle)"));
    }

    private void StandardRules()
    {
        W.AddExit("Uncle S&Q", W.Region("Menu"));
        W.Connect("Uncle S&Q", "Hyrule Castle Secret Entrance");
        SetE("Throne Room", s => s.CanReachLocation("Hyrule Castle - Zelda's Chest"));
        SetE("Hyrule Castle Exit (East)", s => s.CanReach("Sanctuary"));
        SetE("Hyrule Castle Exit (West)", s => s.CanReach("Sanctuary"));
        SetE("Links House S&Q", s => s.CanReach("Sanctuary"));
        SetE("Sanctuary S&Q", s => s.CanReach("Sanctuary"));
        SetL("Hyrule Castle - Boomerang Guard Key Drop", s => Key(s, "Hyrule Castle", 1) && s.CanKillStandardStart(2));
        SetL("Hyrule Castle - Boomerang Chest", s => Key(s, "Hyrule Castle", 1) && s.CanKillStandardStart(1));
        SetL("Hyrule Castle - Map Guard Key Drop", s => s.CanKillStandardStart(1));
        SetL("Hyrule Castle - Big Key Drop", s => Key(s, "Hyrule Castle", 2));
        SetL("Hyrule Castle - Zelda's Chest", s => Key(s, "Hyrule Castle", 2) && s.Has("Big Key (Hyrule Castle)"));
        SetL("Sewers - Key Rat Key Drop", s => Key(s, "Hyrule Castle", 3) && s.CanKillStandardStart(1));
    }

    private void NoGlitchesRules()
    {
        if (S.Inverted)
        {
            SetE("Zoras River", s => s.Has("Moon Pearl") && (s.Has("Flippers") || s.CanLiftRocks));
            SetE("Lake Hylia Central Island Pier", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Lake Hylia Island Pier", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Lake Hylia Warp", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Northeast Light World Warp", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Hobo Bridge", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Dark Lake Hylia Drop (East)", s => s.Has("Flippers"));
            SetE("Dark Lake Hylia Teleporter", s => s.Has("Flippers"));
            SetE("Dark Lake Hylia Ledge Drop", s => s.Has("Flippers"));
            SetE("East Dark World Pier", s => s.Has("Flippers"));
        }
        else
        {
            SetE("Zoras River", s => s.Has("Flippers") || s.CanLiftRocks);
            SetE("Lake Hylia Central Island Pier", s => s.Has("Flippers"));
            SetE("Hobo Bridge", s => s.Has("Flippers"));
            SetE("Dark Lake Hylia Drop (East)", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Dark Lake Hylia Teleporter", s => s.Has("Moon Pearl") && s.Has("Flippers"));
            SetE("Dark Lake Hylia Ledge Drop", s => s.Has("Moon Pearl") && s.Has("Flippers"));
        }
        AddE("Ganons Tower (Double Switch Room)", s => s.Has("Hookshot"));
        SetE("Paradox Cave Push Block Reverse", _ => false);
        AddConditionalLamps();
    }

    // add_conditional_lamps: this game has no light cone, in either world: every dark room needs light. Unlike
    // Archipelago's ROM (which lights the sewers in standard mode), the escape through the sewers needs the Lamp too.
    private void AddConditionalLamps()
    {
        void L(string location, bool torch = false) => LampRequirement(W.Location(location), torch);
        void E(string exit, bool torch = false) => LampRequirement(W.Exit(exit), torch);
        E("Misery Mire (Vitreous)");
        E("Turtle Rock (Dark Room) (North)");
        E("Turtle Rock (Dark Room) (South)");
        E("Palace of Darkness Big Key Door");
        E("Palace of Darkness Maze Door");
        L("Palace of Darkness - Dark Basement - Left", true);
        L("Palace of Darkness - Dark Basement - Right", true);
        E("Agahnim 1");
        L("Castle Tower - Dark Maze");
        L("Castle Tower - Dark Archer Key Drop");
        L("Castle Tower - Circle of Pots Key Drop");
        L("Old Man");
        E("Old Man Cave Exit (East)");
        E("Death Mountain Return Cave Exit (East)");
        E("Death Mountain Return Cave Exit (West)");
        E("Old Man House Front to Back");
        E("Old Man House Back to Front");
        L("Eastern Palace - Dark Square Pot Key");
        L("Eastern Palace - Dark Eyegore Key Drop", true);
        L("Eastern Palace - Big Key Chest");
        L("Eastern Palace - Boss", true);
        L("Eastern Palace - Prize", true);
        L("Sewers - Dark Cross");
        E("Sewers Back Door");
        E("Throne Room");
    }

    // swordless_rules, with this game's own means (Game.Rules.NoSword: medallions without a sword, the hammer for
    // the tablets, the barrier and Ganon, the curtains open). Where Archipelago counts fewer keys than the normal rules
    // (Agahnim: 2, the Skull Woods torch room: 3), the normal counts are kept: no fewer doors in this game.
    private void SwordlessRules()
    {
        // Agahnim only falls to his own energy reflected: without a sword, the hammer or the bug net
        SetE("Agahnim 1", s => (s.Has("Hammer") || s.Has("Fire Rod") || s.CanShootArrows() || s.Has("Cane of Somaria"))
                               && Key(s, "Agahnims Tower", 4));
        LampRequirement(W.Exit("Agahnim 1"), false);
        SetE("Skull Woods Torch Room", s => Key(s, "Skull Woods", 4) && s.Has("Fire Rod"));   // no curtain
        SetL("Ice Palace - Jelly Key Drop", s => s.Has("Fire Rod") || s.Has("Bombos"));
        SetL("Ice Palace - Compass Chest", s => (s.Has("Fire Rod") || s.Has("Bombos")) && Key(s, "Ice Palace"));
        SetE("Ice Palace (Second Section)", s => (s.Has("Fire Rod") || s.Has("Bombos")) && Key(s, "Ice Palace") && s.CanUseBombs());
        SetE("Ganon Drop", s => s.Has("Hammer"));   // Ganon hurt for the floor to fall
        if (S.Inverted)
        {
            // (Agahnim's Tower on Death Mountain: no barrier; the dark world without the pearl)
            SetE("Turtle Rock", s => s.HasTurtleMedallion && s.CanReach("Turtle Rock (Top)"));
            SetE("Misery Mire", s => s.HasMireMedallion);
            return;
        }
        SetE("Agahnims Tower", s => s.Has("Cape") || s.Has("Hammer") || s.Has("Beat Agahnim 1"));   // the hammer breaks the barrier
        SetE("Turtle Rock", s => s.Has("Moon Pearl") && s.HasTurtleMedallion && s.CanReach("Turtle Rock (Top)"));   // no sword to cast
        SetE("Misery Mire", s => s.Has("Moon Pearl") && s.HasMireMedallion);
    }

    private void ForbidBombJumpRequirements()
    {
        foreach (var l in new[] { "Top Left", "Top Right", "Bottom Left", "Bottom Right" })
            AddL("Ganons Tower - DMs Room - " + l, s => s.Has("Hookshot"));
        SetE("Paradox Cave Bomb Jump", _ => false);
        SetE("Skull Woods First Section Bomb Jump", _ => false);
    }

    private static readonly string[] kNormalLW =
    {
        "Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy", "Chicken House", "Aginahs Cave",
        "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble", "Fortune Teller (Light)",
        "Snitch Lady (East)", "Snitch Lady (West)", "Bush Covered House", "Tavern (Front)", "Light World Bomb Hut", "Kakariko Shop",
        "Mini Moldorm Cave", "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave",
        "Library", "Potion Shop", "Dam", "Lumberjack House", "Lake Hylia Fortune Teller", "Eastern Palace", "Kakariko Gamble Game",
        "Kakariko Well Cave", "Bat Cave Cave", "Elder House (East)", "Elder House (West)", "North Fairy Cave", "Lost Woods Hideout Stump",
        "Lumberjack Tree Cave", "Two Brothers House (East)", "Sanctuary", "Hyrule Castle Entrance (South)", "Hyrule Castle Secret Entrance Stairs",
    };
    private static readonly string[] kLWWalkable =
        { "Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint", "Mire Shed", "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire" };
    private static readonly string[] kNorthernDW =
    {
        "Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Red Shield Shop", "Dark Sanctuary Hint", "Fortune Teller (Dark)",
        "Village of Outcasts Shop", "Dark World Lumberjack Shop", "Thieves Town", "Skull Woods First Section Door", "Skull Woods Second Section Door (East)",
    };
    private static readonly string[] kSouthernDW = { "Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Big Bomb Shop", "Dark Lake Hylia Shop", "Swamp Palace" };
    private static readonly string[] kIsolatedDW =
    {
        "Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy", "Mimic Cave", "Skull Woods Second Section Door (West)",
        "Skull Woods Final Section", "Ice Palace", "Turtle Rock", "Dark Death Mountain Ledge (West)", "Dark Death Mountain Ledge (East)",
        "Bumper Cave (Top)", "Superbunny Cave (Top)", "Superbunny Cave (Bottom)", "Hookshot Cave", "Ganons Tower", "Turtle Rock Isolated Ledge Entrance",
        "Hookshot Cave Back Entrance",
    };
    private static readonly string[] kIsolatedLW =
        { "Capacity Upgrade", "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)", "Fairy Ascension Cave (Top)", "Spiral Cave", "Desert Palace Entrance (East)" };
    private static readonly string[] kWestLWDM =
        { "Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)", "Spectacle Rock Cave Peak", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)" };
    private static readonly string[] kEastLWDM = { "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)" };
    private static readonly string[] kMirrorFromSDW = { "Two Brothers House (West)", "Cave 45" };
    private static readonly string[] kCastleLedge = { "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Agahnims Tower" };
    private static readonly string[] kDesertMirrorableLedge =
        { "Desert Palace Entrance (West)", "Desert Palace Entrance (North)", "Desert Palace Entrance (South)", "Checkerboard Cave" };

    // set_big_bomb_rules: from the door the bomb shop is behind, the ways to carry the bomb to the pyramid's cracked
    // wall
    private void SetBigBombRules()
    {
        string bombShop = W.Region("Big Bomb Shop").Entrances[0].Name;
        SetE("Pyramid Fairy", s => s.CanReach("East Dark World") && s.CanReach("Big Bomb Shop") && s.Has("Crystal 5") && s.Has("Crystal 6"));

        // crossing peg bridge starting from the southern dark world
        bool CrossPegBridge(State s) => s.Has("Hammer") && s.Has("Moon Pearl");
        // returning via the eastern and southern teleporters needs the same items, so we use the southern teleporter for out routing.
        // crossing the peg bridge already requires hammer so we just add the gloves to the requirement
        bool SouthernTeleporter(State s) => s.CanLiftRocks && CrossPegBridge(s);
        // the basic routes assume you can reach eastern light world with the bomb.
        // you can then use the southern teleporter, or (if you have beaten Aga1) the hyrule castle gate warp
        bool BasicRoutes(State s) => SouthernTeleporter(s) || s.Has("Beat Agahnim 1");

        // Key for below abbreviations: P = pearl, A = Aga1, H = hammer, M = Mirror, G = Glove
        Rule rule = null;
        if (kNormalLW.Contains(bombShop))
            // 1. basic routes 2. Can reach Eastern dark world some other way, mirror, get bomb, return to mirror spot, walk to pyramid: Needs mirror
            // -> M or BR
            rule = s => BasicRoutes(s) || s.Has("Magic Mirror");
        else if (kLWWalkable.Contains(bombShop))
            // 1. Mirror then basic routes -> M and BR
            rule = s => s.Has("Magic Mirror") && BasicRoutes(s);
        else if (kNorthernDW.Contains(bombShop))
            // 1. Mirror and basic routes 2. Go to south DW and then cross peg bridge: Need Mitts and hammer and moon pearl
            // -> (Mitts and CPB) or (M and BR)
            rule = s => (s.CanLiftHeavyRocks && CrossPegBridge(s)) || (s.Has("Magic Mirror") && BasicRoutes(s));
        else if (bombShop == "Bumper Cave (Bottom)")
            // 1. Mirror and Lift rock and basic_routes 2. Mirror and Flute and basic routes (can make difference if accessed via insanity or
            // w/ mirror from connector, and then via hyrule castle gate, because no gloves are needed in that case)
            // 3. Go to south DW and then cross peg bridge: Need Mitts and hammer and moon pearl
            // -> (Mitts and CPB) or ((G or Flute) and M and BR)
            rule = s => (s.CanLiftHeavyRocks && CrossPegBridge(s)) || ((s.CanLiftRocks || s.Has("Flute")) && s.Has("Magic Mirror") && BasicRoutes(s));
        else if (kSouthernDW.Contains(bombShop))
            // 1. Mirror and enter via gate: Need mirror and Aga1 2. cross peg bridge: Need hammer and moon pearl
            // -> CPB or (M and A)
            rule = s => CrossPegBridge(s) || (s.Has("Magic Mirror") && s.Has("Beat Agahnim 1"));
        else if (kIsolatedDW.Contains(bombShop))
            // 1. mirror then flute then basic routes -> M and Flute and BR
            rule = s => s.Has("Magic Mirror") && s.Has("Activated Flute") && BasicRoutes(s);
        else if (kIsolatedLW.Contains(bombShop))
            // 1. flute then basic routes
            // A mirror spot already there is not permitted, because mirror might have been needed to reach these isolated locations.
            // -> Flute and BR
            rule = s => s.Has("Activated Flute") && BasicRoutes(s);
        else if (kWestLWDM.Contains(bombShop))
            // 1. flute then basic routes or mirror
            // A mirror spot already there is permitted, because flute can be used to reach west DM directly.
            // -> Flute and (M or BR)
            rule = s => s.Has("Activated Flute") && (s.Has("Magic Mirror") || BasicRoutes(s));
        else if (kEastLWDM.Contains(bombShop))
            // 1. flute then basic routes or mirror and hookshot
            // A mirror spot already there is permitted, because flute can be used to reach west DM directly and then east DM via Hookshot
            // -> Flute and ((M and Hookshot) or BR)
            rule = s => s.Has("Activated Flute") && ((s.Has("Magic Mirror") && s.Has("Hookshot")) || BasicRoutes(s));
        else if (bombShop == "Fairy Ascension Cave (Bottom)")
            // Same as East_LW_DM_entrances except navigation without BR requires Mitts
            // -> Flute and ((M and Hookshot and Mitts) or BR)
            rule = s => s.Has("Activated Flute") && ((s.Has("Magic Mirror") && s.Has("Hookshot") && s.CanLiftHeavyRocks) || BasicRoutes(s));
        else if (kCastleLedge.Contains(bombShop))
            // 1. mirror on pyramid to castle ledge, grab bomb, return through mirror spot: Needs mirror 2. flute then basic routes
            // -> M or (Flute and BR)
            rule = s => s.Has("Magic Mirror") || (s.Has("Activated Flute") && BasicRoutes(s));
        else if (kDesertMirrorableLedge.Contains(bombShop))
            // 1. Have mire access, Mirror to reach locations, return via mirror spot, move to center of desert, mirror again and then basic routes
            // 2. flute then basic routes
            // -> ((Mire access and M) or Flute) and BR
            rule = s => ((s.CanReach("Dark Desert") && s.Has("Magic Mirror")) || s.Has("Activated Flute")) && BasicRoutes(s);
        else if (bombShop == "Old Man Cave (West)")
            // 1. Lift rock then basic_routes 2. flute then basic_routes -> (Flute or G) and BR
            rule = s => (s.Has("Activated Flute") || s.CanLiftRocks) && BasicRoutes(s);
        else if (bombShop == "Graveyard Cave")
            // 1. flute then basic routes 2. (has west dark world access) use existing mirror spot (required Pearl), mirror again off ledge
            // -> (Flute or (M and P and West Dark World access)) and BR
            rule = s => (s.Has("Activated Flute") || (s.CanReach("West Dark World") && s.Has("Moon Pearl") && s.Has("Magic Mirror"))) && BasicRoutes(s);
        else if (kMirrorFromSDW.Contains(bombShop))
            // 1. flute then basic routes 2. (has South dark world access) use existing mirror spot, mirror again off ledge
            // -> (Flute or (M and South Dark World access)) and BR
            rule = s => (s.Has("Activated Flute") || (s.CanReach("South Dark World") && s.Has("Magic Mirror"))) && BasicRoutes(s);
        else if (bombShop == "Dark World Potion Shop")
            // 1. walk down by lifting rock: needs gloves and pearl 2. walk down by hammering peg: needs hammer and pearl 3. mirror and basic routes
            // -> (P and (H or Gloves)) or (M and BR)
            rule = s => (s.Has("Moon Pearl") && (s.Has("Hammer") || s.CanLiftRocks)) || (s.Has("Magic Mirror") && BasicRoutes(s));
        else if (bombShop == "Kings Grave")
            // same as the Normal_LW_entrances case except that the pre-existing mirror is only possible if you have mitts
            // (because otherwise mirror was used to reach the grave, so would cancel a pre-existing mirror spot)
            // to account for insanity, must consider a way to escape without a cave for basic_routes
            // -> (M and Mitts) or ((Mitts or Flute or (M and P and West Dark World access)) and BR)
            rule = s => (s.CanLiftHeavyRocks && s.Has("Magic Mirror"))
                        || ((s.CanLiftHeavyRocks || s.Has("Activated Flute") || (s.CanReach("West Dark World") && s.Has("Moon Pearl") && s.Has("Magic Mirror"))) && BasicRoutes(s));
        else if (bombShop == "Waterfall of Wishing")
            // same as the Normal_LW_entrances case except in insanity it's possible you could be here without Flippers which
            // means you need an escape route of either Flippers or Flute
            rule = s => (s.Has("Flippers") || s.Has("Activated Flute")) && (BasicRoutes(s) || s.Has("Magic Mirror"));
        if (rule != null)
            AddE("Pyramid Fairy", rule);
    }

    // inverted_rules (Archipelago's Rules.py): the light world needs the Moon Pearl, the dark world not; the mirror
    // takes Link from the dark world to the light one, Agahnim's Tower and Ganon's Tower swapped, Link's house and
    // the bomb shop swapped, new mirror and flute spots.
    private void InvertedRules()
    {
        // s&q regions.
        SetE("Castle Ledge S&Q", s => s.Has("Magic Mirror") && s.Has("Beat Agahnim 1"));

        // overworld requirements
        SetL("Maze Race", s => s.Has("Moon Pearl"));
        SetE("Mini Moldorm Cave", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Ice Rod Cave", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Light Hype Fairy", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("Potion Shop Pier", s => s.Has("Flippers") && s.Has("Moon Pearl"));
        SetE("Light World Pier", s => s.Has("Flippers") && s.Has("Moon Pearl"));
        SetE("Kings Grave", s => s.Has("Pegasus Boots") && s.Has("Moon Pearl"));
        SetE("Kings Grave Outer Rocks", s => s.CanLiftHeavyRocks && s.Has("Moon Pearl"));
        SetE("Kings Grave Inner Rocks", s => s.CanLiftHeavyRocks && s.Has("Moon Pearl"));
        SetE("Potion Shop Inner Bushes", s => s.Has("Moon Pearl"));
        SetE("Potion Shop Outer Bushes", s => s.Has("Moon Pearl"));
        SetE("Potion Shop Outer Rock", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Potion Shop Inner Rock", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Graveyard Cave Inner Bushes", s => s.Has("Moon Pearl"));
        SetE("Graveyard Cave Outer Bushes", s => s.Has("Moon Pearl"));
        SetE("Secret Passage Inner Bushes", s => s.Has("Moon Pearl"));
        SetE("Secret Passage Outer Bushes", s => s.Has("Moon Pearl"));
        SetE("Bonk Fairy (Light)", s => s.Has("Pegasus Boots") && s.Has("Moon Pearl"));
        SetE("Bat Cave Drop Ledge", s => s.Has("Hammer") && s.Has("Moon Pearl"));
        SetE("Lumberjack Tree Tree", s => s.Has("Pegasus Boots") && s.Has("Moon Pearl") && s.Has("Beat Agahnim 1"));
        SetE("Bonk Rock Cave", s => s.Has("Pegasus Boots") && s.Has("Moon Pearl"));
        SetE("Desert Palace Stairs", s => s.Has("Book of Mudora"));   // bunny can use book
        SetE("Sanctuary Grave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("20 Rupee Cave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("50 Rupee Cave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Death Mountain Entrance Rock", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Bumper Cave Entrance Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Lake Hylia Central Island Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Dark Lake Hylia Central Island Teleporter", s => s.CanLiftHeavyRocks);
        SetE("Dark Desert Teleporter", s => s.Has("Activated Flute") && s.CanLiftHeavyRocks);
        SetE("East Dark World Teleporter", s => s.Has("Hammer") && s.CanLiftRocks && s.Has("Moon Pearl"));   // bunny cannot use hammer
        SetE("South Dark World Teleporter", s => s.Has("Hammer") && s.CanLiftRocks && s.Has("Moon Pearl"));   // bunny cannot use hammer
        SetE("West Dark World Teleporter", s => ((s.Has("Hammer") && s.CanLiftRocks) || s.CanLiftHeavyRocks) && s.Has("Moon Pearl"));
        SetL("Flute Spot", s => s.Has("Shovel") && s.Has("Moon Pearl"));

        SetE("Waterfall of Wishing Cave", s => s.Has("Flippers") && s.Has("Moon Pearl"));
        SetE("Northeast Light World Return", s => s.Has("Flippers") && s.Has("Moon Pearl"));
        SetL("Frog", s => s.CanLiftHeavyRocks && (s.Has("Moon Pearl") || s.Has("Beat Agahnim 1")) || (s.CanReach("Light World") && s.Has("Magic Mirror")));   // Need LW access using Mirror or Portal
        SetL("Missing Smith", s => s.Has("Get Frog") && s.CanReach("Blacksmiths Hut"));   // Can't S&Q with smith
        SetL("Blacksmith", s => s.Has("Return Smith"));
        SetL("Magic Bat", s => s.Has("Magic Powder") && s.Has("Moon Pearl"));
        SetL("Sick Kid", s => s.Bottles > 0);
        SetL("Mushroom", s => s.Has("Moon Pearl"));   // need pearl to pick up bushes
        SetE("Bush Covered Lawn Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Bush Covered Lawn Inner Bushes", s => s.Has("Moon Pearl"));
        SetE("Bush Covered Lawn Outer Bushes", s => s.Has("Moon Pearl"));
        SetE("Bomb Hut Inner Bushes", s => s.Has("Moon Pearl"));
        SetE("Bomb Hut Outer Bushes", s => s.Has("Moon Pearl"));
        SetE("Light World Bomb Hut", s => s.Has("Moon Pearl") && s.CanUseBombs());
        SetE("North Fairy Cave Drop", s => s.Has("Moon Pearl"));
        SetE("Lost Woods Hideout Drop", s => s.Has("Moon Pearl"));
        SetL("Potion Shop", s => s.Has("Mushroom") && (s.CanReach("Potion Shop Area")));   // new inverted region, need pearl for bushes or access to potion shop door/waterfall fairy
        SetE("Desert Palace Entrance (North) Rocks", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Desert Ledge Return Rocks", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Checkerboard Cave", s => s.CanLiftRocks && s.Has("Moon Pearl"));
        SetE("Hyrule Castle Secret Entrance Drop", s => s.Has("Moon Pearl"));
        SetE("Old Man Cave Exit (West)", s => false);   // drop cannot be climbed up
        SetE("Broken Bridge (West)", s => s.Has("Hookshot") && s.Has("Moon Pearl"));
        SetE("Broken Bridge (East)", s => s.Has("Hookshot") && s.Has("Moon Pearl"));
        SetE("Dark Death Mountain Teleporter (East Bottom)", s => s.CanLiftHeavyRocks);
        SetE("Fairy Ascension Rocks", s => s.CanLiftHeavyRocks && s.Has("Moon Pearl"));
        SetE("Paradox Cave Push Block Reverse", _ => false);   // (Archipelago: has "Mirror", an item that does not exist)
        SetE("Death Mountain (Top)", s => s.Has("Hammer") && s.Has("Moon Pearl"));
        SetE("Dark Death Mountain Teleporter (East)", s => s.CanLiftHeavyRocks && s.Has("Hammer") && s.Has("Moon Pearl"));   // bunny cannot use hammer
        SetE("East Death Mountain (Top)", s => s.Has("Hammer") && s.Has("Moon Pearl"));   // bunny can not use hammer

        SetE("Catfish Entrance Rock", s => s.CanLiftRocks);
        SetE("Northeast Dark World Broken Bridge Pass", s => ((s.CanLiftRocks || s.Has("Hammer")) || s.Has("Flippers")));
        SetE("East Dark World Broken Bridge Pass", s => (s.CanLiftRocks || s.Has("Hammer")));
        SetE("South Dark World Bridge", s => s.Has("Hammer"));
        SetE("Bonk Fairy (Dark)", s => s.Has("Pegasus Boots"));
        SetE("West Dark World Gap", s => s.Has("Hookshot"));
        SetE("Dark Lake Hylia Drop (East)", s => s.Has("Flippers"));
        SetL("Bombos Tablet", s => s.CanRetrieveTablet);
        SetE("Dark Lake Hylia Drop (South)", s => s.Has("Flippers"));
        SetE("Dark Lake Hylia Ledge Pier", s => s.Has("Flippers"));
        SetE("Dark Lake Hylia Ledge Spike Cave", s => s.CanLiftRocks);
        SetE("Dark Lake Hylia Teleporter", s => s.Has("Flippers"));
        SetE("Dark Lake Hylia Shallows", s => s.Has("Flippers"));
        SetE("Village of Outcasts Heavy Rock", s => s.CanLiftHeavyRocks);
        SetE("East Dark World Bridge", s => s.Has("Hammer"));
        SetE("Lake Hylia Central Island Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("East Dark World River Pier", s => s.Has("Flippers"));
        SetE("Bumper Cave Entrance Rock", s => s.CanLiftRocks);
        SetE("Bumper Cave Ledge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Hammer Peg Area Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Dark World Hammer Peg Cave", s => s.Has("Hammer"));
        SetE("Village of Outcasts Eastern Rocks", s => s.CanLiftHeavyRocks);
        SetE("Peg Area Rocks", s => s.CanLiftHeavyRocks);
        SetE("Village of Outcasts Pegs", s => s.Has("Hammer"));
        SetE("Grassy Lawn Pegs", s => s.Has("Hammer"));
        SetE("Bumper Cave Exit (Top)", s => s.Has("Cape"));
        SetE("Bumper Cave Exit (Bottom)", s => s.Has("Cape") || s.Has("Hookshot"));

        SetE("Hype Cave", s => s.CanUseBombs());
        SetE("Brewery", s => s.CanUseBombs());
        SetE("Dark Lake Hylia Ledge Fairy", s => s.CanUseBombs());

        SetE("Skull Woods Final Section", s => s.Has("Fire Rod"));
        SetE("Misery Mire", s => s.HasSword && s.HasMireMedallion);   // sword required to cast magic

        SetE("Hookshot Cave", s => s.CanLiftRocks);

        SetE("East Death Mountain Mirror Spot (Top)", s => s.Has("Magic Mirror"));
        SetE("Death Mountain (Top) Mirror Spot", s => s.Has("Magic Mirror"));

        SetE("East Death Mountain Mirror Spot (Bottom)", s => s.Has("Magic Mirror"));
        SetE("Dark Death Mountain Ledge Mirror Spot (East)", s => s.Has("Magic Mirror"));
        SetE("Dark Death Mountain Ledge Mirror Spot (West)", s => s.Has("Magic Mirror"));
        SetE("Laser Bridge Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Floating Island Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Turtle Rock", s => s.HasSword && s.HasTurtleMedallion && s.CanReach("Turtle Rock (Top)"));   // sword required to cast magic

        // new inverted spots
        SetE("Post Aga Teleporter", s => s.Has("Beat Agahnim 1"));
        SetE("Mire Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Desert Palace Stairs Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Death Mountain Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("East Dark World Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("West Dark World Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("South Dark World Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Catfish Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Potion Shop Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Shopping Mall Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Maze Race Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Desert Palace North Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Graveyard Cave Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Bomb Hut Mirror Spot", s => s.Has("Magic Mirror"));
        SetE("Skull Woods Mirror Spot", s => s.Has("Magic Mirror"));

        // inverted flute spots

        SetE("DDM Flute", s => s.Has("Activated Flute"));
        SetE("NEDW Flute", s => s.Has("Activated Flute"));
        SetE("WDW Flute", s => s.Has("Activated Flute"));
        SetE("SDW Flute", s => s.Has("Activated Flute"));
        SetE("EDW Flute", s => s.Has("Activated Flute"));
        SetE("DLHL Flute", s => s.Has("Activated Flute"));
        SetE("DD Flute", s => s.Has("Activated Flute"));
        SetE("EDDM Flute", s => s.Has("Activated Flute"));
        SetE("Dark Grassy Lawn Flute", s => s.Has("Activated Flute"));
        SetE("Hammer Peg Area Flute", s => s.Has("Activated Flute"));

        bool openPyramid = S["goal"] == 1;   // (open_pyramid "goal": fast Ganon)
        SetE("Inverted Pyramid Hole", s => s.Has("Beat Agahnim 2") || openPyramid);
    }

    private static readonly string[] kInvNormalLW =
    {
        "Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy", "Chicken House", "Aginahs Cave",
        "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble", "Fortune Teller (Light)",
        "Snitch Lady (East)", "Snitch Lady (West)", "Tavern (Front)", "Kakariko Shop", "Mini Moldorm Cave", "Long Fairy Cave", "Good Bee Cave",
        "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave", "Library", "Potion Shop", "Dam", "Lumberjack House",
        "Lake Hylia Fortune Teller", "Eastern Palace", "Kakariko Gamble Game", "Kakariko Well Cave", "Bat Cave Cave", "Elder House (East)",
        "Elder House (West)", "North Fairy Cave", "Lost Woods Hideout Stump", "Lumberjack Tree Cave", "Two Brothers House (East)", "Sanctuary",
        "Hyrule Castle Entrance (South)", "Hyrule Castle Secret Entrance Stairs", "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)",
        "Inverted Ganons Tower", "Cave 45", "Checkerboard Cave", "Inverted Big Bomb Shop",
    };
    private static readonly string[] kInvIsolatedLW =
    {
        "Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)", "Spectacle Rock Cave Peak",
        "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)", "Fairy Ascension Cave (Top)", "Spiral Cave", "Paradox Cave (Bottom)",
        "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)", "Mimic Cave", "Fairy Ascension Cave (Bottom)", "Desert Palace Entrance (West)",
        "Desert Palace Entrance (North)", "Desert Palace Entrance (South)",
    };
    private static readonly string[] kInvEasternDW = { "Palace of Darkness", "Palace of Darkness Hint", "Dark Lake Hylia Fairy", "East Dark World Hint" };
    private static readonly string[] kInvNorthernDW =
    {
        "Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Inverted Dark Sanctuary", "Fortune Teller (Dark)",
        "Dark World Lumberjack Shop", "Thieves Town", "Skull Woods First Section Door", "Skull Woods Second Section Door (East)",
    };
    private static readonly string[] kInvSouthernDW = { "Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Inverted Links House", "Dark Lake Hylia Shop", "Swamp Palace" };
    private static readonly string[] kInvIsolatedDW =
    {
        "Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy", "Skull Woods Second Section Door (West)", "Skull Woods Final Section",
        "Turtle Rock", "Dark Death Mountain Ledge (West)", "Dark Death Mountain Ledge (East)", "Bumper Cave (Top)", "Superbunny Cave (Top)",
        "Superbunny Cave (Bottom)", "Hookshot Cave", "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance", "Inverted Agahnims Tower",
    };
    private static readonly string[] kInvLWWalkable =
        { "Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint", "Mire Shed", "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire", "Red Shield Shop" };
    private static readonly string[] kInvLWBush = { "Bush Covered House", "Light World Bomb Hut", "Graveyard Cave" };
    private static readonly string[] kInvLWInaccessible = { "Desert Palace Entrance (East)", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)" };

    // set_inverted_big_bomb_rules: the same from the inverted world's bomb shop (Link's house of the light world in
    // the game)
    private void SetInvertedBigBombRules()
    {
        string bombShop = W.Region("Inverted Big Bomb Shop").Entrances[0].Name;
        SetE("Pyramid Fairy", s => s.CanReach("East Dark World") && s.CanReach("Inverted Big Bomb Shop") && s.Has("Crystal 5") && s.Has("Crystal 6"));

        // Key for below abbreviations: P = pearl, A = Aga1, H = hammer, M = Mirror, G = Glove
        Rule rule = null;
        if (kInvEasternDW.Contains(bombShop))
        {
            // Just walk to the pyramid
        }
        else if (kInvNormalLW.Contains(bombShop))
            // Just walk to the castle and mirror.
            rule = s => s.Has("Magic Mirror");
        else if (kInvIsolatedLW.Contains(bombShop))
            // For these entrances, you cannot walk to the castle/pyramid and thus must use Mirror and then Flute.
            rule = s => s.Has("Activated Flute") && s.Has("Magic Mirror");
        else if (kInvNorthernDW.Contains(bombShop))
            // You can just fly with the Flute, you can take a long walk with Mitts and Hammer,
            // or you can leave a Mirror portal nearby and then walk to the castle to Mirror again.
            rule = s => s.Has("Activated Flute") || (s.CanLiftHeavyRocks && s.Has("Hammer")) || (s.Has("Magic Mirror") && s.CanReach("Light World"));
        else if (kInvSouthernDW.Contains(bombShop))
            // This is the same as north DW without the Mitts rock present.
            rule = s => s.Has("Hammer") || s.Has("Activated Flute") || (s.Has("Magic Mirror") && s.CanReach("Light World"));
        else if (kInvIsolatedDW.Contains(bombShop))
            // There's just no way to escape these places with the bomb and no Flute.
            rule = s => s.Has("Activated Flute");
        else if (kInvLWWalkable.Contains(bombShop))
            // You can fly with the flute, or leave a mirror portal and walk through the light world
            rule = s => s.Has("Activated Flute") || (s.Has("Magic Mirror") && s.CanReach("Light World"));
        else if (kInvLWBush.Contains(bombShop))
            // These entrances are behind bushes in LW so you need either Pearl or the tools to solve NDW bomb shop locations.
            rule = s => s.Has("Magic Mirror") && (s.Has("Activated Flute") || s.Has("Moon Pearl") || (s.CanLiftHeavyRocks && s.Has("Hammer")));
        else if (bombShop == "Village of Outcasts Shop")
            // This is mostly the same as NDW but the Mirror path requires the Pearl, or using the Hammer
            rule = s => s.Has("Activated Flute") || (s.CanLiftHeavyRocks && s.Has("Hammer"))
                        || (s.Has("Magic Mirror") && s.CanReach("Light World") && (s.Has("Moon Pearl") || s.Has("Hammer")));
        else if (bombShop == "Bumper Cave (Bottom)")
            // This is mostly the same as NDW but the Mirror path requires being able to lift a rock.
            rule = s => s.Has("Activated Flute") || (s.CanLiftHeavyRocks && s.Has("Hammer")) || (s.Has("Magic Mirror") && s.CanLiftRocks && s.CanReach("Light World"));
        else if (bombShop == "Old Man Cave (West)")
            // The three paths back are Mirror and DW walk, Mirror and Flute, or LW walk and then Mirror.
            rule = s => s.Has("Magic Mirror") && ((s.CanLiftHeavyRocks && s.Has("Hammer")) || (s.CanLiftRocks && s.Has("Moon Pearl")) || s.Has("Activated Flute"));
        else if (bombShop == "Dark World Potion Shop")
            // You either need to Flute to 5 or cross the rock/hammer choice pass to the south.
            rule = s => s.Has("Activated Flute") || s.Has("Hammer") || s.CanLiftRocks;
        else if (bombShop == "Kings Grave")
            // Either lift the rock and walk to the castle to Mirror or Mirror immediately and Flute.
            rule = s => (s.Has("Activated Flute") || s.CanLiftHeavyRocks) && s.Has("Magic Mirror");
        else if (bombShop == "Waterfall of Wishing")
            // You must be able to swim to bring it back from here.
            rule = s => s.Has("Flippers") && s.Has("Moon Pearl") && s.Has("Magic Mirror");
        else if (bombShop == "Ice Palace")
            // You can swim to the dock or use the Flute to get off the island.
            rule = s => s.Has("Flippers") || s.Has("Activated Flute");
        else if (bombShop == "Capacity Upgrade")
            // You must Mirror but then can use either Ice Palace return path.
            rule = s => (s.Has("Flippers") || s.Has("Activated Flute")) && s.Has("Magic Mirror");
        else if (bombShop == "Two Brothers House (West)")
            // First you must Mirror. Then you can either Flute, cross the peg bridge, or use the Agah 1 portal to Mirror again.
            rule = s => (s.Has("Activated Flute") || s.Has("Hammer") || s.Has("Beat Agahnim 1")) && s.Has("Magic Mirror");
        else if (kInvLWInaccessible.Contains(bombShop))
            // You can't get to the pyramid from these entrances without bomb duping.
            throw new FillException($"No valid path to open Pyramid Fairy. (Could not route from {bombShop})");
        else if (bombShop == "Pyramid Fairy")
            // The shuffles never put the bomb shop here; it would lock nothing important.
            SetE("Pyramid Fairy", _ => false);
        else
            throw new FillException($"No logic found for routing from {bombShop} to the pyramid.");
        if (rule != null)
            AddE("Pyramid Fairy", rule);
    }

    // set_trock_key_rules: which parts of Turtle Rock can be entered without its key doors decides how many keys each
    // door needs.
    private void SetTrockKeyRules()
    {
        string[] doors = { "Turtle Rock Dark Room Staircase", "Turtle Rock (Chain Chomp Room) (North)", "Turtle Rock (Chain Chomp Room) (South)",
                           "Turtle Rock Entrance to Pokey Room", "Turtle Rock (Pokey Room) (South)", "Turtle Rock (Pokey Room) (North)",
                           "Turtle Rock Big Key Door" };
        foreach (var d in doors)
            SetE(d, _ => false);
        var all = AllState();
        bool canReachBack = all.CanReach("Turtle Rock (Eye Bridge)");
        bool canReachFront = all.CanReach("Turtle Rock (Entrance)");
        bool canReachBigChest = all.CanReach("Turtle Rock (Big Chest)");
        bool canReachMiddle = all.CanReach("Turtle Rock (Second Section)");
        // If you can't enter from the back, the door to the front of TR requires only 2 small keys if the big key is in one of these chests since 2 key doors are locked behind the big key door.
        // If you can only enter from the middle, this includes all locations that can only be reached by exiting the front.  This can include Laser Bridge and Crystaroller if the front and back connect via Dark DM Ledge!
        var frontLocked = new List<string> { "Turtle Rock - Compass Chest", "Turtle Rock - Roller Room - Left", "Turtle Rock - Roller Room - Right" };
        if (canReachMiddle && !canReachBack && !canReachFront)
        {
            var normalRegions = all.ReachedRegions.ToHashSet();
            SetE("Turtle Rock (Chain Chomp Room) (South)", _ => true);
            SetE("Turtle Rock (Pokey Room) (South)", _ => true);
            all.Refresh();
            frontLocked = all.ReachedRegions.Where(r => !normalRegions.Contains(r)).SelectMany(r => r.Locations).Select(l => l.Name).ToList();
        }

        SetE("Turtle Rock Big Key Door", s => s.Has("Big Key (Turtle Rock)") && s.CanKillMostThings(10) && s.CanBombOrBonk);
        const string tr = "Turtle Rock";
        SetE("Turtle Rock Dark Room Staircase", s => Key(s, tr, 5));
        if (canReachBack)
        {
            SetL("Turtle Rock - Big Key Chest", s => Key(s, tr, 6) || ItemAt("Turtle Rock - Big Key Chest") == "Small Key (Turtle Rock)");
            SetE("Turtle Rock (Chain Chomp Room) (South)", s => Key(s, tr, 5));
            SetE("Turtle Rock (Pokey Room) (South)", s => Key(s, tr, 6));
            SetE("Turtle Rock (Chain Chomp Room) (North)", s => Key(s, tr, 6));
            SetE("Turtle Rock (Pokey Room) (North)", s => Key(s, tr, 6));
            SetE("Turtle Rock Entrance to Pokey Room", s => Key(s, tr, 5));
        }
        else
        {
            var withPokey = frontLocked.Append("Turtle Rock - Pokey 1 Key Drop").ToArray();
            SetE("Turtle Rock (Chain Chomp Room) (South)", s => ItemIn("Big Key (Turtle Rock)", withPokey) ? Key(s, tr, 3) : Key(s, tr, 5));
            SetE("Turtle Rock (Pokey Room) (South)", s => ItemIn("Big Key (Turtle Rock)", frontLocked) ? Key(s, tr, 4) : Key(s, tr, 6));
            SetE("Turtle Rock (Chain Chomp Room) (North)", s => Key(s, tr, 3));
            SetE("Turtle Rock (Pokey Room) (North)", s => Key(s, tr, 2));
            SetE("Turtle Rock Entrance to Pokey Room", s => Key(s, tr, 1));
            SetL("Turtle Rock - Big Key Chest", s => Key(s, tr, ItemAt("Turtle Rock - Big Key Chest") switch
            {
                "Small Key (Turtle Rock)" => 0,
                "Big Key (Turtle Rock)" => 4,
                _ => 6,
            }));

            // If TR is only accessible from the middle, the big key must be further restricted to prevent softlock potential
            bool smallKeyShuffle = S["ditems"] >= 2 || S.UniversalKeys, bigKeyShuffle = S["ditems"] == 3;
            if (!canReachFront && !smallKeyShuffle)
            {
                // Must not go in the Big Key Chest - only 1 other chest available and 2+ keys required for all other chests
                Forbid("Turtle Rock - Big Key Chest", "Big Key (Turtle Rock)");
                if (!canReachBigChest)
                {
                    // Must not go in the Chain Chomps chest - only 2 other chests available and 3+ keys required for all other chests
                    Forbid("Turtle Rock - Chain Chomps", "Big Key (Turtle Rock)");
                    Forbid("Turtle Rock - Pokey 2 Key Drop", "Big Key (Turtle Rock)");
                }
                if (Full)
                {
                    if (bigKeyShuffle && canReachBigChest)
                        // Must not go in the dungeon - all 3 available chests (Chomps, Big Chest, Crystaroller) must be keys to access laser bridge, and the big key is required first
                        foreach (var l in new[] { "Turtle Rock - Chain Chomps", "Turtle Rock - Compass Chest", "Turtle Rock - Pokey 1 Key Drop",
                                                  "Turtle Rock - Pokey 2 Key Drop", "Turtle Rock - Roller Room - Left", "Turtle Rock - Roller Room - Right" })
                            Forbid(l, "Big Key (Turtle Rock)");
                    else
                    {
                        // A key is required in the Big Key Chest to prevent a possible softlock.  Place an extra key to ensure 100% locations still works
                        W.LockItem("Turtle Rock - Big Key Chest", "Small Key (Turtle Rock)");
                        W.AllItems.Add("Small Key (Turtle Rock)");
                        W.TossJunkItems++;   // (toss_junk_item: the generator takes a junk item out of the pool)
                    }
                }
            }
        }
        if (!Full)
            AlwaysAllow("Turtle Rock - Big Key Chest", (s, i) => i.Name == "Small Key (Turtle Rock)" && s.CanReach("Turtle Rock (Second Section)"));
    }

    /// <summary>Every item of the seed collected (get_all_state): what the world allows at most.</summary>
    private State AllState()
    {
        var s = new State(W);
        foreach (var name in W.AllItems)
            s.Collect(ItemInfo.Get(name));
        s.Sweep();
        return s;
    }

    // set_bunny_rules: the Moon Pearl wherever Link would be a bunny, unless a way as Link reaches the place.
    private void SetBunnyRules()
    {
        string[] impassableCaves = { "Bumper Cave", "Two Brothers House", "Hookshot Cave", "Skull Woods First Section (Right)",
            "Skull Woods First Section (Left)", "Skull Woods First Section (Top)", "Turtle Rock (Entrance)", "Turtle Rock (Second Section)",
            "Turtle Rock (Big Chest)", "Skull Woods Second Section (Drop)", "Turtle Rock (Eye Bridge)", "Sewers", "Pyramid",
            "Spiral Cave (Top)", "Desert Palace Main (Inner)", "Fairy Ascension Cave (Drop)" };
        var bunnyLocations = new HashSet<string> { "Link's Uncle", "Sahasrahla", "Sick Kid", "Lost Woods Hideout", "Lumberjack Tree",
            "Checkerboard Cave", "Potion Shop", "Spectacle Rock Cave", "Pyramid", "Hype Cave - Generous Guy", "Peg Cave",
            "Bumper Cave Ledge", "Dark Blacksmith Ruins", "Spectacle Rock", "Bombos Tablet", "Ether Tablet", "Purple Chest",
            "Blacksmith", "Missing Smith", "Master Sword Pedestal", "Bottle Merchant", "Sunken Treasure", "Desert Ledge" };

        // (the inverted world: Link is a bunny in the light world)
        bool inverted = S.Inverted;
        bool IsBunny(Region r) => r != null && (inverted ? r.IsLightWorld : r.IsDarkWorld);
        bool IsLink(Region r) => r != null && (inverted ? r.IsDarkWorld : r.IsLightWorld);

        Rule RuleToAdd(Region region)
        {
            if (!IsLink(region))
                return s => s.Has("Moon Pearl");
            // a region of both worlds: the pearl, or a way into it from a region where Link is himself
            var options = new List<Rule> { s => s.Has("Moon Pearl") };
            var seen = new HashSet<Region> { region };
            var queue = new Queue<(Region, List<Rule>)>();
            queue.Enqueue((region, new List<Rule>()));
            while (queue.Count > 0)
            {
                var (current, path) = queue.Dequeue();
                foreach (var entrance in current.Entrances)
                {
                    var from = entrance.Parent;
                    if (!seen.Add(from))
                        continue;
                    var newPath = new List<Rule>(path) { entrance.Rule };
                    if (!IsLink(from))
                        continue;
                    if (IsBunny(from))
                        queue.Enqueue((from, newPath));
                    else
                    {
                        var e = entrance;
                        options.Add(s => s.CanReachExit(e.Name) && newPath.All(r => r(s)));
                    }
                }
            }
            return s => options.Any(o => o(s));
        }

        foreach (var name in impassableCaves)
        {
            var region = W.Region(name);
            if (!IsBunny(region))
                continue;
            var rule = RuleToAdd(region);
            foreach (var e in region.Exits)
                AddRule(e, rule);
        }
        var paradoxShop = W.Region("Light World Death Mountain Shop");
        if (IsBunny(paradoxShop))
            AddRule(paradoxShop.Entrances[0], RuleToAdd(paradoxShop));

        var done = new HashSet<Region>();
        foreach (var entrance in W.Exits.ToList())
        {
            var region = entrance.Target;
            if (!IsBunny(region) || !done.Add(region))
                continue;
            foreach (var location in region.Locations)
                if (!bunnyLocations.Contains(location.Name))
                    AddRule(location, RuleToAdd(region));
        }
    }
}
