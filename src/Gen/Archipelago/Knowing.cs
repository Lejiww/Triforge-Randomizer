// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What a player can do with what they have, as the rules ask it.</summary>
internal class Knowing
{
    protected readonly World world;
    protected readonly int player;

    public Knowing(World world) => (this.world, player) = (world, world.Player);

    protected Wishes Options => world.Options;

    public bool IsNotBunny(State state, Region region) =>
        state.Has(player, Thing.MoonPearl) || (Options.Mode != "inverted" ? region.IsLightWorld : region.IsDarkWorld);

    public bool CanBombClip(State state, Region region) => CanUseBombs(state) && IsNotBunny(state, region) && state.Has(player, Thing.PegasusBoots);

    public bool CanBuyUnlimited(State state, Thing item)
    {
        foreach (var shop in world.Shops)
            if (shop.HasUnlimited(item) && shop.Region.CanReach(state))
                return true;
        return false;
    }

    public bool CanBuy(State state, Thing item)
    {
        foreach (var shop in world.Shops)
            if (shop.Has(item) && shop.Region.CanReach(state))
                return true;
        return false;
    }

    public bool CanShootArrows(State state, int count = 0) => (state.Has(player, Thing.Bow) || state.Has(player, Thing.SilverBow))
        && (Options.RetroBow ? CanBuy(state, Thing.SingleArrow) : CanHoldArrows(state, count));

    public bool HasTriforcePieces(State state) => state.Count(player, Thing.TriforcePiece) + state.Count(player, Thing.PowerStar) >= world.TreasureHuntRequired;

    public bool HasCrystals(State state, int count) => state.Count(player, Items.Crystals) >= count;

    public bool HasBottle(State state) => state.Count(player, Items.Bottles) > 0;

    public bool CanLiftRocks(State state) => state.Has(player, Thing.PowerGlove) || state.Has(player, Thing.TitansMitts);

    public bool CanLiftHeavyRocks(State state) => state.Has(player, Thing.TitansMitts);

    private int BottleCount(State state) => Math.Min(world.Difficulty.Bottles, state.Count(player, Items.Bottles));

    // (the hearts that may matter are the only ones counted)
    public bool HasHearts(State state, int count) =>
        Math.Min(state.Count(player, Thing.BossHeartContainer), world.LogicalHeartContainers) + state.Count(player, Thing.SanctuaryHeartContainer)
        + Math.Min(state.Count(player, Thing.PieceOfHeart), world.LogicalHeartPieces) / 4 + 3 >= count;

    /// <summary>The whole of the magic Link has, the potions with it.</summary>
    public bool CanExtendMagic(State state, int needed = 16, bool full = false)
    {
        int magic = state.Has(player, Thing.MagicUpgrade14) ? 32 : state.Has(player, Thing.MagicUpgrade12) ? 16 : 8;
        if (CanBuyUnlimited(state, Thing.GreenPotion) || CanBuyUnlimited(state, Thing.BluePotion))
        {
            int bottles = BottleCount(state);
            magic += Options.ItemFunctionality switch
            {
                "hard" when !full => magic * bottles / 2,
                "expert" when !full => magic * bottles / 4,
                _ => magic * bottles,
            };
        }
        return magic >= needed;
    }

    public bool CanHoldArrows(State state, int count)
    {
        if (Options.ShuffleCapacityUpgrades == "off")
            return count <= 30 || state.Has(player, Thing.CapacityUpgradeShop);
        if (count == 0)
            return true;
        if (state.Has(player, Thing.ArrowUpgrade70))
            return count <= 70;
        int fives = state.Count(player, Thing.ArrowUpgrade5);
        return Math.Min(70, 30 + fives * 5 + state.Count(player, Thing.ArrowUpgrade10) * 10 + Math.Max(0, (fives - 6) * 10)) >= count;
    }

    public bool CanUseBombs(State state, int count = 1)
    {
        int fives = state.Count(player, Thing.BombUpgrade5);
        int bombs = (Options.BomblessStart ? 0 : 10) + fives * 5 + state.Count(player, Thing.BombUpgrade10) * 10 + state.Count(player, Thing.BombUpgrade50) * 50
            + Math.Max(0, (fives - 6) * 10);
        if (Options.ShuffleCapacityUpgrades == "off" && state.Has(player, Thing.CapacityUpgradeShop))
            bombs += 40;
        return bombs >= Math.Min(count, 50);
    }

    public bool CanBombOrBonk(State state) => state.Has(player, Thing.PegasusBoots) || CanUseBombs(state);

