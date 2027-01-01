namespace Randomizer.Roms;

/// <summary>
/// What a randomized ROM says of its seed, read where its game reads it: the items, the dungeons' prizes, the medallions,
/// and the rules. alttpr.com's and Archipelago's ROMs share most of their tables; where they do not, the ROM's own
/// (<see cref="RomImage.Archipelago"/>) is asked.
/// </summary>
internal static class SeedRom
{
    /// <summary>The items (and "special": prizes, medallions, the fairies' bottles), all that the ROM says of them; what
    /// it does not say or the mod does not know goes in <paramref name="problems"/>.</summary>
    public static void ReadItems(RomImage rom, Seed seed, List<string> problems)
    {
        seed.Items.Clear();
        seed.Special.Clear();
        var locations = RomLocations.Of(rom).ToList();
        int unsaid = 0;
        foreach (var location in locations)
        {
            int number = rom.Byte(RomLocations.At(location, rom.Archipelago), -1);
            if (number < 0)
                unsaid++;
            else if (Named(number, location) is { } item)
                seed.Items[location] = item;
            else
                problems.Add($"an item the mod does not know (0x{number:x2})");
        }
        foreach (var (pot, item) in Alttpr.Doors.Pots.Read(rom))
            if (item != null)
                seed.Items[pot] = item;
            else
                problems.Add("something in a pot the mod does not know");
        if (unsaid > 0)
            problems.Add(unsaid == locations.Count ? "no items in the file" : $"{unsaid} locations the file says nothing of");

        // (a prize that is not written stays the original game's: alttpr.com's "None"; Archipelago's beta may have any item there)
        foreach (var (location, place, original) in RomLocations.Prizes)
            if (BetaRom.PrizesShuffled(rom))
                seed.Special[location] = seed.Items.GetValueOrDefault(location, "Nothing");
            else if ((Prize(rom, place) ?? (rom.Has(PrizeBits + place) ? null : original)) is { } prize)
                seed.Items[location] = seed.Special[location] = prize;
            else
                problems.Add("a dungeon's prize the file says nothing of");
        // (a patch leaves out the one the original game asks for)
        foreach (var (name, at, own) in new[] { ("Misery Mire Medallion", 0x180022, 1), ("Turtle Rock Medallion", 0x180023, 2) })
            if (rom.Byte(at, own) is >= 0 and <= 2 and var m)
                seed.Special[name] = new[] { "Bombos", "Ether", "Quake" }[m];
        foreach (var (name, at) in new[] { ("Waterfall Bottle", 0x348ff), ("Pyramid Bottle", 0x3493b) })
            if (RomItems.Name(rom.Byte(at, -1)) is { } bottle)
                seed.Special[name] = bottle;
    }

    // (a dungeon's own item is written without its dungeon where it could not leave it)
    private static string Named(int number, string location) => RomItems.Name(number) is not { } name ? null
        : number is 0x24 or 0x25 or 0x32 or 0x33 or RomItems.KeyRing && RomLocations.Dungeon(location) is { } dungeon ? name + dungeon : name;

    // A prize's tables: its bit in Link's crystals or pendants, and whether it is a crystal.
    private const int PrizeBits = 0x1209b, PrizeKinds = 0x180050;

    private static string Prize(RomImage rom, int place)
    {
        if (!rom.Has(PrizeBits + place) || !rom.Has(PrizeKinds + place))
            return null;
        int bit = rom.Byte(PrizeBits + place);
        if (rom.Byte(PrizeKinds + place) != 0x40)
            return bit switch { 4 => "PendantOfCourage", 2 => "PendantOfPower", 1 => "PendantOfWisdom", _ => null };
        return bit switch
        {
            0x02 => "Crystal1", 0x10 => "Crystal2", 0x40 => "Crystal3", 0x20 => "Crystal4", 0x04 => "Crystal5", 0x01 => "Crystal6", 0x08 => "Crystal7", _ => null,
        };
    }

