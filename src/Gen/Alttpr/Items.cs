// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>Items in hand, and what can be done with them.</summary>
internal sealed class Items
{
    private static readonly int Names = Enum.GetValues<Id>().Length;
    private static readonly bool[] IsKey = Enum.GetNames<Id>().Select((_, i) => ((Id)i).ToString().StartsWith("Key", StringComparison.Ordinal)).ToArray();
    private static readonly Id[] Bottles =
    [
        Id.Bottle, Id.BottleWithRedPotion, Id.BottleWithGreenPotion, Id.BottleWithBluePotion, Id.BottleWithBee, Id.BottleWithFairy, Id.BottleWithGoldBee,
    ];
    private static readonly Id[] Hearts = [Id.HeartContainerNoAnimation, Id.BossHeartContainer, Id.HeartContainer];

    private readonly int[] _counts;
    public int Count { get; private set; }

    public Items() => _counts = new int[Names];
    public Items(IEnumerable<Item> items) : this()
    {
        foreach (var item in items)
            Add(item);
    }
    private Items(Items other) => (_counts, Count) = ((int[])other._counts.Clone(), other.Count);

    public Items Copy() => new(this);

    public Items Add(Item item)
    {
        _counts[(int)item.Id]++;
        Count++;
        return this;
    }

    public Items Remove(Id id)
    {
        if (_counts[(int)id] > 0)
        {
            _counts[(int)id]--;
            Count--;
        }
        return this;
    }

    /// <summary>These and those, together: new ones.</summary>
    public Items Merge(Items others)
    {
        var all = Copy();
        for (int i = 0; i < Names; i++)
            all._counts[i] += others._counts[i];
        all.Count += others.Count;
        return all;
    }

    public Items Merge(IEnumerable<Item> others)
    {
        var all = Copy();
        foreach (var item in others)
            all.Add(item);
        return all;
    }

    public bool Has(Id id, int? atLeast = 1)
    {
        if (atLeast == 0)
            return true;
        if (atLeast == null)
            return false;
        // (keys on sale are for every dungeon, and there is no end to them)
        if (IsKey[(int)id] && _counts[(int)Id.ShopKey] > 0)
            return true;
        return _counts[(int)id] >= atLeast;
    }

    /// <summary>One when it is there, to be counted with others.</summary>
    public int One(Id id) => Has(id) ? 1 : 0;

    public bool CanLiftRocks() => Has(Id.PowerGlove) || Has(Id.ProgressiveGlove) || Has(Id.TitansMitt);
    public bool CanLiftDarkRocks() => Has(Id.TitansMitt) || Has(Id.ProgressiveGlove, 2);
    public bool CanLightTorches() => Has(Id.FireRod) || Has(Id.Lamp);
    public bool CanMeltThings(World world) => Has(Id.FireRod) || (Has(Id.Bombos) && (world.Text("mode.weapons") == "swordless" || HasSword()));
    public bool CanFly(World world) => Has(Id.OcarinaActive) || (Has(Id.OcarinaInactive) && CanActivateOcarina(world));

    private bool CanActivateOcarina(World world) => !world.IsInverted
        || Has(Id.MoonPearl) && (Has(Id.DefeatAgahnim) || (Has(Id.Hammer) && CanLiftRocks()) || CanLiftDarkRocks());

    public bool CanSpinSpeed() => Has(Id.PegasusBoots) && (HasSword() || Has(Id.Hookshot));
    public bool CanAcquireFairy(World world) => world.On("rom.CatchableFairies", true);
    public bool CanBunnyRevive(World world) => HasABottle() && Has(Id.BugCatchingNet) && CanAcquireFairy(world);

