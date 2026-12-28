// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal sealed partial class Rules
{
    private void GlobalRules()
    {
        SetRule(world.Location("Sunken Treasure"), state => state.Has(player, Thing.OpenFloodgate));
        SetRule(world.Location("Dark Blacksmith Ruins"), state => state.Has(player, Thing.ReturnSmith));
        SetRule(world.Location("Purple Chest"), state => state.Has(player, Thing.PickUpPurpleChest));
        SetRule(world.Location("Ether Tablet"), state => CanRetrieveTablet(state));
        SetRule(world.Location("Master Sword Pedestal"), state => state.Has(player, Thing.RedPendant) && state.Has(player, Thing.BluePendant)
            && state.Has(player, Thing.GreenPendant));
        SetRule(world.Location("Missing Smith"), state => state.Has(player, Thing.GetFrog) && ReachesRegion(state, "Blacksmiths Hut"));
        SetRule(world.Location("Blacksmith"), state => state.Has(player, Thing.ReturnSmith));
        SetRule(world.Location("Magic Bat"), state => state.Has(player, Thing.MagicPowder));
        SetRule(world.Location("Sick Kid"), state => HasBottle(state));
        SetRule(world.Location("Library"), state => state.Has(player, Thing.PegasusBoots));
        if (Options.EnemyShuffle)
            SetRule(world.Location("Mimic Cave"), state => state.Has(player, Thing.Hammer) && CanKillMostThings(state, 4));
        else
            SetRule(world.Location("Mimic Cave"), state => state.Has(player, Thing.Hammer) && ((Options.EnemyHealth is "easy" or "default"
                && CanUseBombs(state, 4)) || CanShootArrows(state) || state.Has(player, Thing.CaneOfSomaria) || HasBeamSword(state)));
        SetRule(world.Location("Sahasrahla"), state => state.Has(player, Thing.GreenPendant));
        SetRule(world.Location("Aginah's Cave"), state => CanUseBombs(state));
        SetRule(world.Location("Blind's Hideout - Top"), state => CanUseBombs(state));
        SetRule(world.Location("Chicken House"), state => CanUseBombs(state));
        SetRule(world.Location("Kakariko Well - Top"), state => CanUseBombs(state));
        SetRule(world.Location("Graveyard Cave"), state => CanUseBombs(state));
        SetRule(world.Location("Sahasrahla's Hut - Left"), state => CanBombOrBonk(state));
        SetRule(world.Location("Sahasrahla's Hut - Middle"), state => CanBombOrBonk(state));
        SetRule(world.Location("Sahasrahla's Hut - Right"), state => CanBombOrBonk(state));
        SetRule(world.Location("Paradox Cave Lower - Left"), state => CanUseBombs(state) || HasBeamSword(state) || CanShootArrows(state)
            || state.HasAny(player, Thing.FireRod, Thing.CaneOfSomaria));
        SetRule(world.Location("Paradox Cave Lower - Right"), state => CanUseBombs(state) || HasBeamSword(state) || CanShootArrows(state)
            || state.HasAny(player, Thing.FireRod, Thing.CaneOfSomaria));
        SetRule(world.Location("Paradox Cave Lower - Far Right"), state => CanUseBombs(state) || HasBeamSword(state) || CanShootArrows(state)
            || state.HasAny(player, Thing.FireRod, Thing.CaneOfSomaria));
        SetRule(world.Location("Paradox Cave Lower - Middle"), state => CanUseBombs(state) || HasBeamSword(state) || CanShootArrows(state)
            || state.HasAny(player, Thing.FireRod, Thing.CaneOfSomaria));
        SetRule(world.Location("Paradox Cave Lower - Far Left"), state => CanUseBombs(state) || HasBeamSword(state) || CanShootArrows(state)
            || state.HasAny(player, Thing.FireRod, Thing.CaneOfSomaria));
        SetRule(world.Location("Paradox Cave Upper - Left"), state => CanUseBombs(state));
        SetRule(world.Location("Paradox Cave Upper - Right"), state => CanUseBombs(state));
        SetRule(world.Location("Mini Moldorm Cave - Far Left"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Mini Moldorm Cave - Left"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Mini Moldorm Cave - Far Right"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Mini Moldorm Cave - Right"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Mini Moldorm Cave - Generous Guy"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Hype Cave - Bottom"), state => CanUseBombs(state));
        SetRule(world.Location("Hype Cave - Middle Left"), state => CanUseBombs(state));
        SetRule(world.Location("Hype Cave - Middle Right"), state => CanUseBombs(state));
        SetRule(world.Location("Hype Cave - Top"), state => CanUseBombs(state));
        SetRule(world.Entrance("Light World Death Mountain Shop"), state => CanUseBombs(state));
        SetRule(world.Entrance("Two Brothers House Exit (West)"), state => CanBombOrBonk(state));
        SetRule(world.Entrance("Two Brothers House Exit (East)"), state => CanBombOrBonk(state));
        SetRule(world.Location("Spike Cave"), state => state.Has(player, Thing.Hammer) && CanLiftRocks(state)
            && ((state.Has(player, Thing.Cape) && CanExtendMagic(state, 16, true)) || (state.Has(player, Thing.CaneOfByrna)
            && (CanExtendMagic(state, 12, true) || (world.CanTakeDamage && (state.Has(player, Thing.PegasusBoots) || HasHearts(state, 4)))))));
        SetRule(world.Entrance("Hookshot Cave Bomb Wall (North)"), state => CanUseBombs(state));
        SetRule(world.Entrance("Hookshot Cave Bomb Wall (South)"), state => CanUseBombs(state));
        SetRule(world.Location("Hookshot Cave - Top Right"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Location("Hookshot Cave - Top Left"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Location("Hookshot Cave - Bottom Right"), state => state.Has(player, Thing.Hookshot) || state.Has(player, Thing.PegasusBoots));
        SetRule(world.Location("Hookshot Cave - Bottom Left"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Location("Hyrule Castle - Map Guard Key Drop"), state => CanKillMostThings(state, 1));
        SetRule(world.Entrance("Sewers Door"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 4)
            || (Options.SmallKeyShuffle == "universal" && Options.Mode == "standard"));
        SetRule(world.Entrance("Sewers Back Door"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 4));
        SetRule(world.Entrance("Sewers Secret Room"), state => CanBombOrBonk(state));
        SetRule(world.Entrance("Agahnim 1"), state => HasSword(state) && HasKey(state, Thing.SmallKeyAgahnimsTower, 4));
        SetRule(world.Location("Castle Tower - Room 03"), state => CanKillMostThings(state, 4));
        SetRule(world.Location("Castle Tower - Dark Maze"), state => CanKillMostThings(state, 4) && HasKey(state, Thing.SmallKeyAgahnimsTower));
        SetRule(world.Location("Castle Tower - Dark Archer Key Drop"), state => CanKillMostThings(state, 4)
            && HasKey(state, Thing.SmallKeyAgahnimsTower, 2));
        SetRule(world.Location("Castle Tower - Circle of Pots Key Drop"), state => CanKillMostThings(state, 4)
            && HasKey(state, Thing.SmallKeyAgahnimsTower, 3));
        SetAlwaysAllow(world.Location("Eastern Palace - Big Key Chest"), (state, item) => item.Kind == Thing.BigKeyEasternPalace
            && item.Player == player);
        SetRule(world.Location("Eastern Palace - Big Key Chest"), state => CanKillMostThings(state, 5)
            && (HasKey(state, Thing.SmallKeyEasternPalace, 2) || (Holds("Eastern Palace - Big Key Chest", Thing.BigKeyEasternPalace)
            && state.Has(player, Thing.SmallKeyEasternPalace))));
        SetRule(world.Location("Eastern Palace - Dark Eyegore Key Drop"), state => state.Has(player, Thing.BigKeyEasternPalace)
            && CanKillMostThings(state, 1));
        SetRule(world.Location("Eastern Palace - Big Chest"), state => state.Has(player, Thing.BigKeyEasternPalace));
        var epBoss = world.Location("Eastern Palace - Boss");
        AddRule(epBoss, state => state.Has(player, Thing.BigKeyEasternPalace) && HasKey(state, Thing.SmallKeyEasternPalace, 2)
            && epBoss.ParentRegion.Dungeon.Boss.CanDefeat(state));
        var epPrize = world.Location("Eastern Palace - Prize");
        AddRule(epPrize, state => state.Has(player, Thing.BigKeyEasternPalace) && HasKey(state, Thing.SmallKeyEasternPalace, 2)
            && epPrize.ParentRegion.Dungeon.Boss.CanDefeat(state));
        if (!Options.EnemyShuffle)
        {
            AddRule(epBoss, state => CanShootArrows(state));
            AddRule(epPrize, state => CanShootArrows(state));
        }
        if (Options.EnemyHealth is "hard" or "expert" || Options.EnemyShuffle)
        {
            Func<State, bool> stalfosRule = state => CanKillMostThings(state, 4);
            foreach (string location in new[] { "Eastern Palace - Compass Chest", "Eastern Palace - Big Chest", "Eastern Palace - Dark Square Pot Key",
                "Eastern Palace - Dark Eyegore Key Drop", "Eastern Palace - Big Key Chest", "Eastern Palace - Boss", "Eastern Palace - Prize" })
                AddRule(world.Location(location), stalfosRule);
        }
        SetRule(world.Location("Desert Palace - Big Chest"), state => state.Has(player, Thing.BigKeyDesertPalace));
        SetRule(world.Location("Desert Palace - Torch"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("Desert Palace East Wing"), state => HasKey(state, Thing.SmallKeyDesertPalace, 4));
        SetRule(world.Location("Desert Palace - Big Key Chest"), state => CanKillMostThings(state, 3));
        SetRule(world.Location("Desert Palace - Beamos Hall Pot Key"), state => HasKey(state, Thing.SmallKeyDesertPalace, 2)
            && CanKillMostThings(state, 4));
        SetRule(world.Location("Desert Palace - Desert Tiles 2 Pot Key"), state => HasKey(state, Thing.SmallKeyDesertPalace, 3)
            && CanKillMostThings(state, 4));
        AddRule(world.Location("Desert Palace - Prize"), state => HasKey(state, Thing.SmallKeyDesertPalace, 4)
            && state.Has(player, Thing.BigKeyDesertPalace) && HasFireSource(state)
            && world.Location("Desert Palace - Prize").ParentRegion.Dungeon.Boss.CanDefeat(state));
        AddRule(world.Location("Desert Palace - Boss"), state => HasKey(state, Thing.SmallKeyDesertPalace, 4)
            && state.Has(player, Thing.BigKeyDesertPalace) && HasFireSource(state)
            && world.Location("Desert Palace - Boss").ParentRegion.Dungeon.Boss.CanDefeat(state));
        // (where the keys are to be found: who has them went there)
        if (world.Guess == Guess.None && !(Options.SmallKeyShuffle != "original_dungeon" && Options.BigKeyShuffle != "original_dungeon"))
            AddRule(world.Location("Desert Palace - Prize"), state => world.Region("Desert Palace Main (Outer)").CanReach(state));
        SetRule(world.Location("Tower of Hera - Basement Cage"), state => CanActivateCrystalSwitch(state));
        SetRule(world.Location("Tower of Hera - Map Chest"), state => CanActivateCrystalSwitch(state));
        SetRule(world.Entrance("Tower of Hera Small Key Door"), state => CanActivateCrystalSwitch(state)
            && (HasKey(state, Thing.SmallKeyTowerOfHera) || Holds("Tower of Hera - Big Key Chest", Thing.SmallKeyTowerOfHera)));
        SetRule(world.Entrance("Tower of Hera Big Key Door"), state => CanActivateCrystalSwitch(state) && state.Has(player, Thing.BigKeyTowerOfHera));
        if (Options.EnemyShuffle)
            AddRule(world.Entrance("Tower of Hera Big Key Door"), state => CanKillMostThings(state, 3));
        else
            AddRule(world.Entrance("Tower of Hera Big Key Door"), state => HasMeleeWeapon(state)
                || (state.Has(player, Thing.SilverBow) && CanShootArrows(state)) || state.Has(player, Thing.CaneOfByrna)
                || state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Location("Tower of Hera - Big Chest"), state => state.Has(player, Thing.BigKeyTowerOfHera));
        SetRule(world.Location("Tower of Hera - Big Key Chest"), state => HasFireSource(state));
        if (Options.Accessibility != "full")
            SetAlwaysAllow(world.Location("Tower of Hera - Big Key Chest"), (state, item) => item.Kind == Thing.SmallKeyTowerOfHera
                && item.Player == player);
        SetRule(world.Entrance("Swamp Palace Moat"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.OpenFloodgate));
        SetRule(world.Entrance("Swamp Palace Small Key Door"), state => HasKey(state, Thing.SmallKeySwampPalace));
        SetRule(world.Location("Swamp Palace - Map Chest"), state => CanUseBombs(state));
        SetRule(world.Location("Swamp Palace - Trench 1 Pot Key"), state => HasKey(state, Thing.SmallKeySwampPalace, 2));
        SetRule(world.Entrance("Swamp Palace (Center)"), state => state.Has(player, Thing.Hammer) && HasKey(state, Thing.SmallKeySwampPalace, 3));
        SetRule(world.Location("Swamp Palace - Hookshot Pot Key"), state => state.Has(player, Thing.Hookshot));
        if (Options.PotShuffle)
            AddRule(world.Location("Swamp Palace - Hookshot Pot Key"), state => CanUseBombs(state));
        SetRule(world.Entrance("Swamp Palace (West)"), state => HasKey(state, Thing.SmallKeySwampPalace, 6));
        SetRule(world.Location("Swamp Palace - Big Chest"), state => state.Has(player, Thing.BigKeySwampPalace));
        if (Options.Accessibility != "full")
            AllowSelfLockingItem(world.Location("Swamp Palace - Big Chest"), Thing.BigKeySwampPalace);
        SetRule(world.Entrance("Swamp Palace (North)"), state => state.Has(player, Thing.Hookshot) && HasKey(state, Thing.SmallKeySwampPalace, 5));
        if (Options.SmallKeyShuffle == "original_dungeon" && Options.GlitchesRequired is not ("hybrid_major_glitches" or "no_logic"))
            ForbidItem(world.Location("Swamp Palace - Entrance"), Thing.BigKeySwampPalace);
        AddRule(world.Location("Swamp Palace - Prize"), state => HasKey(state, Thing.SmallKeySwampPalace, 6));
        AddRule(world.Location("Swamp Palace - Boss"), state => HasKey(state, Thing.SmallKeySwampPalace, 6));
        if (Options.PotShuffle)
            SetRule(world.Location("Swamp Palace - Waterway Pot Key"), state => CanUseBombs(state));
        SetRule(world.Entrance("Thieves Town Big Key Door"), state => state.Has(player, Thing.BigKeyThievesTown));
        if (world.Dungeons["Thieves Town"].Boss.EnemizerName == "Blind")
            SetRule(world.Entrance("Blind Fight"), state => HasKey(state, Thing.SmallKeyThievesTown, 3) && CanUseBombs(state));
        SetRule(world.Location("Thieves' Town - Big Chest"), state => (HasKey(state, Thing.SmallKeyThievesTown, 3)
            || (Holds("Thieves' Town - Big Chest", Thing.SmallKeyThievesTown) && HasKey(state, Thing.SmallKeyThievesTown, 2)))
            && state.Has(player, Thing.Hammer));
        SetRule(world.Location("Thieves' Town - Blind's Cell"), state => HasKey(state, Thing.SmallKeyThievesTown));
        if (Options.Accessibility != "full" && !Options.KeyDropShuffle)
            SetAlwaysAllow(world.Location("Thieves' Town - Big Chest"), (state, item) => item.Kind == Thing.SmallKeyThievesTown && item.Player == player);
        SetRule(world.Location("Thieves' Town - Attic"), state => HasKey(state, Thing.SmallKeyThievesTown, 3));
        SetRule(world.Location("Thieves' Town - Spike Switch Pot Key"), state => HasKey(state, Thing.SmallKeyThievesTown));
        SetRule(world.Entrance("Skull Woods First Section South Door"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        SetRule(world.Entrance("Skull Woods First Section (Right) North Door"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        SetRule(world.Entrance("Skull Woods First Section West Door"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        SetRule(world.Entrance("Skull Woods First Section (Left) Door to Exit"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        SetRule(world.Location("Skull Woods - Big Chest"), state => state.Has(player, Thing.BigKeySkullWoods) && CanUseBombs(state));
        if (Options.Accessibility != "full")
            AllowSelfLockingItem(world.Location("Skull Woods - Big Chest"), Thing.BigKeySkullWoods);
        SetRule(world.Entrance("Skull Woods Torch Room"), state => HasKey(state, Thing.SmallKeySkullWoods, 4) && state.Has(player, Thing.FireRod)
            && HasSword(state));
        AddRule(world.Location("Skull Woods - Prize"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        AddRule(world.Location("Skull Woods - Boss"), state => HasKey(state, Thing.SmallKeySkullWoods, 5));
        SetRule(world.Location("Ice Palace - Jelly Key Drop"), state => CanMeltThings(state));
        SetRule(world.Location("Ice Palace - Compass Chest"), state => CanMeltThings(state) && HasKey(state, Thing.SmallKeyIcePalace));
        SetRule(world.Entrance("Ice Palace (Second Section)"), state => CanMeltThings(state) && HasKey(state, Thing.SmallKeyIcePalace)
            && CanUseBombs(state));
        SetRule(world.Entrance("Ice Palace (Main)"), state => HasKey(state, Thing.SmallKeyIcePalace, 2));
        SetRule(world.Location("Ice Palace - Big Chest"), state => state.Has(player, Thing.BigKeyIcePalace));
        SetRule(world.Entrance("Ice Palace (Kholdstare)"), state => CanLiftRocks(state) && state.Has(player, Thing.Hammer)
            && state.Has(player, Thing.BigKeyIcePalace) && (HasKey(state, Thing.SmallKeyIcePalace, 6)
            || (state.Has(player, Thing.CaneOfSomaria) && HasKey(state, Thing.SmallKeyIcePalace, 5))));
        SetRule(world.Entrance("Ice Palace (East)"), state => (state.Has(player, Thing.Hookshot)
            || (AnyHolds(Thing.BigKeyIcePalace, ["Ice Palace - Spike Room", "Ice Palace - Hammer Block Key Drop", "Ice Palace - Big Key Chest",
            "Ice Palace - Map Chest"]) ? HasKey(state, Thing.SmallKeyIcePalace, 4) : HasKey(state, Thing.SmallKeyIcePalace, 6)))
            && (world.CanTakeDamage || state.Has(player, Thing.Hookshot) || state.Has(player, Thing.Cape) || state.Has(player, Thing.CaneOfByrna)));
        SetRule(world.Entrance("Ice Palace (East Top)"), state => CanLiftRocks(state) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Misery Mire Entrance Gap"), state => (state.Has(player, Thing.PegasusBoots) || state.Has(player, Thing.Hookshot))
            && (HasSword(state) || state.Has(player, Thing.FireRod) || state.Has(player, Thing.IceRod) || state.Has(player, Thing.Hammer)
            || state.Has(player, Thing.CaneOfSomaria) || CanShootArrows(state)));
        SetRule(world.Location("Misery Mire - Fishbone Pot Key"), state => state.Has(player, Thing.BigKeyMiseryMire)
            || HasKey(state, Thing.SmallKeyMiseryMire, 4));
        SetRule(world.Location("Misery Mire - Big Chest"), state => state.Has(player, Thing.BigKeyMiseryMire));
        SetRule(world.Location("Misery Mire - Spike Chest"), state => (world.CanTakeDamage && HasHearts(state, 4))
            || state.Has(player, Thing.CaneOfByrna) || state.Has(player, Thing.Cape));
        SetRule(world.Entrance("Misery Mire Big Key Door"), state => state.Has(player, Thing.BigKeyMiseryMire));
        SetRule(world.Location("Misery Mire - Map Chest"), state => (HasKey(state, Thing.SmallKeyMiseryMire, 2) && CanActivateCrystalSwitch(state))
            || HasKey(state, Thing.SmallKeyMiseryMire, 4));
        SetRule(world.Location("Misery Mire - Main Lobby"), state => (HasKey(state, Thing.SmallKeyMiseryMire, 3) && CanActivateCrystalSwitch(state))
            || HasKey(state, Thing.SmallKeyMiseryMire, 5));
        SetRule(world.Location("Misery Mire - Conveyor Crystal Key Drop"), state => Holds("Misery Mire - Compass Chest", Thing.BigKeyMiseryMire)
            || Holds("Misery Mire - Big Key Chest", Thing.BigKeyMiseryMire) || Holds("Misery Mire - Conveyor Crystal Key Drop",
            Thing.BigKeyMiseryMire) ? HasKey(state, Thing.SmallKeyMiseryMire, 4) : HasKey(state, Thing.SmallKeyMiseryMire, 5));
        SetRule(world.Entrance("Misery Mire (West)"), state => Holds("Misery Mire - Compass Chest", Thing.BigKeyMiseryMire)
            || Holds("Misery Mire - Big Key Chest", Thing.BigKeyMiseryMire) ? HasKey(state, Thing.SmallKeyMiseryMire,
            5) : HasKey(state, Thing.SmallKeyMiseryMire, 6));
        SetRule(world.Location("Misery Mire - Compass Chest"), state => HasFireSource(state));
        SetRule(world.Location("Misery Mire - Big Key Chest"), state => HasFireSource(state));
        SetRule(world.Entrance("Misery Mire (Vitreous)"), state => state.Has(player, Thing.CaneOfSomaria) && CanUseBombs(state));
        SetRule(world.Entrance("Turtle Rock Entrance Gap"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Entrance("Turtle Rock Entrance Gap Reverse"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Location("Turtle Rock - Pokey 1 Key Drop"), state => CanKillMostThings(state, 5));
        SetRule(world.Location("Turtle Rock - Pokey 2 Key Drop"), state => CanKillMostThings(state, 5));
        SetRule(world.Location("Turtle Rock - Compass Chest"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Location("Turtle Rock - Roller Room - Left"), state => state.Has(player, Thing.CaneOfSomaria) && state.Has(player, Thing.FireRod));
        SetRule(world.Location("Turtle Rock - Roller Room - Right"), state => state.Has(player, Thing.CaneOfSomaria) && state.Has(player, Thing.FireRod));
        SetRule(world.Location("Turtle Rock - Big Chest"), state => state.Has(player, Thing.BigKeyTurtleRock)
            && (state.Has(player, Thing.CaneOfSomaria) || state.Has(player, Thing.Hookshot)));
        SetRule(world.Entrance("Turtle Rock (Big Chest) (North)"), state => state.Has(player, Thing.CaneOfSomaria) || state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Turtle Rock Big Key Door"), state => state.Has(player, Thing.BigKeyTurtleRock) && CanKillMostThings(state, 10)
            && CanBombOrBonk(state));
        SetRule(world.Location("Turtle Rock - Chain Chomps"), state => CanUseBombs(state) || CanShootArrows(state) || HasBeamSword(state)
            || state.HasAny(player, Thing.BlueBoomerang, Thing.RedBoomerang, Thing.Hookshot, Thing.CaneOfSomaria, Thing.FireRod, Thing.IceRod));
        SetRule(world.Entrance("Turtle Rock (Dark Room) (North)"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Entrance("Turtle Rock (Dark Room) (South)"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Bottom Left"), state => state.Has(player, Thing.CaneOfByrna) || state.Has(player, Thing.Cape)
            || state.Has(player, Thing.MirrorShield));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Bottom Right"), state => state.Has(player, Thing.CaneOfByrna) || state.Has(player, Thing.Cape)
            || state.Has(player, Thing.MirrorShield));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Top Left"), state => state.Has(player, Thing.CaneOfByrna) || state.Has(player, Thing.Cape)
            || state.Has(player, Thing.MirrorShield));
        SetRule(world.Location("Turtle Rock - Eye Bridge - Top Right"), state => state.Has(player, Thing.CaneOfByrna) || state.Has(player, Thing.Cape)
            || state.Has(player, Thing.MirrorShield));
        SetRule(world.Entrance("Turtle Rock (Trinexx)"), state => HasKey(state, Thing.SmallKeyTurtleRock, 6) && state.Has(player, Thing.BigKeyTurtleRock)
            && state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Entrance("Turtle Rock Second Section Bomb Wall"), state => CanKillMostThings(state, 10));
        if (!world.FixTrockDoors)
        {
            AddRule(world.Entrance("Turtle Rock Second Section Bomb Wall"), state => CanUseBombs(state));
            SetRule(world.Entrance("Turtle Rock Second Section from Bomb Wall"), state => CanUseBombs(state));
            SetRule(world.Entrance("Turtle Rock Eye Bridge from Bomb Wall"), state => CanUseBombs(state));
            SetRule(world.Entrance("Turtle Rock Eye Bridge Bomb Wall"), state => CanUseBombs(state));
        }
        if (Options.EnemyShuffle)
            SetRule(world.Entrance("Palace of Darkness Bonk Wall"), state => CanBombOrBonk(state) && CanKillMostThings(state, 3));
        else
            SetRule(world.Entrance("Palace of Darkness Bonk Wall"), state => CanBombOrBonk(state) && CanShootArrows(state));
        SetRule(world.Entrance("Palace of Darkness Hammer Peg Drop"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Palace of Darkness Bridge Room"), state => HasKey(state, Thing.SmallKeyPalaceOfDarkness, 1));
        SetRule(world.Entrance("Palace of Darkness Big Key Door"), state => HasKey(state, Thing.SmallKeyPalaceOfDarkness, 6)
            && state.Has(player, Thing.BigKeyPalaceOfDarkness) && CanShootArrows(state) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Palace of Darkness (North)"), state => HasKey(state, Thing.SmallKeyPalaceOfDarkness, 4));
        SetRule(world.Location("Palace of Darkness - Big Chest"), state => CanUseBombs(state) && state.Has(player, Thing.BigKeyPalaceOfDarkness));
        SetRule(world.Location("Palace of Darkness - The Arena - Ledge"), state => CanUseBombs(state));
        if (Options.PotShuffle)
            SetRule(world.Location("Palace of Darkness - Stalfos Basement"), state => CanUseBombs(state));
        SetRule(world.Entrance("Palace of Darkness Big Key Chest Staircase"), state => CanUseBombs(state)
            && (HasKey(state, Thing.SmallKeyPalaceOfDarkness, 6) || (Holds("Palace of Darkness - Big Key Chest", Thing.SmallKeyPalaceOfDarkness) && HasKey(state, Thing.SmallKeyPalaceOfDarkness, 3))));
        if (Options.Accessibility != "full")
            SetAlwaysAllow(world.Location("Palace of Darkness - Big Key Chest"), (state, item) => item.Kind == Thing.SmallKeyPalaceOfDarkness
                && item.Player == player && HasKey(state, Thing.SmallKeyPalaceOfDarkness, 5));
        SetRule(world.Entrance("Palace of Darkness Spike Statue Room Door"), state => HasKey(state, Thing.SmallKeyPalaceOfDarkness, 6)
            || (Holds("Palace of Darkness - Harmless Hellway", Thing.SmallKeyPalaceOfDarkness)
            && HasKey(state, Thing.SmallKeyPalaceOfDarkness, 4)));
        if (Options.Accessibility != "full")
            SetAlwaysAllow(world.Location("Palace of Darkness - Harmless Hellway"), (state, item) => item.Kind == Thing.SmallKeyPalaceOfDarkness
                && item.Player == player && HasKey(state, Thing.SmallKeyPalaceOfDarkness, 5));
        SetRule(world.Entrance("Palace of Darkness Maze Door"), state => HasKey(state, Thing.SmallKeyPalaceOfDarkness, 6));
        List<string> randomizerRoomChests = ["Ganons Tower - Randomizer Room - Top Left", "Ganons Tower - Randomizer Room - Top Right",
            "Ganons Tower - Randomizer Room - Bottom Left", "Ganons Tower - Randomizer Room - Bottom Right"];
        List<string> compassRoomChests = ["Ganons Tower - Compass Room - Top Left", "Ganons Tower - Compass Room - Top Right",
            "Ganons Tower - Compass Room - Bottom Left", "Ganons Tower - Compass Room - Bottom Right", "Ganons Tower - Conveyor Star Pits Pot Key"];
        List<string> backChests = ["Ganons Tower - Bob's Chest", "Ganons Tower - Big Chest", "Ganons Tower - Big Key Room - Left",
            "Ganons Tower - Big Key Room - Right", "Ganons Tower - Big Key Chest"];
        SetRule(world.Location("Ganons Tower - Bob's Torch"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("Ganons Tower (Tile Room)"), state => state.Has(player, Thing.CaneOfSomaria));
        SetRule(world.Entrance("Ganons Tower (Hookshot Room)"), state => state.Has(player, Thing.Hammer)
            && (state.Has(player, Thing.Hookshot) || state.Has(player, Thing.PegasusBoots)));
        SetRule(world.Location("Ganons Tower - Double Switch Pot Key"), state => state.Has(player, Thing.CaneOfSomaria) || CanUseBombs(state));
        SetRule(world.Entrance("Ganons Tower (Double Switch Room)"), state => state.Has(player, Thing.CaneOfSomaria) || CanUseBombs(state));
        if (Options.PotShuffle)
            SetRule(world.Location("Ganons Tower - Conveyor Cross Pot Key"), state => state.Has(player, Thing.Hammer)
                && (state.Has(player, Thing.Hookshot) || state.Has(player, Thing.PegasusBoots)));
        SetRule(world.Entrance("Ganons Tower (Map Room)"), state => HasKey(state, Thing.SmallKeyGanonsTower, 8)
            || (Holds("Ganons Tower - Map Chest", Thing.BigKeyGanonsTower) && HasKey(state, Thing.SmallKeyGanonsTower, 6)));
        SetRule(world.Entrance("Ganons Tower (Double Switch Room)"), state => HasKey(state, Thing.SmallKeyGanonsTower, 6));
        SetRule(world.Entrance("Ganons Tower (Firesnake Room)"), state => HasKey(state, Thing.SmallKeyGanonsTower, 7)
            || (AnyHolds(Thing.BigKeyGanonsTower, [.. randomizerRoomChests, .. backChests]) && HasKey(state, Thing.SmallKeyGanonsTower, 5)));
        SetRule(world.Location("Ganons Tower - Firesnake Room"), state => HasKey(state, Thing.SmallKeyGanonsTower, 7)
            || ((AnyHolds(Thing.BigKeyGanonsTower, randomizerRoomChests) || AnyHolds(Thing.SmallKeyGanonsTower, ["Ganons Tower - Firesnake Room"]))
            && HasKey(state, Thing.SmallKeyGanonsTower, 5)));
        foreach (string location in randomizerRoomChests)
            SetRule(world.Location(location), state => CanUseBombs(state) && (HasKey(state, Thing.SmallKeyGanonsTower, 8)
                || (AnyHolds(Thing.BigKeyGanonsTower, randomizerRoomChests) && HasKey(state, Thing.SmallKeyGanonsTower, 6))));
        SetRule(world.Entrance("Ganons Tower (Tile Room) Key Door"), state => state.Has(player, Thing.FireRod)
            && (HasKey(state, Thing.SmallKeyGanonsTower, 7) || (AnyHolds(Thing.BigKeyGanonsTower, compassRoomChests)
            && HasKey(state, Thing.SmallKeyGanonsTower, 5))));
        SetRule(world.Entrance("Ganons Tower (Bottom) (East)"), state => HasKey(state, Thing.SmallKeyGanonsTower, 7)
            || (AnyHolds(Thing.BigKeyGanonsTower, backChests) && HasKey(state, Thing.SmallKeyGanonsTower, 5)));
        foreach (string location in compassRoomChests)
            SetRule(world.Location(location), state => (CanUseBombs(state) || state.Has(player, Thing.CaneOfSomaria)) && state.Has(player, Thing.FireRod)
                && (HasKey(state, Thing.SmallKeyGanonsTower, 7) || (AnyHolds(Thing.BigKeyGanonsTower, compassRoomChests)
                && HasKey(state, Thing.SmallKeyGanonsTower, 5))));
        SetRule(world.Location("Ganons Tower - Big Chest"), state => state.Has(player, Thing.BigKeyGanonsTower));
        SetRule(world.Location("Ganons Tower - Big Key Room - Left"), state => CanUseBombs(state)
            && world.Location("Ganons Tower - Big Key Room - Left").ParentRegion.Dungeon.Bosses["bottom"].CanDefeat(state));
        SetRule(world.Location("Ganons Tower - Big Key Chest"), state => CanUseBombs(state)
            && world.Location("Ganons Tower - Big Key Chest").ParentRegion.Dungeon.Bosses["bottom"].CanDefeat(state));
        SetRule(world.Location("Ganons Tower - Big Key Room - Right"), state => CanUseBombs(state)
            && world.Location("Ganons Tower - Big Key Room - Right").ParentRegion.Dungeon.Bosses["bottom"].CanDefeat(state));
        if (Options.EnemyShuffle)
            SetRule(world.Entrance("Ganons Tower Big Key Door"), state => state.Has(player, Thing.BigKeyGanonsTower));
        else
            SetRule(world.Entrance("Ganons Tower Big Key Door"), state => state.Has(player, Thing.BigKeyGanonsTower) && CanShootArrows(state));
        SetRule(world.Entrance("Ganons Tower Torch Rooms"), state => CanKillMostThings(state, 8) && HasFireSource(state)
            && world.Entrance("Ganons Tower Torch Rooms").ParentRegion.Dungeon.Bosses["middle"].CanDefeat(state));
        SetRule(world.Location("Ganons Tower - Mini Helmasaur Key Drop"), state => CanKillMostThings(state, 1));
        SetRule(world.Location("Ganons Tower - Pre-Moldorm Chest"), state => HasKey(state, Thing.SmallKeyGanonsTower, 7) && CanUseBombs(state));
        SetRule(world.Entrance("Ganons Tower Moldorm Door"), state => HasKey(state, Thing.SmallKeyGanonsTower, 8) && CanUseBombs(state));
        SetRule(world.Entrance("Ganons Tower Moldorm Gap"), state => state.Has(player, Thing.Hookshot)
            && world.Entrance("Ganons Tower Moldorm Gap").ParentRegion.Dungeon.Bosses["top"].CanDefeat(state));
        SetDefeatDungeonBossRule(world.Location("Agahnim 2"));
        var ganon = world.Location("Ganon");
        SetRule(ganon, state => GanonDefeatRule(state));
        if (Options.Goal is "ganon_triforce_hunt" or "local_ganon_triforce_hunt")
            AddRule(ganon, state => HasTriforcePieces(state));
        else if (Options.Goal == "ganon_pedestal")
            AddRule(world.Location("Ganon"), state => ReachesLocation(state, "Master Sword Pedestal"));
        else
            AddRule(ganon, state => HasCrystals(state, Options.CrystalsNeededForGanon));
        SetRule(world.Entrance("Ganon Drop"), state => HasBeamSword(state));
        SetRule(world.Location("Flute Activation Spot"), state => state.Has(player, Thing.Flute));
    }

    private void DefaultRules()
    {
        SetRule(world.Entrance("Light World Bomb Hut"), state => CanUseBombs(state));
        SetRule(world.Entrance("Light Hype Fairy"), state => CanUseBombs(state));
        SetRule(world.Entrance("Mini Moldorm Cave"), state => CanUseBombs(state));
        SetRule(world.Entrance("Ice Rod Cave"), state => CanUseBombs(state));
        SetRule(world.Entrance("Kings Grave"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("Kings Grave Outer Rocks"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Kings Grave Inner Rocks"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Kings Grave Mirror Spot"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bonk Fairy (Light)"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("Lumberjack Tree Tree"), state => state.Has(player, Thing.PegasusBoots) && state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Entrance("Bonk Rock Cave"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("Desert Palace Stairs"), state => state.Has(player, Thing.BookOfMudora));
        SetRule(world.Entrance("Sanctuary Grave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("20 Rupee Cave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("50 Rupee Cave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Death Mountain Entrance Rock"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Bumper Cave Entrance Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Flute Spot 1"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("Lake Hylia Central Island Teleporter"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Dark Desert Teleporter"), state => state.Has(player, Thing.ActivatedFlute) && CanLiftHeavyRocks(state));
        SetRule(world.Entrance("East Hyrule Teleporter"), state => state.Has(player, Thing.Hammer) && CanLiftRocks(state)
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("South Hyrule Teleporter"), state => state.Has(player, Thing.Hammer) && CanLiftRocks(state)
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Kakariko Teleporter"), state => ((state.Has(player, Thing.Hammer) && CanLiftRocks(state)) || CanLiftHeavyRocks(state))
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Flute Spot"), state => state.Has(player, Thing.Shovel));
        SetRule(world.Entrance("Bat Cave Drop Ledge"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Location("Zora's Ledge"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Waterfall of Wishing"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Location("Frog"), state => CanLiftHeavyRocks(state));
        SetRule(world.Location("Potion Shop"), state => state.Has(player, Thing.Mushroom));
        SetRule(world.Entrance("Desert Palace Entrance (North) Rocks"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Desert Ledge Return Rocks"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Checkerboard Cave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Agahnims Tower"), state => state.Has(player, Thing.Cape) || HasBeamSword(state) || state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Entrance("Top of Pyramid"), state => state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Entrance("Old Man Cave Exit (West)"), state => false);
        SetRule(world.Entrance("Broken Bridge (West)"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Broken Bridge (East)"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("East Death Mountain Teleporter"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Fairy Ascension Rocks"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Death Mountain (Top)"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Turtle Rock Teleporter"), state => CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("East Death Mountain (Top)"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Catfish Exit Rock"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Catfish Entrance Rock"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Northeast Dark World Broken Bridge Pass"), state => state.Has(player, Thing.MoonPearl)
            && (CanLiftRocks(state) || state.Has(player, Thing.Hammer) || state.Has(player, Thing.Flippers)));
        SetRule(world.Entrance("East Dark World Broken Bridge Pass"), state => state.Has(player, Thing.MoonPearl)
            && (CanLiftRocks(state) || state.Has(player, Thing.Hammer)));
        SetRule(world.Entrance("South Dark World Bridge"), state => state.Has(player, Thing.Hammer) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bonk Fairy (Dark)"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("West Dark World Gap"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Palace of Darkness"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Hyrule Castle Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Hyrule Castle Main Gate"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => (state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers))
            || state.Has(player, Thing.MagicMirror));
        SetRule(world.Location("Bombos Tablet"), state => CanRetrieveTablet(state));
        SetRule(world.Entrance("Dark Lake Hylia Drop (South)"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Fairy"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Spike Cave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Village of Outcasts Heavy Rock"), state => state.Has(player, Thing.MoonPearl) && CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Hype Cave"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Brewery"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Thieves Town"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Skull Woods First Section Hole (North)"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Skull Woods Second Section Hole"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Maze Race Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Cave 45 Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bombos Tablet Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("East Dark World Bridge"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Lake Hylia Island Mirror Spot"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.MagicMirror)
            && state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("East Dark World River Pier"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Graveyard Ledge Mirror Spot"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bumper Cave Entrance Rock"), state => state.Has(player, Thing.MoonPearl) && CanLiftRocks(state));
        SetRule(world.Entrance("Bumper Cave Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bat Cave Drop Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark World Hammer Peg Cave"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Village of Outcasts Eastern Rocks"), state => state.Has(player, Thing.MoonPearl) && CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Peg Area Rocks"), state => state.Has(player, Thing.MoonPearl) && CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Village of Outcasts Pegs"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Grassy Lawn Pegs"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Bumper Cave Exit (Top)"), state => state.Has(player, Thing.Cape));
        SetRule(world.Entrance("Bumper Cave Exit (Bottom)"), state => state.Has(player, Thing.Cape) || state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Skull Woods Final Section"), state => state.Has(player, Thing.FireRod) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Misery Mire"), state => state.Has(player, Thing.MoonPearl) && HasSword(state) && HasMiseryMireMedallion(state));
        SetRule(world.Entrance("Desert Ledge (Northeast) Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Desert Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Desert Palace Stairs Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Desert Palace Entrance (North) Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Spectacle Rock Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Hookshot Cave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("East Death Mountain (Top) Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Mimic Cave Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Spiral Cave Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Fairy Ascension Mirror Spot"), state => state.Has(player, Thing.MagicMirror) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Isolated Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Superbunny Cave Exit (Bottom)"), state => false);
        SetRule(world.Entrance("Floating Island Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Turtle Rock"), state => state.Has(player, Thing.MoonPearl) && HasSword(state) && HasTurtleRockMedallion(state)
            && ReachesRegion(state, "Turtle Rock (Top)"));
        SetRule(world.Entrance("Pyramid Hole"), state => state.Has(player, Thing.BeatAgahnim2) || world.PyramidOpen);
        if (Options.Swordless)
            SwordlessRules();
    }

    private void NoGlitchesRules()
    {
        if (Options.Mode == "inverted")
        {
            SetRule(world.Entrance("Zoras River"), state => state.Has(player, Thing.MoonPearl) && (state.Has(player, Thing.Flippers)
                || CanLiftRocks(state)));
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Lake Hylia Island Pier"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Lake Hylia Warp"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Northeast Light World Warp"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Hobo Bridge"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("East Dark World Pier"), state => state.Has(player, Thing.Flippers));
        }
        else
        {
            SetRule(world.Entrance("Zoras River"), state => state.Has(player, Thing.Flippers) || CanLiftRocks(state));
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Hobo Bridge"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
        }
        AddRule(world.Entrance("Ganons Tower (Double Switch Room)"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => false);
        AddConditionalLamps();
    }

    private void FakeFlipperRules()
    {
        if (Options.Mode == "inverted")
        {
            SetRule(world.Entrance("Zoras River"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Lake Hylia Island Pier"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Lake Hylia Warp"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Northeast Light World Warp"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Hobo Bridge"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => true);
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => true);
            SetRule(world.Entrance("East Dark World Pier"), state => true);
            SetRule(world.Entrance("East Dark World River Pier"), state => true);
        }
        else
        {
            SetRule(world.Entrance("Zoras River"), state => true);
            SetRule(world.Entrance("Lake Hylia Central Island Pier"), state => true);
            SetRule(world.Entrance("Hobo Bridge"), state => true);
            SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.Flippers));
            SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("Dark Lake Hylia Ledge Drop"), state => state.Has(player, Thing.MoonPearl));
            SetRule(world.Entrance("East Dark World River Pier"), state => state.Has(player, Thing.MoonPearl));
        }
    }

    private void BombJumpRequirements()
    {
        List<string> dmsRoomChests = ["Ganons Tower - DMs Room - Top Left", "Ganons Tower - DMs Room - Top Right",
            "Ganons Tower - DMs Room - Bottom Left", "Ganons Tower - DMs Room - Bottom Right"];
        foreach (string location in dmsRoomChests)
            AddRule(world.Location(location), state => CanUseBombs(state), combine: "or");
        SetRule(world.Entrance("Paradox Cave Bomb Jump"), state => CanUseBombs(state));
        SetRule(world.Entrance("Skull Woods First Section Bomb Jump"), state => CanUseBombs(state));
    }

    private void ForbidBombJumpRequirements()
    {
        List<string> dmsRoomChests = ["Ganons Tower - DMs Room - Top Left", "Ganons Tower - DMs Room - Top Right",
            "Ganons Tower - DMs Room - Bottom Left", "Ganons Tower - DMs Room - Bottom Right"];
        foreach (string location in dmsRoomChests)
            AddRule(world.Location(location), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Paradox Cave Bomb Jump"), state => false);
        SetRule(world.Entrance("Skull Woods First Section Bomb Jump"), state => false);
    }

    private void OpenRules()
    {
        bool BasementKeyRule(State state)
        {
            if (Holds("Sewers - Key Rat Key Drop", Thing.SmallKeyHyruleCastle))
                return HasKey(state, Thing.SmallKeyHyruleCastle, 2);
            else
                return HasKey(state, Thing.SmallKeyHyruleCastle, 3);
        }
        SetRule(world.Location("Hyrule Castle - Boomerang Guard Key Drop"), state => BasementKeyRule(state) && CanKillMostThings(state, 2));
        SetRule(world.Location("Hyrule Castle - Boomerang Chest"), state => BasementKeyRule(state) && CanKillMostThings(state, 1));
        SetRule(world.Location("Sewers - Key Rat Key Drop"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 3) && CanKillMostThings(state, 1));
        SetRule(world.Location("Hyrule Castle - Big Key Drop"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 4) && CanKillMostThings(state, 1));
        SetRule(world.Location("Hyrule Castle - Zelda's Chest"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 4)
            && state.Has(player, Thing.BigKeyHyruleCastle) && (Options.EnemyHealth is "easy" or "default" || CanKillMostThings(state, 1)));
    }

    private void SwordlessRules()
    {
        SetRule(world.Entrance("Agahnim 1"), state => (state.Has(player, Thing.Hammer) || state.Has(player, Thing.FireRod) || CanShootArrows(state)
            || state.Has(player, Thing.CaneOfSomaria)) && HasKey(state, Thing.SmallKeyAgahnimsTower, world.OfTheFirst ? 4 : 2));
        if (world.OfTheFirst)
            AddLampRequirement(world.Entrance("Agahnim 1"));
        SetRule(world.Entrance("Skull Woods Torch Room"), state => HasKey(state, Thing.SmallKeySkullWoods, world.OfTheFirst ? 4 : 3) && state.Has(player, Thing.FireRod));
        SetRule(world.Location("Ice Palace - Jelly Key Drop"), state => state.Has(player, Thing.FireRod) || state.Has(player, Thing.Bombos));
        SetRule(world.Location("Ice Palace - Compass Chest"), state => (state.Has(player, Thing.FireRod) || state.Has(player, Thing.Bombos))
            && HasKey(state, Thing.SmallKeyIcePalace));
        SetRule(world.Entrance("Ice Palace (Second Section)"), state => (state.Has(player, Thing.FireRod) || state.Has(player, Thing.Bombos))
            && HasKey(state, Thing.SmallKeyIcePalace) && (!world.OfTheFirst || CanUseBombs(state)));
        SetRule(world.Entrance("Ganon Drop"), state => state.Has(player, Thing.Hammer));
        if (Options.Mode != "inverted")
        {
            SetRule(world.Entrance("Agahnims Tower"), state => state.Has(player, Thing.Cape) || state.Has(player, Thing.Hammer)
                || state.Has(player, Thing.BeatAgahnim1));
            SetRule(world.Entrance("Turtle Rock"), state => state.Has(player, Thing.MoonPearl) && HasTurtleRockMedallion(state)
                && ReachesRegion(state, "Turtle Rock (Top)"));
            SetRule(world.Entrance("Misery Mire"), state => state.Has(player, Thing.MoonPearl) && HasMiseryMireMedallion(state));
        }
        else
        {
            SetRule(world.Entrance("Turtle Rock"), state => HasTurtleRockMedallion(state) && ReachesRegion(state, "Turtle Rock (Top)"));
            SetRule(world.Entrance("Misery Mire"), state => HasMiseryMireMedallion(state));
        }
    }

    private void StandardRules()
    {
        AddConnection("Menu", "Hyrule Castle Secret Entrance", "Uncle S&Q");
        world.Entrance("Uncle S&Q").HidePath = true;
        SetRule(world.Entrance("Throne Room"), state => ReachesLocation(state, "Hyrule Castle - Zelda's Chest"));
        SetRule(world.Entrance("Hyrule Castle Exit (East)"), state => ReachesRegion(state, "Sanctuary"));
        SetRule(world.Entrance("Hyrule Castle Exit (West)"), state => ReachesRegion(state, "Sanctuary"));
        SetRule(world.Entrance("Links House S&Q"), state => ReachesRegion(state, "Sanctuary"));
        SetRule(world.Entrance("Sanctuary S&Q"), state => ReachesRegion(state, "Sanctuary"));
        if (Options.SmallKeyShuffle != "universal")
        {
            SetRule(world.Location("Hyrule Castle - Boomerang Guard Key Drop"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 1)
                && CanKillStandardStart(state, 2));
            SetRule(world.Location("Hyrule Castle - Boomerang Chest"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 1)
                && CanKillStandardStart(state, 1));
            SetRule(world.Location("Hyrule Castle - Map Guard Key Drop"), state => CanKillStandardStart(state, 1));
            SetRule(world.Location("Hyrule Castle - Big Key Drop"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 2));
            SetRule(world.Location("Hyrule Castle - Zelda's Chest"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 2)
                && state.Has(player, Thing.BigKeyHyruleCastle) && (Options.EnemyHealth is "easy" or "default" || CanKillStandardStart(state, 1)));
            SetRule(world.Location("Sewers - Key Rat Key Drop"), state => HasKey(state, Thing.SmallKeyHyruleCastle, 3) && CanKillStandardStart(state, 1));
        }
        else
            SetRule(world.Location("Hyrule Castle - Zelda's Chest"), state => state.Has(player, Thing.BigKeyHyruleCastle));
    }
}