    // ---- the rules ------------------------------------------------------------------------------------------------
    // Link's first save (what the site calls the initial SRAM; Archipelago's only from Link's own things on).
    private const int FirstSave = 0x183000;
    // An item, how many count, the one given after, an empty byte; 0xff ends.
    private const int Substitutions = 0x184000;

    /// <summary>A byte of the save a new game starts with, by its place in the save (0x340: the bow...), 0 when not said.</summary>
    public static int Start(RomImage rom, int at) => rom.Byte(FirstSave + (rom.Archipelago ? at - 0x340 : at));

    /// <summary>The rules the ROM plays by.</summary>
    public static GameRules Rules(RomImage rom, IReadOnlyDictionary<string, string> items)
    {
        bool ap = rom.Archipelago;
        int need = rom.Byte(ap ? 0x18003e : 0x1801a8, 4);
        int pieces = rom.Word(ap ? 0x180163 : 0x180167);
        bool pedestal = items.GetValueOrDefault("Master Sword Pedestal") == "Triforce";
        var rules = new GameRules
        {
            Start = rom.Flag(0x18004a) ? StoryStart.Inverted
                : (ap ? rom.Byte(0x180032, 1) == 0 : rom.Has(FirstSave + 0x3c5) && Start(rom, 0x3c5) == 0) ? StoryStart.Rain : StoryStart.Open,
            RupeeBow = rom.Flag(0x180175),
            UniversalKeys = rom.Flag(0x180172),
            Ganon = need switch
            {
                0 => GanonNeeds.Nothing, 2 => GanonNeeds.Dungeons, 3 => GanonNeeds.CrystalsAndAgahnim, 4 => GanonNeeds.Crystals,
                5 => GanonNeeds.Pieces, 6 when ap => GanonNeeds.Pedestal, 7 => GanonNeeds.CrystalsAndBosses, 8 => GanonNeeds.Bosses,
                9 => GanonNeeds.DungeonsWithoutAgahnim, 10 => GanonNeeds.Items, 11 => GanonNeeds.Everything, _ => GanonNeeds.Never,
            },
            TowerCrystals = Math.Min(rom.Byte(ap ? 0x18005e : 0x18019a, 7), 7),
            GanonCrystals = Math.Min(rom.Byte(ap ? 0x18005f : 0x1801a6, 7), 7),
            PyramidOpen = ap ? rom.Flag(0x18008b) : (Start(rom, 0x2db) & 0x20) != 0,
            Swordless = ap ? rom.Byte(0x180043) == 0xff : Start(rom, 0x359) == 0xff,
            Strength = Strength(rom), TerrorpinsWander = RomEnemies.TerrorpinsWander(rom),
            DungeonItemsAnywhere = (rom.Byte(0x180045) & 0x0f) != 0,
        };
        // the pieces make the Triforce: at Ganon's (he needs them), else at Murahdahla's
        rules.Win = pedestal ? Victory.Pedestal : pieces > 0 && rules.Ganon != GanonNeeds.Pieces ? Victory.Murahdahla : Victory.Ganon;
        rules.PiecesRequired = rules.HasPieces ? pieces : 0;   // (0xffff: only counted, a number nobody reaches)

        ItemLimit Limit(int at, ItemLimit absent) => rom.Has(at, 2) ? new(rom.Byte(at), rom.Byte(at + 1)) : absent;
        rules.Swords = Limit(0x180090, rules.Swords);
        // (Archipelago writes the number of its Master Sword, which its game gives as the first sword's)
        if (rules.Swords.Past == 0x50)
            rules.Swords.Past = 0x01;
        rules.Shields = Limit(0x180092, rules.Shields);
        rules.Mails = Limit(0x180094, rules.Mails);
        rules.Bottles = rom.Byte(0x180096, rules.Bottles);
        if (rom.Has(0x180097) && RomItems.Name(rom.Byte(0x180097)) is { } past)
            rules.BottlePast = past;
        rules.Bows = Limit(0x180098, rules.Bows);

        // (Archipelago says the bombs and arrows Link can carry, and counts what is added; the site has them in the first save)
        rules.Bombs = ap ? rom.Byte(0x180034, 10) : rom.Has(FirstSave + 0x370) ? Start(rom, 0x370) : 10;
        rules.Arrows = ap ? rom.Byte(0x180035, 30) : rom.Has(FirstSave + 0x371) ? Start(rom, 0x371) : 30;
        rules.DashWithoutBoots = rom.Byte(0x18008e) == 1;
        rules.UpgradeRefills = new[] { rom.Byte(0x180080), rom.Byte(0x180081), rom.Byte(0x180082), rom.Byte(0x180083) };
        rules.Rupoor = rom.Has(0x180036, 2) ? rom.Word(0x180036) : 10;
        for (int at = Substitutions; rom.Has(at, 4) && rom.Byte(at) != 0xff; at += 4)
            if (RomItems.Name(rom.Byte(at)) is { } item && RomItems.Name(rom.Byte(at + 2)) is { } instead)
                rules.Past.Add(new() { Item = item, Count = rom.Byte(at + 1), Instead = instead });
        rules.PiecesWinAtOnce = rules.HasPieces && !rom.Flag(0x180194, absent: true);
        rules.NothingLooksLikeAnother = ap;
        rules.Powers = Powers(rom);
        rules.LitSewers = rom.Flag(0x180038, absent: true);
        if (ap)
            (rules.LitLightWorld, rules.LitDarkWorld) = (rom.Flag(0x180039), rom.Flag(0x18003a));
        rules.MenuAfterBoss = rom.Flag(0x180042);
        rules.DigsForPrize = rom.Byte(0x180020, 15);
        rules.SmithsGiveAtOnce = rom.Flag(0x180029, absent: true);
        rules.GroundFinds = rom.Bytes(0x180100, 64)?.Select(b => (int)b).ToList() ?? s_groundFinds.ToList();
        rules.CastleDoorsBlocked = rom.Flag(0x18008a);
        rules.TowerShutInRain = rom.Byte(0x180169, ap ? 0 : 1) == 1;
        rules.UncleHasSword = rom.Byte(0x6d263, 0x0a) != 0;
        rules.UncleHasShield = rom.Byte(0x6d253, 0xf9) != 0;
        (rules.UncleRefills, rules.EscapeEndless, rules.UncleRupees) = (rom.Byte(0x18004e), rom.Byte(0x18004d), rom.Word(0x180183, 300));
        rules.EscapeRefills = Enumerable.Range(0x180185, 9).Select(at => rom.Byte(at)).ToList();
        rules.SpikeCaveDamage = rom.Byte(ap ? 0x180168 : 0x180195, 8);
        (rules.SwampDrains, rules.SwampDrainsOuter) = (rom.Flag(0x1800a1, absent: true), !ap);
        (rules.FightDraws, rules.AgahnimTeaches) = (rom.Bytes(0x178000, 0x400), rom.Flag(0x180086));
        rules.FirstSave = FirstSaveOf(rom);
        (rules.TriforceEarned, rules.DeepWaterKills) = (ap && !rom.Flag(0x186383), ap);
        rules.Glitches = new()
        {
            LedgeJump = !rom.Flag(0x1800a4, absent: true), Accidents = ap || rom.Flag(0x180358), CellMirror = rom.Byte(0x159a8, 4) != 4,
        };
        rules.Worlds = new()
        {
            HomeWithoutMirror = rom.Flag(0x1800a0, absent: true), KeptInDungeons = rom.Flag(0x1800a2, absent: true),
            SetByAgahnim = rom.Flag(0x1800a3, absent: true), BackAtGanons = rom.Flag(0x180171, absent: true), SetByArea = rom.Flag(0x180174, absent: true),
        };
        rules.Clock = Clock(rom);
        rules.Counters = Counters(rom, pieces);
        rules.Music = Music(rom);
        rules.InTheMenu = (DungeonItemKinds)(rom.Byte(0x180045) & 0x1f);
        int told = rom.Byte(0x18016a);   // (its own order: small keys, compasses, maps, big keys)
        rules.Announced = ((told & 1) != 0 ? DungeonItemKinds.SmallKeys : 0) | ((told & 2) != 0 ? DungeonItemKinds.Compasses : 0)
            | ((told & 4) != 0 ? DungeonItemKinds.Maps : 0) | ((told & 8) != 0 ? DungeonItemKinds.BigKeys : 0);
        (rules.BossesOnMaps, rules.InCapitals) = (!ap, ap);
        rules.SecondBow = RomLocations.Of(rom).FirstOrDefault(l => rom.Byte(RomLocations.At(l, ap), -1) == RomItems.SecondBow) ?? "";
        rules.DrawnOnce = Drawn(0x182000);
        rules.DrawnAnew = Drawn(0x182080);
        if (rom.Beta)
            BetaRom.ReadRules(rom, rules);
        return rules;

        // (only for a seed that has such an item: a list of numbers, how many at its end)
        List<string> Drawn(int at)
        {
            bool once = at == 0x182000;
            if (!items.Values.Contains(once ? "singleRNG" : "multiRNG"))
                return new();
            var own = once ? new[] { 0x08, 0x09, 0x0a, 0x0b } : new[] { 0x31, 0x36, 0x40, 0x46 };
            return Enumerable.Range(0, rom.Byte(at + 0x7f, 4)).Select(i => RomItems.Name(rom.Byte(at + i, i < 4 ? own[i] : 0x5a)) ?? "Nothing").ToList();
        }
    }

