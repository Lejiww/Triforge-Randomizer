// From the Customizer of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Options;

// What its page is given: the places in its order, the items and the drops with how many of each a seed has.
internal static class CustomTables
{
    public static readonly (string Region, string Places)[] Places =
    {
        ("Light World", "Sahasrahla's Hut - Left|Sahasrahla's Hut - Middle|Sahasrahla's Hut - Right|Sahasrahla|King Zora|Potion Shop|Zora's Ledge|Waterfall Fairy - Left|" +
            "Waterfall Fairy - Right|Master Sword Pedestal|King's Tomb|Kakariko Tavern|Chicken House|Kakariko Well - Top|Kakariko Well - Left|" +
            "Kakariko Well - Middle|Kakariko Well - Right|Kakariko Well - Bottom|Blind's Hideout - Top|Blind's Hideout - Left|Blind's Hideout - Right|" +
            "Blind's Hideout - Far Left|Blind's Hideout - Far Right|Pegasus Rocks|Bottle Merchant|Magic Bat|Sick Kid|Lost Woods Hideout|Lumberjack Tree|" +
            "Graveyard Ledge|Mushroom|Floodgate Chest|Link's House|Aginah's Cave|Mini Moldorm Cave - Far Left|Mini Moldorm Cave - Left|Mini Moldorm Cave - Right|" +
            "Mini Moldorm Cave - Far Right|Ice Rod Cave|Hobo|Bombos Tablet|Cave 45|Checkerboard Cave|Mini Moldorm Cave - NPC|Library|Maze Race|Desert Ledge|" +
            "Lake Hylia Island|Sunken Treasure|Flute Spot"),
        ("Hyrule Castle", "Sanctuary|Sewers - Secret Room - Left|Sewers - Secret Room - Middle|Sewers - Secret Room - Right|Sewers - Dark Cross|Hyrule Castle - Boomerang Chest|" +
            "Hyrule Castle - Map Chest|Hyrule Castle - Zelda's Cell|Link's Uncle|Secret Passage"),
        ("Eastern Palace", "Eastern Palace - Compass Chest|Eastern Palace - Big Chest|Eastern Palace - Cannonball Chest|Eastern Palace - Big Key Chest|Eastern Palace - Map Chest|" +
            "Eastern Palace - Boss|Eastern Palace - Prize"),
        ("Desert Palace", "Desert Palace - Big Chest|Desert Palace - Map Chest|Desert Palace - Torch|Desert Palace - Big Key Chest|Desert Palace - Compass Chest|" +
            "Desert Palace - Boss|Desert Palace - Prize"),
        ("Death Mountain", "Old Man|Spectacle Rock Cave|Ether Tablet|Spectacle Rock|Spiral Cave|Mimic Cave|Paradox Cave Lower - Far Left|Paradox Cave Lower - Left|" +
            "Paradox Cave Lower - Right|Paradox Cave Lower - Far Right|Paradox Cave Lower - Middle|Paradox Cave Upper - Left|Paradox Cave Upper - Right|" +
            "Floating Island"),
        ("Tower Of Hera", "Tower of Hera - Big Key Chest|Tower of Hera - Basement Cage|Tower of Hera - Map Chest|Tower of Hera - Compass Chest|Tower of Hera - Big Chest|" +
            "Tower of Hera - Boss|Tower of Hera - Prize"),
        ("Castle Tower", "Castle Tower - Room 03|Castle Tower - Dark Maze"),
        ("Dark World", "Superbunny Cave - Top|Superbunny Cave - Bottom|Hookshot Cave - Top Right|Hookshot Cave - Top Left|Hookshot Cave - Bottom Left|" +
            "Hookshot Cave - Bottom Right|Spike Cave|Catfish|Pyramid|Pyramid Fairy - Left|Pyramid Fairy - Right|Brewery|C-Shaped House|Chest Game|Hammer Pegs|" +
            "Bumper Cave|Blacksmith|Purple Chest|Hype Cave - Top|Hype Cave - Middle Right|Hype Cave - Middle Left|Hype Cave - Bottom|Stumpy|Hype Cave - NPC|" +
            "Digging Game|Mire Shed - Left|Mire Shed - Right"),
        ("Dark Palace", "Palace of Darkness - Shooter Room|Palace of Darkness - Big Key Chest|Palace of Darkness - The Arena - Ledge|Palace of Darkness - The Arena - Bridge|" +
            "Palace of Darkness - Stalfos Basement|Palace of Darkness - Map Chest|Palace of Darkness - Big Chest|Palace of Darkness - Compass Chest|" +
            "Palace of Darkness - Harmless Hellway|Palace of Darkness - Dark Basement - Left|Palace of Darkness - Dark Basement - Right|" +
            "Palace of Darkness - Dark Maze - Top|Palace of Darkness - Dark Maze - Bottom|Palace of Darkness - Boss|Palace of Darkness - Prize"),
        ("Swamp Palace", "Swamp Palace - Entrance|Swamp Palace - Big Chest|Swamp Palace - Big Key Chest|Swamp Palace - Map Chest|Swamp Palace - West Chest|" +
            "Swamp Palace - Compass Chest|Swamp Palace - Flooded Room - Left|Swamp Palace - Flooded Room - Right|Swamp Palace - Waterfall Room|Swamp Palace - Boss|" +
            "Swamp Palace - Prize"),
        ("Skull Woods", "Skull Woods - Big Chest|Skull Woods - Big Key Chest|Skull Woods - Compass Chest|Skull Woods - Map Chest|Skull Woods - Bridge Room|" +
            "Skull Woods - Pot Prison|Skull Woods - Pinball Room|Skull Woods - Boss|Skull Woods - Prize"),
        ("Thieves Town", "Thieves' Town - Attic|Thieves' Town - Big Key Chest|Thieves' Town - Map Chest|Thieves' Town - Compass Chest|Thieves' Town - Ambush Chest|" +
            "Thieves' Town - Big Chest|Thieves' Town - Blind's Cell|Thieves' Town - Boss|Thieves' Town - Prize"),
        ("Ice Palace", "Ice Palace - Big Key Chest|Ice Palace - Compass Chest|Ice Palace - Map Chest|Ice Palace - Spike Room|Ice Palace - Freezor Chest|" +
            "Ice Palace - Iced T Room|Ice Palace - Big Chest|Ice Palace - Boss|Ice Palace - Prize"),
        ("Misery Mire", "Misery Mire - Big Chest|Misery Mire - Main Lobby|Misery Mire - Big Key Chest|Misery Mire - Compass Chest|Misery Mire - Bridge Chest|" +
            "Misery Mire - Map Chest|Misery Mire - Spike Chest|Misery Mire - Boss|Misery Mire - Prize"),
        ("Turtle Rock", "Turtle Rock - Chain Chomps|Turtle Rock - Compass Chest|Turtle Rock - Roller Room - Left|Turtle Rock - Roller Room - Right|Turtle Rock - Big Chest|" +
            "Turtle Rock - Big Key Chest|Turtle Rock - Crystaroller Room|Turtle Rock - Eye Bridge - Bottom Left|Turtle Rock - Eye Bridge - Bottom Right|" +
            "Turtle Rock - Eye Bridge - Top Left|Turtle Rock - Eye Bridge - Top Right|Turtle Rock - Boss|Turtle Rock - Prize"),
        ("Ganons Tower", "Ganon's Tower - Bob's Torch|Ganon's Tower - DMs Room - Top Left|Ganon's Tower - DMs Room - Top Right|Ganon's Tower - DMs Room - Bottom Left|" +
            "Ganon's Tower - DMs Room - Bottom Right|Ganon's Tower - Randomizer Room - Top Left|Ganon's Tower - Randomizer Room - Top Right|" +
            "Ganon's Tower - Randomizer Room - Bottom Left|Ganon's Tower - Randomizer Room - Bottom Right|Ganon's Tower - Firesnake Room|Ganon's Tower - Map Chest|" +
            "Ganon's Tower - Big Chest|Ganon's Tower - Hope Room - Left|Ganon's Tower - Hope Room - Right|Ganon's Tower - Bob's Chest|Ganon's Tower - Tile Room|" +
            "Ganon's Tower - Compass Room - Top Left|Ganon's Tower - Compass Room - Top Right|Ganon's Tower - Compass Room - Bottom Left|" +
            "Ganon's Tower - Compass Room - Bottom Right|Ganon's Tower - Big Key Chest|Ganon's Tower - Big Key Room - Left|Ganon's Tower - Big Key Room - Right|" +
            "Ganon's Tower - Mini Helmasaur Room - Left|Ganon's Tower - Mini Helmasaur Room - Right|Ganon's Tower - Pre-Moldorm Chest|Ganon's Tower - Moldorm Chest"),
        ("Special", "Turtle Rock Medallion|Misery Mire Medallion|Waterfall Bottle|Pyramid Bottle"),
    };

