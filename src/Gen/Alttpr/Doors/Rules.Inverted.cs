// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Rules
{
    private void InvertedRules()
    {
        AddItemRule(world.Location("Ganon"), item => item.Name == "Triforce");
        world.Region("Inverted Links House").CanReachPrivate = state => true;
        world.Region("Inverted Links House").Entrances[0].Reached = state => true;
        world.Region("Inverted Dark Sanctuary").Entrances[0].ParentRegion.CanReachPrivate = state => true;
        var oldRuleOldMan = world.Region("Old Man House").CanReachPrivate;
        world.Region("Old Man House").CanReachPrivate = state => state.ReachesLocation("Old Man") || oldRuleOldMan(state);
        var oldRuleCastleLedge = world.Region("Hyrule Castle Ledge").CanReachPrivate;
        world.Region("Hyrule Castle Ledge").CanReachPrivate = state => (state.HasMirror() && state.Has("Beat Agahnim 1") && state.CanReachLightWorld())
            || oldRuleCastleLedge(state);
        SetRule(world.Entrance("Ice Rod Cave"), state => state.HasPearl());
        SetRule(world.Location("Maze Race"), state => state.HasPearl());
        SetRule(world.Entrance("Mini Moldorm Cave"), state => state.HasPearl());
        SetRule(world.Entrance("Light Hype Fairy"), state => state.HasPearl());
        SetRule(world.Entrance("Potion Shop Pier"), state => state.Has("Flippers") && state.HasPearl());
        SetRule(world.Entrance("Light World Pier"), state => state.Has("Flippers") && state.HasPearl());
        SetRule(world.Entrance("Kings Grave"), state => state.HasBoots() && state.CanLiftHeavyRocks() && state.HasPearl());
        SetRule(world.Entrance("Kings Grave Outer Rocks"), state => state.CanLiftHeavyRocks() && state.HasPearl());
        SetRule(world.Entrance("Kings Grave Inner Rocks"), state => state.CanLiftHeavyRocks() && state.HasPearl());
        SetRule(world.Entrance("Potion Shop Inner Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Potion Shop Outer Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Potion Shop Outer Rock"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Potion Shop Inner Rock"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Graveyard Cave Inner Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Graveyard Cave Outer Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Secret Passage Inner Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Secret Passage Outer Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Bonk Fairy (Light)"), state => state.HasBoots() && state.HasPearl());
        AddRule(world.Location("Sunken Treasure"), state => state.ReachesRegion("Light World") && state.Has("Open Floodgate"));
        SetRule(world.Entrance("Bat Cave Drop Ledge"), state => state.Has("Hammer") && state.HasPearl());
        SetRule(world.Entrance("Lumberjack Tree Tree"), state => state.HasBoots() && state.HasPearl() && state.Has("Beat Agahnim 1"));
        SetRule(world.Entrance("Bonk Rock Cave"), state => state.HasBoots() && state.HasPearl());
        SetRule(world.Entrance("Desert Palace Stairs"), state => state.Has("Book of Mudora"));
        SetRule(world.Entrance("Sanctuary Grave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("20 Rupee Cave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("50 Rupee Cave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Death Mountain Entrance Rock"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Bumper Cave Entrance Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Dark Lake Hylia Central Island Teleporter"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Dark Desert Teleporter"), state => state.CanFlute() && state.CanLiftHeavyRocks());
        SetRule(world.Entrance("East Dark World Teleporter"), state => state.Has("Hammer") && state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("South Dark World Teleporter"), state => state.Has("Hammer") && state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("West Dark World Teleporter"), state => ((state.Has("Hammer") && state.CanLiftRocks()) || state.CanLiftHeavyRocks())
            && state.HasPearl());
        SetRule(world.Location("Flute Spot"), state => state.Has("Shovel") && state.HasPearl());
        SetRule(world.Location("Dark Blacksmith Ruins"), state => state.Has("Return Smith"));
        SetRule(world.Location("Purple Chest"), state => state.Has("Pick Up Purple Chest"));
        SetRule(world.Location("Zora's Ledge"), state => state.Has("Flippers") && state.HasPearl());
        SetRule(world.Entrance("Waterfall of Wishing"), state => state.Has("Flippers") && state.HasPearl());
        SetRule(world.Location("Frog"), state => (state.CanLiftHeavyRocks() && (state.HasPearl() || state.Has("Beat Agahnim 1")))
            || (state.ReachesRegion("Light World") && state.HasMirror()));
        SetRule(world.Location("Missing Smith"), state => state.Has("Get Frog") && state.ReachesRegion("Blacksmiths Hut"));
        SetRule(world.Location("Blacksmith"), state => state.Has("Return Smith"));
        SetRule(world.Location("Magic Bat"), state => state.Has("Magic Powder") && state.HasPearl());
        SetRule(world.Location("Sick Kid"), state => state.HasBottle());
        SetRule(world.Location("Mushroom"), state => state.HasPearl());
        SetRule(world.Entrance("Bush Covered Lawn Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Bush Covered Lawn Inner Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Bush Covered Lawn Outer Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Bomb Hut Inner Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("Bomb Hut Outer Bushes"), state => state.HasPearl());
        SetRule(world.Entrance("North Fairy Cave Drop"), state => state.HasPearl());
        SetRule(world.Entrance("Lost Woods Hideout Drop"), state => state.HasPearl());
        SetRule(world.Location("Library"), state => state.HasBoots());
        SetRule(world.Location("Potion Shop"), state => state.Has("Mushroom") && state.ReachesRegion("Potion Shop Area"));
        SetRule(world.Entrance("Desert Palace Entrance (North) Rocks"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Desert Ledge Return Rocks"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Entrance("Checkerboard Cave"), state => state.CanLiftRocks() && state.HasPearl());
        SetRule(world.Location("Master Sword Pedestal"), state => state.Has("Red Pendant") && state.Has("Blue Pendant") && state.Has("Green Pendant"));
        SetRule(world.Location("Sahasrahla"), state => state.Has("Green Pendant"));
        SetRule(world.Entrance("Agahnim 1"), state => state.HasSword() && state.HasKey("Small Key (Agahnims Tower)", 2));
        SetDefeatDungeonBossRule(world.Location("Agahnim 1"));
        SetRule(world.Location("Castle Tower - Dark Maze"), state => state.HasKey("Small Key (Agahnims Tower)"));
        SetRule(world.Entrance("Hyrule Castle Secret Entrance Drop"), state => state.HasPearl());
        SetRule(world.Entrance("Old Man Cave Exit (West)"), state => false);
        SetRule(world.Entrance("Broken Bridge (West)"), state => state.Has("Hookshot") && state.HasPearl());
        SetRule(world.Entrance("Broken Bridge (East)"), state => state.Has("Hookshot") && state.HasPearl());
        SetRule(world.Entrance("Dark Death Mountain Teleporter (East Bottom)"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Fairy Ascension Rocks"), state => state.CanLiftHeavyRocks() && state.HasPearl());
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => state.Has("Mirror"));
        SetRule(world.Entrance("Death Mountain (Top)"), state => state.Has("Hammer") && state.HasPearl());
        SetRule(world.Entrance("Dark Death Mountain Teleporter (East)"), state => state.CanLiftHeavyRocks() && state.Has("Hammer") && state.HasPearl());
        SetRule(world.Location("Ether Tablet"), state => state.Has("Book of Mudora") && state.HasBeamSword());
        SetRule(world.Entrance("East Death Mountain (Top)"), state => state.Has("Hammer") && state.HasPearl());
        SetRule(world.Location("Catfish"), state => state.CanLiftRocks() || (state.Has("Flippers") && state.HasMirror() && state.HasPearl()
            && state.ReachesRegion("Light World")));
        SetRule(world.Entrance("Northeast Dark World Broken Bridge Pass"), state => state.CanLiftRocks() || state.Has("Hammer") || state.Has("Flippers"));
        SetRule(world.Entrance("East Dark World Broken Bridge Pass"), state => state.CanLiftRocks() || state.Has("Hammer"));
        SetRule(world.Entrance("South Dark World Bridge"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Bonk Fairy (Dark)"), state => state.HasBoots());
        SetRule(world.Entrance("West Dark World Gap"), state => state.Has("Hookshot"));
        SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has("Flippers"));
        SetRule(world.Location("Bombos Tablet"), state => state.Has("Book of Mudora") && state.HasBeamSword());
        SetRule(world.Entrance("Dark Lake Hylia Drop (South)"), state => state.Has("Flippers"));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Pier"), state => state.Has("Flippers"));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Spike Cave"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has("Flippers") && (state.Has("Hammer") || state.CanLiftRocks()));
        SetRule(world.Entrance("Village of Outcasts Heavy Rock"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("East Dark World Bridge"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Bumper Cave Entrance Rock"), state => state.CanLiftRocks());
        SetRule(world.Entrance("Bumper Cave Ledge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Hammer Peg Area Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Dark World Hammer Peg Cave"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Village of Outcasts Eastern Rocks"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Peg Area Rocks"), state => state.CanLiftHeavyRocks());
        SetRule(world.Entrance("Village of Outcasts Pegs"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Grassy Lawn Pegs"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Bumper Cave Exit (Top)"), state => state.Has("Cape"));
        SetRule(world.Entrance("Bumper Cave Exit (Bottom)"), state => state.Has("Cape") || state.Has("Hookshot"));
        SetRule(world.Entrance("Skull Woods Final Section"), state => state.Has("Fire Rod"));
        SetRule(world.Entrance("Misery Mire"), state => state.HasSword() && state.HasMiseryMireMedallion());
        SetRule(world.Entrance("Hookshot Cave"), state => state.CanLiftRocks());
        SetRule(world.Entrance("East Death Mountain Mirror Spot (Top)"), state => state.HasMirror());
        SetRule(world.Entrance("Death Mountain (Top) Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("East Death Mountain Mirror Spot (Bottom)"), state => state.HasMirror());
        SetRule(world.Entrance("Dark Death Mountain Ledge Mirror Spot (East)"), state => state.HasMirror());
        SetRule(world.Entrance("Dark Death Mountain Ledge Mirror Spot (West)"), state => state.HasMirror());
        SetRule(world.Entrance("Laser Bridge Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Superbunny Cave Exit (Bottom)"), state => false);
        SetRule(world.Entrance("Waterfall Stoop"), state => state.Has("Flippers"));
        SetRule(world.Entrance("Northeast Light World"), state => state.Has("Flippers"));
        SetRule(world.Location("Spike Cave"), state => state.Has("Hammer") && state.CanLiftRocks()
            && ((state.Has("Cape") && state.CanExtendMagic(16, true)) || (state.Has("Cane of Byrna")
            && (state.CanExtendMagic(12, true) || (state.HasBoots() || state.HasHearts(4))))));
        SetRule(world.Location("Hookshot Cave - Top Right"), state => state.Has("Hookshot"));
        SetRule(world.Location("Hookshot Cave - Top Left"), state => state.Has("Hookshot"));
        SetRule(world.Location("Hookshot Cave - Bottom Right"), state => state.Has("Hookshot") || state.Has("Pegasus Boots"));
        SetRule(world.Location("Hookshot Cave - Bottom Left"), state => state.Has("Hookshot"));
        SetRule(world.Entrance("Floating Island Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Turtle Rock"), state => state.HasSword() && state.HasTurtleRockMedallion() && state.ReachesRegion("Turtle Rock (Top)"));
        SetRule(world.Location("Mimic Cave"), state => state.Has("Hammer"));
        SetRule(world.Entrance("Post Aga Teleporter"), state => state.Has("Beat Agahnim 1"));
        SetRule(world.Entrance("Mire Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Desert Palace Stairs Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Death Mountain Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("East Dark World Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("West Dark World Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("South Dark World Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Northeast Dark World Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Potion Shop Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Shopping Mall Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Maze Race Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Desert Palace North Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Death Mountain (Top) Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Graveyard Cave Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Bomb Hut Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("Skull Woods Mirror Spot"), state => state.HasMirror());
        SetRule(world.Entrance("DDM Flute"), state => state.CanFlute());
        SetRule(world.Entrance("NEDW Flute"), state => state.CanFlute());
        SetRule(world.Entrance("WDW Flute"), state => state.CanFlute());
        SetRule(world.Entrance("SDW Flute"), state => state.CanFlute());
        SetRule(world.Entrance("EDW Flute"), state => state.CanFlute());
        SetRule(world.Entrance("DLHL Flute"), state => state.CanFlute());
        SetRule(world.Entrance("DD Flute"), state => state.CanFlute());
        SetRule(world.Entrance("EDDM Flute"), state => state.CanFlute());
        SetRule(world.Entrance("Dark Grassy Lawn Flute"), state => state.CanFlute());
        SetRule(world.Entrance("Hammer Peg Area Flute"), state => state.CanFlute());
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
        SetRule(world.Location("Misery Mire - Main Lobby"), state => state.HasKey("Small Key (Misery Mire)", 2) || state.HasKey("Big Key (Misery Mire)"));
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
            || (ItemInLocations(state, "Big Key (Ganons Tower)", randomizerRoomChests) && state.HasKey("Small Key (Ganons Tower)", 2)));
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
        SetRule(world.Entrance("Inverted Pyramid Hole"), state => state.Has("Beat Agahnim 2"));
        foreach (string location in new[] { "Ganons Tower - Big Chest", "Ganons Tower - Mini Helmasaur Room - Left",
            "Ganons Tower - Mini Helmasaur Room - Right", "Ganons Tower - Pre-Moldorm Chest", "Ganons Tower - Validation Chest" })
            ForbidItem(world.Location(location), "Big Key (Ganons Tower)");
        SetRule(world.Location("Ganon"), state => state.HasBeamSword() && state.HasFireSource() && state.HasCrystals(world.CrystalsNeededForGanon)
            && (state.Has("Tempered Sword") || state.Has("Golden Sword") || (state.Has("Silver Arrows") && state.CanShootArrows()) || state.Has("Lamp")
            || state.CanExtendMagic(12)) && (world.Goal == "completionist" && world.Accessibility != "locations" ? false : true)
            && (world.Goal == "ganonhunt" && !state.Has("Triforce Piece", world.TreasureHuntCount) ? false : true));
        SetRule(world.Entrance("Ganon Drop"), state => state.HasBeamSword());
        SetRule(world.Entrance("Inverted Ganons Tower"), state => false);
        if (world.Swords == "swordless")
            SwordlessRules();
        SetTrockKeyRules();
        SetRule(world.Entrance("Inverted Ganons Tower"), state => state.HasCrystals(world.CrystalsNeededForGt));
    }

    private void SetInvertedBigBombRules()
    {
        var bombshopEntrance = world.Region("Inverted Big Bomb Shop").Entrances[0];
        List<string> normalLWEntrances = ["Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy",
            "Chicken House", "Aginahs Cave", "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble",
            "Fortune Teller (Light)", "Snitch Lady (East)", "Snitch Lady (West)", "Tavern (Front)", "Kakariko Shop", "Mini Moldorm Cave",
            "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave", "Library", "Potion Shop", "Dam",
            "Lumberjack House", "Lake Hylia Fortune Teller", "Eastern Palace", "Kakariko Gamble Game", "Kakariko Well Cave", "Bat Cave Cave",
            "Elder House (East)", "Elder House (West)", "North Fairy Cave", "Lost Woods Hideout Stump", "Lumberjack Tree Cave",
            "Two Brothers House (East)", "Sanctuary", "Hyrule Castle Entrance (South)", "Hyrule Castle Secret Entrance Stairs",
            "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower", "Cave 45", "Checkerboard Cave",
            "Inverted Big Bomb Shop"];
        List<string> isolatedLWEntrances = ["Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)",
            "Spectacle Rock Cave Peak", "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)", "Fairy Ascension Cave (Top)",
            "Spiral Cave", "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)", "Mimic Cave",
            "Fairy Ascension Cave (Bottom)", "Desert Palace Entrance (West)", "Desert Palace Entrance (North)", "Desert Palace Entrance (South)"];
        List<string> easternDWEntrances = ["Palace of Darkness", "Palace of Darkness Hint", "Dark Lake Hylia Fairy", "East Dark World Hint"];
        List<string> northernDWEntrances = ["Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Inverted Dark Sanctuary",
            "Fortune Teller (Dark)", "Dark World Lumberjack Shop", "Thieves Town", "Skull Woods First Section Door",
            "Skull Woods Second Section Door (East)"];
        List<string> southernDWEntrances = ["Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Inverted Links House", "Dark Lake Hylia Shop",
            "Swamp Palace"];
        List<string> isolatedDWEntrances = ["Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy",
            "Skull Woods Second Section Door (West)", "Skull Woods Final Section", "Turtle Rock", "Dark Death Mountain Ledge (West)",
            "Dark Death Mountain Ledge (East)", "Bumper Cave (Top)", "Superbunny Cave (Top)", "Superbunny Cave (Bottom)", "Hookshot Cave",
            "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance", "Inverted Agahnims Tower"];
        List<string> lwWalkableEntrances = ["Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint", "Mire Shed",
            "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire", "Red Shield Shop"];
        List<string> lwBushEntrances = ["Bush Covered House", "Light World Bomb Hut", "Graveyard Cave"];
        List<string> lwInaccessibleEntrances = ["Desert Palace Entrance (East)", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)"];
        SetRule(world.Entrance("Pyramid Fairy"), state => state.ReachesRegion("East Dark World") && state.ReachesRegion("Inverted Big Bomb Shop")
            && state.Has("Crystal 5") && state.Has("Crystal 6"));
        if (easternDWEntrances.Contains(bombshopEntrance.Name))
        {
            // (one walks to the pyramid from there: nothing more is asked)
        }
        else if (normalLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror());
        else if (isolatedLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.CanFlute() && state.HasMirror());
        else if (northernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => true);
        else if (southernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Hammer") || state.CanFlute()
                || (state.HasMirror() && state.ReachesRegion("Light World")));
        else if (isolatedDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.CanFlute());
        else if (lwWalkableEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.CanFlute() || (state.HasMirror() && state.ReachesRegion("Light World")));
        else if (lwBushEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror() && (state.CanFlute() || state.HasPearl()
                || (state.CanLiftHeavyRocks() && state.Has("Hammer"))));
        else if (bombshopEntrance.Name == "Dark World Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => true);
        else if (bombshopEntrance.Name == "Bumper Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => true);
        else if (bombshopEntrance.Name == "Old Man Cave (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.HasMirror() && ((state.CanLiftHeavyRocks() && state.Has("Hammer"))
                || (state.CanLiftRocks() && state.HasPearl()) || state.CanFlute()));
        else if (bombshopEntrance.Name == "Dark World Potion Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.CanFlute() || state.Has("Hammer") || state.CanLiftRocks());
        else if (bombshopEntrance.Name == "Kings Grave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.CanFlute() || (state.HasPearl() && state.CanLiftHeavyRocks())) && state.HasMirror());
        else if (bombshopEntrance.Name == "Two Brothers House (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.CanFlute() || state.Has("Hammer") || state.Has("Beat Agahnim 1"))
                && state.HasMirror());
        else if (bombshopEntrance.Name == "Waterfall of Wishing")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Flippers") && state.HasPearl() && state.HasMirror());
        else if (bombshopEntrance.Name == "Ice Palace")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has("Flippers") || state.CanFlute());
        else if (bombshopEntrance.Name == "Capacity Upgrade")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has("Flippers") || state.CanFlute()) && state.HasMirror());
        else if (lwInaccessibleEntrances.Contains(bombshopEntrance.Name))
            throw new Gen.FillException($"No valid path to open Pyramid Fairy. (Could not route from {bombshopEntrance.Name})");
        else if (bombshopEntrance.Name == "Pyramid Fairy")
            SetRule(world.Entrance("Pyramid Fairy"), state => false);
        else if (world.Guess == Archipelago.Guess.None)   // (otherwise nobody has seen yet which door leads to it)
            throw new Gen.FillException($"No logic found for routing from {bombshopEntrance.Name} to the pyramid.");
    }
}