    // The save a new game starts with. The site writes it whole; Archipelago writes Link's own things, and has its game
    // set the rest: the sword, the rupees, the curtains, the pyramid, Ganon's Tower, the story after the rain.
    private static Dictionary<int, int> FirstSaveOf(RomImage rom)
    {
        const int health = 0x36c;
        if (!rom.Has(FirstSave + (rom.Archipelago ? health - 0x340 : health)))
            return null;
        var save = Enumerable.Range(0, 0x500).Where(at => !rom.Archipelago || at is >= 0x340 and < 0x390).ToDictionary(at => at, at => Start(rom, at));
        if (rom.Archipelago)
        {
            const int sword = 0x359, rupees = 0x360;
            save[sword] = rom.Byte(0x180043);
            for (int i = 0; i < 4; i++)
                save[rupees + i] = rom.Byte(0x180046 + (i & 1));
            void Open(bool really, params int[] places) { foreach (int at in places) if (really) save[at] = save.GetValueOrDefault(at) | (at >= 0x280 ? 0x20 : 0x80); }
            Open(rom.Flag(0x180040), 0x061, 0x093);   // the curtains of Agahnim's tower and of Skull Woods
            Open(rom.Flag(0x18008b), 0x2db);
            Open(rom.Flag(0x18008c), 0x2c3);
            if (rom.Byte(0x180032, 1) != 0)
            {
                Open(true, 0x29b);   // the castle's gate
                (save[0x3c5], save[0x3c6], save[0x3c8]) = (2, 0x14, 1);
            }
        }
        return save.Where(b => b.Value != 0).ToDictionary(b => b.Key, b => b.Value);
    }

