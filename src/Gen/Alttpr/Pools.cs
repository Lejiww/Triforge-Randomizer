// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>How many of each item a seed holds when nothing says otherwise, in the order the site takes them.</summary>
internal static class Pools
{
    /// <summary>In a pool: a bottle, filled at random.</summary>
    public const Id AnyBottle = (Id)(-1);

    public static readonly (Id Item, int Count)[] Advancement = [
        (Id.L1Sword, 0), (Id.MasterSword, 0), (Id.ProgressiveSword, 4), (Id.BossHeartContainer, 10), (AnyBottle, 4),
        (Id.Bottle, 0), (Id.BottleWithRedPotion, 0), (Id.BottleWithGreenPotion, 0), (Id.BottleWithBluePotion, 0),
        (Id.BottleWithBee, 0), (Id.BottleWithGoldBee, 0), (Id.BottleWithFairy, 0), (Id.Bombos, 1), (Id.BookOfMudora, 1),
        (Id.Bow, 0), (Id.BowAndArrows, 0), (Id.CaneOfSomaria, 1), (Id.Cape, 1), (Id.Ether, 1), (Id.FireRod, 1), (Id.Flippers, 1),
        (Id.Hammer, 1), (Id.Hookshot, 1), (Id.IceRod, 1), (Id.Lamp, 1), (Id.MagicMirror, 1), (Id.MoonPearl, 1), (Id.Mushroom, 1),
        (Id.OcarinaInactive, 1), (Id.OcarinaActive, 0), (Id.PegasusBoots, 1), (Id.Powder, 1), (Id.PowerGlove, 0), (Id.Quake, 1),
        (Id.Shovel, 1), (Id.TitansMitt, 0), (Id.BowAndSilverArrows, 0), (Id.SilverArrowUpgrade, 0), (Id.ProgressiveGlove, 2),
        (Id.ProgressiveBow, 2), (Id.Triforce, 0), (Id.TriforcePiece, 0), (Id.PowerStar, 0), (Id.BugCatchingNet, 1),
        (Id.MirrorShield, 0), (Id.ProgressiveShield, 3), (Id.CaneOfByrna, 1), (Id.TenBombs, 1), (Id.HalfMagic, 1),
        (Id.QuarterMagic, 0),
    ];
    public static readonly (Id Item, int Count)[] Nice = [
        (Id.L3Sword, 0), (Id.L4Sword, 0), (Id.HeartContainer, 1), (Id.BlueShield, 0), (Id.ProgressiveArmor, 2), (Id.BlueMail, 0),
        (Id.Boomerang, 1), (Id.RedBoomerang, 1), (Id.RedShield, 0), (Id.RedMail, 0), (Id.BlueClock, 0), (Id.RedClock, 0),
        (Id.GreenClock, 0), (Id.OneHundredRupees, 1), (Id.ThreeHundredRupees, 5),
    ];
    public static readonly (Id Item, int Count)[] Junk = [
        (Id.PieceOfHeart, 24), (Id.BombUpgrade5, 0), (Id.BombUpgrade10, 0), (Id.ArrowUpgrade5, 0), (Id.ArrowUpgrade10, 0),
        (Id.Arrow, 1), (Id.TenArrows, 12), (Id.Bomb, 0), (Id.ThreeBombs, 16), (Id.OneRupee, 2), (Id.FiveRupees, 4),
        (Id.TwentyRupees, 28), (Id.TwentyRupees2, 0), (Id.FiftyRupees, 7), (Id.Heart, 0), (Id.SmallMagic, 0), (Id.Rupoor, 0),
    ];
    public static readonly (Id Item, int Count)[] Dungeon = [
        (Id.BigKeyA2, 1), (Id.BigKeyD1, 1), (Id.BigKeyD2, 1), (Id.BigKeyD3, 1), (Id.BigKeyD4, 1), (Id.BigKeyD5, 1),
        (Id.BigKeyD6, 1), (Id.BigKeyD7, 1), (Id.BigKeyA1, 0), (Id.BigKeyH2, 0), (Id.BigKeyP1, 1), (Id.BigKeyP2, 1),
        (Id.BigKeyP3, 1), (Id.KeyA2, 4), (Id.KeyD1, 6), (Id.KeyD2, 1), (Id.KeyD3, 3), (Id.KeyD4, 1), (Id.KeyD5, 2), (Id.KeyD6, 3),
        (Id.KeyD7, 4), (Id.KeyA1, 2), (Id.KeyH2, 1), (Id.KeyP1, 0), (Id.KeyP2, 1), (Id.KeyP3, 1), (Id.MapA2, 1), (Id.MapD1, 1),
        (Id.MapD2, 1), (Id.MapD3, 1), (Id.MapD4, 1), (Id.MapD5, 1), (Id.MapD6, 1), (Id.MapD7, 1), (Id.MapA1, 0), (Id.MapH2, 1),
        (Id.MapP1, 1), (Id.MapP2, 1), (Id.MapP3, 1), (Id.CompassA2, 1), (Id.CompassD1, 1), (Id.CompassD2, 1), (Id.CompassD3, 1),
        (Id.CompassD4, 1), (Id.CompassD5, 1), (Id.CompassD6, 1), (Id.CompassD7, 1), (Id.CompassA1, 0), (Id.CompassH2, 0),
        (Id.CompassP1, 1), (Id.CompassP2, 1), (Id.CompassP3, 1),
    ];

    /// <summary>What the enemies drop.</summary>
    public static readonly (string Drop, int Count)[] Drops =
    [
        ("Heart", 13), ("RupeeGreen", 9), ("RupeeBlue", 7), ("RupeeRed", 6), ("BombRefill1", 7), ("BombRefill4", 1),
        ("BombRefill8", 2), ("MagicRefillSmall", 6), ("MagicRefillFull", 3), ("ArrowRefill5", 5), ("ArrowRefill10", 3),
        ("Fairy", 1), ("BeeGood", 0), ("Bee", 0),
    ];
}
