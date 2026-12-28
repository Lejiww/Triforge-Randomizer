// From Archipelago (worlds/alttp/Rom.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.

namespace Randomizer.Archipelago;

/// <summary>
/// All that a player's world changes in the randomizer's ROM, in the order Archipelago writes it: a seed's file keeps this
/// list, which is what the game is played from. What is drawn here continues the world's own draws.
/// </summary>
internal sealed partial class SeedWriter
{
    /// <summary>A ROM tells this many players from each other: the others are one.</summary>
    private const int MostPlayers = 255;
    private const int Empty = 0x5a;

    // these are written elsewhere than where the game had them
    private static readonly Dictionary<int, int> s_moved = new()
    {
        [0x2eb18] = 0x18001b, [0x33d68] = 0x18001a, [0x2df45] = 0x18001d, [0x2f1fc] = 0x180008, [0x18002a] = 0x18001c, [0x339cf] = 0x180009, [0x33e7d] = 0x180019,
        [0x180160] = 0x18000b, [0x289b0] = 0x180018, [0xf69fa] = 0x180007, [0x180162] = 0x18000d, [0x330c7] = 0x18000a, [0x180161] = 0x18000c,
    };

    private readonly World _world;
    private Multiworld All => _world.All;
    private Wishes Options => _world.Options;
    private PythonRandom Random => _world.Random;
    private int Me => _world.Player;
    private bool Inverted => Options.Mode == "inverted";

    /// <summary>What was written, in order.</summary>
    public List<(int At, byte[] Bytes)> Log { get; } = new();

    /// <summary>The cartridge's title, which tells the server whose game this is.</summary>
    public string Title { get; private set; }

    private SeedWriter(World world) => _world = world;

    /// <exception cref="NotSupportedException">What is asked can never be written: why.</exception>
    public static SeedWriter Of(World world)
    {
        var writer = new SeedWriter(world);
        writer.Log.AddRange(BaseRom.Own());
        writer.WriteAll();
        return writer;
    }

    // ---- writing

    private void Write(int at, params ReadOnlySpan<int> values)
    {
        var bytes = new byte[values.Length];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = (byte)values[i];
        Log.Add((at, bytes));
    }

    private void Bytes(int at, byte[] bytes) => Log.Add((at, bytes));
    private void Flag(int at, bool on) => Write(at, on ? 1 : 0);
    private void Long(int at, int value) => Log.Add((at, BitConverter.GetBytes(value)));

