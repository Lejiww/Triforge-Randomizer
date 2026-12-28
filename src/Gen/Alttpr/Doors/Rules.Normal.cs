// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Rules
{
    private void GlobalRules()
    {
        AddItemRule(world.Location("Ganon"), item => item.Name == "Triforce");
        Func<State, bool> oldRule = null;   // (the rules below read the last one kept in it, as the original's do)
        if (world.Mode == "standard")
        {
            world.Region("Hyrule Castle Secret Entrance").CanReachPrivate = state => true;
            oldRule = world.Region("Links House").CanReachPrivate;
            world.Region("Links House").CanReachPrivate = state => state.ReachesRegion("Sanctuary") || oldRule(state);
        }
        else
        {
            world.Region("Links House").CanReachPrivate = state => true;
            world.Region("Sanctuary").CanReachPrivate = state => true;
        }
        oldRule = world.Region("Old Man House").CanReachPrivate;
        world.Region("Old Man House").CanReachPrivate = state => state.ReachesLocation("Old Man") || oldRule(state);
        SetRule(world.Entrance("Kings Grave"), state => state.HasBoots());
        SetRule(world.Entrance("Kings Grave Outer Rocks"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Kings Grave Inner Rocks"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Kings Grave Mirror Spot"), state => state.HasPearl() && state.HasMirror());
        SetRule(world.Entrance("Bonk Fairy (Light)"), state => state.HasBoots());
        SetRule(world.Location("Sunken Treasure"), state => state.ReachesRegion("Dam"));
        SetRule(world.Entrance("Bat Cave Drop Ledge"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Lumberjack Tree Tree"), state => state.HasBoots() && state.Has("Beat Agahnim 1"));
        SetRule(world.Entrance("Bonk Rock Cave"), state => state.HasBoots());
        SetRule(world.Entrance("Desert Palace Stairs"), state => state.Has("Book of Mudora"));
        SetRule(world.Entrance("Sanctuary Grave"), state => state.CanLiftRocks());
        SetRule(world.Entrance("20 Rupee Cave"), state => state.CanLiftRocks());
        SetRule(world.Entrance("50 Rupee Cave"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Death Mountain Entrance Rock"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Bumper Cave Entrance Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Flute Spot 1"), state => state.Has("Ocarina"));
        SetRule(world.Entrance("Lake Hylia Central Island Teleporter"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Dark Desert Teleporter"), state => state.Has("Ocarina") && state.CanLiftHeavyRocks());
        SetRule(world.Entrance("East Hyrule Teleporter"), state => state.Has("Hammer") && state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("South Hyrule Teleporter"), state => state.Has("Hammer") && state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Kakariko Teleporter"), state => ((state.Has("Hammer") && state.CanLiftRocks()) || state.CanLiftHeavyRocks())
            && state.HasPearl());
        SetRule(world.Location("Flute Spot"), state => state.Has("Shovel"));
        SetRule(world.Location("Dark Blacksmith Ruins"), state => state.Has("Return Smith"));
        SetRule(world.Location("Purple Chest"), state => state.Has("Pick Up Purple Chest"));
        SetRule(world.Location("Zora's Ledge"), state => state.Has("Flippers"));
        SetRule(world.Entrance("Waterfall of Wishing"), state => state.Has("Flippers"));
        SetRule(world.Location("Frog"), state => state.CanLiftHeavyRocks());
        SetRule(world.Location("Missing Smith"), state => state.Has("Get Frog"));
        SetRule(world.Location("Blacksmith"), state => state.Has("Return Smith"));
        SetRule(world.Location("Magic Bat"), state => state.Has("Magic Powder"));
        SetRule(world.Location("Sick Kid"), state => state.HasBottle());
        SetRule(world.Location("Library"), state => state.HasBoots());
        SetRule(world.Location("Potion Shop"), state => state.Has("Mushroom"));
        SetRule(world.Entrance("Desert Palace Entrance (North) Rocks"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Desert Ledge Return Rocks"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Checkerboard Cave"), state => state.CanLiftRocks());
        SetRule(world.Location("Master Sword Pedestal"), state => state.Has("Red Pendant") && state.Has("Blue Pendant") && state.Has("Green Pendant"));
        SetRule(world.Location("Sahasrahla"), state => state.Has("Green Pendant"));
        SetRule(world.Entrance("Agahnims Tower"), state => state.Has("Cape") || state.HasBeamSword() || state.Has("Beat Agahnim 1"));
        SetRule(world.Entrance("Agahnim 1"), state => state.HasSword() && state.HasKey("Small Key (Agahnims Tower)", 2));
        SetDefeatDungeonBossRule(world.Location("Agahnim 1"));
        SetRule(world.Location("Castle Tower - Room 03"), state => state.CanKillMostThings(8));
        SetRule(world.Location("Castle Tower - Dark Maze"), state => state.CanKillMostThings(8) && state.HasKey("Small Key (Agahnims Tower)"));
        SetRule(world.Entrance("Top of Pyramid"), state => state.Has("Beat Agahnim 1"));
        SetRule(world.Entrance("Old Man Cave Exit (West)"), state => false);
        SetRule(world.Entrance("Broken Bridge (West)"), state => state.Has("Hookshot"));
        SetRule(world.Entrance("Broken Bridge (East)"), state => state.Has("Hookshot"));
        SetRule(world.Entrance("East Death Mountain Teleporter"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Fairy Ascension Rocks"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => state.Has("Mirror"));
        SetRule(world.Entrance("Death Mountain (Top)"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Turtle Rock Teleporter"), state => state.CanLiftHeavyRocks() && state.Has("Hammer"));
        SetRule(world.Location("Ether Tablet"), state => state.Has("Book of Mudora") && state.HasBeamSword());
        SetRule(world.Entrance("East Death Mountain (Top)"), state => state.Has("Hammer"));
        SetRule(world.Location("Catfish"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Northeast Dark World Broken Bridge Pass"), state => state.HasPearl()
            && (state.CanLiftRocks() || state.Has("Hammer") || state.Has("Flippers")));
        SetRule(world.Entrance("East Dark World Broken Bridge Pass"), state => state.HasPearl() && (state.CanLiftRocks() || state.Has("Hammer")));
        SetRule(world.Entrance("South Dark World Bridge"), state => state.Has("Hammer") && state.HasPearl());
        SetRule(world.Entrance("Bonk Fairy (Dark)"), state => state.HasPearl() && state.HasBoots());
        SetRule(world.Entrance("West Dark World Gap"), state => state.HasPearl() && state.Has("Hookshot"));
        SetRule(world.Entrance("Palace of Darkness"), state => state.HasPearl());
        SetRule(world.Entrance("Hyrule Castle Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Hyrule Castle Main Gate"), state => state.HasMirror());
        SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => (state.HasPearl() && state.Has("Flippers")) || state.HasMirror());
        SetRule(world.Location("Bombos Tablet"), state => state.Has("Book of Mudora") && state.HasBeamSword() && state.HasMirror());
        SetRule(world.Entrance("Dark Lake Hylia Drop (South)"), state => state.HasPearl() && state.Has("Flippers"));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Fairy"), state => state.HasPearl());
        SetRule(world.Entrance("Dark Lake Hylia Ledge Spike Cave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.HasPearl() && (state.Has("Hammer") || state.CanLiftRocks()));
        SetRule(world.Entrance("Village of Outcasts Heavy Rock"), state => state.HasPearl() && state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Hype Cave"), state => state.HasPearl());
        SetRule(world.Entrance("Brewery"), state => state.HasPearl());
        SetRule(world.Entrance("Thieves Town"), state => state.HasPearl());
        SetRule(world.Entrance("Skull Woods First Section Hole (North)"), state => state.HasPearl());
        SetRule(world.Entrance("Skull Woods Second Section Hole"), state => state.HasPearl());
        SetRule(world.Entrance("Maze Race Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Cave 45 Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("East Dark World Bridge"), state => state.HasPearl() && state.Has("Hammer"));
        SetRule(world.Entrance("Lake Hylia Island Mirror Spot"), state => state.HasPearl() && state.HasMirror() && state.Has("Flippers"));
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("East Dark World River Pier"), state => state.HasPearl());
        SetRule(world.Entrance("Graveyard Ledge Mirror Spot"), state => state.HasPearl() && state.HasMirror());
        SetRule(world.Entrance("Bumper Cave Entrance Rock"), state => state.HasPearl() && state.CanLiftRocks());
        SetRule(world.Entrance("Bumper Cave Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Bat Cave Drop Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Dark World Hammer Peg Cave"), state => state.HasPearl() && state.Has("Hammer"));
        SetRule(world.Entrance("Village of Outcasts Eastern Rocks"), state => state.HasPearl() && state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Peg Area Rocks"), state => state.HasPearl() && state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Village of Outcasts Pegs"), state => state.HasPearl() && state.Has("Hammer"));
        SetRule(world.Entrance("Grassy Lawn Pegs"), state => state.HasPearl() && state.Has("Hammer"));
        SetRule(world.Entrance("Bumper Cave Exit (Top)"), state => state.Has("Cape"));
        SetRule(world.Entrance("Bumper Cave Exit (Bottom)"), state => state.Has("Cape") || state.Has("Hookshot"));
        SetRule(world.Entrance("Skull Woods Final Section"), state => state.Has("Fire Rod") && state.HasPearl());
        SetRule(world.Entrance("Misery Mire"), state => state.HasPearl() && state.HasSword() && state.HasMiseryMireMedallion());
        SetRule(world.Entrance("Desert Ledge (Northeast) Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Desert Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Desert Palace Stairs Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Desert Palace Entrance (North) Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Spectacle Rock Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Hookshot Cave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("East Death Mountain (Top) Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Mimic Cave Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Spiral Cave Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Fairy Ascension Mirror Spot"), state => state.HasMirror() && state.HasPearl());
        SetRule(world.Entrance("Isolated Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Superbunny Cave Exit (Bottom)"), state => false);
        SetRule(world.Location("Spike Cave"), state => state.Has("Hammer") && state.CanLiftRocks()
            && ((state.Has("Cape") && state.CanExtendMagic(16, true)) || (state.Has("Cane of Byrna")
            && (state.CanExtendMagic(12, true) || (state.HasBoots() || state.HasHearts(4))))));
        SetRule(world.Location("Hookshot Cave - Top Right"), state => state.Has("Hookshot"));
        SetRule(world.Location("Hookshot Cave - Top Left"), state => state.Has("Hookshot"));
        SetRule(world.Location("Hookshot Cave - Bottom Right"), state => state.Has("Hookshot") || state.Has("Pegasus Boots"));
        SetRule(world.Location("Hookshot Cave - Bottom Left"), state => state.Has("Hookshot"));
        SetRule(world.Entrance("Floating Island Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Turtle Rock"), state => state.HasPearl() && state.HasSword() && state.HasTurtleRockMedallion()
            && state.ReachesRegion("Turtle Rock (Top)"));
        SetRule(world.Location("Mimic Cave"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Sewers Door"), state => state.HasKey("Small Key (Escape)"));
        SetRule(world.Entrance("Sewers Back Door"), state => state.HasKey("Small Key (Escape)"));
        SetRule(world.Location("Eastern Palace - Big Chest"), state => state.Has("Big Key (Eastern Palace)"));
        SetRule(world.Location("Eastern Palace - Boss"), state => state.CanShootArrows() && state.Has("Big Key (Eastern Palace)")
            && Bosses.CanDefeat(world.Location("Eastern Palace - Boss").ParentRegion.Dungeon.Boss, state));
        SetRule(world.Location("Eastern Palace - Prize"), state => state.CanShootArrows() && state.Has("Big Key (Eastern Palace)")
            && Bosses.CanDefeat(world.Location("Eastern Palace - Prize").ParentRegion.Dungeon.Boss, state));
        foreach (string location in new[] { "Eastern Palace - Boss", "Eastern Palace - Big Chest" })
            ForbidItem(world.Location(location), "Big Key (Eastern Palace)");
        SetRule(world.Location("Desert Palace - Big Chest"), state => state.Has("Big Key (Desert Palace)"));
        SetRule(world.Location("Desert Palace - Torch"), state => state.HasBoots());
        SetRule(world.Entrance("Desert Palace East Wing"), state => state.HasKey("Small Key (Desert Palace)"));
        SetRule(world.Location("Desert Palace - Prize"), state => state.HasKey("Small Key (Desert Palace)") && state.Has("Big Key (Desert Palace)")
            && state.HasFireSource() && Bosses.CanDefeat(world.Location("Desert Palace - Prize").ParentRegion.Dungeon.Boss, state));
        SetRule(world.Location("Desert Palace - Boss"), state => state.HasKey("Small Key (Desert Palace)") && state.Has("Big Key (Desert Palace)")
            && state.HasFireSource() && Bosses.CanDefeat(world.Location("Desert Palace - Boss").ParentRegion.Dungeon.Boss, state));
        foreach (string location in new[] { "Desert Palace - Boss", "Desert Palace - Big Chest" })
            ForbidItem(world.Location(location), "Big Key (Desert Palace)");
        foreach (string location in new[] { "Desert Palace - Boss", "Desert Palace - Big Key Chest", "Desert Palace - Compass Chest" })
            ForbidItem(world.Location(location), "Small Key (Desert Palace)");
        if (!world.Keysanity)
            AddRule(world.Location("Desert Palace - Prize"), state => world.Region("Desert Palace Main (Outer)").CanReach(state));
        SetRule(world.Entrance("Tower of Hera Small Key Door"), state => state.HasKey("Small Key (Tower of Hera)")
            || Holds("Tower of Hera - Big Key Chest", "Small Key (Tower of Hera)"));
        SetRule(world.Entrance("Tower of Hera Big Key Door"), state => state.Has("Big Key (Tower of Hera)"));
        SetRule(world.Location("Tower of Hera - Big Chest"), state => state.Has("Big Key (Tower of Hera)"));
        SetRule(world.Location("Tower of Hera - Big Key Chest"), state => state.HasFireSource());
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Tower of Hera - Big Key Chest"), (state, item) => item.Name == "Small Key (Tower of Hera)");
        SetDefeatDungeonBossRule(world.Location("Tower of Hera - Boss"));
        SetDefeatDungeonBossRule(world.Location("Tower of Hera - Prize"));
        foreach (string location in new[] { "Tower of Hera - Boss", "Tower of Hera - Big Chest", "Tower of Hera - Compass Chest" })
            ForbidItem(world.Location(location), "Big Key (Tower of Hera)");
        SetRule(world.Entrance("Swamp Palace Moat"), state => state.Has("Flippers") && state.Has("Open Floodgate"));
        AddRule(world.Location("Sunken Treasure"), state => state.Has("Open Floodgate"));
        SetRule(world.Entrance("Swamp Palace Small Key Door"), state => state.HasKey("Small Key (Swamp Palace)"));
        SetRule(world.Entrance("Swamp Palace (Center)"), state => state.Has("Hammer"));
        SetRule(world.Location("Swamp Palace - Big Chest"), state => state.Has("Big Key (Swamp Palace)")
            || Holds("Swamp Palace - Big Chest", "Big Key (Swamp Palace)"));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Swamp Palace - Big Chest"), (state, item) => item.Name == "Big Key (Swamp Palace)");
        SetRule(world.Entrance("Swamp Palace (North)"), state => state.Has("Hookshot"));
        SetDefeatDungeonBossRule(world.Location("Swamp Palace - Boss"));
        SetDefeatDungeonBossRule(world.Location("Swamp Palace - Prize"));
        foreach (string location in new[] { "Swamp Palace - Entrance" })
            ForbidItem(world.Location(location), "Big Key (Swamp Palace)");
        SetRule(world.Entrance("Thieves Town Big Key Door"), state => state.Has("Big Key (Thieves Town)"));
        SetRule(world.Entrance("Blind Fight"), state => state.HasKey("Small Key (Thieves Town)"));
        SetDefeatDungeonBossRule(world.Location("Thieves' Town - Boss"));
        SetDefeatDungeonBossRule(world.Location("Thieves' Town - Prize"));
        SetRule(world.Location("Thieves' Town - Big Chest"), state => (state.HasKey("Small Key (Thieves Town)")
            || Holds("Thieves' Town - Big Chest", "Small Key (Thieves Town)")) && state.Has("Hammer"));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Thieves' Town - Big Chest"), (state, item) => item.Name == "Small Key (Thieves Town)" && state.Has("Hammer"));
        SetRule(world.Location("Thieves' Town - Attic"), state => state.HasKey("Small Key (Thieves Town)"));
        foreach (string location in new[] { "Thieves' Town - Attic", "Thieves' Town - Big Chest", "Thieves' Town - Blind's Cell",
            "Thieves' Town - Boss" })
            ForbidItem(world.Location(location), "Big Key (Thieves Town)");
        foreach (string location in new[] { "Thieves' Town - Attic", "Thieves' Town - Boss" })
            ForbidItem(world.Location(location), "Small Key (Thieves Town)");
        SetRule(world.Entrance("Skull Woods First Section South Door"), state => state.HasKey("Small Key (Skull Woods)"));
        SetRule(world.Entrance("Skull Woods First Section (Right) North Door"), state => state.HasKey("Small Key (Skull Woods)"));
        SetRule(world.Entrance("Skull Woods First Section West Door"), state => state.HasKey("Small Key (Skull Woods)", 2));
        SetRule(world.Entrance("Skull Woods First Section (Left) Door to Exit"), state => state.HasKey("Small Key (Skull Woods)", 2));
        SetRule(world.Location("Skull Woods - Big Chest"), state => state.Has("Big Key (Skull Woods)")
            || Holds("Skull Woods - Big Chest", "Big Key (Skull Woods)"));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Skull Woods - Big Chest"), (state, item) => item.Name == "Big Key (Skull Woods)");
        SetRule(world.Entrance("Skull Woods Torch Room"), state => state.HasKey("Small Key (Skull Woods)", 3) && state.Has("Fire Rod")
            && state.HasSword());
        SetDefeatDungeonBossRule(world.Location("Skull Woods - Boss"));
        SetDefeatDungeonBossRule(world.Location("Skull Woods - Prize"));
        foreach (string location in new[] { "Skull Woods - Boss" })
            ForbidItem(world.Location(location), "Small Key (Skull Woods)");
        SetRule(world.Entrance("Ice Palace Entrance Room"), state => state.CanMeltThings());
        SetRule(world.Location("Ice Palace - Big Chest"), state => state.Has("Big Key (Ice Palace)"));
        SetRule(world.Entrance("Ice Palace (Kholdstare)"), state => state.CanLiftRocks() && state.Has("Hammer") && state.Has("Big Key (Ice Palace)")
            && (state.HasKey("Small Key (Ice Palace)", 2) || (state.Has("Cane of Somaria") && state.HasKey("Small Key (Ice Palace)", 1))));
        SetRule(world.Entrance("Ice Palace (East)"), state => (state.Has("Hookshot") || (ItemInLocations(state, "Big Key (Ice Palace)",
            ["Ice Palace - Spike Room", "Ice Palace - Big Key Chest", "Ice Palace - Map Chest"]) && state.HasKey("Small Key (Ice Palace)"))));
        SetRule(world.Entrance("Ice Palace (East Top)"), state => state.CanLiftRocks() && state.Has("Hammer"));
        SetDefeatDungeonBossRule(world.Location("Ice Palace - Boss"));
        SetDefeatDungeonBossRule(world.Location("Ice Palace - Prize"));
        foreach (string location in new[] { "Ice Palace - Big Chest", "Ice Palace - Boss" })
            ForbidItem(world.Location(location), "Big Key (Ice Palace)");
        SetRule(world.Entrance("Misery Mire Entrance Gap"), state => (state.HasBoots() || state.Has("Hookshot"))
            && (state.HasSword() || state.Has("Fire Rod") || state.Has("Ice Rod") || state.Has("Hammer") || state.Has("Cane of Somaria")
            || state.CanShootArrows()));
        SetRule(world.Location("Misery Mire - Big Chest"), state => state.Has("Big Key (Misery Mire)"));
        SetRule(world.Location("Misery Mire - Spike Chest"), state => state.HasHearts(4) || state.Has("Cane of Byrna") || state.Has("Cape"));
        SetRule(world.Entrance("Misery Mire Big Key Door"), state => state.Has("Big Key (Misery Mire)"));
        SetRule(world.Location("Misery Mire - Map Chest"), state => state.HasKey("Small Key (Misery Mire)", 1) || state.Has("Big Key (Misery Mire)"));
        SetRule(world.Location("Misery Mire - Main Lobby"), state => state.HasKey("Small Key (Misery Mire)", 1) || state.HasKey("Big Key (Misery Mire)"));
        SetRule(world.Entrance("Misery Mire (West)"), state => Holds("Misery Mire - Compass Chest", "Big Key (Misery Mire)")
            || Holds("Misery Mire - Big Key Chest", "Big Key (Misery Mire)") ? state.HasKey("Small Key (Misery Mire)",
            2) : state.HasKey("Small Key (Misery Mire)", 3));
        SetRule(world.Location("Misery Mire - Compass Chest"), state => state.HasFireSource());
        SetRule(world.Location("Misery Mire - Big Key Chest"), state => state.HasFireSource());
        SetRule(world.Entrance("Misery Mire (Vitreous)"), state => state.Has("Cane of Somaria"));
        SetDefeatDungeonBossRule(world.Location("Misery Mire - Boss"));
        SetDefeatDungeonBossRule(world.Location("Misery Mire - Prize"));
        foreach (string location in new[] { "Misery Mire - Big Chest", "Misery Mire - Boss" })
            ForbidItem(world.Location(location), "Big Key (Misery Mire)");
        SetRule(world.Entrance("Turtle Rock Entrance Gap"), state => state.Has("Cane of Somaria"));
        SetRule(world.Entrance("Turtle Rock Entrance Gap Reverse"), state => state.Has("Cane of Somaria"));
        SetRule(world.Location("Turtle Rock - Compass Chest"), state => state.Has("Cane of Somaria"));
        SetRule(world.Location("Turtle Rock - Roller Room - Left"), state => state.Has("Cane of Somaria") && state.Has("Fire Rod"));
        SetRule(world.Location("Turtle Rock - Roller Room - Right"), state => state.Has("Cane of Somaria") && state.Has("Fire Rod"));
        SetRule(world.Location("Turtle Rock - Big Chest"), state => state.Has("Big Key (Turtle Rock)")
            && (state.Has("Cane of Somaria") || state.Has("Hookshot")));
        SetRule(world.Entrance("Turtle Rock (Big Chest) (North)"), state => state.Has("Cane of Somaria") || state.Has("Hookshot"));
        SetRule(world.Entrance("Turtle Rock Big Key Door"), state => state.Has("Big Key (Turtle Rock)"));
        SetRule(world.Entrance("Turtle Rock (Dark Room) (North)"), state => state.Has("Cane of Somaria"));
        SetRule(world.Entrance("Turtle Rock (Dark Room) (South)"), state => state.Has("Cane of Somaria"));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Bottom Left"), state => state.Has("Cane of Byrna") || state.Has("Cape")
            || state.Has("Mirror Shield"));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Bottom Right"), state => state.Has("Cane of Byrna") || state.Has("Cape")
            || state.Has("Mirror Shield"));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Top Left"), state => state.Has("Cane of Byrna") || state.Has("Cape")
            || state.Has("Mirror Shield"));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Top Right"), state => state.Has("Cane of Byrna") || state.Has("Cape")
            || state.Has("Mirror Shield"));
        SetRule(world.Entrance("Turtle Rock (Trinexx)"), state => state.HasKey("Small Key (Turtle Rock)", 4) && state.Has("Big Key (Turtle Rock)")
            && state.Has("Cane of Somaria"));
        SetDefeatDungeonBossRule(world.Location("Turtle Rock - Boss"));
        SetDefeatDungeonBossRule(world.Location("Turtle Rock - Prize"));
        SetRule(world.Entrance("Palace of Darkness Bonk Wall"), state => state.CanShootArrows());
        SetRule(world.Entrance("Palace of Darkness Hammer Peg Drop"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Palace of Darkness Bridge Room"), state => state.HasKey("Small Key (Palace of Darkness)", 1));
        SetRule(world.Entrance("Palace of Darkness Big Key Door"), state => state.HasKey("Small Key (Palace of Darkness)", 6)
            && state.Has("Big Key (Palace of Darkness)") && state.CanShootArrows() && state.Has("Hammer"));
        SetRule(world.Entrance("Palace of Darkness (North)"), state => state.HasKey("Small Key (Palace of Darkness)", 4));
        SetRule(world.Location("Palace of Darkness - Big Chest"), state => state.Has("Big Key (Palace of Darkness)"));
        SetRule(world.Entrance("Palace of Darkness Big Key Chest Staircase"), state => state.HasKey("Small Key (Palace of Darkness)", 6)
            || (Holds("Palace of Darkness - Big Key Chest", "Small Key (Palace of Darkness)")
            && state.HasKey("Small Key (Palace of Darkness)", 3)));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Palace of Darkness - Big Key Chest"), (state, item) => item.Name == "Small Key (Palace of Darkness)"
                && state.HasKey("Small Key (Palace of Darkness)", 5));
        else
            ForbidItem(world.Location("Palace of Darkness - Big Key Chest"), "Small Key (Palace of Darkness)");
        SetRule(world.Entrance("Palace of Darkness Spike Statue Room Door"), state => state.HasKey("Small Key (Palace of Darkness)", 6)
            || (Holds("Palace of Darkness - Harmless Hellway", "Small Key (Palace of Darkness)")
            && state.HasKey("Small Key (Palace of Darkness)", 4)));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Palace of Darkness - Harmless Hellway"), (state, item) => item.Name == "Small Key (Palace of Darkness)"
                && state.HasKey("Small Key (Palace of Darkness)", 5));
        else
            ForbidItem(world.Location("Palace of Darkness - Harmless Hellway"), "Small Key (Palace of Darkness)");
        SetRule(world.Entrance("Palace of Darkness Maze Door"), state => state.HasKey("Small Key (Palace of Darkness)", 6));
        SetDefeatDungeonBossRule(world.Location("Palace of Darkness - Boss"));
        SetDefeatDungeonBossRule(world.Location("Palace of Darkness - Prize"));
        List<string> randomizerRoomChests = ["Ganons Tower - Randomizer Room - Top Left", "Ganons Tower - Randomizer Room - Top Right",
            "Ganons Tower - Randomizer Room - Bottom Left", "Ganons Tower - Randomizer Room - Bottom Right"];
        List<string> compassRoomChests = ["Ganons Tower - Compass Room - Top Left", "Ganons Tower - Compass Room - Top Right",
            "Ganons Tower - Compass Room - Bottom Left", "Ganons Tower - Compass Room - Bottom Right"];
        SetRule(world.Location("Ganons Tower - Bob's Torch"), state => state.HasBoots());
        SetRule(world.Entrance("Ganons Tower (Tile Room)"), state => state.Has("Cane of Somaria"));
        SetRule(world.Entrance("Ganons Tower (Hookshot Room)"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Ganons Tower (Map Room)"), state => state.HasKey("Small Key (Ganons Tower)", 4)
            || (Holds("Ganons Tower - Map Chest", "Big Key (Ganons Tower)", "Small Key (Ganons Tower)")
            && state.HasKey("Small Key (Ganons Tower)", 3)));
        if (world.Accessibility != "locations")
            SetAlwaysAllow(world.Location("Ganons Tower - Map Chest"), (state, item) => item.Name == "Small Key (Ganons Tower)"
                && state.HasKey("Small Key (Ganons Tower)", 3));
        SetRule(world.Entrance("Ganons Tower (Double Switch Room)"), state => state.HasKey("Small Key (Ganons Tower)", 2));
        SetRule(world.Entrance("Ganons Tower (Firesnake Room)"), state => state.HasKey("Small Key (Ganons Tower)", 3));
        SetRule(world.Location("Ganons Tower - Firesnake Room"), state => state.HasKey("Small Key (Ganons Tower)", 3)
            || ((ItemInLocations(state, "Big Key (Ganons Tower)", randomizerRoomChests) || ItemInLocations(state, "Small Key (Ganons Tower)",
            ["Ganons Tower - Firesnake Room"])) && state.HasKey("Small Key (Ganons Tower)", 2)));
        foreach (string location in randomizerRoomChests)
            SetRule(world.Location(location), state => state.HasKey("Small Key (Ganons Tower)", 4)
                || (ItemInLocations(state, "Big Key (Ganons Tower)", randomizerRoomChests) && state.HasKey("Small Key (Ganons Tower)", 3)));
        SetRule(world.Entrance("Ganons Tower (Tile Room) Key Door"), state => state.HasKey("Small Key (Ganons Tower)", 3) && state.Has("Fire Rod"));
        foreach (string location in compassRoomChests)
            SetRule(world.Location(location), state => state.Has("Fire Rod") && (state.HasKey("Small Key (Ganons Tower)", 4)
                || (ItemInLocations(state, "Big Key (Ganons Tower)", compassRoomChests) && state.HasKey("Small Key (Ganons Tower)", 3))));
        SetRule(world.Location("Ganons Tower - Big Chest"), state => state.Has("Big Key (Ganons Tower)"));
        SetRule(world.Location("Ganons Tower - Big Key Room - Left"),
            state => Bosses.CanDefeat(world.Location("Ganons Tower - Big Key Room - Left").ParentRegion.Dungeon.Bosses["bottom"], state));
        SetRule(world.Location("Ganons Tower - Big Key Chest"),
            state => Bosses.CanDefeat(world.Location("Ganons Tower - Big Key Chest").ParentRegion.Dungeon.Bosses["bottom"], state));
        SetRule(world.Location("Ganons Tower - Big Key Room - Right"),
            state => Bosses.CanDefeat(world.Location("Ganons Tower - Big Key Room - Right").ParentRegion.Dungeon.Bosses["bottom"], state));
        SetRule(world.Entrance("Ganons Tower Big Key Door"), state => state.Has("Big Key (Ganons Tower)") && state.CanShootArrows());
        SetRule(world.Entrance("Ganons Tower Torch Rooms"), state => state.HasFireSource()
            && Bosses.CanDefeat(world.Entrance("Ganons Tower Torch Rooms").ParentRegion.Dungeon.Bosses["middle"], state));
        SetRule(world.Location("Ganons Tower - Pre-Moldorm Chest"), state => state.HasKey("Small Key (Ganons Tower)", 3));
        SetRule(world.Entrance("Ganons Tower Moldorm Door"), state => state.HasKey("Small Key (Ganons Tower)", 4));
        SetRule(world.Entrance("Ganons Tower Moldorm Gap"), state => state.Has("Hookshot")
            && Bosses.CanDefeat(world.Entrance("Ganons Tower Moldorm Gap").ParentRegion.Dungeon.Bosses["top"], state));
        SetDefeatDungeonBossRule(world.Location("Agahnim 2"));
        SetRule(world.Entrance("Pyramid Hole"), state => state.Has("Beat Agahnim 2"));
        foreach (string location in new[] { "Ganons Tower - Big Chest", "Ganons Tower - Mini Helmasaur Room - Left",
            "Ganons Tower - Mini Helmasaur Room - Right", "Ganons Tower - Pre-Moldorm Chest", "Ganons Tower - Validation Chest" })
            ForbidItem(world.Location(location), "Big Key (Ganons Tower)");
        SetRule(world.Location("Ganon"), state => state.HasBeamSword() && state.HasFireSource() && state.HasCrystals(world.CrystalsNeededForGanon)
            && (state.Has("Tempered Sword") || state.Has("Golden Sword") || (state.Has("Silver Arrows") && state.CanShootArrows()) || state.Has("Lamp")
            || state.CanExtendMagic(12)) && (world.Goal == "completionist" && world.Accessibility != "locations" ? false : true)
            && (world.Goal == "ganonhunt" && !state.Has("Triforce Piece", world.TreasureHuntCount) ? false : true));
        SetRule(world.Entrance("Ganon Drop"), state => state.HasBeamSword());
        SetRule(world.Entrance("Ganons Tower"), state => false);
        if (world.Swords == "swordless")
            SwordlessRules();
        SetTrockKeyRules();
        SetRule(world.Entrance("Ganons Tower"), state => state.HasCrystals(world.CrystalsNeededForGt));
    }

    private void NoGlitchesRules()
    {
        if (world.Mode != "inverted")
        {
            SetRule(world.Entrance("Zoras River"), state => state.Has("Flippers") || state.CanLiftRocks());
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => state.Has("Flippers"));
            SetRule(world.Entrance("Hobo Bridge"), state => state.Has("Flippers"));
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.HasPearl() && state.Has("Flippers")
                && (state.Has("Hammer") || state.CanLiftRocks()));
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => state.HasPearl() && state.Has("Flippers"));
            AddRule(world.Entrance("East Dark World River Pier"), state => state.Has("Flippers"));
        }
        else
        {
            SetRule(world.Entrance("Zoras River"), state => state.HasPearl() && (state.Has("Flippers") || state.CanLiftRocks()));
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Lake Hylia Island Pier"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Lake Hylia Warp"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Northeast Light World Warp"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Hobo Bridge"), state => state.HasPearl() && state.Has("Flippers"));
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has("Flippers"));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has("Flippers") && (state.Has("Hammer") || state.CanLiftRocks()));
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => state.Has("Flippers"));
            SetRule(world.Entrance("East Dark World Pier"), state => state.Has("Flippers"));
            SetRule(world.Entrance("East Dark World River Pier"), state => state.Has("Flippers"));
        }
        AddRule(world.Entrance("Ganons Tower (Hookshot Room)"), state => state.Has("Hookshot") || state.HasBoots());
        AddRule(world.Entrance("Ganons Tower (Double Switch Room)"), state => state.Has("Hookshot"));
        List<string> dmsRoomChests = ["Ganons Tower - DMs Room - Top Left", "Ganons Tower - DMs Room - Top Right",
            "Ganons Tower - DMs Room - Bottom Left", "Ganons Tower - DMs Room - Bottom Right"];
        foreach (string location in dmsRoomChests)
            AddRule(world.Location(location), state => state.Has("Hookshot"));
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => false);
        SetRule(world.Entrance("Paradox Cave Bomb Jump"), state => false);
        SetRule(world.Entrance("Skull Woods First Section Bomb Jump"), state => false);
        AddLampRequirement(world.Entrance("Misery Mire (Vitreous)"));
        AddLampRequirement(world.Entrance("Turtle Rock (Dark Room) (North)"));
        AddLampRequirement(world.Entrance("Turtle Rock (Dark Room) (South)"));
        AddLampRequirement(world.Entrance("Palace of Darkness Big Key Door"));
        AddLampRequirement(world.Entrance("Palace of Darkness Maze Door"));
        AddLampRequirement(world.Location("Palace of Darkness - Dark Basement - Left"));
        AddLampRequirement(world.Location("Palace of Darkness - Dark Basement - Right"));
        AddLampRequirement(world.Entrance("Agahnim 1"));
        AddLampRequirement(world.Location("Castle Tower - Dark Maze"));
        AddLampRequirement(world.Location("Old Man"));
        AddLampRequirement(world.Entrance("Old Man Cave Exit (East)"));
        AddLampRequirement(world.Entrance("Death Mountain Return Cave Exit (East)"));
        AddLampRequirement(world.Entrance("Death Mountain Return Cave Exit (West)"));
        AddLampRequirement(world.Entrance("Old Man House Front to Back"));
        AddLampRequirement(world.Entrance("Old Man House Back to Front"));
        AddLampRequirement(world.Location("Eastern Palace - Big Key Chest"));
        AddLampRequirement(world.Location("Eastern Palace - Boss"));
        AddLampRequirement(world.Location("Eastern Palace - Prize"));
        if (!world.SewerLightCone)
        {
            AddLampRequirement(world.Location("Sewers - Dark Cross"));
            AddLampRequirement(world.Entrance("Sewers Back Door"));
            AddLampRequirement(world.Entrance("Throne Room"));
        }
    }

    private void OpenRules()
    {
        ForbidItem(world.Location("Hyrule Castle - Boomerang Chest"), "Small Key (Escape)");
        ForbidItem(world.Location("Hyrule Castle - Zelda's Chest"), "Small Key (Escape)");
        SetRule(world.Location("Hyrule Castle - Boomerang Chest"), state => state.HasKey("Small Key (Escape)"));
        SetRule(world.Location("Hyrule Castle - Zelda's Chest"), state => state.HasKey("Small Key (Escape)"));
    }

    private void SwordlessRules()
    {
        SetRule(world.Entrance("Agahnim 1"), state => (state.Has("Hammer") || state.Has("Fire Rod") || state.CanShootArrows()
            || state.Has("Cane of Somaria")) && state.HasKey("Small Key (Agahnims Tower)", 2));
        SetRule(world.Location("Ether Tablet"), state => state.Has("Book of Mudora") && state.Has("Hammer"));
        SetRule(world.Entrance("Skull Woods Torch Room"), state => state.HasKey("Small Key (Skull Woods)", 3) && state.Has("Fire Rod"));
        SetRule(world.Entrance("Ice Palace Entrance Room"), state => state.Has("Fire Rod") || state.Has("Bombos"));
        SetRule(world.Location("Ganon"), state => state.Has("Hammer") && state.HasFireSource() && state.Has("Silver Arrows") && state.CanShootArrows()
            && state.HasCrystals(world.CrystalsNeededForGanon));
        SetRule(world.Entrance("Ganon Drop"), state => state.Has("Hammer"));
        if (world.Mode != "inverted")
        {
            SetRule(world.Entrance("Agahnims Tower"), state => state.Has("Cape") || state.Has("Hammer") || state.Has("Beat Agahnim 1"));
            SetRule(world.Entrance("Turtle Rock"), state => state.HasPearl() && state.HasTurtleRockMedallion()
                && state.ReachesRegion("Turtle Rock (Top)"));
            SetRule(world.Entrance("Misery Mire"), state => state.HasPearl() && state.HasMiseryMireMedallion());
            SetRule(world.Location("Bombos Tablet"), state => state.Has("Book of Mudora") && state.Has("Hammer") && state.HasMirror());
        }
        else
        {
            SetRule(world.Entrance("Turtle Rock"), state => state.HasTurtleRockMedallion() && state.ReachesRegion("Turtle Rock (Top)"));
            SetRule(world.Entrance("Misery Mire"), state => state.HasMiseryMireMedallion());
            SetRule(world.Location("Bombos Tablet"), state => state.Has("Book of Mudora") && state.Has("Hammer"));
        }
    }

    private void StandardRules()
    {
        AddRule(world.Entrance("Sewers Door"), state => state.CanKillMostThings());
        SetRule(world.Entrance("Hyrule Castle Exit (East)"), state => state.ReachesRegion("Sanctuary"));
        SetRule(world.Entrance("Hyrule Castle Exit (West)"), state => state.ReachesRegion("Sanctuary"));
        AddRule(world.Location("Secret Passage"), state => state.CanKillMostThings());
        AddRule(world.Location("Hyrule Castle - Map Chest"), state => state.CanKillMostThings());
        bool UncleItemRule(Item item)
        {
            var copyState = new State(world);
            copyState.Collect(item);
            copyState.SweepForEvents();
            return copyState.ReachesRegion("Sanctuary");
        }
        AddItemRule(world.Location("Link's Uncle"), UncleItemRule);
        SetRule(world.Location("Sewers - Dark Cross"), state => state.CanKillMostThings());
        SetRule(world.Location("Hyrule Castle - Boomerang Chest"), state => state.CanKillMostThings());
        SetRule(world.Location("Hyrule Castle - Zelda's Chest"), state => state.CanKillMostThings());
    }

    private void SetTrockKeyRules()
    {
        if (world.Accessibility == "locations")
        {
            foreach (string location in new[] { "Turtle Rock - Big Key Chest" })
                ForbidItem(world.Location(location), "Small Key (Turtle Rock)");
        }
        foreach (string entrance in new[] { "Turtle Rock Dark Room Staircase", "Turtle Rock (Chain Chomp Room) (North)",
            "Turtle Rock (Chain Chomp Room) (South)", "Turtle Rock Pokey Room" })
            SetRule(world.Entrance(entrance), state => false);
        if (world.Guess != Archipelago.Guess.None)
        {
            SetKnownTrockKeyRules();
            return;
        }
        var allState = world.GetAllState(true);
        var canReachBack = world.CanAccessTrockEyebridge ?? allState.CanReach(world.Region("Turtle Rock (Eye Bridge)"));
        world.CanAccessTrockEyebridge = canReachBack;
        var canReachFront = world.CanAccessTrockFront ?? allState.CanReach(world.Region("Turtle Rock (Entrance)"));
        world.CanAccessTrockFront = canReachFront;
        var canReachBigChest = world.CanAccessTrockBigChest ?? allState.CanReach(world.Region("Turtle Rock (Big Chest)"));
        world.CanAccessTrockBigChest = canReachBigChest;
        var canReachMiddle = world.CanAccessTrockMiddle ?? allState.CanReach(world.Region("Turtle Rock (Second Section)"));
        world.CanAccessTrockMiddle = canReachMiddle;
        SetTrockKeyRules(canReachBack, canReachFront, canReachBigChest, canReachMiddle);
    }

    private int TrBigKeyChestKeysNeeded(State state)
    {
        if (Holds("Turtle Rock - Big Key Chest", "Small Key (Turtle Rock)"))
            return 0;
        if (Holds("Turtle Rock - Big Key Chest", "Big Key (Turtle Rock)"))
            return 2;
        return 4;
    }

    private void SetTrockKeyRules(bool canReachBack, bool canReachFront, bool canReachBigChest, bool canReachMiddle)
    {
        SetRule(world.Entrance("Turtle Rock Dark Room Staircase"), state => state.HasKey("Small Key (Turtle Rock)", 3));
        SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (South)"), state => state.HasKey("Small Key (Turtle Rock)", 4));
        SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (North)"), state => state.HasKey("Small Key (Turtle Rock)", 4));
        SetRule(world.Entrance("Turtle Rock Pokey Room"), state => state.HasKey("Small Key (Turtle Rock)", 4));
        List<string> nonBigKeyLocations = ["Turtle Rock - Big Chest", "Turtle Rock - Boss"];
        if (canReachBack)
        {
            SetRule(world.Location("Turtle Rock - Big Key Chest"), state => state.HasKey("Small Key (Turtle Rock)", 4)
                || Holds("Turtle Rock - Big Key Chest", "Small Key (Turtle Rock)"));
            SetRule(world.Entrance("Turtle Rock Dark Room Staircase"), state => state.HasKey("Small Key (Turtle Rock)", 4));
            if (world.Accessibility != "locations")
                SetAlwaysAllow(world.Location("Turtle Rock - Big Key Chest"), (state, item) => item.Name == "Small Key (Turtle Rock)");
            else
                ForbidItem(world.Location("Turtle Rock - Big Key Chest"), "Small Key (Turtle Rock)");
        }
        else if (canReachFront && canReachMiddle)
        {
            SetRule(world.Location("Turtle Rock - Big Key Chest"), state => state.HasKey("Small Key (Turtle Rock)", TrBigKeyChestKeysNeeded(state)));
            if (world.Accessibility != "locations")
                SetAlwaysAllow(world.Location("Turtle Rock - Big Key Chest"), (state, item) => item.Name == "Small Key (Turtle Rock)");
            else
                ForbidItem(world.Location("Turtle Rock - Big Key Chest"), "Small Key (Turtle Rock)");
            nonBigKeyLocations.AddRange(["Turtle Rock - Crystaroller Room", "Turtle Rock - Eye Bridge - Bottom Left",
                "Turtle Rock - Eye Bridge - Bottom Right", "Turtle Rock - Eye Bridge - Top Left", "Turtle Rock - Eye Bridge - Top Right"]);
        }
        else if (canReachFront)
        {
            SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (North)"), state => state.HasKey("Small Key (Turtle Rock)", 2));
            SetRule(world.Entrance("Turtle Rock Pokey Room"), state => state.HasKey("Small Key (Turtle Rock)", 1));
            SetRule(world.Location("Turtle Rock - Big Key Chest"), state => state.HasKey("Small Key (Turtle Rock)", TrBigKeyChestKeysNeeded(state)));
            if (world.Accessibility != "locations")
                SetAlwaysAllow(world.Location("Turtle Rock - Big Key Chest"), (state, item) => item.Name == "Small Key (Turtle Rock)"
                    && state.HasKey("Small Key (Turtle Rock)", 2));
            else
                ForbidItem(world.Location("Turtle Rock - Big Key Chest"), "Small Key (Turtle Rock)");
            nonBigKeyLocations.AddRange(["Turtle Rock - Crystaroller Room", "Turtle Rock - Eye Bridge - Bottom Left",
                "Turtle Rock - Eye Bridge - Bottom Right", "Turtle Rock - Eye Bridge - Top Left", "Turtle Rock - Eye Bridge - Top Right"]);
        }
        else if (canReachBigChest)
        {
            SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (South)"), state => ItemInLocations(state, "Big Key (Turtle Rock)",
                ["Turtle Rock - Compass Chest", "Turtle Rock - Roller Room - Left",
                "Turtle Rock - Roller Room - Right"]) ? state.HasKey("Small Key (Turtle Rock)", 2) : state.HasKey("Small Key (Turtle Rock)", 4));
            SetRule(world.Location("Turtle Rock - Big Key Chest"), state => state.HasKey("Small Key (Turtle Rock)", 4)
                || Holds("Turtle Rock - Big Key Chest", "Small Key (Turtle Rock)"));
            if (world.Accessibility != "locations")
                SetAlwaysAllow(world.Location("Turtle Rock - Big Key Chest"), (state, item) => item.Name == "Small Key (Turtle Rock)");
            else
                ForbidItem(world.Location("Turtle Rock - Big Key Chest"), "Small Key (Turtle Rock)");
            nonBigKeyLocations.AddRange(["Turtle Rock - Crystaroller Room", "Turtle Rock - Eye Bridge - Bottom Left",
                "Turtle Rock - Eye Bridge - Bottom Right", "Turtle Rock - Eye Bridge - Top Left", "Turtle Rock - Eye Bridge - Top Right"]);
            if (!world.Keysanity)
                nonBigKeyLocations.AddRange(["Turtle Rock - Big Key Chest"]);
        }
        else
        {
            SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (South)"), state => ItemInLocations(state, "Big Key (Turtle Rock)",
                ["Turtle Rock - Compass Chest", "Turtle Rock - Roller Room - Left",
                "Turtle Rock - Roller Room - Right"]) ? state.HasKey("Small Key (Turtle Rock)", 2) : state.HasKey("Small Key (Turtle Rock)", 4));
            SetRule(world.Location("Turtle Rock - Big Key Chest"), state => state.HasKey("Small Key (Turtle Rock)", 4)
                || Holds("Turtle Rock - Big Key Chest", "Small Key (Turtle Rock)"));
            if (world.Accessibility != "locations")
                SetAlwaysAllow(world.Location("Turtle Rock - Big Key Chest"), (state, item) => item.Name == "Small Key (Turtle Rock)");
            nonBigKeyLocations.AddRange(["Turtle Rock - Crystaroller Room", "Turtle Rock - Eye Bridge - Bottom Left",
                "Turtle Rock - Eye Bridge - Bottom Right", "Turtle Rock - Eye Bridge - Top Left", "Turtle Rock - Eye Bridge - Top Right"]);
            if (!world.Keysanity)
                nonBigKeyLocations.AddRange(["Turtle Rock - Big Key Chest", "Turtle Rock - Chain Chomps"]);
        }
        foreach (string location in nonBigKeyLocations)
            ForbidItem(world.Location(location), "Big Key (Turtle Rock)");
        foreach (string location in new[] { "Turtle Rock - Boss" })
            ForbidItem(world.Location(location), "Small Key (Turtle Rock)");
    }

    private void SetBigBombRules()
    {
        var bombshopEntrance = world.Region("Big Bomb Shop").Entrances[0];
        List<string> normalLWEntrances = ["Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy",
            "Chicken House", "Aginahs Cave", "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble",
            "Fortune Teller (Light)", "Snitch Lady (East)", "Snitch Lady (West)", "Bush Covered House", "Tavern (Front)", "Light World Bomb Hut",
            "Kakariko Shop", "Mini Moldorm Cave", "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave",
            "Library", "Potion Shop", "Waterfall of Wishing", "Dam", "Lumberjack House", "Lake Hylia Fortune Teller", "Eastern Palace",
            "Kakariko Gamble Game", "Kakariko Well Cave", "Bat Cave Cave", "Elder House (East)", "Elder House (West)", "North Fairy Cave",
            "Lost Woods Hideout Stump", "Lumberjack Tree Cave", "Two Brothers House (East)", "Sanctuary", "Hyrule Castle Entrance (South)",
            "Hyrule Castle Secret Entrance Stairs"];
        List<string> lwWalkableEntrances = ["Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint",
            "Red Shield Shop", "Mire Shed", "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire"];
        List<string> northernDWEntrances = ["Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Dark Sanctuary Hint",
            "Fortune Teller (Dark)", "Dark World Shop", "Dark World Lumberjack Shop", "Thieves Town", "Skull Woods First Section Door",
            "Skull Woods Second Section Door (East)"];
        List<string> southernDWEntrances = ["Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Big Bomb Shop", "Dark Lake Hylia Shop", "Swamp Palace"];
        List<string> isolatedDWEntrances = ["Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy", "Mimic Cave",
            "Skull Woods Second Section Door (West)", "Skull Woods Final Section", "Ice Palace", "Turtle Rock", "Dark Death Mountain Ledge (West)",
            "Dark Death Mountain Ledge (East)", "Bumper Cave (Top)", "Superbunny Cave (Top)", "Superbunny Cave (Bottom)", "Hookshot Cave",
            "Ganons Tower", "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance"];
        List<string> isolatedLWEntrances = ["Capacity Upgrade", "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)",
            "Fairy Ascension Cave (Top)", "Spiral Cave", "Desert Palace Entrance (East)"];
        List<string> westLWDMEntrances = ["Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)",
            "Spectacle Rock Cave Peak", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)"];
        List<string> eastLWDMEntrances = ["Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)"];
        List<string> mirrorFromSDWEntrances = ["Two Brothers House (West)", "Cave 45"];
        List<string> castleLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Agahnims Tower"];
        List<string> desertMirrorableLedgeEntrances = ["Desert Palace Entrance (West)", "Desert Palace Entrance (North)",
            "Desert Palace Entrance (South)", "Checkerboard Cave"];
        SetRule(world.Entrance("Pyramid Fairy"), state => state.ReachesRegion("East Dark World") && state.ReachesRegion("Big Bomb Shop")
            && state.Has("Crystal 5") && state.Has("Crystal 6"));
        bool CrossPegBridge(State state)
        {
            return state.Has("Hammer") && state.HasPearl();
        }
        bool SouthernTeleporter(State state)
        {
            return state.CanLiftRocks() && CrossPegBridge(state);
        }
        bool BasicRoutes(State state)
        {
            return SouthernTeleporter(state) || state.ReachesEntrance("Top of Pyramid");
        }
        if (normalLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => BasicRoutes(state) || state.HasMirror());
        else if (lwWalkableEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror() && BasicRoutes(state));
        else if (northernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.CanLiftHeavyRocks() && CrossPegBridge(state))
                || (state.HasMirror() && BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Bumper Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.CanLiftHeavyRocks() && CrossPegBridge(state))
                || ((state.CanLiftRocks() || state.Has("Ocarina")) && state.HasMirror() && BasicRoutes(state)));
        else if (southernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => CrossPegBridge(state) || (state.HasMirror() && state.ReachesEntrance("Top of Pyramid")));
        else if (isolatedDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror() && state.Has("Ocarina") && BasicRoutes(state));
        else if (isolatedLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Ocarina") && BasicRoutes(state));
        else if (westLWDMEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Ocarina") && (state.HasMirror() || BasicRoutes(state)));
        else if (eastLWDMEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Ocarina") && ((state.HasMirror() && state.Has("Hookshot"))
                || BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Fairy Ascension Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Ocarina") && ((state.HasMirror() && state.Has("Hookshot")
                && state.CanLiftHeavyRocks()) || BasicRoutes(state)));
        else if (castleLedgeEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror() || (state.Has("Ocarina") && BasicRoutes(state)));
        else if (desertMirrorableLedgeEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => ((state.ReachesRegion("Dark Desert") && state.HasMirror()) || state.Has("Ocarina"))
                && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Old Man Cave (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has("Ocarina") || state.CanLiftRocks()) && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Graveyard Cave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has("Ocarina") || (state.ReachesRegion("West Dark World") && state.HasPearl()
                && state.HasMirror())) && BasicRoutes(state));
        else if (mirrorFromSDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has("Ocarina") || (state.ReachesRegion("South Dark World") && state.HasMirror()))
                && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Dark World Potion Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.HasPearl() && (state.Has("Hammer") || state.CanLiftRocks()))
                || (state.HasMirror() && BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Kings Grave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.CanLiftHeavyRocks() && state.HasMirror())
                || ((state.CanLiftHeavyRocks() || state.Has("Ocarina") || (state.ReachesRegion("West Dark World") && state.HasPearl()
                && state.HasMirror())) && BasicRoutes(state)));
    }
}
