// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>How much a pool holds, and how far the progressive items may go in it.</summary>
internal sealed record Difficulty
{
    public Thing[] Base { get; init; }
    public Thing[] Bottled { get; init; }
    public int BottleCount { get; init; } = 4;
    public Thing[] ProgressiveShield { get; init; } = Many(Thing.ProgressiveShield, 3);
    public Thing[] BasicShield { get; init; }
    public Thing[] ProgressiveArmor { get; init; } = Many(Thing.ProgressiveMail, 2);
    public Thing[] BasicArmor { get; init; }
    public Thing[] Swordless { get; init; } = Many(Thing.Rupees20, 4);
    public Thing[] ProgressiveMagic { get; init; } = [Thing.MagicUpgrade12, Thing.Rupees300];
    public Thing[] BasicMagic { get; init; } = [Thing.MagicUpgrade12, Thing.Rupees300];
    public Thing[] ProgressiveSword { get; init; } = Many(Thing.ProgressiveSword, 4);
    public Thing[] BasicSword { get; init; }
    public Thing[] ProgressiveBow { get; init; } = Many(Thing.ProgressiveBow, 2);
    public Thing[] BasicBow { get; init; } = Many(Thing.Bow, 2);
    public Thing[] TimedOhko { get; init; } = Many(Thing.GreenClock, 25);
    public Thing[] TimedOther { get; init; } = [.. Many(Thing.GreenClock, 20), .. Many(Thing.BlueClock, 10), .. Many(Thing.RedClock, 10)];
    public Thing[] UniversalKeys { get; init; }
    public Thing[][] Extras { get; init; }
    public int Swords { get; init; }
    public int Shields { get; init; }
    public int Armors { get; init; }
    public int Bows { get; init; }
    public int Bottles { get; init; } = 4;
    public int HeartPieces { get; init; }
    public int BossHearts { get; init; }

    public static readonly Thing[] Always =
        [Thing.Bombos, Thing.BookOfMudora, Thing.CaneOfSomaria, Thing.Ether, Thing.FireRod, Thing.Flippers, Thing.Flute, Thing.Hammer, Thing.Hookshot, Thing.IceRod,
            Thing.Lamp, Thing.Cape, Thing.MagicPowder, Thing.Mushroom, Thing.PegasusBoots, Thing.Quake, Thing.Shovel, Thing.BugCatchingNet, Thing.CaneOfByrna,
            Thing.BlueBoomerang, Thing.RedBoomerang];

    private static Thing[] Many(Thing thing, int count) => Enumerable.Repeat(thing, count).ToArray();

    private static readonly Thing[] s_bottles = [Thing.Bottle, Thing.BottleRedPotion, Thing.BottleGreenPotion, Thing.BottleBluePotion, Thing.BottleFairy, Thing.BottleBee,
        Thing.BottleGoodBee], s_hardBottles = s_bottles.Where(b => b != Thing.BottleFairy).ToArray();

    private static readonly Thing[] s_base = [Thing.SingleArrow, Thing.SanctuaryHeartContainer, Thing.Arrows10, Thing.Bombs10, .. Many(Thing.Rupees300, 3),
        .. Many(Thing.BossHeartContainer, 10), .. Many(Thing.PieceOfHeart, 24)];

    private static readonly Thing[][] s_extras =
    [
        [Thing.Rupees100, Thing.Rupees300, Thing.Rupees50, .. Many(Thing.Arrows10, 6), .. Many(Thing.Bombs3, 6)],
        [.. Many(Thing.Bombs3, 10), .. Many(Thing.Rupees50, 2), .. Many(Thing.Arrows10, 2), Thing.Rupee1],
        [.. Many(Thing.Rupees50, 4), .. Many(Thing.Rupees20, 3), Thing.Arrows10, Thing.Rupee1, Thing.Rupees5],
        [.. Many(Thing.Arrows10, 2), .. Many(Thing.Rupees20, 2), Thing.Rupees5],
        [.. Many(Thing.Rupees20, 23), .. Many(Thing.Rupees5, 2)],
    ];

    private static readonly Thing[] s_fewKeys = [.. Many(Thing.SmallKeyUniversal, 13), .. Many(Thing.Rupees5, 16)];