    public bool CanShootArrows(World world, int minLevel = 1) => minLevel == 2
        ? Has(Id.BowAndSilverArrows)
            || (Has(Id.ProgressiveBow, 2) && (!world.On("rom.rupeeBow") || Has(Id.ShopArrow)))
            || (Has(Id.SilverArrowUpgrade) && (Has(Id.Bow) || Has(Id.BowAndArrows) || Has(Id.ProgressiveBow)))
        : ((Has(Id.Bow) || Has(Id.ProgressiveBow)) && (!world.On("rom.rupeeBow") || Has(Id.ShopArrow) || Has(Id.SilverArrowUpgrade)))
            || Has(Id.BowAndArrows)
            || Has(Id.BowAndSilverArrows);

    public bool CanBlockLasers() => Has(Id.MirrorShield) || Has(Id.ProgressiveShield, 3);

    /// <summary>Enough magic, the bottles' too, for so many of its bars.</summary>
    public bool CanExtendMagic(World world = null, double bars = 2.0)
    {
        double refill = world == null ? 1.0 : Math.Min(1.0, world.Number("rom.BottleFill.Magic", 0x80) / (double)0x80);
        double own = Has(Id.QuarterMagic) ? 4 : Has(Id.HalfMagic) ? 2 : 1;
        return own + own * BottleCount() * refill >= bars;
    }

    public bool HasHealth(double minimum) => _counts[(int)Id.PieceOfHeart] * .25 + Hearts.Sum(h => _counts[(int)h]) >= minimum;

    public bool CanKillEscapeThings(World world) => Has(Id.UncleSword)
        || Has(Id.CaneOfSomaria)
        || (Has(Id.TenBombs) && world.Text("enemizer.enemyHealth", "default") == "default")
        || (Has(Id.CaneOfByrna) && world.Text("enemizer.enemyHealth", "default") == "default")
        || CanShootArrows(world)
        || Has(Id.Hammer)
        || Has(Id.FireRod)
        || world.On("ignoreCanKillEscapeThings");

    public bool CanKillMostThings(World world, int enemies = 5) => HasSword()
        || Has(Id.CaneOfSomaria)
        || (CanBombThings() && enemies < 6 && world.Text("enemizer.enemyHealth", "default") == "default")
        || (Has(Id.CaneOfByrna) && (enemies < 6 || CanExtendMagic()) && world.Text("enemizer.enemyHealth", "default") == "default")
        || CanShootArrows(world)
        || Has(Id.Hammer)
        || Has(Id.FireRod);

    public bool CanBombThings() => true;
    public bool CanGetGoodBee() => Has(Id.BugCatchingNet) && HasABottle() && (Has(Id.PegasusBoots) || (HasSword() && Has(Id.Quake)));

    public bool HasSword(int minLevel = 1) => minLevel switch
    {
        4 => Has(Id.ProgressiveSword, 4) || (Has(Id.UncleSword) && Has(Id.ProgressiveSword, 3)) || Has(Id.L4Sword),
        3 => Has(Id.ProgressiveSword, 3) || (Has(Id.UncleSword) && Has(Id.ProgressiveSword, 2)) || Has(Id.L3Sword) || Has(Id.L4Sword),
        2 => Has(Id.ProgressiveSword, 2) || (Has(Id.UncleSword) && Has(Id.ProgressiveSword)) || Has(Id.L2Sword) || Has(Id.MasterSword)
            || Has(Id.L3Sword) || Has(Id.L4Sword),
        _ => Has(Id.ProgressiveSword) || Has(Id.UncleSword) || Has(Id.L1Sword) || Has(Id.L1SwordAndShield) || Has(Id.L2Sword)
            || Has(Id.MasterSword) || Has(Id.L3Sword) || Has(Id.L4Sword),
    };

    public bool HasArmor(int minLevel = 1) => minLevel == 2
        ? Has(Id.ProgressiveArmor, 2) || Has(Id.RedMail)
        : Has(Id.ProgressiveArmor) || Has(Id.BlueMail) || Has(Id.RedMail);

    public bool HasBottle(int atLeast = 1) => BottleCount() >= atLeast;
    public int BottleCount() => Bottles.Sum(b => _counts[(int)b]);
    public bool HasABottle() => BottleCount() > 0;
}