    // The clock: 1 a time running out, 2 a time going by; the site's starts from the first save's own.
    private static SeedClock Clock(RomImage rom)
    {
        const int challenge = 0x454;   // (in the save)
        int style = rom.Byte(0x180190);
        if (style is not (1 or 2))
            return null;
        int Frames(int at) => rom.Has(at, 4) ? rom.Word(at) | rom.Word(at + 2) << 16 : 0;
        return new()
        {
            CountsDown = style == 1, At0 = (TimeOut)Math.Clamp(rom.Byte(0x180191), 0, 3), StartsAgain = rom.Flag(0x180192),
            Red = Frames(0x180200), Blue = Frames(0x180204), Green = Frames(0x180208), Start = Frames(rom.Archipelago ? 0x18020c : FirstSave + challenge),
        };
    }

    private const int NoTotal = 0xffff;   // (pieces counted, none asked)

    private static SeedCounters Counters(RomImage rom, int pieces)
    {
        bool ap = rom.Archipelago;
        CountShown Shown(int at) => rom.Byte(at) is var mode && (mode & 2) != 0 ? CountShown.Always : (mode & 0x3f) != 0 ? CountShown.OnceFound : CountShown.Never;
        int[] Of(int at, params int[] absent) => Enumerable.Range(0, 16).Select(i => rom.Byte(at + i, i < absent.Length ? absent[i] : 0)).ToArray();
        int hidden = ap ? rom.Byte(0x180167) : 0;
        return new()
        {
            Places = Shown(0x18003c), PlacesOf = Of(0x187000, 8, 8, 6, 6, 2, 10, 14, 8, 8, 8, 6, 8, 12, 27),
            Keys = ap ? CountShown.Never : Shown(0x18003a), KeysOf = ap ? new int[16] : Of(0x187010, 1, 1, 0, 1, 2, 1, 6, 3, 3, 2, 1, 1, 4, 4),
            All = !ap && rom.Flag(0x180039) ? rom.Word(0x180196, 216) : 0,
            Prize = !ap, PrizeOnMap = rom.Flag(0x18003b),
            PiecesAreStars = rom.Word(0x180165, 0x280e) == 0x280d, PiecesCounted = pieces > 0,
            PiecesOnceFound = (hidden & 1) != 0, PiecesAskedHidden = (hidden & 2) != 0 || pieces == NoTotal,
        };
    }