    public static readonly Dictionary<string, Difficulty> All = new()
    {
        ["easy"] = new()
        {
            Base = [Thing.SanctuaryHeartContainer, Thing.Lamp, .. Many(Thing.Rupees300, 5), .. Many(Thing.BossHeartContainer, 10), .. Many(Thing.PieceOfHeart, 24)],
            Bottled = s_bottles, BottleCount = 8, ProgressiveShield = Many(Thing.ProgressiveShield, 6),
            BasicShield = [Thing.BlueShield, Thing.RedShield, Thing.MirrorShield, Thing.BlueShield, Thing.RedShield, Thing.MirrorShield],
            ProgressiveArmor = Many(Thing.ProgressiveMail, 4), BasicArmor = [Thing.BlueMail, Thing.RedMail, Thing.BlueMail, Thing.RedMail],
            Swordless = Many(Thing.Rupees20, 8), ProgressiveMagic = Many(Thing.MagicUpgrade12, 2), BasicMagic = [Thing.MagicUpgrade12, Thing.MagicUpgrade14],
            ProgressiveSword = Many(Thing.ProgressiveSword, 8),
            BasicSword = [Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword, Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword, Thing.FighterSword],
            ProgressiveBow = Many(Thing.ProgressiveBow, 4), BasicBow = [Thing.Bow, Thing.SilverBow, Thing.Bow, Thing.SilverBow],
            UniversalKeys = Many(Thing.SmallKeyUniversal, 29),
            Extras =
            [
                [.. Many(Thing.PieceOfHeart, 12), .. Many(Thing.Rupees300, 3)],
                [Thing.Rupees100, .. Many(Thing.Arrows10, 7), .. Many(Thing.Bombs3, 7)],
                [.. Many(Thing.Bombs3, 7), Thing.Rupee1, Thing.Rupees50, Thing.Bombs10],
                [.. Many(Thing.Rupees50, 2), .. Many(Thing.Bombs3, 2), Thing.Arrows10],
                [.. Many(Thing.Rupees50, 4), .. Many(Thing.Rupees20, 14), Thing.Rupee1, .. Many(Thing.Arrows10, 4), .. Many(Thing.Rupees5, 2)],
            ],
            Swords = 8, Shields = 6, Armors = 4, Bows = 4, Bottles = 8, HeartPieces = 36, BossHearts = 10,
        },
        ["normal"] = new()
        {
            Base = s_base, Bottled = s_bottles, BasicShield = [Thing.BlueShield, Thing.RedShield, Thing.MirrorShield], BasicArmor = [Thing.BlueMail, Thing.RedMail],
            BasicSword = [Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword], BasicBow = [Thing.Bow, Thing.SilverBow],
            UniversalKeys = [.. Many(Thing.SmallKeyUniversal, 19), .. Many(Thing.Rupees20, 10)], Extras = s_extras,
            Swords = 4, Shields = 3, Armors = 2, Bows = 2, HeartPieces = 24, BossHearts = 10,
        },
        ["hard"] = new()
        {
            Base = s_base, Bottled = s_hardBottles, BasicShield = [Thing.BlueShield, Thing.RedShield, Thing.RedShield], BasicArmor = [Thing.BlueMail, Thing.BlueMail],
            BasicSword = [Thing.FighterSword, Thing.MasterSword, Thing.MasterSword, Thing.TemperedSword], UniversalKeys = s_fewKeys, Extras = s_extras,
            Swords = 3, Shields = 2, Armors = 1, Bows = 1, HeartPieces = 16, BossHearts = 6,
        },
        ["expert"] = new()
        {
            Base = s_base, Bottled = s_hardBottles, BasicShield = Many(Thing.BlueShield, 3), BasicArmor = Many(Thing.Rupees20, 2),
            BasicSword = [Thing.FighterSword, Thing.FighterSword, Thing.MasterSword, Thing.MasterSword], UniversalKeys = s_fewKeys, Extras = s_extras,
            TimedOhko = [.. Many(Thing.GreenClock, 20), .. Many(Thing.RedClock, 5)],
            Swords = 2, Shields = 1, Armors = 0, Bows = 1, HeartPieces = 8, BossHearts = 2,
        },
    };
}