    // (group, then "key=name*how many")
    public static readonly (string Group, string Items)[] Items =
    {
        ("Items", "ProgressiveBow=Progressive Bow*2|Boomerang=Blue Boomerang*1|RedBoomerang=Magical Boomerang*1|Hookshot=Hookshot*1|Mushroom=Mushroom*1|" +
            "Powder=Magic Powder*1|FireRod=Fire Rod*1|IceRod=Ice Rod*1|Bombos=Bombos*1|Ether=Ether*1|Quake=Quake*1|Lamp=Lamp*1|Hammer=Hammer*1|Shovel=Shovel*1|" +
            "OcarinaInactive=Flute*1|BugCatchingNet=Bug Catching Net*1|BookOfMudora=Book of Mudora*1|BottleWithRandom=Bottle (Random)*4|" +
            "CaneOfSomaria=Cane of Somaria*1|CaneOfByrna=Cane of Byrna*1|Cape=Magic Cape*1|MagicMirror=Magic Mirror*1|ProgressiveGlove=Progressive Glove*2|" +
            "PegasusBoots=Pegasus Boots*1|Flippers=Flippers*1|MoonPearl=Moon Pearl*1|HalfMagic=Half Magic*1|ProgressiveSword=Progressive Sword*4|" +
            "ProgressiveShield=Progressive Shield*3|ProgressiveArmor=Progressive Armor*2"),
        ("Hearts, Bombs, Arrows", "PieceOfHeart=Piece of Heart*24|BossHeartContainer=Heart Container*10|HeartContainer=Sanctuary Heart Container*1|Heart=Small Heart|" +
            "SmallMagic=Small Magic|Bomb=Single Bomb|ThreeBombs=Three Bombs*16|TenBombs=Ten Bombs*1|Arrow=Single Arrow*1|TenArrows=Ten Arrows*12"),
        ("Rupees", "OneRupee=One Rupee*2|FiveRupees=Five Rupees*4|TwentyRupees=Twenty Rupees*28|FiftyRupees=Fifty Rupees*7|OneHundredRupees=One Hundred Rupees*1|" +
            "ThreeHundredRupees=Three Hundred Rupees*5|Rupoor=Rupoor"),
        ("Goal and Clocks", "TriforcePiece=Triforce Piece|Triforce=Triforce|RedClock=Red Clock|BlueClock=Blue Clock|GreenClock=Green Clock|Nothing=Nothing"),
        ("One Level Only", "Bow=Bow|SilverArrowUpgrade=Silver Arrows|BowAndArrows=Bow and Arrows|BowAndSilverArrows=Bow and Silver Arrows|L1Sword=Fighter's Sword|" +
            "L1SwordAndShield=Fighter's Sword and Shield|MasterSword=Master Sword|L3Sword=Tempered Sword|L4Sword=Golden Sword|BlueShield=Fighter's Shield|" +
            "RedShield=Fire Shield|MirrorShield=Mirror Shield|BlueMail=Blue Mail|RedMail=Red Mail|PowerGlove=Power Glove|TitansMitt=Titan's Mitt|" +
            "OcarinaActive=Flute (Active)|QuarterMagic=Quarter Magic"),
        ("Bottles", "Bottle=Bottle (Empty)|BottleWithRedPotion=Bottle (Red Potion)|BottleWithGreenPotion=Bottle (Green Potion)|BottleWithBluePotion=Bottle (Blue Potion)|" +
            "BottleWithBee=Bottle (Bee)|BottleWithGoldBee=Bottle (Golden Bee)|BottleWithFairy=Bottle (Fairy)"),
        ("Upgrades", "BombUpgrade5=Bomb Upgrade (+5)|BombUpgrade10=Bomb Upgrade (+10)|ArrowUpgrade5=Arrow Upgrade (+5)|ArrowUpgrade10=Arrow Upgrade (+10)"),
        ("Small Keys", "KeyH2=Sewers Key*1|KeyP1=Eastern Palace Key|KeyP2=Desert Palace Key*1|KeyP3=Tower of Hera Key*1|KeyA1=Agahnim's Tower Key*2|" +
            "KeyD1=Palace of Darkness Key*6|KeyD2=Swamp Palace Key*1|KeyD3=Skull Woods Key*3|KeyD4=Thieves' Town Key*1|KeyD5=Ice Palace Key*2|" +
            "KeyD6=Misery Mire Key*3|KeyD7=Turtle Rock Key*4|KeyA2=Ganon's Tower Key*4"),
        ("Big Keys", "BigKeyH2=Sewers Big Key|BigKeyP1=Eastern Palace Big Key*1|BigKeyP2=Desert Palace Big Key*1|BigKeyP3=Tower of Hera Big Key*1|" +
            "BigKeyA1=Agahnim's Tower Big Key|BigKeyD1=Palace of Darkness Big Key*1|BigKeyD2=Swamp Palace Big Key*1|BigKeyD3=Skull Woods Big Key*1|" +
            "BigKeyD4=Thieves' Town Big Key*1|BigKeyD5=Ice Palace Big Key*1|BigKeyD6=Misery Mire Big Key*1|BigKeyD7=Turtle Rock Big Key*1|" +
            "BigKeyA2=Ganon's Tower Big Key*1"),
        ("Compasses", "CompassH2=Sewers Compass|CompassP1=Eastern Palace Compass*1|CompassP2=Desert Palace Compass*1|CompassP3=Tower of Hera Compass*1|" +
            "CompassA1=Agahnim's Tower Compass|CompassD1=Palace of Darkness Compass*1|CompassD2=Swamp Palace Compass*1|CompassD3=Skull Woods Compass*1|" +
            "CompassD4=Thieves' Town Compass*1|CompassD5=Ice Palace Compass*1|CompassD6=Misery Mire Compass*1|CompassD7=Turtle Rock Compass*1|" +
            "CompassA2=Ganon's Tower Compass*1"),
        ("Maps", "MapH2=Sewers Map*1|MapP1=Eastern Palace Map*1|MapP2=Desert Palace Map*1|MapP3=Tower of Hera Map*1|MapA1=Agahnim's Tower Map|" +
            "MapD1=Palace of Darkness Map*1|MapD2=Swamp Palace Map*1|MapD3=Skull Woods Map*1|MapD4=Thieves' Town Map*1|MapD5=Ice Palace Map*1|" +
            "MapD6=Misery Mire Map*1|MapD7=Turtle Rock Map*1|MapA2=Ganon's Tower Map*1"),
    };

    public const string Drops = "Bee=Bee Swarm|BeeGood=Good Bee|Heart=Heart*13|RupeeGreen=Green Rupee*9|RupeeBlue=Blue Rupee*7|RupeeRed=Red Rupee*6|BombRefill1=Bomb Refill (" +
        "1)*7|BombRefill4=Bomb Refill (4)*1|BombRefill8=Bomb Refill (8)*2|MagicRefillSmall=Small Magic Refill*6|MagicRefillFull=Full Magic Refill*3|A" +
        "rrowRefill5=Arrow Refill (5)*5|ArrowRefill10=Arrow Refill (10)*3|Fairy=Fairy*1";

    public static readonly (string Pack, int Slots)[] Packs = { ("0", 8), ("1", 8), ("2", 8), ("3", 8), ("4", 8), ("5", 8), ("6", 8), ("pull", 3), ("crab", 2), ("stun", 1), ("fish", 1) };
}