    private void Words(int at, params ReadOnlySpan<int> values)
    {
        var bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++)
            (bytes[i * 2], bytes[i * 2 + 1]) = ((byte)values[i], (byte)(values[i] >> 8));
        Log.Add((at, bytes));
    }

    private static int Code(Thing thing) => Items.Plan(thing).Code.Value;

    private void WriteAll()
    {
        bool foes = Options.BossShuffle != "none" || Options.EnemyShuffle || Options.EnemyHealth != "default" || Options.EnemyDamage != "default"
            || Options.PotShuffle || Options.BushShuffle || Options.KillableThieves;
        WriteItems();
        WriteDoors();
        if (Inverted)
            WriteDarkSanctuary();
        WriteShops();
        WriteTotals();
        WriteMedallions();
        Flag(0x180032, Options.Mode != "standard");
        if (Inverted)
            foreach (var (when, at, bytes) in InvertedWrites.All)
                if (when == InvertedWrites.Doors.Any || Options.EntranceShuffle == "vanilla" || when == InvertedWrites.Doors.OnlyDungeons && DoorsKept)
                    Bytes(at, bytes);
        var uncle = _world.Location("Link's Uncle").Item;
        if (uncle?.Kind is not (Thing.MasterSword or Thing.TemperedSword or Thing.FighterSword or Thing.GoldenSword or Thing.ProgressiveSword))
            HideFromUncle((0x6d263, 0xf6, 0), (0x6d26b, 0xf6, 0), (0x6d293, 0xf6, 0), (0x6d29b, 0xf7, 0), (0x6d2b3, 0xf6, 2), (0x6d2bb, 0xf6, 2), (0x6d2e3, 0xf7, 2),
                (0x6d2eb, 0xf7, 2), (0x6d31b, 0xe4, 8), (0x6d323, 0xe4, 8));
        Flag(0x180038, Options.Mode == "standard");
        Write(0x180039, 0, 0);          // (no light in the dark rooms without a lamp)
        Words(0x180036, 10);            // what a rupoor costs
        WriteStrength();
        WritePrizes();
        WriteRules();
        WriteClocks();
        WriteGoal(foes);
        WriteStart();
        WriteWays();
        WriteEscape(uncle);
        WriteFixes();
        WriteTexts();
        WriteNames();
        if (foes)
            WriteFoes();
        WriteTitleItems();
        if (All.IsRace)
            Hide();
        WriteLooks();
    }

    /// <summary>The doors of the caves lead where they always did.</summary>
    private bool DoorsKept => Options.EntranceShuffle is "vanilla" or "dungeons_simple" or "dungeons_full" or "dungeons_crossed";

    // ---- the items and the doors

    private void WriteItems()
    {
        foreach (var place in _world.Locations)
        {
            if (place.IsEvent || place.ShopSlot != null)
                continue;
            var item = place.Item;
            if (place.IsPrize)
            {
                if (item.Plan.Type != "Crystal")
                    throw new Gen.FillException($"{place.Name} only holds a pendant or a crystal, not {item.Name}");
                foreach (var (at, value) in place.At.Zip(item.Plan.Codes))
                    Write(at, value);
                int music = Options.MapShuffle != "original_dungeon" ? Random.One([0x11, 0x16]) : item.Name.Contains("Pendant") ? 0x11 : 0x16;
                foreach (int at in RomLists.Music[place.Name])
                    Write(at, music);
                continue;
            }
            int code = item?.Code ?? Empty;
            if (item != null && place.ParentRegion.Dungeon?.Owns(item) == true)
                code = item.Type switch { "BigKey" => 0x32, "SmallKey" => 0x24, "Map" => 0x33, "Compass" => 0x25, _ => code };
            if (item != null && item.Player != Me)
                if (place.Owner is [var owner])
                    Write(owner, Math.Min(item.Player, MostPlayers));
                else
                    code = Empty;
            Write(s_moved.GetValueOrDefault(place.At[0], place.At[0]), code);
        }
        if (Options.MapShuffle != "original_dungeon")
            Write(0x155c9, Random.One([0x11, 0x16]));
    }

    // The ways out that cannot be reached from another: where one stands needs no correction.
    private static readonly HashSet<string> s_plainWays = ["Eastern Palace Exit", "Tower of Hera Exit", "Thieves Town Exit", "Skull Woods Final Section Exit", "Ice Palace Exit",
        "Misery Mire Exit", "Palace of Darkness Exit", "Swamp Palace Exit", "Ganons Tower Exit", "Desert Palace Exit (North)", "Agahnims Tower Exit", "Spiral Cave Exit (Top)",
        "Superbunny Cave Exit (Bottom)", "Turtle Rock Ledge Exit (East)"];
    private static readonly HashSet<string> s_glitchedWays = ["Palace of Darkness Exit", "Tower of Hera Exit", "Swamp Palace Exit"];

    private void WriteDoors()
    {
        foreach (var way in _world.Regions.SelectMany(r => r.Exits))
        {
            if (way.Target is not { } to)
                continue;
            if (way.Out is { } comesOut)
            {
                bool plain = Options.EntranceShuffle != "insanity" && s_plainWays.Contains(way.Name)
                    && (Options.GlitchesRequired is not ("hybrid_major_glitches" or "no_logic") || !s_glitchedWays.Contains(way.Name));
                int y = plain ? comesOut[5] : comesOut[0] switch
                {
                    0x59 when _world.FixSkullWoodsExit => 0xf8,
                    0x4a when _world.FixPalaceOfDarknessExit => 0x640,
                    0xd6 when _world.FixTrockExit => 0x134,
                    0x0c => 0xa4,
                    _ => comesOut[5],
                };
                Write(0x15b8c + to, comesOut[1]);
                Words(0x15bdb + 2 * to, comesOut[2]);
                Words(0x15c79 + 2 * to, comesOut[3]);
                Words(0x15d17 + 2 * to, comesOut[4]);
                Words(0x15db5 + 2 * to, y);
                Words(0x15e53 + 2 * to, comesOut[6]);
                Words(0x15ef1 + 2 * to, comesOut[7]);
                Words(0x15f8f + 2 * to, comesOut[8]);
                Write(0x1602d + to, comesOut[9]);
                Write(0x1607c + to, comesOut[10]);
                Words(0x160cb + 2 * to, comesOut[11]);
                Words(0x16169 + 2 * to, comesOut[12]);
            }
            else if (way.Door.Hole is { } hole)
                foreach (int at in hole)
                    Write(at, to);
            else
                Write(0xdbb73 + way.Door.Id, to);
        }
    }

    // The inverted world starts from the dark sanctuary, behind whichever door it is.
    private void WriteDarkSanctuary()
    {
        var way = _world.Region("Inverted Dark Sanctuary").Entrances.Find(e => e.ParentRegion.Name != "Menu");
        var (door, comesOut) = (Links.DoorOf(way.Name), Links.DoorOf(way.Name).Out);
        Write(0x180241, 1);
        Write(0x180248, door.Id + 1);
        Words(0x180250, comesOut[0]);
        Write(0x180252, comesOut[1]);
        Words(0x180253, comesOut.AsSpan(2, 7));
        Write(0x180262, comesOut[9], comesOut[10], 0);
    }

    // ---- the shops

    private void WriteShops()
    {
        var shops = _world.Shops.Where(s => s.Custom).OrderBy(s => s.Saved).ToList();
        List<int> all = new(), sold = new(), arrows = new();
        foreach (var (number, shop) in shops.Index())
        {
            int id = number == shops.Count - 1 ? 0xff : number, kind = shop.Count, door = 0, quiver = 0;
            if (shop.Region.Entrances is [var only] && Links.IsDoor(only.Name))
                door = Links.DoorOf(only.Name).Id + 1;
            else
                kind |= 0x40;   // (its door is not looked at)
            kind |= shop.Type switch { ShopType.TakeAny => 0x80, ShopType.UpgradeShop => 0x10, _ => 0 };
            all.AddRange([id, shop.Room & 0xff, shop.Room >> 8, door, 0, kind, shop.Keeper, shop.Saved]);

            var wares = shop.Wares.TakeWhile(w => w != null).ToList();
            int Saved(int slot) => shop.Saved + (shop.Type == ShopType.TakeAny ? 0 : slot);
            foreach (var (slot, ware) in wares.Index())
            {
                if (Options.ShopItemSlots > 0 || shop.Type == ShopType.TakeAny)
                    Flag(0x186560 + Saved(slot), (shop.Region.Name != "Potion Shop" || Options.IncludeWitchHut)
                        && (shop.Region.Name != "Capacity Upgrade" || Options.ShuffleCapacityUpgrades != "off"));
                if (ware is { Item: Thing.SingleArrow, Player: 0 })
                {
                    quiver |= 1 << slot;
                    arrows.Add(Saved(slot));
                }
            }
            foreach (var (slot, ware) in wares.Index())
            {
                if (ware is { Item: Thing.SingleArrow, Player: 0 } && Options.RetroBow)
                    Write(0x186500 + Saved(slot), quiver);
                int price = Price(ware.Price, ware.PriceType), next = Price(ware.ReplacementPrice, ware.ReplacementPriceType);
                sold.AddRange([id, Code(ware.Item), price & 0xff, price >> 8, ware.Max, ware.Replacement is { } then ? Code(then) : 0xff, next & 0xff, next >> 8,
                    ware.Player == Me ? 0 : Math.Min(MostPlayers, ware.Player)]);
            }
        }
        Write(0x184800, all.ToArray());
        Write(0x184900, [.. sold, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff]);
        if (Options.RetroBow)
            Write(0x186540, [.. arrows, 0xff]);
    }

    /// <summary>Another price than rupees has a mark, then its kind.</summary>
    private static int Price(int price, PriceType kind) => (kind == PriceType.Rupees ? price : 0x8000 | 0x100 * ((int)kind - 1) | price) & 0xffff;

    // ---- what the end counts, the medallions

    // how many are in each dungeon with the pots' and the enemies' keys
    private static readonly (int At, int Count)[] s_withKeys = [(1, 12), (2, 8), (3, 9), (4, 4), (5, 15), (7, 11), (8, 10), (9, 12), (0xb, 10), (0xc, 14), (0xd, 31)];

    private void WriteTotals()
    {
        int total = 216 + (Options.RetroCaves ? 5 : 0) + (Options.ShopItemSlots == 0 ? 0 : Options.IncludeWitchHut ? 30 : 27) + (Options.ShuffleCapacityUpgrades != "off" ? 2 : 0);
        Write(0x187010, total);
        if (Options.KeyDropShuffle)
        {
            Write(0x140000, 1);
            total += Places.Keys.Count;
            foreach (var (at, count) in s_withKeys)
                Write(0x187000 + at, count);
            Write(0x118b6a, 0x53 + 5);
            Write(0x118b88, 0x79 + 5);
        }
        int[] digits = [total / 100 % 10, total / 10 % 10, total % 10];
        Write(0x118c46, digits.Select(d => 0x53 + d).ToArray());
        Write(0x118c64, digits.Select(d => 0x79 + d).ToArray());
    }

    private void WriteMedallions()
    {
        // (the mire's is Ether's in the ROM, the rock's Quake's)
        if (_world.Medallions.Mire is Thing.Bombos or Thing.Quake)
            Medallion(0x180022, _world.Medallions.Mire, (0x4ff2, 0x31), (0x50d1, _world.Medallions.Mire == Thing.Bombos ? 0x80 : 0x88), (0x51b0, 0));
        if (_world.Medallions.TurtleRock is Thing.Bombos or Thing.Ether)
            Medallion(0x180023, _world.Medallions.TurtleRock, (0x5020, 0x31), (0x50ff, _world.Medallions.TurtleRock == Thing.Bombos ? 0x90 : 0x98), (0x51de, 0));

        void Medallion(int at, Thing asked, params ReadOnlySpan<(int At, int Value)> picture)
        {
            Write(at, asked switch { Thing.Bombos => 0, Thing.Ether => 1, _ => 2 });
            foreach (var (place, value) in picture)
                Write(place, value);
        }
    }

    // ---- what the items do

    /// <summary>Link's uncle does not have it in his hands: his pictures one by one.</summary>
    private void HideFromUncle(params ReadOnlySpan<(int At, int X, int Y)> pictures)
    {
        foreach (var (at, x, y) in pictures)
            Write(at, 0, 0, x, 0xff, y, 0x0e);
    }

    private bool Harder => Options.ItemFunctionality is "hard" or "expert";

    private void WriteStrength()
    {
        const int Green20 = 0x47;
        Flag(0x180181, Harder);        // the silver arrows only hurt Ganon
        Flag(0x180182, !Harder);       // they are taken in hand when found
        Write(0x36dd0, Harder ? 0xd8 : 0xe3);
        Write(0x180084, Options.ItemFunctionality switch { "hard" => 0x38, "expert" => 0x20, _ => 0xa0 });
        Write(0x180085, Options.ItemFunctionality switch { "hard" => 0x40, "expert" => 0x20, _ => 0x80 });
        Write(0x3ada7, Harder ? [2, 4, 8] : [4, 8, 0x10]);
        Flag(0x18004f, !Harder);
        Write(0x34fd6, Harder ? 0x80 : 0xf0);
        Write(0x180180, Options.ItemFunctionality switch { "hard" => 2, "expert" => 0, _ => 3 });
        int over = Options.Timer is "timed" or "timed_countdown" or "timed_ohko" && !Harder ? Code(Thing.GreenClock) : Green20;
        Write(0x45c42, 4, 2, 1);
        var most = _world.Difficulty;
        Write(0x180090, Options.Swordless ? 0 : most.Swords, Code(most.BasicSword[^1]), most.Shields, Code(most.BasicShield[^1]), most.Armors, Code(most.BasicArmor[^1]),
            most.Bottles, over, most.Bows, Code(most.BasicBow[^1]));
        if (most.Bows < 2 && (Options.Swordless || Options.GlitchesRequired == "no_glitches"))
        {
            Write(0x180098, 2, Code(Thing.SilverBow));
            Write(0x180181, 1, 0);
        }
    }

    // ---- what is found by chance

    private void WritePrizes()
    {
        var bytes = new byte[1024];
        var drawn = Random.Bits(8 * bytes.Length).ToByteArray(isUnsigned: true, isBigEndian: true);
        drawn.CopyTo(bytes, bytes.Length - drawn.Length);
        Bytes(0x178000, bytes);

        var other = new Dictionary<int, int>();
        if (Harder)
            (other[0xe0], other[0xe3]) = (0xdf, 0xd8);
        if (Options.RetroBow)
            (other[0xe1], other[0xe2]) = (0xda, 0xdb);
        int Other(byte prize) => other.GetValueOrDefault(prize, prize);

        bool general = Options.ShufflePrizes is "general" or "both", bonk = Options.ShufflePrizes is "bonk" or "both";
        var prizes = RomLists.Prizes.ToList();
        if (general)
        {
            var last = Random.Some(prizes, 7);
            var packs = prizes.Take(56).Chunk(8).ToList();
            Random.Shuffle(packs);
            prizes = [.. packs.SelectMany(p => p), .. last];
        }
        if (general || other.Count > 0)
        {
            Write(0x180100, RomLists.Digs.Select(Other).ToArray());
            // the trees one pulls, the crab, what is stunned, the fish
            foreach (var (at, prize) in ((int[])[0xefbd4, 0xefbd5, 0xefbd6, 0x329c8, 0x329c4, 0x37993, 0xe82cc]).Zip(general ? Enumerable.Reverse(prizes) : prizes.Skip(56)))
                Write(at, Other(prize));
            Write(0x37a78, prizes.Take(56).Select(Other).ToArray());
        }
        var bonks = (byte[])RomLists.Bonks.Clone();
        if (bonk)
            Random.Shuffle(bonks);
        foreach (var (prize, at) in bonks.Zip(RomLists.BonkPlaces))
            if (bonk || other.ContainsKey(prize))
                Write(at, Other(prize));
    }

    // ---- the rules

    private void WriteRules()
    {
        // what one has enough of: how many, what comes then
        Write(0x184000, 0x12, 1, 0x35, 0xff, 0x51, 6, 0x52, 0xff, 0x53, 6, 0x54, 0xff, 0x58, 1, Options.RetroBow ? 0x36 : 0x43, 0xff,
            0x3e, _world.LogicalHeartContainers, 0x47, 0xff, 0x17, _world.LogicalHeartPieces, 0x47, 0xff, 0xff, 0xff, 0xff, 0xff);
        Write(0x348ff, Code(_world.WaterfallBottle));
        Write(0x3493b, Code(_world.PyramidBottle));

        // the two fairies' chests
        Write(0x1fc16, 0xb1, 0xc6, 0xf9, 0xc9, 0xc6, 0xf9);
        Write(0x34914, 0x3a);
        Write(0x180028, 0x49);
        Write(0xe9ae, 0x14, 1);
        Write(0xe9cf, 0x14, 1);
        Bytes(0x1f714, RomLists.Waterfall);
        Write(0x348db, 0x3a);
        Write(0x348eb, 5);
        Write(0x1f810, 0x1a, 0x1e, 1, 0x1a, 0x1e, 1);
        Write(0x180029, 1);

        bool easy = Options.ItemFunctionality == "easy";
        Flag(0x18003f, Options.Swordless || easy);    // the hammer hurts Ganon
        Flag(0x180040, Options.Swordless);            // the curtains are open
        Write(0x180041, easy ? 2 : Options.Swordless ? 1 : 0);
        Write(0x180043, Options.Swordless ? 0xff : 0);
        Flag(0x180044, Options.Swordless || easy);    // the hammer is enough for the tablets
    }

    private void WriteClocks()
    {
        const int Minute = 60 * 60;
        Write(0x180190, _world.ClockMode switch { "ohko" or "countdown-ohko" => [1, 2, 1], "stopwatch" => [2, 1, 0], "countdown" => [1, 1, 0], _ => [0, 0, 0] });
        bool clocks = _world.ClockMode is "countdown-ohko" or "stopwatch" or "countdown";
        Long(0x180200, clocks ? Options.RedClockTime * Minute : 0);
        Long(0x180204, clocks ? Options.BlueClockTime * Minute : 0);
        Long(0x180208, clocks ? Options.GreenClockTime * Minute : 0);
        Long(0x18020c, _world.ClockMode is "countdown-ohko" or "countdown" ? Options.CountdownStartTime * Minute : 0);
    }

    /// <summary>How many pieces are still to be found.</summary>
    private int PiecesLeft => Math.Max(0, _world.TreasureHuntRequired - All.Precollected[Me].Count(i => i.Kind == Thing.TriforcePiece));

    private void WriteGoal(bool foes)
    {
        Words(0x180163, PiecesLeft);
        Write(0x180165, 0x0e, 0x28);
        Write(0x180194, 1);
        Write(0x180213, 0, 1);
        Write(0x180211, 4 | (Options.EntranceShuffle != "vanilla" ? 2 : 0) | (foes ? 1 : 0));

        Flag(0x1800a2, _world.FixFakeWorld);
        Write(0x180169, Inverted ? 2 : 0);
        Flag(0x180171, _world.GanonAtPyramid);
        Write(0x180173, 1);
        Write(0x180168, 8);
        Write(0x18016b, 4, 2, 1);
        Write(0x18016e, 4, 8, 0x10);
        Write(0x50563, 0x3f, 0x14);    // (no chest under Ganon)
        Write(0x50599, 0);
        Write(0xe9a5, 0x7e, 0, 0x24);
        Flag(0x18008b, _world.PyramidOpen);
        Flag(0x18008c, Options.CrystalsNeededForGt == 0);
        Write(0xf5d73, 0xf0);
        Write(0xf5f10, 0xf0);
        Write(0x180086, 0);
        Write(0x1800a0, 1, 1);
        Flag(0x180174, _world.FixFakeWorld);
        Write(0x18017e, 1);
    }

    private void WriteWays()
    {
        Flag(0x18004a, Inverted);
        Write(0x18005d, 0);
        Write(0x2af79, Inverted ? 0xf0 : 0xd0);
        Write(0x3a943, Inverted ? 0xf0 : 0xd0);
        Write(0x3a96d, Inverted ? 0xd0 : 0xf0);
        Write(0x3a9a7, 0xd0);
        Write(0x180080, Options.ShuffleCapacityUpgrades != "off" ? [5, 10, 5, 10] : [50, 50, 70, 70]);
        Write(0x18004d, (_world.EscapeAssist.Contains("arrows") ? 1 : 0) | (_world.EscapeAssist.Contains("bombs") ? 2 : 0) | (_world.EscapeAssist.Contains("magic") ? 4 : 0));
        Write(0x18003e, Options.Goal switch
        {
            "pedestal" or "triforce_hunt" or "local_triforce_hunt" => 1, "ganon_triforce_hunt" or "local_ganon_triforce_hunt" => 5, "ganon_pedestal" => 6,
            "bosses" => 2, "crystals" => 4, _ => 3,
        });
        Write(0x18005e, Options.CrystalsNeededForGt, Options.CrystalsNeededForGanon);
        Flag(0x18008a, Options.Mode == "standard" && Options.EntranceShuffle != "vanilla");

        bool small = Options.SmallKeyShuffle != "original_dungeon", big = Options.BigKeyShuffle != "original_dungeon", map = Options.MapShuffle != "original_dungeon",
            compass = Options.CompassShuffle != "original_dungeon", universal = Options.SmallKeyShuffle == "universal";
        Write(0x18016a, 0x10 | (small ? 1 : 0) | (compass ? 2 : 0) | (map ? 4 : 0) | (big ? 8 : 0));
        Flag(0x18003b, map);
        Write(0x18003c, _world.ClockMode.Length > 0 || Options.DungeonCounters == "off" ? 0 : Options.DungeonCounters == "on" ? 2 : compass || Options.DungeonCounters == "pickup" ? 1 : 0);
        Write(0x180045, (small && !universal ? 1 : 0) | (big ? 2 : 0) | (map ? 4 : 0) | (compass ? 8 : 0));
        Words(0x18017a, map ? Reveals(Thing.GreenPendant) : 0);
        Words(0x18017c, map ? Reveals(Thing.Crystal5) | Reveals(Thing.Crystal6) : 0);

        bool rupees = Options.RetroBow;
        Flag(0x180172, universal);
        Flag(0x18637e, rupees);
        Flag(0x180175, rupees);
        Write(0x180176, rupees ? 10 : 0);
        Write(0x180178, rupees ? 50 : 0);
        Write(0x301fc, rupees ? 0xda : 0xe1);
        Write(0x30052, rupees ? 0xdb : 0xe2);
        foreach (int at in (int[])[0xecb4e, 0xf0d96])   // (what steals arrows steals rupees)
            Write(at, rupees ? [0xa9, 0, 0xea, 0xea] : [0xaf, 0x77, 0xf3, 0x7e]);
        Write(0xeda5, rupees ? [0x35, 0x41] : [0x43, 0x44]);
        int digs = Random.Between(1, 30);
        Write(0x180020, digs);
        Write(0xefd95, digs);
        Write(0x1800a3, 1);
        Flag(0x1800a4, Options.GlitchesRequired != "no_logic");
        Flag(0x186383, Options.GlitchesRequired == "no_logic");
        Write(0x180042, 1);
    }

    private static readonly Dictionary<string, int> s_revealed = new()
    {
        ["Eastern Palace"] = 0x2000, ["Desert Palace"] = 0x1000, ["Tower of Hera"] = 0x20, ["Palace of Darkness"] = 0x200, ["Thieves Town"] = 0x10, ["Skull Woods"] = 0x80,
        ["Swamp Palace"] = 0x400, ["Ice Palace"] = 0x40, ["Misery Mire"] = 0x100, ["Turtle Rock"] = 8,
    };

    // the dungeon shown by the one who tells where this prize is
    private int Reveals(Thing prize) => Found(prize, Me)?.ParentRegion.Dungeon is { } dungeon ? s_revealed.GetValueOrDefault(dungeon.Name) : 0;

    private Location Found(Thing thing, int player) => All.Locations().FirstOrDefault(l => l.Item?.Kind == thing && l.Item.Player == player);

    private void WriteEscape(Item uncle)
    {
        HideFromUncle((0x6d253, 0xf6, 0), (0x6d25b, 0xf6, 0), (0x6d283, 0xf6, 0), (0x6d28b, 0xf7, 0), (0x6d2cb, 0xf6, 2), (0x6d2fb, 0xf7, 2), (0x6d313, 0xe4, 8));
        // what the uncle gives is full again after each step of the escape: magic, bombs, arrows
        (int fill, int[] from, int[] then) = (Options.Mode == "standard" && uncle?.Player == Me ? uncle.Kind : Thing.Nothing) switch
        {
            Thing.Bow or Thing.ProgressiveBow => (1, [0, 0, 70], [0, 0, 10]),
            Thing.Bombs10 => (2, [0, 50, 0], [0, 3, 0]),
            Thing.CaneOfSomaria or Thing.CaneOfByrna or Thing.FireRod => (4, [0x80, 0, 0], [0x20, 0, 0]),
            _ => (0, new int[3], new int[3]),
        };
        Write(0x18004e, fill);
        Words(0x180183, 300);
        Write(0x180185, from);   // from the uncle on, from Zelda on, from the mantle on
        Write(0x180188, then);
        Write(0x18018b, then);
    }

    private void WriteFixes()
    {
        Flag(0x18003d, _world.SwampPatchRequired);
        Write(0x2f539, _world.PowderPatchRequired ? [0xea, 0xea, 0xea, 0xea, 0xea] : [0xad, 0xbf, 0x0a, 0xf0, 0x4f]);
        if (Options.EntranceShuffle is "restricted" or "full" or "crossed" or "insanity" || Options.EntranceShuffle == "simple" && Inverted)
            Write(0x18004c, 1);
        Write(0x4e3bb, _world.Location("Tower of Hera - Basement Cage").Item is { Kind: Thing.SmallKeyTowerOfHera } key && key.Player == Me ? 0xe4 : 0xeb);
        Write(0xfed31, _world.FixTrockDoors ? 0x0e : 0x2a);
        Write(0xfee41, _world.FixTrockDoors ? 0x0e : 0x2a);
        if (!Options.TileShuffle)
            return;
        var (speed, tiles) = Random.One(RomLists.FlyingTiles);
        int count = tiles.Length / 2;
        Write(0x4ba21, speed);
        Write(0x4ba1d, count);
        Write(0x4ba2a, [.. Enumerable.Range(0, Math.Max(count, 22)).Select(i => i < count ? (tiles[i * 2] + 3) * 16 : 0), .. Enumerable.Range(0, count).Select(i => (tiles[i * 2 + 1] + 4) * 16)]);
    }

    private void WriteNames()
    {
        Write(0x18637c, 0);
        Title = $"AP510_{Me}_{All.Seed,11}";
        Title = Title.Length > 21 ? Title[..21] : Title;
        Write(0x7fc0, Enumerable.Range(0, 21).Select(i => i < Title.Length ? Title[i] : 0).ToArray());
        int worlds = All.Worlds.Length - 1;
        for (int player = 1; player <= Math.Min(worlds, MostPlayers); player++)
            Words(0x195ffc + (player - 1) * 32, Letters(All.Worlds[player].Name));
        if (worlds > MostPlayers)
            Words(0x195ffc + (MostPlayers - 1) * 32, Letters("Archipelago"));
    }

    // a name on the game's top line: 16 letters
    private static int[] Letters(string name)
    {
        var letters = name.ToLowerInvariant().EnumerateRunes().Select(r => r.Value switch
        {
            >= 'a' and <= 'z' and var c => 0x2900 | 0x5d + c - 'a', >= '0' and <= '8' and var c => 0x2900 | 0x77 + c - '0', '9' => 0x294b, ' ' or '_' => 0x7f, _ => 0x292a,
        }).ToList();
        return Enumerable.Range(0, 16).Select(i => i < letters.Count ? letters[i] : 0x7f).ToArray();
    }
}