    public bool CanActivateCrystalSwitch(State state) => HasMeleeWeapon(state) || CanUseBombs(state) || CanShootArrows(state)
        || state.HasAny(player, Thing.Hookshot, Thing.CaneOfSomaria, Thing.CaneOfByrna, Thing.FireRod, Thing.IceRod, Thing.BlueBoomerang, Thing.RedBoomerang);

    public bool CanKillMostThings(State state, int enemies = 5) => Options.EnemyShuffle
        ? HasMeleeWeapon(state) && state.Has(player, Thing.CaneOfSomaria) && state.Has(player, Thing.CaneOfByrna) && CanExtendMagic(state) && CanShootArrows(state)
            && state.Has(player, Thing.FireRod) && CanUseBombs(state, enemies * 4)
        : HasMeleeWeapon(state) || state.Has(player, Thing.CaneOfSomaria) || state.Has(player, Thing.CaneOfByrna) && (enemies < 6 || CanExtendMagic(state))
            || CanShootArrows(state) || state.Has(player, Thing.FireRod) || Options.EnemyHealth is "easy" or "default" && CanUseBombs(state, enemies * 4);

    /// <summary>The castle's guards at the start of Standard: never shuffled.</summary>
    public bool CanKillStandardStart(State state, int enemies = 5) => HasMeleeWeapon(state) || state.Has(player, Thing.CaneOfSomaria)
        || state.Has(player, Thing.CaneOfByrna) && (enemies < 6 || CanExtendMagic(state)) || state.HasAny(player, Thing.Bow, Thing.ProgressiveBow)
        || state.Has(player, Thing.FireRod) || CanUseBombs(state, enemies);

    public bool CanGetGoodBee(State state)
    {
        var cave = world.Region("Good Bee Cave");
        return HasBottle(state) && state.Has(player, Thing.BugCatchingNet) && (state.Has(player, Thing.PegasusBoots) || HasSword(state) && state.Has(player, Thing.Quake))
            && cave.CanReach(state) && IsNotBunny(state, cave);
    }

    public bool CanRetrieveTablet(State state) =>
        state.Has(player, Thing.BookOfMudora) && (HasBeamSword(state) || Options.Swordless && state.Has(player, Thing.Hammer));

    public bool HasSword(State state) => state.HasAny(player, Thing.FighterSword, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword);
    public bool HasBeamSword(State state) => state.HasAny(player, Thing.MasterSword, Thing.TemperedSword, Thing.GoldenSword);
    public bool HasMeleeWeapon(State state) => HasSword(state) || state.Has(player, Thing.Hammer);
    public bool HasFireSource(State state) => state.Has(player, Thing.FireRod) || state.Has(player, Thing.Lamp);
    public bool CanMeltThings(State state) => state.Has(player, Thing.FireRod) || state.Has(player, Thing.Bombos) && (Options.Swordless || HasSword(state));
    public bool HasMiseryMireMedallion(State state) => HasMedallion(state, world.Medallions.Mire);
    public bool HasTurtleRockMedallion(State state) => HasMedallion(state, world.Medallions.TurtleRock);

    private bool HasMedallion(State state, Thing medallion) => medallion != Thing.Nothing ? state.Has(player, medallion)
        : world.Guess == Guess.Best ? state.HasAny(player, Thing.Ether, Thing.Bombos, Thing.Quake)
        : state.Has(player, Thing.Ether) && state.Has(player, Thing.Bombos) && state.Has(player, Thing.Quake);

    public bool CanBootsClipLw(State state) => state.Has(player, Thing.PegasusBoots) && (Options.Mode != "inverted" || state.Has(player, Thing.MoonPearl));
    public bool CanBootsClipDw(State state) => state.Has(player, Thing.PegasusBoots) && (Options.Mode == "inverted" || state.Has(player, Thing.MoonPearl));

    public bool CanGetGlitchedSpeedDw(State state) => CanBootsClipDw(state) && (state.Has(player, Thing.Hookshot) || HasSword(state));

    /// <summary>So many keys of a dungeon (when any key opens any door: a shop that sells them).</summary>
    public bool HasKey(State state, Thing key, int count = 1) => Options.GlitchesRequired == "no_logic"
        || (Options.SmallKeyShuffle == "universal" ? CanBuyUnlimited(state, Thing.SmallKeyUniversal) : state.Has(player, key, count))
        // (at best, a key found opens the very door that is asked: which ones were opened is not known)
        || world.Guess == Guess.Best && state.HasAny(player, key, Thing.SmallKeyUniversal);
}