    // The music of the dungeons' entrances: a pendant's, a crystal's.
    private const int EntranceMusic = 0x15592, Entrances = 0x85;

    private static Dictionary<int, int> Music(RomImage rom) => Enumerable.Range(0, Entrances)
        .Where(i => rom.Byte(EntranceMusic + i) is 0x11 or 0x16).ToDictionary(i => i, i => rom.Byte(EntranceMusic + i));

    // What the shovel finds, when a patch does not say it: the base ROM's: a bee, eight hearts, then rupees,
    // bombs, magic, arrows and fairies five times each.
    private static readonly int[] s_groundFinds =
        new[] { 0xb2 }.Concat(Enumerable.Repeat(0xd8, 8)).Concat(Enumerable.Range(0xd9, 11).SelectMany(sprite => Enumerable.Repeat(sprite, 5))).ToArray();

    private static ItemPowers Powers(RomImage rom)
    {
        int[] Three(int at, params int[] absent) => Enumerable.Range(0, 3).Select(i => rom.Byte(at + i, absent[i])).ToArray();
        return new()
        {
            PotionHealth = rom.Byte(0x180084, 0xa0), PotionMagic = rom.Byte(0x180085, 0x80),
            Cape = Three(0x3ada7, 4, 8, 16), CapeOnSpikes = Three(0x18016e, 4, 8, 16),
            Byrna = Three(0x45c42, 4, 2, 1), ByrnaOnSpikes = Three(0x18016b, 4, 2, 1), ByrnaProtects = rom.Flag(0x18004f, absent: true),
            CatchFairies = rom.Byte(0x34fd6, 0xf0) == 0xf0, PowderedBubble = rom.Byte(0x36dd0, 0xe3),
            Stuns = rom.Byte(0x180180, 3) & 3, SilversOnlyAtGanon = rom.Flag(0x180181), SilversEquip = rom.Byte(0x180182, 1) & 3,
            MedallionsWithoutSword = rom.Byte(0x180041), HammerTablets = rom.Flag(0x180044), HammerGanon = rom.Flag(0x18003f), HammerBarrier = rom.Flag(0x18005d),
        };
    }

    // What the potions fill says the functionality; Easy is the normal one with the hammer hurting Ganon.
    private static ItemStrength Strength(RomImage rom) => (rom.Byte(0x180084, 0xa0), rom.Byte(0x180085, 0x80)) switch
    {
        (0x38, 0x40) => ItemStrength.Hard,
        (0x20, 0x20) => ItemStrength.Expert,
        _ => rom.Byte(0x180041) == 2 ? ItemStrength.Easy : ItemStrength.Normal,
    };
}
