// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>
/// All that a world changes in the randomizer's ROM, in the order the site writes it: this list is the seed's "patch",
/// which is what the game is played from.
/// </summary>
internal sealed partial class RomWriter
{
    private readonly World _world;
    private readonly CreditsRoll _credits = new();
    private readonly StartingSave _save = new();

    public GameTexts Texts { get; } = new();

    /// <summary>What was written, in order.</summary>
    public List<(int At, byte[] Bytes)> Log { get; } = new();

    public RomWriter(World world) => _world = world;

    // ---- writing

    public void Write(int at, params ReadOnlySpan<int> values)
    {
        var bytes = new byte[values.Length];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = (byte)values[i];
        Log.Add((at, bytes));
    }

    private void Words(int at, params ReadOnlySpan<int> values)
    {
        var bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++)
            (bytes[i * 2], bytes[i * 2 + 1]) = ((byte)values[i], (byte)(values[i] >> 8));
        Log.Add((at, bytes));
    }

    private void Long(int at, int value) => Log.Add((at, BitConverter.GetBytes(value)));
    private void Flag(int at, bool on) => Write(at, on ? 1 : 0);

    private static int Snes(int address) => (address & 0x7f0000) >> 1 | address & 0x7fff;

    public void SetText(string name, string text) => Texts[name] = text;
    public void SetCredit(string scene, string text) => _credits[scene] = text;

    // ---- the seed

    public void WriteSeed()
    {
        foreach (var (name, text) in _world.TextsSaid)
            SetText(name, text);
        foreach (var (scene, text) in _world.Credits)
            SetCredit(scene, text);
        foreach (var region in _world.Regions)
        {
            var empty = region.Locations.List.FindAll(l => !l.HasItem());
            foreach (var place in region.Locations.List)
                if (place.HasItem())
                    place.Write(this);
            foreach (var place in empty)
                place.SetItem(_world.Item(Id.Nothing)).Write(this);
        }
        if (_world.Text("mode.state") == "standard")
            HelpEscape();

        Words(0x180167, _world.Number("item.Goal.Required", 0));
        Words(0x180165, _world.Text("item.Goal.Icon", "triforce") == "triforce" ? 0x280e : 0x280d);

        // the magic of the cane and the cape, on the spikes then everywhere
        Write(0x18016b, 4, 2, 1);
        Write(0x18016e, 4, 8, 0x10);
        Write(0x180195, 8);
        Write(0x45c42, 4, 2, 1);
        Write(0x3ada7, _world.Number("rom.CapeMagicUsage.Normal", 4), _world.Number("rom.CapeMagicUsage.Half", 8), _world.Number("rom.CapeMagicUsage.Quarter", 0x10));
        Flag(0x18004f, _world.On("rom.CaneOfByrnaInvulnerability", true));
        Write(0x36dd0, _world.Number("rom.PowderedSpriteFairyPrize", 0xe3));
        Write(0x180084, _world.Number("rom.BottleFill.Health", 0xa0), _world.Number("rom.BottleFill.Magic", 0x80));
        Write(0x34fd6, _world.On("rom.CatchableFairies", true) ? 0xf0 : 0x80);
        foreach (int at in new[] { 0xf5d73, 0xf5f10 })
            Write(at, _world.On("rom.CatchableBees", true) ? 0xf0 : 0x80);
        Write(0x180180, _world.Number("rom.StunItems", 3));
        Flag(0x180181, _world.On("rom.SilversOnlyAtGanon"));
        Words(0x180036, _world.Number("item.value.Rupoor", 0));
        Write(0x180086, _world.Text("rom.GanonAgRNG", "table") == "none" ? 1 : 0);
        Write(0x18019a, Math.Clamp(_world.Number("crystals.tower", 7), 0, 7));
        Write(0x1801a6, Math.Clamp(_world.Number("crystals.ganon", 7), 0, 7));

        Flag(0x180172, _world.On("rom.genericKeys"));
        WriteShops();
        WriteRupeeBow(_world.On("rom.rupeeBow"));
        WriteFairies();
        foreach (var (at, what, most) in new[] { (0x180090, "Sword", 4), (0x180092, "Shield", 3), (0x180094, "Armor", 2), (0x180096, "Bottle", 4), (0x180098, "Bow", 2) })
            Write(at, _world.Number("item.overflow.count." + what, most), Replacing(what));

        Write(0x180182, 1);   // silver arrows are equipped when they are found
        Write(0x184000,       // an item, how many times it is given, what it is then
            0x12, 1, 0x35, 0xff,                                              // the lamp: 5 rupees
            0x51, 6, 0x52, 0xff,                                              // 5 more bombs six times, then 10
            0x53, 6, 0x54, 0xff,                                              // the same for the arrows
            0x58, 1, _world.On("rom.rupeeBow") ? 0x36 : 0x43, 0xff,           // the silver arrows: an arrow
            0x3e, _world.Number("item.overflow.count.BossHeartContainer", 10), Replacing("BossHeartContainer"), 0xff,
            0x17, _world.Number("item.overflow.count.PieceOfHeart", 24), Replacing("PieceOfHeart"), 0xff,
            0xff, 0xff, 0xff, 0xff);

        WriteGoal();
        bool mapsTell = _world.On("rom.mapOnPickup");
        if (mapsTell)
        {
            int Reveals(Id prize) => _world.LocationsWith(_world.Item(prize)).FirstOrDefault()?.Region.MapReveal ?? throw new Gen.FillException("nowhere: " + prize);
            Words(0x18017a, Reveals(Id.PendantOfCourage));
            Words(0x18017c, Reveals(Id.Crystal5) | Reveals(Id.Crystal6));
        }
        Flag(0x18003b, mapsTell);
        CompassCounts(_world.Text("rom.dungeonCount", "off"));
        Write(0x187000, 0x08, 0x08, 0x06, 0x06, 0x02, 0x0a, 0x0e, 0x08, 0x08, 0x08, 0x06, 0x08, 0x0c, 0x1b, 0x00, 0x00);
        Write(0x18016a, _world.Number("rom.freeItemText", 0));
        Write(0x180045, _world.Number("rom.freeItemMenu", 0));
        int digs = _world.Dice.Between(1, 30);
        Write(0x180020, digs);
        Write(0xefd95, digs);
        var draws = new int[1024];
        for (int i = 0; i < draws.Length; i++)
            draws[i] = _world.Dice.Between(0, 0x100);
        Write(0x178000, draws);
        WriteDrops();

        bool swordsInPool = _world.On("region.swordsInPool", true);
        Write(0x1fc16, swordsInPool ? [0xb1, 0xc6, 0xf9, 0xc9, 0xc6, 0xf9] : [0xa8, 0xb8, 0x3d, 0xd0, 0xb8, 0x3d]);
        Flag(0x180029, swordsInPool);
        WriteState();
        WriteUncle();

        _save.Equip(_world.Equipped, _world);
        Write(0x186fff, 2);   // (the dungeon of the ball and chain)
        Write(0x180080, _world.Number("item.value.BombUpgrade5", 50), _world.Number("item.value.BombUpgrade10", 50),
            _world.Number("item.value.ArrowUpgrade5", 70), _world.Number("item.value.ArrowUpgrade10", 70));
        WriteClock();
        WriteLogic();

        string goal = _world.Text("goal");
        bool pieces = goal is "triforce-hunt" or "ganonhunt" || _world.Number("item.Goal.Required", 0) > 0;
        Flag(0x180039, !pieces && _world.On("rom.hudItemCounter", goal == "completionist"));
        if (_world.Setting("crystals.tower") is 0)
            _save.OpenGanonsTower();
        Write(0x180211, 4);   // (its kind: the items)
        if (_world.Text("spoilers", "on") == "mystery")
            Texts.Set("intro_main", Mystery, false);
        PseudoBoots();
        Flag(0x187032, _world.On("fastrom", true));

        var (pointers, credits) = _credits.Bytes();
        Write(0x181500, credits.ToArray());
        Words(0x76cc0, pointers);
        Log.Add((0xe0000, Texts.Bytes()));
        Write(0x183000, _save.Bytes);
        Words(0x180196, _world.Locations.List.Count(l => !l.IsPrize && l.Spot is not (Spot.Fountain or Spot.Medallion or Spot.Trade)));
    }

    private int Replacing(string what) => _world.Item(_world.Text("item.overflow.replacement." + what, "TwentyRupees2")).Number;

    private void PseudoBoots() => Flag(0x18008e, _world.On("pseudoboots"));

    // Link's uncle gives what is needed to get out of the castle: magic, arrows or bombs, there and on the way.
    private void HelpEscape()
    {
        var held = new Items([_world.Locations["Link's Uncle"].Item]);
        object skipped = _world.Setting("ignoreCanKillEscapeThings");
        _world.Set("ignoreCanKillEscapeThings", false);
        if (!held.CanKillEscapeThings(_world))
            held = held.Merge(_world.Equipped);
        _world.Set("ignoreCanKillEscapeThings", skipped);

        if (held.HasSword() || held.Has(Id.Hammer))
            Refill(0, "", 0, 0, 0, false);
        else if (held.Has(Id.FireRod) || held.Has(Id.CaneOfSomaria) || held.Has(Id.CaneOfByrna) && _world.Text("enemizer.enemyHealth", "default") == "default")
            Refill(4, "Magic", 0x80, 0x20, 0, true);
        else if (held.CanShootArrows(_world))
            Refill(1, "Arrows", 70, 10, 2, true);
        else if (held.Has(Id.TenBombs) || _world.Text("logic") != "NoLogic")
            Refill(2, "Bombs", 50, 3, 1, true);

        void Refill(int flags, string what, int uncle, int later, int column, bool assist)
        {
            Write(0x18004e, flags);
            Words(0x180183, 300);
            foreach (var (at, who, count) in new[] { (0x180185, "Uncle", uncle), (0x180188, "Zelda", later), (0x18018b, "Mantle", later) })
            {
                var given = new int[3];
                if (what.Length > 0)
                    given[column] = _world.Number($"rom.EscapeRefills.{who}.{what}", count);
                Write(at, given);
            }
            if (assist && _world.On("rom.EscapeAssist"))
                Write(0x18004d, flags);
        }
    }

    private void WriteShops()
    {
        var open = _world.Shops.FindAll(s => s.Active);
        List<int> shops = new(), wares = new();
        int id = 0, sold = 0;
        for (int i = 0; i < open.Count; i++)
        {
            open[i].Write(this, i == open.Count - 1 ? 0xff : id, sold, shops, wares);
            sold += open[i].Kind == ShopKind.TakeAny ? 1 : open[i].Wares.Count;
            if (sold > 36)
                throw new Gen.FillException("too many wares on sale");
            id++;
        }
        Write(0x184800, shops.ToArray());
        wares.AddRange(Enumerable.Repeat(0xff, 8));
        Write(0x184900, wares.ToArray());
    }

    // The bow shoots rupees: what gives, takes or sells arrows changes.
    private void WriteRupeeBow(bool on)
    {
        Write(0x30052, on ? 0xdb : 0xe2);   // the merchant's fish
        Write(0x301fc, on ? 0xda : 0xe1);   // the pots
        foreach (int thief in new[] { 0xecb4e, 0xf0d96 })
            Write(thief, on ? [0xa9, 0x00, 0xea, 0xea] : [0xaf, 0x77, 0xf3, 0x7e]);
        Flag(0x180175, on);
        Words(0x180176, on ? 10 : 0);
        Words(0x180178, on ? 50 : 0);
        Write(0xeda5, on ? [0x35, 0x41] : [0x43, 0x44]);   // the chest game
    }

    // The great fairies: two chests in a room of their own, the pond of the lake a shop.
    private void WriteFairies()
    {
        Write(0xe9ae, 0x14, 0x01);
        Write(0xe9cf, 0x14, 0x01);
        Log.Add((0x1f714, Convert.FromBase64String(FairyRoom)));
        Write(0x348db, 0x2a);
        Write(0x348eb, 0x05);
        Write(0x1f810, 0x1a, 0x1e, 0x01, 0x1a, 0x1e, 0x01);
        Write(0x18017e, 1);
    }

    private const string FairyRoom =
        "4QAQrA0pmgFYmA8RsWH8TYEg2gIs4WH8voFhsWJU2gL9jYNE4WL9HoMxpckxpGkxwCJNpGkxxvlJxvkQmaBcmaILmGAN6MBV6MALk" +
        "gBzmGD+aQCYo2H+a4H+q4WpyGH+roH/aQLYo2L/a4P/K4fJyGL/LoP+oQCqIWH+poH/IQLKIWL/JoO7I/rDI/q7K/rDK/q7U/rDU/" +
        "qwoD2YE8CYUsCIAGCQAGDoAGDwAGCYysDYysDYE8DYUsD8vYX9HYf/////8P+ALmEOgQ7//w==";

    private void WriteGoal()
    {
        string goal = _world.Text("goal");
        if (goal == "triforce-hunt")
            Write(0x180194, 1);   // (Murahdahla takes the pieces)
        if (goal is "ganonhunt" or "fast_ganon")
            _save.OpenPyramid();
        Write(0x1801a8, goal switch { "triforce-hunt" or "pedestal" => 1, "dungeons" => 2, "ganonhunt" => 5, "completionist" => 0x0b, _ => 4 });
    }

    private void CompassCounts(string shown) => Write(0x18003c, shown switch { "on" => 2, "pickup" => 1, _ => 0 });

    private static readonly Dictionary<string, int> s_drops = new()
    {
        ["Bee"] = 0x79, ["BeeGood"] = 0xb2, ["Heart"] = 0xd8, ["RupeeGreen"] = 0xd9, ["RupeeBlue"] = 0xda, ["RupeeRed"] = 0xdb, ["BombRefill1"] = 0xdc,
        ["BombRefill4"] = 0xdd, ["BombRefill8"] = 0xde, ["MagicRefillSmall"] = 0xdf, ["MagicRefillFull"] = 0xe0, ["ArrowRefill5"] = 0xe1,
        ["ArrowRefill10"] = 0xe2, ["Fairy"] = 0xe3,
    };

    /// <summary>Whether this is the name of something an enemy can drop.</summary>
    public static bool IsDrop(string name) => s_drops.ContainsKey(name);

    private void WriteDrops()
    {
        var pool = _world.DropPool();
        int next = 0;
        foreach (var pack in _world.Drops.Values)
            for (int i = 0; i < pack.Length; i++)
                pack[i] ??= next < pool.Count ? pool[next++] : throw new Gen.FillException("not enough drops for all the packs");
        var drops = _world.Drops.Values.SelectMany(p => p).Select(d => s_drops[d]).ToArray();
        void Instead(int of, int by)
        {
            for (int i = 0; i < drops.Length; i++)
                if (drops[i] == of)
                    drops[i] = by;
        }
        if (_world.On("rom.NoFarieDrops"))
        {
            Instead(0xe0, 0xdf);
            Instead(0xe3, 0xd8);
        }
        if (_world.On("rom.rupeeBow"))
        {
            Instead(0xe1, 0xda);
            Instead(0xe2, 0xdb);
            var dug = new List<int> { 0xb2, 0xd8, 0xd8, 0xd8 };
            foreach (int what in new[] { 0xd8, 0xd9, 0xda, 0xdb, 0xdc, 0xdd, 0xde, 0xdf, 0xe0, 0xda, 0xdb, 0xe3 })
                dug.AddRange(Enumerable.Repeat(what, 5));
            Write(0x180100, dug.ToArray());
        }
        Write(0x37a78, drops[..56]);
        Write(0xefbd4, drops[56], drops[57], drops[58]);   // the trees that are pulled
        Write(0x329c8, drops[59]);                         // the crab: each time, the last
        Write(0x329c4, drops[60]);
        Write(0x37993, drops[61]);                         // a stunned enemy
        Write(0xe82cc, drops[62]);                         // the fish put back in the water
    }

    private void SetOpen()
    {
        Write(0x180038, 0);   // (the sewers are not lit)
        _save.OpenCastleGate();
        _save.Story(progress: 2, flags: 0x14, entrance: 1);
    }

    private void WriteState()
    {
        Write(0x180174, 0);
        switch (_world.Text("mode.state"))
        {
            case "open" or "retro": SetOpen(); break;
            case "inverted": SetInverted(); break;
            case "standard": Write(0x180038, 1); break;
        }
        bool swordless = _world.Text("mode.weapons") == "swordless";
        Flag(0x18003f, swordless);   // the hammer hurts Ganon
        Flag(0x180041, swordless);   // the medallions work
        Flag(0x180044, swordless);   // the hammer breaks the tablets
        Flag(0x18005d, false);
        if (swordless)
            _save.OpenCurtains();
        if (_world.Text("mode.state") != "inverted")
            Flag(0x180169, Logic is not ("MajorGlitches" or "HybridMajorGlitches" or "NoLogic" or "OverworldGlitches"));
    }

    // Link's uncle is drawn with what he gives.
    private void WriteUncle()
    {
        var item = _world.Locations["Link's Uncle"].Item;
        if (!item.Is(Kind.Sword))
        {
            foreach (var (at, y, kind) in new[]
            {
                (0x6d263, 0xf6, 0), (0x6d26b, 0xf6, 0), (0x6d293, 0xf6, 0), (0x6d29b, 0xf7, 0), (0x6d2b3, 0xf6, 2), (0x6d2bb, 0xf6, 2),
                (0x6d2e3, 0xf7, 2), (0x6d2eb, 0xf7, 2), (0x6d31b, 0xe4, 8), (0x6d323, 0xe4, 8),
            })
                Write(at, 0, 0, y, 0xff, kind, 0x0e);
        }
        if (!item.Is(Kind.Shield) || item.Id != Id.L1SwordAndShield)
        {
            foreach (var (at, y, kind) in new[]
            {
                (0x6d253, 0xf6, 0), (0x6d25b, 0xf6, 0), (0x6d283, 0xf6, 0), (0x6d28b, 0xf7, 0), (0x6d2cb, 0xf6, 2), (0x6d2fb, 0xf7, 2), (0x6d313, 0xe4, 8),
            })
                Write(at, 0, 0, y, 0xff, kind, 0x0e);
        }
    }

    private void WriteClock()
    {
        string mode = _world.Text("rom.timerMode", "off");
        int[] kind = mode switch
        {
            "stopwatch" => [2, 1, 0], "countdown-ohko" => [1, 2, 1], "countdown-continue" => [1, 1, 0], "countdown-stop" => [1, 0, 0],
            "countdown-end" => [1, 3, 0], _ => [0, 0, 0],
        };
        if (kind[0] != 0)
            CompassCounts("off");   // (they are shown at the same place)
        Write(0x180190, kind);
        Long(0x180204, _world.Number("item.value.BlueClock", 0) * 60);
        Long(0x180200, _world.Number("item.value.RedClock", 0) * 60);
        Long(0x180208, _world.Number("item.value.GreenClock", 0) * 60);
        _save.Timer(_world.Number("rom.timerStart", 0));
    }

    private string Logic => _world.Text("rom.logicMode", _world.Text("logic"));

    // What the game lets happen, by the glitches the seed counts on.
    private void WriteLogic()
    {
        bool overworld = Logic == "OverworldGlitches", major = Logic is "HybridMajorGlitches" or "MajorGlitches" or "NoLogic", glitched = overworld || major;
        if (major)
            Write(0x1800a1, 0);       // the swamp's water stays as it was left
        if (glitched)
            Write(0x1800a2, 0);       // a death in a dungeon of the Dark World before Agahnim
        Write(0x180042, 1);           // save and quit in a boss's room
        Flag(0x1800a3, !glitched);    // the world after Agahnim's death
        if (glitched)
        {
            Write(0x180210, overworld ? 2 : 1);
            Write(0x180212, overworld ? 0b0100_0000 : 0b0110_0000);   // the warnings of the first screen
        }
        Flag(0x180358, glitched);
        Flag(0x1800a4, !glitched);
        Write(0x159a8, glitched ? 2 : 4);
    }

    private const string Mystery = "{INTRO}\n Episode  III\n{PAUSE3}\n A Link to\n   the Past\n"
        + "{PAUSE3}\n  Randomizer\n{PAUSE3}\nAfter mostly disregarding what happened in the first two games.\n"
        + "{PAUSE3}\nLink awakens to his uncle leaving the house.\n{PAUSE3}\nHe just runs out the door,\n"
        + "{PAUSE3}\ninto the rainy night.\n{PAUSE3}\n{CHANGEPIC}\nGanon has moved around all the items in Hyrule.\n"
        + "{PAUSE7}\nYou will have to find all the items necessary to beat Ganon.\n"
        + "{PAUSE7}\nThis is your chance to be a hero.\n{PAUSE3}\n{CHANGEPIC}\n"
        + "You must get the 7 crystals to beat Ganon.\n{PAUSE9}\n{CHANGEPIC}";
}
